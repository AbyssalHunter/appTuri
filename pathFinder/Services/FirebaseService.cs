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
        private static bool _initialized = false;

        public FirebaseService()
        {
            try
            {
                if (!_initialized)
                {
                    _db = FirestoreDb.Create(ProjectId);
                    _initialized = true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Firebase initialization error: {ex.Message}");
                // Initialize with null - will handle in methods
                _db = null;
            }
        }

        private void EnsureInitialized()
        {
            if (_db == null)
            {
                try
                {
                    _db = FirestoreDb.Create(ProjectId);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Firebase initialization failed: {ex.Message}");
                    throw;
                }
            }
        }

        public async Task<List<PaqueteTourism>> GetPaquetesAsync()
        {
            try
            {
                EnsureInitialized();
                if (_db == null) return new List<PaqueteTourism>();
                
                QuerySnapshot snapshot = await _db.Collection("Paquetes").GetSnapshotAsync();
                return snapshot.Documents.Select(d => d.ConvertTo<PaqueteTourism>()).ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetPaquetesAsync error: {ex.Message}");
                return new List<PaqueteTourism>();
            }
        }

        public async Task<PaqueteTourism> GetPaqueteAsync(string id)
        {
            try
            {
                EnsureInitialized();
                if (_db == null) return null;
                DocumentSnapshot snapshot = await _db.Collection("Paquetes").Document(id).GetSnapshotAsync();
                return snapshot.Exists ? snapshot.ConvertTo<PaqueteTourism>() : null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetPaqueteAsync error: {ex.Message}");
                return null;
            }
        }

        public async Task AddPaqueteAsync(PaqueteTourism paquete)
        {
            try
            {
                EnsureInitialized();
                if (_db == null) return;
                await _db.Collection("Paquetes").Document(paquete.IdPaquete).SetAsync(paquete);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AddPaqueteAsync error: {ex.Message}");
            }
        }

        public async Task UpdatePaqueteAsync(PaqueteTourism paquete)
        {
            try
            {
                EnsureInitialized();
                if (_db == null) return;
                await _db.Collection("Paquetes").Document(paquete.IdPaquete).SetAsync(paquete, SetOptions.MergeAll);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"UpdatePaqueteAsync error: {ex.Message}");
            }
        }

        public async Task DeletePaqueteAsync(string id)
        {
            await _db.Collection("Paquetes").Document(id).DeleteAsync();
        }

        public async Task<List<GrupoTour>> GetGruposAsync()
        {
            try
            {
                EnsureInitialized();
                if (_db == null) return new List<GrupoTour>();
                QuerySnapshot snapshot = await _db.Collection("Grupos").GetSnapshotAsync();
                return snapshot.Documents.Select(d => d.ConvertTo<GrupoTour>()).ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetGruposAsync error: {ex.Message}");
                return new List<GrupoTour>();
            }
        }

        public async Task<GrupoTour> GetGrupoAsync(string id)
        {
            try
            {
                EnsureInitialized();
                if (_db == null) return null;
                DocumentSnapshot snapshot = await _db.Collection("Grupos").Document(id).GetSnapshotAsync();
                return snapshot.Exists ? snapshot.ConvertTo<GrupoTour>() : null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetGrupoAsync error: {ex.Message}");
                return null;
            }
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

        // User management
        public async Task<Usuario> GetUsuarioAsync(string userId)
        {
            try
            {
                EnsureInitialized();
                if (_db == null) return null;
                DocumentSnapshot snapshot = await _db.Collection("Usuarios").Document(userId).GetSnapshotAsync();
                return snapshot.Exists ? snapshot.ConvertTo<Usuario>() : null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetUsuarioAsync error: {ex.Message}");
                return null;
            }
        }

        public async Task CreateOrUpdateUsuarioAsync(Usuario usuario)
        {
            try
            {
                EnsureInitialized();
                if (_db == null) return;
                await _db.Collection("Usuarios").Document(usuario.IdUsuario).SetAsync(usuario, SetOptions.MergeAll);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CreateOrUpdateUsuarioAsync error: {ex.Message}");
            }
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