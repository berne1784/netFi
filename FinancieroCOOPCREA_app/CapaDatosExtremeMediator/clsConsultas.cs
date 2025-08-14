using CapaCorreos;
using CapaDatosExtremeMediator.Modelos.MunicipioMacas;
using CapaDatosObjetos;
using CapaDeDatos;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace CapaDatosExtremeMediator
{
	public class clsConsultas : clsConectar
	{
		public clsConsultas(objGeneral obj)
		 : base(obj)
		{ }	

		public T consultaEntidades<T>(string terminal, string codTransaccion,

									string tipoServicio, string tipoConsulta, string referencia, string impuesto, string codSocio, 

									out string MsgErr, out string MappedRespCode, out string RetCode)
		{
			T resp = default(T);
			(new clsExtremeMediator()).realizarConsultaIdTipo(terminal, codTransaccion, tipoServicio, tipoConsulta, referencia, 
										impuesto, codSocio,
									out MsgErr, out MappedRespCode, out string respuesta, out RetCode);
			if (respuesta.Length != 0)
			{
				byte[] decbuff = Convert.FromBase64String(respuesta);
				string respuestaConsulta = System.Text.Encoding.UTF8.GetString(decbuff);
				resp = JsonConvert.DeserializeObject<T>(respuestaConsulta);
			}
			return resp;

		}

		public T consultaExtremeJson<T>(string terminal, string codTransaccion,

									string tipoServicio, string tipoConsulta, string referencia, string impuesto, string codSocio,

									out string respuestaConsulta, out string MsgErr, out string MappedRespCode, out string RetCode)
		{
			T resp = default(T);
			(new clsExtremeMediator()).realizarConsultaIdTipo(terminal, codTransaccion, tipoServicio, tipoConsulta, referencia,
										impuesto, codSocio,
									out MsgErr, out MappedRespCode, out string respuesta, out RetCode);
			respuestaConsulta = "";
			if (respuesta.Length != 0)
			{
				byte[] decbuff = Convert.FromBase64String(respuesta);
				respuestaConsulta = System.Text.Encoding.UTF8.GetString(decbuff);
				resp = JsonConvert.DeserializeObject<T>(respuestaConsulta);
			}
			return resp;

		}

		public void consultaPagoDirecto(string terminal, string codTransaccion,

									string codSocio, double valorTransferD, string nomSocio, string cedSocio, string nomRec, string cedRec, string telSocio, 
									string servicio, string ipmaquina, string senderord, string senderrec, string secuencial, 
									string valorTransfer, string numCuentaOrd, string numCuentaRec, string tipoCuentaRec, string ciudadOrd, string codUsuario,
									string telefonoRec, string idMgeOrgTrama, string orgnIEndToEndITrama,

									out string sRetCode, out string sMensajeCore, out string sMappedRespCode, out string sMsgErr, 
									out string sRespuestaReverso, out string sNumTrans, out string sCodTRansaccion,
									out string phoneRecTrama, out string nomRecTrama, out string idMgeOrg, out string orgnIEndToEndId)
		{
			//T resp = default(T);
			(new clsExtremeMediator()).realizarPagoDirecto(terminal, codTransaccion,
									//data
									codSocio, valorTransferD,
									nomSocio, cedSocio, nomRec, cedRec, telSocio, servicio,
									ipmaquina, senderord, senderrec, secuencial, valorTransfer,
									numCuentaOrd, numCuentaRec, tipoCuentaRec, ciudadOrd, codUsuario,
									telefonoRec, idMgeOrgTrama, orgnIEndToEndITrama, 									//respuesta
									out sRetCode, out sMensajeCore, out sMappedRespCode, out sMsgErr, out sRespuestaReverso, out sNumTrans, out sCodTRansaccion,
									out phoneRecTrama, out nomRecTrama, out idMgeOrg, out orgnIEndToEndId);			

		}

		public void sendMailSMS(string email, string nombreSocio, string CellPhone, string codigoSocio, string cuentaOrd, string cuentaDes, string valor, string nomDesc)
		{
			string cuentaOrdE = enmascarCuenta(cuentaOrd);
			string cuentaDesE = enmascarCuenta(cuentaDes);

			string fechahora = DateTime.Now.ToString("dd'-'MM'-'yyyy HH:mm:ss");
			var subject = "TRANSFERENCIA";
			var title = "TRANSFERENCIA PAGO DIRECTO";
			var body = //"<center>Estimado(a) socio(a): <span><b><big>" + nombreSocio + "</big></b></span></center>" +
					   //"<br>" +
					   "<p align = \"justify\" >COOPERATIVA CREA le informa que se ha registrado una transferencia desde su cuenta Nro: " + cuentaOrdE + " A la cuenta Nro:" + cuentaDesE + ", por el valor de: $" +
					   "" + valor + " al Sr(a): " + nomDesc + " </p>";

			var textmessage = "CREA informa que ha realizado una transferencia desde la cuenta Nro: " + cuentaOrdE + " a la cuenta Nro: " + cuentaDesE + ", valor $: " + valor + " al Sr(a): " + nomDesc;
			Correos.sendEmailBackgroundTransfer(email, subject, title, body, codigoSocio, CellPhone, textmessage, nombreSocio, false);
		}

		public string enmascarCuenta(string cuenta)
		{
			var cuentaresp = "";
			if (cuenta.Length > 3)
			{
				int a = (cuenta.Length - 3);
				var data = cuenta.Substring(a);
				cuentaresp = "XXX" + data;
			}
			else
			{
				cuentaresp = "XXX" + cuenta;
			}
			return cuentaresp;
		}

		public T consultaExtremeJsonHttps<T>(string terminal, string codTransaccion,

									string tipoServicio, string tipoConsulta, string referencia, string impuesto, string codSocio,

									out string respuestaConsulta, out string MsgErr, out string MappedRespCode, out string RetCode)
		{
			T resp = default(T);
			(new clsExtremeMediatorHttps()).realizarConsultaIdTipo(terminal, codTransaccion, tipoServicio, tipoConsulta, referencia,
										impuesto, codSocio,
									out MsgErr, out MappedRespCode, out string respuesta, out RetCode);
			respuestaConsulta = "";
			if (respuesta.Length != 0)
			{
				byte[] decbuff = Convert.FromBase64String(respuesta);
				respuestaConsulta = System.Text.Encoding.UTF8.GetString(decbuff);
				resp = JsonConvert.DeserializeObject<T>(respuestaConsulta);
			}
			return resp;

		}
	}
}
