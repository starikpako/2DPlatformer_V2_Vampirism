using System.Collections;
using UnityEngine;

public class GroundChecker : MonoBehaviour
{
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField] private float _checkRadius = 0.2f;
    [SerializeField] private float _checkInterval = 0.1f;
    [SerializeField] private Transform _groundPoint;

    private bool _isGrounded;

    public bool IsGrounded => _isGrounded;

    private void Start()
    {
        StartCoroutine(CheckGroundRoutine());
    }

    private IEnumerator CheckGroundRoutine()
    {
        var wait = new WaitForSeconds(_checkInterval);

        while (true)
        {
            _isGrounded = Physics2D.OverlapCircle(_groundPoint.position, _checkRadius, _groundLayer);
            yield return wait;
        }
    }
}