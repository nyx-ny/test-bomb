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
        public GameObject activateWhenSelected;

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

        public void Select()
        {
            if (activateWhenSelected == null) return;

            activateWhenSelected.SetActive(true);
        }

        public void TurnOnWithArrow(Sprite arrowSprite) {
            gameObject.SetActive(true);
            Arrow.gameObject.SetActive(true);
            Arrow.sprite = arrowSprite;
        }

        public void TurnOff() => gameObject.SetActive(false);

        public void TurnArrowOff() => Arrow.gameObject.SetActive(false);
    }
}
