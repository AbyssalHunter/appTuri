using System;

namespace pathFinder.Model
{
    public class SOS
    {
        public string IdSOS { get; set; }
        public string IdUsuario { get; set; }
        public string IdGrupoTour { get; set; }
        public string IdCheckpoint { get; set; }
        public double Latitud { get; set; }
        public double Longitud { get; set; }
        public DateTime Timestamp { get; set; }
        public string Estado { get; set; }
        public string GuiaId { get; set; }
    }
}