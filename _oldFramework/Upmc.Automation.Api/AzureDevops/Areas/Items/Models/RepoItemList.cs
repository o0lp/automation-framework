using Newtonsoft.Json;

namespace Upmc.Automation.Api.AzureDevops.Areas.Items.Models;

/// <summary>
/// Represents a list of repository items and the total count.
/// </summary>
public class RepoItemList
{
    /// <summary>
    /// Gets or sets the list of repository items.
    /// </summary>
    [JsonProperty("value")]
    public List<RepoItemModel> Items { get; set; }

    /// <summary>
    /// Gets or sets the total number of items in the list.
    /// </summary>
    public int Count { get; set; }
}