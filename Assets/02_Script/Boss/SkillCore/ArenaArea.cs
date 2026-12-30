using UnityEngine;

public class ArenaArea : MonoBehaviour
{
    [SerializeField] private Vector2 size = new Vector2(10F,10F); // 가로(X) × 세로(Z)
    [SerializeField] private Color gizmoColor = Color.yellow;

    public Vector3 GetRandomPoint()
    {
        float x = Random.Range(-size.x * 0.5f, size.x * 0.5f);
        float z = Random.Range(-size.y * 0.5f, size.y * 0.5f);

        return transform.position + transform.rotation * new Vector3(x, 0f, z);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = gizmoColor;
        Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);
        Gizmos.DrawWireCube(Vector3.zero, new Vector3(size.x, 0.1f, size.y));
    }
}
