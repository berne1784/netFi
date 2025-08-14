using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

using System.Web.Script.Serialization;
using System.Diagnostics;

namespace CapaDatosWhatsApp
{
    public class clsEnviaMensajeWhatsApp
    {
        public void enviaMensaje (string template, string numcelular, List<clsVariablesWh> variablesProvee, out string sMsgError, out string sRequest, out string sResponse, out clsRespuestaAPI respApi)
        {
            sMsgError = ""; sRequest = ""; sResponse = "";
            string sMensajeError, sCodigoError;
            respApi = null;

            try
            {
                //Genero passToHash

                string hashedPassword = BCrypt.Net.BCrypt.HashPassword("223" + template + "WHA" + numcelular + "0Ht1DS2PF8");

                clsParametrosWhatsapp sVariables = new clsParametrosWhatsapp();

                //ARMADO DE ESTRUCTURA JSON
                sVariables.codCliente = "223";
                sVariables.template = template;
                sVariables.canal = "WHA";
                sVariables.seguro = hashedPassword;
                sVariables.idioma = "ES";
                sVariables.to = numcelular;

                sVariables.variables = variablesProvee;
                var sDatosRequest = new JavaScriptSerializer().Serialize(sVariables);

                //Para retornar el JSON de Solicitud
                sRequest = sDatosRequest;

                //*****CONSUMO DEL WEB SERVICE DE MENSAJERIA WHATSAPP 
                clsWSWhatsApp clsWS = new clsWSWhatsApp();
                respApi = clsWS.WSConsumoWhatsapp("https://www.mensajea.chat/IN/API/enviarTemplate.php", sDatosRequest, out sCodigoError, out sMensajeError, out sResponse);
                if (sMensajeError.Length != 0)
                {
                    sMsgError = sMensajeError;
                }

                //una vez enviado el mensaje se setea las variables
                sVariables.variables.Clear();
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

                sMsgError = "Ha ocurrido un error al momento de enviar el mensaje por WhatsApp con MARI..." + "<br>" +
                "Mensaje de Error: " + ex.Message + "<br>" +
                "Número Línea: " + linea;
            }


        }
    }
}
