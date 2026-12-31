using UnityEngine;
using UnityEngine.Assemblies;

public class PlayerMove : MonoBehaviour
{
    public float speed;
    public bool canMove = true;
    public int facing = 1; // 0 is north, 1 is east, 2 is south, 3 is west

    public Vector2 respawn = new Vector2(0, 0);

    [SerializeField] private HealthDisplay healthbar;
    public int maxHealth = 3;
    public int currentHealth;

    [SerializeField] private GameManager gameManager;


    private SpriteRenderer sprite;
    private Rigidbody2D rb;

    //Planned controls: WASD moves, left click interacts, right click attacks, space dashes, esc escapes
    void Start()
    {
        rb = this.gameObject.GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
        healthbar.UpdateHealthDisplay(currentHealth, maxHealth);
        
    }

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        rb.linearVelocity = new Vector2(speed * horizontal, speed * vertical);
    }

    public void UpgradeHealth(int amount) //Amount max health is to be increased by
    { 
        maxHealth += amount;
        currentHealth = maxHealth;
        healthbar.UpdateHealthDisplay(currentHealth, maxHealth);
    }

    public void UpdateHealth(int amount) //Amount health is increased (healing) or decreased (damage) by
    {
        currentHealth += amount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        else if (currentHealth == 0)
        {
            gameManager.GameOver();
        }
    }
}
