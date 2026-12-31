using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BossSkill : MonoBehaviour
{
    protected BossSkillContext context;

    private List<GameObject> spawnedObjects = new List<GameObject>();
    private List<GameObject> castVfxObjects = new List<GameObject>();

    protected ColorType CastColor { get; private set; }

    protected abstract BossSkillData Data { get; }
    public BossSkillData SkillData { get { return Data; } }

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
        PlayAnimation(Data.WindupAnim);
        OnCastStart();
        yield return GameFlow.Wait(Data.WindupTime);

        //발동
        PlayAnimation(Data.PerformAnim);
        yield return Perform();
        RemoveCasts();

        // 후딜레이
        PlayAnimation(Data.RecoveryAnim);
        yield return GameFlow.Wait(Data.RecoveryTime);
    }

    // 선딜레이 (스킬 예고 표시)
    protected virtual void OnCastStart(){}

    // 실제 공격 (투사체 발사, 소환, 장판 생성 등)
    protected abstract IEnumerator Perform();

    public void HandleStagger()
    {
        StopAllCoroutines();
        RemoveCasts();

        if (Data == null || !Data.KeepSpawnedOnStagger)
            DestroyAll(spawnedObjects);
    }

    public void HandleDeath()
    {
        StopAllCoroutines();
        RemoveCasts();
        DestroyAll(spawnedObjects);
    }

    // 공격 생성물 등록 → 무력화·사망 정리 대상
    protected void Register(GameObject spawned)
    {
        spawnedObjects.Add(spawned);
    }

    // 예고 표시 등록 → 발동 종료 및 무력화·사망 때 제거
    protected void RegisterCast(GameObject cast)
    {
        castVfxObjects.Add(cast);

        SpawnPopIn popIn = cast.GetComponent<SpawnPopIn>();
        if (popIn != null)
            popIn.Play();
    }

    // 아직 남아 있는 생성물 수
    protected int AliveSpawnedCount
    {
        get
        {
            int count = 0;
            for (int i = 0; i < spawnedObjects.Count; i++)
            {
                if (spawnedObjects[i] != null)
                    count++;
            }

            return count;
        }
    }

    // 스킬 애니 요청
    protected void PlayAnimation(string stateName)
    {
        if (string.IsNullOrEmpty(stateName)) return;

        context.Runner.RequestAnimation(stateName);
    }

    private void DestroyAll(List<GameObject> objects)
    {
        for (int i = 0; i < objects.Count; i++)
        {
            if (objects[i] != null)
                Destroy(objects[i]);
        }

        objects.Clear();
    }

    private void RemoveCasts()
    {
        for (int i = 0; i < castVfxObjects.Count; i++)
        {
            if (castVfxObjects[i] == null) continue;

            DespawnPopOut popOut = castVfxObjects[i].GetComponent<DespawnPopOut>();

            if (popOut != null)
                popOut.Play();
            else
                Destroy(castVfxObjects[i]);
        }

        castVfxObjects.Clear();
    }
}
