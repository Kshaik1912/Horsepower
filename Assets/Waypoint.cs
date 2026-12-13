using UnityEngine;

public class Waypoint : MonoBehaviour
{
    private Transform target = null;
    public Transform player;
    public Camera mainCamera;
    public float edgePadding = 50f;
    public float hideDistance = 2f; // Hide indicator when already right at the player

    private RectTransform rectTransform;
    public GameManager gameManager;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        if (mainCamera == null) mainCamera = Camera.main;
    }

    void Update()
    {
        if (gameManager == null || player == null)
        {
            return;
        }

        target = gameManager.getCurrentGoalTrans();
        if (target == null)
        {
            return;
        }

        // Flatten Y for ground-plane direction (remove .y = 0 if you need vertical tilt)
        Vector3 playerGround = new Vector3(player.position.x, 0f, player.position.z);
        Vector3 targetGround = new Vector3(target.position.x, 0f, target.position.z);
        Vector3 toGoal = targetGround - playerGround;

        if (toGoal.magnitude <= hideDistance)
        {
            rectTransform.gameObject.SetActive(false);
            return;
        }

        rectTransform.gameObject.SetActive(true);

        // Project a reference point in the goal's direction relative to the player
        Vector3 playerScreen = mainCamera.WorldToScreenPoint(player.position);
        Vector3 dirSampleScreen = mainCamera.WorldToScreenPoint(player.position + toGoal.normalized);

        if (playerScreen.z < 0f)
        {
            playerScreen *= -1f;
            dirSampleScreen *= -1f;
        }

        Vector2 direction = ((Vector2)dirSampleScreen - (Vector2)playerScreen).normalized;

        // Rotate arrow toward the goal relative to the player
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        rectTransform.rotation = Quaternion.Euler(0f, 0f, angle);

        // Anchor around the player's screen position (or screen center) and clamp inside bounds
        Vector3 screenCenter = new Vector3(Screen.width, Screen.height, 0f) * 0.5f;
        Vector3 indicatorPos = screenCenter + (Vector3)(direction * 200f);

        indicatorPos.x = Mathf.Clamp(indicatorPos.x, edgePadding, Screen.width - edgePadding);
        indicatorPos.y = Mathf.Clamp(indicatorPos.y, edgePadding, Screen.height - edgePadding);
        indicatorPos.z = 0f;

        rectTransform.position = indicatorPos;
    }
}