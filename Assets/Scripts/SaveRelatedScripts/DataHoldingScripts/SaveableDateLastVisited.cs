using System;
using UnityEngine;

public class SaveableDateLastVisited : MonoBehaviour, ISaveableObject
{
    #region Save Data
    [Header("Save Data")]

    [Tooltip("The saved date when last visited")]
    [SerializeField, HideInInspector]
    private DateTime dateLastVisited = DateTime.MinValue;
    #endregion

    #region Save Key and Methods
    /// <summary>
    /// Get's the savekey of the thing
    /// </summary>
    public string SaveName
    {
        get
        {
            return "dateLastVisited";
        }
    }

    public void OnSave()
    {
        //TODO: Save the date last saved
        dateLastVisited = DateTime.Now;

        //TODO: Turn to string
        string dateString = dateLastVisited.ToString();
        
        //TODO: Save to player prefs
        PlayerPrefs.SetString(SaveName, dateString);
    }

    public void OnLoad()
    {
        //TODO: get the string from the player prefs
        string dateString = PlayerPrefs.GetString(SaveName, DateTime.Now.ToString());

        //TODO: Set string to the date time record
        dateLastVisited = DateTime.Parse(dateString);
    }
    #endregion

    #region Access Methods
    public DateTime GetDateLastVisited()
    {
        return dateLastVisited;
    }
    #endregion
}
