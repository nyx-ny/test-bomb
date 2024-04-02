using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class OptionsManager : MonoBehaviour
{
    public ScrollRect scrollView;
    public float scrollSpeed = 0.1f; // Ajuste conforme necessário
    public Dropdown dropdown;

    public void MoveSelectionUp()
    {
        ScrollScrollView(-scrollSpeed);
    }

    public void MoveSelectionDown()
    {
        ScrollScrollView(scrollSpeed);
    }

    public void MoveSelectionLeft()
    {
        // Lógica para mover para a esquerda, se necessário
    }

    public void MoveSelectionRight()
    {
        // Lógica para mover para a direita, se necessário
        SimulateClickForRightArrow();
    }

    public void SimulateClickForRightArrow()
    {

        // Simula um clique em qualquer botão no canvas
        ExecuteEvents.Execute<IPointerClickHandler>(
            eventData: new PointerEventData(EventSystem.current),
            target: null,
            functor: (handler, eventData) => handler.OnPointerClick(null)
        );
    }

    void ScrollScrollView(float offset)
    {
        scrollView.verticalNormalizedPosition = Mathf.Clamp01(scrollView.verticalNormalizedPosition + offset);
    }
}
