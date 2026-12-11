using UnityEngine;

public class Coin : MonoBehaviour
{
    public int money = 1000;
    public float speed = 4f;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // 從上方往下掉落
        Vector3 pos = rb.position;

        pos += Vector3.down * speed * Time.fixedDeltaTime;

        rb.MovePosition(pos);

        // 掉出畫面後自動刪除
        if (pos.y < -6f)
        {
            Destroy(gameObject);
        }
    }
}