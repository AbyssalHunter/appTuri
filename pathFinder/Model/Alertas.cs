using System;

namespace pathFinder.Model
{
    public class Alertas
    {
        public string IdAlerta { get; set; }
        public string IdGrupoTour { get; set; }
        public string IdUsuario { get; set; }
        public string IdGuia { get; set; }
        public string Mensaje { get; set; }
        public string Tipo { get; set; }
        public string Estado { get; set; }
        public DateTime Timestamp { get; set; }
        public double? LatitudRespuesta { get; set; }
        public double? LongitudRespuesta { get; set; }
    }
}