
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;

namespace CapaDatosExtremeMediator
{
	public class clsPagosReverso : clsConectar
	{
		public clsPagosReverso(objGeneral obj)
		 : base(obj)
		{ }

		public void pagoRevEntidades(string terminal, string codTransaccion, string codServicio,
									//data
									string tipoServicio, string datosTransaRevePago, string datosComision, string datosTransaccion, string datosReverso,
									string dtSerieJson, string dtBJson,string sJsonPago, string sJsonReverso, string sSecuenciaPagoTransa, double valorDeuda,
									string codSocio, string referencia,
									//respuesta
									out string sActionCode, out string sMappedRespCode, out string sRespuesta, out string sSecuenciaPago,
									out string sRespuestaReverso, out string MsgErr, out string sRespCode, out string sMensajeCore)
		{
			(new clsExtremeMediator()).realizarPagoReverso(terminal, codTransaccion, codServicio,
									//data
									tipoServicio, datosTransaRevePago, datosComision, datosTransaccion, datosReverso, dtSerieJson,
									dtBJson,sJsonPago, sJsonReverso, sSecuenciaPagoTransa, valorDeuda, codSocio, referencia, null,
									//respuesta
									out sActionCode, out sMappedRespCode, out sRespuesta, out sSecuenciaPago, out sRespuestaReverso, out MsgErr,
									out sRespCode, out sMensajeCore);

		}

		public void pagoEtapa(string terminal, string codTransaccion, string codServicio,
									//data
									string tipoServicio, string datosTransaRevePago, string datosComision, string datosTransaccion, string datosReverso,
									string dtSerieJson, string dtBJson, string sJsonPago, string sJsonReverso, string sSecuenciaPagoTransa, double valorDeuda,
									string codSocio, string referencia,
									//respuesta
									out string sRespCode, out string sMappedRespCode, out string sRespuesta, out string sSecuenciaPago,
									out string sRespuestaReverso, out string MsgErr, out string sMensajeCore)
		{
			string sRetCode = "";
			(new clsExtremeMediator()).realizarPagoReverso(terminal, codTransaccion, codServicio,
									//data
									tipoServicio, datosTransaRevePago, datosComision, datosTransaccion, datosReverso, dtSerieJson,
									dtBJson, sJsonPago, sJsonReverso, sSecuenciaPagoTransa, valorDeuda, codSocio, referencia, null,
									//respuesta
									out sRespCode, out sMappedRespCode, out sRespuesta, out sSecuenciaPago, out sRespuestaReverso, out MsgErr, out sRetCode, out sMensajeCore);

		}

		public void pagoCisnergia(string terminal, string codTransaccion, string codServicio,
									//data
									string tipoServicio, string datosTransaRevePago, string datosComision, string datosTransaccion, string datosReverso,
									string dtSerieJson, string dtBJson, string sJsonPago, string sJsonReverso, string sSecuenciaPagoTransa, double valorDeuda,
									string codSocio, string referencia, string sParametrosServicio,
									//respuesta
									out string sRespCode, out string sMappedRespCode, out string sRespuesta, out string sSecuenciaPago,
									out string sRespuestaReverso, out string MsgErr, out string sRetCode, out string sMensajeCore)
		{
			(new clsExtremeMediator()).realizarPagoReverso(terminal, codTransaccion, codServicio,
									//data
									tipoServicio, datosTransaRevePago, datosComision, datosTransaccion, datosReverso, dtSerieJson,
									dtBJson, sJsonPago, sJsonReverso, sSecuenciaPagoTransa, valorDeuda, codSocio, referencia, sParametrosServicio,
									//respuesta
									out sRespCode, out sMappedRespCode, out sRespuesta, out sSecuenciaPago, out sRespuestaReverso, out MsgErr, out sRetCode, out sMensajeCore);

		}

		public void pagoDebitoCuenta(string terminal, string codTransaccion, string codServicio,
									//data
									string tipoServicio, string datosTransaRevePago, string datosComision, string datosTransaccion,
									string datosNotaCredito, string sJsonPago, string sJsonReverso,
									string sSecuenciaPagoTransa, double valorDeuda, string codSocio, string referencia,
									//respuesta
									out string sActionCode, out string sMappedRespCode, out string sRespuesta, out string sSecuenciaPago,
									out string sRespuestaReverso, out string sMsgError, out string sRetCode, out string sMesajeCore)
		{
			(new clsExtremeMediator()).realizarPagoReversoDebito(terminal, codTransaccion, codServicio,
									//data
									tipoServicio, datosTransaRevePago, datosComision, datosTransaccion, datosNotaCredito, sJsonPago, sJsonReverso,

									sSecuenciaPagoTransa, valorDeuda, codSocio, referencia, "",
									//respuesta
									out sActionCode, out sMappedRespCode, out sRespuesta, out sSecuenciaPago, out sRespuestaReverso,
									out sMsgError, out sRetCode, out sMesajeCore);

		}

