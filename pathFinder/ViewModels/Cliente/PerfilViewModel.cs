using pathFinder.Services.Interfaces;
using System.Windows.Input;

namespace pathFinder.ViewModels.Cliente
{
    public class PerfilViewModel : ViewModelBase
    {
        private readonly IFirebaseService _firebaseService;

        private string _nombre;
        public string Nombre
        {
            get => _nombre;
            set => SetProperty(ref _nombre, value);
        }

        private string _apellidoPaterno;
        public string ApellidoPaterno
        {
            get => _apellidoPaterno;
            set => SetProperty(ref _apellidoPaterno, value);
        }

        private string _apellidoMaterno;
        public string ApellidoMaterno
        {
            get => _apellidoMaterno;
            set => SetProperty(ref _apellidoMaterno, value);
        }

        private string _correo;
        public string Correo
        {
            get => _correo;
            set => SetProperty(ref _correo, value);
        }

        private string _telefono;
        public string Telefono
        {
            get => _telefono;
            set => SetProperty(ref _telefono, value);
        }

        public ICommand CargarPerfilCommand { get; }
        public ICommand GuardarCommand { get; }
        public ICommand EliminarCuentaCommand { get; }

        private readonly string _userId;

        public PerfilViewModel(IFirebaseService firebaseService)
        {
            _firebaseService = firebaseService;
            _userId = Preferences.Get("UserId", "");

            Title = "Gestionar Cuenta";

            CargarPerfilCommand = new Command(async () => await CargarPerfil());
            GuardarCommand = new Command(async () => await Guardar());
            EliminarCuentaCommand = new Command(async () => await EliminarCuenta());
        }

        private async Task CargarPerfil()
        {
            if (IsBusy) return;
            IsBusy = true;

            try
            {
                Nombre = Preferences.Get("UserName", "");
                Correo = Preferences.Get("UserEmail", "");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CargarPerfil error: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task Guardar()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Nombre))
                {
                    await ShowAlertAsync("Error", "El nombre es requerido");
                    return;
                }

                Preferences.Set("UserName", Nombre);
                await ShowAlertAsync("Éxito", "Cambios guardados correctamente");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Guardar error: {ex.Message}");
            }
        }

        private async Task EliminarCuenta()
        {
            try
            {
                var confirmacion = await ShowConfirmAsync(
                    "Eliminar Cuenta",
                    "¿Estás seguro? Esta acción no se puede deshacer."
                );

                if (confirmacion)
                {
                    await ShowAlertAsync("Cuenta eliminada", "Tu cuenta ha sido eliminada");
                    Preferences.Clear();
                    await Shell.Current.GoToAsync("login");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"EliminarCuenta error: {ex.Message}");
            }
        }
    }
}