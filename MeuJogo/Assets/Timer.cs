using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    private float timeElapsed;
    public TMP_Text timerText;
    private static bool isRunning = true;
    private int min, sec, milli;

    // Update is called once per frame
    void Update()
    {
        if (isRunning)
        {
            timeElapsed += Time.deltaTime;

            min = (int)(timeElapsed / 60f);
            sec = (int)(timeElapsed - min * 60f);
            milli = (int)((timeElapsed -(int)timeElapsed) * 100f);


            timerText.text = string.Format("{0:00}:{1:00}:{2:00}", min, sec, milli);
        }
    }

    public static void StopTimer()
    {
        isRunning = false;
    }
}
