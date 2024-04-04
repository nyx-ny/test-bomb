using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PumpUI.Screens;

namespace PumpUI.Screens {
    public class Redirect : MonoBehaviour
    {
        [Header("Quando ativado, vai redirecionar para a tela escolhida")]
        public Screen targetScreen;

        void Awake()
        {
            this.gameObject.SetActive(false);
        }


        void OnEnable()
        {
            Screen.current.Redirect(targetScreen);
            this.gameObject.SetActive(false);
        }
    }
}
