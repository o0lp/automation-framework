namespace Upmc.Automation.Selenium.Tests.TestElements;

/// <summary>
/// Provides car-related utility methods for retrieving available models by make.
/// </summary>
public class CarService
{
    /// <summary>
    /// Gets the available car models for the specified make.
    /// </summary>
    /// <param name="make">The car make (e.g., BMW, Honda, Tesla).</param>
    /// <returns>An array of model names for the specified make.</returns>
    /// <exception cref="ArgumentException">Thrown if the car make is invalid or not supported.</exception>
    public string[] GetModels(string make) => make switch
    {
        "BMW" => ["3 Series", "5 Series", "X3", "X5"],
        "Chevrolet" => ["Silverado", "Equinox", "Malibu", "Tahoe"],
        "Honda" => ["Civic", "Accord", "CR-V"],
        "Ford" => ["Mustang", "F-150", "Explorer", "Escape"],
        "Mercedes" => ["A-Class", "E-Class", "S-Class", "GLC"],
        "Tesla" => ["Model S", "Model 3", "Model X", "Model Y"],
        "Toyota" => ["Camry", "Corolla", "Highlander", "Rav4"],
        _ => throw new ArgumentException("Invalid car make", nameof(make))
    };
}