using UnityEngine;

public class SpawnPopIn : MonoBehaviour
{
    [Header("연출")]
    [SerializeField] private float duration = 0.25f;
    [SerializeField] private AnimationCurve scaleCurve = new AnimationCurve(
        new Keyframe(0f, 0.05f), new Keyframe(0.6f, 1.15f), new Keyframe(1f, 1f));

    private Vector3 targetScale;
    private float elapsedTime;

    void Awake()
    {
        enabled = false;
    }

    public void Play()
    {
        targetScale = transform.localScale;
        elapsedTime = 0f;
        transform.localScale = targetScale * scaleCurve.Evaluate(0f);

        enabled = true;
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;
        float progress = Mathf.Clamp01(elapsedTime / duration);

        transform.localScale = targetScale * scaleCurve.Evaluate(progress);

        if (progress >= 1f)
            enabled = false;
    }
}
