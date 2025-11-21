using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPICuboNextHire.DTO
{
    public class TiempoDTO
    {
        public int ID_Fecha { get; set; }
        public DateTime Fecha { get; set; }
        public int? Dia { get; set; }
        public string Nombre_Dia { get; set; }
        public int? Mes { get; set; }
        public string Nombre_Mes { get; set; }
        public int? Trimestre { get; set; }
        public int? Año { get; set; }
        public int? Semana { get; set; }
    }
}