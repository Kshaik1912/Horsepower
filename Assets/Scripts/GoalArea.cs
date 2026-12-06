using UnityEngine;

public class GoalArea : MonoBehaviour
{
    public GameManager.GameState goalState;

    private bool completed = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (completed)
            return;

        if (other.GetComponent<HorseMovement>() != null)
        {
            GameManager gameManager =
                FindFirstObjectByType<GameManager>();

            if (gameManager == null)
                return;

            if (gameManager.currentState == goalState)
            {
                completed = true;
                gameManager.NextState();
            }
        }
    }
}
