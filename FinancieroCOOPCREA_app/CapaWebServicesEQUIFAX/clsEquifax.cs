using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.ServiceModel;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel.Channels;
using System.Diagnostics;

namespace CapaWebServicesEQUIFAX
{
    public class clsEquifax
    {
        public void ObtenerInformacion(string sUsuario, string sClave, string sTipoDocumentoTitular, string sNumeroDocumentoTitular,
                                       string sTipoConsulta, decimal sIngresos, decimal sGastosHogar, decimal sGastosFinancieroInterno,
                                       string sTipoVivienda, string sTipoCredito, decimal sMonto, int sPlazo, string sTipoDocumentoConyuge,
                                       string sNumeroDocumentoConyuge, string tasa, out DataSet ds,out string sMensajeError, out int sIdConsulta)
        {
            sMensajeError = "";
            sIdConsulta = 0;
            ds = null;

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            try
            {
                EQUIFAXObtenerReporte.wsCREA WS = new EQUIFAXObtenerReporte.wsCREA();
                EQUIFAXObtenerReporte.CabeceraCR DatosCabecera = new EQUIFAXObtenerReporte.CabeceraCR();


                DatosCabecera.Usuario = sUsuario;
                DatosCabecera.Clave = sClave;

                WS.CabeceraCRValue = DatosCabecera;

                ds = WS.ObtenerReporte(sTipoDocumentoTitular, sNumeroDocumentoTitular,
                                               sTipoConsulta, sIngresos, sGastosHogar, sGastosFinancieroInterno,
                                               sTipoVivienda, sTipoCredito, sMonto, sPlazo, sTipoDocumentoConyuge,
                                               sNumeroDocumentoConyuge, tasa, out sIdConsulta, out sMensajeError);
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sMensajeError = "Exception :  CONSULTA EXQUIFAX WS" + "<br>" +
                                "Ha ocurrido un error al momento de realizar la consulta." + "<br>" +
                                "Mensaje de Error: " + ex + "<br>" +
                                "Número Línea: " + linea + "<br>" +
                                "Nombre del Archivo: " + fileName;
            }
        }
    }
}
