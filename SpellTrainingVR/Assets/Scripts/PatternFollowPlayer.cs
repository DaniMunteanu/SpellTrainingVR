using UnityEngine;

public class PatternFollowPlayer : MonoBehaviour
{
    [Header("References")]
    public Transform head;

    [Header("Settings")]
    public float distance = 2f;
    public float heightOffset = -0.15f;

    private void LateUpdate()
    {
        if (head == null)
            return;

        Vector3 forward = head.forward;
        forward.y = 0f;

        if (forward.sqrMagnitude < 0.001f)
            return;

        forward.Normalize();

        transform.position =
            head.position + forward * distance;

        transform.position +=
            Vector3.up * heightOffset;

        transform.rotation =
            Quaternion.LookRotation(forward, Vector3.up);
    }
}
