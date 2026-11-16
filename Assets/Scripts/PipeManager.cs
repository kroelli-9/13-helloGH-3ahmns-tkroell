using UnityEngine;
using UnityEngine.InputSystem;

public class PipeManager : MonoBehaviour
{

    public GameObject Text;
    public Material pipeMaterial;
    public Material pipeLightMaterial;

   
    public float rotationStep = 90f;
    public float[] correctZRotations;


    public PipeManager previousPipe;
    public PipeManager[] nextPipes;

   
    public Renderer[] connectedVisualPipes;

    private Renderer rend;
    private bool playerIsNear = false;
    private bool isCorrect = false;
    private bool canRotate = true;





    public bool IsCorrect
    {
        get { return isCorrect; }
    }

    void Start()
    {
        rend = GetComponent<Renderer>();
        CheckRotation();
        Text.SetActive(false);
    }

    void Update()
    {
        if (!canRotate)
            return;

        if (!playerIsNear)
            return;

        if (previousPipe != null && !previousPipe.IsCorrect)
            return;

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            transform.Rotate(0f, 0f, rotationStep);
            CheckRotation();
        }
    }

    void CheckRotation()
    {
        float currentZ = Mathf.Round(transform.eulerAngles.z) % 360f;

        bool wasCorrect = isCorrect;
        isCorrect = false;

        foreach (float correctRotation in correctZRotations)
        {
            float targetZ = Mathf.Round(correctRotation) % 360f;

            if (Mathf.Abs(Mathf.DeltaAngle(currentZ, targetZ)) < 1f)
            {
                isCorrect = true;
                break;
            }
        }

        if (isCorrect)
        {
            SetMaterial(pipeLightMaterial);
            SetConnectedVisualPipes(pipeLightMaterial);


        }
        else
        {
            SetMaterial(pipeMaterial);
            SetConnectedVisualPipes(pipeMaterial);

            if (wasCorrect)
            {
                ResetNextPipes();
            }
        }
    }

    void SetMaterial(Material material)
    {
        rend.material = material;
    }

    void SetConnectedVisualPipes(Material material)
    {
        foreach (Renderer pipeRenderer in connectedVisualPipes)
        {
            if (pipeRenderer != null)
            {
                pipeRenderer.material = material;
            }
        }
    }

    void ResetNextPipes()
    {
        foreach (PipeManager pipe in nextPipes)
        {
            if (pipe != null)
            {
                pipe.ForceNormalMaterial();
            }
        }
    }

    public void ForceNormalMaterial()
    {
        isCorrect = false;

        SetMaterial(pipeMaterial);
        SetConnectedVisualPipes(pipeMaterial);

        ResetNextPipes();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsNear = true;
            Text.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsNear = false;
            Text.SetActive(false);
        }
    }


    public void DisableRotation()
    {
        canRotate = false;
        playerIsNear = false;

        Collider col = GetComponent<Collider>();

        if (col != null)
        {
            col.enabled = false;
        }
    }
}