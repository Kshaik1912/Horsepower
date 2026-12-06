using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    public TMP_Text finalScoreText;

    void Start()
    {
        if (finalScoreText != null)
        {
            finalScoreText.text = "Final Score: " + GameManager.totalScore;
        }
        else
        {
            Debug.LogError("Final Score Text is not assigned!");
        }
    }

    public void Retry()
    {
        GameManager.totalScore = 0;
        SceneManager.LoadScene("overworld");
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("mainMenu");
    }

    public void Quit()
    {
        Application.Quit();
        Debug.Log("Quit Game");
    }
}
