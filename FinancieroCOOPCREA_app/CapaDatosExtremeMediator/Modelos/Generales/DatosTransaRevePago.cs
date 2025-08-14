using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosExtremeMediator.Modelos
{
    public class DatosTransaRevePago
    {
        public string sAccion { get; set; }
        public string sCodigoEmpresa { get; set; }
        public string sCodigoMoneda { get; set; }
        public string sCodigoTipoCliente { get; set; }
        public string sCodigoSucursal { get; set; }
        public string sCodigoAgencia { get; set; }
        public string sCodigoProductoTN { get; set; }
        public string sCodigoTransaccionTN { get; set; }
        public string sCodigoConceptoTN { get; set; }
        public string sCuentaBancos { get; set; }
        public string sNumeroCuenta { get; set; }
        public string sIdentificacion { get; set; }
        public string sNumeroComprobante { get; set; }
        public string sValorEfectivo { get; set; }
        public string sValorCheque { get; set; }
        public string sObservaciones { get; set; }
        public string sNombreMaquina { get; set; }
        public string sCodigoUsuario { get; set; }
        public string sCedulaPersonaRealizaTransa { get; set; }
        public string sNombrePersonaRealizaTransa { get; set; }
        public string sValorTransaCodDesglose { get; set; }
    }
    public class DatosComision {
        public string sCodigoOTProductoOT { get; set; }
        public string sCodigoOTTransaccionesOT { get; set; }
        public string sCodigoConceptoOT { get; set; }
        public string sCuentaBancosOT { get; set; }
        public string sNumeroComprobanteOT { get; set; }
        public string sValorEfectivoOT { get; set; }
        public string sValorChequeOT { get; set; }
        public string sObservacionesOT { get; set; }
        public string sCodigoSucursalDestinoOT { get; set; }
        public string sCodTransaOTElimina { get; set; }
        public string dtDineroOT { get; set; }
        public string sExclusivoComision { get; set; }
    }

    public class DatosTransaccion
    {
        public string sTipoID { get; set; }
        public string sIDContribuyente { get; set; }
        public string sNombreContribuyente { get; set; }
        public string sEsSocio { get; set; }
        public string sCodigoSocio { get; set; }
        public string sPorcentajeIVA { get; set; }
        public string sTotalRubros { get; set; }
        public string sTotalPagar { get; set; }
        public string sPlataforma { get; set; }
        public string sTelefonoContribuyente { get; set; }
        public string sEmailContribuyente { get; set; }
        public string dsRubros { get; set; }
        public string sObservacionesAnula { get; set; }
        public string sSecuencia { get; set; }
        public string sCodigoIP { get; set; }
        public string sCanal { get; set; }
        public string sIDPropietario { get; set; }
        public string sNombrePropietario { get; set; }
        public string sCodigoUsuarioDebito { get; set; }
    }
    public class DatosReverso
    {
        public string sCodigoUsuarioTransaccion { get; set; }
        public string sCodigoSucursalTransaccion { get; set; }
        public string sCodigoAgenciaTransaccion { get; set; }
    }
    public class dtB
    {
        public string codigo { get; set; }
        public string cantidad { get; set; }

    }
    public class dtSeries
    {
        public string codigoDesglose { get; set; }
        public string serieBillete { get; set; }
    }
    public class DatosNotaCredito
    {
        public string sCodigoProductoNC { get; set; }
        public string sCodigoTransaccionNC { get; set; }
        public string sCodigoConceptoNC { get; set; }
        public string sIdentificacionEmpresaNC { get; set; }
        public string sNumeroCuentaNC { get; set; }
        public string sObservacionesNC { get; set; }

    }

}
