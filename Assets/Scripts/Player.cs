using SaitoGames.Utilities;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEditor.Experimental.GraphView.GraphView;

public class Player : MonoBehaviour
{
    [SerializeField] private float _defaultMoveSpeed;
    [SerializeField] private float _defaultTurnSpeed;

    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _turnSpeed;

    private PlayerInput _playerInput;
    private Rigidbody _rb;

    private Vector3 _moveDirection;

    private void OnMove(InputValue value)
    {
        _moveDirection = value.Get<Vector2>().RemapToXZPlane();
    }

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _playerInput = GetComponent<PlayerInput>();
        _playerInput.actions.Disable();
        _playerInput.currentActionMap?.Enable();
    }

    private void OnEnable()
    {
        _playerInput?.currentActionMap?.Enable();
    }

    private void OnDisable()
    {
        _playerInput?.currentActionMap?.Disable();
    }

    private void FixedUpdate()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        if (_moveDirection == Vector3.zero)
            return;

        // Rotates character 
        var rotDestination = Quaternion.LookRotation(_moveDirection, Vector3.up);
        _rb.MoveRotation(Quaternion.Slerp(_rb.rotation, rotDestination, _turnSpeed));

        // Moves forward
        var pos = _rb.position;
        var dir = transform.forward * _moveSpeed;
        _rb.MovePosition(pos + dir);
    }
}
