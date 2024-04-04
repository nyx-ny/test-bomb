using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PumpUI.Screens;

namespace PumpUI.Screens {
    public class RedirectOnEnable : Redirect
    {
        public Screen screen;

        void Start()
        {
            gameObject.SetActive(false);
        }


        void OnEnable()
        {
            gameObject.SetActive(false);
            DoRedirect(screen);
        }
    }
}
