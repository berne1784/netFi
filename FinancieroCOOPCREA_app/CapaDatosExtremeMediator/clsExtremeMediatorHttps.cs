using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace CapaDatosExtremeMediator
{
    class clsExtremeMediatorHttps
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

		public void realizarConsultaIdTipo(string terminal, string codTransaccion,
									//data
									string tipoServicio, string tipoConsulta, string referencia, string impuesto, string codSocio,
									//respuesta
									out string MsgErr, out string MappedRespCode, out string Respuesta, out string RetCode)
		{
			string fechacompleta = DateTime.Now.ToString("yyyyMMdd hh:mm:ss.fff");
			string busDate = DateTime.Now.ToString("yyyyMMdd");
			
			WSExtremeMediatorHttps.Service1Client wsVentanilla = new WSExtremeMediatorHttps.Service1Client();
			XmlDocument SOAPReqBody = new XmlDocument();

			SOAPReqBody.LoadXml(@"<ExtremeMsg>
									<Header>
										<HField name=""TraceId"" value=""0"" type=""i64"" />
										<HField name=""EntityId"" value=""1"" type=""i16"" />
										<HField name=""EntityIdDest"" value=""1"" type=""i16"" />
										<HField name=""ChannelId"" value=""2"" type=""i16"" />
										<HField name=""RealDate"" value=""" + fechacompleta + @""" type=""d"" />
										<HField name=""TerminalId"" value=""" + terminal + @""" />
										<HField name=""TerminalSeq"" value=""0"" type=""i64"" />
										<HField name=""MsgType"" value=""1"" type=""i16"" />
										<HField name=""TrnCode"" value=""" + codTransaccion + @""" />
										<HField name=""BussDate"" value=""" + busDate + @""" type=""d"" />
										<HField name=""RetCode"" value=""0"" type=""i32"" />
										<HField name=""CardNumber"" value=""" + codSocio + @""" />
										<HField name=""AuthNumber"" value=""" + codTransaccion + @""" />
									</Header>
									<Data>
										<DField name=""TypeService"" value=""" + tipoServicio + @""" />
										<DField name=""TypeConsult"" value=""" + tipoConsulta + @""" />
										<DField name=""REFERENCIA"" value=""" + referencia + @""" />
										<DField name=""IMPUESTO"" value=""" + impuesto + @""" />
										<DField name=""ChannelName"" value=""VNT"" />
										<DField name=""ReferenceInput"" value=""" + referencia + @""" />
									</Data>
								</ExtremeMsg>");

			string respuesta = wsVentanilla.Execute(SOAPReqBody.InnerXml);
			//string respuesta = wsDebug.Execute(SOAPReqBody.InnerXml);			
			obtenerJson(respuesta, out MsgErr, out MappedRespCode, out Respuesta, out RetCode);
			log.Info("Trama Consulta >>> Entidad " + codTransaccion + " " + referencia + "\n" + respuesta);
		}

		public void obtenerJson(string xml, out string MsgErr, out string MappedRespCode, out string Respuesta, out string RetCode)
		{

			XmlDocument xmlDoc = new XmlDocument();
			MsgErr = ""; RetCode = "";
			MappedRespCode = "";
			Respuesta = "";


			xmlDoc.LoadXml(xml);

			XmlNodeList respuesta = xmlDoc.GetElementsByTagName("DField");

			XmlNodeList respuestaCode = xmlDoc.GetElementsByTagName("HField");

			for (int i = 0; i < respuestaCode.Count; i++)
			{
				if (respuestaCode[i].Attributes.GetNamedItem("name").InnerText == "RetCode")
				{
					RetCode = respuestaCode[i].Attributes.GetNamedItem("value").InnerText;
				}
			}

			for (int i = 0; i < respuesta.Count; i++)
			{
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "Respuesta")
				{
					Respuesta = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "MappedRespCode")
				{
					MappedRespCode = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "MsgErr")
				{
					MsgErr = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}

			}
		}

		public void realizarPagoReverso(string terminal, string codTransaccion, string codServicio,
									//data
									string tipoServicio, string datosTransaRevePago, string datosComision, string datosTransaccion,
									string datosReverso, string dtSerieJson, string dtBJson, string sJsonPago, string sJsonReverso,
									string sSecuenciaPagoTransa, double valorDeuda, string codSocio, string referencia, string sParametrosServicio,
									//respuesta
									out string sActionCode, out string sMappedRespCode, out string sRespuesta, out string sSecuenciaPago,
									out string sRespuestaReverso, out string sMsgError, out string sRetCode, out string sMensajeCore)
		{
			string fechacompleta = DateTime.Now.ToString("yyyyMMdd hh:mm:ss.fff");
			string busDate = DateTime.Now.ToString("yyyyMMdd");

			WSExtremeMediatorHttps.Service1Client wsVentanilla = new WSExtremeMediatorHttps.Service1Client();
			//WSDebugEM.Service1Client wsDebug = new WSDebugEM.Service1Client();
			XmlDocument SOAPReqBody = new XmlDocument();

			SOAPReqBody.LoadXml(@"<ExtremeMsg>
            						<Header>
            							<HField name=""TraceId"" value=""0"" type=""i64"" />
            							<HField name=""EntityId"" value=""1"" type=""i16"" />
            							<HField name=""EntityIdDest"" value=""1"" type=""i16"" />
            							<HField name=""ChannelId"" value=""2"" type=""i16"" />
            							<HField name=""RealDate"" value=""" + fechacompleta + @""" type=""d"" />
            							<HField name=""TerminalId"" value=""" + terminal + @""" />
										<HField name=""TerminalSeq"" value=""0"" type=""i64"" />
            							<HField name=""MsgType"" value=""1"" type=""i16"" />
										<HField name=""ValueTrn"" value=""" + valorDeuda + @""" type=""f"" />
            							<HField name=""TrnCode"" value=""" + codTransaccion + @""" />
            							<HField name=""BussDate"" value=""" + busDate + @""" type=""d"" />
            							<HField name=""RetCode"" value=""0"" type=""i32"" />
										<HField name=""CardNumber"" value=""" + codSocio + @""" />
										<HField name=""AuthNumber"" value=""" + sSecuenciaPagoTransa + @""" />
            						</Header>
            						<Data>
										<DField name=""ChannelName"" value=""VNT"" />
            							<DField name=""TypeServiceCore"" value=""" + codServicio + @""" />
            							<DField name=""TypeService"" value=""" + tipoServicio + @""" />
            							<DField name=""DatosTransaRevePago"" value=""" + datosTransaRevePago + @""" />
            							<DField name=""DatosComision"" value=""" + datosComision + @" ""/>
            							<DField name=""DatosTransaccion"" value=""" + datosTransaccion + @""" />
            							<DField name=""DatosReverso"" value=""" + datosReverso + @""" />
            							<DField name=""DtSeries"" value=""" + dtSerieJson + @""" />
            							<DField name=""DtDinero"" value=""" + dtBJson + @""" />
            							<DField name=""sParametrosJSON"" value=""" + sJsonPago + @""" />
            							<DField name=""sParametrosReversoJSON"" value=""" + sJsonReverso + @""" />
										<DField name=""sSecuenciaPago"" value=""" + sSecuenciaPagoTransa + @""" />
										<DField name=""sParametrosServicio"" value=""" + sParametrosServicio + @""" />
										<DField name=""ReferenceInput"" value=""" + referencia + @""" />
            						</Data >
            					</ExtremeMsg>");

			//string respuesta = wsDebug.Execute(SOAPReqBody.InnerXml);
			string respuesta = wsVentanilla.Execute(SOAPReqBody.InnerXml);
			obtenerJsonPago(respuesta, out sActionCode, out sMappedRespCode, out sRespuesta, out sSecuenciaPago, out sRespuestaReverso,
							out sMsgError, out sRetCode, out sMensajeCore);
			log.Info("Trama Pago >>> Entidad " + codTransaccion + " " + referencia + "\n" + respuesta);
		}

		public void obtenerJsonPago(string xml, out string ActionCode, out string MappedRespCode, out string Respuesta,
									out string sSecuenciaPago, out string sRespuestaReverso, out string sMsgErr,
									out string RetCode, out string sMensajeCore)
		{

			XmlDocument xmlDoc = new XmlDocument();
			ActionCode = ""; MappedRespCode = ""; Respuesta = ""; sSecuenciaPago = ""; sRespuestaReverso = "";
			sMsgErr = ""; RetCode = ""; sMensajeCore = "";

			xmlDoc.LoadXml(xml);

			XmlNodeList respuestaCode = xmlDoc.GetElementsByTagName("HField");

			for (int i = 0; i < respuestaCode.Count; i++)
			{
				if (respuestaCode[i].Attributes.GetNamedItem("name").InnerText == "RetCode")
				{
					RetCode = respuestaCode[i].Attributes.GetNamedItem("value").InnerText;
				}
			}

			XmlNodeList respuesta = xmlDoc.GetElementsByTagName("DField");


			for (int i = 0; i < respuesta.Count; i++)
			{
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "Respuesta")
				{
					Respuesta = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "MappedRespCode")
				{
					MappedRespCode = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "ActionCode")
				{
					ActionCode = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "sSecuenciaPago")
				{
					sSecuenciaPago = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "Reverso")
				{
					sRespuestaReverso = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "MsgErr")
				{
					sMsgErr = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "MensajeCore")
				{
					sMensajeCore = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
			}
		}

		public void realizarPagoReversoDebito(string terminal, string codTransaccion, string codServicio,
									//data
									string tipoServicio, string datosTransaRevePago, string datosComision, string datosTransaccion,
									string datosNotaCredito, string sJsonPago, string sJsonReverso,
									string sSecuenciaPagoTransa, double valorDeuda, string codSocio, string referencia, string sParametrosServicio,
									//respuesta
									out string sActionCode, out string sMappedRespCode, out string sRespuesta, out string sSecuenciaPago,
									out string sRespuestaReverso, out string sMsgError, out string sRetCode, out string sMesajeCore)
		{
			string fechacompleta = DateTime.Now.ToString("yyyyMMdd hh:mm:ss.fff");
			string busDate = DateTime.Now.ToString("yyyyMMdd");

			WSExtremeMediatorHttps.Service1Client wsVentanilla = new WSExtremeMediatorHttps.Service1Client();
			//WSDebugEM.Service1Client wsDebug = new WSDebugEM.Service1Client();
			XmlDocument SOAPReqBody = new XmlDocument();

			SOAPReqBody.LoadXml(@"<ExtremeMsg>
								<Header>
									<HField name=""TraceId"" value=""0"" type=""i64"" />
									<HField name=""EntityId"" value=""1"" type=""i16"" />
									<HField name=""EntityIdDest"" value=""1"" type=""i16"" />
									<HField name=""ChannelId"" value=""4"" type=""i16"" />
									<HField name=""RealDate"" value=""" + fechacompleta + @""" type=""d"" />
									<HField name=""TerminalSeq"" value=""0"" type=""i64"" />
									<HField name=""MsgType"" value=""1"" type=""i16"" />
									<HField name=""TrnCode"" value=""" + codTransaccion + @""" />
									<HField name=""ValueTrn"" value=""0"" type=""f"" />
									<HField name=""BussDate"" value=""" + busDate + @""" type=""d"" />
									<HField name=""RetCode"" value=""999"" type=""i32"" />
									<HField name=""Reverse"" value=""0"" type=""b"" />
									<HField name=""ValueTrn"" value=""" + valorDeuda + @""" type=""f"" />
									<HField name=""TerminalId"" value=""" + terminal + @""" />
									<HField name=""CardNumber"" value =""" + codSocio + @"""  />
									<HField name=""AuthNumber"" value = """ + sSecuenciaPagoTransa + @"""  />
								</Header >
								<Data>
									<DField name=""TypeServiceCore"" value=""" + codServicio + @""" /> 
									<DField name=""TypeService"" value =""" + tipoServicio + @""" />
									<DField name=""DatosTransaRevePago"" value=""" + datosTransaRevePago + @""" />
									<DField name=""DatosComision"" value=""" + datosComision + @""" />
									<DField name=""DatosNotaCredito"" value=""" + datosNotaCredito + @""" />
									<DField name=""DatosTransaccion"" value=""" + datosTransaccion + @""" />
									<DField name=""DatosReverso"" value=""" + sJsonReverso + @""" />
									<DField name=""DtSeries"" value="""" />
									<DField name=""DtDinero"" value="""" />
									<DField name=""sParametrosJSON"" value=""" + sJsonPago + @""" />
									<DField name=""ChannelName"" value=""VNT"" />
									<DField name=""sSecuenciaPago"" value=""" + sSecuenciaPagoTransa + @""" />
									<DField name=""ReferenceInput"" value=""" + referencia + @""" />
									<DField name=""sParametrosServicio"" value=""" + sParametrosServicio + @""" />
								</Data>
							</ExtremeMsg>");

			//string respuesta = wsDebug.Execute(SOAPReqBody.InnerXml);
			string respuesta = wsVentanilla.Execute(SOAPReqBody.InnerXml);
			obtenerJsonPago(respuesta, out sActionCode, out sMappedRespCode, out sRespuesta, out sSecuenciaPago, out sRespuestaReverso,
							out sMsgError, out sRetCode, out sMesajeCore);
			log.Info("Trama Pago >>> Entidad " + codTransaccion + " " + referencia + "\n" + respuesta);
		}
	}
}
