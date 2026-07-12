using UnityEngine;
using UnityEngine.SceneManagement; // ← これを追加

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private GameObject gameOverPanel;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        // ゲームオーバー中にRキーが押されたらリトライ
        if (gameOverPanel.activeSelf && Input.GetKeyDown(KeyCode.R))
        {
            Retry();
        }
    }

    public void ShowGameOver()
    {
        gameOverPanel.SetActive(true);
    }

    void Retry()
    {
        // 現在のシーンを再読み込み
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

