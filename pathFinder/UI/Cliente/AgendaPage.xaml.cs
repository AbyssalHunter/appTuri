using pathFinder.ViewModels.Cliente;

namespace pathFinder.UI.Cliente
{
    public partial class AgendaPage : ContentPage
    {
        public AgendaPage(AgendaViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is AgendaViewModel vm)
            {
                vm.CargarAgendaCommand.Execute(null);
            }
        }
    }
}