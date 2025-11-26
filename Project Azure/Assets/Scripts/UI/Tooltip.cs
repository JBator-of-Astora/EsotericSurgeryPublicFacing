using UnityEngine;
using UnityEngine.UIElements;

public class Tooltip 
{
    private VisualElement root;
    private Button element;
    private VisualElement tooltipPane;

    public void SetupTooltip(VisualElement root, string elementName, string paneName)
    {

        this.root = root;

        element = root.Query<Button>(elementName);
        tooltipPane = root.Query<VisualElement>(paneName);

        element.clicked += open_tooltip;
    }

    protected void open_tooltip()
    {

        tooltipPane.style.display = DisplayStyle.Flex;
    }
}
