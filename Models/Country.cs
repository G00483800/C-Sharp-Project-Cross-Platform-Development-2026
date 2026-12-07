using System.Text.Json.Serialization;

namespace WorldExplorer.Models;

/// <summary>
/// Модель одной страны из датасета countries-2026.json.
/// Используем безопасные значения по умолчанию (пустые строки/списки),
/// чтобы приложение не падало, если в JSON отсутствует какое-то поле.
/// </summary>
public class Country
{
    // Поддерживаем возможные варианты ключей в JSON через JsonPropertyName
    [JsonPropertyName("name")]
    public NameInfo? Name { get; set; }

    [JsonPropertyName("capital")]
    public List<string>? Capital { get; set; }

    [JsonPropertyName("region")]
    public string? Region { get; set; }

    [JsonPropertyName("subregion")]
    public string? Subregion { get; set; }

    [JsonPropertyName("population")]
    public long Population { get; set; }

    [JsonPropertyName("area")]
    public double? Area { get; set; }

    [JsonPropertyName("flags")]
    public FlagInfo? Flags { get; set; }

    [JsonPropertyName("currencies")]
    public Dictionary<string, CurrencyInfo>? Currencies { get; set; }

    [JsonPropertyName("languages")]
    public Dictionary<string, string>? Languages { get; set; }

    [JsonPropertyName("borders")]
    public List<string>? Borders { get; set; }

    // Удобные вычисляемые свойства для UI, чтобы не дублировать проверки на null в XAML/коде
    [JsonIgnore]
    public string DisplayName => Name?.Common ?? Name?.Official ?? "Unknown Country";

    [JsonIgnore]
    public string CapitalDisplay =>
        Capital is { Count: > 0 } ? string.Join(", ", Capital) : "No capital";

    [JsonIgnore]
    public string RegionDisplay =>
        string.IsNullOrWhiteSpace(Region) ? "Unknown region" : Region;

    [JsonIgnore]
    public string FlagUrl =>
        !string.IsNullOrWhiteSpace(Flags?.Png) ? Flags.Png : (Flags?.Svg ?? string.Empty);

    [JsonIgnore]
    public string CurrenciesDisplay =>
        Currencies is { Count: > 0 }
            ? string.Join(", ", Currencies.Select(c =>
                string.IsNullOrWhiteSpace(c.Value.Name) ? c.Key : $"{c.Value.Name} ({c.Key})"))
            : "None";

    [JsonIgnore]
    public string LanguagesDisplay =>
        Languages is { Count: > 0 }
            ? string.Join(", ", Languages.Values.Where(v => !string.IsNullOrWhiteSpace(v)))
            : "None";
}

public class NameInfo
{
    [JsonPropertyName("common")]
    public string? Common { get; set; }

    [JsonPropertyName("official")]
    public string? Official { get; set; }
}

public class FlagInfo
{
    [JsonPropertyName("png")]
    public string? Png { get; set; }

    [JsonPropertyName("svg")]
    public string? Svg { get; set; }
}

public class CurrencyInfo
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("symbol")]
    public string? Symbol { get; set; }
}