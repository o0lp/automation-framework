namespace Upmc.Automation.Api.Models;
/// <summary>
/// JSON Patch , RFC 6902. Used for partial updates.
/// https://tools.ietf.org/html/draft-ietf-appsawg-json-patch-10
/// </summary>
public abstract class JsonPatchElementList : List<JsonPatchElement>
{
}