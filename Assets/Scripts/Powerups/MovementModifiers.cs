using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class MovementModifiers : MonoBehaviour
{
    public float SpeedMultiplier { get; private set; } = 1f;

    private readonly Dictionary<ScriptableObject, MovementModifier> _multipliers = new();
    private readonly Dictionary<ScriptableObject, Coroutine> _timers = new();

    void OnDisable()
    {
        StopAllCoroutines();

        _multipliers.Clear();
        _timers.Clear();

        Recalculate();
    }

    public bool ApplyTemporaryMultiplier(ScriptableObject source, float multiplier, float duration)
    {
        if (!isActiveAndEnabled) return false;
        if (source == null) return false;
        if (multiplier <= 0f || duration <= 0f) return false;

        if (_timers.TryGetValue(source, out Coroutine timer))
            StopCoroutine(timer);

        _multipliers[source] = new MovementModifier (multiplier, Time.timeAsDouble + duration);

        Recalculate();

        _timers[source] = StartCoroutine(ExpireModifier(source, duration));

        return true;
    }

    public bool TryGetRemainingTime(ScriptableObject source, out float remaining)
    {
        remaining = 0f;

        if (source == null) return false;

        if (!_multipliers.TryGetValue(source, out MovementModifier modifier))
            return false;

        remaining = Mathf.Max(0f, (float)(modifier.ExpiresAt - Time.timeAsDouble));

        return remaining > 0f;
    }

    private IEnumerator ExpireModifier(ScriptableObject source, float duration)
    {
        yield return new WaitForSeconds(duration);

        _multipliers.Remove(source);
        _timers.Remove(source);

        Recalculate();
    }

    private void Recalculate()
    {
        SpeedMultiplier = 1f;

        foreach (MovementModifier modifier in _multipliers.Values)
        {
            SpeedMultiplier *= modifier.Multiplier;
        }
    }
}
