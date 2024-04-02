using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PumpUI.General {
    public class WaitForButtonScreen : Screen
    {
        public Buttons.Type button;
        public Screen nextScreen;

        void Start()
        {
            OnClick(button, () => Redirect(nextScreen));
        }
    }
}
