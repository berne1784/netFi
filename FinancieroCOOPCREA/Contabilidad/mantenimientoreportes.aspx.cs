using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;

public partial class Default3 : System.Web.UI.Page
{
    string sError;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            DataTable dtTipoCuenta = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosTipoCuentas(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                            ((objUsario)Session["usuarios"]).SCodSuc, out sError).Tables[0];
            cmbTipoCuenta.DataValueField = "tip_cue_codigo";
            cmbTipoCuenta.DataTextField = "tip_cue_descripcion";
            cmbTipoCuenta.DataSource = dtTipoCuenta;
            cmbTipoCuenta.DataBind();

            DataSet dt = (new clsMonedas((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                ((objUsario)Session["usuarios"]).SCodSuc, "", "", out sError);
            cmbMoneda.DataValueField = "mon_codigo";
            cmbMoneda.DataTextField = "mon_descripcion";
            cmbMoneda.DataSource = dt.Tables[0];
            cmbMoneda.DataBind();
            cmbMoneda_SelectedIndexChanged(null, null);
            nuevo();
        }
    }
    protected void cmdCargarCuenta_Click(object sender, EventArgs e)
    {
        if (txtNumCuentaPlan.Text.Trim().Length == 0)
        {
            lblNomCuentaPlan.Text = "";
            lblTipoCuentaPlan.Text = "";
            lblMensaje.Text = "";
            return;
        }
        try
        {
            DataSet dt = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                               ((objUsario)Session["usuarios"]).SCodSuc, txtMoneda.Text, lblCodigoTipoCuenta.Text,
                                                                                               txtNumCuentaPlan.Text, "", "C", out sError);
            lblNomCuentaPlan.Text = dt.Tables[0].Rows[0]["cue_descripcion"].ToString();
            txtDescripcion.Text = dt.Tables[0].Rows[0]["cue_descripcion"].ToString();
            lblTipoCuentaPlan.Text = dt.Tables[0].Rows[0]["cue_grup_mov"].ToString().Equals("1") ? "M" : "G";
            if (lblTipoCuentaPlan.Text.Equals("G"))
                lblMensaje.Text = "Cuenta de Grupo Verificar";
            else
                lblMensaje.Text = "";
        }
        catch
        {
            lblNomCuentaPlan.Text = "";
            lblTipoCuentaPlan.Text = "";
            lblMensaje.Text = "Cuenta No Existe";
        }
    }

    protected void cmbMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtMoneda.Text = cmbMoneda.SelectedValue.ToString();
        lblMensajeMoneda.Text = "";
    }
    protected void txtMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbMoneda.SelectedValue = txtMoneda.Text;
            lblMensajeMoneda.Text = "";
            cmbMoneda_SelectedIndexChanged(null, null);
        }
        catch
        {
            lblMensajeMoneda.Text = "No Existe la Moneda";
        }
    }

    protected void cmbTipoCuenta_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblCodigoTipoCuenta.Text = cmbTipoCuenta.SelectedValue;
    }

    public void nuevo()
    {
        txtCodigoReporte.Text = "";
        txtDescCab.Text = "";
        txtColA.Text = "";
        txtColB.Text = "";
        txtColC.Text = "";
        txtColD1.Text = "";
        cmbTipo.SelectedIndex=0;
        dtDatos.detalleReporteDataTable dtDetalle = new dtDatos.detalleReporteDataTable();
        ViewState.Add("detalle", dtDetalle);
        cmbTipoCuenta.SelectedValue = "3";
        cmbTipoCuenta_SelectedIndexChanged(null, null);
    }
    protected void grdDetalle_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        grdDetalle.EditIndex = -1;
        grdDetalle.DataSource = (DataTable)ViewState["detalle"];
        grdDetalle.DataBind();
    }
    protected void grdDetalle_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int rowNum = e.RowIndex;
        DataTable dtDetalle = (DataTable)ViewState["detalle"];
        dtDetalle.Rows.RemoveAt(rowNum);
        ViewState["detalle"] = dtDetalle;
        grdDetalle.DataSource = dtDetalle;
        grdDetalle.DataBind();
    }
    protected void grdDetalle_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdDetalle.EditIndex = e.NewEditIndex;
        grdDetalle.DataSource = (DataTable)ViewState["detalle"];
        grdDetalle.DataBind();
    }
    protected void grdDetalle_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        DataTable dtDetalle = (DataTable)ViewState["detalle"];
        string sConcepto = ((TextBox)grdDetalle.Rows[e.RowIndex].FindControl("txtConcepto")).Text;
        string sRepColm = ((TextBox)grdDetalle.Rows[e.RowIndex].FindControl("txtRepColumna")).Text;
        string sRepConVal = ((DropDownList)grdDetalle.Rows[e.RowIndex].FindControl("cmbRepConValor")).SelectedValue.ToString();
        string sRepValOpt = ((DropDownList)grdDetalle.Rows[e.RowIndex].FindControl("cmbRepValorObtiene")).SelectedValue.ToString();
        string sRepRepImp = ((DropDownList)grdDetalle.Rows[e.RowIndex].FindControl("cmbRepImp")).SelectedValue.ToString();
        string sRepAcum = ((TextBox)grdDetalle.Rows[e.RowIndex].FindControl("txtRepAcum")).Text;
        string sRepOp = ((TextBox)grdDetalle.Rows[e.RowIndex].FindControl("txtRepOpe")).Text;
        string sNumOrd = ((TextBox)grdDetalle.Rows[e.RowIndex].FindControl("txtNumLinea")).Text;

        dtDetalle.Rows[e.RowIndex]["CONCEPTO"] = sConcepto;
        dtDetalle.Rows[e.RowIndex]["REP_COLUMNA"] = sRepColm;
        dtDetalle.Rows[e.RowIndex]["REP_CON_VAL"] = sRepConVal;
        dtDetalle.Rows[e.RowIndex]["REP_VALOR_OBTIENE"] = sRepValOpt;
        dtDetalle.Rows[e.RowIndex]["REP_IMPRIME"] = sRepRepImp;
        dtDetalle.Rows[e.RowIndex]["REP_ACUMULA"] = sRepAcum;
        dtDetalle.Rows[e.RowIndex]["REP_OPERACION"] = sRepOp;
        dtDetalle.Rows[e.RowIndex]["NUMERO_LINEA"] = sNumOrd;

        ViewState["detalle"] = dtDetalle;
        grdDetalle.EditIndex = -1;
        grdDetalle.DataSource = (DataTable)ViewState["detalle"];
        grdDetalle.DataBind();

    }
    protected void cmdAgregar_Click(object sender, EventArgs e)
    {
        if (txtNumOrd.Text.Trim().Length > 0)
        {
            DataTable dtDetalle = (DataTable)ViewState["detalle"];
            dtDetalle.Rows.Add(cmbTipoCuenta.SelectedValue.ToString(), cmbTipoCuenta.SelectedItem.Text, txtNumCuentaPlan.Text, lblNomCuentaPlan.Text,
                                txtDescripcion.Text, txtColPintar.Text, cmbREP_CON_VAL.SelectedValue.ToString(), cmbREP_VALOR_OBTIENE.SelectedValue.ToString(),
                                cmbREP_IMPRIME.SelectedValue.ToString(), txtResulAcum.Text, txtOpeEjecutar.Text, txtNumOrd.Text);
            ViewState["detalle"] = dtDetalle;
            grdDetalle.DataSource = dtDetalle;
            grdDetalle.DataBind();
            cmbTipoCuenta.SelectedValue = "3";
            cmbTipoCuenta_SelectedIndexChanged(null, null); 
            txtNumCuentaPlan.Text = "";
            lblNomCuentaPlan.Text = "";
            txtDescripcion.Text = "";
            txtColPintar.Text = "";
            cmbREP_CON_VAL.SelectedIndex = 0;
            cmbREP_VALOR_OBTIENE.SelectedIndex = 0;
            cmbREP_IMPRIME.SelectedIndex = 0;
            txtResulAcum.Text = "";
            txtOpeEjecutar.Text = "";
            txtNumOrd.Text = "";
        }
    }
    protected void ibGuarda_Click(object sender, ImageClickEventArgs e)
    {
        if (txtCodigoReporte.Text.Trim().Length == 0)
        {
            lblMensaje.Text = "Reporte sin Codigo";
            return;
        }
        string sCodDev;
        if ((new clsManteReportes((objGeneral)Session["servidor"])).GrabarDatos(txtCodigoReporte.Text, txtDescCab.Text, txtColA.Text, txtColB.Text, txtColC.Text,
                                                                        txtColD1.Text, cmbTipo.SelectedValue.ToString(), ((objUsario)Session["usuarios"]).SCodigoPer,
                                                                        ((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text, (DataTable)ViewState["detalle"],
                                                                        out sError))
        {
            lblMensaje.Text = "Grabo Satisfactoriamente";
        }
        else
        {
            lblMensaje.Text = sError;
        }

    }
    protected void ibBusca_Click(object sender, ImageClickEventArgs e)
    {
        Iframe2.Attributes["src"] = "busquedamanrep.aspx";
        ModalPopupExtender3.Show();
    }
    protected void cmdMatenimiento_Click(object sender, EventArgs e)
    {
        DataSet dt = (new clsManteReportes((objGeneral)Session["servidor"])).CargarDatosMatReporte(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoPer, txtCodigoReporte.Text, out sError);
        //cmbMoneda.SelectedValue = dt.Tables[0].Rows[0][""].ToString();
        //cmbMoneda_SelectedIndexChanged(null, null);
        txtDescCab.Text = dt.Tables[0].Rows[0]["REP_DESCRIPCION"].ToString();
        txtColA.Text = dt.Tables[0].Rows[0]["REP_COLUMNA1"].ToString();
        txtColB.Text = dt.Tables[0].Rows[0]["REP_COLUMNA2"].ToString();
        txtColC.Text = dt.Tables[0].Rows[0]["REP_COLUMNA3"].ToString();
        txtColD1.Text = dt.Tables[0].Rows[0]["REP_COLUMNA4"].ToString();
        cmbTipo.SelectedValue = dt.Tables[0].Rows[0]["REP_TIPO"].ToString();
        DataTable dtDetalle = new dtDatos.detalleReporteDataTable();
        dtDetalle.Merge(dt.Tables[1]);
        ViewState["detalle"] = dtDetalle;
        grdDetalle.DataSource = dtDetalle;
        grdDetalle.DataBind();
    }
    protected void ibNuevo_Click(object sender, ImageClickEventArgs e)
    {
        nuevo();
    }
}