		public void pagoDebitoCuentaParametros(string terminal, string codTransaccion, string codServicio,
									//data
									string tipoServicio, string datosTransaRevePago, string datosComision, string datosTransaccion,
									string datosNotaCredito, string sJsonPago, string sJsonReverso,
									string sSecuenciaPagoTransa, double valorDeuda, string codSocio, string referencia, string sParametrosServicio,
									//respuesta
									out string sActionCode, out string sMappedRespCode, out string sRespuesta, out string sSecuenciaPago,
									out string sRespuestaReverso, out string sMsgError, out string sRetCode, out string sMesajeCore)
		{
			(new clsExtremeMediator()).realizarPagoReversoDebito(terminal, codTransaccion, codServicio,
									//data
									tipoServicio, datosTransaRevePago, datosComision, datosTransaccion, datosNotaCredito, sJsonPago, sJsonReverso,

									sSecuenciaPagoTransa, valorDeuda, codSocio, referencia, sParametrosServicio,
									//respuesta
									out sActionCode, out sMappedRespCode, out sRespuesta, out sSecuenciaPago, out sRespuestaReverso,
									out sMsgError, out sRetCode, out sMesajeCore);
		}

		public void pagoEtapaPagoAgilHttps(string terminal, string codTransaccion, string codServicio,
									//data
									string tipoServicio, string datosTransaRevePago, string datosComision, string datosTransaccion, string datosReverso,
									string dtSerieJson, string dtBJson, string sJsonPago, string sJsonReverso, string sSecuenciaPagoTransa, double valorDeuda,
									string codSocio, string referencia, string datosTerminal, 
									//respuesta
									out string sRespCode, out string sMappedRespCode, out string sRespuesta, out string sSecuenciaPago,
									out string sRespuestaReverso, out string MsgErr, out string sMensajeCore)
		{
			string sRetCode = "";
			(new clsExtremeMediatorHttps()).realizarPagoReverso(terminal, codTransaccion, codServicio,
									//data
									tipoServicio, datosTransaRevePago, datosComision, datosTransaccion, datosReverso, dtSerieJson,
									dtBJson, sJsonPago, sJsonReverso, sSecuenciaPagoTransa, valorDeuda, codSocio, referencia, datosTerminal,
									//respuesta
									out sRespCode, out sMappedRespCode, out sRespuesta, out sSecuenciaPago, out sRespuestaReverso, out MsgErr, out sRetCode, out sMensajeCore);

		}

		public void pagoDebitoCuentaHttps(string terminal, string codTransaccion, string codServicio,
									//data
									string tipoServicio, string datosTransaRevePago, string datosComision, string datosTransaccion,
									string datosNotaCredito, string sJsonPago, string sJsonReverso,
									string sSecuenciaPagoTransa, double valorDeuda, string codSocio, string referencia, string datosTerminal,
									//respuesta
									out string sActionCode, out string sMappedRespCode, out string sRespuesta, out string sSecuenciaPago,
									out string sRespuestaReverso, out string sMsgError, out string sRetCode, out string sMesajeCore)
		{
			(new clsExtremeMediatorHttps()).realizarPagoReversoDebito(terminal, codTransaccion, codServicio,
									//data
									tipoServicio, datosTransaRevePago, datosComision, datosTransaccion, datosNotaCredito, sJsonPago, sJsonReverso,

									sSecuenciaPagoTransa, valorDeuda, codSocio, referencia, datosTerminal,
									//respuesta
									out sActionCode, out sMappedRespCode, out sRespuesta, out sSecuenciaPago, out sRespuestaReverso,
									out sMsgError, out sRetCode, out sMesajeCore);
		}

		public void pagoRevEntidadesHttps(string terminal, string codTransaccion, string codServicio,
									//data
									string tipoServicio, string datosTransaRevePago, string datosComision, string datosTransaccion, string datosReverso,
									string dtSerieJson, string dtBJson, string sJsonPago, string sJsonReverso, string sSecuenciaPagoTransa, double valorDeuda,
									string codSocio, string referencia,
									//respuesta
									out string sActionCode, out string sMappedRespCode, out string sRespuesta, out string sSecuenciaPago,
									out string sRespuestaReverso, out string MsgErr, out string sRespCode, out string sMensajeCore)
		{
			(new clsExtremeMediatorHttps()).realizarPagoReverso(terminal, codTransaccion, codServicio,
									//data
									tipoServicio, datosTransaRevePago, datosComision, datosTransaccion, datosReverso, dtSerieJson,
									dtBJson, sJsonPago, sJsonReverso, sSecuenciaPagoTransa, valorDeuda, codSocio, referencia, null,
									//respuesta
									out sActionCode, out sMappedRespCode, out sRespuesta, out sSecuenciaPago, out sRespuestaReverso, out MsgErr,
									out sRespCode, out sMensajeCore);

		}
	}
}
