using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] GameObject player;
    [SerializeField] GameObject camera;
    [SerializeField] GameObject gameOverScreen;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void GameOver()
    {
        player.SetActive(false);
        gameOverScreen.SetActive(true);
        Time.timeScale = 0;
    }

    public void TryAgain()
    {
        player.SetActive(true);
        player.transform.position = player.GetComponent<PlayerMove>().respawn;
        //To do: finalize player respawn system, how the camera and enemies should reset in that case
    }
}
