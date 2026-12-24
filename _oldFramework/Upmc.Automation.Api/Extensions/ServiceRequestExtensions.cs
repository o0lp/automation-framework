using Newtonsoft.Json;
using ServiceStack.Text;
using System.Globalization;
using Encoding = System.Text.Encoding;
using HttpClient = System.Net.Http.HttpClient;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace Upmc.Automation.Api.Extensions;

/// <summary>
/// Provides extension methods for <see cref="ServiceRequest"/> covering the full HTTP request lifecycle:
/// parameter processing, request dispatch, typed deserialization, response logging, and header manipulation.
/// </summary>
/// <remarks>
/// The two primary entry points are <see cref="Execute{TResponse}"/> for typed responses and
/// <see cref="Execute"/> for dynamic/untyped responses. Both delegate to the private
/// <c>RunService</c> pipeline which handles URL construction, HTTP dispatch, timing, and logging.
/// </remarks>
public static class ServiceRequestExtensions
{
    extension(ServiceRequest request)
    {
        /// <summary>
        /// Executes the service request and deserializes the response body into <typeparamref name="TResponse"/>.
        /// </summary>
        /// <typeparam name="TResponse">
        /// The strongly-typed model the JSON response body will be deserialized into.
        /// Must be a reference type.
        /// </typeparam>
        /// <param name="suppressLogging">When <see langword="true"/>, skips writing request/response details to the test log.</param>
        /// <param name="allowNullData">When <see langword="true"/>, a <see langword="null"/> response body does not throw. Defaults to <see langword="false"/>.</param>
        /// <param name="displayUrls">When <see langword="true"/>, prints the final resolved URL to the test log. Defaults to <see langword="false"/>.</param>
        /// <returns>
        /// A <see cref="Response{TResponse}"/> whose <c>Content</c> property holds the raw JSON string
        /// and whose <c>Result.Data</c> property holds the deserialized <typeparamref name="TResponse"/> instance.
        /// </returns>
        /// <example>
        /// Execute a GET and assert on a typed model:
        /// <code>
        /// var response = await request.Execute&lt;UserDto&gt;();
        /// </code>
        /// Suppress logging in a performance-sensitive test:
        /// <code>
        /// var response = await request.Execute&lt;UserDto&gt;(suppressLogging: true);
        /// </code>
        /// </example>
        public async Task<Response<TResponse>> Execute<TResponse>(
            bool suppressLogging = false,
            bool allowNullData = false,
            bool displayUrls = false) where TResponse : class
        {
            return await request.RunService<TResponse>(suppressLogging, allowNullData, displayUrls);
        }

        /// <summary>
        /// Executes the service request and returns the response without deserializing into a specific model.
        /// Useful for status-only assertions or when the response schema is unknown/variable.
        /// </summary>
        /// <param name="suppressLogging">When <see langword="true"/>, skips writing request/response details to the test log.</param>
        /// <param name="allowNullData">When <see langword="true"/>, a <see langword="null"/> response body does not throw. Defaults to <see langword="false"/>.</param>
        /// <param name="displayUrls">When <see langword="true"/>, prints the final resolved URL to the test log. Defaults to <see langword="false"/>.</param>
        /// <returns>
        /// A <see cref="Response{dynamic}"/> whose <c>Content</c> holds the raw JSON string.
        /// </returns>
        /// <example>
        /// Assert only on the HTTP status code:
        /// <code>
        /// var response = await request.Execute();
        /// </code>
        /// Inspect a dynamic property without a concrete model:
        /// <code>
        /// var response = await request.Execute();
        /// dynamic body = response.Result.Data;
        /// </code>
        /// </example>
        public async Task<Response<dynamic>> Execute(
            bool suppressLogging = false,
            bool allowNullData = false,
            bool displayUrls = false) => await request.RunService<dynamic>(suppressLogging, allowNullData, displayUrls);

