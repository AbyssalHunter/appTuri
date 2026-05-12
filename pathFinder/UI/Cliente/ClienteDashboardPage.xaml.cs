using pathFinder.ViewModels.Cliente;

namespace pathFinder.Views.Cliente
{
    public partial class ClienteDashboardPage : ContentPage
    {
        public ClienteDashboardPage(ClienteViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is ClienteViewModel vm)
            {
                vm.CargarDashboardCommand.Execute(null);
            }
        }
    }
}