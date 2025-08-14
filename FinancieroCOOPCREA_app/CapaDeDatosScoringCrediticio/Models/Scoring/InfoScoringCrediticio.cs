using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosScoringCrediticio.Models.Scoring
{
    public class InfoScoringCrediticio
    {
        public DataSet dsTitular { get; set; }
        public DataSet dsConyugeTitular { get; set; }
        public DataSet dsGarante { get; set; }
        public DataSet dsConyugeGarante { get; set; }
    }
}
