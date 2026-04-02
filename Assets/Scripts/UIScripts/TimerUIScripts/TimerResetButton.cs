using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class TimerResetButton : MonoBehaviour
{
    public void ResetTimer()
    {
        DataRefStatic.TimerReference.SetTime(0, 0, 0);
    }
}
