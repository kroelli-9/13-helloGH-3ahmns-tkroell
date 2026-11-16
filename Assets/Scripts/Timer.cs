using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    public float time;
    public finished finished;
    public TMP_Text timetext;
    public GameObject newBestTimeObject;

    private bool saved = false;

    private void Start()
    {
        newBestTimeObject.SetActive(false); 
    }

    void Update()
    {
        if (finished.isfinsish == false)
        {
            time += Time.deltaTime;
            int minutes = Mathf.FloorToInt(time / 60);
            int seconds = Mathf.FloorToInt(time % 60);

            timetext.text = "Timer: " + minutes + "min " + seconds + "sec";
        }
        else if (!saved)
        {
            saved = true;
            SaveBestTime();
        }
    }

    void SaveBestTime()
    {
        float bestTime = PlayerPrefs.GetFloat("BestTime", -1f);

        if (bestTime == -1f || time < bestTime)
        {
            PlayerPrefs.SetFloat("BestTime", time);
            PlayerPrefs.Save();
            newBestTimeObject.SetActive(true);
        }
    }
}