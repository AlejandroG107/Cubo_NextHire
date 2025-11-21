using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using WebAPICuboNextHire.DTO;
using WebAPICuboNextHire.Models;

namespace WebAPICuboNextHire.Controllers
{
    public class Dimension_PlazaController : ApiController
    {
        private CuboContext db = new CuboContext();

        [HttpGet]
        [Route("api/DimPlaza/DTO")]
        public IHttpActionResult GetPlazasDTO()
        {
            var plazas = db.Plazas
                .Select(p => new PlazaDTO
                {
                    ID_Plaza = p.ID_Plaza,
                    Codigo = p.Codigo,
                    Salario = p.Salario,
                    Descripcion = p.Descripcion
                }).ToList();

            return Ok(plazas);
        }
    }
}