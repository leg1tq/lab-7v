using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CampusAssets.Front;

public sealed class CatalogClient(HttpClient http)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };

    public async Task<IReadOnlyList<T>> ListAsync<T>(string resource, string search = "")
    {
        var path = $"api/{resource}?q={Uri.EscapeDataString(search.Trim())}";
        using var response = await http.GetAsync(path);
        await CheckAsync(response);
        return await response.Content.ReadFromJsonAsync<List<T>>(Json) ?? [];
    }

    public async Task<T> GetAsync<T>(string resource, Guid id) where T : class
    {
        using var response = await http.GetAsync($"api/{resource}/{id}");
        await CheckAsync(response);
        return await response.Content.ReadFromJsonAsync<T>(Json)
            ?? throw new CatalogRequestException("Сервер вернул пустой ответ.");
    }

    public async Task SaveAsync<T>(string resource, Guid? id, T item)
    {
        using var response = id.HasValue
            ? await http.PutAsJsonAsync($"api/{resource}/{id.Value}", item, Json)
            : await http.PostAsJsonAsync($"api/{resource}", item, Json);
        await CheckAsync(response);
    }

    public async Task DeleteAsync(string resource, Guid id)
    {
        using var response = await http.DeleteAsync($"api/{resource}/{id}");
        await CheckAsync(response);
    }

    private static async Task CheckAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
            return;

        if (response.StatusCode == HttpStatusCode.NotFound)
            throw new CatalogRequestException("Запись не найдена. Обновите список.");

        var fallback = response.StatusCode == HttpStatusCode.BadRequest
            ? "Проверьте значения полей."
            : $"Ошибка сервера ({(int)response.StatusCode}).";
        try
        {
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            if (json.RootElement.TryGetProperty("errors", out var fields))
            {
                var messages = fields.EnumerateObject().SelectMany(field => field.Value.EnumerateArray())
                    .Select(message => message.GetString()).Where(message => !string.IsNullOrWhiteSpace(message));
                throw new CatalogRequestException(string.Join(" ", messages));
            }
            if (json.RootElement.TryGetProperty("detail", out var detail) && detail.ValueKind == JsonValueKind.String)
                fallback = detail.GetString() ?? fallback;
        }
        catch (JsonException)
        {
            // HTTP status still gives a usable error if a proxy returns a non-JSON response.
        }

        throw new CatalogRequestException(fallback);
    }
}

public sealed class CatalogRequestException(string message) : Exception(message);
