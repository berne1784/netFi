using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;

public partial class Default2 : System.Web.UI.Page
{
    string sError;
    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        lblEstado.Text = "MAYORIZADO";
        GrabarDatosComprobantes();
    }
    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        GrabarDatosComprobantes();
    }
    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        string sEstado = "";
        if (lblEstado.Text.Equals("PENDIENTE"))
            sEstado = "P";
        if (lblEstado.Text.Equals("INCOMPLETO"))
            sEstado = "I";
        if (lblEstado.Text.Equals("MAYORIZADO"))
            sEstado = "M";
        if (lblEstado.Text.Equals("ANULADO"))
            sEstado = "A";

        Iframe2.Attributes["src"] = "crearretencionforma1.aspx?numcomprobante=" + lblNumComprobante.Text + "&codigomoneda=" + txtMoneda.Text + "&estado=" + sEstado;
        ModalPopupExtender3.Show();
    }
    void omb_NO2ButtonPressed(object sender, EventArgs args)
    {
    }
    void omb_SI3ButtonPressed(object sender, EventArgs args)
    {
        nuevoSi();
    }
    void omb_NO3ButtonPressed(object sender, EventArgs args)
    {
        nuevoNo();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);
        SINOMessageBox3.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI3ButtonPressed);
        SINOMessageBox3.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO3ButtonPressed);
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
            txtFecha.Attributes.Add("readonly", "readonly");

            dt = (new clsAgencias((objGeneral)Session["servidor"])).CargarDatosUsuariosAgencia(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, out sError);
            cmbRevisado.DataTextField = "nombres";
            cmbRevisado.DataValueField = "codigo_usuario";
            cmbRevisado.DataSource = dt.Tables[1];
            cmbRevisado.DataBind();
            //txtFecha_CalendarExtender.SelectedDate = System.DateTime.Today;
            nuevoNo();
            //cmdCargarComprobantes_Click(null, null);
            if (Request["numero"] != null)
            {
                txtNumComprobantes.Text = Request["numero"].ToString();
                cmdCargarComprobantes_Click(null, null);
            }
        }
    }
    protected void cmbMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtMoneda.Text = cmbMoneda.SelectedValue.ToString();
        lblMensajeMoneda.Text = "";
        DataSet dt = (new clsTipoDocumento((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                    ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                    txtMoneda.Text, "", "", out sError);
        cmbTipoDoc.DataValueField = "tip_doc_codigo";
        cmbTipoDoc.DataTextField = "tip_doc_descripcion";
        cmbTipoDoc.DataSource = dt.Tables[0];
        cmbTipoDoc.DataBind();
        ViewState.Add("tipodocumentos", dt.Tables[0]);
        cmbTipoDoc_SelectedIndexChanged(null, null);
    }
    protected void txtMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbMoneda.SelectedValue = txtMoneda.Text;
            lblMensajeMoneda.Text = "";
            cmbMoneda_SelectedIndexChanged(null, null);
        }
        catch {
            lblMensajeMoneda.Text = "No Existe la Moneda";
        }
    }
    protected void cmbTipoDoc_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoDoc.Text = cmbTipoDoc.SelectedValue.ToString();
        DataRow dr = ((DataTable)ViewState["tipodocumentos"]).Rows[cmbTipoDoc.SelectedIndex];
        if (dr["tip_con_codigo"].ToString().Equals("1") || dr["tip_con_codigo"].ToString().Equals("2"))
        {
            Panel1.Visible = true;
            Panel2.Visible = false;
            Panel3.Visible = true;
            DataSet dt = (new clsTipoDocumento((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                        txtMoneda.Text, txtTipoDoc.Text, "", out sError);
            try
            {
                txtCodigoBanco.Text = dt.Tables[1].Rows[0]["ban_codigo"].ToString();
                txtNombreBanco.Text = dt.Tables[1].Rows[0]["banco"].ToString();
                txtNumCuenta.Text = dt.Tables[1].Rows[0]["cue_numero"].ToString();
            }
            catch {
                txtCodigoBanco.Text = "";
                txtNombreBanco.Text = "";
                txtNumCuenta.Text = "";
            }
            if (dr["tip_con_codigo"].ToString().Equals("1"))
                lblBeneficiarioDeudor.Text = "Beneficiario";
            else
                if (dr["tip_con_codigo"].ToString().Equals("2"))
                    lblBeneficiarioDeudor.Text = "Deudor";
        }
        else
        {
            if (dr["tip_con_codigo"].ToString().Equals("4") || dr["tip_con_codigo"].ToString().Equals("5"))
            {
                Panel1.Visible = false;
                Panel2.Visible = true;
                Panel3.Visible = false;
                txtCodigoBanco.Text = "";
                txtNombreBanco.Text = "";
                txtNumCuenta.Text = "";
                if (dr["tip_con_codigo"].ToString().Equals("4"))
                    lblClienteProveedor.Text = "Cliente";
                else
                    if (dr["tip_con_codigo"].ToString().Equals("5"))
                        lblClienteProveedor.Text = "Proveedor";
            }
            else
            {
                Panel1.Visible = false;
                Panel2.Visible = false;
                Panel3.Visible = false;
                txtCodigoBanco.Text = "";
                txtNombreBanco.Text = "";
                txtNumCuenta.Text = "";
            }
        }
        lblMensajeTipoDoc.Text = "";

    }
    protected void txtTipoDoc_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbTipoDoc.SelectedValue = txtTipoDoc.Text;
            lblMensajeTipoDoc.Text = "";
        }
        catch
        {
            lblMensajeTipoDoc.Text = "No Existe la Tipo Documento";
        }
    }
    protected void cmbRevisado_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoRevisado.Text = cmbRevisado.SelectedValue.ToString();
        lblMensajeRevisado.Text = "";
    }
    protected void txtCodigoRevisado_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbRevisado.SelectedValue = txtCodigoRevisado.Text;
            lblMensajeRevisado.Text = "";
            cmbRevisado_SelectedIndexChanged(null, null);
        }
        catch
        {
            lblMensajeRevisado.Text = "No Existe la Moneda";
        }
    }
    protected void cmbTipoCuenta_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblCodigoTipoCuenta.Text = cmbTipoCuenta.SelectedValue;
        if (cmbTipoCuenta.SelectedValue.ToString().Equals("1"))
        {
            Panel5.Visible = true;
            Panel4.Visible = false;
            optDC.SelectedValue = "C";
            optDC.Enabled = false;
            lblOpciones.Visible = true;
            chkR.Visible = true;
            chkR_CheckedChanged(null, null);
        }
        else
        {
            if (cmbTipoCuenta.SelectedValue.ToString().Equals("2"))
            {
                Panel5.Visible = false;
                Panel4.Visible = true;
                optDC.SelectedValue = "D";
                optDC.Enabled = false;
                lblOpciones.Visible = true;
                chkR.Visible = true;
                chkR_CheckedChanged(null, null);
            }
            else
            {
                Panel5.Visible = false;
                Panel4.Visible = false;
                lblOpciones.Visible = false;
                optDC.Enabled = true;
                chkR.Visible = false;
            }
        }
    }
    protected void cmdAgregar_Click(object sender, EventArgs e)
    {
        if (txtNumCuentaPlan.Text.Trim().Length > 0 && lblNomCuentaPlan.Text.Trim().Length > 0 && txtValor.Text.Trim().Length > 0)
        {
            Decimal dValor;
            try
            {
                dValor = Convert.ToDecimal(txtValor.Text);
            }
            catch
            {
                lblMensaje.Text = "Ingrese Solo Valores Numericos";
                return;
            }
            if (lblTipoCuentaPlan.Text.Equals("M"))
            {
                DataTable dtDetalle = (DataTable)ViewState["detalle"];
                string sCom = "", sDG = "", sDI = "", sR = "";
                if (cmbTipoCuenta.SelectedValue.ToString().Equals("1"))
                {
                    sR = chkR.Checked ? "S" : "N";
                    sCom = "";
                    sDG = "";
                    sDI = "S";
                }
                if (cmbTipoCuenta.SelectedValue.ToString().Equals("2"))
                {
                    sR = chkR.Checked ? "S" : "N";
                    sCom = chkC.Checked ? "S" : "N";
                    sDG = chkDG.Checked ? "S" : "N";
                    sDI = "";
                }
                if (cmbTipoCuenta.SelectedValue.ToString().Equals("3"))
                {
                    sR = "";
                    sCom = "";
                    sDG = "";
                    sDI = "";
                }
                dtDetalle.Rows.Add(sR, cmbTipoCuenta.SelectedValue.ToString(), cmbTipoCuenta.SelectedItem.Text,
                                    txtNumCuentaPlan.Text, lblNomCuentaPlan.Text, txtConcepto.Text, optDC.SelectedValue, dValor,
                                    sCom, sDG, sDI);

                decimal dD = 0, dC = 0;
                decimal dCom = 0, dDG = 0, dDI = 0;
                for (int i = 0; i < dtDetalle.Rows.Count; i++)
                {
                    if (dtDetalle.Rows[i]["codigotipocuenta"].ToString().Equals("3"))
                    {
                        if (dtDetalle.Rows[i]["DC"].ToString().Equals("D"))
                            dD += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                        else
                            dC += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                    }

                    if (dtDetalle.Rows[i]["C"].ToString().Equals("S"))
                        dCom += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                    if (dtDetalle.Rows[i]["DG"].ToString().Equals("S"))
                        dDG += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                    if (dtDetalle.Rows[i]["DI"].ToString().Equals("S"))
                        dDI += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                }
                txtDebito.Text = dD.ToString();
                txtCredito.Text = dC.ToString();
                txtDiferencia.Text = (dD - dC).ToString();
                txtComprometivo.Text = dCom.ToString();
                txtDevengadoG.Text = dDG.ToString();
                txtDevengadoI.Text = dDI.ToString();

                ViewState["detalle"] = dtDetalle;
                grdDetalle.DataSource = dtDetalle;
                grdDetalle.DataBind();

                chkR.Checked = false;
                cmbTipoCuenta.SelectedValue = "3";
                cmbTipoCuenta_SelectedIndexChanged(null, null);
                txtNumCuentaPlan.Text = "";
                lblNomCuentaPlan.Text = "";
                txtConcepto.Text = txtConceptoCabecera.Text;
                txtValor.Text = "";
                lblMensaje.Text = "";
                optDC.SelectedIndex = 0;
                chkC.Checked = false;
                chkDG.Checked = false;
                if (dD == dC)
                    lblEstado.Text = "PENDIENTE";
                else
                    lblEstado.Text = "INCOMPLETO";
            }
            else
                lblMensaje.Text = "Solo Cuentas de Movimiento";
        }
        else
            lblMensaje.Text = "Verificar Datos Mal Ingresados";
    }
    protected void cmdCargarCuenta_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet dt = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                               ((objUsario)Session["usuarios"]).SCodSuc,txtMoneda.Text, lblCodigoTipoCuenta.Text,
                                                                                               txtNumCuentaPlan.Text, "", "C", out sError);
            lblNomCuentaPlan.Text = dt.Tables[0].Rows[0]["cue_descripcion"].ToString();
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
    protected void txtConceptoCabecera_TextChanged(object sender, EventArgs e)
    {
        txtConcepto.Text = txtConceptoCabecera.Text;
        txtFuente.Focus();
    }
    protected void cmdNuevo_Click(object sender, EventArgs e)
    {
        SINOMessageBox3.ShowMessage("Desea Hacer un Nuevo Comprobante Sobre este Comprobante", "Comprobantes");
    }
    void nuevoNo()
    {
        dtDatos.detalleTransaccionesDataTable dtDetalle = new dtDatos.detalleTransaccionesDataTable();
        ViewState.Add("detalle", dtDetalle);
        grdDetalle.DataSource = dtDetalle;
        grdDetalle.DataBind();

        Panel1.Visible = false;
        Panel2.Visible = false;
        Panel3.Visible = false;
        cmbTipoDoc.SelectedIndex = 0;
        cmbTipoDoc_SelectedIndexChanged(null, null);

        lblNumComprobante.Text = "NEW";
        //txtFecha_CalendarExtender.SelectedDate = System.DateTime.Today;
        lblEstado.Text = "";
        txtConceptoCabecera.Text = "";
        txtFuente.Text = "";

        chkR.Checked = false;
        cmbTipoCuenta.SelectedValue = "3";
        cmbTipoCuenta_SelectedIndexChanged(null, null);
        txtNumCuentaPlan.Text = "";
        lblNomCuentaPlan.Text = "";
        txtConcepto.Text = "";
        txtValor.Text = "";
        txtBeneficiarioDeudor.Text = "";
        txtNumFactura.Text = "";
        txtClienteProveedor.Text = "";
        txtNumCheque.Text = "";
        txtNumTransferencia.Text = "";
        txtCodigoContabilizado.Text = ((objUsario)Session["usuarios"]).SCodigoUser;
        txtNombreContabilizado.Text = ((objUsario)Session["usuarios"]).SNomApe;
        cmbRevisado.SelectedValue = ((objUsario)Session["usuarios"]).SCodigoUser;
        cmbRevisado_SelectedIndexChanged(null, null);
        txtDebito.Text = "0";
        txtCredito.Text = "0";
        txtDiferencia.Text = "0";
        txtComprometivo.Text = "0";
        txtDevengadoG.Text = "0";
        txtDevengadoI.Text = "0";
        cmdAgregar.Visible = true;
        cmdGrabar.Visible = true;
        lblNumReteComp.Text = "";
        cmdVerRetencion.Visible = false;
        lblNumReteComp.Visible = false;
        cmdImprimir.Visible = false;
    }
    void nuevoSi()
    {
        lblNumComprobante.Text = "NEW";
        //txtFecha_CalendarExtender.SelectedDate = System.DateTime.Today;

        chkR.Checked = false;
        cmbTipoCuenta.SelectedValue = "3";
        cmbTipoCuenta_SelectedIndexChanged(null, null);
        txtNumCuentaPlan.Text = "";
        lblNomCuentaPlan.Text = "";
        txtConcepto.Text = "";
        txtValor.Text = "";
        txtCodigoContabilizado.Text = ((objUsario)Session["usuarios"]).SCodigoUser;
        txtNombreContabilizado.Text = ((objUsario)Session["usuarios"]).SNomApe;
        cmbRevisado.SelectedValue = ((objUsario)Session["usuarios"]).SCodigoUser;
        cmbRevisado_SelectedIndexChanged(null, null);
        cmdAgregar.Visible = true;
        cmdGrabar.Visible = true;
        lblNumReteComp.Text = "";
        cmdVerRetencion.Visible = false;
        lblNumReteComp.Visible = false;
        cmdImprimir.Visible = false;
        if (lblEstado.Text.Equals("MAYORIZADO"))
            lblEstado.Text = "PENDIENTE";
    }
    protected void cmdGrabar_Click(object sender, EventArgs e)
    {
        if (((DataTable)ViewState["detalle"]).Rows.Count == 0)
        {
            lblMensaje.Text = "No Tiene Movimientos para el Comprobante";
            return;
        }
        if (lblEstado.Text.Equals("MAYORIZADO"))
        {
            lblMensaje.Text = "El Comprobante ya esta Mayoizado";
            return;
        }
        DataSet dt = (new clsParametros((objGeneral)Session["servidor"])).CargarDatosCierreANMEParametros(((objUsario)Session["usuarios"]).SCodigoPer,
                                                                                                        ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, out sError);
        DateTime sFecha;
        if (txtFecha.Text.Trim().Length == 0)
            sFecha = System.DateTime.Today;
        else
        {
            txtFecha_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFecha.Text);
            sFecha = txtFecha_CalendarExtender.SelectedDate.Value;
        }
        if (dt.Tables[0].Rows.Count > 0)
            if (sFecha.Year <= Convert.ToInt32(dt.Tables[0].Rows[0]["ano"].ToString()) && sFecha.Month <= Convert.ToInt32(dt.Tables[0].Rows[0]["mes"].ToString()))
            {
                lblMensaje.Text = "No Puede Cerrar Mes " + (new clsComun()).DevolverMes(sFecha.Month) + " Del Año " + sFecha.Year.ToString();
                return;
            }
        if (lblEstado.Text.Equals("PENDIENTE"))
        {
            SINOMessageBox1.ShowMessage("Desea Mayorizar la Transaccion", "Contable");
        }
        else
        {
            GrabarDatosComprobantes();
        }
    }
    void GrabarDatosComprobantes()
    {
        txtFecha_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFecha.Text);
        DateTime sFecha = txtFecha_CalendarExtender.SelectedDate.Value;
        string sCodBan = "-1";
        if (Panel3.Visible)
            sCodBan = txtCodigoBanco.Text;
        else
            sCodBan = "-1";
        string sEstado = "";
        if (lblEstado.Text.Equals("PENDIENTE"))
            sEstado = "P";
        if (lblEstado.Text.Equals("INCOMPLETO"))
            sEstado = "I";
        if (lblEstado.Text.Equals("MAYORIZADO"))
            sEstado = "M";
        if (lblEstado.Text.Equals("ANULADO"))
            sEstado = "A";
        string sNum, sMensaje, snRet;
        if ((new clsComprobantes((objGeneral)Session["servidor"])).GrabarDatos(txtTipoDoc.Text, txtMoneda.Text, lblNumComprobante.Text, txtConceptoCabecera.Text,
                                                                                txtFuente.Text,txtCodigoContabilizado.Text, ((objUsario)Session["usuarios"]).SCodigoUser, txtBeneficiarioDeudor.Text,
                                                                                txtNumFactura.Text, sCodBan, txtNumCheque.Text, txtNumCuenta.Text, txtClienteProveedor.Text,
                                                                                txtNumTransferencia.Text, sFecha.ToString(clsVariables.SFormatoFecha), sEstado,
                                                                                ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, "GRABAR",
                                                                                (DataTable)ViewState["detalle"], out sNum, out sMensaje, out snRet, out sError))
        {
            lblNumComprobante.Text = sNum;
            lblMensaje.Text = sMensaje;
            lblNumReteComp.Text = "";
            cmdImprimir.Visible = true;
            if (snRet.Equals("1"))
            {
                SINOMessageBox2.ShowMessage("Desea Realizar la Retencion", "Contable");
                cmdVerRetencion.Visible = true;
                lblNumReteComp.Visible = true;
            }
            else
            {
                cmdVerRetencion.Visible = false;
                lblNumReteComp.Visible = false;
            }
        }
        else
        {
            lblMensaje.Text = sError;
        }
    }
    protected void cmdBuscar_Click(object sender, EventArgs e)
    {
        ModalPopupExtender2.Show();
    }
    protected void cmdCargarComprobantes_Click(object sender, EventArgs e)
    {
        //txtNumComprobantes.Text = "CC000000001";
        DataSet dt = (new clsComprobantes((objGeneral)Session["servidor"])).CargarDatos("SOLO", "0", "0", DateTime.Now.ToString(clsVariables.SFormatoFecha),
                                                                                DateTime.Now.ToString(clsVariables.SFormatoFecha), "",
                                                                                ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                txtMoneda.Text, txtNumComprobantes.Text, "-1", out sError);
        cmbMoneda.SelectedValue = dt.Tables[0].Rows[0]["mon_codigo"].ToString();
        cmbMoneda_SelectedIndexChanged(null, null);
        cmbTipoDoc.SelectedValue = dt.Tables[0].Rows[0]["tip_doc_codigo"].ToString();
        cmbTipoDoc_SelectedIndexChanged(null, null);
        lblNumComprobante.Text = dt.Tables[0].Rows[0]["com_numero"].ToString();
        txtFecha_CalendarExtender.SelectedDate = Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString());
        cmdAgregar.Visible = true;
        cmdGrabar.Visible = true;
        if (dt.Tables[0].Rows[0]["com_estado"].ToString().Equals("M"))
        {
            lblEstado.Text = "MAYORIZADO";
            cmdAgregar.Visible = false;
            cmdGrabar.Visible = false;
        }
        if (dt.Tables[0].Rows[0]["com_estado"].ToString().Equals("A"))
        {
            lblEstado.Text = "ANULADO";
            cmdAgregar.Visible = false;
            cmdGrabar.Visible = false;
        }
        if (dt.Tables[0].Rows[0]["com_estado"].ToString().Equals("P"))
            lblEstado.Text = "PENDIENTE";
        if (dt.Tables[0].Rows[0]["com_estado"].ToString().Equals("I"))
            lblEstado.Text = "INCOMPLETO";
        txtConceptoCabecera.Text = dt.Tables[0].Rows[0]["com_concepto"].ToString();
        txtFuente.Text = dt.Tables[0].Rows[0]["com_fuente"].ToString();
        txtCodigoContabilizado.Text = dt.Tables[0].Rows[0]["com_contabilizado"].ToString();
        txtNombreContabilizado.Text = dt.Tables[0].Rows[0]["nomcontabilizado"].ToString();
        cmbRevisado.SelectedValue = dt.Tables[0].Rows[0]["com_revisado"].ToString();
        cmbRevisado_SelectedIndexChanged(null, null);
        txtBeneficiarioDeudor.Text = dt.Tables[0].Rows[0]["com_beneficiario"].ToString();
        txtNumFactura.Text = dt.Tables[0].Rows[0]["com_factura"].ToString();
        txtCodigoBanco.Text = dt.Tables[0].Rows[0]["ban_codigo"].ToString();
        txtNombreBanco.Text = dt.Tables[0].Rows[0]["nombanco"].ToString();
        txtNumCheque.Text = dt.Tables[0].Rows[0]["com_cheque"].ToString();
        txtNumCuenta.Text = dt.Tables[0].Rows[0]["cue_numero"].ToString();
        txtClienteProveedor.Text = dt.Tables[0].Rows[0]["com_cliprov"].ToString();
        dtDatos.detalleTransaccionesDataTable dtDetalle = new dtDatos.detalleTransaccionesDataTable();
        dtDetalle.Merge(dt.Tables[1]);
        grdDetalle.DataSource = dtDetalle;
        grdDetalle.DataBind();
        ViewState.Add("detalle", dtDetalle);
        decimal dD = 0, dC = 0;
        decimal dCom = 0, dDG = 0, dDI = 0;
        for (int i = 0; i < dtDetalle.Rows.Count; i++)
        {
            if (dtDetalle.Rows[i]["codigotipocuenta"].ToString().Equals("3"))
            {
                if (dtDetalle.Rows[i]["DC"].ToString().Equals("D"))
                    dD += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                else
                    dC += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
            }
            if (dtDetalle.Rows[i]["C"].ToString().Equals("S"))
                dCom += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
            if (dtDetalle.Rows[i]["DG"].ToString().Equals("S"))
                dDG += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
            if (dtDetalle.Rows[i]["DI"].ToString().Equals("S"))
                dDI += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
        }
        txtDebito.Text = dD.ToString();
        txtCredito.Text = dC.ToString();
        txtDiferencia.Text = (dD - dC).ToString();
        txtComprometivo.Text = dCom.ToString();
        txtDevengadoG.Text = dDG.ToString();
        txtDevengadoI.Text = dDI.ToString();
        txtConcepto.Text = txtConceptoCabecera.Text;
        lblNumReteComp.Text = "";
        cmdImprimir.Visible = true;
        if (dt.Tables[0].Rows[0]["retencion"].ToString().Equals("1"))
        {
            cmdVerRetencion.Visible = true;
            lblNumReteComp.Visible = true;
            lblNumReteComp.Text = "Tiene " + dt.Tables[0].Rows[0]["numretencion"].ToString() + " Reten";
        }
        else
        {
            cmdVerRetencion.Visible = false;
            lblNumReteComp.Visible = false;
        }
    }
    protected void grdDetalle_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int rowNum = e.RowIndex;
        DataTable dtDetalle = (DataTable)ViewState["detalle"];
        dtDetalle.Rows.RemoveAt(rowNum);
        ViewState["detalle"] = dtDetalle;
        grdDetalle.DataSource = dtDetalle;
        grdDetalle.DataBind();
        decimal dD = 0, dC = 0;
        decimal dCom = 0, dDG = 0, dDI = 0;
        for (int i = 0; i < dtDetalle.Rows.Count; i++)
        {
            if (dtDetalle.Rows[i]["codigotipocuenta"].ToString().Equals("3"))
            {
                if (dtDetalle.Rows[i]["DC"].ToString().Equals("D"))
                    dD += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                else
                    dC += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
            }

            if (dtDetalle.Rows[i]["C"].ToString().Equals("S"))
                dCom += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
            if (dtDetalle.Rows[i]["DG"].ToString().Equals("S"))
                dDG += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
            if (dtDetalle.Rows[i]["DI"].ToString().Equals("S"))
                dDI += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
        }
        txtDebito.Text = dD.ToString();
        txtCredito.Text = dC.ToString();
        txtDiferencia.Text = (dD - dC).ToString();
        txtComprometivo.Text = dCom.ToString();
        txtDevengadoG.Text = dDG.ToString();
        txtDevengadoI.Text = dDI.ToString();
        if (dD == dC)
            lblEstado.Text = "PENDIENTE";
        else
            lblEstado.Text = "INCOMPLETO";
        if (dtDetalle.Rows.Count == 0)
            lblEstado.Text = "";
    }
    protected void grdDetalle_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdDetalle.EditIndex = e.NewEditIndex;
        grdDetalle.DataSource = (DataTable)ViewState["detalle"];
        grdDetalle.DataBind();
    }
    protected void grdDetalle_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        grdDetalle.EditIndex = -1;
        grdDetalle.DataSource = (DataTable)ViewState["detalle"];
        grdDetalle.DataBind();
    }
    protected void grdDetalle_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        DataTable dtDetalle = (DataTable)ViewState["detalle"];
        string sTipoCuenta = ((Label)grdDetalle.Rows[e.RowIndex].FindControl("lblCodTipCuenta")).Text;
        if (!sTipoCuenta.Equals("3"))
            dtDetalle.Rows[e.RowIndex]["R"] = ((CheckBox)grdDetalle.Rows[e.RowIndex].FindControl("chkR")).Checked ? "S" : "N";
        dtDetalle.Rows[e.RowIndex]["concepto"] = ((TextBox)grdDetalle.Rows[e.RowIndex].FindControl("txtConcepto")).Text;
        if (sTipoCuenta.Equals("3"))
            dtDetalle.Rows[e.RowIndex]["dc"] = ((RadioButtonList)grdDetalle.Rows[e.RowIndex].FindControl("optDC")).SelectedValue;
        if (sTipoCuenta.Equals("1"))
            if (((CheckBox)grdDetalle.Rows[e.RowIndex].FindControl("chkR")).Checked)
                dtDetalle.Rows[e.RowIndex]["dc"] = "D";
            else
                dtDetalle.Rows[e.RowIndex]["dc"] = "C";
        if (sTipoCuenta.Equals("2"))
            if (((CheckBox)grdDetalle.Rows[e.RowIndex].FindControl("chkR")).Checked)
                dtDetalle.Rows[e.RowIndex]["dc"] = "C";
            else
                dtDetalle.Rows[e.RowIndex]["dc"] = "D";

        dtDetalle.Rows[e.RowIndex]["valor"] = ((TextBox)grdDetalle.Rows[e.RowIndex].FindControl("txtValor")).Text;
        if (sTipoCuenta.Equals("2"))
        {
            dtDetalle.Rows[e.RowIndex]["c"] = ((CheckBox)grdDetalle.Rows[e.RowIndex].FindControl("chkc")).Checked ? "S" : "N";
            dtDetalle.Rows[e.RowIndex]["dg"] = ((CheckBox)grdDetalle.Rows[e.RowIndex].FindControl("chkdg")).Checked ? "S" : "N";
        }
        ViewState["detalle"] = dtDetalle;
        grdDetalle.EditIndex = -1;
        grdDetalle.DataSource = (DataTable)ViewState["detalle"];
        grdDetalle.DataBind();
        decimal dD = 0, dC = 0;
        decimal dCom = 0, dDG = 0, dDI = 0;
        for (int i = 0; i < dtDetalle.Rows.Count; i++)
        {
            if (dtDetalle.Rows[i]["codigotipocuenta"].ToString().Equals("3"))
            {
                if (dtDetalle.Rows[i]["DC"].ToString().Equals("D"))
                    dD += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                else
                    dC += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
            }
            if (dtDetalle.Rows[i]["C"].ToString().Equals("S"))
                dCom += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
            if (dtDetalle.Rows[i]["DG"].ToString().Equals("S"))
                dDG += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
            if (dtDetalle.Rows[i]["DI"].ToString().Equals("S"))
                dDI += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
        }
        txtDebito.Text = dD.ToString();
        txtCredito.Text = dC.ToString();
        txtDiferencia.Text = (dD - dC).ToString();
        txtComprometivo.Text = dCom.ToString();
        txtDevengadoG.Text = dDG.ToString();
        txtDevengadoI.Text = dDI.ToString();
        if (dD == dC)
            lblEstado.Text = "PENDIENTE";
        else
            lblEstado.Text = "INCOMPLETO";
        if (dtDetalle.Rows.Count == 0)
            lblEstado.Text = "";
    }
    protected void cmdVerRetencion_Click(object sender, EventArgs e)
    {
        string sEstado="";
        if (lblEstado.Text.Equals("PENDIENTE"))
            sEstado = "P";
        if (lblEstado.Text.Equals("INCOMPLETO"))
            sEstado = "I";
        if (lblEstado.Text.Equals("MAYORIZADO"))
            sEstado = "M";
        if (lblEstado.Text.Equals("ANULADO"))
            sEstado = "A";

        Iframe2.Attributes["src"] = "crearretencionforma1.aspx?numcomprobante=" + lblNumComprobante.Text + "&codigomoneda=" + txtMoneda.Text + "&estado=" + sEstado;
        ModalPopupExtender3.Show();
    }
    protected void cmdImprimir_Click(object sender, EventArgs e)
    {
        Iframe3.Attributes["src"] = "printpdfemergente.aspx?pagina=printpdfcomprobantes.aspx&hoja=V&parametros={moneda=" + txtMoneda.Text + "^numcomprobante=" + lblNumComprobante.Text + "}";
        ModalPopupExtender4.Show();
    }
    protected void chkR_CheckedChanged(object sender, EventArgs e)
    {
        if (cmbTipoCuenta.SelectedValue.ToString().Equals("1"))
            if (chkR.Checked)
                optDC.SelectedValue = "D";
            else
                optDC.SelectedValue = "C";
        else
            if (cmbTipoCuenta.SelectedValue.ToString().Equals("2"))
                if (chkR.Checked)
                    optDC.SelectedValue = "C";
                else
                    optDC.SelectedValue = "D";
    }
}