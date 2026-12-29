using UnityEngine;

public class PatternDot : MonoBehaviour
{
    public int dotIndex;

    [Header("Visuals")]
    public Renderer dotRenderer;
    public Color normalColor = Color.cyan;
    public Color hoverColor = Color.yellow;
    public Color selectedColor = Color.green;

    private bool isSelected;

    private void Start()
    {
        if (dotRenderer == null)
            dotRenderer = GetComponent<Renderer>();

        SetColor(normalColor);
    }

    public void SetHover(bool hovering)
    {
        if (isSelected)
            return;

        SetColor(hovering ? hoverColor : normalColor);
    }

    public void Select()
    {
        isSelected = true;
        SetColor(selectedColor);
    }

    private void SetColor(Color color)
    {
        if (dotRenderer != null)
            dotRenderer.material.color = color;
    }
}
