using pathFinder.Model;
using pathFinder.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace pathFinder.Services
{
    public class ViajeService : IViajeService
    {
        private readonly IFirebaseService _firebase;

        public ViajeService(IFirebaseService firebase)
        {
            _firebase = firebase;
        }

        public async Task<List<PaqueteTourism>> GetCatalogAsync()
        {
            try
            {
                return await _firebase.GetPaquetesAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetCatalogAsync error: {ex.Message}");
                return new List<PaqueteTourism>();
            }
        }

        public async Task<List<GrupoTour>> GetClientTripsAsync(string userId)
        {
            try
            {
                var allGroups = await _firebase.GetGruposAsync();
                if (allGroups == null || string.IsNullOrEmpty(userId))
                    return new List<GrupoTour>();
                
                return allGroups.Where(g => g.ParticipantesIds != null && g.ParticipantesIds.Contains(userId)).ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetClientTripsAsync error: {ex.Message}");
                return new List<GrupoTour>();
            }
        }

        public async Task<GrupoTour> GetActiveTripAsync(string userId)
        {
            try
            {
                var trips = await GetClientTripsAsync(userId);
                return trips.FirstOrDefault(t => t.Estado == "Active");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetActiveTripAsync error: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> JoinTripAsync(string userId, string grupoId)
        {
            try
            {
                var grupo = await _firebase.GetGrupoAsync(grupoId);
                if (grupo == null || grupo.Estado == "Completed")
                    return false;

                if (grupo.ParticipantesIds == null)
                    grupo.ParticipantesIds = new List<string>();

                if (!grupo.ParticipantesIds.Contains(userId))
                {
                    grupo.ParticipantesIds.Add(userId);
                    await _firebase.UpdateGrupoAsync(grupo);
                }
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"JoinTripAsync error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> LeaveTripAsync(string userId, string grupoId)
        {
            var grupo = await _firebase.GetGrupoAsync(grupoId);
            if (grupo == null)
                return false;

            grupo.ParticipantesIds.Remove(userId);
            await _firebase.UpdateGrupoAsync(grupo);
            return true;
        }

        public async Task<List<GrupoTour>> GetGuideTripsAsync(string guiaId)
        {
            var allGroups = await _firebase.GetGruposAsync();
            return allGroups.Where(g => g.GuiaId == guiaId).ToList();
        }

        public async Task CreateTripAsync(GrupoTour grupo)
        {
            grupo.IdTourGroup = Guid.NewGuid().ToString();
            grupo.Estado = "Planned";
            grupo.Checkpoints = new List<CheckpointStatus>();
            await _firebase.AddGrupoAsync(grupo);
        }

        public async Task AdvanceCheckpointAsync(string grupoId, string checkpointId)
        {
            var grupo = await _firebase.GetGrupoAsync(grupoId);
            if (grupo == null) return;

            var checkpoint = grupo.Checkpoints.FirstOrDefault(c => c.IdCheckpoint == checkpointId);
            if (checkpoint != null)
            {
                checkpoint.Completado = true;
                await _firebase.UpdateCheckpointAsync(grupoId, checkpoint);
            }
        }

        public async Task<CheckpointStatus> GetCurrentCheckpointAsync(string grupoId)
        {
            var grupo = await _firebase.GetGrupoAsync(grupoId);
            return grupo?.Checkpoints.FirstOrDefault(c => !c.Completado);
        }

        public async Task ReportMissingParticipantAsync(string grupoId, string checkpointId, string userId, string guiaId)
        {
            var alerta = new Alertas
            {
                IdAlerta = Guid.NewGuid().ToString(),
                IdGrupoTour = grupoId,
                IdUsuario = userId,
                IdGuia = guiaId,
                Mensaje = "Se reporta participante ausente en el checkpoint",
                Tipo = "Distress",
                Estado = "Pending",
                Timestamp = DateTime.UtcNow
            };

            await _firebase.SendAlertAsync(alerta);
        }
        public async Task MarkAttendanceAsync(string grupoId, string checkpointId, string userId, bool present)
        {
            await _firebase.MarkAttendanceAsync(grupoId, checkpointId, userId, present);
        }
    }
}