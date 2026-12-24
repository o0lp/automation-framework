namespace Upmc.Automation.Selenium.Exceptions;

/// <summary>
/// cannot find accessible element by exception
/// </summary>
public class CannotFindAccessibleElementByException : CannotFindElementByLocatorException
{
    /// <summary>
    /// cannot find accessible element by exception
    /// </summary>
    /// <param name="by"></param>
    /// <param name="context"></param>
    /// <param name="candidates"></param>
    /// <param name="originalException"></param>
    public CannotFindAccessibleElementByException(By by, ISearchContext context, IList<IWebElement> candidates, Exception originalException = null) : base(by, context, originalException)
    {
        Candidates = candidates;
        _candidatesDescriptions = GetCandidatesDescriptions();
    }

    /// <summary>
    /// candidates
    /// </summary>
    public IList<IWebElement> Candidates { get; }
    private readonly List<string> _candidatesDescriptions;

    /// <summary>
    /// message
    /// </summary>
    public override string Message
    {
        get
        {
            if (Candidates is null || Candidates.Count.Equals(0))
            {
                return base.Message;
            }

            return $"{base.Message} which meets accessibility criteria. Potential candidates:{string.Join("", _candidatesDescriptions)}";
        }
    }

    private List<string> GetCandidatesDescriptions() => Candidates?
        .Select(x =>
        {
            try
            {
                return $"\r\n\t- {x.TagName}[Displayed={x.Displayed}, Enabled={x.Enabled}]";
            } catch
            {
                return null;
            }
        }).Where(x => !string.IsNullOrWhiteSpace(x))
        .ToList();
}