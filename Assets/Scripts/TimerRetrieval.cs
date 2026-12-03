using TMPro;
using UnityEngine;

public class TimerRetrieval : MonoBehaviour
{
    public TMP_Text textToChange;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        var timer = Timer.GetShipTimer();
        if(timer != null)
        {
            textToChange.text = Timer.GetTimeFromFloat(timer.GetTimeSinceStart());
        }
    }
}
