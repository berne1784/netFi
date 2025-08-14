using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;

/// <summary>
/// Descripción breve de clsCallApiCrea
/// </summary>
public class clsCallApiCrea
{
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    public clsCallApiCrea()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    public T ConsultMethodPost<T>(string token, string sURL, string sParametros, string codigoSocio, out clsRespuestasJSON respJson, string istoken = "S")
    {
        respJson = new clsRespuestasJSON();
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

            request.AddParameter("application/json", "" + sParametros + "", ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            content = response.Content;
            var resp = new clsRespuestasJSON();

            var sDatosResp = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<clsRespuestasJSON<T>>(content);
            resp = sDatosResp.sRespuesta;
            resptObject = sDatosResp.sPayload;

            respJson.CodigoError = resp.CodigoError;
            respJson.TipoError = resp.TipoError;
            respJson.DescripcionError = resp.DescripcionError;

            if (respJson.CodigoError == null)
                respJson.CodigoError = "";

            if (respJson.TipoError == null)
                respJson.TipoError = "";

            if (respJson.DescripcionError.Trim() == null || respJson.DescripcionError.ToLower() == "null")
                respJson.DescripcionError = "";

            log.Info("SOCIO: " + codigoSocio + " |ENDPOINT: " + sURL + " |CODIGO RESPUESTA: " + respJson.CodigoError + " |TIPO ERROR: " + respJson.TipoError + " |DESC.ERROR: " + respJson.DescripcionError + " |RESP.JSON: " + content + "\n\n");
            return resptObject;
        }
        catch (Exception ex)
        {
            string mensaje = ">>ENDPOINT: " + sURL + " >>RESP.JSON: " + content + "\n";

            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION : clsWSApiCrea",
                Mensaje = mensaje,
                IdDispositivo = LogError.DISPOSITIVO,
                Plataforma = LogError.PLATAFORMA,
                Ex = ex
            });
            return resptObject;
        }
    }

    public T ConsultMethodPostv2<T>(string token, string sURL, string sParametros, string codigoSocio, out clsRespuestasJSON respJson, string istoken = "S")
    {
        respJson = new clsRespuestasJSON();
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

            request.AddParameter("application/json", "" + sParametros + "", ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            content = response.Content;
            var resp = new clsRespuestasJSON();

            var sDatosResp = JsonConvert.DeserializeObject<T>(content); //DeserializeObject<T>(json)

            resptObject = sDatosResp;


            log.Info("SOCIO: " + codigoSocio + " |ENDPOINT: " + sURL + " |CODIGO RESPUESTA: " + respJson.CodigoError + " |TIPO ERROR: " + respJson.TipoError + " |DESC.ERROR: " + respJson.DescripcionError + " |RESP.JSON: " + content + "\n\n");

            return resptObject;


            //respJson.CodigoError = sDatosResp.;
            //respJson.TipoError = resp.TipoError;
            //respJson.DescripcionError = resp.DescripcionError;

            //if (respJson.CodigoError == null)
            //    respJson.CodigoError = "";

            //if (respJson.TipoError == null)
            //    respJson.TipoError = "";

            //if (respJson.DescripcionError.Trim() == null || respJson.DescripcionError.ToLower() == "null")
            //    respJson.DescripcionError = "";


        }
        catch (Exception ex)
        {
            string mensaje = ">>ENDPOINT: " + sURL + " >>RESP.JSON: " + content + "\n";

            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION : clsWSApiCrea",
                Mensaje = mensaje,
                IdDispositivo = LogError.DISPOSITIVO,
                Plataforma = LogError.PLATAFORMA,
                Ex = ex
            });
            return resptObject;
        }
    }

    public string getTokenUsrApplication(string usuario, string rol)
    {
        string token = null;
        string content = "";
        string url = this.getURL("CommonsService.svc/LoginUsrApp");
        try
        {
            var sParametros = "{\"sUser\": \"" + usuario + "\", \"sRol\": \"" + rol + "\"}";

            var client = new RestClient(url);
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/json");

            request.AddParameter("application/json", "" + sParametros + "", ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            content = response.Content;
            var resp = new clsRespuestasJSON();

            var sDatosResp = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<DatosUsuarioAplicacion>(content);

            if (sDatosResp.Respuesta.CodigoError == "0")
                token = sDatosResp.Usuario.JWT;
            else
                log.Info("NO SE PUDO OBTENER EL TOKEN => |ERROR: " + sDatosResp.Respuesta.Descripcion + " |USUARIO: " + usuario + "\n\n");

            return token;
        }
        catch (Exception ex)
        {
            string mensaje = ">>ENDPOINT: " + url + " >>RESP.JSON: " + content + "\n";

            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : clsWSApiCrea",
                Mensaje = mensaje,
                IdDispositivo = LogError.DISPOSITIVO,
                Plataforma = LogError.PLATAFORMA,
                Ex = ex
            });
            return token;
        }
    }

    public clsRespuestasJSON ConsultMethodPostNotPayload(string token, string sURL, string sParametros, string codigoSocio, string istoken = "S")
    {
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
            request.AddParameter("application/json", "" + sParametros + "", ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            content = response.Content;
            respJson = new JavaScriptSerializer().Deserialize<clsRespuestasJSON>(content);

            log.Info("SOCIO: " + codigoSocio + " |ENDPOINT: " + sURL + " |CODIGO RESPUESTA: " + respJson.CodigoError + " |TIPO ERROR: " + respJson.TipoError + " |DESC.ERROR: " + respJson.DescripcionError + " |RESP.JSON: " + content + "\n\n");
            return respJson;
        }
        catch (Exception ex)
        {
            string mensaje = ">>ENDPOINT: " + sURL + " >>RESP.JSON: " + content + "\n";

            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION : clsWSApiCrea",
                Mensaje = mensaje,
                IdDispositivo = LogError.DISPOSITIVO,
                Plataforma = LogError.PLATAFORMA,
                Ex = ex
            });
            return null;
        }
    }

    //--Metodo que devuelve todo el JSON que responde el API de CREA
    public String getJsonRespMethodPost(string token, string sURL, string sParametros, string codigoSocio, out clsRespuestasJSON respJson, string istoken = "S")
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
            string mensaje = ">>ENDPOINT: " + sURL + " >>RESP.JSON: " + content + "\n";

            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION : clsWSApiCrea",
                Mensaje = mensaje,
                IdDispositivo = LogError.DISPOSITIVO,
                Plataforma = LogError.PLATAFORMA,
                Ex = ex
            });
            return JSON;
        }
    }

    /*
     * @param: endpoint => CreaService.svc/CuentasOrigen
     * Esta compuesto por: Nombre_Service.svc/Nombre_Metodo
     */
    public string getURL(string endpoint)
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
    public String splitJsonResult(string json, string result)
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

    public string getTokenWsMovil(string sUser, string sPass)
    {
        try
        {
            var sURL = ConfigurationManager.AppSettings["urlWsMovil"] + "Service.svc/Login";
            var client = new RestClient(sURL);
            client.Timeout = -1;
            var sParametros = "{\"sUser\": \"" + sUser + "\", \"sPassword\": \"" + sPass + "\"}";
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/json");
            request.AddParameter("application/json", "" + sParametros + "", ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            string content = response.Content;
            var data = JToken.Parse(content);
            var token = data["LoginCipherResult"]["_usuario"]["JWT"].ToString();
            return token;
        }
        catch (Exception ex)
        {
            return "";
        }
    }

    public T ConsultMethodGet<T>(string token, string sURL, string sParametros, string codigoSocio, string istoken = "S")
    {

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
            if (sParametros.Length == 0)
            {
                log.Info("SOCIO: " + codigoSocio + " |ENDPOINT: " + sURL + "\n");
                request.AddParameter("application/json", ParameterType.RequestBody);
                response = client.Execute(request);
            }
            else
            {
                log.Info("SOCIO: " + codigoSocio + " |ENDPOINT: " + sURL + " |REQUEST.JSON: " + sParametros + "\n");
                request.AddParameter("application/json", "" + sParametros + "", ParameterType.RequestBody);
                response = client.Execute(request);
            }

            content = response.Content;

            resptObject = new JavaScriptSerializer().Deserialize<T>(content);

            log.Info("SOCIO: " + codigoSocio + " |ENDPOINT: " + sURL + " |RESP.JSON: " + content + "\n");

            return resptObject;
        }
        catch (Exception ex)
        {
            string mensaje = ">>ENDPOINT: " + sURL + " >>RESP.JSON: " + content + "\n";

            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION : clsCallApiCrea",
                Mensaje = mensaje,
                IdDispositivo = LogError.DISPOSITIVO,
                Plataforma = LogError.PLATAFORMA,
                Ex = ex
            });
            return resptObject;
        }
    }

    public string getURLMicroServicios(string endpoint)
    {
        string url = "";
        url = ConfigurationManager.AppSettings["urlWsMicroServicios"] + endpoint;
        return url;
    }

    public clsRespuestasMicroJSON ConsultMethodPostMicro(string sURL, string sParametros, out clsRespuestasMicroJSON respJson)
    {
        respJson = new clsRespuestasMicroJSON();
        string content = "";

        try
        {
            var client = new RestClient(sURL);
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "*/*");
            request.AddHeader("Accept-Encoding", "gzip, deflate, br");
            request.AddParameter("application/json", "" + sParametros + "", ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            content = response.Content;
            var resp = new clsRespuestasMicroJSON();

            var sDatosResp = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<clsRespuestasMicroJSON>(content);

            respJson.Code = sDatosResp.Code;
            respJson.data = sDatosResp.data;
            respJson.Message = sDatosResp.Message;
            respJson.Status = sDatosResp.Status;

            log.Info(" |ENDPOINT: " + sURL + " |CODIGO RESPUESTA: " + respJson.Code + " |TIPO ERROR: " + respJson.Status + " |DESC.ERROR: " + respJson.Message + " |RESP.JSON: " + content + "\n\n");
            return respJson;
        }
        catch (Exception ex)
        {
            string mensaje = ">>ENDPOINT: " + sURL + " >>RESP.JSON: " + content + "\n";

            LogError.LogFile(new ExceptionParams
            {
                Forma = "EXCEPTION : clsWSApiCreaRelojBiometrico",
                Mensaje = mensaje,
                IdDispositivo = LogError.DISPOSITIVO,
                Plataforma = LogError.PLATAFORMA,
                Ex = ex
            });
            return respJson;
        }
    }

    //--Metodo que devuelve todo el JSON que responde el API de CREA. Agregado por Adrian Carchipulla
    public T MethodPostGeneric<T>(string token, string sURL, string sParametros, string codigoSocio, string istoken = "S")
    {
        log.Info("SOCIO: " + codigoSocio + " |ENDPOINT: " + sURL + " |REQUEST.JSON: " + sParametros + "\n");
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
            request.AddParameter("application/json", "" + sParametros + "", ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            content = response.Content;

            resptObject = new JavaScriptSerializer().Deserialize<T>(content);

            log.Info("SOCIO: " + codigoSocio + " |ENDPOINT: " + sURL + " |RESP.JSON: " + content + "\n");

            return resptObject;
        }
        catch (Exception ex)
        {
            string mensaje = ">>ENDPOINT: " + sURL + " >>RESP.JSON: " + content + "\n";

            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = codigoSocio,
                Forma = "EXCEPTION : clsCallApiCrea",
                Mensaje = mensaje,
                IdDispositivo = LogError.DISPOSITIVO,
                Plataforma = LogError.PLATAFORMA,
                Ex = ex
            });
            return resptObject;
        }
    }
}