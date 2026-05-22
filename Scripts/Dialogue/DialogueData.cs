using UnityEngine;

public class DialogueData : InterfaceID
{
    public int Id;          // 대화 고유 번호
    public string Context;   // 대사 내용
    public string Action;    // 대화 후 실행할 액션
    public bool IsAuto;
    public int ID => Id;
}
