using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosScoringCrediticio.Models.Documentos
{
    public class RequestGenerationPDF
    {
        public Header header { get; set; }
        public Body body { get; set; }
    }

    public class Header
    {
        public string NOMBRE_REPORTE { get; set; }
        public string NOMBRE_PDF { get; set; }
        public string DIRECTORIO_REPORTE { get; set; }
        public string GUARDAR_PDF { get; set; }
        public string DIRECTORIO_GUARDAR_PDF { get; set; }
        public string RETORNAR_BASE64 { get; set; }
        public string USAR_BASE { get; set; }
    }

    public class Body
    {
        public string IDENTIFICACION { get; set; }
    }
}
