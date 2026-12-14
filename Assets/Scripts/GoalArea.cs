using UnityEngine;

public class GoalArea : MonoBehaviour
{
    public GameManager.GameState goalState;

    private bool completed = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (completed)
            return;

        // Check HorseMovement on this object or its parent
        HorseMovement horse =
            other.GetComponentInParent<HorseMovement>();

        if (horse == null)
            return;

        GameManager gameManager =
            FindFirstObjectByType<GameManager>();

        if (gameManager == null)
            return;

        Debug.Log("Horse touched GoalArea: " + goalState);

        if (gameManager.currentState == goalState)
        {
            completed = true;
            gameManager.NextState();
        }
    }
}
