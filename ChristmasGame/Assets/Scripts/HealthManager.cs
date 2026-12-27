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
    public event Action _onDie;
    public event Action _onDamage;

    void Start()
    {
        _health = _maxHealth;    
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
                _ragdoll.gameObject.SetActive(true);
                _ragdoll.enabled = false;
            }

            _onDie?.Invoke();
        }
    }
}
