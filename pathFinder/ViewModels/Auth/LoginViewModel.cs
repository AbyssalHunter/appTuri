using pathFinder.Services;
using System.Windows.Input;

namespace pathFinder.ViewModels.Auth
{
    public class LoginViewModel : ViewModelBase
    {
        private readonly AuthService _authService;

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

        private string _errorMensaje;
        public string ErrorMensaje
        {
            get => _errorMensaje;
            set => SetProperty(ref _errorMensaje, value);
        }

        public ICommand LoginCommand { get; }
        public ICommand IrRegistroCommand { get; }

        public LoginViewModel(AuthService authService)
        {
            _authService = authService;
            Title = "Iniciar Sesión";

            LoginCommand = new Command(async () => await Login());
            IrRegistroCommand = new Command(async () => await IrRegistro());
        }

        private async Task Login()
        {
            if (IsBusy) return;
            IsBusy = true;
            ErrorMensaje = string.Empty;

            var result = await _authService.LoginAsync(Correo, Password);

            if (result)
            {
                var role = _authService.GetUserRole();
                if (role == "Guia")
                    await Shell.Current.GoToAsync("//admin");
                else
                    await Shell.Current.GoToAsync("//cliente");
            }
            else
            {
                ErrorMensaje = "Credenciales inválidas";
            }

            IsBusy = false;
        }

        private async Task IrRegistro()
        {
            await Shell.Current.GoToAsync("registro");
        }
    }
}