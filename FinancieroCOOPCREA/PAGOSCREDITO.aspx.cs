using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using Neodynamic.SDK.Web;
using CapaDeDatosCredito;
using System.IO;
using iTextSharp.text.pdf;
using System.Net;
using iTextSharp.text;
using CapaDeDatosSeguridades;
using CapaDeValidacion;
using CapaSPI;
using System.Diagnostics;
using CapaDatosExtremeMediator.Modelos;
using CapaDeDatosCaja;
using System.Runtime.Remoting;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string sNumeroCredi;

    const string CODIGO_OPCION = "D6_F_CRE_PAGCRE";
    const string PRINTER_COMMANDS = "-PrinterCommands";
    protected void Page_Load(object sender, EventArgs e)
    {
        //preparaImpresionNeo();
        preparaImpresionComandos();
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);

        SINOMessageBox3.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI3ButtonPressed);
        SINOMessageBox3.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO3ButtonPressed);

        //SINOPDFMessageBox1.SIButtonPressed += new UserControls_SINOPDFMessageBox.SIButtonPressedHandler(omb_SIPDF1ButtonPressed);
        //SINOPDFMessageBox1.NOButtonPressed += new UserControls_SINOPDFMessageBox.NOButtonPressedHandler(omb_NOPDF1ButtonPressed);


        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajerror, sEtiqueta;

            TabContainer1.ActiveTabIndex = 0;

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            try
            {
                DataSet dti = (new clsInformacion(objGen)).CargarMonedaTipo(objUse.SCodigoEmp, out sError);
                if (sError.Length == 0)
                {
                    cmbMoneda.DataSource = dti.Tables[0];
                    cmbMoneda.DataTextField = "descripcion_moneda";
                    cmbMoneda.DataValueField = "CODIGO_MONEDA";
                    cmbMoneda.DataBind();
                    cmbMoneda_TextChanged(null, null);

                    cmbMoneda.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "ERROR", "" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MONEDA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "EXCEPTION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length ==0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MONEDA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            tgrilla.Visible = false;
            tdatos.Visible = false;
            tcalcula.Visible = false;
            tdivi.Visible = false;

            DivAmortaCal.Visible = false;
            dvOriginal.Visible = false;
            dvPagoCuotas.Visible = false;

            //dvPrecancelacion.Visible = false;
            //cmdAmortizaCalculada.Enabled = false;

            txtId.Attributes.Add("readonly", "readonly");
            txtNumero.Attributes.Add("readonly", "readonly");
            txtSaldoCuenta.Attributes.Add("readonly", "readonly");
            txtTasaInteres.Attributes.Add("readonly", "readonly");
            txtCliente.Attributes.Add("readonly", "readonly");
            txtPagoTotal.Attributes.Add("readonly", "readonly");

            txtDet2.Attributes.Add("readonly", "readonly");
            txtDet3.Attributes.Add("readonly", "readonly");
            txtDet4.Attributes.Add("readonly", "readonly");
            txtInteresDistribuido.Attributes.Add("readonly", "readonly");
            txtDet5.Attributes.Add("readonly", "readonly");
            txtDet6.Attributes.Add("readonly", "readonly");
            txtDet7.Attributes.Add("readonly", "readonly");
            txtDet8.Attributes.Add("readonly", "readonly");
            txtDet9.Attributes.Add("readonly", "readonly");
            txtCuantoPaga.Attributes.Add("readonly", "readonly");
            txtVCapital.Attributes.Add("readonly", "readonly");
            txtVInteres.Attributes.Add("readonly", "readonly");
            txtInteresDistribuidoTC.Attributes.Add("readonly", "readonly");
            txtTotDiasMora.Attributes.Add("readonly", "readonly");
            txtVMora.Attributes.Add("readonly", "readonly");
            txtVRubros.Attributes.Add("readonly", "readonly");
            txtTotalGestionCobros.Attributes.Add("readonly", "readonly");
            txtVTotales.Attributes.Add("readonly", "readonly");
            txtVTotalesTotales.Attributes.Add("readonly", "readonly");
            txt1valor.Attributes.Add("readonly", "readonly");
            txt1rubros.Attributes.Add("readonly", "readonly");
            txt1pxmora.Attributes.Add("readonly", "readonly");
            txt1notif.Attributes.Add("readonly", "readonly");
            txt1mora.Attributes.Add("readonly", "readonly");
            txt1judi.Attributes.Add("readonly", "readonly");
            txt1Interes.Attributes.Add("readonly", "readonly");
            txtInteresDistriPagosTot.Attributes.Add("readonly", "readonly");
            txt1capital.Attributes.Add("readonly", "readonly");
            txt2capi.Attributes.Add("readonly", "readonly");
            txt2intere.Attributes.Add("readonly", "readonly");
            txtInteresDistriDetTot.Attributes.Add("readonly", "readonly");
            txt2mora.Attributes.Add("readonly", "readonly");
            txt2rubro.Attributes.Add("readonly", "readonly");
            txtGestionCobroTot.Attributes.Add("readonly", "readonly");
            txt2total.Attributes.Add("readonly", "readonly");
            txt3capi.Attributes.Add("readonly", "readonly");
            txt3intere.Attributes.Add("readonly", "readonly");
            txt3pago.Attributes.Add("readonly", "readonly");
            txt3rubro.Attributes.Add("readonly", "readonly");
            txt3total.Attributes.Add("readonly", "readonly");

            txtSaldoCuenta.Attributes.Add("style", "TEXT-ALIGN: right");
            txtTasaInteres.Attributes.Add("style", "TEXT-ALIGN: right");
            txtDet0.Attributes.Add("style", "TEXT-ALIGN: right");
            txtValor.Attributes.Add("style", "TEXT-ALIGN: right");
            txtDet2.Attributes.Add("style", "TEXT-ALIGN: right");
            txtDet3.Attributes.Add("style", "TEXT-ALIGN: right");
            txtDet4.Attributes.Add("style", "TEXT-ALIGN: right");
            txtInteresDistribuido.Attributes.Add("style", "TEXT-ALIGN: right");
            txtDet5.Attributes.Add("style", "TEXT-ALIGN: right");
            txtDet6.Attributes.Add("style", "TEXT-ALIGN: right");
            txtDet7.Attributes.Add("style", "TEXT-ALIGN: right");
            txtDet8.Attributes.Add("style", "TEXT-ALIGN: right");
            txtDet9.Attributes.Add("style", "TEXT-ALIGN: right");
            txtCuantoPaga.Attributes.Add("style", "TEXT-ALIGN: right");
            txtVCapital.Attributes.Add("style", "TEXT-ALIGN: right");
            txtVInteres.Attributes.Add("style", "TEXT-ALIGN: right");
            txtInteresDistribuidoTC.Attributes.Add("style", "TEXT-ALIGN: right");
            txtTotDiasMora.Attributes.Add("style", "TEXT-ALIGN: right");
            txtVMora.Attributes.Add("style", "TEXT-ALIGN: right");
            txtVRubros.Attributes.Add("style", "TEXT-ALIGN: right");
            txtTotalGestionCobros.Attributes.Add("style", "TEXT-ALIGN: right");
            txtVTotales.Attributes.Add("style", "TEXT-ALIGN: right");
            txtVTotalesTotales.Attributes.Add("style", "TEXT-ALIGN: right");
            txt1valor.Attributes.Add("style", "TEXT-ALIGN: right");
            txt1rubros.Attributes.Add("style", "TEXT-ALIGN: right");
            txt1pxmora.Attributes.Add("style", "TEXT-ALIGN: right");
            txt1notif.Attributes.Add("style", "TEXT-ALIGN: right");
            txt1mora.Attributes.Add("style", "TEXT-ALIGN: right");
            txt1judi.Attributes.Add("style", "TEXT-ALIGN: right");
            txt1Interes.Attributes.Add("style", "TEXT-ALIGN: right");
            txtInteresDistriPagosTot.Attributes.Add("style", "TEXT-ALIGN: right");
            txt1capital.Attributes.Add("style", "TEXT-ALIGN: right");
            txt2capi.Attributes.Add("style", "TEXT-ALIGN: right");
            txt2intere.Attributes.Add("style", "TEXT-ALIGN: right");
            txtInteresDistriDetTot.Attributes.Add("style", "TEXT-ALIGN: right");
            txt2mora.Attributes.Add("style", "TEXT-ALIGN: right");
            txt2rubro.Attributes.Add("style", "TEXT-ALIGN: right");
            txtGestionCobroTot.Attributes.Add("style", "TEXT-ALIGN: right");
            txt2total.Attributes.Add("style", "TEXT-ALIGN: right");
            txt3capi.Attributes.Add("style", "TEXT-ALIGN: right");
            txt3intere.Attributes.Add("style", "TEXT-ALIGN: right");
            txt3pago.Attributes.Add("style", "TEXT-ALIGN: right");
            txt3rubro.Attributes.Add("style", "TEXT-ALIGN: right");
            txt3total.Attributes.Add("style", "TEXT-ALIGN: right");
            txtPagoTotal.Attributes.Add("style", "TEXT-ALIGN: right");

            txtNumeroCuenta.Focus();

            try
            {
                DataSet dt = (new clsAnticipoCredito((objGeneral)Session["servidor"])).CargarP_TIPO_PAGOS_CRED(out sError);
                if (sError.Length == 0)
                {
                    cmbTipoPago.DataTextField = "DESCRIPCION";
                    cmbTipoPago.DataValueField = "CODIGO_TIPO_PAGO";
                    cmbTipoPago.DataSource = dt.Tables[0];
                    cmbTipoPago.SelectedValue = "0";
                    cmbTipoPago.DataBind();
                    ViewState.Add("pagoscredito", dt.Tables[0]);
                    cmbTipoPago_SelectedIndexChanged(null, null);
                    //QUITAR ANTES DE IMPRIMIR
                    //Button4.Visible = false;
                    //Button5.Visible = false;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "ERROR:TIPO PAGOS CREDITO", "" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : TIPO PAGOS CREDITO");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "EXCEPTION: TIPO PAGOS CREDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TIPO PAGOS CREDITO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            PermisosAccionesUsuarios(out sMensajerror, out sEtiqueta);
            if (sMensajerror.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", sEtiqueta, sMensajerror, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "PERMISOS USUARIOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        /*///////////////////////////////////////////////////////////////////////////////////
         //////////////////////////////CODIGO AGREGADO///////////////////////////////////////////////*/
        lblN.Text = Request.QueryString["valor2"];

        if (Page.Request.QueryString["valor2"] != null && !Page.IsPostBack)
        {
            txtNumeroCuenta.Text = Request.QueryString["valor1"];
            sNumeroCredi = Request.QueryString["valor3"];
            btnRegEstEco.Visible = true;
            cmdRPagoTotal.Visible = false;
            cmdRegistrarPago.Visible = false;

            //cargarDatosCredito();
        }
        /*////////////////////////////////////////////////////////////////////////////////////////
         ////////////////////////////////////////////////////////////////////////////////////////*/

    }
    /*////////////////////////////////////////////////////////////////////////////////////////
     /////////////////////////////////////////////////////////////////////////////////////////
     //////////////////////CODIGO PERMITE CARGAR LOS DATOS////////////////////////////////////
     ///////////////////////////////////////////////////////////////////////////////////////*/

    private void CargaDatos()
    {
        string sMensajeError, sEtiqueta;

        //tdatos.Visible = false;
        //tcalcula.Visible = false;

        try
        {
            if (txtNumeroCuenta.Text.Trim().Length == 0)
            {
                txtNumeroCuenta.Text = "";
                txtCliente.Text = "Cuenta inválida";
                limpia();
                return;
            }

            string sDevuelveCancelados;

            if (Chkcancelados.Checked)
                sDevuelveCancelados = "S";
            else
                sDevuelveCancelados = "N";

            string sNoCuenta = txtNumeroCuenta.Text;

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            //DataSet dt1 = ((new clsInformacion(objGen)).CargarDatosSql("select MCLI_NUMERO_ID, CODIGO_SOCIO, MCLI_APELLIDO_MAT, MCLI_APELLIDO_PAT, MCLI_NOMBRES from socios WHERE CODIGO_SOCIO=" + sNoCuenta, out sError));
            DataSet dt1 = ((new clsInformacion(objGen)).CargarDatosSql("SELECT * FROM v_datos_socios WHERE codigo_socio = " + sNoCuenta, out sError));

            //txtCliente.Text = dt1.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString().Trim() + " " + dt1.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString().Trim() + " " + dt1.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString().Trim();
            txtCliente.Text = dt1.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString().Trim();
            txtId.Text = dt1.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
            oculto3.Text = dt1.Tables[0].Rows[0]["codigo_socio"].ToString();

            //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++


            try
            {
                string sMensajes;
                DataSet dt22 = (new clsInformacion(objGen)).CargaP_CUENTAS_COBRAR(objUse.SCodigoEmp, oculto3.Text, out sMensajes, out sError);
                if (!sMensajes.Trim().ToUpper().Equals("NULL"))
                {
                    //lblError.Text = sMensajes;
                    grdCtas.Visible = false;
                    Panel2.Visible = false;

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "MENSAJE_BD: CUENTAS COBRAR", sMensajes, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: CUENTAS COBRAR");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                else
                {
                    lblError.Text = "";
                    grdCtas.Visible = true;
                    Panel2.Visible = true;
                    grdCtas.DataSource = dt22.Tables[0];
                    grdCtas.DataBind();
                    if (dt22.Tables[0].Rows.Count != 0)
                    {

                        Panel2.Visible = true;
                        tgrilla.Visible = true;
                        tdatos.Visible = false;
                        tcalcula.Visible = false;

                        DivAmortaCal.Visible = false;
                        dvOriginal.Visible = false;
                        dvPagoCuotas.Visible = false;
                        //dvPrecancelacion.Visible = false;
                    }
                    else
                    {

                        Panel2.Visible = false;
                    }

                    decimal sDec = 0;
                    for (int ii = 0; ii < dt22.Tables[0].Rows.Count; ii++)
                        sDec += Convert.ToDecimal(dt22.Tables[0].Rows[ii]["valor"].ToString());
                    txtTotal.Text = sDec.ToString();

                }

            }
            catch (Exception ee)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", txtNumeroCuenta.Text.Length == 0 ? "0" : txtNumeroCuenta.Text, "EXCEPTION: CUENTAS COBRAR", "" + ee + " " + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: CUENTAS COBRAR");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string sMensajeria1 = "", sPv_Error;
            try
            {

                DataSet dt2 = (new clsInformacion(objGen)).devuelveCreditos(objUse.SCodigoEmp, "1", sNoCuenta, sDevuelveCancelados, out sMensajeria1, out sPv_Error, out sError);

                if (sMensajeria1.Trim().Length > 0 && sMensajeria1.Trim() != "null")
                    OKMessageBox1.ShowMessage(sMensajeria1);
                if (sPv_Error.Trim().Length > 0 && sPv_Error.Trim() != "null")
                {
                    limpia();

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "MENSAJE_BD: CUENTAS COBRAR", "" + sPv_Error + " " + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: CUENTAS COBRAR");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                grdCreditos.DataSource = dt2.Tables[0];
                grdCreditos.DataBind();

                if (((Label)grdCreditos.Rows[0].FindControl("lblObservacionesGRDCRED")).Text.Trim().Length != 0)//--lblObservacionesGRDCRED
                {
                    TabContainer1.Tabs[4].Visible = true;
                }
                else
                {
                    TabContainer1.Tabs[4].Visible = false;
                }


                txtTasaInteres.Text = dt2.Tables[0].Rows[Convert.ToInt16(oculto2.Text)][14].ToString();
                txtSaldoCuenta.Text = dt2.Tables[0].Rows[Convert.ToInt16(oculto2.Text)][17].ToString();

                txtNumCrediSelec.Text = dt2.Tables[0].Rows[Convert.ToInt16(oculto2.Text)]["NUMERO_CREDITO"].ToString();
                txtCuentaSelec.Text = dt2.Tables[0].Rows[Convert.ToInt16(oculto2.Text)]["CUEN_NUMERO_CUENTA"].ToString();


                tdivi.Visible = true;
                if (grdCreditos.Rows.Count != 0)
                    tgrilla.Visible = true;
                tdatos.Visible = true;
                tcalcula.Visible = true;

                DivAmortaCal.Visible = true;
                dvOriginal.Visible = true;
                dvPagoCuotas.Visible = true;
                //dvPrecancelacion.Visible = true;
                lblNumeroLineaGrid.Text = "0";
                cargaRestos(0, 0);

                txtNumero.Text = "";

                cmdRegistrarPago.Enabled = true;

                txtValor.Focus();

                listaCuotasCreditos(sNoCuenta, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", sEtiqueta, sMensajeError + " " + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: LISTA CUOTAS CRÉDITO");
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
                if (sMensajeria1.Trim().Length > 0 && sMensajeria1.Trim() != "null")
                {
                    OKMessageBox1.ShowMessage("No hay créditos registrados para esta cuenta...<br/>" + sMensajeria1);
                }
                else
                {
                    OKMessageBox1.ShowMessage("No hay créditos registrados para esta cuenta...");
                }
            }

        }
        catch(Exception ex)
        {
            string codigoSocio = "";
            codigoSocio = txtNumeroCuenta.Text;

            txtNumeroCuenta.Text = "";
            if (sError.Trim().Length == 0)
                txtCliente.Text = "Cuenta no válida";
            else
            {
                limpia();
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", codigoSocio, "Exception: CUENTAS COBRAR 1", " " + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: CUENTAS COBRAR 1");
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
    /*/////////////////////////////////////////////////////////////////////////////////////////////////
     //////////////////////////////////////////////////////////////////////////////////////////////////*/




    /*//////////////////////////////////////////////////////////////////////////////////////////////////////////
     ///////////////////////////////////////////////////////////////////////////////////////////////////////////
     ///////////////////////PERMITE CARGAR LOS DATOS DE CADA UNO DE LOS CREDITO////////////////////////////////
     /////////////////////////////////////////////////////////////////////////////////////////////////////////*/

    private void PermisosAccionesUsuarios(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";
        string PV_Error;
        try
        {
            DataSet ds = (new clsSeguridad((objGeneral)Session["servidor"])).PermisosAccionesUsuarios(CODIGO_OPCION, ((objUsario)Session["usuarios"]).SCodigoUser, out sError, out PV_Error);
            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {
                    DataRow[] resulta = ds.Tables[0].Select("CODIGO_ACCION='" + "6" + "'");//-- 6 REGISTRO PAGO TOTAL(PAGOS DE CREDITO)
                    if (resulta.Length != 0)
                    {
                        cmdRPagoTotal.Visible = true;
                    }
                    else
                    {
                        cmdRPagoTotal.Visible = false;
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : PERMISOS ACCIONES";
                    sMensaje = PV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : PERMISOS ACCIONES";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception: PERMISOS ACCIONES";
            sMensaje = "" + ex + "<br>ERROR : <br>" + sError;
        }
    }

    private void preparaImpresionComandos()
    {
        if (WebClientPrint.ProcessPrintJob(Request))
        {

            //agregarTexto();

            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);

            //full path of the txt file to be printed



            string sIP = Request["id"]; //  Request.UserHostAddress;
            string txtFilePath = @"c:\tmpo\pagcred_" + sIP + ".txt";

            //create a temp file name for our txt file...
            string fileName = Guid.NewGuid().ToString("N") + System.IO.Path.GetExtension(txtFilePath);



            //Create a PrintFile object with the txt file
            PrintFile file = new PrintFile(txtFilePath, fileName);
            //Create a ClientPrintJob and send it back to the client!  


            ClientPrintJob cpj = new ClientPrintJob();
            //set file to print...

            cpj.BinaryPrinterCommands = System.IO.File.ReadAllBytes(txtFilePath);

            //cpj.PrintFile = file;

            //set client printer...
            if (useDefaultPrinter || printerName == "null")
                cpj.ClientPrinter = new DefaultPrinter();
            else
                cpj.ClientPrinter = new InstalledPrinter(printerName);
            //send it...
            cpj.SendToClient(Response);

        }

    }

    private void agregarTextoFile(List<string> L)
    {
        string sIP = Guid.NewGuid().ToString();// Request.UserHostAddress;
        string fic = Server.MapPath("~/tmpo/pagcred_" + sIP + ".txt");

        try
        {
            System.IO.File.Delete(fic);
        }
        catch { }

        string texto = "";



        System.IO.StreamWriter sw = new System.IO.StreamWriter(fic, true);
        for (int i = 0; i < L.Count; i++)
        {
            texto = L[i];
            sw.WriteLine(texto);
        }
        sw.Close();

        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val()+ '&id=" + sIP + "');</script>", false);

    }

    private void agregarTexto(List<string> L)
    {
        string sIP = Guid.NewGuid().ToString();// Request.UserHostAddress;
        string fic = @"c:\tmpo\pagcred_" + sIP + ".txt";

        try
        {
            System.IO.File.Delete(fic);
        }
        catch { }

        string texto = "";



        System.IO.StreamWriter sw = new System.IO.StreamWriter(fic, true);
        for (int i = 0; i < L.Count; i++)
        {
            texto = L[i];
            sw.WriteLine(texto);
        }
        sw.Close();

        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val() + '&id=" + sIP + "');</script>", false);

    }

    r2d2 r = new r2d2();

    /* private void agregarTexto(List<string> L)
     {
         string sIP = Request.UserHostAddress;
         //string fic = @"tmpo\gecla_" + sIP + ".txt";
         string fic = r.pathTemp + @"temp\ImpTab_" + sIP + ".txt";

         try
         {
             System.IO.File.Delete(fic);
         }
         catch { }

         string texto = "";

         System.IO.StreamWriter sw = new System.IO.StreamWriter(fic, true);
         for (int i = 0; i < L.Count; i++)
         {
             texto = L[i];
             sw.WriteLine(texto);
         }
         sw.Close();

         ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);

     }*/

    protected void cmbMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            txtMoneda0.Text = cmbMoneda.SelectedValue.ToString();
        }
        catch
        {
            txtMoneda0.Text = "No Existe la Moneda";
            txtMoneda0.Focus();
        }
    }
    protected void txtMoneda0_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbMoneda.SelectedValue = txtMoneda0.Text;
        }
        catch
        {
            txtMoneda0.Text = "No Existe la Moneda";
            txtMoneda0.Focus();
        }
    }

    private void limpia()
    {
        txtDet3.Text = "";
        txtDet4.Text = "";
        txtInteresDistribuido.Text = "";
        txtDet5.Text = "";
        txtDet6.Text = "";
        txtDet0.Text = "";
        txtValor.Text = "";

        txtDet2.Text = "";
        txtDet7.Text = "";
        txtDet8.Text = "";
        txtDet9.Text = "";
        grdCreditos.DataSource = null;
        grdCreditos.DataBind();

        tdivi.Visible = false;
        tgrilla.Visible = false;
        tdatos.Visible = false;
        tcalcula.Visible = false;
        DivAmortaCal.Visible = false;
        dvOriginal.Visible = false;
        //dvPrecancelacion.Visible = false;
        dvPagoCuotas.Visible = false;

        txtSaldoCuenta.Text = "0.00";
        txtTasaInteres.Text = "0.00";

        txtId.Text = "";
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        /*CARGAR LOS DATOS*/
        CargaDatos();
    }

    protected void btnBuscaSocio_Click(object sender, EventArgs e)
    {
        lnkSocio0_ModalPopupExtender.Show();
    }

    protected string formatea(string n)
    {
        try
        {
            decimal f = decimal.Parse(n);
            f = f * 100;
            f = Math.Floor(f);
            f = f / 100;

            if (f.ToString().IndexOf(".") < 0)
                return f.ToString() + ".00";
            else
                return f.ToString();
        }
        catch { }
        return "0.00";
    }
    protected void grdCreditos_RowCommand(object sender, GridViewCommandEventArgs e)
    {//ventana principal
        string sNoCuenta = txtNumeroCuenta.Text;
        // string sDevuelveCancelados;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        lblNumCuentaPC.Text = null;

        if (e.CommandName == "selecc")
        {
            for (int i = 0; i < grdCreditos.Rows.Count; i++)
                grdCreditos.Rows[i].BackColor = System.Drawing.Color.White;
            int rowNum = int.Parse(e.CommandArgument.ToString());

            Label1.Text = ((Label)grdCreditos.Rows[rowNum].FindControl("lblProductoGRDCRED")).Text;
            Label2.Text = ((Label)grdCreditos.Rows[rowNum].FindControl("lblNumeroCreditoGRDCRED")).Text;
            lblNumeroCreditoSoli.Text = ((Label)grdCreditos.Rows[rowNum].FindControl("lblNumeroCreditoGRDCRED")).Text;
            Label3.Text = ((Label)grdCreditos.Rows[rowNum].FindControl("lblCantidadSolicitadaGRDCRED")).Text;
            lblFechaCon.Text = ((Label)grdCreditos.Rows[rowNum].FindControl("lblFechaGRDCRED")).Text;

            lblNumeroLineaGrid.Text = rowNum.ToString();

            lblNumCuentaPC.Text = ((Label)grdCreditos.Rows[rowNum].FindControl("lblCuentaGRDCRED")).Text;

            oculto2.Text = rowNum.ToString();

            grdCreditos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

            if (((Label)grdCreditos.Rows[rowNum].FindControl("lblObservacionesGRDCRED")).Text.Trim().Length != 0)
            {
                TabContainer1.Tabs[4].Visible = true;
            }
            else
            {
                TabContainer1.Tabs[4].Visible = false;
            }

            grdTabalOriginalEmergencia.DataSource = "";
            grdTabalOriginalEmergencia.DataBind();

            cargaRestos(rowNum, 0);

            /*///////////////////////////////////////////////////////////////////////////////////////////////////
             ////////////////////////////////////////////////////////////////////////////////////////////////////
             /////////////////////////CODIGO AGREGADO PERMITE CARGAR LA TASA DE INTERES//////////////////////////
             ////////////////////////////////////////////////////////////////////////////////////////////////////*/
            string sDevuelveCancelados;
            //string sDevuelveCancelados;

            if (Chkcancelados.Checked)
                sDevuelveCancelados = "S";
            else
                sDevuelveCancelados = "N";
            string sMensajeria, sPv_Error;
            DataSet dt2 = (new clsInformacion(objGen)).devuelveCreditos(objUse.SCodigoEmp, "1", sNoCuenta, sDevuelveCancelados, out sMensajeria, out sPv_Error, out sError);
            grdCreditos.DataSource = dt2.Tables[0];
            //grdCreditos.DataBind();

            txtTasaInteres.Text = dt2.Tables[0].Rows[Convert.ToInt16(oculto2.Text)][14].ToString();
            /*///////////////////////////////////////////////////////////////////////////////////////////////////
 ////////////////////////////////////////////////////////////////////////////////////////////////////*/
        }

    }
    protected void grdPagoCuotas_RowCommand(object sender, GridViewCommandEventArgs e)
    {//pagos de cuotas        

        grdDetalleCuotas.DataSource = null;
        grdDetalleCuotas.DataBind();
        //tDetallePago.Visible = false;

        if (e.CommandName == "seleccPG")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            cargaPagosCuotas(rowNum);

            txtFechaulPag.Text = ((Label)grdPagoCuotas.Rows[rowNum].FindControl("lblFechaGRDCUOTAS")).Text;
            txtNumpag.Text = ((Label)grdPagoCuotas.Rows[rowNum].FindControl("lblNumeroPagoGRDCUOTAS")).Text;

            grdPagoCuotas.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;


        }

        //cmdVerPagosRealizados_ModalPopupExtender.Show();
    }
    private void cargaPagosCuotas(int rowNum)
    {//carga detalles de pagos aquí
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            DataSet dt3 = (new clsInformacion(objGen)).devuelvePagosCuotasDetalles(objUse.SCodigoEmp, oculto.Text, ((Label)grdPagoCuotas.Rows[rowNum].FindControl("lblNumeroPagoGRDCUOTAS")).Text, out sError);
            grdDetalleCuotas.DataSource = dt3.Tables[0];
            grdDetalleCuotas.DataBind();
            if (grdDetalleCuotas.Rows.Count > 0)
            {
                txt2capi.Text = totalColumna(grdDetalleCuotas, "lblCapitalGRDDETCUOTA");
                txt2intere.Text = totalColumna(grdDetalleCuotas, "lblInteresGRDDETCUOTA");
                txtInteresDistriDetTot.Text = totalColumna(grdDetalleCuotas, "lblInteresDistriGRDDETCUOTA");
                txt2mora.Text = totalColumna(grdDetalleCuotas, "lblMoraGRDDETCUOTA");
                txt2rubro.Text = totalColumna(grdDetalleCuotas, "lblRubrosGRDDETCUOTA");
                txtGestionCobroTot.Text = totalColumna(grdDetalleCuotas, "lblGestionCobroGRDDETCUOTA");
                txt2total.Text = totalColumna(grdDetalleCuotas, "lblTotalGRDDETCUOTA");

                txtDet9.Text = ((Label)grdPagoCuotas.Rows[rowNum].FindControl("lblGestionCobroGRDCUOTAS")).Text;
                txtDet7.Text = ((Label)grdPagoCuotas.Rows[rowNum].FindControl("lblNotificacionGRDCUOTAS")).Text;
                txtDet8.Text = ((Label)grdPagoCuotas.Rows[rowNum].FindControl("lblCostoJudicialesGRDCUOTAS")).Text;
            }
        }
        catch { }
    }
    private string totalColumna(GridView grd, string c, string sEstado, string col_criterio)
    {
        decimal d = 0;

        for (int i = 0; i < grd.Rows.Count; i++)
        {
            if (((Label)grd.Rows[i].FindControl("" + col_criterio + "")).Text.Trim().Equals(sEstado))
                d = d + decimal.Parse(((Label)grd.Rows[i].FindControl("" + c + "")).Text);
        }
        return formatea(d.ToString());
    }
    private string totalColumna(GridView grd, string c)
    {
        decimal d = 0;

        for (int i = 0; i < grd.Rows.Count; i++)
        {
            d = d + decimal.Parse(((Label)grd.Rows[i].FindControl("" + c + "")).Text);//grd.Rows[i].Cells[c].Text
        }
        return formatea(d.ToString());
    }
    private void cargaRestos(int rowNum, int sNumRegisPago)
    {//datos del resto de la pantalla
        try
        {
            sNumeroCredi = ((Label)grdCreditos.Rows[rowNum].FindControl("lblNumeroCreditoGRDCRED")).Text;
            oculto.Text = sNumeroCredi;

            string pCuotaPend = "";
            string pCuotaPendTotal = "";
            string pFecCuotaPend = "";
            string pCapitalPend = "";
            string pTotalPendiente = "";

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];


            DataSet dt3 = (new clsInformacion(objGen)).devuelvePagosCuotasCreditos(objUse.SCodigoEmp, txtMoneda0.Text, txtNumeroCuenta.Text, sNumeroCredi,
                out pCuotaPend, out pCuotaPendTotal, out pFecCuotaPend, out pCapitalPend, out pTotalPendiente, out sError);
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "ERROR: CUOTAS CREDITO", " " + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: CUOTAS CREDITO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            lblCuotas.Text = pCuotaPendTotal;
            lblCuotasACancelar.Text = pCuotaPend;
            lblCuotaVenceFecha.Text = pFecCuotaPend;
            TextBx5.Text = pCapitalPend;
            txtTotPend.Text = pTotalPendiente;

            grdAmortaC.DataSource = dt3.Tables[1];
            grdAmortaC.DataBind();
            pAmorta.Visible = true;

            //*********************SUMA LOS DIAS DE MOROSIDAD********************
            int SumDM = 0;
            for (int i = 0; i < grdAmortaC.Rows.Count; i++)
            {
                SumDM = SumDM + int.Parse(((Label)grdAmortaC.Rows[i].FindControl("lblDiasMoraGRDTABCAL")).Text);//--Dias Mora
            }

            txtTotDiasMora.Text = SumDM.ToString();
            //**********************************************************************

            if (grdAmortaC.Rows.Count == 0 || grdAmortaC == null)
            {
                lbAvisoAmortaCal.Text = "No hay datos al respecto";
            }
            else
            {
                txtVCapital.Text = totalColumna(grdAmortaC, "lblCapitalGRDTABCAL", "P", "lblEstadoGRDTABCAL");//--Capital
                txtVInteres.Text = totalColumna(grdAmortaC, "lblInteresGRDTABCAL", "P", "lblEstadoGRDTABCAL");//--Interés
                txtInteresDistribuidoTC.Text = totalColumna(grdAmortaC, "lblInteresDistriGRDTABCAL", "P", "lblEstadoGRDTABCAL");//--Interés
                txtVMora.Text = totalColumna(grdAmortaC, "lblMoraGRDTABCAL", "P", "lblEstadoGRDTABCAL");//--Mora
                txtVRubros.Text = totalColumna(grdAmortaC, "lblRubrosGRDTABCAL", "P", "lblEstadoGRDTABCAL");//--Rubros
                txtTotalGestionCobros.Text = totalColumna(grdAmortaC, "lblGestionCobroGRDTABCAL", "P", "lblEstadoGRDTABCAL");//--Gestion Cobro
                txtVTotales.Text = totalColumna(grdAmortaC, "lblTotalGRDTABCAL", "P", "lblEstadoGRDTABCAL");//--Total
                txtVTotalesTotales.Text = txtVTotales.Text;
            }

            //if (dt3.Tables[0].Rows.Count > 0)
            //    cmdAmortizaCalculada.Enabled = true;
            //else
            //    cmdAmortizaCalculada.Enabled = false;


            //++++++++++++++++++++++++++++++++++++++++++

            grdPagoCuotas.DataSource = dt3.Tables[2];
            grdPagoCuotas.DataBind();
            txt1valor.Text = totalColumna(grdPagoCuotas, "lblValorGRDCUOTAS");
            txt1capital.Text = totalColumna(grdPagoCuotas, "lblCapitalGRDCUOTAS");
            txt1Interes.Text = totalColumna(grdPagoCuotas, "lblInteresGRDCUOTAS");
            txtInteresDistriPagosTot.Text = totalColumna(grdPagoCuotas, "lblInteresDistriGRDCUOTAS");
            txt1mora.Text = totalColumna(grdPagoCuotas, "lblMoraGRDCUOTAS");
            txt1rubros.Text = totalColumna(grdPagoCuotas, "lblRubrosGRDCUOTAS");
            txt1notif.Text = totalColumna(grdPagoCuotas, "lblNotificacionGRDCUOTAS");
            txt1judi.Text = totalColumna(grdPagoCuotas, "lblCostoJudicialesGRDCUOTAS");
            txt1pxmora.Text = totalColumna(grdPagoCuotas, "lblGestionCobroGRDCUOTAS");

            cargaPagosCuotas(sNumRegisPago);//detalles

            //++++++++++++++++++++++++++++++++++++++++++

            grdOriginal.DataSource = dt3.Tables[0];
            grdOriginal.DataBind();

            txt3capi.Text = totalColumna(grdOriginal, "lblCapitalGRDORI");
            txt3intere.Text = totalColumna(grdOriginal, "lblInteresGRDORI");
            txt3pago.Text = totalColumna(grdOriginal, "lblPagoGRDORI");
            txt3rubro.Text = totalColumna(grdOriginal, "lblRubrosGRDORI");
            txt3total.Text = totalColumna(grdOriginal, "lblTotalGRDORI");

            //+++++++++++++++++++++++++++++++++++++++++++
            DataTable dt = dt3.Tables[3];

            txtDet3.Text = formatea(dt.Rows[0]["CAPITAL"].ToString());
            txtDet4.Text = formatea(dt.Rows[0]["INTERES"].ToString());
            txtInteresDistribuido.Text = formatea(dt.Rows[0]["INTERES_1"].ToString());
            txtDet5.Text = formatea(dt.Rows[0]["MORA"].ToString());
            txtDet6.Text = formatea(dt.Rows[0]["RUBROS"].ToString());
            txtDet0.Text = formatea(dt.Rows[0]["CUOTAS"].ToString());
            txtValor.Text = formatea(dt.Rows[0]["VALOR_CUOTA"].ToString());
            oculto1.Text = formatea(dt.Rows[0]["VALOR_CUOTA"].ToString());
            txtPagoTotal.Text = formatea(dt.Rows[0]["PAGO_TOTAL_CRED"].ToString());

            txtDet2.Text = Convert.ToDateTime(((Label)grdCreditos.Rows[rowNum].FindControl("lblFechaGRDCRED")).Text).ToShortDateString();
            txtDet7.Text = formatea(((Label)grdCreditos.Rows[rowNum].FindControl("lblNotificacionesGRDCRED")).Text);
            txtDet8.Text = formatea(((Label)grdCreditos.Rows[rowNum].FindControl("lblCostoJudicialGRDCRED")).Text);
            //txtDet9.Text = formatea(((Label)grdCreditos.Rows[rowNum].FindControl("lblGestionCobroGRDCRED")).Text);


            txtNumCrediSelec.Text = ((Label)grdCreditos.Rows[rowNum].FindControl("lblNumeroCreditoGRDCRED")).Text;
            txtCuentaSelec.Text = ((Label)grdCreditos.Rows[rowNum].FindControl("lblCuentaGRDCRED")).Text;

            txtValor_TextChanged(null, null);

            if (dt3.Tables[4].Rows.Count != 0)
                lblTituloTabla.Text = dt3.Tables[4].Rows[0]["tipo_tabla"].ToString();
            else
                lblTituloTabla.Text = "";



            if (lblTituloTabla.Text == "ALIVIO FINANCIERO")//--lblObservacionesGRDCRED
            {

                TabContainer1.Tabs[6].Visible = true;
                TabContainer1.Tabs[4].Visible = false;


                grdTablaDiferida.DataSource = dt3.Tables[4];
                grdTablaDiferida.DataBind();

                txtCapitalTabDifer.Text = totalColumna(grdTablaDiferida, "lblCapitalGRDTABORIEMER");
                txtInteresTabDifer.Text = totalColumna(grdTablaDiferida, "lblInteresGRDTABORIEMER");
                txtPagoTabDifer.Text = totalColumna(grdTablaDiferida, "lblPagoGRDTABORIEMER");
                txtRubrosTabDifer.Text = totalColumna(grdTablaDiferida, "lblRubrosGRDTABORIEMER");
                txtTotalTabDifer.Text = totalColumna(grdTablaDiferida, "lblTotalGRDTABORIEMER");
            }
            else
            {
                TabContainer1.Tabs[6].Visible = false;
                TabContainer1.Tabs[4].Visible = true;
                grdTabalOriginalEmergencia.DataSource = dt3.Tables[4];
                grdTabalOriginalEmergencia.DataBind();

                txtCapitalTabEmer.Text = totalColumna(grdTabalOriginalEmergencia, "lblCapitalGRDTABORIEMER");
                txtInteresTabEmer.Text = totalColumna(grdTabalOriginalEmergencia, "lblInteresGRDTABORIEMER");
                txtPagoTabEmer.Text = totalColumna(grdTabalOriginalEmergencia, "lblPagoGRDTABORIEMER");
                txtRubrosTabEmer.Text = totalColumna(grdTabalOriginalEmergencia, "lblRubrosGRDTABORIEMER");
                txtTotalTabEmer.Text = totalColumna(grdTabalOriginalEmergencia, "lblTotalGRDTABORIEMER");


            }



            //++++++++++Anticipo de Capital Carga Cuotas++++++++++++++
            DataSet dtAntipoCap = (new clsAnticipoCredito(objGen)).devuelvePagosCuotasCabAnticipoCapital(objUse.SCodigoEmp, sNumeroCredi, "0", out sError);
            grdAnticipoCapital.DataSource = dtAntipoCap.Tables[0];
            grdAnticipoCapital.DataBind();
            //+++++++++++++++++++++++++++++++++++++++++++
        }
        catch (Exception ex)
        {
            txtDet3.Text = "0.00";
            txtDet4.Text = "0.00";
            txtInteresDistribuido.Text = "0.00";
            txtDet5.Text = "0.00";
            txtDet6.Text = "0.00";
            txtDet0.Text = "0.00";
            txtValor.Text = "0.00";
            oculto1.Text = "0.00";

            txtDet2.Text = "";
            txtDet7.Text = "0.00";
            txtDet8.Text = "0.00";
            txtDet9.Text = "0.00";

            if (sError.Trim().Length != 0)
                OKMessageBox1.ShowMessage(sError, "Atención");
            else
            {
                //if (!Chkcancelados.Checked)
                //{
                //    oculto2.Text = "0";
                //    Chkcancelados.Checked = true;
                //    Button1_Click(null, null);
                //}
            }
            // limpia();
            //txtId.Text = "Sin datos válidos";
        }

    }
    protected void cmdCalcula_Click(object sender, EventArgs e)
    {
        txtCuantoPaga.Text = calculaConCuotas(txtNumCuotasACalc.Text);
    }
    private string calculaConCuotas(string numCuotas)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            string pValorCal;
            bool b = (new clsInformacion(objGen)).devuelveCuantoDebePagar(objUse.SCodigoEmp, txtMoneda0.Text, oculto.Text, numCuotas, out pValorCal, out sError);
            if (b)
                return pValorCal;
            else
                return "Error";
        }
        catch
        {
            return "Error";
        }
    }
    protected void txtValor_TextChanged(object sender, EventArgs e)
    {//calculanuevamente
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        string vError = "";

        try
        {
            DataSet ds = (new clsInformacion(objGen)).devuelveDatosCuotasApagar(objUse.SCodigoEmp, txtMoneda0.Text, oculto.Text, txtValor.Text, out vError, out sError);
            if (sError.Trim().Length == 0 && (vError.Trim().Length == 0 || vError.Trim().ToUpper().Equals("NULL")))
            {
                DataTable dt = ds.Tables[0];
                //--OJO
                txtDet0.Text = formatea(dt.Rows[0]["num_cuotas"].ToString()); //cuotas
                txtValor.Text = formatea(dt.Rows[0]["valor_cancela"].ToString()); //valor
                txtDet2.Text = Convert.ToDateTime(dt.Rows[0]["FECHA"].ToString()).ToShortDateString(); //fecha
                txtDet3.Text = formatea(dt.Rows[0]["capital"].ToString()); //capital
                txtDet4.Text = formatea(dt.Rows[0]["interes"].ToString()); //interes
                txtInteresDistribuido.Text = formatea(dt.Rows[0]["interes_1"].ToString());//--LN_INTERES_1
                txtDet5.Text = formatea(dt.Rows[0]["mora"].ToString()); //mora
                txtDet6.Text = formatea(dt.Rows[0]["rubros"].ToString());
                txtDet7.Text = formatea(dt.Rows[0]["notifiaciones"].ToString());
                txtDet8.Text = formatea(dt.Rows[0]["costo_judial"].ToString());
                txtDet9.Text = formatea(dt.Rows[0]["gestion_cobro"].ToString());

                txtNumCuotasACalc.Focus();
                oculto1.Text = txtValor.Text;
            }
            else
            {
                txtValor.Text = oculto1.Text;
                txtValor.Focus();

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "ERROR: CUOTA PAGAR", vError + " " + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Valor de Monto NO válido.", "Atención");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch { }

    }
    protected void txtNumCuotasACalc_TextChanged(object sender, EventArgs e)
    {//calcula cuotaselve
        cmdCalcula_Click(null, null);
    }
    protected void cmdvolv_Click(object sender, EventArgs e)
    {//salta   
        //if (txtCuantoPaga.Text.Trim().Length != 0)
        //{
        //    txtValor.Text = txtCuantoPaga.Text;
        //    txtValor_TextChanged(null, null);
        //}
    }
    protected void cmdReimprimir_Click(object sender, EventArgs e)
    {
        Response.Redirect("reimpresionlibretaPopUp.aspx");
    }
    protected void Chkcancelados_CheckedChanged(object sender, EventArgs e)
    {
        Button1_Click(null, null);
    }
    protected void txtDet0_TextChanged(object sender, EventArgs e)
    {
        txtValor.Text = calculaConCuotas(txtDet0.Text);
        txtValor_TextChanged(null, null);
    }
    protected void cmdRegistrarPago_Click(object sender, EventArgs e)
    {//guarda crédito      
        //
        lblTipoPago.Text = null;
        lblTipoPago.Text = "1";
        objGeneral objGen = (objGeneral)Session["servidor"];
        string sPrecancealcion, sPv_Error;
        lblPrecancelacion.Text = null;
        try
        {
            string ds = (new clsSolicitudCredito(objGen)).ValidaPagoTotalPagosCred(txtNumCrediSelec.Text, txtDet2.Text, txtValor.Text, txtDet3.Text, txtDet0.Text,
                                                                                   out sPrecancealcion, out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    lblPrecancelacion.Text = sPrecancealcion;

                    if (sPrecancealcion == "S")
                    {
                        OKMessageBox1.ShowMessage("Para realizar la precancelación tiene que realizar una solicitud.");
                    }
                    else
                    {
                        txtCodCeptoPrecancelacion.Text = "0";
                        SINOMessageBox2.ShowMessage("¿Está seguro de registrar este pago?");
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "MENSAJE_BD: VERFICAR PRECANCELACION", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: VALIDA PAGOS TOTAL");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "ERROR: VERFICAR PRECANCELACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: VALIDA PAGOS TOTAL");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "Exception: VERFICAR PRECANCELACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: VALIDA PAGOS TOTAL");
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
    {//LOGICA DE IMPRESIÓN AQUÍ
        try
        {

            objUsario obj = (objUsario)Session["usuarios"];
            string s;
            List<string> L = new List<string>();

            if (((objUsario)Session["usuarios"]).STipoImpresora == "TMU950")
            {
                s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);//elije recibo en TMU
                L.Add(s);
            }
            //else
            //{
            //    string ESC = "0x1B"; //ESC byte in hex notation

            //    s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            //    L.Add(s);

            //    s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            //    L.Add(s);
            //}

            s = ("  " + obj.SNomEmp);
            L.Add(s);
            s = ("  Comprobante de Pago de Credito ");
            L.Add(s);

            s = ("  Pago #: " + txtNumpag.Text + "  Credito #: " + oculto.Text);
            L.Add(s);

            string sC = "";
            for (int i = 0; i < grdDetalleCuotas.Rows.Count; i++)
            {
                sC += ((Label)grdDetalleCuotas.Rows[i].FindControl("lblOrdenGRDDETCUOTA")).Text + ", ";
            }

            s = ("  " + obj.SNomEmp);
            L.Add(s);
            s = ("  Comprobante de Pago de Credito ");
            L.Add(s);

            s = ("  Pago #: " + txtNumpag.Text + "  Credito #: " + oculto.Text);
            L.Add(s);

            s = ("  " + TextBx2.Text);
            L.Add(s);

            s = ("  Codigo de Socio: " + txtNumeroCuenta.Text);
            L.Add(s);
            s = ("  Socio: " + txtCliente.Text);
            L.Add(s);

            s = ("  Numero de ID: " + txtId.Text);
            L.Add(s);

            s = ("  Fecha de pago: " + txtFechaulPag.Text);
            L.Add(s);

            s = ("  Fecha de impresion: " + System.DateTime.Now.ToShortDateString());
            L.Add(s);

            s = ("  Capital    :  " + txt2capi.Text);
            L.Add(s);
            s = ("  Interes    :  " + txt2intere.Text);
            L.Add(s);
            s = ("  Int.Distri :  " + txtInteresDistriDetTot.Text);
            L.Add(s);
            s = ("  Mora       :  " + txt2mora.Text);
            L.Add(s);
            s = ("  Rubros     :  " + txt2rubro.Text);
            L.Add(s);
            s = ("  Prov.Mora  :  " + txtDet9.Text);
            L.Add(s);
            s = ("  Notifica.  :  " + txtDet7.Text);
            L.Add(s);
            s = ("  C.judicial :  " + txtDet8.Text);
            L.Add(s);
            s = ("             ------------------");
            L.Add(s);
            s = ("  Total        :      " + (Convert.ToDouble(txt2total.Text) /*+ Convert.ToDouble(txtDet9.Text)*/ + Convert.ToDouble(txtDet7.Text) + Convert.ToDouble(txtDet8.Text)));
            L.Add(s);
            s = "";
            L.Add(s);
            s = "";
            L.Add(s);

            s = ("     __________________________");
            L.Add(s);
            s = ("             Cajero(a) ---");
            L.Add(s);
            s = ("  " + obj.SNomApe);
            L.Add(s);


            s = ("  " + lblCuotas.Text);
            L.Add(s);
            s = ("  Capital Pendiente : " + TextBx5.Text);
            L.Add(s);
            //s = ("    Total Pendiente   : " + txtTotPend.Text);
            //L.Add(s);
            s = ("  " + lblCuotaVenceFecha.Text);
            L.Add(s);
            s = "";
            L.Add(s);

            s = ("  ~~~~~GRACIAS POR SU PAGO~~~~~");
            L.Add(s);

            if (((objUsario)Session["usuarios"]).STipoImpresora == "TMU950")
            {
                for (int i = 0; i <= 10; i++)
                {
                    s = (" ");
                    L.Add(s);

                }
            }
            else
            {
                for (int i = 0; i <= 4; i++)
                {
                    s = (" ");
                    L.Add(s);

                }
            }

            //s = @"" + chr(27) + @"" + chr(105);//corta en TMU
            //L.Add(s);
            //s = @"" + chr(27) + @"" + chr(64);
            //L.Add(s);
            //s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
            //L.Add(s);

            agregarTexto(L);

            Button1_Click(null, null);

            limpia();
        }
        catch
        {
            ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + "Error: No se puede imprimir, revise los campos ingresados." + "');", true);
        }
    }

    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        //DESEA EFECTUAR OTRA OPERACIÓN?
        limpia();
    }

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {//confirma pago parcial
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            string sSecuencia = "";

            string sFechaPago = "";
            string sCuotaPend = "";
            string sTotalCuotasPend = "";
            string sFechaCuotaPend = "";
            string sCapitalPend = "";
            string sObservaciones;

            if (lblPrecancelacion.Text == "N")
            {
                sObservaciones = txtDet10.Text;
            }
            else
            {
                sObservaciones = txtObsPrecancelacion.Text;
            }

            string sPVError = "";
            //bool b = (new clsTransaccion(objGen)).GrabarPagosCredito(objUse.SCodigoEmp, txtMoneda0.Text, txtValor.Text, txtNumeroCuenta.Text, oculto.Text,
            //    oculto3.Text, txtDet0.Text, objUse.SCodSuc, objUse.SCodigoUser, out sSecuencia, out sPVError, out sError);

            bool b = (new clsTransaccion(objGen)).GrabarPagosCredito(objUse.SCodigoEmp, txtMoneda0.Text, txtValor.Text, txtNumeroCuenta.Text, txtNumCrediSelec.Text, txtCuentaSelec.Text,
             txtDet0.Text, objUse.SCodSuc, objUse.SCodigoUser, cmbTipoPago.SelectedValue.ToString(), sObservaciones, txtCodCeptoPrecancelacion.Text,
             out sSecuencia, out sPVError, out sError);

            if (b && sPVError.Trim().Length == 0 && sError.Trim().Length == 0)
            {
                txtNumero.Text = sSecuencia;

                TextBx1.Text = sFechaPago;//ocultos
                TextBx2.Text = sCuotaPend;
                TextBx3.Text = sTotalCuotasPend;
                TextBx4.Text = sFechaCuotaPend;
                TextBx5.Text = sCapitalPend;

                int sNumCuota = 0;

                cargaRestos(int.Parse(lblNumeroLineaGrid.Text), 0);

                if (grdPagoCuotas.Rows.Count != 0)
                    sNumCuota = grdPagoCuotas.Rows.Count - 1;

                txtFechaulPag.Text = ((Label)grdPagoCuotas.Rows[sNumCuota].FindControl("lblFechaGRDCUOTAS")).Text;
                txtNumpag.Text = ((Label)grdPagoCuotas.Rows[sNumCuota].FindControl("lblNumeroPagoGRDCUOTAS")).Text;

                cargaRestos(int.Parse(lblNumeroLineaGrid.Text), sNumCuota);

                SINOMessageBox1.ShowMessage("Pago Registrado, ¿Desea imprimir el registro?");
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "MENSAJE_BD: GRABAR PAGO", sPVError + "." + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: GRABAR PAGO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ee) 
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "Exception: GRABAR PAGO", ee.Message + "." + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: GRABAR PAGO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb_NO2ButtonPressed(object sender, EventArgs args)
    {
        //DESEA EFECTUAR OTRA OPERACIÓN?
        limpia();
    }

    void omb_SI3ButtonPressed(object sender, EventArgs args)
    {//confirma pago total
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            string sSecuencia = "";
            string sPVError = "";

            bool b = (new clsTransaccion(objGen)).GrabarPagosTotalCredito(objUse.SCodigoEmp, txtMoneda0.Text, txtPagoTotal.Text, txtNumeroCuenta.Text, txtNumCrediSelec.Text,
                      txtCuentaSelec.Text, objUse.SCodSuc, objUse.SCodigoUser, cmbTipoPago.SelectedValue.ToString(), txtObsPrecancelacion.Text, txtCodCeptoPrecancelacion.Text,
                      out sSecuencia, out sPVError, out sError);

            if (b && sPVError.Trim().Length == 0 && sError.Trim().Length == 0)
            {
                txtNumero.Text = sSecuencia;

                int sNumCuota = 0;

                cargaRestos(int.Parse(lblNumeroLineaGrid.Text), 0);

                if (grdPagoCuotas.Rows.Count != 0)
                    sNumCuota = grdPagoCuotas.Rows.Count - 1;

                txtFechaulPag.Text = ((Label)grdPagoCuotas.Rows[sNumCuota].FindControl("lblFechaGRDCUOTAS")).Text;
                txtNumpag.Text = ((Label)grdPagoCuotas.Rows[sNumCuota].FindControl("lblNumeroPagoGRDCUOTAS")).Text;

                cargaRestos(int.Parse(lblNumeroLineaGrid.Text), sNumCuota);

                SINOMessageBox1.ShowMessage("Pago Total Registrado, ¿Desea imprimir el registro?");//agregar otro procedimiento de impresión????
                //Button1_Click(null, null);//mover si jode para imprimir
                cmdRegistrarPago.Enabled = false;
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "MENSAJE_BD: GRABAR PAGO", sPVError + "." + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: GRABAR PAGO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch { }
    }

    void omb_NO3ButtonPressed(object sender, EventArgs args)
    {
        //DESEA EFECTUAR OTRA OPERACIÓN?
        limpia();
    }

    protected void cmdReimprimir_Click1(object sender, EventArgs e)
    {
        Response.Redirect("reimpresionLibreta.aspx?codSocio=" + txtNumeroCuenta.Text);
    }
    protected void cmdEstadoCuenta_Click(object sender, EventArgs e)
    {
        //Response.Redirect("ESTADOCUENTA.aspx?codSocio=" + txtNumeroCuenta.Text);
        Response.Redirect("ESTADOCUENTA.aspx?codSocio=" + lblNumCuentaPC.Text);
    }

    //
    protected void cmdImprimeRec_Click(object sender, EventArgs e)
    {//imprime un pago de credito recuperado
        try

        {

            if (grdDetalleCuotas.Rows.Count > 0)
            {
                objUsario obj = (objUsario)Session["usuarios"];

                string s;
                List<string> L = new List<string>();


                if (((objUsario)Session["usuarios"]).STipoImpresora == "TMU950")
                {
                    s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);//elije recibo en TMU
                    L.Add(s);
                }
                //else
                //{
                //    string ESC = "0x1B"; //ESC byte in hex notation

                //    s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
                //    L.Add(s);

                //    s = ESC + "!" + "0x04"; //LETRA CONDENSADA
                //    L.Add(s);
                //}

                s = ("  " + obj.SNomEmp);
                L.Add(s);
                s = ("  Comprobante de Pago de Credito ");
                L.Add(s);

                s = ("  Pago #: " + txtNumpag.Text + "  Credito #: " + oculto.Text);
                L.Add(s);

                string sC = "";
                for (int i = 0; i < grdDetalleCuotas.Rows.Count; i++)
                {
                    sC += ((Label)grdDetalleCuotas.Rows[i].FindControl("lblOrdenGRDDETCUOTA")).Text + ", ";
                }
                s = ("  Pago Cuota #: " + sC);
                L.Add(s);

                s = ("  Codigo de Socio: " + txtNumeroCuenta.Text);
                L.Add(s);
                s = ("  Socio: " + txtCliente.Text);
                L.Add(s);

                s = ("  Numero de ID: " + txtId.Text);
                L.Add(s);

                s = ("  Fecha de pago: " + txtFechaulPag.Text);
                L.Add(s);

                s = ("  Fecha de impresion: " + System.DateTime.Now.ToShortDateString());
                L.Add(s);

                s = ("  Capital    :  " + txt2capi.Text);
                L.Add(s);
                s = ("  Interes    :  " + txt2intere.Text);
                L.Add(s);
                s = ("  Int.Distri :  " + txtInteresDistriDetTot.Text);
                L.Add(s);
                s = ("  Mora       :  " + txt2mora.Text);
                L.Add(s);
                s = ("  Rubros     :  " + txt2rubro.Text);
                L.Add(s);
                s = ("  Prov.Mora  :  " + txtDet9.Text);
                L.Add(s);
                s = ("  Notifica.  :  " + txtDet7.Text);
                L.Add(s);
                s = ("  C.judicial :  " + txtDet8.Text);
                L.Add(s);
                s = ("               ------------------");
                L.Add(s);
                s = ("  Total      :  " + (Convert.ToDouble(txt2total.Text)/* + Convert.ToDouble(txtDet9.Text)*/ + Convert.ToDouble(txtDet7.Text) + Convert.ToDouble(txtDet8.Text)));//grdDetalleCuotas.Rows[i].Cells[5].Text);
                L.Add(s);

                s = "";
                L.Add(s);

                s = ("       __________________________");
                L.Add(s);
                s = ("               Cajero(a) ---");
                L.Add(s);
                s = ("  " + obj.SNomApe);
                L.Add(s);


                s = ("  " + lblCuotas.Text);
                L.Add(s);
                s = ("  Capital pendiente : " + TextBx5.Text);
                L.Add(s);
                //s = ("    Total Pendiente   : " + txtTotPend.Text);
                //L.Add(s);
                s = ("  " + lblCuotaVenceFecha.Text);
                L.Add(s);
                s = "";
                L.Add(s);

                s = ("    ~~~~~GRACIAS POR SU PAGO~~~~~");
                L.Add(s);


                if (((objUsario)Session["usuarios"]).STipoImpresora == "TMU950")
                {
                    for (int i = 0; i <= 10; i++)
                    {
                        s = (" ");
                        L.Add(s);

                    }
                }
                else
                {
                    for (int i = 0; i <= 4; i++)
                    {
                        s = (" ");
                        L.Add(s);

                    }
                }
                //s = @"" + chr(27) + @"" + chr(105);//corta en TMU
                //L.Add(s);
                //s = @"" + chr(27) + @"" + chr(64);
                //L.Add(s);
                //s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
                //L.Add(s);

                agregarTexto(L);

            }
            else
            {
                OKMessageBox1.ShowMessage("Debe seleccionar un pago para imprimir.");
            }
        }
        catch
        {
            OKMessageBox1.ShowMessage("No se puede imprimir, revise parámetros");
        }


    }
    protected void cmdimprimeTRec_Click(object sender, EventArgs e)
    {
        try
        {

            if (grdPagoCuotas.Rows.Count > 0)
            {

                objUsario obj = (objUsario)Session["usuarios"];
                clsTexto t = new clsTexto();

                string s;
                List<string> L = new List<string>();

                //s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);//elije recibo en TMU
                //L.Add(s);
                string ESC = "0x1B"; //ESC byte in hex notation

                s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
                L.Add(s);

                s = ESC + "!" + "0x04"; //LETRA CONDENSADA
                L.Add(s);

                s = ("        " + obj.SNomEmp);
                L.Add(s);

                s = ("      Credito #: " + oculto.Text + "    Socio: " + txtCliente.Text);
                L.Add(s);

                s = "------------------------------------------------------------------------------------------------------------------";
                L.Add(s);

                s = t.igualaDer("   No.Pago", 13) + t.igualaDer("Fecha", 12) + t.igualaDer(" Total", 12) + t.igualaDer(" Capital", 11) + t.igualaDer(" Interes", 13) +
                    t.igualaDer(" Mora", 9) + t.igualaDer("Rubros", 9) + t.igualaDer("C.Judic", 11) + t.igualaDer("Notific", 10) + "G.Cobro";
                L.Add(s);

                s = "------------------------------------------------------------------------------------------------------------------";
                L.Add(s);

                for (int i = 0; i < grdPagoCuotas.Rows.Count; i++)
                {
                    s = "   " + t.igualaDer(((Label)grdPagoCuotas.Rows[i].FindControl("lblNumeroPagoGRDCUOTAS")).Text, 10) +
                                t.igualaDer(((Label)grdPagoCuotas.Rows[i].FindControl("lblFechaGRDCUOTAS")).Text, 11) +
                                t.igualaDer(Convert.ToDecimal(((Label)grdPagoCuotas.Rows[i].FindControl("lblValorGRDCUOTAS")).Text).ToString("###,##0.00").PadLeft(8, ' '), 12) +
                                t.igualaDer(Convert.ToDecimal(((Label)grdPagoCuotas.Rows[i].FindControl("lblCapitalGRDCUOTAS")).Text).ToString("###,##0.00").PadLeft(8, ' '), 11) +
                                t.igualaDer(Convert.ToDecimal(((Label)grdPagoCuotas.Rows[i].FindControl("lblInteresGRDCUOTAS")).Text).ToString("###,##0.00").PadLeft(8, ' '), 11) +
                                t.igualaDer(Convert.ToDecimal(((Label)grdPagoCuotas.Rows[i].FindControl("lblMoraGRDCUOTAS")).Text).ToString("###,##0.00").PadLeft(8, ' '), 9) +
                                t.igualaDer(Convert.ToDecimal(((Label)grdPagoCuotas.Rows[i].FindControl("lblRubrosGRDCUOTAS")).Text).ToString("###,##0.00").PadLeft(8, ' '), 9) +
                                t.igualaDer(Convert.ToDecimal(((Label)grdPagoCuotas.Rows[i].FindControl("lblNotificacionGRDCUOTAS")).Text).ToString("###,##0.00").PadLeft(8, ' '), 11) +
                                t.igualaDer(Convert.ToDecimal(((Label)grdPagoCuotas.Rows[i].FindControl("lblCostoJudicialesGRDCUOTAS")).Text).ToString("###,##0.00").PadLeft(8, ' '), 10) +
                                Convert.ToDecimal(((Label)grdPagoCuotas.Rows[i].FindControl("lblGestionCobroGRDCUOTAS")).Text).ToString("###,##0.00").PadLeft(8, ' ');
                    L.Add(s);

                    cargaPagosCuotas(i);

                    for (int j = 0; j < grdDetalleCuotas.Rows.Count; j++)
                    {

                        s = "   " + t.igualaDer(" ", 10) + t.igualaDer("Cuota:" + ((Label)grdDetalleCuotas.Rows[j].FindControl("lblOrdenGRDDETCUOTA")).Text, 11) +
                                t.igualaDer(Convert.ToDecimal(((Label)grdDetalleCuotas.Rows[j].FindControl("lblGestionCobroGRDDETCUOTA")).Text).ToString("###,##0.00").PadLeft(8, ' '), 12) +
                                t.igualaDer(Convert.ToDecimal(((Label)grdDetalleCuotas.Rows[j].FindControl("lblCapitalGRDDETCUOTA")).Text).ToString("###,##0.00").PadLeft(8, ' '), 11) +
                                t.igualaDer(Convert.ToDecimal(((Label)grdDetalleCuotas.Rows[j].FindControl("lblInteresGRDDETCUOTA")).Text).ToString("###,##0.00").PadLeft(8, ' '), 11) +
                                t.igualaDer(Convert.ToDecimal(((Label)grdDetalleCuotas.Rows[j].FindControl("lblMoraGRDDETCUOTA")).Text).ToString("###,##0.00").PadLeft(8, ' '), 9) +
                                t.igualaDer(Convert.ToDecimal(((Label)grdDetalleCuotas.Rows[j].FindControl("lblRubrosGRDDETCUOTA")).Text).ToString("###,##0.00").PadLeft(8, ' '), 9) +
                                t.igualaDer("".PadLeft(8, ' '), 9) +
                                Convert.ToDecimal(((Label)grdDetalleCuotas.Rows[j].FindControl("lblTotalGRDDETCUOTA")).Text).ToString("###,##0.00").PadLeft(20, ' ');


                        L.Add(s);
                    }
                }

                //s = @"" + chr(27) + @"" + chr(105);//corta en TMU
                //L.Add(s);
                //s = @"" + chr(27) + @"" + chr(64);
                //L.Add(s);
                //s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
                //L.Add(s);

                agregarTexto(L);

            }
            else
            {
                OKMessageBox1.ShowMessage("No hay pagos para imprimir.");
            }

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("No se puede imprimir, revise parámetros");
        }
    }
    protected void cmbTipoPago_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dt = (DataTable)ViewState["pagoscredito"];
        lblCuentaPago.Text = dt.Rows[cmbTipoPago.SelectedIndex]["CUE_CODIGO"].ToString();
    }
    protected void cmbDevitaCtas_Click(object sender, EventArgs e)
    {
        string sMensajeError;
        string sCodigoSocio = oculto3.Text;
        string sFecha = DateTime.Today.ToString(clsVariables.SFormatoFecha);
        if ((new clsConsultas((objGeneral)Session["servidor"])).CargarDatosP_GENERA_TRANSACCIONES_AUTO(((objUsario)Session["usuarios"]).SCodigoUser,
                                                                            sCodigoSocio, sFecha, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                            ((objUsario)Session["usuarios"]).SCodSuc,
                                                                            out sMensajeError, out sError))
        {
            if (sMensajeError.Trim().Length > 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "MENSAJE_BD: GENERAR TRANSACCIONES AUTO", sMensajeError + "." + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblError.Text = sMensajeAUDI;
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: GENERAR TRANSACCIONES AUTO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            else
            {
                lblError.Text = "Exitosamente";
            }
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "MENSAJE_BD: GENERAR TRANSACCIONES AUTO", sMensajeError + "." + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblError.Text = sMensajeAUDI;

                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: GENERAR TRANSACCIONES AUTO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    /*//////////////////////////////////////////////////////////////////////////////////////////////
     ///////////////////////PERMITE REGRESAR AL ESTADO ECONOMICO///////////////////////////////////
     /////////////////////////////////////////////////////////////////////////////////////////////*/
    protected void btnRegEstEco_Click(object sender, EventArgs e)
    {
        if (lblN.Text == "1")
        {
            Response.Redirect("estadoEconomico.aspx?valor1=" + lblN.Text + "&valor2=" + txtNumeroCuenta.Text);
        }
        else
        {
            Response.Redirect("CambioSucursal.aspx?valor1=" + lblN.Text + "&valor2=" + txtNumeroCuenta.Text);
        }
    }
    /*//////////////////////////////////////////////////////////////////////////////////////////////
    ////////////////////////////////////////////////////////////////////////////////////////////// cmdImpTabOriginal_Click /*/
    protected void cmdImpTabOriginal_Click(object sender, EventArgs e)
    {
        try
        {
            //chkWord.Checked = false;//manda direccto a matricial

            string sNomUsu = "";
            string sCuantosCred = "";
            string sPeriod = "";
            string sCuenta = "";
            string sCapitali = "";


            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            clsTexto t = new clsTexto();

            string s;
            List<string> L = new List<string>();

            string ESC = "0x1B"; //ESC byte in hex notation

            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);

            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);

            s = ("");
            L.Add(s);

            s = (objUse.SNomEmp);
            L.Add(s);


            s = ("TABLA DE AMORTIZACIÓN ORIGINAL");
            L.Add(s);

            s = ("Socio : " + txtCliente.Text + "               Código Socio: " + txtNumeroCuenta.Text);
            L.Add(s);

            s = ("Número de Credito : " + t.igualaDer(Label2.Text, 12) + "   Tasa de Interes : " + txtTasaInteres.Text + "%");
            L.Add(s);

            s = ("Fecha de Otorgamiento : " + lblFechaCon.Text);
            L.Add(s);

            s = ("Fecha de Impresión : " + System.DateTime.Now.ToShortDateString());// +   "      Producto: " + cmbProducto.SelectedItem.ToString());

            L.Add(s);
            s = ("");
            L.Add(s);

            s = ("----------------------------------------------------------------------------------------------------------------------");
            L.Add(s);
            s = ("  Orden     F.Pago          Saldo        Capital    Días    Interés       Pago      Rubros     Total");
            L.Add(s);
            s = ("----------------------------------------------------------------------------------------------------------------------");
            L.Add(s);

            decimal v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0;

            for (int i = 0; i < grdOriginal.Rows.Count; i++)
            {

                s = "   " + t.igualaDer(((Label)grdOriginal.Rows[i].FindControl("lblOrdenGRDORI")).Text, 8) + //ORDEN
                   t.igualaDer(Convert.ToDateTime(((Label)grdOriginal.Rows[i].FindControl("lblFechaGRDORI")).Text).ToShortDateString(), 16) +//FECHA
                   t.igualaDer(Convert.ToDecimal(((Label)grdOriginal.Rows[i].FindControl("lblSaldoGRDORI")).Text).ToString("###,##0.00").PadLeft(8, ' '), 13) + //SALDO
                   t.igualaDer(Convert.ToDecimal(((Label)grdOriginal.Rows[i].FindControl("lblCapitalGRDORI")).Text).ToString("###,##0.00").PadLeft(8, ' '), 7) +//CAPITAL
                   t.igualaDer(((Label)grdOriginal.Rows[i].FindControl("lblDiasGRDORI")).Text.PadLeft(8, ' '), 11) +//DIAS
                   t.igualaDer(Convert.ToDecimal(((Label)grdOriginal.Rows[i].FindControl("lblInteresGRDORI")).Text).ToString("###,##0.00").PadLeft(8, ' '), 13) +//INTERES
                   t.igualaDer(Convert.ToDecimal(((Label)grdOriginal.Rows[i].FindControl("lblPagoGRDORI")).Text).ToString("###,##0.00").PadLeft(8, ' '), 10) + //PAGO
                   t.igualaDer(Convert.ToDecimal(((Label)grdOriginal.Rows[i].FindControl("lblRubrosGRDORI")).Text).ToString("###,##0.00").PadLeft(8, ' '), 12) +//RUBROS
                   t.igualaDer(Convert.ToDecimal(((Label)grdOriginal.Rows[i].FindControl("lblTotalGRDORI")).Text).ToString("###,##0.00").PadLeft(8, ' '), 12);//TOTAL
                L.Add(s);
                try
                {
                    v1 = v1 + Convert.ToDecimal(((Label)grdOriginal.Rows[i].FindControl("lblCapitalGRDORI")).Text);//CAPITAL
                    v2 = v2 + Convert.ToDecimal(((Label)grdOriginal.Rows[i].FindControl("lblInteresGRDORI")).Text);//INTERES
                    v3 = v3 + Convert.ToDecimal(((Label)grdOriginal.Rows[i].FindControl("lblPagoGRDORI")).Text);//PAGO
                    v4 = v4 + Convert.ToDecimal(((Label)grdOriginal.Rows[i].FindControl("lblRubrosGRDORI")).Text);//RUBROS
                    v5 = v5 + Convert.ToDecimal(((Label)grdOriginal.Rows[i].FindControl("lblTotalGRDORI")).Text);//TOTAL

                }
                catch { }


            }

            s = "----------------------------------------------------------------------------------------------------------------------";
            L.Add(s);
            s = ("");
            L.Add(s);
            s = t.igualaDer(" ", 39) + t.igualaDer(v1.ToString("###,##0.00").PadLeft(8, ' '), 19) + t.igualaDer(v2.ToString("###,##0.00").PadLeft(8, ' '), 13) + t.igualaDer(v3.ToString("###,##0.00").PadLeft(8, ' '), 10) + t.igualaDer(v4.ToString("###,##0.00").PadLeft(8, ' '), 12) + v5.ToString("###,##0.00").PadLeft(8, ' ');
            L.Add(s);

            s = ("");
            L.Add(s);
            s = ("");
            L.Add(s);
            s = ("");
            L.Add(s);
            s = ("");
            L.Add(s);
            s = ("              -------------------------------------");
            L.Add(s);
            s = ("                     Por la Cooperativa");
            L.Add(s);
            s = ("                     " + ((objUsario)Session["usuarios"]).SNomApe);
            L.Add(s);
            s = ("");
            L.Add(s);
            s = ("");
            L.Add(s);
            s = ("Nota: Los Valores Calculados en esta Tabla son Generados hasta la Fecha de Impresión de este Documento");
            L.Add(s);



            t.cierra();

            //s = @"" + chr(27) + @"" + chr(105);//corta en TMU
            //L.Add(s);
            //s = @"" + chr(27) + @"" + chr(64);
            //L.Add(s);
            //s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
            //L.Add(s);

            //agregarTexto(t.L);
            agregarTexto(L);

        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "Exception: GENERAR TABLA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: GENERAR TABLA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void cmdTabCal_Click(object sender, EventArgs e)
    {
        try
        {
            //chkWord.Checked = false;//manda direccto a matricial

            string sNomUsu = "";
            string sCuantosCred = "";
            string sPeriod = "";
            string sCuenta = "";
            string sCapitali = "";


            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            clsTexto t = new clsTexto();

            string s;
            List<string> L = new List<string>();

            string ESC = "0x1B"; //ESC byte in hex notation

            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);

            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);


            s = ("");
            L.Add(s);

            s = (objUse.SNomEmp);
            L.Add(s);

            s = ("TABLA DE AMORTIZACIÓN CALCULADA");
            L.Add(s);

            s = ("Socio : " + txtCliente.Text + "               Código Socio: " + txtNumeroCuenta.Text);
            L.Add(s);

            s = ("Número de Credito : " + t.igualaDer(Label2.Text, 12) + "   Tasa de Interes : " + txtTasaInteres.Text + "%");

            L.Add(s);
            s = ("Fecha de Otorgamiento : " + lblFechaCon.Text);
            L.Add(s);

            s = ("Fecha de Impresión: " + System.DateTime.Now.ToShortDateString());// +   "      Producto: " + cmbProducto.SelectedItem.ToString());
            L.Add(s);


            s = ("");
            L.Add(s);//
            s = ("----------------------------------------------------------------------------------------------------------------------");
            L.Add(s);//
            s = ("  Orden     F.Pago        Saldo        Capital     Días    Interés    Mora   Rubros     Gest.Cobro   Total     Estado");
            L.Add(s);//
            s = ("----------------------------------------------------------------------------------------------------------------------");
            L.Add(s);

            decimal v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0;
            string Estado = "";
            for (int i = 0; i < grdAmortaC.Rows.Count; i++)
            {
                if (((Label)grdAmortaC.Rows[i].FindControl("lblEstadoGRDTABCAL")).Text == "C")//--Estado
                {
                    Estado = "CANCELADO";
                }
                if (((Label)grdAmortaC.Rows[i].FindControl("lblEstadoGRDTABCAL")).Text == "R")//--Estado
                {
                    Estado = "RECALCULADO";
                }
                if (((Label)grdAmortaC.Rows[i].FindControl("lblEstadoGRDTABCAL")).Text == "P")//--Estado
                {
                    Estado = "PENDIENTE";
                }

                s = "   " + t.igualaDer(((Label)grdAmortaC.Rows[i].FindControl("lblOrdenGRDTABCAL")).Text, 8) +
                            t.igualaDer(Convert.ToDateTime(((Label)grdAmortaC.Rows[i].FindControl("lblFechaFinalGRDTABCAL")).Text).ToShortDateString(), 14) +
                            t.igualaDer(Convert.ToDecimal(((Label)grdAmortaC.Rows[i].FindControl("lblSaldoGRDTABCAL")).Text).ToString("###,##0.00").PadLeft(8, ' '), 13) +
                            t.igualaDer(Convert.ToDecimal(((Label)grdAmortaC.Rows[i].FindControl("lblCapitalGRDTABCAL")).Text).ToString("###,##0.00").PadLeft(8, ' '), 8) +
                            t.igualaDer(((Label)grdAmortaC.Rows[i].FindControl("lblDiasGRDTABCAL")).Text.PadLeft(8, ' '), 11) +
                            t.igualaDer(Convert.ToDecimal(((Label)grdAmortaC.Rows[i].FindControl("lblInteresGRDTABCAL")).Text).ToString("###,##0.00").PadLeft(8, ' '), 9) +
                            t.igualaDer(Convert.ToDecimal(((Label)grdAmortaC.Rows[i].FindControl("lblMoraGRDTABCAL")).Text).ToString("###,##0.00").PadLeft(8, ' '), 8) +
                            t.igualaDer(Convert.ToDecimal(((Label)grdAmortaC.Rows[i].FindControl("lblRubrosGRDTABCAL")).Text).ToString("###,##0.00").PadLeft(8, ' '), 12) +
                            t.igualaDer(Convert.ToDecimal(((Label)grdAmortaC.Rows[i].FindControl("lblGestionCobroGRDTABCAL")).Text).ToString("###,##0.00").PadLeft(8, ' '), 12) +
                            t.igualaDer(Convert.ToDecimal(((Label)grdAmortaC.Rows[i].FindControl("lblTotalGRDTABCAL")).Text).ToString("###,##0.00").PadLeft(8, ' '), 12) + Estado;
                L.Add(s);

            }
            s = ("----------------------------------------------------------------------------------------------------------------------");
            L.Add(s);
            s = ("");
            L.Add(s);

            s = t.igualaDer(" ", 38) + t.igualaDer(Convert.ToDecimal(txtVCapital.Text).ToString("###,##0.00").PadLeft(8, ' '), 19) + //CAPITAL
                                       t.igualaDer(Convert.ToDecimal(txtVInteres.Text).ToString("###,##0.00").PadLeft(8, ' '), 9) + //INTERES
                                       t.igualaDer(Convert.ToDecimal(txtVMora.Text).ToString("###,##0.00").PadLeft(8, ' '), 8) + //MORA
                                       t.igualaDer(Convert.ToDecimal(txtVRubros.Text).ToString("###,##0.00").PadLeft(8, ' '), 12) + //RUBROS
                                       t.igualaDer(Convert.ToDecimal(txtTotalGestionCobros.Text).ToString("###,##0.00").PadLeft(8, ' '), 8) + //GESTION COBRO
                                                   Convert.ToDecimal(txtVTotales.Text).ToString("###,##0.00").PadLeft(11, ' ');//TOTAL
            L.Add(s);


            s = ("");
            L.Add(s);
            s = ("");
            L.Add(s);
            s = ("");
            L.Add(s);
            s = ("");
            L.Add(s);
            s = ("              -------------------------------------");
            L.Add(s);
            s = ("                     Por la Cooperativa");
            L.Add(s);
            s = ("                     " + ((objUsario)Session["usuarios"]).SNomApe);
            L.Add(s);

            s = ("");
            L.Add(s);
            s = ("");
            L.Add(s);
            s = ("Nota: Los Valores Calculados en esta Tabla son Generados hasta la Fecha de Impresión de este Documento");
            L.Add(s);
            //



            t.cierra();

            //s = @"" + chr(27) + @"" + chr(105);//corta en TMU
            //L.Add(s);
            s = @"" + chr(27) + @"" + chr(64);
            L.Add(s);
            s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
            L.Add(s);

            //agregarTexto(t.L);
            agregarTexto(L);


        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "Exception: GENERAR TABLA CAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: GENERAR TABLA CAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }
    protected void btnImpPDFTabCal_Click(object sender, EventArgs e)
    {

        try
        {
            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\TabCal_" + sIP + ".pdf";

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            //Doc.SetMargins(10.0f, 10.0f, 10.0f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();

            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.BOLDITALIC);
            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraestado = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);

            PdfPTable tcab = new PdfPTable(3);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tcab.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tcab.TotalWidth = page.Width - 120;                 //Le damos el tamaño de la tabla
            tcab.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tcab.HorizontalAlignment = 0;
            float[] widthstcab = new float[] { .2f, .3f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tcab.SetWidths(widthstcab);                            //Agregamos los anchos a nuestra tabla
            tcab.SpacingBefore = 10f;
            //tfinf.SpacingAfter = 30f;

            PdfPTable tCabCal = new PdfPTable(11);
            tCabCal.WidthPercentage = 100;
            tCabCal.TotalWidth = page.Width - 90;
            tCabCal.LockedWidth = true;
            tCabCal.HorizontalAlignment = 0;
            float[] widths = new float[] { .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
            tCabCal.SetWidths(widths);

            PdfPTable tDetCal = new PdfPTable(11);
            tDetCal.WidthPercentage = 100;
            tDetCal.TotalWidth = page.Width - 90;
            tDetCal.LockedWidth = true;
            tDetCal.HorizontalAlignment = 0;
            float[] widthstDetCal = new float[] { .1f, .1f, .1f, .08f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
            tDetCal.SetWidths(widthstDetCal);
            tDetCal.SpacingBefore = 1f;

            PdfPTable ttotales = new PdfPTable(11);
            ttotales.WidthPercentage = 100;
            ttotales.TotalWidth = page.Width - 90;
            ttotales.LockedWidth = true;
            ttotales.HorizontalAlignment = 0;
            float[] widthsttotales = new float[] { .1f, .1f, .1f, .09f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
            ttotales.SetWidths(widthsttotales);
            tDetCal.SpacingAfter = 3f;

            PdfPTable tpie = new PdfPTable(3);
            tpie.WidthPercentage = 100;
            tpie.TotalWidth = page.Width - 120;
            tpie.LockedWidth = true;
            tpie.HorizontalAlignment = 0;
            float[] widthstpie = new float[] { .2f, .3f, .1f };
            tpie.SetWidths(widthstpie);
            tpie.SpacingBefore = 10f;
            //tfinf.SpacingAfter = 30f;


            PdfPCell celd = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, letravalorPat));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;

            PdfPCell celd1 = new PdfPCell(new Phrase("TABLA DE AMORTIZACIÓN CALCULADA \n", letravalorPat));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_CENTER;
            celd1.Colspan = 3;

            PdfPCell celd2 = new PdfPCell(new Phrase("Socio :                              "
            + txtCliente.Text + "                   Codigo Socio: " + txtNumeroCuenta.Text, letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
            celd2.Colspan = 3;

            PdfPCell celd3 = new PdfPCell(new Phrase("Número de Credito:          "
            + Label2.Text
            + "                   Tasa de Interes: " + txtTasaInteres.Text + "%", letravalor));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_LEFT;
            celd3.Colspan = 3;

            PdfPCell celd4 = new PdfPCell(new Phrase("Fecha de Otorgamiento:   "
            + lblFechaCon.Text, letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_LEFT;
            celd4.Colspan = 3;

            PdfPCell celd5 = new PdfPCell(new Phrase("Fecha de Impresión:         "
            + System.DateTime.Now.ToShortDateString() + "\n\n", letravalor));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_LEFT;
            celd5.Colspan = 3;

            tcab.AddCell(celd);
            tcab.AddCell(celd1);
            tcab.AddCell(celd2);
            tcab.AddCell(celd3);
            tcab.AddCell(celd4);
            tcab.AddCell(celd5);
            Doc.Add(tcab);
            //************************FIN CABECERA***********************

            //********************INICIO DETALLE*****************************

            PdfPCell celd6 = new PdfPCell(new Phrase("Orden", letravalor));
            celd6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd6.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd7 = new PdfPCell(new Phrase("F.Pago", letravalor));
            celd7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd7.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd8 = new PdfPCell(new Phrase("Saldo", letravalor));
            celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd8.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd9 = new PdfPCell(new Phrase("Capital", letravalor));
            celd9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd9.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd10 = new PdfPCell(new Phrase("Días", letravalor));
            celd10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd10.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd11 = new PdfPCell(new Phrase("Interés", letravalor));
            celd11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd11.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd12 = new PdfPCell(new Phrase("Mora", letravalor));
            celd12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd12.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd13 = new PdfPCell(new Phrase("Rubros", letravalor));
            celd13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd13.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celdGC = new PdfPCell(new Phrase("Gest.Cobro", letravalor));
            celdGC.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celdGC.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd14 = new PdfPCell(new Phrase("Total", letravalor));
            celd14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd14.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd15 = new PdfPCell(new Phrase("Estado", letravalor));
            celd15.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd15.HorizontalAlignment = Element.ALIGN_CENTER;

            tCabCal.AddCell(celd6);
            tCabCal.AddCell(celd7);
            tCabCal.AddCell(celd8);
            tCabCal.AddCell(celd9);
            tCabCal.AddCell(celd10);
            tCabCal.AddCell(celd11);
            tCabCal.AddCell(celd12);
            tCabCal.AddCell(celd13);
            tCabCal.AddCell(celdGC);
            tCabCal.AddCell(celd14);
            tCabCal.AddCell(celd15);
            Doc.Add(tCabCal);

            decimal v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0;
            string Estado = "";
            for (int i = 0; i < grdAmortaC.Rows.Count; i++)
            {
                if (((Label)grdAmortaC.Rows[i].FindControl("lblEstadoGRDTABCAL")).Text == "C")//--Estado
                {
                    Estado = "CANCELADO";
                }
                if (((Label)grdAmortaC.Rows[i].FindControl("lblEstadoGRDTABCAL")).Text == "R")//--Estado
                {
                    Estado = "RECALCULADO";
                }
                if (((Label)grdAmortaC.Rows[i].FindControl("lblEstadoGRDTABCAL")).Text == "P")//--Estado
                {
                    Estado = "PENDIENTE";
                }

                PdfPCell celd16 = new PdfPCell(new Phrase(((Label)grdAmortaC.Rows[i].FindControl("lblOrdenGRDTABCAL")).Text, letravalor));
                celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd16.HorizontalAlignment = Element.ALIGN_CENTER;

                PdfPCell celd17 = new PdfPCell(new Phrase(Convert.ToDateTime(((Label)grdAmortaC.Rows[i].FindControl("lblFechaFinalGRDTABCAL")).Text).ToShortDateString(), letravalor));
                celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd17.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd18 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdAmortaC.Rows[i].FindControl("lblSaldoGRDTABCAL")).Text).ToString("###,##0.00").PadLeft(6, ' '), letravalor));
                celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd18.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd19 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdAmortaC.Rows[i].FindControl("lblCapitalGRDTABCAL")).Text).ToString("###,##0.00").PadLeft(9, ' '), letravalor));
                celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd19.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd20 = new PdfPCell(new Phrase(((Label)grdAmortaC.Rows[i].FindControl("lblDiasGRDTABCAL")).Text.PadLeft(8, ' '), letravalor));
                celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd20.HorizontalAlignment = Element.ALIGN_CENTER;

                PdfPCell celd21 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdAmortaC.Rows[i].FindControl("lblInteresGRDTABCAL")).Text).ToString("###,##0.00"), letravalor));
                celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd21.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd22 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdAmortaC.Rows[i].FindControl("lblMoraGRDTABCAL")).Text).ToString("###,##0.00"), letravalor));
                celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd22.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd23 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdAmortaC.Rows[i].FindControl("lblRubrosGRDTABCAL")).Text).ToString("###,##0.00"), letravalor));
                celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd23.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celdGCD = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdAmortaC.Rows[i].FindControl("lblGestionCobroGRDTABCAL")).Text).ToString("###,##0.00"), letravalor));
                celdGCD.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdGCD.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd24 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdAmortaC.Rows[i].FindControl("lblTotalGRDTABCAL")).Text).ToString("###,##0.00"), letravalor));
                celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd24.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd25 = new PdfPCell(new Phrase(Estado, letraestado));
                celd25.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd25.HorizontalAlignment = Element.ALIGN_RIGHT;

                tDetCal.AddCell(celd16);
                tDetCal.AddCell(celd17);
                tDetCal.AddCell(celd18);
                tDetCal.AddCell(celd19);
                tDetCal.AddCell(celd20);
                tDetCal.AddCell(celd21);
                tDetCal.AddCell(celd22);
                tDetCal.AddCell(celd23);
                tDetCal.AddCell(celdGCD);
                tDetCal.AddCell(celd24);
                tDetCal.AddCell(celd25);

                try
                {
                }
                catch (Exception ex)
                {

                }
            }
            Doc.Add(tDetCal);

            //********************FIN DETALLE*****************************

            //**********************INICIO PIE DE PAGINA********************
            PdfPCell celd26 = new PdfPCell(new Phrase(" ", letravalorTot));
            celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd26.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd27 = new PdfPCell(new Phrase(" ", letravalorTot));
            celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd27.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd28 = new PdfPCell(new Phrase("TOTALES:", letraestado));
            celd28.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd28.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd29 = new PdfPCell(new Phrase(Convert.ToDecimal(txtVCapital.Text).ToString("###,##0.00"), letravalorTot));
            celd29.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd29.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd30 = new PdfPCell(new Phrase(" ", letravalorTot));
            celd30.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd30.HorizontalAlignment = Element.ALIGN_RIGHT;



            PdfPCell celd31 = new PdfPCell(new Phrase(Convert.ToDecimal(txtVInteres.Text).ToString("###,##0.00"), letravalorTot));
            celd31.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd31.HorizontalAlignment = Element.ALIGN_RIGHT;


            PdfPCell celd32 = new PdfPCell(new Phrase(Convert.ToDecimal(txtVMora.Text).ToString("###,##0.00"), letravalorTot));
            celd32.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd32.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd33 = new PdfPCell(new Phrase(Convert.ToDecimal(txtVRubros.Text).ToString("###,##0.00"), letravalorTot));
            celd33.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd33.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celdGCT = new PdfPCell(new Phrase(Convert.ToDecimal(txtTotalGestionCobros.Text).ToString("###,##0.00"), letravalorTot));
            celdGCT.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celdGCT.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd34 = new PdfPCell(new Phrase(Convert.ToDecimal(txtVTotales.Text).ToString("###,##0.00"), letravalorTot));
            celd34.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd34.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd35 = new PdfPCell(new Phrase(" ", letravalorTot));
            celd35.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd35.HorizontalAlignment = Element.ALIGN_RIGHT;

            ttotales.AddCell(celd26);
            ttotales.AddCell(celd27);
            ttotales.AddCell(celd28);
            ttotales.AddCell(celd29);
            ttotales.AddCell(celd30);
            ttotales.AddCell(celd31);
            ttotales.AddCell(celd32);
            ttotales.AddCell(celd33);
            ttotales.AddCell(celdGCT);
            ttotales.AddCell(celd34);
            ttotales.AddCell(celd35);
            Doc.Add(ttotales);


            PdfPCell celd36 = new PdfPCell(new Phrase("\n\n\n\n" + "______________________________\n\n"
                + "Por la Cooperativa\n"
                + ((objUsario)Session["usuarios"]).SNomApe, letraTabla));
            celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd36.HorizontalAlignment = Element.ALIGN_LEFT;
            celd36.Colspan = 3;

            PdfPCell celd37 = new PdfPCell(new Phrase("\n\n\n\n"
                + "\n Nota: Los Valores Calculados en esta Tabla son Generados hasta la Fecha de Impresión de este Documento", letraTabla));
            celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd37.HorizontalAlignment = Element.ALIGN_LEFT;
            celd37.Colspan = 3;

            PdfPCell celd38 = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomApe, letraTabla));
            celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd38.HorizontalAlignment = Element.ALIGN_LEFT;
            celd38.Colspan = 3;

            tpie.AddCell(celd36);
            tpie.AddCell(celd37);
            // tpie.AddCell(celd38);
            Doc.Add(tpie);

            //**********************FIN PIE DE PAGINA********************

            System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new StringReader(html));

            Doc.Close();
            string path = fic;
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                Response.TransmitFile(path);
            }


        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "Exception: GENERAR TABLA CALCULADA PDF", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: GENERAR TABLA CALCULADA PDF");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void btnImpTabOrig_Click(object sender, EventArgs e)
    {
        try
        {
            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\TabOrig_" + sIP + ".pdf";

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            //Doc.SetMargins(10.0f, 10.0f, 10.0f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();

            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.BOLDITALIC);
            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraestado = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);

            PdfPTable tcab = new PdfPTable(3);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tcab.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tcab.TotalWidth = page.Width - 120;                 //Le damos el tamaño de la tabla
            tcab.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tcab.HorizontalAlignment = 0;
            float[] widthstcab = new float[] { .2f, .3f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tcab.SetWidths(widthstcab);                            //Agregamos los anchos a nuestra tabla
            tcab.SpacingBefore = 10f;
            //tfinf.SpacingAfter = 30f;

            PdfPTable tCabCal = new PdfPTable(8);
            tCabCal.WidthPercentage = 100;
            tCabCal.TotalWidth = page.Width - 90;
            tCabCal.LockedWidth = true;
            tCabCal.HorizontalAlignment = 0;
            float[] widths = new float[] { .1f, .1f, .12f, .1f, .1f, .1f, .1f, .1f };
            tCabCal.SetWidths(widths);

            PdfPTable tDetCal = new PdfPTable(8);
            tDetCal.WidthPercentage = 100;
            tDetCal.TotalWidth = page.Width - 90;
            tDetCal.LockedWidth = true;
            tDetCal.HorizontalAlignment = 0;
            float[] widthstDetCal = new float[] { .1f, .1f, .1f, .08f, .1f, .1f, .1f, .1f };
            tDetCal.SetWidths(widthstDetCal);
            tDetCal.SpacingBefore = 1f;

            PdfPTable ttotales = new PdfPTable(8);
            ttotales.WidthPercentage = 100;
            ttotales.TotalWidth = page.Width - 90;
            ttotales.LockedWidth = true;
            ttotales.HorizontalAlignment = 0;
            float[] widthsttotales = new float[] { .1f, .1f, .1f, .09f, .1f, .1f, .1f, .1f };
            ttotales.SetWidths(widthsttotales);
            tDetCal.SpacingAfter = 3f;

            PdfPTable tpie = new PdfPTable(3);
            tpie.WidthPercentage = 100;
            tpie.TotalWidth = page.Width - 120;
            tpie.LockedWidth = true;
            tpie.HorizontalAlignment = 0;
            float[] widthstpie = new float[] { .2f, .3f, .1f };
            tpie.SetWidths(widthstpie);
            tpie.SpacingBefore = 10f;
            //tfinf.SpacingAfter = 30f;

            /////**************INICIO CABECERA******************************

            PdfPCell celd = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, letravalorPat));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;

            PdfPCell celd1 = new PdfPCell(new Phrase("TABLA DE AMORTIZACIÓN ORIGINAL \n", letravalorPat));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_CENTER;
            celd1.Colspan = 3;

            PdfPCell celd2 = new PdfPCell(new Phrase("Socio :                              "
            + txtCliente.Text + "                   Codigo Socio: " + txtNumeroCuenta.Text, letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
            celd2.Colspan = 3;

            PdfPCell celd3 = new PdfPCell(new Phrase("Número de Credito:          "
            + Label2.Text
            + "                   Tasa de Interes: " + txtTasaInteres.Text + "%", letravalor));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_LEFT;
            celd3.Colspan = 3;

            PdfPCell celd4 = new PdfPCell(new Phrase("Fecha de Otorgamiento:   "
            + lblFechaCon.Text, letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_LEFT;
            celd4.Colspan = 3;

            PdfPCell celd5 = new PdfPCell(new Phrase("Fecha de Impresión:         "
            + System.DateTime.Now.ToShortDateString() + "\n\n", letravalor));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_LEFT;
            celd5.Colspan = 3;

            tcab.AddCell(celd);
            tcab.AddCell(celd1);
            tcab.AddCell(celd2);
            tcab.AddCell(celd3);
            tcab.AddCell(celd4);
            tcab.AddCell(celd5);
            Doc.Add(tcab);


            PdfPCell celd6 = new PdfPCell(new Phrase("Orden", letravalor));
            celd6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd6.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd7 = new PdfPCell(new Phrase("F.Pago", letravalor));
            celd7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd7.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd8 = new PdfPCell(new Phrase("Saldo", letravalor));
            celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd8.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd9 = new PdfPCell(new Phrase("Capital", letravalor));
            celd9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd9.HorizontalAlignment = Element.ALIGN_CENTER;
            //PdfPCell celd10 = new PdfPCell(new Phrase("Días", letravalor));
            //celd10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //celd10.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd11 = new PdfPCell(new Phrase("Interés", letravalor));
            celd11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd11.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd12 = new PdfPCell(new Phrase("Pago", letravalor));
            celd12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd12.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd13 = new PdfPCell(new Phrase("Rubros", letravalor));
            celd13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd13.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd14 = new PdfPCell(new Phrase("Total", letravalor));
            celd14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd14.HorizontalAlignment = Element.ALIGN_CENTER;

            tCabCal.AddCell(celd6);
            tCabCal.AddCell(celd7);
            tCabCal.AddCell(celd8);
            tCabCal.AddCell(celd9);
            // tCabCal.AddCell(celd10);
            tCabCal.AddCell(celd11);
            tCabCal.AddCell(celd12);
            tCabCal.AddCell(celd13);
            tCabCal.AddCell(celd14);
            Doc.Add(tCabCal);


            //********************INICIO DETALLE*****************************

            decimal v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0;
            for (int i = 0; i < grdOriginal.Rows.Count; i++)
            {

                PdfPCell celd16 = new PdfPCell(new Phrase(((Label)grdOriginal.Rows[i].FindControl("lblOrdenGRDORI")).Text, letravalor));
                celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd16.HorizontalAlignment = Element.ALIGN_CENTER;

                PdfPCell celd17 = new PdfPCell(new Phrase(Convert.ToDateTime(((Label)grdOriginal.Rows[i].FindControl("lblFechaGRDORI")).Text).ToShortDateString(), letravalor));
                celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd17.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd18 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdOriginal.Rows[i].FindControl("lblSaldoGRDORI")).Text).ToString("###,##0.00").PadLeft(6, ' '), letravalor));
                celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd18.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd19 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdOriginal.Rows[i].FindControl("lblCapitalGRDORI")).Text).ToString("###,##0.00").PadLeft(9, ' '), letravalor));
                celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd19.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd21 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdOriginal.Rows[i].FindControl("lblInteresGRDORI")).Text).ToString("###,##0.00"), letravalor));
                celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd21.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd22 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdOriginal.Rows[i].FindControl("lblPagoGRDORI")).Text).ToString("###,##0.00"), letravalor));
                celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd22.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd23 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdOriginal.Rows[i].FindControl("lblRubrosGRDORI")).Text).ToString("###,##0.00"), letravalor));
                celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd23.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd24 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdOriginal.Rows[i].FindControl("lblTotalGRDORI")).Text).ToString("###,##0.00"), letravalor));
                celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd24.HorizontalAlignment = Element.ALIGN_RIGHT;

                tDetCal.AddCell(celd16);
                tDetCal.AddCell(celd17);
                tDetCal.AddCell(celd18);
                tDetCal.AddCell(celd19);
                tDetCal.AddCell(celd21);
                tDetCal.AddCell(celd22);
                tDetCal.AddCell(celd23);
                tDetCal.AddCell(celd24);

                try
                {
                    v1 = v1 + Convert.ToDecimal(((Label)grdOriginal.Rows[i].FindControl("lblCapitalGRDORI")).Text);//CAPITAL
                    v2 = v2 + Convert.ToDecimal(((Label)grdOriginal.Rows[i].FindControl("lblInteresGRDORI")).Text);//INTERES
                    v3 = v3 + Convert.ToDecimal(((Label)grdOriginal.Rows[i].FindControl("lblPagoGRDORI")).Text);//PAGO
                    v4 = v4 + Convert.ToDecimal(((Label)grdOriginal.Rows[i].FindControl("lblRubrosGRDORI")).Text);//RUBROS
                    v5 = v5 + Convert.ToDecimal(((Label)grdOriginal.Rows[i].FindControl("lblTotalGRDORI")).Text);//TOTAL


                }
                catch { }

            }
            Doc.Add(tDetCal);
            //********************FIN DETALLE*****************************

            //**********************INICIO PIE DE PAGINA********************

            PdfPCell celd26 = new PdfPCell(new Phrase(" ", letravalorTot));
            celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd26.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd27 = new PdfPCell(new Phrase(" ", letravalorTot));
            celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd27.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd28 = new PdfPCell(new Phrase("TOTALES: ", letraestado));
            celd28.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd28.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd29 = new PdfPCell(new Phrase(Convert.ToDecimal(v1).ToString("###,##0.00").PadLeft(10, ' '), letravalorTot));
            celd29.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd29.HorizontalAlignment = Element.ALIGN_RIGHT;

            //PdfPCell celd30 = new PdfPCell(new Phrase(" ", letravalorTot));
            //celd30.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //celd30.HorizontalAlignment = Element.ALIGN_RIGHT;



            PdfPCell celd31 = new PdfPCell(new Phrase(Convert.ToDecimal(v2).ToString("###,##0.00"), letravalorTot));
            celd31.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd31.HorizontalAlignment = Element.ALIGN_RIGHT;


            PdfPCell celd32 = new PdfPCell(new Phrase(Convert.ToDecimal(v3).ToString("###,##0.00"), letravalorTot));
            celd32.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd32.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd33 = new PdfPCell(new Phrase(Convert.ToDecimal(v4).ToString("###,##0.00"), letravalorTot));
            celd33.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd33.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd34 = new PdfPCell(new Phrase(Convert.ToDecimal(v5).ToString("###,##0.00"), letravalorTot));
            celd34.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd34.HorizontalAlignment = Element.ALIGN_RIGHT;



            ttotales.AddCell(celd26);
            ttotales.AddCell(celd27);
            ttotales.AddCell(celd28);
            ttotales.AddCell(celd29);
            //ttotales.AddCell(celd30);
            ttotales.AddCell(celd31);
            ttotales.AddCell(celd32);
            ttotales.AddCell(celd33);
            ttotales.AddCell(celd34);
            Doc.Add(ttotales);


            PdfPCell celd36 = new PdfPCell(new Phrase("\n\n\n\n" + "______________________________\n\n"
                + "Por la Cooperativa\n"
                + ((objUsario)Session["usuarios"]).SNomApe, letraTabla));
            celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd36.HorizontalAlignment = Element.ALIGN_LEFT;
            celd36.Colspan = 3;

            PdfPCell celd37 = new PdfPCell(new Phrase("\n\n\n\n"
                + "\n Nota: Los Valores Calculados en esta Tabla son Generados hasta la Fecha de Impresión de este Documento", letraTabla));
            celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd37.HorizontalAlignment = Element.ALIGN_LEFT;
            celd37.Colspan = 3;

            PdfPCell celd38 = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomApe, letraTabla));
            celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd38.HorizontalAlignment = Element.ALIGN_LEFT;
            celd38.Colspan = 3;

            tpie.AddCell(celd36);
            tpie.AddCell(celd37);
            // tpie.AddCell(celd38);
            Doc.Add(tpie);

            //**********************FIN PIE DE PAGINA********************

            Doc.Close();
            string path = fic;
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                Response.TransmitFile(path);
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "Exception: GENERAR TABLA ORIGINAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: TABLA ORIGINAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void cmdImpPdfCuota_Click(object sender, EventArgs e)
    {
        try
        {
            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\CompPago_" + sIP + ".pdf";

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            //Doc.SetMargins(10.0f, 10.0f, 10.0f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();

            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.BOLDITALIC);
            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraestado = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);

            PdfPTable tcab = new PdfPTable(3);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tcab.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            //tcab.TotalWidth = page.Width - 60;                 //Le damos el tamaño de la tabla
            //tcab.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tcab.HorizontalAlignment = 0;
            float[] widthstcab = new float[] { .08f, .1f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tcab.SetWidths(widthstcab);                            //Agregamos los anchos a nuestra tabla
            tcab.SpacingBefore = 10f;
            //tfinf.SpacingAfter = 30f;

            /////**************INICIO CABECERA****************************** 

            PdfPCell celd = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, letravalorPat));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_LEFT;
            celd.Colspan = 3;
            tcab.AddCell(celd);

            PdfPCell celd1 = new PdfPCell(new Phrase("Comprobante de Pago de Credito \n", letravalorPat));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_LEFT;
            celd1.Colspan = 3;
            tcab.AddCell(celd1);


            string sC = "";
            for (int i = 0; i < grdDetalleCuotas.Rows.Count; i++)
            {
                sC += ((Label)grdDetalleCuotas.Rows[i].FindControl("lblOrdenGRDDETCUOTA")).Text + ", ";
            }

            PdfPCell celd2 = new PdfPCell(new Phrase("Pago #: " + txtNumpag.Text + "       Credito #: " + oculto.Text, letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
            celd2.Colspan = 3;
            tcab.AddCell(celd2);

            PdfPCell celd3 = new PdfPCell(new Phrase("Pago Cuota #: ", letravalor));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd3);

            PdfPCell celd4 = new PdfPCell(new Phrase(sC, letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_LEFT;
            celd4.Colspan = 2;
            tcab.AddCell(celd4);

            PdfPCell celd5 = new PdfPCell(new Phrase("Codigo de Socio: ", letravalor));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd5);

            PdfPCell celd6 = new PdfPCell(new Phrase(txtNumeroCuenta.Text, letravalor));
            celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd6.HorizontalAlignment = Element.ALIGN_LEFT;
            celd6.Colspan = 2;
            tcab.AddCell(celd6);

            PdfPCell celd7 = new PdfPCell(new Phrase("Numero de ID: ", letravalor));
            celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd7.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd7);

            PdfPCell celd8 = new PdfPCell(new Phrase(txtId.Text, letravalor));
            celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd8.HorizontalAlignment = Element.ALIGN_LEFT;
            celd8.Colspan = 2;
            tcab.AddCell(celd8);

            PdfPCell celd9 = new PdfPCell(new Phrase("Fecha de pago: ", letravalor));
            celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd9.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd9);

            PdfPCell celd10 = new PdfPCell(new Phrase(txtFechaulPag.Text, letravalor));
            celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd10.HorizontalAlignment = Element.ALIGN_LEFT;
            celd10.Colspan = 2;
            tcab.AddCell(celd10);

            PdfPCell celd11 = new PdfPCell(new Phrase("Fecha de impresion: ", letravalor));
            celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd11.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd11);

            PdfPCell celd12 = new PdfPCell(new Phrase(System.DateTime.Now.ToShortDateString(), letravalor));
            celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd12.HorizontalAlignment = Element.ALIGN_LEFT;
            celd12.Colspan = 2;
            tcab.AddCell(celd12);

            PdfPCell celd13 = new PdfPCell(new Phrase("Capital  : ", letravalor));
            celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd13.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd13);

            PdfPCell celd14 = new PdfPCell(new Phrase(txt2capi.Text, letravalor));
            celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd14.HorizontalAlignment = Element.ALIGN_LEFT;
            celd14.Colspan = 2;
            tcab.AddCell(celd14);

            PdfPCell celd15 = new PdfPCell(new Phrase("Interes  : ", letravalor));
            celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd15.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd15);

            PdfPCell celd16 = new PdfPCell(new Phrase(txt2intere.Text, letravalor));
            celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd16.HorizontalAlignment = Element.ALIGN_LEFT;
            celd16.Colspan = 2;
            tcab.AddCell(celd16);

            PdfPCell celdID = new PdfPCell(new Phrase("Interés  Distri.: ", letravalor));
            celdID.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdID.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celdID);

            PdfPCell celdID1 = new PdfPCell(new Phrase(txtInteresDistriDetTot.Text, letravalor));
            celdID1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdID1.HorizontalAlignment = Element.ALIGN_LEFT;
            celdID1.Colspan = 2;
            tcab.AddCell(celdID1);

            PdfPCell celd17 = new PdfPCell(new Phrase("Rubros   : ", letravalor));
            celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd17.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd17);

            PdfPCell celd18 = new PdfPCell(new Phrase(txt2rubro.Text, letravalor));
            celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd18.HorizontalAlignment = Element.ALIGN_LEFT;
            celd18.Colspan = 2;
            tcab.AddCell(celd18);

            /*PdfPCell celd19 = new PdfPCell(new Phrase("Interes  : ", letravalor));
            celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd19.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd19);

            PdfPCell celd20 = new PdfPCell(new Phrase(txt2intere.Text, letravalor));
            celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd20.HorizontalAlignment = Element.ALIGN_LEFT;
            celd20.Colspan = 2;
            tcab.AddCell(celd20);*/

            PdfPCell celd21 = new PdfPCell(new Phrase("Prov.Mora   :  ", letravalor));
            celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd21.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd21);

            PdfPCell celd22 = new PdfPCell(new Phrase(txtDet9.Text, letravalor));
            celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd22.HorizontalAlignment = Element.ALIGN_LEFT;
            celd22.Colspan = 2;
            tcab.AddCell(celd22);

            PdfPCell celd23 = new PdfPCell(new Phrase("Notifica  :  ", letravalor));
            celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd23.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd23);

            PdfPCell celd24 = new PdfPCell(new Phrase(txtDet7.Text, letravalor));
            celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd24.HorizontalAlignment = Element.ALIGN_LEFT;
            celd24.Colspan = 2;
            tcab.AddCell(celd24);

            PdfPCell celd25 = new PdfPCell(new Phrase("C.judicial  :  ", letravalor));
            celd25.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd25.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd25);

            PdfPCell celd26 = new PdfPCell(new Phrase(txtDet8.Text + "\n- - - - - - - - - - - - - - ", letravalor));
            celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd26.HorizontalAlignment = Element.ALIGN_LEFT;
            celd26.Colspan = 2;
            tcab.AddCell(celd26);

            PdfPCell celd27 = new PdfPCell(new Phrase("Total :  ", letravalor));
            celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd27.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd27);

            PdfPCell celd28 = new PdfPCell(new Phrase("" + (Convert.ToDouble(txt2total.Text)/* + Convert.ToDouble(txtDet9.Text)*/ + Convert.ToDouble(txtDet7.Text) + Convert.ToDouble(txtDet8.Text)), letravalor));
            celd28.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd28.HorizontalAlignment = Element.ALIGN_LEFT;
            celd28.Colspan = 2;
            tcab.AddCell(celd28);

            PdfPCell celd29 = new PdfPCell(new Phrase("\n\n\n_________________________________\n"
            + "Cajero(a)\n" + ((objUsario)Session["usuarios"]).SNomApe, letravalor));
            celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd29.HorizontalAlignment = Element.ALIGN_CENTER;
            celd29.Colspan = 3;
            tcab.AddCell(celd29);

            PdfPCell celd30 = new PdfPCell(new Phrase(lblCuotas.Text, letravalor));
            celd30.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd30.HorizontalAlignment = Element.ALIGN_LEFT;
            celd30.Colspan = 3;
            tcab.AddCell(celd30);

            PdfPCell celd31 = new PdfPCell(new Phrase("Capital Pendiente : ", letravalor));
            celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd31.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd31);

            PdfPCell celd32 = new PdfPCell(new Phrase(TextBx5.Text, letravalor));
            celd32.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd32.HorizontalAlignment = Element.ALIGN_LEFT;
            celd32.Colspan = 2;
            tcab.AddCell(celd32);

            //PdfPCell celd31a = new PdfPCell(new Phrase("Total Pendiente : ", letravalor));
            //celd31a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //celd31a.HorizontalAlignment = Element.ALIGN_LEFT;
            //tcab.AddCell(celd31a);

            //PdfPCell celd32a = new PdfPCell(new Phrase(txtTotPend.Text, letravalor));
            //celd32a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //celd32a.HorizontalAlignment = Element.ALIGN_LEFT;
            //celd32a.Colspan = 2;
            //tcab.AddCell(celd32a);

            PdfPCell celd33 = new PdfPCell(new Phrase(lblCuotaVenceFecha.Text + "\n\n", letravalor));
            celd33.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd33.HorizontalAlignment = Element.ALIGN_LEFT;
            celd33.Colspan = 3;
            tcab.AddCell(celd33);


            PdfPCell celd34 = new PdfPCell(new Phrase("~~~~~GRACIAS POR SU PAGO~~~~~", letravalor));
            celd34.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd34.HorizontalAlignment = Element.ALIGN_LEFT;
            celd34.Colspan = 3;
            tcab.AddCell(celd34);

            Doc.Add(tcab);

            Doc.Close();
            string path = fic;
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                Response.TransmitFile(path);
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "Exception: COMPROBANTE PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: COMPROBANTE PAGO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void cmdImpPdfCuotaTod_Click(object sender, EventArgs e)
    {
        try
        {
            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\CompPagoTot_" + sIP + ".pdf";

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            //Doc.SetMargins(10.0f, 10.0f, 10.0f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();

            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.BOLDITALIC);
            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraestado = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);

            PdfPTable tcab = new PdfPTable(3);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tcab.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
                                                                //  tcab.TotalWidth = page.Width - 120;                 //Le damos el tamaño de la tabla
                                                                //tcab.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tcab.HorizontalAlignment = 0;
            float[] widthstcab = new float[] { .1f, .1f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tcab.SetWidths(widthstcab);                            //Agregamos los anchos a nuestra tabla
            tcab.SpacingBefore = 10f;
            //tfinf.SpacingAfter = 30f;

            PdfPTable tCabCal = new PdfPTable(8);
            tCabCal.WidthPercentage = 100;
            tCabCal.TotalWidth = page.Width - 90;
            // tCabCal.LockedWidth = true;
            tCabCal.HorizontalAlignment = 0;
            float[] widths = new float[] { .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
            tCabCal.SetWidths(widths);

            PdfPTable tcabecera = new PdfPTable(3);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tcabecera.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tcabecera.TotalWidth = page.Width - 120;                 //Le damos el tamaño de la tabla
            tcabecera.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tcabecera.HorizontalAlignment = 0;
            float[] widthstcabecera = new float[] { .2f, .3f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tcabecera.SetWidths(widthstcabecera);                            //Agregamos los anchos a nuestra tabla
            tcabecera.SpacingBefore = 10f;


            PdfPTable tpie = new PdfPTable(3);
            tpie.WidthPercentage = 100;
            tpie.TotalWidth = page.Width - 120;
            tpie.LockedWidth = true;
            tpie.HorizontalAlignment = 0;
            float[] widthstpie = new float[] { .2f, .3f, .1f };
            tpie.SetWidths(widthstpie);
            tpie.SpacingBefore = 10f;
            //tfinf.SpacingAfter = 30f;

            PdfPTable ttotales = new PdfPTable(8);
            ttotales.WidthPercentage = 100;
            ttotales.TotalWidth = page.Width - 90;
            ttotales.HorizontalAlignment = 0;
            float[] widthsttotales = new float[] { .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
            ttotales.SetWidths(widthsttotales);
            //tDetCal.SpacingAfter = 3f;

            //s = "------------------------------------------------------------------------------------------------------------------";
            //L.Add(s);

            //s = t.igualaDer("   No.Pago", 13) + t.igualaDer("Fecha", 12) + t.igualaDer(" Total", 12) + t.igualaDer(" Capital", 11) + t.igualaDer(" Interes", 13) +
            //    t.igualaDer(" Mora", 9) + t.igualaDer("Rubros", 9) + t.igualaDer("C.Judic", 11) + t.igualaDer("Notific", 10) + "G.Cobro";
            //L.Add(s);

            //s = "------------------------------------------------------------------------------------------------------------------";
            //L.Add(s);



            /////**************INICIO CABECERA****************************** 

            //PdfPCell celd = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, letravalorPat));
            //celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //celd.HorizontalAlignment = Element.ALIGN_LEFT;
            //celd.Colspan = 3;
            //tcab.AddCell(celd);

            //PdfPCell celd1 = new PdfPCell(new Phrase("Credito #:    " + oculto.Text + "             Socio:     " + txtCliente.Text, letravalor));
            //celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //celd1.HorizontalAlignment = Element.ALIGN_LEFT;
            //celd1.Colspan = 3;
            //tcab.AddCell(celd1);



            PdfPCell celd = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, letravalorPat));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;

            PdfPCell celd1 = new PdfPCell(new Phrase("TABLA DE PAGOS \n", letravalorPat));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_CENTER;
            celd1.Colspan = 3;

            PdfPCell celd2 = new PdfPCell(new Phrase("Socio :                              "
            + txtCliente.Text + "                   Codigo Socio: " + txtNumeroCuenta.Text, letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
            celd2.Colspan = 3;

            PdfPCell celd3 = new PdfPCell(new Phrase("Número de Credito:          "
            + Label2.Text
            + "                   Tasa de Interes: " + txtTasaInteres.Text + "%", letravalor));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_LEFT;
            celd3.Colspan = 3;

            PdfPCell celd4 = new PdfPCell(new Phrase("Fecha de Otorgamiento:   "
            + lblFechaCon.Text, letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_LEFT;
            celd4.Colspan = 3;

            PdfPCell celd5 = new PdfPCell(new Phrase("Fecha de Impresión:         "
            + System.DateTime.Now.ToShortDateString() + "\n\n", letravalor));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_LEFT;
            celd5.Colspan = 3;

            tcabecera.AddCell(celd);
            tcabecera.AddCell(celd1);
            tcabecera.AddCell(celd2);
            tcabecera.AddCell(celd3);
            tcabecera.AddCell(celd4);
            tcabecera.AddCell(celd5);
            Doc.Add(tcabecera);

            //PdfPCell celd6 = new PdfPCell(new Phrase("No.Pago", letravalor));
            //celd6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //celd6.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd7 = new PdfPCell(new Phrase("Fecha", letravalor));
            celd7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd7.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd8 = new PdfPCell(new Phrase("Total", letravalor));
            celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd8.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd9 = new PdfPCell(new Phrase("Capital", letravalor));
            celd9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd9.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd10 = new PdfPCell(new Phrase("Interés", letravalor));
            celd10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd10.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd11 = new PdfPCell(new Phrase("Mora", letravalor));
            celd11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd11.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd12 = new PdfPCell(new Phrase("Rubros", letravalor));
            celd12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd12.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd13 = new PdfPCell(new Phrase("C.Judic", letravalor));
            celd13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd13.HorizontalAlignment = Element.ALIGN_CENTER;
            //PdfPCell celd14 = new PdfPCell(new Phrase("Notific", letravalor));
            //celd14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //celd14.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd15 = new PdfPCell(new Phrase("G.Cobro", letravalor));
            celd15.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd15.HorizontalAlignment = Element.ALIGN_CENTER;

            //  tCabCal.AddCell(celd6);
            tCabCal.AddCell(celd7);
            tCabCal.AddCell(celd8);
            tCabCal.AddCell(celd9);
            tCabCal.AddCell(celd10);
            tCabCal.AddCell(celd11);
            tCabCal.AddCell(celd12);
            tCabCal.AddCell(celd13);
            //  tCabCal.AddCell(celd14);
            tCabCal.AddCell(celd15);



            // Doc.Add(tcab);
            Doc.Add(tCabCal);


            //********************INICIO DETALLE*****************************




            decimal v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0;
            for (int i = 0; i < grdPagoCuotas.Rows.Count; i++)
            {

                PdfPTable tDetCal = new PdfPTable(8);
                tDetCal.WidthPercentage = 100;
                tDetCal.TotalWidth = page.Width - 90;
                //tDetCal.LockedWidth = true;
                tDetCal.HorizontalAlignment = 0;
                float[] widthstDetCal = new float[] { .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                tDetCal.SetWidths(widthstDetCal);
                tDetCal.SpacingBefore = 1f;

                PdfPCell celd17 = new PdfPCell(new Phrase(Convert.ToDateTime(((Label)grdPagoCuotas.Rows[i].FindControl("lblFechaGRDCUOTAS")).Text).ToShortDateString(), letravalor));//--
                celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd17.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetCal.AddCell(celd17);

                PdfPCell celd18 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdPagoCuotas.Rows[i].FindControl("lblValorGRDCUOTAS")).Text).ToString("###,##0.00").PadLeft(6, ' '), letravalor));
                celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd18.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetCal.AddCell(celd18);

                PdfPCell celd19 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdPagoCuotas.Rows[i].FindControl("lblCapitalGRDCUOTAS")).Text).ToString("###,##0.00").PadLeft(9, ' '), letravalor));
                celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd19.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetCal.AddCell(celd19);

                PdfPCell celd20 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdPagoCuotas.Rows[i].FindControl("lblInteresGRDCUOTAS")).Text).ToString("###,##0.00"), letravalor));
                celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd20.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetCal.AddCell(celd20);

                PdfPCell celd21 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdPagoCuotas.Rows[i].FindControl("lblMoraGRDCUOTAS")).Text).ToString("###,##0.00"), letravalor));
                celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd21.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetCal.AddCell(celd21);

                PdfPCell celd22 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdPagoCuotas.Rows[i].FindControl("lblRubrosGRDCUOTAS")).Text).ToString("###,##0.00"), letravalor));
                celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd22.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetCal.AddCell(celd22);

                PdfPCell celd24 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdPagoCuotas.Rows[i].FindControl("lblCostoJudicialesGRDCUOTAS")).Text).ToString("###,##0.00"), letravalor));
                celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd24.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetCal.AddCell(celd24);

                PdfPCell celd25 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdPagoCuotas.Rows[i].FindControl("lblGestionCobroGRDCUOTAS")).Text).ToString("###,##0.00"), letravalor));
                celd25.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd25.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetCal.AddCell(celd25);

                cargaPagosCuotas(i);
                Doc.Add(tDetCal);

                for (int j = 0; j < grdDetalleCuotas.Rows.Count; j++)
                {

                    PdfPTable tcuotas = new PdfPTable(8);
                    tcuotas.WidthPercentage = 100;
                    tcuotas.TotalWidth = page.Width - 90;
                    tcuotas.HorizontalAlignment = 0;
                    float[] widthsttcuotas = new float[] { .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                    tcuotas.SetWidths(widthsttcuotas);

                    PdfPCell celd26 = new PdfPCell(new Phrase(" Cuota: " + ((Label)grdDetalleCuotas.Rows[j].FindControl("lblOrdenGRDDETCUOTA")).Text, letravalor));
                    celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd26.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tcuotas.AddCell(celd26);

                    PdfPCell celd28 = new PdfPCell(new Phrase(" ", letravalor));
                    celd28.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd28.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tcuotas.AddCell(celd28);

                    PdfPCell celd29 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdDetalleCuotas.Rows[j].FindControl("lblCapitalGRDDETCUOTA")).Text).ToString("###,##0.00"), letravalor));
                    celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd29.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tcuotas.AddCell(celd29);

                    PdfPCell celd30 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdDetalleCuotas.Rows[j].FindControl("lblInteresGRDDETCUOTA")).Text).ToString("###,##0.00"), letravalor));
                    celd30.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd30.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tcuotas.AddCell(celd30);

                    PdfPCell celd31 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdDetalleCuotas.Rows[j].FindControl("lblMoraGRDDETCUOTA")).Text).ToString("###,##0.00"), letravalor));
                    celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd31.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tcuotas.AddCell(celd31);

                    PdfPCell celd32 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdDetalleCuotas.Rows[j].FindControl("lblRubrosGRDDETCUOTA")).Text).ToString("###,##0.00"), letravalor));
                    celd32.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd32.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tcuotas.AddCell(celd32);

                    PdfPCell celd33 = new PdfPCell(new Phrase(" ", letravalor));
                    celd33.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd33.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tcuotas.AddCell(celd33);

                    PdfPCell celd35 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdDetalleCuotas.Rows[j].FindControl("lblTotalGRDDETCUOTA")).Text).ToString("###,##0.00"), letravalor));
                    celd35.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd35.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tcuotas.AddCell(celd35);
                    Doc.Add(tcuotas);
                }




                try
                {
                    v1 = v1 + Convert.ToDecimal(((Label)grdPagoCuotas.Rows[i].FindControl("lblValorGRDCUOTAS")).Text);
                    v2 = v2 + Convert.ToDecimal(((Label)grdPagoCuotas.Rows[i].FindControl("lblCapitalGRDCUOTAS")).Text);
                    v3 = v3 + Convert.ToDecimal(((Label)grdPagoCuotas.Rows[i].FindControl("lblInteresGRDCUOTAS")).Text);
                    v4 = v4 + Convert.ToDecimal(((Label)grdPagoCuotas.Rows[i].FindControl("lblMoraGRDCUOTAS")).Text);
                    v5 = v5 + Convert.ToDecimal(((Label)grdPagoCuotas.Rows[i].FindControl("lblRubrosGRDCUOTAS")).Text);
                    v6 = v6 + Convert.ToDecimal(((Label)grdPagoCuotas.Rows[i].FindControl("lblCostoJudicialesGRDCUOTAS")).Text);
                    v7 = v7 + Convert.ToDecimal(((Label)grdPagoCuotas.Rows[i].FindControl("lblGestionCobroGRDCUOTAS")).Text);


                }
                catch { }

            }
            //********************FIN DETALLE*****************************


            //********************INICIO TOTALES *************************
            PdfPCell celd36 = new PdfPCell(new Phrase("TOTALES: ", letravalorTot));
            celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd36.HorizontalAlignment = Element.ALIGN_RIGHT;
            ttotales.AddCell(celd36);
            PdfPCell celd37 = new PdfPCell(new Phrase(Convert.ToDecimal(v1).ToString("###,##0.00"), letravalorTot));
            celd37.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd37.HorizontalAlignment = Element.ALIGN_RIGHT;
            ttotales.AddCell(celd37);
            PdfPCell celd38 = new PdfPCell(new Phrase(Convert.ToDecimal(v2).ToString("###,##0.00"), letravalorTot));
            celd38.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd38.HorizontalAlignment = Element.ALIGN_RIGHT;
            ttotales.AddCell(celd38);
            PdfPCell celd39 = new PdfPCell(new Phrase(Convert.ToDecimal(v3).ToString("###,##0.00"), letravalorTot));
            celd39.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd39.HorizontalAlignment = Element.ALIGN_RIGHT;
            ttotales.AddCell(celd39);
            PdfPCell celd40 = new PdfPCell(new Phrase(Convert.ToDecimal(v4).ToString("###,##0.00"), letravalorTot));
            celd40.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd40.HorizontalAlignment = Element.ALIGN_RIGHT;
            ttotales.AddCell(celd40);
            PdfPCell celd41 = new PdfPCell(new Phrase(Convert.ToDecimal(v5).ToString("###,##0.00"), letravalorTot));
            celd41.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd41.HorizontalAlignment = Element.ALIGN_RIGHT;
            ttotales.AddCell(celd41);
            PdfPCell celd42 = new PdfPCell(new Phrase(Convert.ToDecimal(v6).ToString("###,##0.00"), letravalorTot));
            celd42.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd42.HorizontalAlignment = Element.ALIGN_RIGHT;
            ttotales.AddCell(celd42);
            PdfPCell celd43 = new PdfPCell(new Phrase(Convert.ToDecimal(v7).ToString("###,##0.00"), letravalorTot));
            celd43.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd43.HorizontalAlignment = Element.ALIGN_RIGHT;
            ttotales.AddCell(celd43);
            Doc.Add(ttotales);
            //********************FIN TOTALES *****************************


            PdfPCell celd44 = new PdfPCell(new Phrase("\n\n\n\n" + "______________________________\n\n"
            + "Por la Cooperativa\n"
            + ((objUsario)Session["usuarios"]).SNomApe, letraTabla));
            celd44.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd44.HorizontalAlignment = Element.ALIGN_LEFT;
            celd44.Colspan = 3;

            PdfPCell celd45 = new PdfPCell(new Phrase("\n\n\n\n"
                + "\n Nota: Los Valores Calculados en esta Tabla son Generados hasta la Fecha de Impresión de este Documento.", letraTabla));
            celd45.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd45.HorizontalAlignment = Element.ALIGN_LEFT;
            celd45.Colspan = 3;

            PdfPCell celd46 = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomApe, letraTabla));
            celd46.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd46.HorizontalAlignment = Element.ALIGN_LEFT;
            celd46.Colspan = 3;

            tpie.AddCell(celd44);
            tpie.AddCell(celd45);
            // tpie.AddCell(celd38);
            Doc.Add(tpie);

            Doc.Close();
            string path = fic;
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                Response.TransmitFile(path);
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "Exception: COMPROBANTE PAGO CUOTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: COMPROBANTE PAGO CUOTA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void cmdRegisPagoPDF_Click(object sender, EventArgs e)
    {
        RegistraPago();

    }

    private void RegistraPago()
    {
        try
        {
            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\RegisPagoPDF_" + sIP + ".pdf";

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            //Doc.SetMargins(10.0f, 10.0f, 10.0f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();

            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.BOLDITALIC);
            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraestado = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);

            PdfPTable tcab = new PdfPTable(3);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tcab.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            // tcab.TotalWidth = page.Width - 60;                 //Le damos el tamaño de la tabla
            tcab.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tcab.HorizontalAlignment = 0;
            float[] widthstcab = new float[] { .2f, .2f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tcab.SetWidths(widthstcab);                            //Agregamos los anchos a nuestra tabla
            tcab.SpacingBefore = 10f;
            //tfinf.SpacingAfter = 30f;

            /////**************INICIO CABECERA****************************** 

            PdfPCell celd = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, letravalorPat));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;
            tcab.AddCell(celd);

            PdfPCell celd1 = new PdfPCell(new Phrase("Comprobante de Pago de Credito \n", letravalorPat));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_CENTER;
            celd1.Colspan = 3;
            tcab.AddCell(celd1);


            string sC = "";
            for (int i = 0; i < grdDetalleCuotas.Rows.Count; i++)
            {
                sC += ((Label)grdDetalleCuotas.Rows[i].FindControl("lblOrdenGRDDETCUOTA")).Text + ", ";
            }

            PdfPCell celd2 = new PdfPCell(new Phrase("    Pago #: " + txtNumero.Text + "        Credito #: " + oculto.Text, letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
            celd2.Colspan = 3;
            tcab.AddCell(celd2);

            PdfPCell celd3 = new PdfPCell(new Phrase("            " + TextBx2.Text, letravalor));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_LEFT;
            celd3.Colspan = 3;
            tcab.AddCell(celd3);

            PdfPCell celd4 = new PdfPCell(new Phrase("Codigo de Socio: ", letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd4);

            PdfPCell celd5 = new PdfPCell(new Phrase(txtNumeroCuenta.Text, letravalor));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_LEFT;
            celd5.Colspan = 2;
            tcab.AddCell(celd5);

            PdfPCell celd6 = new PdfPCell(new Phrase("Socio:           " + txtCliente.Text, letravalor));
            celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd6.HorizontalAlignment = Element.ALIGN_LEFT;
            celd6.Colspan = 2;
            tcab.AddCell(celd6);

            PdfPCell celd7 = new PdfPCell(new Phrase("Numero de ID: ", letravalor));
            celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd7.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd7);

            PdfPCell celd8 = new PdfPCell(new Phrase(txtId.Text, letravalor));
            celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd8.HorizontalAlignment = Element.ALIGN_LEFT;
            celd8.Colspan = 2;
            tcab.AddCell(celd8);

            PdfPCell celd9 = new PdfPCell(new Phrase("Fecha de pago: ", letravalor));
            celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd9.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd9);

            PdfPCell celd10 = new PdfPCell(new Phrase(TextBx1.Text, letravalor));
            celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd10.HorizontalAlignment = Element.ALIGN_LEFT;
            celd10.Colspan = 2;
            tcab.AddCell(celd10);

            PdfPCell celd11 = new PdfPCell(new Phrase("Fecha de impresion: ", letravalor));
            celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd11.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd11);

            PdfPCell celd12 = new PdfPCell(new Phrase(System.DateTime.Now.ToShortDateString(), letravalor));
            celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd12.HorizontalAlignment = Element.ALIGN_LEFT;
            celd12.Colspan = 2;
            tcab.AddCell(celd12);

            PdfPCell celd13 = new PdfPCell(new Phrase("Capital  : ", letravalor));
            celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd13.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd13);

            PdfPCell celd14 = new PdfPCell(new Phrase(txtDet3.Text, letravalor));
            celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd14.HorizontalAlignment = Element.ALIGN_LEFT;
            celd14.Colspan = 2;
            tcab.AddCell(celd14);

            PdfPCell celd15 = new PdfPCell(new Phrase("Interes  : ", letravalor));
            celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd15.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd15);

            PdfPCell celd16 = new PdfPCell(new Phrase(txtDet4.Text, letravalor));
            celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd16.HorizontalAlignment = Element.ALIGN_LEFT;
            celd16.Colspan = 2;
            tcab.AddCell(celd16);

            PdfPCell celd17 = new PdfPCell(new Phrase("Mora   : ", letravalor));
            celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd17.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd17);

            PdfPCell celd18 = new PdfPCell(new Phrase(txtDet5.Text, letravalor));
            celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd18.HorizontalAlignment = Element.ALIGN_LEFT;
            celd18.Colspan = 2;
            tcab.AddCell(celd18);

            PdfPCell celd19 = new PdfPCell(new Phrase("Rubros  : ", letravalor));
            celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd19.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd19);

            PdfPCell celd20 = new PdfPCell(new Phrase(txtDet6.Text, letravalor));
            celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd20.HorizontalAlignment = Element.ALIGN_LEFT;
            celd20.Colspan = 2;
            tcab.AddCell(celd20);

            PdfPCell celd21 = new PdfPCell(new Phrase("Prov.Mora   :  ", letravalor));
            celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd21.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd21);

            PdfPCell celd22 = new PdfPCell(new Phrase(txtDet9.Text, letravalor));
            celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd22.HorizontalAlignment = Element.ALIGN_LEFT;
            celd22.Colspan = 2;
            tcab.AddCell(celd22);

            PdfPCell celd23 = new PdfPCell(new Phrase("Notifica  :  ", letravalor));
            celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd23.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd23);

            PdfPCell celd24 = new PdfPCell(new Phrase(txtDet7.Text, letravalor));
            celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd24.HorizontalAlignment = Element.ALIGN_LEFT;
            celd24.Colspan = 2;
            tcab.AddCell(celd24);

            PdfPCell celd25 = new PdfPCell(new Phrase("C.judicial  :  ", letravalor));
            celd25.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd25.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd25);

            PdfPCell celd26 = new PdfPCell(new Phrase(txtDet8.Text + "\n- - - - - - - - - - - - - - ", letravalor));
            celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd26.HorizontalAlignment = Element.ALIGN_LEFT;
            celd26.Colspan = 2;
            tcab.AddCell(celd26);

            PdfPCell celd27 = new PdfPCell(new Phrase("Total :  ", letravalor));
            celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd27.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd27);

            PdfPCell celd28 = new PdfPCell(new Phrase("" + (Convert.ToDouble(txtValor.Text)), letravalor));
            celd28.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd28.HorizontalAlignment = Element.ALIGN_LEFT;
            celd28.Colspan = 2;
            tcab.AddCell(celd28);

            PdfPCell celd29 = new PdfPCell(new Phrase("\n\n\n_________________________________\n"
            + "Cajero(a)\n" + ((objUsario)Session["usuarios"]).SNomApe, letravalor));
            celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd29.HorizontalAlignment = Element.ALIGN_LEFT;
            celd29.Colspan = 3;
            tcab.AddCell(celd29);

            PdfPCell celd30 = new PdfPCell(new Phrase(lblCuotas.Text, letravalor));
            celd30.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd30.HorizontalAlignment = Element.ALIGN_LEFT;
            celd30.Colspan = 3;
            tcab.AddCell(celd30);

            PdfPCell celd31 = new PdfPCell(new Phrase("Capital pendiente : ", letravalor));
            celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd31.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd31);

            PdfPCell celd32 = new PdfPCell(new Phrase(TextBx5.Text, letravalor));
            celd32.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd32.HorizontalAlignment = Element.ALIGN_LEFT;
            celd32.Colspan = 2;
            tcab.AddCell(celd32);

            PdfPCell celd33 = new PdfPCell(new Phrase(lblCuotaVenceFecha.Text + "\n\n", letravalor));
            celd33.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd33.HorizontalAlignment = Element.ALIGN_LEFT;
            celd33.Colspan = 3;
            tcab.AddCell(celd33);


            PdfPCell celd34 = new PdfPCell(new Phrase("~~~~~GRACIAS POR SU PAGO~~~~~", letravalor));
            celd34.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd34.HorizontalAlignment = Element.ALIGN_LEFT;
            celd34.Colspan = 3;
            tcab.AddCell(celd34);

            Doc.Add(tcab);

            Doc.Close();
            string path = fic;
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                Response.TransmitFile(path);
            }

            Button1_Click(null, null);

            limpia();

        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "Exception: COMPROBANTE REGISTRAR PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: COMPROBANTE REGISTRAR PAGO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    protected void cmdVerPagosRealizados_Click(object sender, EventArgs e)
    {

    }

    protected void btnImprimeTabOriginalEmergencia_Click(object sender, EventArgs e)
    {
        try
        {
            //chkWord.Checked = false;//manda direccto a matricial

            string sNomUsu = "";
            string sCuantosCred = "";
            string sPeriod = "";
            string sCuenta = "";
            string sCapitali = "";


            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            clsTexto t = new clsTexto();

            string s;
            List<string> L = new List<string>();

            string ESC = "0x1B"; //ESC byte in hex notation

            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);

            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);

            s = ("");
            L.Add(s);

            s = (objUse.SNomEmp);
            L.Add(s);


            s = ("TABLA DE AMORTIZACIÓN ORIGINAL");
            L.Add(s);

            s = ("Socio : " + txtCliente.Text + "               Código Socio: " + txtNumeroCuenta.Text);
            L.Add(s);

            s = ("Número de Credito : " + t.igualaDer(Label2.Text, 12) + "   Tasa de Interes : " + txtTasaInteres.Text + "%");
            L.Add(s);

            s = ("Fecha de Otorgamiento : " + lblFechaCon.Text);
            L.Add(s);

            s = ("Fecha de Impresión : " + System.DateTime.Now.ToShortDateString());// +   "      Producto: " + cmbProducto.SelectedItem.ToString());

            L.Add(s);
            s = ("");
            L.Add(s);

            s = ("----------------------------------------------------------------------------------------------------------------------");
            L.Add(s);
            s = ("  Orden     F.Pago          Saldo        Capital    Días    Interés       Int.Dist.       Int.x.Pagar       Pago      Rubros     Total");
            L.Add(s);
            s = ("----------------------------------------------------------------------------------------------------------------------");
            L.Add(s);

            decimal v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0;

            for (int i = 0; i < grdTabalOriginalEmergencia.Rows.Count; i++)
            {

                s = "   " + t.igualaDer(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblOrdenGRDTABORIEMER")).Text, 8) + //ORDEN
                   t.igualaDer(Convert.ToDateTime(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblFechaGRDTABORIEMER")).Text).ToShortDateString(), 16) +//FECHA
                   t.igualaDer(Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblSaldoGRDTABORIEMER")).Text).ToString("###,##0.00").PadLeft(8, ' '), 13) + //SALDO
                   t.igualaDer(Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblCapitalGRDTABORIEMER")).Text).ToString("###,##0.00").PadLeft(8, ' '), 7) +//CAPITAL
                   t.igualaDer(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblDiasGRDTABORIEMER")).Text.PadLeft(8, ' '), 11) +//DIAS
                   t.igualaDer(Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblInteresGRDTABORIEMER")).Text).ToString("###,##0.00").PadLeft(8, ' '), 13) +//INTERES

                   t.igualaDer(Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblInteresDistriGRDTABORIEMER")).Text).ToString("###,##0.00").PadLeft(8, ' '), 10) + //INT_DISTRIBUYE
                   t.igualaDer(Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblIntPorPagarGRDTABORIEMER")).Text).ToString("###,##0.00").PadLeft(8, ' '), 12) + //INTERES_X_PAGAR 

                   t.igualaDer(Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblPagoGRDTABORIEMER")).Text).ToString("###,##0.00").PadLeft(8, ' '), 10) + //PAGO
                   t.igualaDer(Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblRubrosGRDTABORIEMER")).Text).ToString("###,##0.00").PadLeft(8, ' '), 12) +//RUBROS
                   t.igualaDer(Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblTotalGRDTABORIEMER")).Text).ToString("###,##0.00").PadLeft(8, ' '), 12);//TOTAL
                L.Add(s);
                try
                {
                    v1 = v1 + Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblCapitalGRDTABORIEMER")).Text);//CAPITAL
                    v2 = v2 + Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblInteresGRDTABORIEMER")).Text);//INTERES
                    v3 = v3 + Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblPagoGRDTABORIEMER")).Text);//PAGO
                    v4 = v4 + Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblRubrosGRDTABORIEMER")).Text);//RUBROS
                    v5 = v5 + Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblTotalGRDTABORIEMER")).Text);//TOTAL

                }
                catch { }


            }

            s = "----------------------------------------------------------------------------------------------------------------------";
            L.Add(s);
            s = ("");
            L.Add(s);
            s = t.igualaDer(" ", 39) + t.igualaDer(v1.ToString("###,##0.00").PadLeft(8, ' '), 19) + t.igualaDer(v2.ToString("###,##0.00").PadLeft(8, ' '), 13) + t.igualaDer(v3.ToString("###,##0.00").PadLeft(8, ' '), 10) + t.igualaDer(v4.ToString("###,##0.00").PadLeft(8, ' '), 12) + v5.ToString("###,##0.00").PadLeft(8, ' ');
            L.Add(s);

            s = ("");
            L.Add(s);
            s = ("");
            L.Add(s);
            s = ("");
            L.Add(s);
            s = ("");
            L.Add(s);
            s = ("              -------------------------------------");
            L.Add(s);
            s = ("                     Por la Cooperativa");
            L.Add(s);
            s = ("                     " + ((objUsario)Session["usuarios"]).SNomApe);
            L.Add(s);
            s = ("");
            L.Add(s);
            s = ("");
            L.Add(s);
            s = ("Nota: Los Valores Calculados en esta Tabla son Generados hasta la Fecha de Impresión de este Documento");
            L.Add(s);



            t.cierra();

            //s = @"" + chr(27) + @"" + chr(105);//corta en TMU
            //L.Add(s);
            //s = @"" + chr(27) + @"" + chr(64);
            //L.Add(s);
            //s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
            //L.Add(s);

            //agregarTexto(t.L);
            agregarTexto(L);

        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "Exception: TABLA ORIGINAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: TABLA ORIGINAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnImprimeTabOriEmergenciaPDF_Click(object sender, EventArgs e)
    {
        try
        {
            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\TabOrig_" + sIP + ".pdf";

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            //Doc.SetMargins(10.0f, 10.0f, 10.0f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();

            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.BOLDITALIC);
            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraestado = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);

            PdfPTable tcab = new PdfPTable(3);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tcab.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tcab.TotalWidth = page.Width - 120;                 //Le damos el tamaño de la tabla
            tcab.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tcab.HorizontalAlignment = 0;
            float[] widthstcab = new float[] { .2f, .3f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tcab.SetWidths(widthstcab);                            //Agregamos los anchos a nuestra tabla
            tcab.SpacingBefore = 10f;
            //tfinf.SpacingAfter = 30f;

            PdfPTable tCabCal = new PdfPTable(10);
            tCabCal.WidthPercentage = 100;
            tCabCal.TotalWidth = page.Width - 90;
            tCabCal.LockedWidth = true;
            tCabCal.HorizontalAlignment = 0;
            float[] widths = new float[] { .1f, .1f, .12f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
            tCabCal.SetWidths(widths);

            PdfPTable tDetCal = new PdfPTable(10);
            tDetCal.WidthPercentage = 100;
            tDetCal.TotalWidth = page.Width - 90;
            tDetCal.LockedWidth = true;
            tDetCal.HorizontalAlignment = 0;
            float[] widthstDetCal = new float[] { .1f, .1f, .1f, .08f, .1f, .1f, .1f, .1f, .1f, .1f };
            tDetCal.SetWidths(widthstDetCal);
            tDetCal.SpacingBefore = 1f;

            PdfPTable ttotales = new PdfPTable(10);
            ttotales.WidthPercentage = 100;
            ttotales.TotalWidth = page.Width - 90;
            ttotales.LockedWidth = true;
            ttotales.HorizontalAlignment = 0;
            float[] widthsttotales = new float[] { .1f, .1f, .1f, .09f, .1f, .1f, .1f, .1f, .1f, .1f };
            ttotales.SetWidths(widthsttotales);
            tDetCal.SpacingAfter = 3f;

            PdfPTable tpie = new PdfPTable(3);
            tpie.WidthPercentage = 100;
            tpie.TotalWidth = page.Width - 120;
            tpie.LockedWidth = true;
            tpie.HorizontalAlignment = 0;
            float[] widthstpie = new float[] { .2f, .3f, .1f };
            tpie.SetWidths(widthstpie);
            tpie.SpacingBefore = 10f;
            //tfinf.SpacingAfter = 30f;

            /////**************INICIO CABECERA******************************

            PdfPCell celd = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, letravalorPat));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;

            PdfPCell celd1 = new PdfPCell(new Phrase("TABLA DE AMORTIZACIÓN ORIGINAL \n", letravalorPat));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_CENTER;
            celd1.Colspan = 3;

            PdfPCell celd2 = new PdfPCell(new Phrase("Socio :                              "
            + txtCliente.Text + "                   Codigo Socio: " + txtNumeroCuenta.Text, letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
            celd2.Colspan = 3;

            PdfPCell celd3 = new PdfPCell(new Phrase("Número de Credito:          "
            + Label2.Text
            + "                   Tasa de Interes: " + txtTasaInteres.Text + "%", letravalor));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_LEFT;
            celd3.Colspan = 3;

            PdfPCell celd4 = new PdfPCell(new Phrase("Fecha de Otorgamiento:   "
            + lblFechaCon.Text, letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_LEFT;
            celd4.Colspan = 3;

            PdfPCell celd5 = new PdfPCell(new Phrase("Fecha de Impresión:         "
            + System.DateTime.Now.ToShortDateString() + "\n\n", letravalor));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_LEFT;
            celd5.Colspan = 3;

            tcab.AddCell(celd);
            tcab.AddCell(celd1);
            tcab.AddCell(celd2);
            tcab.AddCell(celd3);
            tcab.AddCell(celd4);
            tcab.AddCell(celd5);
            Doc.Add(tcab);


            PdfPCell celd6 = new PdfPCell(new Phrase("Orden", letravalor));
            celd6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd6.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd7 = new PdfPCell(new Phrase("F.Pago", letravalor));
            celd7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd7.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd8 = new PdfPCell(new Phrase("Saldo", letravalor));
            celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd8.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd9 = new PdfPCell(new Phrase("Capital", letravalor));
            celd9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd9.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd11 = new PdfPCell(new Phrase("Interés", letravalor));
            celd11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd11.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celdIntDis = new PdfPCell(new Phrase("Interés Dist.", letravalor));
            celdIntDis.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celdIntDis.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celdIntPorPagar = new PdfPCell(new Phrase("Interés por Pagar", letravalor));
            celdIntPorPagar.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celdIntPorPagar.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd12 = new PdfPCell(new Phrase("Pago", letravalor));
            celd12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd12.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd13 = new PdfPCell(new Phrase("Rubros", letravalor));
            celd13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd13.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd14 = new PdfPCell(new Phrase("Total", letravalor));
            celd14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd14.HorizontalAlignment = Element.ALIGN_CENTER;

            tCabCal.AddCell(celd6);
            tCabCal.AddCell(celd7);
            tCabCal.AddCell(celd8);
            tCabCal.AddCell(celd9);
            tCabCal.AddCell(celd11);

            tCabCal.AddCell(celdIntDis);
            tCabCal.AddCell(celdIntPorPagar);

            tCabCal.AddCell(celd12);
            tCabCal.AddCell(celd13);
            tCabCal.AddCell(celd14);
            Doc.Add(tCabCal);


            //********************INICIO DETALLE*****************************

            decimal v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0;
            for (int i = 0; i < grdTabalOriginalEmergencia.Rows.Count; i++)
            {

                PdfPCell celd16 = new PdfPCell(new Phrase(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblOrdenGRDTABORIEMER")).Text, letravalor));//--ORDEN
                celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd16.HorizontalAlignment = Element.ALIGN_CENTER;

                PdfPCell celd17 = new PdfPCell(new Phrase(Convert.ToDateTime(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblFechaGRDTABORIEMER")).Text).ToShortDateString(), letravalor));//--FECHA
                celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd17.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd18 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblSaldoGRDTABORIEMER")).Text).ToString("###,##0.00").PadLeft(6, ' '), letravalor));//--SALDO
                celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd18.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd19 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblCapitalGRDTABORIEMER")).Text).ToString("###,##0.00").PadLeft(9, ' '), letravalor));//--CAPITAL
                celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd19.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd21 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblInteresGRDTABORIEMER")).Text).ToString("###,##0.00"), letravalor));//--INTERES_CALCULA
                celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd21.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celdIntD = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblInteresDistriGRDTABORIEMER")).Text).ToString("###,##0.00"), letravalor));//--INTERES_DISTRIBUYE
                celdIntD.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdIntD.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celdIntPag = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblIntPorPagarGRDTABORIEMER")).Text).ToString("###,##0.00"), letravalor));//--INTERE_X_PAGAR
                celdIntPag.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdIntPag.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd22 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblPagoGRDTABORIEMER")).Text).ToString("###,##0.00"), letravalor));//--PAGO
                celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd22.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd23 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblRubrosGRDTABORIEMER")).Text).ToString("###,##0.00"), letravalor));//--RUBROS
                celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd23.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd24 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblTotalGRDTABORIEMER")).Text).ToString("###,##0.00"), letravalor));//--TOTAL
                celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd24.HorizontalAlignment = Element.ALIGN_RIGHT;

                tDetCal.AddCell(celd16);
                tDetCal.AddCell(celd17);
                tDetCal.AddCell(celd18);
                tDetCal.AddCell(celd19);
                tDetCal.AddCell(celd21);
                tDetCal.AddCell(celdIntD);
                tDetCal.AddCell(celdIntPag);
                tDetCal.AddCell(celd22);
                tDetCal.AddCell(celd23);
                tDetCal.AddCell(celd24);

                try
                {
                    v1 = v1 + Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblCapitalGRDTABORIEMER")).Text);//CAPITAL
                    v2 = v2 + Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblInteresGRDTABORIEMER")).Text);//INTERES
                    v3 = v3 + Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblPagoGRDTABORIEMER")).Text);//PAGO
                    v4 = v4 + Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblRubrosGRDTABORIEMER")).Text);//RUBROS
                    v5 = v5 + Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblTotalGRDTABORIEMER")).Text);//TOTAL


                }
                catch { }

            }
            Doc.Add(tDetCal);
            //********************FIN DETALLE*****************************

            //**********************INICIO PIE DE PAGINA********************

            PdfPCell celd26 = new PdfPCell(new Phrase(" ", letravalorTot));
            celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd26.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd27 = new PdfPCell(new Phrase(" ", letravalorTot));
            celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd27.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd28 = new PdfPCell(new Phrase("TOTALES: ", letraestado));
            celd28.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd28.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd29 = new PdfPCell(new Phrase(Convert.ToDecimal(v1).ToString("###,##0.00").PadLeft(10, ' '), letravalorTot));
            celd29.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd29.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd30 = new PdfPCell(new Phrase(" ", letravalorTot));
            celd30.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd30.HorizontalAlignment = Element.ALIGN_RIGHT;



            PdfPCell celd31 = new PdfPCell(new Phrase(Convert.ToDecimal(v2).ToString("###,##0.00"), letravalorTot));
            celd31.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd31.HorizontalAlignment = Element.ALIGN_RIGHT;


            PdfPCell celdIntd = new PdfPCell(new Phrase(" ", letravalorTot));
            celdIntd.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celdIntd.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celdIntPP = new PdfPCell(new Phrase(" ", letravalorTot));
            celdIntPP.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celdIntPP.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd32 = new PdfPCell(new Phrase(Convert.ToDecimal(v3).ToString("###,##0.00"), letravalorTot));
            celd32.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd32.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd33 = new PdfPCell(new Phrase(Convert.ToDecimal(v4).ToString("###,##0.00"), letravalorTot));
            celd33.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd33.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd34 = new PdfPCell(new Phrase(Convert.ToDecimal(v5).ToString("###,##0.00"), letravalorTot));
            celd34.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd34.HorizontalAlignment = Element.ALIGN_RIGHT;



            ttotales.AddCell(celd26);
            ttotales.AddCell(celd27);
            ttotales.AddCell(celd28);
            ttotales.AddCell(celd29);
            ttotales.AddCell(celd31);

            ttotales.AddCell(celdIntd);
            ttotales.AddCell(celdIntPP);

            ttotales.AddCell(celd32);
            ttotales.AddCell(celd33);
            ttotales.AddCell(celd34);
            Doc.Add(ttotales);


            PdfPCell celd36 = new PdfPCell(new Phrase("\n\n\n\n" + "______________________________\n\n"
                + "Por la Cooperativa\n"
                + ((objUsario)Session["usuarios"]).SNomApe, letraTabla));
            celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd36.HorizontalAlignment = Element.ALIGN_LEFT;
            celd36.Colspan = 3;

            PdfPCell celd37 = new PdfPCell(new Phrase("\n\n\n\n"
                + "\n Nota: Los Valores Calculados en esta Tabla son Generados hasta la Fecha de Impresión de este Documento", letraTabla));
            celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd37.HorizontalAlignment = Element.ALIGN_LEFT;
            celd37.Colspan = 3;

            PdfPCell celd38 = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomApe, letraTabla));
            celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd38.HorizontalAlignment = Element.ALIGN_LEFT;
            celd38.Colspan = 3;

            tpie.AddCell(celd36);
            tpie.AddCell(celd37);
            // tpie.AddCell(celd38);
            Doc.Add(tpie);

            //**********************FIN PIE DE PAGINA********************

            Doc.Close();
            string path = fic;
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                Response.TransmitFile(path);
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "Exception: TABLA ORIGINAL PDF", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: TABLA ORIGINAL PDF");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdCreditos_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            String sObservaciones = e.Row.Cells[14].Text.Trim();
            if (sObservaciones.Length != 0)
                e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#ff9933");
        }
    }

    #region PAGO DE CREDITO
    private void listaCuotasCreditos(string sCodigoSocio,out string sMensajeError, out string sEtiqueta)
    {
        DataTable dt = new DataTable("CUOTAS");

        dt.Columns.Add("ordencal");
        dt.Columns.Add("numero_credito");
        dt.Columns.Add("total");

        string sPv_Error, sNumeroCredito;
        decimal sSumaTotal = 0;
        sEtiqueta = "";
        sMensajeError = "";


        try
        {
            DataSet ds = (new clsPagosCredito((objGeneral)Session["servidor"])).listaCuotasPendientes(sCodigoSocio,((objUsario)Session["usuarios"]).SCodigoEmp,out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        sNumeroCredito = ds.Tables[0].Rows[0]["numero_credito"].ToString();

                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            if (sNumeroCredito == ds.Tables[0].Rows[i]["numero_credito"].ToString())
                            {
                                DataRow dw = dt.NewRow();

                                dw["ordencal"] = ds.Tables[0].Rows[i]["ordencal"].ToString();
                                dw["numero_credito"] = ds.Tables[0].Rows[i]["numero_credito"].ToString();
                                dw["total"] = ds.Tables[0].Rows[i]["total"].ToString();

                                dt.Rows.Add(dw);

                                sSumaTotal += Convert.ToDecimal(ds.Tables[0].Rows[i]["total"].ToString());

                                if (ds.Tables[0].Rows.Count - 1 == i)
                                {
                                    DataRow dw1 = dt.NewRow();

                                    dw1["ordencal"] = "";
                                    dw1["numero_credito"] = "<b>TOTAL==>></b>";
                                    dw1["total"] = "<b>" + sSumaTotal + "</b>";

                                    dt.Rows.Add(dw1);

                                    sNumeroCredito = ds.Tables[0].Rows[i]["numero_credito"].ToString();
                                    sSumaTotal = 0;
                                }
                            }
                            else
                            {
                                DataRow dw = dt.NewRow();

                                dw["ordencal"] = "";
                                dw["numero_credito"] = "<b>TOTAL==>></b>";
                                dw["total"] = "<b>" + sSumaTotal + "</b>";

                                dt.Rows.Add(dw);

                                sNumeroCredito = ds.Tables[0].Rows[i]["numero_credito"].ToString();
                                sSumaTotal = 0;
                                i--;
                            }
                        }

                        grdCuotasVencidas.DataSource = dt;
                        grdCuotasVencidas.DataBind();

                        if (ds.Tables[0].Rows.Count == 1)
                            lblNumCuotasVencidas.Text = ds.Tables[0].Rows.Count.ToString() + " Cuota Vencida";
                        else
                            lblNumCuotasVencidas.Text = ds.Tables[0].Rows.Count.ToString() + " Cuotas Vencidas";
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD: LISTA CUOTAS VENCIDAS";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR: LISTA CUOTAS VENCIDAS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTA CUOTAS VENCIDAS";
            sMensajeError = "" + ex;
        }
    }
    #endregion

    #region PRECANCELACION DE CREDITO
    protected void cmdRPagoTotal_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        if (lblNumeroCreditoSoli.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que seleccionar un crédito.");
            return;
        }

        lblTipoPago.Text = null;
        lblTipoPago.Text = "2";

        lblAccion.Text = "GRABAR";

        txtObsPrecancelacion.Text = "";
        lblMensajePrecancelaciones.Text = "";
        divDatosInstituciones.Visible = false;
        ddlTipInsFinan.Enabled = false;
        txtValorInstitucion.Enabled = false;
        txtNomBusInsFinanciera.Enabled = false;
        btnBuscar.Enabled = false;

        txtNomBusInsFinanciera.Text = null;
        txtValorInstitucion.Text = null;

        grdBusquedaInsituciones.DataSource = null;
        grdBusquedaInsituciones.DataBind();

        CargarTiposInstituciones();

        ListaConceptos();

        recuperaSolicitud(lblNumeroCreditoSoli.Text, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

        ModalPopupExtender6.Show();

        //SINOMessageBox3.ShowMessage("¿Está seguro de registrar este pago Total?");
    }

    void ListaConceptos()
    {
        try
        {
            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).ListaConceptos(out sError);
            if (sError.Length == 0)
            {
                ddlConceptoPrecancelacion.DataTextField = "CONCEPTO";
                ddlConceptoPrecancelacion.DataValueField = "CODIGO";

                ddlConceptoPrecancelacion.DataSource = dt.Tables[0];
                ddlConceptoPrecancelacion.DataBind();

                ddlConceptoPrecancelacion_SelectedIndexChanged(1, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "ERROR : LISTA CONCEPTOS", "" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA CONCEPTOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "EXCEPTION: LISTA CONCEPTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA CONCEPTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void CargarTiposInstituciones()
    {
        string sPVError;

        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsSPI(objGen)).ListarTiposInstitucionesSPI1(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlTipInsFinan.DataValueField = "CODIGO";
                    ddlTipInsFinan.DataTextField = "DESCRIPCION";
                    ddlTipInsFinan.DataSource = dt.Tables[0];
                    ddlTipInsFinan.DataBind();

                    txtCodTipInsFinan.Text = ddlTipInsFinan.SelectedValue;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPVError);
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR TIPOS INSTITUCIONES SPI1");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR TIPOS INSTITUCIONES SPI1");
        }

    }

    private void cargaSubconceptos(string sCodigo, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = (new clsPagosCredito(objGen)).listaSubConceptos(sCodigo,out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlSubConceptos.DataValueField = "CODIGO_SUBCONCE_PRE";
                    ddlSubConceptos.DataTextField = "DESCRIPCION";
                    ddlSubConceptos.DataSource = ds.Tables[0];
                    ddlSubConceptos.DataBind();

                    ddlSubConceptos_SelectedIndexChanged(1, null);

                    if (ds.Tables[0].Rows.Count == 0)
                        divSubConceptos.Visible = false;
                    else
                        divSubConceptos.Visible = true;
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD: LISTA SUBCONCEPTOS";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR: LISTA SUBCONCEPTOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception: LISTA SUBCONCEPTOS";
            sMensajeError = "" + ex;
        }

    }

    private void recuperaSolicitud(string sNumeroCredito, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            ddlConceptoPrecancelacion.Enabled = true;
            ddlSubConceptos.Enabled = true;
            ddlTipInsFinan.Enabled = true;
            txtValorInstitucion.Enabled = true;
            btnBuscar.Visible = true;
            grdBusquedaInsituciones.Enabled = true;
            btnRegistrarPago.Visible = true;

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = (new clsPagosCredito(objGen)).datosSolicitudPrecancela(sNumeroCredito, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count == 0)
                        return;

                    lblNumeroSolicitud.Text = ds.Tables[0].Rows[0]["codigo_soli_precancela"].ToString();
                    ddlConceptoPrecancelacion.SelectedValue = ds.Tables[0].Rows[0]["cod_concep_precancela"].ToString();
                    ddlConceptoPrecancelacion_SelectedIndexChanged(2, null);

                    if (divSubConceptos.Visible == true)
                    {
                        ddlSubConceptos.SelectedValue = ds.Tables[0].Rows[0]["codigo_subconce_pre"].ToString();
                        ddlSubConceptos_SelectedIndexChanged(2, null);
                    }

                    txtObsPrecancelacion.Text = ds.Tables[0].Rows[0]["OBSERVACIONES"].ToString();

                    if (ddlConceptoPrecancelacion.SelectedValue == "1")
                    {
                        ddlTipInsFinan.SelectedValue = ds.Tables[1].Rows[0]["codigo"].ToString();
                        txtCodTipInsFinan.Text = ddlTipInsFinan.SelectedValue;
                        txtValorInstitucion.Text = ds.Tables[1].Rows[0]["monto_cancelar"].ToString();

                        grdBusquedaInsituciones.DataSource = ds.Tables[1];
                        grdBusquedaInsituciones.DataBind();

                        lblCuentaCorrienteIns.Text = ((Label)grdBusquedaInsituciones.Rows[0].FindControl("lblCtaCorrienteGRDINS")).Text;
                    }

                    if (ds.Tables[0].Rows[0]["estado"].ToString() == "P")
                        lblEstado.Text = "PENDIENTE";

                    if (ds.Tables[0].Rows[0]["estado"].ToString() == "A")
                        lblEstado.Text = "AUTORIZADO";

                    if (ds.Tables[0].Rows[0]["estado"].ToString() == "N")
                        lblEstado.Text = "NEGADO";


                    if (ds.Tables[0].Rows[0]["estado"].ToString() != "P")
                    {
                        txtObsPrecancelacion.Text = ds.Tables[0].Rows[0]["observaciones_act"].ToString();
                        ddlConceptoPrecancelacion.Enabled = false;
                        ddlSubConceptos.Enabled = false;
                        ddlTipInsFinan.Enabled = false;
                        txtValorInstitucion.Enabled = false;
                        btnBuscar.Visible = false;
                        grdBusquedaInsituciones.Enabled = false;
                        btnRegistrarPago.Visible = false;
                        txtObsPrecancelacion.Enabled = false;
                    }

                    lblAccion.Text = "ACTUALIZAR";
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD: RECUPERA SOLICITUD";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR: RECUPERA SOLICITUD";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception: RECUPERA SOLICITUD";
            sMensajeError = "" + ex;
        }
    }

    protected void ddlConceptoPrecancelacion_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        txtCodCeptoPrecancelacion.Text = ddlConceptoPrecancelacion.SelectedValue;

        divDatosInstituciones.Visible = false;
        if (ddlConceptoPrecancelacion.SelectedValue == "1")
        {
            ddlTipInsFinan.Enabled = true;
            txtValorInstitucion.Enabled = true;
            txtNomBusInsFinanciera.Enabled = true;
            btnBuscar.Enabled = true;
            divDatosInstituciones.Visible = true;
        }

        cargaSubconceptos(ddlConceptoPrecancelacion.SelectedValue, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

        if (sender.ToString() != "1")
        {
            if (IsPostBack)
                ModalPopupExtender6.Show();
        }
    }

    protected void ddlTipInsFinan_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodTipInsFinan.Text = ddlTipInsFinan.SelectedValue;
        ModalPopupExtender6.Show();
    }

    protected void ddlSubConceptos_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoSubconceptos.Text = ddlSubConceptos.SelectedValue;

        if (sender.ToString() != "1")
            ModalPopupExtender6.Show();
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sPVError;

        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsSPI(objGen)).BuscaInstitucionesSPI1(txtCodTipInsFinan.Text, txtNomBusInsFinanciera.Text, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdBusquedaInsituciones.DataSource = dt.Tables[0];
                    grdBusquedaInsituciones.DataBind();

                    ModalPopupExtender6.Show();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPVError);
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : BUSCA INSTITUCIONES SPI1");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : BUSCAR INSTITUCIONES SPI1");
        }
    }

    protected void grdBusquedaInsituciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdBusquedaInsituciones.Rows.Count; i++)
                    grdBusquedaInsituciones.Rows[i].BackColor = System.Drawing.Color.White;

                lblMensajeInstituciones.Text = "";
                lblMensajeInstituciones.ForeColor = System.Drawing.Color.Black;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());


                grdBusquedaInsituciones.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                lblCuentaCorrienteIns.Text = ((Label)grdBusquedaInsituciones.Rows[sNUMROW].FindControl("lblCtaCorrienteGRDINS")).Text;
                ModalPopupExtender6.Show();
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

                lblMensajeInstituciones.ForeColor = System.Drawing.Color.DarkRed;
                ModalPopupExtender6.Show();
                lblMensajeInstituciones.Text = "Exception : AGREGAR INFORMCIÓN. Ha ocurrido un error al momento de agregar la información." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea;
            }
        }
    }

    protected void btnRegistrarPago_Click(object sender, EventArgs e)
    {
        /*if (lblTipoPago.Text == "1")
            omb_SI2ButtonPressed(null, null);
        else
            omb_SI3ButtonPressed(null, null);*/
        string sPV_Error, sOutPutCodigoSolicitud, sCodigoSubconcepto;

        try
        {
            //----
            DataTable dt = new DataTable();

            dt.Columns.Add("codigo");
            dt.Columns.Add("cta_corriente");
            dt.Columns.Add("monto_cancelar");

            if (ddlConceptoPrecancelacion.SelectedValue == "1")
            {
                if (ddlTipInsFinan.SelectedValue.Length == 0 || lblCuentaCorrienteIns.Text.Length == 0)
                {
                    lblMensajePrecancelaciones.Text = "Tiene que completar la información.";
                    ModalPopupExtender6.Show();
                    return;
                }

                DataRow dw = dt.NewRow();

                dw["codigo"] = ddlTipInsFinan.SelectedValue;
                dw["cta_corriente"] = lblCuentaCorrienteIns.Text;
                dw["monto_cancelar"] = "0";

                dt.Rows.Add(dw);
            }

            if (divSubConceptos.Visible == true)
                sCodigoSubconcepto = ddlSubConceptos.SelectedValue;
            else
                sCodigoSubconcepto = "-1";

            //----

                //----
            if ((new clsPagosCredito((objGeneral)Session["servidor"])).guardarSolicitudPrecancela(lblAccion.Text, lblNumeroCreditoSoli.Text, ddlConceptoPrecancelacion.SelectedValue, sCodigoSubconcepto,
                                                                       txtObsPrecancelacion.Text, "P", ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                       ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                       lblNumeroSolicitud.Text, "P", dt, out sOutPutCodigoSolicitud, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {                    
                    lblAccion.Text = "ACTUALIZAR";
                    lblNumeroSolicitud.Text = sOutPutCodigoSolicitud;
                    lblEstado.Text = "PENDIENTE";
                    lblMensajePrecancelaciones.Text = "La solicitud se guardo exitosamente.";
                    ModalPopupExtender6.Show();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "MENSAJE_BD: GUARDAR SOLICITUD", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        lblMensajePrecancelaciones.Text = sMensajeAUDI;
                        ModalPopupExtender6.Show();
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "ERROR: GUARDAR SOLICITUD", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensajePrecancelaciones.Text = sMensajeAUDI;
                    ModalPopupExtender6.Show();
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "Exception: GUARDAR SOLICITUD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajePrecancelaciones.Text = sMensajeAUDI;
                ModalPopupExtender6.Show();
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void envioCorreo(string sNumeroCredito)
    {
        string sMensajeError, sEtiqueta;

        try
        {
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select cp.* from ACT_PARAMETROS cp WHERE cp.PAR_MODULO='PRE' AND cp.PAR_CODIGO='PRECAN' AND cp.CODIGO_EMPRESA=1", out sError));
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "ERROR: DATOS CORREO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: DATOS CORREO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            string sCuerpo = "Estimado(a) le notificamos que tiene el crédito" + sNumeroCredito + " en la bandeja de precancelaciones para su revision ";

            (new clsValidacion()).envioCorreo((objGeneral)Session["servidor"], "8", sCuerpo, "", ds.Tables[0].Rows[0]["par_texto"].ToString(), "CREA LTDA.", "true", "", out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "EXCEPTION: ENVIO CORREO", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: ENVIO CORREO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    #endregion

    protected void grdAnticipoCapital_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        grdAnticipoCapDetalle.DataSource = null;
        grdAnticipoCapDetalle.DataBind();
        //tDetallePago.Visible = false;

        if (e.CommandName == "seleccPG")
        {
            for (int i = 0; i < grdAnticipoCapital.Rows.Count; i++)
                grdAnticipoCapital.Rows[i].BackColor = System.Drawing.Color.White;

            int rowNum = int.Parse(e.CommandArgument.ToString());
            txtNumpagAntCap.Text = ((Label)grdAnticipoCapital.Rows[rowNum].FindControl("lblNumeroPagoGRDCUOTAS")).Text;
            cargaPagosCuotasAnticipoCapital(rowNum);

            //txtFechaulPag.Text = ((Label)grdAnticipoCapital.Rows[rowNum].FindControl("lblFechaGRDCUOTAS")).Text;

            grdAnticipoCapital.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
        }
    }

    private void cargaPagosCuotasAnticipoCapital(int rowNum)
    {//carga detalles de pagos aquí
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            DataSet dt3 = (new clsAnticipoCredito(objGen)).devuelvePagosCuotasDetAnticipoCapital(objUse.SCodigoEmp, oculto.Text, txtNumpagAntCap.Text, out sError);
            grdAnticipoCapDetalle.DataSource = dt3.Tables[0];
            grdAnticipoCapDetalle.DataBind();
        }
        catch { }

    }

    protected void cmdImpPdf_Click(object sender, EventArgs e)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt3 = (new clsAnticipoCredito(objGen)).devuelvePagosCuotasDetAnticipoCapital(objUse.SCodigoEmp, oculto.Text, txtNumpagAntCap.Text, out sError);


            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\TabAnticipoCap_" + sIP + ".pdf";

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Juan Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            //Doc.SetMargins(10.0f, 10.0f, 10.0f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();

            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.BOLDITALIC);
            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraestado = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);

            PdfPTable tcab = new PdfPTable(3);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tcab.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tcab.TotalWidth = page.Width - 120;                 //Le damos el tamaño de la tabla
            tcab.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tcab.HorizontalAlignment = 0;
            float[] widthstcab = new float[] { .2f, .3f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tcab.SetWidths(widthstcab);                            //Agregamos los anchos a nuestra tabla
            tcab.SpacingBefore = 10f;
            //tfinf.SpacingAfter = 30f;

            PdfPTable tCabCal = new PdfPTable(7);
            tCabCal.WidthPercentage = 100;
            tCabCal.TotalWidth = page.Width - 90;
            tCabCal.LockedWidth = true;
            tCabCal.HorizontalAlignment = 0;
            float[] widths = new float[] { .1f, .1f, .1f, .08f, .1f, .1f, .1f };
            tCabCal.SetWidths(widths);

            PdfPTable tDetCal = new PdfPTable(7);
            tDetCal.WidthPercentage = 100;
            tDetCal.TotalWidth = page.Width - 90;
            tDetCal.LockedWidth = true;
            tDetCal.HorizontalAlignment = 0;
            float[] widthstDetCal = new float[] { .1f, .1f, .1f, .08f, .1f, .1f, .1f };
            tDetCal.SetWidths(widthstDetCal);
            tDetCal.SpacingBefore = 1f;

            PdfPTable ttotales = new PdfPTable(7);
            ttotales.WidthPercentage = 100;
            ttotales.TotalWidth = page.Width - 90;
            ttotales.LockedWidth = true;
            ttotales.HorizontalAlignment = 0;
            float[] widthsttotales = new float[] { .1f, .1f, .1f, .09f, .1f, .1f, .1f };
            ttotales.SetWidths(widthsttotales);
            tDetCal.SpacingAfter = 3f;

            PdfPTable tpie = new PdfPTable(3);
            tpie.WidthPercentage = 100;
            tpie.TotalWidth = page.Width - 120;
            tpie.LockedWidth = true;
            tpie.HorizontalAlignment = 0;
            float[] widthstpie = new float[] { .2f, .3f, .1f };
            tpie.SetWidths(widthstpie);
            tpie.SpacingBefore = 10f;
            //tfinf.SpacingAfter = 30f;

            /////**************INICIO CABECERA******************************

            PdfPCell celd = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, letravalorPat));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;

            PdfPCell celd1 = new PdfPCell(new Phrase("TABLA DE AMORTIZACIÓN ANTICIPO CAPITAL \n", letravalorPat));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_CENTER;
            celd1.Colspan = 3;

            PdfPCell celd2 = new PdfPCell(new Phrase("Socio :                              "
            + txtCliente.Text + "                   Codigo Socio: " + txtNumeroCuenta.Text, letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
            celd2.Colspan = 3;

            PdfPCell celd3 = new PdfPCell(new Phrase("Número de Credito:          "
            + Label2.Text
            + "                   Tasa de Interes: " + txtTasaInteres.Text + "%", letravalor));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_LEFT;
            celd3.Colspan = 3;

            PdfPCell celd4 = new PdfPCell(new Phrase("Fecha de Otorgamiento:   "
            + lblFechaCon.Text
            + "           Fecha de Anticipo de Capital:  " + Convert.ToDateTime(dt3.Tables[0].Rows[0]["fecinical"].ToString()).ToShortDateString(), letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_LEFT;
            celd4.Colspan = 3;

            PdfPCell celd5 = new PdfPCell(new Phrase("Fecha de Impresión:         "
            + System.DateTime.Now.ToShortDateString() + "\n\n", letravalor));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_LEFT;
            celd5.Colspan = 3;

            tcab.AddCell(celd);
            tcab.AddCell(celd1);
            tcab.AddCell(celd2);
            tcab.AddCell(celd3);
            tcab.AddCell(celd4);
            tcab.AddCell(celd5);
            Doc.Add(tcab);


            PdfPCell celd6 = new PdfPCell(new Phrase("Orden", letravalor));
            celd6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd6.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd7 = new PdfPCell(new Phrase("F.Fin", letravalor));
            celd7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd7.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd8 = new PdfPCell(new Phrase("Saldo", letravalor));
            celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd8.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd9 = new PdfPCell(new Phrase("Capital", letravalor));
            celd9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd9.HorizontalAlignment = Element.ALIGN_CENTER;
            //PdfPCell celd10 = new PdfPCell(new Phrase("Gestion Cobro", letravalor));
            //celd10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //celd10.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd11 = new PdfPCell(new Phrase("Interés", letravalor));
            celd11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd11.HorizontalAlignment = Element.ALIGN_CENTER;
            //PdfPCell celd12 = new PdfPCell(new Phrase("Interés Distribuido", letravalor));
            //celd12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //celd12.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd13 = new PdfPCell(new Phrase("Seguro Desgr.", letravalor));
            celd13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd13.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd14 = new PdfPCell(new Phrase("Total", letravalor));
            celd14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd14.HorizontalAlignment = Element.ALIGN_CENTER;

            tCabCal.AddCell(celd6);
            tCabCal.AddCell(celd7);
            tCabCal.AddCell(celd8);
            tCabCal.AddCell(celd9);
            //tCabCal.AddCell(celd10);
            tCabCal.AddCell(celd11);
            //tCabCal.AddCell(celd12);
            tCabCal.AddCell(celd13);
            tCabCal.AddCell(celd14);
            Doc.Add(tCabCal);


            //********************INICIO DETALLE*****************************

            decimal v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0;
            for (int i = 0; i < dt3.Tables[0].Rows.Count; i++)
            {

                PdfPCell celd16 = new PdfPCell(new Phrase(dt3.Tables[0].Rows[i]["ORDENCAL"].ToString(), letravalor));
                celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd16.HorizontalAlignment = Element.ALIGN_CENTER;
                PdfPCell celd17 = new PdfPCell(new Phrase(Convert.ToDateTime(dt3.Tables[0].Rows[i]["fecfincal"].ToString()).ToShortDateString(), letravalor));
                celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd17.HorizontalAlignment = Element.ALIGN_CENTER;
                PdfPCell celd18 = new PdfPCell(new Phrase(Convert.ToDecimal(dt3.Tables[0].Rows[i]["SALDOCAL"].ToString()).ToString("###,##0.00"), letravalor));
                celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd18.HorizontalAlignment = Element.ALIGN_RIGHT;
                PdfPCell celd19 = new PdfPCell(new Phrase(Convert.ToDecimal(dt3.Tables[0].Rows[i]["capitalcal"].ToString()).ToString("###,##0.00"), letravalor));
                celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd19.HorizontalAlignment = Element.ALIGN_RIGHT;
                //PdfPCell celd20 = new PdfPCell(new Phrase(dt3.Tables[0].Rows[i]["GESTION_COBRO"].ToString(), letravalor));
                //celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celd20.HorizontalAlignment = Element.ALIGN_CENTER;
                PdfPCell celd21 = new PdfPCell(new Phrase(Convert.ToDecimal(dt3.Tables[0].Rows[i]["interescal"].ToString()).ToString("###,##0.00"), letravalor));
                celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd21.HorizontalAlignment = Element.ALIGN_RIGHT;
                //PdfPCell celd22 = new PdfPCell(new Phrase(Convert.ToDecimal(dt3.Tables[0].Rows[i]["INTERES_1"].ToString()).ToString("###,##0.00"), letravalor));
                //celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celd22.HorizontalAlignment = Element.ALIGN_RIGHT;
                PdfPCell celd23 = new PdfPCell(new Phrase(Convert.ToDecimal(dt3.Tables[0].Rows[i]["RUBROSCAL"].ToString()).ToString("###,##0.00"), letravalor));
                celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd23.HorizontalAlignment = Element.ALIGN_RIGHT;
                PdfPCell celd24 = new PdfPCell(new Phrase(Convert.ToDecimal(dt3.Tables[0].Rows[i]["TOTALCAL"].ToString()).ToString("###,##0.00"), letravalor));
                celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd24.HorizontalAlignment = Element.ALIGN_RIGHT;

                tDetCal.AddCell(celd16);
                tDetCal.AddCell(celd17);
                tDetCal.AddCell(celd18);
                tDetCal.AddCell(celd19);
                //tDetCal.AddCell(celd20);
                tDetCal.AddCell(celd21);
                //tDetCal.AddCell(celd22);
                tDetCal.AddCell(celd23);
                tDetCal.AddCell(celd24);

                try
                {
                    v1 = v1 + Convert.ToDecimal(dt3.Tables[0].Rows[i]["capitalcal"].ToString());//CAPITAL
                    v2 = v2 + Convert.ToDecimal(dt3.Tables[0].Rows[i]["interescal"].ToString());//INTERES
                    v4 = v4 + Convert.ToDecimal(dt3.Tables[0].Rows[i]["RUBROSCAL"].ToString());//RUBROS
                    v5 = v5 + Convert.ToDecimal(dt3.Tables[0].Rows[i]["TOTALCAL"].ToString());//TOTAL

                }
                catch { }

            }
            Doc.Add(tDetCal);
            //********************FIN DETALLE*****************************

            //**********************INICIO PIE DE PAGINA********************

            PdfPCell celd26 = new PdfPCell(new Phrase(" ", letravalorTot));
            celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd26.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd27 = new PdfPCell(new Phrase(" ", letravalorTot));
            celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd27.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd28 = new PdfPCell(new Phrase("TOTALES: ", letraestado));
            celd28.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd28.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd29 = new PdfPCell(new Phrase(Convert.ToDecimal(v1).ToString("###,##0.00").PadLeft(10, ' '), letravalorTot));
            celd29.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd29.HorizontalAlignment = Element.ALIGN_RIGHT;


            PdfPCell celd32 = new PdfPCell(new Phrase(Convert.ToDecimal(v2).ToString("###,##0.00"), letravalorTot));
            celd32.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd32.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd33 = new PdfPCell(new Phrase(Convert.ToDecimal(v4).ToString("###,##0.00"), letravalorTot));
            celd33.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd33.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd34 = new PdfPCell(new Phrase(Convert.ToDecimal(v5).ToString("###,##0.00"), letravalorTot));
            celd34.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd34.HorizontalAlignment = Element.ALIGN_RIGHT;



            ttotales.AddCell(celd26);
            ttotales.AddCell(celd27);
            ttotales.AddCell(celd28);
            ttotales.AddCell(celd29);
            //ttotales.AddCell(celd31);
            ttotales.AddCell(celd32);
            ttotales.AddCell(celd33);
            //ttotales.AddCell(celd30);
            ttotales.AddCell(celd34);
            Doc.Add(ttotales);


            PdfPCell celd36 = new PdfPCell(new Phrase("\n\n\n\n" + "______________________________\n\n"
               + "Socio : "
               + txtCliente.Text, letraTabla));
            celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd36.HorizontalAlignment = Element.ALIGN_LEFT;
            celd36.Colspan = 3;

            PdfPCell celd37 = new PdfPCell(new Phrase("\n\n\n\n"
                + "\n Nota: Los Valores Calculados en esta Tabla son Generados hasta la Fecha de Impresión de este Documento", letraTabla));
            celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd37.HorizontalAlignment = Element.ALIGN_LEFT;
            celd37.Colspan = 3;

            PdfPCell celd38 = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomApe, letraTabla));
            celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd38.HorizontalAlignment = Element.ALIGN_LEFT;
            celd38.Colspan = 3;

            tpie.AddCell(celd36);
            tpie.AddCell(celd37);
            // tpie.AddCell(celd38);
            Doc.Add(tpie);

            //**********************FIN PIE DE PAGINA********************




            Doc.Close();
            string path = fic;
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                Response.TransmitFile(path);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : TABLA ORIGINAL");
        }
    }

    protected void btnImprimeTablaDiferida_Click(object sender, EventArgs e)
    {

        try
        {
            //chkWord.Checked = false;//manda direccto a matricial

            string sNomUsu = "";
            string sCuantosCred = "";
            string sPeriod = "";
            string sCuenta = "";
            string sCapitali = "";


            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            clsTexto t = new clsTexto();

            string s;
            List<string> L = new List<string>();

            string ESC = "0x1B"; //ESC byte in hex notation

            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);

            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);

            s = ("");
            L.Add(s);

            s = (objUse.SNomEmp);
            L.Add(s);


            s = ("TABLA DE AMORTIZACIÓN ORIGINAL");
            L.Add(s);

            s = ("Socio : " + txtCliente.Text + "               Código Socio: " + txtNumeroCuenta.Text);
            L.Add(s);

            s = ("Número de Credito : " + t.igualaDer(Label2.Text, 12) + "   Tasa de Interes : " + txtTasaInteres.Text + "%");
            L.Add(s);

            s = ("Fecha de Otorgamiento : " + lblFechaCon.Text);
            L.Add(s);

            s = ("Fecha de Impresión : " + System.DateTime.Now.ToShortDateString());// +   "      Producto: " + cmbProducto.SelectedItem.ToString());

            L.Add(s);
            s = ("");
            L.Add(s);

            s = ("----------------------------------------------------------------------------------------------------------------------");
            L.Add(s);
            s = ("  Orden     F.Pago          Saldo        Capital    Días    Interés       Int.Dist.       Int.x.Pagar       Pago      Rubros     Total");
            L.Add(s);
            s = ("----------------------------------------------------------------------------------------------------------------------");
            L.Add(s);

            decimal v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0;

            for (int i = 0; i < grdTabalOriginalEmergencia.Rows.Count; i++)
            {

                s = "   " + t.igualaDer(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblOrdenGRDTABORIEMER")).Text, 8) + //ORDEN
                   t.igualaDer(Convert.ToDateTime(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblFechaGRDTABORIEMER")).Text).ToShortDateString(), 16) +//FECHA
                   t.igualaDer(Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblSaldoGRDTABORIEMER")).Text).ToString("###,##0.00").PadLeft(8, ' '), 13) + //SALDO
                   t.igualaDer(Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblCapitalGRDTABORIEMER")).Text).ToString("###,##0.00").PadLeft(8, ' '), 7) +//CAPITAL
                   t.igualaDer(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblDiasGRDTABORIEMER")).Text.PadLeft(8, ' '), 11) +//DIAS
                   t.igualaDer(Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblInteresGRDTABORIEMER")).Text).ToString("###,##0.00").PadLeft(8, ' '), 13) +//INTERES

                   t.igualaDer(Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblInteresDistriGRDTABORIEMER")).Text).ToString("###,##0.00").PadLeft(8, ' '), 10) + //INT_DISTRIBUYE
                   t.igualaDer(Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblIntPorPagarGRDTABORIEMER")).Text).ToString("###,##0.00").PadLeft(8, ' '), 12) + //INTERES_X_PAGAR 

                   t.igualaDer(Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblPagoGRDTABORIEMER")).Text).ToString("###,##0.00").PadLeft(8, ' '), 10) + //PAGO
                   t.igualaDer(Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblRubrosGRDTABORIEMER")).Text).ToString("###,##0.00").PadLeft(8, ' '), 12) +//RUBROS
                   t.igualaDer(Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblTotalGRDTABORIEMER")).Text).ToString("###,##0.00").PadLeft(8, ' '), 12);//TOTAL
                L.Add(s);
                try
                {
                    v1 = v1 + Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblCapitalGRDTABORIEMER")).Text);//CAPITAL
                    v2 = v2 + Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblInteresGRDTABORIEMER")).Text);//INTERES
                    v3 = v3 + Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblPagoGRDTABORIEMER")).Text);//PAGO
                    v4 = v4 + Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblRubrosGRDTABORIEMER")).Text);//RUBROS
                    v5 = v5 + Convert.ToDecimal(((Label)grdTabalOriginalEmergencia.Rows[i].FindControl("lblTotalGRDTABORIEMER")).Text);//TOTAL

                }
                catch { }


            }

            s = "----------------------------------------------------------------------------------------------------------------------";
            L.Add(s);
            s = ("");
            L.Add(s);
            s = t.igualaDer(" ", 39) + t.igualaDer(v1.ToString("###,##0.00").PadLeft(8, ' '), 19) + t.igualaDer(v2.ToString("###,##0.00").PadLeft(8, ' '), 13) + t.igualaDer(v3.ToString("###,##0.00").PadLeft(8, ' '), 10) + t.igualaDer(v4.ToString("###,##0.00").PadLeft(8, ' '), 12) + v5.ToString("###,##0.00").PadLeft(8, ' ');
            L.Add(s);

            s = ("");
            L.Add(s);
            s = ("");
            L.Add(s);
            s = ("");
            L.Add(s);
            s = ("");
            L.Add(s);
            s = ("              -------------------------------------");
            L.Add(s);
            s = ("                     Por la Cooperativa");
            L.Add(s);
            s = ("                     " + ((objUsario)Session["usuarios"]).SNomApe);
            L.Add(s);
            s = ("");
            L.Add(s);
            s = ("");
            L.Add(s);
            s = ("Nota: Los Valores Calculados en esta Tabla son Generados hasta la Fecha de Impresión de este Documento");
            L.Add(s);



            t.cierra();

            //s = @"" + chr(27) + @"" + chr(105);//corta en TMU
            //L.Add(s);
            //s = @"" + chr(27) + @"" + chr(64);
            //L.Add(s);
            //s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
            //L.Add(s);

            //agregarTexto(t.L);
            agregarTexto(L);

        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "Exception: TABLA ORIGINAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: TABLA ORIGINAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnImprimeTablaDiferidaPDF_Click(object sender, EventArgs e)
    {
        try
        {
            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\TabOrig_" + sIP + ".pdf";

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            //Doc.SetMargins(10.0f, 10.0f, 10.0f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();

            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.BOLDITALIC);
            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraestado = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);

            PdfPTable tcab = new PdfPTable(3);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tcab.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tcab.TotalWidth = page.Width - 120;                 //Le damos el tamaño de la tabla
            tcab.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tcab.HorizontalAlignment = 0;
            float[] widthstcab = new float[] { .2f, .3f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tcab.SetWidths(widthstcab);                            //Agregamos los anchos a nuestra tabla
            tcab.SpacingBefore = 10f;
            //tfinf.SpacingAfter = 30f;

            PdfPTable tCabCal = new PdfPTable(9);
            tCabCal.WidthPercentage = 100;
            tCabCal.TotalWidth = page.Width - 90;
            tCabCal.LockedWidth = true;
            tCabCal.HorizontalAlignment = 0;
            float[] widths = new float[] { .1f, .1f, .12f, .1f, .1f, .1f, .1f, .1f, .1f };
            tCabCal.SetWidths(widths);

            PdfPTable tDetCal = new PdfPTable(9);
            tDetCal.WidthPercentage = 100;
            tDetCal.TotalWidth = page.Width - 90;
            tDetCal.LockedWidth = true;
            tDetCal.HorizontalAlignment = 0;
            float[] widthstDetCal = new float[] { .1f, .1f, .12f, .1f, .1f, .1f, .1f, .1f, .1f };
            tDetCal.SetWidths(widthstDetCal);
            tDetCal.SpacingBefore = 1f;

            PdfPTable ttotales = new PdfPTable(9);
            ttotales.WidthPercentage = 100;
            ttotales.TotalWidth = page.Width - 90;
            ttotales.LockedWidth = true;
            ttotales.HorizontalAlignment = 0;
            float[] widthsttotales = new float[] { .1f, .1f, .12f, .1f, .1f, .1f, .1f, .1f, .1f };
            ttotales.SetWidths(widthsttotales);
            tDetCal.SpacingAfter = 3f;


            PdfPTable tableInformacion = new PdfPTable(9);
            tableInformacion.WidthPercentage = 100;
            tableInformacion.TotalWidth = page.Width - 90;
            tableInformacion.LockedWidth = true;
            tableInformacion.HorizontalAlignment = 0;
            float[] widthstableInformacion = new float[] { .1f, .1f, .12f, .1f, .1f, .1f, .1f, .1f, .1f };
            tableInformacion.SetWidths(widthstableInformacion);
            tableInformacion.SpacingAfter = 3f;

            PdfPTable tpie = new PdfPTable(3);
            tpie.WidthPercentage = 100;
            tpie.TotalWidth = page.Width - 120;
            tpie.LockedWidth = true;
            tpie.HorizontalAlignment = 0;
            float[] widthstpie = new float[] { .2f, .3f, .1f };
            tpie.SetWidths(widthstpie);
            tpie.SpacingBefore = 10f;
            //tfinf.SpacingAfter = 30f;

            /////**************INICIO CABECERA******************************

            PdfPCell celd = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, letravalorPat));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;

            PdfPCell celd1 = new PdfPCell(new Phrase("TABLA DE AMORTIZACIÓN DIFERIDA \n", letravalorPat));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_CENTER;
            celd1.Colspan = 3;

            PdfPCell celd2 = new PdfPCell(new Phrase("Socio :                              "
            + txtCliente.Text + "                   Codigo Socio: " + txtNumeroCuenta.Text, letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
            celd2.Colspan = 3;

            PdfPCell celd3 = new PdfPCell(new Phrase("Número de Credito:          "
            + Label2.Text
            + "                   Tasa de Interes: " + txtTasaInteres.Text + "%", letravalor));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_LEFT;
            celd3.Colspan = 3;

            PdfPCell celd4 = new PdfPCell(new Phrase("Fecha de Otorgamiento:   "
            + lblFechaCon.Text, letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_LEFT;
            celd4.Colspan = 3;

            PdfPCell celd5 = new PdfPCell(new Phrase("Fecha de Impresión:         "
            + System.DateTime.Now.ToShortDateString() + "\n\n", letravalor));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_LEFT;
            celd5.Colspan = 3;

            tcab.AddCell(celd);
            tcab.AddCell(celd1);
            tcab.AddCell(celd2);
            tcab.AddCell(celd3);
            tcab.AddCell(celd4);
            tcab.AddCell(celd5);
            Doc.Add(tcab);


            PdfPCell celd6 = new PdfPCell(new Phrase("Orden", letravalor));
            celd6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd6.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd7 = new PdfPCell(new Phrase("F.Pago", letravalor));
            celd7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd7.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd8 = new PdfPCell(new Phrase("Saldo", letravalor));
            celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd8.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd9 = new PdfPCell(new Phrase("Capital", letravalor));
            celd9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd9.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd11 = new PdfPCell(new Phrase("Interés", letravalor));
            celd11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd11.HorizontalAlignment = Element.ALIGN_CENTER;

            /*PdfPCell celdIntDis = new PdfPCell(new Phrase("Interés Dist.", letravalor));
            celdIntDis.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celdIntDis.HorizontalAlignment = Element.ALIGN_CENTER;*/

            /*PdfPCell celdIntPorPagar = new PdfPCell(new Phrase("Interés por Pagar", letravalor));
            celdIntPorPagar.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celdIntPorPagar.HorizontalAlignment = Element.ALIGN_CENTER;*/

            PdfPCell celd12 = new PdfPCell(new Phrase("Pago", letravalor));
            celd12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd12.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd13 = new PdfPCell(new Phrase("Rubros", letravalor));
            celd13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd13.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celdIntDis = new PdfPCell(new Phrase("Interés Dist.", letravalor));
            celdIntDis.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celdIntDis.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd14 = new PdfPCell(new Phrase("Total", letravalor));
            celd14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd14.HorizontalAlignment = Element.ALIGN_CENTER;

            tCabCal.AddCell(celd6);
            tCabCal.AddCell(celd7);
            tCabCal.AddCell(celd8);
            tCabCal.AddCell(celd9);
            tCabCal.AddCell(celd11);


            tCabCal.AddCell(celd12);
            tCabCal.AddCell(celd13);
            tCabCal.AddCell(celdIntDis);
            tCabCal.AddCell(celd14);
            Doc.Add(tCabCal);


            //********************INICIO DETALLE*****************************

            decimal v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0;
            for (int i = 0; i < grdTablaDiferida.Rows.Count; i++)
            {

                PdfPCell celd16 = new PdfPCell(new Phrase(((Label)grdTablaDiferida.Rows[i].FindControl("lblOrdenGRDTABORIEMER")).Text, letravalor));//--ORDEN
                celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd16.HorizontalAlignment = Element.ALIGN_CENTER;

                PdfPCell celd17 = new PdfPCell(new Phrase(Convert.ToDateTime(((Label)grdTablaDiferida.Rows[i].FindControl("lblFechaGRDTABORIEMER")).Text).ToShortDateString(), letravalor));//--FECHA
                celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd17.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd18 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdTablaDiferida.Rows[i].FindControl("lblSaldoGRDTABORIEMER")).Text).ToString("###,##0.00").PadLeft(6, ' '), letravalor));//--SALDO
                celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd18.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd19 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdTablaDiferida.Rows[i].FindControl("lblCapitalGRDTABORIEMER")).Text).ToString("###,##0.00").PadLeft(9, ' '), letravalor));//--CAPITAL
                celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd19.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd21 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdTablaDiferida.Rows[i].FindControl("lblInteresGRDTABORIEMER")).Text).ToString("###,##0.00"), letravalor));//--INTERES_CALCULA
                celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd21.HorizontalAlignment = Element.ALIGN_RIGHT;

                /*PdfPCell celdIntD = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdTablaDiferida.Rows[i].FindControl("lblInteresDistriGRDTABORIEMER")).Text).ToString("###,##0.00"), letravalor));//--INTERES_DISTRIBUYE
                celdIntD.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdIntD.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celdIntPag = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdTablaDiferida.Rows[i].FindControl("lblIntPorPagarGRDTABORIEMER")).Text).ToString("###,##0.00"), letravalor));//--INTERE_X_PAGAR
                celdIntPag.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdIntPag.HorizontalAlignment = Element.ALIGN_RIGHT;*/

                PdfPCell celd22 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdTablaDiferida.Rows[i].FindControl("lblPagoGRDTABORIEMER")).Text).ToString("###,##0.00"), letravalor));//--PAGO
                celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd22.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd23 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdTablaDiferida.Rows[i].FindControl("lblRubrosGRDTABORIEMER")).Text).ToString("###,##0.00"), letravalor));//--RUBROS
                celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd23.HorizontalAlignment = Element.ALIGN_RIGHT;


                PdfPCell celdIntD = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdTablaDiferida.Rows[i].FindControl("lblInteresDistriGRDTABORIEMER")).Text).ToString("###,##0.00"), letravalor));//--INTERES_DISTRIBUYE
                celdIntD.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdIntD.HorizontalAlignment = Element.ALIGN_RIGHT;


                PdfPCell celd24 = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdTablaDiferida.Rows[i].FindControl("lblTotalGRDTABORIEMER")).Text).ToString("###,##0.00"), letravalor));//--TOTAL
                celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd24.HorizontalAlignment = Element.ALIGN_RIGHT;

                tDetCal.AddCell(celd16);
                tDetCal.AddCell(celd17);
                tDetCal.AddCell(celd18);
                tDetCal.AddCell(celd19);
                tDetCal.AddCell(celd21);
                //tDetCal.AddCell(celdIntPag);
                tDetCal.AddCell(celd22);
                tDetCal.AddCell(celd23);
                tDetCal.AddCell(celdIntD);
                tDetCal.AddCell(celd24);

                try
                {
                    v1 = v1 + Convert.ToDecimal(((Label)grdTablaDiferida.Rows[i].FindControl("lblCapitalGRDTABORIEMER")).Text);//CAPITAL
                    v2 = v2 + Convert.ToDecimal(((Label)grdTablaDiferida.Rows[i].FindControl("lblInteresGRDTABORIEMER")).Text);//INTERES
                    v3 = v3 + Convert.ToDecimal(((Label)grdTablaDiferida.Rows[i].FindControl("lblPagoGRDTABORIEMER")).Text);//PAGO
                    v4 = v4 + Convert.ToDecimal(((Label)grdTablaDiferida.Rows[i].FindControl("lblRubrosGRDTABORIEMER")).Text);//RUBROS
                    v6 = v6 + Convert.ToDecimal(((Label)grdTablaDiferida.Rows[i].FindControl("lblInteresDistriGRDTABORIEMER")).Text);//INTERES DISTRIBUIDO
                    v5 = v5 + Convert.ToDecimal(((Label)grdTablaDiferida.Rows[i].FindControl("lblTotalGRDTABORIEMER")).Text);//TOTAL


                }
                catch { }

            }
            Doc.Add(tDetCal);
            //********************FIN DETALLE*****************************

            //**********************INICIO PIE DE PAGINA********************

            PdfPCell celd26 = new PdfPCell(new Phrase(" ", letravalorTot));
            celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd26.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd27 = new PdfPCell(new Phrase(" ", letravalorTot));
            celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd27.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd28 = new PdfPCell(new Phrase("TOTALES: ", letraestado));
            celd28.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd28.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd29 = new PdfPCell(new Phrase(Convert.ToDecimal(v1).ToString("###,##0.00").PadLeft(10, ' '), letravalorTot));
            celd29.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd29.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd30 = new PdfPCell(new Phrase(" ", letravalorTot));
            celd30.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd30.HorizontalAlignment = Element.ALIGN_RIGHT;



            PdfPCell celd31 = new PdfPCell(new Phrase(Convert.ToDecimal(v2).ToString("###,##0.00"), letravalorTot));
            celd31.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd31.HorizontalAlignment = Element.ALIGN_RIGHT;


            //PdfPCell celdIntd = new PdfPCell(new Phrase(" ", letravalorTot));
            //celdIntd.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //celdIntd.HorizontalAlignment = Element.ALIGN_RIGHT;

            //PdfPCell celdIntPP = new PdfPCell(new Phrase(" ", letravalorTot));
            //celdIntPP.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //celdIntPP.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd32 = new PdfPCell(new Phrase(Convert.ToDecimal(v3).ToString("###,##0.00"), letravalorTot));
            celd32.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd32.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd33 = new PdfPCell(new Phrase(Convert.ToDecimal(v4).ToString("###,##0.00"), letravalorTot));
            celd33.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd33.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celdInteres = new PdfPCell(new Phrase(Convert.ToDecimal(v6).ToString("###,##0.00"), letravalorTot));
            celdInteres.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celdInteres.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd34 = new PdfPCell(new Phrase(Convert.ToDecimal(v5).ToString("###,##0.00"), letravalorTot));
            celd34.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd34.HorizontalAlignment = Element.ALIGN_RIGHT;



            ttotales.AddCell(celd26);
            ttotales.AddCell(celd27);
            ttotales.AddCell(celd28);
            ttotales.AddCell(celd29);
            ttotales.AddCell(celd31);

            ttotales.AddCell(celd32);
            ttotales.AddCell(celd33);
            ttotales.AddCell(celdInteres);
            ttotales.AddCell(celd34);
            Doc.Add(ttotales);




            PdfPCell celdInformacion = new PdfPCell(new Phrase("\n\n\n"+"Yo, " + txtCliente.Text + " con CC "+ txtId.Text+ " conozco y acepto los términos y condiciones de la nueva tabla de " +
                                                               "amortización con diferimiento, documento que suscribo bajo mi total responsabilidad.\n\n\n", letravalor));
            celdInformacion.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdInformacion.Colspan = 9;
            celdInformacion.HorizontalAlignment = Element.ALIGN_JUSTIFIED;


            PdfPCell celdInformacion2 = new PdfPCell(new Phrase("____________________________________________\n\n" +
                                                              txtCliente.Text+ "\n" +
                                                              "C.C. " + txtId.Text, letravalor));
            celdInformacion2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdInformacion2.Colspan = 9;
            celdInformacion2.HorizontalAlignment = Element.ALIGN_LEFT;

            tableInformacion.AddCell(celdInformacion);
            tableInformacion.AddCell(celdInformacion2);

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dtRepresentante = ((new clsInformacion(objGen)).CargarDatosSql(@"select pe.numero_identificacion as MCLI_NUMERO_ID, 
                                                                                           pe.codigo_persona as CODIGO_SOCIO,
                                                                                           case when pe.codigo_tipo_persona = 1 then 
                                                                                            psn.apellido_paterno ||' '|| psn.apellido_materno ||' '|| psn.nombres 
                                                                                           else 
                                                                                            opn.razon_social
                                                                                           end nombre_socios
                                                                                    FROM VIMACOOP.pers_personas pe
                                                                                    left  join VIMACOOP.pers_personas_naturales psn on psn.codigo_persona=pe.codigo_persona
                                                                                    left  join VIMACOOP.pers_personas_no_naturales opn on opn.codigo_persona=pe.codigo_persona
                                                                                    where pe.codigo_persona = (select ppr.codigo_persona_repres
                                                                                                               from VIMACOOP.Pers_Representantes ppr
                                                                                                               where ppr.codigo_persona = "+txtNumeroCuenta.Text+ 
                                                                                                            @" and   estado = 1  
                                                                                                               and   ppr.codigo_tipo_representante=3)", out sError));

            if (dtRepresentante.Tables[0].Rows.Count > 0)
            {

                PdfPCell celdInformacion3 = new PdfPCell(new Phrase("\n\n\n"+ "Yo, " + dtRepresentante.Tables[0].Rows[0]["nombre_socios"].ToString() + " con CC " + dtRepresentante.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString() + ", en calidad de apoderado de " + txtCliente.Text + " con C.C. " + txtId.Text + "," +
                                                                    "conozco y acepto en nombre de mi mandante los términos y condiciones de la nueva tabla de amortización con " +
                                                                    "diferimiento, documento que suscribo bajo mi total responsabilidad. \n\n\n", letravalor));
                celdInformacion3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdInformacion3.Colspan = 9;
                celdInformacion3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;


                PdfPCell celdInformacion4 = new PdfPCell(new Phrase("____________________________________________\n\n" +
                                                                  dtRepresentante.Tables[0].Rows[0]["nombre_socios"].ToString() + "\n" +
                                                                  "C.C. " + dtRepresentante.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString(), letravalor));
                celdInformacion4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdInformacion4.Colspan = 9;
                celdInformacion4.HorizontalAlignment = Element.ALIGN_LEFT;


                tableInformacion.AddCell(celdInformacion3);
                tableInformacion.AddCell(celdInformacion4);
            }


            // tpie.AddCell(celd38);
            Doc.Add(tableInformacion);



            PdfPCell celd36 = new PdfPCell(new Phrase("\n\n\n\n" + "______________________________\n\n"
                + "Por la Cooperativa\n"
                + ((objUsario)Session["usuarios"]).SNomApe, letravalor));
            celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd36.HorizontalAlignment = Element.ALIGN_LEFT;
            celd36.Colspan = 3;

            PdfPCell celd37 = new PdfPCell(new Phrase("\n\n\n\n"
                + "\n Nota: Los Valores Calculados en esta Tabla son Generados hasta la Fecha de Impresión de este Documento", letravalor));
            celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd37.HorizontalAlignment = Element.ALIGN_LEFT;
            celd37.Colspan = 3;

            PdfPCell celd38 = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomApe, letravalor));
            celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd38.HorizontalAlignment = Element.ALIGN_LEFT;
            celd38.Colspan = 3;

            tpie.AddCell(celd36);
            tpie.AddCell(celd37);
            // tpie.AddCell(celd38);
            Doc.Add(tpie);

            //**********************FIN PIE DE PAGINA********************

            Doc.Close();
            string path = fic;
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                Response.TransmitFile(path);
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, "pagosCredito.aspx", "0", "0", "Exception: TABLA ORIGINAL PDF", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: TABLA ORIGINAL PDF");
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
