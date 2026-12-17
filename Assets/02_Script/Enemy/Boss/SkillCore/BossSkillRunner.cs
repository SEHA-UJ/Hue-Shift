using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(BossState))]
public class BossSkillRunner : MonoBehaviour
{
    [Header("패턴")]
    [SerializeField] private BossPatternData pattern;

    private BossSkillContext context;
    private BossSkill[] allSkills;
    private List<BossSkill> sequence = new List<BossSkill>();       // 패턴 순서대로 놓은 실행 컴포넌트
    private int nextIndex;

    public event Action<string> OnAnimationRequested;

    void Awake()
    {
        context = new BossSkillContext(GetComponent<BossState>(), this, transform);

        // 스킬은 보스 안에 붙어 있는 것 전부. 패턴에 없어도 정리(무력화·사망)는 받아야 하니까 다 모으기
        allSkills = GetComponentsInChildren<BossSkill>();
        
        for (int i = 0; i < allSkills.Length; i++)
            allSkills[i].SetUp(context);

        BuildSequence();
    }

    // 패턴의 데이터 에셋마다, 그 데이터를 쓰는 스킬 컴포넌트를 찾아 순서대로 놓는다
    private void BuildSequence()
    {
        sequence.Clear();

        if (pattern == null)
        {
            Debug.LogError("BossSkillRunner: 패턴 데이터가 비어 있습니다.", this);
            return;
        }

        for (int i = 0; i < pattern.PatternCount; i++)
        {
            BossSkillData data = pattern.GetSkillData(i);
            BossSkill skill = FindSkill(data);

            if (skill == null)
            {
                Debug.LogWarning($"BossSkillRunner: 패턴 {i}번 '{data}'을 쓰는 스킬이 보스에 없습니다. 이 칸은 건너뜁니다.", this);
                continue;
            }

            sequence.Add(skill);
        }
    }

    private BossSkill FindSkill(BossSkillData data)
    {
        if (data == null) return null;

        for (int i = 0; i <allSkills.Length; i++)
        {
            if (allSkills[i].SkillData == data)
                return allSkills[i];
        }

        return null;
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
        if (sequence.Count == 0)
        {
            Debug.LogWarning("BossSkillRunner: 패턴이 비어 있습니다.", this);
            yield break;
        }

        while (true)
        {
            BossSkill skill = sequence[nextIndex];
            nextIndex = (nextIndex + 1) % sequence.Count;

            yield return skill.Execute();

            RequestAnimation(BossAction.Combat.ToString());

            yield return GameFlow.Wait(pattern.SkillInterval);
        }
    }

    // 무력화
    public void HandleStagger()
    {
        for (int i = 0; i < allSkills.Length; i++)
            allSkills[i].HandleStagger();
    }

    // 사망
    public void HandleDeath()
    {
        for (int i = 0; i < allSkills.Length; i++)
            allSkills[i].HandleDeath();
    }
}
