using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private Image fill;
    [SerializeField] private Image delayedFill;

    [Header("UI 연출")]
    [SerializeField] private float delay = 0.4f;
    [SerializeField] private float followSpeed = 0.8f;

    private float targetRatio = 1f;
    private float delayTimer;

    void Update()
    {
        if (delayedFill.fillAmount <= targetRatio) return;

        if (delayTimer > 0f)
        {
            delayTimer -= Time.deltaTime;
            return;
        }

        delayedFill.fillAmount = Mathf.MoveTowards(delayedFill.fillAmount, targetRatio, followSpeed * Time.deltaTime);
    }

    public void SetValue(int current, int max)
    {
        float ratio = 0f;

        if (max > 0)
            ratio = (float)current / max;
        
        fill.fillAmount = ratio;
        targetRatio = ratio;

        if (ratio >= delayedFill.fillAmount)
            delayedFill.fillAmount = ratio;
        else
            delayTimer = delay;
    }

    public void SetColor(Color color)
    {
        fill.color = color;
    }
}
