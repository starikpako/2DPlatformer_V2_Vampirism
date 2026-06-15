using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private Item _prefab;
    [SerializeField] private float _spawnDelay = 2f;

    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        var wait = new WaitForSeconds(_spawnDelay);

        while (true)
        {
            Spawn();
            yield return wait;
        }
    }

    private void Spawn()
    {
        Item item = Instantiate(_prefab, transform.position, Quaternion.identity);
        item.Collected += OnItemCollected;
    }

    private void OnItemCollected(Item item)
    {
        item.Collected -= OnItemCollected;
    }
}