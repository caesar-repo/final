using final.ViewModels;

namespace final
{
    public partial class MainPage : ContentPage
    {
        public MainPage(StoreViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;

          
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (BindingContext is StoreViewModel vm)
            {
                vm.Refresh();
            }
        }



    }
}
