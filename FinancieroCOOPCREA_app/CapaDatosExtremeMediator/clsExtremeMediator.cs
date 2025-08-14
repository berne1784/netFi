using CapaDatosExtremeMediator.Modelos.MunicipioMacas;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Data;

namespace CapaDatosExtremeMediator
{
    class clsExtremeMediator
    {
		private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
		public void realizarConsultaIdTipo(string terminal, string codTransaccion,
									//data
									string tipoServicio, string tipoConsulta, string referencia, string impuesto, string codSocio,
									//respuesta
									out string MsgErr, out string MappedRespCode, out string Respuesta, out string RetCode)
		{
			string fechacompleta =DateTime.Now.ToString("yyyyMMdd hh:mm:ss.fff");
			string busDate =DateTime.Now.ToString("yyyyMMdd");
			string ReferenceInput = "";
			if (codTransaccion.Equals("10103"))
				ReferenceInput = "Concilia ETAPA";
			else if(codTransaccion.Equals("10306"))
				ReferenceInput = "Concilia EERSSA-Loja";
			else
				ReferenceInput = referencia;
			//WSDebugEM.Service1Client wsDebug = new WSDebugEM.Service1Client();
			//wsDesarrolloEM.Service1Client wsDesarrolloEMServer = new wsDesarrolloEM.Service1Client();
			WSExtremeVentanilla.Service1Client wsVentanilla = new WSExtremeVentanilla.Service1Client();
			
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
										<DField name=""ReferenceInput"" value=""" + ReferenceInput + @""" />
									</Data>
								</ExtremeMsg>");

			string respuesta = wsVentanilla.Execute(SOAPReqBody.InnerXml);
			//string respuesta = wsDebug.Execute(SOAPReqBody.InnerXml);			
			//string respuesta = wsDesarrolloEMServer.Execute(SOAPReqBody.InnerXml);			
			
			obtenerJson(respuesta, out MsgErr, out MappedRespCode, out Respuesta, out RetCode);
			log.Info("Trama Consulta >>> Entidad " + codTransaccion + " " + referencia + "\n" + respuesta);
		}

		public void realizarPagoReverso(string terminal,string codTransaccion, string codServicio,
									//data
									string tipoServicio, string datosTransaRevePago, string datosComision, string datosTransaccion, 
									string datosReverso, string dtSerieJson, string dtBJson, string sJsonPago, string sJsonReverso, 
									string sSecuenciaPagoTransa, double valorDeuda, string codSocio, string referencia, string sParametrosServicio,
									//respuesta
									out string sActionCode, out string sMappedRespCode, out string sRespuesta, out string sSecuenciaPago, 
									out string sRespuestaReverso, out string sMsgError, out string sRetCode, out string sMensajeCore)
		{
			string fechacompleta =DateTime.Now.ToString("yyyyMMdd hh:mm:ss.fff");
			string busDate =DateTime.Now.ToString("yyyyMMdd");

			WSExtremeVentanilla.Service1Client wsVentanilla = new WSExtremeVentanilla.Service1Client();
			//wsDesarrolloEM.Service1Client wsDesarrolloEMServer = new wsDesarrolloEM.Service1Client();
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
			//string respuesta = wsDesarrolloEMServer.Execute(SOAPReqBody.InnerXml);
			
			obtenerJsonPago(respuesta, out sActionCode, out sMappedRespCode, out sRespuesta, out sSecuenciaPago, out sRespuestaReverso, 
							out sMsgError, out sRetCode, out sMensajeCore);
			log.Info("Trama Pago >>> Entidad " + codTransaccion + " " + referencia + "\n" + respuesta);
		}

