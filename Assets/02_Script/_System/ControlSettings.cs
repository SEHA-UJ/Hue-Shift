using UnityEngine;

public static class ControlSettings
{
    private const string SensitivityKey = "Control_Sensitivity";
    private const float DefaultSensitivity = 1f;

    private static bool isLoaded;
    private static float sensitivity = DefaultSensitivity;

    public static float Sensitivity
    {
        get
        {
            // 처음 읽을 때 저장값을 불러옴 → GameManager 없이 스테이지를 바로 실행해도 동작
            if (!isLoaded)
                Load();

            return sensitivity;
        }
    }

    public static void SetSensitivity(float value)
    {
        sensitivity = value;
        isLoaded = true;
        PlayerPrefs.SetFloat(SensitivityKey, value);
    }

    private static void Load()
    {
        sensitivity = PlayerPrefs.GetFloat(SensitivityKey, DefaultSensitivity);
        isLoaded = true;
    }
}
