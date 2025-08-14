using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosLDAP
{
    public class Utils
    {
        public static IRestResponse HttpPostSend(string url, JObject json)
        {
            //ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;
            var client = new RestClient(url);

            client.Timeout = 15000; // 15 seg timeout

            var request = new RestRequest(Method.POST);
            //client.Authenticator = new HttpBasicAuthenticator(user", "password");
            request.AddHeader("Content-Type", "application/json");
            request.AddParameter("application/json", json, ParameterType.RequestBody);
            //Añade protocolo tls1.2
            System.Net.ServicePointManager.Expect100Continue = true;
            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            //Ejecuta la petición
            IRestResponse response = client.Execute(request);
            return response;
        }
    }
}

