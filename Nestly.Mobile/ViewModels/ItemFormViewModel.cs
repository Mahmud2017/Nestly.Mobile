using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Nestly.Mobile.Models;
using Nestly.Mobile.Services;

namespace Nestly.Mobile.ViewModels
{
    [QueryProperty(nameof(EditItem), "EditItem")]
    public partial class ItemFormViewModel : BaseViewModel
    {
        private readonly ApiService _api;

        [ObservableProperty] private int? id;
        [ObservableProperty] private string name = "";
        [ObservableProperty] private string type = "Inventory";
        [ObservableProperty] private string? location;
        [ObservableProperty] private string? quantityText;
        [ObservableProperty] private string? minQuantityText;

        public Item? EditItem
        {
            get => null;
            set
            {
                if (value is null) return;
                Id = value.Id;
                Name = value.Name;
                Type = value.Type;
                Location = value.Location;
                QuantityText = value.Quantity?.ToString();
                MinQuantityText = value.MinQuantity?.ToString();
                OnPropertyChanged(nameof(IsInventory));
                OnPropertyChanged(nameof(IsStored));
                Title = Id is null ? "Add Item" : "Edit Item";
            }
        }

        public bool IsInventory => Type == "Inventory";
        public bool IsStored => Type == "Stored";

        partial void OnTypeChanged(string value)
        {
            OnPropertyChanged(nameof(IsInventory));
            OnPropertyChanged(nameof(IsStored));
        }

        public ItemFormViewModel(ApiService api)
        {
            _api = api;
            Title = "Add Item";
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                await Toast.Make("Name is required", ToastDuration.Short).Show();
                return;
            }
            if (Type == "Inventory" && (string.IsNullOrWhiteSpace(QuantityText) || string.IsNullOrWhiteSpace(MinQuantityText)))
            {
                await Toast.Make("Quantity & Min required", ToastDuration.Short).Show();
                return;
            }
            if (Type == "Stored" && string.IsNullOrWhiteSpace(Location))
            {
                await Toast.Make("Location required", ToastDuration.Short).Show();
                return;
            }

            var item = new Item
            {
                Id = Id,
                Name = Name.Trim(),
                Type = Type,
                Quantity = Type == "Inventory" ? int.Parse(QuantityText!) : null,
                MinQuantity = Type == "Inventory" ? int.Parse(MinQuantityText!) : null,
                Location = Type == "Stored" ? Location?.Trim() : null
            };

            bool ok = Id is null
                ? (await _api.CreateItemAsync(item)) is not null
                : await _api.UpdateItemAsync(item);

            if (!ok)
            {
                await Toast.Make("❌ Save failed", ToastDuration.Short).Show();
                return;
            }

            await Toast.Make("✅ Saved", ToastDuration.Short).Show();
            await Shell.Current.GoToAsync("..");
        }
    }
}
