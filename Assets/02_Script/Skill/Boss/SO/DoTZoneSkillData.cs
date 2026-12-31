using UnityEngine;

[CreateAssetMenu(menuName = "Hue Shift/Boss Skill/Zone")]
public class DoTZoneSkillData : BossSkillData
{
    [Header("발동 타이밍")]
    [SerializeField] private float impactDelay = 0.2f;

    [Header("배치")]
    [SerializeField] private int damage = 1;
    [SerializeField] private int zoneCount = 2;
    [SerializeField] private float radius = 2f;
    [SerializeField] private float tickInterval = 0.5f; // 들어온 뒤 첫 피해까지 = 이후 피해 간격

    [Header("프리팹")]
    [SerializeField] private GameObject warningPrefab;
    [SerializeField] private ColorSet<DoTZone> zonePrefabs;

    public float ImpactDelay { get { return impactDelay; } }
    public int Damage { get { return damage; } }
    public int ZoneCount { get { return zoneCount; } }
    public float Radius { get { return radius; } }
    public float TickInterval { get { return tickInterval; } }
    public GameObject WarningPrefab { get { return warningPrefab; } }
    public ColorSet<DoTZone> ZonePrefabs { get { return zonePrefabs; } }


}
