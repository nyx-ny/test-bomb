using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PumpUI.Screens {
    public class RedirectOnReturn : Redirect
    {
        [Header("Configurações da lógica de apertar C para retornar")]
        public Screen customReturnScreen;

        void Start()
        {
            var screen = customReturnScreen == null ? Screen.current.originScreen : customReturnScreen;
            OnClick(Buttons.Type.C, () => {
                DoRedirect(screen);
            });
        }
    }
}
