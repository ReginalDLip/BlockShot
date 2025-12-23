using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; 

public class MainMenuController : MonoBehaviour
{
    [Header("UI Reference")]
    public TMP_Text bestTimeText; 

    void Start()
    {
       
        float bestTime = PlayerPrefs.GetFloat("BestTime", 0);

      
        int minutes = Mathf.FloorToInt(bestTime / 60F);
        int seconds = Mathf.FloorToInt(bestTime % 60F);

       
        if (bestTimeText != null)
        {
            bestTimeText.text = string.Format("BEST TIME: {0:00}:{1:00}", minutes, seconds);
        }
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("SampleScene"); 
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}