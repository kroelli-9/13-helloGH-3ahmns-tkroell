using TMPro;
using UnityEngine;

public class hinttext : MonoBehaviour
{
    public TextMeshProUGUI hint;
    public GameObject hitbox;

    void Start()
    {
        hitbox.SetActive(false);
        StartCoroutine(TutorialFlow());
    }

    System.Collections.IEnumerator TutorialFlow()
    {
     hint.text = "Welcome to the Tutorial";
        yield return new WaitForSeconds(5f);

       
        hint.text = "You can move with W, A, S, D";
        yield return new WaitForSeconds(5f);


        hint.text = "You can jump with Space";
        yield return new WaitForSeconds(5f);


        hint.text = "You can swap the Players with X";
        yield return new WaitForSeconds(5f);

        hint.text = "You can sprint with Shift";
        yield return new WaitForSeconds(5f);


        hint.text = "Go upside";
        hitbox.SetActive(true);

       
    }
}
