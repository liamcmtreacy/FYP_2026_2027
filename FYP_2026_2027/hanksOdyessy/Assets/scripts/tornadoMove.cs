using UnityEngine;

public class TornadoMovement : MonoBehaviour
{
    public float rotationSpeed = 180f; // 180 because it is half 0f 360
    public float moveSpeed = 3f;
    public float moveDistance = 7f;
    // random numbers which worked^
    private Vector3 startPosition;

    void Start()
    {
        // saves the starting position
        startPosition = transform.position;
    }

    void Update()
    {   // the idea is for this to be intimidating
        // continuously spins the tornado
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime, Space.World);
        // moves the tornado from side to side
        float movement = Mathf.Sin(Time.time * moveSpeed) * moveDistance;
        transform.position = startPosition + new Vector3(movement, 0, 0);
    }
}