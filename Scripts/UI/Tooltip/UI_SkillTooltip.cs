using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class UI_SkillTooltip : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI skillNameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private TextMeshProUGUI attackValueText;
    [SerializeField] private TextMeshProUGUI intervalText;
    [SerializeField] private TextMeshProUGUI maxAmmoText;
    [SerializeField] private TextMeshProUGUI reloadTime;

    public void SetTooltip(SkillInstance skill)
    {
        skillNameText.text = skill.skillName;
        descriptionText.text = skill.description;
        if (skill.skillType != SkillType.Magnet)
        {
            intervalText.gameObject.SetActive(true);
            maxAmmoText.gameObject.SetActive(true);
            reloadTime.gameObject.SetActive(true);
            if (skill.level == 0)
            {
                attackValueText.text = $"추가 공격력 : {skill.weaponSkill.skillData.damage}";
                intervalText.text = $"연사 속도 : {(1 / skill.weaponSkill.skillData.interval):F2}";
                maxAmmoText.text = $"최대 탄창 : {skill.weaponSkill.skillData.maxAmmo}";
                reloadTime.text = $"재장전 시간 : {skill.weaponSkill.skillData.reloadTime:F2}";
            }
            else
            {
                attackValueText.text = $"추가 공격력 : {skill.weaponSkill.GetDamage()}";
                intervalText.text = $"연사 속도 : {(1 / skill.weaponSkill.GetInterval()):F2}";
                maxAmmoText.text = $"최대 탄창 : {skill.weaponSkill.GetMaxAmmo()}";
                reloadTime.text = $"재장전 시간 : {skill.weaponSkill.GetReloadTime():F2}";
            }
        }
        else
        {
            attackValueText.text = $"증가 범위 : {skill.level}";
            intervalText.gameObject.SetActive(false);
            maxAmmoText.gameObject.SetActive(false);
            reloadTime.gameObject.SetActive(false);
        }
    }
}
