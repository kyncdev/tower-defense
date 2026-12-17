using UnityEngine;
using UnityEngine.UI;

// Ekrandaki bütün yazıları, butonları ve bitiş panelini günceller.
public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Üst bilgi")]
    public Text livesText;
    public Text goldText;
    public Text scoreText;
    public Text waveText;
    public Text messageText;

    [Header("Butonlar")]
    public Button waveButton;
    public Image[] unitButtonImages;
    public Color normalButtonColor = Color.white;
    public Color selectedButtonColor = Color.yellow;

    [Header("Bitiş paneli")]
    public GameObject endPanel;
    public Text endTitleText;
    public Text endScoreText;

    private float messageTimer;

    void Awake()
    {
        Instance = this;
        endPanel.SetActive(false);
    }

    void Update()
    {
        // Mesajı birkaç saniye sonra sil
        if (messageTimer > 0f)
        {
            messageTimer -= Time.deltaTime;
            if (messageTimer <= 0f)
            {
                messageText.text = "";
            }
        }
    }

    public void UpdateStats(int lives, int gold, int score)
    {
        livesText.text = lives.ToString();
        goldText.text = gold.ToString();
        scoreText.text = "Skor: " + score;
    }

    public void UpdateWave(int current, int total)
    {
        waveText.text = "Dalga: " + current + " / " + total;
    }

    public void ShowMessage(string message)
    {
        messageText.text = message;
        messageTimer = 4f;
    }

    public void SetWaveButton(bool canStart)
    {
        waveButton.interactable = canStart;
    }

    public void HighlightUnitButton(int selected)
    {
        for (int i = 0; i < unitButtonImages.Length; i++)
        {
            unitButtonImages[i].color = i == selected ? selectedButtonColor : normalButtonColor;
        }
    }

    public void ShowEndPanel(bool won, int score)
    {
        endTitleText.text = won ? "KAZANDIN!" : "GAME OVER";
        endScoreText.text = "Skorun: " + score;
        messageText.text = "";
        endPanel.SetActive(true);
    }
}
