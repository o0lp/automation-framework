using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Upmc.Automation.Api.Reporting.Areas.FullyQualifiedTest.V1.Models;

/// <summary>
/// Represents the model for updating an existing fully qualified test record.
/// </summary>
public class FullyQualifiedTestUpdate
{
    /// <summary>
    /// Gets or sets the unique identifier key for the fully qualified test.
    /// </summary>
    public int Key { get; set; }

    /// <summary>
    /// Gets or sets the name of the repository containing the test.
    /// </summary>
    [DefaultValue("PC-Automation")]
    [Required]
    public string RepositoryName { get; set; }

    /// <summary>
    /// Gets or sets the tag associated with the test for categorization or filtering.
    /// </summary>
    [DefaultValue("Disabled")]
    [Required]
    public string TestTag { get; set; }

    /// <summary>
    /// Gets or sets the fully qualified path to the test.
    /// </summary>
    [DefaultValue("Automation.Service.Regression.Tests.Scripts.UPDATE")]
    [Required]
    public string TestPath { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the test is archived and excluded from active queries.
    /// </summary>
    [DefaultValue(false)]
    [Required]
    public bool IsArchived { get; set; }

    /// <summary>
    /// Gets or sets the name of the team associated with the test.
    /// </summary>
    [DefaultValue("Keystone")]
    public string TeamName { get; set; }

    /// <summary>
    /// Gets or sets the list of owners associated with the test, each represented by a <see cref="FullyQualifiedTestOwnerDto"/>.
    /// </summary>
    public List<FullyQualifiedTestOwnerDto> Owners { get; set; }
}