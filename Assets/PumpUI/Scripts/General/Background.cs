using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PumpUI.General {
    public class Background : MonoBehaviour
    {
        public static Color color;
        public Image image;

        void Start()
        {
            Background.color = image.color;
        }
    }
}
