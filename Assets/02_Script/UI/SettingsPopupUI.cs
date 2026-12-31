using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsPopupUI : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("버튼")]
    [SerializeField] private Button closeBtn;

    void Awake()
    {
        bgmSlider.onValueChanged.AddListener(VolumeSettings.SetBgm);
        sfxSlider.onValueChanged.AddListener(VolumeSettings.SetSfx);

        closeBtn.onClick.AddListener(Close);
    }

    void OnEnable()
    {
        // GameManager 없이 스테이지를 바로 실행한 경우 여기서 불러옴
        if (!VolumeSettings.IsLoaded)
            VolumeSettings.Load(mixer);

        // 저장된 값을 슬라이더에 표시
        bgmSlider.SetValueWithoutNotify(VolumeSettings.Bgm);
        sfxSlider.SetValueWithoutNotify(VolumeSettings.Sfx);
    }
    
    // 일시정지가 풀리면서 PausePanel이 꺼질 때도 불림 → 어떻게 닫혀도 저장됨
    void OnDisable()
    {
        VolumeSettings.Save();
    }

    private void Close()
    {
        gameObject.SetActive(false);
    }
}
