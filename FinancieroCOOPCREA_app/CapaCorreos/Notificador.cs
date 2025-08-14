using CapaCorreos.Model;
using Newtonsoft.Json;
using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CapaCorreos
{
    public class Notificador
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        //public static string queryDataSocio = @"SELECT s.CODIGO_SOCIO CODE, s.MCLI_NOMBRES || s.MCLI_APELLIDO_PAT || s.MCLI_APELLIDO_MAT full_names, 
        //                snc.numero cell_phone, 
        //                s.EMAIL mail 
        //                FROM SOCIOS_NUMEROS_CEL snc, SOCIOS s
        //                WHERE s.CODIGO_SOCIO = '{{codigoSocio}}' AND s.CODIGO_SOCIO = snc.CODIGO_SOCIO AND rownum = 1 ";

        public static string queryDataSocio =
            @"SELECT s.CODIGO_PERSONA as CODE,  " +
            @"(case when sti.ABREVIADO in ('C','P') then ppn.apellido_paterno ||' '|| ppn.apellido_materno else ppno.razon_social END) full_names,  " +
            @"(select nc.numero celular from VIMACOOP.Pers_Telefonos_Movil nc where nc.CODIGO_PERSONA = s.CODIGO_PERSONA  and nc.NUMERO_REGISTRO=1) cell_phone,  " +
            @"pce.CORREO_ELECTRONICO as mail  " +
            @"from vimacoop.Pers_Personas s " +
            @"LEFT join VIMACOOP.SIFV_TIPOS_IDENTIFICACIONES sti on sti.CODIGO_TIPO_IDENTIFICACION = s.CODIGO_TIPO_IDENTIFICACION " +
            @"LEFT join VIMACOOP.PERS_PERSONAS_NATURALES ppn on s.codigo_persona=ppn.codigo_persona " +
            @"LEFT join VIMACOOP.PERS_PERSONAS_NO_NATURALES ppno on s.codigo_persona = ppno.codigo_persona " +
            @"LEFT join VIMACOOP.pers_correos_electronicos pce on s.codigo_persona = pce.codigo_persona " +
            @"where s.codigo_persona =   '{{codigoSocio}}' " +
            @"AND rownum = 1 ";

        // Si el correo y celular se encuentran en el objeto Request model, enviar OracleConnection con en Null
        public static void sendNotificationBackground(Request model, OracleConnection conn = null)
        {
            // Llamada a Notificador en un nuevo hilo, no interrumpe el flujo y no espera respuesta
            Thread thread = new Thread(() => SendNotification(model, conn));
            thread.Start();
        }

        public static void sendNotificationBackgroundMail(Request model, OracleConnection conn = null)
        {
            // Llamada a Notificador en un nuevo hilo, no interrumpe el flujo y no espera respuesta
            Thread thread = new Thread(() => SendMailNotification(model, conn));
            thread.Start();
        }

        private static async void SendNotification(Request model, OracleConnection conn)
        {
            // Recupero datos del socio en caso de no existir
            if ((model.mail.ToEmail == null || model.mail.ToEmail.Length == 0) || (model.sms.CellPhone == null || model.sms.CellPhone.Length == 0))
            {
                if (conn == null)
                {
                    log.Error("El objeto de conexion a base de datos es nulo.");
                    throw new Exception("El objeto de conexion a base de datos es nulo.");
                }

                var queryDataSocio = CapaCorreos.Notificador.queryDataSocio.Replace("{{codigoSocio}}", model.sms.CodigoSocio);

                DataTable dt = Utils.excecuteQuery(queryDataSocio, conn);

                if (dt == null)
                {
                    log.Error("No se pudo recuperar la información del socio.");
                    throw new Exception("No se pudo recuperar la información del socio.");
                }

                SocioTrx socio = SocioTrx.FromDT(dt);
                model.mail.ToEmail = socio.Mail;
                model.sms.CellPhone = socio.CellPhone;
            }

            // Recupero configuracion de servicio
            (string UrlNotifier, string UserNotifier, string PasswordNotifier, string PathSendNotification) config = GetConfiguration();

            // Llamo a Notificador
            using (var httpClient = new HttpClient())
            {
                try
                {
                    var byteArray = Encoding.ASCII.GetBytes($"{config.UserNotifier}:{config.PasswordNotifier}");
                    httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                    httpClient.BaseAddress = new Uri(config.UrlNotifier);
                    httpClient.Timeout = TimeSpan.FromSeconds(5);
                    var json = JsonConvert.SerializeObject(model);
                    log.Info($"Enviando objeto a notificador => {json}");
                    var data = new StringContent(json, Encoding.UTF8, "application/json");
                    await httpClient.PostAsync(config.PathSendNotification, data);
                }
                catch (Exception exc)
                {
                    log.Error($"Error en la lamada a Notificador => {exc.ToString()}");
                    throw exc;
                }
            }
        }

        private static async void SendMailNotification(Request model, OracleConnection conn)
        {
            try
            {
                log.Info(model.mail.ToEmail);
                log.Info(model.mail.Title);
                log.Info(model.mail.Subject);
                log.Info(model.mail.PartnerName);
                log.Info(model.mail.Body);

                // Recupero datos del socio en caso de no existir
                if ((model.mail.ToEmail == null || model.mail.ToEmail.Length == 0))
                {
                    log.Info("ENTRO");
                    if (conn == null)
                    {
                        log.Error("El objeto de conexion a base de datos es nulo.");
                        throw new Exception("El objeto de conexion a base de datos es nulo.");
                    }

                    var queryDataSocio = CapaCorreos.Notificador.queryDataSocio.Replace("{{codigoSocio}}", model.sms.CodigoSocio);

                    DataTable dt = Utils.excecuteQuery(queryDataSocio, conn);

                    if (dt == null)
                    {
                        log.Error("No se pudo recuperar la información del socio.");
                        throw new Exception("No se pudo recuperar la información del socio.");
                    }

                    SocioTrx socio = SocioTrx.FromDT(dt);
                    model.mail.ToEmail = socio.Mail;
                    // model.sms.CellPhone = socio.CellPhone;
                }

                // Recupero configuracion de servicio
                (string UrlNotifier, string UserNotifier, string PasswordNotifier, string PathSendNotification) config = GetConfiguration();

                // Llamo a Notificador
                using (var httpClient = new HttpClient())
                {
                    try
                    {
                        var byteArray = Encoding.ASCII.GetBytes($"{config.UserNotifier}:{config.PasswordNotifier}");
                        httpClient.DefaultRequestHeaders.Authorization =
                            new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                        httpClient.BaseAddress = new Uri(config.UrlNotifier);
                        httpClient.Timeout = TimeSpan.FromSeconds(5);
                        var json = JsonConvert.SerializeObject(model);
                        log.Info($"Enviando objeto a notificador => {json}");
                        var data = new StringContent(json, Encoding.UTF8, "application/json");
                        await httpClient.PostAsync(config.PathSendNotification, data);
                    }
                    catch (Exception exc)
                    {
                        log.Error($"Error en la lamada a Notificador => {exc.ToString()}");
                        throw exc;
                    }
                }
            }
            catch (Exception exc)
            {
                log.Error($"Error en la lamada a Notificador => {exc.ToString()}");
                throw exc;
            }
        }

        private static (string, string, string, string) GetConfiguration()
        {
            var UrlNotifier = ConfigurationManager.AppSettings["UrlNotifier"];
            var UserNotifier = ConfigurationManager.AppSettings["UserNotifier"];
            var PasswordNotifier = ConfigurationManager.AppSettings["PasswordNotifier"];
            var PathSendNotification = ConfigurationManager.AppSettings["PathSendNotification"];

            if (UrlNotifier == null || UrlNotifier.Length == 0
                || UserNotifier == null || UserNotifier.Length == 0
                || PasswordNotifier == null || PasswordNotifier.Length == 0
                || PathSendNotification == null || PathSendNotification.Length == 0)
            {
                log.Error("No se encontro parametrizacion de notificador en web.config");
                throw new Exception("No se encontro parametrizacion de notificador en web.config");
            }

            return (UrlNotifier, UserNotifier, PasswordNotifier, PathSendNotification);
        }

        public static string GenerateBodyEmail(BodyNotify.Email body)
        {
            try
            {
                var resourceName = "CapaCorreos.TemplateEmail.txt";
                var assembly = Assembly.GetExecutingAssembly();

                string template;

                using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                using (StreamReader reader = new StreamReader(stream))
                {
                    template = reader.ReadToEnd();
                }

                template = template.Replace("{{RUC}}", "0104118757001");
                template = template.Replace("{{PRODUCTO}}", body.Producto);
                template = template.Replace("{{NRO_COMPROBANTE}}", body.NroComprobante);
                template = template.Replace("{{REF_PRODUCTO}}", body.RefProducto);
                template = template.Replace("{{NOMBRE_SOCIO}}", body.NombreSocio);
                template = template.Replace("{{DNI_SOCIO}}", body.DniSocio);
                template = template.Replace("{{SUBTOTAL}}", body.SubTotal);
                template = template.Replace("{{COMISION}}", body.Comision);
                template = template.Replace("{{TOTAL}}", body.Total);
                template = template.Replace("{{FECHA_ACTUAL}}", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));

                return template;

            }
            catch (Exception exc)
            {
                log.Error($"Error al generar body email => {exc.ToString()}");
                throw exc;
            }

        }

        public static string GenerateBodySms(BodyNotify.Sms body)
        {
            try
            {
                var resourceName = "CapaCorreos.TemplateSms.txt";
                var assembly = Assembly.GetExecutingAssembly();

                string template;

                using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                using (StreamReader reader = new StreamReader(stream))
                {
                    template = reader.ReadToEnd();
                }

                template = template.Replace("{{PRODUCTO}}", body.Producto);
                template = template.Replace("{{SOCIO}}", body.NombreSocio);
                template = template.Replace("{{TOTAL}}", body.Total);

                return template;

            }
            catch (Exception exc)
            {
                log.Error($"Error al generar body sms => {exc.ToString()}");
                throw exc;
            }
        }

    }
}
