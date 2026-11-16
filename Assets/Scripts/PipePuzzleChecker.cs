using UnityEngine;



public class PipePuzzleChecker : MonoBehaviour
{
    public PipeManager[] pipes;
    public Animator wallAnimator;
    public GameObject Texte;

    private bool puzzleFinished = false;

    void Update()
    {
        if (puzzleFinished)
            return;

        if (AllPipesCorrect())
        {
            puzzleFinished = true;
            PuzzleFinished();
        }
    }

    bool AllPipesCorrect()
    {
        foreach (PipeManager pipe in pipes)
        {
            if (pipe == null || !pipe.IsCorrect)
            {
                return false;
            }
        }

        return true;
    }

    void PuzzleFinished()
    {



        foreach (PipeManager pipe in pipes)
        {
            if (pipe != null)
            {
                pipe.DisableRotation();
            }
        }

        Texte.SetActive(false);


        if (wallAnimator != null)
        {
            wallAnimator.SetTrigger("wall");
        }
    }
}