        /// <summary>
        /// Executes the service request and maps the response to a <see cref="GenericResponseModel"/>.
        /// Use this when your API wraps its payload in a standard envelope with a <c>Data</c> field
        /// (e.g. <c>{ "data": { ... }, "message": "OK" }</c>).
        /// </summary>
        /// <remarks>
        /// In addition to deserializing into <see cref="GenericResponseModel"/>, this method also
        /// populates <see cref="GenericResponseModel.DataSerialized"/> with the JSON-serialized
        /// <c>Data</c> property and attaches the raw <see cref="Response{dynamic}"/> for further inspection.
        /// </remarks>
        /// <param name="suppressLogging">When <see langword="true"/>, skips writing request/response details to the test log.</param>
        /// <param name="formatting">Controls JSON indentation in log output.</param>
        /// <param name="allowNullData">When <see langword="true"/>, a <see langword="null"/> body does not throw. Defaults to <see langword="false"/>.</param>
        /// <param name="displayUrls">When <see langword="true"/>, prints the final resolved URL to the test log. Defaults to <see langword="false"/>.</param>
        /// <returns>A populated <see cref="GenericResponseModel"/> including the raw response and serialized data payload.</returns>
        /// <example>
        /// Assert on the inner <c>Data</c> payload and the HTTP status:
        /// <code>
        /// var model = await request.RunGenericResponseService(suppressLogging: false, Formatting.None);
        /// </code>
        /// </example>
        public async Task<GenericResponseModel> RunGenericResponseService(
            bool suppressLogging,
            Formatting formatting,
            bool allowNullData = false,
            bool displayUrls = false)
        {
            var (genericResponseModel, response) = await request.RunService<GenericResponseModel>(suppressLogging, formatting, allowNullData, displayUrls);

            genericResponseModel ??= new GenericResponseModel();
            genericResponseModel.DataSerialized = genericResponseModel.Data.GetJsonFromModel();
            genericResponseModel.Response = response;
            return genericResponseModel;
        }

        /// <summary>
        /// Core request pipeline: processes parameters, dispatches the HTTP request, measures execution time,
        /// deserializes the body, records the call in <see cref="ObservedCallsRecorder"/> when enabled, and
        /// returns a fully populated <see cref="Response{TResponse}"/>.
        /// </summary>
        /// <typeparam name="TResponse">The type to deserialize the response body into. Must be a reference type.</typeparam>
        /// <param name="suppressLogging">When <see langword="true"/>, skips log output and <see cref="ObservedCallsRecorder"/> recording.</param>
        /// <param name="allowNullData">When <see langword="true"/>, a <see langword="null"/> body does not throw.</param>
        /// <param name="displayUrls">When <see langword="true"/>, prints the final resolved URL to the test log.</param>
        /// <returns>
        /// A <see cref="Response{TResponse}"/> containing the raw content string, execution time in seconds,
        /// deserialized result, sent JSON, resolved URL, status code, and the original <see cref="HttpResponseMessage"/>.
        /// </returns>
        private async Task<Response<TResponse>> RunService<TResponse>(
            bool suppressLogging,
            bool allowNullData,
            bool displayUrls) where TResponse : class
        {
            TResponse deserializedResponse = null;
            Exception deserializationException = null;
            var startedUtc = DateTime.UtcNow;
            var (isFormUrlEncoded, url) = ProcessParameters(request);
            var tickStart = Environment.TickCount;
            var response = await SendRequest(request, isFormUrlEncoded, url);
            var tickEnd = Environment.TickCount;
            var executionTime = (tickEnd - tickStart) / 1000;

            try
            {
                deserializedResponse = await response.DeserializeResponseContent<TResponse>();
            } catch (Exception e)
            {
                deserializationException = e;
            }

            var result = new Result<TResponse>(response, deserializedResponse, allowNullData || deserializationException is not null);
            var content = await response.Content.ReadAsStringAsync();
            // Get the request content that was sent
            var sentJson = "";

            if (response.RequestMessage?.Content is not null)
            {
                sentJson = await response.RequestMessage.Content.ReadAsStringAsync();
            }

            var finalUrl = response.RequestMessage?.RequestUri?.AbsoluteUri ?? string.Empty;

            if (isFormUrlEncoded && request.DataObject is string formData && !string.IsNullOrEmpty(formData))
            {
                finalUrl = $"{finalUrl}?{formData}";
            }

            if (!suppressLogging)
            {
                request.LogResponseDetails(response, Formatting.None, content, sentJson, executionTime);

                if (deserializationException is not null)
                {
                    Console.WriteLine($"Response deserialization [{deserializationException.GetType().Name}] error for {finalUrl}: {deserializationException}");
                }

                if (DomainSettings.ENABLE_OBSERVED_CALLS_RECORDER)
                {
                    try
                    {
                        //Log the call details to the ObservedCallsRecorder to the reporting folder as a json file for test case coverage reporting
                        ObservedCallsRecorder.RecordCall(request, result.Response.StatusCode, content, startedUtc, DateTime.UtcNow, null);
                    } catch (Exception e)
                    {
                        //No need to throw an exception here, just log the error to the console and continue
                        //This is to ensure that the ObservedCallsRecorder does not cause any issues with the test execution, as it is a non-critical component for logging purposes only
                        Console.WriteLine($"ObservedCallsRecorder [{e.GetType().Name}] error for {finalUrl}: {e}");
                    }
                } else
                {
                    Console.WriteLine($"ObservedCallsRecorder is disabled for {finalUrl}, skipping logging of the call details to the ObservedCallsRecorder.");
                }
            }

            // ReSharper disable once InvertIf
            if (displayUrls)
            {
                var safeFinalUrl = finalUrl.RedactSensitiveQueryParameters();
                TestLogs.Log.WriteLine($"URL: {request.Method} - {safeFinalUrl}");
            }

            return new Response<TResponse>
            {
                Content = content,
                ExecutionTime = executionTime,
                Result = result,
                ServiceRequest = request,
                Headers = response.Headers.ToDictionary(h => h.Key, h => string.Join(", ", h.Value)),
                HttpStatusCode = result.Response.StatusCode,
                FinalUrl = finalUrl,
                IsSuccessStatusCode = result.Response.IsSuccessStatusCode,
                SentJson = sentJson,
                HttpResponseMessage = response
            };
        }

