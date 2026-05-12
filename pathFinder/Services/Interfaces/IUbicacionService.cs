using System.Threading.Tasks;

namespace pathFinder.Services.Interfaces
{
    public interface IUbicacionService
    {
        Task<(double latitud, double longitud)> GetCurrentLocationAsync();
        Task<bool> RequestLocationPermissionAsync();
        bool IsLocationEnabled();
        void StopLocationUpdates();
    }
}