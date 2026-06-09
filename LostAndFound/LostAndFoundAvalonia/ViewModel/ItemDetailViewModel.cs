using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows.Input;
using LostAndFound.Avalonia.Model;
using LostAndFound.Avalonia.View;

namespace LostAndFound.Avalonia.ViewModel
{
    public class ItemDetailViewModel : INotifyPropertyChanged
    {
        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        #endregion

        private readonly HttpClient _httpClient;
        private readonly string _apiBaseUrl;
        private readonly bool _isEditMode;
        private readonly int _existingId;

        public Action? CloseAction { get; set; }

        #region Properties

        private string _title = string.Empty;
        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(nameof(Title)); (_saveCommand as RelayCommand)?.RaiseCanExecuteChanged(); }
        }

        private string _description = string.Empty;
        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(nameof(Description)); }
        }

        private string _location = string.Empty;
        public string Location
        {
            get => _location;
            set { _location = value; OnPropertyChanged(nameof(Location)); (_saveCommand as RelayCommand)?.RaiseCanExecuteChanged(); }
        }

        private DateTime _foundDate = DateTime.Now;
        public DateTime FoundDate
        {
            get => _foundDate;
            set { _foundDate = value; OnPropertyChanged(nameof(FoundDate)); }
        }

        // Avalonia DatePicker uses DateTimeOffset?
        public DateTimeOffset? FoundDateOffset
        {
            get => new DateTimeOffset(_foundDate);
            set
            {
                _foundDate = value?.DateTime ?? DateTime.Now;
                OnPropertyChanged(nameof(FoundDateOffset));
                OnPropertyChanged(nameof(FoundDate));
            }
        }

        private string _category = "Other";
        public string Category
        {
            get => _category;
            set { _category = value; OnPropertyChanged(nameof(Category)); }
        }

        private string _status = "Unclaimed";
        public string Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(nameof(Status)); }
        }

        public string WindowTitle => _isEditMode ? "Gegenstand bearbeiten" : "Neuen Gegenstand erfassen";
        public bool IsEditMode => _isEditMode;

        public List<string> Categories { get; } = new()
        {
            "Electronics", "Clothing", "Keys", "Wallet", "Bag", "Documents", "Jewelry", "Other"
        };

        public List<string> Statuses { get; } = new()
        {
            "Unclaimed", "Claimed", "Archived"
        };

        #endregion

        #region Commands
        private readonly ICommand _saveCommand;
        public ICommand SaveCommand => _saveCommand;
        public ICommand CancelCommand { get; }
        #endregion

        public ItemDetailViewModel(ItemDto? item, HttpClient httpClient, string apiBaseUrl)
        {
            _httpClient  = httpClient;
            _apiBaseUrl  = apiBaseUrl;
            _isEditMode  = item != null;
            _existingId  = item?.Id ?? 0;

            if (item != null)
            {
                Title       = item.Title;
                Description = item.Description;
                Location    = item.Location;
                FoundDate   = item.FoundDate;
                Category    = item.Category;
                Status      = item.Status;
            }

            _saveCommand  = new RelayCommand(_ => Save(), _ => CanSave());
            CancelCommand = new RelayCommand(_ => CloseAction?.Invoke());
        }

        private bool CanSave() =>
            !string.IsNullOrWhiteSpace(Title) && !string.IsNullOrWhiteSpace(Location);

        private async void Save()
        {
            var dto = new CreateItemDto
            {
                Title       = Title,
                Description = Description,
                Location    = Location,
                FoundDate   = FoundDate,
                Category    = Category,
                Status      = _isEditMode ? Status : "Unclaimed"
            };

            try
            {
                HttpResponseMessage response;
                if (_isEditMode)
                    response = await _httpClient.PutAsJsonAsync($"{_apiBaseUrl}/Items/{_existingId}", dto);
                else
                    response = await _httpClient.PostAsJsonAsync($"{_apiBaseUrl}/Items", dto);

                if (response.IsSuccessStatusCode)
                {
                    CloseAction?.Invoke();
                }
                else
                {
                    var errorBody = await response.Content.ReadAsStringAsync();
                    await DialogHelper.ShowMessage(
                        DialogHelper.GetMainWindow(),
                        "API-Fehler",
                        $"Fehler beim Speichern.\nHTTP {(int)response.StatusCode}: {response.ReasonPhrase}\n\n{errorBody}");
                }
            }
            catch (Exception ex)
            {
                await DialogHelper.ShowMessage(
                    DialogHelper.GetMainWindow(),
                    "Fehler",
                    $"Verbindungsfehler:\n{ex.Message}");
            }
        }
    }
}
