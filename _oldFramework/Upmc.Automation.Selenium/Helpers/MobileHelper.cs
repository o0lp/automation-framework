using System.Drawing;

namespace Upmc.Automation.Selenium.Helpers;

/// <summary>
/// mobile helper methods
/// </summary>
public class MobileHelper
{
    /// <summary>
    /// Compares 2 images to verify if they are identical. 
    /// This uses base64, so this is an exact comparison including metadata.
    /// </summary>
    /// <param name="image1"></param>
    /// <param name="image2"></param>
    /// <returns></returns>
    public bool ImageBitByBitComparison(Image image1, Image image2)
    {
        byte[] image1Bytes;
        byte[] image2Bytes;

        using (var stream = new MemoryStream())
        {
            image1.Save(stream, image1.RawFormat);
            image1Bytes = stream.ToArray();
        }

        using (var stream = new MemoryStream())
        {
            image2.Save(stream, image2.RawFormat);
            image2Bytes = stream.ToArray();
        }

        var image164 = Convert.ToBase64String(image1Bytes);
        var image264 = Convert.ToBase64String(image2Bytes);
        var match = string.Equals(image164, image264);

        return match;
    }

    /// <summary>
    /// Scroll mobile screen in the specified <paramref name="direction"/>
    /// </summary>
    /// <param name="direction"></param>
    /// <param name="driver"></param>
    public void ScrollScreen(string direction, IWebDriver driver)
    {
        var scrollObject = new Dictionary<string, string>
        {
            { "direction", direction }
        };

        ((IJavaScriptExecutor)driver).ExecuteScript("mobile: scroll", scrollObject);
    }
}