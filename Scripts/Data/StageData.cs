using UnityEngine;
public class StageData : InterfaceID
{
    public int Id;
    public string StageName;
    public int StageIndex;
    public string GroundName;
    public int NormalMonster1Id;
    public int NormalMonster2Id;
    public int NormalMonster3Id;
    public int EliteMonsterId;
    public int BossMonsterId;
    public int ID => Id;
}
