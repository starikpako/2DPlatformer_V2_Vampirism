using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float _current;
    [SerializeField] private float _max;

    public event Action Depleted;
    public event Action<float, float> Changed;

    public float Current => _current;
    public float Max => _max;

    public void TakeDamage(float damage)
    {
        _current -= damage;

        if (_current <= 0)
        {
            _current = 0;
            Depleted?.Invoke();
        }

        Changed?.Invoke(_current, _max);
    }

    public void Heal(float amount)
    {
        _current += amount;

        if (_current > _max)
        {
            _current = _max;
        }

        Changed?.Invoke(_current, _max);
    }
}