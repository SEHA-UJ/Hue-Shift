using UnityEngine;

// 스킬들이 공통으로 쓰는 보스 쪽 참조 묶음. Runner가 만들어서 모든 스킬에 나눠준다.
public class BossSkillContext
{
    public BossState State { get; private set; }
    public BossSkillRunner Runner { get; private set; }
    public Transform Boss { get; private set; }

    public BossArena Arena { get; private set; }

    public BossSkillContext(BossState state, BossSkillRunner runner, Transform boss)
    {
        State = state;
        Runner = runner;
        Boss = boss;
    }

    public void SetArena(BossArena arena)
    {
        Arena = arena;
    }
}
