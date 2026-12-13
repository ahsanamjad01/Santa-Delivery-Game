using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float _speed = 10f;
    [SerializeField] private float _jumpForce = 5f;

    [Header("On Ground")]
    [SerializeField] private Transform _checkPos;
    [SerializeField] private float _checkRadius = 0.5f;
    [SerializeField] private LayerMask _groundLayerMask;
    [SerializeField] private Animator _animator;
    private bool _isOnGround = false;

    [Header("Input")]
    [SerializeField] private InputActionReference _moveInput;
    [SerializeField] private InputActionReference _jumpInput;
    private Vector2 _moveDirection;
    private Rigidbody _rb;

    void Start()
    {
        _moveInput.asset.Enable();
        _jumpInput.action.started += Jump;
        _rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        RotateDirection();
        OnGround();
    }

    void FixedUpdate()
    {
        Move();
    }

    void Move()
    {
        _moveDirection = _moveInput.action.ReadValue<Vector2>();
        Vector3 moveDirection = new Vector3(_moveDirection.x, 0, 0) * _speed;
        moveDirection.y = _rb.linearVelocity.y;
        _rb.linearVelocity = moveDirection;

        if (_moveDirection.x != 0)
            _animator.SetInteger("State", 1);
        else
            _animator.SetInteger("State", 0);
    }

    void Jump(InputAction.CallbackContext context)
    {
        if (!_isOnGround)
            return;

        _animator.SetTrigger("Jump");
        _rb.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
    }

    void RotateDirection()
    {
        if (_moveDirection.x > 0)
        {
            transform.localScale = new Vector3(1, transform.localScale.y, 1);
        }
        else if (_moveDirection.x < 0)
        {
            transform.localScale = new Vector3(-1, transform.localScale.y, 1);       
        }
    }

    void OnGround()
    {
        bool lastOnGround = _isOnGround;
        _isOnGround = Physics.CheckSphere(_checkPos.position, _checkRadius, _groundLayerMask);

        if (!lastOnGround == _isOnGround)
            _animator.SetTrigger("Land");
    }

    void OnDestroy()
    {
        _jumpInput.action.started -= Jump;
    }
}
