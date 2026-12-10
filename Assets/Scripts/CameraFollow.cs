using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 5f;
    public float lookAhead = 5f;
    public float verticalOffset = 4f;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 forwardOffset = target.up * lookAhead;
        Vector3 desiredPosition =
            target.position + forwardOffset
            + Vector3.up * verticalOffset;

        desiredPosition.z = -10f;

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );

        transform.rotation = Quaternion.identity;
    }
}