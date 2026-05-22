using UnityEngine;

public enum DebuffType
{
    None,
    Slow
}
public struct CombatEvent
{
    public IDamageable Receiver;
    public float Damage;
    public DebuffType DebuffType;
    public float Multiplier;
}

