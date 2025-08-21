using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Mvvm.Input;
using Nestly.Mobile.Models;
using Nestly.Mobile.Services;
using System.Collections.ObjectModel;

namespace Nestly.Mobile.ViewModels
{
    public partial class ShoppingListViewModel : BaseViewModel
    {
        private readonly ApiService _api;

        public ObservableCollection<ShoppingListEntry> Entries { get; } = new();

        public ShoppingListViewModel(ApiService api)
        {
            _api = api;
            Title = "Shopping List";
        }

        [RelayCommand]
        public async Task LoadAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            try
            {
                Entries.Clear();
                var data = await _api.GetShoppingListAsync() ?? new List<ShoppingListEntry>();
                foreach (var s in data) Entries.Add(s);
            }
            catch (Exception ex)
            {
                await Toast.Make($"⚠️ Load failed: {ex.Message}", ToastDuration.Long).Show();
            }
            finally { IsBusy = false; }
        }

        [RelayCommand]
        private async Task DeleteAsync(ShoppingListEntry entry)
        {
            if (entry is null) return;
            var ok = await _api.DeleteShoppingEntryAsync(entry.Id);
            await Toast.Make(ok ? "🗑️ Removed" : "❌ Failed", ToastDuration.Short).Show();
            await LoadAsync();
        }
    }
}
