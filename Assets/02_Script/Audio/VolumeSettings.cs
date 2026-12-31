using UnityEngine;
using UnityEngine.Audio;

public class VolumeSettings : MonoBehaviour
{
    private const string BgmKey = "Volume_BGM";
    private const string SfxKey = "Volume_SFX";
    private const string BgmParameter = "BGMVolume";   // 믹서 Exposed Parameter 이름과 같아야 함
    private const string SfxParameter = "SFXVolume";
    private const float DefaultVolume = 0.8f;

    private static AudioMixer mixer;

    public static bool IsLoaded { get; private set; }
    public static float Bgm { get; private set; } = DefaultVolume;
    public static float Sfx { get; private set; } = DefaultVolume;

    // 저장된 값을 불러와 믹서에 적용
    public static void Load(AudioMixer targetMixer)
    {
        mixer = targetMixer;

        Bgm = PlayerPrefs.GetFloat(BgmKey, DefaultVolume);
        Sfx = PlayerPrefs.GetFloat(SfxKey, DefaultVolume);

        Apply(BgmParameter, Bgm);
        Apply(SfxParameter, Sfx);

        IsLoaded = true;
    }

    public static void SetBgm(float volume)
    {
        Bgm = volume;
        PlayerPrefs.SetFloat(BgmKey, volume);
        Apply(BgmParameter, volume);
    }

    public static void SetSfx(float volume)
    {
        Sfx = volume;
        PlayerPrefs.SetFloat(SfxKey, volume);
        Apply(SfxParameter, volume);
    }

    // 디스크에 기록 (팝업이 닫힐 때)
    public static void Save()
    {
        PlayerPrefs.Save();
    }

    private static void Apply(string parameter, float volume)
    {
        if (mixer == null) return;

        // 믹서는 데시벨 단위: 1 → 0dB, 0.5 → 약 -6dB, 0 → -80dB(무음)
        // 그냥 곱하면 슬라이더 앞쪽에서 소리가 거의 안 줄다가 끝에서 뚝 끊김
        float decibel = -80f;
        if (volume > 0.0001f)
            decibel = Mathf.Log10(volume) * 20f;

        mixer.SetFloat(parameter, decibel);
    }
}
