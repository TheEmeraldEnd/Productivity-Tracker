using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Used to navigate the screens
/// </summary>
public class NavigationManager : MonoBehaviour
{
    #region UI Elements
    [Header("UI Elements")]

    [Tooltip("The reference to the main screen")]
    [SerializeField]
    private GameObject mainScreen;

    [Tooltip("The reference to the timer settings")]
    [SerializeField]
    private GameObject timerSettingsScreen;

    /// <summary>
    /// Checks ifeither UI component is null
    /// </summary>
    /// <returns></returns>
    public bool IsComponentsNull()
    {
        return mainScreen == null || timerSettingsScreen == null;
    }
    #endregion

    #region Toggle Methods
    /// <summary>
    /// Sets the main screen to true
    /// </summary>
    public void ToMainScreen()
    {
        //A safety check
        if (IsComponentsNull())
            return;

        mainScreen.SetActive(true);
        timerSettingsScreen.SetActive(false);
    }

    /// <summary>
    /// Set the screen to the timer settings
    /// </summary>
    public void ToTimerSettingsScreen()
    {
        //A safety check
        if (IsComponentsNull())
            return;

        mainScreen.SetActive(false);
        timerSettingsScreen.SetActive(true);
    }
    #endregion

    #region Quit Method
    /// <summary>
    /// Quits the application
    /// </summary>
    public void QuitApplication()
    {
        Application.Quit();
    }
    #endregion
}
