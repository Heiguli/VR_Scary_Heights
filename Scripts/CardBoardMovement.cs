
using UnityEngine;

public class CardboardMovement : MonoBehaviour
{
    public float moveSpeed = 1.2f;
    public float minimumAngle = 20f;
    public float maximumAngle = 35f;
    public float groundCheckDistance = 6f;
    public float activationDelay = 0.5f;

    private CharacterController controller;
    private float moveTimer = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
#if UNITY_ANDROID && !UNITY_EDITOR

        Camera cam = Camera.main;

        if (cam == null || controller == null)
            return;

        Vector3 forward = cam.transform.forward;

        float pitch = Mathf.Asin(
            Mathf.Clamp(-forward.y, -1f, 1f)
        ) * Mathf.Rad2Deg;

        // Stop immediately outside the walking angle.
        if (pitch < minimumAngle ||
            pitch > maximumAngle)
        {
            moveTimer = 0f;
            return;
        }

        // Stop if looking into the void.
        if (!Physics.Raycast(
            cam.transform.position,
            forward,
            out RaycastHit hit,
            groundCheckDistance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
        {
            moveTimer = 0f;
            return;
        }

        // Stop if looking at a steep surface.
        if (Vector3.Angle(hit.normal, Vector3.up) > 45f)
        {
            moveTimer = 0f;
            return;
        }

        // Require deliberate gaze before walking.
        moveTimer += Time.deltaTime;

        if (moveTimer < activationDelay)
            return;

        Vector3 direction = Vector3.ProjectOnPlane(
            forward, Vector3.up
        ).normalized;

        controller.Move(
            direction * moveSpeed * Time.deltaTime
        );

#endif
    }
}
