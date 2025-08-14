using CapaCorreos.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static CapaCorreos.Model.Notificaciones;
using static CapaCorreos.Model.NotificacionesMail;

namespace CapaCorreos
{
    public class Correos
    {
        private static string endPointTextService = "send";
        private static string endPointSendMail = "send-email"; //--Solo para enviar mails y un diseño personalizado

        private static async void sendMailSms(string ToEmail, string Subject, string Title, string Body, string CodigoSocio,
           string CellPhone, string TextMessage, string nombre, Boolean vouncher)
        {
            try
            {
                var urlService = ConfigurationManager.AppSettings["urlCorreoService"];
                var userService = ConfigurationManager.AppSettings["userCorreoService"];
                var passwordService = ConfigurationManager.AppSettings["passwordCorreoService"];

                if (String.IsNullOrEmpty(urlService) || String.IsNullOrEmpty(userService) || String.IsNullOrEmpty(passwordService))
                {
                    return;
                }
                var mail = new MAIL()
                {
                    ToEmail = ToEmail,
                    Subject = Subject,
                    Title = Title,
                    Voucher = vouncher,
                    Body = Body,
                    PartnerName = nombre
                };
                var sms = new Sms()
                {
                    CodigoSocio = CodigoSocio,
                    CellPhone = CellPhone,
                    TextMessage = TextMessage
                };
                var email = new Notificaciones()
                {
                    mail = mail,
                    sms = sms
                };
                using (var httpClient = new HttpClient())
                {
                    var byteArray = Encoding.ASCII.GetBytes($"{userService}:{passwordService}");
                    httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                    httpClient.BaseAddress = new Uri(urlService);
                    var json = JsonConvert.SerializeObject(email);
                    var data = new StringContent(json, Encoding.UTF8, "application/json");
                    await httpClient.PostAsync(endPointTextService, data);
                }
            }
            catch (Exception exc)
            {
                Trace.WriteLine(exc.ToString());
            }
        }


      

        /*public static void sendEmailBackgroundExtreme(string ToEmail, string Subject, string Title, string Body,
           string CodigoSocio, string CellPhone, string TextMessage, string nombre, Boolean vouncher)
        {
            // Envio de correo en un nuevo hilo, no interrumpe el flujo y no espera respuesta
            Thread thread = new Thread(() => sendMailSms(ToEmail, Subject, Title, Body, CodigoSocio, CellPhone, TextMessage, nombre, vouncher));
            thread.Start();
        } */

        private static async void sendMail(string ToEmail, string Subject, string Title, string Body, string nombre)
        {
            try
            {
                var urlService = ConfigurationManager.AppSettings["urlCorreoService"];
                var userService = ConfigurationManager.AppSettings["userCorreoService"];
                var passwordService = ConfigurationManager.AppSettings["passwordCorreoService"]; if (String.IsNullOrEmpty(urlService) || String.IsNullOrEmpty(userService) || String.IsNullOrEmpty(passwordService))
                {
                    return;
                }
                var mail = new NotificacionesMail()
                {
                    ToEmail = ToEmail,
                    Subject = Subject,
                    Title = Title,
                    Voucher = false,
                    Body = Body,
                    PartnerName = nombre
                };

                using (var httpClient = new HttpClient())
                {
                    var byteArray = Encoding.ASCII.GetBytes($"{userService}:{passwordService}");
                    httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                    httpClient.BaseAddress = new Uri(urlService);
                    var json = JsonConvert.SerializeObject(mail);
                  //  log.Info("REQUEST SEND MAIL UNIVERSAL...: |ASUNTO: " + mail.Subject + " |JSON_REQUEST: " + json + "\n\n");
                    var data = new StringContent(json, Encoding.UTF8, "application/json");
                    await httpClient.PostAsync(endPointSendMail, data);
                }
            }
            catch (Exception exc)
            {
                Trace.WriteLine(exc.ToString());
            }
        }
        public static string getTemplateGenericoMailCrea()
        {
            string template = null;
            try
            {
                string path = AppDomain.CurrentDomain.BaseDirectory + "\\App_Code\\Templates\\";
                String dir = Path.GetDirectoryName(path);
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

        public static void sendEmailBackgroundTransfer(string ToEmail, string Subject, string Title, string Body,
             string CodigoSocio, string CellPhone, string TextMessage, string nombre, Boolean vouncher)
        {
            // Envio de correo en un nuevo hilo, no interrumpe el flujo y no espera respuesta
            Thread thread = new Thread(() => sendMailSms(ToEmail, Subject, Title, Body, CodigoSocio, CellPhone, TextMessage, nombre, vouncher));
            thread.Start();
        }

        public static void sendEmailBackgroundOnlyMail(string ToEmail, string Subject, string Title, string Body, string nombre)
        {
            // Envio de correo en un nuevo hilo, no interrumpe el flujo y no espera respuesta
            Thread thread = new Thread(() => sendMail(ToEmail, Subject, Title, Body, nombre));
            thread.Start();
        }
    }
}
