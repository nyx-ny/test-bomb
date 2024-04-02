using UnityEngine;
using UnityEngine.UI;

public class ArrowButton : MonoBehaviour
{
    public OptionsManager optionsManager;
    public Direction direction;

    public enum Direction
    {
        Up,
        Down,
        Left,
        Right
    }


    void Start()
    {
        // Adiciona um listener para o evento de clique deste botão
        GetComponent<Button>().onClick.AddListener(MoveSelection);
    }

    void MoveSelection()
    {
        // Chama o método correspondente no OptionsManager com base na direção deste botão
        switch (direction)
        {
            case Direction.Up:
                optionsManager.MoveSelectionUp();
                break;
            case Direction.Down:
                optionsManager.MoveSelectionDown();
                break;
            case Direction.Left:
                optionsManager.MoveSelectionLeft();
                break;
            case Direction.Right:
                optionsManager.MoveSelectionRight();
                break;
        }
    }
}
