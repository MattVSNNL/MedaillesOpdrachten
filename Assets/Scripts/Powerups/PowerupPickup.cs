using UnityEngine;

public class PowerupPickup : MonoBehaviour
{
    [SerializeField] private PowerupEffect _effect;

    private bool _collected;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isActiveAndEnabled) return;
        if (_collected || _effect == null) return;

        _collected = true;

        if (!_effect.TryApply(collision.gameObject))
        {
            _collected = false;
            return;
        }

        Destroy(gameObject);
    }
}
