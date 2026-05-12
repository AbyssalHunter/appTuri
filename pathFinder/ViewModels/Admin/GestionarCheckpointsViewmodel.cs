using pathFinder.Model;
using pathFinder.Services.Interfaces;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace pathFinder.ViewModels.Admin
{
    public class GestionarCheckpointsViewModel : ViewModelBase
    {
        private readonly IViajeService _viajeService;
        private readonly IAlertaService _alertaService;

        private string _grupoId;

        public ObservableCollection<CheckpointStatus> Checkpoints { get; set; }
        public ObservableCollection<ParticipanteCheckpoint> Participantes { get; set; }

        private CheckpointStatus _checkpointSeleccionado;
        public CheckpointStatus CheckpointSeleccionado
        {
            get => _checkpointSeleccionado;
            set
            {
                SetProperty(ref _checkpointSeleccionado, value);
                if (value != null)
                    CargarParticipantes(value);
            }
        }

        public ICommand CargarCheckpointsCommand { get; }
        public ICommand AvanzarCheckpointCommand { get; }
        public ICommand MarcarAsistenciaCommand { get; }
        public ICommand ReportarAtrasoCommand { get; }

        public GestionarCheckpointsViewModel(IViajeService viajeService, IAlertaService alertaService)
        {
            _viajeService = viajeService;
            _alertaService = alertaService;

            Title = "Gestionar Checkpoints";
            Checkpoints = new ObservableCollection<CheckpointStatus>();
            Participantes = new ObservableCollection<ParticipanteCheckpoint>();

            CargarCheckpointsCommand = new Command<string>(async (id) => await CargarCheckpoints(id));
            AvanzarCheckpointCommand = new Command(async () => await AvanzarCheckpoint());
            MarcarAsistenciaCommand = new Command<ParticipanteCheckpoint>(async (p) => await MarcarAsistencia(p));
            ReportarAtrasoCommand = new Command<ParticipanteCheckpoint>(async (p) => await ReportarAtraso(p));
        }

        private async Task CargarCheckpoints(string grupoId)
        {
            if (IsBusy || string.IsNullOrEmpty(grupoId)) return;
            IsBusy = true;

            _grupoId = grupoId;
            var grupo = await _viajeService.GetActiveTripAsync(Preferences.Get("UserId", ""));

            if (grupo != null)
            {
                Checkpoints.Clear();
                foreach (var cp in grupo.Checkpoints.OrderBy(c => c.Nombre))
                {
                    Checkpoints.Add(cp);
                }
            }

            IsBusy = false;
        }

        private void CargarParticipantes(CheckpointStatus checkpoint)
        {
            Participantes.Clear();
            foreach (var asistencia in checkpoint.Asistencia)
            {
                Participantes.Add(new ParticipanteCheckpoint
                {
                    UsuarioId = asistencia.Key,
                    EstaPresente = asistencia.Value
                });
            }
        }

        private async Task AvanzarCheckpoint()
        {
            if (CheckpointSeleccionado == null) return;

            var confirmacion = await ShowConfirmAsync("Avanzar", $"¿Marcar {CheckpointSeleccionado.Nombre} como completado?");
            if (confirmacion)
            {
                await _viajeService.AdvanceCheckpointAsync(_grupoId, CheckpointSeleccionado.IdCheckpoint);
                CheckpointSeleccionado.Completado = true;

                var siguiente = Checkpoints.FirstOrDefault(c => !c.Completado);
                if (siguiente != null)
                    CheckpointSeleccionado = siguiente;
            }
        }

        private async Task MarcarAsistencia(ParticipanteCheckpoint participante)
        {
            if (participante == null) return;
            participante.EstaPresente = true;

            await _viajeService.MarkAttendanceAsync(
                _grupoId,
                CheckpointSeleccionado.IdCheckpoint,
                participante.UsuarioId,
                true
            );
        }

        private async Task ReportarAtraso(ParticipanteCheckpoint participante)
        {
            if (participante == null || participante.EstaPresente) return;

            var confirmacion = await ShowConfirmAsync(
                "Reportar atraso",
                $"¿Reportar a {participante.UsuarioId} como ausente?"
            );

            if (confirmacion)
            {
                await _viajeService.ReportMissingParticipantAsync(
                    _grupoId,
                    CheckpointSeleccionado.IdCheckpoint,
                    participante.UsuarioId,
                    Preferences.Get("UserId", "")
                );

                await ShowAlertAsync("Reportado", "Se ha enviado una alerta al participante");
            }
        }
    }

    public class ParticipanteCheckpoint
    {
        public string UsuarioId { get; set; }
        public bool EstaPresente { get; set; }
    }
}