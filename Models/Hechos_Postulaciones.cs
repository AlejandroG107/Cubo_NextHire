using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace WebAPICuboNextHire.Models
{
    public class Hechos_Postulaciones
    {
        [Key]
        public int ID_Postulaciones { get; set; }
        public int ID_Municipio { get; set; }
        public int ID_Habilidades { get; set; }
        public int ID_Postulante { get; set; }
        public int ID_Fecha { get; set; }
        public int ID_Plaza { get; set; }
        public int ID_Empresa { get; set; }
        public int ID_Estado { get; set; }
        public int Valor { get; set; }

        // Relaciones

        [ForeignKey("ID_Municipio")]
        public virtual Dimension_Municipio Municipios { get; set; }

        [ForeignKey("ID_Habilidades")]
        public virtual Dimension_Habilidad Habilidades { get; set; }

        [ForeignKey("ID_Postulante")]
        public virtual Dimension_Postulante Postulantes { get; set; }

        [ForeignKey("ID_Fecha")]
        public virtual Dimension_Tiempo Tiempos { get; set; }

        [ForeignKey("ID_Plaza")]
        public virtual Dimension_Plaza Plazas { get; set; }

        [ForeignKey("ID_Empresa")]
        public virtual Dimension_Empresa Empresas { get; set; }

        [ForeignKey("ID_Estado")]
        public virtual Dimension_Estado Estados { get; set; }


    }

}