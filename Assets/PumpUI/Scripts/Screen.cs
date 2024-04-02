using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PumpUI {
    public class Screen : MonoBehaviour
    {
        [Header("Gerenciador de botões (pode ficar vazio se não usa lógica de botão)")]
        public Buttons.Manager buttonManager;
        public void Redirect(Screen screen)
        {
            this.gameObject.SetActive(false);
            TryActivateScreen(screen);
        }

        protected void OnClick(Buttons.Type buttonType, Action action) {
            buttonManager.OnClick(
                buttonType,
                this.gameObject,
                action
            );
        }

        private void TryActivateScreen(Screen screen)
        {
            if(screen == null) return;

            screen.gameObject.SetActive(true);
        }
    }
}
