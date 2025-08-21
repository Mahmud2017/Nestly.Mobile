using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using Nestly.Mobile.Utils;

namespace Nestly.Mobile.Services
{
    public class AuthService
    {
        private readonly ApiService _api;
        public AuthService(ApiService api) => _api = api;

        public async Task<bool> LoginAsync(string username, string password)
        {
            var token = await _api.LoginAsync(username, password);
            if (string.IsNullOrWhiteSpace(token)) return false;

            await TokenStore.SetAsync(token);
            await Toast.Make("✅ Login successful!", ToastDuration.Short).Show();
            return true;
        }

        public Task LogoutAsync()
        {
            TokenStore.Clear();
            return Task.CompletedTask;
        }
    }
}
