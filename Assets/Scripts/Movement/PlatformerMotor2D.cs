using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(MovementModifiers))]
[DisallowMultipleComponent]
public class PlatformerMotor2D : MonoBehaviour
{

    public bool IsGrounded => CheckGrounded();
    public float MovementSpeed => _baseSpeed * _modifiers.SpeedMultiplier;

    [Header("Movement Settings")]
    [SerializeField, Min(0f)] private float _baseSpeed = 5f;
    [SerializeField, Min(0f)] private float _jumpPower = 8f;

    [Header("Ground Detection")]
    [SerializeField] private Transform _groundCheck;
    [SerializeField] private LayerMask _groundLayer;

    [Tooltip("Radius is used to detect the ground beneath a player ")]
    [SerializeField, Min(0f)] private float _groundCheckRadius = 0.15f;

    private Rigidbody2D _rigidBody;
    private MovementModifiers _modifiers;
    private float _horizontal;
    private bool _jumpRequested;

    void Awake()
    {
        _rigidBody = GetComponent<Rigidbody2D>();
        _modifiers = GetComponent<MovementModifiers>();
    }

    void FixedUpdate()
    {
        ApplyMovement();

        if (_jumpRequested && IsGrounded)
            ApplyJump();

        _jumpRequested = false;
    }

    void OnDisable()
    {
        _horizontal = 0f;
        _jumpRequested = false;
    }

    public void Move(float direction)
    {
        _horizontal = Mathf.Clamp(direction, -1f, 1f);
    }

    public void Jump()
    {
        _jumpRequested = true;
    }

    private void ApplyMovement()
    {
        _rigidBody.linearVelocity = new Vector2(_horizontal * MovementSpeed, _rigidBody.linearVelocity.y);
    }

    private void ApplyJump()
    {
        _rigidBody.AddForce(Vector2.up * _jumpPower, ForceMode2D.Impulse);
    }

    private bool CheckGrounded()
    {
        return Physics2D.OverlapCircle(_groundCheck.position, _groundCheckRadius, _groundLayer) != null;
    }

}
