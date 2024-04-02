using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PumpUI.General {
    public class YesNoScreen : Screen
    {
        public Screen yesScreen;
        public Screen noScreen;

        void Start()
        {
            OnClick(Buttons.Type.Up, () => Redirect(yesScreen));
            OnClick(Buttons.Type.Down, () => Redirect(noScreen));
        }
    }
}
