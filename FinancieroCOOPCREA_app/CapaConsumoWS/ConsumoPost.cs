
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CapaConsumoWS
{
    public class ConsumoPost
    {

        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public T getObjectPost<T>(Object obj, string urlCon)
        {
            T resp = default(T);
            try
            {

                var request = (HttpWebRequest)WebRequest.Create(urlCon);
                request.Timeout = 10000;
                string jsonData = JsonConvert.SerializeObject(obj);
                request.Method = "POST";
                request.ContentType = "application/json";
                request.KeepAlive = false;
                request.Accept = "application/json";
                request.Headers.Add("cache-control", "no-cache");

                try
                {
                    using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                    {
                        streamWriter.Write(jsonData);
                        streamWriter.Flush();
                        streamWriter.Close();
                    }

                    using (WebResponse response = request.GetResponse())
                    {
                        using (Stream strReader = response.GetResponseStream())
                        {
                            if (strReader != null)
                            {
                                using (StreamReader objReader = new StreamReader(strReader))
                                {
                                    string responseBody = objReader.ReadToEnd();
                                    resp = JsonConvert.DeserializeObject<T>(responseBody);
                                    return resp;
                                }
                            }
                        }
                    }
                }
                catch (WebException e)
                {
                    using (WebResponse response = e.Response)
                    {
                        HttpWebResponse httpResponse = (HttpWebResponse)response;
                        using (Stream data = response.GetResponseStream())
                        using (var reader = new StreamReader(data))
                        {
                            string text = reader.ReadToEnd();
                            resp = JsonConvert.DeserializeObject<T>(text);
                            return resp;
                        }
                    }
                }
            }
            catch (WebException ex)
            {
                string message = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                log.Error("Ocurrio un error al momento de hacer la peticion: " + message);
            }
            return resp;
        }
    }
}
