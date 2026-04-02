using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Define the functionality of pausing
/// </summary>
public class PauseButtonFunctionScript : MonoBehaviour
{
    #region Toggle Methods
    public void TogglePause()
    {
        //Get pause reference
        bool isPaused = DataRefStatic.PauseReference.IsTimerPaused;

        //Set the pause state
        if (isPaused)
            DataRefStatic.PauseReference.SetPauseStateFalse();
        else
            DataRefStatic.PauseReference.SetPauseStateTrue();
    }
    #endregion
}
