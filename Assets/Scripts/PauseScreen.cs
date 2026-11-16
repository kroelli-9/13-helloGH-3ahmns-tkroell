using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseScreen : MonoBehaviour
{
    public GameObject Screen;
    public bool paus;


    private void Start()
    {
        Screen.SetActive(false);
    }



    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame) 
        {
            pause();
        }
    }

    public void pause() 
    {

            Screen.SetActive(true);
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

    }

    public void pauseaus() 
    {

        Screen.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;


    }

    public void quitgame() 
    {
        SceneManager.LoadScene(0);
    }

    public void tutorialgame()
    {
        SceneManager.LoadScene(1);
    }

    public void gamegame()
    {
        SceneManager.LoadScene(2);
    }

}
