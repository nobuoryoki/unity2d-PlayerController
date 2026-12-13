using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float radius = 3.0f;

    void FixedUpdate()
    {
        if (Gamepad.current == null) return;

        Vector2 stick = Gamepad.current.leftStick.ReadValue();

        transform.position = new Vector3(
            stick.x * radius,
            stick.y * radius,
            0.0f
        );

        Debug.Log($"X: {stick.x:F3}, Y: {stick.y:F3}, Magnitude: {stick.magnitude:F3}");
    }
}