        /// <summary>
        /// Executes the service request and returns both the deserialized <typeparamref name="T"/> and the raw
        /// <see cref="Response{dynamic}"/> as a tuple, allowing callers to inspect the typed model and the full
        /// HTTP response simultaneously.
        /// </summary>
        /// <typeparam name="T">The type to which the JSON response body will be deserialized.</typeparam>
        /// <param name="suppressLogging">When <see langword="true"/>, skips writing request/response details to the test log.</param>
        /// <param name="_">Discarded while differentiating this method to avoid ambiguity warnings</param>
        /// <param name="allowNullData">When <see langword="true"/>, a <see langword="null"/> body does not throw. Defaults to <see langword="false"/>.</param>
        /// <param name="displayUrls">When <see langword="true"/>, prints the final resolved URL to the test log. Defaults to <see langword="false"/>.</param>
        /// <returns>
        /// A tuple of (<typeparamref name="T"/> model, <see cref="Response{dynamic}"/> response).
        /// The model is <see langword="default"/> when the response is not a success status code or the body is empty.
        /// </returns>
        /// <example>
        /// Destructure the tuple and assert on both the model and status:
        /// <code>
        /// var (user, response) = await request.RunService&lt;UserDto&gt;(suppressLogging: false, formatting: Formatting.Indented);
        /// </code>
        /// </example>
        public async Task<(T, Response<dynamic>)> RunService<T>(
            bool suppressLogging,
            Formatting _,
            bool allowNullData = false,
            bool displayUrls = false)
        {
            var response = await request.RunService<dynamic>(suppressLogging, allowNullData, displayUrls);

            return !response.IsSuccessStatusCode
                ? (default, response)
                : response.Content is not null ? (response.Content.GetModelFromJson<T>(), response) : (default, response);
        }

