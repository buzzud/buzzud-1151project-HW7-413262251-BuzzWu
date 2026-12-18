using UnityEngine;

public class CoinController : MonoBehaviour
{
    public int coinValue = 10;
    public float fallSpeed = 4f;
    public float destroyY = -6f;
    public float hitDistance = 0.8f;

    private GameObject player;

    void Start()
    {
        player = GameObject.Find("player");
    }

    void Update()
    {
        // 遊戲結束後停止
        if (Time.timeScale == 0f)
            return;

        // 硬幣向下掉落
        transform.position +=
            Vector3.down * fallSpeed * Time.deltaTime;

        // 超出畫面後銷毀
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
            return;
        }

        if (player == null)
            return;

        // 計算硬幣與角色之間的距離
        Vector2 p1 = transform.position;
        Vector2 p2 = player.transform.position;

        float distance = Vector2.Distance(p1, p2);

        // 碰撞偵測
        if (distance < hitDistance)
        {
            PlayerController pc =
                player.GetComponent<PlayerController>();

            if (pc != null)
            {
                // 增加金額
                pc.AddMoney(coinValue);

                // 顯示浮動金額特效
                CoinPopup.Show(transform.position, coinValue);

                // 銷毀硬幣
                Destroy(gameObject);
            }
        }
    }
}
