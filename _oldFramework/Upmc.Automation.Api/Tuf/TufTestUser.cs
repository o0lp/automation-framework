using Newtonsoft.Json;

namespace Upmc.Automation.Api.Tuf;

/// <summary>
/// Represents a test user returned by the Test User Finder API.
/// </summary>
public class TufTestUser
{
    /// <summary>
    /// Gets or sets the search relevance score.
    /// </summary>
    [JsonProperty("@search.score")]
    public double? SearchScore { get; set; }

    /// <summary>
    /// Gets or sets the member identifier.
    /// </summary>
    [JsonProperty("memberId")]
    public string MemberId { get; set; }

    /// <summary>
    /// Gets or sets the IAM username.
    /// </summary>
    [JsonProperty("iam_username")]
    public string IamUsername { get; set; }

    /// <summary>
    /// Gets or sets the spending account benefit type.
    /// </summary>
    [JsonProperty("spendingAccountBenefitType")]
    public string SpendingAccountBenefitType { get; set; }

    /// <summary>
    /// Gets or sets the segment identifier.
    /// </summary>
    [JsonProperty("segmentId")]
    public string SegmentId { get; set; }

    /// <summary>
    /// Gets or sets the current PBP identifier.
    /// </summary>
    [JsonProperty("currentPBPIdentifier")]
    public string CurrentPbpIdentifier { get; set; }

    /// <summary>
    /// Gets or sets the current contract number.
    /// </summary>
    [JsonProperty("currentContractNumber")]
    public string CurrentContractNumber { get; set; }

    /// <summary>
    /// Gets or sets the HIX status description.
    /// </summary>
    [JsonProperty("hixStatusDescription")]
    public string HixStatusDescription { get; set; }

    /// <summary>
    /// Gets or sets the last name.
    /// </summary>
    [JsonProperty("lastName")]
    public string LastName { get; set; }

    /// <summary>
    /// Gets or sets the first name.
    /// </summary>
    [JsonProperty("firstName")]
    public string FirstName { get; set; }

    /// <summary>
    /// Gets or sets the date of birth.
    /// </summary>
    [JsonProperty("dateOfBirth")]
    public DateTimeOffset? DateOfBirth { get; set; }

    /// <summary>
    /// Gets or sets the associated medical or dental member identifier.
    /// </summary>
    [JsonProperty("associatedMedicalOrDentalMemberId")]
    public string AssociatedMedicalOrDentalMemberId { get; set; }

    /// <summary>
    /// Gets or sets the line of business.
    /// </summary>
    [JsonProperty("LineOfBusiness")]
    public string LineOfBusiness { get; set; }

    /// <summary>
    /// Gets or sets the member status.
    /// </summary>
    [JsonProperty("memberStatus")]
    public string MemberStatus { get; set; }

    /// <summary>
    /// Gets or sets the subgroup number.
    /// </summary>
    [JsonProperty("subgroupNumber")]
    public string SubgroupNumber { get; set; }

    /// <summary>
    /// Gets or sets the relationship description.
    /// </summary>
    [JsonProperty("relationshipDescription")]
    public string RelationshipDescription { get; set; }

    /// <summary>
    /// Gets or sets the ZIP code.
    /// </summary>
    [JsonProperty("zipCode")]
    public string ZipCode { get; set; }

    /// <summary>
    /// Gets or sets the TPA client identifier.
    /// </summary>
    [JsonProperty("tpaClient")]
    public string TpaClient { get; set; }

    /// <summary>
    /// Gets or sets the TPA identifier.
    /// </summary>
    [JsonProperty("tpaId")]
    public string TpaId { get; set; }

    /// <summary>
    /// Gets or sets the TPA division.
    /// </summary>
    [JsonProperty("tpaDiv")]
    public string TpaDiv { get; set; }
}
