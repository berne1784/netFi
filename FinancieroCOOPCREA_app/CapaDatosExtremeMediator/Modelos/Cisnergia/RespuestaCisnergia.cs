using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosExtremeMediator.Modelos.Cisnergia
{
    public class RespuestaCisnergia
    {
        public string contractAccountID { get; set; }
        public string partyReference { get; set; }
        public string partyFormattedName { get; set; }
        public string businessArea { get; set; }
        public string amountTotalOpen { get; set; }
    }   
}
