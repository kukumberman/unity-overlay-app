using System;
using System.Windows.Forms;

public static class TrayItems
{
    public static event Action<ToolStripMenuItem> OnItemClicked;

    public static ToolStripMenuItem ButtonSpawnFood = new ToolStripMenuItem()
    {
        Text = "Spawn food",
    };

    public static ToolStripMenuItem CheckboxExcludeFromCapture = new ToolStripMenuItem()
    {
        Text = "Exclude from capture",
        CheckOnClick = true,
    };

    public static ToolStripMenuItem ScreenshotButton = new ToolStripMenuItem()
    {
        Text = "Make screenshot",
    };

    public static ToolStripMenuItem Checkbox = new ToolStripMenuItem()
    {
        Text = "Checkbox",
        CheckOnClick = true,
    };

    public static ToolStripMenuItem ExitButton = new ToolStripMenuItem() { Text = "Exit", };

    public static readonly ToolStripItem[] Collection = new[]
    {
        ButtonSpawnFood,
        CreateSeparator(),
        ScreenshotButton,
        CheckboxExcludeFromCapture,
        CreateSeparator(),
        Checkbox,
        CreateSeparator(),
        ExitButton
    };

    private static ToolStripItem CreateSeparator()
    {
        return new ToolStripSeparator();
    }

    public static void HandleClick(object sender, EventArgs e)
    {
        if (sender is ToolStripMenuItem menuItem)
        {
            OnItemClicked?.Invoke(menuItem);
        }
    }
}
