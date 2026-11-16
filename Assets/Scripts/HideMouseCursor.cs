using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HideMouseCursor : MonoBehaviour
{
    public bool hideCursor = true;

    // Start is called before the first frame update
    void Start()
    {
        ShowHideCuror(hideCursor);
    }

    private void ShowHideCuror(bool b)
    {
        Cursor.visible = b;

        if (b)
        {
            Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Confined;
        }
    }
}
