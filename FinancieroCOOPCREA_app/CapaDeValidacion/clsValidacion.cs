using System;
using System.Text;
using CapaDatosObjetos;
using System.Text.RegularExpressions;
using System.Diagnostics;
using System.Data;
using System.IO;
using System.Net.Mail;
using System.Net;
using System.Net.Mime;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;
using System.Web.UI.WebControls;
using SmartXLS;
using System.Globalization;

namespace CapaDeValidacion
{
    public class clsValidacion
    {
        public string ValidaFecha(string sNumFecha, string sFechaIni, string sFechaFinal, out string sMensajeError)
        {
            DateTime date;
            sMensajeError = "";

            if (sNumFecha == "1")
            {
                if (sFechaIni.Length != 0)
                {
                    if (!DateTime.TryParseExact(sFechaIni, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                    System.Globalization.DateTimeStyles.None, out date))
                    {
                        sMensajeError = "La fecha ingresada no tiene el formato correcto...(dd/MM/yyyy)";
                    }
                }
                else
                {
                    sMensajeError = "Tiene que Ingresar la Fecha...";
                }
            }
            else
            {
                if (sFechaIni.Length != 0 && sFechaFinal.Length != 0)
                {
                    if (Convert.ToDateTime(sFechaIni) <= Convert.ToDateTime(sFechaFinal))
                    {
                        if (!DateTime.TryParseExact(sFechaIni, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                        System.Globalization.DateTimeStyles.None, out date) || !DateTime.TryParseExact(sFechaFinal, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                        System.Globalization.DateTimeStyles.None, out date))
                        {
                            sMensajeError = "Una de las fecha no tiene el formato correcto...(dd/MM/yyyy)";
                        }
                    }
                    else
                    {
                        sMensajeError = "La fecha inicial no puede ser mayor a la fecha final...";
                    }
                }
                else
                {
                    sMensajeError = "Tiene que Ingresar las Fechas...";
                }
            }
            return sMensajeError;
        }

        public string ValidaHora(string sNumHoras, string sHoraInicial, string sHoraFinal, out string sMensajeError)
        {
            DateTime date;
            sMensajeError = "";

            if (sNumHoras == "1")
            {
                if (sHoraInicial.Length != 0)
                {
                    if (!DateTime.TryParseExact(sHoraInicial, "HH:mm", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                    System.Globalization.DateTimeStyles.None, out date))
                    {
                        sMensajeError = "La hora ingresada no tiene el formato correcto...(hh:mm)";
                    }
                }
                else
                {
                    sMensajeError = "Tiene que ingresar la hora...";
                }
            }
            else
            {
                if (sHoraInicial.Length != 0 && sHoraFinal.Length != 0)
                {
                    if (!DateTime.TryParseExact(sHoraInicial, "HH:mm", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                    System.Globalization.DateTimeStyles.None, out date) || !DateTime.TryParseExact(sHoraFinal, "HH:mm", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                    System.Globalization.DateTimeStyles.None, out date))
                    {
                        sMensajeError = "La hora inicial o final no tiene el formato correcto...(hh:mm)";
                    }
                }
                else
                {
                    sMensajeError = "Tiene que ingresar las horas...";
                }
            }
            return sMensajeError;
        }

