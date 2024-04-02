using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace PumpUI.General {
    public class Redirect : MonoBehaviour
    {
        [Header("Quando ativado, vai redirecionar para a tela escolhida")]
        public Screen targetScreen;

        void OnEnable()
        {
            Screen.current.Redirect(targetScreen);
            this.gameObject.SetActive(false);
        }
    }
}