        /// <summary>
        /// Writes a structured block to the test log containing the full request and response details,
        /// including URL, headers, sent JSON, status code, a human-readable status diagnostic, execution time,
        /// an SLA warning when execution exceeds 3 seconds, and the raw response body.
        /// </summary>
        /// <param name="response">The <see cref="HttpResponseMessage"/> returned by the server.</param>
        /// <param name="formatting">JSON indentation style for serialized objects in the log. Defaults to <see cref="Formatting.None"/>.</param>
        /// <param name="content">The raw response body string. Defaults to an empty string.</param>
        /// <param name="sentJson">The JSON body that was sent with the request. Defaults to an empty string.</param>
        /// <param name="executionTime">Round-trip time in seconds. A warning is appended when this exceeds 3 s. Defaults to <c>0</c>.</param>
        /// <remarks>
        /// Called automatically by the <c>RunService</c> pipeline unless <c>suppressLogging</c> is <see langword="true"/>.
        /// Can also be called manually after receiving an <see cref="HttpResponseMessage"/> outside the standard pipeline.
        /// </remarks>
        /// <example>
        /// Call manually after a raw HttpClient send:
        /// <code>
        /// request.LogResponseDetails(httpResponse, Formatting.Indented, responseBody, requestJson, elapsedSeconds);
        /// </code>
        /// </example>
        public void LogResponseDetails(
            HttpResponseMessage response,
            Formatting formatting = Formatting.None,
            string content = "",
            string sentJson = "",
            double executionTime = 0)
        {
            var details = new StringBuilder()
                .AppendLine()
                .AppendLine("####################################################")
                .AppendLine("**REQUEST DETAILS**")
                .AppendLine($"URL: {response.RequestMessage?.RequestUri?.AbsoluteUri}")
                .AppendLine($"METHOD: {response.RequestMessage?.Method}")
                .AppendLine($"HEADERS: {response.Headers.GetJsonFromModel(formatting: formatting)}")
                .AppendLine($"REQUEST: {response.RequestMessage.GetJsonFromModel(formatting: formatting)}");

            // Log response content if present
            if (!sentJson.IsNullOrEmpty())
            {
                details.AppendLine($"REQUEST JSON: {sentJson}");
            }

            details.AppendLine("**RESPONSE DETAILS**");
            details.AppendLine($"STATUS CODE: {(int)response.StatusCode} {response.StatusCode}");

            if (executionTime != 0)
            {
                details.AppendLine(CultureInfo.InvariantCulture, $"EXECUTION TIME: {executionTime}s");

                if (executionTime > 3)
                {
                    details.AppendLine(CultureInfo.InvariantCulture, $"WARNING: EXECUTION TIME: {executionTime}s > {3}s SLA");
                }
            }

            // Log response content if present
            if (!content.IsNullOrEmpty())
            {
                details.AppendLine($"CONTENT: {content}");
            }

            //// Log the full response object
            details.AppendLine($"RESPONSE: {response.GetJsonFromModel(formatting: formatting)}");
            if (response.StatusCode != HttpStatusCode.OK && response.StatusCode != HttpStatusCode.NoContent)
            {
                details.AppendLine(HttpSemanticsContent.GetServiceDiagnostic(response, content));
                if (string.IsNullOrWhiteSpace(content))
                {
                    details.AppendLine(HttpSemanticsContent.GetStatusCodeDiagnostics(response.StatusCode));
                }
            }
            details.AppendLine("####################################################");
            TestLogs.Log.WriteLine(details.ToString());
        }

        /// <summary>
        /// Appends a list of <see cref="Parameter"/> objects to the request before it is dispatched.
        /// Parameters are processed by <c>ProcessParameters</c> into query strings, form bodies, or request bodies
        /// depending on their <see cref="ParameterType"/>.
        /// </summary>
        /// <param name="parameters">The parameters to append to <see cref="ServiceRequest.RequestParameters"/>.</param>
        /// <example>
        /// Add a query-string parameter and a JSON body parameter:
        /// <code>
        /// request.AddParameters(
        /// [
        ///     new Parameter { Name = "page",   Value = "1",            ParameterType = ParameterType.QueryString },
        ///     new Parameter { Name = "filter", Value = "active",       ParameterType = ParameterType.QueryString },
        ///     new Parameter { Name = "body",   Value = userJson,       ParameterType = ParameterType.RequestBody }
        /// ]);
        /// var response = await request.Execute&lt;UserListDto&gt;();
        /// </code>
        /// </example>
        public void AddParameters(List<Parameter> parameters)
        {
            request.RequestParameters.AddRange(parameters);
        }

