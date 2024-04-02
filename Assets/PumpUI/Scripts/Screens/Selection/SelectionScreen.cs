using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PumpUI.Screens.Selection {
    public class SelectionScreen : Screen
    {
        public Option[] options;
        public Sprite upArrow;
        public Sprite downArrow;
        public Sprite leftArrow;
        [HideInInspector]
        public int selectedIndex;

        void Start()
        {
        }
    }
}
