using CapaDeDatosScoringCrediticio.Models.Equifax360;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosScoringCrediticio.Models
{
    public class ResultadoScoringCrediticio
    {
        public AnalisisScoringCrediticio socio { get; set; }
        public AnalisisScoringCrediticio conyuge { get; set; }
        public bool tieneConyuge { get; set; }
        public bool isCorrecto { get; set; }
        public string titulo { get; set; }
        public string error { get; set; }
        public int codError { get; set; }
    }

    public class AnalisisScoringCrediticio
    {
        public ResponseScoringCrediticio scoring { get; set; }
        public ResponseEquifax360 equifax360 { get; set; }
        public string descripcionEquifax360 { get; set; }
        public string titulo { get; set; }
        public string error { get; set; }
        public string msgDigalizaDocumento { get; set; }
    }
}
