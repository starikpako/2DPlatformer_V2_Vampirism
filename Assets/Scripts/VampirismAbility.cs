using System;
using System.Collections;
using UnityEngine;

public class VampirismAbility : MonoBehaviour
{
    private const float ZeroValue = 0f;

    [SerializeField] private float _drainRate;
    [SerializeField] private float _activeDuration;
    [SerializeField] private float _cooldownDuration;
    [SerializeField] private Health _playerHealth;
    [SerializeField] private EnemyScanner _scanner;

    private bool _isActive;
    private bool _isOnCooldown;

    public event Action<float> RatioChanged;
    public event Action Started;
    public event Action Ended;

    public void TryActivate()
    {
        if (!_isActive && !_isOnCooldown)
        {
            StartCoroutine(AbilityRoutine());
        }
    }

    private IEnumerator AbilityRoutine()
    {
        _isActive = true;
        Started?.Invoke();

        float activeTimer = _activeDuration;

        while (activeTimer > ZeroValue)
        {
            activeTimer -= Time.deltaTime;
            RatioChanged?.Invoke(activeTimer / _activeDuration);

            DrainHealth();

            yield return null;
        }

        _isActive = false;
        Ended?.Invoke();

        StartCoroutine(CooldownRoutine());
    }

    private IEnumerator CooldownRoutine()
    {
        _isOnCooldown = true;
        float cooldownTimer = ZeroValue;

        while (cooldownTimer < _cooldownDuration)
        {
            cooldownTimer += Time.deltaTime;
            RatioChanged?.Invoke(cooldownTimer / _cooldownDuration);
            yield return null;
        }

        _isOnCooldown = false;
    }

    private void DrainHealth()
    {
        Health enemyHealth = _scanner.GetClosestEnemy();

        if (enemyHealth != null)
        {
            float drainedAmount = _drainRate * Time.deltaTime;
            float actualDamage = Mathf.Min(drainedAmount, enemyHealth.Current);

            if (actualDamage > ZeroValue)
            {
                enemyHealth.TakeDamage(actualDamage);
                _playerHealth.Heal(actualDamage);
            }
        }
    }
}