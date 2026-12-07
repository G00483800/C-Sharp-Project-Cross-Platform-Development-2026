using System.Net.Http.Json;
using System.Text.Json;
using WorldExplorer.Models;

namespace WorldExplorer.Services;

// Сервис для загрузки стран по ссылке и сохранения локального кэша в JSON.
// Позволяет не качать файл каждый раз и работать даже без интернета.
public class CountryService
{
    private const string Url =
        "https://raw.githubusercontent.com/DonH-ITS/jsonfiles/main/countries-2026.json";

    private const string CacheFile = "countries_cache.json";

    // Один HttpClient на сервис — так правильнее и быстрее
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(15) };
    private readonly string _cachePath = Path.Combine(FileSystem.AppDataDirectory, CacheFile);

    // Загружает страны: сначала берёт из локального кэша, если нужно — качает из сети
    public async Task<List<Country>> GetCountriesAsync(bool forceDownload = false)
    {
        if (!forceDownload)
        {
            var cached = await LoadCacheAsync();
            if (cached.Count > 0)
            {
                return cached;
            }
        }

        try
        {
            // async/await нужен, чтобы загрузка не зависала интерфейс
            var countries = await _http.GetFromJsonAsync<List<Country>>(Url);
            if (countries != null && countries.Count > 0)
            {
                await SaveCacheAsync(countries);
                return countries;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Download failed: {ex.Message}");
        }

        // Если скачать не вышло (нет сети или ошибка) — пробуем отдать старый кэш
        return await LoadCacheAsync();
    }

    // Читает локальный JSON-кэш; если файла нет или он повреждён — возвращает пустой список
    private async Task<List<Country>> LoadCacheAsync()
    {
        if (!File.Exists(_cachePath))
        {
            return new List<Country>();
        }

        try
        {
            string json = await File.ReadAllTextAsync(_cachePath);
            var list = JsonSerializer.Deserialize<List<Country>>(json);
            return list ?? new List<Country>();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Cache read failed: {ex.Message}");
            return new List<Country>();
        }
    }

    // Сохраняет список стран в локальный JSON-файл
    private async Task SaveCacheAsync(List<Country> countries)
    {
        try
        {
            string json = JsonSerializer.Serialize(countries);
            await File.WriteAllTextAsync(_cachePath, json);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Cache save failed: {ex.Message}");
        }
    }
}