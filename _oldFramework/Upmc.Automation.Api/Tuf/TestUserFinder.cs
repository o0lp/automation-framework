namespace Upmc.Automation.Api.Tuf;

/// <summary>
/// Provides methods for finding test users in the Test User Finder API.
/// </summary>
public class TestUserFinder
{
    private const string DentalVisionLineOfBusiness = "DENTAL/VISION";

    /// <summary>
    /// Gets medical members whose line of business is not Dental/Vision.
    /// </summary>
    /// <param name="top">The maximum number of members to return.</param>
    /// <param name="skip">The number of members to skip.</param>
    /// <returns>The matching medical members.</returns>
    public static Task<IReadOnlyList<TufTestUser>> GetMedicalMembers(
        int top = 100,
        int skip = 0) =>
        GetTestUsers(new TufSearchOptions { ExcludedLineOfBusiness = DentalVisionLineOfBusiness }, top, skip);

    /// <summary>
    /// Gets Dental/Vision members.
    /// </summary>
    /// <param name="top">The maximum number of members to return.</param>
    /// <param name="skip">The number of members to skip.</param>
    /// <returns>The matching Dental/Vision members.</returns>
    public static Task<IReadOnlyList<TufTestUser>> GetDentalVisionMembers(
        int top = 100,
        int skip = 0) =>
        GetTestUsers(new TufSearchOptions { LineOfBusiness = DentalVisionLineOfBusiness }, top, skip);
    /// <summary>
    /// Gets test users by IAM username.
    /// </summary>
    /// <param name="search">The text to search across the configured search fields.</param>
    /// <returns>The matching test users.</returns>
    public static Task<IReadOnlyList<TufTestUser>> GetTestUsers(
        string search = "test.user") =>
        GetTestUsersFromFreeSearch(search);

    /// <summary>
    /// Gets test users matching any combination of the supplied search options.
    /// </summary>
    /// <param name="options">The exact-match criteria to apply.</param>
    /// <param name="top">The maximum number of users to return.</param>
    /// <param name="skip">The number of users to skip.</param>
    /// <returns>The matching test users as deserialized objects.</returns>
    public static async Task<IReadOnlyList<TufTestUser>> GetTestUsers(
        TufSearchOptions options,
        int top = 100,
        int skip = 0)
    {
        var response = await TufSearchClient.Search(
            TufSearchRequest.CreateUserSearch(options, top, skip));

        return response.Result?.Data?.Value ?? [];
    }

    /// <summary>
    /// Gets the first test user matching the supplied search options.
    /// </summary>
    /// <param name="options">The exact-match criteria to apply.</param>
    /// <returns>The first matching test user, or <see langword="null"/> when no users match.</returns>
    public static async Task<TufTestUser> GetTestUser(TufSearchOptions options)
    {
        var users = await GetTestUsers(
            options,
            top: 1);

        return users.FirstOrDefault();
    }

    /// <summary>
    /// Gets test users by member identifier.
    /// </summary>
    /// <param name="memberId">The member identifier.</param>
    /// <returns>The matching test users.</returns>
    public static Task<IReadOnlyList<TufTestUser>> GetTestUsersByMemberId(
        string memberId) =>
        GetTestUsers(new TufSearchOptions { MemberId = memberId });

    /// <summary>
    /// Gets test users by first name.
    /// </summary>
    /// <param name="firstName">The first name.</param>
    /// <returns>The matching test users.</returns>
    public static Task<IReadOnlyList<TufTestUser>> GetTestUsersByFirstName(
        string firstName) =>
        GetTestUsers(new TufSearchOptions { FirstName = firstName });

    /// <summary>
    /// Gets test users by last name.
    /// </summary>
    /// <param name="lastName">The last name.</param>
    /// <returns>The matching test users.</returns>
    public static Task<IReadOnlyList<TufTestUser>> GetTestUsersByLastName(
        string lastName) =>
        GetTestUsersFromFreeSearch(lastName);

    /// <summary>
    /// Gets test users by line of business.
    /// </summary>
    /// <param name="lineOfBusiness">The line of business.</param>
    /// <returns>The matching test users.</returns>
    public static Task<IReadOnlyList<TufTestUser>> GetTestUsersByLineOfBusiness(
        string lineOfBusiness) =>
        GetTestUsers(new TufSearchOptions { LineOfBusiness = lineOfBusiness });

