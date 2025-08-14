using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;


namespace CapaDatosWhatsApp
{
    public class clsWSWhatsApp
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public clsRespuestaAPI WSConsumoWhatsapp(string sURL, string sParametrosJson, out string sCodigoError, out string sMensajeError, out string sJsonResponse)
        {
            sMensajeError = "";
            sCodigoError = "";
            sJsonResponse = "";
            clsRespuestaAPI respApi = new clsRespuestaAPI();

            try
            {
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string content;
                string Method = "POST";
                string uri = @"" + sURL + "";

                HttpWebRequest req = WebRequest.Create(uri) as HttpWebRequest;
                req.KeepAlive = false;
                req.Method = Method.ToUpper();

                if (("POST,PUT").Split(',').Contains(Method.ToUpper()))
                {
                    content = sParametrosJson;
                    
                    byte[] buffer = Encoding.ASCII.GetBytes(content);
                    req.ContentLength = buffer.Length;
                    req.ContentType = "application/json";
                    Stream PostData = req.GetRequestStream();
                    PostData.Write(buffer, 0, buffer.Length);
                    PostData.Close();
                }

                HttpWebResponse resp = req.GetResponse() as HttpWebResponse;

                Encoding enc = System.Text.Encoding.GetEncoding(1252);
                StreamReader loResponseStream = new StreamReader(resp.GetResponseStream(), enc);

                string Response = loResponseStream.ReadToEnd();

                //Para retornar el JSON de respuesta
                sJsonResponse = Response;

                loResponseStream.Close();
                resp.Close();

                var sError = new JavaScriptSerializer().Deserialize<clsRespuesta>(Response);
                respApi = new JavaScriptSerializer().Deserialize<clsRespuestaAPI>(Response);
                sCodigoError = sError.xError;
                return respApi;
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

                sMensajeError = "Exception WS : Ha ocurrido un error al momento de consumir el web services : " + ex.Message + " - " + linea;
                return null;
            }
        }
    }
}

