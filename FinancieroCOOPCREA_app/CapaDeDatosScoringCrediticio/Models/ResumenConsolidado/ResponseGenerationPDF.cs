using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosScoringCrediticio.Models.ResumenConsolidado
{
    public class ResponseGenerationPDF
    {
        public int code { get; set; }
        public Data data { get; set; }
        public string message { get; set; }
        public int status { get; set; }
    }

    public class Data
    {
        public string PDF_BASE64 { get; set; }
    }
}
