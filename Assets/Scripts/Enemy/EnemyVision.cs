using UnityEngine;

public class EnemyVision : MonoBehaviour
{
    [SerializeField] private float _viewDistance = 5f;
    [SerializeField] private LayerMask _playerLayer;

    public Transform Target { get; private set; }

    public bool CanSeePlayer()
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, _viewDistance, _playerLayer);

        if (hit != null)
        {
            Target = hit.transform;
            return true;
        }

        Target = null;
        return false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _viewDistance);
    }
}