using System.Globalization;

namespace Upmc.Automation.Selenium.WebControls.Angular;

/// <summary>
/// ng date picker control
/// </summary>
/// <param name="mappedElement"></param>
/// <param name="seleniumBaseInstance"></param>
public class NgDatePicker(
    IWebElement mappedElement,
    SeleniumBase seleniumBaseInstance) : NgElementBase(mappedElement, seleniumBaseInstance)
{
    private const string BodyCellContentLocator = "//div[@class='mat-calendar-body-cell-content mat-focus-indicator' and contains(.,'{0}')]/parent::td";
    private readonly By _calendarOverlayBy = By.CssSelector("div.cdk-overlay-pane.mat-datepicker-popup");
    private readonly By _calendarOverlayTitleBy = By.CssSelector("button[aria-label='Choose month and year'] > span.mat-button-wrapper");

    private bool Visible => _calendarOverlayBy.ElementExists(SeleniumBaseInstance, FastTimeoutMs, SuperFastTimeoutMs);

    private IWebElement CalendarOverlay => MappedElement.GetWebElement(SeleniumBaseInstance, _calendarOverlayBy);
    private IWebElement CalendarOverlayTitleButton => CalendarOverlay.GetWebElement(SeleniumBaseInstance, _calendarOverlayTitleBy);
    private IWebElement CalendarOverlayTitleSpan => WebDriver.GetWebElement(SeleniumBaseInstance, _calendarOverlayTitleBy);
    private IWebElement NextChevronButton => CalendarOverlay.GetWebElement(SeleniumBaseInstance, By.CssSelector("button[class*='mat-calendar-next-button']"));
    private IWebElement PreviousChevronButton => CalendarOverlay.GetWebElement(SeleniumBaseInstance, By.CssSelector("button[class*='mat-calendar-previous-button']"));

    /// <summary>
    /// select date from calendar
    /// </summary>
    /// <param name="date"></param>
    /// <returns></returns>
    public NgDatePicker SelectDateFromCalendar(DateTime date)
    {
        var theYear = date.ToString("yyyy", CultureInfo.InvariantCulture);
        var theMonth = date.ToString("MM", CultureInfo.InvariantCulture);
        var theDay = date.ToString("dd", CultureInfo.InvariantCulture);
        var items = new[] { theYear, theMonth, theDay };

        foreach (var item in items)
        {
            var title = CalendarOverlayTitleSpan.Text;

            switch (true)
            {
                case { } when item == theYear && !title.ContainsValue(theYear):
                    ChangeTheYear(date);
                    break;
                case { } when item.ContainsValue(theMonth) && !title.ContainsValue(theMonth):
                    ChangeTheMonth(date);
                    break;
            }
        }

        return this;
    }

    private void ClickTheTitleButton()
    {
        var height = CalendarOverlayTitleButton.Size.Height;
        var width = CalendarOverlayTitleButton.Size.Width;

        CalendarOverlayTitleButton.MoveToAndClickFromOffset(WebDriver, width / 4, height / 4);
    }

    private void ChangeTheMonth(DateTime dateValue)
    {
        if (CalendarOverlayTitleSpan.Text == dateValue.Year.ToString())
        {
            SetTheMonthByValue(dateValue.ToString("MMMM", CultureInfo.InvariantCulture));
            return;
        }

        while (true)
        {
            var title = CalendarOverlayTitleSpan.Text;
            var theYear = dateValue.Year;
            var sMonth = title.Contains(theYear.ToString()) ? title.Split(' ')[0].Trim() : title;
            var theMonth = DateTime.ParseExact(sMonth, "MMMM", CultureInfo.CurrentCulture).Month;
            var datePickerValue = new DateTime(theYear, theMonth, 1, 0, 0, 0);
            var newDateValueDate = new DateTime(theYear, dateValue.Month, 1, 0, 0, 0);
            var result = DateTime.Compare(newDateValueDate, datePickerValue);

            if (result < 0)
            {
                PreviousChevronButton.Click();
            }

            if (result > 0)
            {
                NextChevronButton.Click();
            }

            if (result is 0)
            {
                return;
            }
        }
    }

    private void ChangeTheYear(DateTime dateValue)
    {
        var theMonth = dateValue.Month;
        var theDay = dateValue.Day;

        ClickTheTitleButton();

        while (true)
        {
            var theYear = int.Parse(CalendarOverlayTitleSpan.Text);
            var curDateValue = new DateTime(theYear, theMonth, theDay);
            var result = DateTime.Compare(dateValue.Date, curDateValue.Date);

            switch (result)
            {
                case < 0:
                    PreviousChevronButton.Click();
                    break;
                case > 0:
                    NextChevronButton.Click();
                    break;
            }

            if (result == 0)
            {
                break;
            }
        }
    }

    private void SetTheDayValue(int weekValue, string value)
    {
        var dayValue = value.Length == 1 ? value.PadLeft(2, '0') : value;
        var findsBy = By.XPath($"//td/em[contains(.,'{weekValue}')]/ancestor::tr/td/button/span[text()='{dayValue}']/parent::button");
        var elements = CalendarOverlay.GetWebElements(SeleniumBaseInstance, findsBy);

        if (elements.IsEmpty())
        {
            throw new NoSuchElementException($"Unable to locate day {dayValue} for week {weekValue} in the calendar control");
        }

        var gridCell = elements.First();
        gridCell.MoveToAndClickFromOffset(WebDriver, gridCell.Size.Width / 2, gridCell.Size.Height / 2);
        WaitUntilClosed();
    }

    private void SetTheMonthByValue(string value)
    {
        var elements = CalendarOverlay.GetWebElements(SeleniumBaseInstance, By.XPath(string.Format(BodyCellContentLocator, value)));

        if (elements.IsEmpty())
        {
            throw new WebControlNoAvailableValuesException();
        }

        var element = elements.First();
        var divWidth = element.Size.Width / 2;

        element.MoveToAndClickFromOffset(WebDriver, divWidth);
    }

    private void WaitUntilClosed(ApplicationTimeouts? timeoutMs = null, ApplicationTimeouts? pollingInterval = null)
    {
        using var fluent = SeleniumBaseInstance.FluentWaitBuilder(timeoutMs ?? ShortTimeoutMs, pollingInterval ?? QuickTimeoutMs);
        fluent.Wait.Until(d => !Visible);
    }
}