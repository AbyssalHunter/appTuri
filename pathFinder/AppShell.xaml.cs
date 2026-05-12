using pathFinder.UI.Admin;
using pathFinder.UI.Auth;
using pathFinder.UI.Cliente;
using pathFinder.Views.Cliente;

namespace pathFinder
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("registro", typeof(RegistroPage));
            Routing.RegisterRoute("cliente", typeof(ClienteDashboardPage));
            Routing.RegisterRoute("catalogo", typeof(CatalogoPage));
            Routing.RegisterRoute("mapa", typeof(MapaPage));
            Routing.RegisterRoute("agenda", typeof(AgendaPage));
            Routing.RegisterRoute("perfil", typeof(PerfilPage));
            Routing.RegisterRoute("admin", typeof(AdminPage));
            Routing.RegisterRoute("crearViaje", typeof(CrearViajePage));
            Routing.RegisterRoute("gestionarCheckpoints", typeof(GestionarCheckpointsPage));
        }
    }
}