using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PumpUI.Screens {
    public class WaitForCallScreen : Screen
    {
        [Header("Após chamar minhaTela.Redirect(), redireciona para a next screen")]
        public Screen nextScreen;

        public void Redirect()
        {
            Redirect(nextScreen);
        }
    }
}
