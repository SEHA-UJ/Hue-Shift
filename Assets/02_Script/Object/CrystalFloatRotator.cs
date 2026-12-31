using UnityEngine;

public class CrystalFloatRotator : MonoBehaviour
{
    [Header("회전")]
    [SerializeField] private bool enableRotation = true;
    [SerializeField] private Vector3 rotationAxis = Vector3.up;
    [SerializeField] private float rotationSpeed = 25f;     // 초당 각도

    [Header("둥실")]
    [SerializeField] private bool enableFloat = true;
    [SerializeField] private Vector3 floatDirection = Vector3.up;
    [SerializeField] private float floatAmplitude = 0.15f;  // 위아래로 움직이는 폭
    [SerializeField] private float floatFrequency = 1.5f;   // 흔들리는 빠르기
    [SerializeField] private bool randomizeStartPhase = true; // 여러 개가 똑같이 움직이지 않게 시작 타이밍을 섞는다

    private Vector3 startLocalPosition;
    private Vector3 floatAxis;
    private float phaseOffset;

    private void Awake()
    {
        startLocalPosition = transform.localPosition;
        floatAxis = floatDirection.sqrMagnitude > 0.0001f ? floatDirection.normalized : Vector3.up;
        phaseOffset = randomizeStartPhase ? Random.Range(0f, Mathf.PI * 2f) : 0f;
    }

    void Update()
    {
        if (enableRotation)
            transform.Rotate(rotationAxis, rotationSpeed * Time.deltaTime, Space.Self);

        if (enableFloat)
        {
            float offset = Mathf.Sin(Time.time * floatFrequency + phaseOffset) * floatAmplitude;
            transform.localPosition = startLocalPosition + floatAxis * offset;
        }
    }
}
