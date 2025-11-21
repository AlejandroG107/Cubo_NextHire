using System;
using System.Linq;
using System.Web.Http;
using WebAPICuboNextHire.DTO;
using WebAPICuboNextHire.Models;

namespace WebAPICuboNextHire.Controllers
{
    public class Dimension_MunicipioController : ApiController
    {
        private CuboContext db = new CuboContext();

        [HttpGet]
        [Route("api/DimMunicipio/DTO")]
        public IHttpActionResult GetMunicipiosDTO()
        {
            try
            {
                var municipios = db.Municipios
                    .Select(m => new MunicipioDTO
                    {
                        ID_Municipio = m.ID_Municipio,
                        Codigo = m.Codigo,
                        Nombre_Municipio = m.Nombre_Municipio
                    }).ToList();

                return Ok(municipios);
            }
            catch (Exception ex)
            {
                // EXCEPCIÓN INTERNA (LA REAL)
                var errorReal = ex.InnerException?.Message ?? ex.Message;
                return InternalServerError(new Exception(
                    "ERROR EN SQL: " + errorReal
                ));
            }
        }
    }
}
