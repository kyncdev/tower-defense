using System.Collections;
using UnityEngine;

// Bir dalgada hangi düşmandan kaç tane geleceği. Inspector'dan değiştirilebilir.
[System.Serializable]
public class Wave
{
    public int goblinCount;
    public int wolfCount;
    public int ogreCount;
    public int openPathCount = 1;     // Bu dalgada kaç yol açık (1-3)
    public float spawnInterval = 1f;  // İki düşman arasındaki saniye
}

// Bir yolun noktaları: doğma yeri, kavşak, base.
[System.Serializable]
public class EnemyPath
{
    public Transform[] points;
}

// Dalgaları başlatır, düşmanları oluşturur, dalganın bittiğini anlar.
public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance;

    public Wave[] waves;
    public EnemyPath[] paths;         // Sıra: sol, üst, sağ
    public Enemy goblinPrefab;
    public Enemy wolfPrefab;
    public Enemy ogrePrefab;
    public int waveBonusGold = 30;
    public AudioClip waveStartSound;

    private int currentWave = 0;      // Sıradaki dalganın numarası (0'dan başlar)
    private int enemiesLeft = 0;      // Bu dalgada henüz yok olmamış düşman sayısı
    private bool isWaveActive = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UIManager.Instance.UpdateWave(0, waves.Length);
        UIManager.Instance.SetWaveButton(true);
        UIManager.Instance.ShowMessage("Birim seç, yerleştir, sonra dalgayı başlat");
    }

    // "Dalgayı Başlat" butonu ve Space tuşu bunu çağırır.
    public void StartNextWave()
    {
        if (isWaveActive || GameManager.Instance.IsGameOver)
        {
            return;
        }

        isWaveActive = true;
        Wave wave = waves[currentWave];
        enemiesLeft = wave.goblinCount + wave.wolfCount + wave.ogreCount;

        UIManager.Instance.UpdateWave(currentWave + 1, waves.Length);
        UIManager.Instance.SetWaveButton(false);
        UIManager.Instance.ShowMessage("Dalga " + (currentWave + 1) + " geliyor!");
        SoundManager.Instance.Play(waveStartSound);

        StartCoroutine(SpawnWave(wave));
    }

    // Coroutine: düşmanları aralarda bekleyerek tek tek oluşturur.
    IEnumerator SpawnWave(Wave wave)
    {
        int goblins = wave.goblinCount;
        int wolves = wave.wolfCount;
        int ogres = wave.ogreCount;
        int spawned = 0;

        while (goblins + wolves + ogres > 0)
        {
            // Türleri karışık gelsin diye sırayla birer tane oluştur
            if (goblins > 0)
            {
                goblins--;
                SpawnEnemy(goblinPrefab, spawned++ % wave.openPathCount);
                yield return new WaitForSeconds(wave.spawnInterval);
            }
            if (wolves > 0)
            {
                wolves--;
                SpawnEnemy(wolfPrefab, spawned++ % wave.openPathCount);
                yield return new WaitForSeconds(wave.spawnInterval);
            }
            if (ogres > 0)
            {
                ogres--;
                SpawnEnemy(ogrePrefab, spawned++ % wave.openPathCount);
                yield return new WaitForSeconds(wave.spawnInterval);
            }
        }
    }

    void SpawnEnemy(Enemy prefab, int pathNumber)
    {
        Transform[] points = paths[pathNumber].points;
        Enemy enemy = Instantiate(prefab, points[0].position, Quaternion.identity);
        enemy.SetPath(points);
    }

    // Düşman ölünce veya base'e ulaşınca Enemy scripti çağırır.
    public void EnemyRemoved()
    {
        enemiesLeft--;

        if (enemiesLeft > 0 || GameManager.Instance.IsGameOver)
        {
            return;
        }

        // Dalga bitti
        isWaveActive = false;
        currentWave++;

        if (currentWave >= waves.Length)
        {
            GameManager.Instance.WinGame();
        }
        else
        {
            GameManager.Instance.AddGold(waveBonusGold);
            UIManager.Instance.SetWaveButton(true);
            UIManager.Instance.ShowMessage("Dalga temizlendi! +" + waveBonusGold + " altın");
        }
    }
}
