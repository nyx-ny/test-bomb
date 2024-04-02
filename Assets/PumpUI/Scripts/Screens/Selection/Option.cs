using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PumpUI.Screens.Selection {
    public class Option : MonoBehaviour
    {
        public Graphic[] highlightWhite;
        public Graphic[] highlightBlue;
        public Image Arrow;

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

        public void SetArrow(Sprite sprite) => Arrow.sprite = sprite;
    }
}
