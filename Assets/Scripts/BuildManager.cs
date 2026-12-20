using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// Oyuncunun fare ve klavye girdisini okur, birim seçme ve yerleştirmeyi yönetir.
public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance;

    public Unit[] unitPrefabs;        // Sıra: şövalye, nişancı, büyücü, rahip
    public BuildSpot[] spots;         // Sahnedeki 8 yer
    public Transform rangeCircle;     // Menzili gösteren daire
    public AudioClip placeSound;

    private int selectedIndex = -1;   // -1 = seçili birim yok
    private Camera mainCamera;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        mainCamera = Camera.main;
        rangeCircle.gameObject.SetActive(false);
    }

    void Update()
    {
        if (GameManager.Instance.IsGameOver)
        {
            return;
        }

        ReadKeyboard();
        ReadMouse();
    }

    void ReadKeyboard()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        if (keyboard.digit1Key.wasPressedThisFrame) SelectUnit(0);
        if (keyboard.digit2Key.wasPressedThisFrame) SelectUnit(1);
        if (keyboard.digit3Key.wasPressedThisFrame) SelectUnit(2);
        if (keyboard.digit4Key.wasPressedThisFrame) SelectUnit(3);
        if (keyboard.escapeKey.wasPressedThisFrame) ClearSelection();
        if (keyboard.spaceKey.wasPressedThisFrame) WaveManager.Instance.StartNextWave();
    }

    void ReadMouse()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null)
        {
            return;
        }

        // Fare bir butonun üstündeyse haritaya tıklanmış sayma
        bool overUI = EventSystem.current.IsPointerOverGameObject();
        BuildSpot hoveredSpot = overUI ? null : FindSpotUnderMouse(mouse);

        ShowHover(hoveredSpot);

        if (mouse.rightButton.wasPressedThisFrame)
        {
            ClearSelection();
        }

        if (mouse.leftButton.wasPressedThisFrame && hoveredSpot != null )
        {
           if (selectedIndex>=0) TryPlace(hoveredSpot);
           else if (!hoveredSpot.IsEmpty()) TryUpgrade(hoveredSpot.CurrentUnit);
        }
    }

    BuildSpot FindSpotUnderMouse(Mouse mouse)
    {
        // Ekran koordinatını oyun dünyası koordinatına çevir
        Vector2 worldPoint = mainCamera.ScreenToWorldPoint(mouse.position.ReadValue());

        foreach (Collider2D hit in Physics2D.OverlapPointAll(worldPoint))
        {
            BuildSpot spot = hit.GetComponent<BuildSpot>();
            if (spot != null)
            {
                return spot;
            }
        }
        return null;
    }

    // Üstüne gelinen yeri parlatır ve menzil dairesini gösterir.
    void ShowHover(BuildSpot hoveredSpot)
    {
        foreach (BuildSpot spot in spots)
        {
            spot.SetHighlight(spot == hoveredSpot);
        }

        Unit shownUnit = null;
        if (hoveredSpot != null && !hoveredSpot.IsEmpty())
        {
            shownUnit = hoveredSpot.CurrentUnit;
        }
        else if (hoveredSpot != null && selectedIndex >= 0)
        {
            shownUnit = unitPrefabs[selectedIndex];
        }

        rangeCircle.gameObject.SetActive(shownUnit != null);
        if (shownUnit != null)
        {
            rangeCircle.position = hoveredSpot.transform.position;
            rangeCircle.localScale = Vector3.one * shownUnit.range * 2f;
        }
    }

    // Alttaki butonlar ve 1-4 tuşları bunu çağırır.
    public void SelectUnit(int index)
    {
        if (GameManager.Instance.IsGameOver)
        {
            return;
        }

        selectedIndex = index;
        UIManager.Instance.HighlightUnitButton(index);
        UIManager.Instance.ShowMessage(unitPrefabs[index].unitName + " seçildi, boş bir yere tıkla");
    }

    void ClearSelection()
    {
        selectedIndex = -1;
        UIManager.Instance.HighlightUnitButton(-1);
    }

    void TryPlace(BuildSpot spot)
    {
        if (!spot.IsEmpty())
        {
            UIManager.Instance.ShowMessage("Burası dolu!");
            return;
        }

        Unit prefab = unitPrefabs[selectedIndex];
        if (!GameManager.Instance.SpendGold(prefab.cost))
        {
            UIManager.Instance.ShowMessage("Altın yetmiyor!");
            return;
        }

        spot.PlaceUnit(prefab);
        SoundManager.Instance.Play(placeSound);
        UIManager.Instance.ShowMessage(prefab.unitName + " yerleştirildi");
        ClearSelection();
    }
    void TryUpgrade(Unit unit)
    {
        if (!unit.CanUpgrade())
        {
            UIManager.Instance.ShowMessage(unit.unitName + "zaten en üst seviyede");
            return;
        }
        int price = unit.UpgradeCost();
        if (!GameManager.Instance.SpendGold(price))
        {
            UIManager.Instance.ShowMessage("yükseltme için " + price + "altın lazım");
            return;

        }
        unit.Upgrade();
        SoundManager.Instance.Play(placeSound);
        UIManager.Instance.ShowMessage(unit.unitName + " seviye " + unit.level + " oldu!");
    }

    // Haritadaki bütün birimleri döndürür.
    public Unit[] GetPlacedUnits()
    {
        List<Unit> units = new List<Unit>();
        foreach (BuildSpot spot in spots)
        {
            if (!spot.IsEmpty())
            {
                units.Add(spot.CurrentUnit);
            }
        }
        return units.ToArray();
    }
}
