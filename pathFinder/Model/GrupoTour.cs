using System;
using System.Collections.Generic;

namespace pathFinder.Model
{
    public class GrupoTour
    {
        public string IdTourGroup { get; set; }
        public string IdPaquete { get; set; }
        public string GuiaId { get; set; }
        public List<string> ParticipantesIds { get; set; }
        public List<CheckpointStatus> Checkpoints { get; set; }
        public string Estado { get; set; }
        public DateTime FechaInicio { get; set; }
    }

    public class CheckpointStatus
    {
        public string IdCheckpoint { get; set; }
        public string Nombre { get; set; }
        public double Latitud { get; set; }
        public double Longitud { get; set; }
        public Dictionary<string, bool> Asistencia { get; set; }
        public bool Completado { get; set; }
    }
}