using System.Text.Json;

namespace BlazorClient.Services;

public static class ApiErrors
{
    public static async Task<string> ReadAsync(HttpResponseMessage response)
    {
        try
        {
            var json = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(json))
            {
                return "Ошибка запроса к серверу.";
            }

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            if (root.TryGetProperty("message", out var message))
            {
                return message.GetString() ?? "Ошибка запроса к серверу.";
            }

            if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
            {
                var parts = new List<string>();
                foreach (var property in errors.EnumerateObject())
                {
                    foreach (var item in property.Value.EnumerateArray())
                    {
                        var text = item.GetString();
                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            parts.Add(text);
                        }
                    }
                }

                if (parts.Count > 0)
                {
                    return string.Join(" ", parts.Distinct());
                }
            }

            if (root.ValueKind == JsonValueKind.Object)
            {
                var parts = new List<string>();
                foreach (var property in root.EnumerateObject())
                {
                    if (property.Value.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var item in property.Value.EnumerateArray())
                        {
                            var text = item.GetString();
                            if (!string.IsNullOrWhiteSpace(text))
                            {
                                parts.Add(text);
                            }
                        }
                    }
                }

                if (parts.Count > 0)
                {
                    return string.Join(" ", parts.Distinct());
                }
            }
        }
        catch
        {
        }

        return "Ошибка запроса к серверу.";
    }
}
