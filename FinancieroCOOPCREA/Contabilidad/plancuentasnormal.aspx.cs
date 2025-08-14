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

public partial class _Default : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "P4_CFRMPLAN";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");


        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            DataTable dtTipoCuenta = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosTipoCuentas(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                                    ((objUsario)Session["usuarios"]).SCodSuc, out sError).Tables[0];
            ViewState.Add("tipocuenta", dtTipoCuenta);
            cmbTipoCuenta.DataTextField = "tip_cue_descripcion";
            cmbTipoCuenta.SelectedValue = "Patrimonio";
            cmbTipoCuenta.DataSource = dtTipoCuenta;
            cmbTipoCuenta.DataBind();
            cmbTipoCuenta_SelectedIndexChanged(null, null);
            DataSet dt = (new clsBancos((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, "", "", out sError);
            cmbBanco.DataBind();
            cmbBanco.DataTextField = "ban_descripcion";
            cmbBanco.DataValueField = "ban_codigo";
            cmbBanco.DataSource = dt.Tables[0];
            cmbBanco.DataBind();
            dt = (new clsActividades((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, "", "", out sError);
            cmbActividad.DataTextField = "act_descripcion";
            cmbActividad.DataValueField = "act_codigo";
            cmbActividad.DataSource = dt.Tables[0];
            cmbActividad.DataBind();
            dt = (new clsMonedas((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, "", "", out sError);
            cmbMoneda.DataTextField = "mon_descripcion";
            cmbMoneda.DataValueField = "mon_codigo";
            cmbMoneda.DataSource = dt.Tables[0];
            cmbMoneda.DataBind();

            optGrupo_CheckedChanged(null, null);
            optGrupo.Checked = true;
            nuevoRegistro();
            pnlPanelGrilla.Visible = true;
            pnlPanelImprimir.Visible = false;
        }
    }
    protected void cmdBuscarCuentas_Click(object sender, EventArgs e)
    {
        try
        {
            DataRow dr = ((DataTable)ViewState["tipocuenta"]).Rows[cmbTipoCuenta.SelectedIndex];
            if (!((DataTable)ViewState["tipocuenta"]).Rows[cmbTipoCuenta.SelectedIndex].ToString().Equals("-1"))
            {
                DataSet dt = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                    ((objUsario)Session["usuarios"]).SCodSuc, "", dr["tip_cue_codigo"].ToString(), txtNumCuentaBus.Text,
                                                                                                    txtNombreCuentaBus.Text, "T", out sError);
                if (sError.Length == 0)
                {
                    grdDatos.DataSource = dt.Tables[0];
                    grdDatos.DataBind();
                    pnlPanelGrilla.Visible = true;
                    pnlPanelImprimir.Visible = false;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR CUENTAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR CUENTAS");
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
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR CUENTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR CUENTAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void cmbTipoCuenta_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataRow dr = ((DataTable)ViewState["tipocuenta"]).Rows[cmbTipoCuenta.SelectedIndex];
        if (!dr["tip_cue_descripcion"].ToString().Equals("Ninguno"))
        {
            string sMensaje = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosCrearPlan(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, dr["tip_cue_codigo"].ToString(), dr["moduloplan"].ToString(), out sError);
            DataSet dt = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosNiveles(dr["parametro"].ToString(), ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, out sError);
            grdNiveles.DataSource = dt.Tables[0];
            grdNiveles.DataBind();
            lblMensaje.Text = "";
            lblMensajeGrabado.Text = "";
            lblNuevo.Text = "NEW";
        }
        else
        {
            txtNombreCuenta.Text = "";
            txtNumeroCuenta.Text = "";
            lblNuevo.Text = "";
            lblMensaje.Text = "";
            lblMensajeGrabado.Text = "";
            lblNuevo.Text = "NEW";
            Panel1.Visible = false;
        }
    }
    protected void cmdBuscarPlanCuentas_Click(object sender, EventArgs e)
    {
        DataRow dr = ((DataTable)ViewState["tipocuenta"]).Rows[cmbTipoCuenta.SelectedIndex];
        string sMen = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosValidacion(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                    ((objUsario)Session["usuarios"]).SCodSuc, dr["tip_cue_codigo"].ToString(),
                                                                                                    dr["parametro"].ToString(), txtNumeroCuenta.Text, out sError);
        if (sMen.Equals("SI"))
        {
            lblMensaje.Text = "Cuenta Nueva";
            txtNombreCuenta.Text = "";
            lblNuevo.Text = "NEW";
            cmbMoneda.SelectedIndex = 0;
            cmbActividad.SelectedIndex = 0;
            cmbBanco.SelectedIndex = 0;
            txtNumCuenta.Text = "";
        }
        else
        {
            if (sMen.Equals("Cuenta ya esta creada"))
            {
                DataSet dataSetArbol = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosArbol(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                                ((objUsario)Session["usuarios"]).SCodSuc, dr["tip_cue_codigo"].ToString(),
                                                                                                                dr["parametro"].ToString(), txtNumeroCuenta.Text, dr["moduloplan"].ToString(), out sError);
                txtNombreCuenta.Text = dataSetArbol.Tables[0].Rows[0]["cue_descripcion"].ToString();
                txtNumeroCuenta.Text = dataSetArbol.Tables[0].Rows[0]["cue_codigo"].ToString();
                lblNuevo.Text = dataSetArbol.Tables[0].Rows[0]["cue_codigo"].ToString();
                optGrupo.Checked = dataSetArbol.Tables[0].Rows[0]["cue_grup_mov"].ToString().Equals("0") ? true : false;
                optMovimiento.Checked = dataSetArbol.Tables[0].Rows[0]["cue_grup_mov"].ToString().Equals("1") ? true : false;
                Panel1.Visible = dataSetArbol.Tables[0].Rows[0]["cue_grup_mov"].ToString().Equals("1") ? true : false;
                lblMensaje.Text = sMen;
            }
            else
            {
                nuevoRegistro();
                lblMensaje.Text = sMen;
            }
        }
    }
    void nuevoRegistro()
    {
        lblNuevo.Text = "NEW";
        txtNombreCuenta.Text = "";
        txtNumeroCuenta.Text = "";
        lblMensaje.Text = "";
        lblMensajeGrabado.Text = "";
        optGrupo.Checked = true;
        optMovimiento.Checked = false;
        optGrupo_CheckedChanged(null, null);
        cmbMoneda.SelectedIndex = 0;
        cmbActividad.SelectedIndex = 0;
        cmbBanco.SelectedIndex = 0;
        txtNumCuenta.Text = "";
    }
    protected void optGrupo_CheckedChanged(object sender, EventArgs e)
    {
        Panel1.Visible = false;
    }
    protected void optMovimiento_CheckedChanged(object sender, EventArgs e)
    {
        Panel1.Visible = true;
    }
    protected void cmdGrabar_Click(object sender, EventArgs e)
    {
        string sMensaje, sGrupo = "";
        if (optGrupo.Checked)
            sGrupo = "G";
        else
            sGrupo = "M";
        DataRow dr = ((DataTable)ViewState["tipocuenta"]).Rows[cmbTipoCuenta.SelectedIndex];
        if ((new clsPlanCuentas((objGeneral)Session["servidor"])).GrabarDatosPlanCuentas(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                         ((objUsario)Session["usuarios"]).SCodSuc, dr["tip_cue_codigo"].ToString(), 
                                                                                         txtNumeroCuenta.Text, lblNuevo.Text, txtNombreCuenta.Text,
                                    cmbMoneda.SelectedValue.ToString(), cmbActividad.SelectedValue.ToString(), cmbBanco.SelectedValue.ToString(),
                                    txtNumCuenta.Text, sGrupo, dr["parametro"].ToString(), "GRABAR", out sMensaje, out sPV_Error,out sError))
        {
            if (sPV_Error.Length == 0)
            {
                cmbTipoCuenta_SelectedIndexChanged(null, null);
                lblNuevo.Text = txtNumeroCuenta.Text;
                lblMensajeGrabado.Text = sMensaje;
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR");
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
            //lblMensajeGrabado.Text=sError;

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void grdDatos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            DataRow dr = ((DataTable)ViewState["tipocuenta"]).Rows[cmbTipoCuenta.SelectedIndex];
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sNumeroCuenta = ((Label)grdDatos.Rows[rowNum].FindControl("txtNumCuenta")).Text;
            DataSet dt = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                               ((objUsario)Session["usuarios"]).SCodSuc,"", dr["tip_cue_codigo"].ToString(),
                                                                                               sNumeroCuenta, "", "C", out sError);
            txtNombreCuenta.Text = dt.Tables[0].Rows[0]["cue_descripcion"].ToString();
            txtNumeroCuenta.Text = dt.Tables[0].Rows[0]["cue_codigo"].ToString();
            lblNuevo.Text = dt.Tables[0].Rows[0]["cue_codigo"].ToString();
            optGrupo.Checked = dt.Tables[0].Rows[0]["cue_grup_mov"].ToString().Equals("0") ? true : false;
            optMovimiento.Checked = dt.Tables[0].Rows[0]["cue_grup_mov"].ToString().Equals("1") ? true : false;
            Panel1.Visible = dt.Tables[0].Rows[0]["cue_grup_mov"].ToString().Equals("1") ? true : false;
            if (dt.Tables[0].Rows[0]["cue_grup_mov"].ToString().Equals("1") ? true : false)
            {
                cmbMoneda.SelectedValue = dt.Tables[0].Rows[0]["mon_codigo"].ToString();
                cmbActividad.SelectedValue = dt.Tables[0].Rows[0]["act_codigo"].ToString();
                cmbBanco.SelectedValue = dt.Tables[0].Rows[0]["ban_codigo"].ToString();
                txtNumCuenta.Text = dt.Tables[0].Rows[0]["cue_numero"].ToString();
            }

        }
    }
    protected void cmdNuevo_Click(object sender, EventArgs e)
    {
        nuevoRegistro();
    }
    protected void cmdEliminar_Click(object sender, EventArgs e)
    {
        string sMensaje, sGrupo = "";
        if (optGrupo.Checked)
            sGrupo = "G";
        else
            sGrupo = "M";
        DataRow dr = ((DataTable)ViewState["tipocuenta"]).Rows[cmbTipoCuenta.SelectedIndex];
        if ((new clsPlanCuentas((objGeneral)Session["servidor"])).GrabarDatosPlanCuentas(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                         ((objUsario)Session["usuarios"]).SCodSuc, dr["tip_cue_codigo"].ToString(),
                                                                                         txtNumeroCuenta.Text, lblNuevo.Text, txtNombreCuenta.Text,
                                    cmbMoneda.SelectedValue.ToString(), cmbActividad.SelectedValue.ToString(), cmbBanco.SelectedValue.ToString(),
                                    txtNumCuenta.Text, sGrupo, dr["parametro"].ToString(), "ELIMINAR", out sMensaje, out sPV_Error, out sError))
        {
            if (sPV_Error.Length == 0)
            {
                lblNuevo.Text = "NEW";
                cmbTipoCuenta_SelectedIndexChanged(null, null);
                lblMensajeGrabado.Text = sMensaje;
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR 1", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR 1");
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
            //lblMensajeGrabado.Text = sError;

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR 1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR 1");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void cmdImprimirCuentas_Click(object sender, EventArgs e)
    {
        DataRow dr = ((DataTable)ViewState["tipocuenta"]).Rows[cmbTipoCuenta.SelectedIndex];
        if (!((DataTable)ViewState["tipocuenta"]).Rows[cmbTipoCuenta.SelectedIndex].ToString().Equals("-1"))
        {
            frameImprRete.Attributes["src"]="printpdf.aspx?pagina=printpdfplancuentas.aspx&parametros={tip_cue_codigo=" + dr["tip_cue_codigo"].ToString() + "^NumCuentaBus=" + txtNumCuentaBus.Text +
                                    "^NombreCuentaBus=" + txtNombreCuentaBus.Text + "}";
            pnlPanelGrilla.Visible = false;
            pnlPanelImprimir.Visible = true;
        }
    }
    protected void cmdImprimir_Click(object sender, EventArgs e)
    {

    }
}