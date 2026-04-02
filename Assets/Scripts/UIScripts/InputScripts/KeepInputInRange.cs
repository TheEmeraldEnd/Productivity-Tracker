using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MathExtensions;
using TMPro;

[RequireComponent(typeof(TMP_InputField))]
public class KeepInputInRange : MonoBehaviour
{
    #region Limits
    [Header("Bounds")]

    [Tooltip("The maximum bound the input can be")]
    [SerializeField]
    private int maxBound = 60;

    [Tooltip("The minimum bound the input can be")]
    [SerializeField]
    private int minBound = 0;
    #endregion

    #region UI Components
    [Header("UI Components")]

    [Tooltip("The reference to the UI Element text input")]
    [SerializeField]
    private TMP_InputField inputField;
    #endregion

    #region Unity Methods
    private void Awake()
    {
        inputField = GetComponent<TMP_InputField>();
    }
    #endregion

    /// <summary>
    /// Keeps a number in a specific range
    /// </summary>
    /// <param name="text"></param>
    public void KeepInRange(string text)
    {
        //Keep integers in designated range
        if (inputField.contentType == TMP_InputField.ContentType.IntegerNumber)
        {
            int incomingNumber = int.Parse(text);
            MathFExtended.Ranges.IntInBound(minBound, ref incomingNumber, maxBound);
            inputField.text = incomingNumber.ToString();
        }

        //Keep decimals in designated range
        else if(inputField.contentType == TMP_InputField.ContentType.DecimalNumber)
        {
            float incomingNumber = float.Parse(text);
            MathFExtended.Ranges.InBound((float) minBound, ref incomingNumber, (float)maxBound);
            inputField.text = incomingNumber.ToString();
        }
        
    }
}
