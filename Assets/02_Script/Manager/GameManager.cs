using System;
using UnityEngine;
using UnityEngine.Audio;

public class GameManager : SingletonCore<GameManager>
{
    [Header("오디오")]
    [SerializeField] private AudioMixer mainMixer; 
    
    private SceneLoader loader;
    private GamePhase pendingPhase;   // 로딩 중에 새 씬이 알려준 Phase. 로딩이 끝나면 적용

    // 씬을 넘기고 싶은 쪽은 GameManager.Instance.Loader.LoadScene(...)
    public SceneLoader Loader
    {
        get { return loader; }
    }

    public GamePhase CurrentPhase { get; private set; } = GamePhase.Lobby;

    public event Action<GamePhase> OnPhaseChanged;

    protected override void Awake()
    {
        base.Awake();

        // 중복이라 파괴될 GameManager는 구독하지 않는다
        if (Instance != this) return;

        loader = GetComponent<SceneLoader>();
        loader.OnLoadStarted += HandleLoadStarted;
        loader.OnLoadFinished += HandleLoadFinished;
    }

    void Start()
    {
        if (Instance != this) return;

        VolumeSettings.Load(mainMixer);
    }

    protected override void OnDestroy()
    {
        // 진짜 인스턴스일 때만 해제 (SingletonCore 주석의 규칙)
        if (Instance == this)
        {
            loader.OnLoadStarted -= HandleLoadStarted;
            loader.OnLoadFinished -= HandleLoadFinished;
        }

        base.OnDestroy();
    }

    // 각 씬의 매니저가 시작할 때 "여기는 ~야"라고 알린다
    public void SetPhase(GamePhase newPhase)
    {
        // 로딩 중이면 기억만 해둔다. 화면이 다 걷히기 전에 Stage가 되면 검은 화면에서 몹이 움직인다
        if (loader.IsLoading)
        {
            pendingPhase = newPhase;
            return;
        }

        ApplyPhase(newPhase);
    }

    private void HandleLoadStarted()
    {
        // 새 씬이 Phase를 안 알려주면 이전 Phase를 그대로 쓴다
        pendingPhase = CurrentPhase;

        // 전환하는 동안 입력·몹·전투 타이머를 멈춘다 (GameFlow.IsPlaying이 false)
        ApplyPhase(GamePhase.Loading);
    }

    private void HandleLoadFinished()
    {
        ApplyPhase(pendingPhase);
    }

    private void ApplyPhase(GamePhase newPhase)
    {
        if (CurrentPhase == newPhase) return;

        CurrentPhase = newPhase;
        Debug.Log($"[GameManager] Phase 변경: {newPhase}");
        OnPhaseChanged?.Invoke(newPhase);
    }
}
