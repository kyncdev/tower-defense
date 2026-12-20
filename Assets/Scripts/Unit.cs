using UnityEngine;

// Birimin türü: yakın dövüş, uzaktan saldırı veya destek.
public enum UnitType
{
    Melee,    // Şövalye
    Ranged,   // Nişancı ve büyücü
    Support   // Rahip
}

// Yerleştirdiğimiz savunma birimi. Menzildeki düşmana kendiliğinden saldırır.
public class Unit : MonoBehaviour
{
    [Header("Özellikler")]
    public string unitName;
    public UnitType type;
    public int cost = 50;
    public float range = 2f;
    public int damage = 10;
    public float attackInterval = 1f;  // İki saldırı arasındaki saniye

    [Header("Sadece rahip")]
    public float speedBonus = 0.4f;    // 0.4 = saldırı hızı yüzde 40 artar
    [Header("Seviye")]
    public int level = 1;
    public int maxLevel = 3;
    [Header("Bağlantılar")]
    public GameObject projectilePrefab;  // Sadece uzaktan saldıranlarda
    public GameObject slashEffect;       // Sadece şövalyede
    public GameObject buffIcon;          // Rahipten güç alınca görünür
    public AudioClip attackSound;

    private float attackTimer;
    private float activeBonus;
    private SpriteRenderer spriteRenderer;
    private Vector3 normalScale;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        normalScale = transform.localScale;
        RefreshAllBonuses(); // Yeni birim gelince rahip bonuslarını hesapla
    }

    void Update()
    {
        // Saldırı sonrası büyüyen görseli yavaşça eski boyutuna döndür
        transform.localScale = Vector3.Lerp(transform.localScale, normalScale, 10f * Time.deltaTime);

        if (type == UnitType.Support)
        {
            return; // Rahip saldırmaz
        }

        // Bonus varsa sayaç daha hızlı dolar
        attackTimer += Time.deltaTime * (1f + activeBonus);

        if (attackTimer >= attackInterval)
        {
            Enemy target = FindTarget();
            if (target != null)
            {
                Attack(target);
                attackTimer = 0f;
            }
        }
    }

    // Menzildeki düşmanlardan base'e en yakın olanı bulur.
    Enemy FindTarget()
    {
        Enemy best = null;
        float shortest = Mathf.Infinity;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range);
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                Enemy enemy = hit.GetComponent<Enemy>();
                float remaining = enemy.RemainingDistance();
                if (remaining < shortest)
                {
                    shortest = remaining;
                    best = enemy;
                }
            }
        }
        return best;
    }

    void Attack(Enemy target)
    {
        spriteRenderer.flipX = target.transform.position.x < transform.position.x;
        transform.localScale = normalScale * 1.15f;
        SoundManager.Instance.Play(attackSound);

        if (type == UnitType.Melee)
        {
            Instantiate(slashEffect, target.transform.position, Quaternion.identity);
            target.TakeDamage(damage);
        }
        else
        {
            GameObject bullet = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            bullet.GetComponent<Projectile>().Launch(target.transform, damage);
        }
    }

    // Sahnedeki her birim için yakınında rahip var mı diye bakar.
    static void RefreshAllBonuses()
    {
        Unit[] units = BuildManager.Instance.GetPlacedUnits();
        foreach (Unit unit in units)
        {
            unit.activeBonus = 0f;

            foreach (Unit other in units)
            {
                bool isPriest = other.type == UnitType.Support && other != unit;
                float distance = Vector2.Distance(unit.transform.position, other.transform.position);

                // Birden fazla rahip varsa bonuslar toplanmaz, en yükseği geçerli
                if (isPriest && distance <= other.range)
                {
                    unit.activeBonus = Mathf.Max(unit.activeBonus, other.speedBonus);
                }
            }

            unit.buffIcon.SetActive(unit.activeBonus > 0f && unit.type != UnitType.Support);
        }
    }
    public bool CanUpgrade()
    {
        return level < maxLevel;
    }
    public int UpgradeCost()
    {
        return cost * level;
    }
    
    public void Upgrade()
    {
        level++;
        damage =Mathf.RoundToInt(damage * 1.5f);
        range += 0.3f;
        speedBonus += 0.15f;
        normalScale *= 1.1f;
        RefreshAllBonuses();
    }

}
