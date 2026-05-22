using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using Random = UnityEngine.Random;

public class BattleManager : MonoBehaviour
{
    public static BattleManager Instance;
    [SerializeField] private ItemFactory itemFactory;
    [SerializeField] private MonsterSpawner monsterSpawner;
    public BossArenaManager bossArenaManager;
    [SerializeField] private UI_WarningAlarm warningAlarmUI;
    private List<BaseMonster> activeMonsters = new List<BaseMonster>();
    
    public Action<BaseMonster> OnMonsterDead;

    public Action OnBattleStart;
    public WarpEffect warpEffect;
    
    public bool isBattleStart = false;
    
    public bool isGameEnd = false;

    public float battleTime;

    private float bossAppearAlarmTime = 63.5f;
    private bool isBossAlarm = false;
    private bool isBossApear = false;
    public bool isBossDead = false;
    [SerializeField] private CinemachineCamera cinemachineCamera;
    [SerializeField] private CinemachineFollow cinemachineFollow;
    
    [SerializeField] private TextMeshProUGUI monsterCountText;
    
    private List<BaseMonster> tempSpawnList = new List<BaseMonster>();
    private Coroutine spawnCoroutine;
    private bool isStartRush = false;
    private int maxMonsterCount = 2300;
    // // Job
    private MonsterJobController monsterJobController = new MonsterJobController();
    private void Awake()
    {
        Instance = this;
    }

