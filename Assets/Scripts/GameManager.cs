using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    static GameManager instance;

    public delegate void EndGame();
    public static EndGame endGame;

    public delegate void ScoreUpdate(int newScore);
    public static ScoreUpdate scoreUpdate;

   Data data;

    int score = 0;

    private void Awake()
    {
        if (instance == null)
        {
            DontDestroyOnLoad(gameObject);
            instance = this;

            data = (Data)Resources.Load("Data", typeof(Data));
        }
        else
        {
            Destroy(gameObject);
        }
    }

    static void CheckInstance()
    {
        if (instance == null)
        {
            GameObject go = new GameObject();
            go.AddComponent<GameManager>();
        }
    }

    public static void AddScore(int score)
    {
        CheckInstance();

        instance.score += score;

        scoreUpdate?.Invoke(instance.score);
    }

    public static void PlayerLose()
    {
        endGame?.Invoke();

        CheckInstance();
        if (instance.score > instance.data.bestScore)
        {
            instance.data.bestScore = instance.score;
        }
    }

    public static int GetBestScore()
    {
        CheckInstance();

        return instance.data.bestScore;
    }
}
