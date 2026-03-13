using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class QuizManager : MonoBehaviour
{
    [Header("UI Elements")]
    public TMP_Text questionText;
    public TMP_Text progressText;
    public Button[] answerButtons;

    private List<Question> shuffledQuestions = new List<Question>();
    private string[] shuffledAnswers = new string[4];
    private int correctAnswerIndex = 0;

    void Start()
    {
        if (answerButtons.Length == 0)
        {
            answerButtons = new Button[4];
            answerButtons[0] = GameObject.Find("Btn_Answer1")?.GetComponent<Button>();
            answerButtons[1] = GameObject.Find("Btn_Answer2")?.GetComponent<Button>();
            answerButtons[2] = GameObject.Find("Btn_Answer3")?.GetComponent<Button>();
            answerButtons[3] = GameObject.Find("Btn_Answer4")?.GetComponent<Button>();
        }

        ShuffleQuestions();
        LoadQuestion();
    }

    void ShuffleQuestions()
    {
        shuffledQuestions = new List<Question>(QuizData.questions);
        for (int i = shuffledQuestions.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            Question temp = shuffledQuestions[i];
            shuffledQuestions[i] = shuffledQuestions[randomIndex];
            shuffledQuestions[randomIndex] = temp;
        }
    }

    void ShuffleAnswers(Question q)
    {
        shuffledAnswers = new string[4];
        for (int i = 0; i < 4; i++)
        {
            shuffledAnswers[i] = q.answers[i];
        }

        string correctAnswer = q.answers[q.correctAnswerIndex];

        for (int i = 3; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            string temp = shuffledAnswers[i];
            shuffledAnswers[i] = shuffledAnswers[randomIndex];
            shuffledAnswers[randomIndex] = temp;
        }

        for (int i = 0; i < 4; i++)
        {
            if (shuffledAnswers[i] == correctAnswer)
            {
                correctAnswerIndex = i;
                break;
            }
        }
    }

    void LoadQuestion()
    {
        if (GameState.currentQuestionIndex >= shuffledQuestions.Count)
        {
            EndQuiz();
            return;
        }

        Question q = shuffledQuestions[GameState.currentQuestionIndex];
        ShuffleAnswers(q);

        questionText.text = q.questionText;
        progressText.text = $"Вопрос {GameState.currentQuestionIndex + 1}/{shuffledQuestions.Count}";

        for (int i = 0; i < 4; i++)
        {
            int index = i;
            answerButtons[i].GetComponentInChildren<TMP_Text>().text = shuffledAnswers[i];
            answerButtons[i].onClick.RemoveAllListeners();
            answerButtons[i].onClick.AddListener(() => OnAnswerClicked(index, correctAnswerIndex));
        }
    }

    void OnAnswerClicked(int selectedIndex, int correctIndex)
    {
        if (selectedIndex == correctIndex)
        {
            GameState.currentScore++;
        }

        GameState.currentQuestionIndex++;
        LoadQuestion();
    }

    void EndQuiz()
    {
        GameState.SaveBestScore();
        SceneManager.LoadScene("ResultScene");
    }
}