using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Nestly.Mobile.Services;

namespace Nestly.Mobile.ViewModels
{
    public partial class LoginViewModel : BaseViewModel
    {
        private readonly AuthService _auth;

        [ObservableProperty] private string username = "";
        [ObservableProperty] private string password = "";

        public LoginViewModel(AuthService auth)
        {
            _auth = auth;
            Title = "Login";
        }

        [RelayCommand]
        private async Task LoginAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            try
            {
                var ok = await _auth.LoginAsync(Username.Trim(), Password);
                if (ok)
                {
                    await Shell.Current.GoToAsync("//Items");
                }
                else
                {
                    await Toast.Make("❌ Invalid credentials", ToastDuration.Short).Show();
                }
            }
            catch (Exception ex)
            {
                await Toast.Make($"⚠️ {ex.Message}", ToastDuration.Long).Show();
            }
            finally { IsBusy = false; }
        }
    }
}
