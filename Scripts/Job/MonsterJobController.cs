using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

public class MonsterJobController : IDisposable
{
    // Job
    public const int HashSeedX = 73856093 ;
    public const int HashSeedY = 19349663;
    
    private NativeArray<Vector3> activeMonsterArray;
    private NativeArray<quaternion> rotationsArray;
    
    private NativeArray<float> speedsArray;
    private NativeArray<float> radiusArray;
    private NativeArray<float> stoppingDistancesArray;
    private NativeArray<int> statesArray;
    private NativeParallelMultiHashMap<int, int> gridMap;
    
    private JobHandle jobHandle;
    private NativeArray<Vector3> outPositions;
    private NativeArray<quaternion> outRotations;
    private NativeArray<Vector3> outMoveDir;
    private NativeArray<int> monsterTypeArray;
    private NativeArray<int> animatorTypeArray;
    public void SetJob(List<BaseMonster> activeMonsters)
    {
        int count = activeMonsters.Count;
        if (count == 0) return;
        activeMonsterArray = new NativeArray<Vector3>(count, Allocator.TempJob);
        rotationsArray = new NativeArray<quaternion>(count, Allocator.TempJob);
        speedsArray = new NativeArray<float>(count, Allocator.TempJob);
        radiusArray = new NativeArray<float>(count, Allocator.TempJob); 
        stoppingDistancesArray = new NativeArray<float>(count, Allocator.TempJob); 
        statesArray = new NativeArray<int>(count, Allocator.TempJob);
        monsterTypeArray = new NativeArray<int>(count, Allocator.TempJob);
        animatorTypeArray = new NativeArray<int>(count, Allocator.TempJob);

        gridMap = new NativeParallelMultiHashMap<int, int>(count, Allocator.TempJob);
        
        outPositions = new NativeArray<Vector3>(count, Allocator.TempJob);
        outRotations = new NativeArray<quaternion>(count, Allocator.TempJob);
        outMoveDir =  new NativeArray<Vector3>(count, Allocator.TempJob);
 
        for (int i = 0; i < count; i++)
        {
            Vector3 pos = activeMonsters[i].transform.position;
            int cellSize = 3;
            int x = Mathf.FloorToInt(pos.x / cellSize);
            int y = Mathf.FloorToInt(pos.z / cellSize);
            int key = (x * HashSeedX) ^ (y * HashSeedY);
            gridMap.Add(key, i);
            
            activeMonsterArray[i] = activeMonsters[i].transform.position;
            rotationsArray[i] = activeMonsters[i].transform.rotation;
            speedsArray[i] = activeMonsters[i].speed;
            radiusArray[i] = activeMonsters[i].radius; 
            stoppingDistancesArray[i] = activeMonsters[i].stoppingDistance;
            statesArray[i] = (int)activeMonsters[i].state;
            monsterTypeArray[i] = (int)activeMonsters[i].creatureType;
            animatorTypeArray[i] = (int)activeMonsters[i].animatorType;
        }
        MonsterMoveJob job = new MonsterMoveJob
        {
            GridMap = gridMap,
            AllMonsterPositions = activeMonsterArray,
            AllRotations = rotationsArray,
            AllSpeed = speedsArray,
            AllRadius = radiusArray,
            AllStoppingDistance = stoppingDistancesArray,
            AllStates = statesArray,
            AllMonsterTypes = monsterTypeArray,
            PlayerPos = PlayerController.Instance.transform.position,
            DeltaTime = Time.deltaTime,
            RVORange = 5.0f,
            OutPositions = outPositions,
            OutRotations = outRotations,
            OutMoveDir = outMoveDir,
            AllAnimatorTypes = animatorTypeArray
        };
        jobHandle = job.Schedule(count, 64);
    }

    public void CompleteMovementJob(List<BaseMonster> activeMonsters)
    {
        if (!activeMonsterArray.IsCreated) return;
        jobHandle.Complete();
        for (int i = 0; i < activeMonsters.Count; i++)
        {
            if (activeMonsters[i].animatorType == AnimatorType.MeshAnimator)
            {
                if (activeMonsters[i].state == State.Knockback)
                {
                    activeMonsters[i].AnimPlay(AnimHash.IDLE);
                    continue;
                }
                activeMonsters[i].transform.position = outPositions[i];
                activeMonsters[i].transform.rotation = outRotations[i];
                float currentSpeed = outMoveDir[i].magnitude;

                if (currentSpeed > 0.1f)
                {
                    activeMonsters[i].AnimPlay(AnimHash.MOVE);
                }
                else
                {
                    activeMonsters[i].AnimPlay(AnimHash.IDLE);
                }
            }
        }
        CleanUpLastJob();
    }
    public void CleanUpLastJob()
    {
        activeMonsterArray.Dispose();
        rotationsArray.Dispose();
        speedsArray.Dispose();
        radiusArray.Dispose();
        stoppingDistancesArray.Dispose();
        statesArray.Dispose();
        monsterTypeArray.Dispose();
        animatorTypeArray.Dispose();
        outPositions.Dispose();
        outRotations.Dispose();
        outMoveDir.Dispose();
        gridMap.Dispose();
    }

    public void Dispose()
    {
        jobHandle.Complete();
        if(activeMonsterArray.IsCreated) activeMonsterArray.Dispose();
        if(rotationsArray.IsCreated) rotationsArray.Dispose();
        if(speedsArray.IsCreated) speedsArray.Dispose();
        if(radiusArray.IsCreated) radiusArray.Dispose();
        if(stoppingDistancesArray.IsCreated) stoppingDistancesArray.Dispose();
        if(statesArray.IsCreated) statesArray.Dispose();
        if(monsterTypeArray.IsCreated) monsterTypeArray.Dispose();
        if(animatorTypeArray.IsCreated) animatorTypeArray.Dispose();
        if(gridMap.IsCreated) gridMap.Dispose();
        if(outPositions.IsCreated) outPositions.Dispose();
        if(outRotations.IsCreated) outRotations.Dispose();
        if(outMoveDir.IsCreated) outMoveDir.Dispose();
    }
}
