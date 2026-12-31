using UnityEngine;
using UnityEngine.UI;

public class ResultPanelUI : MonoBehaviour
{
    [Header("버튼")]
    [SerializeField] private Button retryBtn;
    [SerializeField] private Button lobbyBtn;

    void Awake()
    {
        if (retryBtn != null)
            retryBtn.onClick.AddListener(HandleRetryClicked);

        if (lobbyBtn != null)
            lobbyBtn.onClick.AddListener(HandleLobbyClicked);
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
}
