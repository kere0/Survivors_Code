using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DamageTextManager : MonoBehaviour
{
    public static DamageTextManager Instance;
    private List<DamageText> damageTexts = new List<DamageText>();

    private void Awake()
    { 
        Instance = this;
    }

    private void Start()
    {
        Managers.Pool.ObjInit(Managers.Resource.Load<GameObject>("Text_Damage"), transform, count: 100);
    }

    private void LateUpdate()
    {
        if(damageTexts.Count == 0) return;
        foreach (DamageText damageText in damageTexts)
        {
            damageText.SetPosition();
        }
    }
    public void CreataeDamageText(IDamageable owner)
    {
        DamageText damageText = Managers.Resource.Instantiate("Text_Damage", transform,true).GetComponent<DamageText>();
        damageText.SetTarget(owner);
        damageTexts.Add(damageText);
        damageText.OnDead += Remove;
    }
    private void Remove(DamageText damageText)
    {
        damageText.OnDead -= Remove;
        damageTexts.Remove(damageText);
        Managers.Pool.ObjPush(damageText.gameObject);
    }
}
