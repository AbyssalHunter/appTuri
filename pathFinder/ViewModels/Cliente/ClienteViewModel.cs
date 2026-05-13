using pathFinder.Model;
using pathFinder.Services.Interfaces;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace pathFinder.ViewModels.Cliente
{
    public class ClienteViewModel : ViewModelBase
    {


        private readonly IViajeService _viajeService;
        private readonly IAlertaService _alertaService;

        private string _nombreUsuario;
        public string NombreUsuario
        {
            get => _nombreUsuario;
            set => SetProperty(ref _nombreUsuario, value);
        }

        public ObservableCollection<GrupoTour> ViajesComprados { get; set; }
        public ObservableCollection<GrupoTour> ProximosViajes { get; set; }

        private GrupoTour _viajeActivo;
        public GrupoTour ViajeActivo
        {
            get => _viajeActivo;
            set => SetProperty(ref _viajeActivo, value);
        }

        private bool _tieneViajeActivo;
        public bool TieneViajeActivo
        {
            get => _tieneViajeActivo;
            set => SetProperty(ref _tieneViajeActivo, value);
        }

        public ICommand CargarDashboardCommand { get; }
        public ICommand IrCatalogoCommand { get; }
        public ICommand IrMapaCommand { get; }
        public ICommand VerViajeCommand { get; }
        public ICommand IrAgendaCommand { get; }


        private readonly string _userId;

        public ClienteViewModel(IViajeService viajeService, IAlertaService alertaService)
        {
            _viajeService = viajeService;
            _alertaService = alertaService;
            _userId = Preferences.Get("UserId", "");

            Title = "Mi Dashboard";
            ViajesComprados = new ObservableCollection<GrupoTour>();
            ProximosViajes = new ObservableCollection<GrupoTour>();

            CargarDashboardCommand = new Command(async () => await CargarDashboard());
            IrCatalogoCommand = new Command(async () => await IrACatalogo());
            IrMapaCommand = new Command(async () => await IrAMapa());
            VerViajeCommand = new Command<GrupoTour>(async (v) => await VerViaje(v));
            IrAgendaCommand = new Command(async () => await IrAAgenda());

        }

        private async Task CargarDashboard()
        {
            if (IsBusy) return;
            IsBusy = true;

            try
            {
                var viajes = await _viajeService.GetClientTripsAsync(_userId);

                ViajesComprados.Clear();
                ProximosViajes.Clear();

                if (viajes != null)
                {
                    foreach (var viaje in viajes)
                    {
                        if (viaje.Estado == "Active")
                        {
                            ViajeActivo = viaje;
                            TieneViajeActivo = true;
                        }
                        else if (viaje.Estado == "Planned")
                        {
                            ProximosViajes.Add(viaje);
                        }

                        ViajesComprados.Add(viaje);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CargarDashboard error: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task IrACatalogo()
        {
            try
            {
                await Shell.Current.GoToAsync("catalogo");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"IrACatalogo error: {ex.Message}");
            }
        }

        private async Task IrAMapa()
        {
            try
            {
                if (ViajeActivo != null)
                {
                    await Shell.Current.GoToAsync($"mapa?grupoId={ViajeActivo.IdTourGroup}");
                }
                else
                {
                    await ShowAlertAsync("Sin viaje activo", "No tienes ningún viaje en curso");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"IrAMapa error: {ex.Message}");
            }
        }

        private async Task VerViaje(GrupoTour viaje)
        {
            try
            {
                if (viaje == null) return;
                await ShowAlertAsync(
                    "Detalle del viaje",
                    $"Inicio: {viaje.FechaInicio}\nEstado: {viaje.Estado}\nCheckpoints: {viaje.Checkpoints?.Count ?? 0}"
                );
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"VerViaje error: {ex.Message}");
            }
        }

        private async Task IrAAgenda()
        {
            try
            {
                await Shell.Current.GoToAsync("agenda");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"IrAAgenda error: {ex.Message}");
            }
        }
    }
}