using RestSharp;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosScoringCrediticio
{
    /**
     * Clase que se encarga de consumir el API de Scoring Crediticio
     */
    public class WsScoringCrediticio
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public string ConsumeWSApiModeloScoring(string URL, string requestJSON, out string sMensajeError, out string sEtiqueta)
        {
            sMensajeError = "";
            sEtiqueta = "OK";
            string sErrorMensaje;
            string respuesta = null;

            try
            {
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var client = new RestClient(URL);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                //request.AddHeader("Authorization", "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes(usuario + ":" + password)));
                request.AddHeader("Content-Type", "application/json");
                request.AddParameter("application/json", "" + requestJSON + "", ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                string sContenido = response.Content;
                //log.Info("RESP_API-MODELO...: " + sContenido + "\n\n");

                if (response.ErrorException != null)
                    sMensajeError = "Exception: " + response.ErrorException.ToString();

                sErrorMensaje = response.ErrorMessage;

                if (sErrorMensaje != null)
                    sMensajeError = sMensajeError + " Mensaje: " + response.ErrorMessage;

                respuesta = sContenido;
                return respuesta;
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

                log.Error($"Exception: WS SCORING CREDITICIO |DES.ERROR: {ex.Message}. LÍNEA: {linea} \n");

                sEtiqueta = "EXCEPTION";
                sMensajeError = "Error al momento de consultar API: " + ex.Message + " línea: " + linea;

                return respuesta;
            }
        }
    }
}
