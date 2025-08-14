using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeValidacion;

public partial class Contabilidad_PopupListadoComprobantesMasivos : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "PopupListadoComprobantesMasivos";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            DataSet dt = (new clsTipoDocumento((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                        Request["codigomoneda"].ToString(), "", "", out sError);

            DataRow dr = dt.Tables[0].NewRow();
            dr[0] = "-1";
            dr[1] = "Todos";
            dt.Tables[0].Rows.InsertAt(dr, 0);
            cmbTipoDocBus.DataValueField = "tip_doc_codigo";
            cmbTipoDocBus.DataTextField = "tip_doc_descripcion";
            cmbTipoDocBus.DataSource = dt.Tables[0];
            cmbTipoDocBus.DataBind();

            txtFechaInicio_CalendarExtender.SelectedDate = System.DateTime.Today;
            txtFechaFinal_CalendarExtender.SelectedDate = System.DateTime.Today;
            optNumeros_CheckedChanged(null, null);

            string sMensajeError, sEtiqueta;

            Sucursales(out sMensajeError, out sEtiqueta);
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
    }

    private void Sucursales(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosSucursal(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlSucursalDestino.DataTextField = "descripcion";
                ddlSucursalDestino.DataValueField = "codigo_sucursal";
                ddlSucursalDestino.DataSource = dt.Tables[0];
                ddlSucursalDestino.DataBind();
                ddlSucursalDestino_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : SUCURSALES";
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

            sEtiqueta = "Exception : SUCURSALES";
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

    protected void optNumeros_CheckedChanged(object sender, EventArgs e)
    {
        pnlBusNumeros.Visible = true;
        pnlBusFechas.Visible = false;
    }
    protected void optFechas_CheckedChanged(object sender, EventArgs e)
    {
        pnlBusNumeros.Visible = false;
        pnlBusFechas.Visible = true;
    }
    protected void cmdBuscar_Click(object sender, EventArgs e)
    {
        string sNumI = "0", sNumF = "0", sEstado = "";
        DateTime sFechaInicio = DateTime.Now, sFechaFinal = DateTime.Now;
        if (optNumeros.Checked)
        {
            sFechaInicio = DateTime.Now;
            sFechaFinal = DateTime.Now;
            try
            {
                sNumI = Convert.ToDecimal(txtNumI.Text).ToString();
            }
            catch { sNumI = "0"; }
            try
            {
                sNumF = Convert.ToDecimal(txtNumF.Text).ToString();
            }
            catch { sNumF = "0"; }
            sEstado = "NUMERO";
        }
        if (optFechas.Checked)
        {
            txtFechaInicio_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaInicio.Text);
            sFechaInicio = txtFechaInicio_CalendarExtender.SelectedDate.Value;
            txtFechaFinal_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaFinal.Text);
            sFechaFinal = txtFechaFinal_CalendarExtender.SelectedDate.Value;
            sNumI = "0";
            sNumF = "0";
            sEstado = "FECHA";
        }
        string sCodigoMoneda = Request["codigomoneda"].ToString();
        DataSet dt = (new clsComprobantes((objGeneral)Session["servidor"])).CargarDatos(sEstado, sNumI, sNumF, sFechaInicio.ToString(clsVariables.SFormatoFecha),
                                                                                        sFechaFinal.ToString(clsVariables.SFormatoFecha), optEstados.SelectedValue,
                                                                                        ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        txtCodigoSucursalDestino.Text, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                        sCodigoMoneda, "", cmbTipoDocBus.SelectedValue.ToString(), "-1", out sError);
        grdComprobantes.DataSource = dt.Tables[0];
        grdComprobantes.DataBind();
    }
    protected void grdComprobantes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = ((Label)grdComprobantes.Rows[rowNum].FindControl("lblCodigo")).Text;
            sCodigo = sCodigo + ":" + ((Label)grdComprobantes.Rows[rowNum].FindControl("lblCodigoSucursalGRD")).Text;
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + sCodigo + "');</script>", false);
        }
    }

    protected void ddlSucursalDestino_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoSucursalDestino.Text = ddlSucursalDestino.SelectedValue;
    }
}