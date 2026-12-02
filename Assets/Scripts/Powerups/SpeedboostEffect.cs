using UnityEngine;

[CreateAssetMenu(fileName = "Speed Boost", menuName = "Powerups/Speed Boost")]
public class SpeedboostEffect : PowerupEffect
{

    [SerializeField, Min(0.01f)] private float _multiplier = 2f;
    [SerializeField, Min(0.01f)] private float _duration = 10f;

    public override bool TryApply(GameObject target)
    {
        MovementModifiers modifiers = target.GetComponentInParent<MovementModifiers>();

        if (modifiers == null) return false;

        return modifiers.ApplyTemporaryMultiplier(this, _multiplier, _duration);
    }
}
