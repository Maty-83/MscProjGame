using TMPro;
using UnityEngine;

public class FinishTimeUpdater : MonoBehaviour
{
    public TMP_Text nextMedalTime;
    public TMP_Text medalReceived;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private float cachedTime = -1;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {       
        var time=Timer.GetShipTimer().GetTimeSinceStart();
        if (time > cachedTime)
        {
            cachedTime = time;
            LevelManager.Instance.GetAchievedMedalAndNextTime(time, out string medal, out float nextTime);
            medalReceived.text = medal;
            nextMedalTime.text=Timer.GetTimeFromFloat(nextTime);
        }
    }
}
