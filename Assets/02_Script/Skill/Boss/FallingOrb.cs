using UnityEngine;

public class FallingOrb : MonoBehaviour
{
    [Header("맞을 수 있는 대상")]
    [SerializeField] private LayerMask hitLayers; // Player

    [Header("이펙트")]
    [SerializeField] private GameObject hitEffect;

    private Vector3 startPoint;
    private Vector3 landPoint;

    private int damage;
    private float fallTime;
    private float elapsedTime;
    private float radius;
    private bool isLaunched;

    private ColorType attackColor;
    

    public void Launch(Vector3 targetPoint, float duration, ColorType color, int damageAmount, float hitRadius)
    {
        startPoint = transform.position;
        landPoint = targetPoint;
        fallTime = Mathf.Max(duration, 0.01f);
        attackColor = color;
        damage = damageAmount;
        radius = hitRadius;
        elapsedTime = 0f;
        isLaunched = true;
    }

    void Update()
    {
        if (!isLaunched) return;

        if (!GameFlow.IsPlaying) return;

        elapsedTime += Time.deltaTime;
        float progress = Mathf.Clamp01(elapsedTime / fallTime);

        // progress * progress: 처음엔 천천히, 갈수록 빨라짐 (중력처럼 보이게)
        transform.position = Vector3.Lerp(startPoint, landPoint, progress * progress);

        if (progress >= 1f)
            Land();
    }

    private void Land()
    {
        isLaunched = false;

        Collider[] hits = Physics.OverlapSphere(landPoint, radius, hitLayers, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < hits.Length; i++)
        {
            IDamageable target = hits[i].GetComponentInParent<IDamageable>();

            if (target != null)
            {
                target.TakeDamage(damage, attackColor);
                break; // 콜라이더가 여러 개여도 한 번만
            }
        }

        if (hitEffect != null)
            Instantiate(hitEffect, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}
