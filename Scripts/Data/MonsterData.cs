using UnityEngine;
public class MonsterData : InterfaceID
{
    public int Id;
    public string MonsterName;
    public CreatureType CreatureType;
    public float MaxHp;
    public float Damage;
    public float Speed;
    public float Radius;
    public float StoppingDistance;
    public float AttackRange;
    public float AttackInterval;
    public int ID => Id;
}
