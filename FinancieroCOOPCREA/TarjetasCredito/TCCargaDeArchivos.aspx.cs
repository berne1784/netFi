using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Net;
using System.Text;
using CapaDeDatosTarjetasCredito;
using WinSCP;
using System.Diagnostics;
using CapaDatosObjetos;

public partial class TarjetasCredito_TCCargaDeArchivos : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    private void ObtenerDatosArchivosTAB(string sRutaTemp, string sNombreArchivo,out DataTable dt, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        dt = new DataTable();


        try
        {
            string sLinea;

            #region ARCHIVOS SEPARADOS POR TAB

            System.IO.StreamReader file = new System.IO.StreamReader(sRutaTemp + @"\" + sNombreArchivo);

            dt.Columns.Add("TIPO");
            dt.Columns.Add("TIPO_IDENTIFICACION");
            dt.Columns.Add("IDENTIFICACION");
            dt.Columns.Add("NOMBRE");
            dt.Columns.Add("TIPO_CUENTA");
            dt.Columns.Add("NUMERO_CUENTA");
            dt.Columns.Add("VALOR_DEBITAR");
            dt.Columns.Add("ID_TARJETA_SYSCARDS");
            dt.Columns.Add("FECHA_PROCESO");
            dt.Columns.Add("CORE_VALOR_DEBITADO");
            dt.Columns.Add("CORE_FECHA_CREDITO");
            dt.Columns.Add("CORE_REFERENCIA");
            dt.Columns.Add("CORE_MENSAJE");
            dt.Columns.Add("ESTADO");

            while ((sLinea = file.ReadLine()) != null)
            {
                DataRow dw = dt.NewRow();

                char[] delimiterChars = { '\t' };
                string[] words = sLinea.Split(delimiterChars);

                dw["TIPO"] = words[0];
                dw["TIPO_IDENTIFICACION"] = words[1];
                dw["IDENTIFICACION"] = words[2];
                dw["NOMBRE"] = words[3];
                dw["TIPO_CUENTA"] = words[4];
                dw["NUMERO_CUENTA"] = words[5];
                dw["VALOR_DEBITAR"] = words[6];
                dw["ID_TARJETA_SYSCARDS"] = words[7];
                dw["FECHA_PROCESO"] = words[8];
                dw["CORE_VALOR_DEBITADO"] = words[9];
                dw["CORE_FECHA_CREDITO"] = words[10];
                dw["CORE_REFERENCIA"] = words[11];
                dw["CORE_MENSAJE"] = words[12];
                dw["ESTADO"] = words[13];

                dt.Rows.Add(dw);
            }
            #endregion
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

            sEtiqueta = "Exception : INFORMACIÓN ARCHIVOS TXT 1";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void ObtenerDatosArchivosPipe(string sRutaTemp, string sNombreArchivoCab, string sNombreArchivoDet, 
                                          out DataTable dtCab, out DataTable dtDet, out string sMensajeError, out string sEtiqueta)
    {
        string sLineaCab, sLineaDet;
        dtCab = new DataTable();
        dtDet = new DataTable();
        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            #region CABECERA
            System.IO.StreamReader fileCab = new System.IO.StreamReader(sRutaTemp + @"\" + sNombreArchivoCab);

            dtCab.Columns.Add("TIPO_CONTABLE");
            dtCab.Columns.Add("SECUENCIAL_ASIENTO_CONTABLE");
            dtCab.Columns.Add("CODIGO_EMPRESA");
            dtCab.Columns.Add("FECPROC_ASIENTO_CONTABLE");
            dtCab.Columns.Add("CODIGO_OFICINA_DESTINO");
            dtCab.Columns.Add("CODIGO_AREA_DESTINO");
            dtCab.Columns.Add("FECHA_ACTUAL");
            dtCab.Columns.Add("CODIGO_USUARIO");
            dtCab.Columns.Add("DESCRIPCION_ASIENTO_CONTABLE");
            dtCab.Columns.Add("CAMPO_LIBRE");
            dtCab.Columns.Add("NUMREG_ASIENTO_CONTABLE");
            dtCab.Columns.Add("TOTAL_DEBITO");
            dtCab.Columns.Add("TOTAL_CREDITO");
            dtCab.Columns.Add("CAMPO_LIBRE1");
            dtCab.Columns.Add("CAMPO_LIBRE2");
            dtCab.Columns.Add("CAMPO_LIBRE3");
            dtCab.Columns.Add("TIPO_DOCUMENTO");
            dtCab.Columns.Add("CAMPO_LIBRE4");

            while ((sLineaCab = fileCab.ReadLine()) != null)
            {
                DataRow dw = dtCab.NewRow();

                char[] delimiterChars = { '|' };
                string[] words = sLineaCab.Split(delimiterChars);

                dw["TIPO_CONTABLE"] = words[0];
                dw["SECUENCIAL_ASIENTO_CONTABLE"] = words[1];
                dw["CODIGO_EMPRESA"] = words[2];
                dw["FECPROC_ASIENTO_CONTABLE"] = words[3];
                dw["CODIGO_OFICINA_DESTINO"] = words[4];
                dw["CODIGO_AREA_DESTINO"] = words[5];
                dw["FECHA_ACTUAL"] = words[6];
                dw["CODIGO_USUARIO"] = words[7];
                dw["DESCRIPCION_ASIENTO_CONTABLE"] = words[8];
                dw["CAMPO_LIBRE"] = words[9];
                dw["NUMREG_ASIENTO_CONTABLE"] = words[10];
                dw["TOTAL_DEBITO"] = words[11];
                dw["TOTAL_CREDITO"] = words[12];
                dw["CAMPO_LIBRE1"] = words[13];
                dw["CAMPO_LIBRE2"] = words[14];
                dw["CAMPO_LIBRE3"] = words[15];
                dw["TIPO_DOCUMENTO"] = words[16];
                dw["CAMPO_LIBRE4"] = words[17];

                dtCab.Rows.Add(dw);
            }
            #endregion

            #region DETALLE
            System.IO.StreamReader fileDet = new System.IO.StreamReader(sRutaTemp + @"\" + sNombreArchivoDet);

            dtDet.Columns.Add("TIPO_CONTABLE");
            dtDet.Columns.Add("FECPROC_ASIENTO_CONTABLE");
            dtDet.Columns.Add("SECUENCIAL_ASIENTO_CONTABLE");
            dtDet.Columns.Add("CODIGO_EMPRESA");
            dtDet.Columns.Add("SECUENCIAL_REGISTRO");
            dtDet.Columns.Add("CUENTA_CONTABLE");
            dtDet.Columns.Add("CODIGO_OFICINA_DESTINO");
            dtDet.Columns.Add("CODIGO_AREA_DESTINO");
            dtDet.Columns.Add("CREDITO");
            dtDet.Columns.Add("DEBITO");
            dtDet.Columns.Add("DESCRIPCION_CUENTA");
            dtDet.Columns.Add("CAMPO_LIBRE1");
            dtDet.Columns.Add("CAMPO_LIBRE2");
            dtDet.Columns.Add("CAMPO_LIBRE3");
            dtDet.Columns.Add("TIPO_DOCUMENTO");
            dtDet.Columns.Add("CAMPO_LIBRE4");
            dtDet.Columns.Add("CAMPO_LIBRE5");
            dtDet.Columns.Add("CAMPO_LIBRE6");
            dtDet.Columns.Add("FECPROC_ASIENTOCONTAB");
            dtDet.Columns.Add("CAMPO_LIBRE7");

            while ((sLineaDet = fileDet.ReadLine()) != null)
            {
                DataRow dw = dtDet.NewRow();

                char[] delimiterChars = { '|' };
                string[] words = sLineaDet.Split(delimiterChars);

                dw["TIPO_CONTABLE"] = words[0];
                dw["FECPROC_ASIENTO_CONTABLE"] = words[1];
                dw["SECUENCIAL_ASIENTO_CONTABLE"] = words[2];
                dw["CODIGO_EMPRESA"] = words[3];
                dw["SECUENCIAL_REGISTRO"] = words[4];
                dw["CUENTA_CONTABLE"] = words[5];
                dw["CODIGO_OFICINA_DESTINO"] = words[6];
                dw["CODIGO_AREA_DESTINO"] = words[7];
                dw["CREDITO"] = words[8];
                dw["DEBITO"] = words[9];
                dw["DESCRIPCION_CUENTA"] = words[10];
                dw["CAMPO_LIBRE"] = words[11];
                dw["CAMPO_LIBRE1"] = words[12];
                dw["CAMPO_LIBRE2"] = words[13];
                dw["TIPO_DOCUMENTO"] = words[14];
                dw["CAMPO_LIBRE3"] = words[15];
                dw["CAMPO_LIBRE4"] = words[16];
                dw["CAMPO_LIBRE5"] = words[17];
                dw["FECPROC_ASIENTOCONTAB"] = words[18];
                dw["CAMPO_LIBRE6"] = words[19];

                dtDet.Rows.Add(dw);
            }
            #endregion
        }
        catch (Exception ex)
        { }
    }
    protected void btnCargarArchivos_Click(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta, sNombreArchivo, sPVError, sError;
            string sRutaTemp = @"C:\tempCAPTEC", sRutaRes = @"C:\ArchivosCAPTEC";
            string[] sOUTNombreArchivos;
            DataTable dt, dtCab, dtDet;
            DataSet ds = new DataSet();

            

            DataSet dsCred = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CredencialesFTP(out sPVError, out sError);
            if(sError.Length==0)
            {
                if (sPVError.Length != 0)
                { }
            }
            else
            { }

            (new clsDescargaArchivos()).OpenSessionFTP(sRutaTemp, sRutaRes, dsCred.Tables[0].Rows[0]["HOSTNAME"].ToString(),int.Parse(dsCred.Tables[0].Rows[0]["PUERTO"].ToString()),
                                                       dsCred.Tables[0].Rows[0]["USUARIO"].ToString(), dsCred.Tables[0].Rows[0]["CONTRASENA"].ToString(),
                                                       dsCred.Tables[0].Rows[0]["SSHHOSTKEYFINGERPRINT"].ToString(), dsCred.Tables[0].Rows[0]["NOMBRE_DIRECTORIO_REMOTO"].ToString(),
                                                       out sOUTNombreArchivos, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
                return;


            var result = (from c in sOUTNombreArchivos where c.Contains("COOP_DEBITOS_TC") select c);
            sNombreArchivo = result.First<string>();
            char[] delimiterNomArchiDebTC = { '/' };
            string[] wordNomArchiDebTC = sNombreArchivo.Split(delimiterNomArchiDebTC);

            ObtenerDatosArchivosTAB(sRutaTemp, wordNomArchiDebTC[2], out dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
                return;
            else
                ds.Tables.Add(dt);


            result = (from c in sOUTNombreArchivos where c.Contains("COOP_DEBITOS_VENCIDO_TC") select c);
            sNombreArchivo = result.First<string>();
            char[] delimiterNomArchiDebVen = { '/' };
            string[] wordNomArchiDebVen = sNombreArchivo.Split(delimiterNomArchiDebVen);

            ObtenerDatosArchivosTAB(sRutaTemp, wordNomArchiDebVen[2], out dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
                return;
            else
                ds.Tables.Add(dt);



            result = (from c in sOUTNombreArchivos where c.Contains("TCCONTCABNEW") select c);
            sNombreArchivo = result.First<string>();
            char[] delimiterNomArchiTCCONCAB = { '/' };
            string[] wordNomArchiTCCONCAB = sNombreArchivo.Split(delimiterNomArchiTCCONCAB);

            result = (from c in sOUTNombreArchivos where c.Contains("TCCONTANEW") select c);
            sNombreArchivo = result.First<string>();
            char[] delimiterNomArchiTCCONDET = { '/' };
            string[] wordNomArchiTCCONDET = sNombreArchivo.Split(delimiterNomArchiTCCONDET);

            ObtenerDatosArchivosPipe(sRutaTemp, wordNomArchiTCCONCAB[2], wordNomArchiTCCONDET[2], out dtCab, out dtDet, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
                return;
            else
            {
                ds.Tables.Add(dtCab);
                ds.Tables.Add(dtDet);
            }
        }
        catch(Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            /*sEtiqueta = "Exception : INFORMACIÓN ARCHIVOS TXT 1";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;*/
        }
    }

    protected void btnCargarArchiContaNew_Click(object sender, EventArgs e)
    {
        

        
    }
}