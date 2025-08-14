using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatosActivosFijos;
using CapaDeDatosCompras;
using CapaDeValidacion;

public partial class ActivosFijos_PopupActivosAutorizados : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "SolicitudCompra";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            rblTipoBusqueda_SelectedIndexChanged(null, null);
        }
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtNumeroSolicitud.Enabled = false;
        pnlFechas.Enabled = false;

        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtNumeroSolicitud.Text = null;

        if (rblTipoBusqueda.SelectedValue == "COD")
            txtNumeroSolicitud.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "FEC")
            pnlFechas.Enabled = true;
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaActivosAutorizadas(rblTipoBusqueda.SelectedValue, txtNumeroSolicitud.Text, TxtFechaInicial.Text, txtFechaFinal.Text, ((objUsario)Session["usuarios"]).SCodigoUser,out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grDetalleSolicitud.DataSource = ds.Tables[0];
                    grDetalleSolicitud.DataBind();
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSCAR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSCAR");
                        return;
                    }
                    else
                    {
                        OKMessageBox.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR");
                    return;
                }
                else
                {
                    OKMessageBox.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox.ShowMessage(sMensajeAUDI, "Exception : BUSCAR");
                return;
            }
            else
            {
                OKMessageBox.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grDetalleSolicitud_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string estado = e.CommandName;
            if (estado == "seleccionar")
            {
                ////////////////////////////////////////////
                for (int i = 0; i < grDetalleSolicitud.Rows.Count; i++)
                {
                    grDetalleSolicitud.Rows[i].BackColor = System.Drawing.Color.White;
                }
                int rowNum = int.Parse(e.CommandArgument.ToString());
                grDetalleSolicitud.Rows[rowNum].BackColor = System.Drawing.Color.Aqua;

                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grDetalleSolicitud.Rows[index];
                string sNumeroSolicitud = ((Label)grDetalleSolicitud.Rows[rowNum].FindControl("lblNumeroSolicitudGRDDEP")).Text;
                string sID = ((Label)grDetalleSolicitud.Rows[rowNum].FindControl("lblIdGRDDEP")).Text;
                string sIdAsignacion = ((Label)grDetalleSolicitud.Rows[rowNum].FindControl("lblIDAsignaGRDDEP")).Text;
                string sCodigoUsuario = ((Label)grDetalleSolicitud.Rows[rowNum].FindControl("lblCodigoUsuarioAsigGRDDEP")).Text;

                ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + sNumeroSolicitud + "','" + sID + "','"+ sIdAsignacion + "','"+ sCodigoUsuario + "');</script>", false);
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR SOLICITUD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR SOLICITUD");
                return;
            }
            else
            {
                OKMessageBox.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
}