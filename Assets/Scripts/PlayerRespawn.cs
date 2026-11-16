using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{

    private Vector3 lastCheckpoint;

    private void Start()
    {
        lastCheckpoint = transform.position;
    }

    public void SetCheckpoint(Vector3 pos)
    {
        lastCheckpoint = pos;
    }

    public void Respawn()
    {
        transform.position = lastCheckpoint + Vector3.up * 2f;
    }
}
