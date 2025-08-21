using Nestly.Mobile.ViewModels;

namespace Nestly.Mobile.Views;

public partial class ItemFormPage : ContentPage
{
    public ItemFormPage(ItemFormViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}