using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class HideDuringCutscene : MonoBehaviour
{
    private CanvasGroup canvasGroup;
    private StageManager stage;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    void Start()
    {
        stage = StageManager.Current;
        if (stage == null) return;

        stage.OnStateChanged += HandleStateChanged;
    }

    void OnDestroy()
    {
        if (stage != null)
            stage.OnStateChanged -= HandleStateChanged;
    }

    private void HandleStateChanged(StageState state)
    {
        bool isCutscne = state == StageState.Cutscene;

        if (isCutscne)
            canvasGroup.alpha = 0f;
        else
            canvasGroup.alpha = 1f;

        canvasGroup.blocksRaycasts = !isCutscne;
    }
}
