using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer.Pages;

// Главный экран: список стран, поиск, фильтр по региону, сортировка,
// избранное и выбор двух стран для сравнения.
public partial class CountriesPage : ContentPage
{
    private readonly CountryService _countryService;
    private readonly UserDataService _userDataService;

    private List<Country> _allCountries = new();
    private UserData _userData = new();

    // Список стран, выбранных для сравнения (максимум 2)
    private readonly List<Country> _selectedForCompare = new();

    public CountriesPage(CountryService countryService, UserDataService userDataService)
    {
        InitializeComponent();
        _countryService = countryService;
        _userDataService = userDataService;

        // Варианты сортировки
        SortPicker.ItemsSource = new List<string>
        {
            "Name (A-Z)",
            "Population (High to Low)",
            "Area (High to Low)"
        };
        SortPicker.SelectedIndex = 0;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Загружаем пользовательские данные (избранное, настройки)
        _userData = await _userDataService.LoadAsync();

        // Грузим страны только при первом открытии, чтобы не сбивать текущий поиск/фильтр
        if (_allCountries.Count == 0)
        {
            await LoadCountriesAsync(forceDownload: false);
        }
        else
        {
            ApplyFiltersAndSort();
        }
    }

    private async Task LoadCountriesAsync(bool forceDownload)
    {
        StatusLabel.Text = "Loading countries...";
        _allCountries = await _countryService.GetCountriesAsync(forceDownload);

        // Собираем список регионов из загруженных данных
        var regions = _allCountries
            .Select(c => c.RegionText)
            .Distinct()
            .OrderBy(r => r)
            .ToList();

        regions.Insert(0, "All Regions");
        RegionPicker.ItemsSource = regions;

        if (RegionPicker.SelectedIndex < 0)
        {
            RegionPicker.SelectedIndex = 0;
        }

        ApplyFiltersAndSort();

        StatusLabel.Text = _allCountries.Count > 0
            ? $"Countries loaded: {_allCountries.Count}"
            : "No data available. Check internet connection.";
    }

    // Применяем поиск по названию, фильтр по региону и выбранную сортировку
    private void ApplyFiltersAndSort()
    {
        string query = SearchBox.Text?.Trim().ToLowerInvariant() ?? "";
        string selectedRegion = RegionPicker.SelectedItem as string ?? "All Regions";
        string sortMode = SortPicker.SelectedItem as string ?? "Name (A-Z)";

        var filtered = _allCountries.Where(c =>
        {
            bool matchesSearch = string.IsNullOrEmpty(query) ||
                                 c.Title.ToLowerInvariant().Contains(query);

            bool matchesRegion = selectedRegion == "All Regions" ||
                                 c.RegionText.Equals(selectedRegion, StringComparison.OrdinalIgnoreCase);

            return matchesSearch && matchesRegion;
        });

        IEnumerable<Country> sorted = sortMode switch
        {
            "Population (High to Low)" => filtered.OrderByDescending(c => c.Population),
            "Area (High to Low)" => filtered.OrderByDescending(c => c.Area),
            _ => filtered.OrderBy(c => c.Title)
        };

        CountriesView.ItemsSource = sorted.ToList();
        UpdateCompareButtonText();
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        ApplyFiltersAndSort();
    }

    private void OnFilterOrSortChanged(object sender, EventArgs e)
    {
        ApplyFiltersAndSort();
    }

    private async void OnRefreshing(object sender, EventArgs e)
    {
        await LoadCountriesAsync(forceDownload: true);
        RefreshContainer.IsRefreshing = false;
    }

    // Переход на страницу деталей страны при нажатии на элемент списка
    private async void OnCountrySelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Country selected)
        {
            return;
        }

        // Сбрасываем выделение, чтобы можно было нажать на ту же страну снова
        CountriesView.SelectedItem = null;

        await Navigation.PushAsync(new CountryDetailPage(selected, _userDataService));
    }

    // Добавляем или убираем страну из избранного и сохраняем в JSON
    private async void OnFavoriteClicked(object sender, EventArgs e)
    {
        if (sender is not Button { CommandParameter: Country country })
        {
            return;
        }

        if (_userData.FavoriteCountries.Contains(country.Title))
        {
            _userData.FavoriteCountries.Remove(country.Title);
            await DisplayAlert("Favorites", $"{country.Title} removed from favorites.", "OK");
        }
        else
        {
            _userData.FavoriteCountries.Add(country.Title);
            await DisplayAlert("Favorites", $"{country.Title} added to favorites.", "OK");
        }

        await _userDataService.SaveAsync(_userData);
    }

    // Выбираем до 2 стран для сравнения
    private async void OnSelectForCompareClicked(object sender, EventArgs e)
    {
        if (sender is not Button { CommandParameter: Country country })
        {
            return;
        }

        if (_selectedForCompare.Contains(country))
        {
            _selectedForCompare.Remove(country);
        }
        else
        {
            if (_selectedForCompare.Count >= 2)
            {
                // Удаляем самую старую выбранную страну, чтобы добавить новую
                _selectedForCompare.RemoveAt(0);
            }
            _selectedForCompare.Add(country);
        }

        UpdateCompareButtonText();
        await DisplayAlert("Compare", $"Selected for comparison: {_selectedForCompare.Count}/2", "OK");
    }

    private void UpdateCompareButtonText()
    {
        CompareButton.Text = $"Compare ({_selectedForCompare.Count}/2)";
    }

    // Открываем окно/страницу сравнения выбранных двух стран
    private async void OnCompareClicked(object sender, EventArgs e)
    {
        if (_selectedForCompare.Count < 2)
        {
            await DisplayAlert("Compare", "Please select 2 countries using the 'VS' button first.", "OK");
            return;
        }

        await Navigation.PushAsync(new CompareCountriesPage(_selectedForCompare[0], _selectedForCompare[1]));
    }
}