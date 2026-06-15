using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [SerializeField] private Transform _pointA;
    [SerializeField] private Transform _pointB;

    private Transform _currentTarget;
    private const float ArrivalThreshold = 0.2f;

    private void Awake()
    {
        if (_pointA != null)
        {
            _currentTarget = _pointA;
        }
        else
        {
            Debug.LogError($"{gameObject.name}: Не назначена Point A в Инспекторе!");
        }
    }

    public Vector2 GetTargetPosition()
    {
        return _currentTarget != null ? (Vector2)_currentTarget.position : (Vector2)transform.position;
    }

    public bool HasReachedPoint(Vector2 currentPosition)
    {
        if (_currentTarget == null) return false;
        return Vector2.Distance(currentPosition, _currentTarget.position) < ArrivalThreshold;
    }

    public void UpdateNextPoint()
    {
        if (_pointA == null || _pointB == null) return;
        _currentTarget = (_currentTarget == _pointA) ? _pointB : _pointA;
    }
}