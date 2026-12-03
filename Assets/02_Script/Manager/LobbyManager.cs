using System;
using UnityEngine;

public class LobbyManager : MonoBehaviour
{
    [Header("씬 진행")]
    [SerializeField] private SceneCatalog catalog;
    [SerializeField] private SceneTransitionData startTransition;
    
    void Start()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.SetPhase(GamePhase.Lobby);

        CursorController.Show();
    }

    public void GamePlay()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogWarning("LobbyManager: 씬에 GameManager가 없어서 게임을 시작할 수 없습니다.", this);
            return;
        }

        GameManager.Instance.Loader.LoadScene(catalog.FirstStage, startTransition);
    }

    public void QuitGame()
    {
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #else
        Application.Quit();
    #endif
    }
}
