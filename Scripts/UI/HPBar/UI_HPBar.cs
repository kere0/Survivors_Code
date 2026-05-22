using System;
using UnityEngine;
using UnityEngine.UI;

public class UI_HpBar : MonoBehaviour
{
    private IDamageable target;
    [SerializeField] private Image hpBarImage;
    public Action<UI_HpBar> OnDead;
    private Camera mainCam;
    private float yOffset;

    private void Awake()
    {
        mainCam = Camera.main;
    }

    private void OnDisable()
    {
        if (target != null)
        {
            target.OnHpChanged -= UpdataHP;
        }
        hpBarImage.fillAmount = 1;
        target = null;
    }

    // private void LateUpdate()
    // {
    //     SetPosition();
    // }

    public void SetPosition()
    {
        if (target == null) return;
        Vector3 worldPos = target.Position + Vector3.down * yOffset;
        Vector3 screenPos = mainCam.WorldToScreenPoint(worldPos);
        transform.position = screenPos;
    }

    public void SetTarget(IDamageable owner)
    {
        target = owner;
        yOffset = owner.Collider.bounds.extents.y;
        owner.OnHpChanged += UpdataHP;
    }
    private void UpdataHP()
    {
        if (target.CurrentHp > 0)
        {
            hpBarImage.fillAmount = target.CurrentHp / target.MaxHp;
        }
        else
        {
            hpBarImage.fillAmount = 0;
            OnDead.Invoke(this);
            //Managers.Pool.ObjPush(gameObject);
        }
    }
}
 