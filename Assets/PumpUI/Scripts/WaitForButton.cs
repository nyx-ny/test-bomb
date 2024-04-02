using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PumpUI {
    public class WaitForButton : Screen
    {
        public Buttons.Type button;
        public Screen nextScreen;

        void Start()
        {
            buttonManager.OnClick(button, this.gameObject, () => Redirect(nextScreen));
        }
    }
}
