namespace Upmc.Automation.Api.Tuf;

/// <summary>
/// Specifies one or more exact-match criteria for finding Test User Finder users.
/// Populated criteria are combined with an OData <c>and</c> expression.
/// </summary>
public class TufSearchOptions
{
    /// <summary>
    /// Gets or sets the first name.
    /// </summary>
    public string FirstName { get; set; }

    /// <summary>
    /// Gets or sets the last name.
    /// </summary>
    public string LastName { get; set; }

    /// <summary>
    /// Gets or sets the line of business.
    /// </summary>
    public string LineOfBusiness { get; set; }

    /// <summary>
    /// Gets or sets the line of business to exclude.
    /// </summary>
    public string ExcludedLineOfBusiness { get; set; }

    /// <summary>
    /// Gets or sets the member identifier.
    /// </summary>
    public string MemberId { get; set; }

    /// <summary>
    /// Gets or sets the plan code.
    /// </summary>
    public string PlanCode { get; set; }

    /// <summary>
    /// Gets or sets the IAM username.
    /// </summary>
    public string IamUsername { get; set; }

    /// <summary>
    /// Gets or sets the member status.
    /// </summary>
    public string MemberStatus { get; set; }

    /// <summary>
    /// Gets or sets the ZIP code.
    /// </summary>
    public string ZipCode { get; set; }

    /// <summary>
    /// Gets or sets the associated medical or dental member identifier.
    /// </summary>
    public string AssociatedMedicalOrDentalMemberId { get; set; }

    /// <summary>
    /// Gets or sets the TPA client.
    /// </summary>
    public string TpaClient { get; set; }

    /// <summary>
    /// Gets or sets the TPA identifier.
    /// </summary>
    public string TpaId { get; set; }

    /// <summary>
    /// Gets or sets the TPA division.
    /// </summary>
    public string TpaDiv { get; set; }

    /// <summary>
    /// Gets or sets the subgroup number.
    /// </summary>
    public string SubgroupNumber { get; set; }

    /// <summary>
    /// Gets or sets the HIX status description.
    /// </summary>
    public string HixStatusDescription { get; set; }

    /// <summary>
    /// Gets or sets the spending account benefit type.
    /// </summary>
    public string SpendingAccountBenefitType { get; set; }

    /// <summary>
    /// Gets or sets the segment identifier.
    /// </summary>
    public string SegmentId { get; set; }

    /// <summary>
    /// Gets or sets the current PBP identifier.
    /// </summary>
    public string CurrentPbpIdentifier { get; set; }

    /// <summary>
    /// Gets or sets the current contract number.
    /// </summary>
    public string CurrentContractNumber { get; set; }

    /// <summary>
    /// Gets or sets the relationship description.
    /// </summary>
    public string RelationshipDescription { get; set; }

    /// <summary>
    /// Gets or sets the corporate identifier.
    /// </summary>
    public string CorpId { get; set; }

    /// <summary>
    /// Gets or sets the group number.
    /// </summary>
    public string GroupNumber { get; set; }

    /// <summary>
    /// Gets or sets the document type.
    /// </summary>
    public string DocumentType { get; set; }

    /// <summary>
    /// Gets or sets the date of birth.
    /// </summary>
    public DateTimeOffset? DateOfBirth { get; set; }
}
