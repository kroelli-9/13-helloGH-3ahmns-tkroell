using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Startscene : MonoBehaviour
{
    public GameObject tutorialask;

    public void Start()
    {
        tutorialask.SetActive(false);
    }
    public void startgametutorial() 
    {
        tutorialask.SetActive(true);
    }
    public void startgame() 
    {
        SceneManager.LoadScene(2);
    }

    public void starttutorial()
    {
        SceneManager.LoadScene(1);
    }

    public void exitgame()
    {
        Application.Quit();
    }
}
