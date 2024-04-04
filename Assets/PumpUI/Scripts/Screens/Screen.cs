using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PumpUI.Screens {
    public class Screen : MonoBehaviour
    {
        public static Screen current;

        [HideInInspector]
        public Screen originScreen;

        public void OnEnable()
        {
            Screen.current = this;
        }

        public void Redirect(Screen screen)
        {
            this.gameObject.SetActive(false);

            if(screen == null)
            {
                Debug.LogWarning($"{this.gameObject.name} tried to redirect to non existing target screen");
                return;
            }

            screen.originScreen = this;
            screen.gameObject.SetActive(true);
        }
    }
}
