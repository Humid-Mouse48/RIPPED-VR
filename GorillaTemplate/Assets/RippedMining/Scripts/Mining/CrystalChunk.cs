using System.Collections;
using UnityEngine;
using Normal.GorillaTemplate;

public sealed class CrystalChunk : MonoBehaviour
{
    [SerializeField] private float idleLifetimeSeconds = 180f;

    private float idleTimer;

    private GrabbableObject grab;
    private void Awake()
    {
        grab = GetComponent<GrabbableObject>();
        idleTimer = idleLifetimeSeconds;
    }

    private void Update()
    {
        if (idleLifetimeSeconds <= 0f || (grab != null && grab.grabberHand != null))
        {
            idleTimer = idleLifetimeSeconds;
            return;
        }

        idleTimer -= Time.deltaTime;
        if (idleTimer <= 0f)
        {
            StartCoroutine(ShrinkAndDestroy());
            idleLifetimeSeconds = 0f;
        }
    }

    private IEnumerator ShrinkAndDestroy()
    {
        Vector3 start = transform.localScale;
        float t = 0f;
        while (t < 1f)
        {
            if ((grab != null && grab.grabberHand != null))
            {
                transform.localScale = start;
                idleLifetimeSeconds = 180f;
                idleTimer = idleLifetimeSeconds;
                yield break;
            }

            t += Time.deltaTime * 2f;
            transform.localScale = Vector3.Lerp(start, Vector3.zero, t);
            yield return null;
        }

        Destroy(gameObject);
    }
}
