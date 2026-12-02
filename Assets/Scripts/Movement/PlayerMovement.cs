using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlatformerMotor2D))]
[RequireComponent(typeof(PlayerInput))]
[DisallowMultipleComponent]
public class PlayerMovement : MonoBehaviour
{
    private PlatformerMotor2D _motor;
    private PlayerInput _playerInput;

    private InputAction _move;
    private InputAction _jump;

    void Awake()
    {
        _motor = GetComponent<PlatformerMotor2D>();
        _playerInput = GetComponent<PlayerInput>();
    }

    void Start()
    {
        _move = _playerInput.actions.FindAction("Movement/Move", true);
        _jump = _playerInput.actions.FindAction("Movement/Jump", true);
    }

    void Update()
    {
        _motor.Move(_move.ReadValue<float>());

        if (_jump.WasPressedThisFrame())
            _motor.Jump();
    }

    void OnDisable()
    {
        if (_motor != null)
            _motor.Move(0f);
    }
}
