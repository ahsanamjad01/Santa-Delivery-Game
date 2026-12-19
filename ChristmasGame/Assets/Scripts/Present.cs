using UnityEngine;
using System.Collections;

public class Present : MonoBehaviour
{
    private PlayerController _playerController;
    [SerializeField] private float _rejectForce = 5f;
    [SerializeField] private Vector3 _rejectForceDirection = Vector3.up;
    private Rigidbody _rb;
    [SerializeField] private int _presentIndex;
    [SerializeField] private float _waitTimeBeforeForce = 0.7f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Chimney"))
        {
                if (_playerController.CollectPresent(other.gameObject, _presentIndex) == false)
            {
                _rb.constraints = RigidbodyConstraints.FreezeAll;
                StartCoroutine(WaitAndApplyForce());
                //Debug.Log("Present rejected");
            }
            else
            {
                _rb.constraints = RigidbodyConstraints.FreezeAll;
                //Debug.Log("Present collected");
            }
        }
    }

    IEnumerator WaitAndApplyForce()
    {
        yield return new WaitForSeconds(_waitTimeBeforeForce);
        _rb.constraints = RigidbodyConstraints.None;
        _rb.AddForce(_rejectForceDirection * _rejectForce, ForceMode.Impulse);
    }

    public void SetPlayer(PlayerController playerController)
    {
        _playerController = playerController;
    }
}
