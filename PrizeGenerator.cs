using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrizeGenerator : MonoBehaviour
{
    public GameObject prizePrefab;

    float span = 1.0f;   // 生成間隔秒數
    float delta = 0;     // 時間累積器

    void Update()
    {
        this.delta += Time.deltaTime;

        if (this.delta > this.span) // 一旦超過 1 秒
        {
            this.delta = 0; // 把時間歸零

            // 生成箭頭
            GameObject go = Instantiate(prizePrefab);

            // ⭐ 隨機生成座標
            float px = Random.Range(-8.0f, 8.0f);   // X：-8 ~ 8
            float py = Random.Range(-6.0f, 6.0f);   // Y：-6 ~ 6

            go.transform.position = new Vector3(px, py, 0); // 設定座標


        }
    }
}
