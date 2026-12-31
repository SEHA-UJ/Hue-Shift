using System;
using UnityEngine;

[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerState : MonoBehaviour, IDamageable
{
    [Header("참조")]
    [SerializeField] private ColorAura aura;
    
    [Header("상태")]
    [SerializeField] private int maxHp = 5;
    [SerializeField] private ColorType startColor = ColorType.Red;

    private PlayerInputHandler inputHandler;

    private int currentHp;
    private ColorType currentColor;
    private bool isDead;

    private ColorType[] availableColors; // 스테이지에서 쓸 수 있는 색

    #region [ Public Properties ]
    public int MaxHp { get { return maxHp; } }
    public int CurrentHp { get { return currentHp; } }
    public ColorType CurrentColor { get { return currentColor; } }
    public bool IsDead { get { return isDead; } }

    public static PlayerState Current { get; private set; }
    #endregion

    public event Action<int, int> OnHpChanged;  // 현재 체력, 최대체력
    public event Action<ColorType> OnColorChanged;
    public event Action OnDamaged;
    public event Action OnDied;

    void Awake()
    {
        inputHandler = GetComponent<PlayerInputHandler>();
        Current = this;
        currentHp = maxHp;
        currentColor = startColor;
    }

    void OnDestroy()
    {
        if (Current == this)
            Current = null;
    }

    void Start()
    {
        availableColors = LoadAvailableColors();
        
        SetColor(PickStartColor());
        OnHpChanged?.Invoke(currentHp, maxHp);
    }

    void Update()
    {
        if (isDead) return;
        
        if (inputHandler.ConsumeSwap())
            Swap();
    }

    // ===== 색 =====
    
    public void Swap()
    {
        SetColor(GetNextAvailableColor(currentColor));
    }

    private void SetColor(ColorType color)
    {
        currentColor = color;

        if (aura != null)
            aura.Show(color);

        OnColorChanged?.Invoke(color);
    }

    // 스테이지 설정을 읽기
    private ColorType[] LoadAvailableColors()
    {
        if (StageManager.Current != null)
        {
            ColorType[] stageColors = StageManager.Current.GetPlayerColors();

            if (stageColors.Length > 0)
                return stageColors;
        }

        return new ColorType[] { ColorType.Red, ColorType.Blue, ColorType.Green };
    }

    // 시작 색이 이번 스테이지에서 못 쓰는 색이면 목록의 첫 색으로
    private ColorType PickStartColor()
    {
        if (Array.IndexOf(availableColors, startColor) >= 0)
            return startColor;

        return availableColors[0];
    }

    // 목록 안에서 다음 색. 마지막이면 처음으로
    private ColorType GetNextAvailableColor(ColorType current)
    {
        int index = Array.IndexOf(availableColors, current);

        if (index < 0 )
            return availableColors[0];

        return availableColors[(index + 1) % availableColors.Length];
    }

    // ===== 피격 =====

    public bool TakeDamage(int amount, ColorType attackColor)
    {
        if (isDead) return false;

        if (!ColorRule.CanDamagePlayer(attackColor, currentColor)) return false;

        currentHp = Mathf.Max(currentHp - amount, 0);
        OnHpChanged?.Invoke(currentHp, maxHp);
        OnDamaged?.Invoke();

        if (currentHp == 0)
            Die();

        return true;
    }

    private void Die()
    {
        isDead = true;
        inputHandler.SetLocked(true);
        OnDied?.Invoke();
    }
}
