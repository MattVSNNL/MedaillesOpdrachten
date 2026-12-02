
public readonly struct MovementModifier
{
    public float Multiplier { get; }
    public double ExpiresAt { get; }

    public MovementModifier(float multiplier, double expiresAt)
    {
        Multiplier = multiplier;
        ExpiresAt = expiresAt;
    }
}
