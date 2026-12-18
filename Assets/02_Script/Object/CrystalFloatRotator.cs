using UnityEngine;

namespace Jinivers.MagicCrystals
{
public class CrystalFloatRotator : MonoBehaviour
{
    [Header("Rotation")]
    [Tooltip("활성화하면 지정된 축을 기준으로 회전합니다.")]
    [SerializeField] private bool enableRotation = true;
    [SerializeField] private Vector3 rotationAxis = Vector3.up;
    [SerializeField] private float rotationSpeed = 25f;

    [Header("Floating")]
    [Tooltip("활성화하면 기준 위치에서 위아래로 부드럽게 움직입니다.")]
    [SerializeField] private bool enableFloat = true;
    [SerializeField] private Vector3 floatDirection = Vector3.up;
    [SerializeField] private float floatAmplitude = 0.15f;
    [SerializeField] private float floatFrequency = 1.5f;
    [Tooltip("여러 크리스털이 동시에 똑같이 움직이지 않도록 시작 위상을 무작위로 지정합니다.")]
    [SerializeField] private bool randomizeStartPhase = true;

    private Vector3 _baseLocalPosition;
    private Vector3 _normalizedFloatDir;
    private float _phaseOffset;

    private void Awake()
    {
        _baseLocalPosition = transform.localPosition;
        _normalizedFloatDir = floatDirection.sqrMagnitude > 0.0001f ? floatDirection.normalized : Vector3.up;
        _phaseOffset = randomizeStartPhase ? Random.Range(0f, Mathf.PI * 2f) : 0f;
    }

    private void Update()
    {
        if (enableRotation && rotationSpeed != 0f && rotationAxis.sqrMagnitude > 0.0001f)
        {
            transform.Rotate(rotationAxis.normalized, rotationSpeed * Time.deltaTime, Space.Self);
        }

        if (enableFloat && floatAmplitude != 0f)
        {
            float offset = Mathf.Sin(Time.time * floatFrequency + _phaseOffset) * floatAmplitude;
            transform.localPosition = _baseLocalPosition + _normalizedFloatDir * offset;
        }
    }

    /// <summary>런타임에 외부 코드가 위치를 옮긴 뒤 새 기준점으로 갱신할 때 호출합니다.</summary>
    public void RefreshBasePosition()
    {
        _baseLocalPosition = transform.localPosition;
    }
}
}
