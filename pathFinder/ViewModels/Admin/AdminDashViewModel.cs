using pathFinder.Model;
using pathFinder.Services.Interfaces;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace pathFinder.ViewModels.Admin
{
    public class AdminDashViewModel : ViewModelBase
    {
        private readonly IViajeService _viajeService;
        private readonly IAlertaService _alertaService;

        public ObservableCollection<GrupoTour> ViajesActivos { get; set; }
        public ObservableCollection<GrupoTour> ViajesPlaneados { get; set; }

        private GrupoTour _viajeSeleccionado;
        public GrupoTour ViajeSeleccionado
        {
            get => _viajeSeleccionado;
            set => SetProperty(ref _viajeSeleccionado, value);
        }

        public ICommand CargarDashboardCommand { get; }
        public ICommand CrearViajeCommand { get; }
        public ICommand GestionarCheckpointsCommand { get; }
        public ICommand VerParticipantesCommand { get; }
        public ICommand VerMapaCommand { get; }

        private readonly string _guiaId;

        public AdminDashViewModel(IViajeService viajeService, IAlertaService alertaService)
        {
            _viajeService = viajeService;
            _alertaService = alertaService;
            _guiaId = Preferences.Get("UserId", "");

            Title = "Panel de Guía";
            ViajesActivos = new ObservableCollection<GrupoTour>();
            ViajesPlaneados = new ObservableCollection<GrupoTour>();

            CargarDashboardCommand = new Command(async () => await CargarDashboard());
            CrearViajeCommand = new Command(async () => await IrACrearViaje());
            GestionarCheckpointsCommand = new Command<GrupoTour>(async (v) => await IrAGestionarCheckpoints(v));
            VerParticipantesCommand = new Command<GrupoTour>(async (v) => await IrAVerParticipantes(v));
            VerMapaCommand = new Command<GrupoTour>(async (v) => await IrAVerMapa(v));
        }

        private async Task CargarDashboard()
        {
            if (IsBusy) return;
            IsBusy = true;

            var viajes = await _viajeService.GetGuideTripsAsync(_guiaId);

            ViajesActivos.Clear();
            ViajesPlaneados.Clear();

            foreach (var viaje in viajes)
            {
                if (viaje.Estado == "Active")
                    ViajesActivos.Add(viaje);
                else
                    ViajesPlaneados.Add(viaje);
            }

            IsBusy = false;
        }

        private async Task IrACrearViaje()
        {
            await Shell.Current.GoToAsync("crearViaje");
        }

        private async Task IrAGestionarCheckpoints(GrupoTour viaje)
        {
            if (viaje == null) return;
            await Shell.Current.GoToAsync($"gestionarCheckpoints?grupoId={viaje.IdTourGroup}");
        }

        private async Task IrAVerParticipantes(GrupoTour viaje)
        {
            if (viaje == null) return;
            await Shell.Current.GoToAsync($"participantes?grupoId={viaje.IdTourGroup}");
        }

        private async Task IrAVerMapa(GrupoTour viaje)
        {
            if (viaje == null) return;
            await Shell.Current.GoToAsync($"mapaAdmin?grupoId={viaje.IdTourGroup}");
        }
    }
}