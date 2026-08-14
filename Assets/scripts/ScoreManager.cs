using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{ 
    //UIのスコアテキストを代入
    [SerializeField] private Text scoreText;

    //現在のスコア
    private int score = 0;


    //シングルトン　このスクリプトがアタッチされているオブジェクトがシーン内で複数存在しないことを保証する
    public static ScoreManager Instance { get; private set; }

    /// <summary>
    /// AwakeメソッドはStartメソッドよりも早いタイミングで一回呼ばれる
    /// </summary>
    private void Awake()
    {
        //このインスタンスがnullならば
        if (Instance == null)
        {
            //これをインスタンスとする
            Instance = this;
        }
        else
        {
            //これを削除する
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// スコア加算 
    /// 呼び出す方法：ScoreManager.Instance.AddScore(加算したい値);
    /// 今回はBulletで呼び出している 下の「1個の参照」をクリックするとすぐ見ることができる
    /// </summary>
    /// <param name="addScore"></param>
    public void AddScore(int addScore)
    {
        //指定された値を加算する
        score += addScore;
        //scoreはint型で、scoreTextはString型なので、scoreをString型に変換してからscoreTextに代入する必要がある
        scoreText.text = score.ToString();

         // スコアが10以上になったらゲームクリア
        if (score >= 10)
        {
            GameManager.Instance.ShowGameClear();
        }
    }
}

