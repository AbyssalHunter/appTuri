using pathFinder.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace pathFinder.Services.Interfaces
{
    public interface IViajeService
    {
        Task<List<PaqueteTourism>> GetCatalogAsync();
        Task<List<GrupoTour>> GetClientTripsAsync(string userId);
        Task<GrupoTour> GetActiveTripAsync(string userId);
        Task<bool> JoinTripAsync(string userId, string grupoId);
        Task<bool> LeaveTripAsync(string userId, string grupoId);
        Task<List<GrupoTour>> GetGuideTripsAsync(string guiaId);
        Task CreateTripAsync(GrupoTour grupo);
        Task AdvanceCheckpointAsync(string grupoId, string checkpointId);
        Task<CheckpointStatus> GetCurrentCheckpointAsync(string grupoId);
        Task ReportMissingParticipantAsync(string grupoId, string checkpointId, string userId, string guiaId);

        Task MarkAttendanceAsync(string grupoId, string checkpointId, string userId, bool present);
    }
}