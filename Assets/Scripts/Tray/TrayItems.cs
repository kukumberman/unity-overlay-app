using System.Windows.Forms;

public static class TrayItems
{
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
}
