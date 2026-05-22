using UnityEngine;

public class SuitItem : EquipmentItem
{
    protected override void Awake()
    {
        base.Awake();
        defaultPos = 0.57f;
    }
}
