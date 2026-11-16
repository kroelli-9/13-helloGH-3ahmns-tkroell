using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformParent
{

    public bool holdPosition;
    public GameObject platformDummy, currentParent, currentPlayer;
    public string myTagName, myPlayerName;

    // public void SetParentToPlatform(GameObject gameObjectToParent, string playername, bool parent)
     public void SetParentToPlatform(GameObject gameObjectToParent, string playername, bool parent)
    {

        currentPlayer = GameObject.Find(playername);
        currentParent = gameObjectToParent;

        if (parent)
        {
            platformDummy = new GameObject();
            holdPosition = true;
        }

        else
        {
            holdPosition = false;
            GameObject currentParent = currentPlayer.transform.parent.gameObject;
            currentPlayer.transform.SetParent(null);
            Object.Destroy(currentParent);
        }
    }

  
    
}
