namespace Upmc.Automation.Logins.Views.Salesforce;

public class SalesForceSearchResultsView : LoginsPageObjectsBase
{
    public SalesForceSearchResultsView(SeleniumBase seleniumBase) : base(seleniumBase)
    {
        WaitForRequiredElement(RelatedLeadsTableBy);
    }

    public SalesForceSearchResultsView ClickRowWhereColumnHasValue(string tableName, string value)
    {
        var table = GetTableElementByName(tableName);
        var headers = GetWebControls<ElementBase>(By.CssSelector("th"), table);
        var item = headers.First(hdr => hdr.Text.ToLower().Equals(value.ToLower()));

        item.Click();
        SeleniumBaseInstance.WriteEvent(LogEventType.TestStep, $"Clicked '{item.Text}' in search results Table");
        return this;
    }

    #region Page Objects

    private static Table GetTableElementByName(string tableName)
    {
        var by = tableName switch
        {
            "Accounts" => By.XPath("//*[@id='Account_body']/table"),
            "Activitys" => By.XPath("//*[@id='Activity_body']/table"),
            "Campaigns" => By.XPath("//*[@id='Campaign_body']/table"),
            "CaseComments" => By.XPath("//*[@id='CaseComment_body']/table"),
            "Contacts" => By.XPath("//*[@id='Contact_body']/table"),
            "Leads" => By.XPath("//*[@id='Lead_body']/table"),
            _ => throw new NoSuchElementException($"Table with the name \"{tableName}\" could not be located on the page.")
        };

        return GetWebControl<Table>(by);
    }

    #endregion
}