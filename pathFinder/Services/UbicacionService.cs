using pathFinder.Services.Interfaces;
using System.Threading.Tasks;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;

namespace pathFinder.Services
{
    public class UbicacionService : IUbicacionService
    {
        public async Task<(double latitud, double longitud)> GetCurrentLocationAsync()
        {
            try
            {
                var location = await Geolocation.GetLastKnownLocationAsync();

                if (location == null)
                {
                    location = await Geolocation.GetLocationAsync(new GeolocationRequest
                    {
                        DesiredAccuracy = GeolocationAccuracy.High,
                        Timeout = TimeSpan.FromSeconds(10)
                    });
                }

                if (location == null)
                    return (0, 0);

                return (location.Latitude, location.Longitude);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetCurrentLocationAsync error: {ex.Message}");
                return (0, 0);
            }
        }

        public async Task<bool> RequestLocationPermissionAsync()
        {
            try
            {
                var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
                return status == PermissionStatus.Granted;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"RequestLocationPermissionAsync error: {ex.Message}");
                return false;
            }
        }

        public bool IsLocationEnabled()
        {
            try
            {
                return Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>().Result == PermissionStatus.Granted;
            }
            catch
            {
                return false;
            }
        }

        public void StopLocationUpdates()
        {
            // No se busca detener, porque en si se detiene automáticamente después de obtener la ubicación al mandar un SOS.
        }
    }
}