using System.Text.Json;

namespace Upmc.Automation.Api.Base;

/// <summary>
/// Provides descriptive content for common HTTP status codes.
/// </summary>
public class HttpSemanticsContent
{
    /// <summary>
    /// Returns a generic diagnostic block tailored to the HTTP status code.
    /// </summary>
    /// <param name="statusCode">The HTTP status code from the service response.</param>
    /// <returns>A formatted multi-line string beginning with "This usually indicates:" followed by
    /// status-code-specific bullet points and a corresponding troubleshooting hint.</returns>
    public static string GetStatusCodeDiagnostics(HttpStatusCode statusCode)
    {
        var sb = new StringBuilder().AppendLine("This usually indicates:");

        switch (statusCode)
        {
            // ── 2xx ────────────────────────────────────────────────────────────────
            case HttpStatusCode.OK:
            case HttpStatusCode.NoContent:
                break;

            // ── 400 ────────────────────────────────────────────────────────────────
            // The service rejected the request shape. Usually a malformed header value.
            case HttpStatusCode.BadRequest:
                sb.AppendLine("- The request was malformed or contained an invalid value")
                  .AppendLine("- The Authorization header format may be incorrect (expected: 'Bearer {token}')")
                  .AppendLine("- The Application ID may contain unexpected characters or be in the wrong format")
                  .AppendLine()
                  .AppendLine("Troubleshooting:")
                  .AppendLine("1. Verify the credential includes the required prefix or format")
                  .AppendLine("2. Check that the client identifier matches the expected format")
                  .AppendLine("3. Review the response body above for a validation error message from the service");
                break;

            // ── 401 ────────────────────────────────────────────────────────────────
            // The service explicitly rejected the token.
            case HttpStatusCode.Unauthorized:
                sb.AppendLine("- The authorization token is invalid, expired, or was not accepted by the service")
                  .AppendLine("- The token may have been obtained from a different tenant or environment")
                  .AppendLine("- The 'Bearer ' prefix may be missing from the Authorization header")
                  .AppendLine()
                  .AppendLine("Troubleshooting:")
                  .AppendLine("1. Re-run the OAuth flow to obtain a fresh token before calling this method")
                  .AppendLine("2. Confirm the token was issued by the correct authority for this environment")
                  .AppendLine("3. Ensure AuthenticationSettings runsettings values point to the same environment as the token issuer");
                break;

            // ── 403 ────────────────────────────────────────────────────────────────
            // The token is valid but lacks the required permission.
            case HttpStatusCode.Forbidden:
                sb.AppendLine("- The credential was accepted but the caller does not have permission for this resource")
                  .AppendLine("- The account or service principal may be missing the required role or scope")
                  .AppendLine("- The client identifier may be restricted to specific callers")
                  .AppendLine()
                  .AppendLine("Troubleshooting:")
                  .AppendLine("1. Verify the credential scope includes the permission required by this endpoint")
                  .AppendLine("2. Check that the test account has the required role assigned in the authorization service")
                  .AppendLine("3. Confirm the client identifier is accessible to this account or service principal");
                break;

            // ── 404 ────────────────────────────────────────────────────────────────
            // Nothing was found at the constructed URL.
            case HttpStatusCode.NotFound:
                sb.AppendLine("- The requested endpoint was not found at the constructed URL")
                  .AppendLine("- The service base URL may point to the wrong environment or instance")
                  .AppendLine("- The route may have changed or may not be deployed")
                  .AppendLine()
                  .AppendLine("Troubleshooting:")
                  .AppendLine("1. Verify the service base URL in the test configuration")
                  .AppendLine("2. Confirm the authorization service is deployed and the route has not changed")
                  .AppendLine("3. Check the full Request URL logged above is reachable from this machine/agent");
                break;

            // ── 500 ────────────────────────────────────────────────────────────────
            // The service itself threw an unhandled exception.
            case HttpStatusCode.InternalServerError:
                sb.AppendLine("- The service encountered an unhandled error processing the request")
                  .AppendLine("- This is a server-side failure; the token and request are likely valid")
                  .AppendLine("- The service may be in a degraded state or experiencing a transient fault")
                  .AppendLine()
                  .AppendLine("Troubleshooting:")
                  .AppendLine("1. Retry the test; transient 500 errors often resolve on the next attempt")
                  .AppendLine("2. Check application logs or the service health dashboard for the target environment")
                  .AppendLine("3. If the error persists, escalate to the team responsible for the authorization service");
                break;

            // ── 502 / 503 ──────────────────────────────────────────────────────────
            // The gateway or service is down.
            case HttpStatusCode.BadGateway:
            case HttpStatusCode.ServiceUnavailable:
                sb.AppendLine("- The service is unavailable or the gateway cannot reach it")
                  .AppendLine("- The service may be restarting, deploying, or experiencing an outage")
                  .AppendLine("- A network or infrastructure issue may be blocking the request")
                  .AppendLine()
                  .AppendLine("Troubleshooting:")
                  .AppendLine("1. Check the service health dashboard for the target environment")
                  .AppendLine("2. Retry the test after a short delay; availability issues are often transient")
                  .AppendLine("3. Confirm the test machine or agent can reach the service host");
                break;

            // ── 504 ────────────────────────────────────────────────────────────────
            // The gateway timed out waiting for the upstream service.
            case HttpStatusCode.GatewayTimeout:
                sb.AppendLine("- The request timed out waiting for the service to respond")
                  .AppendLine("- The service may be under heavy load or a downstream dependency is slow")
                  .AppendLine()
                  .AppendLine("Troubleshooting:")
                  .AppendLine("1. Retry the test; gateway timeouts are often transient under load")
                  .AppendLine("2. Check service health and recent deployment activity for the target environment")
                  .AppendLine("3. If timeouts are consistent, the service or its dependencies may need investigation");
                break;

            // ── Everything else ────────────────────────────────────────────────────
            case HttpStatusCode.Continue:
            case HttpStatusCode.SwitchingProtocols:
            case HttpStatusCode.Processing:
            case HttpStatusCode.EarlyHints:
            case HttpStatusCode.Created:
            case HttpStatusCode.Accepted:
            case HttpStatusCode.NonAuthoritativeInformation:
            case HttpStatusCode.ResetContent:
            case HttpStatusCode.PartialContent:
            case HttpStatusCode.MultiStatus:
            case HttpStatusCode.AlreadyReported:
            case HttpStatusCode.IMUsed:
            case HttpStatusCode.Ambiguous:
            case HttpStatusCode.Moved:
            case HttpStatusCode.Found:
            case HttpStatusCode.RedirectMethod:
            case HttpStatusCode.NotModified:
            case HttpStatusCode.UseProxy:
            case HttpStatusCode.Unused:
            case HttpStatusCode.RedirectKeepVerb:
            case HttpStatusCode.PermanentRedirect:
            case HttpStatusCode.PaymentRequired:
            case HttpStatusCode.MethodNotAllowed:
            case HttpStatusCode.NotAcceptable:
            case HttpStatusCode.ProxyAuthenticationRequired:
            case HttpStatusCode.RequestTimeout:
            case HttpStatusCode.Conflict:
            case HttpStatusCode.Gone:
            case HttpStatusCode.LengthRequired:
            case HttpStatusCode.PreconditionFailed:
            case HttpStatusCode.RequestEntityTooLarge:
            case HttpStatusCode.RequestUriTooLong:
            case HttpStatusCode.UnsupportedMediaType:
            case HttpStatusCode.RequestedRangeNotSatisfiable:
            case HttpStatusCode.ExpectationFailed:
            case HttpStatusCode.MisdirectedRequest:
            case HttpStatusCode.UnprocessableEntity:
            case HttpStatusCode.Locked:
            case HttpStatusCode.FailedDependency:
            case HttpStatusCode.UpgradeRequired:
            case HttpStatusCode.PreconditionRequired:
            case HttpStatusCode.TooManyRequests:
            case HttpStatusCode.RequestHeaderFieldsTooLarge:
            case HttpStatusCode.UnavailableForLegalReasons:
            case HttpStatusCode.NotImplemented:
            case HttpStatusCode.HttpVersionNotSupported:
            case HttpStatusCode.VariantAlsoNegotiates:
            case HttpStatusCode.InsufficientStorage:
            case HttpStatusCode.LoopDetected:
            case HttpStatusCode.NotExtended:
            case HttpStatusCode.NetworkAuthenticationRequired:
                break;
            default:
                sb.AppendLine("- An unexpected HTTP status code was returned by the service")
                  .AppendLine("- The request or service configuration may be incorrect")
                  .AppendLine("- The service may be returning a non-standard error for this environment")
                  .AppendLine()
                  .AppendLine("Troubleshooting:")
                  .AppendLine("1. Review the Response Details logged above for any error message from the service")
                   .AppendLine("2. Verify the request configuration and target environment")
                  .AppendLine("3. Check the service documentation or contact the service owner for this status code");
                break;
        }

        return sb.ToString();
    }

