using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PumpUI {
    public class RunAnimation : MonoBehaviour
    {
        [Header("Animação para rodar quando o objeto é ativado")]
        public Animator animator;
        public string animationName;

        void OnEnable()
        {
            if(animator == null) return;
            animator.Play(animationName, -1, 0f);

            this.gameObject.SetActive(false);
        }
    }
}
