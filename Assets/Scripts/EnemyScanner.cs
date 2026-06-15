using UnityEngine;

public class EnemyScanner : MonoBehaviour
{
    [SerializeField] private float _radius;
    [SerializeField] private LayerMask _enemyLayer;

    public Health GetClosestEnemy()
    {
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position, _radius, _enemyLayer);
        Health closestEnemyHealth = null;
        float minDistanceSqr = float.MaxValue;

        foreach (Collider2D enemyCollider in hitEnemies)
        {
            Vector3 offset = transform.position - enemyCollider.transform.position;
            float distanceSqr = offset.sqrMagnitude;

            if (distanceSqr < minDistanceSqr)
            {
                if (enemyCollider.TryGetComponent(out Health health))
                {
                    closestEnemyHealth = health;
                    minDistanceSqr = distanceSqr;
                }
            }
        }

        return closestEnemyHealth;
    }
}
