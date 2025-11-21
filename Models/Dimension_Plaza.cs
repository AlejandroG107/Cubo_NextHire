using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebAPICuboNextHire.Models
{
    public class Dimension_Plaza
    {
        [Key]
        public int ID_Plaza { get; set; }
        public string Codigo { get; set; }
        public decimal Salario { get; set; }
        public string Descripcion { get; set; }

        public virtual ICollection<Hechos_Postulaciones> Hechos_Postulaciones { get; set; }
    }
}