using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PumpUI.General {
    public class WaitForCallScreen : Screen
    {
        public Screen nextScreen;

        public void Redirect()
        {
            Redirect(nextScreen);
        }
    }
}
