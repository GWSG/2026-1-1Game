using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
    GameObject timerText;      // 名稱：Time
    GameObject pointText;      // 名稱：Prize
    GameObject hpText;         // 名稱：HP
    GameObject gameOverText;   // 名稱：GameOver
    GameObject ggText;         // 名稱：GG

    float time = 0.0f;         // 從 0 秒開始往上
    int point = 0;             // Prize：0 ~ 10
    int hp = 100;              // HP：100 開始

    bool isGameOver = false;   // 遊戲是否結束

    // 給 PrizeController 呼叫：Prize +1（最多 10）
    public void AddPoint()
    {
        if (isGameOver) return;

        if (point < 10)
        {
            point += 1;
        }
    }

    //給 ArrowController(1~3) 呼叫：HP -10
    public void Damage()
    {
        if (isGameOver) return;

        hp -= 10;
        if (hp < 0) hp = 0;
    }

    void Start()
    {
        timerText = GameObject.Find("Time");
        pointText = GameObject.Find("Prize");
        hpText = GameObject.Find("HP");
        gameOverText = GameObject.Find("GameOver");
        ggText = GameObject.Find("GG");   

        // 一開始不顯示 GameOver
        if (gameOverText != null)
            gameOverText.SetActive(false);

        // 一開始不顯示 GG
        if (ggText != null)
            ggText.SetActive(false);
    }

    void Update() //UI相關設定
    {
        if (isGameOver) return;

        //  開始計時
        time += Time.deltaTime;

        // 更新目前UI 
        if (timerText != null)
            timerText.GetComponent<TextMeshProUGUI>().text = time.ToString("F1"); // 顯示目前時間

        if (pointText != null)
            pointText.GetComponent<TextMeshProUGUI>().text = "Prize: " + point.ToString(); // 顯示目前 Prize

        if (hpText != null)
            hpText.GetComponent<TextMeshProUGUI>().text = "HP: " + hp.ToString(); // 顯示目前 HP

        //  勝利條件：Prize 到 10 
        if (point >= 10)
        {
            GameOver();
        }

        // 失敗條件（HP 歸零顯示 GG）
        if (hp <= 0)
        {
            ShowGG();
        }
    }

    void GameOver() //遊戲勝利時產生的
    {
        isGameOver = true;

        if (gameOverText != null)
        {
            gameOverText.SetActive(true);
            gameOverText.GetComponent<TextMeshProUGUI>().text =
                "You Are Healthy\nTime: " + time.ToString("F1"); // 顯示通關時間
        }
    }

    // 遊戲失敗顯示 GG
    void ShowGG()
    {
        isGameOver = true;

        if (ggText != null)
        {
            ggText.SetActive(true);
        }
    }
}
