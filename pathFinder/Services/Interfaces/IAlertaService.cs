using pathFinder.Model;
using System.Threading.Tasks;

namespace pathFinder.Services.Interfaces
{
    public interface IAlertaService
    {
        Task SendSOSAsync(string alertaId);
        Task RespondOkAsync(string alertaId);
        Task ResolveAlertAsync(string alertaId);
        Task StartPeriodicCheckAsync(string alertaId);
        void StopPeriodicCheck();
        void ListenForAlerts(string userId);
    }
}