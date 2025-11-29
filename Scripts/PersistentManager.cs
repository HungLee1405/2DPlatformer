using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PersistentManager : MonoBehaviour
{
    public static PersistentManager Instance { get; private set; }

    [Header("Objects to persist across scenes")]
    public GameObject player;     // gán Player ban đầu ở scene 1 (hoặc để null để auto tìm)
    public GameObject uiCanvas;   // gán Canvas (HUD) nếu muốn giữ

    [Header("Spawn Info (set trước khi load scene)")]
    public string nextSpawnID = "default"; // id spawn dùng cho scene tiếp theo
    public string nextSceneName = "";      // optional: tên scene bạn sẽ load

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (player != null) DontDestroyOnLoad(player);
            if (uiCanvas != null) DontDestroyOnLoad(uiCanvas);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // kêu khi scene vừa load xong (but objects might need a frame to initialize)
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Nếu nextSceneName đã chỉ định, có thể kiểm tra để đảm bảo đúng scene
        if (!string.IsNullOrEmpty(nextSceneName) && nextSceneName != scene.name)
        {
            Debug.Log($"[PersistentManager] Scene loaded '{scene.name}' không khớp nextSceneName '{nextSceneName}'. Nhưng vẫn thử tìm spawn trong scene này.");
        }

        // Start coroutine để đợi một frame (đảm bảo các SpawnPlace được Awake/Enabled)
        StartCoroutine(HandleSpawnCoroutine(scene));
    }

    private IEnumerator HandleSpawnCoroutine(Scene loadedScene)
    {
        // 1 frame chờ object spawn active và Awake/OnEnable gọi xong
        yield return null; // bạn có thể tăng lên yield return new WaitForSeconds(0.05f);

        // đảm bảo Player reference: nếu null -> tìm theo tag
        if (player == null)
        {
            GameObject found = GameObject.FindGameObjectWithTag("Player");
            if (found != null)
            {
                player = found;
                DontDestroyOnLoad(player);
                Debug.Log("[PersistentManager] Auto-find Player and set DontDestroyOnLoad.");
            }
            else
            {
                Debug.LogWarning("[PersistentManager] Player is null and cannot be found by tag 'Player'.");
            }
        }

        // tìm tất cả SpawnPlace trong scene vừa load (only in that scene)
      SpawnPlace[] allSpawns = Object.FindObjectsByType<SpawnPlace>(FindObjectsSortMode.None);


        SpawnPlace matched = null;
        foreach (var s in allSpawns)
        {
            // ensure spawn belongs to the loaded scene
            if (s.gameObject.scene.name != loadedScene.name) continue;

            // If sceneName on spawn is set, require it to match; otherwise match by spawnID only
            if (!string.IsNullOrEmpty(s.sceneName))
            {
                if (s.spawnID == nextSpawnID && s.sceneName == loadedScene.name)
                {
                    matched = s;
                    break;
                }
            }
            else
            {
                if (s.spawnID == nextSpawnID)
                {
                    matched = s;
                    break;
                }
            }
        }

        if (matched != null)
        {
            if (player != null)
            {
                player.transform.position = matched.transform.position;
                // nếu muốn reset velocity nếu player có Rigidbody2D
                var rb = player.GetComponent<Rigidbody2D>();
                if (rb != null) rb.linearVelocity = Vector2.zero;

                Debug.Log($"[PersistentManager] Spawned player at '{matched.spawnID}' in scene '{loadedScene.name}'.");
            }
            else
            {
                Debug.LogWarning("[PersistentManager] Found spawn but player is null.");
            }
        }
        else
        {
            Debug.LogWarning($"[PersistentManager] No spawn found for ID '{nextSpawnID}' in scene '{loadedScene.name}'. Available spawns:");
            foreach (var s in allSpawns)
            {
                if (s.gameObject.scene.name != loadedScene.name) continue;
                Debug.Log($" - spawnID='{s.spawnID}' sceneName='{s.sceneName}' pos={s.transform.position}");
            }
        }

        // cập nhật HealthBar nếu có (nếu HealthBar dùng UpdatePlayerReference)
        HealthBar hb = Object.FindAnyObjectByType<HealthBar>();
        if (hb != null)
        {
            hb.UpdatePlayerReference(player);
        }

        // reset nextSpawnID nếu bạn muốn default lần sau
        // nextSpawnID = "default";
    }

    // Gọi trước khi đổi scene để xác định spawn point tiếp theo
    public void SetNextSpawn(string spawnID, string sceneName = "")
    {
        nextSpawnID = spawnID;
        nextSceneName = sceneName;
        Debug.Log($"[PersistentManager] Next spawn set to '{spawnID}' (scene '{sceneName}')");
    }
}
