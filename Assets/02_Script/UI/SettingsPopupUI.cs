using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsPopupUI : MonoBehaviour
{
    [Header("전체화면/창모드 전환")]
    [SerializeField] private Toggle fullscreenToggle;

    [Header("창 모드 해상도")]
    [SerializeField] private int windowedWidth = 1280;
    [SerializeField] private int windowedHeight = 720;

    [Header("마우스 감도")]
    [SerializeField] private Slider sensitivitySlider;
    
    [Header("사운드 조절")]
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("UI 버튼")]
    [SerializeField] private Button closeBtn;

    void Awake()
    {
        bgmSlider.onValueChanged.AddListener(VolumeSettings.SetBgm);
        sfxSlider.onValueChanged.AddListener(VolumeSettings.SetSfx);
        sensitivitySlider.onValueChanged.AddListener(ControlSettings.SetSensitivity);
        fullscreenToggle.onValueChanged.AddListener(SetFullscreen);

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

        sensitivitySlider.SetValueWithoutNotify(ControlSettings.Sensitivity);
        fullscreenToggle.SetIsOnWithoutNotify(Screen.fullScreenMode != FullScreenMode.Windowed);
    }
    
    // 일시정지가 풀리면서 PausePanel이 꺼질 때도 불림 → 어떻게 닫혀도 저장됨
    void OnDisable()
    {
        VolumeSettings.Save();
    }

    private void SetFullscreen(bool isFullscreen)
    {
        if (isFullscreen)
        {
            Resolution display = Screen.currentResolution;
            Screen.SetResolution(display.width, display.height, FullScreenMode.FullScreenWindow);
        }
        else
            Screen.SetResolution(windowedWidth, windowedHeight, FullScreenMode.Windowed);
    }

    private void Close()
    {
        gameObject.SetActive(false);
    }
}
