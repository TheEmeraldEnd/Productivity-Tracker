using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Used to display the what the timer pause button should look like
/// </summary>
public class PauseButtonDisplay : MonoBehaviour
{
    #region UI Components
    [Header("UI Components")]

    [Tooltip("The button component of the pause")]
    [SerializeField, HideInInspector]
    private Button pauseButton;

    /// <summary>
    /// Instantiate the button
    /// </summary>
    private void InstantiateButton()
    {
        pauseButton = this.GetComponent<Button>();
    }

    [Tooltip("The contents of the string text of the button")]
    [SerializeField, HideInInspector]
    private TMP_Text pauseText;

    /// <summary>
    /// Instantiate the text
    /// </summary>
    private void InstantiateText()
    {
        pauseText = this.GetComponentInChildren<TMP_Text>();
    }

    private void InstantiateUIElemets()
    {
        InstantiateButton();
        InstantiateText();
    }
    #endregion

    #region Color and Text Variables
    [Header("Pause State Characteristics")]

    [Tooltip("The pause state text")]
    [SerializeField]
    private string pauseDisplayText = "paused";

    [Tooltip("What color the button displays when paused")]
    [SerializeField]
    private Color pauseStateColor = Color.white;

    [Header("Unpaused State Characteristics")]
    [SerializeField]
    private string unpauseDisplayText = "unpaused";

    [Tooltip("What color the button displays when unpaused")]
    [SerializeField]
    private Color unpauseStateColor = Color.red;
    #endregion

    #region UI Set methods
    /// <summary>
    /// Set the button color and text based on the pause state
    /// </summary>
    /// <param name="contentText"></param>
    /// <param name="buttonColor"></param>
    private void UpdatePauseButton(string contentText, Color buttonColor)
    {
        #region Text Set
        pauseText.text = contentText;
        #endregion

        #region Set Colors
        //Because of how unity works, buttons require a Color block to 
        //  be defined, then assigned colors, then assigned back to
        //  the button
        ColorBlock buttonColors = pauseButton.colors;

        buttonColors.disabledColor = buttonColor;
        buttonColors.highlightedColor = buttonColor;
        buttonColors.selectedColor = buttonColor;
        buttonColors.normalColor = buttonColor;

        pauseButton.colors = buttonColors;
        #endregion
    }
    #endregion

    #region Unity Methods
    private void Start()
    {
        //Instantiate the button reference
        InstantiateUIElemets();
    }

    private void Update()
    {
        //Get the timer pause state
        bool isTimerPaused = DataRefStatic.PauseReference.IsTimerPaused;
        
        //Set the pause state
        if (isTimerPaused)
            UpdatePauseButton(pauseDisplayText, pauseStateColor);
        else
            UpdatePauseButton(unpauseDisplayText, unpauseStateColor);
    }
    #endregion
}
