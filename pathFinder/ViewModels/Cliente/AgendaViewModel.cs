using pathFinder.Model;
using pathFinder.Services.Interfaces;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace pathFinder.ViewModels.Cliente
{
    public class AgendaViewModel : ViewModelBase
    {
        private readonly IViajeService _viajeService;
        private readonly string _userId;

        public ObservableCollection<GrupoTour> Viajes { get; set; }

        public ICommand CargarAgendaCommand { get; }
        public ICommand AbandonarViajeCommand { get; }

        public AgendaViewModel(IViajeService viajeService)
        {
            _viajeService = viajeService;
            _userId = Preferences.Get("UserId", "");

            Title = "Mi Agenda";
            Viajes = new ObservableCollection<GrupoTour>();

            CargarAgendaCommand = new Command(async () => await CargarAgenda());
            AbandonarViajeCommand = new Command<GrupoTour>(async (v) => await AbandonarViaje(v));
        }

        private async Task CargarAgenda()
        {
            if (IsBusy) return;
            IsBusy = true;

            try
            {
                var viajes = await _viajeService.GetClientTripsAsync(_userId);
                if (viajes != null)
                {
                    Viajes.Clear();
                    foreach (var v in viajes)
                    {
                        Viajes.Add(v);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CargarAgenda error: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task AbandonarViaje(GrupoTour viaje)
        {
            if (viaje == null) return;

            try
            {
                var confirmacion = await ShowConfirmAsync("Abandonar", $"¿Salir de {viaje.IdTourGroup}?");
                if (confirmacion)
                {
                    var result = await _viajeService.LeaveTripAsync(_userId, viaje.IdTourGroup);
                    if (result)
                    {
                        Viajes.Remove(viaje);
                        await ShowAlertAsync("Éxito", "Has abandonado el viaje");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AbandonarViaje error: {ex.Message}");
            }
        }
    }
}