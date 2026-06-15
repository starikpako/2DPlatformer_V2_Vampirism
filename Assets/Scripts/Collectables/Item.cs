using System;
using UnityEngine;

public class Item : MonoBehaviour
{
    public enum ItemType { Coin, Medkit }

    [SerializeField] private ItemType _type;
    [SerializeField] private float _value = 10f;

    public event Action<Item> Collected;

    public ItemType Type => _type;
    public float Value => _value;

    public void PickUp()
    {
        Collected?.Invoke(this);
        Destroy(gameObject);
    }
}