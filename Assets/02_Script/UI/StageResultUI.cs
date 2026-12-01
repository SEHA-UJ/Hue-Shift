using UnityEngine;

public class StageResultUI : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private StageManager stage;

    [Header("패널")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject gameClearPanel;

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

        gameOverPanel.SetActive(isGameOver);
        gameClearPanel.SetActive(isGameClear);

        if (isGameClear || isGameOver)
            CursorController.Show();
    }
}
