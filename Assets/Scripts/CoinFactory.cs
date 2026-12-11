using UnityEngine;

public class CoinFactory : MonoBehaviour
{
    [Header("硬幣 Prefab")]
    public GameObject goldPrefab;
    public GameObject silverPrefab;
    public GameObject copperPrefab;

    [Header("遊戲參數")]
    public float interval = 0.8f;
    public float speed = 4f;

    [Header("掉落機率權重")]
    public float goldRate = 10f;
    public float silverRate = 30f;
    public float copperRate = 60f;

    [Header("遊戲導演")]
    public GameDirector director;

    private float timer = 0f;

    void Update()
    {
        if (director.isGameOver)
            return;

        timer += Time.deltaTime;

        if (timer >= interval)
        {
            timer = 0f;
            SpawnCoin();
        }
    }

    void SpawnCoin()
    {
        // 隨機決定掉落位置
        float x = Random.Range(-8f, 8f);

        Vector3 spawnPos = new Vector3(x, 5.5f, 0f);

        // 隨機決定硬幣種類
        float totalRate = goldRate + silverRate + copperRate;

        if (totalRate <= 0f)
            return;

        float random = Random.Range(0f, totalRate);

        GameObject prefab;

        if (random < goldRate)
        {
            prefab = goldPrefab;
        }
        else if (random < goldRate + silverRate)
        {
            prefab = silverPrefab;
        }
        else
        {
            prefab = copperPrefab;
        }

        // 產生硬幣
        GameObject coin = Instantiate(
            prefab,
            spawnPos,
            prefab.transform.rotation
        );

        // 設定掉落速度
        coin.GetComponent<Coin>().speed = speed;
    }
}