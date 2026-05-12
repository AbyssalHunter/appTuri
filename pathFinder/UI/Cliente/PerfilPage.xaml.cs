using pathFinder.ViewModels.Cliente;

namespace pathFinder.UI.Cliente
{
    public partial class PerfilPage : ContentPage
    {
        public PerfilPage(PerfilViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is PerfilViewModel vm)
            {
                vm.CargarPerfilCommand.Execute(null);
            }
        }
    }
}