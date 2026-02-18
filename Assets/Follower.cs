using UnityEngine;

public class Follower : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Transform target;      // 主角
    public float moveSpeed = 5f;  // 移動速度
    public float stopDistance = 2f; // 距離多少停止

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (target == null) return;

        float distance = Vector2.Distance(transform.position, target.position);

        if (distance > stopDistance)
        {
            Vector2 direction = (target.position - transform.position).normalized;
            rb.linearVelocity = direction * moveSpeed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }



        // if (target == null) return;

        // float distance = Vector2.Distance(transform.position, target.position);
        // // Debug.Log($"mx: {distance.x}, my: {distance.y}");

        // if (distance > stopDistance)
        // {
        //     Vector2 direction = (target.position - transform.position).normalized;
        //     Debug.Log($"direction: {direction}");
            
        //     // 額外技巧：如果距離太遠，給一個小爆發速度追上去
        //     float currentSpeed = (distance > stopDistance * 2) ? moveSpeed * 2f : moveSpeed;
            
        //     rb.linearVelocity = direction * currentSpeed;
        // }
        // else
        // {
        //     // 平滑停止，而不是瞬間變 0，這樣看起來比較自然
        //     // rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, Vector2.zero, 0.1f);
        //     rb.linearVelocity = Vector2.zero;
        // }



        // if (target == null) return;

        // float distance = Vector2.Distance(transform.position, target.position);

        // if (distance > stopDistance)
        // {
        //     Vector2 direction = (target.position - transform.position).normalized;
        //     // 稍微快於前一個人一點點，隊伍才不會越拉越長
        //     rb.linearVelocity = direction * (moveSpeed + 0.2f); 
        // }
        // else
        // {
        //     // 緩緩停下，這樣轉彎時隊伍才會有漂亮的弧度
        //     rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, Vector2.zero, 0.15f);
        // }
    }
}
