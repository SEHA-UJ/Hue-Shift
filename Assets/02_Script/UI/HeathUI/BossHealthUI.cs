using UnityEngine;

public class BossHealthUI : MonoBehaviour
{
    [Header("씬 오브젝트")]
    [SerializeField] private BossState state;
    [SerializeField] private BossController controller;

    [Header("UI")]
    [SerializeField] private GameObject root;
    [SerializeField] private HealthBar mainBar;
    [SerializeField] private HealthBar subBar;

    [Header("서브 바 색")]
    [SerializeField] private ColorSet<Color> subBarColors;

    void Awake()
    {
        root.SetActive(false);
    }

    void OnEnable()
    {
        state.OnHpChanged += HandleHpChanged;
        state.OnSubHpChanged += HandleSubHpChanged;
        state.OnColorChanged += HandleColorChanged;
        controller.OnActionChanged += HandleActionChanged;
    }

    void OnDisable()
    {
        state.OnHpChanged -= HandleHpChanged;
        state.OnSubHpChanged -= HandleSubHpChanged;
        state.OnColorChanged -= HandleColorChanged;
        controller.OnActionChanged -= HandleActionChanged;
    }

    private void HandleHpChanged(int currentHp, int maxHp)
    {
        mainBar.SetValue(currentHp, maxHp);
    }

    private void HandleSubHpChanged(int currentSubHp, int maxSubHp)
    {
        subBar.SetValue(currentSubHp, maxSubHp);
    }

    private void HandleColorChanged(ColorType color)
    {
        subBar.SetColor(subBarColors.Get(color));
    }

    private void HandleActionChanged(BossAction action)
    {
        // 인트로가 끝나고 처음 Combat이 되면 보여준다. 이후 Combat이 다시 와도 이미 켜져 있어서 상관없다.
        if (action == BossAction.Combat)
        {
            root.SetActive(true);
        }
    }
}
