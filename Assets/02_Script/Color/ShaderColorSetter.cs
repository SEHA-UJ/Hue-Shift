using UnityEngine;

[ExecuteAlways] // 플레이 전 에디터·프리팹 창에서도 색이 바로 반영됨
[RequireComponent(typeof(Renderer))]
public class ShaderColorSetter : MonoBehaviour
{
    // Alpha + HDR 피커 지원
    [SerializeField, ColorUsage(true, true)] private Color targetColor = Color.red;
    [SerializeField] private string colorPropertyName = "_Color"; // Blackboard의 Reference 이름과 동일하게 입력

    private Renderer targetRenderer;
    private MaterialPropertyBlock propBlock;

    private void Awake() => ApplyColor();
    private void OnValidate() => ApplyColor();

    // 스폰 시 코드로 색을 동적으로 넘기고 싶을 때 호출
    public void SetColor(Color color)
    {
        targetColor = color;
        ApplyColor();
    }

    private void ApplyColor()
    {
        if (targetRenderer == null)
            targetRenderer = GetComponent<Renderer>();

        if (targetRenderer == null)
            return;

        if (propBlock == null)
            propBlock = new MaterialPropertyBlock();

        int propertyId = Shader.PropertyToID(colorPropertyName);
        targetRenderer.GetPropertyBlock(propBlock);
        propBlock.SetColor(propertyId, targetColor);
        targetRenderer.SetPropertyBlock(propBlock);
    }  
}
