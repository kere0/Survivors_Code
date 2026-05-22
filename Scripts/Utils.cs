using UnityEngine;

public static class Utils
{
    public static string ToUnitString(float number)
    {
        if (number >= 1000000) // 100만 이상
        {
            return (number / 1000000f).ToString("F1") + "m";
        }
        if (number >= 1000) // 1천 이상
        {
            return (number / 1000f).ToString("F1") + "k";
        }
        return number.ToString("F0");
    }
    public static string ToTimeString(float seconds)
    {
        int min = Mathf.FloorToInt(seconds / 60f);
        int sec = Mathf.FloorToInt(seconds % 60f);
        return string.Format("{0:00}:{1:00}", min, sec);
    }
}
