using UnityEngine;

public class Buttons : MonoBehaviour
{
    public GameObject levelsUI;
    public GameObject logoUI;


    public void LoadUI()
    {
        levelsUI.SetActive(true);
        logoUI.SetActive(false);
    }

    public void LoadLogo()
    {
        levelsUI.SetActive(false);
        logoUI.SetActive(true);
    }
    
    
}
