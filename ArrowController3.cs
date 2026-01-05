using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowController3 : MonoBehaviour
{
    GameObject player;
    GameObject director;

    void Start()
    {
        this.player = GameObject.Find("player");
        director = GameObject.Find("GameDirector");

    }
    void Update()
    {
        // 從右邊往左邊移動
        transform.Translate(-0.1f, 0, 0);

        // 當物件跑出畫面左側就刪除
        if (transform.position.x < -8.0f)
        {
            Destroy(gameObject);
        }

        // 碰撞偵測
        Vector2 p1 = transform.position;              // 箭頭的圓心座標
        Vector2 p2 = this.player.transform.position;  // 角色的圓心座標
        Vector2 dir = p1 - p2;
        float d = dir.magnitude;
        float r1 = 0.5f;  // 箭頭的半徑
        float r2 = 1.0f;  // 角色的半徑

        if (d < r1 + r2)
        {
            // 撞到 player → 扣 HP
            director.GetComponent<GameDirector>().Damage();

            // 發生碰撞就刪除箭頭
            Destroy(gameObject);
        }
    }
}
