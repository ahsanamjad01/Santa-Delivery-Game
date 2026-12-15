using UnityEngine;
using UnityEngine.InputSystem;

public class PickUp : MonoBehaviour
{
    [SerializeField] private float _pickUpRadius = 2f;
    [SerializeField] private float _throwForce = 5f;
    [SerializeField] private float _throwTimeMax = 1f;
    [SerializeField] private Transform _pickUpPos;
    [SerializeField] private InputActionReference _pickUpInput;
    [SerializeField] private InputActionReference _throwInput;
    private float _currentThrowTime = 0f;
    private bool _startedThrow = false;
    private PlayerController _playerController;
    private Transform _currentPickUp;

    void Start()
    {
        _playerController = GetComponent<PlayerController>();
        _pickUpInput.action.started += PickUpObject;
        _throwInput.action.started += StartThrow;
        _throwInput.action.canceled += ThrowObject;
    }
    
    void Update()
    {
        if (_startedThrow)
            _currentThrowTime = Mathf.Clamp(_currentThrowTime + Time.deltaTime, 0f, _throwTimeMax);
    }

    void PickUpObject(InputAction.CallbackContext context)
    {
        if (_currentPickUp != null)
            return;

        Collider[] colliders = Physics.OverlapSphere(_pickUpPos.position, _pickUpRadius);
        foreach (Collider collider in colliders)
        {
            if (collider.tag == "Present")
            {
                _currentPickUp = collider.transform;
                _currentPickUp.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
                _currentPickUp.parent = transform;
                _currentPickUp.position = _pickUpPos.position;
                _playerController.SetPickUpSpeed(true);
            }
        }
    }

    void StartThrow(InputAction.CallbackContext context)
    {
        _startedThrow = true;
    }

    void ThrowObject(InputAction.CallbackContext context)
    {
        if (_currentPickUp == null)
            return;

        _currentPickUp.parent = null;
        Rigidbody pickUpRb = _currentPickUp.GetComponent<Rigidbody>();
        pickUpRb.constraints = RigidbodyConstraints.None;
        float throwForce = (_currentThrowTime / _throwTimeMax) * _throwForce;
        _currentThrowTime = 0f;
        pickUpRb.AddForce((transform.right + transform.up / 2).normalized * throwForce, ForceMode.Impulse);
        _currentPickUp = null;
        _startedThrow = false;
        _playerController.SetPickUpSpeed(false);
    }

    void OnDestroy()
    {
        _pickUpInput.action.started -= PickUpObject;
        _throwInput.action.started -= StartThrow;
        _throwInput.action.canceled -= ThrowObject;
    }
}
