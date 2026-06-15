using UnityEngine;

public class Collector : MonoBehaviour
{
    private Health _health;

    private void Awake()
    {
        _health = GetComponent<Health>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Item item))
        {
            ApplyEffect(item);
            item.PickUp();
        }
    }

    private void ApplyEffect(Item item)
    {
        switch (item.Type)
        {
            case Item.ItemType.Coin:
                Debug.Log($"Collected Coin! Value: {item.Value}");
                break;

            case Item.ItemType.Medkit:
                if (_health != null)
                {
                    _health.Heal(item.Value);
                }
                break;
        }
    }
}