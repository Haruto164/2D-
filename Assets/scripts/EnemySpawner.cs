using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour

{
    //敵プレハブ
    [SerializeField] private GameObject enemyPrefab;

    //生成の回数制限
    [SerializeField] private int spawnLimit = 3;

    //敵が死んでから次を出すまでの待機時間
    [SerializeField] private float respawnDelay = 2f;

    //スポーン回数
    private int spawnCount = 0;

    void Start()
    {
        //最初の1体を生成
        SpawnEnemy();
    }

    /// <summary>
    /// 敵を1体生成する
    /// </summary>
    void SpawnEnemy()
    {
        //上限に達していたら生成しない
        if (spawnCount >= spawnLimit) return;

        spawnCount++;

        //敵を生成
        GameObject enemyObj = Instantiate(enemyPrefab, transform.position, Quaternion.identity);

        //生成した敵に「自分（このスポナー）」を教える
        enemy enemyScript = enemyObj.GetComponent<enemy>();
        if (enemyScript != null)
        {
            enemyScript.SetSpawner(this);
        }
    }

    /// <summary>
    /// 敵が死んだときに呼ばれる（enemy.csから通知される）
    /// </summary>
    public void OnEnemyDied()
    {
        StartCoroutine(RespawnAfterDelay());
    }

    IEnumerator RespawnAfterDelay()
    {
        yield return new WaitForSeconds(respawnDelay);
        SpawnEnemy();
    }
}
