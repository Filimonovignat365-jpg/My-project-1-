using UnityEngine;

public static class GameState
{
    public static int currentScore = 0;
    public static int currentQuestionIndex = 0;
    public static int bestScore = 0;

    public static void LoadBestScore()
    {
        bestScore = PlayerPrefs.GetInt("BestScore", 0);
    }

    public static void SaveBestScore()
    {
        if (currentScore > bestScore)
        {
            bestScore = currentScore;
            PlayerPrefs.SetInt("BestScore", bestScore);
            PlayerPrefs.Save();
        }
    }

    public static void ResetGame()
    {
        currentScore = 0;
        currentQuestionIndex = 0;
    }
}