using UnityEngine;
using UnityEngine.UI;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] private float moveSpeedX = 5f;
    [SerializeField] private float moveSpeedY = 5f;

    //プレイヤーの現在のHP
    [SerializeField] private int hp = 5;

     //プレイヤーの最大HP
    [SerializeField] private int max_hp = 5;

     //HPバーの画像
    [SerializeField] private Image hpBarImage; 

    // Rigidbody2Dを持って来るための変数
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        //ゲーム開始時に現在のHPに最大HPを代入する
        hp = max_hp;
    }

    private void Update()
    {
        Dead();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Move(); //メソッドを呼び出す
    }
    void Move()
    {
        // 横方向の入力を取得（Aキーまたは←キーなら-1、Dキーまたは→キーなら+1、押していなければ0）
        float directionX = Input.GetAxisRaw("Horizontal");

        // 縦方向の入力を取得（Sキーまたは↓キーなら-1、Wキーまたは↑キーなら+1、押していなければ0）
        float directionY = Input.GetAxisRaw("Vertical");

        // Rigidbody2Dを利用してプレイヤーを移動させる「移動方向 × 移動速度」
        rb.linearVelocity = new Vector2(directionX * moveSpeedX, directionY * moveSpeedY);
    }


         /// <summary>
    /// 衝突した瞬間を検知する
    /// どちらかにisTriggerにチェックをする必要がある
    /// </summary>
    /// <param name="collision"></param>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //もし衝突したオブジェクトのタグがEnenmyならば
        if (collision.gameObject.CompareTag("Enemy"))
        {
            //現在のHPを1減らす(デクリメント)
            hp--;

             //HPバーがnullじゃなければ
            if (hpBarImage != null)
            {
                //HPバーの更新
                hpBarImage.fillAmount = (float)hp / max_hp;
            }
            
            //コンソールに現在のHPを表示(Debug.Logは開発するときに便利)
            Debug.Log(hp);
        }
    }

    /// <summary>
    /// hpが0になるとこのオブジェクトを消滅
    /// </summary>
    void Dead()
    {
        //現在のHPが0以下ならば
        if (hp <= 0)
        {
            Debug.Log("死亡しました");
            
             //ゲームオーバー画面を表示
            GameManager.Instance.ShowGameOver();

            //このオブジェクトを消滅させる
            Destroy(gameObject);
        }
    }
}