        /// <summary>
        /// Serializes a LaunchDarkly feature-flag override dictionary to JSON and adds it as a request header,
        /// allowing server-side middleware to honour the overrides without touching <c>localStorage</c>.
        /// </summary>
        /// <param name="flags">
        /// A dictionary of flag names to override values. Values are typically <see cref="bool"/> or <see cref="string"/>,
        /// but any JSON-serializable type is accepted.
        /// </param>
        /// <param name="key">
        /// The header name the server reads for flag overrides. Defaults to <c>"ITPA-Feature-Flag-Overrides"</c>.
        /// </param>
        /// <example>
        /// Add flag overrides with the default header key:
        /// <code>
        /// request.SetFeatureFlagOverrideHeader(new Dictionary&lt;string, object&gt;
        /// {
        ///     ["MyApp_new-ui"]             = true,
        ///     ["MyApp_advanced-filtering"] = false,
        ///     ["MyApp_audit-logging"]      = "verbose"
        /// });
        /// var response = await request.Execute&lt;FeatureDto&gt;();
        /// </code>
        /// Use a custom header key for a different service:
        /// <code>
        /// request.SetFeatureFlagOverrideHeader(flags, key: "X-Custom-FF-Overrides");
        /// </code>
        /// </example>
        public void SetFeatureFlagOverrideHeader(
            Dictionary<string, object> flags,
            string key = "ITPA-Feature-Flag-Overrides")
        {
            request.Headers.Add(key, JsonSerializer.Serialize(flags));
        }
    }

    /// <summary>
    /// Inspects <see cref="ServiceRequest.RequestParameters"/> and mutates the request into a dispatchable state:
    /// query-string parameters are appended to the URL, form-body parameters set the <c>Content-Type</c> to
    /// <c>application/x-www-form-urlencoded</c>, and request-body parameters populate <see cref="ServiceRequest.DataObject"/>.
    /// </summary>
    /// <param name="request">The <see cref="ServiceRequest"/> whose parameters will be processed in-place.</param>
    /// <returns>
    /// A tuple of (<c>isFormUrlEncoded</c>, <c>url</c>) where <c>url</c> includes any appended query string.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when a <see cref="Parameter"/> has an unsupported <see cref="ParameterType"/> in this context
    /// (e.g. <see cref="ParameterType.UrlSegment"/> or <see cref="ParameterType.HttpHeader"/> are silently skipped;
    /// any unrecognized value throws).
    /// </exception>
    private static (bool isFormUrlEncoded, string url) ProcessParameters(ServiceRequest request)
    {
        var formBodyParams = new List<(string Name, string Value)>();
        var isFormUrlEncoded = false;
        string formBodyString = null;
        var url = request.Route;

        foreach (var param in request.RequestParameters)
        {
            switch (param.ParameterType)
            {
                case ParameterType.QueryString:
                    request.QueryParams[param.Name] = param.Value ?? string.Empty;
                    break;
                case ParameterType.RequestBody:
                    if (param.Name == "application/x-www-form-urlencoded")
                    {
                        isFormUrlEncoded = true;
                        formBodyString = param.Value;
                    } else
                    {
                        formBodyParams.Add((param.Name, param.Value ?? string.Empty));
                    }
                    break;
                case ParameterType.GetOrPost:
                case ParameterType.UrlSegment:
                case ParameterType.HttpHeader:
                    break;
                default:
                    throw new ArgumentOutOfRangeException($"The parameter argument \"{param.ParameterType}\" is out of range in this context!");
            }
        }

        if (isFormUrlEncoded)
        {
            request.Headers["Content-Type"] = "application/x-www-form-urlencoded";
            request.DataObject = formBodyString ?? string.Join("&", formBodyParams.Select(p => $"{p.Name}={Uri.EscapeDataString(p.Value)}"));
        } else if (formBodyParams.Count > 0)
        {
            request.DataObject = formBodyParams.Last().Value;
        }

        if (request.QueryParams is { Count: > 0 })
        {
            var query = string.Join("&", request.QueryParams
                .Where(kvp => kvp.Key != null)
                .Select(kvp => $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value ?? string.Empty)}"));
            url = $"{request.Route}?{query}";
        }
        return (isFormUrlEncoded, url);
    }

