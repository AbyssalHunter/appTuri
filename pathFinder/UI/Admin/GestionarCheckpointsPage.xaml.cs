using pathFinder.ViewModels.Admin;

namespace pathFinder.UI.Admin
{
    [QueryProperty(nameof(GrupoId), "grupoId")]
    public partial class GestionarCheckpointsPage : ContentPage
    {
        private readonly GestionarCheckpointsViewModel _viewModel;

        public string GrupoId { get; set; }

        public GestionarCheckpointsPage(GestionarCheckpointsViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (!string.IsNullOrEmpty(GrupoId))
            {
                _viewModel.CargarCheckpointsCommand.Execute(GrupoId);
            }
        }
    }
}