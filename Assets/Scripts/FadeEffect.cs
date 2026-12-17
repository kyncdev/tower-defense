using UnityEngine;

// Patlama ve kılıç izi gibi kısa efektler: büyür, saydamlaşır ve yok olur.
public class FadeEffect : MonoBehaviour
{
    public float duration = 0.35f;
    public float growAmount = 0.5f;

    private SpriteRenderer spriteRenderer;
    private Vector3 startScale;
    private float timer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        startScale = transform.localScale;
    }

    void Update()
    {
        timer += Time.deltaTime;
        float progress = timer / duration;

        transform.localScale = startScale * (1f + growAmount * progress);

        Color color = spriteRenderer.color;
        color.a = 1f - progress;
        spriteRenderer.color = color;

        if (progress >= 1f)
        {
            Destroy(gameObject);
        }
    }
}
