using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TransitionScreen : MonoBehaviour
{
    [Header("페이드")]
    [SerializeField] private Image fadeImage;

    [Header("로딩화면")]
    [SerializeField] private GameObject loadingRoot;   // 로딩 이미지 + 로딩바를 한 번에 켜고 끄는 부모
    [SerializeField] private Image loadingImg;
    [SerializeField] private Slider loadingBar;

    void Awake()
    {
        fadeImage.gameObject.SetActive(false);
        loadingRoot.SetActive(false);
    }

    // 화면 덮기 (투명 -> 검정)
    public IEnumerator FadeOut(Color color, float duration)
    {
        color.a = fadeImage.color.a;
        fadeImage.color = color;
        yield return Fade(0f, 1f, duration);
    }

    // 화면 걷어내기 (검정 -> 투명)
    public IEnumerator FadeIn(float duration)
    {
        yield return Fade(1f, 0f, duration);
    }

    public void ShowLoading(Sprite image)
    {
        loadingImg.sprite = image;
        loadingBar.value = 0f;
        loadingRoot.SetActive(true);
    }

    public void SetProgress(float progress)
    {
        loadingBar.value = Mathf.Clamp01(progress);
    }

    public void HideLoading()
    {
        loadingRoot.SetActive(false);
    }
    
    private IEnumerator Fade(float from, float to, float duration)
    {
        fadeImage.gameObject.SetActive(true);

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime; // 일시정지 중에도 ui가 작동 될 수 있게
            SetAlpha(Mathf.Lerp(from, to, elapsed / duration));
            yield return null;
        }

        SetAlpha(to);

        if (to <= 0f)
            fadeImage.gameObject.SetActive(false);
    }

    private void SetAlpha(float alpha)
    {
        Color color = fadeImage.color;
        color.a = alpha;
        fadeImage.color = color;
    }
}
