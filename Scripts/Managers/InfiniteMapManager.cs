using System;
using UnityEngine;

public class InfiniteMapManager : MonoBehaviour
{
    public GameObject[] tiles = new GameObject[9]; // 9개의 타일 (3x3 구성)
    public float tileSize = 50f; // 타일 한 변의 길이

    private Vector3[] tileDirections = new Vector3[]
    {
        new Vector3(-1, 0, 1),  new Vector3(0, 0, 1),  new Vector3(1, 0, 1),
        new Vector3(-1, 0, 0),  new Vector3(0, 0, 0),  new Vector3(1, 0, 0),
        new Vector3(-1, 0, -1), new Vector3(0, 0, -1), new Vector3(1, 0, -1)
    };
    private void Start()
    {
        Init();
    }
    private void Init()
    {
        // 처음에 3x3으로 배치
        for (int i = 0; i < tiles.Length; i++)
        {
            GameObject go = Managers.Resource.Instantiate(Managers.Data.PlayerDatas.currentStageData.GroundName);
            tiles[i] = go;
            tiles[i].transform.position = tileDirections[i] * tileSize;
        }
    }
    private void Update()
    {
        // 모든 타일을 체크하면서 플레이어와 너무 멀어지면 재배치
        if (PlayerController.Instance == null) return;
        if (BattleManager.Instance.isBattleStart == true)
        {
            foreach (GameObject tile in tiles)
            {
                RepositionTile(tile.transform);
            }
        }
    }
    void RepositionTile(Transform tileTransform)
    {
        // 플레이어와 타일 사이의 거리 차이 계산
        Vector3 diff = PlayerController.Instance.transform.position - tileTransform.position;

        float moveX = 0;
        float moveZ = 0;

        // X축 거리 체크: 타일 크기의 1.5배보다 멀어지면 반대편으로 이동
        if (Mathf.Abs(diff.x) > tileSize * 1.5f)
        {
            moveX = Mathf.Sign(diff.x) * tileSize * 3f;
        }

        // Z축 거리 체크
        if (Mathf.Abs(diff.z) > tileSize * 1.5f)
        {
            moveZ = Mathf.Sign(diff.z) * tileSize * 3f;
        }

        // 실제 이동 처리
        tileTransform.position += new Vector3(moveX, 0, moveZ);
    }
}
