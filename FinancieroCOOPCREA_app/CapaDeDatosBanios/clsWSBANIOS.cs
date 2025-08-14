using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using RestSharp;

namespace CapaDeDatosBanios
{
    public class clsWSBANIOS
    {
        public void sConsultaRubros(string sURL, string sToken, out string sResponseJSON, out string sMensajeError, out string sEtiqueta)
        {
            sResponseJSON = "";
            sEtiqueta = "";
            sMensajeError = "";

            try
            {
                var client = new RestClient(sURL);
                client.Timeout = -1;
                var request = new RestRequest(Method.GET);
                request.AddHeader("Authorization", "Token " + sToken + "");
                IRestResponse response = client.Execute(request);

                string content = response.Content;

                sResponseJSON = content;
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

                sEtiqueta = "Exception WS";
                sMensajeError = "Ha ocurrido un error al momento de consumir el web services : " + ex.Message + " - " + linea;
            }
        }

        public void sPago(string sURL, string sToken, string sBodyJSON, out string sOutStatus, out string sResponseJSON, out string sMensajeError)
        {
            sMensajeError = "";
            sResponseJSON = "";

            sOutStatus = "";

            try
            {
                string Method = "POST";
                string uri = @"" + sURL + "";

                HttpWebRequest req = WebRequest.Create(uri) as HttpWebRequest;
                req.KeepAlive = false;
                req.Method = Method.ToUpper();
                req.Headers.Add("Authorization", "Token " + sToken);


                if (("POST,PUT").Split(',').Contains(Method.ToUpper()))
                {
                    byte[] buffer = Encoding.ASCII.GetBytes(sBodyJSON);
                    req.ContentLength = buffer.Length;
                    req.ContentType = "application/json";
                    Stream PostData = req.GetRequestStream();
                    PostData.Write(buffer, 0, buffer.Length);
                    PostData.Close();
                }


                HttpWebResponse resp = req.GetResponse() as HttpWebResponse;

                Encoding enc = System.Text.Encoding.GetEncoding(1252);
                StreamReader loResponseStream = new StreamReader(resp.GetResponseStream(), enc);

                var sStatus = resp.StatusCode;
                sOutStatus = sStatus.ToString().ToUpper();

                string Response = loResponseStream.ReadToEnd();

                sResponseJSON = Response;

                var sRespuesta = new JavaScriptSerializer().Deserialize<clsMensaje>(sResponseJSON);

                sMensajeError = sRespuesta.error.Trim();

                loResponseStream.Close();
                resp.Close();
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

                sMensajeError = "Ha ocurrido un error al momento de consumir el web services : " + ex.Message + " - " + linea;
            }
        }
    }
}
