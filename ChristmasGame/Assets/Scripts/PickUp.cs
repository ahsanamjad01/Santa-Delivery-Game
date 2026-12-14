using UnityEngine;
using UnityEngine.InputSystem;

public class PickUp : MonoBehaviour
{
    [SerializeField] private float _pickUpRadius = 2f;
    [SerializeField] private float _throwForce = 5f;
    [SerializeField] private Transform _pickUpPos;
    [SerializeField] private InputActionReference _pickUpInput;
    [SerializeField] private InputActionReference _throwInput;
    private Transform _currentPickUp;

    void Start()
    {
        _pickUpInput.action.started += PickUpObject;
        _throwInput.action.started += ThrowObject;
    }

    void Update()
    {
        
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
            }
        }
    }

    void ThrowObject(InputAction.CallbackContext context)
    {
        if (_currentPickUp == null)
            return;

        _currentPickUp.parent = null;
        Rigidbody pickUpRb = _currentPickUp.GetComponent<Rigidbody>();
        pickUpRb.constraints = RigidbodyConstraints.None;
        pickUpRb.AddForce((transform.right + transform.up / 2).normalized * _throwForce, ForceMode.Impulse);
        _currentPickUp = null;
    }

    void OnDestroy()
    {
        _pickUpInput.action.started -= PickUpObject;
        _throwInput.action.started -= ThrowObject;
    }
}
