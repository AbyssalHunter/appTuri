using pathFinder.Model;
using pathFinder.Services.Interfaces;
using System;
using System.Threading.Tasks;

namespace pathFinder.Services
{
    public class AlertaService : IAlertaService
    {
        private readonly IFirebaseService _firebase;
        private readonly IUbicacionService _ubicacion;
        private bool _isChecking;
        private string _currentAlertaId;

        public AlertaService(IFirebaseService firebase, IUbicacionService ubicacion)
        {
            _firebase = firebase;
            _ubicacion = ubicacion;
        }

        public async Task SendSOSAsync(string alertaId)
        {
            var location = await _ubicacion.GetCurrentLocationAsync();

            if (location.latitud != 0 && location.longitud != 0)
            {
                await _firebase.SendSOSLocationAsync(alertaId, location.latitud, location.longitud);
            }

            await StartPeriodicCheckAsync(alertaId);
        }

        public async Task RespondOkAsync(string alertaId)
        {
            var alerta = new Alertas
            {
                IdAlerta = alertaId,
                Estado = "Responded_OK",
                Timestamp = DateTime.UtcNow
            };
            await _firebase.UpdateAlertAsync(alerta);
        }

        public async Task ResolveAlertAsync(string alertaId)
        {
            StopPeriodicCheck();

            var alerta = new Alertas
            {
                IdAlerta = alertaId,
                Estado = "Resolved",
                Timestamp = DateTime.UtcNow
            };
            await _firebase.UpdateAlertAsync(alerta);
        }

        public async Task StartPeriodicCheckAsync(string alertaId)
        {
            _currentAlertaId = alertaId;
            _isChecking = true;

            while (_isChecking)
            {
                await Task.Delay(TimeSpan.FromMinutes(5));

                if (!_isChecking) break;

                var location = await _ubicacion.GetCurrentLocationAsync();
                if (location.latitud != 0 && location.longitud != 0)
                {
                    await _firebase.SendSOSLocationAsync(alertaId, location.latitud, location.longitud);
                }
            }
        }

        public void StopPeriodicCheck()
        {
            _isChecking = false;
            _currentAlertaId = null;
        }

        public void ListenForAlerts(string userId)
        {
            _firebase.ListenForAlerts(userId);
        }
    }
}