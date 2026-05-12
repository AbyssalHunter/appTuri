using System;
using System.Collections.Generic;

namespace pathFinder.Model
{
    public class PaqueteTourism
    {
        public string IdPaquete { get; set; }
        public string NombrePaquete { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int DuracionDias { get; set; }
        public string Itinerario { get; set; }
        public string ImagenUrl { get; set; }
        public List<string> Checkpoints { get; set; }
        public DateTime FechaDisponible { get; set; }
    }
}