    public void Start()
    {
        battleTime = 60 * 2f;
        OnMonsterDead -= MonsterDead;
        OnMonsterDead += MonsterDead;
        StartCoroutine(BattleStartCoroutine());
        Init();
        monsterCountText.text = $"필드 몬스터 : 0";
    }
    private void Init()
    {
        Managers.Pool.ObjInit(Managers.Resource.Load<GameObject>("SuitPrefab"), count: 100);
        Managers.Pool.ObjInit(Managers.Resource.Load<GameObject>("BootsPrefab"), count: 100);
        Managers.Pool.ObjInit(Managers.Resource.Load<GameObject>("GunPrefab"), count: 100);
        Managers.Pool.ObjInit(Managers.Resource.Load<GameObject>("GemPrefab"),count: 200);
        Managers.Pool.ObjInit(Managers.Resource.Load<GameObject>("EnhanceStonePrefab"), count: 200);
        Managers.Pool.ObjInit(Managers.Resource.Load<GameObject>("HpItemPrefab"), count: 100);
        Managers.Pool.ObjInit(Managers.Resource.Load<GameObject>("DeadEffect"), count: 100);
        Managers.Pool.ObjInit(Managers.Resource.Load<GameObject>("BloodEffect"), count: 100);
        Managers.Pool.ObjInit(Managers.Resource.Load<GameObject>("BigBloodEffect")); 
        Managers.Pool.ObjInit(Managers.Resource.Load<GameObject>("HitEffect")); 
        Managers.Pool.ObjInit(Managers.Resource.Load<GameObject>("Flame"));
        Managers.Pool.ObjInit(Managers.Resource.Load<GameObject>("LevelUpEffect"));
        Managers.Pool.ObjInit(Managers.Resource.Load<GameObject>("Burst"));
        Managers.Pool.ObjInit(Managers.Resource.Load<GameObject>("FireBall"));
        Managers.Pool.ObjInit(Managers.Resource.Load<GameObject>("AK47_Bullet"));
        Managers.Pool.ObjInit(Managers.Resource.Load<GameObject>("AK47_Hit"));
        Managers.Pool.ObjInit(Managers.Resource.Load<GameObject>("AK47_Muzzle"));
        Managers.Pool.ObjInit(Managers.Resource.Load<GameObject>("Laser"));
        Managers.Pool.ObjInit(Managers.Resource.Load<GameObject>("Laser_Hit"));
        Managers.Pool.ObjInit(Managers.Resource.Load<GameObject>("Laser_Muzzle"));
        StageData stageData = Managers.Data.PlayerDatas.currentStageData;
        Managers.Pool.ObjInit(Managers.Resource.Load<GameObject>(Managers.Data.MonsterDatas[stageData.NormalMonster1Id].MonsterName), count: 1500);
        Managers.Pool.ObjInit(Managers.Resource.Load<GameObject>(Managers.Data.MonsterDatas[stageData.NormalMonster2Id].MonsterName), count: 300);
        Managers.Pool.ObjInit(Managers.Resource.Load<GameObject>(Managers.Data.MonsterDatas[stageData.NormalMonster3Id].MonsterName));
        Managers.Pool.ObjInit(Managers.Resource.Load<GameObject>(Managers.Data.MonsterDatas[stageData.EliteMonsterId].MonsterName));
    }
    private IEnumerator MonsterSpawnCoroutine()
    {
        float nextNormal3SpawnTime = 0f;
        float nextEliteSpawnTime = 30f;
        float normalspawnInterval = 3f;
        float lastSpawnTime = 0f;
        StageData stageData = Managers.Data.PlayerDatas.currentStageData;
        int spawnMultiplier = 1;
        while (battleTime > 0)
        {
            // 60초 러쉬 타임 시작
            if ((battleTime <= 60f && battleTime > 57f)&& isStartRush == false)
            {
                isStartRush = true;
                spawnMultiplier = 21;
            }
            // 20초 러쉬 타임 끝
            if (battleTime <= 20f && isStartRush == true)
            {
                isStartRush = false;
                spawnMultiplier = 1;
                normalspawnInterval = 3f;
            }
            // 2분부터 일반 몬스터 증가
            if (battleTime <= 60f)
            {
                normalspawnInterval = 2f;
            }
            if (Managers.Data.PlayerDatas.aliveTime >= nextEliteSpawnTime) 
            {
                MonsterSpawn(1, Managers.Data.MonsterDatas[stageData.EliteMonsterId]);
                nextEliteSpawnTime += 200f;
            }
            // 3. 10초마다 실행 (elapsedTime이 10의 배수일 때)
            if (Managers.Data.PlayerDatas.aliveTime >= nextNormal3SpawnTime)
            {
                MonsterSpawn(1, Managers.Data.MonsterDatas[stageData.NormalMonster3Id]);
                nextNormal3SpawnTime += 10f; // 다음 실행 시간 10초 뒤로 미룸
            }
            if (maxMonsterCount > activeMonsters.Count)
            {
                if (Managers.Data.PlayerDatas.aliveTime >= lastSpawnTime + normalspawnInterval)
                {
                    MonsterSpawn(5 * spawnMultiplier, Managers.Data.MonsterDatas[stageData.NormalMonster1Id]);
                    MonsterSpawn(1 * spawnMultiplier, Managers.Data.MonsterDatas[stageData.NormalMonster2Id]);
                    lastSpawnTime = Managers.Data.PlayerDatas.aliveTime;
                }
            }
            yield return null;
        }
        yield return null;
    }
    private void Update()
    {
        TimeCheck();
        if (isBossAlarm == false)
        {
            if (battleTime <= bossAppearAlarmTime)
            {
                isBossAlarm = true;
                warningAlarmUI.StartWarningAlarm();
            }
        }
        if (isBattleStart == true && activeMonsters.Count > 0)
        {
            monsterJobController.SetJob(activeMonsters);
        } 

        if (battleTime <= 0 && isBossApear == false)
        {
            isBossApear = true;
            StartCoroutine(BossSpawnCoroutine());
        }

        if (battleTime <= 0 && isBossDead == true && isGameEnd == false)
        {
            UI_BattleEndDirector.Instance.StartGameClearDirector();
        }
    }
    private void AllMonsterClear()
    {
        for (int i = activeMonsters.Count - 1; i >= 0; i--)
        {
            BaseMonster monster = activeMonsters[i];
            monster.CurrentHp = 0;
            if (monster.creatureType == CreatureType.EliteMonster)
            {
                monster.CurrentHp = 0;
                monster.OnHpChanged();
            }
            monster.isDead = true;
            GameObject go = Managers.Resource.Instantiate("DeadEffect", pooling: true);
            go.transform.position = monster.hitPos.position;
            GridManager.Instance.DeleteGrid(monster);
            activeMonsters.RemoveAt(i); 
            Managers.Pool.ObjPush(monster.gameObject);
        }
        monsterCountText.text = $"필드 몬스터 : {activeMonsters.Count}";
    }
    private void LateUpdate()
    {
        monsterJobController.CompleteMovementJob(activeMonsters);
        if (tempSpawnList.Count > 0)
        {
            RegisterMonster(tempSpawnList);
            tempSpawnList.Clear();
        }
    }
    private void TimeCheck()
    {
        if (isGameEnd == true || isBattleStart == false) return;
        float time = Time.deltaTime;
        Managers.Data.PlayerDatas.aliveTime += time;
        if (battleTime > 0)
        {
            battleTime = Mathf.Max(0, battleTime - time);
        }
    }
    private void MonsterSpawn(int num, MonsterData monsterData)
    {
        for (int i = 0; i < num; i++)
        {
            BaseMonster monster = monsterSpawner.SpanwMonster(monsterData);
            tempSpawnList.Add(monster);
        }
    }
    private void MonsterSpawn(int num, string monsterData)
    {
        for (int i = 0; i < num; i++)
        {
            BaseMonster monster = monsterSpawner.SpanwMonster(monsterData);
            tempSpawnList.Add(monster);
        }
    }
    private IEnumerator BossSpawnCoroutine()
    {
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
        }
        AllMonsterClear();
        PlayerController.Instance.isInCinematic = true;
        bossArenaManager.CreateArena(PlayerController.Instance.transform.position);
        yield return new WaitForSeconds(3.5f);
        // 비석 생성 후
        BossMonster boss = monsterSpawner.SpawnBossMonster();
        StartCoroutine(CameraDirectorCoroutine(boss.transform, 8f, 3.5f, false, false));
        tempSpawnList.Add(boss);
        boss.bossGateEffect.gameObject.SetActive(true);
        boss.bossGateEffect.transform.DOScale(2f, 2.0f).SetEase(Ease.OutBack);
        yield return new WaitForSeconds(2f);
        boss.bossVisual.AppearBoss();
        yield return new WaitForSeconds(2f);
        boss.bossGateEffect.transform.DOScale(0f, 1.5f).SetEase(Ease.InBack);
    }
    private IEnumerator BattleStartCoroutine()
    {
        PlayerController.Instance.gameObject.SetActive(false);
        UI_HUD.Instance.reloadSlider.gameObject.SetActive(false);
        warpEffect.gameObject.SetActive(true);
        warpEffect.StartEffect(PlayerController.Instance.transform.position, 2.5f);
        yield return new WaitForSeconds(2.5f);
        warpEffect.gameObject.SetActive(false);
        PlayerController.Instance.gameObject.SetActive(true);
        UI_HUD.Instance.reloadSlider.gameObject.SetActive(true);
        UI_HUD.Instance.stageInfo.transform.DOLocalMoveY(-32f, 1f).SetEase(Ease.OutQuad);
        yield return new WaitForSeconds(1.5f);
        //
        isBattleStart = true;
        OnBattleStart.Invoke();
        DamageTextManager.Instance.CreataeDamageText(PlayerController.Instance);
        Managers.Data.PlayerDatas.aliveTime += Time.deltaTime;
        spawnCoroutine = StartCoroutine(MonsterSpawnCoroutine());
    }

    public IEnumerator CameraDirectorCoroutine(Transform target, float endValue, float duration, bool isTargetSet, bool isReverse)
    {
        cinemachineCamera.Target.TrackingTarget = null;
        float targetPosition = 0;
        if (isReverse == true)
        {
            targetPosition = -6.5f;
        }
        else
        {
            targetPosition = 6.5f;
        }
        cinemachineCamera.transform.DOMoveZ(cinemachineCamera.transform.position.z + targetPosition, 2f).SetEase(Ease.OutQuad);
        DOTween.To(() => cinemachineCamera.Lens.OrthographicSize,
            x => cinemachineCamera.Lens.OrthographicSize = x,
            endValue,   // 목표 FOV
            duration     // 시간
        );
        yield return new WaitForSeconds(duration);
        if (isTargetSet == true)
        {
            cinemachineCamera.Target.TrackingTarget = target;
        }
    }
    public void RegisterMonster(BaseMonster monster)
    {
        activeMonsters.Add(monster);
        monsterCountText.text = $"필드 몬스터 : {activeMonsters.Count}";
    }
    public void RegisterMonster(List<BaseMonster> monster)
    {
        activeMonsters.AddRange(monster);
        monsterCountText.text = $"필드 몬스터 : {activeMonsters.Count}";
    }
    public List<BaseMonster> GetMonsters()
    {
        return activeMonsters;
    }
    private void MonsterDead(BaseMonster monster)
    {
        if (monster.creatureType == CreatureType.BossMonster)
        {
            itemFactory.EquipmentLegendaryItemGenerate(monster);
        }
        else
        {
            if (itemFactory.HPItemGenerate(monster) == false)
            {
                int rand = Random.Range(0, 100);
                itemFactory.GemGenerate(monster); 
                if (rand < 10)
                {
                    itemFactory.EquipmentItemGenerate(monster);
                }
                if (rand < 30)
                {
                    itemFactory.EnhanceStoneGenerate(monster);
                }
            }
        }
        Managers.Data.PlayerDatas.totalKillMonsterCount++;
        int index = activeMonsters.IndexOf(monster);
        if (index != -1)
        {
            int lastIndex = activeMonsters.Count - 1;
            if (index < lastIndex)
            {
                activeMonsters[index] = activeMonsters[lastIndex];
            }
            activeMonsters.RemoveAt(lastIndex);
        }
        monsterCountText.text = $"필드 몬스터 : {activeMonsters.Count}";
    }
    private void OnDestroy()
    {
        monsterJobController.Dispose();
    }
}
