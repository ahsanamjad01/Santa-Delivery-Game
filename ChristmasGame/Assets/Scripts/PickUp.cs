
using UnityEngine;
using UnityEngine.InputSystem;

public class PickUp : MonoBehaviour
{
    [SerializeField] private float _pickUpRadius = 2f;
    [SerializeField] private float _throwForce = 5f;
    [SerializeField] private Transform _pickUpPos;
    [SerializeField] private Camera _camera;
    [SerializeField] private LineRenderer _trajectoryLine;
    [SerializeField] private int _trajectoryPoints = 30;
    [SerializeField] private float _trajectoryTimeStep = 0.05f;
    [SerializeField] private InputActionReference _pickUpInput;
    [SerializeField] private InputActionReference _throwInput;
    [SerializeField] private float _minThrowForce = 2f;
    [SerializeField] private float _maxThrowForce = 12f;
    [SerializeField] private float _maxAimDistance = 5f;
    private float _currentThrowForce;
    private bool _isAiming = false;
    private Vector3 _throwDirection;
    private PlayerController _playerController;
    private Transform _currentPickUp;

    void Start()
    {
        _playerController = GetComponent<PlayerController>();
        _pickUpInput.action.started += PickUpObject;
        _throwInput.action.started += ThrowInput;
        _trajectoryLine.positionCount = 0;
        _trajectoryLine.useWorldSpace = true;
    }
    
    void Update()
    {
        if (!_isAiming || _currentPickUp == null)
            return;

        Aim();
        ShowTrajectory();

        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
            CancelAim();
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
                _currentPickUp.GetComponent<BoxCollider>().enabled = false;
                break;
            }
        }
    }

    void ThrowInput(InputAction.CallbackContext context)
    {
        if (_currentPickUp == null)
            return;

        if (!_isAiming)
        {
            _isAiming = true;
            _throwDirection = transform.right;
        }
        else
        {
            ThrowObject();
        }
    }

    void Aim()
    {
        Ray ray = _camera.ScreenPointToRay(Mouse.current.position.ReadValue());
        Plane plane = new Plane(Vector3.forward, _pickUpPos.position);

        if (plane.Raycast(ray, out float distance))
        {
            Vector3 mouseWorldPosition = ray.GetPoint(distance);
            Vector3 direction = _pickUpPos.position - mouseWorldPosition;
            direction.z = 0f;

            float aimDistance = Mathf.Clamp(direction.magnitude, 0f, _maxAimDistance);

            if (direction.sqrMagnitude > 0.01f)
            {
                float angle = Mathf.Clamp(
                    Vector3.SignedAngle(transform.right, direction.normalized, Vector3.forward),
                    -90f,
                    90f
                );

                _throwDirection = Quaternion.AngleAxis(angle, Vector3.forward) * transform.right;
            }

            _currentThrowForce = Mathf.Lerp(_minThrowForce, _maxThrowForce, aimDistance / _maxAimDistance);
        }
    }

    void ShowTrajectory()
    {
        Rigidbody rb = _currentPickUp.GetComponent<Rigidbody>();

        Vector3 startPosition = _pickUpPos.position;
        Vector3 startVelocity = _throwDirection * (_currentThrowForce / rb.mass);

        _trajectoryLine.positionCount = _trajectoryPoints;

        for (int i = 0; i < _trajectoryPoints; i++)
        {
            float time = i * _trajectoryTimeStep;

            Vector3 point = startPosition + startVelocity * time + 0.5f * Physics.gravity * time * time;

            _trajectoryLine.SetPosition(i, point);
        }
    }

    void ThrowObject()
    {
        if (_currentPickUp == null)
            return;

        _isAiming = false;
        _trajectoryLine.positionCount = 0;

        _currentPickUp.parent = null;
        Rigidbody pickUpRb = _currentPickUp.GetComponent<Rigidbody>();
        pickUpRb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY;
        _currentPickUp.rotation = Quaternion.identity;
        _currentPickUp.GetComponent<BoxCollider>().enabled = true;
        pickUpRb.AddForce(_throwDirection * _currentThrowForce, ForceMode.Impulse);
        _currentPickUp = null;
    }

    void CancelAim()
    {
        _isAiming = false;
        _trajectoryLine.positionCount = 0;
    }

    void OnDestroy()
    {
        _pickUpInput.action.started -= PickUpObject;
        _throwInput.action.started -= ThrowInput;
    }
}
