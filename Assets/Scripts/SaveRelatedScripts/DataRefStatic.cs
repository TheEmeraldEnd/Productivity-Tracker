using MathExtensions;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.FullSerializer;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Used to quickly reference temporary variables and some other data related methods
/// </summary>
public static class DataRefStatic
{
    /// <summary>
    /// Anything related to pause gathered here
    /// </summary>
    public static class PauseReference
    {
        #region Internal related
        /// <summary>
        /// The pause script reference
        /// </summary>
        private static SaveablePause pauseScriptReference;
        private static SaveablePause PauseScriptReference
        {
            get
            {
                if (pauseScriptReference == null)
                    pauseScriptReference = GameObject.FindObjectOfType<SaveablePause>();

                return pauseScriptReference;
            }
        }
        #endregion

        #region Access Methods and Properties
        /// <summary>
        /// Get the pause state of the timer
        /// </summary>
        public static bool IsTimerPaused
        {
            get
            {
                return PauseScriptReference.IsPaused();
            }
        }

        /// <summary>
        /// Set the pause state of the timer true
        /// </summary>
        public static void SetPauseStateTrue()
        {
            pauseScriptReference.SetPauseStateTrue();
        }

        /// <summary>
        /// Set the pause state of the timer false
        /// </summary>
        public static void SetPauseStateFalse()
        {
            pauseScriptReference.SetPauseStateFalse();
        }
        #endregion

        #region Access Number
        /// <summary>
        /// Returns 0 if timer is paused, else returns 1 to resume time
        /// </summary>
        /// <returns></returns>
        public static int PauseNumber()
        {
            return IsTimerPaused ? 0 : 1 ;
        }
        #endregion
    }

    /// <summary>
    /// The mode of change for the timer reference
    /// </summary>
    public static class TimerModeReference
    {
        #region internal
        private static SaveableTimerModes timerModeRef;
        private static SaveableTimerModes TimerModeRef
        {
            get
            {
                if (timerModeRef == null)
                    timerModeRef = GameObject.FindObjectOfType<SaveableTimerModes>();

                return timerModeRef;
            }
        }
        #endregion

        #region Access Methods and Properties
        /// <summary>
        /// Get's the name of the timer mode
        /// </summary>
        public static string TimerModeName
        {
            get
            {
                if (TimerModeRef.GetModeName() == null)
                    return "";
                else if (TimerModeRef.GetModeName() == "")
                    return "";
                else
                    return TimerModeRef.GetModeName();
            }
        }

        /// <summary>
        /// Get's the operation integer of the timer mode 
        ///     1 for addition and -1 for subtraction
        /// </summary>
        public static int OperationInt
        {
            get
            {
                return TimerModeRef.GetOperationInt();
            }
        }

        #endregion

        #region Alteration Methods
        /// <summary>
        /// Changes the mode of the timer mode reference
        /// </summary>
        public static void ToggleTimerMode()
        {
            bool isAddMode = TimerModeRef.IsAdd();

            TimerModeRef.SetMode(!isAddMode);
        }
        #endregion
    }

    /// <summary>
    /// Access the date last visited
    /// </summary>
    public static class DateLastVisitedReference
    {
        #region internal
        private static SaveableDateLastVisited lastVisitedReference = null;
        private static SaveableDateLastVisited LastVisitedReference
        {
            get
            {
                if (lastVisitedReference == null)
                    lastVisitedReference = GameObject.FindObjectOfType<SaveableDateLastVisited>();

                return lastVisitedReference;
            }
        }
        #endregion

        #region accessors
        /// <summary>
        /// Return the date last visited, or now if this is the first visit
        /// </summary>
        /// <returns></returns>
        public static System.DateTime GetDateLastVisited()
        {
            return LastVisitedReference.GetDateLastVisited();
        }

        public static System.DateTime ReturnNow()
        {
            return System.DateTime.Now;
        }
        #endregion
    }


    /// <summary>
    /// Containing transltion methdos available to save certain types into
    ///     player pref saveable types
    /// </summary>
    public static class TraslationMethods
    {
        /// <summary>
        /// Convert a boolean into an integer
        /// </summary>
        /// <param name="incomingBool"></param>
        ///     The incoming boolean
        /// <returns></returns>
        ///     Returns 0 if false or 1 if true
        public static int TranslateBoolToInt(bool incomingBool)
        {
            return incomingBool ? 1 : 0;
        }

        /// <summary>
        /// Converts an integer into a boolean. Paired as 0 for false
        ///     or any other number for true
        /// </summary>
        /// <returns></returns>
        ///  Returns false if incoming int != 0, otherwise false
        public static bool TranslateIntToBool(int incomingInt)
        {
            return incomingInt != 0;
        }
    }

    /// <summary>
    /// Used to access the timer stuff
    /// </summary>
    public static class TimerReference
    {
        #region internal reference
        private static SaveableTimer saveableTimerRef = null;
        private static SaveableTimer SavableTimerRef
        {
            get
            {
                if (saveableTimerRef == null)
                    saveableTimerRef = GameObject.FindObjectOfType<SaveableTimer>();

                return saveableTimerRef;
            }
        }

        private static TimerTracker TimerTrackerRef
        {
            get
            {
                return SavableTimerRef.Timer;
            }
            set
            {
                SavableTimerRef.Timer = value;
            }
        }
        #endregion

        #region Timer Change
        /// <summary>
        /// change the time with an opperation number, can stay the same if direction is 0
        /// </summary>
        /// <param name="hours"></param>
        /// <param name="minutes"></param>
        /// <param name="seconds"></param>
        /// <param name="direction"></param>
        public static void ChangeTime(int hours, int minutes, float seconds, int direction)
        {
            TimerTracker changeTime = new(hours, minutes, seconds);
            direction = MathFExtended.SignEx(direction);
            float secondsWithDirection = changeTime.GetTotalSeconds() * direction;
            TimerTrackerRef.AddTime(secondsWithDirection);
        }

        /// <summary>
        /// Adds time to the timer
        /// </summary>
        /// <param name="hours"></param>
        /// <param name="minutes"></param>
        /// <param name="seconds"></param>
        public static void AddTime(int hours, int minutes, float seconds)
        {
            TimerTracker addingTime = new(hours, minutes, seconds);
            TimerTrackerRef += addingTime;
        }

        /// <summary>
        /// Subtracts the time from the timer
        /// </summary>
        /// <param name="hours"></param>
        /// <param name="minutes"></param>
        /// <param name="seconds"></param>
        public static void SubtractTime(int hours, int minutes, float seconds)
        {
            TimerTracker subtractedTime = new(hours, minutes, seconds);
            TimerTrackerRef -= subtractedTime;
        }

        /// <summary>
        /// Set the time directly
        /// </summary>
        /// <param name="hours"></param>
        /// <param name="minutes"></param>
        /// <param name="seconds"></param>
        public static void SetTime(int hours, int minutes, float seconds)
        {
            TimerTrackerRef.Hours = hours;
            TimerTrackerRef.Minutes = minutes;
            TimerTrackerRef.Seconds = seconds;
        }
        #endregion

        #region Accessor methods
        public static int GetHours()
        {
            return TimerTrackerRef.Hours;
        }

        public static int GetMinutes()
        {
            return TimerTrackerRef.Minutes;
        }

        public static float GetSeconds()
        {
            return TimerTrackerRef.Seconds;
        }
        #endregion

        #region Display methods
        public static string GetDisplayString()
        {
            return TimerTrackerRef.ToString();
        }
        #endregion
    }
}
