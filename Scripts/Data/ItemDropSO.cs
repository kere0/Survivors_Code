using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(menuName = "Table/ItemDropTable")]
public class ItemDropSO : ScriptableObject
{
    public RarityProbability[] rarityProbabilities;
    [System.Serializable]
    public class RarityProbability
    {
        public ItemRarity rarity;
        public float probability;
    }
}