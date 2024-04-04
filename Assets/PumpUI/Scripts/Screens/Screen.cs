using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PumpUI.Screens {
    public class Screen : MonoBehaviour
    {
        public static Screen current;
        private float _lastEnabled = -1;

        [HideInInspector]
        public Screen originScreen;

        public void OnEnable()
        {
            Screen.current = this;
            _lastEnabled = Time.time;
        }

        public void Redirect(Screen screen)
        {
            if(Time.time - _lastEnabled < 0.01f)
            {
                Debug.LogWarning($"{this.gameObject.name} tried to redirect too early ({Time.time}/{_lastEnabled})");
                return;
            }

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
