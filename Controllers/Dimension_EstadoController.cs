using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using WebAPICuboNextHire.DTO;
using System.Web.Http;
using WebAPICuboNextHire.Models;

namespace WebAPICuboNextHire.Controllers
{
    public class Dimension_EstadoController : ApiController
    {
        private CuboContext db = new CuboContext();

        [HttpGet]
        [Route("api/DimEstado/DTO")]
        public IHttpActionResult GetEstadosDTO()
        {
            var estados = db.Estados
                .Select(e => new EstadoDTO
                {
                    ID_Estado = e.ID_Estado,
                    Descripcion = e.Descripcion
                }).ToList();

            return Ok(estados);
        }
    }
}