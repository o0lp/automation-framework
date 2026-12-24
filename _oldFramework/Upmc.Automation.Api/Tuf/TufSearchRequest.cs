using Newtonsoft.Json;

namespace Upmc.Automation.Api.Tuf;

/// <summary>
/// Represents the request body sent to the Test User Finder Azure AI Search endpoint.
/// </summary>
public class TufSearchRequest
{
    private const string DefaultSearchFields = "firstName, lastName, memberId, planCode, iam_username";
    private const string SelectFields = "lastName, firstName, LineOfBusiness, memberStatus, memberId, dateOfBirth, memberStatus, zipCode, associatedMedicalOrDentalMemberId, tpaClient, tpaId, tpaDiv, iam_username, subgroupNumber, hixStatusDescription, spendingAccountBenefitType, segmentId, currentPBPIdentifier, currentContractNumber, relationshipDescription";

    /// <summary>
    /// Gets or sets whether the response should include the total result count.
    /// </summary>
    [JsonProperty("count")]
    public bool Count { get; set; }

    /// <summary>
    /// Gets or sets the maximum number of results to return.
    /// </summary>
    [JsonProperty("top")]
    public int Top { get; set; }

    /// <summary>
    /// Gets or sets the number of results to skip.
    /// </summary>
    [JsonProperty("skip")]
    public int Skip { get; set; }

    /// <summary>
    /// Gets or sets the ordering expression.
    /// </summary>
    [JsonProperty("orderby", NullValueHandling = NullValueHandling.Ignore)]
    public string OrderBy { get; set; }

    /// <summary>
    /// Gets or sets the search mode, such as any or all.
    /// </summary>
    [JsonProperty("searchMode", NullValueHandling = NullValueHandling.Ignore)]
    public string SearchMode { get; set; }

    /// <summary>
    /// Gets or sets the scoring profile.
    /// </summary>
    [JsonProperty("scoringProfile", NullValueHandling = NullValueHandling.Ignore)]
    public string ScoringProfile { get; set; }

    /// <summary>
    /// Gets or sets the fields included in the response.
    /// </summary>
    [JsonProperty("select", NullValueHandling = NullValueHandling.Ignore)]
    public string Select { get; set; }

    /// <summary>
    /// Gets or sets the fields searched for the query text.
    /// </summary>
    [JsonProperty("searchFields", NullValueHandling = NullValueHandling.Ignore)]
    public string SearchFields { get; set; }

    /// <summary>
    /// Gets or sets the minimum index coverage required for the request.
    /// </summary>
    [JsonProperty("minimumCoverage", NullValueHandling = NullValueHandling.Ignore)]
    public string MinimumCoverage { get; set; }

    /// <summary>
    /// Gets or sets the query syntax, such as simple or full.
    /// </summary>
    [JsonProperty("queryType", NullValueHandling = NullValueHandling.Ignore)]
    public string QueryType { get; set; }

    /// <summary>
    /// Gets or sets scoring parameter values.
    /// </summary>
    [JsonProperty("scoringParameters", NullValueHandling = NullValueHandling.Ignore)]
    public string[] ScoringParameters { get; set; }

    /// <summary>
    /// Gets or sets the fields for which highlighting is requested.
    /// </summary>
    [JsonProperty("highlight", NullValueHandling = NullValueHandling.Ignore)]
    public string Highlight { get; set; }

    /// <summary>
    /// Gets or sets the tag inserted before highlighted terms.
    /// </summary>
    [JsonProperty("highlightPreTag", NullValueHandling = NullValueHandling.Ignore)]
    public string HighlightPreTag { get; set; }

    /// <summary>
    /// Gets or sets the tag inserted after highlighted terms.
    /// </summary>
    [JsonProperty("highlightPostTag", NullValueHandling = NullValueHandling.Ignore)]
    public string HighlightPostTag { get; set; }

    /// <summary>
    /// Gets or sets the OData facet expressions.
    /// </summary>
    [JsonProperty("facets", NullValueHandling = NullValueHandling.Ignore)]
    public string[] Facets { get; set; }

