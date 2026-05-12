using pathFinder.Model;
using pathFinder.Services.Interfaces;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace pathFinder.ViewModels.Admin
{
    public class CrearViajeViewModel : ViewModelBase
    {
        private readonly IViajeService _viajeService;
        private readonly IFirebaseService _firebaseService;

        private string _nombrePaquete;
        public string NombrePaquete
        {
            get => _nombrePaquete;
            set => SetProperty(ref _nombrePaquete, value);
        }

        private string _descripcion;
        public string Descripcion
        {
            get => _descripcion;
            set => SetProperty(ref _descripcion, value);
        }

        private decimal _precio;
        public decimal Precio
        {
            get => _precio;
            set => SetProperty(ref _precio, value);
        }

        private int _duracionDias;
        public int DuracionDias
        {
            get => _duracionDias;
            set => SetProperty(ref _duracionDias, value);
        }

        private string _itinerario;
        public string Itinerario
        {
            get => _itinerario;
            set => SetProperty(ref _itinerario, value);
        }

        private DateTime _fechaInicio = DateTime.Now.AddDays(7);
        public DateTime FechaInicio
        {
            get => _fechaInicio;
            set => SetProperty(ref _fechaInicio, value);
        }

        public ObservableCollection<CheckpointInput> Checkpoints { get; set; }

        public ICommand AgregarCheckpointCommand { get; }
        public ICommand QuitarCheckpointCommand { get; }
        public ICommand CrearViajeCommand { get; }

        public CrearViajeViewModel(IViajeService viajeService, IFirebaseService firebaseService)
        {
            _viajeService = viajeService;
            _firebaseService = firebaseService;

            Title = "Crear Nuevo Viaje";
            Checkpoints = new ObservableCollection<CheckpointInput>();

            AgregarCheckpointCommand = new Command(() => AgregarCheckpoint());
            QuitarCheckpointCommand = new Command<CheckpointInput>((cp) => QuitarCheckpoint(cp));
            CrearViajeCommand = new Command(async () => await CrearViaje());
        }

        private void AgregarCheckpoint()
        {
            Checkpoints.Add(new CheckpointInput
            {
                Id = Guid.NewGuid().ToString(),
                Nombre = $"Checkpoint {Checkpoints.Count + 1}"
            });
        }

        private void QuitarCheckpoint(CheckpointInput checkpoint)
        {
            if (checkpoint != null)
                Checkpoints.Remove(checkpoint);
        }

        private async Task CrearViaje()
        {
            if (IsBusy) return;

            if (string.IsNullOrWhiteSpace(NombrePaquete))
            {
                await ShowAlertAsync("Error", "El nombre del paquete es requerido");
                return;
            }

            IsBusy = true;

            var paquete = new PaqueteTourism
            {
                IdPaquete = Guid.NewGuid().ToString(),
                NombrePaquete = NombrePaquete,
                Descripcion = Descripcion,
                Precio = Precio,
                DuracionDias = DuracionDias,
                Itinerario = Itinerario,
                FechaDisponible = FechaInicio,
                Checkpoints = new List<string>()
            };

            await _firebaseService.AddPaqueteAsync(paquete);

            var grupo = new GrupoTour
            {
                IdPaquete = paquete.IdPaquete,
                GuiaId = Preferences.Get("UserId", ""),
                ParticipantesIds = new List<string>(),
                Checkpoints = new List<CheckpointStatus>(),
                Estado = "Planned",
                FechaInicio = FechaInicio
            };

            foreach (var cp in Checkpoints)
            {
                grupo.Checkpoints.Add(new CheckpointStatus
                {
                    IdCheckpoint = cp.Id,
                    Nombre = cp.Nombre,
                    Latitud = cp.Latitud,
                    Longitud = cp.Longitud,
                    Asistencia = new Dictionary<string, bool>(),
                    Completado = false
                });
            }

            await _viajeService.CreateTripAsync(grupo);

            await ShowAlertAsync("Éxito", "Viaje creado correctamente");
            await Shell.Current.GoToAsync("..");

            IsBusy = false;
        }
    }

    public class CheckpointInput
    {
        public string Id { get; set; }
        public string Nombre { get; set; }
        public double Latitud { get; set; }
        public double Longitud { get; set; }
    }
}