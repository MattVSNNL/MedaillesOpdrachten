using UnityEngine;

[RequireComponent(typeof(Collider2D))]
[DisallowMultipleComponent]
public class Coin : MonoBehaviour
{

    [SerializeField, Min(1)] private int _value = 1;

    private bool _collected;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isActiveAndEnabled) return;
        if (_collected || _value <= 0) return;

        Wallet wallet = collision.GetComponentInParent<Wallet>();

        if (wallet == null) return;

        _collected = true;

        wallet.AddCoins(_value);
        Destroy(gameObject);
    }

}
