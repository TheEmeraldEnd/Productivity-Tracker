using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Used to manage the save and load states of variables
/// </summary>
public class SaveLoadManager : MonoBehaviour
{
    #region Saveable stuff
    [Header("Saveable objects")]

    [Tooltip("A list of saveable objects and variables")]
    [SerializeField]
    private ISaveableObject[] saveableObjects;

    /// <summary>
    /// Instantiate the saveable objects
    /// </summary>
    private void InstantiateSaveableObjects()
    {
        //Get a list of all monobehaviors
        saveableObjects = 
            GameObject.FindObjectsOfType<MonoBehaviour>().OfType<ISaveableObject>().ToArray();
    }
    #endregion

    #region Save/Load Methods
    /// <summary>
    /// Starts the save process for each saveable objects
    /// </summary>
    private void SaveData()
    {
        //Check if something is there in arrray
        if (saveableObjects.Length <= 0)
            return;

        foreach(var saveableObject in saveableObjects)
        {
            saveableObject.OnSave();
        }
    }

    /// <summary>
    /// Loads data into the temporary variables
    /// </summary>
    private void LoadData()
    {
        //Check if something is there in array
        if (saveableObjects.Length <= 0)
            return;

        foreach(var saveableObject in saveableObjects)
        {
            saveableObject.OnLoad();
        }
    }
    #endregion

    #region Unity Methods
    private void Start()
    {
        //Get all the saveable objects and load them up to the variable
        InstantiateSaveableObjects();

        //Load any data
        LoadData();
    }

    private void OnApplicationQuit()
    {
        //Save all data 
        SaveData();
    }
    #endregion
}
