using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Web;

/// <summary>
/// Descripción breve de clsCallApiCrea
/// </summary>
public class ApiClient
{
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    public ApiClient()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }


    public T MethodPostGeneric<T>(string url, string jsonBody, string bearerToken = null)
    {
        T result = default(T);
        string responseContent = string.Empty;

        try
        {
            log.Info("===== [POST] Enviando solicitud =====");
            log.Info("URL: " + url);
            log.Info("Request Body: " + jsonBody);

            var client = new RestClient(url)
            {
                Timeout = 30000 // 30 segundos de timeout
            };


            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/json");
            //request.AddHeader("Accept", "application/json");
            request.AddHeader("Accept", "*/*");

            // Si se necesita, agregar Accept-Encoding
            request.AddHeader("Accept-Encoding", "gzip, deflate, br");

            // Agregar Bearer Token si se proporciona
            if (!string.IsNullOrEmpty(bearerToken))
            {
                request.AddHeader("Authorization", "Bearer " + bearerToken);
            }

            request.AddParameter("application/json", jsonBody, ParameterType.RequestBody);

            // Ejecutar request
            IRestResponse response = client.Execute(request);
            responseContent = response.Content;

            // Log de respuesta
            log.Info("===== [POST] Respuesta recibida =====");
            log.Info("Status Code: " + response.StatusCode);
            log.Info("Response Body: " + responseContent);

            if (response.StatusCode == HttpStatusCode.OK && !string.IsNullOrWhiteSpace(responseContent))
            {
                result = JsonConvert.DeserializeObject<T>(responseContent);
            }
            else
            {
                log.Error("Error en la solicitud: " + response.StatusCode + " - " + response.ErrorMessage);
                throw new Exception("Error en la solicitud: " + response.StatusCode + " - " + response.ErrorMessage);
            }
        }
        catch (Exception ex)
        {
            log.Error("Ocurrió una excepción en MethodPostGeneric<T>: " + ex.Message, ex);
            throw;
        }
        finally
        {
            log.Info("===== [POST] Fin de la solicitud =====\n");
        }

        return result;
    }

    public T MethodPostGenericReport<T>(string url, string jsonBody)
    {
        T result = default(T);
        string responseContent = string.Empty;

        try
        {
            log.Info("===== [POST] Enviando solicitud =====");
            log.Info("URL: " + url);
            log.Info("Request Body: " + jsonBody);

            var client = new RestClient(url)
            {
                Timeout = 30000 // 30 segundos de timeout
            };


            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/json");
            //request.AddHeader("Accept", "application/json");
            request.AddHeader("Accept", "*/*");

            // Si se necesita, agregar Accept-Encoding
            request.AddHeader("Accept-Encoding", "gzip, deflate, br");

            // Agregar Bearer Token si se proporciona
            request.AddHeader("Authorization", "Token a42285619929331ff6eea4ad90bee35a745e8afe");

            request.AddParameter("application/json", jsonBody, ParameterType.RequestBody);

            // Ejecutar request
            IRestResponse response = client.Execute(request);
            responseContent = response.Content;

            // Log de respuesta
            log.Info("===== [POST] Respuesta recibida =====");
            log.Info("Status Code: " + response.StatusCode);
            //log.Info("Response Body: " + responseContent);

            if (response.StatusCode == HttpStatusCode.OK && !string.IsNullOrWhiteSpace(responseContent))
            {
                result = JsonConvert.DeserializeObject<T>(responseContent);
            }
            else
            {
                log.Error("Error en la solicitud: " + response.StatusCode + " - " + response.ErrorMessage);
                throw new Exception("Error en la solicitud: " + response.StatusCode + " - " + response.ErrorMessage);
            }
        }
        catch (Exception ex)
        {
            log.Error("Ocurrió una excepción en MethodPostGeneric<T>: " + ex.Message, ex);
            throw;
        }
        finally
        {
            log.Info("===== [POST] Fin de la solicitud =====\n");
        }

        return result;
    }

    public byte[] MethodPostGenericReport(string url, string jsonBody)
    {
        byte[] result = null;
        string responseContent = string.Empty;

        try
        {
            log.Info("===== [POST] Enviando solicitud =====");
            log.Info("URL: " + url);
            log.Info("Request Body: " + jsonBody);

            var client = new RestClient(url)
            {
                Timeout = -1 // 30 segundos de timeout
            };

            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "*/*"); // Se acepta cualquier tipo de contenido

            // Si se necesita, agregar Accept-Encoding
            request.AddHeader("Accept-Encoding", "gzip, deflate, br");

            // Agregar Bearer Token si se proporciona
            request.AddHeader("Authorization", "Token a42285619929331ff6eea4ad90bee35a745e8afe");

            request.AddParameter("application/json", jsonBody, ParameterType.RequestBody);

            // Ejecutar request
            IRestResponse response = client.Execute(request);
            responseContent = response.Content;

            // Log de respuesta
            log.Info("===== [POST] Respuesta recibida =====");
            log.Info("Status Code: " + response.StatusCode);

            // Verificar si la respuesta es un archivo binario
            if (response.StatusCode == HttpStatusCode.OK)
            {
                // Si la respuesta tiene contenido binario (RawBytes), tomar esos bytes
                if (response.RawBytes != null && response.RawBytes.Length > 0)
                {
                    result = response.RawBytes; // Almacenar los bytes binarios (por ejemplo, un archivo)
                }
                else
                {
                    log.Error("La respuesta no contiene datos binarios.");
                    throw new Exception("La respuesta no contiene datos binarios.");
                }
            }
            else
            {
                log.Error("Error en la solicitud: " + response.StatusCode + " - " + response.ErrorMessage);
                throw new Exception("Error en la solicitud: " + response.StatusCode + " - " + response.ErrorMessage);
            }
        }
        catch (Exception ex)
        {
            log.Error("Ocurrió una excepción en MethodPostGenericReport: " + ex.Message, ex);
            throw;
        }
        finally
        {
            log.Info("===== [POST] Fin de la solicitud =====\n");
        }

        return result;
    }

}