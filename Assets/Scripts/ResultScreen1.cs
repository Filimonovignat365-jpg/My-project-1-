using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ResultScreen : MonoBehaviour
{
    [Header("UI Elements")]
    public TMP_Text resultText;
    public TMP_Text bestScoreText;
    public TMP_Text commentText;

    void Start()
    {
        GameState.LoadBestScore();

        if (resultText != null)
        {
            resultText.text = "Вы набрали " + GameState.currentScore + " из " + QuizData.questions.Length;
        }

        if (bestScoreText != null)
        {
            bestScoreText.text = "Лучший результат: " + GameState.bestScore;
        }

        if (commentText != null)
        {
            commentText.text = GetComment(GameState.currentScore);
        }
    }

    string GetComment(int score)
    {
        int totalQuestions = QuizData.questions.Length;
        float percentage = (float)score / totalQuestions * 100;

        if (score == 0)
        {
            return "Ой... Повезёт в следующий раз!";
        }
        else if (percentage <= 20)
        {
            return "Не расстраивайся, попробуй ещё!";
        }
        else if (percentage <= 40)
        {
            return "Неплохо, но можно лучше!";
        }
        else if (percentage <= 60)
        {
            return "Хорошо! Ты знаешь тему!";
        }
        else if (percentage <= 80)
        {
            return "Отлично! Ты молодец!";
        }
        else if (percentage < 100)
        {
            return "Прекрасный результат!";
        }
        else
        {
            return "ИДЕАЛЬНО! Ты эксперт!";
        }
    }

    public void OnRetryButtonClick()
    {
        GameState.ResetGame();
        SceneManager.LoadScene("QuizScene");
    }

    public void OnMenuButtonClick()
    {
        SceneManager.LoadScene("MainMenu");
    }
}