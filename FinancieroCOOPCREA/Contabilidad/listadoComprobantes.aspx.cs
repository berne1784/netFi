using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;

public partial class listadoComprobantes : System.Web.UI.Page
{
    string sError;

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
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                        sCodigoMoneda, "", cmbTipoDocBus.SelectedValue.ToString(),"-1", out sError);
        grdComprobantes.DataSource = dt.Tables[0];
        grdComprobantes.DataBind();
    }
    protected void grdComprobantes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = ((Label)grdComprobantes.Rows[rowNum].FindControl("lblCodigo")).Text;
            sCodigo = sCodigo + ":" + ((Label)grdComprobantes.Rows[rowNum].FindControl("lblIdentificadorGRD")).Text;
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + sCodigo + "');</script>", false);
        }
    }
}