using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestSharp;

namespace CapaDeDatosFirmaElectronica
{
    public class clsFirmaElectronica
    {
        public void firma(string urlFirma, string jsonParametros, out string responseJSON, out string mensajeError, out string etiqueta)
        {
            responseJSON = "";
            mensajeError = "";
            etiqueta = "";

            try
            {
                var client = new RestClient(urlFirma);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");
                var body = jsonParametros;
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                string content = response.Content;

                responseJSON = content;
            }
            catch (Exception ex)
            {
                etiqueta = "Exception : CONSUMO WS FIRMA";
                mensajeError = "" + ex;
            }
        }
    }
}
