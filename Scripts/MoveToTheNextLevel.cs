using UnityEngine;

public class MoveToTheNextLevel : MonoBehaviour
{
    [Header("ID spawn trong scene đích")]
    public string targetSpawnID = "level2_start";

    [Header("Tên scene đích (bắt buộc nếu bạn load theo tên)")]
    public string nextSceneName = "Level02";

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (PersistentManager.Instance == null)
        {
            Debug.LogError("[MoveToTheNextLevel] PersistentManager.Instance is null. Make sure PersistentManager exists in initial scene.");
            return;
        }

        // Gửi spawn ID và scene name
        PersistentManager.Instance.SetNextSpawn(targetSpawnID, nextSceneName);

        // Load scene (dùng SceneController hoặc SceneManager trực tiếp)
        UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneName);
    }
}
