using System.Collections;
using UnityEngine;

public class OrbSkill : BossSkill
{
    [Header("데이터")]
    [SerializeField] private OrbSkillData data;

    [Header("발사 위치")]
    [SerializeField] private Transform firePoint;

    protected override BossSkillData Data { get { return data; } }

    protected override void OnCastStart()
    {
        GameObject prefab = data.CastPrefabs.Get(CastColor);

        if (prefab == null) return;
        
        GameObject castPrefab = Instantiate(prefab, firePoint.position, firePoint.rotation);
        RegisterCast(castPrefab);
    }

    protected override IEnumerator Perform()
    {
        for (int i = 0; i < data.OrbCount; i++)
        {
            FireOrb();

            if ( i < data.OrbCount -1)
                yield return GameFlow.Wait(data.FireInterval);
        }
    }

    private void FireOrb()
    {
        PlayerState player = PlayerState.Current;

        if (player == null || player.IsDead) return;

        Projectile prefab = data.OrbPrefabs.Get(CastColor);

        if (prefab == null)
        {
            Debug.LogWarning($"OrbSkill: {CastColor} 오브 프리팹이 비어 있습니다.", this);
            return;
        }

        // 발사 순간의 플레이어 위치로 방향 지정
        Vector3 targetPoint = player.transform.position + Vector3.up * data.Target;
        Vector3 direction = targetPoint - firePoint.position;

        Projectile orb = Instantiate(prefab, firePoint.position, Quaternion.LookRotation(direction));
        Register(orb.gameObject);

        orb.Launch(direction, CastColor, data.OrbStats);
    }
}
