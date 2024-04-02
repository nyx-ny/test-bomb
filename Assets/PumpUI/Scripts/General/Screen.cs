using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PumpUI.General {
    public class Screen : MonoBehaviour
    {
        public static Screen current;

        [Header("Gerenciador de botões (pode ficar vazio se não usa lógica de botão)")]
        public Buttons.Manager buttonManager;
        [Header("Configurações da lógica de apertar C para retornar")]
        public bool allowReturn = true;
        public Screen customReturnScreen;
        private Screen _originScreen;

        public void Awake()
        {
            if(buttonManager == null) return;
            if(!allowReturn) return;
            if(customReturnScreen != null)
            {
                OnClick(Buttons.Type.C, () => Redirect(customReturnScreen));
                return;
            }
            OnClick(Buttons.Type.C, () => Redirect(_originScreen));
        }

        public void OnEnable()
        {
            Screen.current = this;
        }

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
            if(screen == null)
            {
                Debug.LogWarning($"{this.gameObject.name} tried  to redirect to non existing target screen");
                return;
            }

            screen.gameObject.SetActive(true);
        }
    }
}
