using UnityEngine;
using UnityEngine.UI;

public class LobbyMenuUI : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private LobbyManager lobby;
    
    [Header("Buttons")]
    [SerializeField] private Button playBtn;
    // [SerializeField] private Button settingBtn;
    [SerializeField] private Button quitBtn;

    void Awake()
    {
        playBtn.onClick.AddListener(HandlePlayClicked);
        // settingBtn.onClick.AddListener();
        quitBtn.onClick.AddListener(HandleQuitClicked);
    }

    private void HandlePlayClicked()
    {
        lobby.GamePlay();
    }

    // private void HandleSettingClicked(){}

    private void HandleQuitClicked()
    {
        lobby.QuitGmae();
    }
}
