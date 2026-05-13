using pathFinder.Services;
using System.Windows.Input;

namespace pathFinder.ViewModels.Auth
{
    public class RegistroViewModel : ViewModelBase
    {
        private readonly AuthService _authService;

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

        private string _password;
        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        private string _confirmarPassword;
        public string ConfirmarPassword
        {
            get => _confirmarPassword;
            set => SetProperty(ref _confirmarPassword, value);
        }

        private bool _esCliente = true;
        public bool EsCliente
        {
            get => _esCliente;
            set => SetProperty(ref _esCliente, value);
        }

        private bool _esGuia;
        public bool EsGuia
        {
            get => _esGuia;
            set => SetProperty(ref _esGuia, value);
        }

        private string _errorMensaje;
        public string ErrorMensaje
        {
            get => _errorMensaje;
            set => SetProperty(ref _errorMensaje, value);
        }

        public ICommand RegistroCommand { get; }
        public ICommand IrLoginCommand { get; }

        public RegistroViewModel(AuthService authService)
        {
            _authService = authService;
            Title = "Crear Cuenta";

            RegistroCommand = new Command(async () => await Registro());
            IrLoginCommand = new Command(async () => await IrLogin());
        }

        private async Task Registro()
        {
            if (IsBusy) return;
            IsBusy = true;
            ErrorMensaje = string.Empty;

            try
            {
                if (string.IsNullOrWhiteSpace(Nombre) || string.IsNullOrWhiteSpace(Correo) || string.IsNullOrWhiteSpace(Password))
                {
                    ErrorMensaje = "Todos los campos son requeridos";
                    return;
                }

                if (Password != ConfirmarPassword)
                {
                    ErrorMensaje = "Las contraseñas no coinciden";
                    return;
                }

                var role = EsGuia ? "Guia" : "Cliente";

                var result = await _authService.RegisterAsync(
                    Nombre, ApellidoPaterno, ApellidoMaterno, Correo, Password, role);

                if (result)
                {
                    // Use absolute routes to reset navigation and go to the correct section
                    if (role == "Guia")
                        await Shell.Current.GoToAsync("//admin");
                    else
                        await Shell.Current.GoToAsync("//cliente");
                }
                else
                {
                    ErrorMensaje = "Error al registrar";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Registro error: {ex.Message}");
                ErrorMensaje = $"Error: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task IrLogin()
        {
            try
            {
                // Return to the login page using absolute route
                await Shell.Current.GoToAsync("//login");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"IrLogin error: {ex.Message}");
            }
        }
    }
}