using System;
using UnityEngine;

[DisallowMultipleComponent]
public class Wallet : MonoBehaviour
{
    public event Action<int> BalanceChanged;
    public event Action<int> CoinsAdded;

    public int Balance => _balance;

    private int _balance;

    public void AddCoins(int amount)
    {
        if (amount <= 0) return;

        _balance += amount;

        BalanceChanged?.Invoke(_balance);
        CoinsAdded?.Invoke(amount);
    }

}