    /// <summary>
    /// Dispatches the HTTP request and returns the raw <see cref="HttpResponseMessage"/>.
    /// </summary>
    /// <remarks>
    /// Transport selection logic:
    /// <list type="bullet">
    ///   <item><description>
    ///     <strong>HttpClient path</strong> — used when <see cref="ServiceRequest.Json"/> is set,
    ///     the request is form URL-encoded, or <see cref="ServiceRequest.DataObject"/> is a plain string.
    ///     All <see cref="ServiceRequest.Headers"/> are forwarded via <c>TryAddWithoutValidation</c>.
    ///     The <c>Content-Type</c> is <c>application/x-www-form-urlencoded</c> for form requests and
    ///     <c>application/json</c> otherwise.
    ///   </description></item>
    ///   <item><description>
    ///     <strong>ServiceStack <see cref="JsonApiClient"/> path</strong> — used for all other requests.
    ///     Dates are serialized as ISO 8601 UTC strings.
    ///   </description></item>
    /// </list>
    /// </remarks>
    /// <param name="request">The fully prepared <see cref="ServiceRequest"/>.</param>
    /// <param name="isFormUrlEncoded"><see langword="true"/> when the body should be sent as <c>application/x-www-form-urlencoded</c>.</param>
    /// <param name="url">The relative or absolute URL, including any query string built by <see cref="ProcessParameters"/>.</param>
    /// <returns>The <see cref="HttpResponseMessage"/> from the server.</returns>
    private static async Task<HttpResponseMessage> SendRequest(ServiceRequest request, bool isFormUrlEncoded, string url)
    {
        if (request.AbsoluteUrl.IsNullOrEmpty() && request.BaseUrl.IsNullOrEmpty())
        {
            throw new TestException(new StringBuilder()
                .AppendLine("ServiceRequest.AbsoluteUrl and BaseUrl are null or empty.")
                .AppendLine()
                .AppendLine("Request Details:")
                .AppendLine($"  Method : {request.Method}")
                .AppendLine($"  Route  : {url}")
                .AppendLine()
                .AppendLine("Troubleshooting:")
                .AppendLine("  - AbsoluteUrl or BaseUrl is configured in your .runsettings file. Verify the value is present and not null.")
                .AppendLine("  - Confirm that [AssemblyInitialize] or [ClassInitialize] is correctly applying the run settings.")
                .AppendLine("  - AbsoluteUrl or BaseUrl can be overridden at the ServiceRequest level. Ensure it is not explicitly set to null.")
                .ToString());
        }

        var baseUrl = request.AbsoluteUrl.IsNullOrEmpty() ? request.BaseUrl : request.AbsoluteUrl;
        // Determine whether to use HttpClient request content. Double-check that the request is not form-url-encoded.
        // Updating this line could break form-login flows (e.g. Salesforce ROPC / SAML POST bindings) that depend on the body being delivered via POST even when the ServiceRequest.Method is set differently upstream.
        // Html_WithInvalidEndpoint_ReturnsHtmlResponse test will fail if this line is changed to use request.Method instead of HttpMethod.Post.
        var useHttpClient = !request.Json.IsNullOrEmpty() || isFormUrlEncoded || request.DataObject is string;

        return useHttpClient || request.UseHttpClient
            ? await SendHttpClientRequest(request, isFormUrlEncoded, baseUrl, url)
            : await SendJsonApiClientRequest(request, baseUrl, url);
    }

    private static string BuildRequestUrl(string baseUrl, string route) => true switch
    {
        { } when Uri.TryCreate(route, UriKind.Absolute, out _) => route,
        { } when string.IsNullOrWhiteSpace(route) && Uri.TryCreate(baseUrl, UriKind.Absolute, out _) => baseUrl,
        _ => $"{baseUrl!.TrimEnd('/')}/{route!.TrimStart('/')}"
    };

    private static HttpClient HttpRequestClient(ServiceRequest request) => new(new HttpClientHandler
    {
        AllowAutoRedirect = request.AllowAutoRedirect,
        CookieContainer = request.CookieContainer ?? new CookieContainer()
    });

