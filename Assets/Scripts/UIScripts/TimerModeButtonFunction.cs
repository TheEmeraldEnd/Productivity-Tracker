using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Used on bottons so that the toggle will work with ingame objects
/// </summary>
[RequireComponent(typeof(Button))]
public class TimerModeButtonFunction : MonoBehaviour
{
    /// <summary>
    /// Toggle the timer mode
    /// </summary>
    public void ToggleTimerMode()
    {
        DataRefStatic.TimerModeReference.ToggleTimerMode();
    }
}
