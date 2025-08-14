using CapaDatosGeneradorReportes;
using CapaDatosObjetos;
using CapaDeDatosCommons;
using CapaDeDatosCommons.Models;
using CapaDeDatosTarjetasCredito;
//using Oracle.DataAccess.Client;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for clsComun
/// </summary>
public class clsComun
{
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    public clsComun()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public string DevolverMes(int iMes)
    {
        string sD = "";
        switch (iMes)
        {
            case 1:
                sD = "enero";
                break;
            case 2:
                sD = "febrero";
                break;
            case 3:
                sD = "marzo";
                break;
            case 4:
                sD = "abril";
                break;
            case 5:
                sD = "mayo";
                break;
            case 6:
                sD = "junio";
                break;
            case 7:
                sD = "julio";
                break;
            case 8:
                sD = "agosto";
                break;
            case 9:
                sD = "septiembre";
                break;
            case 10:
                sD = "octubre";
                break;
            case 11:
                sD = "noviembre";
                break;
            case 12:
                sD = "diciembre";
                break;
        }
        return sD;
    }


    public Dictionary<String, String> convertToMap(String key)
    {
        key = key.Replace("{", "");
        key = key.Replace("}", "");
        string[] cadena = key.Split(new string[] { "^" }, StringSplitOptions.None);

        Dictionary<String, String> retMap = new Dictionary<String, String>();

        for (int i = 0; i < cadena.Length; i++)
        {
            String splitFirstValue = cadena[i].Substring(0, cadena[i].IndexOf("=")).Trim();
            String splitSeconSValue = cadena[i].Substring(cadena[i].IndexOf("=") + 1, cadena[i].Length - cadena[i].IndexOf("=") - 1);

            retMap.Add(splitFirstValue, splitSeconSValue);
        }
        return retMap;
    }

    public Boolean comprobar_cedula(string num_cedula)
    {
        bool res = false;
        int suma = 0;
        int j = 0;
        bool a = true;
        int x = 0;
        if (num_cedula.Length != 10)
        {
            res = false;
        }
        else
        {
            for (int i = 0; i < 9; i++)
            {
                j = Convert.ToInt16(num_cedula.Substring(i, 1));
                if (a == true)
                {
                    x = j * 2;
                    if (x > 9)
                    {
                        x = 1 + (x % 10);
                    }
                    a = false;
                }
                else
                {
                    x = j * 1;
                    a = true;
                }
                suma += x;
            }
            x = suma % 10;
            j = Convert.ToInt32(num_cedula.Substring(9, 1));
            if (x == 0)
            {
                if (x == j)
                {
                    res = true;
                }
            }
            else
            {
                x = (suma - x) + 10;
                if (j == (x - suma))
                {
                    res = true;

                }
                else
                {
                    res = false;

                }
            }
        }
        return res;
    }

    public string DevolverValores(string sValor)
    {
        string sD = "";
        //switch (sValor)
        //{
        //    case "&codPeriodo&":
        //        sD = clsVariables.Obj.SPeriodo;
        //        break;
        //    case "&codEmpresa&":
        //        sD = clsVariables.Obj.SCodEmpresa;
        //        break;
        //}
        return sD;
    }

    public string RemplazarValores(string sTexto)
    {
        string sDev = sTexto;
        int iPosI = -1, iPosF = -1;
        while (true)
        {
            iPosI = sTexto.IndexOf("&", iPosF + 1);
            if (iPosI == -1)
                break;
            else
            {
                iPosF = sTexto.IndexOf("&", iPosI + 1);
                if (iPosF == -1)
                    break;
                else
                {
                    string sCad = DevolverValores(sTexto.Substring(iPosI, iPosF - iPosI + 1));
                    if (sCad.Length > 0)
                        sDev = sDev.Replace(sTexto.Substring(iPosI, iPosF - iPosI + 1), sCad);
                }
            }
        }
        return sDev;
    }

    public Boolean RestriccionesSentencias(string SQL, ArrayList arr)
    {
        for (int i = 0; i < arr.Count; i++)
        {
            if (SQL.IndexOf(arr[i].ToString()) != -1)
            {
                return false;
            }
        }
        return true;
    }

