using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using JetBrains.Annotations;

public class TimerHolderDisplay : MonoBehaviour
{
    #region Variables
    [Header("UI Variables")]

    [Tooltip("The UI element that shows the timer")]
    [SerializeField]
    private TMP_InputField timerDisplay;
    #endregion

    #region Initialize Methods
    public void InitializeUI()
    {
        timerDisplay = this.GetComponent<TMP_InputField>();
    }
    #endregion

    #region Unity Methods
    private void Awake()
    {
        InitializeUI();
    }

    private void Update()
    {
        timerDisplay.text 
            = DataRefStatic.TimerReference.GetDisplayString();
    }
    #endregion
}
