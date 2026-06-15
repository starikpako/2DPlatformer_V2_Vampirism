using System;
using UnityEngine;

public class InputService : MonoBehaviour
{
    private const string HorizontalAxis = "Horizontal";
    private const int PrimaryActionIndex = 0;
    private const KeyCode JumpButton = KeyCode.Space;
    private const KeyCode AttackButton = KeyCode.F;
    private const KeyCode VampirismButton = KeyCode.V;

    [SerializeField] private VampirismAbility _vampirismAbility;

    public event Action JumpPressed;
    public event Action AttackPressed;

    public float HorizontalInput { get; private set; }

    private void Update()
    {
        HorizontalInput = Input.GetAxisRaw(HorizontalAxis);

        if (Input.GetKeyDown(JumpButton))
            JumpPressed?.Invoke();

        if (Input.GetKeyDown(AttackButton) || Input.GetMouseButtonDown(PrimaryActionIndex))
            AttackPressed?.Invoke();

        if (Input.GetKeyDown(VampirismButton))
            _vampirismAbility.TryActivate();
    }
}