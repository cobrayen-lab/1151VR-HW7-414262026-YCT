using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
    [Header("UI 文字")]
    public TMP_Text moneyText;
    public TMP_Text timerText;
    public TMP_Text gameOverText;

    [Header("遊戲設定")]
    public float timer = 60f;

    private int money = 0;

    public bool isGameOver = false;

    void Start()
    {
        Time.timeScale = 1f;

        money = 0;
        isGameOver = false;

        gameOverText.gameObject.SetActive(false);

        UpdateUI();
    }

    void Update()
    {
        if (isGameOver)
            return;

        // 倒數計時
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            timer = 0f;
            GameOver();
        }

        UpdateUI();
    }

    // 接收角色通知並增加金錢
    public void AddMoney(int amount)
    {
        if (isGameOver)
            return;

        money += amount;

        UpdateUI();
    }

    // 更新畫面
    void UpdateUI()
    {
        moneyText.text = "Money: " + money;

        timerText.text = "Time: " +
            Mathf.CeilToInt(timer);
    }

    // 遊戲結束
    void GameOver()
    {
        isGameOver = true;

        gameOverText.gameObject.SetActive(true);

        gameOverText.text =
            "GAME OVER\nMoney: " + money;

        // 停止遊戲
        Time.timeScale = 0f;
    }
}