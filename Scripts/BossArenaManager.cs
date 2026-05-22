using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

public class BossArenaManager : MonoBehaviour
{
    public static BossArenaManager Instance;
    private float minX, maxX, minZ, maxZ;
    float[] rotations = { 45f, 135f, 45f, 135f };
    private RunestoneController[] runestones;
    private LineRenderer[] fieldLines;
    private int runestoneIndex = 4;
    public Action OnAllRunesDestroyed;
    public Vector3 offset;
    [SerializeField] private GameObject wall; 

    private Coroutine groundShakeCoroutine;
    private void Start()
    {
        Instance = this;
        runestones = new RunestoneController[4];
        fieldLines = new  LineRenderer[4];
    }

    private void CreateLine()
    {
        for (int i = 0; i < runestoneIndex; i++)
        {
            LineRenderer line = Managers.Resource.Instantiate("BossAreaLine").GetComponent<LineRenderer>();
            Vector3 startPos = runestones[i].transform.position;
            startPos.y = 1.5f;
            Vector3 endPos = runestones[(i + 1) % 4].transform.position;
            endPos.y = 1.5f;
            line.SetPosition(0, startPos);
            line.SetPosition(1, endPos);
            fieldLines[i]  = line;
        }
        wall.SetActive(true);
        wall.transform.position = offset;
    }
    public void CreateArena(Vector3 playerPos)
    {
        offset = playerPos;
        float halfWidth = 18f; // 아레나 가로 절반
        float halfHeight = 13f; // 아레나 세로 절반

        // 4개 기둥 위치 (플레이어 중심)
        minX = playerPos.x - halfWidth;
        maxX = playerPos.x + halfWidth;
        minZ = playerPos.z - halfHeight;
        maxZ = playerPos.z + halfHeight - 2;
        Vector3[] startPos = new Vector3[4] 
        {
            new Vector3(minX, -2.5f, maxZ), // 좌상 45
            new Vector3(minX, -2.5f, minZ), // 좌하 135
            new Vector3(maxX, -2.5f, minZ), // 우하 45
            new Vector3(maxX, -2.5f, maxZ), // 우상 135
        };
        Sequence arenaSeq = DOTween.Sequence();
        groundShakeCoroutine = StartCoroutine(GroundShake());
        for (int i = 0; i < runestoneIndex; i++)
        {
            RunestoneController runestone = Managers.Resource.Instantiate("RuneStone").GetComponent<RunestoneController>();
            
            runestone.transform.position = startPos[i];
            runestone.transform.rotation = Quaternion.Euler(0, rotations[i], 0);
            runestones[i] = runestone;

            Vector3 targetPos = startPos[i];
            targetPos.y = 0f;
            arenaSeq.Join(runestones[i].transform.DOMove(targetPos, 3f).SetEase(Ease.OutQuad));
        }

        arenaSeq.AppendCallback(() =>
        {
            StopCoroutine(groundShakeCoroutine);
            groundShakeCoroutine = null;
        });
        arenaSeq.AppendInterval(1f);
        arenaSeq.OnComplete(CreateLine);
    }
    private IEnumerator GroundShake()
    {
        WaitForSeconds wait = new WaitForSeconds(0.15f);
        while (true)
        {
            CameraShakeManager.Instance.CameraShake(0.09f, 0.15f);
            yield return wait;
        }
    }
    public Vector3 GetRandomPosInArena(int offset)
    {
        float x = Random.Range(minX + offset, maxX - offset);
        float z = Random.Range(minZ + offset, maxZ - offset);
        return new Vector3(x, 0f, z); 
    }
    private void DestroyRuneStone(RunestoneController runestone)
    {
        runestoneIndex--;
        runestone.onDestroy -= DestroyRuneStone;
        if (runestoneIndex == 0)
        {
            OnAllRunesDestroyed?.Invoke();
        }
    }
    public void ActiveRune()
    {
        for (int i = 0; i < runestones.Length; i++)
        {
            runestones[i].Collider.enabled = true;
            runestones[i].ToggleRuneStone(true);
            runestones[i].onDestroy += DestroyRuneStone;
            HPBarManager.Instance.CreataeHPBar(runestones[i]);
            DamageTextManager.Instance.CreataeDamageText(runestones[i]);
        }
    }
}
