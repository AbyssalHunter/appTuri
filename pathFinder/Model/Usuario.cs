using System;

namespace pathFinder.Model
{
    public class Usuario
    {
        public string IdUsuario { get; set; }
        public string Nombre { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public string CorreoElectronico { get; set; }
        // NOTE: Storing plain passwords is insecure. This is only for demo/local testing.
        public string Password { get; set; }
        public string Telefono { get; set; }
        public string RoleId { get; set; }
        public string RoleNombre { get; set; }
        public double? UltimaLatitud { get; set; }
        public double? UltimaLongitud { get; set; }
        public DateTime? UltimaActualizacion { get; set; }
    }

    public class Role
    {
        public string IdRole { get; set; }
        public string NombreRole { get; set; }
    }
}