using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de LogError
/// </summary>
public static class LogError
{
	private static readonly log4net.ILog logger = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
	public static string DISPOSITIVO = "WEB";
	public static string PLATAFORMA = "WEB";

	public static void LogFile(ExceptionParams ex)
	{
		StackTrace st = new StackTrace(ex.Ex, true);
		StackFrame frame = st.GetFrame(st.FrameCount - 1);

		string fileName = frame.GetFileName();
		string nombreMetodo = frame.GetMethod().DeclaringType.Name;
		int linea = frame.GetFileLineNumber();
		int columna = frame.GetFileColumnNumber();
		int codigo = frame.GetHashCode();

		string descripcionError = "" + ex.Mensaje + "<br>" +
										  "Mensaje de Error: " + ex.Ex + "<br>" +
										  "Numero Linea: " + linea + "<br>" +
										  "Nombre Metodo: " + nombreMetodo + "<br>" +
										  "Nombre del Archivo: " + fileName;

		if (ex.Params == null)
		{
			ex.Params = "";
		}

		logger.Info("|SOCIO: " + ex.CodigoSocio + " |FORMA: " + ex.Forma + " |DESC.ERROR: " + descripcionError + "|MENSAJE: " + ex.Mensaje + "|Dispositivo: " + ex.IdDispositivo + "|Params: " + ex.Params + "|Plataforma: " + ex.Plataforma + "|\n\n\n");
	}

	public static void LogFile(ErrorParams err)
	{
		if (err.Params == null)
		{
			err.Params = "";
		}
		logger.Info("|SOCIO: " + err.CodigoSocio + " |FORMA: " + err.Forma + " |DESC.ERROR: " + err.Error + "|MENSAJE: " + err.Mensaje + "|Dispositivo: " + err.IdDispositivo + "|Params: " + err.Params + "|Plataforma: " + err.Plataforma + "|\n\n\n");
	}
}