using UnityEngine;
using Normal.GorillaTemplate;
using Normal.Realtime;

public sealed class RippedMiningArea : MonoBehaviour
{
    private Transform templates;
    private GameObject chunk;
    private GameObject rock;
    private GameObject pick;

    private static void Set(object obj, string field, object value)
    {
        var f = obj.GetType().GetField(field, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (f != null) f.SetValue(obj, value);
    }

    private static void MakeGrabbable(GameObject obj, Rigidbody body, Vector3? anchorPosition = null)
    {
        obj.AddComponent<RealtimeView>();
        obj.AddComponent<RealtimeTransform>();
        var grab = obj.AddComponent<GrabbableObject>();
        typeof(GrabbableObject).GetField("_rigidbody", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(grab, body);
        if (anchorPosition.HasValue)
        {
            var anchor = new GameObject("Grab Anchor").transform;
            anchor.SetParent(obj.transform, false);
            anchor.localPosition = anchorPosition.Value;
            typeof(GrabbableObject).GetField("_grabAnchor", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(grab, anchor);
        }
    }

    private GameObject Root(string name)
    {
        var go = new GameObject(name);
        go.transform.SetParent(templates, false);
        return go;
    }

    private GameObject Shape(Transform parent, PrimitiveType type, Vector3 pos, Vector3 scale, Color color)
    {
        var go = GameObject.CreatePrimitive(type);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader != null) go.GetComponent<Renderer>().material = new Material(shader) { color = color };
        return go;
    }

    public static GameObject Model(Transform parent, string name, Vector3 center, Vector3 size)
    {
        var prefab = Resources.Load<GameObject>("RippedModels/" + name);
        if (prefab == null) return null;
        var wrapper = new GameObject(name + " Model");
        wrapper.transform.SetParent(parent, false);
        var instance = Instantiate(prefab, wrapper.transform, false);
        var renderers = instance.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) { Destroy(wrapper); return null; }
        Bounds bounds = renderers[0].bounds;
        foreach (var r in renderers) bounds.Encapsulate(r.bounds);
        Vector3 localCenter = wrapper.transform.InverseTransformPoint(bounds.center);
        Vector3 ext = bounds.size;
        float scale = Mathf.Min(size.x / Mathf.Max(ext.x, .001f), size.y / Mathf.Max(ext.y, .001f), size.z / Mathf.Max(ext.z, .001f));
        wrapper.transform.localScale = Vector3.one * scale;
        wrapper.transform.localPosition = center - localCenter * scale;
        return wrapper;
    }

    private void Start()
    {
        templates = new GameObject("Mining Templates").transform;
        templates.SetParent(transform, false);
        templates.gameObject.SetActive(false);
        chunk = Root("Crystal Chunk");
        var crystal = Model(chunk.transform, "crystal", Vector3.zero, new Vector3(.16f,.25f,.16f));
        if (crystal == null)
        {
            crystal = Shape(chunk.transform, PrimitiveType.Cube, Vector3.zero, new Vector3(.12f,.24f,.12f), new Color(.25f,.8f,1f));
            crystal.transform.localRotation = Quaternion.Euler(15,25,35);
        }
        else
        {
            var collider = chunk.AddComponent<BoxCollider>();
            collider.size = new Vector3(.14f,.22f,.14f);
        }
        var chunkBody = chunk.AddComponent<Rigidbody>();
        chunkBody.mass = .15f;
        MakeGrabbable(chunk, chunkBody);
        chunk.AddComponent<CrystalChunk>();
        rock = Root("Mining Rock");
        var visual = Model(rock.transform, "rock", new Vector3(0,.4f,0), new Vector3(1.5f,1.1f,1.4f));
        if (visual == null)
            visual = Shape(rock.transform, PrimitiveType.Sphere, new Vector3(0,.4f,0), new Vector3(1.5f,1.1f,1.4f), new Color(.27f,.29f,.34f));
        else
        {
            var collider = rock.AddComponent<SphereCollider>();
            collider.center = new Vector3(0,.4f,0);
            collider.radius = .65f;
        }
        var mine = rock.AddComponent<MineableRock>();
        Set(mine, "visualRoot", visual.transform);
        Set(mine, "sizeMultiplier", 1f);
        Set(mine, "chunkSizeMultiplier", 1f);
        Set(mine, "chunkPrefab", chunk);
        pick = Root("Pickaxe");
        var pickModel = Model(pick.transform, "pickaxe", Vector3.zero, new Vector3(.65f,.9f,.3f));
        if (pickModel == null)
        {
            Shape(pick.transform, PrimitiveType.Cylinder, Vector3.zero, new Vector3(.055f,.42f,.055f), new Color(.42f,.24f,.1f));
            Shape(pick.transform, PrimitiveType.Cube, new Vector3(0,.37f,0), new Vector3(.48f,.1f,.12f), new Color(.5f,.57f,.65f));
        }
        else
        {
            var collider = pick.AddComponent<BoxCollider>();
            collider.size = new Vector3(.55f,.85f,.12f);
        }
        var tip = new GameObject("Hit Point").transform;
        tip.SetParent(pick.transform, false);
        tip.localPosition = new Vector3(.23f,.37f,0);
        var pickBody = pick.AddComponent<Rigidbody>();
        pickBody.mass = .8f;
        MakeGrabbable(pick, pickBody, new Vector3(0, -.2f, 0));
        var p = pick.AddComponent<Pickaxe>();
        Set(p, "hitPoints", new Transform[] { tip });
        Vector3[] positions = { new Vector3(-4,0,3.5f), new Vector3(-7,0,2), new Vector3(-8,0,-2), new Vector3(-6.5f,0,7) };
        foreach (var pos in positions)
        {
            var world = transform.TransformPoint(pos);
            var instance = Instantiate(rock, world, transform.rotation);
            instance.SetActive(true);
            var spawn = new GameObject("Rock Respawn");
            spawn.transform.SetParent(transform, true);
            spawn.transform.position = world;
            spawn.transform.rotation = transform.rotation;
            var respawn = spawn.AddComponent<RockSpawnPoint>();
            Set(respawn, "rockPrefab", rock);
            Set(respawn, "currentRock", instance.GetComponent<MineableRock>());
        }
        var shop = new GameObject("Pickaxe Shop");
        shop.transform.SetParent(transform, false);
        shop.transform.localPosition = new Vector3(0,0,4);
        shop.AddComponent<MiningShop>().Initialize(pick);
    }
}
