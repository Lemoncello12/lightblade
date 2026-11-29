using UnityEngine;
using UnityEngine.Rendering;

public class CameraMove : MonoBehaviour
{
    [SerializeField] private Vector2 playerPos;
    public float speed;
    private Vector2 destination;
    private bool moving = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!moving)
        {
            destination = transform.position;
            if (playerPos.x > transform.position.x + 9) //Player is far east of camera
            {
                destination = new Vector2(destination.x + 9, destination.y);
                moving = true;
            }
            else if (playerPos.x < transform.position.x - 9) //Player is far west of camera
            {
                destination = new Vector2(destination.x - 9, destination.y);
                moving = true;
            }

            if (playerPos.y > transform.position.y + 5) //Player is far north of camera
            {
                destination = new Vector2(destination.x, destination.y + 5);
                moving = true;
            }
            else if (playerPos.y < transform.position.y - 5) //Player is far south of camera
            {
                destination = new Vector2(destination.x, destination.y - 5);
                moving = true;
            }
        }

        if (moving)
        {
            transform.position = Vector2.Lerp(transform.position, destination, Time.deltaTime * speed);
        }

        if (transform.position.Equals(destination))
        {
            moving = false;
        }
    }
}
