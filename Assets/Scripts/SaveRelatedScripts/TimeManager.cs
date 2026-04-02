using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    private void FixedUpdate()
    {
        int pauseNumber = DataRefStatic.PauseReference.PauseNumber();
        int direction = DataRefStatic.TimerModeReference.OperationInt;
        DataRefStatic.TimerReference.ChangeTime(0, 0, Time.fixedDeltaTime, direction * pauseNumber);
    }
}
