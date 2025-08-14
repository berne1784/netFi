using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosExtremeMediator.Modelos.MunicipioMacas
{
    public class RespuestaConsultaMacas
    {
        public contribuyente contribuyente { get; set; }
        public string nImpuestos { get; set; }
        public string nTitulos { get; set; }
        public string valor { get; set; }
        public string descuento { get; set; }
        public string multa { get; set; }
        public string mora { get; set; }
        public string iva { get; set; }
        public string total { get; set; }
        public string deudaId { get; set; }
        public string valorAPagar { get; set; }
        public List<impuestos> impuestos { get; set; }
    }


    public class contribuyente
    {
        public string id { get; set; }
        public string identificacion { get; set; }
        public string razonSocial { get; set; }
        public string ciudad { get; set; }
        public string direccion { get; set; }
        public string telefono { get; set; }
        public string email { get; set; }

    }

    public class impuestos
    {
        public string ordinal { get; set; }
        public string impuestoId { get; set; }
        public string denominacion { get; set; }
        public string impuestoIdentificador { get; set; }
        public string impuestoPrioridad { get; set; }
        public string nCuentas { get; set; }
        public string nTitulos { get; set; }
        public string valor { get; set; }
        public string descuento { get; set; }
        public string multa { get; set; }
        public string mora { get; set; }
        public string iva { get; set; }
        public string total { get; set; }
        public string deudaId { get; set; }
        public string valorAPagar { get; set; }
        public string impuestoPartidaPresupuestaria { get; set; }
        public List<cuentas> cuentas { get; set; }

    }

    public class cuentas
    {
        public string ordinal { get; set; }
        public string clave { get; set; }
        public string denominacion { get; set; }
        public string nTitulos { get; set; }
        public string valor { get; set; }
        public string descuento { get; set; }
        public string multa { get; set; }
        public string mora { get; set; }
        public string iva { get; set; }
        public string total { get; set; }
        public string deudaId { get; set; }
        public string valorAPagar { get; set; }
        public List<titulos> titulos { get; set; }
    }

    public class titulos
    {
        public string ordinal { get; set; }
        public string numero { get; set; }
        public string concepto { get; set; }
        public string valor { get; set; }
        public string descuento { get; set; }
        public string multa { get; set; }
        public string mora { get; set; }
        public string iva { get; set; }
        public string total { get; set; }
        public string deudaId { get; set; }
        public string valorAPagar { get; set; }
    }
}
