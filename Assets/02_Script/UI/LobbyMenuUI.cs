using UnityEngine;
using UnityEngine.UI;

public class LobbyMenuUI : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private LobbyManager lobby;
    [SerializeField] private GameObject settingPopup;
    
    [Header("Buttons")]
    [SerializeField] private Button playBtn;
    [SerializeField] private Button settingBtn;
    [SerializeField] private Button quitBtn;

    void Awake()
    {
        playBtn.onClick.AddListener(HandlePlayClicked);
        settingBtn.onClick.AddListener(HandleSettingClicked);
        quitBtn.onClick.AddListener(HandleQuitClicked);
    }

    private void HandlePlayClicked()
    {
        lobby.GamePlay();
    }

    private void HandleSettingClicked()
    {
        settingPopup.SetActive(true);
    }

    private void HandleQuitClicked()
    {
        lobby.QuitGame();
    }
}
