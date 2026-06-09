using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows.Input;
using LostAndFound.Avalonia.Model;
using LostAndFound.Avalonia.View;

namespace LostAndFound.Avalonia.ViewModel
{
    public class ClaimsViewModel : INotifyPropertyChanged
    {
        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        #endregion

        private readonly HttpClient _httpClient;
        private readonly string _apiBaseUrl;
        private readonly ItemDto _item;

        public string ItemTitle => _item.Title;

        #region Properties

        private ObservableCollection<ClaimDto> _claims = new();
        public ObservableCollection<ClaimDto> Claims
        {
            get => _claims;
            set { _claims = value; OnPropertyChanged(nameof(Claims)); }
        }

        private ClaimDto? _selectedClaim;
        public ClaimDto? SelectedClaim
        {
            get => _selectedClaim;
            set
            {
                _selectedClaim = value;
                OnPropertyChanged(nameof(SelectedClaim));
                OnPropertyChanged(nameof(IsEditing));
                (_saveClaimCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (_deleteClaimCommand as RelayCommand)?.RaiseCanExecuteChanged();
                if (value != null) SelectClaim(value);
            }
        }

        private string _claimantName = string.Empty;
        public string ClaimantName
        {
            get => _claimantName;
            set { _claimantName = value; OnPropertyChanged(nameof(ClaimantName)); (_addClaimCommand as RelayCommand)?.RaiseCanExecuteChanged(); (_saveClaimCommand as RelayCommand)?.RaiseCanExecuteChanged(); }
        }

        private string _claimantContact = string.Empty;
        public string ClaimantContact
        {
            get => _claimantContact;
            set { _claimantContact = value; OnPropertyChanged(nameof(ClaimantContact)); (_addClaimCommand as RelayCommand)?.RaiseCanExecuteChanged(); (_saveClaimCommand as RelayCommand)?.RaiseCanExecuteChanged(); }
        }

        private string _claimDescription = string.Empty;
        public string ClaimDescription
        {
            get => _claimDescription;
            set { _claimDescription = value; OnPropertyChanged(nameof(ClaimDescription)); }
        }

        private bool _isApproved;
        public bool IsApproved
        {
            get => _isApproved;
            set { _isApproved = value; OnPropertyChanged(nameof(IsApproved)); }
        }

        public bool IsEditing => SelectedClaim != null;

        private string _statusMessage = string.Empty;
        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(nameof(StatusMessage)); }
        }

        #endregion

        #region Commands
        public ICommand LoadClaimsCommand { get; }
        private readonly ICommand _addClaimCommand;
        private readonly ICommand _saveClaimCommand;
        private readonly ICommand _deleteClaimCommand;
        public ICommand AddClaimCommand => _addClaimCommand;
        public ICommand SaveClaimCommand => _saveClaimCommand;
        public ICommand DeleteClaimCommand => _deleteClaimCommand;
        public ICommand ClearFormCommand { get; }
        #endregion

        public ClaimsViewModel(ItemDto item, HttpClient httpClient, string apiBaseUrl)
        {
            _item       = item;
            _httpClient = httpClient;
            _apiBaseUrl = apiBaseUrl;

            LoadClaimsCommand  = new RelayCommand(_ => LoadClaims());
            _addClaimCommand   = new RelayCommand(_ => AddClaim(),   _ => CanSave());
            _saveClaimCommand  = new RelayCommand(_ => SaveClaim(),  _ => SelectedClaim != null && CanSave());
            _deleteClaimCommand = new RelayCommand(_ => DeleteClaim(), _ => SelectedClaim != null);
            ClearFormCommand   = new RelayCommand(_ => ClearForm());

            LoadClaims();
        }

        private async void LoadClaims()
        {
            try
            {
                var claims = await _httpClient.GetFromJsonAsync<List<ClaimDto>>(
                    $"{_apiBaseUrl}/Claims/ByItem/{_item.Id}");
                Claims = new ObservableCollection<ClaimDto>(claims ?? new List<ClaimDto>());
                StatusMessage = $"{Claims.Count} Anspruch/Ansprüche gefunden.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Fehler beim Laden: {ex.Message}";
            }
        }

        private void SelectClaim(ClaimDto? claim)
        {
            if (claim == null) return;
            ClaimantName     = claim.ClaimantName;
            ClaimantContact  = claim.ClaimantContact;
            ClaimDescription = claim.Description;
            IsApproved       = claim.IsApproved;
        }