    /// <summary>
    /// Gets or sets the OData filter expression.
    /// </summary>
    [JsonProperty("filter", NullValueHandling = NullValueHandling.Ignore)]
    public string Filter { get; set; }

    /// <summary>
    /// Gets or sets the search text.
    /// </summary>
    [JsonProperty("search")]
    public string Search { get; set; }

    /// <summary>
    /// Creates the request sent by the UI when the initial search page loads.
    /// </summary>
    /// <param name="dateFrom">The lower bound for the date-of-birth facet.</param>
    /// <param name="dateTo">The upper bound for the date-of-birth facet.</param>
    /// <returns>A request configured to load the initial facet data without member results.</returns>
    public static TufSearchRequest CreateInitialLoad(DateTimeOffset dateFrom, DateTimeOffset dateTo) =>
        CreateUiRequest(
            top: 0,
            dateFrom,
            dateTo,
            filter: null);

    /// <summary>
    /// Creates the request sent by the UI when filtering members by line of business.
    /// </summary>
    /// <param name="lineOfBusiness">The line-of-business value used in the OData filter.</param>
    /// <param name="dateFrom">The lower bound for the date-of-birth facet.</param>
    /// <param name="dateTo">The upper bound for the date-of-birth facet.</param>
    /// <returns>A request configured to return members for the specified line of business.</returns>
    public static TufSearchRequest CreateLineOfBusinessSearch(
        string lineOfBusiness,
        DateTimeOffset dateFrom,
        DateTimeOffset dateTo)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(lineOfBusiness);

