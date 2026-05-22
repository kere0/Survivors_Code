using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UI_FixedHpBar : MonoBehaviour
{
    private IDamageable target;
    [SerializeField] private Image hpBarImage;
    [SerializeField] private TextMeshProUGUI hpBarText;
    
    private void OnDisable()
    {
        hpBarImage.fillAmount = 1;
        target = null;
    }
    public void SetTarget(IDamageable owner)
    {
        target = owner;
        UpdateHP();
        owner.OnHpChanged -= UpdateHP;
        owner.OnHpChanged += UpdateHP;
    }
    private void UpdateHP()
    {
        if (target.CurrentHp > 0)
        {
            hpBarImage.fillAmount = target.CurrentHp / target.MaxHp;
            hpBarText.text = $"{target.CurrentHp.ToString("0.#")} / {target.MaxHp}";
        }
        if (target.CurrentHp <= 0)
        {
            hpBarImage.fillAmount = 0;
            hpBarText.text = $"0 / {target.MaxHp}";

            if (target.CreatureType == CreatureType.BossMonster)
            {
                Managers.Pool.ObjPush(gameObject);
            }
        }
    }
}
