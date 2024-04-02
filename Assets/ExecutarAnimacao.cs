using UnityEngine;
using UnityEngine.UI;

public class ExecutarAnimacao : MonoBehaviour
{
    public Button botaoClique;
    public Animator animator;
    private bool primeiraAnimacaoAtivada = false;

    void Start()
    {
        
        botaoClique.onClick.AddListener(AlternarAnimacao);
    }

    void AlternarAnimacao()
    {
        
        if (!primeiraAnimacaoAtivada)
        {
           
            animator.SetTrigger("DriveOpen");
        }
        else
        {
            
            animator.SetTrigger("DriveClose");
        }


        primeiraAnimacaoAtivada = !primeiraAnimacaoAtivada;
    }
}
