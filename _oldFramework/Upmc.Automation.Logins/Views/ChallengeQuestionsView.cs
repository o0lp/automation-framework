namespace Upmc.Automation.Logins.Views;

public class ChallengeQuestionsView : LoginsPageObjectsBase
{
    public ChallengeQuestionsView(SeleniumBase seleniumBase) : base(seleniumBase)
    {
        WaitForRequiredElement(Question0TextBoxBy, nameof(ChallengeQuestionsView), ExtendedTimeout);
    }

    public ChallengeQuestionsView AnswerChallengeQuestions(ChallengeQuestionsSettings challengeQuestionResponses)
    {
        AnswerQuestions(Question0TextBox, Question0Label, challengeQuestionResponses);
        AnswerQuestions(Questions1TextBox, Question1Label, challengeQuestionResponses);
        SubmitButton.ClickButton();
        return this;
    }

    #region Elements

    private Button SubmitButton => GetWebControl<Button>(By.Id("Button1"));
    private Span Question0Label => GetWebControl<Span>(By.Id("cqChallengeQuestion0_labChallengeQuestion"));
    private Span Question1Label => GetWebControl<Span>(By.Id("cqChallengeQuestion1_labChallengeQuestion"));
    private TextArea Question0TextBox => GetWebControl<TextArea>(Question0TextBoxBy);
    private TextArea Questions1TextBox => GetWebControl<TextArea>(By.Id("cqChallengeQuestion1_txtChallengeQuestionAnswer"));

    #endregion

    #region PrivateMethods

    private static void AnswerQuestions(
        TextArea textArea,
        WebControlBase label,
        ChallengeQuestionsSettings challengeQuestionResponses)
    {
        var labelText = label.Text.ToLower();
        var response = true switch
        {
            { } when labelText.HasValue("town") => challengeQuestionResponses.WhereBorn,
            { } when labelText.HasValue("maiden") => challengeQuestionResponses.MaidenName,
            { } when labelText.HasValue("pet") => challengeQuestionResponses.FavoritePet,
            { } when labelText.HasValue("movie") => challengeQuestionResponses.FavoriteMovie,
            { } when labelText.HasValue("graduate") => challengeQuestionResponses.Graduate,
            { } when labelText.HasValue("license") => challengeQuestionResponses.LicenseNumber,
            { } when labelText.ToLower().Contains("license", StringComparison.OrdinalIgnoreCase) => challengeQuestionResponses.LicenseNumber,
            _ => throw new NotSupportedException($"the response for \"{labelText}\" is currently not supported!")
        };

        textArea.SetTextAreaValue(response);
    }

    #endregion
}