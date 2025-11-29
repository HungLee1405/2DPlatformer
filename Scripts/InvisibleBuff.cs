using UnityEngine;

public class InvisibleBuff : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
     public float invisibleTime = 5f; // Thời gian tàng hình (giây)

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player = collision.GetComponent<PlayerController>();
        if (player)
        {
            player.StartCoroutine(player.ActivateInvisibility(invisibleTime));
            Destroy(gameObject); // Xóa potion sau khi nhặt
        }
    }
}
