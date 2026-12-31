using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class StageTitleUI : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private SceneCatalog catalog;
    [SerializeField] private TMP_Text titleText;

    [Header("연출")]
    [SerializeField] private string titleFormat = "STAGE {0}";
    [SerializeField] private float fadeInTime = 0.5f;
    [SerializeField] private float holdTime = 1.5f;
    [SerializeField] private float fadeOutTime = 0.5f;

    private CanvasGroup canvasGroup;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
    }

    // Start를 코루틴으로 쓰면 씬 시작과 동시에 연출이 순서대로 진행됨
    IEnumerator Start()
    {
        int stageNumer = catalog.GetStageNumber(gameObject.scene.name);
        if (stageNumer <= 0) yield break;

        titleText.text = string.Format(titleFormat, stageNumer);

        // 로딩 화면이 걷히고 게임이 시작될 때까지 대기
        while (!GameFlow.IsPlaying)
            yield return null;

        yield return Fade(0f, 1f, fadeInTime);
        yield return GameFlow.Wait(holdTime);   // 일시정지하면 유지 시간도 멈춤
        yield return Fade(1f, 0f, fadeOutTime);
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }

        canvasGroup.alpha = to;
    }
}
