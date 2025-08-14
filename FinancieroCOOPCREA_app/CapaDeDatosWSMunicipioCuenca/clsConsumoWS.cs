using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using RestSharp;

namespace CapaDeDatosWSMunicipioCuenca
{
    public class clsConsumoWS
    {
        public void ConsultaWS(string sURL, out string sStatusCode,out string sResultInfo, out string sDatos, out string sExeptionWS)
        {
            sStatusCode = "";
            sResultInfo = "";
             sDatos = "";
            sExeptionWS = "";

            try
            {
                using (var client = new HttpClient())
                {
                    var responseTask = client.GetAsync(sURL);
                    responseTask.Wait();

                    var result = responseTask.Result;
                    sStatusCode = result.StatusCode.ToString();
                    sResultInfo = result.ReasonPhrase.ToString();

                    var readTask = result.Content.ReadAsStringAsync();
                    readTask.Wait();

                    sDatos = readTask.Result;
                }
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

                sExeptionWS = "Exception : CONSULTA" + ex.Message + "Número de Línea: " + linea;
            }
        }

        public void PagoReversoWS(string sURL,string sParametros, out string sAutorizacion,
                           out string sCodigoError,out string sMensajeError, out string sDescripcionError) 
        {
            sAutorizacion = "";
            sCodigoError = "";
            sMensajeError = "";

            try
            {
                var client = new RestClient(sURL);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");
                request.AddParameter("application/json", "" + sParametros + "", ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                string content = response.Content;

                var sDatosLDAP = new JavaScriptSerializer().Deserialize<clsRespuestaPago>(content);

                sAutorizacion = sDatosLDAP.autorizacion;
                sCodigoError = sDatosLDAP.codigo;
                sMensajeError = sDatosLDAP.mensaje;
                sDescripcionError = sDatosLDAP.descripcion;

                if (sAutorizacion == null)
                    sAutorizacion = "";

                if (sCodigoError == null)
                    sCodigoError = "";

                if (sMensajeError == null)
                    sMensajeError = "";

                if (sDescripcionError == null || sDescripcionError.ToLower() == "null")
                    sDescripcionError = "";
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

                sDescripcionError = "Exception : PAGO" + ex.Message + "Número de Línea: " + linea;
            }
        }
    }
}
