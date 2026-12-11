using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 8f;
    public GameDirector director;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (director.isGameOver)
            return;

        float move = 0f;

        if (Input.GetKey(KeyCode.LeftArrow) ||
            Input.GetKey(KeyCode.A))
        {
            move = -1f;
        }

        if (Input.GetKey(KeyCode.RightArrow) ||
            Input.GetKey(KeyCode.D))
        {
            move = 1f;
        }

        Vector3 pos = rb.position;

        pos.x += move * moveSpeed * Time.fixedDeltaTime;

        // 限制角色移動範圍
        pos.x = Mathf.Clamp(pos.x, -8f, 8f);

        rb.MovePosition(pos);
    }

    void OnTriggerEnter(Collider other)
    {
        if (director.isGameOver)
            return;

        Coin coin = other.GetComponent<Coin>();

        if (coin != null)
        {
            director.AddMoney(coin.money);
            Destroy(other.gameObject);
        }
    }
}