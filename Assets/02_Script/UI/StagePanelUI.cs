using System;
using UnityEngine;

public class StagePanelUI : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private StageManager stage;

    [Header("패널")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject gameClearPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject settingPopup;

    void OnEnable()
    {
        stage.OnStateChanged += HandleStateChanged;
    }

    void OnDisable()
    {
        stage.OnStateChanged -= HandleStateChanged;
    }

    void Start()
    {
        HandleStateChanged(stage.CurrentState);
    }

    private void HandleStateChanged(StageState state)
    {
        bool isGameOver = state == StageState.GameOver;
        bool isGameClear = state == StageState.GameClear;
        bool isPaused = state == StageState.Pause;

        gameOverPanel.SetActive(isGameOver);
        gameClearPanel.SetActive(isGameClear);

        if (!isPaused)
            settingPopup.SetActive(false);
            
        pausePanel.SetActive(isPaused);

        if (isGameClear || isGameOver || isPaused)
            CursorController.Show();
        else if (state == StageState.Playing)
            CursorController.Hide();
    }

}
