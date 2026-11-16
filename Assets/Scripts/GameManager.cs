using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

public class GameManager : MonoBehaviour
{
    [Header("Players")]
    [SerializeField]
    private GameObject player1;
    [SerializeField]
    private GameObject player2;

    [Header("FreeLook Cinemachine")]
    [SerializeField]
    private CinemachineVirtualCameraBase cinemachine;

    [Header("Moving Platform Animator")]
    [SerializeField]
    private Animator[] animators;

    private GameObject[] players;
    private RigidBodyPlayerController playerCtrl1;
    private RigidBodyPlayerController playerCtrl2;
    private RigidBodyPlayerController[] playerCtrls;
    private bool changePlayer;
    private int playerIndex;
    private InputAction switchPlayer;


    private bool platform1Active = false;
    private bool platform2Active = false;
    private bool platform3Active = false;
    private bool platform4Active = false;
    private bool platform5Active = false;



    public PlatformParent myPlatformParent; //For Moving Platform Script

    private void Awake()
    {
        playerCtrl1 = player1.GetComponent<RigidBodyPlayerController>();
        playerCtrl2 = player2.GetComponent<RigidBodyPlayerController>();

        players = new GameObject[] { player1, player2 };
        playerCtrls = new RigidBodyPlayerController[] { playerCtrl1, playerCtrl2 };
    }

    // Start is called before the first frame update
    void Start()
    {
        playerIndex = 0;
        SwitchPlayers(playerIndex);
        myPlatformParent = new PlatformParent();
        switchPlayer = InputSystem.actions.FindAction("Switch");
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;


    }

    // Update is called once per frame
    void Update()
    {
        changePlayer = switchPlayer.triggered;

        if (changePlayer)
        {
            if (playerIndex == 0)
            {
                playerIndex = 1;
            }
            else if (playerIndex == 1)
            {
                playerIndex = 0;
            }
            SwitchPlayers(playerIndex);
        }

    }

    private void SwitchPlayers(int i)
    {
        cinemachine.Follow = players[i].transform;
        // cinemachine.LookAt = players[i].transform;
        playerCtrls[i].enabled = true;

        if (i == 0)
        {
            playerCtrls[1].enabled = false;
        }
        else
        {
            playerCtrls[0].enabled = false;
        }

    }

    public void EnteredCollision(string tagname, string playername, GameObject gameObjectToParent)
    {
        if (tagname == "MovingPlatform")
        {
            myPlatformParent.SetParentToPlatform(gameObjectToParent, playername, true);
        }

        if (tagname == "Platform1Trigger" && playername == "Player2" && !platform1Active)
        {
            platform1Active = true;
            animators[0].ResetTrigger("ReturnPlatform");
            animators[0].SetTrigger("MovePlatform");
        }

        if (tagname == "Platform2Trigger" && playername == "Player1" && !platform2Active)
        {
            platform2Active = true;
            animators[1].ResetTrigger("Return1");
            animators[1].SetTrigger("Move1");
        }

        if (tagname == "Platform3Trigger" && playername == "Player2" && !platform3Active)
        {
            platform3Active = true;
            animators[2].ResetTrigger("Return2");
            animators[2].SetTrigger("Move2");
        }

        if (tagname == "Platform4Trigger" && playername == "Player1" && !platform4Active)
        {
            platform4Active = true;
            animators[3].ResetTrigger("return3");
            animators[3].SetTrigger("move3");
        }

        if (tagname == "Platform5Trigger" && playername == "Player1" && !platform5Active)
        {
            platform5Active = true;
            animators[4].ResetTrigger("return4");
            animators[4].SetTrigger("move4");
        }
    }


    public void ExitCollision(string tagname, string playername, GameObject gameObjectToParent)
    {
        if (tagname == "MovingPlatform")
        {
            myPlatformParent.SetParentToPlatform(gameObjectToParent, playername, false);
        }
        if (tagname == "Platform1Trigger" && playername == "Player2" && platform1Active)
        {
            platform1Active = false;
            animators[0].ResetTrigger("MovePlatform");
            animators[0].SetTrigger("ReturnPlatform");
        }

        if (tagname == "Platform2Trigger" && playername == "Player1" && platform2Active)
        {
            platform2Active = false;
            animators[1].ResetTrigger("Move1");
            animators[1].SetTrigger("Return1");
        }

        if (tagname == "Platform3Trigger" && playername == "Player2" && platform3Active)
        {
            platform3Active = false;
            animators[2].ResetTrigger("Move2");
            animators[2].SetTrigger("Return2");
        }

        if (tagname == "Platform4Trigger" && playername == "Player1" && platform4Active)
        {
            platform4Active = false;
            animators[3].ResetTrigger("move3");
            animators[3].SetTrigger("return3");
        }

        if (tagname == "Platform5Trigger" && playername == "Player1" && platform5Active)
        {
            platform5Active = false;
            animators[4].ResetTrigger("move4");
            animators[4].SetTrigger("return4");
        }
    }


}
