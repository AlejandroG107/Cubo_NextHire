using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using WebAPICuboNextHire.DTO;
using System.Web.Http;
using System.Web.Http.Description;
using WebAPICuboNextHire.Models;

namespace WebAPICuboNextHire.Controllers
{
    public class Dimension_EmpresaController : ApiController
    {
        private CuboContext db = new CuboContext();

        [HttpGet]
        [Route("api/DimEmpresa/DTO")]
        public IHttpActionResult GetEmpresasDTO()
        {
            try
            {
                var empresas = db.Empresas
                    .Select(e => new EmpresaDTO
                    {
                        ID_Empresa = e.ID_Empresa,
                        Codigo = e.Codigo,
                        Nombre_Empresa = e.Nombre_Empresa,
                        Direccion = e.Direccion,
                        Telefono = e.Telefono,
                        Correo = e.Correo
                    }).ToList();

                return Ok(empresas);
            }
            catch (Exception ex)
            {
                // Devuelve información detallada del error
                return Content(HttpStatusCode.InternalServerError, new
                {
                    message = "Ocurrió un error al obtener las empresas",
                    error = ex.Message,
                    stack = ex.StackTrace
                });
            }
        }

    }
}