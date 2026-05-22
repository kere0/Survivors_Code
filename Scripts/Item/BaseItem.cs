using System;
using UnityEngine;

public class BaseItem : MonoBehaviour
{
    public ItemInfo itemInfo;
    public float defaultPos;
    public SpriteRenderer sprite;
    public Vector2Int currentCell;
    
    protected virtual void Awake()
    {
        TryGetComponent(out sprite);
    }

    public virtual void StopEffect() { }

}
