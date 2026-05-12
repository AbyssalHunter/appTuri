using pathFinder.ViewModels.Auth;

namespace pathFinder.UI.Auth
{
    public partial class RegistroPage : ContentPage
    {
        public RegistroPage(RegistroViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}