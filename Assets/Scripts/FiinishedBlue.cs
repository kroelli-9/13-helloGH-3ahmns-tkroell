using UnityEngine;
using UnityEngine.SceneManagement;

public class FiinishedBlue : MonoBehaviour
{
    public bool bluewin = false;
    public Finishhed1 yellowwin;


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Player1")
        {
            bluewin = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.name == "Player1")
        {
            bluewin = false;
        }
    }

    private void Update()
    {
        if (bluewin && yellowwin.yellowwin == true)
        {
            SceneManager.LoadScene(2);
        }
    }
}
