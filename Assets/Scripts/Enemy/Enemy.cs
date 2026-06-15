using UnityEngine;

public class Enemy : MonoBehaviour
{
    private EnemyMover _mover;
    private EnemyPatrol _patrol;
    private EnemyVision _vision;
    private MeleeAttacker _attacker;
    private Flipper _flipper;

    private void Awake()
    {
        _mover = GetComponent<EnemyMover>();
        _patrol = GetComponent<EnemyPatrol>();
        _vision = GetComponent<EnemyVision>();
        _attacker = GetComponent<MeleeAttacker>();
        _flipper = GetComponent<Flipper>();
    }

    private void Update()
    {
        if (_vision.CanSeePlayer() && _vision.Target != null)
        {
            ChaseAndAttack();
        }
        else
        {
            Patrol();
        }
    }

    private void Patrol()
    {
        Vector2 target = _patrol.GetTargetPosition();
        MoveTo(target);

        if (_patrol.HasReachedPoint(transform.position))
        {
            _patrol.UpdateNextPoint();
        }
    }

    private void ChaseAndAttack()
    {
        if (_vision.Target == null)
        {
            return;
        }

        Vector2 offset = (Vector2)_vision.Target.position - (Vector2)transform.position;

        float sqrDistance = offset.sqrMagnitude;
        float sqrAttackRadius = _attacker.AttackRadius * _attacker.AttackRadius;

        if (sqrDistance <= sqrAttackRadius)
        {
            _mover.Stop();
            _attacker.Attack();
        }
        else
        {
            MoveTo(_vision.Target.position);
        }
    }

    private void MoveTo(Vector2 targetPosition)
    {
        Vector2 direction = (targetPosition - (Vector2)transform.position).normalized;

        _mover.Move(direction);
        _flipper.SetDirection(direction.x);
    }
}