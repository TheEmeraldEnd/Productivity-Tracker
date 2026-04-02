using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class TimerSetManager : MonoBehaviour
{
    #region Time Set Variables
    [Header("Timer elements")]

    [Tooltip("What hour to set the timer to")]
    [SerializeField]
    private int hours = 0;

    [Tooltip("That minute to set the timer to")]
    [SerializeField]
    private int minutes = 0;

    [Tooltip("What seconds to set the timer to")]
    [SerializeField]
    private float seconds = 0f;
    #endregion

    #region Unity Methods
    private void OnEnable()
    {
        hours = 0;
        minutes = 0;
        seconds = 0f;
    }
    #endregion

    #region Public Methods
    public void SetHours(string incomingHours)
    {
        hours = int.Parse(incomingHours);
    }

    public void SetMinutes(string incomingMinutes)
    {
        minutes = int.Parse(incomingMinutes);
    }

    public void SetSeconds(string incomingSeconds)
    {
        seconds = float.Parse(incomingSeconds);
    }

    public void SetTimer()
    {
        DataRefStatic.TimerReference.SetTime(hours, minutes, seconds);
    }
    #endregion
}
