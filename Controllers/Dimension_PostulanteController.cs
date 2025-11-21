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
    public class Dimension_PostulanteController : ApiController
    {
        private CuboContext db = new CuboContext();

        [HttpGet]
        [Route("api/DimPostulante/DTO")]
        public IHttpActionResult GetPostulantesDTO()
        {
            var postulantes = db.Postulantes
                .Select(p => new PostulanteDTO
                {
                    ID_Postulante = p.ID_Postulante,
                    Cedula = p.Cedula,
                    Nombre = p.Nombre,
                    Apellidos = p.Apellidos,
                    Sexo = p.Sexo,
                    Correo = p.Correo,
                    Telefono = p.Telefono,
                    Fecha_Nacimiento = p.Fecha_Nacimiento,
                    Direccion = p.Direccion,
                    Experiencia_Laboral = p.Experiencia_Laboral
                }).ToList();

            return Ok(postulantes);
        }
    }
}