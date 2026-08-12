using SaitoGames.Utilities;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.LightTransport.PostProcessing;


[RequireComponent(typeof(Rigidbody))]

[RequireComponent(typeof(PlayerInput))]
public class Player : MonoBehaviour
{
    [SerializeField] private float _defaultMoveSpeed;
    [SerializeField] private float _defaultTurnSpeed;

    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _turnSpeed;

    private PlayerInput _playerInput;
    private Rigidbody _rb;
    
    private const int MAX_SLIDE_ITERATIONS = 5;
    private const float SKIN_WIDTH = 0.01f;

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

        var tSpeed = _turnSpeed * Time.fixedDeltaTime;
        var mSpeed = _moveSpeed * Time.fixedDeltaTime;

        // Rotates character 
        var rotDestination = Quaternion.LookRotation(_moveDirection, Vector3.up);
        _rb.MoveRotation(Quaternion.Slerp(_rb.rotation, rotDestination, tSpeed));

        // Moves forward
        var pos = _rb.position;
        var dir = transform.forward;

        var finalPos = CollideAndSlide(pos, dir, mSpeed);
        _rb.MovePosition(finalPos);
        
    }

    private Vector3 CollideAndSlide(Vector3 startPos, Vector3 direction, float remainingDistance)
    {
        Vector3 currentPos = startPos;
        int iterations = 0;

        while (remainingDistance > 0f && iterations < MAX_SLIDE_ITERATIONS)
        {
            iterations++;
            RaycastHit hit;

            // Sweep the rigidbody's colliders along the current move direction
            if (_rb.SweepTest(direction, out hit, remainingDistance))
            {
                // Move up to the collision point minus a tiny skin width
                float moveToHit = hit.distance - SKIN_WIDTH;
                if (moveToHit > 0f)
                {
                    currentPos += direction * moveToHit;
                    remainingDistance -= moveToHit;
                }

                // Calculate the slide direction (project remaining movement onto the surface plane)
                Vector3 originalDirection = direction;
                float originalRemaining = remainingDistance;

                // Get the slide vector (perpendicular component along the wall normal)
                direction = Vector3.ProjectOnPlane(direction, hit.normal).normalized;
                remainingDistance = originalRemaining * Vector3.Dot(originalDirection, direction);

                // If the slide direction is almost zero (e.g., hitting a corner head-on), stop sliding
                if (direction.sqrMagnitude < 0.0001f)
                    break;

                // Slightly offset from the wall to avoid re-collision at the same spot
                currentPos += hit.normal * SKIN_WIDTH;
            }
            else
            {
                // No collision – move the full remaining distance
                currentPos += direction * remainingDistance;
                remainingDistance = 0f;
            }
        }

        return currentPos;
    }

}
