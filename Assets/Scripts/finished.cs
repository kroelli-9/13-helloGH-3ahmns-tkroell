using UnityEngine;

public class finished : MonoBehaviour
{
    private bool player1 = false;
    private bool player2 = false;
    public bool isfinsish = false;
    public GameObject finishgame;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Player1" )
        { 
            player1 = true;
        }

        if (other.gameObject.name == "Player2")
        {
            player2 = true;
        }
    }
    private void Start()
    {
        finishgame.SetActive(false);
        isfinsish = false;
    }
    private void Update()
    {
        if (player1 && player2)
        {

            finishgame.SetActive(true);
            isfinsish = true;   
        }
    }


    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.name == "Player1")
        {
            player1 = false;
        }

        if (other.gameObject.name == "Player2")
        {
            player2 = false;
        }
    }
}
