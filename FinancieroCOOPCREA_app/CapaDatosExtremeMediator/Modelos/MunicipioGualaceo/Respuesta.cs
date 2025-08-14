using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosExtremeMediator.Modelos.MunicipioGualaceo
{
    public class Respuesta
    {
        public Empresa empresa { get; set; }
        public Contribuyente contribuyente { get; set; }

        public ListaDetalles detalles { get; set; }
    }
}
