using UnityEngine;
using UnityEngine.InputSystem;

public class PickUp : MonoBehaviour
{
    [SerializeField] private float _pickUpRadius = 2f;
    [SerializeField] private float _throwForce = 5f;
    [SerializeField] private float _throwTimeMax = 1f;
    [SerializeField] private int _linePoints = 25;
    [SerializeField] private float _timeBetweenPoints = 0.1f;
    [SerializeField] private Transform _pickUpPos;
    [SerializeField] private InputActionReference _pickUpInput;
    [SerializeField] private InputActionReference _throwInput;
    [SerializeField] private LineRenderer _lineRenderer;
    private float _currentThrowTime = 0f;
    private bool _startedThrow = false;
    private PlayerController _playerController;
    private Transform _currentPickUp;
    private Vector3 _throwDirection;
    private Vector3 _mousePositionStartThrow;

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
        {
            Vector3 mousePos = Mouse.current.position.value;
            Ray ray = Camera.main.ScreenPointToRay(mousePos);
            Vector3 mouseWorldPos = ray.GetPoint(8f);
            mouseWorldPos.z = _mousePositionStartThrow.z;
            _throwDirection = (mouseWorldPos - _mousePositionStartThrow).normalized;
            _currentThrowTime = Mathf.Clamp(_currentThrowTime + Time.deltaTime, 0f, _throwTimeMax);

            _lineRenderer.positionCount = Mathf.CeilToInt(_linePoints / _timeBetweenPoints) + 1;
            Vector3 startPosition = _currentPickUp.position;
            Vector3 startVelocity = _throwForce * _throwDirection / _currentPickUp.GetComponent<Rigidbody>().mass;
            int i = 0;
            _lineRenderer.SetPosition(i, startPosition);
            for (float time = 0; time < _linePoints; time += _timeBetweenPoints)
            {
                i++;
                Vector3 point = startPosition + time * startVelocity;
                point.y = startPosition.y + startVelocity.y * time + (Physics.gravity.y / 2f * time * time);
                _lineRenderer.SetPosition(i, point);
            }
        }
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
                _currentPickUp.GetComponent<Present>().SetPlayer(_playerController);
                _currentPickUp.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
                _currentPickUp.parent = transform;
                _currentPickUp.position = _pickUpPos.position;
                _currentPickUp.rotation = Quaternion.identity;
                break;
            }
        }
    }

    void StartThrow(InputAction.CallbackContext context)
    {
        if (_currentPickUp == null)
            return;

        _lineRenderer.enabled = true;
        _startedThrow = true;
        Vector3 mousePos = Mouse.current.position.value;
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        Vector3 mouseWorldPos = ray.GetPoint(8f);
        _mousePositionStartThrow = mouseWorldPos;
    }

    void ThrowObject(InputAction.CallbackContext context)
    {
        if (_currentPickUp == null)
            return;

        _currentPickUp.parent = null;
        Rigidbody pickUpRb = _currentPickUp.GetComponent<Rigidbody>();
        pickUpRb.constraints = RigidbodyConstraints.None | RigidbodyConstraints.FreezePositionZ;
        float throwForce = (_currentThrowTime / _throwTimeMax) * _throwForce;
        _currentThrowTime = 0f;
        pickUpRb.AddForce(_throwDirection * throwForce, ForceMode.Impulse);
        _currentPickUp = null;
        _startedThrow = false;
        _lineRenderer.enabled = false;
    }

    void OnDestroy()
    {
        _pickUpInput.action.started -= PickUpObject;
        _throwInput.action.started -= StartThrow;
        _throwInput.action.canceled -= ThrowObject;
    }
}