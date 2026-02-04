using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] TMP_Text bestScoreText;
    Data data;

    private void Start()
    {
        data = (Data)Resources.Load("Data", typeof(Data));

        this.bestScoreText.text = data.bestScore.ToString();
    }

    public void Play()
    {
        SceneManager.LoadScene(1);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
