using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PumpUI.Screens.NumericalSelection;
using TMPro;

public class NumberScreenLogic : MonoBehaviour
{
    public NumericalSelection selection;
    public TMP_Text result;

    void OnEnable()
    {
        var selectionValue = int.Parse(selection.GetValue());

        result.text = $"{selectionValue} + 2 = {selectionValue + 2} !!";
    }
}
