using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Mvvm.Input;
using Nestly.Mobile.Models;
using Nestly.Mobile.Services;
using Nestly.Mobile.Utils;
using System.Collections.ObjectModel;

namespace Nestly.Mobile.ViewModels
{
    public partial class ItemsViewModel : BaseViewModel
    {
        private readonly ApiService _api;
        private readonly AuthService _auth;

        public ObservableCollection<Item> Items { get; } = new();

        public ItemsViewModel(ApiService api, AuthService auth)
        {
            _api = api;
            _auth = auth;
            Title = "Items";
        }

        [RelayCommand]
        public async Task LoadAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            try
            {
                var token = await TokenStore.GetAsync();
                if (token is null || TokenStore.IsExpired(token))
                {
                    await Shell.Current.GoToAsync("//Login");
                    return;
                }

                Items.Clear();
                var data = await _api.GetItemsAsync() ?? new List<Item>();
                foreach (var i in data) Items.Add(i);
            }
            catch (Exception ex)
            {
                await Toast.Make($"⚠️ Load failed: {ex.Message}", ToastDuration.Long).Show();
            }
            finally { IsBusy = false; }
        }

        [RelayCommand]
        private async Task AddAsync()
        {
            await Shell.Current.GoToAsync(nameof(Views.ItemFormPage));
        }

        [RelayCommand]
        private async Task EditAsync(Item item)
        {
            var navParams = new Dictionary<string, object> { ["EditItem"] = item };
            await Shell.Current.GoToAsync(nameof(Views.ItemFormPage), navParams);
        }

        [RelayCommand]
        private async Task DeleteAsync(Item item)
        {
            if (item?.Id is null) return;
            if (await _api.DeleteItemAsync(item.Id.Value))
            {
                Items.Remove(item);
                await Toast.Make("🗑️ Item deleted", ToastDuration.Short).Show();
            }
            else
            {
                await Toast.Make("❌ Delete failed", ToastDuration.Short).Show();
            }
        }

        [RelayCommand]
        private async Task AddToShoppingAsync(Item item)
        {
            if (item?.Id is null) return;
            var ok = await _api.AddToShoppingListAsync(item.Id.Value);
            await Toast.Make(ok ? "🛒 Added to shopping list" : "❌ Failed", ToastDuration.Short).Show();
        }

        [RelayCommand]
        private async Task LogoutAsync()
        {
            await _auth.LogoutAsync();
            await Shell.Current.GoToAsync("//Login");
        }
    }
}
