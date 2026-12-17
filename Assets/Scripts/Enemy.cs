using UnityEngine;

// Yol noktalarını sırayla takip ederek base'e yürüyen düşman.
[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    [Header("Özellikler")]
    public int maxHealth = 40;
    public float speed = 1.2f;
    public int goldReward = 8;
    public int scoreReward = 10;
    public int baseDamage = 1;

    [Header("Görsel ve ses")]
    public Sprite[] walkFrames;      // Yürüme kareleri
    public float frameTime = 0.2f;
    public Transform healthBar;      // Yeşil can çubuğu
    public GameObject deathEffect;
    public AudioClip deathSound;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Transform[] path;
    private int pathIndex;
    private int health;
    private bool isRemoved;
    private float fullBarWidth;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        health = maxHealth;
        fullBarWidth = healthBar.localScale.x;
    }

    // WaveManager düşmanı oluşturunca hangi yoldan gideceğini söyler.
    public void SetPath(Transform[] newPath)
    {
        path = newPath;
        pathIndex = 0;
    }

    void Update()
    {
        // Kareleri sırayla göstererek yürüme animasyonu yap
        int frame = (int)(Time.time / frameTime) % walkFrames.Length;
        spriteRenderer.sprite = walkFrames[frame];
    }

    // Rigidbody2D hareketi FixedUpdate içinde yapılır.
    void FixedUpdate()
    {
        if (path == null || pathIndex >= path.Length)
        {
            return;
        }

        Vector2 target = path[pathIndex].position;
        Vector2 next = Vector2.MoveTowards(rb.position, target, speed * Time.fixedDeltaTime);

        // Sola yürüyorsa görseli çevir
        if (Mathf.Abs(target.x - rb.position.x) > 0.05f)
        {
            spriteRenderer.flipX = target.x < rb.position.x;
        }

        rb.MovePosition(next);

        // Noktaya vardıysa sıradaki noktaya geç
        if (Vector2.Distance(next, target) < 0.05f)
        {
            pathIndex++;
        }
    }

    // Base'e kalan yol. Birimler en önde olan düşmanı seçmek için kullanır.
    public float RemainingDistance()
    {
        if (path == null || pathIndex >= path.Length)
        {
            return 0f;
        }

        float distance = Vector2.Distance(rb.position, path[pathIndex].position);
        for (int i = pathIndex; i < path.Length - 1; i++)
        {
            distance += Vector2.Distance(path[i].position, path[i + 1].position);
        }
        return distance;
    }

    public void TakeDamage(int damage)
    {
        if (isRemoved)
        {
            return;
        }

        health -= damage;

        // Can çubuğunu kalan can oranında kısalt
        float ratio = Mathf.Clamp01((float)health / maxHealth);
        Vector3 scale = healthBar.localScale;
        scale.x = fullBarWidth * ratio;
        healthBar.localScale = scale;

        if (health <= 0)
        {
            GameManager.Instance.AddGold(goldReward);
            GameManager.Instance.AddScore(scoreReward);
            SoundManager.Instance.Play(deathSound);
            Instantiate(deathEffect, transform.position, Quaternion.identity);
            Remove();
        }
    }

    // Base'e ulaşınca PlayerBase çağırır. Altın ve skor verilmez.
    public void ReachBase()
    {
        if (!isRemoved)
        {
            GameManager.Instance.LoseLife(baseDamage);
            Remove();
        }
    }

    void Remove()
    {
        isRemoved = true;
        Destroy(gameObject);
        WaveManager.Instance.EnemyRemoved();
    }
}
