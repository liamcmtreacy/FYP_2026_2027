using UnityEngine;

public class CollisionDetection : MonoBehaviour
{
    private CharacterController controller;

    // Keeps track of whether Hank was on the ground
    private bool wasGrounded;

    // Stores what Hank is standing on
    private string groundName;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        wasGrounded = controller.isGrounded;
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Checks if Hank is touching the top of an object
        if (hit.normal.y > 0.5f)
        {
            groundName = hit.gameObject.name;
        }
    }

    void LateUpdate()
    {
        // Checks if Hank has gone from being in the air to grounded
        if (controller.isGrounded && !wasGrounded)
        {
            Debug.Log("Hank landed on: " + groundName);
        }

        // Saves the grounded state for the next frame
        wasGrounded = controller.isGrounded;
    }
}