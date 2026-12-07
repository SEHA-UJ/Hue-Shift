using System.Collections;
using System.Diagnostics;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Playables;

[RequireComponent(typeof(StageManager))]
public class BossRule : MonoBehaviour
{
    [Header("씬 오브젝트")]
    [SerializeField] private BossController boss;
    [SerializeField] private BossState bossState;

    [Header("컷신")]
    [SerializeField] private PlayableDirector introCutscene;
    [SerializeField] private PlayableDirector deathCutscene;

    private StageManager stage;

    void Awake()
    {
        stage = GetComponent<StageManager>();
    }

    void OnEnable()
    {
        bossState.OnDied += HandleBossDied;
    }

    void OnDisable()
    {
        bossState.OnDied -= HandleBossDied;
    }

    void Start()
    {
        StartCoroutine(IntroRoutine());
    }

    private IEnumerator IntroRoutine()
    {
        while (GameManager.Instance != null && GameManager.Instance.CurrentPhase != GamePhase.Stage)
            yield return null;

        yield return stage.PlayCutscene(introCutscene);

        stage.EndCutScene();
        boss.StartCombat();
    }

    private void HandleBossDied()
    {
        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        yield return stage.PlayCutscene(deathCutscene);

        stage.CompleteStage();
    }
}
