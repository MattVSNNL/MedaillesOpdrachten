using UnityEngine;
using TMPro;

[DisallowMultipleComponent]
public class CoinUI : MonoBehaviour
{
    [SerializeField] private Wallet _wallet;
    [SerializeField] private TMP_Text _text;

    void OnEnable()
    {
        _wallet.BalanceChanged += Refresh;
        Refresh(_wallet.Balance);
    }

    void OnDisable()
    {
        _wallet.BalanceChanged += Refresh;
    }

    private void Refresh(int balance)
    {
        _text.text = balance.ToString();
    }
}
