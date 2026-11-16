using TMPro;
using UnityEngine;

public class hitbox : MonoBehaviour
{
    public TextMeshProUGUI hint;
    private bool player1In = false;
    private bool player2In = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Player1")
        {
            player1In = true;
        }
        else if (other.gameObject.name == "Player2")
        {
            player2In = true;
        }
    }


        void OnTriggerExit(Collider other)
        {
            if (other.gameObject.name == "Player1")
            {
                player1In = false;
            }
            else if (other.gameObject.name == "Player2")
            {
                player2In = false;
            }
        }
    

    private void Update()
    {
        if (player1In && player2In)
        {
            hint.text = "Good, you’ve finished the tutorial, now go into the teleporter.";
        }
        else if (player1In)
        {
            hint.text = "Good, now go up as well with the yellow player.";
        }
        else if (player2In)
        {
            hint.text = "Good, now go up as well with the blue player.";
        }
        else if (!player1In && !player2In)
        {
            hint.text = "Go Upside";
        }
    }
}


