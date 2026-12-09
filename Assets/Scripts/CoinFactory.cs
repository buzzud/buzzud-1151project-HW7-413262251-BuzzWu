
using UnityEngine;

public class CoinFactory : MonoBehaviour
{
    [Header("三種硬幣 Prefab")]
    public GameObject goldCoin;
    public GameObject silverCoin;
    public GameObject copperCoin;

    [Header("掉落設定")]
    public float interval = 1f; // 每隔幾秒產生
    public float speed = 4f;    // 掉落速度

    public float minX = -7.5f;  // 最左邊
    public float maxX = 7.5f;   // 最右邊
    public float spawnY = 6f;   // 畫面上方

    [Header("出現機率（權重）")]
    public float goldRate = 10f;
    public float silverRate = 30f;
    public float copperRate = 60f;

    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        // 到達產生間隔
        if (timer >= Mathf.Max(0.05f, interval))
        {
            timer = 0f;
            CreateCoin();
        }
    }

    void CreateCoin()
    {
        // 計算三種硬幣的總權重
        float gold = Mathf.Max(0f, goldRate);
        float silver = Mathf.Max(0f, silverRate);
        float copper = Mathf.Max(0f, copperRate);

        float total = gold + silver + copper;

        if (total <= 0f)
            return;

        // 隨機選擇金幣種類
        float randomValue = Random.Range(0f, total);

        GameObject selectedCoin;

        if (randomValue < gold)
        {
            selectedCoin = goldCoin;
        }
        else if (randomValue < gold + silver)
        {
            selectedCoin = silverCoin;
        }
        else
        {
            selectedCoin = copperCoin;
        }

        if (selectedCoin == null)
            return;

        // 隨機產生左右位置
        float randomX = Random.Range(minX, maxX);

        Vector3 spawnPosition = new Vector3(
            randomX,
            spawnY,
            0f
        );

        // 產生新的硬幣，保持 Prefab 原本的旋轉角度
        GameObject newCoin = Instantiate(
            selectedCoin,
            spawnPosition,
            selectedCoin.transform.rotation
        );

        // 設定這枚硬幣的掉落速度
        CoinController coinScript =
            newCoin.GetComponent<CoinController>();

        if (coinScript != null)
        {
            coinScript.fallSpeed = speed;
        }
    }
}
