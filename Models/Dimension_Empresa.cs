using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web;

namespace WebAPICuboNextHire.Models
{
    public class Dimension_Empresa 
    {
        [Key]
        public int ID_Empresa { get; set; }
        public string Codigo { get; set; }
        public string Nombre_Empresa { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }

        // Relación con hechos
        public virtual ICollection<Hechos_Postulaciones> Hechos_Postulaciones { get; set; }
    }
}