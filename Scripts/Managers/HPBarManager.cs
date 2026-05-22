using System;
using System.Collections.Generic;
using UnityEngine;

public class HPBarManager : MonoBehaviour
{
    public static HPBarManager Instance;
    [SerializeField] private UI_FixedHpBar bossHpBar;
    private List<UI_HpBar> hpBars = new List<UI_HpBar>();
    private void Awake()
    { 
        Instance = this;
    }

    private void LateUpdate()
    {
        if(hpBars.Count == 0) return;
        foreach (UI_HpBar hpBar in hpBars)
        {
            hpBar.SetPosition();
        }
    }

    private void SetBossHpBar(BaseMonster monster)
    {
        bossHpBar.SetTarget(monster);
    }
    public void CreataeHPBar(IDamageable owner)
    {
        UI_HpBar hpBar = Managers.Resource.Instantiate("UI_HPBar", transform,true).GetComponent<UI_HpBar>();
        hpBar.OnDead += Remove;
        hpBar.SetTarget(owner);
        hpBars.Add(hpBar);
    }

    private void Remove(UI_HpBar hpBar)
    {
        hpBar.OnDead -= Remove;
        hpBars.Remove(hpBar);
        Managers.Pool.ObjPush(hpBar.gameObject);
    }
}
