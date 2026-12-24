namespace Upmc.Automation.Logins.Views;

public class ChallengeQuestionsSettings
{
    public string FavoritePet { get; set; }
    public string WhereBorn { get; set; }
    public string MaidenName { get; set; }
    public string FullListTemp { get; set; }
    public string FavoriteMovie { get; set; }
    public string Graduate { get; set; }
    public string LicenseNumber { get; set; }
    public string FullListTemp2 { get; set; }

    public static ChallengeQuestionsSettings GetChallengeQuestionsSettings() => new()
    {
        FavoritePet = "pets",
        WhereBorn = "born",
        MaidenName = "maiden",
        FullListTemp = "favorite pet:pets|you born:born|maiden name:maiden",
        FavoriteMovie = "harry potter",
        Graduate = "1995",
        LicenseNumber = "1357",
        FullListTemp2 = "favorite Movie:harry potter|graduate:1995|license number:1357"
    };
}