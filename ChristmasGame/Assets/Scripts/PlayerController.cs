using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float _speed = 10f;
    [SerializeField] private float _pickUpPresentSpeed = 5f;
    [SerializeField] private float _airSmoothness = 5f;
    [SerializeField] private float _jumpForce = 5f;
    [SerializeField] private float _jumpBufferTime = 0.15f;
    private float _jumpPressedTime = -10f;

    [Header("On Ground")]
    [SerializeField] private Transform _checkPos;
    [SerializeField] private float _checkRadius = 0.5f;
    [SerializeField] private LayerMask _groundLayerMask;
    [SerializeField] private Animator _animator;
    private float _currentSpeed;
    private bool _isOnGround = false;

    [Header("Ground Detection")]
    [SerializeField] private float _groundCheckRadius = 0.2f;
    [SerializeField] private float _groundCheckDistance = 0.25f;
    [SerializeField] private float _maxSlopeAngle = 45f;
    private RaycastHit _groundHit;

    [Header("Step Settings")]
    [SerializeField] private CapsuleCollider _capsule;
    [SerializeField] private float _stepHeight = 0.35f;
    [SerializeField] private float _stepMinHeight = 0.04f;
    [SerializeField] private float _stepForwardDistance = 0.1f;
    [SerializeField] private LayerMask _stepLayerMask;
    
    private bool _isStepping;

    [Header("Input")]
    [SerializeField] private InputActionReference _moveInput;
    [SerializeField] private InputActionReference _jumpInput;
    private Vector2 _moveDirection;
    private Rigidbody _rb;
    private Quaternion _targetRotation;

    void Start()
    {
        _moveInput.asset.Enable();
        _jumpInput.action.Enable();
        _jumpInput.action.started += JumpButton;
        _rb = GetComponent<Rigidbody>();
        _currentSpeed = _speed;
    }

    void Update()
    {
        RotateDirection();
        _moveDirection = _moveInput.action.ReadValue<Vector2>(); // i mved it into update cause input should be rad in update not fixed update i think
    }

    void FixedUpdate()
    {
        OnGround();
        Jump();
        StepUp();
        Move();
    }

    void Move()
    {
        Vector3 moveDirection = new Vector3(_moveDirection.x, 0, 0) * _currentSpeed;
        moveDirection.y = _rb.linearVelocity.y;

        if (!_isOnGround)
            moveDirection.x = Mathf.MoveTowards(_rb.linearVelocity.x, moveDirection.x, _airSmoothness * Time.fixedDeltaTime);

        _rb.linearVelocity = moveDirection;

        if (_moveDirection.x != 0)
            _animator.SetInteger("State", 1);
        else
            _animator.SetInteger("State", 0);
    }

    void JumpButton(InputAction.CallbackContext context)
    {
        _jumpPressedTime = Time.time;
    }

    void Jump()
    {
        if (!_isOnGround || Time.time - _jumpPressedTime > _jumpBufferTime)
            return;

        _animator.SetTrigger("Jump");
        _rb.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
    }

    void RotateDirection()
    {
        if (_moveDirection.x > 0)
        {
            _targetRotation = Quaternion.Euler(0, 0, 0);
        }
        else if (_moveDirection.x < 0)
        {
            _targetRotation = Quaternion.Euler(0, 180, 0);
        }

        transform.localRotation = Quaternion.RotateTowards(transform.localRotation, _targetRotation, 1000f * Time.deltaTime);
    }

    void OnGround()
    {
        bool lastOnGround = _isOnGround;

        _isOnGround = Physics.SphereCast(
            _checkPos.position,
            _groundCheckRadius,
            Vector3.down,
            out _groundHit,
            _groundCheckDistance,
            _groundLayerMask,
            QueryTriggerInteraction.Ignore
        );

        if (_isOnGround)
        {
            float slopeAngle = Vector3.Angle(
                _groundHit.normal,
                Vector3.up
            );

            _isOnGround = slopeAngle <= _maxSlopeAngle;
        }

        if (!lastOnGround && _isOnGround)
            _animator.SetTrigger("Land");
    }


    void StepUp()
    {
        if (!_isOnGround || _moveDirection.x == 0)
            return;

        Vector3 direction = Vector3.right * Mathf.Sign(_moveDirection.x);
        Bounds bounds = _capsule.bounds;
        float distance = bounds.extents.x + _stepForwardDistance;

        Vector3 lowOrigin = new Vector3(bounds.center.x, bounds.min.y + _stepMinHeight, bounds.center.z);
        Vector3 highOrigin = lowOrigin + Vector3.up * _stepHeight;

        if (!Physics.Raycast(lowOrigin, direction, distance, _stepLayerMask, QueryTriggerInteraction.Ignore))
            return;

        if (Physics.Raycast(highOrigin, direction, distance, _stepLayerMask, QueryTriggerInteraction.Ignore))
            return;

        Vector3 topOrigin = highOrigin + direction * distance + Vector3.up * 0.1f;

        if (!Physics.Raycast(topOrigin, Vector3.down, out RaycastHit topHit, _stepHeight + 0.1f, _stepLayerMask, QueryTriggerInteraction.Ignore))
            return;

        if (Vector3.Angle(topHit.normal, Vector3.up) > _maxSlopeAngle)
            return;

        float height = topHit.point.y - bounds.min.y;

        if (height < _stepMinHeight || height > _stepHeight)
            return;

        _rb.position += Vector3.up * height;

        Vector3 velocity = _rb.linearVelocity;
        velocity.y = 0;
        _rb.linearVelocity = velocity;
    }

    public void SetPickUpSpeed(bool pickUpPresent)
    {
        if (pickUpPresent)
            _currentSpeed = _pickUpPresentSpeed;
        else
            _currentSpeed = _speed;
    }

    void OnDestroy()
    {
        _jumpInput.action.started -= JumpButton;
    }
}
