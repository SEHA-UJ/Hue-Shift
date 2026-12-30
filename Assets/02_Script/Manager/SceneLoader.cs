using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [Header("화면")]
    [SerializeField] private TransitionScreen screenPrefab;

    [Header("프리셋을 안 주면 쓰는 기본 전환 (페이드)")]
    [SerializeField] private SceneTransitionData defaultTransition;

    private TransitionScreen screen;

    public bool IsLoading { get; private set; }

    public event Action OnLoadStarted; // 화면 덮기 시작
    public event Action OnLoadFinished; // 새 씬이 다 보였을 때

    void Awake()
    {
        if (screenPrefab != null)
            screen = Instantiate(screenPrefab, transform);
    }

    // transition을 생략하면 null이 들어간다 → 기본 전환(페이드)
    public void LoadScene(string sceneName, SceneTransitionData transition = null)
    {
        if (IsLoading) return;

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"SceneLoader: '{sceneName}' 씬을 로드할 수 없습니다. 이름과 Build Profiles 씬 목록을 확인하세요.", this);
            return;
        }

        if (transition == null)
            transition = defaultTransition;

        if (transition == null || screen == null)
        {
            Debug.LogError("SceneLoader: Screen Prefab 또는 Default Transition이 연결되지 않았습니다.", this);
            return;
        }

        StartCoroutine(LoadSceneRoutine(sceneName, transition));
    }

    // 공통 흐름: 덮기 → (페이드만 / 로딩 화면) → 걷기
    private IEnumerator LoadSceneRoutine(string sceneName, SceneTransitionData transition)
    {
        IsLoading = true;
        OnLoadStarted?.Invoke();
        CursorController.Hide();

        // try 안이 어떻게 끝나든 finally는 반드시 실행된다 → IsLoading이 true로 굳지 않는다
        try
        {
            StartCoroutine(FadeAudio(AudioListener.volume, 0f, transition.FadeOutTime));
            yield return screen.FadeOut(transition.FadeColor, transition.FadeOutTime);

            // 일시정지 상태에서 나가도 새 씬은 정상 속도로
            Time.timeScale = 1f;

            if (transition.HasLoadingScreen)
                yield return LoadWithLoadingScreen(sceneName, transition);
            else
                yield return SceneManager.LoadSceneAsync(sceneName);

            StartCoroutine(FadeAudio(0f, 1f, transition.FadeInTime));
            yield return screen.FadeIn(transition.FadeInTime);
        }
        finally
        {
            AudioListener.volume = 1f;
            IsLoading = false;
            OnLoadFinished?.Invoke();
        }
    }

    // 로딩 화면: 이미지 보여주기 → 로딩바 진행 → 다시 덮고 씬 켜기
    private IEnumerator LoadWithLoadingScreen(string sceneName, SceneTransitionData transition)
    {
        // 검은 화면 뒤에서 로딩 이미지를 켜고 걷어서 보여준다
        screen.ShowLoading(transition.LoadingImage);
        yield return screen.FadeIn(transition.FadeInTime);

        // 다 불러와도 바로 켜지 않고 0.9에서 기다리게 한다
        AsyncOperation loading = SceneManager.LoadSceneAsync(sceneName);
        loading.allowSceneActivation = false;

        float elapsed = 0f;
        while (loading.progress < 0.9f || elapsed < transition.MinLoadingTime)
        {
            elapsed += Time.unscaledDeltaTime;

            // 실제 진행률 (0 ~ 0.9 → 0 ~ 1)
            float loadProgress = Mathf.InverseLerp(0f, 0.9f, loading.progress);

            // 시간 진행률. 최소 시간이 0이면 나눌 수 없으니 바로 1
            float timeProgress = 1f;
            if (transition.MinLoadingTime > 0f)
            {
                timeProgress = elapsed / transition.MinLoadingTime;
            }

            // 둘 중 느린 쪽을 따라간다 → 로딩이 빨라도 바가 순간이동하지 않는다
            screen.SetProgress(Mathf.Min(loadProgress, timeProgress));

            yield return null;
        }

        // 100%를 잠깐 보여주고, 다시 덮은 상태에서 씬을 켠다
        screen.SetProgress(1f);
        yield return new WaitForSecondsRealtime(0.2f);
        yield return screen.FadeOut(transition.FadeColor, transition.FadeOutTime);

        loading.allowSceneActivation = true;
        yield return loading;

        screen.HideLoading();
    }

    private IEnumerator FadeAudio(float from, float to, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            AudioListener.volume = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }

        AudioListener.volume = to;
    }
}
