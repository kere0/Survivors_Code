using System;
using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance;
    [SerializeField] private InfiniteMapManager mapManager;
    private List<BaseMonster> monsters;
    private Dictionary<Vector2Int, List<BaseMonster>> monsterGridDic = new();
    private Dictionary<Vector2Int, List<BaseItem>> itemGridDic = new();
    int cellSize = 3;
    private Vector3 lerpedVelocity;

    public Vector2Int GetCell(Vector3 pos)
    {
        int x = Mathf.FloorToInt(pos.x / cellSize);
        int z = Mathf.FloorToInt(pos.z / cellSize);
        return  new Vector2Int(x, z);
    }

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        monsters = BattleManager.Instance.GetMonsters();
    }

    void Update()
    {
        foreach (BaseMonster monster in monsters)
        {
            UpdateGrid(monster);
        }
    }
    public void SetItemGrid(BaseItem item)
    {
        Vector2Int cell = GetCell(item.transform.position);
        if (itemGridDic.TryGetValue(cell, out List<BaseItem> itemList) == false)
        {
            itemList = new List<BaseItem>();
            itemGridDic.Add(cell, itemList);
        }
        item.currentCell = cell;
        itemList.Add(item);
    }
    public void DeleteItemGrid(BaseItem item)
    {
        Vector2Int cell = GetCell(item.transform.position);
        if (itemGridDic.TryGetValue(cell, out List<BaseItem> gridList))
        {
            gridList.Remove(item);
            if (gridList.Count == 0)
            {
                itemGridDic.Remove(item.currentCell);
            }
        }
    }
    public List<BaseItem> GetNeighorItems(Vector3 pos, float range)
    {
        Vector2Int cell = GetCell(pos);
        int cellRange = Mathf.CeilToInt(range / cellSize);
        
        List<BaseItem> result = new List<BaseItem>();
        for (int x = -cellRange; x <= cellRange; x++)
        {
            for (int y = -cellRange; y <= cellRange; y++)
            {
                Vector2Int check = new Vector2Int(cell.x + x, cell.y + y);

                if (itemGridDic.TryGetValue(check, out List<BaseItem> list))
                {
                    result.AddRange(list);
                }
            }
        }
        return result;
    }
    private void UpdateGrid(BaseMonster monster)
    {
        Vector2Int cell = GetCell(monster.transform.position);
        if (monster.currentCell != cell)
        {
            // 이전의 등록된 값 지워줌
            if (monsterGridDic.TryGetValue(monster.currentCell, out List<BaseMonster> oldList))
            {
                oldList.Remove(monster);
                if (oldList.Count == 0)
                {
                    monsterGridDic.Remove(monster.currentCell);
                }
            }
            if (monsterGridDic.TryGetValue(cell, out List<BaseMonster> list) == false)
            {
                list = new List<BaseMonster>();
                monsterGridDic.Add(cell, list);
            }
            monster.currentCell = cell;
            list.Add(monster);
        }
    }
    public void DeleteGrid(BaseMonster monster)
    {
        //Vector2Int cell = GetCell(monster.transform.position);
        Vector2Int cell = monster.currentCell;
        if (monsterGridDic.TryGetValue(cell, out List<BaseMonster> gridList))
        {
            gridList.Remove(monster);
            if (gridList.Count == 0)
            {
                monsterGridDic.Remove(monster.currentCell);
            }
        }
    }

    public List<BaseMonster> GetNeighborMonsters(Vector3 pos, float range)
    {
        Vector2Int cell = GetCell(pos);
        int cellRange = Mathf.CeilToInt(range / cellSize);
        
        List<BaseMonster> result = new List<BaseMonster>();
        for (int x = -cellRange; x <= cellRange; x++)
        {
            for (int y = -cellRange; y <= cellRange; y++)
            {
                Vector2Int check = new Vector2Int(cell.x + x, cell.y + y);

                if (monsterGridDic.TryGetValue(check, out List<BaseMonster> list))
                {
                    result.AddRange(list);
                }
            }
        }
        return result;
    }
    private void Clear()
    {
        monsterGridDic.Clear();
    }
    private void OnDrawGizmos()
    {
        if (mapManager == null || mapManager.tiles == null) return;
        Gizmos.color = Color.blue;

        float halfTile = mapManager.tileSize * 0.5f;

        foreach (GameObject tile in mapManager.tiles)
        {
            if (tile == null) continue;

            Vector3 tilePos = tile.transform.position;

            // 1. 해당 타일의 시작(Min)과 끝(Max) 지점 계산
            float minX = tilePos.x - halfTile;
            float maxX = tilePos.x + halfTile;
            float minZ = tilePos.z - halfTile;
            float maxZ = tilePos.z + halfTile;

            // 2. 루프를 돌 때 월드 좌표 격자(cellSize 단위)에 딱 맞춰서 시작
            float startX = Mathf.Ceil(minX / cellSize) * cellSize;
            float startZ = Mathf.Ceil(minZ / cellSize) * cellSize;

            for (float x = startX; x < maxX; x += cellSize)
            {
                for (float z = startZ; z < maxZ; z += cellSize)
                {
                    // 중심점 계산: 현재 칸의 시작점에서 cellSize의 절반만큼 이동
                    Vector3 center = new Vector3(x + cellSize * 0.5f, 0, z + cellSize * 0.5f);
                
                    Gizmos.DrawWireCube(center, new Vector3(cellSize, 0, cellSize));
                }
            }
        }
        // 3. 데이터가 있는 셀 (빨간색 - 이건 실제 데이터 위치니까 타일과 별개로 월드 기준)
        if (monsterGridDic != null)
        {
            Gizmos.color = Color.red;
            foreach (var kvp in monsterGridDic)
            {
                Vector2Int cell = kvp.Key;
                Vector3 center = new Vector3(
                    (cell.x * cellSize) + (cellSize * 0.5f), 
                    0, 
                    (cell.y * cellSize) + (cellSize * 0.5f)
                );
                Gizmos.DrawWireCube(center, new Vector3(cellSize, 0, cellSize));
            }
        }
    }
}
