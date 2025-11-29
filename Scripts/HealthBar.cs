using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HealthBar : MonoBehaviour
{
    public Image healthSlider;
    private Damageable playerDamageable;

    private void Awake()
    {
        // Không cần giữ nguyên Canvas nữa, PersistentManager sẽ lo
        if (PersistentManager.Instance == null)
        {
            Debug.LogWarning("[HealthBar] PersistentManager chưa tồn tại trong scene.");
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

        if (playerDamageable != null)
            playerDamageable.healthChange.RemoveListener(OnPlayerHealthChanged);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (PersistentManager.Instance != null)
            UpdatePlayerReference(PersistentManager.Instance.player);
        else
            UpdatePlayerReference(GameObject.FindGameObjectWithTag("Player"));
    }

    public void UpdatePlayerReference(GameObject player)
    {
        if (player == null)
        {
            Debug.LogError("[HealthBar] Không tìm thấy Player trong scene!");
            return;
        }

        playerDamageable = player.GetComponent<Damageable>();
        if (playerDamageable == null)
        {
            Debug.LogError("[HealthBar] Player không có Damageable component!");
            return;
        }

        playerDamageable.healthChange.RemoveListener(OnPlayerHealthChanged);
        playerDamageable.healthChange.AddListener(OnPlayerHealthChanged);

        healthSlider.fillAmount = (float)playerDamageable.Health / playerDamageable.MaxHealth;
        Debug.Log("[HealthBar] Đã kết nối với Player mới: " + player.name);
    }

    private void OnPlayerHealthChanged(int newHealth, int maxHealth)
    {
        healthSlider.fillAmount = (float)newHealth / maxHealth;
    }
}
