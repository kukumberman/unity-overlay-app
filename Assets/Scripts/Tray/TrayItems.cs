using System.Windows.Forms;

public static class TrayItems
{
    public static ToolStripMenuItem Checkbox = new ToolStripMenuItem()
    {
        Text = "Checkbox",
        CheckOnClick = true,
    };

    public static ToolStripMenuItem ExitButton = new ToolStripMenuItem() { Text = "Exit", };

    public static readonly ToolStripItem[] Collection = new[]
    {
        Checkbox,
        CreateSeparator(),
        ExitButton
    };

    private static ToolStripItem CreateSeparator()
    {
        return new ToolStripSeparator();
    }
}