        private bool CanSave() =>
            !string.IsNullOrWhiteSpace(ClaimantName) && !string.IsNullOrWhiteSpace(ClaimantContact);

        private async void AddClaim()
        {
            var dto = new CreateClaimDto
            {
                ItemId          = _item.Id,
                ClaimantName    = ClaimantName,
                ClaimantContact = ClaimantContact,
                Description     = ClaimDescription,
                IsApproved      = IsApproved
            };

            try
            {
                var response = await _httpClient.PostAsJsonAsync($"{_apiBaseUrl}/Claims", dto);
                if (response.IsSuccessStatusCode)
                {
                    StatusMessage = "Anspruch hinzugefügt.";
                    ClearForm();
                    LoadClaims();
                }
                else
                {
                    var errorBody = await response.Content.ReadAsStringAsync();
                    StatusMessage = $"Fehler beim Hinzufügen (HTTP {(int)response.StatusCode}).";
                    await DialogHelper.ShowMessage(DialogHelper.GetMainWindow(), "API-Fehler",
                        $"Anspruch konnte nicht erstellt werden.\nHTTP {(int)response.StatusCode}: {response.ReasonPhrase}\n\n{errorBody}");
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Fehler: {ex.Message}";
                await DialogHelper.ShowMessage(DialogHelper.GetMainWindow(), "Fehler",
                    $"Verbindungsfehler:\n{ex.Message}");
            }
        }

        private async void SaveClaim()
        {
            if (SelectedClaim == null) return;

            var dto = new CreateClaimDto
            {
                ItemId          = _item.Id,
                ClaimantName    = ClaimantName,
                ClaimantContact = ClaimantContact,
                Description     = ClaimDescription,
                IsApproved      = IsApproved
            };

            try
            {
                var response = await _httpClient.PutAsJsonAsync(
                    $"{_apiBaseUrl}/Claims/{SelectedClaim.Id}", dto);
                if (response.IsSuccessStatusCode)
                {
                    StatusMessage = "Anspruch gespeichert.";
                    ClearForm();
                    LoadClaims();
                }
                else
                {
                    var errorBody = await response.Content.ReadAsStringAsync();
                    StatusMessage = $"Fehler beim Speichern (HTTP {(int)response.StatusCode}).";
                    await DialogHelper.ShowMessage(DialogHelper.GetMainWindow(), "API-Fehler",
                        $"Anspruch konnte nicht gespeichert werden.\nHTTP {(int)response.StatusCode}: {response.ReasonPhrase}\n\n{errorBody}");
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Fehler: {ex.Message}";
                await DialogHelper.ShowMessage(DialogHelper.GetMainWindow(), "Fehler",
                    $"Verbindungsfehler:\n{ex.Message}");
            }
        }

        private async void DeleteClaim()
        {
            if (SelectedClaim == null) return;

            var confirmed = await DialogHelper.ShowConfirm(DialogHelper.GetMainWindow(),
                "Löschen bestätigen",
                $"Anspruch von \"{SelectedClaim.ClaimantName}\" wirklich löschen?");

            if (!confirmed) return;

            try
            {
                var response = await _httpClient.DeleteAsync($"{_apiBaseUrl}/Claims/{SelectedClaim.Id}");
                if (response.IsSuccessStatusCode)
                {
                    StatusMessage = "Anspruch gelöscht.";
                    ClearForm();
                    LoadClaims();
                }
                else
                {
                    var errorBody = await response.Content.ReadAsStringAsync();
                    StatusMessage = $"Fehler beim Löschen (HTTP {(int)response.StatusCode}).";
                    await DialogHelper.ShowMessage(DialogHelper.GetMainWindow(), "API-Fehler",
                        $"Anspruch konnte nicht gelöscht werden.\nHTTP {(int)response.StatusCode}: {response.ReasonPhrase}\n\n{errorBody}");
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Fehler: {ex.Message}";
                await DialogHelper.ShowMessage(DialogHelper.GetMainWindow(), "Fehler",
                    $"Verbindungsfehler:\n{ex.Message}");
            }
        }

        private void ClearForm()
        {
            SelectedClaim    = null;
            ClaimantName     = string.Empty;
            ClaimantContact  = string.Empty;
            ClaimDescription = string.Empty;
            IsApproved       = false;
        }
    }
}
