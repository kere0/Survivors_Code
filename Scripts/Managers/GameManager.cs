using System;
using UnityEngine;

public enum GameState
{
    Title,
    Hub,
    Battle
}
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public event Action OnGameStart;
    // 시작 데이터
    public bool isLoadedPrefab = false;
    public bool isLoadedSprite = false;
    public bool isLoadedSO = false;
    public bool isLoadedData = false;
    public bool isAudioClip = false;
    public bool isAllStartDataLoaded = false;
    
    // 전투 데이터
    public bool isMonsterDataLoaded = false;
    public bool isBulletDataLoaded = false;
    public bool isAllBattleDataLoaded = false;
    public GameState gameState = GameState.Title;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else 
        {
            Destroy(gameObject);
        }
    }
    public void LoadedStartData()
    {
        if (isLoadedPrefab && isLoadedData && isLoadedSprite && isLoadedSO && isAudioClip)
        {
            isAllStartDataLoaded = true;
            OnGameStart?.Invoke();
            Debug.Log("데이터 로드완료 : 게임 시작");
        }
    }

    public void LoadedBattleData()
    {
        if (isMonsterDataLoaded && isBulletDataLoaded)
        {
            isAllBattleDataLoaded = true;
            Debug.Log("데이터 로드완료 : 전투 시작");
        }
    }
}
