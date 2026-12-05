using UnityEngine;

public class JumpBreakBlock : MonoBehaviour
{
    [Tooltip("Minimum vertical speed required to break the block from above or below.")]
    [SerializeField] private float minBreakImpactSpeed = 5f;

    [Tooltip("Optional particle prefab or broken pieces prefab to spawn.")]
    [SerializeField] private GameObject breakEffectPrefab;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        bool hitTopOrBottom = false;
        foreach (ContactPoint2D contact in collision.contacts)
        {
            // < -0.5f means player landed on top
            // > 0.5f means player hit from below
            if (contact.normal.y < -0.5f || contact.normal.y > 0.5f)
            {
                hitTopOrBottom = true;
                break;
            }
        }

        if (!hitTopOrBottom) return;

        // Use Mathf.Abs so both downward falls and upward jumps register as positive speed
        float impactSpeed = Mathf.Abs(collision.relativeVelocity.y);

        if (impactSpeed >= minBreakImpactSpeed)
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

        Destroy(gameObject);
    }
}