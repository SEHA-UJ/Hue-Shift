using UnityEngine;

public class KeyAmbush : MonoBehaviour
{
    [Header("시작 조건")]
    [SerializeField] private KeyItem triggerKey;

    [Header("몹")]
    [SerializeField] private EnemyState[] guardEnemies;   // 처음부터 보이는 몹 (미리 잡으면 매복 때 편해짐)
    [SerializeField] private EnemyState[] ambushEnemies;  // 숨어 있다가 등장하는 몹 (게임 시작 시 자동으로 꺼짐)

    [Header("기둥")]
    [SerializeField] private GameObject[] barriers;       // 입구를 막는 기둥 (게임 시작 시 자동으로 꺼짐)

    private int remainingCount;
    private bool isStarted;

    void Awake()
    {
        // 에디터에서는 켜둔 채로 배치하고, 게임이 시작되면 숨긴다
        SetEnemiesActive(ambushEnemies, false);
        SetBarriersActive(false);
    }

    void OnEnable()
    {
        if (triggerKey != null)
            triggerKey.OnCollected += StartAmbush;
    }

    void OnDisable()
    {
        if (triggerKey != null)
            triggerKey.OnCollected -= StartAmbush;

        UnsubscribeEnemies(guardEnemies);
        UnsubscribeEnemies(ambushEnemies);
    }

    private void StartAmbush()
    {
        if (isStarted) return;
        isStarted = true;

        remainingCount = 0;
        SubscribeAliveEnemies(guardEnemies);
        SubscribeAliveEnemies(ambushEnemies);

        SetEnemiesActive(ambushEnemies, true);
        SetBarriersActive(true);

        // 경비 몹을 미리 다 잡았고 매복 몹도 없는 경우
        if (remainingCount <= 0)
            EndAmbush();
    }

    // 살아 있는 몹만 카운트하고 사망 이벤트를 구독
    private void SubscribeAliveEnemies(EnemyState[] enemies)
    {
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] == null) continue;   // 이미 죽어서 사라진 몹
            if (enemies[i].IsDead) continue;    // 죽는 중인 몹

            enemies[i].OnDied += HandleEnemyDied;
            remainingCount++;
        }
    }

    private void UnsubscribeEnemies(EnemyState[] enemies)
    {
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] != null)
                enemies[i].OnDied -= HandleEnemyDied;
        }
    }

    private void HandleEnemyDied()
    {
        remainingCount--;

        if (remainingCount <= 0)
            EndAmbush();
    }

    private void EndAmbush()
    {
        SetBarriersActive(false);
    }

    private void SetEnemiesActive(EnemyState[] enemies, bool active)
    {
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] != null)
                enemies[i].gameObject.SetActive(active);
        }
    }

    private void SetBarriersActive(bool active)
    {
        for (int i = 0; i < barriers.Length; i++)
        {
            if (barriers[i] != null)
                barriers[i].SetActive(active);
        }
    }
}
