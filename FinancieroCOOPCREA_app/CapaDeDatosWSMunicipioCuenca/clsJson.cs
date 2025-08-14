using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosWSMunicipioCuenca
{
    public class clsJson
    {
        public string abonos { get; set; }
        public string anio { get; set; }
        public string claveCatastral { get; set; }
        public string codgrupo { get; set; }
        public string codigoRubro { get; set; }
        public string descuento { get; set; }
        public string direccion { get; set; }
        public string exoneracion { get; set; }
        public string fechaEmision { get; set; }
        public string indentificacion { get; set; }
        public string intereses { get; set; }
        public string nombre { get; set; }
        public string nombreRubro { get; set; }
        public string porcentajeExoneracion { get; set; }
        public string recargo { get; set; }
        public string titulo { get; set; }
        public string totalAPagar { get; set; }
        public string valorEmision { get; set; }
    }

    public class clsDatosConsulta
    {
        public List<clsJson> clsJson { get; set; }
    }

    public class RespuestaError
    {
        public int codigo { get; set; }
        public string mensaje { get; set; }
        public string descripcion { get; set; }
    }


    //*****PAGOS***

    public class Titulo
    {
        public string titulo { get; set; }
        public int anio { get; set; }
        public string rubro { get; set; }
    }

    public class CabTitulos
    {
        public string fechaHoraLocal { get; set; }
        public string fechaCompensacion { get; set; }
        public string adquiriente { get; set; }
        public string secuencia { get; set; }
        public string autorizacion { get; set; }
        public string terminal { get; set; }
        public List<Titulo> titulos { get; set; }
    }

    //*****RESPUESTA ERROR
    public class clsRespuestaPago
    {
        public string autorizacion { get; set; }
        public string codigo { get; set; }
        public string mensaje { get; set; }
        public string descripcion { get; set; }
    }

}
