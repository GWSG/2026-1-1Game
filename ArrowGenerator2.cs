using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowGenerator2 : MonoBehaviour
{
    public GameObject arrowPrefab2; // 箭頭
    float span = 1.5f;             // 生成間隔秒數
    float delta = 0;               // 時間累積器

    void Update()
    {
        this.delta += Time.deltaTime;
        if (this.delta > this.span)
        {
            this.delta = 0;

            // 從左邊生成箭頭
            GameObject go = Instantiate(arrowPrefab2);

            float py = Random.Range(-3.0f, 4.0f); // 隨機 Y 座標
            go.transform.position = new Vector3(-10, py, 0); // 從左側出現
        }
    }
}
