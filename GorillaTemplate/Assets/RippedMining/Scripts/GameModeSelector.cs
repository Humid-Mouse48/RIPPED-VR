using UnityEngine;
using Normal.Utility;
using GorillaLocomotion;

public sealed class GameModeSelector : MonoBehaviour
{
    private static readonly string[] Names = { "PVP", "BE THE MONSTER", "ADVENTURE (CLASSIC)" };
    private static readonly string[] Groups = { "ripped-pvp", "ripped-monster", "ripped-adventure" };
    private readonly bool[] left = new bool[3];
    private readonly bool[] right = new bool[3];
    private readonly Vector3[] positions = new Vector3[3];
    private RoomConnector connector;
    private TextMesh status;
    private float nextJoin;
    private int selected = 2;

    private void Start()
    {
        connector = FindFirstObjectByType<RoomConnector>();
        var root = new GameObject("Game Modes");
        root.transform.SetParent(transform, false);
        root.transform.localPosition = new Vector3(0, 0, 6);
        for (int i = 0; i < 3; i++)
        {
            positions[i] = new Vector3((i - 1) * 1.35f, 1.25f, 0);
            var button = GameObject.CreatePrimitive(PrimitiveType.Cube);
            button.name = Names[i];
            button.transform.SetParent(root.transform, false);
            button.transform.localPosition = positions[i];
            button.transform.localScale = new Vector3(1.2f, .32f, .22f);
            var renderer = button.GetComponent<Renderer>();
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader != null) renderer.material = new Material(shader) { color = i == 0 ? new Color(.8f,.18f,.16f) : i == 1 ? new Color(.55f,.2f,.8f) : new Color(.1f,.65f,.4f) };
            var label = new GameObject("Label").AddComponent<TextMesh>();
            label.transform.SetParent(root.transform, false);
            label.transform.localPosition = positions[i] + new Vector3(0, .26f, -.15f);
            label.transform.localRotation = Quaternion.identity;
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.characterSize = .055f;
            label.fontSize = 48;
            label.text = Names[i];
        }
        status = new GameObject("Mode Status").AddComponent<TextMesh>();
        status.transform.SetParent(root.transform, false);
        status.transform.localPosition = new Vector3(0, 1.85f, -.15f);
        status.anchor = TextAnchor.MiddleCenter;
        status.alignment = TextAlignment.Center;
        status.characterSize = .06f;
        status.fontSize = 48;
        status.text = "Touch a mode to join";
    }

    private void Update()
    {
        var player = Player.Instance;
        if (player == null || connector == null || status == null) return;
        var root = transform.Find("Game Modes");
        if (root == null) return;
        for (int i = 0; i < 3; i++)
        {
            var center = root.TransformPoint(positions[i]);
            bool l = player.leftHandFollower != null && Vector3.Distance(player.leftHandFollower.position, center) < .48f;
            bool r = player.rightHandFollower != null && Vector3.Distance(player.rightHandFollower.position, center) < .48f;
            if ((l && !left[i] || r && !right[i]) && Time.time >= nextJoin)
            {
                selected = i;
                nextJoin = Time.time + 3f;
                status.text = "Joining " + Names[i];
                connector.quickmatchGroupName = Groups[i];
                connector.Quickmatch();
            }
            left[i] = l;
            right[i] = r;
        }
    }
}
