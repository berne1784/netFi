using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics;
using System.Data;
using CapaDeDatosSuministros;
using CapaDatosObjetos;
using CapaDeValidacion;

public partial class Suministros_PopupSumBuscaKitSocio : System.Web.UI.Page
{
    string sPv_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "PopupSumBuscaKitSocio";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            //rblTipoBusqueda_SelectedIndexChanged(null, null);
            lblNumRegGRD.Text = "0";
            BuscarKits("FEC", "0", "01/01/1900", System.DateTime.Now.ToString("dd/MM/yyyy"), out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
        }
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoKit.Text = null;
        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        pnlFechas.Enabled = false;

        if (rblTipoBusqueda.SelectedValue == "COD")
            txtCodigoKit.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "FEC")
            pnlFechas.Enabled = true;
    }

    public void BuscarKits(string sTipoBusqueda, string sCodigoKit, string sFechaInicial, string sFechaFinal,
                                  out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsKits((objGeneral)Session["servidor"])).BuscaKits(sTipoBusqueda, sCodigoKit.Length == 0 ? "-1" : sCodigoKit, sFechaInicial, sFechaFinal, ((objUsario)Session["usuarios"]).SCodSuc,out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    grdBuscaKit.DataSource = ds.Tables[0];
                    grdBuscaKit.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : BUSCAR KIT";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : BUCAR KIT";
                sMensajeError = sError;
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

            sEtiqueta = "Exception : BUSCAR SOLICITUD";
            

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        lblNumRegGRD.Text = "0";
        try
        {
            if (rblTipoBusqueda.SelectedValue == "COD")
            {
                if (txtCodigoKit.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar el número de la solicitud...");
                    return;
                }
            }

            string sValidaFechas = (new clsValidacion().ValidaFecha("2", TxtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError));
            if (sMensajeError.Length != 0)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA FECHAS", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA FECHAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            BuscarKits(rblTipoBusqueda.SelectedValue, txtCodigoKit.Text, TxtFechaInicial.Text, txtFechaFinal.Text,
                              out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR KITS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR KITS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdBuscaKit_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdBuscaKit.Rows[int.Parse(lblNumRegGRD.Text)].BackColor = System.Drawing.Color.White;

                grdBuscaKit.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumRegGRD.Text = rowNum.ToString();

                ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + ((Label)grdBuscaKit.Rows[rowNum].FindControl("lblCodigoKitGRD")).Text + "');</script>", false);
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

              

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR KIT", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR KIT");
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
}