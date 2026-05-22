using System.Collections.Generic;
using UnityEngine;

public class CombatSystem : MonoBehaviour
{
    public static CombatSystem Instance;
    public Queue<CombatEvent> queue = new Queue<CombatEvent>();
    private int maxProcessCountPerFrame = 200;
    private void Awake()
    {
        Instance = this;
    }
    void Update()
    {
        int processedCount = 0;
        while (queue.Count > 0 && processedCount < maxProcessCountPerFrame)
        {
            CombatEvent combatEvent = queue.Dequeue();
            processedCount++;
            if (combatEvent.Damage != 0)
            {
                if (combatEvent.Receiver.CreatureType != CreatureType.player)
                {
                    Managers.Data.PlayerDatas.totalDamage += combatEvent.Damage;
                }
                combatEvent.Receiver.TakeDamage(combatEvent.Damage);
            }
            if (combatEvent.DebuffType == DebuffType.Slow)
            {
                combatEvent.Receiver.ApplyDebuff(DebuffType.Slow, combatEvent.Multiplier);
            }
        }
    }
    public void AddCombatEvent(CombatEvent combatEvent)
    {
        queue.Enqueue(combatEvent);
    }
}
