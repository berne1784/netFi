using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatosActivosFijos;
using CapaDeValidacion;

public partial class ActivosFijos_PopupBusquedaSolicitudCompra : System.Web.UI.Page
{
    string sPv_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "PopupBusquedaSolicitudCompra";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            rblTipoBusqueda_SelectedIndexChanged(null, null);
        }
    }

    public void RecuperarDatos(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ConsultaSolicitud(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser, rblTipoBusqueda.SelectedValue, "", txtNumeroSolicitud.Text.Length !=0 ? txtNumeroSolicitud.Text : "0", TxtFechaInicial.Text,txtFechaFinal.Text, out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    grdListaSolicitudCompra.DataSource = ds.Tables[0];
                    grdListaSolicitudCompra.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : RECUPERAR SOLICITUD";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : RECUPERAR SOLICITUD";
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECUPERAR SOLICITUD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECUPERAR SOLICITUD");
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
        pnlNumSoli.Enabled = false;
        pnlFechas.Enabled = false;
        TxtFechaInicial.Text = System.DateTime.Now.ToShortDateString();
        txtFechaFinal.Text = System.DateTime.Now.ToShortDateString();

        if (rblTipoBusqueda.SelectedValue == "C")
            pnlNumSoli.Enabled = true;


        if (rblTipoBusqueda.SelectedValue == "F")
            pnlFechas.Enabled = true;
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        RecuperarDatos(out sMensajeError, out sEtiqueta);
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

    protected void grdListaSolicitudCompra_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string estado = e.CommandName;
            if (estado == "seleccionar")
            {
                ////////////////////////////////////////////
                for (int i = 0; i < grdListaSolicitudCompra.Rows.Count; i++)
                {
                    grdListaSolicitudCompra.Rows[i].BackColor = System.Drawing.Color.White;
                }
                int rowNum = int.Parse(e.CommandArgument.ToString());
                grdListaSolicitudCompra.Rows[rowNum].BackColor = System.Drawing.Color.Aqua;
                ////////////////////////////////////////////

                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdListaSolicitudCompra.Rows[index];
                string cod_cli = ((Label)grdListaSolicitudCompra.Rows[rowNum].FindControl("lblNumeroSolicitudGRDSOLICOM")).Text;
                string sCodigoDoc = ((Label)grdListaSolicitudCompra.Rows[rowNum].FindControl("lblTipoDocumentoGRDSOLICOM")).Text;
                ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + cod_cli + "','" + sCodigoDoc + "');</script>", false);
            }
        }
        catch (Exception ex)
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR");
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