using UnityEngine;
using MathExtensions;

public class SaveableTimer : MonoBehaviour, ISaveableObject
{
    #region Save name properties
    public string SaveName
    {
        get
        {
            return "timerSaveKey";
        }
    }
    #endregion

    #region Save/Load Methods
    public void OnSave()
    {
        //Save the timer
        PlayerPrefs.SetFloat(SaveName, timer.GetTotalSeconds());
    }

    public void OnLoad()
    {
        //Get the value from player prefs
        float prefSave = PlayerPrefs.GetFloat(SaveName, TimerTracker.minSeconds);

        //Set it to the timer
        timer = new(prefSave);
    }
    #endregion

    #region Timer
    [Header("Timer Variables")]

    [Tooltip("The variable that keeps track of how much time is remaining")]
    [SerializeField]
    private TimerTracker timer = new(TimerTracker.minSeconds);

    public TimerTracker Timer
    {
        get { return timer; }
        set { timer = value; }
    }
    #endregion
}

#region Timer Class
/// <summary>
/// Keeps track of times more specific to the needs 
///     of this project more than Date Time can
/// </summary>
public class TimerTracker
{
    #region Total Seconds Tracker
    private float _totalSeconds = 0f;
    public static float minSeconds = 0f;
    public static float maxSeconds = 359999.99f;
    private float TotalSeconds
    {
        get
        {
            return _totalSeconds;
        }
        set
        {
            _totalSeconds = value;
            MathFExtended.Ranges.InBound(minSeconds, ref _totalSeconds, TimerTracker.maxSeconds);
        }
    }

    public float GetTotalSeconds()
    {
        return TotalSeconds;
    }
    #endregion

    #region Time Units
    private float _secondsPerHour = 3600f;
    public int Hours
    {
        get
        {
            int outGoingHours = (int)(TotalSeconds / _secondsPerHour);
            return outGoingHours;
        }
        set
        {
            //Seperate hours from minutes and Seconds
            int incomingHours = value;

            //Get seperate elements
            int hours = incomingHours;
            int minutes = Minutes;
            float seconds = Seconds;

            TotalSeconds = hours * _secondsPerHour;
            TotalSeconds += minutes * _secondsPerMinute;
            TotalSeconds += seconds;
        }
    }

    private float _secondsPerMinute = 60f;
    public int Minutes
    {
        get
        {
            float secondsWithoutHours = TotalSeconds - (Hours * _secondsPerHour);
            int outgoingMinutes = (int)(secondsWithoutHours / _secondsPerMinute);
            return outgoingMinutes;
        }
        set
        {
            //Capture the incoming value
            int incomingMinutes = value;

            //Get the things
            int hours = Hours;
            int minutes = incomingMinutes;
            float seconds = Seconds;

            //Apply to total seconds
            TotalSeconds = (hours * _secondsPerHour);
            TotalSeconds += (minutes * _secondsPerMinute);
            TotalSeconds += (seconds);
        }
    }

    public float Seconds
    {
        get
        {
            float secondsWithoutHours = TotalSeconds - (Hours * _secondsPerHour);
            float seconds = secondsWithoutHours % _secondsPerMinute;
            return seconds;
        }
        set
        {
            //Capture the incoming seconds
            float incomingSeconds = value;

            //Get the indivitual components
            int hours = Hours;
            int minutes = Minutes;
            float seconds = incomingSeconds;

            //Set values to the total seconds
            TotalSeconds = hours * _secondsPerHour;
            TotalSeconds += minutes * _secondsPerMinute;
            TotalSeconds += seconds;
        }
    }
    #endregion

    #region Constructors
    public TimerTracker(float startingSeconds = 0f)
    {
        TotalSeconds = startingSeconds;
    }

    public TimerTracker(int hours, int minutes = 0, float seconds = 0f)
    {
        Hours = hours;
        Minutes = minutes;
        Seconds = seconds;
    }
    #endregion

    #region Display Methods
    public override string ToString()
    {
        return $"{Hours:D2}:{Minutes:D2}:{Seconds:f2}";
    }
    #endregion

    #region operations
    public static TimerTracker operator +(TimerTracker t1, TimerTracker t2)
    {
        return new(t1.TotalSeconds + t2.TotalSeconds);
    }

    public static TimerTracker operator - (TimerTracker t1, TimerTracker t2)
    {
        return new(t1.TotalSeconds - t2.TotalSeconds);
    }
    #endregion

    #region AddTime
    public void AddTime(float seconds)
    {
        TotalSeconds += seconds;
    }
    #endregion
}
#endregion
