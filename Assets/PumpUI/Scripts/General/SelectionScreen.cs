using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PumpUI.General {
    public class SelectionScreen : Screen
    {
        public Option[] options;
        public Sprite upArrow;
        public Sprite downArrow;
        public Sprite leftArrow;
        [HideInInspector]
        public Option selected;
        private Vector3[] _optionPositions;

        void Start()
        {
        }
    }
}
