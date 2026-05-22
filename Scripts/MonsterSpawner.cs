using System;
using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

public class MonsterSpawner : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    private float height;
    private float weight;
    
    private void SpawnMonsterCoroutineStart()
    {
        StartCoroutine(SpawnMonsterCoroutine());

    }
    public BaseMonster SpanwMonster(MonsterData monsterData)
    {
        float spawnRange = Random.Range(25, 30);
        float fireAngle = math.PI * 2 / 30;
        int randAngle = Random.Range(0, 30);
        float randomOffset = Random.Range(-0.1f, 0.1f);
        float finalAngle = (fireAngle * randAngle) + randomOffset;
        Vector3 spawnPos = player.transform.position + new Vector3(Mathf.Cos(finalAngle) * spawnRange, 0, Mathf.Sin(finalAngle) * spawnRange);
        BaseMonster monster = Managers.Resource.Instantiate(monsterData.MonsterName, pooling: true).GetComponent<BaseMonster>();
        monster.SetData(monsterData);
        monster.transform.position = spawnPos;
        monster.player = player;
        if (monster.creatureType == CreatureType.EliteMonster)
        {
            HPBarManager.Instance.CreataeHPBar(monster);
        }
        DamageTextManager.Instance.CreataeDamageText(monster);
        return monster;
    }
    public BaseMonster SpanwMonster(string name)
    {
        float spawnRange = Random.Range(21, 27);
        float fireAngle = math.PI * 2 / 30;
        int randAngle = Random.Range(0, 30);
        float randomOffset = Random.Range(-0.1f, 0.1f);
        float finalAngle = (fireAngle * randAngle) + randomOffset;
        Vector3 spawnPos = player.transform.position + new Vector3(Mathf.Cos(finalAngle) * spawnRange, 0, Mathf.Sin(finalAngle) * spawnRange);
        BaseMonster monster = Managers.Resource.Instantiate(name, pooling: true).GetComponent<BaseMonster>();
        monster.SetData(Managers.Data.MonsterDatas[1001]);
        monster.transform.position = spawnPos;
        monster.player = player;
        //HPBarManager.Instance.CreataeHPBar(monster);
        DamageTextManager.Instance.CreataeDamageText(monster);
        return monster;
    }
    public BossMonster SpawnBossMonster()
    {
        Vector3 spawnPos = player.transform.position + new Vector3(0, 0, 6.5f);
        StageData stageData = Managers.Data.PlayerDatas.currentStageData;

        string bossName = Managers.Data.MonsterDatas[stageData.BossMonsterId].MonsterName;
        BossMonster monster = Managers.Resource.Instantiate(bossName).GetComponent<BossMonster>();
        monster.SetData(Managers.Data.MonsterDatas[stageData.BossMonsterId]);

        monster.transform.position = spawnPos;
        monster.transform.rotation = Quaternion.Euler(0, 180, 0f);
        monster.player = player;
        HPBarManager.Instance.CreataeHPBar(monster);
        DamageTextManager.Instance.CreataeDamageText(monster);
        return monster;
    }
    private IEnumerator SpawnMonsterCoroutine()
    {
        WaitForSeconds wait = new WaitForSeconds(5f);
        yield return new WaitForSeconds(3f);
        while (true)
        {
            //SpanwMonster();
            yield return wait;
        }
    }
}
