using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BossSkill : MonoBehaviour
{
    protected BossSkillContext context;

    private List<GameObject> spawnedObjects = new List<GameObject>();

    protected ColorType CastColor { get; private set; }
    protected abstract BossSkillData Data { get; }

    public void SetUp(BossSkillContext _context)
    {
        context = _context;
    }

    public IEnumerator Execute()
    {
        if (Data == null)
        {
            Debug.LogError($"{name}: 스킬 데이터 에셋이 비어 있습니다.", this);
            yield break;
        }

        CastColor = ColorRule.PickOtherColor(context.State.CurrentColor);

        // 선딜레이
        PlayAnimationIfSet(Data.WindupAnim);
        yield return GameFlow.Wait(Data.WindupTime);

        //발동
        yield return Perform();

        // 후딜레이
        PlayAnimationIfSet(Data.RecoveryAnim);
        yield return GameFlow.Wait(Data.RecoveryTime);
    }

    // 실제 공격 (투사체 발사, 소환, 장판 생성 등)
    protected abstract IEnumerator Perform();

    public void Interrupt()
    {
        // Execute 흐름은 Controller가 코루틴째 멈춤
        // 스킬이 따로 StartCoroutine 한 게 있으면 그것까지 멈춤
        StopAllCoroutines();
        OnInterrupted();
    }

    protected virtual void OnInterrupted() {}

    public void ClearSpawned()
    {
        for (int i = 0; i < spawnedObjects.Count; i++)
        {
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

    protected int AliveSpawnedCount
    {
        get 
        { 
            RemoveDestroyed();
            return spawnedObjects.Count;
        }
    }

    // 스킬 애니 요청 → Runner 알림 -> BossAnimation이 재생
    protected void PlayAnimation(string stateName)
    {
        context.Runner.RequestAnimation(stateName);
    }

    private void PlayAnimationIfSet(string stateName)
    {
        if (string.IsNullOrEmpty(stateName)) return;

        PlayAnimation(stateName);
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
