using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PumpUI.Screens {
    public class RedirectOnYesNo : Redirect
    {
        [Header("Após apertar para cima/baixo, redireciona para a tela correspondente")]
        public Screen yesScreen;
        public Screen noScreen;

        void Start()
        {
            OnClick(Buttons.Type.Up, () => DoRedirect(yesScreen));
            OnClick(Buttons.Type.Down, () => DoRedirect(noScreen));
        }
    }
}
