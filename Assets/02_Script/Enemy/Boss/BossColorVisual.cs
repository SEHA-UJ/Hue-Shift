using UnityEngine;

[RequireComponent(typeof(BossState))]
public class BossColorVisual : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private Transform modelRoot;
    [SerializeField] private ColorAura aura;

    [Header("머테리얼")]
    [SerializeField] private ColorSet<Material> bodyMat;

    private BossState state;
    private SkinnedMeshRenderer[] bodyRenderers;

    void Awake()
    {
        state = GetComponent<BossState>();
        bodyRenderers = modelRoot.GetComponentsInChildren<SkinnedMeshRenderer>();
    }

    void OnEnable() => state.OnColorChanged += HandleColorChanged;

    void OnDisable() => state.OnColorChanged -= HandleColorChanged;

    private void HandleColorChanged(ColorType color)
    {
        if (aura != null)
            aura.Show(color);

        Material bodyMaterial = bodyMat.Get(color);

        if (bodyMaterial == null)
        {
            Debug.LogWarning($"BossColorVisual: {color} 머티리얼이 비어 있습니다.", this);
            return;
        }

        for (int i = 0; i < bodyRenderers.Length; i++)
            bodyRenderers[i].sharedMaterial = bodyMaterial;
    }
}