    /// <summary>
    /// Builds a concise, actionable diagnostic for an HTTP response.
    /// </summary>
    /// <param name="response">The HTTP response being diagnosed.</param>
    /// <param name="content">The raw response body.</param>
    /// <returns>A formatted diagnostic containing category, message, retryability, and correlation details.</returns>
    public static string GetServiceDiagnostic(HttpResponseMessage response, string content)
    {
        var category = GetCategory(response.StatusCode);
        var message = ExtractMessage(content);
        var retryable = IsRetryable(response.StatusCode);
        var diagnostic = new StringBuilder()
            .AppendLine($"CATEGORY: {category}")
            .AppendLine($"MESSAGE: {message ?? $"HTTP {(int)response.StatusCode} {response.StatusCode}"}")
            .AppendLine($"RETRYABLE: {(retryable ? "Yes" : "No")}");

        if (response.Headers.RetryAfter is not null)
        {
            diagnostic.AppendLine($"RETRY-AFTER: {response.Headers.RetryAfter}");
        }

        var correlation = GetCorrelationIdentifiers(response.Headers);
        if (!string.IsNullOrEmpty(correlation))
        {
            diagnostic.AppendLine($"CORRELATION: {correlation}");
        }

        return diagnostic.ToString();
    }

    private static string GetCategory(HttpStatusCode statusCode) => statusCode switch
    {
        HttpStatusCode.BadRequest or HttpStatusCode.UnprocessableEntity => "Validation",
        HttpStatusCode.Unauthorized => "Authentication",
        HttpStatusCode.Forbidden => "Authorization",
        HttpStatusCode.NotFound => "NotFound",
        HttpStatusCode.TooManyRequests => "RateLimited",
        _ when IsRetryable(statusCode) => "TransientServerError",
        _ => "HttpError"
    };