    /// <summary>
    /// Gets test users by plan code.
    /// </summary>
    /// <param name="planCode">The plan code.</param>
    /// <returns>The matching test users.</returns>
    public static Task<IReadOnlyList<TufTestUser>> GetTestUsersByPlanCode(
        string planCode) =>
        GetTestUsers(new TufSearchOptions { PlanCode = planCode });

    /// <summary>
    /// Gets test users by plan code.
    /// </summary>
    /// <param name="eligibilityStatus">The eligibility status.</param>
    /// <returns>The matching test users.</returns>
    public static Task<IReadOnlyList<TufTestUser>> GetTestUsersByEligibilityStatus(
        string eligibilityStatus = "Termed") =>
        GetTestUsers(new TufSearchOptions { MemberStatus = eligibilityStatus });

    /// <summary>
    /// Gets test users by client.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <returns>The matching test users.</returns>
    public static Task<IReadOnlyList<TufTestUser>> GetTestUsersByClient(
        string client) =>
        GetTestUsers(new TufSearchOptions { DocumentType = client });

    /// <summary>
    /// Gets test users by group number.
    /// </summary>
    /// <param name="groupNumber">The group number.</param>
    /// <returns>The matching test users.</returns>
    public static Task<IReadOnlyList<TufTestUser>> GetTestUsersByGroupNumber(
        string groupNumber) =>
        GetTestUsers(new TufSearchOptions { GroupNumber = groupNumber });

    /// <summary>
    /// Gets test users by corp ID.
    /// </summary>
    /// <param name="corpId">The corp ID.</param>
    /// <returns>The matching test users.</returns>
    public static Task<IReadOnlyList<TufTestUser>> GetTestUsersByCorpId(
        string corpId) =>
        GetTestUsers(new TufSearchOptions { CorpId = corpId });

    /// <summary>
    /// Gets test users by subgroup number.
    /// </summary>
    /// <param name="subgroupNumber">The subgroup number.</param>
    /// <returns>The matching test users.</returns>
    public static Task<IReadOnlyList<TufTestUser>> GetTestUsersBySubgroupNumber(
        string subgroupNumber) =>
        GetTestUsers(new TufSearchOptions { SubgroupNumber = subgroupNumber });

    /// <summary>
    /// Gets test users by TPA ID.
    /// </summary>
    /// <param name="tpaId">The TPA ID.</param>
    /// <returns></returns>
    public static Task<IReadOnlyList<TufTestUser>> GetTestUsersByTpaId(
        string tpaId) =>
        GetTestUsers(new TufSearchOptions { TpaId = tpaId });

    /// <summary>
    /// Gets test users by TPA ID.
    /// </summary>
    /// <param name="tpaId">The TPA ID.</param>
    /// <param name="tpaDiv">The TPA division.</param>
    /// <param name="checkLob">Whether to check the line of business.</param>
    /// <returns>The matching test users.</returns>
    public static Task<IReadOnlyList<TufTestUser>> GetMedicalMembersWithTpa(
        string tpaId = "000001",
        string tpaDiv = "0001",
        bool checkLob = true) =>
        GetMedicalMembersByOptions(new TufSearchOptions { TpaId = tpaId, TpaDiv = tpaDiv }, checkLob);

    /// <summary>
    /// Gets Dental/Vision members by TPA ID.
    /// </summary>
    /// <param name="tpaId">The TPA identifier.</param>
    /// <param name="tpaDiv">The TPA division.</param>
    /// <param name="checkLob">Whether to check the line of business.</param>
    /// <returns>The matching Dental/Vision members.</returns>
    public static Task<IReadOnlyList<TufTestUser>> GetDentalVisionMembersWithTpa(
        string tpaId = "000001",
        string tpaDiv = "0002",
        bool checkLob = true) =>
        GetDentalVisionMembersByOptions(new TufSearchOptions { TpaId = tpaId, TpaDiv = tpaDiv }, checkLob);

    /// <summary>
    /// Gets test users by TPA client.
    /// </summary>
    /// <param name="tpaClient"></param>
    /// <returns></returns>
    public static Task<IReadOnlyList<TufTestUser>> GetTestUsersByTpaClient(
        string tpaClient) =>
        GetTestUsers(new TufSearchOptions { TpaClient = tpaClient });