        var escapedLineOfBusiness = lineOfBusiness.Replace("'", "''", StringComparison.Ordinal);
        return CreateUiRequest(
            top: 100,
            dateFrom,
            dateTo,
            filter: $"(LineOfBusiness eq '{escapedLineOfBusiness}')");
    }

    /// <summary>
    /// Creates a test-user search request from any combination of search options.
    /// </summary>
    /// <param name="options">The exact-match criteria to apply.</param>
    /// <param name="top">The maximum number of users to return.</param>
    /// <param name="skip">The number of users to skip.</param>
    /// <returns>An Azure AI Search request containing the combined filter.</returns>
    public static TufSearchRequest CreateUserSearch(
        TufSearchOptions options,
        int top = 100,
        int skip = 0)
    {
        ArgumentNullException.ThrowIfNull(options);

        var filters = new List<string>();
        AddStringFilter(filters, "firstName", options.FirstName);
        AddStringFilter(filters, "lastName", options.LastName);
        AddStringFilter(filters, "LineOfBusiness", options.LineOfBusiness);
        AddStringNotEqualFilter(filters, "LineOfBusiness", options.ExcludedLineOfBusiness);
        AddStringFilter(filters, "memberId", options.MemberId);
        AddStringFilter(filters, "planCode", options.PlanCode);
        AddStringFilter(filters, "iam_username", options.IamUsername);
        AddStringFilter(filters, "memberStatus", options.MemberStatus);
        AddStringFilter(filters, "zipCode", options.ZipCode);
        AddStringFilter(filters, "associatedMedicalOrDentalMemberId", options.AssociatedMedicalOrDentalMemberId);
        AddStringFilter(filters, "tpaClient", options.TpaClient);
        AddStringFilter(filters, "tpaId", options.TpaId);
        AddStringFilter(filters, "tpaDiv", options.TpaDiv);
        AddStringFilter(filters, "subgroupNumber", options.SubgroupNumber);
        AddStringFilter(filters, "hixStatusDescription", options.HixStatusDescription);
        AddStringFilter(filters, "spendingAccountBenefitType", options.SpendingAccountBenefitType);
        AddStringFilter(filters, "segmentId", options.SegmentId);
        AddStringFilter(filters, "currentPBPIdentifier", options.CurrentPbpIdentifier);
        AddStringFilter(filters, "currentContractNumber", options.CurrentContractNumber);
        AddStringFilter(filters, "relationshipDescription", options.RelationshipDescription);
        AddStringFilter(filters, "corpId", options.CorpId);
        AddStringFilter(filters, "groupNumber", options.GroupNumber);
        AddStringFilter(filters, "documentType", options.DocumentType);

        if (options.DateOfBirth.HasValue)
        {
            filters.Add($"(dateOfBirth eq {FormatDate(options.DateOfBirth.Value)})");
        }

        return new TufSearchRequest
        {
            Count = true,
            OrderBy = "memberId",
            SearchFields = DefaultSearchFields,
            Select = SelectFields,
            Skip = skip,
            Top = top,
            SearchMode = "any",
            QueryType = "simple",
            Search = "*",
            Filter = filters.Count == 0 ? null : string.Join(" and ", filters)
        };
    }

    /// <summary>
    /// Creates a free-text search request matching the UI search behavior.
    /// </summary>
    /// <param name="search">The text to search across the configured search fields.</param>
    /// <param name="top">The maximum number of users to return.</param>
    /// <param name="skip">The number of users to skip.</param>
    /// <returns>An Azure AI Search request containing the free-text query.</returns>
    public static TufSearchRequest CreateFreeSearch(
        string search,
        int top = 100,
        int skip = 0)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(search);

        return new TufSearchRequest
        {
            Count = true,
            OrderBy = "memberId",
            SearchFields = DefaultSearchFields,
            Select = SelectFields,
            Skip = skip,
            Top = top,
            SearchMode = "any",
            QueryType = "simple",
            Search = search
        };
    }

    /// <summary>
    /// Creates a search request for users born within a date range.
    /// </summary>
    /// <param name="dateOfBirthFrom">The inclusive lower date-of-birth bound.</param>
    /// <param name="dateOfBirthTo">The inclusive upper date-of-birth bound.</param>
    /// <param name="top">The maximum number of users to return.</param>
    /// <param name="skip">The number of users to skip.</param>
    /// <returns>An Azure AI Search request containing the date-of-birth filter.</returns>
    public static TufSearchRequest CreateDateOfBirthRangeSearch(
        DateTimeOffset dateOfBirthFrom,
        DateTimeOffset dateOfBirthTo,
        int top = 100,
        int skip = 0) =>
        new()
        {
            Count = true,
            OrderBy = "memberId",
            SearchFields = DefaultSearchFields,
            Select = SelectFields,
            Skip = skip,
            Top = top,
            SearchMode = "any",
            QueryType = "simple",
            Search = "*",
            Filter = $"dateOfBirth ge {FormatDate(dateOfBirthFrom)} and dateOfBirth le {FormatDate(dateOfBirthTo)}"
        };

    private static void AddStringFilter(List<string> filters, string fieldName, string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        var escapedValue = value.Replace("'", "''", StringComparison.Ordinal);
        filters.Add($"({fieldName} eq '{escapedValue}')");
    }

    private static void AddStringNotEqualFilter(List<string> filters, string fieldName, string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        var escapedValue = value.Replace("'", "''", StringComparison.Ordinal);
        filters.Add($"({fieldName} ne '{escapedValue}')");
    }

    private static TufSearchRequest CreateUiRequest(
        int top,
        DateTimeOffset dateFrom,
        DateTimeOffset dateTo,
        string filter) => new()
        {
            Count = true,
            OrderBy = "memberId",
            SearchFields = DefaultSearchFields,
            Select = SelectFields,
            Skip = 0,
            Top = top,
            SearchMode = "any",
            QueryType = "simple",
            Facets =
        [
            "LineOfBusiness,count:50,sort:count",
            $"dateOfBirth,values:{FormatDate(dateFrom)}|{FormatDate(dateTo)}",
            "memberStatus,count:50,sort:count",
            "documentType,count:50,sort:count",
            "corpId,count:50,sort:count",
            "groupNumber,count:50,sort:count",
            "subgroupNumber,count:50,sort:count",
            "planCode,count:50,sort:count",
            "hixStatusDescription,count:50,sort:count",
            "spendingAccountBenefitType,count:50,sort:count"
        ],
            Filter = filter,
            Search = "*"
        };

    private static string FormatDate(DateTimeOffset value) =>
        value.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", System.Globalization.CultureInfo.InvariantCulture);
}
