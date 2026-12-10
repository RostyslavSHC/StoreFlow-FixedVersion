using System.Text.Json;
using StoreFlow.Library.Shared.Exceptions;

namespace StoreFlow.Client.Services;

public static class ApiResponseReader
{
    // Read the message from API so we can show it on the form
    public static async Task<T> ReadAsync<T>(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
            return (await response.Content.ReadFromJsonAsync<T>())!;
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized || response.StatusCode == System.Net.HttpStatusCode.Forbidden || (int)response.StatusCode >= 500)
            response.EnsureSuccessStatusCode();
        string message = "The request could not be completed.";
        string text = await response.Content.ReadAsStringAsync();
        try
        {
            using var json = JsonDocument.Parse(text);
            if (json.RootElement.TryGetProperty("message", out var error)) message = error.GetString() ?? message;
            else if (json.RootElement.TryGetProperty("errors", out var errors))
                message = string.Join(" ", errors.EnumerateObject().SelectMany(e => e.Value.EnumerateArray()).Select(e => e.GetString()));
        }
        catch (JsonException) { if (!string.IsNullOrWhiteSpace(text)) message = text; }
        throw new ApiValidationException(message, (int)response.StatusCode);
    }
}
