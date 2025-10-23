using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public Text timerText;
    public GameObject gameOverPanel;
    private float timeSurvived = 0f;
    private bool isGameOver = false;

    void Update()
    {
        if (!isGameOver)
        {
            timeSurvived += Time.deltaTime;
            timerText.text = "Time: " + timeSurvived.ToString("F2") + "s";
        }
    }

    public void GameOver()
    {
        isGameOver = true;
        gameOverPanel.SetActive(true);
    }

    public void Retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
