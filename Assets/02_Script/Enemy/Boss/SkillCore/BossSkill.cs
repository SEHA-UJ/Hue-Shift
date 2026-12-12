using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BossSkill : MonoBehaviour
{
    protected BossSkillContext context;

    private List<GameObject> spawnedObjects = new List<GameObject>();

    public void SetUp(BossSkillContext _context)
    {
        context = _context;
    }

    public abstract IEnumerator Execute();

    public void Interrupt()
    {
        // Execute 흐름은 Controller가 코루틴째 멈춤
        // 스킬이 따로 StartCoroutine 한 게 있으면 그것까지 멈춤
        StopAllCoroutines();
        OnInterrupted();
    }

     // 기본: 아무것도 안 지움 (투사체·소환몹 유지)
    protected virtual void OnInterrupted() {}

    public void ClearSpawned()
    {
        for (int i = 0; i < spawnedObjects.Count; i++)
        {
            // 맞고 터진 투사체, 죽은 소환몹은 이미 null
            if (spawnedObjects[i] != null)
                Destroy(spawnedObjects[i]);
        }

        spawnedObjects.Clear();
    }

    protected void Register(GameObject spawned)
    {
        RemoveDestroyed();
        spawnedObjects.Add(spawned);
    }

    protected ColorType PickAttackColor()
    {
        return ColorRule.PickOtherColor(context.State.CurrentColor);
    }

    // 스킬 애니 요청 → Runner 알림 -> BossAnimation이 재생
    protected void PlayAnimation(string stateName)
    {
        context.Runner.RequestAnimation(stateName);
    }

    private void RemoveDestroyed()
    {
        // 뒤에서부터 지워야 인덱스가 안 밀림
        for (int i = spawnedObjects.Count - 1; i >= 0; i--)
        {
            if (spawnedObjects[i] == null)
                spawnedObjects.RemoveAt(i);
        }
    }
}