    private static async Task<HttpResponseMessage> SendHttpClientRequest(
        ServiceRequest request,
        bool isFormUrlEncoded,
        string baseUrl,
        string url)
    {
        using var httpClient = HttpRequestClient(request);
        var requestUrl = BuildRequestUrl(baseUrl, request.AbsoluteUrl.IsNullOrEmpty() ? url : string.Empty);

        // Must remain HttpMethod.Post regardless of request.Method.
        // This HttpClient branch is only entered when the caller needs to send a raw body
        // (request.Json, form-url-encoded data, or a string DataObject) — scenarios that
        // require a POST. Changing this to request.Method would silently break form-login
        // flows (e.g. Salesforce ROPC / SAML POST bindings) that depend on the body being
        // delivered via POST even when the ServiceRequest.Method is set differently upstream.
        HttpMethod method = new(request.Method.ToString());

        if (isFormUrlEncoded || request.UseHttpClient)
        {
            method = HttpMethod.Post;
        }
        var httpRequest = new HttpRequestMessage(method, requestUrl);

        foreach (var header in request.Headers)
        {
            httpRequest.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        string content;

        if (!request.Json.IsNullOrEmpty())
        {
            content = request.Json;
        } else if (request.DataObject is string dataObjectString)
        {
            content = dataObjectString;
        } else
        {
            content = request.DataObject != null
                ? JsonConvert.SerializeObject(request.DataObject, new JsonSerializerSettings
                {
                    DateFormatHandling = DateFormatHandling.IsoDateFormat,
                    DateTimeZoneHandling = DateTimeZoneHandling.Utc
                })
                : string.Empty;
        }

        var mediaType = isFormUrlEncoded ? "application/x-www-form-urlencoded" : "application/json";

        httpRequest.Content = new StringContent(content, Encoding.UTF8, mediaType);

        try
        {
            return await httpClient.SendAsync(httpRequest);
        } catch (Exception ex)
        {
            throw new TestException(new StringBuilder()
                .AppendLine("HTTP POST request failed.")
                .AppendLine()
                .AppendLine("Request Details:")
                .AppendLine($"  URL : {requestUrl}")
                .AppendLine()
                .AppendLine("Exception Details:")
                .AppendLine($"  [{ex.GetType().Name}] {ex.Message}")
                .AppendLine()
                .AppendLine("Troubleshooting:")
                .AppendLine("  - Verify the target service is running and reachable.")
                .AppendLine($"  - Agent Name: {NetworkMachineInfo.GetAgentName()}")
                .AppendLine($"  - Private IP(s): {NetworkMachineInfo.GetPrivateIpAddresses()}")
                .AppendLine($"  - Public IP: {await NetworkMachineInfo.GetPublicIpAddressAsync()}")
                .AppendLine("  - Confirm that BaseUrl and route are correct.")
                .AppendLine("  - Review the inner exception for further details.")
                .ToString(), ex);
        }
    }

    private static async Task<HttpResponseMessage> SendJsonApiClientRequest(
        ServiceRequest request,
        string baseUrl,
        string url)
    {
        using var client = new JsonApiClient(baseUrl);

        foreach (var (header, value) in request.Headers)
        {
            client.Headers[header] = value;
        }

        using (JsConfig.With(new Config { DateHandler = DateHandler.ISO8601, AlwaysUseUtc = true }))
        {
            try
            {
                return await client.SendAsync<HttpResponseMessage>(request.Method.ToString(), url, request.DataObject);
            } catch (Exception ex)
            {
                throw new TestException(new StringBuilder()
                    .AppendLine($"HTTP {request.Method} request failed.")
                    .AppendLine()
                    .AppendLine("Request Details:")
                    .AppendLine($"  Method : {request.Method}")
                    .AppendLine($"  URL    : {BuildRequestUrl(baseUrl, request.AbsoluteUrl.IsNullOrEmpty() ? url : string.Empty)}")
                    .AppendLine()
                    .AppendLine("Exception Details:")
                    .AppendLine($"  [{ex.GetType().Name}] {ex.Message}")
                    .AppendLine()
                    .AppendLine("Troubleshooting:")
                    .AppendLine("  - Verify the target service is running and reachable.")
                    .AppendLine($"  - Agent Name: {NetworkMachineInfo.GetAgentName()}")
                    .AppendLine($"  - Private IP(s): {NetworkMachineInfo.GetPrivateIpAddresses()}")
                    .AppendLine($"  - Public IP: {await NetworkMachineInfo.GetPublicIpAddressAsync()}")
                    .AppendLine("  - Confirm that BaseUrl and route are correct.")
                    .AppendLine("  - Review the inner exception for further details.")
                    .ToString(), ex);
            }
        }
    }
}