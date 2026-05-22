using System;
using DG.Tweening;
using UnityEngine;

public class BossVisual : MonoBehaviour
{
    public Renderer armorRenderer;
    public Renderer bodyRenderer;
    public Renderer weaponRenderer;
    public Renderer wingRenderer;
    
    public BossMaterialSet phase1BossMaterial;
    public BossMaterialSet phase2BossMaterial;
    
    public Material hitArmorlMaterial;
    public Material hitBodylMaterial;
    public Material hitWingMaterial;
    public void ApplyPhase1()
    {
        bodyRenderer.sharedMaterial = phase1BossMaterial.body;
        armorRenderer.sharedMaterial = phase1BossMaterial.armor;
        weaponRenderer.sharedMaterial = phase1BossMaterial.weapon;
        wingRenderer.sharedMaterial = phase1BossMaterial.wing;
    }
    public void ApplyPhase2()
    {
        bodyRenderer.sharedMaterial = phase2BossMaterial.body;
        armorRenderer.sharedMaterial = phase2BossMaterial.armor;
        weaponRenderer.sharedMaterial = phase2BossMaterial.weapon;
        wingRenderer.sharedMaterial = phase2BossMaterial.wing;
    }

    public void AppearBoss(float duration = 3f)
    {
        Renderer[] renderers = { bodyRenderer, armorRenderer, weaponRenderer, wingRenderer };
        Sequence seq = DOTween.Sequence();
        foreach (var r in renderers)
        {
            seq.Join(r.material.DOFade(1f, duration));
        }
        seq.OnComplete(() => { ApplyPhase1(); });
    }
    public void Hit()
    {
        armorRenderer.sharedMaterial = hitArmorlMaterial;
        bodyRenderer.sharedMaterial = hitBodylMaterial;
        wingRenderer.sharedMaterial = hitWingMaterial;
    }
    public void ResetPhase1Mat()
    {
        armorRenderer.sharedMaterial = phase1BossMaterial.armor;
        bodyRenderer.sharedMaterial = phase1BossMaterial.body;
        wingRenderer.sharedMaterial = phase1BossMaterial.wing;
    }
    public void ResetPhase2Mat()
    {
        armorRenderer.sharedMaterial = phase2BossMaterial.armor;
        bodyRenderer.sharedMaterial = phase2BossMaterial.body;
        wingRenderer.sharedMaterial = phase2BossMaterial.wing;
    }
}
