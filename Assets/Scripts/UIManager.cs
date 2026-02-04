using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    GameObject gameOverMenu;
    [SerializeField]
    GameObject pauseMenu;
    [SerializeField]
    GameObject gameUI;
    [SerializeField]
    TMP_Text scoreText;
    [SerializeField]
    TMP_Text gameOverScoreText;
    [SerializeField]
    TMP_Text gameOverBestScoreText;

    private void Start()
    {
        GameManager.endGame += ActivateGameOver;
        GameManager.scoreUpdate += UpdateScore;
    }

    void UpdateScore(int newScore)
    {
        scoreText.text = newScore.ToString();
        gameOverScoreText.text = "Score: " + newScore.ToString();
    }

    void ActivateGameOver()
    {
        gameOverMenu.SetActive(true);

        gameOverBestScoreText.text = "Best: " + GameManager.GetBestScore().ToString();
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void Retry()
    {
        SceneManager.LoadScene(1);
    }

    public void Pause()
    {
        Time.timeScale = 0f;
        pauseMenu.SetActive(true);
        gameUI.SetActive(false);
    }

    public void UnPause()
    {
        Time.timeScale = 1f;
        pauseMenu.SetActive(false);
        gameUI.SetActive(true);
    }
}
