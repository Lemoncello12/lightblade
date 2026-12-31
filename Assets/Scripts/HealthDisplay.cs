using UnityEngine;
using UnityEngine.UI;

public class HealthDisplay : MonoBehaviour
{
    public GameObject[] hearts;
    public Sprite fullHeart;
    public Sprite emptyHeart;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateHealth(int current, int max)
    {
        for (int i = 0; i < max; i++)
        {
            if (i < max)
            {
                hearts[i].SetActive(true);
                if (i < current)
                {
                    hearts[i].GetComponent<Image>().sprite = fullHeart;
                }
                else
                {
                    hearts[i].GetComponent<Image>().sprite = emptyHeart;
                }
            }
            else
            {
                hearts[i].SetActive(false);
            }
        }
    }
}
