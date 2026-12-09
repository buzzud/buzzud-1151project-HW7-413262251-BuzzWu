using UnityEngine;

public class CoinController : MonoBehaviour
{
    public int coinValue = 10;
    public float fallSpeed = 4f;
    public float destroyY = -6f;

    // 碰撞判定距離
    public float hitDistance = 0.6f;

    private GameObject player;

    void Start()
    {
        player = GameObject.Find("player");
    }

    void Update()
    {
        // 金幣往下掉落
        transform.position +=
            Vector3.down * fallSpeed * Time.deltaTime;

        // 掉出畫面後刪除
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
            return;
        }

        if (player == null)
            return;

        // 取得金幣與人物的 XY 座標
        Vector2 p1 = transform.position;
        Vector2 p2 = player.transform.position;

        // 計算兩個物件之間的距離
        float distance = Vector2.Distance(p1, p2);

        // 判斷是否接到金幣
        if (distance < hitDistance)
        {
            PlayerController pc =
                player.GetComponent<PlayerController>();

            if (pc != null)
            {
                pc.AddMoney(coinValue);
            }

            Destroy(gameObject);
        }
    }
}