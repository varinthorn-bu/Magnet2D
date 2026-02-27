using UnityEngine;

public class MagnetEffect : MonoBehaviour
{
    public float magnetRadius = 5f;  // ระยะของแม่เหล็ก
    public float magnetSpeed = 10f; // ความเร็วในการดูด
    public LayerMask itemLayer;     // เลือก Layer ของไอเทมเพื่อความลื่นไหล

    void Update()
    {
        // สร้างวงกลมจำลองเพื่อหา Object รอบตัว
        Collider2D[] items = Physics2D.OverlapCircleAll(transform.position, magnetRadius, itemLayer);

        foreach (Collider2D item in items)
        {
            // คำนวณทิศทางจากไอเทมมายังผู้เล่น
            Vector2 direction = (transform.position - item.transform.position).normalized;

            // สั่งให้ไอเทมเคลื่อนที่หาผู้เล่น
            item.transform.position = Vector2.MoveTowards(item.transform.position, transform.position, magnetSpeed * Time.deltaTime);
        }
    }

    // วาดวงกลมในหน้า Scene เพื่อให้เราเห็นระยะแม่เหล็ก (มองไม่เห็นในเกม)
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, magnetRadius);
    }
}