		public void obtenerJson(string xml, out string MsgErr, out string MappedRespCode, out string Respuesta, out string RetCode) {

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
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "Respuesta") {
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

		public void realizarPagoDirecto(string terminal, string codTransaccion,
									//data
									string codSocio, double valorTransferD,
									string nomSocio, string cedSocio, string nomRec, string cedRec, string telSocio, string servicio,
									string ipmaquina, string senderord, string senderrec, string secuenciaPagoDirecto, string valorTransfer,
									string numCuentaOrd, string numCuentaRec, string tipoCuentaRec, string ciudadOrd, string codUsuario,
									string telefonoRec, string idMgeOrgTrama, string orgnIEndToEndITrama,
									//respuesta
									out string sRetCode, out string sMensajeCore, out string sMappedRespCode, out string sMsgErr, 
									out string sRespuestaReverso, out string sNumTrans, out string sCodTRansaccion,
									out string phoneRecTrama, out string nomRecTrama, out string idMgeOrg, out string orgnIEndToEndId)
		{
			string fechacompleta =DateTime.Now.ToString("yyyyMMdd hh:mm:ss.fff");
			string busDate =DateTime.Now.ToString("yyyyMMdd");

			string dateLimit = DateTime.Now.ToString("yyyyMMdd");

			string fechaOpe = DateTime.Now.ToString("yyyyMMddhhmmss");

			WSExtremeVentanilla.Service1Client wsVentanilla = new WSExtremeVentanilla.Service1Client();
			//wsDesarrolloEM.Service1Client wsDesarrolloEMServer = new wsDesarrolloEM.Service1Client();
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
										<HField name=""ValueTrn"" value=""" + valorTransferD + @""" type=""f"" />
            							<HField name=""TrnCode"" value=""" + codTransaccion + @""" />
            							<HField name=""BussDate"" value=""" + busDate + @""" type=""d"" />
            							<HField name=""RetCode"" value=""0"" type=""i32"" />
										<HField name=""CardNumber"" value=""" + codSocio + @""" />
										<HField name=""AuthNumber"" value=""" + secuenciaPagoDirecto + @""" />
								  </Header>
								  <Data >
										<DField name=""typeTrx"" value=""Ord""/>
										<DField name=""app"" value=""VENTANILLA"" />
										<DField name=""servicio"" value=""" + servicio + @""" />
										<DField name=""OtherId"" value=""" + ipmaquina + @""" />
										<DField name=""sender"" value=""" + senderord + @""" />
										<DField name=""receiver"" value=""" + senderrec + @""" />
										<DField name=""opeDate"" value=""" + fechaOpe + @""" />
										<DField name=""TxId"" value=""" + secuenciaPagoDirecto + @""" />
										<DField name=""cityRef"" value=""" + ciudadOrd + @""" />
										<DField name=""valTrx"" value=""" + valorTransfer + @""" />
										<DField name=""revRsn"" value="""" />
										<DField name=""dateLimit"" value=""" + dateLimit + @"""/>
										<DField name=""nomOrd"" value=""" + nomSocio + @""" />
										<DField name=""cedOrd"" value=""" + cedSocio + @""" />
										<DField name=""phoneOrd"" value=""" + telSocio + @""" />
										<DField name=""dbtrAcct"" value=""" + numCuentaOrd + @""" />
										<DField name=""typeAcctOrd"" value=""ca"" />
										<DField name=""nomRec"" value=""" + nomRec + @""" />
										<DField name=""cedRec"" value=""" + cedRec + @""" />
										<DField name=""cdtrAcct"" value=""" + numCuentaRec + @""" />
										<DField name=""phoneRec"" value=""" + telefonoRec + @""" />
										<DField name=""typeAcctRec"" value=""" + tipoCuentaRec + @""" />
										<DField name=""codUsuario"" value=""" + codUsuario + @""" />
										<DField name=""orgnlEndToEndId"" value=""" + orgnIEndToEndITrama + @""" />
										<DField name=""idMgeOrg"" value=""" + idMgeOrgTrama + @""" />
										<DField name=""respCodeRec"" value="""" />
										<DField name=""respDesRec"" value="""" />
										<DField name=""fcontable"" value="""" />
							  </Data >
							</ExtremeMsg > ");

			//string respuesta = wsDebug.Execute(SOAPReqBody.InnerXml);
			string respuesta = wsVentanilla.Execute(SOAPReqBody.InnerXml);
			//string respuesta = wsDesarrolloEMServer.Execute(SOAPReqBody.InnerXml);


			obtenerJsonPD(respuesta, out sRetCode, out sMensajeCore, out sMappedRespCode, out sMsgErr, out sRespuestaReverso, out sNumTrans, 
							out sCodTRansaccion, out phoneRecTrama, out nomRecTrama, out idMgeOrg, out orgnIEndToEndId);
			log.Info("Trama Pago Directo >>> Entidad " + codTransaccion + " " + secuenciaPagoDirecto + "\n" + respuesta);
		}


		public void obtenerJsonPD(string xml, out string RetCode, out string MensajeCore, out string MappedRespCode, out string MsgErr, 
									out string RespuestaReverso, out string NumTrans, out string CodTRansaccion, out string phoneRec, 
									out string nomRec, out string idMgeOrg, out string orgnIEndToEndId)
		{

			XmlDocument xmlDoc = new XmlDocument();
			RetCode = ""; MappedRespCode = ""; MensajeCore = ""; MsgErr = ""; RespuestaReverso = ""; NumTrans = ""; CodTRansaccion = "";
			phoneRec = ""; nomRec = ""; idMgeOrg = ""; orgnIEndToEndId = "";

			xmlDoc.LoadXml(xml);

			XmlNodeList respuestaCode = xmlDoc.GetElementsByTagName("HField");

			for (int i = 0; i < respuestaCode.Count; i++)
			{
				if (respuestaCode[i].Attributes.GetNamedItem("name").InnerText == "RetCode")
				{
					RetCode = respuestaCode[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuestaCode[i].Attributes.GetNamedItem("name").InnerText == "Reverse")
				{
					RespuestaReverso = respuestaCode[i].Attributes.GetNamedItem("value").InnerText;
				}
			}

			XmlNodeList respuesta = xmlDoc.GetElementsByTagName("DField");
			for (int i = 0; i < respuesta.Count; i++)
			{				
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "MensajeCore")
				{
					MensajeCore = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "MappedRespCode")
				{
					MappedRespCode = respuesta[i].Attributes.GetNamedItem("value").InnerText; 
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "MsgErr")
				{
					MsgErr = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}				
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "sNumTrans")
				{
					NumTrans = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "RetCodBR")
				{
					CodTRansaccion = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "nomRec")
				{
					nomRec = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "phoneRec")
				{
					phoneRec = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "orgnlEndToEndId")
				{
					orgnIEndToEndId = respuesta[i].Attributes.GetNamedItem("value").InnerText;
				}
				if (respuesta[i].Attributes.GetNamedItem("name").InnerText == "idMgeOrg")
				{
					idMgeOrg = respuesta[i].Attributes.GetNamedItem("value").InnerText;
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

			WSExtremeVentanilla.Service1Client wsVentanilla = new WSExtremeVentanilla.Service1Client();
			//wsDesarrolloEM.Service1Client wsDesarrolloEMServer = new wsDesarrolloEM.Service1Client();
			//WSDebugEM.Service1Client wsDebug = new WSDebugEM.Service1Client();
			
			XmlDocument SOAPReqBody = new XmlDocument();

			SOAPReqBody.LoadXml(@"<ExtremeMsg>
								<Header>
									<HField name=""TraceId"" value=""0"" type=""i64"" />
									<HField name=""EntityId"" value=""1"" type=""i16"" />
									<HField name=""EntityIdDest"" value=""1"" type=""i16"" />
									<HField name=""ChannelId"" value=""2"" type=""i16"" />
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
			//string respuesta = wsDesarrolloEMServer.Execute(SOAPReqBody.InnerXml);

			obtenerJsonPago(respuesta, out sActionCode, out sMappedRespCode, out sRespuesta, out sSecuenciaPago, out sRespuestaReverso,
							out sMsgError, out sRetCode, out sMesajeCore);
			log.Info("Trama Pago >>> Entidad " + codTransaccion + " " + referencia + "\n" + respuesta);
		}
	}
}
