using System.Drawing;

namespace Upmc.Automation.Selenium.DataModels;

internal class BrowserWindow(Point position, Size size)
{
    public Point WindowPosition { get; set; } = position;
    public Size WindowSize { get; set; } = size;
}
