using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebAPICuboNextHire.Models
{
    public class Dimension_Estado
    {
        [Key]
        public int ID_Estado { get; set; }
        public string Descripcion { get; set; }

        public virtual ICollection<Hechos_Postulaciones> Hechos_Postulaciones { get; set; }
    }

}