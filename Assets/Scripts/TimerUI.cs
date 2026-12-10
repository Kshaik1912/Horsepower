using UnityEngine;
using TMPro;

public class TimerUI : MonoBehaviour
{
    public GameManager gameManager;
    public TMP_Text timerText;

    void Update()
    {
        if (gameManager == null || timerText == null)
            return;

        if (gameManager.timeRemaining > 0)
        {
            timerText.text = "Time: " +
                Mathf.CeilToInt(gameManager.timeRemaining);
        }
        else
        {
            timerText.text = "Time: --";
        }
    }
}
