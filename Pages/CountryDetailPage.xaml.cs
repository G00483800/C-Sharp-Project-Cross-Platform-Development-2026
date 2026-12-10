using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer.Pages;

// Экран подробной информации о выбранной стране.
// Учитывает пользовательские настройки (формат чисел) и сохраняет избранное.
public partial class CountryDetailPage : ContentPage
{
    private readonly Country _country;
    private readonly UserDataService _userDataService;
    private UserData _userData = new();

    public CountryDetailPage(Country country, UserDataService userDataService)
    {
        InitializeComponent();
        _country = country;
        _userDataService = userDataService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        _userData = await _userDataService.LoadAsync();
        BindCountryData();
        UpdateFavoriteButtonText();
    }

    private void BindCountryData()
    {
        Title = _country.Title;
        NameLabel.Text = _country.Title;

        if (!string.IsNullOrWhiteSpace(_country.FlagUrl))
        {
            FlagImage.Source = _country.FlagUrl;
        }

        RegionLabel.Text = $"Region: {_country.RegionText}";
        CapitalLabel.Text = $"Capital: {_country.CapitalText}";

        // Форматируем население и площадь в зависимости от настройки CompactNumbers
        PopulationLabel.Text = $"Population: {FormatNumber(_country.Population)}";
        AreaLabel.Text = $"Area: {FormatNumber(_country.Area)} km²";

        LanguagesLabel.Text = $"Languages: {_country.LanguagesText}";
        CurrenciesLabel.Text = $"Currencies: {_country.CurrenciesText}";
    }

    // Простой форматтер: компактный вид (например, 5.1M) или полный с разделителями
    private string FormatNumber(double value)
    {
        if (!_userData.CompactNumbers)
        {
            return $"{value:N0}";
        }

        if (value >= 1_000_000_000)
        {
            return $"{value / 1_000_000_000:0.#}B";
        }

        if (value >= 1_000_000)
        {
            return $"{value / 1_000_000:0.#}M";
        }

        if (value >= 1_000)
        {
            return $"{value / 1_000:0.#}K";
        }

        return $"{value:0.#}";
    }

    private void UpdateFavoriteButtonText()
    {
        bool isFav = _userData.FavoriteCountries.Contains(_country.Title);
        FavoriteButton.Text = isFav ? "★ Remove from Favorites" : "☆ Add to Favorites";
    }

    private async void OnFavoriteClicked(object sender, EventArgs e)
    {
        if (_userData.FavoriteCountries.Contains(_country.Title))
        {
            _userData.FavoriteCountries.Remove(_country.Title);
        }
        else
        {
            _userData.FavoriteCountries.Add(_country.Title);
        }

        await _userDataService.SaveAsync(_userData);
        UpdateFavoriteButtonText();
    }
}