using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PumpUI.Screens;

namespace PumpUI.Screens {
    public class RedirectOnEnable : Redirect
    {
        public Screen screen;

        void Awake()
        {
            this.gameObject.SetActive(false);
        }


        void OnEnable()
        {
            DoRedirect(screen);
            this.gameObject.SetActive(false);
        }
    }
}
