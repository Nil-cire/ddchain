using UnityEngine;

public class PlaterMono : MonoBehaviour
{

    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 moveInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {

        float mx = Input.GetAxisRaw("Horizontal");
        float my = Input.GetAxisRaw("Vertical");

        // Debug.Log($"mx: {mx}, my: {my}");

        moveInput = new Vector2(mx, my).normalized;
    }

    void FixedUpdate()
    {
        // 3. 套用物理移動
        rb.linearVelocity = moveInput * moveSpeed;
    }
}
