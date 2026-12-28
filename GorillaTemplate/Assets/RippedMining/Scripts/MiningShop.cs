using UnityEngine;
using UnityEngine.XR;

public sealed class MiningShop : MonoBehaviour
{
    private const int Price = 25;
    private GameObject pickaxe;
    private TextMesh label;
    private float nextPurchase;
    private Transform purchaseTag;
    private bool pulling, leftHand, wasLeft, wasRight;
    private Vector3 pullStart;
    private string notice;
    private float noticeUntil;
    private static readonly Color Wood = new Color(.48f,.27f,.12f);
    private static readonly Color LightWood = new Color(.85f,.58f,.32f);
    private static readonly Color DarkWood = new Color(.32f,.17f,.08f);

    public void Initialize(GameObject template)
    {
        pickaxe = template;
        var shopModel = RippedMiningArea.Model(transform, "shop", new Vector3(0,1.5f,0), new Vector3(2.8f,3f,1.2f));
        ShowDisplayPickaxe();
        if (shopModel == null)
        {
        for (int i = 0; i < 12; i++)
        {
            float x = -1.35f + (i + .5f) * .225f;
            Beam(new Vector3(x,2.65f,-.52f), new Vector3(x,3.08f,0), .23f,.09f,LightWood);
            Beam(new Vector3(x,3.08f,0), new Vector3(x,2.65f,.52f), .23f,.09f,LightWood);
        }
        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * 1.1f;
            Beam(new Vector3(x,0,-.38f),new Vector3(x,2.78f,-.38f),.14f,.14f,Wood);
            Beam(new Vector3(x,0,.38f),new Vector3(x,2.78f,.38f),.14f,.14f,Wood);
            Beam(new Vector3(x,0,-.45f),new Vector3(x,2.7f,.45f),.13f,.13f,Wood);
            Beam(new Vector3(x,0,.45f),new Vector3(x,2.7f,-.45f),.13f,.13f,Wood);
        }
        Box(new Vector3(0,.48f,0),new Vector3(2.1f,.96f,.78f),Wood);
        Box(new Vector3(0,1,0),new Vector3(2.35f,.12f,.94f),LightWood);
        Box(new Vector3(0,.48f,-.405f),new Vector3(1.9f,.64f,.05f),DarkWood);
        }
        var sign = new GameObject("Shop Sign");
        sign.transform.SetParent(transform,false);
        sign.transform.localPosition = new Vector3(0,.68f,-.45f);
        sign.transform.localRotation = Quaternion.Euler(0,180,0);
        label = sign.AddComponent<TextMesh>();
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.characterSize = .07f;
        label.fontSize = 48;
        label.color = Color.white;
        var tagObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
        tagObject.name = "Pull Price Tag";
        tagObject.transform.SetParent(transform,false);
        tagObject.transform.localPosition = new Vector3(.65f,1.22f,-.53f);
        tagObject.transform.localScale = new Vector3(.22f,.27f,.035f);
        Destroy(tagObject.GetComponent<Collider>());
        purchaseTag = tagObject.transform;
        Refresh();
    }

    private void ShowDisplayPickaxe()
    {
        var display = new GameObject("Display Pickaxe");
        display.transform.SetParent(transform,false);
        display.transform.localPosition = new Vector3(-.2f,1.15f,0);
        display.transform.localRotation = Quaternion.Euler(0,0,90);
        foreach (var source in pickaxe.GetComponentsInChildren<MeshFilter>(true))
        {
            var renderer = source.GetComponent<MeshRenderer>();
            if (renderer == null || source.sharedMesh == null) continue;
            var part = new GameObject(source.name);
            part.transform.SetParent(display.transform,false);
            part.transform.localPosition = pickaxe.transform.InverseTransformPoint(source.transform.position);
            part.transform.localRotation = Quaternion.Inverse(pickaxe.transform.rotation) * source.transform.rotation;
            part.transform.localScale = Vector3.Scale(source.transform.lossyScale,new Vector3(1f / pickaxe.transform.lossyScale.x,1f / pickaxe.transform.lossyScale.y,1f / pickaxe.transform.lossyScale.z));
            part.AddComponent<MeshFilter>().sharedMesh = source.sharedMesh;
            part.AddComponent<MeshRenderer>().sharedMaterials = renderer.sharedMaterials;
        }
    }

    private void Refresh()
    {
        label.text = "PICKAXE - 25\nCoins: " + PlayerPrefs.GetInt("MiningCoins",100) + "\n" + (Time.time < noticeUntil ? notice : "Grip and pull purchaseTag");
    }

    private bool Hand(XRNode node, out Vector3 position, out bool grip)
    {
        position = Vector3.zero;
        grip = false;
        var device = InputDevices.GetDeviceAtXRNode(node);
        if (!device.isValid || !device.TryGetFeatureValue(CommonUsages.devicePosition,out Vector3 local)) return false;
        if (device.TryGetFeatureValue(CommonUsages.grip, out float analog)) grip = analog >= .6f;
        else device.TryGetFeatureValue(CommonUsages.gripButton,out grip);
        var cam = Camera.main;
        if (cam == null) cam = FindFirstObjectByType<Camera>();
        if (cam == null) return false;
        var origin = cam.transform.parent;
        position = origin != null ? origin.TransformPoint(local) : local;
        return true;
    }

    private void Update()
    {
        if (purchaseTag == null || pickaxe == null) return;
        bool lv = Hand(XRNode.LeftHand,out Vector3 left,out bool lg);
        bool rv = Hand(XRNode.RightHand,out Vector3 right,out bool rg);
        if (!pulling && Time.time >= nextPurchase)
        {
            if (lv && lg && Vector3.Distance(left,purchaseTag.position) < .32f)
            {
                pulling = true;
                leftHand = true;
                pullStart = left;
            }
            else if (rv && rg && Vector3.Distance(right,purchaseTag.position) < .32f)
            {
                pulling = true;
                leftHand = false;
                pullStart = right;
            }
        }
        if (pulling)
        {
            bool valid = leftHand ? lv : rv;
            bool held = leftHand ? lg : rg;
            Vector3 hand = leftHand ? left : right;
            if (!valid || !held)
            {
                pulling = false;
                purchaseTag.localPosition = new Vector3(.65f,1.22f,-.53f);
            }
            else
            {
                purchaseTag.position = hand;
                if (Vector3.Distance(hand,pullStart) >= .3f)
                {
                    int coins = PlayerPrefs.GetInt("MiningCoins",100);
                    if (coins >= Price)
                    {
                        var tool = Instantiate(pickaxe,hand,Quaternion.identity);
                        tool.SetActive(true);
                        PlayerPrefs.SetInt("MiningCoins",coins-Price);
                        PlayerPrefs.Save();
                        notice = "Purchased!";
                    }
                    else notice = "Not enough coins";
                    noticeUntil = Time.time + 2f;
                    pulling = false;
                    purchaseTag.localPosition = new Vector3(.65f,1.22f,-.53f);
                    nextPurchase = Time.time + 1f;
                }
            }
        }
        wasLeft = lg;
        wasRight = rg;
        Refresh();
    }

    public static void Reward(int amount)
    {
        int coins = PlayerPrefs.GetInt("MiningCoins",100);
        PlayerPrefs.SetInt("MiningCoins",coins + amount);
        PlayerPrefs.Save();
    }

    private void Beam(Vector3 a,Vector3 b,float width,float depth,Color color)
    {
        var obj = Box((a+b)*.5f,new Vector3(width,(b-a).magnitude,depth),color);
        obj.transform.localRotation = Quaternion.FromToRotation(Vector3.up,b-a);
    }

    private GameObject Box(Vector3 pos,Vector3 scale,Color color)
    {
        var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.transform.SetParent(transform,false);
        obj.transform.localPosition = pos;
        obj.transform.localScale = scale;
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader != null) obj.GetComponent<Renderer>().material = new Material(shader) { color = color };
        return obj;
    }
}
