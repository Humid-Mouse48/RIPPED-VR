using UnityEngine;
using UnityEngine.XR;

public sealed class MiningShop : MonoBehaviour
{
    private const int Price = 25;
    private GameObject pickaxe;
    private TextMesh label;
    private float nextPurchase;
    private bool pressed;
    private static readonly Color Wood = new Color(.48f,.27f,.12f);
    private static readonly Color LightWood = new Color(.85f,.58f,.32f);
    private static readonly Color DarkWood = new Color(.32f,.17f,.08f);

    public void Initialize(GameObject template)
    {
        pickaxe = template;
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
        Refresh();
    }

    private void Refresh()
    {
        label.text = "PICKAXE - 25\nCoins: " + PlayerPrefs.GetInt("MiningCoins",100) + "\nPress A to buy";
    }

    private void Update()
    {
        Refresh();
        var cam = Camera.main;
        if (cam == null || pickaxe == null) return;
        var device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        bool down = device.TryGetFeatureValue(CommonUsages.primaryButton,out bool value) && value;
        if (down && !pressed && Time.time >= nextPurchase && Vector3.Distance(cam.transform.position,transform.position + Vector3.up) < 2.5f)
        {
            int coins = PlayerPrefs.GetInt("MiningCoins",100);
            if (coins >= Price)
            {
                PlayerPrefs.SetInt("MiningCoins",coins-Price);
                PlayerPrefs.Save();
                var tool = Instantiate(pickaxe,transform.TransformPoint(new Vector3(0,1.25f,-.6f)),transform.rotation);
                tool.SetActive(true);
                nextPurchase = Time.time + 1f;
                Refresh();
            }
            else label.text = "Not enough coins\nNeed 25";
        }
        pressed = down;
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
