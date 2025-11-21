using System;
using System.Linq;
using System.Web.Http;
using System.Data.Entity;
using WebAPICuboNextHire.Models;

namespace WebAPICuboNextHire.Controllers
{
    [RoutePrefix("api/HechosPostulaciones")]
    public class HechosPostulacionesController : ApiController
    {
        private readonly CuboContext db = new CuboContext();

        // ============================================================
        // 1️⃣ Total por Mes
        // GET: api/HechosPostulaciones/PorMes
        // ============================================================
        [HttpGet]
        [Route("PorMes")]
        public IHttpActionResult GetPorMes()
        {
            try
            {
                var data = db.Hechos_Postulaciones
                    .Include(h => h.Tiempos)
                    .GroupBy(h => new { h.Tiempos.Mes, h.Tiempos.Nombre_Mes })
                    .Select(g => new
                    {
                        Mes = g.Key.Nombre_Mes,
                        TotalValor = g.Sum(x => x.Valor),
                        TotalPostulaciones = g.Count()
                    })
                    .OrderBy(x => x.Mes)
                    .ToList();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return InternalServerError(new Exception("Error real: " + ex.Message));
            }
        }

        // ============================================================
        // 2️⃣ Total por Trimestre
        // GET: api/HechosPostulaciones/PorTrimestre
        // ============================================================
        [HttpGet]
        [Route("PorTrimestre")]
        public IHttpActionResult GetPorTrimestre()
        {
            var data = db.Hechos_Postulaciones
                .Include(h => h.Tiempos)
                .GroupBy(h => h.Tiempos.Trimestre)
                .Select(g => new
                {
                    Trimestre = g.Key,
                    TotalValor = g.Sum(x => x.Valor),
                    TotalPostulaciones = g.Count()
                })
                .OrderBy(x => x.Trimestre)
                .ToList();

            return Ok(data);
        }

        // ============================================================
        // 3️⃣ Total por Año
        // GET: api/HechosPostulaciones/PorAno
        // ============================================================
        [HttpGet]
        [Route("PorAno")]
        public IHttpActionResult GetPorAno()
        {
            var data = db.Hechos_Postulaciones
                .Include(h => h.Tiempos)
                .GroupBy(h => h.Tiempos.Año)
                .Select(g => new
                {
                    Año = g.Key,
                    TotalValor = g.Sum(x => x.Valor),
                    TotalPostulaciones = g.Count()
                })
                .OrderBy(x => x.Año)
                .ToList();

            return Ok(data);
        }

        // ============================================================
        // 4️⃣ Total por Empresa
        // GET: api/HechosPostulaciones/PorEmpresa
        // ============================================================
        [HttpGet]
        [Route("PorEmpresa")]
        public IHttpActionResult GetPorEmpresa()
        {
            var data = db.Hechos_Postulaciones
                .Include(h => h.Empresas)
                .GroupBy(h => h.Empresas.Nombre_Empresa)
                .Select(g => new
                {
                    Empresa = g.Key,
                    TotalValor = g.Sum(x => x.Valor),
                    TotalPostulaciones = g.Count()
                })
                .OrderByDescending(x => x.TotalValor)
                .ToList();

            return Ok(data);
        }

        // ============================================================
        // 5️⃣ Total por Municipio
        // GET: api/HechosPostulaciones/PorMunicipio
        // ============================================================
        [HttpGet]
        [Route("PorMunicipio")]
        public IHttpActionResult GetPorMunicipio()
        {
            var data = db.Hechos_Postulaciones
                .Include(h => h.Municipios)
                .GroupBy(h => h.Municipios.Nombre_Municipio)
                .Select(g => new
                {
                    Municipio = g.Key,
                    TotalValor = g.Sum(x => x.Valor),
                    TotalPostulaciones = g.Count()
                })
                .OrderByDescending(x => x.TotalPostulaciones)
                .ToList();

            return Ok(data);
        }

        // ============================================================
        // 6️⃣ Total por Plaza
        // GET: api/HechosPostulaciones/PorPlaza
        // ============================================================
        [HttpGet]
        [Route("PorPlaza")]
        public IHttpActionResult GetPorPlaza()
        {
            var data = db.Hechos_Postulaciones
                .Include(h => h.Plazas)
                .GroupBy(h => h.Plazas.Descripcion)
                .Select(g => new
                {
                    Plaza = g.Key,
                    TotalValor = g.Sum(x => x.Valor),
                    TotalPostulaciones = g.Count()
                })
                .OrderByDescending(x => x.TotalPostulaciones)
                .ToList();

            return Ok(data);
        }

        // ============================================================
        // 7️⃣ Total por Postulante
        // GET: api/HechosPostulaciones/PorPostulante
        // ============================================================
        [HttpGet]
        [Route("PorPostulante")]
        public IHttpActionResult GetPorPostulante()
        {
            var data = db.Hechos_Postulaciones
                .Include(h => h.Postulantes)
                .GroupBy(h => new { h.Postulantes.Nombre, h.Postulantes.Apellidos })
                .Select(g => new
                {
                    Postulante = g.Key.Nombre + " " + g.Key.Apellidos,
                    TotalValor = g.Sum(x => x.Valor),
                    TotalPostulaciones = g.Count()
                })
                .OrderByDescending(x => x.TotalPostulaciones)
                .ToList();

            return Ok(data);
        }

        // ============================================================
        // 8️⃣ Total por Habilidad
        // GET: api/HechosPostulaciones/PorHabilidad
        // ============================================================
        [HttpGet]
        [Route("PorHabilidad")]
        public IHttpActionResult GetPorHabilidad()
        {
            var data = db.Hechos_Postulaciones
                .Include(h => h.Habilidades)
                .GroupBy(h => h.Habilidades.Nombre_Habilidad)
                .Select(g => new
                {
                    Habilidad = g.Key,
                    TotalValor = g.Sum(x => x.Valor),
                    TotalPostulaciones = g.Count()
                })
                .OrderByDescending(x => x.TotalPostulaciones)
                .ToList();

            return Ok(data);
        }

        // ============================================================
        // 9️⃣ Total por Estado
        // GET: api/HechosPostulaciones/PorEstado
        // ============================================================
        [HttpGet]
        [Route("PorEstado")]
        public IHttpActionResult GetPorEstado()
        {
            var data = db.Hechos_Postulaciones
                .Include(h => h.Estados)
                .GroupBy(h => h.Estados.Descripcion)
                .Select(g => new
                {
                    Estado = g.Key,
                    TotalValor = g.Sum(x => x.Valor),
                    TotalPostulaciones = g.Count()
                })
                .OrderByDescending(x => x.TotalPostulaciones)
                .ToList();

            return Ok(data);
        }

        // ============================================================
        // Liberar recursos
        // ============================================================
        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}
