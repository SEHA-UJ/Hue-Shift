using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class ImpactDomeEffect : MonoBehaviour
{
    [Header("시간")]
    [SerializeField] private float duration = 0.45f;

    [Header("크기 (세로축: 최대 크기에 곱할 비율)")]
    [SerializeField] private float maxScale = 4f;
    [SerializeField] private AnimationCurve scaleCurve = new AnimationCurve(
        new Keyframe(0f, 0.2f), new Keyframe(0.3f, 0.9f), new Keyframe(1f,1f));

    [Header("테두리 두께 (세로축: Fresnel 값, 클수록 얇음)")]
    [SerializeField] private string fresnelProperty = "_Fresnel_Power";
    [SerializeField] private AnimationCurve fresnelCurve = new AnimationCurve(
        new Keyframe(0f, 1f),
        new Keyframe(1f, 5f));

    [Header("투명도 (세로축: 1 = 불투명, 0 = 투명)")]
    [SerializeField] private string alphaProperty = "_Fade_Alpha";
    [SerializeField] private AnimationCurve alphaCurve = new AnimationCurve(
        new Keyframe(0f, 1f),
        new Keyframe(0.5f, 0.8f),
        new Keyframe(1f, 0f));

    private Renderer domeRenderer;
    private MaterialPropertyBlock propertyBlock;

    private int fresnelId;
    private int alphaId;

    private float elapsedTime;

    void Awake()
    {
        domeRenderer = GetComponent<Renderer>();
        propertyBlock = new MaterialPropertyBlock();

        fresnelId = Shader.PropertyToID(fresnelProperty);
        alphaId = Shader.PropertyToID(alphaProperty);

        Apply(0f);
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;
        float progress = Mathf.Clamp01(elapsedTime / duration);

        Apply(progress);

        if (progress >= 1f)
            Destroy(gameObject);
    }

    private void Apply(float progress)
    {
        float scale = maxScale * scaleCurve.Evaluate(progress);
        transform.localScale = Vector3.one * scale;

        domeRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetFloat(fresnelId, fresnelCurve.Evaluate(progress));
        propertyBlock.SetFloat(alphaId, alphaCurve.Evaluate(progress));
        domeRenderer.SetPropertyBlock(propertyBlock);
    }
}
