using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosMantenimiento;
using CapaDeValidacion;

public partial class Mantenimiento_ConciliacionAPP : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CON_APP";
    clsTexto t = new clsTexto();
    r2d2 r = new r2d2();
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    private void agregarTexto(List<string> L, string sRuta)
    {
        try
        {
            System.IO.File.Delete(sRuta);
        }
        catch { }

        string texto = "";

        System.IO.StreamWriter sw = new System.IO.StreamWriter(sRuta, true);
        for (int i = 0; i < L.Count; i++)
        {
            texto = L[i];
            sw.WriteLine(texto);
        }
        sw.Close();

        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);

    }

    protected void btnGenerar_Click(object sender, EventArgs e)
    {
        try
        {
            string sCodigoInsFinanciera, fecha, sMensajeError;
            sCodigoInsFinanciera = "1593";
            fecha = System.DateTime.Now.ToString("yyyyMMdd");

            string s;
            List<string> L = new List<string>();

            string sValidaFechas = (new clsValidacion()).ValidaFecha("2", txtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, "VALIDA FECHAS");
                return;
            }
            
            DataSet ds = (new clsMantenimiento((objGeneral)Session["servidor"])).GeneraArchivoConciliacion(txtFechaInicial.Text, txtFechaFinal.Text, out sError);
            if (sError.Length == 0)
            {
                string fic = r.pathTemp + @"temp\IN_" + ds.Tables[0].Rows[0]["codigo_entidad"].ToString() + "_" + ds.Tables[0].Rows[0]["fechaUltmov"].ToString() + ".dat";//***RUTA Y NOMBRE DEL ARCHIVO

                //****CABECERA****
                s = (ds.Tables[0].Rows[0][0].ToString());
                L.Add(s);
                //*****FIN CABECERA*****

                //***DETALLE***
                for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                {
                    s = (ds.Tables[1].Rows[i][0].ToString());
                    L.Add(s);
                }

                //***FIN DETALLE*****

                t.cierra();

                agregarTexto(L, fic);

                if (Directory.Exists(fic))
                {
                    Directory.Delete(fic, true);
                }
                Response.Redirect("~/printxls.aspx?archivo=" + fic);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR ARCHIVO DE CONCILIACIÓN BANCARIA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR ARCHIVO DE CONCILIACIÓN BANCARIA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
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

        
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO DE CONCILIACIÓN BANCARIA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO DE CONCILIACIÓN BANCARIA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }
}