using UnityEngine;
using TMPro;

public class FPSCounter : MonoBehaviour
{
    public TextMeshProUGUI fpsText; // 연결할 TMP 텍스트
    
    private float averageTime = 0.0f;
    private float updateInterval = 0.5f; // FPS를 갱신할 주기 (0.5초)
    private float timer = 0.0f;

    void Update()
    {
        // 프레임 간격 누적
        averageTime += (Time.unscaledDeltaTime - averageTime) * 0.1f;
        timer += Time.unscaledDeltaTime;

        // 설정한 주기마다 UI 텍스트 갱신
        if (timer >= updateInterval)
        {
            float msec = averageTime * 1000.0f;
            float fps = 1.0f / averageTime;
            
            // 소수점 첫째 자리까지만 표시 (예: 60.5 FPS)
            fpsText.text = $"FPS : {fps:0.0}";
            timer = 0.0f;
        }
    }
}