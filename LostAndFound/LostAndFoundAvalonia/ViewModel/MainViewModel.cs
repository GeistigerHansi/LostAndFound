using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia.Controls;
using LostAndFound.Avalonia.Model;
using LostAndFound.Avalonia.View;

namespace LostAndFound.Avalonia.ViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        #endregion

        private const string ApiBaseUrl = "http://localhost:5290/api";
        private readonly HttpClient _httpClient = new();

        #region Properties

        private ObservableCollection<ItemDto> _items = new();
        public ObservableCollection<ItemDto> Items
        {
            get => _items;
            set { _items = value; OnPropertyChanged(nameof(Items)); }
        }

        private ItemDto? _selectedItem;
        public ItemDto? SelectedItem
        {
            get => _selectedItem;
            set
            {
                _selectedItem = value;
                OnPropertyChanged(nameof(SelectedItem));
                (_editItemCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (_deleteItemCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (_showClaimsCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(nameof(SearchText)); }
        }

        private string _statusMessage = "Bereit.";
        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(nameof(StatusMessage)); }
        }

        #endregion

        #region Commands
        public ICommand LoadItemsCommand { get; }
        public ICommand AddItemCommand { get; }
        public ICommand SearchCommand { get; }

        private readonly ICommand _editItemCommand;
        private readonly ICommand _deleteItemCommand;
        private readonly ICommand _showClaimsCommand;

        public ICommand EditItemCommand => _editItemCommand;
        public ICommand DeleteItemCommand => _deleteItemCommand;
        public ICommand ShowClaimsCommand => _showClaimsCommand;
        #endregion

        // Reference to the main window for dialog ownership
        public Window? OwnerWindow { get; set; }

        public MainViewModel()
        {
            LoadItemsCommand  = new RelayCommand(_ => LoadItems());
            AddItemCommand    = new RelayCommand(_ => OpenAddItem());
            SearchCommand     = new RelayCommand(_ => LoadItems());
            _editItemCommand   = new RelayCommand(_ => OpenEditItem(),   _ => SelectedItem != null);
            _deleteItemCommand = new RelayCommand(_ => DeleteItem(),     _ => SelectedItem != null);
            _showClaimsCommand = new RelayCommand(_ => OpenClaims(),     _ => SelectedItem != null);

            LoadItems();
        }

        private async void LoadItems()
        {
            try
            {
                StatusMessage = "Lade Gegenstände...";
                var url = string.IsNullOrWhiteSpace(SearchText)
                    ? $"{ApiBaseUrl}/Items"
                    : $"{ApiBaseUrl}/Items?search={Uri.EscapeDataString(SearchText)}";

                var items = await _httpClient.GetFromJsonAsync<List<ItemDto>>(url);
                Items = new ObservableCollection<ItemDto>(items ?? new List<ItemDto>());
                StatusMessage = $"{Items.Count} Gegenstand/Gegenstände geladen.";
            }
            catch (HttpRequestException ex)
            {
                StatusMessage = $"Verbindungsfehler: {ex.Message}";
                await ShowError($"API nicht erreichbar:\n{ex.Message}", "Verbindungsfehler");
            }
            catch (Exception ex)
            {
                StatusMessage = $"Fehler beim Laden: {ex.Message}";
                await ShowError($"Unbekannter Fehler:\n{ex.Message}", "Fehler");
            }
        }

        private async void OpenAddItem()
        {
            var vm = new ItemDetailViewModel(null, _httpClient, ApiBaseUrl);
            var window = new ItemDetailWindow { DataContext = vm };
            vm.CloseAction = () =>
            {
                window.Close();
                LoadItems();
            };
            await window.ShowDialog(OwnerWindow ?? GetMainWindow());
        }

        private async void OpenEditItem()
        {
            if (SelectedItem == null) return;
            var vm = new ItemDetailViewModel(SelectedItem, _httpClient, ApiBaseUrl);
            var window = new ItemDetailWindow { DataContext = vm };
            vm.CloseAction = () =>
            {
                window.Close();
                LoadItems();
            };
            await window.ShowDialog(OwnerWindow ?? GetMainWindow());
        }

        private async void DeleteItem()
        {
            if (SelectedItem == null) return;

            var confirmed = await ShowConfirm(
                $"Gegenstand \"{SelectedItem.Title}\" wirklich löschen?\nAlle zugehörigen Ansprüche werden ebenfalls gelöscht.",
                "Löschen bestätigen");

            if (!confirmed) return;

            try
            {
                var response = await _httpClient.DeleteAsync($"{ApiBaseUrl}/Items/{SelectedItem.Id}");
                if (response.IsSuccessStatusCode)
                {
                    StatusMessage = $"\"{SelectedItem.Title}\" wurde gelöscht.";
                    LoadItems();
                }
                else
                {
                    var errorBody = await response.Content.ReadAsStringAsync();
                    StatusMessage = $"Fehler beim Löschen (HTTP {(int)response.StatusCode}).";
                    await ShowError(
                        $"Fehler beim Löschen.\nHTTP {(int)response.StatusCode}: {response.ReasonPhrase}\n\n{errorBody}",
                        "API-Fehler");
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Fehler: {ex.Message}";
                await ShowError($"Verbindungsfehler:\n{ex.Message}", "Fehler");
            }
        }

        private async void OpenClaims()
        {
            if (SelectedItem == null) return;
            var vm = new ClaimsViewModel(SelectedItem, _httpClient, ApiBaseUrl);
            var window = new ClaimsWindow { DataContext = vm };
            await window.ShowDialog(OwnerWindow ?? GetMainWindow());
        }

        // Helper to get the main window for dialogs
        private static Window GetMainWindow()
        {
            var app = global::Avalonia.Application.Current;
            if (app?.ApplicationLifetime is global::Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
                return desktop.MainWindow!;
            return null!;
        }

        private Task ShowError(string message, string title)
            => DialogHelper.ShowMessage(GetMainWindow(), title, message);

        private Task<bool> ShowConfirm(string message, string title)
            => DialogHelper.ShowConfirm(GetMainWindow(), title, message);
    }
}
