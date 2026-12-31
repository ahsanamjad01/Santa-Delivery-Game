using System;
using UnityEngine;

public class HealthManager : MonoBehaviour
{
    [SerializeField] private float _maxHealth = 100f;

    [Header("Ragdoll")]
    [SerializeField] private bool _hasRagdoll;
    [SerializeField] private GameObject _character;
    [SerializeField] private Animator _ragdoll;
    private float _health = 100f;
    [SerializeField] private CapsuleCollider[] _colliders;
    public event Action _onDie;
    public event Action _onDamage;
    private Rigidbody _rigidbody;

    void Start()
    {
        _health = _maxHealth;  
        _colliders = GetComponents<CapsuleCollider>();
        _rigidbody = GetComponent<Rigidbody>();
    }

    void Update()
    {
        
    }

    public void TakeDamage(float damage)
    {
        _health = Mathf.Clamp(_health - damage, 0, _maxHealth);
        _onDamage?.Invoke();
        if (_health <= 0f)
        {
            if (_hasRagdoll)
            {
                _character.SetActive(false);
                foreach (var collider in _colliders)
                {
                    collider.enabled = false;
                }
                _ragdoll.gameObject.SetActive(true);
                _ragdoll.enabled = false;
                _rigidbody.isKinematic = true;
                //_rigidbody.constraints = RigidbodyConstraints.None;
            }

            _onDie?.Invoke();
        }
    }
}
