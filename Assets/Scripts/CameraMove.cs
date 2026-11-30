using UnityEngine;
using UnityEngine.Rendering;

public class CameraMove : MonoBehaviour
{
    [SerializeField] private GameObject player;
    private PlayerMove playerScript;
    private Transform playerPos;
    public float increment;
    private Vector3 destination;
    private bool moving = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerScript = player.GetComponent<PlayerMove>();
        playerPos = player.GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        //Camera records 19 tiles long and 10 tiles tall
        if (!moving)
        {
            destination = transform.position;
            if (playerPos.position.x > transform.position.x + 9.5) //Player is far east of camera
            {
                destination = new Vector3(destination.x + 19, destination.y, -10);
                moving = true;
            }
            else if (playerPos.position.x < transform.position.x - 9.5) //Player is far west of camera
            {
                destination = new Vector3(destination.x - 19, destination.y, -10);
                moving = true;
            }

            if (playerPos.position.y > transform.position.y + 5) //Player is far north of camera
            {
                destination = new Vector3(destination.x, destination.y + 10, -10);
                moving = true;
            }
            else if (playerPos.position.y < transform.position.y - 5) //Player is far south of camera
            {
                destination = new Vector3(destination.x, destination.y - 10, -10);
                moving = true;
            }
        }
        
        if (moving)
        {
            transform.position = Vector3.MoveTowards(transform.position, destination, increment);
            Time.timeScale = 0;
        }

        if (transform.position == destination)
        {
            moving = false;
            Time.timeScale = 1;
        }
    }
}
