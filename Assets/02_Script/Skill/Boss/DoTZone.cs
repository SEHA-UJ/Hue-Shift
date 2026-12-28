using UnityEngine;

public class DoTZone : MonoBehaviour
{
    // 모든 장판이 공유하는 마지막 피해 시각 (겹침 피해 방지)
    private static float lastDamageTimeAllZones = -999f;

    private ColorType zoneColor;
    private int damage;
    private float tickInterval;
    private float stayTime;
    private bool isActive;

    private PlayerState playerInside;
    private SpawnPopIn popIn;

    void Awake()
    {
        popIn = GetComponent<SpawnPopIn>();
    }

    public void Activate(ColorType color, int damageAmount, float interval)
    {
        zoneColor = color;
        damage = damageAmount;
        tickInterval = Mathf.Max(interval, 0.05f);
        isActive = true;
        
        if (popIn != null)
            popIn.Play();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger) return;

        PlayerState player = other.GetComponentInParent<PlayerState>();

        if (player == null) return;

        playerInside = player;
        stayTime = 0f;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.isTrigger) return;

        PlayerState player = other.GetComponentInParent<PlayerState>();

        if (player != null && player == playerInside)
        {
            playerInside = null;
            stayTime = 0f;
        }
    }

    void Update()
    {
        if (!isActive || playerInside == null) return;

        if (!GameFlow.IsPlaying) return;

        stayTime += Time.deltaTime;

        if (stayTime < tickInterval) return;

        stayTime -= tickInterval;

        // 같은 색이면 피해 없음
        if (!ColorRule.CanDamagePlayer(zoneColor, playerInside.CurrentColor)) return;

        // 겹친 다른 장판이 방금 때렸으면 이번 틱은 건너뜀
        if (Time.time - lastDamageTimeAllZones < tickInterval) return;

        lastDamageTimeAllZones = Time.time;
        playerInside.TakeDamage(damage, zoneColor);
    }
}
