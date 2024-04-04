using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PumpUI.Screens;

namespace PumpUI.Screens {
    public class RedirectOnButton : Redirect
    {
        public Screen screen;
        public Buttons.Type button;

        void Start()
        {
            OnClick(button, () => DoRedirect(screen));
        }
    }
}
