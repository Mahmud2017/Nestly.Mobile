namespace Nestly.Mobile
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(Views.ItemFormPage), typeof(Views.ItemFormPage));
        }
    }
}
