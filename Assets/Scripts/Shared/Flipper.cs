using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Flipper : MonoBehaviour
{
    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void SetDirection(float direction)
    {
        if (direction > 0)
        {
            _spriteRenderer.flipX = false;
        }
        else if (direction < 0)
        {
            _spriteRenderer.flipX = true;
        }
    }
}