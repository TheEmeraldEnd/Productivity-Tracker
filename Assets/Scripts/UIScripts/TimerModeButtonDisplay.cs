using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Used to display what timer mode is displayed
/// </summary>
[RequireComponent(typeof(Button))]
public class TimerModeButtonDisplay : MonoBehaviour
{
    #region UI Elements
    [Header("UI Elements")]

    [Tooltip("The reference to the button text")]
    [SerializeField]
    private TMP_Text buttonTextReference;
    #endregion

    #region Unity Methods
    private void Awake()
    {
        buttonTextReference = GetComponentInChildren<TMP_Text>();
    }

    private void Update()
    {
        buttonTextReference.text = DataRefStatic.TimerModeReference.TimerModeName;
    }
    #endregion
}
