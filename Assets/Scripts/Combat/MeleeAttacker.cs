using UnityEngine;

public class MeleeAttacker : MonoBehaviour
{
    [SerializeField] private int _damage = 10;
    [SerializeField] private float _attackRadius = 1.5f;
    [SerializeField] private Transform _attackPoint;
    [SerializeField] private LayerMask _targetLayer;
    [SerializeField] private float _attackCooldown = 1.0f;

    private float _lastAttackTime;

    public float AttackRadius => _attackRadius;

    public void Attack()
    {
        if (Time.time < _lastAttackTime + _attackCooldown)
            return;

        _lastAttackTime = Time.time;

        Collider2D[] targets = Physics2D.OverlapCircleAll(_attackPoint.position, _attackRadius, _targetLayer);
        foreach (var target in targets)
        {
            if (target.TryGetComponent(out Health health))
            {
                health.TakeDamage(_damage);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (_attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(_attackPoint.position, _attackRadius);
    }
}