using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

public class StageManager : MonoBehaviour
{
    [Header("씬 진행")]
    [SerializeField] private SceneCatalog catalog;
    
    [Header("씬 오브젝트")]
    [SerializeField] private PlayerState player;

    [Header("게임오버")]
    [SerializeField] private float gameOverDelay = 2f;

    [Header("플레이어 색")]
    [SerializeField] private ColorType[] playerColors = { ColorType.Red, ColorType.Blue, ColorType.Green };


    public StageState CurrentState { get; private set; } = StageState.Playing;

    public event Action<StageState> OnStateChanged;

    public static StageManager Current { get; private set; }

    public ColorType[] GetPlayerColors()
    {
        return (ColorType[])playerColors.Clone();
    }
    
    void Awake()
    {
        Current = this;
    }

    void OnDestroy()
    {
        if (Current == this)
            Current = null;
    }

    void Start()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.SetPhase(GamePhase.Stage);

        CursorController.Hide();
    }

    void OnEnable()
    {
        player.OnDied += HandlePlayerDied;
    }

    void OnDisable()
    {
        player.OnDied -= HandlePlayerDied;
    }

    private void ChangeState(StageState newState)
    {
        if (CurrentState == newState) return;

        CurrentState = newState;
        Debug.Log($"[StageManager] 상태 변경: {newState}");
        OnStateChanged?.Invoke(newState);
    }

    private void HandlePlayerDied()
    {
        StartCoroutine(GameOverRoutine());
    }

    private IEnumerator GameOverRoutine()
    {
        yield return new WaitForSeconds(gameOverDelay);

        if (CurrentState != StageState.Playing)
            yield break;

        ChangeState(StageState.GameOver);
    }

    public IEnumerator PlayCutscene(PlayableDirector cutscene)
    {
        if (cutscene == null) yield break;

        if (CurrentState != StageState.Playing) yield break;

        ChangeState(StageState.Cutscene);
        cutscene.Play();

        yield return new WaitForSeconds((float)cutscene.duration);
    }

    public void EndCutscene()
    {
        if (CurrentState != StageState.Cutscene) return;

        ChangeState(StageState.Playing);
    }

    public void CompleteStage()
    {
        // 게임오버·일시정지 중에 들어온 클리어 요청은 무시
        if (CurrentState != StageState.Playing && CurrentState != StageState.Cutscene) return;

        ChangeState(StageState.StageClear);

        string nextScene;

        if (catalog.TryGetNextStage(gameObject.scene.name, out nextScene))
        {
            RequestLoad(nextScene);
            return;
        }

        // 다음 스테이지가 없다 = 마지막 (보스 스테이지)
        ChangeState(StageState.GameClear);
    }

    public void Retry()
    {
        RequestLoad(gameObject.scene.name);
    }

    public void GoToLobby()
    {
        RequestLoad(catalog.LobbyScene);
    }

    private void RequestLoad(string sceneName)
    {
        if (GameManager.Instance == null)
        {
            Debug.LogWarning("StageManager: 씬에 GameManager가 없어서 씬을 넘길 수 없습니다.", this);
            return;
        }

        GameManager.Instance.Loader.LoadScene(sceneName);
    }

    public void TogglePause()
    {
        if (CurrentState == StageState.Playing)
            Pause();
        else if (CurrentState == StageState.Pause)
            Resume();
    }

    public void Pause()
    {
        if (CurrentState != StageState.Playing)
            return;

        if (GameManager.Instance != null && GameManager.Instance.CurrentPhase != GamePhase.Stage)
            return;

        Time.timeScale = 0f;
        ChangeState(StageState.Pause);
    }

    public void Resume()
    {
        if (CurrentState != StageState.Pause)
            return;

        Time.timeScale = 1f;
        ChangeState(StageState.Playing);
    }
}
