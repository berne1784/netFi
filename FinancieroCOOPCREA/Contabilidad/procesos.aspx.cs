using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;
using CapaDeValidacion;

public partial class Default2 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "Q_3CFRMPROCOM";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            DataSet dt = (new clsMonedas((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, "", "", out sError);
            cmbMoneda.DataValueField = "mon_codigo";
            cmbMoneda.DataTextField = "mon_descripcion";
            cmbMoneda.DataSource = dt.Tables[0];
            cmbMoneda.DataBind();
            cmbMoneda_SelectedIndexChanged(null, null);
            txtFechaInicio_CalendarExtender.SelectedDate = System.DateTime.Today;
            txtFechaFinal_CalendarExtender.SelectedDate = System.DateTime.Today;
            optNumeros_CheckedChanged(null, null);
        }
    }

    protected void cmbMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataSet dt = (new clsTipoDocumento((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                            ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                            cmbMoneda.SelectedValue.ToString(), "", "", out sError);

        DataRow dr = dt.Tables[0].NewRow();
        dr[0] = "-1";
        dr[1] = "Todos";
        dt.Tables[0].Rows.InsertAt(dr, 0);
        cmbTipoDocBus.DataValueField = "tip_doc_codigo";
        cmbTipoDocBus.DataTextField = "tip_doc_descripcion";
        cmbTipoDocBus.DataSource = dt.Tables[0];
        cmbTipoDocBus.DataBind();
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
        lblNumFallos.Text = "";
        lblNumSiFallos.Text = "";
        lblMensaje.Text = "";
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
        string sCodigoMoneda = cmbMoneda.SelectedValue.ToString();
        DataSet dt = (new clsComprobantes((objGeneral)Session["servidor"])).CargarDatosProcesos(sEstado, sNumI, sNumF, sFechaInicio.ToString(clsVariables.SFormatoFecha),
                                                                                        sFechaFinal.ToString(clsVariables.SFormatoFecha), 
                                                                                        ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                        sCodigoMoneda, cmbTipoDocBus.SelectedValue.ToString(), out sError);
        grdComprobantes.DataSource = dt.Tables[0];
        grdComprobantes.DataBind();
    }

    protected void cmdProcesar_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable("comprobantes");
        dt.Columns.Add("documento");
        dt.Columns.Add("com_numero");
        dt.Columns.Add("com_fecha");
        dt.Columns.Add("com_estado");
        dt.Columns.Add("com_concepto");
        dt.Columns.Add("com_fuente");
        dt.Columns.Add("selecionado");
        dt.Columns.Add("mensaje");
        dt.Columns.Add("d");
        dt.Columns.Add("c");
        for (int i = 0; i < grdComprobantes.Rows.Count; i++)
        {
            DataRow dw = dt.NewRow();
            dw["documento"] = ((Label)grdComprobantes.Rows[i].FindControl("lblDocumento")).Text;
            dw["com_numero"] = ((Label)grdComprobantes.Rows[i].FindControl("lblCodigo")).Text;
            dw["com_fecha"] = ((Label)grdComprobantes.Rows[i].FindControl("lblFecha")).Text;
            dw["com_estado"] = ((Label)grdComprobantes.Rows[i].FindControl("lblEstado")).Text;
            dw["com_concepto"] = ((Label)grdComprobantes.Rows[i].FindControl("lblConcepto")).Text;
            dw["com_fuente"] = ((Label)grdComprobantes.Rows[i].FindControl("lblFuente")).Text;
            dw["selecionado"] = ((CheckBox)grdComprobantes.Rows[i].FindControl("chkSeleccionar")).Checked ? "1" : "0";
            dw["mensaje"] = ((Label)grdComprobantes.Rows[i].FindControl("lblMensaje")).Text;
            dw["d"] = ((Label)grdComprobantes.Rows[i].FindControl("lblD")).Text;
            dw["c"] = ((Label)grdComprobantes.Rows[i].FindControl("lblC")).Text;
            dt.Rows.Add(dw);
        }
        string sNumSiFallo, sNumFallo, sTotal, sPV_Error;
        lblNumFallos.Text = "";
        lblNumSiFallos.Text = "";
        lblMensaje.Text = "";
        if ((new clsComprobantes((objGeneral)Session["servidor"])).ActualizarEstadoComprobantes(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, cmbMoneda.SelectedValue,
                                                                                        ((objUsario)Session["usuarios"]).SCodigoUser, optTipos.SelectedValue, ref dt, out sNumSiFallo, out sNumFallo, 
                                                                                        out sTotal,out sPV_Error, out sError))
        {
            if (sPV_Error.Length == 0)
            {
                lblNumSiFallos.Text = "Actulizaron " + sNumSiFallo.ToString() + " de " + sTotal;
                lblNumFallos.Text = "Falloron " + sNumFallo.ToString() + " de " + sTotal;
                lblMensaje.Text = "Se RealizoExitosamente";
                grdComprobantes.DataSource = dt;
                grdComprobantes.DataBind();
            }
            else
            {
                lblMensaje.Text = "MENSAJE BD : " +  sPV_Error;
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE BD : " + sPV_Error, sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE BD : " + sPV_Error);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        else
        {
            lblMensaje.Text = sError;
        }
        
    }
}