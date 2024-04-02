using UnityEngine;

public class TransicaoScript : MonoBehaviour
{
    public Animator animator; // Referência ao componente Animator
    public string nomeDaAnimacao = "NomeDaAnimacao"; // Substitua pelo nome real da sua animação

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void IniciarTransicao()
    {
        // Obtém as informações sobre o estado atual da animação
        AnimatorStateInfo currentState = animator.GetCurrentAnimatorStateInfo(0);

        // Verifica se a animação desejada não está em andamento
        if (!currentState.IsName(nomeDaAnimacao))
        {
            // Aciona o trigger para iniciar a animação
            animator.SetTrigger("IniciarAnimacao");
        }
    }

    // Método chamado ao final da animação (configure isso no Editor Unity)
    public void AnimacaoCompleta()
    {
        // Mude as informações ou ative/desative o novo layout aqui
        Debug.Log("Animacao Completa! Mudando para o próximo layout.");
    }
}
