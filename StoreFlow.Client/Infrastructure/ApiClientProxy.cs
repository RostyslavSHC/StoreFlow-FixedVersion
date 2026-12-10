using StoreFlow.Library.Shared.Attributes;
using StoreFlow.Library.Shared.Exceptions;
using System.Reflection;
using System.Text.Json;

namespace StoreFlow.Client.Infrastructure
{
    /* ApiClient proxy to help with routing using the HttpRouteAttributes and only applies to Type class
     *  - you can use this proxy to control stuff like: Invoke, SendAsync, ExecuteRequestAsync to capture (HttpMethod, url, body, etc.)
     */
    public class ApiClientProxy<T> : DispatchProxy where T : class
    {
        private HttpClient _http = default!;
        private string _baseRoute = string.Empty;
        private static readonly JsonSerializerOptions _jsonOpts = new(JsonSerializerDefaults.Web);

        // We are handling the http CLIENT - remember that. So when create happens, it will essentially be a wrapper for it.
        public static T Create(HttpClient http)
        {
            object proxy = Create<T, ApiClientProxy<T>>();
            var typed = (ApiClientProxy<T>)proxy;
            typed._http = http;
            typed._baseRoute = typeof(T).GetCustomAttribute<ApiRouteAttribute>()?.Route ?? string.Empty;
            return (T)proxy;
        }

        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
        {
            if (targetMethod == null) return null;
            var (method, url, body) = BuildRequest(targetMethod, args ?? Array.Empty<object>());
            var returnType = targetMethod.ReturnType;

            if (returnType == typeof(Task))
                return ExecuteHttpAsync(method, url, body);

            if (returnType.IsGenericType && returnType.GetGenericTypeDefinition() == typeof(Task<>))
            {
                var resultType = returnType.GetGenericArguments()[0];
                var sendMethod = typeof(ApiClientProxy<T>)
                    .GetMethod(nameof(SendAsync), BindingFlags.NonPublic | BindingFlags.Instance)!
                    .MakeGenericMethod(resultType);
                return sendMethod.Invoke(this, new object?[] { method, url, body });
            }

            throw new NotSupportedException($"Method {targetMethod.Name} must return Task or Task<T>.");
        }

        private (string Method, string Url, object? Body) BuildRequest(MethodInfo m, object?[] args)
        {
            string httpMethod = "GET";
            string? template = null;

            if (m.GetCustomAttribute<HttpGetAttribute>() is { } g) { httpMethod = "GET"; template = g.Template; }
            else if (m.GetCustomAttribute<HttpPostAttribute>() is { } p) { httpMethod = "POST"; template = p.Template; }
            else if (m.GetCustomAttribute<HttpPutAttribute>() is { } u) { httpMethod = "PUT"; template = u.Template; }
            else if (m.GetCustomAttribute<HttpDeleteAttribute>() is { } d) { httpMethod = "DELETE"; template = d.Template; }

            var url = string.IsNullOrWhiteSpace(template) ? _baseRoute : $"{_baseRoute}/{template}";
            object? body = null;
            var parameters = m.GetParameters();

            for (int i = 0; i < parameters.Length; i++)
            {
                var pName = parameters[i].Name ?? string.Empty;
                var val = args[i];
                var token = "{" + pName + "}";
                if (url.Contains(token, StringComparison.OrdinalIgnoreCase))
                    url = url.Replace(token, Uri.EscapeDataString(val?.ToString() ?? string.Empty), StringComparison.OrdinalIgnoreCase);
                else if (httpMethod is "POST" or "PUT")
                    body = val;
            }

            return (httpMethod, url, body);
        }

        private async Task<HttpResponseMessage> ExecuteHttpAsync(string method, string url, object? body)
        {
            using var req = new HttpRequestMessage(new HttpMethod(method), url);
            if (body != null) req.Content = JsonContent.Create(body, options: _jsonOpts);

            var response = await _http.SendAsync(req);
            if (!response.IsSuccessStatusCode)
            {
                var raw = await response.Content.ReadAsStringAsync();
                throw new ApiValidationException(string.IsNullOrWhiteSpace(raw) ? response.ReasonPhrase ?? "API Error" : raw, (int)response.StatusCode);
            }
            return response;
        }

        private async Task<TResult?> SendAsync<TResult>(string method, string url, object? body)
        {
            using var response = await ExecuteHttpAsync(method, url, body);
            if (response.StatusCode == System.Net.HttpStatusCode.NoContent) return default;
            return await response.Content.ReadFromJsonAsync<TResult>(_jsonOpts);
        }
    }
}

