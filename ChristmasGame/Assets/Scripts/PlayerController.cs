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
    [SerializeField] private float _coyoteTime = 0.1f;
    [SerializeField] private ParticleSystem _walkParticles;
    [SerializeField] private ParticleSystem _jumpLandParticles;
    private bool _walkParticlesEmitting;
    
    private float _lastGroundedTime = -10f;
    private float _lastJumpTime = -10f;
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
    [SerializeField] private int _stepRayCount = 5;
    [SerializeField] private LayerMask _stepLayerMask;
    
    private bool _isStepping;

    [Header("Input")]
    [SerializeField] private InputActionReference _moveInput;
    [SerializeField] private InputActionReference _jumpInput;
    private Vector2 _moveDirection;
    private Rigidbody _rb;
    private Quaternion _targetRotation;

    [Header("Chimney Settings")]
    [SerializeField] private GameObject[] _chimneys;

    private bool _isDead;

    void Start()
    {
        _isDead = false;
        _moveInput.asset.Enable();
        _jumpInput.action.Enable();
        _jumpInput.action.started += JumpButton;
        _rb = GetComponent<Rigidbody>();
        _currentSpeed = _speed;
    }

    void Update()
    {
        _moveDirection = _moveInput.action.ReadValue<Vector2>(); // i mved it into update cause input should be rad in update not fixed update i think
    }

    void FixedUpdate()
    {
        if (_isDead)
        {
            if (_walkParticles != null && _walkParticlesEmitting)
            {
                _walkParticles.Stop(false, ParticleSystemStopBehavior.StopEmitting);
                _walkParticlesEmitting = false;
            }

            return;
        }

        OnGround();
        Jump();
        StepUp();
        Move();
        RotateDirection();
    }

    void Move()
    {
        float _Animspeed = Mathf.Abs(_rb.linearVelocity.x); // I added this to make palyer stop moving when at the wall

        Vector3 moveDirection = new Vector3(_moveDirection.x, 0, 0) * _speed;
        moveDirection.y = _rb.linearVelocity.y;
    
        if (_isOnGround && _rb.linearVelocity.y <= 0.01f)
            moveDirection = Vector3.ProjectOnPlane(Vector3.right * _moveDirection.x, _groundHit.normal).normalized * Mathf.Abs(_moveDirection.x) * _speed;
    
        if (!_isOnGround)
            moveDirection.x = Mathf.MoveTowards(_rb.linearVelocity.x, moveDirection.x, _airSmoothness * Time.fixedDeltaTime);
    
        _rb.linearVelocity = moveDirection;
    
        if (_moveDirection.x != 0 && _Animspeed > 0.1f)
            _animator.SetInteger("State", 1);
        else
            _animator.SetInteger("State", 0);

        bool shouldEmitWalkParticles = _isOnGround && _moveDirection.x != 0 && Mathf.Abs(_rb.linearVelocity.x) > 0.1f;
        if (_walkParticles != null && shouldEmitWalkParticles != _walkParticlesEmitting)
        {
            if (shouldEmitWalkParticles)
                _walkParticles.Play();
            else
                _walkParticles.Stop(false, ParticleSystemStopBehavior.StopEmitting);

            _walkParticlesEmitting = shouldEmitWalkParticles;
        }
    }

    void JumpButton(InputAction.CallbackContext context)
    {
        _jumpPressedTime = Time.time;
    }

    void Jump()
    {
        if (Time.time - _lastGroundedTime > _coyoteTime || Time.time - _jumpPressedTime > _jumpBufferTime)
            return;

        _jumpPressedTime = -10f;
        _lastGroundedTime = -10f;
        _lastJumpTime = Time.time;

        Vector3 velocity = _rb.linearVelocity;
        velocity.y = 0;
        _rb.linearVelocity = velocity;

        _animator.SetTrigger("Jump");
        if (_jumpLandParticles != null)
            _jumpLandParticles.Play();
        _rb.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
        _isOnGround = false;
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

        transform.localRotation = Quaternion.RotateTowards(transform.localRotation, _targetRotation, 1000f * Time.fixedDeltaTime);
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

        if (Time.time - _lastJumpTime < 0.15f)
            _isOnGround = false;
        
        if (_isOnGround)
            _lastGroundedTime = Time.time;

        if (!lastOnGround && _isOnGround)
        {
            _animator.SetTrigger("Land");
            if (_jumpLandParticles != null)
                _jumpLandParticles.Play();
        }
    }

    public bool CollectPresent(GameObject Chimney, int presentIndex)
    {
        if (presentIndex < 0 || presentIndex >= _chimneys.Length)
            return false;
            
        GameObject chimney = _chimneys[presentIndex];
        if (chimney == null)
            return false;

        if (chimney != Chimney)
            return false;

        return true;
    }

    void StepUp()
    {
        if (_moveDirection.x == 0)
            return;
    
        Vector3 direction = Vector3.right * Mathf.Sign(_moveDirection.x);
        Bounds bounds = _capsule.bounds;
        float distance = bounds.extents.x + _stepForwardDistance + 0.1f;
        bool found = false;
        RaycastHit stepHit = default;
    
        for (int i = 0; i < _stepRayCount; i++)
        {
            float height = Mathf.Lerp(_stepMinHeight, _stepHeight, i / (float)(_stepRayCount - 1));
            Vector3 origin = new Vector3(bounds.center.x - direction.x * 0.1f, bounds.min.y + height, bounds.center.z);
    
            if (!Physics.Raycast(origin, direction, out RaycastHit hit, distance, _stepLayerMask, QueryTriggerInteraction.Ignore))
                continue;
    
            if (Vector3.Angle(hit.normal, Vector3.up) <= _maxSlopeAngle)
                continue;
    
            if (i == _stepRayCount - 1)
                return;
    
            found = true;
            stepHit = hit;
        }
    
        if (!found)
            return;
    
        Vector3 topOrigin = new Vector3(stepHit.point.x + direction.x * 0.05f, bounds.min.y + _stepHeight + 0.1f, bounds.center.z);
    
        if (!Physics.Raycast(topOrigin, Vector3.down, out RaycastHit topHit, _stepHeight + 0.1f, _stepLayerMask, QueryTriggerInteraction.Ignore))
            return;
    
        if (Vector3.Angle(topHit.normal, Vector3.up) > _maxSlopeAngle)
            return;
    
        float stepAmount = topHit.point.y - bounds.min.y;
    
        if (stepAmount < _stepMinHeight || stepAmount > _stepHeight)
            return;
    
        _rb.position += Vector3.up * stepAmount;
    
        Vector3 velocity = _rb.linearVelocity;
        velocity.y = 0;
        _rb.linearVelocity = velocity;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Ragdoll")
        {
            GetComponent<HealthManager>().TakeDamage(100);
            _isDead = true;
        }
    }

    void OnDestroy()
    {
        _jumpInput.action.started -= JumpButton;
    }
}
