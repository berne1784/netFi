using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosDAL;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosSeguridades;
using CapaDeValidacion;

public partial class Configuracion_ConfiguracionContableTransacciones : System.Web.UI.Page
{
    string sError, sMensaje, sPVError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "G8_B15";

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        if (!IsPostBack)
        {           
            CargarMoneda();
            CargarCodigoCampo();
            CargarProcContables();
            ListarTiposCuentaDet();
            ListarTipDocumento();

            pnlProcesosContables.Visible = false;
            
            dtConfiguraciones.detalleconfigDataTable dtDetalle = new dtConfiguraciones.detalleconfigDataTable();
            ViewState.Add("detalle", dtDetalle);
            grdDetalleConta .DataSource = dtDetalle;
            grdDetalleConta.DataBind();

            lblNewMod.Text = "NEW";

            lblCodigoOpcion.Text = "G8_B15";
            lblDescripcionOpcion.Text = "Definición de Contabilizacion de Productos";

            TabContainer1.ActiveTabIndex = 0;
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: MONEDA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: MONEDA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: CARGAR MONEDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR MONEDA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void Productos()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsConfTransacciones(objGen)).CargarP_SELECCIONA_PRODUCTOS_TIPOCLI(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(), out sError);
            if (sError.Length == 0)
            {
                grdProducto.DataSource = dt.Tables[0];
                grdProducto.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage(sError,"ERROR : CARGAR PRODUCTOS ");
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: CARGAR PRODUCTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR PRODUCTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarSeleccionaContabilidad()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsConfTransacciones(objGen)).CargarSeleccionaConta(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue, lblCodProducto.Text, lblCodTran.Text,lblConcepTransa.Text, out sError);
            if (sError.Length == 0)
            {                
                dtConfiguraciones.detalleconfigDataTable dtDetalle = new dtConfiguraciones.detalleconfigDataTable();
                dtDetalle.Merge(dt.Tables[1],true,MissingSchemaAction.Ignore);
                ViewState.Add("detalle", dtDetalle);
                grdDetalleConta.DataSource = dtDetalle;
                grdDetalleConta.DataBind();


                if (dt.Tables[0].Rows.Count != 0)
                {
                    ddlTipoDocument.SelectedValue = dt.Tables[0].Rows[0]["TIP_DOC_CODIGO"].ToString();
                    ddlTipoDocument_SelectedIndexChanged(null, null);
                    ddlEstado.SelectedValue = dt.Tables[0].Rows[0]["COM_ESTADO"].ToString();
                    txtConcepto.Text = dt.Tables[0].Rows[0]["COM_CONCEPTO"].ToString();
                }
                else
                {
                    ddlTipoDocument.SelectedValue = "1";
                    ddlTipoDocument_SelectedIndexChanged(null, null);
                    ddlEstado.SelectedIndex = 0;
                    txtConcepto.Text = null;
                }
                
                
               // if (dt.Tables[2].Rows.Count != 0)
                //{                                        
                    grdProcesosContables.DataSource = dt.Tables[2];
                    grdProcesosContables.DataBind();
                //}
            }
            else
            {
                OKMessageBox1.ShowMessage("ERROR : " + sError);
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: CARGAR SELEC CONTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR SELEC CONTA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: CARGAR CODIGO CAMPO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR CODIGO CAMPO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: CARGAR PROCESOS CONTABLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR PROCESOS CONTABLES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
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
        catch(Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: CARGAR CONTABILIZA PRO. CONTABLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR CONTABILIZA PRO. CONTABLES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: LISTAR TIPOS CUENTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR LISTAR TIPOS CUENTAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    
    void ListarTipDocumento()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = (new clsConfTransacciones(objGen)).ListarTipoDocumento(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlTipoDocument.DataValueField = "TIP_DOC_CODIGO";
                    ddlTipoDocument.DataTextField = "DESCRIPCION";

                    ddlTipoDocument.DataSource = dt.Tables[0];
                    ddlTipoDocument.DataBind();

                    ddlTipoDocument_SelectedIndexChanged(null, null);
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPVError);
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("ERROR : CARGAR TIPO DOCUMENTO " + sError);
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: CARGAR TIPO DOCUMENTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR TIPO DOCUMENTO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    void CargarNomCuenta()
    {
        try
        {
            lblMenCuenta.Text = null;
            lblNomCuenta.Text = null;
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
        catch(Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: CARGAR NOMBRE CUENTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR NOMBRE CUENTA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: LIMPIAR DATOS DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LIMPIAR DATOS DETALLE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GuardarCabeceraContaTransaccion()
    {
        if (ddlEstado.SelectedValue == "Seleccionar")
        {
            OKMessageBox1.ShowMessage("Debe de seleccionar un estado para poder guardar la informacion", "Atención");
            return;
        }

        if (lblCodProducto.Text.Length != 0 && lblCodTran.Text.Length != 0 && lblConcepTransa.Text.Length != 0)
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
                if ((new clsConfTransacciones(objGen)).GrabarCabContaTransa(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, ddlMoneda.SelectedValue, lblCodProducto.Text, lblCodTran.Text,
                                                                             lblConcepTransa.Text, txtTipoDoc.Text, txtConcepto.Text, ddlEstado.SelectedValue,lblAccionTransa.Text,
                                                                             dtA, out sPVError, out sError))
                {
                    if (sPVError.Length == 0)
                    {
                        if (sError.Length == 0)
                        {
                            if (lblAccionTransa.Text == "GRABAR")
                            {
                                Auditoria(lblCodigoOpcion.Text,lblDescripcionOpcion.Text,"GRABAR_CONTA_TRANSA_TN");
                                OKMessageBox1.ShowMessage("Se Grabo Exitosamente...");
                            }
                            else
                            {
                                Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR_CONTA_TRANSA_TN");
                                OKMessageBox1.ShowMessage("Se Elimino Exitosamente...");
                                txtConcepto.Text = null;
                                ddlEstado.SelectedIndex = 0;
                                ddlTipoDocument.SelectedValue = "1";
                                ddlTipoDocument_SelectedIndexChanged(null, null);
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: GRABAR CAB. Y DET.", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GRABAR CAB. Y DET.");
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
            OKMessageBox1.ShowMessage("Los Datos no Estan Completos...");
        }
    }
    void GuardarProContables()
    {
        if (txtCodDescProcConta.Text.Length != 0 && lblCodTran.Text.Length != 0 && lblConcepTransa.Text.Length != 0)
        {
            try
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                string sPVError;
                if ((new clsConfTransacciones(objGen)).GrabarProcesosContables(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, ddlMoneda.SelectedValue,
                                                                                txtCodDescProcConta.Text, lblCodProducto.Text, lblCodTran.Text,
                                                                                lblConcepTransa.Text, ddlTipoProConta.SelectedValue, ddlForzar.SelectedValue,lblAccionConta.Text,
                                                                                out sPVError, out sError))
                {
                    if (sError.Length == 0)
                    {
                        if (sPVError.Length == 0)
                        {
                            if (lblAccionConta.Text == "GRABAR")
                            {
                                Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "GRABAR_PROCESOS_CONTA_TN");
                                OKMessageBox1.ShowMessage("Se Grabo Exitosamente...");
                                CargarProcesosContables();
                            }
                            else
                            {
                                Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR_PROCESOS_CONTA_TN");
                                OKMessageBox1.ShowMessage("Se Elimino Exitosamente...");
                                CargarProcesosContables();                                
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
                else
                {
                    OKMessageBox1.ShowMessage(sError);
                }
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: GUARDAR PROCESOS CONTABLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR PROCESOS CONTABLES");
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
            OKMessageBox1.ShowMessage("Los Datos no estan Completos...");
        }
    }


    void CargarProcesosContables()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsConfTransacciones(objGen)).CargarSeleccionaConta(((objUsario)Session["usuarios"]).SCodigoEmp, 
                                                                                   ddlMoneda.SelectedValue, lblCodProducto.Text, lblCodTran.Text, 
                                                                                   lblConcepTransa.Text, out sError);
            if (sError.Length == 0)
            {
                if (dt.Tables[2].Rows.Count != 0)
                {
                    grdProcesosContables.DataSource = dt.Tables[2];
                    grdProcesosContables.DataBind();
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("ERROR : " + sError);
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: CARGAR PROCESOS CONTABLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR PROCESOS CONTABLES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        lblAccionTransa.Text = null;

        lblAccionTransa.Text = "ELIMINAR";
        GuardarCabeceraContaTransaccion();
    }

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        lblAccionConta.Text = null;

        lblAccionConta.Text = "ELIMINAR";
        GuardarProContables();

        btnEliminarProConta.Enabled = false;
    }
    protected void ddlMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        Productos();
    }
    protected void grdProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
            objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            
            lblCodProducto.Text = ((Label)grdProducto.SelectedRow.FindControl("lblCodigoProGRD")).Text;

            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_TRANSACCIONES(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(), lblCodProducto.Text, out sError);
            if (sError.Length == 0)
            {
                grdTransacciones.DataSource = dt.Tables[0];
                grdTransacciones.DataBind();

                pnlProcesosContables.Visible = false;
                grdConcepto.DataSource = null;
                grdConcepto.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage(sError,"ERROR : PRODUCTOS");
            }
        }
        catch(Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: PRODUCTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : PRODUCTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }        
    }
    protected void grdTransacciones_SelectedIndexChanged(object sender, EventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            lblCodTran.Text = ((Label)grdTransacciones.SelectedRow.FindControl("lblCodigoTranGRD")).Text;
            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_CONCEPTOSTRANSAC(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(), lblCodProducto.Text, lblCodTran.Text, "", "0", out sError);
            if (sError.Length == 0)
            {
                grdConcepto.DataSource = dt.Tables[0];
                grdConcepto.DataBind();
                //pnlConcepto.Visible = true;

                pnlProcesosContables.Visible = false; 
            }
            else
            {
                OKMessageBox1.ShowMessage(sError,"ERROR : TRANSACCIONES");
            }
        }
        catch(Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: TRANSACCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TRANSACCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
 
    protected void grdConcepto_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblConcepTransa.Text = ((Label)grdConcepto.SelectedRow.FindControl("lblCodConTranGRD")).Text;
            txtConceptoDet.Text = ((Label)grdConcepto.SelectedRow.FindControl("lblDesConTranGRD")).Text;

            CargarSeleccionaContabilidad();

            pnlProcesosContables.Visible = true;
        }
        catch(Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: CONCEPTO TRANSACCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONCEPTO TRANSACCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
          
    protected void ddlCodCampo_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodCampo.Text = ddlCodCampo.SelectedValue;
    }

    protected void ddlTipoCuenta_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodTipCuenta.Text = ddlTipoCuenta.SelectedValue;
    }
    
    protected void ddlDescProcContable_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodDescProcConta.Text = ddlDescProcContable.SelectedValue;
    }
    protected void btnCargaCuentas_Click(object sender, EventArgs e)
    {
    }
    protected void ddlTipoDocument_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoDoc.Text = ddlTipoDocument.SelectedValue;
    }
    protected void btnAgregarDet_Click(object sender, EventArgs e)
    {
        if (txtCodCuenta.Text.Length != 0 && lblNomCuenta.Text.Length != 0 && txtConceptoDet.Text.Length!=0)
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: NUEVO REGISTRO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : NUEVO REGISTRO");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: MODIFICA DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : MODIFICA DATOS");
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
        else
        {
            OKMessageBox1.ShowMessage("Los Datos No estan Completos...");
        }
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: SELECCIONAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR DATOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        if(e.CommandName == "eliminar")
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: ELIMINAR DATOS DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DATOS DETALLE");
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

    protected void txtCodCuenta_TextChanged(object sender, EventArgs e)
    {
        cmdCargarCuenta_Click(null, null);
    }
    protected void cmdCargarCuenta_Click(object sender, EventArgs e)
    {
        CargarNomCuenta();
    }
    
    protected void grdProcesosContables_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdProcesosContables.Rows.Count; i++)
                    grdProcesosContables.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());
                grdProcesosContables.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

                lblCodProConta.Text = ((Label)grdProcesosContables.Rows[rowNum].FindControl("lblCodigoGRD")).Text;

                ddlDescProcContable.SelectedValue = ((Label)grdProcesosContables.Rows[rowNum].FindControl("lblCodigoGRD")).Text;
                ddlDescProcContable_SelectedIndexChanged(null, null);                

                if (((Label)grdProcesosContables.Rows[rowNum].FindControl("lblTipoGRD")).Text == "Oficina Elabora")
                {
                    ddlTipoProConta.SelectedValue = "1";
                }
                if (((Label)grdProcesosContables.Rows[rowNum].FindControl("lblTipoGRD")).Text == "Pertenece Socio")
                {
                    ddlTipoProConta.SelectedValue = "2";
                }
                if (((Label)grdProcesosContables.Rows[rowNum].FindControl("lblTipoGRD")).Text == "Administracion")
                {
                    ddlTipoProConta.SelectedValue = "3";
                }
                if (((Label)grdProcesosContables.Rows[rowNum].FindControl("lblTipoGRD")).Text == "Tesoreria")
                {
                    ddlTipoProConta.SelectedValue = "4";
                }
                if (((Label)grdProcesosContables.Rows[rowNum].FindControl("lblForzarGRD")).Text == "SI")
                {
                    ddlForzar.SelectedValue = "S";
                }

                if (((Label)grdProcesosContables.Rows[rowNum].FindControl("lblForzarGRD")).Text == "NO")
                {
                    ddlForzar.SelectedValue = "N";
                }

                btnEliminarProConta.Enabled = true;
                CargarContaProcContables();

                grdProcesosContables.Rows[rowNum].BackColor = System.Drawing.Color.Yellow; 

            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: SELECCIONA PROCESOS CONTABLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONA PROCESOS CONTABLES");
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

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        lblAccionTransa.Text = null;

        lblAccionTransa.Text = "GRABAR";
        GuardarCabeceraContaTransaccion();
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta Seguro de Eliminar el Asiento Contable...?");
    }

    protected void btnGuardarProConta_Click(object sender, EventArgs e)
    {
        lblAccionConta.Text = null;

        lblAccionConta.Text = "GRABAR";
        GuardarProContables();
    }

    protected void btnEliminarProConta_Click(object sender, EventArgs e)
    {
        SINOMessageBox2.ShowMessage("¿Esta Seguro de Eliminar el Proceso Contable...?", "PROCESOS CONTABLES");
    }
}