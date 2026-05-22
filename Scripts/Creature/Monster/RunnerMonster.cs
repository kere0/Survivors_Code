using UnityEngine;

public class RunnerMonster : BaseMonster
{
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
    private void MoveState() { }
    public override void TakeDamage(float damage)
    {
        if (isDead == true) return;
        if (currentHp > 0)
        {
            meshAnimator.OnHit();
            currentHp -= damage;
            OnTakeDamaged.Invoke(damage);
            OnHpChanged?.Invoke();
        }
        if (currentHp <= 0)
        {
            meshAnimator.ResetMaterial();
            Die();
        }
    }
}
