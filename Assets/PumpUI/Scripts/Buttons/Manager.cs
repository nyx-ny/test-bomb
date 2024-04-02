using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using PumpUI.Screens;

namespace PumpUI.Buttons {
    public class Manager : MonoBehaviour
    {
        public Button upButton;
        public Button downButton;
        public Button leftButton;
        public Button rightButton;
        public Button cButton;
        public Button bolButton;
        public Button okButton;
        public Button powerButton;
        public Button startStopButton;
        public Button superDownButton;
        public bool DebugMode = false;

        public void Start()
        {
            Screen.buttonManager = this;
        }

        public void OnClick(Type buttonType, GameObject dependsOn, Action action)
        {
            GetButton(buttonType).onClick.AddListener(() => {
                if (dependsOn != null && !dependsOn.activeInHierarchy) return;

                action.Invoke();
            });
        }

        public void Update()
        {
            if(!DebugMode) return;

            if (Input.GetKeyDown(KeyCode.UpArrow)) upButton.onClick.Invoke();
            if (Input.GetKeyDown(KeyCode.DownArrow)) downButton.onClick.Invoke();
            if (Input.GetKeyDown(KeyCode.LeftArrow)) leftButton.onClick.Invoke();
            if (Input.GetKeyDown(KeyCode.RightArrow)) rightButton.onClick.Invoke();
            if (Input.GetKeyDown(KeyCode.Alpha8)) cButton.onClick.Invoke();
            if (Input.GetKeyDown(KeyCode.Alpha9)) bolButton.onClick.Invoke();
            if (Input.GetKeyDown(KeyCode.Alpha0)) powerButton.onClick.Invoke();
            if (Input.GetKeyDown(KeyCode.I)) okButton.onClick.Invoke();
            if (Input.GetKeyDown(KeyCode.O)) superDownButton.onClick.Invoke();
            if (Input.GetKeyDown(KeyCode.P)) startStopButton.onClick.Invoke();
        }

        private Button GetButton(Type buttonType)
        {
            switch (buttonType)
            {
                case Type.Up:
                    return upButton;
                case Type.Down:
                    return downButton;
                case Type.Left:
                    return leftButton;
                case Type.Right:
                    return rightButton;
                case Type.C:
                    return cButton;
                case Type.Bol:
                    return bolButton;
                case Type.OK:
                    return okButton;
                case Type.Power:
                    return powerButton;
                case Type.StartStop:
                    return startStopButton;
                case Type.SuperDown:
                    return superDownButton;
                default:
                    throw new Exception();
            }
        }
    }
}
