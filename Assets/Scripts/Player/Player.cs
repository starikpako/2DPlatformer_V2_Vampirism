using UnityEngine;

[RequireComponent(typeof(InputService), typeof(PlayerMover), typeof(GroundChecker))]
public class Player : MonoBehaviour
{
    private InputService _input;
    private PlayerMover _mover;
    private GroundChecker _ground;

    private bool _isFacingRight = true;

    private void Awake()
    {
        _input = GetComponent<InputService>();
        _mover = GetComponent<PlayerMover>();
        _ground = GetComponent<GroundChecker>();
    }

    private void OnEnable()
    {
        if (_input != null)
            _input.JumpPressed += OnJump;
    }

    private void OnDisable()
    {
        if (_input != null)
            _input.JumpPressed -= OnJump;
    }

    private void Update()
    {
        float horizontalDirection = _input.HorizontalInput;

        _mover.Move(horizontalDirection);

        if (horizontalDirection != 0)
        {
            CheckFlip(horizontalDirection);
        }
    }

    private void OnJump()
    {
        if (_ground != null && _ground.IsGrounded)
        {
            _mover.Jump();
        }
    }

    private void CheckFlip(float direction)
    {
        if ((direction > 0 && !_isFacingRight) || (direction < 0 && _isFacingRight))
        {
            _isFacingRight = !_isFacingRight;

            Vector3 localScale = transform.localScale;
            localScale.x *= -1;
            transform.localScale = localScale;
        }
    }
}