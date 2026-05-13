using pathFinder.Model;
using pathFinder.Services.Interfaces;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace pathFinder.ViewModels.Cliente
{
    public class MapaViewModel : ViewModelBase
    {
        private readonly IViajeService _viajeService;
        private readonly IAlertaService _alertaService;
        private readonly IUbicacionService _ubicacionService;

        private string _grupoId;

        public ObservableCollection<CheckpointStatus> Checkpoints { get; set; }

        private CheckpointStatus _checkpointActual;
        public CheckpointStatus CheckpointActual
        {
            get => _checkpointActual;
            set => SetProperty(ref _checkpointActual, value);
        }

        private bool _tieneAlertaActiva;
        public bool TieneAlertaActiva
        {
            get => _tieneAlertaActiva;
            set => SetProperty(ref _tieneAlertaActiva, value);
        }

        private string _alertaMensaje;
        public string AlertaMensaje
        {
            get => _alertaMensaje;
            set => SetProperty(ref _alertaMensaje, value);
        }

        private string _alertaId;
        public string AlertaId
        {
            get => _alertaId;
            set => SetProperty(ref _alertaId, value);
        }

        public ICommand CargarMapaCommand { get; }
        public ICommand EnviarSOSCommand { get; }
        public ICommand EstoyBienCommand { get; }
        public ICommand ResolverAlertaCommand { get; }

        public MapaViewModel(IViajeService viajeService, IAlertaService alertaService, IUbicacionService ubicacionService)
        {
            _viajeService = viajeService;
            _alertaService = alertaService;
            _ubicacionService = ubicacionService;

            Title = "Mapa del Tour";
            Checkpoints = new ObservableCollection<CheckpointStatus>();

            CargarMapaCommand = new Command<string>(async (id) => await CargarMapa(id));
            EnviarSOSCommand = new Command(async () => await EnviarSOS());
            EstoyBienCommand = new Command(async () => await EstoyBien());
            ResolverAlertaCommand = new Command(async () => await ResolverAlerta());
        }

        private async Task CargarMapa(string grupoId)
        {
            if (IsBusy || string.IsNullOrEmpty(grupoId)) return;
            IsBusy = true;

            try
            {
                _grupoId = grupoId;
                var grupo = await _viajeService.GetActiveTripAsync(Preferences.Get("UserId", ""));

                if (grupo != null && grupo.Checkpoints != null)
                {
                    Checkpoints.Clear();
                    foreach (var cp in grupo.Checkpoints)
                    {
                        Checkpoints.Add(cp);
                    }

                    CheckpointActual = await _viajeService.GetCurrentCheckpointAsync(grupoId);
                }

                var userId = Preferences.Get("UserId", "");
                if (!string.IsNullOrEmpty(userId))
                {
                    _alertaService.ListenForAlerts(userId);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CargarMapa error: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task EnviarSOS()
        {
            if (string.IsNullOrEmpty(_alertaId)) return;

            try
            {
                var tienePermiso = await _ubicacionService.RequestLocationPermissionAsync();
                if (!tienePermiso)
                {
                    await ShowAlertAsync("Permiso denegado", "Se necesita acceso a ubicación para enviar SOS");
                    return;
                }

                await _alertaService.SendSOSAsync(_alertaId);
                AlertaMensaje = "SOS enviado. Puedes apagar ubicación para conservar batería. Quédate en tu posición si es posible.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"EnviarSOS error: {ex.Message}");
            }
        }

        private async Task EstoyBien()
        {
            if (string.IsNullOrEmpty(_alertaId)) return;

            try
            {
                await _alertaService.RespondOkAsync(_alertaId);
                TieneAlertaActiva = false;
                AlertaMensaje = string.Empty;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"EstoyBien error: {ex.Message}");
            }
        }

        private async Task ResolverAlerta()
        {
            if (string.IsNullOrEmpty(_alertaId)) return;

            try
            {
                await _alertaService.ResolveAlertAsync(_alertaId);
                TieneAlertaActiva = false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ResolverAlerta error: {ex.Message}");
            }
        }
    }
}