using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPICuboNextHire.DTO
{
    public class PlazaDTO
    {
        public int ID_Plaza { get; set; }
        public string Codigo { get; set; }
        public decimal? Salario { get; set; }
        public string Descripcion { get; set; }
    }
}