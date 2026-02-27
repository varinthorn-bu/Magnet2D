using UnityEngine;

public class ItemCollector : MonoBehaviour
{
    [Header("Settings")]
    public string itemLayerName = "Items"; 

    [Header("Score Data")]
    public int score = 0; // <--- ตัวแปรสำหรับเก็บคะแนน

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // เช็คว่าสิ่งที่ชนมี Layer เป็น Items หรือไม่
        if (collision.gameObject.layer == LayerMask.NameToLayer(itemLayerName))
        {
            // --- ใส่โค้ดตรงนี้ครับ ---
            score += 1; // เพิ่มคะแนนทีละ 1 (หรือจะใส่ 10, 100 ตามใจชอบ)
            
            Debug.Log("เก็บไอเทมแล้ว! คะแนนปัจจุบันคือ: " + score);

            // ลบไอเทมทิ้ง
            Destroy(collision.gameObject);
            // -----------------------
        }
    }
}