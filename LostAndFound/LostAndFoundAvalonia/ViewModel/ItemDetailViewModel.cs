using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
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

        // Tags (n:m)
        private ObservableCollection<TagDto> _itemTags = new();
        public ObservableCollection<TagDto> ItemTags
        {
            get => _itemTags;
            set { _itemTags = value; OnPropertyChanged(nameof(ItemTags)); }
        }

        private ObservableCollection<TagDto> _availableTags = new();
        public ObservableCollection<TagDto> AvailableTags
        {
            get => _availableTags;
            set { _availableTags = value; OnPropertyChanged(nameof(AvailableTags)); }
        }

        private TagDto? _selectedAvailableTag;
        public TagDto? SelectedAvailableTag
        {
            get => _selectedAvailableTag;
            set
            {
                _selectedAvailableTag = value;
                OnPropertyChanged(nameof(SelectedAvailableTag));
                (_addTagCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        private TagDto? _selectedItemTag;
        public TagDto? SelectedItemTag
        {
            get => _selectedItemTag;
            set
            {
                _selectedItemTag = value;
                OnPropertyChanged(nameof(SelectedItemTag));
                (_removeTagCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        private string _newTagName = string.Empty;
        public string NewTagName
        {
            get => _newTagName;
            set
            {
                _newTagName = value;
                OnPropertyChanged(nameof(NewTagName));
                (_createAndAddTagCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        private string _tagStatusMessage = string.Empty;
        public string TagStatusMessage
        {
            get => _tagStatusMessage;
            set { _tagStatusMessage = value; OnPropertyChanged(nameof(TagStatusMessage)); }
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

        private readonly ICommand _addTagCommand;
        private readonly ICommand _removeTagCommand;
        private readonly ICommand _createAndAddTagCommand;
        public ICommand AddTagCommand => _addTagCommand;
        public ICommand RemoveTagCommand => _removeTagCommand;
        public ICommand CreateAndAddTagCommand => _createAndAddTagCommand;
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
                ItemTags    = new ObservableCollection<TagDto>(item.Tags);
            }

            _saveCommand            = new RelayCommand(_ => Save(),               _ => CanSave());
            CancelCommand           = new RelayCommand(_ => CloseAction?.Invoke());
            _addTagCommand          = new RelayCommand(_ => AddTag(),             _ => SelectedAvailableTag != null);
            _removeTagCommand       = new RelayCommand(_ => RemoveTag(),          _ => SelectedItemTag != null);
            _createAndAddTagCommand = new RelayCommand(_ => CreateAndAddTag(),    _ => !string.IsNullOrWhiteSpace(NewTagName));

            LoadAvailableTags();
        }

        private async void LoadAvailableTags()
        {
            try
            {
                var tags = await _httpClient.GetFromJsonAsync<List<TagDto>>($"{_apiBaseUrl}/Tags");
                AvailableTags = new ObservableCollection<TagDto>(tags ?? new List<TagDto>());
            }
            catch
            {
                TagStatusMessage = "Tags konnten nicht geladen werden.";
            }
        }

        private void AddTag()
        {
            if (SelectedAvailableTag == null) return;
            if (ItemTags.Any(t => t.Id == SelectedAvailableTag.Id)) return;
            ItemTags.Add(SelectedAvailableTag);
        }

        private void RemoveTag()
        {
            if (SelectedItemTag == null) return;
            ItemTags.Remove(SelectedItemTag);
            SelectedItemTag = null;
        }

        private async void CreateAndAddTag()
        {
            var name = NewTagName.Trim();
            if (string.IsNullOrWhiteSpace(name)) return;

            // Prüfen ob Tag schon vorhanden
            var existing = AvailableTags.FirstOrDefault(t => t.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
            {
                if (!ItemTags.Any(t => t.Id == existing.Id))
                    ItemTags.Add(existing);
                NewTagName = string.Empty;
                return;
            }

            try
            {
                var response = await _httpClient.PostAsJsonAsync($"{_apiBaseUrl}/Tags", new CreateTagDto { Name = name });
                if (response.IsSuccessStatusCode)
                {
                    var created = await response.Content.ReadFromJsonAsync<TagDto>();
                    if (created != null)
                    {
                        AvailableTags.Add(created);
                        ItemTags.Add(created);
                    }
                    NewTagName = string.Empty;
                    TagStatusMessage = $"Tag \"{name}\" erstellt und hinzugefügt.";
                }
                else
                {
                    // Konflikt: Tag existiert bereits – nochmal laden
                    LoadAvailableTags();
                    TagStatusMessage = $"Tag konnte nicht erstellt werden.";
                }
            }
            catch (Exception ex)
            {
                TagStatusMessage = $"Fehler: {ex.Message}";
            }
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
                int savedItemId;

                if (_isEditMode)
                {
                    response    = await _httpClient.PutAsJsonAsync($"{_apiBaseUrl}/Items/{_existingId}", dto);
                    savedItemId = _existingId;
                }
                else
                {
                    response = await _httpClient.PostAsJsonAsync($"{_apiBaseUrl}/Items", dto);
                    if (!response.IsSuccessStatusCode)
                    {
                        var errorBody = await response.Content.ReadAsStringAsync();
                        await DialogHelper.ShowMessage(DialogHelper.GetMainWindow(), "API-Fehler",
                            $"Fehler beim Speichern.\nHTTP {(int)response.StatusCode}: {response.ReasonPhrase}\n\n{errorBody}");
                        return;
                    }
                    var created = await response.Content.ReadFromJsonAsync<ItemDto>();
                    savedItemId = created?.Id ?? 0;
                }

                if (!response.IsSuccessStatusCode)
                {
                    var errorBody = await response.Content.ReadAsStringAsync();
                    await DialogHelper.ShowMessage(DialogHelper.GetMainWindow(), "API-Fehler",
                        $"Fehler beim Speichern.\nHTTP {(int)response.StatusCode}: {response.ReasonPhrase}\n\n{errorBody}");
                    return;
                }

                // Tags synchronisieren (n:m)
                if (savedItemId > 0)
                {
                    var tagIds = ItemTags.Select(t => t.Id).ToList();
                    await _httpClient.PutAsJsonAsync($"{_apiBaseUrl}/Items/{savedItemId}/Tags", tagIds);
                }

                CloseAction?.Invoke();
            }
            catch (Exception ex)
            {
                await DialogHelper.ShowMessage(DialogHelper.GetMainWindow(), "Fehler",
                    $"Verbindungsfehler:\n{ex.Message}");
            }
        }
    }
}
