using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Bullet Settings")]
    [SerializeField] private float speed = 15f;
    [SerializeField] private int damage = 10;
    [SerializeField] private float lifetime = 5f;
    [SerializeField] private float knockbackForce = 10f;

    private bool isPiercing = false;
    private Rigidbody2D rb;

    private void Start()
    {
        
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.up * speed;

        Destroy(gameObject, lifetime);
    }

 

    public void SetPiercing(bool value)
    {
        isPiercing = value;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Bullet hit: " + other.name + " tag: " + other.tag);

        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
            EnemyAI enemyAI = other.GetComponent<EnemyAI>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }

            if (enemyAI != null)
            {
                Vector2 knockbackDir = (other.transform.position -
                                       transform.position).normalized;
                enemyAI.ApplyKnockback(knockbackDir, knockbackForce);
            }

            if (!isPiercing)
            {
                Destroy(gameObject);
            }
        }
       
        else if (other.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}