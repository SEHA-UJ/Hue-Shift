using UnityEngine;

[CreateAssetMenu(menuName = "Hue Shift/Scene Transition")]
public class SceneTransitionData : ScriptableObject
{
    [Header("페이드")]
    [SerializeField] private Color fadeColor = Color.black;
    [SerializeField] private float fadeOutTime = 0.5f; // 화면 덮기
    [SerializeField] private float fadeInTime = 0.5f; // 화면 걷기

    [Header("로딩 화면")]
    [SerializeField] private Sprite loadingImg;
    [SerializeField] private float minLoadingTime = 1.5f; // 로딩 시간 최소 보장

    public Color FadeColor { get { return fadeColor; } }

    public float FadeOutTime { get { return fadeOutTime; } }

    public float FadeInTime { get { return fadeInTime; } }

    public Sprite LoadingImage { get { return loadingImg; } }

    public float MinLoadingTime { get { return minLoadingTime; } }

    public bool HasLoadingScreen { get { return loadingImg != null; } }
}

