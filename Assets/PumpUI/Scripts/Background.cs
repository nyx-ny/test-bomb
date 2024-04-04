using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PumpUI {
    public class Background : MonoBehaviour
    {
        public static Color color = new Color32(13, 27, 84, 255);
        public Image image;

        void Start()
        {
            image.color = Background.color;
        }
    }
}
