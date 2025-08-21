using Nestly.Mobile.Utils;

namespace Nestly.Mobile
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new AppShell();
        }

        protected override async void OnStart()
        {
            base.OnStart();
            var token = await TokenStore.GetAsync();
            await Shell.Current.GoToAsync(token is null ? "//Login" : "//Items");
        }
    }
}
