using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;

namespace CapaDeDatosDocumentologia
{
    public static class clsApiDocumentologia
    {
        static clsApiDocumentologia()
        {
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls13
                | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Ssl3 | SecurityProtocolType.SystemDefault;
        }
        public static RespuestaCargaArchivo CargarArchivo(string authToken, byte[] archivo, string fileName, string contentType)
        {
            RespuestaCargaArchivo respuesta = new RespuestaCargaArchivo();

            var jwtResp = GenerarNuevoJWT(authToken);
            if(jwtResp.codigo == -1)
            {
                respuesta.codigo = jwtResp.codigo;
                respuesta.mensaje = jwtResp.mensaje;
                respuesta.resultado = null;

                return respuesta;
            }

            string nuevoToken = jwtResp.resultado;

            var url = ConfigurationManager.AppSettings["urlApiGatewayMicroServicios"] + "documentologia/archivos";

            using (var handler = new HttpClientHandler())
            using (var client = new HttpClient(handler))
            {
                var timeout = Convert.ToDouble(ConfigurationManager.AppSettings["timeoutApiGatewayMicroServicios"]);
                client.Timeout = TimeSpan.FromSeconds(timeout);

                using (var fileContent = new ByteArrayContent(archivo))
                using (var formData = new MultipartFormDataContent())
                {
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                    formData.Add(fileContent, "formFile", fileName);

                    using (var request = new HttpRequestMessage(HttpMethod.Post, url))
                    {
                        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", nuevoToken);
                        var cookieContainer = new CookieContainer();
                        var cookie = new Cookie("refreshToken", authToken.Replace("refreshToken=", "").Split(';')[0]);
                        cookieContainer.Add(new Uri(ConfigurationManager.AppSettings["urlApiGatewayMicroServicios"]), cookie);
                        handler.CookieContainer = cookieContainer;

                        request.Content = formData;

                        var response = client.SendAsync(request).ConfigureAwait(false).GetAwaiter().GetResult();

                        if (!response.IsSuccessStatusCode && response.StatusCode != HttpStatusCode.Forbidden)
                        {
                            throw new Exception($"Status Code: {response.StatusCode} - Error: {response.Content.ReadAsStringAsync().ConfigureAwait(false).GetAwaiter().GetResult()} - Timeout: {timeout} - Url: {url}");
                        }

                        var strResponse = response.Content.ReadAsStringAsync().ConfigureAwait(false).GetAwaiter().GetResult();

                        respuesta = JsonConvert.DeserializeObject<RespuestaCargaArchivo>(strResponse);

                        return respuesta;
                    }
                }
            }
        }

        public static RespuestaGenerica<byte[]> ObtenerArchivo(string authToken, string idArchivo)
        {
            var jwtResp = GenerarNuevoJWT(authToken);
            if (jwtResp.codigo == -1)
            {
                return new RespuestaGenerica<byte[]>()
                {
                    codigo = jwtResp.codigo,
                    mensaje = jwtResp.mensaje,
                    resultado = null
                };
            }

            string nuevoToken = jwtResp.resultado;

            var url = ConfigurationManager.AppSettings["urlApiGatewayMicroServicios"] + "documentologia/archivos/" + idArchivo;

            using (var handler = new HttpClientHandler())
            using (var httpClient = new HttpClient(handler))
            {
                var timeout = Convert.ToDouble(ConfigurationManager.AppSettings["timeoutApiGatewayMicroServicios"].ToString());
                httpClient.Timeout = TimeSpan.FromSeconds(timeout);

                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", nuevoToken);
                var cookieContainer = new CookieContainer();
                var cookie = new Cookie("refreshToken", authToken.Replace("refreshToken=", "").Split(';')[0]);
                cookieContainer.Add(new Uri(ConfigurationManager.AppSettings["urlApiGatewayMicroServicios"]), cookie);

                handler.CookieContainer = cookieContainer;

                using (var apiResp = httpClient.GetAsync(url).ConfigureAwait(false).GetAwaiter().GetResult())
                {
                    if (!apiResp.IsSuccessStatusCode)
                    {
                        throw new Exception($"Status Code: {apiResp.StatusCode} - Error: {apiResp.Content} - Timeout: {timeout} - Url: {url}");
                    }

                    string strResponse = apiResp.Content.ReadAsStringAsync().ConfigureAwait(false).GetAwaiter().GetResult();

                    var respServ = JsonConvert.DeserializeObject<RespuestaCargaArchivo>(strResponse);

                    if (respServ == null)
                    {
                        return null;
                    }

                    if(respServ.codigo == -1)
                    {
                        return null;
                    }

                    byte[] bytes = Convert.FromBase64String(respServ.resultado.bytesFile);

                    return new RespuestaGenerica<byte[]>
                    {
                        codigo = respServ.codigo,
                        mensaje = respServ.mensaje,
                        resultado = bytes
                    };
                }
            }
        }

        private static RespuestaGenerica<string> GenerarNuevoJWT(string strCookie)
        {
            RespuestaGenerica<string> respuesta = new RespuestaGenerica<string>();

            var url = ConfigurationManager.AppSettings["urlApiGatewayMicroServicios"] + "autenticacion/refrescar-token";

            using (var handler = new HttpClientHandler())
            using (var client = new HttpClient(handler))
            {
                var timeout = Convert.ToDouble(ConfigurationManager.AppSettings["timeoutApiGatewayMicroServicios"].ToString());
                client.Timeout = TimeSpan.FromSeconds(timeout);

                using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, url))
                {
                    var cookieContainer = new CookieContainer();
                    var cookieLimpia = strCookie.Replace("refreshToken=", "").Split(';')[0];
                    var cookie = new Cookie("refreshToken", cookieLimpia);
                    cookieContainer.Add(new Uri(ConfigurationManager.AppSettings["urlApiGatewayMicroServicios"]), cookie);

                    handler.CookieContainer = cookieContainer;

                    HttpResponseMessage response = client.SendAsync(request).ConfigureAwait(false).GetAwaiter().GetResult();

                    if(response.StatusCode == HttpStatusCode.Forbidden)
                    {
                        respuesta.codigo = -1;
                        respuesta.mensaje = "La sesion en Vimacoop V4 ha caducado, por favor vuelva a iniciar sesion.";
                        respuesta.resultado = "";

                        return respuesta;
                    }

                    if (!response.IsSuccessStatusCode)
                    {
                        throw new Exception($"Status Code:  {response.StatusCode}  - Error:  {response.Content}  - Timeout:  {timeout}  - Url:  {url}");
                    }                   

                    string strResponse = response.Content.ReadAsStringAsync().ConfigureAwait(false).GetAwaiter().GetResult();

                    respuesta = JsonConvert.DeserializeObject<RespuestaGenerica<string>>(strResponse);

                    return respuesta;
                }
            }
        }
    }    

    public class RespuestaCargaArchivo
    {
        public int codigo { get; set; }
        public ResultadoArchivo resultado { get; set; }
        public string mensaje { get; set; }
    }

    public class ResultadoArchivo
    {
        public string idFile { get; set; }
        public string bytesFile { get; set; }
        public string format { get; set; }
        public string extension { get; set; }
    }

    public class RespuestaGenerica<T>
    {
        public int codigo { get; set; }
        public T resultado { get; set; }
        public string mensaje { get; set; }
    }
}
