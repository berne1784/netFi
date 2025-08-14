using CapaCorreos;
using CapaDatosExtremeMediator.Modelos.Generales;
using CapaDatosExtremeMediator.Modelos.Notificaciones;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaRepositoryDB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosExtremeMediator
{
    public class clsEnvioNotificaciones : clsConectar
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public clsEnvioNotificaciones(objGeneral obj)
       : base(obj)
        { }
        public void sendMailSMSServicios(string MensajeCore, string tieneReverso, string nombreEntidad, string secuenciaPago, string valorComision, string totalPagarSinComision, string totalPago,
                                        string nombreContribuyente, string identificacionContribuyente, string codigoSocio, List<rubrosPagar> rubrosList, bool voucher)
		{
            DataNotificacionEmailSms dataEmailSms = new DataNotificacionEmailSms();
            dataEmailSms.mensajeRespuesta = MensajeCore;
            dataEmailSms.tieneReverso = tieneReverso;
            dataEmailSms.nombreEntidad = "Pago de Servicio: " + nombreEntidad;
            dataEmailSms.secuenciaPago = secuenciaPago;
            //dataEmailSms.referencia = rubros1.DeudaId + " - " + rubros1.descripcion;
            dataEmailSms.valorComision = valorComision;
            dataEmailSms.totalPagarSinComision = totalPagarSinComision;
            dataEmailSms.totalPago = totalPago;
            dataEmailSms.nombreSocio = nombreContribuyente;
            dataEmailSms.cedulaSocio = identificacionContribuyente;
            dataEmailSms.codigoSocio = codigoSocio;
            dataEmailSms.encabezado = "Comprobante de Recaudaci&oacute;n.";
            dataEmailSms.voucher = voucher;
            dataEmailSms.rubros = rubrosList;

            sendMailSMS(dataEmailSms);
        }
        protected void sendMailSMS(DataNotificacionEmailSms dataEmailSms)
        {
            #region Notificacion vía email y sms

            //Notificar Email y sms
            string nombreProducto = dataEmailSms.nombreEntidad;
            string nombreProductoSms = string.Empty;
            string nombreProductoEmail = string.Empty;
            string encabezado = dataEmailSms.encabezado;
            bool voucher = dataEmailSms.voucher;

            if (nombreProducto != null && !nombreProducto.Equals(""))
            {
                nombreProductoSms = nombreProducto;
                nombreProductoEmail = nombreProducto;
            }
            else
            {
                nombreProducto = "Pago Servicios";
            }

            log.Info("Notificación Pago Servicio => Entidad: " + nombreProducto);

            CapaCorreos.Model.BodyNotify.Email bodyEmail = null;
            CapaCorreos.Model.BodyNotify.Sms bodySms = null;
            for (int i = 0; i < dataEmailSms.rubros.Count; i++)
            {
                // Parametros de cuerpos notificacion 
                bodyEmail = new CapaCorreos.Model.BodyNotify.Email
                {
                    NroComprobante = dataEmailSms.secuenciaPago,
                    RefProducto = dataEmailSms.rubros[i].DeudaId + " - " + dataEmailSms.rubros[i].descripcion,
                    Producto = nombreProductoEmail,
                    Comision = Convert.ToDecimal(dataEmailSms.valorComision).ToString("###,##0.00") /*valorComision.ToString("0.00")*/,
                    SubTotal = Convert.ToDecimal(dataEmailSms.totalPagarSinComision).ToString("###,##0.00"),
                    Total = Convert.ToDecimal(dataEmailSms.totalPago).ToString("###,##0.00"),
                    NombreSocio = $"{dataEmailSms.nombreSocio}",
                    DniSocio = $"{dataEmailSms.cedulaSocio}"
                };

                bodySms = new CapaCorreos.Model.BodyNotify.Sms
                {
                    Producto = nombreProductoSms,
                    NombreSocio = $"{dataEmailSms.nombreSocio}",
                    Total = Convert.ToDecimal(dataEmailSms.totalPago).ToString("###,##0.00")
                };
            }

            try
            {
                CapaCorreos.Model.Request.Mail mail = new CapaCorreos.Model.Request.Mail()
                {
                    Subject = $"{nombreProducto}",
                    Title = $"{encabezado}",
                    Body = CapaCorreos.Notificador.GenerateBodyEmail(bodyEmail),
                    Voucher = voucher,
                    PartnerName = $"{dataEmailSms.nombreSocio}",
                };

                CapaCorreos.Model.Request.Sms sms = new CapaCorreos.Model.Request.Sms()
                {
                    CodigoSocio = dataEmailSms.codigoSocio.ToString(),
                    TextMessage = CapaCorreos.Notificador.GenerateBodySms(bodySms)
                };

                CapaCorreos.Model.Request modelNotifier = new CapaCorreos.Model.Request()
                {
                    mail = mail,
                    sms = sms,
                };
                
                CapaCorreos.Notificador.sendNotificationBackground(modelNotifier, cn);

            }
            catch (Exception exc)
            {
                log.Error(exc.ToString());

            }
            #endregion Notificacion vía email y sms
        }
    }
}
