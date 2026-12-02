using UnityEngine;
using TMPro;

[DisallowMultipleComponent]
public class PowerupUI : MonoBehaviour
{
    [Header("References")]

    [SerializeField] private MovementModifiers _modifiers;
    [SerializeField] private TMP_Text _countdownText;

    [Header("Effect Settings")]
    [Tooltip("The effect whose duration should be displayed")]
    [SerializeField] private PowerupEffect _effect;

    private int _lastSeconds = -1;

    void OnEnable()
    {
        _lastSeconds = -1;
        Refresh();
    }

    void Update()
    {
        Refresh();
    }

    private void Refresh()
    {
        if (_modifiers == null || _countdownText == null)
            return;

        bool active = _modifiers.TryGetRemainingTime(_effect, out float remaining);

        int seconds = active ? Mathf.CeilToInt(remaining) : 0;

        if (seconds == _lastSeconds) return;

        _lastSeconds = seconds;
        _countdownText.gameObject.SetActive(seconds > 0);

        if (seconds > 0)
            _countdownText.text = seconds.ToString();
    }
}
