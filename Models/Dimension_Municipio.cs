using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebAPICuboNextHire.Models
{
    public class Dimension_Municipio
    {
        [Key]
        public int ID_Municipio { get; set; }
        public string Codigo { get; set; }
        public string Nombre_Municipio { get; set; }

        public virtual ICollection<Hechos_Postulaciones> Hechos_Postulaciones { get; set; }
    }
}