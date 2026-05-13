using pathFinder.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace pathFinder.Services.Interfaces
{
    public interface IFirebaseService
    {
        Task<List<PaqueteTourism>> GetPaquetesAsync();
        Task<PaqueteTourism> GetPaqueteAsync(string id);
        Task AddPaqueteAsync(PaqueteTourism paquete);
        Task UpdatePaqueteAsync(PaqueteTourism paquete);
        Task DeletePaqueteAsync(string id);

        Task<List<GrupoTour>> GetGruposAsync();
        Task<GrupoTour> GetGrupoAsync(string id);
        Task AddGrupoAsync(GrupoTour grupo);
        Task UpdateGrupoAsync(GrupoTour grupo);
        Task UpdateCheckpointAsync(string grupoId, CheckpointStatus checkpoint);
        Task MarkAttendanceAsync(string grupoId, string checkpointId, string userId, bool present);

        Task SendAlertAsync(Alertas alerta);
        Task UpdateAlertAsync(Alertas alerta);
        Task<List<Alertas>> GetActiveAlertsForUserAsync(string userId);
        Task<List<Alertas>> GetActiveAlertsForGuideAsync(string guiaId);
        void ListenForAlerts(string userId);
        Task SendSOSLocationAsync(string alertaId, double latitud, double longitud);

        // User management
        Task<Model.Usuario> GetUsuarioAsync(string userId);
        Task CreateOrUpdateUsuarioAsync(Model.Usuario usuario);

        Action<Alertas> OnAlertReceived { get; set; }
        Action<Alertas> OnAlertUpdated { get; set; }
    }
}