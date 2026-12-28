using UnityEngine;

public sealed class RockSpawnPoint : MonoBehaviour
{
    [SerializeField] private GameObject rockPrefab;
    [SerializeField] private MineableRock currentRock;
    [SerializeField] private float respawnSeconds = 20f;
    private float nextSpawn;

    private void Update()
    {
        if (rockPrefab == null || currentRock != null) return;
        if (nextSpawn == 0f) nextSpawn = Time.time + respawnSeconds;
        if (Time.time < nextSpawn) return;
        var rock = Instantiate(rockPrefab,transform.position,transform.rotation);
        rock.SetActive(true);
        currentRock = rock.GetComponent<MineableRock>();
        nextSpawn = 0f;
    }
}
