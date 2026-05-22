using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public enum PlayerWeaponState
{
    Default,
    Gun
}
public class PlayerController : BaseCreature
{
    public static PlayerController Instance;
    private PlayerWeaponState weaponState;
    public override float MaxHp => Managers.Data.PlayerDatas.maxHp;
    public bool isDashing = false;
    public bool isInteracting = false;
    public bool isMaintenance = false;
    public bool isInCinematic = false;
    // 컴포넌트
    private MovementComponent movementComponent;
    List<AutoAttackComponent> autoAttackComponents = new List<AutoAttackComponent>();
    public AutoAttackComponent mainAutoAttackComponent;
    private AbsorbComponent absorbComponent;
    private KnockBackComponent knockBackComponent;
    private DashComponent dashComponent;
    public Vector3 aimDir;
    [SerializeField] private Transform muzzle;
    // AbsorbComponent
    [SerializeField] private Transform absorbPos;
    public PlayerData PlayerData;
    private bool isInvincible = false;
    private WaitForSeconds wait;
    [SerializeField] private GameObject gun;

    // UI Player
    [SerializeField] private GameObject uiGun;
    [SerializeField] private Animator uiAnimator;
    
    [Header("Dash")]
    public List<SkinnedMeshRenderer> allRenderers;
    
    private static readonly int WEAPON_BLEND_MOVE = Animator.StringToHash("WeaponBlendMove");
    private static readonly int WEAPON_IDLE = Animator.StringToHash("Weapon_Idle");

    private static readonly int DEFAULT_BLEND_MOVE = Animator.StringToHash("DefaultBlendMove");
    private static readonly int DEFAULT_IDLE = Animator.StringToHash("Default_Idle");
    
    private static readonly int PLAYER_DEATH = Animator.StringToHash("Player_Death");

    public PlayerWeaponState PlayerWeaponState
    {
        get => weaponState;
        set
        {
            if (weaponState != value)
            {
                weaponState = value;
                if (value == PlayerWeaponState.Gun)
                {
                    animator.CrossFade(WEAPON_BLEND_MOVE , 0.1f);
                    uiAnimator.CrossFade(WEAPON_IDLE, 0.1f);
                    gun.SetActive(true);
                    uiGun.SetActive(true);
                }
                else
                {
                    animator.CrossFade(DEFAULT_BLEND_MOVE, 0.1f);
                    uiAnimator.CrossFade(DEFAULT_IDLE, 0.1f);
                    gun.SetActive(false);
                    uiGun.SetActive(false);
                }
            }
        }
    }
    protected override void Awake()
    {
        Instance = this;
        base.Awake();
        AddComponent();
        Init();
    }
    private void Start()
    {
        if (Managers.Data.PlayerDatas.EquipedItem.gun != null)
        {
            PlayerWeaponState = PlayerWeaponState.Gun;
        }
        else
        {
            PlayerWeaponState = PlayerWeaponState.Default;
        }
        Managers.InputManager.inputActions.Player.ShiftButton.performed += dashComponent.StartDash;
    }

    private void Init()
    {
        creatureType = CreatureType.player;
        PlayerData = Managers.Data.PlayerDatas;
        maxHp = Managers.Data.PlayerDatas.maxHp;
        currentHp = maxHp;
        isDead = false;
        wait = new WaitForSeconds(0.5f);
    }
    private void AddComponent()
    {
        movementComponent = new MovementComponent(this);
        mainAutoAttackComponent = new AutoAttackComponent(this);
        mainAutoAttackComponent.isMainWeapon = true;
        autoAttackComponents.Add(mainAutoAttackComponent);
        absorbComponent = new AbsorbComponent(this);
        knockBackComponent = new KnockBackComponent(this);
        dashComponent = new DashComponent(this);
    }
    private void Update()
    {
        if (isDead == true) return;
        if (BattleManager.Instance != null)
        {
            if (BattleManager.Instance.isGameEnd == true) return;
        }
        movementComponent.Update();
        
        if (GameManager.Instance.gameState == GameState.Battle)
        {
            if (BattleManager.Instance.isBattleStart == false) return;
            if (Managers.Data.PlayerDatas.EquipedItem.gun == null) return;
            foreach (AutoAttackComponent autoAttackComponent in autoAttackComponents)
            {
                autoAttackComponent.Update();
            }
            absorbComponent.Update();
            dashComponent.Update();
        }

        if (Managers.Data.PlayerDatas.hasReceivedStartingSet == true)
        {
            if (Input.GetKeyDown(KeyCode.Alpha0))
            {
                absorbComponent.TestLevelUp();
            }
        }
    }
    public override void ApplyKnockback(Vector3 knockDir, float knockPower, float duration)
    {
        this.knockDir = knockDir;
        this.knockPower = knockPower;
        knockTime = duration;
        elapsed = 0f;
        isKnockback = true;
    }
    public void SetAbsorb(int level)
    {
        absorbComponent.SetAbsorbLevel(level);
    }
    public void SetMainWeapon(WeaponSkill skill)
    {
        mainAutoAttackComponent.SetWeapon(skill);
    }
    public void AddAutoAttack(WeaponSkill skill)
    {
        AutoAttackComponent autoAttackComponent = new AutoAttackComponent(this);
        autoAttackComponent.SetWeapon(skill);
        autoAttackComponents.Add(autoAttackComponent);
    }
    public Transform GetMuzzle()
    {
        return muzzle;
    }

    public Transform GetAbsorb()
    {
        return absorbPos;
    }
    public override void TakeDamage(float damage)
    {
        if (isDead || isInvincible || isDashing) return;
        if (currentHp > 0)
        {
            float equipmentDefense = 0;
            if (Managers.Data.PlayerDatas.EquipedItem.suit != null)
            {
                equipmentDefense = Managers.Data.PlayerDatas.EquipedItem.suit.value;
            }
            currentHp -= damage * (100 / (100 + equipmentDefense));
            OnTakeDamaged.Invoke(damage);
            OnHpChanged?.Invoke();
            CameraShakeManager.Instance.CameraShake(0.3f , 0.5f);
            UI_HUD.Instance.bloodScreenEffect.gameObject.SetActive(true);
            UI_HUD.Instance.bloodScreenEffect.StartEffect(); 
            knockBackComponent.MonsterKonckBack();
            StartCoroutine(InvincibilityCoroutine());
        }
        if (currentHp <= 0)
        {
            Die();
        }
    }
    protected override void Die()
    {
        isDead = true;
        BattleManager.Instance.isGameEnd = true;
        animator.CrossFade(PLAYER_DEATH, 0.1f);
        UI_BattleEndDirector.Instance.StartGameOverDirector();
    }
    private IEnumerator InvincibilityCoroutine()
    {
        isInvincible = true;
        yield return wait;
        isInvincible = false;
    }

    private void OnDisable()
    {
        if (dashComponent != null)
        {
            dashComponent.OnDisable();
        }
    }
}