    public Boolean ValidateUserTransactionTC(objGeneral objGeneral, string sCodUser, string sCodigoSocio)
    {
        Boolean permitTransaction = true;
        string sError;

        try
        {
            clsProcedimientosTarjetasCredito clsProc = new clsProcedimientosTarjetasCredito(objGeneral);
            DataSet ds = clsProc.CargarDatosSql(String.Format(@"SELECT
	                                                                usr.CODIGO_USUARIO,
	                                                                usr.USU_CARGO,
	                                                                usr.USU_NOMBRES,
	                                                                usr.USU_APELLIDOS,
	                                                                p.*
                                                                FROM
	                                                                coopcrea.SIFV_USUARIOS_SISTEMA usr
                                                                INNER JOIN vimacoop.pers_personas p ON
	                                                                usr.usu_cedula = p.NUMERO_IDENTIFICACION
                                                                WHERE
	                                                                usr.CODIGO_USUARIO = {0}", sCodUser), out sError);
            if (sError.Length != 0)
            {

                LogError.LogFile(new ErrorParams
                {
                    CodigoSocio = "0",
                    Forma = "sError : clsComun",
                    Mensaje = "VALIDAR USUARIO TRANSACCIONES TC",
                    IdDispositivo = LogError.DISPOSITIVO,
                    Plataforma = LogError.PLATAFORMA,
                    Error = sError
                });

                permitTransaction = true;

                return permitTransaction;
            }
            else
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    log.Info("Extrae informacion del Usuario: " + ds.Tables[0].Rows.Count + " CODIGO_SOCIO=" + sCodigoSocio + " CODIGO_SOCIO_BD=" + ds.Tables[0].Rows[0]["CODIGO_PERSONA"].ToString() + "\n");
                    if (ds.Tables[0].Rows[0]["CODIGO_PERSONA"].ToString().Equals(sCodigoSocio))
                    {
                        permitTransaction = false;
                    }
                }
                else
                {
                    log.Info("No extrae informacion del Usuario" + ds.Tables[0].Rows.Count + "\n");
                }
            }
        }
        catch (Exception ex)
        {
            permitTransaction = true;

            LogError.LogFile(new ExceptionParams
            {
                CodigoSocio = "0",
                Forma = "EXCEPTION : clsComun",
                Mensaje = "VALIDAR USUARIO TRANSACCIONES TC",
                IdDispositivo = LogError.DISPOSITIVO,
                Plataforma = LogError.PLATAFORMA,
                Ex = ex
            });
        }

        return permitTransaction;
    }

    public static String MsgValidateTransactionTC()
    {
        return "No puede realizar transacciones sobre su misma tarjeta.!";
    }

    public static string GetDocumentReportApi(objGeneral server, string jsonRequest, int codigoReporte)
    {
        var apiCliente = new ApiClient();
        string mensaje = "";
        clsGeneral procGeneral = new clsGeneral(server);

        try
        {
            ProcedimientosCommons procCommons = new ProcedimientosCommons(server);
            string errorCred = "";
            CredencialesProducto credencialesApi = procCommons.GetCredencialesProducto(1, 12, out errorCred);

            if (!String.IsNullOrEmpty(errorCred))
            {
                return "Credenciales API: " + errorCred;
            }

            byte[] fileData = apiCliente.MethodPostGenericReport(credencialesApi.Url, jsonRequest);

            // Verificar si la respuesta contiene contenido binario
            if (fileData == null || fileData.Length == 0)
            {
                Boolean update = procGeneral.UpdateReportApi("No se recibió contenido de archivo.", codigoReporte);
                return "No se recibió contenido de archivo.";
            }

            // 1. Crear una ruta en la unidad C para almacenar el archivo
            string folderPath = Path.Combine("C:\\", "filesApiReporteador");
            Directory.CreateDirectory(folderPath); // Crear la carpeta si no existe
            /*
            // 2. Nombre del archivo
            string fileName = clsComun.ObtenerNombreArchivoReport(codigoReporte, server);

            // 3. Ruta completa del archivo xlsx
            string filePath = Path.Combine(folderPath, fileName);

            try
            {
                // 4. Guardar el archivo binario en el sistema
                System.IO.File.WriteAllBytes(filePath, fileData);
                mensaje = "El archivo se ha descargado exitosamente.";
            }
            catch (Exception ex)
            {
                log.Error("Error al guardar el archivo: " + ex.Message);
                Boolean update = procGeneral.UpdateReportApi(ex.Message, codigoReporte);
                return string.Format("Error al guardar el archivo: {0}", fileName);
            }

            try
            {
                // 5. Descargar el archivo redirigiendo a printxls.aspx
                HttpContext.Current.Response.Redirect("~/printxls.aspx?archivo=" + filePath, false);
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                log.Error("Error al descargar el archivo: " + ex.Message);
                Boolean update = procGeneral.UpdateReportApi(ex.Message, codigoReporte);
                return string.Format("Error al descargar el archivo: {0}", fileName);
            }
            */
            return mensaje;
        }
        catch (Exception ex)
        {
            log.Error("Error en GetDocumentReportApi: " + ex.Message);

            procGeneral = new clsGeneral(server);
            Boolean update = procGeneral.UpdateReportApi(ex.Message, codigoReporte);
            return "Se produjo un error al recuperar el reporte. Inténtalo de nuevo más tarde.";
        }
    }
    /*
    public static String ObtenerNombreArchivoReport(int codigoReporte, objGeneral obj)
    {
        String nombreArchivo = "reporte.xlsx";
        try
        {
            ProcedimientosCommons procCommons = new ProcedimientosCommons(obj);
            string sqlPersonas = @"SELECT * FROM coopcrea.AUDI_CONSULTAS_REPORTEADOR WHERE codigo_reporte = :codigo_reporte";

            OracleParameter[] parameters = new OracleParameter[]
            {
                new OracleParameter(":codigo_reporte", OracleDbType.Decimal) { Value =codigoReporte }
            };

            string sError = string.Empty;
            DataSet ds = procCommons.CargarDatosSql(sqlPersonas, parameters, out sError);

            if (sError.Length == 0)
            {
                nombreArchivo = ds.Tables[0].Rows[0]["NOMBRE_ARCHIVO"].ToString();
            }
            else
            {
                log.Error("Error al obtener el nombre del archivo del reporte: " + sError);
            }
        }
        catch (Exception ex)
        {
            log.Error("Ocurrió una excepción en ObtenerNombreArchivoReport: " + ex.Message, ex);
        }
        return nombreArchivo;
    }
    */
}