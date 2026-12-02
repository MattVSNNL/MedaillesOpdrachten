using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("Spawn Settings")]

    [Tooltip("Prefab is what spawns")]
    [SerializeField] private GameObject _prefab;

    [Tooltip("How many of the prefab it spawns")]
    [SerializeField] private int _amount = 5;

    [Tooltip("Positional offset between spawned objects")]
    [SerializeField] private Vector3 _spacing = Vector3.right;

    [Tooltip("Spawn prefab(s) when the game initializes")]
    [SerializeField] private bool _spawnOnStart = true;

    void Start()
    {
        if (!_spawnOnStart) return;
        Spawn();
    }

    public void Spawn()
    {
        if (_prefab == null) return;

        for (int i = 0; i < _amount; i++)
        {
            Vector3 position = transform.position + _spacing * i;

            Instantiate(_prefab, position, transform.rotation);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        for (int i = 0; i < _amount; i++)
        {
            Vector3 position = transform.position + _spacing * i;

            Gizmos.DrawWireSphere(position, 0.2f);
        }
    }
}
