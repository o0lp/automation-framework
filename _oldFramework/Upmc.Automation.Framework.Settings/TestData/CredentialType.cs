namespace Upmc.Automation.Framework.Settings.TestData;

/// <summary>
/// Represents the type of credential used for authentication.
/// </summary>
public enum CredentialType
{
    /// <summary>
    /// Client credentials flow.
    /// </summary>
    Client,

    /// <summary>
    /// OAuth authentication flow.
    /// </summary>
    OAuth,

    /// <summary>
    /// Username/password authentication flow.
    /// </summary>
    Username
}