        public string ValidaCedulaRUC(string CedulaRUC, objGeneral objGen, out string sMensajeError)
        {
            string spverr, sError;
            sMensajeError = "";

            if (CedulaRUC == "9999999999999")
            {
                return sMensajeError = "";
            }

            if (CedulaRUC.Length != 0)
            {
                if (CedulaRUC.Trim().Length <= 10)
                {
                    try
                    {
                        bool b = (new clsProcedimientosValidacion(objGen)).ValidaRUC_ID(CedulaRUC, out spverr, out sError);
                        if (spverr.Trim().Length != 0)
                        {
                            return sMensajeError = "MENSAJE BD : VALIDA CÉDULA <br>" + spverr;
                        }

                        if (sError.Length != 0)
                        {
                            return sMensajeError = "ERROR : VALIDA CÉDULA <br>" + sError;
                        }
                    }
                    catch (Exception ex)
                    {
                        return sMensajeError = "Exception : VALIDA IDENTIFICACIÓN CEDULA <br>" + ex;
                    }
                }
                else
                {
                    try
                    {
                        //VALIDA RUC
                        bool b = (new clsProcedimientosValidacion(objGen)).ValidaRUC_ID(CedulaRUC, out spverr, out sError);

                        if (spverr.Trim().Length != 0)
                        {
                            return sMensajeError = "MENSAJE BD : VALIDA RUC <br>" + spverr;
                        }

                        if (sError.Length != 0)
                        {
                            return sMensajeError = "ERROR : VALIDA RUC <br>" + sError;
                        }
                    }
                    catch (Exception ex)
                    {
                        return sMensajeError = "Exception : VALIDA IDENTIFICACIÓN RUC<br>" + ex;
                    }
                }
            }
            else
            {
                return sMensajeError = "Tiene que ingresar le Número de la Cédula...";
            }
            return sMensajeError;
        }

        public string sValidaEmail(string email, out string sMensajeError)
        {
            sMensajeError = "";
            try
            {
                String expresion;
                expresion = "\\w+([+.']\\w+)*@\\w+([.]\\w+)*\\.\\w+([.]\\w+)*";
                if (Regex.IsMatch(email, expresion))
                {
                    if (Regex.Replace(email, expresion, String.Empty).Length != 0)
                    {
                        return sMensajeError = "El Correo ingresado es incorrecto...";
                    }
                }
                else
                {
                    return sMensajeError = "El Correo ingresado es incorrecto...";
                }

                return sMensajeError;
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

                return sMensajeError = "Ha ocurrido un error al momento de Validar el Email." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea + "<br>" +
                                          "Nombre del Archivo: " + fileName;
            }
        }

        public bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                // Normalize the domain
                email = Regex.Replace(email, @"(@)(.+)$", DomainMapper,
                                      RegexOptions.None, TimeSpan.FromMilliseconds(200));

                // Examines the domain part of the email and normalizes it.
                string DomainMapper(Match match)
                {
                    // Use IdnMapping class to convert Unicode domain names.
                    var idn = new IdnMapping();

                    // Pull out and process domain name (throws ArgumentException on invalid)
                    string domainName = idn.GetAscii(match.Groups[2].Value);

                    return match.Groups[1].Value + domainName;
                }
            }
            catch (RegexMatchTimeoutException e)
            {
                return false;
            }
            catch (ArgumentException e)
            {
                return false;
            }

