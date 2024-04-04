using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PumpUI.Screens;

namespace PumpUI.Screens {
    public class Redirect : MonoBehaviour
    {
        [HideInInspector]
        public Buttons.Manager buttonManager;

        public Buttons.Manager GetButtons()
        {
            if(buttonManager != null) return buttonManager;

            buttonManager = FindObjectOfType<Buttons.Manager>();
            return buttonManager;
        }

        public void OnClick(Buttons.Type buttonType, Action action) {
            GetButtons().OnClick(
                buttonType,
                this.gameObject,
                action
            );
        }

        public void DoRedirect(Screen screen)
        {
            if(screen == null)
            {
                Debug.LogWarning($"{this.gameObject} tried to redirect to non existing target screen");
                return;
            }
            Debug.Log($"{this.gameObject} -> {screen.gameObject}");
            Screen.current.Redirect(screen);
        }
    }
}
