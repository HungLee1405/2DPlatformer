using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class WaterEffect : MonoBehaviour
{
    [Header("Water Slowdown Settings")]
    public float slowedWalkSpeed = 2f;
    public float slowedRunSpeed = 3f;
    public float slowedJumpInput = 5f;

    [Header("Default Player Values")]
    public float defaultWalkSpeed = 5f;
    public float defaultRunSpeed = 8f;
    public float defaultJumpInput = 7f;

    // Biến static để đếm số vùng nước player đang ở
    private static int waterZoneCount = 0;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player = collision.GetComponent<PlayerController>();
        if (player != null)
        {
            waterZoneCount++;

            // Nếu đây là lần đầu tiên player bước vào nước
            if (waterZoneCount == 1)
            {
                player.walkSpeed = slowedWalkSpeed;
                player.runSpeed = slowedRunSpeed;
                player.jumpInput = slowedJumpInput;
                Debug.Log("Player entered first water zone");
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        PlayerController player = collision.GetComponent<PlayerController>();
        if (player != null)
        {
            waterZoneCount = Mathf.Max(0, waterZoneCount - 1);

            // Chỉ reset khi player thật sự rời hết tất cả vùng nước
            if (waterZoneCount == 0)
            {
                player.walkSpeed = defaultWalkSpeed;
                player.runSpeed = defaultRunSpeed;
                player.jumpInput = defaultJumpInput;
                Debug.Log("Player left all water zones");
            }
        }
    }
}
