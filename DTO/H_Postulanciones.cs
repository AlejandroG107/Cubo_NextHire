using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPICuboNextHire.DTO
{
    public class H_Postulanciones
    {
        public int ID_Postulaciones { get; set; }
        public int ID_Municipio { get; set; }
        public int ID_Habilidades { get; set; }
        public int ID_Postulante { get; set; }
        public int ID_Fecha { get; set; }
        public int ID_Plaza { get; set; }
        public int ID_Empresa { get; set; }
        public int ID_Estado { get; set; }
        public int Valor { get; set; }
    }
    
}