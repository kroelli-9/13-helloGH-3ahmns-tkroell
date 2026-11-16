using UnityEngine;

public class Checkpoint : MonoBehaviour
{
  
    private void OnTriggerEnter(Collider other)
    {
        PlayerRespawn respawn =
            other.GetComponent<PlayerRespawn>();

        if (respawn != null)
        {
            respawn.SetCheckpoint(transform.position);

            
        }
    }
}
