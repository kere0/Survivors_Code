using TopsonGames.MeshAnimationSystem;
using UnityEngine;

public class GolemMonster : BaseMonster
{
    public MeshAnimator armorMeshAnimator;
    protected override void Start()
    {
        base.Start();
        animatorType = AnimatorType.MeshAnimator;
    }
    protected override void Tick()
    {
        switch (state)
        {
            case State.Move:
                MoveState();
                break;
            case State.Knockback:
                UpdateKnockBack();
                break;
        }
    }
    private void MoveState()
    {
    }
    public override void AnimPlay(int animHashName)
    {
        meshAnimator.Play(animHashName);
        armorMeshAnimator.Play(animHashName);
    }

    public override void TakeDamage(float damage)
    {
        if (isDead == true) return;
        if (currentHp > 0)
        {
            meshAnimator.OnHit();
            armorMeshAnimator.OnHit();
            currentHp -= damage;
            OnTakeDamaged.Invoke(damage);
            OnHpChanged?.Invoke();
        }
        if (currentHp <= 0)
        {
            meshAnimator.ResetMaterial();
            armorMeshAnimator.ResetMaterial();
            Die();
        }
    }
}
