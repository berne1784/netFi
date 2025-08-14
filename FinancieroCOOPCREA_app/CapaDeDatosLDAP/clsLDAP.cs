using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeValidacion;
using RestSharp;
using Newtonsoft.Json.Linq;
using System.Configuration;
using System.Web.Script.Serialization;
using CapaDeDatosSeguridades;
using clsEncryptAES = CapaDeDatosSeguridades.clsEncryptAES;

namespace CapaDeDatosLDAP
{
    public class clsLDAP
    {
        string sError;
        public void ConsumoLDAP(string sURL, out string sDatos, out string sExeptionWS)
        {
            sDatos = "";
            sExeptionWS = "";

            try
            {
                using (var client = new HttpClient())
                {
                    var responseTask = client.GetAsync(sURL);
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

                sExeptionWS = "Exception : API - " + ex.Message + ". Número de Línea: " + linea;
            }
        }

        public static void ADAuth(string url, string user, string password, out string sDatos, out string sExeptionWS)
        {
            sDatos = "";
            sExeptionWS = "";
            loginUsuarioRequest sUserPass = new loginUsuarioRequest();
            try
            {
                //Encriptar la data enviada
                sUserPass.usuario = clsEncryptAES.EncryptStringAES(user);
                sUserPass.clave = clsEncryptAES.EncryptStringAES(password);

                var sDatosRequest = new JavaScriptSerializer().Serialize(sUserPass);
                JObject json = JObject.Parse(sDatosRequest);

                IRestResponse response = Utils.HttpPostSend(url, json);

                if (response.Content.Length == 0)
                {
                    sExeptionWS = "No se encontró la respuesta, esto se debe a un problema de conectividad." + response.StatusCode + response.ErrorMessage.ToString();
                }
                sDatos = response.Content;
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

                sExeptionWS = "Exception : API - " + ex.Message + ". Número de Línea: " + linea;
            }
        }

        public void ConsultaLDAPNew(string sURL, out string sDatos, out string sExeptionWS)
        {
            sDatos = "";
            sExeptionWS = "";

            try
            {
                var client = new RestClient(sURL);
                client.Timeout = -1;
                var request = new RestRequest(Method.GET);

                IRestResponse response = client.Execute(request);

                string content = response.Content;
                sDatos = content;

                if (sDatos.Length == 0)
                {
                    sExeptionWS = "No se encontró la respuesta, esto se debe a un problema de conectividad." + response.StatusCode + response.ErrorMessage.ToString();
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
        public void sDatosUsuario(objGeneral objGen, string sCodigoUsuario, string sContrasena, out string sDatosJSON, out string sMensajeError)
        {
            clsJSON sJson = new clsJSON();
            Data sData = new Data();
            sDatosJSON = "";
            sMensajeError = "";

            string sURL = "", sUsuarioLDAP = "";
            try
            {
                DataSet dsDatosUSR = ((new clsInformacion(objGen)).CargarDatosSql("select * from sifv_usuarios_sistema where codigo_usuario=" + sCodigoUsuario, out sError));
                if (sError.Length == 0)
                {
                    string user = dsDatosUSR.Tables[0].Rows[0]["USER_DIRECTORIO_ACTIVO"].ToString();
                    if (dsDatosUSR.Tables[0].Rows.Count != 0)
                    {
                        //string user = dsDatosUSR.Tables[0].Rows[0]["USER_DIRECTORIO_ACTIVO"].ToString();
                        switch (user)
                        {
                            case "":
                                sMensajeError = "No se ha encontrado el usuario. Por favor actualice su información.";
                                break;
                            case "OK":
                                sJson.error = "0";
                                sJson.mensaje = "SUCESS";
                                sData._id = "1";
                                sData.descripcion = "OK";
                                sJson.data = sData;
                                string str = new JavaScriptSerializer().Serialize((object)sJson);
                                sDatosJSON = str;
                                break;
                            default:
                                clsLDAP.ADAuth(ConfigurationManager.AppSettings["UrlServiciosEnLinea"] /*+ ConfigurationManager.AppSettings["PathADAuth"]*/, user, sContrasena, out sDatosJSON, out sMensajeError);
                                if (sMensajeError.Length == 0)
                                    break;
                                break;
                        }

                    }
                    else
                    {
                        sMensajeError = "No se ha encontrado ningun registro con el usuario seleccionado...";
                        return;
                    }
                }
                else
                {
                    sMensajeError = "ERROR : DATOS USUARIO" + sError;
                    return;
                }
                if (sMensajeError.Length != 0)
                {
                    return;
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

                sMensajeError = "Exception : DATOS " + ex.Message + "Número de Línea: " + linea;
            }
        }
    }
}
