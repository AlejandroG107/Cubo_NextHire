using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPICuboNextHire.DTO
{
    public class PostulanteDTO
    {
        public int ID_Postulante { get; set; }
        public string Cedula { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Sexo { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
        public DateTime? Fecha_Nacimiento { get; set; }
        public string Direccion { get; set; }
        public string Experiencia_Laboral { get; set; }
    }
}