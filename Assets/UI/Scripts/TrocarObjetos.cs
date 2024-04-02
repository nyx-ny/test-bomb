using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class TrocarObjetos : MonoBehaviour
{
    public Button botaoTroca;
    public GameObject[] objetosParaTrocar;
    private int indiceAtual = 0;

    void Start()
    {

        botaoTroca.onClick.AddListener(TrocarObjetosS);
    }

    void TrocarObjetosS()
    {
        // Desativa o objeto atual
        objetosParaTrocar[indiceAtual].SetActive(false);

        // Incrementa o índice ou reinicia se atingir o final do array
        indiceAtual = (indiceAtual + 1) % objetosParaTrocar.Length;

        // Ativa o próximo objeto imediatamente
        objetosParaTrocar[indiceAtual].SetActive(true);

        // Após 1 segundo, desativa o segundo objeto e ativa o terceiro
        StartCoroutine(AtivarComDelay(objetosParaTrocar[indiceAtual]));
    }

    IEnumerator AtivarComDelay(GameObject objeto)
    {
        yield return new WaitForSeconds(1f);

        // Desativa o segundo objeto
        objeto.SetActive(false);

        // Incrementa o índice ou reinicia se atingir o final do array
        indiceAtual = (indiceAtual + 1) % objetosParaTrocar.Length;

        // Ativa o terceiro objeto
        objetosParaTrocar[indiceAtual].SetActive(true);
    }
}
