using UnityEngine;

// Birim konulabilen yer. Haritada 4 köşede 2'şer tane, toplam 8 tane var.
public class BuildSpot : MonoBehaviour
{
    public Color normalColor = Color.white;
    public Color hoverColor = new Color(1f, 0.95f, 0.5f);

    public Unit CurrentUnit { get; private set; }

    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public bool IsEmpty()
    {
        return CurrentUnit == null;
    }

    public void PlaceUnit(Unit unitPrefab)
    {
        CurrentUnit = Instantiate(unitPrefab, transform.position, Quaternion.identity);
    }

    public void SetHighlight(bool isOn)
    {
        spriteRenderer.color = isOn ? hoverColor : normalColor;
    }
}
