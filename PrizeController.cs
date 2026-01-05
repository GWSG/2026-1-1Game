using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrizeController : MonoBehaviour
{
    GameObject player;
    GameObject director;          

    float lifeTime = 0.0f;        // 存活時間累積
    float destroyTime = 5.0f;     // 超過 5 秒就刪除

    void Start()
    {
        // 找到 player
        this.player = GameObject.Find("player");

        // 找到 GameDirector
        this.director = GameObject.Find("GameDirector");

        // 隨機生成位置（X:-8~8, Y:-6~6）
        float px = Random.Range(-8.0f, 8.0f);
        float py = Random.Range(-6.0f, 6.0f);
        transform.position = new Vector3(px, py, 0);
    }

    void Update()
    {
        // 時間累積 
        lifeTime += Time.deltaTime;

        // 超過 5 秒，自動刪除
        if (lifeTime >= destroyTime)
        {
            Destroy(gameObject);
            return;
        }

        // 碰撞偵測 
        Vector2 p1 = transform.position;              // prize 的圓心
        Vector2 p2 = this.player.transform.position;  // player 的圓心
        Vector2 dir = p1 - p2;
        float d = dir.magnitude;
        float r1 = 0.5f;  // prize 半徑
        float r2 = 1.0f;  // player 半徑

        if (d < r1 + r2)
        {
            // 通知 GameDirector 加 1
            this.director.GetComponent<GameDirector>().AddPoint();

            // 碰到就刪除 prize
            Destroy(gameObject);
        }
    }
}
