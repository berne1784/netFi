using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatosFacilito;
using CapaDeValidacion;
using System.IO;
using System.Diagnostics;

public partial class Facilito_ConciliacionTransacciones : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    clsTexto t = new clsTexto();
    r2d2 r = new r2d2();
    const string CODIGO_OPCION = "C_CONCILIACION_FACILITO";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            txtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        }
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
            string sMensajeError;

            string s;
            List<string> L = new List<string>();

            string sValidaFechas = (new clsValidacion()).ValidaFecha("2", txtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, "VALIDA FECHAS");
                return;
            }

            DataSet ds = (new clsProcedimientosFACILITO((objGeneral)Session["servidor"])).DatosConciliacion(txtFechaInicial.Text, txtFechaFinal.Text,out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                string fic = r.pathTemp + @"temp\BC_" + ds.Tables[1].Rows[0]["ABA_ADQUIRENTE"].ToString() + "_" + System.DateTime.Now.ToString("yyyyMMdd") + ".dat";//***RUTA Y NOMBRE DEL ARCHIVO

                //***DETALLE***
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    s = (ds.Tables[0].Rows[i][0].ToString());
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
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR ARCHIVO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR ARCHIVO");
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