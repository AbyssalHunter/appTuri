using Google.Cloud.Firestore;
using pathFinder.Model;
using pathFinder.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace pathFinder.Services
{
    public class FirebaseService : IFirebaseService
    {
        private FirestoreDb _db;
        private const string ProjectId = "com.pasaplan.myapp";

        public FirebaseService()
        {
            _db = FirestoreDb.Create(ProjectId);
        }

        public async Task<List<PaqueteTourism>> GetPaquetesAsync()
        {
            QuerySnapshot snapshot = await _db.Collection("Paquetes").GetSnapshotAsync();
            return snapshot.Documents.Select(d => d.ConvertTo<PaqueteTourism>()).ToList();
        }

        public async Task<PaqueteTourism> GetPaqueteAsync(string id)
        {
            DocumentSnapshot snapshot = await _db.Collection("Paquetes").Document(id).GetSnapshotAsync();
            return snapshot.Exists ? snapshot.ConvertTo<PaqueteTourism>() : null;
        }

        public async Task AddPaqueteAsync(PaqueteTourism paquete)
        {
            await _db.Collection("Paquetes").Document(paquete.IdPaquete).SetAsync(paquete);
        }

        public async Task UpdatePaqueteAsync(PaqueteTourism paquete)
        {
            await _db.Collection("Paquetes").Document(paquete.IdPaquete).SetAsync(paquete, SetOptions.MergeAll);
        }

        public async Task DeletePaqueteAsync(string id)
        {
            await _db.Collection("Paquetes").Document(id).DeleteAsync();
        }

        public async Task<List<GrupoTour>> GetGruposAsync()
        {
            QuerySnapshot snapshot = await _db.Collection("Grupos").GetSnapshotAsync();
            return snapshot.Documents.Select(d => d.ConvertTo<GrupoTour>()).ToList();
        }

        public async Task<GrupoTour> GetGrupoAsync(string id)
        {
            DocumentSnapshot snapshot = await _db.Collection("Grupos").Document(id).GetSnapshotAsync();
            return snapshot.Exists ? snapshot.ConvertTo<GrupoTour>() : null;
        }

        public async Task AddGrupoAsync(GrupoTour grupo)
        {
            await _db.Collection("Grupos").Document(grupo.IdTourGroup).SetAsync(grupo);
        }

        public async Task UpdateGrupoAsync(GrupoTour grupo)
        {
            await _db.Collection("Grupos").Document(grupo.IdTourGroup).SetAsync(grupo, SetOptions.MergeAll);
        }

        public async Task UpdateCheckpointAsync(string grupoId, CheckpointStatus checkpoint)
        {
            DocumentReference docRef = _db.Collection("Grupos").Document(grupoId);
            await _db.RunTransactionAsync(async transaction =>
            {
                DocumentSnapshot snapshot = await transaction.GetSnapshotAsync(docRef);
                GrupoTour grupo = snapshot.ConvertTo<GrupoTour>();

                var existing = grupo.Checkpoints.FirstOrDefault(c => c.IdCheckpoint == checkpoint.IdCheckpoint);
                if (existing != null)
                {
                    grupo.Checkpoints.Remove(existing);
                }
                grupo.Checkpoints.Add(checkpoint);

                transaction.Set(docRef, grupo, SetOptions.MergeAll);
            });
        }

        public async Task MarkAttendanceAsync(string grupoId, string checkpointId, string userId, bool present)
        {
            DocumentReference docRef = _db.Collection("Grupos").Document(grupoId);
            await _db.RunTransactionAsync(async transaction =>
            {
                DocumentSnapshot snapshot = await transaction.GetSnapshotAsync(docRef);
                GrupoTour grupo = snapshot.ConvertTo<GrupoTour>();

                var checkpoint = grupo.Checkpoints.FirstOrDefault(c => c.IdCheckpoint == checkpointId);
                if (checkpoint != null)
                {
                    checkpoint.Asistencia[userId] = present;
                }

                transaction.Set(docRef, grupo, SetOptions.MergeAll);
            });
        }

        public async Task SendAlertAsync(Alertas alerta)
        {
            await _db.Collection("Alertas").Document(alerta.IdAlerta).SetAsync(alerta);
        }

        public async Task UpdateAlertAsync(Alertas alerta)
        {
            await _db.Collection("Alertas").Document(alerta.IdAlerta).SetAsync(alerta, SetOptions.MergeAll);
        }

        public async Task<List<Alertas>> GetActiveAlertsForUserAsync(string userId)
        {
            QuerySnapshot snapshot = await _db.Collection("Alertas")
                .WhereEqualTo("IdUsuario", userId)
                .WhereIn("Estado", new[] { "Pending", "SOS_Triggered" })
                .GetSnapshotAsync();

            return snapshot.Documents.Select(d => d.ConvertTo<Alertas>()).ToList();
        }

        public async Task<List<Alertas>> GetActiveAlertsForGuideAsync(string guiaId)
        {
            QuerySnapshot snapshot = await _db.Collection("Alertas")
                .WhereEqualTo("IdGuia", guiaId)
                .WhereIn("Estado", new[] { "Pending", "SOS_Triggered" })
                .GetSnapshotAsync();

            return snapshot.Documents.Select(d => d.ConvertTo<Alertas>()).ToList();
        }

        public Action<Alertas> OnAlertReceived { get; set; }
        public Action<Alertas> OnAlertUpdated { get; set; }

        public void ListenForAlerts(string userId)
        {
            _db.Collection("Alertas")
                .WhereEqualTo("IdUsuario", userId)
                .Listen(snapshot =>
                {
                    foreach (var change in snapshot.Changes)
                    {
                        if (change.ChangeType == DocumentChange.Type.Added)
                        {
                            OnAlertReceived?.Invoke(change.Document.ConvertTo<Alertas>());
                        }
                        else if (change.ChangeType == DocumentChange.Type.Modified)
                        {
                            OnAlertUpdated?.Invoke(change.Document.ConvertTo<Alertas>());
                        }
                    }
                });
        }

        public async Task SendSOSLocationAsync(string alertaId, double latitud, double longitud)
        {
            DocumentReference docRef = _db.Collection("Alertas").Document(alertaId);
            await docRef.UpdateAsync(new Dictionary<string, object>
            {
                { "LatitudRespuesta", latitud },
                { "LongitudRespuesta", longitud },
                { "Estado", "SOS_Triggered" },
                { "Timestamp", Timestamp.GetCurrentTimestamp() }
            });
        }
    }
}