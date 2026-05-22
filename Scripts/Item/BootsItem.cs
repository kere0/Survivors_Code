using System;
using UnityEngine;

public class BootsItem : EquipmentItem
{
    protected override void Awake()
    {
        base.Awake();
        defaultPos = 0.43f;
    }
}
