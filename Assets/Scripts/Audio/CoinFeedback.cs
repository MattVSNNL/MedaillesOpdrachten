using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
public class CoinFeedback : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Wallet _wallet;

    [Header("Streak Settings")]
    [SerializeField, Min(1)] private int _streakTarget = 5;

    [Header("Events")]
    [SerializeField] private UnityEvent _onCoinCollected;
    [SerializeField] private UnityEvent _onStreakCollected;

    private int _streak;

    void OnEnable()
    {
        _wallet.CoinsAdded += OnCoinsAdded;
    }

    void OnDisable()
    {
        _wallet.CoinsAdded -= OnCoinsAdded;
    }

    private void OnCoinsAdded(int amount)
    {
        _onCoinCollected?.Invoke();

        _streak++;

        if (_streak < _streakTarget) return;
        _streak = 0;
        _onStreakCollected?.Invoke();
    }
}
