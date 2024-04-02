using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PumpUI.General {
    public class WaitForButtonScreen : Screen
    {
        [Header("Após apertar o botão, redireciona para a next screen")]
        public Buttons.Type button;
        public Screen nextScreen;

        void Start()
        {
            OnClick(button, () => Redirect(nextScreen));
        }
    }
}
