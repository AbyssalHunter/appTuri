using pathFinder.ViewModels.Admin;

namespace pathFinder.UI.Admin
{
    public partial class CrearViajePage : ContentPage
    {
        public CrearViajePage(CrearViajeViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}