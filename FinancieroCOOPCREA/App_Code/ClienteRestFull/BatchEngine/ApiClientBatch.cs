using DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI.WebControls;

/// <summary>
/// Descripción breve de clsCallApiBatchTC
/// </summary>
public class ApiClientBatch : IApiClientBatch
{
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);


    public string getURLApiBatch(string endpoint, int codigoBatch)
    {
        // Batch Mora
        if (codigoBatch == 1)
        {
            return ConfigurationManager.AppSettings["urlApiBatchTCMora"] + endpoint;
        }
        else
        {
            return ConfigurationManager.AppSettings["urlApiBatchTC"] + endpoint;
        }
    }

    public string getURLApiCreaCommons(string endpoint)
    {
        return ConfigurationManager.AppSettings["urlApiCreaCommons"] + endpoint;
    }

    public ResponseApiBatch<T> SendRequest<T>(string url, string jsonPayload, Method method)
    {
        string responseContent = string.Empty;

        try
        {
            log.Info(String.Format("METHOD: {0}. REQUEST: {1}\n", method, jsonPayload));


            var client = new RestClient(url)
            {
                Timeout = -1
            };

            var request = new RestRequest(method);
            ConfigureRequestHeaders(request);

            if (!string.IsNullOrEmpty(jsonPayload))
            {
                request.AddParameter("application/json", jsonPayload, ParameterType.RequestBody);
            }

            IRestResponse response = client.Execute(request);

            ValidateResponse(response);

            responseContent = response.Content;
            var responseObject = JsonConvert.DeserializeObject<ResponseApiBatch<T>>(responseContent);

            log.Info(" |ENDPOINT: " + url + " |STATUS: " + responseObject.status + " |MESSAGE: " + responseObject.message + " |DATA: " + responseObject.data + " |RESP.JSON: " + responseContent + "\n");

            return responseObject;
        }
        catch (CustomApiException ex)
        {
            string mensaje = ">>ENDPOINT: " + url + " >>RESP.JSON: " + responseContent + "\n";

            LogError.LogFile(new ExceptionParams
            {
                Forma = "EXCEPTION : clsCallApiBatchTC",
                Mensaje = mensaje,
                IdDispositivo = LogError.DISPOSITIVO,
                Plataforma = LogError.PLATAFORMA,
                Ex = ex
            });

            // Propagar la excepción
            throw;
        }
    }

    private void ConfigureRequestHeaders(RestRequest request)
    {
        request.AddHeader("Content-Type", "application/json");
        request.AddHeader("Accept", "*/*");
        request.AddHeader("Accept-Encoding", "gzip, deflate, br");
    }

    private void ValidateResponse(IRestResponse response)
    {
        // Validar si la respuesta es nula
        if (response == null)
        {
            throw new CustomApiException("No se recibió respuesta del servidor.");
        }

        // Verificar si hubo error de conexión, DNS, timeout, etc.
        if (response.ResponseStatus == ResponseStatus.Error)
        {
            string errorMsg = response.ErrorException != null
                ? response.ErrorException.Message
                : "No se pudo establecer conexión con el servidor.";

            log.Error(">>>ERROR DE CONEXIÓN API: " + errorMsg);
            throw new CustomApiException("No se pudo conectar con el API: " + errorMsg);
        }

        // Si el contenido está vacío, lanzar excepción
        if (string.IsNullOrEmpty(response.Content))
        {
            throw new CustomApiException("El contenido de la respuesta está vacío.");
        }

        // Intentar deserializar la respuesta para validar el status lógico
        var serializer = new JavaScriptSerializer();
        var responseApi = serializer.Deserialize<ResponseApiBatch<object>>(response.Content);

        if (responseApi == null)
        {
            throw new CustomApiException("No se pudo deserializar la respuesta del servidor.");
        }

        // Verificar si el status lógico es diferente de 200
        if (responseApi.status != 200)
        {
            string message = String.Format("Ocurrió un error al procesar la solicitud. Detalle: {0} (status: {1})", responseApi.message, responseApi.status + ".");
            log.Warn(">>>ERROR RESPONSE API: " + message + "\n");
            throw new CustomApiException(message);
        }
    }
}

public class CustomApiException : Exception
{
    public CustomApiException(string message) : base(message) { }

    public CustomApiException(string message, Exception innerException) : base(message, innerException) { }
}

public class ResponseApiBatch<Type>
{
    public int status { get; set; }
    public string message { get; set; }
    public Type data { get; set; }

    public static ResponseApiBatch<Type> Build()
    {
        return new ResponseApiBatch<Type>
        {
            status = 200,
            message = "OK",
            data = default(Type)
        };
    }
}

public class JsonRequestUpdateCron
{
    public string nameTask { get; set; }
    public List<string> newCrons { get; set; }
}