// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Api.Enums;

/// <summary>
/// Defines the different types of OAuth query parameter configurations.
/// </summary>
public enum OAuthQueryParamsType
{
    /// <summary>
    /// The standard ROPC flow.
    /// </summary>
    StandardROPC = 0,

    /// <summary>
    /// The ROPC authorization flow with a password.
    /// </summary>
    AuthorizePasswordROPC = 1,

    /// <summary>
    /// The ROPC authorization flow with a default nonce.
    /// </summary>
    AuthorizeDefaultNonceROPC = 2,

    /// <summary>
    /// The ROPC self-asserted confirmation flow.
    /// </summary>
    SelfAssertedConfirmed = 3,

    /// <summary>
    /// The ROPC SAML assertions consumer flow.
    /// </summary>
    SamlpSsoAssertionsConsumerROPC = 4,

    /// <summary>
    /// The ROPC self-asserted sign-in name flow.
    /// </summary>
    SelfAssertedSignInName = 5,

    /// <summary>
    /// The ROPC self-asserted username or email flow.
    /// </summary>
    SelfAssertedUserNameOrEmail = 6,

    /// <summary>
    /// The Azure AD B2C password flow.
    /// </summary>
    StandardB2C = 7,

    /// <summary>
    /// The Azure AD B2C authorization flow with a password.
    /// </summary>
    AuthorizePasswordB2C = 8,

    /// <summary>
    /// The Azure AD B2C authorization flow with a default nonce.
    /// </summary>
    AuthorizeDefaultNonceB2C = 9,

    /// <summary>
    /// The Azure AD B2C self-asserted confirmation flow.
    /// </summary>
    SelfAssertedConfirmedB2C = 10,

    /// <summary>
    /// The Azure AD B2C SAML assertions consumer flow.
    /// </summary>
    SamlpSsoAssertionsConsumerB2C = 11,

    /// <summary>
    /// The Azure AD B2C self-asserted sign-in name flow.
    /// </summary>
    SelfAssertedSignInNameB2C = 12,

    /// <summary>
    /// The Azure AD B2C self-asserted username or email flow.
    /// </summary>
    SelfAssertedUserNameOrEmailB2C = 13
}