using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowGenerator : MonoBehaviour
{
    public GameObject arrowPrefab;   // 箭頭
    float span = 1.5f;              // 生成間隔秒數
    float delta = 0;                // 時間累積器

    void Update()
    {
        this.delta += Time.deltaTime;  
        if (this.delta > this.span)  // 一旦超過 1.5 秒
        {
            this.delta = 0; //把時間歸零

            // 從上面生成箭頭
            GameObject go = Instantiate(arrowPrefab);

            int px = Random.Range(-6, 7);// 生成的 X 座標的隨機位置
            go.transform.position = new Vector3(px, 7, 0);// 從上面往下出現
        }
    }
}
