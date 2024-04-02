using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class RotatingObject : XRGrabInteractable
{
    private bool isRotating = false;

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);

        // Inicia a rotação do objeto quando é agarrado
        isRotating = true;
    }

    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);

        // Para a rotação quando é solto
        isRotating = false;
    }

    void Update()
    {
        // Rotaciona o objeto apenas se estiver sendo agarrado
        if (isRotating)
        {
            RotateObject();
        }
    }

    private void RotateObject()
    {
        // Rotação contínua do objeto em torno do eixo Y
        float rotationSpeed = 5f; // Ajuste conforme necessário
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }
}
