using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatosContabilidad;
using System.Diagnostics;
using CapaDeValidacion;

public partial class Contabilidad_PopupDistribucionEstResult : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "PopupDistribucionEstResult";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            TipoDocumentos(out sMensajeError, out sEtiqueta);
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

            rblTipoBusqueda_SelectedIndexChanged(null, null);
        }
    }

    private void TipoDocumentos(out string sMensajeError, out string sEtiqueta)
    {
        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            DataSet dt = (new clsTipoDocumento((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                        "1", "", "", out sError);
            if (sError.Length == 0)
            {
                ddlTipoDocumento.DataValueField = "tip_doc_codigo";
                ddlTipoDocumento.DataTextField = "tip_doc_descripcion";
                ddlTipoDocumento.DataSource = dt.Tables[0];
                ddlTipoDocumento.DataBind();

                ddlTipoDocumento_SelectedIndexChanged(null, null);
            }
            else
            {
                sMensajeError = "ERROR : DATOS TIPO DOCUMENTO";
                sEtiqueta = sError;
            }
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception : DATOS TIPO DOCUMENTO";
            sEtiqueta = "" + ex;
        }
    }

    private void BusquedaDisExtResult(out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error = "", sFiltro = "";

        sMensajeError = "";
        sEtiqueta = "";
       
        try
        {
            if (rblTipoBusqueda.SelectedValue == "NUM")
                sFiltro = txtNumero.Text;

            if (rblTipoBusqueda.SelectedValue == "TDOC")
                sFiltro = txtCodTipoDocumento.Text;


            DataSet ds = (new clsDistribucionEstResultados((objGeneral)Session["servidor"])).BuscaDistribucionEstResul(rblTipoBusqueda.SelectedValue,sFiltro,
                                                                                             TxtFechaInicial.Text,txtFechaFinal.Text,((objUsario)Session["usuarios"]).SCodigoPer,"18", 
                                                                                             out sPV_Error,out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdBusqueda.DataSource = ds.Tables[0];
                    grdBusqueda.DataBind();
                }
                else
                {
                    sMensajeError = "MENSAJE_BD : BUSQUEDA";
                    sEtiqueta = "";
                }
            }
            else
            {
                sMensajeError = "ERROR : BUSQUEDA";
                sEtiqueta = sError;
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

            sEtiqueta = "Exception : BUSQUEDA";
            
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

    protected void ddlTipoDocumento_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodTipoDocumento.Text = ddlTipoDocumento.SelectedValue;
    }

    protected void bntBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        BusquedaDisExtResult(out sMensajeError, out sEtiqueta);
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

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtNumero.Enabled = false;
        txtNumero.Text = null;
        ddlTipoDocumento.Enabled = false;
        ddlTipoDocumento.SelectedIndex = 0;
        ddlTipoDocumento_SelectedIndexChanged(null, null);
        pnlFechas.Enabled = false;
        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        if(rblTipoBusqueda.SelectedValue== "NUM")
            txtNumero.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "TDOC")
            ddlTipoDocumento.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "FEC")
            pnlFechas.Enabled = true;
    }

    protected void grdBusqueda_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string estado = e.CommandName;
            if (estado == "seleccionar")
            {
                for (int i = 0; i < grdBusqueda.Rows.Count; i++)
                    grdBusqueda.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());
                grdBusqueda.Rows[rowNum].BackColor = System.Drawing.Color.Aqua;

                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdBusqueda.Rows[index];
                string cod_cli = ((Label)grdBusqueda.Rows[rowNum].FindControl("lblNumeroDistribucionGRDBUS")).Text;
                ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + cod_cli + "');</script>", false);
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR DISTRIBUCIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR DISTRIBUCIÓN");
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