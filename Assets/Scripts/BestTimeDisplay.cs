using UnityEngine;
using TMPro;

public class BestTimeDisplay : MonoBehaviour
{
    public TMP_Text bestTimeText;

    void Start()
    {
        float bestTime = PlayerPrefs.GetFloat("BestTime", -1f);

        if (bestTime == -1f)
        {
            bestTimeText.text = "Best Time: --min --sec";
        }
        else
        {
            int minutes = Mathf.FloorToInt(bestTime / 60);
            int seconds = Mathf.FloorToInt(bestTime % 60);

            bestTimeText.text = "Best Time: " + minutes + "min " + seconds + "sec";
        }
    }
}