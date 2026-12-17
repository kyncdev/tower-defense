using UnityEngine;
using UnityEngine.SceneManagement;

// Oyunun genel durumunu tutar: can, altın, skor, kazanma ve kaybetme.
public class GameManager : MonoBehaviour
{
    // Diğer scriptler GameManager.Instance yazarak buraya ulaşır.
    public static GameManager Instance;

    [Header("Başlangıç değerleri")]
    public int lives = 15;
    public int gold = 130;
    public int score = 0;

    [Header("Bitiş sesleri")]
    public AudioClip winSound;
    public AudioClip loseSound;
    public AudioClip baseHitSound;

    public bool IsGameOver { get; private set; }

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f; // Yeniden başlatınca oyun durmuş kalmasın
    }

    void Start()
    {
        UIManager.Instance.UpdateStats(lives, gold, score);
    }

    public void AddGold(int amount)
    {
        gold += amount;
        UIManager.Instance.UpdateStats(lives, gold, score);
    }

    // Altın yetiyorsa harcar ve true döndürür, yetmiyorsa false döndürür.
    public bool SpendGold(int amount)
    {
        if (gold < amount)
        {
            return false;
        }

        gold -= amount;
        UIManager.Instance.UpdateStats(lives, gold, score);
        return true;
    }

    public void AddScore(int amount)
    {
        score += amount;
        UIManager.Instance.UpdateStats(lives, gold, score);
    }

    public void LoseLife(int amount)
    {
        if (IsGameOver)
        {
            return;
        }

        lives = Mathf.Max(0, lives - amount);
        SoundManager.Instance.Play(baseHitSound);
        UIManager.Instance.UpdateStats(lives, gold, score);

        if (lives == 0)
        {
            EndGame(false);
        }
    }

    public void WinGame()
    {
        if (!IsGameOver)
        {
            EndGame(true);
        }
    }

    void EndGame(bool won)
    {
        IsGameOver = true;
        Time.timeScale = 0f; // Oyunu dondur
        SoundManager.Instance.Play(won ? winSound : loseSound);
        UIManager.Instance.ShowEndPanel(won, score);
    }

    // "Yeniden Başlat" butonu bunu çağırır.
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
