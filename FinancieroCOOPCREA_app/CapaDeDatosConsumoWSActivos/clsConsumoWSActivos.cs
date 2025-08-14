using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using RestSharp;

namespace CapaDeDatosConsumoWSActivos
{
    public class clsConsumoWSActivos
    {
        public void ConsumoWSActivos(string sIP, string sCodigosActivos, out string sDatos, out string sExeptionWS)
        {
            sDatos = "";
            sExeptionWS = "";

            try
            {
                using (var client = new HttpClient())
                {
                    var responseTask = client.PostAsync("http://" + sIP + "/activoscrea/activosfijos/imprimirDocumentoJSON?bie_codigos=" + sCodigosActivos + "", null);
                    responseTask.Wait();

                    var result = responseTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsStringAsync();
                        readTask.Wait();

                        sDatos = readTask.Result;
                    }
                    else
                    {
                        sExeptionWS = "Error al momento de obtener la información del API.";
                    }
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

                sExeptionWS = "Exception : API" + ex.Message + "Número de Línea: " + linea;
            }
        }

        public void ConsumirWSQR(string sURL, string sBody, out string sDescripcionError)
        {
            sDescripcionError = "";

            try
            {
                var client = new RestClient(sURL);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");
                var body = sBody;
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                string content = response.Content;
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

                sDescripcionError = "Exception : WS" + ex.Message + "Número de Línea: " + linea;
            }
        }
    }
}
