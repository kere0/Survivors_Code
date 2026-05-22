using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAfterImage : MonoBehaviour
{
    public MeshFilter[] ghostMeshFilters;
    public MeshRenderer[] ghostMeshRenderers;
    
    private List<Material> materials = new List<Material>();
    private void Awake()
    {
        // 런타임에 머티리얼 인스턴스를 생성해서 개별 투명도 조절 가능하게 준비
        foreach (var renderer in ghostMeshRenderers)
        {
            materials.Add(renderer.material);
        }
    }
    public void Play(float duration)
    {
        StartCoroutine(FadeOutCoroutine(duration));
    }
    private IEnumerator FadeOutCoroutine(float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(0.5f, 0f, elapsed / duration);
            
            foreach (var mat in materials)
            {
                Color c = mat.color;
                c.a = alpha;
                mat.color = c;
            }
            yield return null;
        }
        Managers.Pool.ObjPush(gameObject);
    }
}