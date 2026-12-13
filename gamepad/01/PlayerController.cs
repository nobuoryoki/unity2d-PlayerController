using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 10.0f;
    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0.0f;
    }

    void FixedUpdate()
    {
        if (Gamepad.current == null) return;

        Vector2 stick = Gamepad.current.leftStick.ReadValue();
        rb.linearVelocity = stick * moveSpeed;
        Debug.Log($"X: {stick.x:F3}, Y: {stick.y:F3}, Magnitude: {stick.magnitude:F3}");
    }
}