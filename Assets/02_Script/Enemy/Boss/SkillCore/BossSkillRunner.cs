using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BossState))]
public class BossSkillRunner : MonoBehaviour
{
    [Header("패턴")]
    [SerializeField] private BossSkill[] pattern;

    [Header("스킬 사이 대기")]
    [SerializeField] private float skillInterval = 1.5f;

    private BossSkillContext context;
    private BossSkill currentSkill;
    private int nextIndex;

    public event Action<string> OnAnimationRequested;

    void Awake()
    {
        context = new BossSkillContext(GetComponent<BossState>(), this, transform);

        for (int i = 0; i < pattern.Length; i++)
            pattern[i].SetUp(context);
    }

    public void SetArena(BossArena arena)
    {
        context.SetArena(arena);
    }

    public void RequestAnimation(string stateName)
    {
        OnAnimationRequested?.Invoke(stateName);
    }

    public IEnumerator RunPattern()
    {
        if (pattern.Length == 0)
        {
            Debug.LogWarning("BossSkillRunner: 패턴이 비어 있습니다.", this);
            yield break;
        }

        while (true)
        {
            currentSkill = pattern[nextIndex];
            nextIndex = (nextIndex + 1) % pattern.Length;

            yield return currentSkill.Execute();

            currentSkill = null;
            RequestAnimation(BossAction.Combat.ToString());

            yield return GameFlow.Wait(skillInterval);
        }
    }

    // 무력화: 진행 중인 스킬만 중단
    public void Interrupt()
    {
        if (currentSkill == null) return;

        currentSkill.Interrupt();
        currentSkill = null;
    }

    // 사망: 진행 중단 + 모든 스킬이 만든 것 제거 (지난 스킬이 남긴 소환몹 포함)
    public void ClearAll()
    {
        Interrupt();

        for (int i = 0; i < pattern.Length; i++)
            pattern[i].ClearSpawned();
    }
}
