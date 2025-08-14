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


namespace CapaDeDatos
{
    public class clsWsImpDocWord
	{
        //public void WSConsulta(string sURL, string sParametros, out string sResultadoJSON, out string sMensajeError, out string sEtiqueta)
        //{
        //    sEtiqueta = "";
        //    sMensajeError = "";
        //    sResultadoJSON = "";

        //    try
        //    {
        //        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3;
        //        string content;
        //        string Method = "POST";
        //        string uri = @"" + sURL + "";

        //        HttpWebRequest req = WebRequest.Create(uri) as HttpWebRequest;
        //        req.KeepAlive = false;
        //        req.Method = Method.ToUpper();

        //        if (("POST,PUT").Split(',').Contains(Method.ToUpper()))
        //        {

        //            content = sParametros;

        //            byte[] buffer = Encoding.ASCII.GetBytes(content);
        //            req.ContentLength = buffer.Length;
        //            req.ContentType = "application/json";
        //            Stream PostData = req.GetRequestStream();
        //            PostData.Write(buffer, 0, buffer.Length);
        //            PostData.Close();
        //        }

        //        HttpWebResponse resp = req.GetResponse() as HttpWebResponse;

        //        Encoding enc = System.Text.Encoding.GetEncoding(1252);
        //        StreamReader loResponseStream = new StreamReader(resp.GetResponseStream(), enc);

        //        string Response = loResponseStream.ReadToEnd();

        //        sResultadoJSON = Response;

        //        loResponseStream.Close();
        //        resp.Close();
        //    }
        //    catch (Exception ex)
        //    {
        //        StackTrace st = new StackTrace(ex, true);
        //        StackFrame frame = st.GetFrame(st.FrameCount - 1);

        //        string fileName = frame.GetFileName();
        //        string nombreMetodo = frame.GetMethod().DeclaringType.Name;
        //        int linea = frame.GetFileLineNumber();
        //        int columna = frame.GetFileColumnNumber();
        //        int codigo = frame.GetHashCode();

        //        sEtiqueta = "Exception WS";
        //        sMensajeError = "Ha ocurrido un error al momento de consumir el web services : " + ex.Message + " - " + linea;
        //    }
        //}
        public void WSConsumoDocWord(string sURL, string sParametrosJson, out string sCodigoError, out string sMensajeError, out string sUrlRespuesta)
        {
            sMensajeError = "";
            sCodigoError = "";
            sUrlRespuesta = "";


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

                loResponseStream.Close();
                resp.Close();

                //var sError = new JavaScriptSerializer().Deserialize<clsRespuesta>(Response);
                //sCodigoError = sError.xError;
                sUrlRespuesta = Response;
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
            }
        }
    }
}
