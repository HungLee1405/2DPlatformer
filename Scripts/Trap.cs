using UnityEngine;

public class Trap : MonoBehaviour
{
    [Header("Trap Settings")]
    public int damage = 10;
    public Vector2 knockback = new Vector2(0, 5f); 

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Chỉ xử lý nếu đối tượng có Damageable
        Damageable damageable = collision.GetComponentInParent<Damageable>();

        if (damageable != null)
        {
            // Gọi Hit() tương tự Attack.cs
            bool gotHit = damageable.Hit(damage, knockback);

            if (gotHit)
            {
                Debug.Log($"{collision.name} dính bẫy, mất {damage} máu");
            }
        }
    }
}
