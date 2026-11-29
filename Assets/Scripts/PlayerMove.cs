using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float speed;
    public int facing = 1; // 0 is north, 1 is east, 2 is south, 3 is west

    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = this.gameObject.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
