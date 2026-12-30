using UnityEngine;

public class DespawnPopOut : MonoBehaviour
{
    [Header("연출")]
    [SerializeField] private float duration = 0.2f;
    [SerializeField] private AnimationCurve scaleCurve = new AnimationCurve(
        new Keyframe(0f, 1f), new Keyframe(0.3f, 1.15f), new Keyframe(1f, 0f));

    private Vector3 startScale;
    private float elapsedTime;

    void Awake()
    {
        enabled = false;
    }

    public void Play()
    {
        if (enabled) return;

        startScale = transform.localScale;
        elapsedTime = 0f;

        ParticleSystem[] particles = GetComponentsInChildren<ParticleSystem>();
        for (int i = 0; i < particles.Length; i++)
            particles[i].Stop(true, ParticleSystemStopBehavior.StopEmitting);

        enabled = true;
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;
        float progress = Mathf.Clamp01(elapsedTime / duration);

        transform.localScale = startScale * scaleCurve.Evaluate(progress);

        if (progress >= 1f)
            Destroy(gameObject);
    }
}
