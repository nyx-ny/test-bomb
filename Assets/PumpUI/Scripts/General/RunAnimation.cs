using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PumpUI.General {
    public class RunAnimation : MonoBehaviour
    {
        [Header("Animação para rodar quando o objeto é ativado")]
        public Animator animator;
        public string animationName;

        void OnEnable()
        {
            if(animator == null) return;
            animator.Play(animationName);

            this.gameObject.SetActive(false);
        }
    }
}
