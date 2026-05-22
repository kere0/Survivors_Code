using System;
using UnityEngine;

public class HpItem : BaseItem
{
    [SerializeField] private GameObject podium;
    protected override void Awake() { }
    private void OnEnable()
    {
        transform.rotation = Quaternion.Euler(new Vector3(0, 90, 0));
        podium.SetActive(true);
    }
    public override void StopEffect()
    {
        podium.SetActive(false);
    }
}
