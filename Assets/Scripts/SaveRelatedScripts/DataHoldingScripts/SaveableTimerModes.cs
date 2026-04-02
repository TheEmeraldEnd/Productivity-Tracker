using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class SaveableTimerModes : MonoBehaviour, ISaveableObject
{
    #region Timer Mode Variables
    /// <summary>
    /// Used to define the properties of a timer mode
    /// </summary>
    private class TimerMode
    {
        #region Name Related
        private string name;
        public string Name
        {
            get { return name; }
            set
            {
                if (name == null)
                    name = value;
            }
        }
        #endregion

        #region Inegers
        /// <summary>
        /// Used to keep track of what operation is used when changing the timer
        /// </summary>
        private int operationInt = -1000;
        public int OperationInt
        {
            get { return operationInt; }
            set
            {
                if (operationInt == -1000)
                    operationInt = value;
            }
        }
        #endregion
    }

    private TimerMode addMode = new()
    {
        Name = "(+) AddMode",
        OperationInt = 1
    };

    private TimerMode subtractMode = new()
    {
        Name = "(-) SubtractMode",
        OperationInt = -1
    };

    [Tooltip("The current timer mode of how the timer will change")]
    [SerializeField]
    private TimerMode currentTimerMode;
    #endregion

    #region Accessor Methods
    /// <summary>
    /// Getthe current mode's name
    /// </summary>
    /// <returns></returns>
    public string GetModeName()
    {
        return currentTimerMode.Name;
    }

    /// <summary>
    /// Get's the operation integer of the current timer mode
    /// </summary>
    /// <returns></returns>
    public int GetOperationInt()
    {
        return currentTimerMode.OperationInt;
    }

    /// <summary>
    /// Set the mode
    /// </summary>
    /// <param name="isAdd"></param>
    public void SetMode(bool isAdd)
    {
        currentTimerMode = isAdd ? addMode : subtractMode;
    }

    public bool IsAdd()
    {
        return currentTimerMode.OperationInt == addMode.OperationInt;
    }

    /// <summary>
    /// Get's the timer mode from an operation index (may be nullable)
    /// </summary>
    /// <param name="operationalIndex"></param>
    /// <returns></returns>
    private TimerMode? GetTimerModeFromOperationIndex(int operationalIndex)
    {
        //Check for addition
        if (operationalIndex == addMode.OperationInt)
            return addMode;

        //Check for subtraction
        else if (operationalIndex == subtractMode.OperationInt)
            return subtractMode;

        else
            return null;
    }

    /// <summary>
    /// Returns the operation index from a specified timer mode
    /// </summary>
    /// <param name="incomingTimerMode"></param>
    /// <returns></returns>
    private int GetOperationIndexFromTimerMode(TimerMode incomingTimerMode)
    {
        return incomingTimerMode.OperationInt;
    }
    #endregion

    #region Save Related
    /// <summary>
    /// The save key
    /// </summary>
    public string SaveName
    {
        get { return "TimerModeTag"; }
    }

    /// <summary>
    /// Save the value
    /// </summary>
    public void OnSave()
    {
        int operationIndex = GetOperationIndexFromTimerMode(currentTimerMode);
        PlayerPrefs.SetInt(SaveName, operationIndex);
    }

    /// <summary>
    /// Return's the value and converts it to a timer mode
    /// </summary>
    public void OnLoad()
    {
        //Get the operation index
        int operationIndex = PlayerPrefs.GetInt(SaveName, addMode.OperationInt);

        //Set the operation Index to the reference
        currentTimerMode = GetTimerModeFromOperationIndex(operationIndex);
    }
    #endregion

    #region Unity Methods
    [Header("Testing")]

    [Tooltip("Used to check if the timer mode save is working")]
    [SerializeField]
    private string timerMode;

    private void Update()
    {
        //Check if it's working inside of the inspector
        timerMode = currentTimerMode.Name.ToString();
    }
    #endregion
}
