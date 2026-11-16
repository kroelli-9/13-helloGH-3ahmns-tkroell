using UnityEngine;

public class Finishhed1 : MonoBehaviour
{
    public bool yellowwin = false;


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Player2")
        {
            yellowwin = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.name == "Player2")
        {
            yellowwin = false;
        }
    }
}



