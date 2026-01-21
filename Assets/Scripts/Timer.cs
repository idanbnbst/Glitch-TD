using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timer;
    [SerializeField] int minutes = 1, seconds = 0;
    Coroutine timerCoroutine;
    void Awake()
    {
        // timerCoroutine = StartCoroutine(CountDown());
        timerCoroutine = StartCoroutine(CountUp());
    }

    IEnumerator CountDown()
    {
        while (seconds >= 0 && minutes >= 0)
        {
            UpdateTimerLabel();
            if (seconds == 0 && minutes == 0)
                break;
            else if (seconds > 0 && minutes >= 0)
                seconds--;
            else
            {
                minutes--;
                seconds = 59;
            }
            yield return new WaitForSeconds(1);
        }
        FindAnyObjectByType<GameManager>().GameOver();
    }

    IEnumerator CountUp()
    {
        do
        {
            UpdateTimerLabel();
            if (seconds < 59)
                seconds++;
            else
            {
                minutes++;
                seconds = 0;
            }
            yield return new WaitForSeconds(1);
        }
        while (true);
    }

    public void Stop()
    {
        StopAllCoroutines();
    }

    void UpdateTimerLabel()
    {
        if (seconds < 10)
            timer.text = minutes.ToString() + ":0" + seconds.ToString();
        else
            timer.text = minutes.ToString() + ":" + seconds.ToString();
    }
}
