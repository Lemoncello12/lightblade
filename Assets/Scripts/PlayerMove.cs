using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float speed;
    public bool canMove = true;
    public int facing = 1; // 0 is north, 1 is east, 2 is south, 3 is west
    private SpriteRenderer sprite;
    private Rigidbody2D rb;

    //Planned controls: WASD moves, left click interacts, right click attacks, space dashes, esc escapes
    void Start()
    {
        rb = this.gameObject.GetComponent<Rigidbody2D>();

    }

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        if (canMove)
        {
            rb.linearVelocity = new Vector2(speed * horizontal, speed * vertical);
        }
        else
        {
            rb.linearVelocity = new Vector2(0, 0);
        }

    }

    public void StopMoving()
    {
        canMove = false;
    }

    public void StartMoving()
    {
        canMove = true;
    }
}
