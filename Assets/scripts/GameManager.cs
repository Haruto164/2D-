using UnityEngine;
using UnityEngine.SceneManagement; // ← これを追加

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject gameClearPanel; // ← この1行を追加
    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        // ゲームオーバー中にRキーが押されたらリトライ
        if ((gameOverPanel.activeSelf || gameClearPanel.activeSelf) && Input.GetKeyDown(KeyCode.R))
        {
                Retry();
        }
    }

    public void ShowGameOver()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f; // ゲームを停止
    }

        public void ShowGameClear() // ← 追加
    {
        gameClearPanel.SetActive(true);
        Time.timeScale = 0f; // ゲームを停止
    }


    void Retry()
    {
         Time.timeScale = 1f; // 時間を元に戻す(これを忘れると次のプレイが止まったまま)
        // 現在のシーンを再読み込み
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