    private static bool IsRetryable(HttpStatusCode statusCode) => statusCode is
        HttpStatusCode.RequestTimeout or
        HttpStatusCode.TooManyRequests or
        HttpStatusCode.InternalServerError or
        HttpStatusCode.BadGateway or
        HttpStatusCode.ServiceUnavailable or
        HttpStatusCode.GatewayTimeout;

    private static string ExtractMessage(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(content);
            var message = FindMessage(document.RootElement);
            return LimitMessage(message);
        } catch (JsonException)
        {
            return LimitMessage(content.Trim());
        }
    }

    private static string FindMessage(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in element.EnumerateObject())
            {
                if (property.Name.Equals("message", StringComparison.OrdinalIgnoreCase) ||
                    property.Name.Equals("error_description", StringComparison.OrdinalIgnoreCase) ||
                    property.Name.Equals("detail", StringComparison.OrdinalIgnoreCase) ||
                    property.Name.Equals("title", StringComparison.OrdinalIgnoreCase))
                {
                    if (property.Value.ValueKind == JsonValueKind.String)
                    {
                        return property.Value.GetString();
                    }
                }

                var nestedMessage = FindMessage(property.Value);
                if (!string.IsNullOrWhiteSpace(nestedMessage))
                {
                    return nestedMessage;
                }
            }
        } else if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray())
            {
                var nestedMessage = FindMessage(item);
                if (!string.IsNullOrWhiteSpace(nestedMessage))
                {
                    return nestedMessage;
                }
            }
        }

        return null;
    }

    private static string LimitMessage(string message) => string.IsNullOrWhiteSpace(message)
        ? null
        : message.Length <= 500 ? message : $"{message[..497]}...";

    private static string GetCorrelationIdentifiers(
        IEnumerable<KeyValuePair<string, IEnumerable<string>>> headers) => string.Join(", ",
        headers?.Where(header => header.Key.Contains("trace", StringComparison.OrdinalIgnoreCase) ||
                                 header.Key.Contains("correlation", StringComparison.OrdinalIgnoreCase) ||
                                 header.Key.Contains("request-id", StringComparison.OrdinalIgnoreCase) ||
                                 header.Key.Equals("x-ms-request-id", StringComparison.OrdinalIgnoreCase))
            .Select(header => $"{header.Key}={string.Join(", ", header.Value)}") ?? []);

}