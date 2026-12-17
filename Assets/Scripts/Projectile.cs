using UnityEngine;

// Nişancının oku ve büyücünün ateş topu. Hedefe uçar, çarpınca hasar verir.
[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    public float speed = 9f;
    public float lifeTime = 2f;
    public float splashRadius = 0f;  // 0 ise tek hedef, büyükse alan hasarı
    public GameObject hitEffect;     // Boş bırakılabilir

    private Rigidbody2D rb;
    private Transform target;
    private int damage;
    private bool hasHit;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Ateş eden birim, mermiyi oluşturduktan hemen sonra çağırır.
    public void Launch(Transform newTarget, int newDamage)
    {
        target = newTarget;
        damage = newDamage;
        SetDirection(target.position - transform.position);
        Destroy(gameObject, lifeTime); // Hedefi ıskalarsa sonsuza kadar uçmasın
    }

    void FixedUpdate()
    {
        // Hedef yaşıyorsa takip et, öldüyse düz devam et
        if (target != null)
        {
            SetDirection(target.position - transform.position);
        }
    }

    void SetDirection(Vector2 direction)
    {
        rb.linearVelocity = direction.normalized * speed;

        // Merminin ucunu gittiği yöne çevir
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit || !other.CompareTag("Enemy"))
        {
            return;
        }

        hasHit = true;

        if (splashRadius > 0f)
        {
            // Alan hasarı: çemberin içindeki bütün düşmanlara vur
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, splashRadius);
            foreach (Collider2D hit in hits)
            {
                if (hit.CompareTag("Enemy"))
                {
                    hit.GetComponent<Enemy>().TakeDamage(damage);
                }
            }
        }
        else
        {
            other.GetComponent<Enemy>().TakeDamage(damage);
        }

        if (hitEffect != null)
        {
            Instantiate(hitEffect, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
