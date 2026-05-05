using UnityEngine;

public class FallingFurnitureDamage : MonoBehaviour
{
    public int damage = 1;
    public float minImpactSpeed = 2f;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if (rb != null && rb.linearVelocity.magnitude >= minImpactSpeed)
        {
            PlayerHealth ph = collision.gameObject.GetComponent<PlayerHealth>();

            if (ph != null)
                ph.TakeDamage(damage);
        }
    }
}
