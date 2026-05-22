using System;
using UnityEngine;

public class KnockBackComponent
{
    private PlayerController player;
    public KnockBackComponent(PlayerController player)
    {
        this.player = player;
    }
    public void MonsterKonckBack()
    {
        Managers.Resource.Instantiate("HitEffect", pooling: true).GetComponent<PlayerHitEffect>().SetOwner(player);
        SoundManager.Instance.PlaySFX("HitSound", 0.5f);
        foreach (BaseMonster monster in GridManager.Instance.GetNeighborMonsters(player.transform.position, 3))
        {
            monster.ApplyKnockback((monster.transform.position - player.transform.position).normalized, 5f, 1);
        }
    }
}
