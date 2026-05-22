using System;
using UnityEngine;

public class GunItem : EquipmentItem
{
    protected override void Awake()
    {
        base.Awake();
        defaultPos = 0.25f;
    }
}
