using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebAPICuboNextHire.DTO;
using WebAPICuboNextHire.Models;

namespace WebAPICuboNextHire.Controllers
{
    public class Dimension_HabilidadController : ApiController
    {
        private CuboContext db = new CuboContext();

        [HttpGet]
        [Route("api/DimHabilidad/DTO")]
        public IHttpActionResult GetHabilidadesDTO()
        {
            var habilidades = db.Habilidades
                .Select(h => new HabilidadDTO
                {
                    ID_Habilidades = h.ID_Habilidades,
                    Codigo = h.Codigo,
                    Nombre_Habilidad = h.Nombre_Habilidad
                }).ToList();

            return Ok(habilidades);
        }
    }
}