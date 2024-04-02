using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PumpUI.Screens {
    public class YesNoScreen : Screen
    {
        [Header("Após apertar para cima/baixo, redireciona para a tela correspondente")]
        public Screen yesScreen;
        public Screen noScreen;

        void Start()
        {
            OnClick(Buttons.Type.Up, () => Redirect(yesScreen));
            OnClick(Buttons.Type.Down, () => Redirect(noScreen));
        }
    }
}
