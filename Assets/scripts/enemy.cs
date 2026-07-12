using UnityEngine;

public class enemy : MonoBehaviour
{
    //移動速度 
    [SerializeField] private float moveSpeed = 2f;    
    
    //上下の移動距離
    [SerializeField] private float upperLimit = 3f; 
    [SerializeField] private float lowerLimit = -3f;

    //RigidBody2Dを持ってくるための変数
    private Rigidbody2D rb;

     //自分を生成したスポナー
    private EnemySpawner spawner;

    /// <summary>
    /// スポナーから自分自身を登録してもらう
    /// </summary>
    public void SetSpawner(EnemySpawner spawner)
    {
        this.spawner = spawner;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        //最初は上方向に移動する
        rb.linearVelocity = Vector2.up * moveSpeed;

        //現在の敵の座標を足す
        upperLimit += transform.position.y;
        lowerLimit += transform.position.y;
    }

    void FixedUpdate()
    {
        EnemyMove();
    }

    /// <summary>
    /// 敵の移動処理
    /// </summary>
    void EnemyMove()
    {
        //現在の敵の座標を代入し続ける
        float y = transform.position.y;

        //上方向の上限に達したら
        if (y >= upperLimit)
        {
            //下方向にチェンジ
            rb.linearVelocity = Vector2.down * moveSpeed;
        }
        //下方向の上限に達したら
        else if (y <= lowerLimit)
        {
            //上方向にチェンジ
            rb.linearVelocity = Vector2.up * moveSpeed;
        }

    }
     /// <summary>
    /// このオブジェクトが消える瞬間に呼ばれる
    /// </summary>
    void OnDestroy()
    {
        //スポナーが設定されていれば、死んだことを通知する
        if (spawner != null)
        {
            spawner.OnEnemyDied();
        }
    }

}