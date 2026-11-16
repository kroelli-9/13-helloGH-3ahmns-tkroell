using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HoldThePosition : MonoBehaviour
{

    private GameManager gameManager;

    // Start is called before the first frame update
    void Start()
    {
        gameManager = GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (gameManager.myPlatformParent.holdPosition)
        {
            gameManager.myPlatformParent.platformDummy.transform.position = gameManager.myPlatformParent.currentParent.transform.position;
            gameManager.myPlatformParent.currentPlayer.transform.SetParent(gameManager.myPlatformParent.platformDummy.transform);
        }
    }
}
