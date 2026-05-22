using System.Runtime.CompilerServices;
using Unity.Burst;
using UnityEngine;
using UnityEngine.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

[BurstCompile]
public struct MonsterMoveJob : IJobParallelFor
{
    [ReadOnly] public NativeParallelMultiHashMap<int, int> GridMap; 
    [ReadOnly] public NativeArray<Vector3> AllMonsterPositions; // 다른 몬스터들의 위치 (RVO용)
    [ReadOnly] public NativeArray<quaternion> AllRotations;
    [ReadOnly] public NativeArray<float> AllSpeed;
    [ReadOnly] public NativeArray<float> AllRadius;
    [ReadOnly] public NativeArray<float> AllStoppingDistance;
    [ReadOnly] public NativeArray<int> AllStates;
    [ReadOnly] public NativeArray<int> AllMonsterTypes;
    [ReadOnly] public NativeArray<int> AllAnimatorTypes;

    [ReadOnly] public Vector3 PlayerPos;
    
    public NativeArray<quaternion> OutRotations;
    public NativeArray<Vector3> OutPositions;
    public NativeArray<Vector3> OutMoveDir;

    [ReadOnly] public float DeltaTime;
    
    [ReadOnly] public float RVORange;

    public void Execute(int index)
    {
        if (AllAnimatorTypes[index] != (int)AnimatorType.MeshAnimator)
        {
            return;
        }
        float3 myPos = AllMonsterPositions[index];
        float3 finalVel = float3.zero;
        float3 moveDir = float3.zero;
        if (AllStates[index] == (int)State.Move)
        {
            float3 dir = (float3)PlayerPos - myPos;
            float3 rvoForceDir = CalculateAvoidance(index, myPos);
            float sqrDistance = Vector3.SqrMagnitude(dir);
            if (sqrDistance > AllStoppingDistance[index] * AllStoppingDistance[index])
            {
                moveDir = math.normalize(dir);
            }
            else
            {
                float3 normalDir = math.normalize(dir);
                float dot = math.dot(rvoForceDir, normalDir);
                if (dot > 0)
                {
                    rvoForceDir -= normalDir * dot;
                }
            }
            finalVel = (moveDir * AllSpeed[index]) + (rvoForceDir * 1.5f);
            OutMoveDir[index] = finalVel;
            OutPositions[index] = (float3)AllMonsterPositions[index] + (finalVel * DeltaTime);
        }
        else
        {
            OutPositions[index] = myPos;
        }

        if (AllStates[index] != (int)State.Move || math.lengthsq(moveDir) <= 0.0001f)
        {
            OutRotations[index] = AllRotations[index];
        }
        else
        {
            // 이동 중일 때만 부드럽게 회전
            quaternion targetRot = quaternion.LookRotation(finalVel, math.up());
            OutRotations[index] = math.nlerp(AllRotations[index], targetRot, math.min(1.0f, 10.0f * DeltaTime));
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private float3 CalculateAvoidance(int index, float3 myPos)
    {
        float3 force = float3.zero;
        int cellSize = 3;
        
        int myX = (int)math.floor(myPos.x / cellSize);
        int myY = (int)math.floor(myPos.z / cellSize);
        int cellRange = (int)math.ceil(RVORange / cellSize);

        for (int x = -cellRange; x <= cellRange; x++)
        {
            for (int y = -cellRange; y <= cellRange; y++)
            {
                int key = ((myX + x) * MonsterJobController.HashSeedX) ^ ((myY + y) * MonsterJobController.HashSeedY);
            
                if (GridMap.TryGetFirstValue(key, out int neighborIndex, out var iterater))
                {
                    do
                    {
                        if (index == neighborIndex) continue;
                        
                        float3 neighborPos = AllMonsterPositions[neighborIndex];
                        float3 pushDir = myPos - neighborPos;
                        pushDir.y = 0; // Y축 고정
                        float sqrDist = math.lengthsq(pushDir);
                        
                        if (sqrDist > (RVORange * RVORange)) continue;
                        float minDist = AllRadius[index] + AllRadius[neighborIndex];

                        if (sqrDist < minDist * minDist && sqrDist > 0.0001f)
                        {
                            float dist = math.sqrt(sqrDist);
                            // 정규화(Normalize)해서 힘 더하기
                            force += (pushDir / dist) * (minDist - dist);
                        }
                    } while (GridMap.TryGetNextValue(out neighborIndex, ref iterater));
                }
            }
        }
        return force;
    }
}