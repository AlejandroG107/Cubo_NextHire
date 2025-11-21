using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPICuboNextHire.DTO
{
    public class EmpresaDTO 
    {
        public int ID_Empresa { get; set; }
        public string Codigo { get; set; }
        public string Nombre_Empresa { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
    }
}