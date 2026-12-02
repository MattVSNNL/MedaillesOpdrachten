using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
public class TriggerZone : MonoBehaviour
{
    [Header("Trigger Settings")]

    [SerializeField] private string _targetTag = "Player";

    [SerializeField] private bool _triggerOnce = true;

    [SerializeField] private UnityEvent _onTriggered;

    private bool _triggered;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isActiveAndEnabled) return;
        if (!collision.CompareTag(_targetTag)) return;
        if (_triggerOnce && _triggered) return;

        _triggered = true;
        _onTriggered?.Invoke();
    }
}