            try
            {
                return Regex.IsMatch(email,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                    RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250));
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
        }

        public string _validEmail(string email, out string sMensajerError)
        {
            sMensajerError = "";

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                if (addr.Address == email)
                    sMensajerError = "";
                else
                    sMensajerError = "El Correo ingresado es incorrecto.";

                return sMensajerError;
            }
            catch
            {
                return sMensajerError = "El Correo ingresado es incorrecto.";
            }
        }

        public void CargarArchivo(FileUpload FileUpLoad, string sFormatoArchivo, string ruta, out DataTable dt, out string sMensajeError, out string sEtiqueta)
        {
            sEtiqueta = "";
            sMensajeError = "";
            dt = null;

            try
            {
                if (FileUpLoad.HasFile)
                {
                    string ext = FileUpLoad.PostedFile.FileName;
                    ext = ext.Substring(ext.LastIndexOf(".") + 1).ToLower();
                    string[] formatos = new string[] { sFormatoArchivo };
                    if (Array.IndexOf(formatos, ext) < 0)
                    {
                        sEtiqueta = "MENSAJE";
                        sMensajeError = "El archivo no tiene el formato correcto. El Formato requerido es " + "." + sFormatoArchivo;
                    }
                    else
                    {
                        if (!Directory.Exists(ruta))
                            Directory.CreateDirectory(ruta);

                        string archivo = String.Format("{0}\\{1}", ruta, FileUpLoad.FileName);

                        FileUpLoad.SaveAs(archivo);

                        WorkBook m_book = new WorkBook();
                        m_book.readXLSX(archivo);

                        dt = m_book.ExportDataTable();

                        dt.Rows.RemoveAt(0);
                        for (int i = 0; i < dt.Columns.Count; i++)
                            dt.Columns[i].ColumnName = "C" + (i + 1).ToString();
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeError = "Tiene que seleccionar un archivo para realizar la carga";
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

                sEtiqueta = "Exception : CARGAR ARCHIVO";
                sMensajeError = "Ha ocurrido un error al momento de cargar el archivo" + "<br>" +
                                "Mensaje de Error: " + ex.Message + "<br>" +
                                "Número Línea: " + linea + "<br>" +
                                "Nombre del Archivo: " + fileName;
            }
        }

        public string RetornaColumnNameExcel(int columnNumber)
        {
            int dividend = columnNumber;
            string columnName = String.Empty;
            int modulo;
            while (dividend > 0)
            {
                modulo = (dividend - 1) % 26;
                columnName = Convert.ToChar(65 + modulo).ToString() + columnName;
                dividend = (int)((dividend - modulo) / 26);
            }
            return columnName;

        }

        public void dsDatos(string sCosulta, objGeneral objGen, out DataSet dsDatosConsulta, out string sMensajeError)
        {
            dsDatosConsulta = null;
            sMensajeError = "";
            string sError = "";

            try
            {
                dsDatosConsulta = ((new clsProcedimientosValidacion(objGen)).CargarDatosSql(sCosulta, out sError));
                if (sError.Length == 0)
                {
                    if (dsDatosConsulta.Tables[0].Rows.Count == 0)
                    {
                        sMensajeError = "No se ha encontrado ninguna información con los parametros enviados. Revisar la información.";
                    }
                }
                else
                {
                    sMensajeError = sError;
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

                sMensajeError = "Ha ocurrido un error al momento de obtener los datos de la plantilla." + "<br>" +
                                "Mensaje de Error: " + ex.Message + "<br>" +
                                "Número Línea: " + linea;
            }
        }

        public void EnvioCorreoElectronico(string sEmailDestino, string sAsunto, string sMensaje, string sTelefono, string sWebMail, string sWebMailPass,
                                           string sRemitente, string sSerCorreoSaliente, string sPuerto, string sSSL, string sRutasArchivos,
                                           string sRutaEncabezado, string sRutaPiePagina, out string sMensajeError, out string sEtiqueta)
        {
            sEtiqueta = "";
            sMensajeError = "";

            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(sWebMail, sRemitente, Encoding.UTF8);

                char[] delimiterCharsD = { ',' };
                string[] wordsDes = sEmailDestino.Split(delimiterCharsD);

                for (int i = 0; i < wordsDes.Length; i++)
                {
                    mail.To.Add(wordsDes[i]);
                }

                //Configurando el cliente SMTP
                SmtpClient client = new SmtpClient();
                client.Host = sSerCorreoSaliente;
                client.Port = Convert.ToInt16(sPuerto);
                client.EnableSsl = Convert.ToBoolean(sSSL);
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = true;
                client.Credentials = new NetworkCredential(sWebMail, sWebMailPass);
                MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes("Contenido de Comprobante Electronico."));//ESTE CODIGO PERMITE ENVIAR UN ARCHIVO ADJUNTO

                //Enviando correo
                mail.Subject = sAsunto;
                mail.IsBodyHtml = true;

                LinkedResource ImgEncabezado = new LinkedResource(sRutaEncabezado, MediaTypeNames.Image.Jpeg);
                ImgEncabezado.ContentId = "ImagenEncabezado";

                LinkedResource ImgPiePagina = new LinkedResource(sRutaPiePagina, MediaTypeNames.Image.Jpeg);
                ImgPiePagina.ContentId = "ImagenPiePagina";

                string IMG = "<table style=" + "width:100%" + "> " +
                                 "<tr> " +
                                   "<td style=" + "text-align:center" + "> " +
                                      "<img src='cid:ImagenEncabezado'  width='100%' height='150'/> " +
                                   "</td> " +
                                 "</tr> " +
                              "</table>" +
                              " <br><br><br>" +
                              "<table>" +
                                  "<tr> " +
                                      "<td style=" + "text-align:justify" + "> " +
                                         sMensaje + "<br><br>" +
                                      "</td> " +
                                  "</tr>" +
                                  "<tr>" +
                                      "<td> " +
                                         "Telefono: " + sTelefono + "<br><br>" +
                                      "</td> " +
                                  "</tr>" +
                                  "<tr>" +
                                      "<td> " +
                                         "Fecha de Envio: " + System.DateTime.Now +
                                      "</td> " +
                                  "</tr> " +
                              "</table>" +
                              "<br><br><br>" +
                              "<table style=" + "width:100%" + "> " +
                              "<tr> " +
                                   "<td style=" + "text-align:center" + "> " +
                                      "<img src='cid:ImagenPiePagina' width='100%' height='300' /> " +
                                      "<p>Desarrollado por <a href='http://www.vimasistem.com/'><img src='http://vimasistem.com/imgs/logoVima.png' width='10%'></a></p>" +
                                      "</td> " +
                                 "</tr> " +
                              "</table>";


                /*AlternateView ImageEn = AlternateView.CreateAlternateViewFromString(IMG, Encoding.UTF8, MediaTypeNames.Text.Html);
                mail.AlternateViews.Add(ImageEn);*/

                AlternateView ImageEn = AlternateView.CreateAlternateViewFromString(IMG, Encoding.UTF8, MediaTypeNames.Text.Html);
                AlternateView ImagePiePag = AlternateView.CreateAlternateViewFromString(IMG, Encoding.UTF8, MediaTypeNames.Text.Html);


                ImageEn.LinkedResources.Add(ImgEncabezado);
                ImagePiePag.LinkedResources.Add(ImgPiePagina);

                //mail.AlternateViews.Add(Text);
                mail.AlternateViews.Add(ImageEn);
                mail.AlternateViews.Add(ImagePiePag);


                if (sRutasArchivos.Length != 0)
                {
                    char[] delimiterChars = { ',' };
                    string[] words = sRutasArchivos.Split(delimiterChars);

                    for (int i = 0; i < words.Length; i++)
                    {
                        //ES PARA AGREGAR EL ARCHIVO ADJUNTO
                        mail.Attachments.Add(new Attachment(words[i]));
                    }
                }

                ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
                {
                    return true;
                };

                client.Send(mail);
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

                sEtiqueta = "Exception : ENVIAR CORREO";
                sMensajeError = "Ha ocurrido un error al momento de enviar el correo electrónico" + "<br>" +
                                "Mensaje de Error: " + ex + "<br>" +
                                "Número Línea: " + linea;
            }
        }

        public void envioCorreo(objGeneral objGen,string sCodigoPlantilla,string sCuerpo, string sName, string sEmailDestino, string sRemitente, string sSSL, 
                                string sRutasArchivos,out string sMensajeError, out string sEtiqueta)
        {
            sEtiqueta = "";
            sMensajeError = "";

            try
            {
                DataSet dsDatosEmail = ((new clsProcedimientosValidacion(objGen)).CargarDatosSql("select * from Conf_Plantillas_Envio_Correos where codigo_mail=" + sCodigoPlantilla, out sMensajeError));
                if (sMensajeError.Length == 0)
                {
                    if (dsDatosEmail.Tables[0].Rows.Count == 0)
                    {
                        sMensajeError = "No existe configurado la información en la plantilla de correos.";
                        return;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR: CONFIGURACIÓN CORREO";
                    return;
                }

                string sCorreos = sEmailDestino;
                string sContenido = dsDatosEmail.Tables[0].Rows[0]["CUERPO"].ToString();
                sContenido = sContenido.Replace("pv_cuerpo", sCuerpo);
                sContenido = sContenido.Replace("pv_name", sName);

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(dsDatosEmail.Tables[0].Rows[0]["CORREO_ENVIA"].ToString(), sRemitente, Encoding.UTF8);

                char[] delimiterCharsD = { ',' };
                string[] wordsDes = sEmailDestino.Split(delimiterCharsD);

                for (int i = 0; i < wordsDes.Length; i++)
                {
                    mail.To.Add(wordsDes[i]);
                }

                //Configurando el cliente SMTP
                SmtpClient client = new SmtpClient();
                client.Host = dsDatosEmail.Tables[0].Rows[0]["SERVIDOR_CORREO_SALIENTE"].ToString();
                client.Port = Convert.ToInt16(dsDatosEmail.Tables[0].Rows[0]["PUERTO"].ToString());
                client.EnableSsl = Convert.ToBoolean(sSSL);
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = true;
                client.Credentials = new NetworkCredential(dsDatosEmail.Tables[0].Rows[0]["CORREO_ENVIA"].ToString(), dsDatosEmail.Tables[0].Rows[0]["CONTRASENA"].ToString());
                //MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes("Contenido de Comprobante Electronico."));//ESTE CODIGO PERMITE ENVIAR UN ARCHIVO ADJUNTO

                //Enviando correo
                mail.Subject = dsDatosEmail.Tables[0].Rows[0]["ASUNTO"].ToString();
                mail.IsBodyHtml = true;

                AlternateView ImageEn = AlternateView.CreateAlternateViewFromString(sContenido, Encoding.UTF8, MediaTypeNames.Text.Html);
                
                mail.AlternateViews.Add(ImageEn);

                if (sRutasArchivos.Length != 0)
                {
                    char[] delimiterChars = { ',' };
                    string[] words = sRutasArchivos.Split(delimiterChars);

                    for (int i = 0; i < words.Length; i++)
                    {
                        //ES PARA AGREGAR EL ARCHIVO ADJUNTO
                        mail.Attachments.Add(new Attachment(words[i]));
                    }
                }

                ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
                {
                    return true;
                };

                client.Send(mail);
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

                sEtiqueta = "Exception : ENVIAR CORREO";
                sMensajeError = "Ha ocurrido un error al momento de enviar el correo electrónico" + "<br>" +
                                "Mensaje de Error: " + ex + "<br>" +
                                "Número Línea: " + linea;
            }
        }



        public void envioCorreoCargoEncargo(objGeneral objGen, string sCodigoPlantilla, string sCuerpo, string sName, string sEmailDestino, string sRemitente, string sSSL,
                                string sRutasArchivos, out string sMensajeError, out string sEtiqueta)
        {
            sEtiqueta = "";
            sMensajeError = "";

            try
            {
                DataSet dsDatosEmail = ((new clsProcedimientosValidacion(objGen)).CargarDatosSql("select * from Conf_Plantillas_Envio_Correos where codigo_mail=" + sCodigoPlantilla, out sMensajeError));
                if (sMensajeError.Length == 0)
                {
                    if (dsDatosEmail.Tables[0].Rows.Count == 0)
                    {
                        sMensajeError = "No existe configurado la información en la plantilla de correos.";
                        return;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR: CONFIGURACIÓN CORREO";
                    return;
                }

                string sCorreos = sEmailDestino;
                string sContenido = dsDatosEmail.Tables[0].Rows[0]["CUERPO"].ToString();
                sContenido = sContenido.Replace("encabezado", dsDatosEmail.Tables[0].Rows[0]["IMAGEN_ENCABEZADO_EMPRESA"].ToString());
                sContenido = sContenido.Replace("pv_cuerpo", sCuerpo);
                sContenido = sContenido.Replace("pv_name", sName);

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(dsDatosEmail.Tables[0].Rows[0]["CORREO_ENVIA"].ToString(), sRemitente, Encoding.UTF8);

                char[] delimiterCharsD = { ',' };
                string[] wordsDes = sEmailDestino.Split(delimiterCharsD);

                for (int i = 0; i < wordsDes.Length; i++)
                {
                    mail.To.Add(wordsDes[i]);
                }

                //Configurando el cliente SMTP
                SmtpClient client = new SmtpClient();
                client.Host = dsDatosEmail.Tables[0].Rows[0]["SERVIDOR_CORREO_SALIENTE"].ToString();
                client.Port = Convert.ToInt16(dsDatosEmail.Tables[0].Rows[0]["PUERTO"].ToString());
                client.EnableSsl = Convert.ToBoolean(sSSL);
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = true;
                client.Credentials = new NetworkCredential(dsDatosEmail.Tables[0].Rows[0]["CORREO_ENVIA"].ToString(), dsDatosEmail.Tables[0].Rows[0]["CONTRASENA"].ToString());
                //MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes("Contenido de Comprobante Electronico."));//ESTE CODIGO PERMITE ENVIAR UN ARCHIVO ADJUNTO

                //Enviando correo
                mail.Subject = dsDatosEmail.Tables[0].Rows[0]["ASUNTO"].ToString();
                mail.IsBodyHtml = true;

                AlternateView ImageEn = AlternateView.CreateAlternateViewFromString(sContenido, Encoding.UTF8, MediaTypeNames.Text.Html);

                mail.AlternateViews.Add(ImageEn);

                if (sRutasArchivos.Length != 0)
                {
                    char[] delimiterChars = { ',' };
                    string[] words = sRutasArchivos.Split(delimiterChars);

                    for (int i = 0; i < words.Length; i++)
                    {
                        //ES PARA AGREGAR EL ARCHIVO ADJUNTO
                        mail.Attachments.Add(new Attachment(words[i]));
                    }
                }

                ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
                {
                    return true;
                };

                client.Send(mail);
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

                sEtiqueta = "Exception : ENVIAR CORREO";
                sMensajeError = "Ha ocurrido un error al momento de enviar el correo electrónico" + "<br>" +
                                "Mensaje de Error: " + ex + "<br>" +
                                "Número Línea: " + linea;
            }
        }

        public void GuardarAuditoriaSistema(objGeneral objGen, objUsario objUsuario, string sCodigoOpcion, string sNombreforma, string sDescripcionError, string sMensajeError, out string sMensajeErrorAudi, out string sEtiqueta)
        {
            string sPvError, sError;

            sEtiqueta = "";
            sMensajeErrorAudi = "";

            try
            {
                if ((new clsProcedimientosValidacion(objGen)).GuardarAudiSistema(sCodigoOpcion, sNombreforma, sDescripcionError, sMensajeError,
                                                              objUsuario.SCodigoUser, objUsuario.SCodigoEmp, objUsuario.SCodSuc, objUsuario.SCodAge, objUsuario.SNombreMaquina, out sPvError, out sError))
                {
                    if (sPvError.Length != 0)
                    {
                        sEtiqueta = "MENSAJE BD : AUDITORIA";
                        sMensajeErrorAudi = sPvError;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : AUDITORIA";
                    sMensajeErrorAudi = sError;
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

                sMensajeErrorAudi = "Ha ocurrido un error al momento de guardar la auditoria." + "<br>" +
                                    "Mensaje de Error: " + ex.Message + "<br>" +
                                    "Número Línea: " + linea;
            }
        }

        public void guardaErroresSisFinan(objGeneral objGen, objUsario objUsuario, string sCodigoOpcion, string sNombreforma, string sReferencia, string sCodigoSocio, string sTipoError, string sMensajeError, out string sCodigoErrorOUT, out string sMensaje,out string sMensajeErrorAudi, out string sEtiqueta)
        {
            string sPvError, sError, sCodigoError,sCodigoEmpresa, sCodigoSucursal, sCodigoAgencia, sCodigoUsuario,sNombreMaquina, sMensajeInfo;
            int sErrorORA = 0, sMensajeBD = 0;


            sEtiqueta = "";
            sMensajeErrorAudi = "";
            sCodigoErrorOUT = "";
            sMensaje = "";

            try
            {
                //--Buscamos si es un error del ORACLE
                //--Realizamos esta busqueda porque existen mensajes de restriccion que se presentan al usuario.
                sMensajeBD = sTipoError.ToUpper().IndexOf("MENSAJE_BD", 0);
                if (sMensajeBD >= 0)
                {
                    sErrorORA = sMensajeError.ToUpper().IndexOf("ORA-", 0);

                    if (sErrorORA < 0)
                    {
                        sMensaje = sMensajeError;
                        return;
                    }
                }

                if (objUsuario == null)
                {
                    sCodigoUsuario = "3";
                    sCodigoEmpresa = "1";
                    sCodigoSucursal = "1";
                    sCodigoAgencia = "1";
                    sNombreMaquina = "SERVER_FINAN";
                }
                else
                {
                    sCodigoUsuario = objUsuario.SCodigoUser;
                    sCodigoEmpresa = objUsuario.SCodigoEmp;
                    sCodigoSucursal = objUsuario.SCodSuc;
                    sCodigoAgencia = objUsuario.SCodAge;
                    sNombreMaquina = objUsuario.SNombreMaquina;

                }

                if ((new clsProcedimientosValidacion(objGen)).guardaErroresSistema(sCodigoOpcion, sNombreforma, sReferencia,sCodigoSocio,sTipoError, sMensajeError,
                                                              sCodigoUsuario, sCodigoEmpresa, sCodigoSucursal, sCodigoAgencia, sNombreMaquina,
                                                              out sCodigoError,out sMensajeInfo, out sPvError, out sError))
                {
                    if (sPvError.Length == 0)
                    {
                        sMensaje = sMensajeInfo;
                        sCodigoErrorOUT = sCodigoError;
                    }
                    else
                    {
                        sEtiqueta = "MENSAJE BD : AUDITORIA";
                        sMensajeErrorAudi = sPvError;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : AUDITORIA";
                    sMensajeErrorAudi = sError;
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

                sMensajeErrorAudi = "Ha ocurrido un error al momento de guardar la auditoria." + "<br>" +
                                    "Mensaje de Error: " + ex.Message + "<br>" +
                                    "Número Línea: " + linea;
            }
        }

        public void guardaInfoSistema(objGeneral objGen, objUsario objUsuario, string cuenNumeroCuenta, string codigoProducto, string codigoSocio, string codigoOpcion, string referencia, string proceso, out string sMensajeErrorAudi, out string sEtiqueta)
        {
            string sPvError, sError;


            sEtiqueta = "";
            sMensajeErrorAudi = "";

            try
            {
                if ((new clsProcedimientosValidacion(objGen)).guardaAuditoriaProcesos(objUsuario.SCodigoUser, cuenNumeroCuenta, codigoProducto, objUsuario.SNombreMaquina, codigoSocio,
                                                                                      objUsuario.SCodSuc, codigoOpcion, referencia, proceso, out sPvError, out sError))
                {
                    if (sPvError.Length != 0)
                    {
                        sEtiqueta = "MENSAJE_BD : AUDI.INFO.SIS";
                        sMensajeErrorAudi = sPvError;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : AUDI.INFO.SIS";
                    sMensajeErrorAudi = sError;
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

                sEtiqueta = "ERROR : AUDI.INFO.SIS";
                sMensajeErrorAudi = "Ha ocurrido un error al momento de guardar la auditoria." + "<br>" +
                                    "Mensaje de Error: " + ex + "<br>" +
                                    "Número Línea: " + linea;
            }
        }
    }
}
