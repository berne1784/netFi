using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de IApiClient
/// </summary>
public interface IApiClientBatch
{
    string getURLApiBatch(string endpoint, int codigoBatch);

    string getURLApiCreaCommons(string endpoint);

    ResponseApiBatch<T> SendRequest<T>(string url, string jsonPayload, Method method);
}