using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PumpUI {
    public class Screen : MonoBehaviour
    {
        public Buttons.Manager buttonManager;

        public void Redirect(Screen screen)
        {
            this.gameObject.SetActive(false);
            screen.gameObject.SetActive(true);
        }

        protected void OnClick(Buttons.Type buttonType, Action action) {
            buttonManager.OnClick(
                buttonType,
                this.gameObject,
                action
            );
        }
    }
}
