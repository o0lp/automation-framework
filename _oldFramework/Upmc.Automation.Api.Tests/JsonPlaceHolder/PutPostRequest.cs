// ReSharper disable InconsistentNaming
// ReSharper disable once CheckNamespace
namespace Upmc.Automation.Api.Tests.JsonPlaceHolder;

[Route("/posts/{Id}")]
public class PutPostRequest : IPut, IReturn<PlaceholderPostResponse>
{
    public int id { get; init; }

    public int userId { get; set; }

    public string title { get; set; } = null!;

    public string body { get; set; } = null!;
}