using UnityEngine;
using UnityEngine.UI;

public class PauseMenuUI : MonoBehaviour
{
    [Header("팝업")]
    [SerializeField] private GameObject settingPopup;
    
    [Header("버튼")]
    [SerializeField] private Button closeBtn;
    [SerializeField] private Button retryBtn;
    [SerializeField] private Button lobbyBtn;
    [SerializeField] private Button settingBtn;

    void Awake()
    {
        closeBtn.onClick.AddListener(HandleCloseClicked);
        retryBtn.onClick.AddListener(HandleRetryClicked);
        lobbyBtn.onClick.AddListener(HandleLobbyClicked);
        settingBtn.onClick.AddListener(HandleSettingClicked);
    }

    private void HandleCloseClicked()
    {
        if (StageManager.Current == null)
            return;

        StageManager.Current.Resume();
    }
    
    private void HandleRetryClicked()
    {
        if (StageManager.Current == null)
            return;

        StageManager.Current.Retry();
    }

    private void HandleLobbyClicked()
    {
        if (StageManager.Current == null)
            return;

        StageManager.Current.GoToLobby();
    }

    private void HandleSettingClicked()
    {
        settingPopup.SetActive(true);
    }
}
