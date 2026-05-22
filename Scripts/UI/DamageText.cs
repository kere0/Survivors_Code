using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class DamageText : MonoBehaviour
{
    private IDamageable target; 
    private TextMeshProUGUI damageText;
    private float stackedDamage;
    public Action<DamageText> OnDead;
    private Camera mainCam;
    private Vector3 offset;
    private bool isDamaged = false;
    private void Awake()
    {
        TryGetComponent(out damageText);
        mainCam = Camera.main;
        damageText.enabled = false;
        isDamaged = false;
        //gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        if (target != null)
        {
            target.OnTakeDamaged -= UpdateDamageText;
        }
        stackedDamage = 0;
        target = null;
        damageText.alpha = 0;
        DOTween.Kill(damageText); 
    }
    public void SetPosition()
    {
        if (target == null) return;
        if (isDamaged == false) return;
        Vector3 worldPos = target.Collider.bounds.center;
        Vector3 screenPos = mainCam.WorldToScreenPoint(worldPos);
        transform.position = screenPos;
    }
    public void SetTarget(IDamageable owner)
    {
        target = owner;
        owner.OnTakeDamaged += UpdateDamageText;
    }
    private void UpdateDamageText(float damage)
    {
        //gameObject.SetActive(true);
        damageText.enabled = true;
        isDamaged = true;
        if (target.CurrentHp > 0)
        {
            
            stackedDamage += damage;
            damageText.text = Utils.ToUnitString(stackedDamage);
            // 1. 기존 트윈 제거
            DOTween.Kill(damageText); 
            // 2. 상태 초기화
            damageText.alpha = 1f;
            // 3. 2초 카운트다운 리셋 연출
            Sequence seq = DOTween.Sequence().SetId(damageText);
            seq.AppendInterval(1.0f).Append(DOTween.To(() => damageText.alpha, x => damageText.alpha = x, 0f, 1.0f)
                .OnComplete(() =>
                {
                    //gameObject.SetActive(false);
                    isDamaged = false;
                    damageText.enabled = false;
                    stackedDamage = 0;
                }));
        }
        if(target.CurrentHp <= 0)
        {
            OnDead.Invoke(this);
        }
    }
}
