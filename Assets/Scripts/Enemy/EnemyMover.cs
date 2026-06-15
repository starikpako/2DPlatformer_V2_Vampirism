using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyMover : MonoBehaviour
{
    [SerializeField] private float _speed = 2f;
    private Rigidbody2D _rb;

    private void Awake() => _rb = GetComponent<Rigidbody2D>();

    public void Move(Vector2 direction)
    {
        _rb.linearVelocity = new Vector2(direction.x * _speed, _rb.linearVelocity.y);
    }

    public void Stop() => _rb.linearVelocity = new Vector2(0, _rb.linearVelocity.y);
}