using UnityEngine;

public class SpawnPlace : MonoBehaviour
{
    [Header("ID spawn point (để phân biệt nếu có nhiều spawn trong map)")]
    public string spawnID = "default";

    [Header("Optional: ràng buộc spawn này chỉ dùng cho scene cụ thể (để tránh nhầm)")]
    public string sceneName = ""; // để trống = bất kỳ scene nào

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, 0.3f);
        Gizmos.DrawLine(transform.position, transform.position + Vector3.up * 1f);

#if UNITY_EDITOR
        UnityEditor.Handles.Label(transform.position + Vector3.up * 1.2f, $"Spawn: {spawnID} ({(string.IsNullOrEmpty(sceneName) ? "any" : sceneName)})");
#endif
    }
}
