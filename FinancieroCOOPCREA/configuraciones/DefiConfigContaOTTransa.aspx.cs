using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosSeguridades;
using CapaDatosDAL;

public partial class configuraciones_DefiConfigContaOTTransa : System.Web.UI.Page
{
    string sPVError, sError;
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            CargarMoneda();
            ListOtrasTransacc();
            ListarTiposCuentaDet();
            CargarCodigoCampo();
            CargarProcContables();

            dtConfiguraciones.detalleconfigOTDataTable dtDetalle = new dtConfiguraciones.detalleconfigOTDataTable();
            ViewState.Add("detalle", dtDetalle);
            grdDetalleConta.DataSource = dtDetalle;
            grdDetalleConta.DataBind();

            lblNewMod.Text = "NEW";

            pnlCabDet.Visible = false;
            pnlProConta.Visible = false;

            lblCodigoOpcion.Text = "G10_B27";
            lblDescripcionOpcion.Text = "Definición de Contabilizacion de Otras Transac.";

            TabContainer2.ActiveTabIndex = 0;
        }
    }

    public void Auditoria(string sCodOpcion, string sDescripOpcioc, string sAccion)
    {
        try
        {
            if ((new clsAuditoria((objGeneral)Session["servidor"])).GuardarAuditoria(((objUsario)Session["usuarios"]).SCodigoUser, sCodOpcion, sDescripOpcioc,
                                                                                                        sAccion, ((objUsario)Session["usuarios"]).SNombreMaquina, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : AUDITORIA");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : AUDITORIA");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : AUDITORIA");
        }
    }

    void CargarMoneda()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosMoneda(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlMoneda.DataValueField = "codigo_moneda";
                ddlMoneda.DataTextField = "descripcion_moneda";
                ddlMoneda.DataSource = dt.Tables[0];
                ddlMoneda.DataBind();

                ddlMoneda_SelectedIndexChanged(null, null);
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR MONEDA");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : CARGAR MONEDA");
        }
    }

    void ListOtrasTransacc()
    {
        try
        {
            if (ddlMoneda.SelectedValue.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Selccionar la **Moneda**...");
                return;
            }
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ListarOtrasTranacc(ddlMoneda.SelectedValue, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdOtrasTransacciones.DataSource = dt.Tables[0];
                    grdOtrasTransacciones.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR OTRAS TRANSACCIONES");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : CARGAR OTRAS TRANSACCIONES");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR OTRAS TRANSACCIONES");
        }
    }

    void ListConceptosOTRTransa()
    {
        try
        {
            if (ddlMoneda.SelectedValue.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Selccionar la **Moneda**...");
                return;
            }

            if (lblCodOtrTransa.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Selccionar una **Transacción**...");
                return;
            }
            DataSet dt = (new clsProductosColocaciones((objGeneral)Session["servidor"])).ListaConceptosOT(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue, lblCodOtrTransa.Text, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdOtrasTransaConceptos.DataSource = dt.Tables[0];
                    grdOtrasTransaConceptos.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR CONCEPTOS OTR. TRANSACCIONES");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : CARGAR CONCEPTOS OTR. TRANSACCIONES");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR CONCEPTOS OTR. TRANSACCIONES");
        }
    }

    void ListFormasContabilidad()
    {
        try
        {
            DataSet dt = (new clsConfTransacciones((objGeneral)Session["servidor"])).CargarDatosP_SELECCIONA_FORMAS_CONTAB_OT(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                grdContaUtiliza.DataSource = dt.Tables[0];
                grdContaUtiliza.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : LISTA CONTA. UTILIZA");
            }

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTA CONTA. UTILIZA");
        }
    }

    void ListaProConatbles()
    {
        try
        {
            DataSet dt = (new clsConfTransacciones((objGeneral)Session["servidor"])).CargarDatosP_SELECCIONA_PROCCONT_OT(((objUsario)Session["usuarios"]).SCodigoEmp,ddlMoneda.SelectedValue,lblCodContaUtiliza.Text,lblCodOtrTransa.Text,lblCodConceptoOT.Text, out sError);
            if (sError.Length == 0)
            {
                grdProcesosConta.DataSource = dt.Tables[0];
                grdProcesosConta.DataBind();

                if (dt.Tables[0].Rows.Count == 0)
                {
                    pnlCabDet.Visible = true;
                }
                else
                {
                    pnlCabDet.Visible = false;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : LISTA PROCESOS CONTABLES");
            }

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTA PROCESOS CONTABLES");
        }
    }


    void ListarTiposCuentaDet()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = (new clsConfTransacciones(objGen)).ListarTiposCuenta(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlTipoCuenta.DataTextField = "TIP_CUE_DESCRIPCION";
                ddlTipoCuenta.DataValueField = "TIP_CUE_CODIGO";
                ddlTipoCuenta.DataSource = dt.Tables[0];
                ddlTipoCuenta.DataBind();

                ddlTipoCuenta_SelectedIndexChanged(null, null);
            }
            else
            {
                OKMessageBox1.ShowMessage("ERROR : LISTAR TIPOS CUENTAS " + sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Exception : LISTAR TIPOS CUENTAS " + ex);
        }
    }

    void CargarNomCuenta()
    {
        try
        {
            lblMenCuenta.Text = null;
            lblNomCuenta.Text = ".";
            DataSet dt = (new clsConfTransacciones((objGeneral)Session["servidor"])).CargarCuentasNombre(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                               ((objUsario)Session["usuarios"]).SCodSuc, ddlMoneda.SelectedValue, txtCodTipCuenta.Text,
                                                                                               txtCodCuenta.Text, "", "C", out sError);
            if (dt.Tables[0].Rows.Count != 0)
            {
                if (dt.Tables[0].Rows[0]["cue_descripcion"].ToString().Length != 0)
                {
                    lblNomCuenta.ForeColor = System.Drawing.Color.Green;
                    lblNomCuenta.Text = dt.Tables[0].Rows[0]["cue_descripcion"].ToString();
                }
                else
                {
                    lblMenCuenta.ForeColor = System.Drawing.Color.Red;
                    lblMenCuenta.Text = "No Existe Cuenta...";
                }
            }
            else
            {
                lblMenCuenta.ForeColor = System.Drawing.Color.Red;
                lblMenCuenta.Text = "No Existe Cuenta...";
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : CARGAR NOMBRE CUENTA");
        }
    }

    void CargarCodigoCampo()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsConfTransacciones(objGen)).CargarCodigoCampo(out sError);
            if (sError.Length == 0)
            {
                ddlCodCampo.DataTextField = "DESCRIPCION";
                ddlCodCampo.DataValueField = "CODIGO";
                ddlCodCampo.DataSource = dt.Tables[0];
                ddlCodCampo.DataBind();

                ddlCodCampo_SelectedIndexChanged(null, null);
            }
            else
            {
                OKMessageBox1.ShowMessage("ERROR : CARGAR CODIGO CAMPO " + sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "CARGAR CODIGO CAMPO");
        }
    }

    void GuardarCabeceraContaTransaccionOT()
    {
        if (lblCodOtrTransa.Text.Length != 0 && lblCodConceptoOT.Text.Length != 0 && lblCodContaUtiliza.Text.Length != 0)
        {
            try
            {
                DataSet dtA = new DataSet();

                DataTable dt = new DataTable("ConfigConta");

                dt.Columns.Add("Pn_com_reingreso");
                dt.Columns.Add("Pn_tip_cue_codigo");
                dt.Columns.Add("Pv_cue_codigo");
                dt.Columns.Add("Pv_com_concepto");
                dt.Columns.Add("Pv_com_cre_deb");
                dt.Columns.Add("Pn_com_compromiso");
                dt.Columns.Add("Pn_com_deven_ga");
                dt.Columns.Add("Pn_com_deven_in");
                dt.Columns.Add("Pn_codigo_campo");

                for (int i = 0; i < grdDetalleConta.Rows.Count; i++)
                {
                    DataRow dw = dt.NewRow();

                    dw["Pn_com_reingreso"] = ((Label)grdDetalleConta.Rows[i].FindControl("lblReingresoRGRD")).Text;
                    dw["Pn_tip_cue_codigo"] = ((Label)grdDetalleConta.Rows[i].FindControl("lblCodTipCuentaGRD")).Text;
                    dw["Pv_cue_codigo"] = ((Label)grdDetalleConta.Rows[i].FindControl("lblCodCueContGRD")).Text;
                    dw["Pv_com_concepto"] = ((Label)grdDetalleConta.Rows[i].FindControl("lblConceptoGRD")).Text;
                    dw["Pv_com_cre_deb"] = ((Label)grdDetalleConta.Rows[i].FindControl("lblDevCredGRD")).Text;
                    dw["Pn_com_compromiso"] = ((Label)grdDetalleConta.Rows[i].FindControl("lblCompromisoCGRS")).Text;
                    dw["Pn_com_deven_ga"] = ((Label)grdDetalleConta.Rows[i].FindControl("lblDevenGACGRS")).Text;
                    dw["Pn_com_deven_in"] = ((Label)grdDetalleConta.Rows[i].FindControl("lblDevenINGRD")).Text;
                    dw["Pn_codigo_campo"] = ((Label)grdDetalleConta.Rows[i].FindControl("lblCodCampoGRD")).Text;

                    dt.Rows.Add(dw);
                }

                dtA.Tables.Add(dt);


                objGeneral objGen = (objGeneral)Session["servidor"];
                string sPVError;
                if ((new clsConfTransacciones(objGen)).GrabarCabContaTransaOT(lblAccion.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp,ddlMoneda.SelectedValue,
                                                                              lblCodOtrTransa.Text,lblCodConceptoOT.Text,"T",txtConcepto.Text,lblCodContaUtiliza.Text,
                                                                             dtA, out sPVError, out sError))
                {
                    if (sPVError.Length == 0)
                    {
                        if (sError.Length == 0)
                        {
                            if (lblAccion.Text == "GRABAR")
                            {
                                Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "GRABAR_CAB_DET_CONTA_OT");
                                OKMessageBox1.ShowMessage("Se Grabo Exitosamente...");                                

                                CargarSeleccionaContabilidad();
                            }
                            else
                            {
                                Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR_CAB_DET_CONTA_OT");
                                OKMessageBox1.ShowMessage("Se Elimino Exitosamente...");
                                txtConcepto.Text = null;

                                CargarSeleccionaContabilidad();
                            }
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sError);
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sPVError);
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError);
                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : GRABAR CAB. Y DET.");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Los Datos no Estan Completos...");
        }
    }

    void NuevoDetalle()
    {
        try
        {
            //******LIMPIA DETALLE
            chkR.Checked = false;
            ddlTipoCuenta.SelectedIndex = 0;
            ddlTipoCuenta_SelectedIndexChanged(null, null);
            txtCodCuenta.Text = null;
            lblNomCuenta.Text = null;
            ddlCodCampo.SelectedIndex = 0;
            ddlCodCampo_SelectedIndexChanged(null, null);
            ddlDCDetalle.SelectedIndex = 0;
            chkC.Checked = false;
            chkDG.Checked = false;
            chkDI.Checked = false;

            lblNewMod.Text = "NEW";
            //*****FIN LIMPIA DETALLE
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LIMPIAR DATOS DETALLE");
        }
    }

    void CargarSeleccionaContabilidad()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCCIONA_CONTA_OT(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue,lblCodOtrTransa.Text,lblCodConceptoOT.Text,lblCodContaUtiliza.Text, out sError);
            if (sError.Length == 0)
            {
                //************CABECERA***
                if (dt.Tables[0].Rows.Count != 0)
                {                    
                    txtConcepto.Text = dt.Tables[0].Rows[0]["COM_CONCEPTO"].ToString();
                }
                else
                {                   
                    txtConcepto.Text = null;
                }

                //*****************DETALLE***
                dtConfiguraciones.detalleconfigDataTable dtDetalle = new dtConfiguraciones.detalleconfigDataTable();
                dtDetalle.Merge(dt.Tables[1], true, MissingSchemaAction.Ignore);
                ViewState.Add("detalle", dtDetalle);
                grdDetalleConta.DataSource = dtDetalle;
                grdDetalleConta.DataBind();
                  
                //************PROCESOS CONTABLES***  
                grdProcesosConta.DataSource = dt.Tables[2];
                grdProcesosConta.DataBind();

                if (dt.Tables[0].Rows.Count == 0 && dt.Tables[1].Rows.Count == 0 && dt.Tables[2].Rows.Count==0)
                {
                    pnlProConta.Visible = true;
                    pnlCabDet.Visible = true;
                }
                else
                {
                    //if (dt.Tables[2].Rows.Count != 0)
                    //{
                    //    pnlCabDet.Visible = true;
                    //    pnlProConta.Visible = true;
                    //}
                    //else
                    //{
                    //    pnlCabDet.Visible = false;
                    //    pnlProConta.Visible = false;
                    //}
                    pnlCabDet.Visible = true;
                    pnlProConta.Visible = true;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("ERROR : " + sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Exception : " + ex);
        }
    }

    void CargarProcContables()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsConfTransacciones(objGen)).CargarProcesoContables(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue, out sError);
            if (sError.Length == 0)
            {
                ddlDescProcContable.DataTextField = "DESCRIPCION";
                ddlDescProcContable.DataValueField = "CODIGO_PROC_CONTABLE";
                ddlDescProcContable.DataSource = dt.Tables[0];
                ddlDescProcContable.DataBind();

                ddlDescProcContable_SelectedIndexChanged(null, null);
            }
            else
            {
                OKMessageBox1.ShowMessage("ERROR : CARGAR PROCESOS CONTABLES " + sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Exception : CARGAR PROCESOS CONTABLES " + ex);
        }

    }

    void GuardarProContaOT()
    {
        if (lblCodOtrTransa.Text.Length != 0)
        {
            try
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                string sPVError;
                if ((new clsConfTransacciones(objGen)).GrabarDatosP_INSERT_PROC_CONTA_OT(lblAccionProConta.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue,
                                                                                         txtCodDescProcConta.Text, lblCodOtrTransa.Text, lblCodConceptoOT.Text, lblCodContaUtiliza.Text, lblCodContaUtiliza.Text,
                                                                                         out sPVError, out sError))
                {
                    if (sPVError.Length == 0)
                    {
                        if (sError.Length == 0)
                        {
                            if (lblAccionProConta.Text == "GRABAR")
                            {
                                Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "GRABAR_PROCESOS_CONTA_OT");
                                OKMessageBox1.ShowMessage("Los Datos se Guardaron Exitosamente...");
                                ListaProConatbles();

                                grdContabilizaProConta.DataSource = null;
                                grdContabilizaProConta.DataBind();
                            }
                            else
                            {
                                Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR_PROCESOS_CONTA_OT");
                                OKMessageBox1.ShowMessage("Los Datos se Eliminaron Exitosamente...");
                                ListaProConatbles();
                                lblEliminaProConta.Text = null;

                                grdContabilizaProConta.DataSource = null;
                                grdContabilizaProConta.DataBind();
                            }
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sError,"ERROR : GUARDAR PRO. CONTABLES");
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sPVError , "MENSAJE BD : GUARDAR PRO. CONTABLES");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError);
                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception :  GUARDAR PRO. CONTABLES");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Los Datos no Estan Completos...");
        }
    }

    void CargarContaProcContables()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsConfTransacciones(objGen)).CargarContabilizaProContables(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue, lblCodProConta.Text, out sError);
            if (sError.Length == 0)
            {
                txtCodTipDocConta.Text = dt.Tables[0].Rows[0]["TIP_DOC_CODIGO"].ToString();
                txtTipDesConConta.Text = dt.Tables[0].Rows[0]["TIP_DOC_DESCRIPCION"].ToString();
                txtPeriodoConta.Text = dt.Tables[0].Rows[0]["PER_CODIGO"].ToString();
                txtEstadoConta.Text = dt.Tables[0].Rows[0]["COM_ESTADO"].ToString();

                grdContabilizaProConta.DataSource = dt.Tables[1];
                grdContabilizaProConta.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage("ERROR : CARGAR CONTABILIZA PRO. CONTABLES " + sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Exception :  CARGAR CONTABILIZA PRO. CONTABLES " + ex);
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        lblAccion.Text = null;

        lblAccion.Text = "ELIMINAR";
        GuardarCabeceraContaTransaccionOT();
    }

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        if (lblEliminaProConta.Text == "1")
        {
            lblAccionProConta.Text = null;
            lblAccionProConta.Text = "ELIMINAR";
            GuardarProContaOT();
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que seleccionar un Registro para la Eliminación...");
        }
    }
    
    protected void ddlMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        ListOtrasTransacc();

        grdOtrasTransaConceptos.DataSource = null;
        grdOtrasTransaConceptos.DataBind();
    }
    protected void grdOtrasTransacciones_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblCodOtrTransa.Text = ((Label)grdOtrasTransacciones.SelectedRow.FindControl("lblCodOtrTransaGRD")).Text;
            ListConceptosOTRTransa();

            grdContaUtiliza.DataSource = null;
            grdContaUtiliza.DataBind();

            grdProcesosConta.DataSource = null;
            grdProcesosConta.DataBind();
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR OT. TRANSACCIONES");
        }
    }
    protected void grdOtrasTransaConceptos_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblCodConceptoOT.Text = ((Label)grdOtrasTransaConceptos.SelectedRow.FindControl("lblCodOtrTransacConceptoGRD")).Text;

            txtConcepto.Text = ((Label)grdOtrasTransaConceptos.SelectedRow.FindControl("lblDescOtrTransacConceptoGRD")).Text;
            txtConceptoDet.Text = ((Label)grdOtrasTransaConceptos.SelectedRow.FindControl("lblDescOtrTransacConceptoGRD")).Text;

            ListFormasContabilidad();          

            grdProcesosConta.DataSource = null;
            grdProcesosConta.DataBind();

            grdDetalleConta.DataSource = null;
            grdDetalleConta.DataBind();

            grdProcesosConta.DataSource = null;
            grdProcesosConta.DataBind();

            pnlCabDet.Visible = false;
            pnlProConta.Visible = false;

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR OT. CONCEPTOS");
        }
    }

    protected void Buttoni_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Configuraciones/DefiConfigContaOTTransa.aspx");
    }
    
    protected void grdContaUtiliza_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblCodContaUtiliza.Text = ((Label)grdContaUtiliza.SelectedRow.FindControl("lblCodGRDCONTAUTI")).Text;
            //ListaProConatbles();
            CargarSeleccionaContabilidad();

            grdContabilizaProConta.DataSource = null;
            grdContabilizaProConta.DataBind();

            txtCodTipDocConta.Text = null;
            txtTipDesConConta.Text = null;
            txtPeriodoConta.Text = null;
            txtEstadoConta.Text = null;

            TabContainer2.ActiveTabIndex = 1;
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR CONTA. UTILIZA");
        }
    }
    protected void ddlTipoCuenta_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodTipCuenta.Text = ddlTipoCuenta.SelectedValue;
    }
    protected void btnCargaCuentas_Click(object sender, EventArgs e)
    {

    }
    protected void txtCodCuenta_TextChanged(object sender, EventArgs e)
    {
        cmdCargarCuenta_Click(null, null);
    }
    protected void ddlCodCampo_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodCampo.Text = ddlCodCampo.SelectedValue;
    }
    protected void btnAgregarDet_Click(object sender, EventArgs e)
    {
        if (txtCodCuenta.Text.Length != 0 && lblNomCuenta.Text.Length != 0 && txtConceptoDet.Text.Length != 0)
        {
            if (lblNewMod.Text == "NEW")
            {
                try
                {
                    DataTable dtDetalle = (DataTable)ViewState["detalle"];

                    dtDetalle.Rows.Add(chkR.Checked ? "1" : "0", txtCodTipCuenta.Text, ddlTipoCuenta.SelectedItem.Text, txtCodCuenta.Text, lblNomCuenta.Text,
                        txtConceptoDet.Text, ddlDCDetalle.SelectedValue, chkC.Checked ? "1" : "0", chkDG.Checked ? "1" : "0", chkDI.Checked ? "1" : "0", txtCodCampo.Text);
                    ViewState["detalle"] = dtDetalle;
                    grdDetalleConta.DataSource = dtDetalle;
                    grdDetalleConta.DataBind();

                    NuevoDetalle();
                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage("" + ex, "Exception : NUEVO REGISTRO ");
                }
            }
            else
            {
                try
                {
                    int rowNum = Convert.ToInt32(lblNumGrid.Text);
                    DataTable dtdetalle = (DataTable)ViewState["detalle"];

                    dtdetalle.Rows[rowNum]["COM_REINGRESO"] = chkR.Checked ? "1" : "0";
                    dtdetalle.Rows[rowNum]["TIP_CUE_CODIGO"] = txtCodTipCuenta.Text;
                    dtdetalle.Rows[rowNum]["TIP_CUE_DESCRIPCION"] = ddlTipoCuenta.SelectedItem.Text;
                    dtdetalle.Rows[rowNum]["CUE_CODIGO"] = txtCodCuenta.Text;
                    dtdetalle.Rows[rowNum]["CUE_DESCRIPCION"] = lblNomCuenta.Text;
                    dtdetalle.Rows[rowNum]["COM_CONCEPTO"] = txtConceptoDet.Text;
                    dtdetalle.Rows[rowNum]["COM_CRE_DEB"] = ddlDCDetalle.SelectedValue;
                    dtdetalle.Rows[rowNum]["COM_COMPROMISO"] = chkC.Checked ? "1" : "0";
                    dtdetalle.Rows[rowNum]["COM_DEVEN_GA"] = chkDG.Checked ? "1" : "0";
                    dtdetalle.Rows[rowNum]["COM_DEVEN_IN"] = chkDI.Checked ? "1" : "0";
                    dtdetalle.Rows[rowNum]["CODIGO_CAMPO"] = txtCodCampo.Text;

                    ViewState["detalle"] = dtdetalle;
                    grdDetalleConta.DataSource = dtdetalle;
                    grdDetalleConta.DataBind();

                    lblNewMod.Text = "NEW";
                    NuevoDetalle();
                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage("" + ex, "Exception : MODIFICA DATOS");
                }
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Los Datos No estan Completos...");
        }
    }
    protected void cmdCargarCuenta_Click(object sender, EventArgs e)
    {
        CargarNomCuenta();
    }
    protected void grdDetalleConta_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdDetalleConta.Rows.Count; i++)
                    grdDetalleConta.Rows[i].BackColor = System.Drawing.Color.White;

                grdDetalleConta.SelectedRowStyle.ForeColor = System.Drawing.Color.Yellow;
                lblNewMod.Text = "MODIFICA";
                int rowNum = int.Parse(e.CommandArgument.ToString());

                lblNumGrid.Text = rowNum.ToString();
                DataTable dtDetalle = (DataTable)ViewState["detalle"];

                if (dtDetalle.Rows[rowNum]["COM_REINGRESO"].ToString().Equals("1"))
                {
                    chkR.Checked = true;
                }
                else
                {
                    chkR.Checked = false;
                }
                //***SE CARGAR EL CODIGO DE LA CUENTA Y LA DESCRIPCION
                ddlTipoCuenta.SelectedValue = dtDetalle.Rows[rowNum]["TIP_CUE_CODIGO"].ToString();
                ddlTipoCuenta_SelectedIndexChanged(null, null);

                txtCodCuenta.Text = dtDetalle.Rows[rowNum]["CUE_CODIGO"].ToString();
                lblNomCuenta.Text = dtDetalle.Rows[rowNum]["CUE_DESCRIPCION"].ToString();
                txtConceptoDet.Text = dtDetalle.Rows[rowNum]["COM_CONCEPTO"].ToString();
                ddlDCDetalle.SelectedValue = dtDetalle.Rows[rowNum]["COM_CRE_DEB"].ToString();


                //****CARGA EL CODIGO Y DESCRIPCION DEL CAMPO
                ddlCodCampo.SelectedValue = dtDetalle.Rows[rowNum]["CODIGO_CAMPO"].ToString();
                ddlCodCampo_SelectedIndexChanged(null, null);

                if (dtDetalle.Rows[rowNum]["COM_COMPROMISO"].ToString().Equals("1"))
                {
                    chkC.Checked = true;
                }
                else
                {
                    chkC.Checked = false;
                }

                if (dtDetalle.Rows[rowNum]["COM_DEVEN_GA"].ToString().Equals("1"))
                {
                    chkDG.Checked = true;
                }
                else
                {
                    chkDG.Checked = false;
                }

                if (dtDetalle.Rows[rowNum]["COM_DEVEN_IN"].ToString().Equals("1"))
                {
                    chkDI.Checked = true;
                }
                else
                {
                    chkDI.Checked = false;
                }

                ViewState["detalle"] = dtDetalle;

                grdDetalleConta.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR DATOS");
                return;
            }
        }
        if (e.CommandName == "eliminar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                DataTable dtDetalle = (DataTable)ViewState["detalle"];
                dtDetalle.Rows.RemoveAt(rowNum);
                ViewState["detalle"] = dtDetalle;
                grdDetalleConta.DataSource = dtDetalle;
                grdDetalleConta.DataBind();

                NuevoDetalle();
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : ELIMINAR DATOS DETALLE");
                return;
            }
        }
    }

    protected void ddlDescProcContable_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodDescProcConta.Text = ddlDescProcContable.SelectedValue;
    }
    protected void grdProcesosConta_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdProcesosConta.Rows.Count; i++)
                    grdProcesosConta.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());
                grdProcesosConta.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

                lblCodProConta.Text = ((Label)grdProcesosConta.Rows[rowNum].FindControl("lblCodProcContGRDPROCONTA")).Text;

                ddlDescProcContable.SelectedValue = ((Label)grdProcesosConta.Rows[rowNum].FindControl("lblCodProcContGRDPROCONTA")).Text;
                ddlDescProcContable_SelectedIndexChanged(null, null);
                
                grdProcesosConta.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblEliminaProConta.Text = "1";

                CargarContaProcContables();

            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONA PROCESOS CONTABLES");
                return;
            }
        }
    }

    protected void btnMantenimientoTransaOT_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "MantenimientoTransaOT.aspx");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void btnMantenimeintoConceptos_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "MantenimientoConceptosOT.aspx");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void btnGuardarOTCab_Click(object sender, EventArgs e)
    {
        lblAccion.Text = null;

        lblAccion.Text = "GRABAR";
        GuardarCabeceraContaTransaccionOT();
    }

    protected void btnEliminarOTCab_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta Seguro de Eliminar el Asiento Contable...?");
    }

    protected void btnGuardarProContaOT_Click(object sender, EventArgs e)
    {
        lblAccionProConta.Text = null;
        lblAccionProConta.Text = "GRABAR";
        GuardarProContaOT();
    }

    protected void btnEliminarProContaOT_Click(object sender, EventArgs e)
    {
        SINOMessageBox2.ShowMessage("¿Esta seguro de Eliminar le Procesos Contable?");
    }
}