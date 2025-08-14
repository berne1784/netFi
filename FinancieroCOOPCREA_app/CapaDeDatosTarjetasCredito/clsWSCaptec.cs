using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using RestSharp;

namespace CapaDeDatosTarjetasCredito
{
    public class clsWSCaptec
    {
        public void _ConsumirWebServices(string sURL, string sUsuario, string sContraseña, string sSoapAction, string sTipoElemento, string sInfoElemento,
                                       out string sRespuesta, out string sMensajeError, out string sEtiqueta)
        {
            sRespuesta = "";
            sMensajeError = "";
            sEtiqueta = "";
            string sErrorMensaje = "";
            string sBodyXML;

            try
            {
                XElement XmlContenedor = new XElement("Envelope", new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                                                                  new XAttribute(XNamespace.Xmlns + "xsd", "http://www.w3.org/2001/XMLSchema"),
                                                                  new XAttribute(XNamespace.Xmlns + "soapenv", "http://schemas.xmlsoap.org/soap/envelope/"),
                                                                  new XAttribute(XNamespace.Xmlns + "urn", "urn:WEBservice"));

                XElement XmlCabecera = new XElement("Header");
                XElement XmlBody = new XElement("Body");
                XElement XmlConsultatajetas = new XElement(sSoapAction, new XAttribute(XNamespace.Xmlns + "encodingStyle", "http://schemas.xmlsoap.org/soap/encoding/"),
                                                           new XElement(sTipoElemento, sInfoElemento));

                XmlContenedor.Add(XmlCabecera);
                XmlBody.Add(XmlConsultatajetas);
                XmlContenedor.Add(XmlBody);

                sBodyXML = XmlContenedor.ToString();
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var client = new RestClient(sURL);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "text/xml");
                request.AddHeader("SOAPActions", sSoapAction);
                request.AddHeader("Authorization", "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes(sUsuario + ":" + sContraseña)));
                request.AddParameter("text/xml", sBodyXML, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                string sContenido = response.Content;

                if (response.ErrorException != null)
                    sMensajeError = "Exception: " + response.ErrorException.ToString();

                sErrorMensaje = response.ErrorMessage;

                if (sErrorMensaje != null)
                    sMensajeError = sMensajeError + " Mensaje: " + response.ErrorMessage;

                sRespuesta = sContenido;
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

                sEtiqueta = "Exception : WS CONSUMO WEB SERVICES";
                sMensajeError = "Error al momento de realizar el consumo: " + ex.Message + " línea: " + linea;
            }
        }

        public void _cambioPin(string sURL, string sUsuario, string sContraseña, out string sRespuesta, out string sMensajeError, out string sEtiqueta)
        {
            sRespuesta = "";
            sMensajeError = "";
            sEtiqueta = "";
            string sErrorMensaje = "";

            try
            {
                var client = new RestClient(sURL);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Authorization", "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes(sUsuario + ":" + sContraseña)));
                IRestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                string sContenido = response.Content;

                if (response.ErrorException != null)
                    sMensajeError = "Exception: " + response.ErrorException.ToString();

                sErrorMensaje = response.ErrorMessage;

                if (sErrorMensaje != null)
                    sMensajeError = sMensajeError + " Mensaje: " + response.ErrorMessage;

                sRespuesta = sContenido;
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

                sEtiqueta = "Exception : WS CONSUMO WEB SERVICES PIN";
                sMensajeError = "Error al momento de realizar el consumo: " + ex.Message + " línea: " + linea;
            }
        }
    }
}
