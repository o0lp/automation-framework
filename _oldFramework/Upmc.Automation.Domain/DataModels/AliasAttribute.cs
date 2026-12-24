namespace Upmc.Automation.Domain.DataModels;

/// <summary>
/// alias attribute to define multiple names for a class
/// </summary>
/// <param name="names"></param>
public class AliasAttribute(params string[] names) : Attribute
{
    /// <summary>
    /// names
    /// </summary>
    public string[] Names { get; set; } = names;
}