using CapaDeDatosCommons;
using CapaDeDatosCommons.Models.ApiCrea;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.Script.Serialization;

/// <summary>
/// Descripción breve de WsCallApiCrea
/// </summary>
namespace CapaDeDatosCommons
{
    public class WsCallApiCrea
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public WsCallApiCrea()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        //--Metodo que devuelve todo el JSON que responde el API de CREA. Agregado por Adrian Carchipulla
        public T MethodPostGeneric<T>(string token, string sURL, string jsonRequest, string codigoSocio, string istoken = "S")
        {
            log.Info($">>>SOCIO: {codigoSocio} >>>METHOD: POST >>>ENDPOINT: {sURL} >>>REQUEST.JSON: {jsonRequest}\n");
            string content = "";
            T resptObject = default(T);
            try
            {
                var client = new RestClient(sURL);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");
                if (istoken == "S")
                    request.AddHeader("Authorization", "Bearer " + token);
                request.AddParameter("application/json", "" + jsonRequest + "", ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                content = response.Content;

                resptObject = new JavaScriptSerializer().Deserialize<T>(content);

                log.Info($">>>SOCIO: {codigoSocio} >>>METHOD: POST >>>ENDPOINT: {sURL} >>>RESPONSE.JSON: {content}\n");

                return resptObject;
            }
            catch (Exception ex)
            {
                log.Error($">>>EXCEPTION: {ex} >>>METHOD: POST >>>ENDPOINT: {sURL} >>>RESPONSE.JSON: {content} \n");

                return resptObject;
            }
        }

        public T MethodGetGeneric<T>(string token, string sURL, string jsonRequest, string codigoSocio, string istoken = "S")
        {
            log.Info($">>>SOCIO: {codigoSocio} >>>METHOD: GET >>>ENDPOINT: {sURL} >>>REQUEST.JSON: {jsonRequest}\n");
            string content = "";
            T resptObject = default(T);
            try
            {
                var client = new RestClient(sURL);
                client.Timeout = -1;
                var request = new RestRequest(Method.GET);

                request.AddHeader("Content-Type", "application/json");
                if (istoken == "S")
                    request.AddHeader("Authorization", "Bearer " + token);

                IRestResponse response = null;

                //--Aplica sin JSONREQUEST
                if (jsonRequest.Length == 0)
                {
                    request.AddParameter("application/json", ParameterType.RequestBody);
                    response = client.Execute(request);
                }
                else
                {
                    request.AddParameter("application/json", "" + jsonRequest + "", ParameterType.RequestBody);
                    response = client.Execute(request);
                }

                content = response.Content;

                resptObject = new JavaScriptSerializer().Deserialize<T>(content);

                log.Info($">>>SOCIO: {codigoSocio} >>>METHOD: GET >>>ENDPOINT: {sURL} >>>RESPONSE.JSON: {content}\n");

                return resptObject;
            }
            catch (Exception ex)
            {
                log.Error($">>>EXCEPTION: {ex} >>>METHOD: GET >>>ENDPOINT: {sURL} >>>RESPONSE.JSON: {content} \n");

                return resptObject;
            }
        }

        public clsRespuestasJSON MethodPostNotPayload(string token, string sURL, string jsonRequest, string codigoSocio, string istoken = "S")
        {
            log.Info($">>>SOCIO: {codigoSocio} >>>METHOD: POST >>>ENDPOINT: {sURL} >>>REQUEST.JSON: {jsonRequest}\n");
            clsRespuestasJSON respJson = new clsRespuestasJSON();
            string content = "";

            try
            {
                var client = new RestClient(sURL);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");
                if (istoken == "S")
                    request.AddHeader("Authorization", "Bearer " + token);
                request.AddParameter("application/json", "" + jsonRequest + "", ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                content = response.Content;
                respJson = new JavaScriptSerializer().Deserialize<clsRespuestasJSON>(content);

                log.Info(">>>SOCIO: " + codigoSocio + " >>>ENDPOINT: " + sURL + " >>>RESP.JSON: " + content + "\n");
                return respJson;
            }
            catch (Exception ex)
            {
                log.Error($">>EXCEPTION: {ex}, >>ENDPOINT: {sURL}, >>RESP.JSON: {content} \n");

                return null;
            }
        }

        //--Metodo que devuelve todo el JSON que responde el API de CREA
        public String GetJsonRespMethodPost(string token, string sURL, string sParametros, string codigoSocio, out clsRespuestasJSON respJson, string istoken = "S")
        {
            respJson = new clsRespuestasJSON();
            string content = "";
            string JSON = "";
            try
            {
                var client = new RestClient(sURL);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");
                if (istoken == "S")
                    request.AddHeader("Authorization", "Bearer " + token);
                request.AddParameter("application/json", "" + sParametros + "", ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                content = response.Content;
                JSON = content;

                string sRespuesta = getStringBetween(content, "\"sRespuesta\"" + ":{", "}");
                sRespuesta = "{" + sRespuesta + "}";
                //log.Info(sRespuesta);
                var resp = new clsRespuestasJSON();
                var sDatosLDAP = new JavaScriptSerializer().Deserialize<clsRespuestasJSON>(sRespuesta);


                respJson.CodigoError = sDatosLDAP.CodigoError;
                respJson.DescripcionError = sDatosLDAP.DescripcionError;
                respJson.TipoError = sDatosLDAP.TipoError;

                if (respJson.CodigoError == null)
                    respJson.CodigoError = "";

                if (respJson.TipoError == null)
                    respJson.TipoError = "";

                if (respJson.DescripcionError == null || respJson.DescripcionError.ToLower() == "null")
                    respJson.DescripcionError = "";

                log.Info("SOCIO: " + codigoSocio + " |ENDPOINT: " + sURL + " |CODIGO RESPUESTA: " + respJson.CodigoError + " |TIPO ERROR: " + respJson.TipoError + " |DESC.ERROR: " + respJson.DescripcionError + " |RESP.JSON: " + content + "\n\n");
                return JSON;
            }
            catch (Exception ex)
            {
                log.Error($">>EXCEPTION: {ex}, >>ENDPOINT: {sURL}, >>RESP.JSON: {content} \n");

                return JSON;
            }
        }

        /*
         * @param: endpoint => CreaService.svc/CuentasOrigen
         * Esta compuesto por: Nombre_Service.svc/Nombre_Metodo
         */
        public string GetURL(string endpoint)
        {
            string url = ConfigurationManager.AppSettings["urlWsMovil"] + endpoint;
            return url;
        }

        /**
         * Este metodo se utiliza cuando el JSON que devuelve el API es de tipo: WebMessageBodyStyle.Wrapped
         * Ejemplo de JSON: 
         * {
                "ConsultaParametroSistemaResult": {
                    "sPayload": {
                        "sCodigoCanal": "1",
                        "sCodigoParametroSistema": "54",
                        "sCodigoPoducto": "101",
                        "sDescripcion": "Parametrizacion para Habilitar o Deshabilitar los servicios de TC. Habilitado Movimientos, Detalles, Estado Cuenta, Avances, Diferidos y Pagos",
                        "sIdParametroSistema": "HABILITAROPCIONESTC",
                        "sTipo": "T",
                        "sValorFecha": "",
                        "sValorNumero": "",
                        "sValorTexto": "PAGOS:1||AVANCES:1||DIFERIDOS:1||PREMIOS:0||MOVIMIENTOS:1||AUTORIZACION:0||ESTADOCTA:1||DETALLESTC:1"
                    },
                    "sRespuesta": {
                        "CodigoError": "0",
                        "DescripcionError": null,
                        "TipoError": "OK"
                    }
                }
            }
         * El parametro result = ConsultaParametroSistemaResult
         *
         */
        public String SplitJsonResult(string json, string result)
        {
            string resp;
            try
            {
                int iposY = 0;
                int iposX = 0;
                string resultAux = "{\"" + result + "\":";
                iposX = json.IndexOf(resultAux) + resultAux.Length;
                iposY = json.Length - 1;
                json = json.Substring(iposX, iposY - iposX);
                resp = json;
                //log.Info("SPLIT: NEW_JSON...:" + resp + "\n\n");
                return resp;
            }
            catch (Exception ex)
            {
                log.Error("Exception: Ah ocurrido un error al realizar SPLIT del JSON...:" + ex + "\n");
                return json;
            }
        }

        /**
         * Metodo para extrear una cadena
         **/
        public static string getStringBetween(string Source, string Start, string End)
        {
            string result = "";
            if (Source.Contains(Start) && Source.Contains(End))
            {
                int StartIndex = Source.IndexOf(Start, 0) + Start.Length;
                int EndIndex = Source.IndexOf(End, StartIndex);
                result = Source.Substring(StartIndex, EndIndex - StartIndex);
                return result;
            }

            return result;
        }

        public string getTokenUsrApplication(out string sError)
        {
            string token = null;
            string content = "";
            sError = "";
            string usuario, rol;
            string url = this.GetURL("CommonsService.svc/LoginUsrApp");
            try
            {
                usuario = ConfigurationManager.AppSettings["usrAppApiCrea"];
                rol = ConfigurationManager.AppSettings["rolUsrAppApiCrea"];

                var requestUsuario = new RequestUsuario() { sUser = usuario, sRol = rol };
                var sParametros = new JavaScriptSerializer().Serialize(requestUsuario);

                var client = new RestClient(url);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");

                request.AddParameter("application/json", "" + sParametros + "", ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                var respTokenUsr = new JavaScriptSerializer().Deserialize<UsuarioAplicacion>(response.Content);

                if (respTokenUsr.Respuesta.CodigoError == "0")
                {
                    token = respTokenUsr.Usuario.JWT;
                }
                else
                {
                    log.Info("ERROR GET TOKEN: >>>ERROR: " + respTokenUsr.Respuesta.Mensaje + " >>>USUARIO: " + usuario + "\n");
                    sError = "Error al verificar el usuario de aplicación, " + usuario + ". Informe a Sistemas.";
                }

                return token;
            }
            catch (Exception ex)
            {
                sError = "Error al verificar el usuario de aplicación. Informe a Sistemas.";
                log.Error($">>EXCEPTION: {ex}, >>ENDPOINT: {url}, >>RESP.JSON: {content} \n");
            }

            return token;
        }

        public string getTokenUsrApplication(string usuario, string rol)
        {
            string token = null;
            string content = "";
            string url = this.GetURL("CommonsService.svc/LoginUsrApp");
            try
            {
                var requestUsuario = new RequestUsuario() { sUser = usuario, sRol = rol };
                var sParametros = new JavaScriptSerializer().Serialize(requestUsuario);

                var client = new RestClient(url);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");

                request.AddParameter("application/json", "" + sParametros + "", ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                var respTokenUsr = new JavaScriptSerializer().Deserialize<UsuarioAplicacion>(response.Content);

                if (respTokenUsr.Respuesta.CodigoError == "0")
                {
                    token = respTokenUsr.Usuario.JWT;
                }
                else
                {
                    log.Info("ERROR GET TOKEN: >>>ERROR: " + respTokenUsr.Respuesta.Mensaje + " >>>USUARIO: " + usuario + "\n");
                }

                return token;
            }
            catch (Exception ex)
            {
                log.Error($">>EXCEPTION: {ex}, >>ENDPOINT: {url}, >>RESP.JSON: {content} \n");
            }

            return token;
        }

    }
}
