using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenu : MonoBehaviour
{
    public TextMeshProUGUI bestScoreText;

    void Start()
    {
        // Проверка на null
        if (bestScoreText != null)
        {
            GameState.LoadBestScore();
            bestScoreText.text = "Лучший результат: " + GameState.bestScore;
        }
        else
        {
            Debug.LogWarning("BestScoreText не привязан!");
        }
    }

    public void StartQuiz()
    {
        GameState.ResetGame();
        SceneManager.LoadScene("QuizScene");
    }

    public void ShowRecords()
    {
        if (bestScoreText != null)
        {
            GameState.LoadBestScore();
            bestScoreText.text = "Лучший результат: " + GameState.bestScore;
        }
    }

    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Выход из игры");
    }
}