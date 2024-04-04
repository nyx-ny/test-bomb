using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace PumpUI.Screens.NumericalSelection {
    public class NumericalOption : MonoBehaviour
    {
        public Graphic[] highlightWhite;
        public Graphic[] highlightBlue;
        public TMP_Text numberText;
        public int number = -1;

        public void SetHighlight(bool state)
        {
            var color1 = state ? Color.white : Background.color;
            var color2 = state ? Background.color : Color.white;

            foreach (var graphic in highlightBlue)
            {
                graphic.color = color2;
            }

            foreach (var graphic in highlightWhite)
            {
                graphic.color = color1;
            }
        }

        public int GetValue() => number < 0 ? 0 : number;

        public void Add() => SetNumber(number == 9 ? 0 : number + 1);

        public void Subtract() => SetNumber(number < 1 ? 9 : number - 1);

        private void SetNumber(int i) {
            number = i;
            numberText.text = (number == -1 ? "_" : number.ToString());
        }
    }
}
