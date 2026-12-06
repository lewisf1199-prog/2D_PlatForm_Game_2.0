using UnityEngine;

public class JumpBreakBlock : MonoBehaviour
{
    [Tooltip("Minimum vertical speed required to break the block. Set to 0 to break on any jump/landing.")]
    [SerializeField] private float minBreakImpactSpeed = 0.5f;

    [Tooltip("Optional particle prefab or broken pieces prefab to spawn.")]
    [SerializeField] private GameObject breakEffectPrefab;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject hitObject = collision.collider.attachedRigidbody != null
            ? collision.collider.attachedRigidbody.gameObject
            : collision.gameObject;

        if (!hitObject.CompareTag("Player")) return;

        bool hitTopOrBottom = false;
        foreach (ContactPoint2D contact in collision.contacts)
        {
            // < -0.5f = player landed on top | > 0.5f = player hit from below
            if (contact.normal.y < -0.5f || contact.normal.y > 0.5f)
            {
                hitTopOrBottom = true;
                break;
            }
        }

        if (!hitTopOrBottom) return;

        if (Mathf.Abs(collision.relativeVelocity.y) >= minBreakImpactSpeed)
        {
            BreakBlock();
        }
    }

    private void BreakBlock()
    {
        if (breakEffectPrefab != null)
        {
            Instantiate(breakEffectPrefab, transform.position, Quaternion.identity);
        }

        if (transform.parent != null && transform.parent.name == "Breakable Block")
        {
            Destroy(transform.parent.gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}