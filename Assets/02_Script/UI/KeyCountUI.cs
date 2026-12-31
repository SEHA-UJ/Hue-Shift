using System.Collections;
using TMPro;
using UnityEngine;

public class KeyCountUI : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private TMP_Text countText;

    [Header("효과")]
    [SerializeField] private Color deniedColor = Color.red;
    [SerializeField] private float deniedDuration = 0.6f;

    private KeyGoalRule keyRule;
    private Color normalColor;
    private Coroutine flashRoutine;

    void Start()
    {
        if (StageManager.Current != null)
            keyRule = StageManager.Current.GetComponent<KeyGoalRule>();

        if (keyRule == null)
        {
            gameObject.SetActive(false);
            return;
        }

        normalColor = countText.color;

        keyRule.OnKeyCountChanged += HandleKeyCountChanged;
        keyRule.OnGoalDenied += HandleGoalDenied;

        HandleKeyCountChanged(keyRule.CollectedCount, keyRule.RequiredCount);
    }

    void OnDestroy()
    {
        if (keyRule == null) return;

        keyRule.OnKeyCountChanged -= HandleKeyCountChanged;
        keyRule.OnGoalDenied -= HandleGoalDenied;
    }

    private void HandleKeyCountChanged(int collected, int required)
    {
        countText.text = $"{collected} / {required}";
    }

    private void HandleGoalDenied()
    {
        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        flashRoutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        countText.color = deniedColor;
        yield return new WaitForSeconds(deniedDuration);
        countText.color = normalColor;
        flashRoutine = null;
    }
}
