using pathFinder.Services.Interfaces;
using System.Threading.Tasks;

namespace pathFinder.Services
{
    public class AuthService
    {
        private readonly IFirebaseService _firebaseService;

        public AuthService(IFirebaseService firebaseService)
        {
            _firebaseService = firebaseService;
        }

        public async Task<bool> LoginAsync(string correo, string password)
        {
            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(password))
                return false;

            var userId = correo.Replace("@", "_").Replace(".", "_");

            try
            {
                var user = await _firebaseService.GetUsuarioAsync(userId);
                if (user == null) return false;

                // Simple password check - in production use hashed passwords and proper auth provider
                if (user.Password != password) return false;

                Preferences.Set("UserEmail", correo);
                Preferences.Set("UserId", userId);
                Preferences.Set("UserRole", user.RoleNombre ?? "Cliente");

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"LoginAsync error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> RegisterAsync(string nombre, string apellidoPaterno, string apellidoMaterno, string correo, string password, string role)
        {
            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(password))
                return false;

            var userId = correo.Replace("@", "_").Replace(".", "_");

            try
            {
                var usuario = new Model.Usuario
                {
                    IdUsuario = userId,
                    Nombre = nombre,
                    ApellidoPaterno = apellidoPaterno,
                    ApellidoMaterno = apellidoMaterno,
                    CorreoElectronico = correo,
                    Password = password,
                    RoleNombre = role
                };

                await _firebaseService.CreateOrUpdateUsuarioAsync(usuario);

                Preferences.Set("UserId", userId);
                Preferences.Set("UserEmail", correo);
                Preferences.Set("UserRole", role);
                Preferences.Set("UserName", $"{nombre} {apellidoPaterno}");

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"RegisterAsync error: {ex.Message}");
                return false;
            }
        }

        public void Logout()
        {
            Preferences.Clear();
        }

        public bool IsLoggedIn()
        {
            return !string.IsNullOrEmpty(Preferences.Get("UserId", ""));
        }

        public string GetUserRole()
        {
            return Preferences.Get("UserRole", "Cliente");
        }
    }
}