using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallingOrbSkill : BossSkill
{
    [Header("데이터")]
    [SerializeField] private FallingOrbSkillData data;

    // 경고 위치 = 낙하 위치
    private List<Vector3> landPoints = new List<Vector3>();

    protected override BossSkillData Data { get { return data; } }

    protected override void OnCastStart()
    {
        landPoints.Clear();

        if (context.Arena == null)
        {
            Debug.LogError("FallingOrbSkill: 아레나가 없습니다. BossRule에 Arena를 연결하세요.", this);
            return;
        }

        for (int i = 0; i < data.OrbCount; i++)
        {
            Vector3 point = PickLandPoint(i);
            landPoints.Add(point);
            SpawnWarning(point);
        }
    }

    protected override IEnumerator Perform()
    {
        PlayAnimation(data.PerformAnim);;
        yield return GameFlow.Wait(data.ImpactDelay);

        FallingOrb prefab = data.OrbPrefabs.Get(CastColor);

        if (prefab == null)
        {
            Debug.LogWarning($"FallingOrbSkill: {CastColor} 낙하 오브 프리팹이 비어 있습니다.", this);
            yield break;
        }

        for (int i = 0; i < landPoints.Count; i++)
        {
            Vector3 spawnPoint = landPoints[i] + Vector3.up * data.DropHeight;

            FallingOrb orb = Instantiate(prefab, spawnPoint, Quaternion.identity);
            Register(orb.gameObject);

            orb.Launch(landPoints[i], data.FallTime, CastColor, data.Damage, data.Radius);
        }

        // 착지할 때까지 기다림 → 그동안 경고 원이 남아 있다가 끝나면 제거
        yield return GameFlow.Wait(data.FallTime);
    }

    private Vector3 PickLandPoint(int index)
    {
        PlayerState player = PlayerState.Current;

        if (index == 0 && data.IncludePlayerPosition && player != null)
        {
            Vector3 playerPosition = player.transform.position;

            // 점프 중이어도 바닥에 생길 수 있도록
            return new Vector3(playerPosition.x, context.Arena.FieldHeight, playerPosition.z);
        }

        return context.Arena.GetFieldPoint();
    }

    private void SpawnWarning(Vector3 point)
    {
        GameObject prefab = data.WarningPrefabs.Get(CastColor);

        if (prefab == null) return;

        // 바닥과 겹쳐 깜빡이지 않게 살짝 위로
        GameObject warning = Instantiate(prefab, point + Vector3.up * 0.02f, Quaternion.identity);

        // 지름 1 기준 프리팹을 판정 반경에 맞춘다. 두께(Y)는 프리팹 값 그대로
        float diameter = data.Radius * 2f;
        warning.transform.localScale = new Vector3(diameter, warning.transform.localScale.y, diameter);

        RegisterCast(warning);
    }
}
