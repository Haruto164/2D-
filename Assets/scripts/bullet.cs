using UnityEngine;

public class bullet : MonoBehaviour
{   [SerializeField] private float lifeTime = 2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //敵を倒すとスコア加算
        ScoreManager.Instance.AddScore(1);
        //もし衝突したオブジェクトのタグがEnemyならば
        if (collision.gameObject.CompareTag("Enemy"))
        {
            //相手のオブジェクトを消滅させる
            Destroy(collision.gameObject);
            //自身も消滅させる
            Destroy(gameObject);
        }
    }


}
