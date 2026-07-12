using UnityEngine;

public class bulletshooter : MonoBehaviour
{ 
    //弾の発射速度
    [SerializeField] private float bulletSpeed = 5f;

    //弾のPrefab
    [SerializeField] private GameObject bulletPrefab;

     // 発射間隔（秒）
    [SerializeField] private float fireInterval = 0.5f;

    //弾を発射する間隔を開けるためのカウントアップタイマー
    private float timer = 0f;

       //敵の場合、これにチェックを入れる(trueにする)
    [SerializeField] private bool enemy = false;
     /// <summary>
    /// 弾を打つインターバルを制御
    /// </summary>
    void ShootInterval()
    {
        //タイマーに時間経過で加算
        timer += Time.fixedDeltaTime;

        // 発射間隔を超えたら発射
        if (timer >= fireInterval)
        {
            //弾を打つ
            BulletShoot();

            //タイマーリセット
            timer -= fireInterval;
        }
    }




    //物理挙動を扱うときはここで呼び出す
    void FixedUpdate()
    {
        ShootInterval();
    }

    /// <summary>
    /// 弾を生成して右に飛ばす
    /// </summary>
    void BulletShoot()
    {
        //弾を生成 Instantiate(生成するオブジェクト、生成する座標、回転);
        GameObject bullet = Instantiate(bulletPrefab, transform.position, transform.rotation);

        //弾のRigidbody2Dを取得　生成されてからじゃないと取得できない   
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        //敵じゃなければ
        if (enemy == false)
        {
            //AddForceのImpulseで瞬間的に力を加える (右方向)
            rb.AddForce(bulletSpeed * Vector2.right, ForceMode2D.Impulse);
        }
        else
        {
            //AddForceのImpulseで瞬間的に力を加える (左方向)
            rb.AddForce(bulletSpeed * Vector2.left, ForceMode2D.Impulse);
        }
    }

}
