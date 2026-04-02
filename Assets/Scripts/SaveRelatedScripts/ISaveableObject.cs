using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public interface ISaveableObject
{
    string SaveName
    {
        get;
    }

    public void OnLoad();
    public void OnSave();
}

///// <summary>
///// descripes saveable objects and variables
///// </summary>
//public class SaveableObject : MonoBehaviour, Saveable
//{


//    #region Save Variables
//    [Header("Save Variables")]

//    [Tooltip("The search name to find the default thing")]
//    private string saveName = "default";
//    public string SaveName
//    {
//        get { return saveName; }
//        set { saveName = value; }
//    }

//    /// <summary>
//    /// What happens when the thing is saved
//    /// </summary>
//    public void OnSave()
//    {

//    }
//    public void OnLoad()
//    {

//    }
//    #endregion
//}
