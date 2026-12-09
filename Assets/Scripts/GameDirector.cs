using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
    // UI 文字
    public TMP_Text moneyText;
    public TMP_Text timerText;

    // 遊戲時間
    public float gameTime = 60f;

    // 目前金額
    public int money = 0;

    private float timeLeft;

    public bool gameOver = false;

    void Start()
    {
        Time.timeScale = 1f;

        money = 0;
        timeLeft = gameTime;
        gameOver = false;

        UpdateUI();
    }

    void Update()
    {
        if (gameOver)
            return;

        // 倒數計時
        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            EndGame();
            return;
        }

        UpdateUI();
    }

    // 接收角色通知，增加金錢
    public void AddMoney(int amount)
    {
        if (gameOver)
            return;

        money += amount;

        UpdateUI();
    }

    // 更新金錢與時間
    void UpdateUI()
    {
        if (moneyText != null)
        {
            moneyText.text = "Money: $" + money;
        }

        if (timerText != null)
        {
            timerText.text = "Timer: " +
                Mathf.CeilToInt(timeLeft);
        }
    }

    // 遊戲結束
    void EndGame()
    {
        gameOver = true;

        if (timerText != null)
        {
            timerText.text = "Game Over!";
        }

        Debug.Log("Final Money: $" + money);

        Time.timeScale = 0f;
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}