    /// <summary>
    /// Gets test users by TPA client.
    /// </summary>
    /// <param name="tpaClient"></param>
    /// <param name="checkLob">Whether to check the line of business.</param>
    /// <returns></returns>
    public static Task<IReadOnlyList<TufTestUser>> GetMedicalMembersWithTpaClient(
        string tpaClient = "000001",
        bool checkLob = true) =>
        GetMedicalMembersByOptions(new TufSearchOptions { TpaClient = tpaClient }, checkLob);

    /// <summary>
    /// Gets Dental/Vision members by TPA client.
    /// </summary>
    /// <param name="tpaClient">The TPA client.</param>
    /// <param name="checkLob">Whether to check the line of business.</param>
    /// <returns>The matching Dental/Vision members.</returns>
    public static Task<IReadOnlyList<TufTestUser>> GetDentalVisionMembersWithTpaClient(
        string tpaClient = "000001",
        bool checkLob = true) =>
        GetDentalVisionMembersByOptions(new TufSearchOptions { TpaClient = tpaClient }, checkLob);

    /// <summary>
    /// Gets test users by TPA division.
    /// </summary>
    /// <param name="tpaDiv"></param>
    /// <returns></returns>
    public static Task<IReadOnlyList<TufTestUser>> GetTestUsersByTpaDiv(
        string tpaDiv) =>
        GetTestUsers(new TufSearchOptions { TpaDiv = tpaDiv });

    /// <summary>
    /// Gets test users by TPA division.
    /// </summary>
    /// <param name="tpaDiv"></param>
    /// <param name="checkLob"></param>
    /// <returns></returns>
    public static Task<IReadOnlyList<TufTestUser>> GetMedicalMembersWithTpaDiv(
        string tpaDiv = "0001",
        bool checkLob = true) =>
        GetMedicalMembersByOptions(new TufSearchOptions { TpaDiv = tpaDiv }, checkLob);

    /// <summary>
    /// Gets Dental/Vision members by TPA division.
    /// </summary>
    /// <param name="tpaDiv">The TPA division.</param>
    /// <param name="checkLob">Whether to check the line of business.</param>
    /// <returns>The matching Dental/Vision members.</returns>
    public static Task<IReadOnlyList<TufTestUser>> GetDentalVisionMembersWithTpaDiv(
        string tpaDiv = "0001",
        bool checkLob = true) =>
        GetDentalVisionMembersByOptions(new TufSearchOptions { TpaDiv = tpaDiv }, checkLob);

    /// <summary>
    /// Gets test users whose age falls within the specified age year.
    /// </summary>
    /// <param name="age">The age of the users to find.</param>
    /// <returns>The matching test users.</returns>
    public static async Task<IReadOnlyList<TufTestUser>> GetTestUsersByAge(int age)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(age);

        var today = DateTimeOffset.UtcNow.Date;
        var dateOfBirthFrom = today.AddYears(-(age + 1)).AddDays(1);
        var dateOfBirthTo = today.AddYears(-age).AddDays(1).AddTicks(-1);
        var response = await TufSearchClient.Search(
            TufSearchRequest.CreateDateOfBirthRangeSearch(dateOfBirthFrom, dateOfBirthTo));

        return response.Result?.Data?.Value ?? [];
    }

    private static async Task<IReadOnlyList<TufTestUser>> GetTestUsersFromFreeSearch(
        string search)
    {
        var response = await TufSearchClient.Search(TufSearchRequest.CreateFreeSearch(search));
        return response.Result?.Data?.Value ?? [];
    }

    private static Task<IReadOnlyList<TufTestUser>> GetMedicalMembersByOptions(
        TufSearchOptions options,
        bool checkLob)
    {
        if (checkLob)
        {
            options.ExcludedLineOfBusiness = DentalVisionLineOfBusiness;
        }
        return GetTestUsers(options);
    }

    private static Task<IReadOnlyList<TufTestUser>> GetDentalVisionMembersByOptions(
        TufSearchOptions options,
        bool checkLob)
    {
        if (checkLob)
        {
            options.LineOfBusiness = DentalVisionLineOfBusiness;
        }
        return GetTestUsers(options);
    }
}
