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

            Preferences.Set("UserEmail", correo);
            Preferences.Set("UserId", correo.Replace("@", "_").Replace(".", "_"));

            return true;
        }

        public async Task<bool> RegisterAsync(string nombre, string apellidoPaterno, string apellidoMaterno, string correo, string password, string role)
        {
            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(password))
                return false;

            var userId = correo.Replace("@", "_").Replace(".", "_");

            Preferences.Set("UserId", userId);
            Preferences.Set("UserEmail", correo);
            Preferences.Set("UserRole", role);
            Preferences.Set("UserName", $"{nombre} {apellidoPaterno}");

            return true;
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