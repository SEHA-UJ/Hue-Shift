using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoTZoneSkill : BossSkill
{
    [Header("데이터")]
    [SerializeField] private DoTZoneSkillData data;

    // 예고 때 정한 위치를 발동 때 그대로 사용
    private List<Vector3> zonePoints = new List<Vector3>();

    protected override BossSkillData Data { get { return data; } }

     protected override void OnCastStart()
    {
        zonePoints.Clear();

        if (context.Arena == null)
        {
            Debug.LogError("ZoneSkill: 아레나가 없습니다. BossRule에 Arena를 연결하세요.", this);
            return;
        }

        for (int i = 0; i < data.ZoneCount; i++)
        {
            Vector3 point = context.Arena.GetFieldPoint();
            zonePoints.Add(point);
            SpawnWarning(point);
        }
    }

    protected override IEnumerator Perform()
    {
        yield return GameFlow.Wait(data.ImpactDelay);

        DoTZone prefab = data.ZonePrefabs.Get(CastColor);

        if (prefab == null)
        {
            Debug.LogWarning($"ZoneSkill: {CastColor} 장판 프리팹이 비어 있습니다.", this);
            yield break;
        }

        for (int i = 0; i < zonePoints.Count; i++)
        {
            DoTZone zone = Instantiate(prefab, zonePoints[i] + Vector3.up * 0.02f, Quaternion.identity);
            ScaleToRadius(zone.transform);
            Register(zone.gameObject);

            zone.Activate(CastColor, data.Damage, data.TickInterval);
        }
    }

    private void SpawnWarning(Vector3 point)
    {
        if (data.WarningPrefab == null) return;

        GameObject warning = Instantiate(data.WarningPrefab, point + Vector3.up * 0.02f, Quaternion.identity);
        
        // 경고 원: 파티클이 루트에 직접 있는 구조 → 두께(Y)는 프리팹 값 그대로, 가로세로만
        float diameter = data.Radius * 2f;
        warning.transform.localScale = new Vector3(diameter, warning.transform.localScale.y, diameter);

        RegisterCast(warning);
    }

    // 지름 1 기준 프리팹을 반경에 맞춤
    private void ScaleToRadius(Transform target)
    {
        float diameter = data.Radius * 2f;
        target.localScale = Vector3.one * diameter;
    }
}
