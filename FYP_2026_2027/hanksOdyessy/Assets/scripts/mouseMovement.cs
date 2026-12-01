using UnityEngine;
using UnityEngine.InputSystem;

public class mouseMovement : MonoBehaviour
{
    public float sensitivity = 0.1f;
    private Quaternion originalRotation;

    void Start()
    {
        originalRotation = transform.localRotation;
    }

    void Update()
    {
        float mouseX = Mouse.current.delta.ReadValue().x;
        float rotation = Mathf.Clamp(mouseX * sensitivity, -10f, 10f);
        Quaternion target = Quaternion.Euler(0, rotation, 0) * originalRotation;
        transform.localRotation = Quaternion.Lerp(transform.localRotation, target, Time.deltaTime * 8f);
    }
}