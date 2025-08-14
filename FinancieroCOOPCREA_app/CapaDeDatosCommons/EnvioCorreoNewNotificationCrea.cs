using CapaDeDatosCommons.Models;
using RestSharp;
using System;
using System.Web.Script.Serialization;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Diagnostics;
using System.IO;

namespace CapaDeDatosCommons
{
    public class SendMailNewNotificationCrea
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        //private static readonly string _url = "http://localhost:9090/api/send";

        public ResponseNewNotificacionSendMail SendMail(string sURL, string sJsonRequest)
        {
            ResponseNewNotificacionSendMail respJson = new ResponseNewNotificacionSendMail();
            string content = "";

            try
            {
                log.Info("REQUEST SEND-MAIL" + sJsonRequest + "\n");
                var client = new RestClient(sURL);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Accept", "*/*");
                request.AddHeader("Accept-Encoding", "gzip, deflate, br");
                request.AddParameter("application/json", "" + sJsonRequest + "", ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                content = response.Content;
                log.Info($"RESPONSE SEND-MAIL {content} \n");

                // Obtener el código de respuesta HTTP
                HttpStatusCode statusCode = response.StatusCode;
                int codigoDeRespuesta = (int)statusCode;

                respJson = new JavaScriptSerializer().Deserialize<ResponseNewNotificacionSendMail>(content);

                return respJson;
            }
            catch (Exception ex)
            {
                log.Error(ex.ToString() + "\n");
                string mensaje = ">>ENDPOINT: " + sURL + " >>RESP.JSON: " + content + "\n";

                log.Error(mensaje);

                return respJson;
            }
        }

        public string GetTemplateGenericoMailCrea()
        {
            string template = null;
            try
            {
                string path = AppDomain.CurrentDomain.BaseDirectory + "\\App_Code\\Templates\\";
                String dir = Path.GetDirectoryName(path);
                //log.Info($"PATH TEMPLATE: {dir} \n");
                string comprobanteTemplate = dir + "\\CreaGenericoTemplateMail.html";

                if (Directory.Exists(dir))
                {
                    //--Se lee la plantilla [CreaGenericoTemplateMail.html] para reemplazar los campos
                    FileStream fs = File.Open(comprobanteTemplate, FileMode.OpenOrCreate, FileAccess.ReadWrite);
                    var sr = new StreamReader(fs, Encoding.UTF8);
                    template = sr.ReadToEnd();

                    fs.Close();

                    return template;
                }
                else
                {
                    Trace.WriteLine("Directorio no existe " + dir);
                    throw new Exception("Plantilla de mail no encontrada");
                }
            }
            catch (Exception exc)
            {
                Trace.WriteLine(exc.StackTrace);
                throw exc;
            }
        }
    }
}
