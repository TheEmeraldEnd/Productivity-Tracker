using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Holds the pause variable
/// </summary>
public class SaveablePause : MonoBehaviour, ISaveableObject
{
    #region Data Variables
    [Header("Data Variables")]

    [Tooltip("Holds weater or not the mode is paused")]
    [SerializeField]
    private bool isPaused;

    [Tooltip("The default value")]
    private bool defaultPauseValue = true;

    [Tooltip("What search term is used to find the paused inside player prefs")]
    public string SaveName
    {
        get { return "PauseSave"; }
    }
    #endregion

    #region Save/Load Methods
    public void OnSave()
    {
        //Translate pause value into numeric value
        int numerizedPauseState = DataRefStatic.TraslationMethods.TranslateBoolToInt(isPaused);

        //Save the pause state
        PlayerPrefs.SetInt(SaveName, numerizedPauseState);
        
    }

    public void OnLoad()
    {
        //Translate default value to number
        int defaultNumberPauseValue = DataRefStatic.TraslationMethods.TranslateBoolToInt(defaultPauseValue);

        //Get the last state of the pause value
        int numberisedPausedState = PlayerPrefs.GetInt(SaveName, defaultNumberPauseValue);

        //Assign the pause value to the temporary game variable
        isPaused = DataRefStatic.TraslationMethods.TranslateIntToBool(numberisedPausedState);
    }
    #endregion

    #region Access Variables
    /// <summary>
    /// Get the pause value
    /// </summary>
    /// <returns></returns>
    public bool IsPaused()
    {
        return isPaused;
    }

    /// <summary>
    /// Set pause of the timer to true
    /// </summary>
    public void SetPauseStateTrue()
    {
        isPaused = true;
    }

    /// <summary>
    /// Set pause of the timer to false
    /// </summary>
    public void SetPauseStateFalse()
    {
        isPaused = false;
    }
    #endregion
}
