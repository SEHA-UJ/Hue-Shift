using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class SummonSkill : BossSkill
{
    [Header("데이터")]
    [SerializeField] private SummonSkillData data;

    protected override BossSkillData Data { get { return data; } }

    protected override IEnumerator Perform()
    {
        if (context.Arena == null)
        {
            Debug.LogError("SummonSkill: 아레나가 없습니다. BossRule에 Arena를 연결하세요.", this);
            yield break;
        }

        EnemyState prefab = data.MobPrefabs.Get(CastColor);

        for (int i = 0; i < data.SummonCount; i++)
        {
            if (AliveSpawnedCount >=  data.MaxAlive) yield break;

            SummonOne(prefab);

            if (i < data.SummonCount -1)
                yield return GameFlow.Wait(data.SpawnInterval);
        }
    }

    private void SummonOne(EnemyState prefab)
    {
        Quaternion randomRot = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        
        EnemyState mob = Instantiate(prefab, context.Arena.GetSummonPoint(), randomRot);
        Register(mob.gameObject);
    }
}
