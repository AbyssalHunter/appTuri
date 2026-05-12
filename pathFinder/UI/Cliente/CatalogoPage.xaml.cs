using pathFinder.ViewModels.Cliente;

namespace pathFinder.Views.Cliente
{
    public partial class CatalogoPage : ContentPage
    {
        public CatalogoPage(CatalogoViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is CatalogoViewModel vm)
            {
                vm.CargarCatalogoCommand.Execute(null);
            }
        }
    }
}