using final.ViewModels;

namespace final;

public partial class CartPage : ContentPage
{
    public CartPage(CartViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is CartViewModel vm)
        {
            vm.LoadCart();
        }
    }
}