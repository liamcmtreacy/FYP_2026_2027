using UnityEngine;

public class lilyPadRotation : MonoBehaviour
{
    public float rotationSpeed = 13.4f;

    void Update()
    {
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);
    }
} // i want to have it that the player gets tracked with the lilypads, no idea how to do that yet.