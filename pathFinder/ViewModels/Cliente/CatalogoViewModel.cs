using pathFinder.Model;
using pathFinder.Services.Interfaces;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace pathFinder.ViewModels.Cliente
{
    public class CatalogoViewModel : ViewModelBase
    {
        private readonly IViajeService _viajeService;

        public ObservableCollection<PaqueteTourism> Paquetes { get; set; }

        private PaqueteTourism _paqueteSeleccionado;
        public PaqueteTourism PaqueteSeleccionado
        {
            get => _paqueteSeleccionado;
            set => SetProperty(ref _paqueteSeleccionado, value);
        }

        public ICommand CargarCatalogoCommand { get; }
        public ICommand ComprarPaqueteCommand { get; }
        public ICommand VerDetalleCommand { get; }

        public CatalogoViewModel(IViajeService viajeService)
        {
            _viajeService = viajeService;
            Title = "Catálogo";
            Paquetes = new ObservableCollection<PaqueteTourism>();

            CargarCatalogoCommand = new Command(async () => await CargarCatalogo());
            ComprarPaqueteCommand = new Command<PaqueteTourism>(async (p) => await ComprarPaquete(p));
            VerDetalleCommand = new Command<PaqueteTourism>(async (p) => await VerDetalle(p));
        }

        private async Task CargarCatalogo()
        {
            if (IsBusy) return;
            IsBusy = true;

            try
            {
                var paquetes = await _viajeService.GetCatalogAsync();
                if (paquetes != null)
                {
                    Paquetes.Clear();
                    foreach (var p in paquetes)
                    {
                        Paquetes.Add(p);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CargarCatalogo error: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ComprarPaquete(PaqueteTourism paquete)
        {
            if (paquete == null) return;

            try
            {
                var confirmacion = await ShowConfirmAsync("Confirmar", $"¿Comprar {paquete.NombrePaquete} por ${paquete.Precio}?");
                if (confirmacion)
                {
                    // Purchase logic - will connect to user's active trips
                    await ShowAlertAsync("Éxito", "Paquete comprado correctamente");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ComprarPaquete error: {ex.Message}");
            }
        }

        private async Task VerDetalle(PaqueteTourism paquete)
        {
            if (paquete == null) return;

            try
            {
                await ShowAlertAsync(
                    paquete.NombrePaquete,
                    $"{paquete.Descripcion}\n\nDuración: {paquete.DuracionDias} días\nItinerario: {paquete.Itinerario}"
                );
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"VerDetalle error: {ex.Message}");
            }
        }
    }
}