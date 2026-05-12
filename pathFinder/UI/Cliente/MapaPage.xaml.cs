using Mapsui;
using Mapsui.Projections;
using Mapsui.Tiling;
using Mapsui.UI.Maui;
using pathFinder.ViewModels.Cliente;

namespace pathFinder.UI.Cliente
{
    [QueryProperty(nameof(GrupoId), "grupoId")]
    public partial class MapaPage : ContentPage
    {
        private readonly MapaViewModel _viewModel;

        public string GrupoId { get; set; }

        public MapaPage(MapaViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = viewModel;

            MapControl.Map = new Mapsui.Map();
            MapControl.Map.Layers.Add(OpenStreetMap.CreateTileLayer());
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (!string.IsNullOrEmpty(GrupoId))
            {
                _viewModel.CargarMapaCommand.Execute(GrupoId);
            }

            _viewModel.PropertyChanged += OnViewModelPropertyChanged;
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            _viewModel.PropertyChanged -= OnViewModelPropertyChanged;
        }

        private void OnViewModelPropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(MapaViewModel.Checkpoints))
            {
                DibujarCheckpoints();
            }
        }

        private void DibujarCheckpoints()
        {
            MapControl.Map.Layers.Clear();
            MapControl.Map.Layers.Add(OpenStreetMap.CreateTileLayer());

            foreach (var cp in _viewModel.Checkpoints)
            {
                var point = SphericalMercator.FromLonLat(cp.Longitud, cp.Latitud);
            }

            if (_viewModel.CheckpointActual != null)
            {
                var center = SphericalMercator.FromLonLat(
                    _viewModel.CheckpointActual.Longitud,
                    _viewModel.CheckpointActual.Latitud);
                MapControl.Map.Navigator.CenterOnAndZoomTo(new MPoint(center.x, center.y), 15);
            }
        }
    }
}