using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float speed;
    public bool canMove = true;
    public int facing = 1; // 0 is north, 1 is east, 2 is south, 3 is west

    [SerializeField] private Sprite northSprite;
    private Sprite eastSprite;
    [SerializeField] private Sprite southSprite;
    [SerializeField] private Sprite westSprite;
    private SpriteRenderer sprite;

    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = this.gameObject.GetComponent<Rigidbody2D>();
        sprite = this.gameObject.GetComponent<SpriteRenderer>();
        eastSprite = sprite.sprite;

    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        rb.linearVelocity = new Vector2(speed * horizontal, speed * vertical);

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            facing = 0;
            sprite.sprite = northSprite;
        }
        if(Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            facing = 1;
            sprite.sprite = eastSprite;
        }
        if(Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            facing = 2;
            sprite.sprite = westSprite;
        }
        if(Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            facing = 3;
            sprite.sprite = southSprite;
        }
    }
}
