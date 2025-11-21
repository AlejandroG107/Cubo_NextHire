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
    public class Dimension_TiempoController : ApiController
    {
        private CuboContext db = new CuboContext();

        [HttpGet]
        [Route("api/DimTiempo/DTO")]
        public IHttpActionResult GetTiemposDTO()
        {
            var tiempos = db.Tiempos
                .Select(t => new TiempoDTO
                {
                    ID_Fecha = t.ID_Fecha,
                    Fecha = t.Fecha,
                    Dia = t.Dia,
                    Nombre_Dia = t.Nombre_Dia,
                    Mes = t.Mes,
                    Nombre_Mes = t.Nombre_Mes,
                    Trimestre = t.Trimestre,
                    Año = t.Año,
                    Semana = t.Semana
                }).ToList();

            return Ok(tiempos);
        }
    }
}