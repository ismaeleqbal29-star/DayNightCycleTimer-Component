using UnityEngine;
using System.Collections.Generic;
public class DayNightCycleTimer : MonoBehaviour
{
     public float timerStart;
   public float timerBetween;
   bool day = true;
    void Start()
    {
        InvokeRepeating(nameof(DayNightTimer), timerStart, timerBetween);
    }

    void DayNightTimer()
    {
        day = !day;
        if (day)
        {
        Debug.Log("day");
            
        }
        else
        {
            Debug.Log("night");
        }
    }

    
    
}
