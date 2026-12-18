using UnityEngine;

public class Pause : MonoBehaviour
{
    public GameObject button;
    public GameObject pauseMenu;
    
    public void PauseGame()
    {
        pauseMenu.SetActive(true);
        button.SetActive(false);
        Time.timeScale = 0;
    }
    
    public void ResumeGame()
    {
        pauseMenu.SetActive(false);
        button.SetActive(true);
        Time.timeScale = 1;
    }
}
