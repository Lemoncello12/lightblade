using UnityEngine;
using TMPro;

public class BasicDialogue : MonoBehaviour
{
    [SerializeField] private Collider2D player;
    [SerializeField] private Collider2D self;
    [SerializeField] private GameObject textObject;
    [SerializeField] private TextMeshProUGUI textProper;

    public string[] dialogue;
    public string[] repeatingDialogue;
    private int num = -1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (num > -1 && Input.GetKeyDown(KeyCode.Mouse0))
        {
            if ((num + 1) != dialogue.Length)
            {
                num++;
                textProper.text = dialogue[num];
            }
            else
            {
                num = -2;
            }
        }

        if (num == -1 && self.IsTouching(player) && Input.GetKeyDown(KeyCode.Mouse0)) 
        {
            num++;
            textObject.SetActive(true);
            textProper.text = dialogue[num];
        }

        if (num != -1)
        {
            Time.timeScale = 0; 
        }

        if (num == -2)
        {
            num++;
            textObject.SetActive(false);

            dialogue = repeatingDialogue;

            Time.timeScale = 1;
        }
    }

    
}
