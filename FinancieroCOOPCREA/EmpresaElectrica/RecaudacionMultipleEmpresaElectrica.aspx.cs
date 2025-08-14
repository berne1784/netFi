using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaWebService;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosSRP;
using System.Data;
using Neodynamic.SDK.Web;
using System.IO;
using SmartXLS;
using CapaDeValidacion;
using System.Diagnostics;

public partial class EmpresaElectrica_CobroMultipleEmpresaElectrica : System.Web.UI.Page
{
    //*******Autor: Walter Acevedo
    string Error, sUser, sPassword, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "SRP2_RE_EMP_ELEC";

    clsEmpresaElectrica Datos = new clsEmpresaElectrica();
    clsUserPassword UsPass = new clsUserPassword();

    const string PRINTER_COMMANDS = "-PrinterCommands";
    const int TIMEOUT = 20;

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    protected void Page_Load(object sender, EventArgs e)
    {
        preparaImpresionComandos();

        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox3.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI3ButtonPressed);
        SINOMessageBox4.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI4ButtonPressed);
        SINOMessageBox5.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI5ButtonPressed);

        SINOMessageBox6.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI6ButtonPressed);

        SINOMessageBox7.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI7ButtonPressed);

        //**************ULIMA MODIFICACION
        OKMessageBox4.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OK4ButtonPressed);
        OKMessageBox5.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OK5ButtonPressed);


        //***************APERTURA CAJA*****
        SINOMessageBox8.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI8ButtonPressed);
        SINOMessageBox8.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO8ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            btnDesgloseEmpElec.Visible = false;
            TabContainer1.ActiveTabIndex = 0;

            lblNewReg.Text = "NEW";
            rblTipoRecaudacion_SelectedIndexChanged(null, null);

            txtNumPagoTransa_TextChanged(null, null);

            lblFechaActual.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            txtCodSocioBene.Enabled = false;
            rblPagoCheque.Visible = false;

            ListaBancos();
            //CargarBancos();
            CargarBilletes();

            DatosEmpresaElectrica();

            if (lblMensajeAC.Text != "1")
            {
                DatosPagosEfecCheque();
            }

            if (lblMensajeAC.Text != "1")
            {
                CargarDatosIntPub();
            }

            if (lblMensajeAC.Text != "1")
            {
                //ListaRubrosTransa();
            }

            if (lblMensajeAC.Text != "1")
            {
                ListaTransaAnula();
            }
            ControlesAnulacionPago();

            btnImprimir.Visible = false;

            if (lblMensajeAC.Text != "1")
            {
                TotalCierre();
            }

            if (lblMensajeAC.Text != "1")
            {
                ListaDatosIVA();
            }

            lblTotPagar.Text = "0.00";

            lblItemText.Text = "VENTANILLA";

            dsEmpresaElectrica dtsCompras = new dsEmpresaElectrica();
            ViewState.Add("infoDetalleRecaudacion", dtsCompras);


            dsTransacciones.dtSeriesBilletesDataTable dtSerie = new dsTransacciones.dtSeriesBilletesDataTable();
            ViewState.Add("serie", dtSerie);
            grdSeries.DataSource = dtSerie;
            grdSeries.DataBind();

            lblValorDesgloseSeries.Text = "NEW";

            dsTransacciones.dtSeriesBilletesDataTable dtSerie50 = new dsTransacciones.dtSeriesBilletesDataTable();
            ViewState.Add("serie50", dtSerie50);
            grdSeries50.DataSource = dtSerie50;
            grdSeries50.DataBind();

            lblValorDesgloseSeries50.Text = "NEW";

            string sMensajeError, sEtiqueta, sAux;
            perturaCaja(out sMensajeError, out sEtiqueta, out sAux);
            if (sAux == "0")
            {
                if (sMensajeError.Length != 0)
                {
                    SINOMessageBox8.ShowMessage(sMensajeError + "<br>" +
                                               "¿Desea Aperturar Caja?", sEtiqueta);
                    return;
                }
            }
            else
            {
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
            }
        }
    }


    void TransaOTSinIvaConIva()
    {
        string sError;

        lblCodOTTransaComi.Text = null;
        lblCodOtConcepComi.Text = null;

        if (ddlSocio.SelectedValue == "N")
        {
            try
            {
                lblMensajeAC.Text = null;
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet ds = ((new clsCoopFunciones(objGen)).CargarDatosSql("select * from CAPTA_SRP_CONF_TRANSA_COMISION WHERE TIPO = 'CONIVA'", out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        lblCodOTTransaComi.Text = ds.Tables[0].Rows[0]["CODIGO_OT_TRANSA_COMISION"].ToString();
                        lblCodOtConcepComi.Text = ds.Tables[0].Rows[0]["CODIGO_OT_CONCEP_COMISION"].ToString();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Tiene que Ingresar la Informacion Requerida en la Tabla CAPTA_SRP_CONF_TRANSA_COMISION");
                        lblMensajeAC.Text = "1";
                    }
                }
                else
                {
                    lblMensajeAC.Text = "1";

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: CARGAR DATOS COMISION OT SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS COMISION OT SOCIO");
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
                lblMensajeAC.Text = "1";

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: CARGAR DATOS COMISION OT SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS COMISION OT SOCIO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (ddlSocio.SelectedValue == "S")
        {
            try
            {

                lblMensajeAC.Text = null;
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet ds = ((new clsCoopFunciones(objGen)).CargarDatosSql("select * from CAPTA_SRP_CONF_TRANSA_COMISION WHERE TIPO = 'SINIVA'", out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        lblCodOTTransaComi.Text = ds.Tables[0].Rows[0]["CODIGO_OT_TRANSA_COMISION"].ToString();
                        lblCodOtConcepComi.Text = ds.Tables[0].Rows[0]["CODIGO_OT_CONCEP_COMISION"].ToString();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Tiene que Ingresar la Informacion Requerida en la Tabla CAPTA_SRP_CONF_TRANSA_COMISION");
                        lblMensajeAC.Text = "1";
                    }
                }
                else
                {
                    lblMensajeAC.Text = "1";

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: CARGAR DATOS COMISION OT NO SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS COMISION OT NO SOCIO");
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
                lblMensajeAC.Text = "1";

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: CARGAR DATOS COMISION OT NO SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS COMISION OT NO SOCIO");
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

    public void perturaCaja(out string sMensajeError, out string sEtiqueta, out string sAux)
    {
        string sError;

        sEtiqueta = "";
        sMensajeError = "";
        sAux = "0";

        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            string ss = (new clsInformacion((objGeneral)Session["servidor"])).ValidaAperturaCaja(
                    objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, "1", "1", "1", "1",
                    "1", objUse.SCodigoUser, out sError);
            if (ss.Length != 0)
            {
                sAux = "0";
                sEtiqueta = "MENSAJE";
                sMensajeError = ss;
            }
        }
        catch (Exception ex)
        {
            sAux = "1";
            sEtiqueta = "Exception : APERTURA CAJA";
            sMensajeError = "" + ex;
        }
    }

    void DatosEmpresaElectrica()
    {
        string sError;
        try
        {
            lblMensajeAC.Text = null;
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = ((new clsCoopFunciones(objGen)).CargarDatosSql("SELECT * FROM CAPTA_SRP_DATOS_EMP_ELEC", out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    lblCodCaja.Text = ds.Tables[0].Rows[0]["CODIGO_CAJA"].ToString();
                    lblCodEmpresa.Text = ds.Tables[0].Rows[0]["CODIGO_EMP_ELEC"].ToString();
                    lblCodOifIntCodCajaInt.Text = ds.Tables[0].Rows[0]["COD_OFI_INT_CAJA_INT"].ToString();
                    lblNumGruSec.Text = ds.Tables[0].Rows[0]["NUM_SECUENCIAL"].ToString();
                    lblPid.Text = ds.Tables[0].Rows[0]["PID"].ToString();
                    lblCodPais.Text = ds.Tables[0].Rows[0]["CODIGO_PAIS"].ToString();

                    if (ds.Tables[0].Rows[0]["PORCENTAJE_PAGO"].ToString().Length != 0 && ds.Tables[0].Rows[0]["TIPO_PAGO"].ToString().Length != 0)
                    {
                        lblPorcetejePago.Text = ds.Tables[0].Rows[0]["PORCENTAJE_PAGO"].ToString();
                        lblTipoPago.Text = ds.Tables[0].Rows[0]["TIPO_PAGO"].ToString();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Tiene que completar la información de la parametrización. Por favor informar a sistemas...");
                        lblMensajeAC.Text = "1";
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("Tiene que Ingresar la Informacion Requerida en la Tabla CAPTA_SRP_DATOS_EMP_ELEC");
                    lblMensajeAC.Text = "1";
                }
            }
            else
            {
                lblMensajeAC.Text = "1";

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: CARGAR DATOS EMPRESA ELECTRICA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS EMPRESA ELECTRICA");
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
            lblMensajeAC.Text = "1";

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: CARGAR DATOS EMPRESA ELECTRICA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS EMPRESA ELECTRICA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ControlesAnulacionPago()
    {
        if (lblBanAnula.Text == "1")
        {
            if (rblPagoEfectivo.Checked)
            {
                //btnAnulaPago.Visible = true;
                btnAnulaPagoCheque.Visible = false;
                btnSavePagoEfectivo.Visible = false;
            }
            else
            {
                //btnAnulaPagoCheque.Visible = true;
                btnAnulaPago.Visible = false;
                btnSavePagoCheque.Visible = false;
            }
        }
        else
        {
            btnAnulaPago.Visible = false;
            btnAnulaPagoCheque.Visible = false;
        }
    }

    void CargarDatosIntPub()
    {
        try
        {
            lblMensajeAC.Text = null;
            string sError, PV_Error;

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = (new clsCoopFunciones(objGen)).DatosIP("1", out PV_Error, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    lblNumCuentaIP.Text = ds.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();
                    lblCodProIP.Text = ds.Tables[0].Rows[0]["CODIGO_PRODUCTO_I"].ToString();
                    lblCodTransaIP.Text = ds.Tables[0].Rows[0]["CODIGO_TRANSACCION_I"].ToString();
                    lblCodConceptoIP.Text = ds.Tables[0].Rows[0]["CODIGO_CONCEPTO_I"].ToString();

                    lblCodConcepIngreIP.Text = ds.Tables[0].Rows[0]["CODIGO_CONCEPTO_INGRESO"].ToString();

                    lblCodProRevIP.Text = ds.Tables[0].Rows[0]["CODIGO_PROD_REVERSO"].ToString();
                    lblCodTransaRevIP.Text = ds.Tables[0].Rows[0]["CODIGO_TRANSA_REVERSO"].ToString();
                    lblCodConcepRevIP.Text = ds.Tables[0].Rows[0]["CODIGO_CONCEPTO_REVERSO"].ToString();
                    lblID.Text = ds.Tables[0].Rows[0]["IDENTIFICACION"].ToString();

                    lblCodProdRevComi.Text = ds.Tables[0].Rows[0]["CODIGO_PROD_REVERSO_COM"].ToString();
                    lblCodTransaReverComi.Text = ds.Tables[0].Rows[0]["CODIGO_TRANSA_REVERSO_COM"].ToString();
                    lblCodConcepReverComi.Text = ds.Tables[0].Rows[0]["CODIGO_CONCEP_REVERSO_COM"].ToString();

                    //********COMENTAR***********
                    /*lblCodOTTransaComi.Text = ds.Tables[0].Rows[0]["CODIGO_OT_TRANSA_COMISION"].ToString();
                    lblCodOtConcepComi.Text = ds.Tables[0].Rows[0]["CODIGO_OT_CONCEP_COMISION"].ToString();*/
                    //********************

                    lblValorPor.Text = ds.Tables[0].Rows[0]["VALOR_RUBRO"].ToString();
                    lblAuxValorComision.Text = ds.Tables[0].Rows[0]["VALOR_RUBRO"].ToString();
                    lblTipValPor.Text = ds.Tables[0].Rows[0]["VALOR_PORC_RUBRO"].ToString();
                }
                else
                {
                    OKMessageBox1.ShowMessage("No Existe Configurado la Información de la Institucion Publica en la Tabla CAPTA_SRP_CUENTAS...");
                    TabContainer1.Visible = false;
                    lblMensajeAC.Text = "1";
                }
            }
            else
            {
                TabContainer1.Visible = false;
                lblMensajeAC.Text = "1";

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: CARGAR DATOS INS. PUBLICA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS INS. PUBLICA");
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
            TabContainer1.Visible = false;
            lblMensajeAC.Text = "1";

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: CARGAR DATOS INS. PUBLICA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS INS. PUBLICA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    /*void ListaRubrosTransa()
    {
        try
        {
            lblMensajeAC.Text = null;
            string sError;
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = (new clsConfTransacciones(objGen)).ListaRubTransa(((objUsario)Session["usuarios"]).SCodigoEmp, "1",
                                                                            lblCodProIP.Text, lblCodTransaIP.Text, lblCodConceptoIP.Text, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    lblValorPor.Text = ds.Tables[0].Rows[0]["VALOR_RUBRO"].ToString();
                    lblTipValPor.Text = ds.Tables[0].Rows[0]["VAL_PORC_RUBRO"].ToString();
                }
                else
                {
                    SINOMessageBox6.ShowMessage("No se ha Configurado el valor del Rubro de la Transaccion para la comision de la Recaudación <br> ¿Desea ir a la Configuración?");
                    lblMensajeAC.Text = "1";
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR RUBROS TRANSACCIONES");
                lblMensajeAC.Text = "1";
            }

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR RUBROS TRANSACCIONES");
            lblMensajeAC.Text = "1";
        }
    }*/

    void ListaTransaAnula()
    {
        try
        {
            lblMensajeAC.Text = null;
            string sError, sPvError;
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = (new clsCoopFunciones(objGen)).ListaTransaRecuaPub(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                            ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, out sPvError, out sError);
            if (sError.Length == 0)
            {
                if (sPvError.Length == 0)
                {
                    grdTransaccionesAnula.DataSource = ds.Tables[0];
                    grdTransaccionesAnula.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPvError, "MENSAJE BD : LISTA TRANSACCIONES");
                    lblMensajeAC.Text = "1";
                }
            }
            else
            {
                lblMensajeAC.Text = "1";

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: LISTAR TRANSACCIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR TRANSACCIONES");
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
            lblMensajeAC.Text = "1";

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: LISTAR TRANSACCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR TRANSACCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GenSecuencia()
    {
        string sError;
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = ((new clsCoopFunciones(objGen)).CargarDatosSql("select S_EMP_ELECTRICA.NEXTVAL SECUENCIA FROM DUAL", out sError));
            if (sError.Length == 0)
            {
                lblSecuencia.Text = ds.Tables[0].Rows[0]["SECUENCIA"].ToString();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: GENERAR SECUENCIA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR SECUENCIA");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: GENERAR SECUENCIA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR SECUENCIA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarBilletes()
    {
        string sError;
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt1 = (new clsCoopFunciones(objGen)).CargarDatosEfectivo(objUse.SCodigoEmp, "1", out sError);
            if (sError.Length == 0)
            {
                grdBilletes.DataSource = dt1.Tables[0];
                grdBilletes.Visible = true;
                grdBilletes.DataBind();

                TabContainer1.Enabled = true;
            }
            else
            {
                TabContainer1.Enabled = false;

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: CARGAR BILLETES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR BILLETES");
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
            TabContainer1.Enabled = false;

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: CARGAR BILLETES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR BILLETES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarBancos()
    {
        try
        {
            string sError;
            DataSet dt1 = (new clsCoopFunciones((objGeneral)Session["servidor"])).CargarDatosCuentasBancos(
                                        ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlBancos.DataTextField = "descripcion";
                ddlBancos.DataValueField = "ban_codigo";
                ddlBancos.DataSource = dt1.Tables[0];
                ddlBancos.DataBind();

                ddlBancos_SelectedIndexChanged(null, null);

                TabContainer1.Enabled = true;
            }
            else
            {
                TabContainer1.Enabled = false;

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: CARGAR BANCOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR BANCOS");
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
            TabContainer1.Enabled = false;

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: CARGAR BANCOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR BANCOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListaBancos()
    {
        try
        {
            string sPVError, sError;
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = (new clsSRP(objGen)).ListaBancos("1", "", out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlBancos.DataTextField = "DESCRIP_BANCO";
                    ddlBancos.DataValueField = "CODIGO_BANCO_IP";
                    ddlBancos.DataSource = ds.Tables[0];
                    ddlBancos.DataBind();

                    ddlBancos_SelectedIndexChanged(null, null);
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : LISTA DE BANCOS");
                    lblMensajeAC.Text = "1";
                }
            }
            else
            {
                lblMensajeAC.Text = "1";

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: LISTA DE BANCOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA DE BANCOS");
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
            lblMensajeAC.Text = "1";

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: LISTA DE BANCOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA DE BANCOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CalcularValores()
    {
        Double dTotalB = 0;
        for (int i = 0; i < grdBilletes.Rows.Count; i++)
        {
            string sTotal = ((TextBox)grdBilletes.Rows[i].FindControl("txtTotal")).Text;
            if (sTotal.Trim().Length != 0)
                dTotalB += Convert.ToDouble(sTotal);
        }
        txtMontoPagar.Text = dTotalB.ToString();
        TotalTotal.Text = dTotalB.ToString();
    }

    void DatosPagosEfecCheque()
    {
        string GrupOfiIntCajInt, FecGrupPago, NumGrup, Pid, Pais;
        GrupOfiIntCajInt = lblCodOifIntCodCajaInt.Text;//***C02_: Codigo Oficina Interna  PR: Codigo Caja Interna
        FecGrupPago = System.DateTime.Now.Year.ToString() + System.DateTime.Now.ToString("MM") + System.DateTime.Now.ToString("dd");//***Fecha de Agrupacion de Pagos
        NumGrup = lblNumGruSec.Text;//***Número Secuencial que Indica el Número de Grupo de Pago en la Fecha Indicada
        Pid = lblPid.Text;
        Pais = lblCodPais.Text;//**Codigo del Pais para el Pago en Cheque

        txtGrupOffiInternaCajaInt.Text = GrupOfiIntCajInt;
        txtFecAgruPagos.Text = FecGrupPago;
        txtNumGrup.Text = NumGrup;

        txtPid.Text = Pid;
        txtOffiIntTransaCajInt.Text = GrupOfiIntCajInt;
        txtIDFechaTransa.Text = FecGrupPago;

        txtCodigoPais.Text = Pais;

        rblPagoEfectivo_CheckedChanged(null, null);
    }

    void ListaDesgloseEfectivo()
    {
        try
        {
            string sError, PV_Error;
            DataSet dt1 = (new clsCoopFunciones((objGeneral)Session["servidor"])).ListaDesgloseEfec_TN(lblCodMovimiento.Text, out PV_Error, out sError);
            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {
                    for (int i = 0; i < dt1.Tables[0].Rows.Count; i++)
                    {
                        for (int j = 0; j < 12; j++)
                        {
                            if (((TextBox)grdBilletes.Rows[j].FindControl("txtCodigo")).Text == dt1.Tables[0].Rows[i]["CODIGO_DESGLOSE"].ToString())
                            {
                                ((TextBox)grdBilletes.Rows[j].FindControl("txtCantidad")).Text = dt1.Tables[0].Rows[i]["EFEC_CANTIDAD"].ToString();
                            }
                        }
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(PV_Error, "MENSAJE BD : RECUPERA DESGLOSE EFECTIVO");
                }
            }
            else
            {
                TabContainer1.Enabled = false;

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: RECUPERA DESGLOSE EFECTIVO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RECUPERA DESGLOSE EFECTIVO");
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
            TabContainer1.Enabled = false;

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: RECUPERA DESGLOSE EFECTIVO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECUPERA DESGLOSE EFECTIVO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void Busqueda()
    {
        try
        {
            string sError, PV_Error;
            DataSet dt1 = (new clsCoopFunciones((objGeneral)Session["servidor"])).BusquedaTransa(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, txtFechaInicio.Text, txtFechaFinal.Text, out PV_Error, out sError);
            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {
                    grdBusqueda.DataSource = dt1.Tables[0];
                    grdBusqueda.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(PV_Error, "MENSAJE BD : BUSQUEDA");
                }
            }
            else
            {
                TabContainer1.Enabled = false;

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: BUSQUEDA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSQUEDA");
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
            TabContainer1.Enabled = false;

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: BUSQUEDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSQUEDA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void TotalCierre()
    {
        string sError;
        try
        {
            lblMensajeAC.Text = null;
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = ((new clsCoopFunciones(objGen)).CargarDatosSql("SELECT SUM(VALOR_RECAUDACION) VALOR FROM CAPTA_SRP_TRANSACCIONES WHERE TRUNC(FECHA) = TRUNC(SYSDATE) AND CODIGO_IP=1 ORDER BY FECHA ", out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows[0]["VALOR"].ToString().Length != 0)
                {
                    lblTotRecauda.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["VALOR"].ToString()).ToString("#####0.00");
                }
                else
                {
                    lblTotRecauda.Text = "0.00";
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : TOTAL CIERRE");
                lblMensajeAC.Text = "1";

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: TOTAL CIERRE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : TOTAL CIERRE");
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
            lblMensajeAC.Text = "1";

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: TOTAL CIERRE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TOTAL CIERRE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListaDatosIVA()
    {
        string sError, sPV_Error;
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dtIva = ((new clsCoopFunciones(objGen)).DatosIVA(out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (dtIva.Tables[0].Rows.Count != 0)
                    {
                        ddlPorcentajeIVA.DataTextField = "descrip_cod_secun";
                        ddlPorcentajeIVA.DataValueField = "valor";
                        ddlPorcentajeIVA.DataSource = dtIva.Tables[0];
                        ddlPorcentajeIVA.DataBind();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Falta Parametrización de % IVA tabla FACT_PARAM_GENERALES.");
                        lblMensajeAC.Text = "1";
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : CARGAR PARAMETROS DEL IVA");
                    lblMensajeAC.Text = "1";
                }
            }
            else
            {
                lblMensajeAC.Text = "1";

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: CARGAR PARAMETROS DEL IVA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR PARAMETROS DEL IVA");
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
            lblMensajeAC.Text = "1";

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: CARGAR PARAMETROS DEL IVA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR PARAMETROS DEL IVA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void LimpiarPantalla()
    {
        txtCuentaContrato.Text = null;
        lblSMSNumContrato.Text = null;
        lblNombre.Text = null;
        lblNumContrato.Text = null;
        lblMonTotPartAbiertas.Text = null;
        lblMonTotPartAbierVen.Text = null;
        txtNumPagoTransa.Text = txtNumPagoTransa.Text.PadLeft(12, '0');
        txtMontoPagar.Text = null;
        txtObsPagoEfec.Text = null;
        txtIdCheque.Text = null;
        ddlBancos.SelectedIndex = 0;
        ddlBancos_SelectedIndexChanged(null, null);
        txtIdInterBanco.Text = null;

    }

    public void ValidarPagoEfectivo(out string sMensajeValida)
    {
        int NumCaracIDTransa;
        NumCaracIDTransa = 0;
        NumCaracIDTransa = txtPid.Text.Length + txtOffiIntTransaCajInt.Text.Length + txtIDFechaTransa.Text.Length + txtNumPagoTransa.Text.Length;
        NumCaracIDTransa = NumCaracIDTransa + 3;
        sMensajeValida = "";
        if (txtCuentaContrato.Text.Length != 0)
        {
            if (txtCuentaContrato.Text.Length == 12)
            {
                if (lblMonTotPartAbiertas.Text.Length != 0 && lblMonTotPartAbierVen.Text.Length != 0)
                {
                    if (txtGrupOffiInternaCajaInt.Text.Length != 0 && txtFecAgruPagos.Text.Length != 0 && txtNumGrup.Text.Length != 0)
                    {
                        if (txtPid.Text.Length != 0 && txtOffiIntTransaCajInt.Text.Length != 0 && txtIDFechaTransa.Text.Length != 0)
                        {
                            if (txtNumPagoTransa.Text.Length != 0)
                            {
                                if (txtNumPagoTransa.Text.Length == 12)
                                {
                                    if (NumCaracIDTransa == 31)
                                    {
                                        if (txtMontoPagar.Text.Length != 0)
                                        {
                                            if (txtObsPagoEfec.Text.Length == 0)
                                            {
                                                sMensajeValida = "Tiene que Ingresar las Observaciones...";
                                                return;
                                            }
                                        }
                                        else
                                        {
                                            sMensajeValida = "Tiene que Ingresar el Monto a Pagar...";
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        sMensajeValida = "El de ID de la Transacción debe Contener 31 Caracteres Actualmente contiene :" + NumCaracIDTransa + " caracteres.";
                                        return;
                                    }
                                }
                                else
                                {
                                    sMensajeValida = "EL Número de Pago debe Contener 12 caracteres Actualmente : " + txtNumPagoTransa.Text.Length + " caracteres.";
                                    return;
                                }
                            }
                            else
                            {
                                sMensajeValida = "Tiene que Ingresar el Número de Pago...";
                                return;
                            }
                        }
                        else
                        {
                            sMensajeValida = "Verificar el ID del la Transacción...";
                            return;
                        }
                    }
                    else
                    {
                        sMensajeValida = "Verificar el ID del Grupo...";
                        return;
                    }
                }
                else
                {
                    sMensajeValida = "No Existe el Monto a Cancelar. Verificar los Datos...";
                    return;
                }
            }
            else
            {
                sMensajeValida = "El Número Contrato Ingresado es incorrecto <br>" +
                                  "Para realizar las consultas y pagos se puede hacer con el número de contrato el cual tiene 12 dígitos.";
                return;
            }
        }
        else
        {
            sMensajeValida = "Tiene que Ingresar el Código del Cliente o la Cuenta Contrato...";
            return;
        }
    }

    public void ValidarPagoCheque(out string sMensajeValCheque)
    {
        sMensajeValCheque = "";
        if (txtIdCheque.Text.Length != 0)
        {
            if (txtIdInterBanco.Text.Length != 0)
            {
                if (txtCodigoPais.Text.Length == 0)
                {
                    sMensajeValCheque = "Tiene que Ingresar el Codigo del Pais...";
                    return;
                }
            }
            else
            {
                sMensajeValCheque = "Tiene que Ingrear el ID Interno del Banco...";
                return;
            }
        }
        else
        {
            sMensajeValCheque = "Tiene que Ingresar el ID del Cheque...";
            return;
        }
    }

    protected void ValidaAnulacion(out string sMensajeValida)
    {
        sMensajeValida = "";
        int NumCaracIDTransa;
        NumCaracIDTransa = 0;
        NumCaracIDTransa = txtPid.Text.Length + txtOffiIntTransaCajInt.Text.Length + txtIDFechaTransa.Text.Length + txtNumPagoTransa.Text.Length;
        NumCaracIDTransa = NumCaracIDTransa + 3;

        if (txtPid.Text.Length != 0 && txtOffiIntTransaCajInt.Text.Length != 0 && txtIDFechaTransa.Text.Length != 0)
        {
            if (txtNumPagoTransa.Text.Length == 12)
            {
                if (NumCaracIDTransa == 31)
                {
                    if (txtObsPagoEfec.Text.Length == 0)
                    {
                        sMensajeValida = "Tiene que Ingresar las Observaciones...";
                        return;
                    }
                }
                else
                {
                    sMensajeValida = "El ID de la Transacción debe Contener 31 Caracteres Actualmente contiene :" + NumCaracIDTransa + " caracteres.";
                    return;
                }
            }
            else
            {
                sMensajeValida = "EL Número de Pago debe Contener 12 caracteres Actualmente : " + txtNumPagoTransa.Text.Length + " caracteres.";
                return;
            }
        }
        else
        {
            sMensajeValida = "Verificar el ID de la Transacción...";
            return;
        }
    }

    //*************************************************************************************************************************************************
    //****************************FUNCIONES PARA EL CONSUMO DE LOS WEB SERVICES DE RECAUDACION DE LA EMPRESA ELECTRICA********************************
    public void sVariables()
    {
        UsPass.UsuarioContaseña(out sUser, out sPassword);
    }

    public void CargarDatos(string sCodContrato)
    {
        try
        {
            sVariables();
            lblErrorWS.Text = null;
            lblSMSNumContrato.Text = null;
            lblNombre.Text = null;
            lblNumContrato.Text = null;
            lblMonTotPartAbiertas.Text = null;
            lblMonTotPartAbierVen.Text = null;

            if (sCodContrato.Length != 0)
            {
                if (sCodContrato.Length == 12)
                {
                    string sTipoErrorFact, sErrorFact;

                    string sIden, sAccID, sReference, sFormattedName, sCodCompany, sBussArea, sTotOpen, sTotOverdue;
                    string sErrType, sErrID, sErrNumber, sErrMessage, sErrLogNo, sErrLogMsgNo, sErrMsgV1, sErrMsgV2, sErrMsgV3, sErrMsgV4,
                           sErrParameter, sErrField, sErrSystem, sExceptionWS;
                    int sErrRow;
                    DateTime sFecActual;

                    sFecActual = System.DateTime.Now;
                    sIden = ((objUsario)Session["usuarios"]).SNomEmp;

                    log.Info("C1 |USUARIO: " + sUser + " |CONTRASENA: " + sPassword + "| CUENTA_CONTRATO: " + sCodContrato + " |FECHA_HORA:" + System.DateTime.Now);

                    Datos.ConsultPatidasAbiertas(sUser, sPassword, sIden, sFecActual, lblCodCaja.Text, lblCodEmpresa.Text, sCodContrato, TIMEOUT,
                                                 out sAccID, out sReference, out sFormattedName, out sCodCompany, out sBussArea, out sTotOpen, out sTotOverdue,
                                                 out sErrType, out sErrID, out sErrNumber, out sErrMessage, out sErrLogNo, out sErrLogMsgNo, out sErrMsgV1,
                                                 out sErrMsgV2, out sErrMsgV3, out sErrMsgV4, out sErrParameter, out sErrRow, out sErrField, out sErrSystem, out sExceptionWS);

                    if (sExceptionWS.Length == 0)
                    {
                        if (sErrType == "")
                        {
                            log.Info("C2 |USUARIO: " + sUser + " |CONTRASENA: " + sPassword + "| CUENTA_CONTRATO: " + sCodContrato + " |MENSAJE: " + sErrType + " - " + sErrMessage + " |NOMBRE: " + sFormattedName + " |TOTAL: " + sTotOpen + " |FECHA_HORA:" + System.DateTime.Now);

                            DetalleFactura(sCodContrato, out sTipoErrorFact, out sErrorFact);
                            if (sTipoErrorFact == "" && sErrorFact == "")
                            {
                                lblErrorWS.Text = "1";
                                lblNumContrato.Text = sAccID;
                                txtCedulaPersonaRealzaTransa.Text = sAccID;
                                lblNombre.Text = sFormattedName;
                                txtNombreRealizaTransa.Text = sFormattedName;
                                lblMonTotPartAbiertas.Text = sTotOpen;
                                lblMonTotPartAbierVen.Text = sTotOverdue;
                                lblPartyRef.Text = sReference;

                                lblSMSNumContrato.ForeColor = System.Drawing.Color.Green;
                                lblSMSNumContrato.Text = "# Contrato CORRECTO...";

                                TabContainer1.Enabled = true;

                                btnDesgloseEmpElec.Visible = true;
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage(sErrorFact, "MENSAJE ERROR DETALLE");

                                lblErrorWS.Text = "0";
                                lblNumContrato.Text = null;
                                lblNombre.Text = null;
                                lblMonTotPartAbiertas.Text = null;
                                lblMonTotPartAbierVen.Text = null;
                                TabContainer1.Enabled = false;

                                lblSMSNumContrato.ForeColor = System.Drawing.Color.Red;
                                lblSMSNumContrato.Text = "# Contrato INCORRECTO...";

                                btnDesgloseEmpElec.Visible = false;
                            }
                        }
                        else
                        {
                            log.Info("C3 |USUARIO: " + sUser + " |CONTRASENA: " + sPassword + "| CUENTA_CONTRATO: " + sCodContrato + " |MENSAJE: " + sErrType + " - " + sErrMessage + " |NOMBRE: " + sFormattedName + " |TOTAL: " + sTotOpen + " |FECHA_HORA:" + System.DateTime.Now);
                            OKMessageBox1.ShowMessage(sErrMessage, "MENSAJE ERROR");

                            lblErrorWS.Text = "0";
                            lblNumContrato.Text = null;
                            lblNombre.Text = null;
                            lblMonTotPartAbiertas.Text = null;
                            lblMonTotPartAbierVen.Text = null;
                            TabContainer1.Enabled = false;

                            lblSMSNumContrato.ForeColor = System.Drawing.Color.Red;
                            lblSMSNumContrato.Text = "# Contrato INCORRECTO...";

                            btnDesgloseEmpElec.Visible = false;
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sExceptionWS, "Exception WS: CONSULTA");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("El Número Contrato Ingresado es incorrecto <br>" +
                                              "Para realizar las consultas y pagos se puede hacer con el número de contrato el cual tiene 12 dígitos.");
                    lblErrorWS.Text = "0";
                    lblNumContrato.Text = null;
                    lblNombre.Text = null;
                    lblMonTotPartAbiertas.Text = null;
                    lblMonTotPartAbierVen.Text = null;
                    TabContainer1.Enabled = false;

                    lblSMSNumContrato.ForeColor = System.Drawing.Color.Red;
                    lblSMSNumContrato.Text = "# Contrato INCORRECTO...";

                    btnDesgloseEmpElec.Visible = false;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar el Número de Contrato...");
                lblErrorWS.Text = "0";
                lblNumContrato.Text = null;
                lblNombre.Text = null;
                lblMonTotPartAbiertas.Text = null;
                lblMonTotPartAbierVen.Text = null;
                TabContainer1.Enabled = false;

                lblSMSNumContrato.ForeColor = System.Drawing.Color.Red;
                lblSMSNumContrato.Text = "# Contrato INCORRECTO...";

                btnDesgloseEmpElec.Visible = false;
            }
        }
        catch (Exception ex)
        {
            lblErrorWS.Text = "0";
            lblNumContrato.Text = null;
            lblNombre.Text = null;
            lblMonTotPartAbiertas.Text = null;
            lblMonTotPartAbierVen.Text = null;
            TabContainer1.Enabled = false;

            btnDesgloseEmpElec.Visible = false;

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: CARGAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }


    void CargarDatosReimprime()
    {
        try
        {
            sVariables();
            lblErrorWS.Text = null;
            lblSMSNumContrato.Text = null;
            lblNombre.Text = null;
            lblNumContrato.Text = null;
            lblMonTotPartAbiertas.Text = null;
            lblMonTotPartAbierVen.Text = null;

            if (txtCuentaContrato.Text.Length != 0)
            {
                if (txtCuentaContrato.Text.Length == 12)
                {
                    string sTipoErrorFact, sErrorFact;

                    string sIden, sAccID, sReference, sFormattedName, sCodCompany, sBussArea, sTotOpen, sTotOverdue;
                    string sErrType, sErrID, sErrNumber, sErrMessage, sErrLogNo, sErrLogMsgNo, sErrMsgV1, sErrMsgV2, sErrMsgV3, sErrMsgV4,
                           sErrParameter, sErrField, sErrSystem, sExceptionWS;
                    int sErrRow;
                    DateTime sFecActual;

                    sFecActual = System.DateTime.Now;
                    sIden = ((objUsario)Session["usuarios"]).SNomEmp; ;

                    Datos.ConsultPatidasAbiertas(sUser, sPassword, sIden, sFecActual, lblCodCaja.Text, lblCodEmpresa.Text, txtCuentaContrato.Text,TIMEOUT,
                                                 out sAccID, out sReference, out sFormattedName, out sCodCompany, out sBussArea, out sTotOpen, out sTotOverdue,
                                                 out sErrType, out sErrID, out sErrNumber, out sErrMessage, out sErrLogNo, out sErrLogMsgNo, out sErrMsgV1,
                                                 out sErrMsgV2, out sErrMsgV3, out sErrMsgV4, out sErrParameter, out sErrRow, out sErrField, out sErrSystem, out sExceptionWS);

                    if (sExceptionWS.Length == 0)
                    {
                        if (sErrType == "")
                        {
                            lblErrorWS.Text = "1";
                            lblNumContrato.Text = sAccID;
                            lblNombre.Text = sFormattedName;
                            lblSaldoPenImprime.Text = sTotOpen;
                            lblMonTotPartAbierVen.Text = sTotOverdue;
                            lblPartyRef.Text = sReference;

                            lblSMSNumContrato.ForeColor = System.Drawing.Color.Green;
                            lblSMSNumContrato.Text = "# Contrato CORRECTO...";

                            TabContainer1.Enabled = true;

                            btnDesgloseEmpElec.Visible = true;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sErrMessage, "MENSAJE ERROR");

                            lblErrorWS.Text = "0";
                            lblNumContrato.Text = null;
                            lblNombre.Text = null;
                            lblMonTotPartAbiertas.Text = null;
                            lblMonTotPartAbierVen.Text = null;
                            TabContainer1.Enabled = false;

                            lblSMSNumContrato.ForeColor = System.Drawing.Color.Red;
                            lblSMSNumContrato.Text = "# Contrato INCORRECTO...";

                            btnDesgloseEmpElec.Visible = false;
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sExceptionWS, "Exception WS: CONSULTA");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("El Número Contrato Ingresado es incorrecto <br>" +
                                              "Para realizar las consultas y pagos se puede hacer con el número de contrato el cual tiene 12 dígitos.");
                    lblErrorWS.Text = "0";
                    lblNumContrato.Text = null;
                    lblNombre.Text = null;
                    lblMonTotPartAbiertas.Text = null;
                    lblMonTotPartAbierVen.Text = null;
                    TabContainer1.Enabled = false;

                    lblSMSNumContrato.ForeColor = System.Drawing.Color.Red;
                    lblSMSNumContrato.Text = "# Contrato INCORRECTO...";

                    btnDesgloseEmpElec.Visible = false;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar el Número de Contrato...");
                lblErrorWS.Text = "0";
                lblNumContrato.Text = null;
                lblNombre.Text = null;
                lblMonTotPartAbiertas.Text = null;
                lblMonTotPartAbierVen.Text = null;
                TabContainer1.Enabled = false;

                lblSMSNumContrato.ForeColor = System.Drawing.Color.Red;
                lblSMSNumContrato.Text = "# Contrato INCORRECTO...";

                btnDesgloseEmpElec.Visible = false;
            }
        }
        catch (Exception ex)
        {
            lblErrorWS.Text = "0";
            lblNumContrato.Text = null;
            lblNombre.Text = null;
            lblMonTotPartAbiertas.Text = null;
            lblMonTotPartAbierVen.Text = null;
            TabContainer1.Enabled = false;

            btnDesgloseEmpElec.Visible = false;

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: CARGAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    void BusquedaMultiple()
    {
        sVariables();
        DataSet ds = new DataSet();
        string sIden, sAccID, sReference, sFormattedName, sCodCompany, sBussArea, sTotOpen, sTotOverdue;
        string sErrType, sErrID, sErrNumber, sErrMessage, sErrLogNo, sErrLogMsgNo, sErrMsgV1, sErrMsgV2, sErrMsgV3, sErrMsgV4,
               sErrParameter, sErrField, sErrSystem;
        int sErrRow;
        DateTime sFecActual;

        sFecActual = System.DateTime.Now;
        sIden = "COOP_CREA";


        DataTable dtDatos = new DataTable("DATOS");
        DataColumn columds1 = dtDatos.Columns.Add("CUENTA", typeof(string));

        DataRow rowds = dtDatos.NewRow();
        for (int i = 0; i < 2; i++)
        {
            rowds["CUENTA"] = "";
        }

        rowds["CUENTA"] = "0504805198";
        dtDatos.Rows.Add(rowds);

        DataRow rowds1 = dtDatos.NewRow();
        rowds1["CUENTA"] = "0504971321";
        dtDatos.Rows.Add(rowds1);


        ds.Tables.Add(dtDatos);


        Datos.ConsultMultiple(sUser, sPassword, sIden, sFecActual, lblCodCaja.Text, lblCodEmpresa.Text, txtCuentaContrato.Text, ds,
                                                out sAccID, out sReference, out sFormattedName, out sCodCompany, out sBussArea, out sTotOpen, out sTotOverdue,
                                                out sErrType, out sErrID, out sErrNumber, out sErrMessage, out sErrLogNo, out sErrLogMsgNo, out sErrMsgV1,
                                                out sErrMsgV2, out sErrMsgV3, out sErrMsgV4, out sErrParameter, out sErrRow, out sErrField, out sErrSystem);
    }

    void CierreCaja()
    {
        string sMensajeErrorAudi, sEtiquetaAudi;
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            string sPVError, sError;
            sVariables();
            if (txtMontoCierre.Text.Length != 0)
            {
                string Tipo, Ident, Numero, Mensaje, Logo_no, Log_msg_no, Message_v1, Message_v2, Message_v3, Message_v4, Parametro, sROW, Field, Sistema;
                DateTime dFechaActual = System.DateTime.Now;
                string TipoMoneda, sIDEN, GrupoIden;

                string sMontoRecaudado, sMonRecaEsp, sNumTotPagos, sNumTotPagEsp;

                Decimal Monto = Convert.ToDecimal(txtMontoCierre.Text);
                sIDEN = ((objUsario)Session["usuarios"]).SNomEmp;
                TipoMoneda = "USD";
                GrupoIden = txtGrupOffiInternaCajaInt.Text + "-" + txtFecAgruPagos.Text + txtNumGrup.Text;

                Datos.CerrarCaja(sUser, sPassword, sIDEN, dFechaActual, lblCodCaja.Text, lblCodEmpresa.Text, GrupoIden, Monto, TipoMoneda, dFechaActual,
                                 out Tipo, out Ident, out Numero, out Mensaje, out Logo_no, out Log_msg_no, out Message_v1, out Message_v2, out Message_v3,
                                 out Message_v4, out Parametro, out sROW, out Field, out Sistema,
                                 out sMontoRecaudado, out sMonRecaEsp, out sNumTotPagos, out sNumTotPagEsp
                                 );

                if (Mensaje.Length == 0)
                {
                    string sMensajeError = "";
                    if ((new clsCoopFunciones(objGen)).GeneraCierreCaja(((objUsario)Session["usuarios"]).SCodigoUser, out sPVError, out sError))
                    {
                        if (sPVError.Length != 0)
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: CIERRE CAJA", sPVError + "El Cierre se Realizo Exitosamente: Monto Recaudado: " + sMontoRecaudado + " Número Total de Pagos: " + sNumTotPagos, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CIERRE CAJA");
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
                            OKMessageBox1.ShowMessage("El Cierre se Realizo Exitosamente.<br>" +
                                                  "Monto Recaudado: " + sMontoRecaudado + "<br>" +
                                                  "Número Total de Pagos: " + sNumTotPagos);
                        }
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: CIERRE CAJA", sError + "El Cierre se Realizo Exitosamente: Monto Recaudado: " + sMontoRecaudado + " Número Total de Pagos: " + sNumTotPagos, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CIERRE CAJA");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }

                    /*if (sMensajeError.Length == 0)
                    {
                        (new clsValidacion()).GuardarAuditoriaSistema((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], "SRP2_RE_EMP_ELEC", "RecaudacionMultipleEmpresaElectrica", "CIERRE CAJA",
                             "El Cierre se Realizo Exitosamente: Monto Recaudado: " + sMontoRecaudado + " Número Total de Pagos: " + sNumTotPagos + " Codigo Usuario: " + ((objUsario)Session["usuarios"]).SCodigoUser + " " + "Codigo sucursal: " + ((objUsario)Session["usuarios"]).SCodSuc + " Fecha: " + System.DateTime.Now.ToString(), out sMensajeErrorAudi, out sEtiquetaAudi);

                        OKMessageBox1.ShowMessage("El Cierre se Realizo Exitosamente.<br>" +
                                                  "Monto Recaudado: " + sMontoRecaudado + "<br>" +
                                                  "Número Total de Pagos: " + sNumTotPagos);
                    }
                    else
                    {
                        (new clsValidacion()).GuardarAuditoriaSistema((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], "SRP2_RE_EMP_ELEC", "RecaudacionMultipleEmpresaElectrica", "CIERRE CAJA",
                            "El Cierre de la Empresas Eléctrica se realizo exitosamente, pero existe un error al momento de guardar la información. Por favor informar a sistemas. " + sMensajeError + "Codigo Usuario: " + ((objUsario)Session["usuarios"]).SCodigoUser + " " + "Codigo sucursal: " + ((objUsario)Session["usuarios"]).SCodSuc + " Fecha: " + System.DateTime.Now.ToString(), out sMensajeErrorAudi, out sEtiquetaAudi);

                        OKMessageBox1.ShowMessage("El Cierre de la Empresas Eléctrica se realizo exitosamente, pero existe un error al momento de guardar la información. Por favor informar a sistemas.<br>" +
                                                  "ERROR : " + sMensajeError);
                    }*/
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: CIERRE CAJA", Mensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CIERRE CAJA");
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
                (new clsValidacion()).GuardarAuditoriaSistema((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], "SRP2_RE_EMP_ELEC", "RecaudacionMultipleEmpresaElectrica", "CIERRE CAJA", "Tiene que Ingresar el Monto para el Cierre de Caja...", out sMensajeErrorAudi, out sEtiquetaAudi);
                OKMessageBox1.ShowMessage("Tiene que Ingresar el Monto para el Cierre de Caja...");
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: CIERRE CAJA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CIERRE CAJA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void AnulaCionCierreCaja()
    {
        string sMensajeErrorAudi, sEtiquetaAudi;
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            string sPVError, sError;

            sVariables();
            if (txtMontoAnulaCierreCaja.Text.Length != 0)
            {
                string Tipo, Ident, Numero, Mensaje, Logo_no, Log_msg_no, Message_v1, Message_v2, Message_v3, Message_v4, Parametro, sROW, Field, Sistema;
                string Moneda = "USD", GrupoIden, sIDEN;
                DateTime sFechaActual;
                Decimal Monto;

                sIDEN = ((objUsario)Session["usuarios"]).SNomEmp;
                sFechaActual = System.DateTime.Now;
                Monto = Convert.ToDecimal(txtMontoAnulaCierreCaja.Text);

                GrupoIden = txtGrupOffiInternaCajaInt.Text + "-" + txtFecAgruPagos.Text + txtNumGrup.Text;

                Datos.CierreCajaAnulacion(sUser, sPassword, sIDEN, sFechaActual, lblCodCaja.Text, lblCodEmpresa.Text, GrupoIden, Monto, Moneda,
                                          out Tipo, out Ident, out Numero, out Mensaje, out Logo_no, out Log_msg_no, out Message_v1, out Message_v2, out Message_v3,
                                          out Message_v4, out Parametro, out sROW, out Field, out Sistema);
                if (Mensaje.Length == 0)
                {
                    string sMensajeError = "";
                    if ((new clsCoopFunciones(objGen)).AnulaCierreCaja(System.DateTime.Now.ToString("dd/MM/yyyy"), out sPVError, out sError))
                    {
                        if (sPVError.Length != 0)
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: ANULACION DEL CIERRE DE CAJA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ANULACION DEL CIERRE DE CAJA");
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
                            (new clsValidacion()).GuardarAuditoriaSistema((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], "SRP2_RE_EMP_ELEC", "RecaudacionMultipleEmpresaElectrica", "ANULACION CAJA",
                                            "Codigo Usuario: " + ((objUsario)Session["usuarios"]).SCodigoUser + " " + "Codigo sucursal: " + ((objUsario)Session["usuarios"]).SCodSuc + " Fecha: " + System.DateTime.Now.ToString() + " ANULACION EXISTOSO", out sMensajeErrorAudi, out sEtiquetaAudi);

                            OKMessageBox1.ShowMessage("La Anulación del Cierre de Caja se Realizo Exitosamente.");
                        }
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: ANULACION DEL CIERRE DE CAJA", "" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ANULACION DEL CIERRE DE CAJA");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }


                    /*if (sMensajeError.Length == 0)
                    {
                        (new clsValidacion()).GuardarAuditoriaSistema((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], "SRP2_RE_EMP_ELEC", "RecaudacionMultipleEmpresaElectrica", "ANULACION CAJA",
                                            "Codigo Usuario: " + ((objUsario)Session["usuarios"]).SCodigoUser + " " + "Codigo sucursal: " + ((objUsario)Session["usuarios"]).SCodSuc + " Fecha: " + System.DateTime.Now.ToString() + " ANULACION EXISTOSO", out sMensajeErrorAudi, out sEtiquetaAudi);

                        OKMessageBox1.ShowMessage("La Anulación del Cierre de Caja se Realizo Exitosamente.");
                    }
                    else
                    {
                        (new clsValidacion()).GuardarAuditoriaSistema((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], "SRP2_RE_EMP_ELEC", "RecaudacionMultipleEmpresaElectrica", "ANULACION CAJA",
                                            "Codigo Usuario: " + ((objUsario)Session["usuarios"]).SCodigoUser + " " + "Codigo sucursal: " + ((objUsario)Session["usuarios"]).SCodSuc + " Fecha: " + System.DateTime.Now.ToString() + " ANULACION CON ERROR " + sMensajeError, out sMensajeErrorAudi, out sEtiquetaAudi);

                        OKMessageBox1.ShowMessage("La Anulación del Cierre de Caja se Realizo Exitosamente. pero existe un error al momento de guardar la información. Por favor informar a sistemas" + "<br>" +
                           sMensajeError);
                    }*/
                }
                else
                {
                    (new clsValidacion()).GuardarAuditoriaSistema((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], "SRP2_RE_EMP_ELEC", "RecaudacionMultipleEmpresaElectrica", "ANULACION CAJA",
                                            "Codigo Usuario: " + ((objUsario)Session["usuarios"]).SCodigoUser + " " + "Codigo sucursal: " + ((objUsario)Session["usuarios"]).SCodSuc + " Fecha: " + System.DateTime.Now.ToString() + " MENSAJE EMPRESA ELECTRICA " + Mensaje, out sMensajeErrorAudi, out sEtiquetaAudi);

                    OKMessageBox1.ShowMessage(Mensaje);
                }
            }
            else
            {
                (new clsValidacion()).GuardarAuditoriaSistema((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], "SRP2_RE_EMP_ELEC", "RecaudacionMultipleEmpresaElectrica", "ANULACION CAJA",
                                             "Tiene que Ingrear el Monto para Realizar la Anulación del Cierre de Caja...", out sMensajeErrorAudi, out sEtiquetaAudi);

                OKMessageBox1.ShowMessage("Tiene que Ingrear el Monto para Realizar la Anulación del Cierre de Caja...");
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: ANULACION DEL CIERRE DE CAJA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ANULACION DEL CIERRE DE CAJA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void DetalleFactura(string sCuentaContrato, out string sTipoError, out string sError)
    {
        try
        {
            sVariables();
            sTipoError = "";
            sError = "";
            string sIDEN;
            DateTime sFechaActual;
            sIDEN = ((objUsario)Session["usuarios"]).SNomEmp;
            sFechaActual = System.DateTime.Now;

            string sErrorType, sErrorID, sNumError, sMessageError, sLog_No, sLog_Msg_NO, sMessage_v1, sMessage_v2, sMessage_v3, sMessage_v4, sParameter, sField, sSystem;
            int sRow;

            string sCuentaActiva, sNumMedidor, sDirServicio, sDirDistrCant, sClienteHorario;
            decimal dValComsumoKWH, dLecActual, dMontoEnergia, dMontoSubsidios, dMontoComerci, dMontoAlumbrado, dTotSerElecyAlumPub,
                    dTotPendientes, dMontoBomberos, dMontoBasura, dTotTerceros, dTotElectricidad, dTotPagar, dMontoCoccionElec, dMontoCalenAgua, dMontoTarifaElec, dMontoTariDignidad;
            int intMesesPedientes;

            Datos.DetalleUltFactura(sUser, sPassword, sIDEN, sFechaActual, lblCodCaja.Text, lblCodEmpresa.Text, sCuentaContrato,
                                    out sErrorType, out sErrorID, out sNumError, out sMessageError, out sLog_No, out sLog_Msg_NO, out sMessage_v1,
                                    out sMessage_v2, out sMessage_v3, out sMessage_v4, out sParameter, out sRow, out sField, out sSystem,

                                    out sCuentaActiva, out sNumMedidor, out sDirServicio, out sDirDistrCant, out dValComsumoKWH, out dLecActual, out sClienteHorario, out intMesesPedientes,
                                    out dMontoEnergia, out dMontoSubsidios, out dMontoComerci, out dMontoAlumbrado, out dTotSerElecyAlumPub, out dTotPendientes, out dMontoBomberos,
                                    out dMontoBasura, out dTotTerceros, out dTotElectricidad, out dTotPagar, out dMontoCoccionElec, out dMontoCalenAgua, out dMontoTarifaElec, out dMontoTariDignidad);
            if (sErrorType == "")
            {
                lblCuentaActivaEmpElec.Text = sCuentaActiva;
                lblNumMedidor.Text = sNumMedidor;
                lblDirServicio.Text = sDirServicio;
                lblDirDistritoCanton.Text = sDirDistrCant;
                lblValConsumoKWH.Text = Convert.ToDecimal(dValComsumoKWH).ToString("#####0.00");
                lblLecturaActual.Text = Convert.ToDecimal(dLecActual).ToString("#####0.00");
                lblCliHorario.Text = sClienteHorario;
                lblMesesPendientes.Text = intMesesPedientes.ToString();
                lblMontEnergia.Text = Convert.ToDecimal(dMontoEnergia).ToString("#####0.00");
                lblMontoSubsidios.Text = Convert.ToDecimal(dMontoSubsidios).ToString("#####0.00");
                lblMontoComercializacion.Text = Convert.ToDecimal(dMontoComerci).ToString("#####0.00");
                lblMontoAlumPub.Text = Convert.ToDecimal(dMontoAlumbrado).ToString("#####0.00");
                lblTotServiElecAlumPub.Text = Convert.ToDecimal(dTotSerElecyAlumPub).ToString("#####0.00");
                lblTotValPendientes.Text = Convert.ToDecimal(dTotPendientes).ToString("#####0.00");
                lblMontoContriBomberos.Text = Convert.ToDecimal(dMontoBomberos).ToString("#####0.00");
                lblMontoTasaRecoBasura.Text = Convert.ToDecimal(dMontoBasura).ToString("#####0.00");
                lblTotValRecuaTerceros.Text = Convert.ToDecimal(dTotTerceros).ToString("#####0.00");
                lblTotRubElectricos.Text = Convert.ToDecimal(dTotElectricidad).ToString("#####0.00");


                lblTotPagarRubElecTerceros.Text = Convert.ToDecimal(Convert.ToDecimal(dTotPagar) + Convert.ToDecimal(lblValorPor.Text)).ToString("#####0.00");


                lblMontoSubsidiosCocELectrica.Text = Convert.ToDecimal(dMontoCoccionElec).ToString("#####0.00");
                lblMontoSubCalenAgua.Text = Convert.ToDecimal(dMontoCalenAgua).ToString("#####0.00");
                lblMontoSubTariElec.Text = Convert.ToDecimal(dMontoTarifaElec).ToString("#####0.00");
                lblMontoSubTarifaDignidad.Text = Convert.ToDecimal(dMontoTariDignidad).ToString("#####0.00");
            }
            else
            {
                sTipoError = sErrorType;
                sError = sMessageError;
                return;
            }
        }
        catch (Exception ex)
        {
            sTipoError = "";
            sError = "Exception : CARGAR DATOS DE FACTURA <br>" + ex;
            return;
        }
    }

    //****************************FIN FUNCIONES PARA EL CONSUMO DE LOS WEB SERVICES DE RECAUDACION DE LA EMPRESA ELECTRICA********************************
    //*************************************************************************************************************************************************

    //*************************************************************************************************************************************************
    //*********************************************FUNCIONES PARA EL INGRESO DE LAS TRANSACCIONES EN LA BASE DE DATOS***************************

    void GuardarTransaRecuaPub()
    {
        try
        {
            string sPVError, sError, sFormaPago, TransaIden, sEstado, sValComision, sValPor, sDecripBanco, sCodPais;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            sFormaPago = "";
            sValComision = "";
            sValPor = "";
            sDecripBanco = "";
            sCodPais = "";

            if (lblAccion.Text == "GRABAR")
            {
                sEstado = "N";
            }
            else
            {
                sEstado = "E";
            }
            if (lblTipoProceso.Text == "C")
            {
                TransaIden = "0";
                sDecripBanco = "";
                sCodPais = "";
                lblNumTransa.Text = null;
                lblNumTransaInt.Text = null;
                txtObsPagoEfec.Text = null;
                txtIdCheque.Text = null;
                txtIdInterBanco.Text = null;
                txtMontoPagar.Text = null;
                txtCodBanco.Text = "0";
            }
            else
            {
                TransaIden = txtPid.Text + "-" + txtOffiIntTransaCajInt.Text + "-" + txtIDFechaTransa.Text + "-" + txtNumPagoTransa.Text;

                sValComision = lblValorPor.Text;
                sValPor = lblTipValPor.Text;

                if (rblPagoEfectivo.Checked == true)
                {
                    sFormaPago = "EFECTIVO";
                }

                if (rblPagoCheque.Checked == true)
                {
                    sFormaPago = "CHEQUE";

                    sDecripBanco = ddlBancos.SelectedItem.ToString();
                    sCodPais = txtCodigoPais.Text;
                }
            }

            if ((new clsCoopFunciones(objGen)).GrabarTransaIP(lblAccion.Text, lblPartyRef.Text, lblNumContrato.Text, "1", txtMontoPagar.Text, sValComision, sValPor,
                                                              objUse.SCodigoUser, objUse.SCodSuc, objUse.SCodAge, objUse.SCodigoEmp, lblTipoProceso.Text, sFormaPago,
                                                              lblNumTransaInt.Text, TransaIden, txtObsPagoEfec.Text, sEstado, txtIdCheque.Text, txtCodBanco.Text,
                                                              sDecripBanco, txtIdInterBanco.Text, sCodPais, lblNumCuentaIP.Text, lblCodConcepIngreIP.Text, lblPartyRef.Text, lblNombre.Text,
                                                              lblMontoPagaIP.Text, lblCodMovimiento.Text, txtGrupOffiInternaCajaInt.Text + "-" + txtFecAgruPagos.Text + txtNumGrup.Text, lblItemText.Text,
                                                              lblCuentaActivaEmpElec.Text, lblNumMedidor.Text, lblDirServicio.Text, lblDirDistritoCanton.Text, lblValConsumoKWH.Text, lblLecturaActual.Text,
                                                              lblCliHorario.Text, lblMesPagoDet.Text, lblMontEnergia.Text, lblMontoSubsidios.Text, lblMontoComercializacion.Text, lblMontoAlumPub.Text,
                                                              lblTotServiElecAlumPub.Text, lblTotValPendientes.Text, lblMontoContriBomberos.Text, lblMontoTasaRecoBasura.Text, lblTotValRecuaTerceros.Text, lblTotRubElectricos.Text,
                                                              lblTotPagarRubElecTerceros.Text, lblMontoSubsidiosCocELectrica.Text, lblMontoSubCalenAgua.Text, lblMontoSubTariElec.Text, lblMontoSubTarifaDignidad.Text,
                                                              txtcedulaSocio.Text, txtTelefonoSocio.Text, txtNomBeneficiario.Text, txtEmailBeneficiario.Text, txtCodSocioBene.Text, ddlSocio.Text, lblCodTransaOTComi.Text, ddlTipoIdentificacion.SelectedValue, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: GUARDAR TRANSA. IP", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR TRANSA. IP");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: GUARDAR TRANSA. IP", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR TRANSA. IP");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: GUARDAR TRANSA. IP", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR TRANSA. IP");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void ValidaCedulaRUC(string CedulaRUC, out string Error)
    {
        string spverr, sError;
        Error = "";
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        if (CedulaRUC == "9999999999999")
        {
            return;
        }

        if (CedulaRUC.Length != 0)
        {
            if (CedulaRUC.Trim().Length <= 10)
            {
                try
                {
                    bool b = (new clsCoopFunciones(objGen)).ValidaRUC_ID(CedulaRUC, out spverr, out sError);
                    if (spverr.Trim().Length != 0)
                    {
                        Error = "MENSAJE BD : VALIDA CÉDULA <br>" + spverr;
                        return;
                    }

                    if (sError.Length != 0)
                    {
                        Error = "ERROR : VALIDA CÉDULA <br>" + sError;
                        return;
                    }
                }
                catch (Exception ex)
                {
                    Error = "Exception : VALIDA IDENTIFICACIÓN CEDULA <br>" + ex;
                    return;
                }
            }
            else
            {
                try
                {
                    //VALIDA RUC
                    bool b = (new clsCoopFunciones(objGen)).ValidaRUC_ID(CedulaRUC, out spverr, out sError);

                    if (spverr.Trim().Length != 0)
                    {
                        Error = "MENSAJE BD : VALIDA RUC <br>" + spverr;
                        return;
                    }

                    if (sError.Length != 0)
                    {
                        Error = "ERROR : VALIDA RUC <br>" + sError;
                        return;
                    }
                }
                catch (Exception ex)
                {
                    Error = "Exception : VALIDA IDENTIFICACIÓN RUC<br>" + ex;
                    return;
                }
            }
        }
        else
        {
            Error = "Tiene que ingresar le Número de la Cédula...";
            return;
        }
    }

    void DatosBeneficiario()
    {
        try
        {
            ddlSocio.Enabled = true;
            string PV_Error, sError;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            if (lblNumContrato.Text.Length != 0)
            {
                if (ddlSocio.SelectedValue == "N")
                    txtcedulaSocio.Text = null;


                DataSet ds = (new clsCoopFunciones(objGen)).BuscaBeneficiario(lblNumContrato.Text, txtcedulaSocio.Text, out PV_Error, out sError);
                if (sError.Length == 0)
                {
                    if (PV_Error.Length == 0)
                    {
                        if (ds.Tables.Count != 0)
                        {
                            if (ds.Tables[0].Rows.Count != 0)
                            {
                                if (ds.Tables[0].Rows[0]["ID_BENEFICIARIO"].ToString().Trim() == "2222222222")
                                {
                                    txtNomBeneficiario.Text = null;
                                    txtCodSocioBene.Text = null;
                                    ddlSocio.SelectedValue = "N";
                                    ddlSocio_SelectedIndexChanged(null, null);
                                    ddlSocio.Enabled = false;
                                    txtTelefonoSocio.Text = null;
                                    txtEmailBeneficiario.Text = null;

                                    OKMessageBox1.ShowMessage("Verificar el Número Identificación '2222222222' no es correcto...  Ingresar nuevamente.!");
                                }
                                else
                                {
                                    lblExclusionComision.Text = ds.Tables[0].Rows[0]["exclusion_comision"].ToString();
                                    txtcedulaSocio.Text = ds.Tables[0].Rows[0]["ID_BENEFICIARIO"].ToString();
                                    txtNomBeneficiario.Text = ds.Tables[0].Rows[0]["NOMBRES_BENEFICIARIO"].ToString();
                                    txtCodSocioBene.Text = ds.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();

                                    if (ds.Tables[0].Rows[0]["TIPO_IDENTIFICACION"].ToString().Length != 0)
                                    {
                                        ddlTipoIdentificacion.SelectedValue = ds.Tables[0].Rows[0]["TIPO_IDENTIFICACION"].ToString();

                                        //if (Convert.ToDecimal(ddlTipoIdentificacion.SelectedValue) == 07)
                                        //{
                                        //    ddlTipoIdentificacion_SelectedIndexChanged(null, null);
                                        //}

                                    }
                                    else
                                    {
                                        if (ds.Tables[0].Rows[0]["TIPO_IDENTIFICACION"].ToString().Length == 0)
                                        {
                                            OKMessageBox1.ShowMessage("Verificar que el Tipo de Identificación corresponda con el número de identificacion..");
                                        }
                                    }
                                    try
                                    {
                                        ddlSocio.SelectedValue = ds.Tables[0].Rows[0]["SOCIO"].ToString();
                                        if (ddlSocio.SelectedValue == "N")
                                        {
                                            ddlSocio_SelectedIndexChanged(null, null);
                                            ddlSocio.Enabled = false;
                                        }

                                        if (ddlSocio.SelectedValue == "S")
                                        {
                                            ddlSocio.SelectedValue = "S";
                                            ddlSocio_SelectedIndexChanged(null, null);
                                            ddlSocio.Enabled = false;
                                        }


                                    }
                                    catch (Exception ex)
                                    {
                                        ddlSocio.SelectedValue = "0";
                                    }
                                    txtTelefonoSocio.Text = ds.Tables[0].Rows[0]["TELEFONO_BENEFICIARIO"].ToString();
                                    txtEmailBeneficiario.Text = ds.Tables[0].Rows[0]["EMAIL_BENEFICIARIO"].ToString();
                                }

                            }
                            else
                            {
                                txtNomBeneficiario.Text = null;
                                txtCodSocioBene.Text = null;
                                ddlSocio.SelectedValue = "N";
                                ddlSocio_SelectedIndexChanged(null, null);
                                ddlSocio.Enabled = false;
                                txtTelefonoSocio.Text = null;
                                txtEmailBeneficiario.Text = null;
                            }
                        }
                        else
                        {
                            txtcedulaSocio.Text = null;
                            txtNomBeneficiario.Text = null;
                            txtCodSocioBene.Text = null;
                            ddlSocio.SelectedIndex = 0;
                            txtTelefonoSocio.Text = null;
                            txtEmailBeneficiario.Text = null;
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(PV_Error, "MENSAJE BD : CARGAR DATOS DEL BENEFICIARIO");
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: CARGAR DATOS DEL BENEFICIARIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS DEL BENEFICIARIO");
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
                OKMessageBox1.ShowMessage("No existe la cuenta contrato revisar los Datos..");
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: CARGAR DATOS DEL BENEFICIARIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS DEL BENEFICIARIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void RecuperaDatos(string sCodMovi)
    {
        string PV_Error, sError;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet ds = (new clsCoopFunciones(objGen)).BuscaDatosTransa(sCodMovi, out PV_Error, out sError);
        if (sError.Length == 0)
        {
            if (PV_Error.Length == 0)
            {
                lblNombre.Text = ds.Tables[0].Rows[0]["REFERENCIA_TEXTO_RECAUDACION"].ToString();
                lblNumContrato.Text = ds.Tables[0].Rows[0]["CODIGO_CONTRATO"].ToString();
                lblMonTotPartAbiertas.Text = ds.Tables[0].Rows[0]["VALOR_RECAUDACION"].ToString();
                lblMontoPagaIP.Text = ds.Tables[0].Rows[0]["VALOR_RECAUDACION"].ToString();
                lblValorPor.Text = ds.Tables[0].Rows[0]["VALOR_COMISION"].ToString();
                lblTotPagar.Text = ds.Tables[0].Rows[0]["VALOR"].ToString();//Convert.ToDecimal(Convert.ToDecimal(lblMonTotPartAbiertas.Text) + Convert.ToDecimal(lblValorPor.Text)).ToString("#####0.00");

                //*****DATOS DE BENEFICIARIO*****
                ddlTipoIdentificacion.SelectedValue = ds.Tables[0].Rows[0]["TIPO_IDENTIFICACION"].ToString();
                txtcedulaSocio.Text = ds.Tables[0].Rows[0]["ID_BENEFICIARIO"].ToString();
                txtNomBeneficiario.Text = ds.Tables[0].Rows[0]["NOMBRES_BENEFICIARIO"].ToString();
                txtCodSocioBene.Text = ds.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();
                ddlSocio.SelectedValue = ds.Tables[0].Rows[0]["SOCIO"].ToString();
                txtTelefonoSocio.Text = ds.Tables[0].Rows[0]["TELEFONO_BENEFICIARIO"].ToString();
                txtEmailBeneficiario.Text = ds.Tables[0].Rows[0]["EMAIL_BENEFICIARIO"].ToString();

                //**************FIN DATOS DEL BENEFICIARIO*****

                //********DATOS DEL SUMINISTRO DEL SERVICIO ELECTRICO*****
                lblCuentaActivaEmpElec.Text = ds.Tables[0].Rows[0]["CUENTA_ACTIVA"].ToString();
                lblDirServicio.Text = ds.Tables[0].Rows[0]["DIRECCION_SERVICIO"].ToString();
                lblDirDistritoCanton.Text = ds.Tables[0].Rows[0]["DIR_DISTRITO_CANTON"].ToString();
                lblCliHorario.Text = ds.Tables[0].Rows[0]["CLIENTE_HORARIO"].ToString();

                lblNumMedidor.Text = ds.Tables[0].Rows[0]["NUMERO_MEDIDOR"].ToString();
                lblLecturaActual.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["LECTURA_ACTUAL"].ToString()).ToString("#####0.00");
                lblValConsumoKWH.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["VAL_CONSUMO_KWH"].ToString()).ToString("#####0.00");

                lblMesesPendientes.Text = ds.Tables[0].Rows[0]["MESES_PENDIENTES"].ToString();
                lblMontEnergia.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_ENERGIA"].ToString()).ToString("#####0.00");
                lblMontoSubsidios.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_SUBSIDIOS"].ToString()).ToString("#####0.00");
                lblMontoComercializacion.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_COMERCIALIZACION"].ToString()).ToString("#####0.00");
                lblMontoAlumPub.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_ALUMBRADO"].ToString()).ToString("#####0.00");
                lblTotServiElecAlumPub.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["TOT_SER_ELEC_ALUM_PUB"].ToString()).ToString("#####0.00");
                lblTotValPendientes.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["TOTAL_PENDIENTES"].ToString()).ToString("#####0.00");
                lblTotRubElectricos.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["TOTAL_ELECTRICIDAD"].ToString()).ToString("#####0.00");

                lblMontoContriBomberos.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_BOMBEROS"].ToString()).ToString("#####0.00");
                lblMontoTasaRecoBasura.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_BASURA"].ToString()).ToString("#####0.00");
                lblTotValRecuaTerceros.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["TOTAL_TERCEROS"].ToString()).ToString("#####0.00");

                lblMontoSubsidiosCocELectrica.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_COCCION_ELECTRICA"].ToString()).ToString("#####0.00");
                lblMontoSubCalenAgua.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_CALENTAMIENTO_AGUA"].ToString()).ToString("#####0.00");
                lblMontoSubTariElec.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_TARIFA_ELECTRICA"].ToString()).ToString("#####0.00");
                lblMontoSubTarifaDignidad.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_TARIFA_DIGNIDAD"].ToString()).ToString("#####0.00");

                lblTotPagarRubElecTerceros.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["TOTAL_PAGAR"].ToString()).ToString("#####0.00");

                btnDesgloseEmpElec.Visible = true;
            }
            else
            {
                OKMessageBox1.ShowMessage(PV_Error, "MENSAJE BD : RECUPERA DATOS");
            }
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: RECUPERA DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RECUPERA DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void RecuperaDatosPago(string sCodMovi)
    {
        try
        {
            //---RECUPERAR
            string PV_Error, sError;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = (new clsCoopFunciones(objGen)).BuscaDatosTransa(sCodMovi, out PV_Error, out sError);
            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {
                    string sIdTransaccionIP;
                    txtCuentaContrato.Text = ds.Tables[0].Rows[0]["CODIGO_CONTRATO"].ToString();
                    CargarDatosReimprime();
                    sIdTransaccionIP = ds.Tables[0].Rows[0]["CODIGO_TRANSACCION_IP"].ToString();
                    lblNumTransa.Text = ds.Tables[0].Rows[0]["CODIGO_TRANSACCION_IP"].ToString();
                    string[] IDTransaIP = new string[3];

                    char[] delimiterChars = { '-' };
                    string[] words = sIdTransaccionIP.Split(delimiterChars);

                    txtPid.Text = words[0];
                    txtOffiIntTransaCajInt.Text = words[1];
                    txtIDFechaTransa.Text = words[2];
                    txtNumPagoTransa.Text = words[3];

                    txtMontoPagar.Text = ds.Tables[0].Rows[0]["VALOR"].ToString();

                    lblCodMovimiento.Text = ds.Tables[0].Rows[0]["CODIGO_MOVIMIENTO"].ToString();//**((Label)grdBusqueda.Rows[rowNum].FindControl("lblCodMoviTransaBUSGRDTRANSAANULA")).Text;
                    lblFechaPago.Text = ds.Tables[0].Rows[0]["FECHA"].ToString();//**((Label)grdBusqueda.Rows[rowNum].FindControl("lblFechaBUSGRDTRANSAANULA")).Text;
                    lblNumTransaInt.Text = ds.Tables[0].Rows[0]["CODIGO_MOVIMIENTO"].ToString();//**((Label)grdBusqueda.Rows[rowNum].FindControl("lblCodMoviTransaBUSGRDTRANSAANULA")).Text;
                    lblValorPor.Text = ds.Tables[0].Rows[0]["VALOR_COMISION"].ToString();//**
                    lblTipoPagoImp.Text = ds.Tables[0].Rows[0]["FORMA_PAGO"].ToString();
                    lblMesPagoDet.Text = ds.Tables[0].Rows[0]["MESES_PENDIENTES"].ToString();

                    if (lblTipoPagoImp.Text == "EFECTIVO")
                    {
                        rblPagoEfectivo.Checked = true;
                        rblPagoEfectivo.Enabled = true;
                        rblPagoCheque.Checked = false;
                        rblPagoCheque.Enabled = false;

                        rblPagoEfectivo_CheckedChanged(null, null);

                        btnSavePagoEfectivo.Enabled = false;
                    }
                    else
                    {
                        rblPagoCheque.Checked = true;
                        rblPagoCheque.Enabled = true;
                        rblPagoEfectivo.Checked = false;
                        rblPagoEfectivo.Enabled = false;

                        rblPagoCheque_CheckedChanged(null, null);

                        btnSavePagoCheque.Enabled = false;

                        txtIdCheque.Text = ds.Tables[0].Rows[0]["NUMERO_CHEQUE"].ToString();//**
                        ddlBancos.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_BANCO"].ToString();//** ((Label)grdBusqueda.Rows[rowNum].FindControl("lblCodBancoBUSGRDTRANSAANULA")).Text;
                        ddlBancos_SelectedIndexChanged(null, null);
                        txtIdInterBanco.Text = ds.Tables[0].Rows[0]["NUM_CTA_BANCO"].ToString();//**((Label)grdBusqueda.Rows[rowNum].FindControl("lblNumCtaBancoBUSGRDTRANSAANULA")).Text;
                        txtCodigoPais.Text = ds.Tables[0].Rows[0]["COD_PAIS_BANCO"].ToString();//**((Label)grdBusqueda.Rows[rowNum].FindControl("lblCodPaisBancoBUSGRDTRANSAANULA")).Text;
                    }


                    //***12345
                    lblNombre.Text = ds.Tables[0].Rows[0]["REFERENCIA_TEXTO_RECAUDACION"].ToString();
                    lblNumContrato.Text = ds.Tables[0].Rows[0]["CODIGO_CONTRATO"].ToString();
                    lblMonTotPartAbiertas.Text = ds.Tables[0].Rows[0]["VALOR_RECAUDACION"].ToString();
                    lblMontoPagaIP.Text = ds.Tables[0].Rows[0]["VALOR_RECAUDACION"].ToString();
                    lblTotPagar.Text = Convert.ToDecimal(Convert.ToDecimal(lblMonTotPartAbiertas.Text) + Convert.ToDecimal(lblValorPor.Text)).ToString("#####0.00");

                    //*****DATOS DE BENEFICIARIO*****
                    try
                    {
                        ddlTipoIdentificacion.SelectedValue = ds.Tables[0].Rows[0]["TIPO_IDENTIFICACION"].ToString();
                    }
                    catch { }
                    
                    txtcedulaSocio.Text = ds.Tables[0].Rows[0]["ID_BENEFICIARIO"].ToString();
                    txtNomBeneficiario.Text = ds.Tables[0].Rows[0]["NOMBRES_BENEFICIARIO"].ToString();
                    txtCodSocioBene.Text = ds.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();
                    ddlSocio.SelectedValue = ds.Tables[0].Rows[0]["SOCIO"].ToString();
                    txtTelefonoSocio.Text = ds.Tables[0].Rows[0]["TELEFONO_BENEFICIARIO"].ToString();
                    txtEmailBeneficiario.Text = ds.Tables[0].Rows[0]["EMAIL_BENEFICIARIO"].ToString();

                    //**************FIN DATOS DEL BENEFICIARIO*****

                    //********DATOS DEL SUMINISTRO DEL SERVICIO ELECTRICO*****
                    lblCuentaActivaEmpElec.Text = ds.Tables[0].Rows[0]["CUENTA_ACTIVA"].ToString();
                    lblDirServicio.Text = ds.Tables[0].Rows[0]["DIRECCION_SERVICIO"].ToString();
                    lblDirDistritoCanton.Text = ds.Tables[0].Rows[0]["DIR_DISTRITO_CANTON"].ToString();
                    lblCliHorario.Text = ds.Tables[0].Rows[0]["CLIENTE_HORARIO"].ToString();

                    lblNumMedidor.Text = ds.Tables[0].Rows[0]["NUMERO_MEDIDOR"].ToString();
                    lblLecturaActual.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["LECTURA_ACTUAL"].ToString()).ToString("#####0.00");
                    lblValConsumoKWH.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["VAL_CONSUMO_KWH"].ToString()).ToString("#####0.00");

                    lblMesesPendientes.Text = ds.Tables[0].Rows[0]["MESES_PENDIENTES"].ToString();
                    lblMontEnergia.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_ENERGIA"].ToString()).ToString("#####0.00");
                    lblMontoSubsidios.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_SUBSIDIOS"].ToString()).ToString("#####0.00");
                    lblMontoComercializacion.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_COMERCIALIZACION"].ToString()).ToString("#####0.00");
                    lblMontoAlumPub.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_ALUMBRADO"].ToString()).ToString("#####0.00");
                    lblTotServiElecAlumPub.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["TOT_SER_ELEC_ALUM_PUB"].ToString()).ToString("#####0.00");
                    lblTotValPendientes.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["TOTAL_PENDIENTES"].ToString()).ToString("#####0.00");
                    lblTotRubElectricos.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["TOTAL_ELECTRICIDAD"].ToString()).ToString("#####0.00");

                    lblMontoContriBomberos.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_BOMBEROS"].ToString()).ToString("#####0.00");
                    lblMontoTasaRecoBasura.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_BASURA"].ToString()).ToString("#####0.00");
                    lblTotValRecuaTerceros.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["TOTAL_TERCEROS"].ToString()).ToString("#####0.00");

                    lblMontoSubsidiosCocELectrica.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_COCCION_ELECTRICA"].ToString()).ToString("#####0.00");
                    lblMontoSubCalenAgua.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_CALENTAMIENTO_AGUA"].ToString()).ToString("#####0.00");
                    lblMontoSubTariElec.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_TARIFA_ELECTRICA"].ToString()).ToString("#####0.00");
                    lblMontoSubTarifaDignidad.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_TARIFA_DIGNIDAD"].ToString()).ToString("#####0.00");

                    lblTotPagarRubElecTerceros.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["TOTAL_PAGAR"].ToString()).ToString("#####0.00");

                    btnDesgloseEmpElec.Visible = true;
                }
                else
                {
                    OKMessageBox1.ShowMessage(PV_Error, "MENSAJE BD : RECUPERA DATOS");
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: ERROR RECUPERA DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ERROR RECUPERA DATOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: ERROR RECUPERA DATOS", "COD_MOVI: " + sCodMovi + " - " + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ERROR RECUPERA DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GeneraTransa()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            string sPVError, sError;

            if ((new clsCoopFunciones(objGen)).GeneraTransacciones(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                    lblTotRecauda.Text, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                    ((objUsario)Session["usuarios"]).SCodigoUser, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Transacciones Generadas Exitosamente...");
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : GENERAR TRANSACCIONES");
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: GENERAR TRANSACCIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR TRANSACCIONES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: GENERAR TRANSACCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR TRANSACCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void GuardaAuditoria(string sCodigoSocio, string sPlataforma, string sCodigoMovimiento, string sCodigoMoviOT,
                                string sCodigoMoviNC, string sCodigoIP, string sCodigoContrato, string sValor, string sComision, string sTipoTrama,
                                string sTipo, string sIden, string sNumero, string sMensaje, string sLogNO, string sLogMsgNO, string sMensajeV1,
                                string sMensajeV2, string sMensajeV3, string sMensajeV4, string sParametro, string sROW, string sField, string sSistema,
                                string sTipoError, string sPCError,out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error, sError1;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            
            if ((new clsCoopFunciones(objGen)).GuardarAudiTramas(sCodigoSocio, sPlataforma, sCodigoMovimiento, sCodigoMoviOT,
                                                                 sCodigoMoviNC, sCodigoIP, sCodigoContrato, sValor, sComision, sTipoTrama,
                                                                 sTipo, sIden, sNumero, sMensaje, sLogNO, sLogMsgNO, sMensajeV1,
                                                                 sMensajeV2, sMensajeV3, sMensajeV4, sParametro, sROW, sField, sSistema,
                                                                 ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodAge, 
                                                                 ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser, 
                                                                 ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                 sTipoError, sPCError, out sPV_Error, out sError1))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE BD : GUARDAR AUDITORIA";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR AUDITORIA";
                sMensajeError = sError1;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : GUARDAR AUDITORIA";
            sMensajeError = "" + ex;
        }
    }

    public void ConsultaCierreCaja(string sFechaCierre, out string sCierre, out string sMensajeError, out string sTipoError)
    {
        string sPV_Error, sError;

        sCierre = "";
        sMensajeError = "";
        sTipoError = "";

        try
        {
            DataSet ds = (new clsCoopFunciones((objGeneral)Session["servidor"])).verificaCierre(sFechaCierre, out sCierre, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sMensajeError = sError;
                    sTipoError = "MENSAJE BD : VERIFICAR CIERRE CAJA";
                }
            }
            else
            {
                sMensajeError = sError;
                sTipoError = "ERROR : VERIFICAR CIERRE CAJA";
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

            sTipoError = "Exception : VERIFICAR CIERRE CAJA";
            sMensajeError = "" + "Ha ocurrido un error al momento de verificar el cierre de caja..." + "<br>" +
                                 "Mensaje de Error: " + ex.Message + "<br>" +
                                 "Numero Linea: " + linea;
        }
    }

    void GuardarRecaudaciones()
    {
        string sMensajeError, sEtiqueta, sDevNumeTransaccionAUDi = "", sDevNumeTransaccionOTAUDi = "", TransaIdenEMPAUDi = "", sMontoPAUDi = "", sMontoEfecOTAUDi = "",
               TipoAUDi = "", IdentAUDi = "", NumeroAUDi = "", MensajeAUDi = "", Logo_noAUDi = "", Log_msg_noAUDi = "", Message_v1AUDi = "", Message_v2AUDi = "",
               Message_v3AUDI = "", Message_v4AUDi = "", ParametroAUDi = "", sROWAUDi = "", FieldAUDi = "", SistemaAUDi = "", sExceptionWS = "";

        //---aqui
        try
        {
            if (lblBanAnula.Text != "1")
            {
                GenSecuencia();
                txtNumPagoTransa_TextChanged(null, null);
            }
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];


            lblMesPagoDet.Text = lblMesesPendientes.Text;
            lblCodSMS.Text = null;
            lblMensajeCoop.Text = null;
            lblMSGErrorCoop.Text = null;


            //******************************DATOS PARA TRANSACCIONES TN******************************** 
            string sPVError, sError, sDevFecha, sDevNumeTransaccion, sDevConcepto, sMontoEfec = "", sMontoCheque = "", sEfec = "", sEfecChe = "";
            Decimal sPorcentajePago = 0, sValorEmpElec = 0, sValorPorcentaje = 0;
            string sCodProducto, sCodTransaccion, sCodConcepto, sValorMinimo;

            if (rblPagoEfectivo.Checked == true)
            {
                if (lblBanAnula.Text != "1")
                {
                    CalcularValores();
                }
            }

            DataTable dtB = new DataTable();

            dtB.Columns.Add(new DataColumn("codigo", typeof(string)));
            dtB.Columns.Add(new DataColumn("cantidad", typeof(string)));
            for (int i = 0; i < grdBilletes.Rows.Count; i++)
            {
                string sCodigo = ((TextBox)grdBilletes.Rows[i].FindControl("txtCodigo")).Text;
                string sCantidad = ((TextBox)grdBilletes.Rows[i].FindControl("txtCantidad")).Text;
                if (sCantidad.Trim().Length != 0)
                    dtB.Rows.Add(sCodigo, sCantidad);
            }

            if (rblPagoEfectivo.Checked == true)
            {
                sMontoEfec = Convert.ToDecimal(Convert.ToDecimal(txtMontoPagar.Text) - Convert.ToDecimal(lblValorPor.Text)).ToString("#####0.00");

                if (Convert.ToDecimal(sMontoEfec) <= 0)
                {
                    OKMessageBox1.ShowMessage("El valor a pagar tiene que ser mayor a cero(0). Verifique la información...");
                    return;
                }

                if (lblTipoPago.Text == "P")
                {
                    sPorcentajePago = Convert.ToDecimal(lblPorcetejePago.Text);
                    sValorEmpElec = Convert.ToDecimal(lblMonTotPartAbiertas.Text);

                    sValorPorcentaje = (sPorcentajePago * sValorEmpElec) / 100;
                    sValorMinimo = Convert.ToDecimal(sValorPorcentaje).ToString("#####0.00");

                    if (Convert.ToDecimal(sMontoEfec) < Convert.ToDecimal(sValorMinimo))
                    {
                        OKMessageBox1.ShowMessage("El valor a pagar tiene que ser mayor o igual al " + sPorcentajePago + "%" + " del valor de la planilla...");
                        return;
                    }
                }
                else
                {
                    if (Convert.ToDecimal(txtMontoPagar.Text) != Convert.ToDecimal(lblTotPagar.Text))
                    {
                        OKMessageBox1.ShowMessage("El monto a pagar es diferente al monto total...");
                        return;
                    }
                }

                sMontoCheque = "0";
                sEfec = "N";
                sEfecChe = "0";
            }

            if (rblPagoCheque.Checked == true)
            {
                sMontoCheque = Convert.ToDecimal(Convert.ToDecimal(txtMontoPagar.Text) - Convert.ToDecimal(lblValorPor.Text)).ToString("#####0.00");

                sMontoEfec = "0";
                sEfec = "6";
                sEfecChe = "1";

                dtB = null;
            }

            //******************VALIDACION DE LOS CODIGOS DE PRODUCTO, TRANSAC. CONCEPTO PARA LA ANULACION E INGRESO DE UNA TRANSACCIÓN*****
            if (lblBanAnula.Text == "1")
            {
                sCodProducto = lblCodProRevIP.Text;
                sCodTransaccion = lblCodTransaRevIP.Text;
                sCodConcepto = lblCodConcepRevIP.Text;
                sEfecChe = "0";
            }
            else
            {
                sCodProducto = lblCodProIP.Text;
                sCodTransaccion = lblCodTransaIP.Text;
                sCodConcepto = lblCodConceptoIP.Text;
            }
            //************************************FIN DATOS TRANSACCIONES TN********************************************************


            //*******************************DATOS PARA EL INGRESO DE LA COMISION--OTRAS TRANSACCIONES********************************
            DataTable dtBOT = new DataTable();

            string TransaIdenOT, sMontoEfecOT = "", sDevFechaOT, sDevNumeTransaccionOT;

            dtBOT = null;


            TransaIdenOT = txtPid.Text + "-" + txtOffiIntTransaCajInt.Text + "-" + txtIDFechaTransa.Text + "-" + txtNumPagoTransa.Text;
            sMontoEfecOT = lblValorPor.Text;

            //*******************************FIN DATOS PARA EL INGRESO DE LA COMISION--OTRAS TRANSACCIONES********************************


            //*********************************DATOS PARA GUARDAR LA RECAUDACION PUBLICA SRP**********************************************

            string sFormaPago, TransaIdenSRP, sEstado, sValComision, sValPor, sDecripBanco, sCodPais, sMontoPagarSRP;

            sFormaPago = "";
            sValComision = "";
            sValPor = "";
            sDecripBanco = "";
            sCodPais = "";

            if (lblBanAnula.Text == "1")
            {
                lblAccion.Text = "ELIMINAR";
                sEstado = "E";

            }
            else
            {
                lblAccion.Text = "GRABAR";
                sEstado = "N";
                lblTipoProceso.Text = "R";
            }

            TransaIdenSRP = txtPid.Text + "-" + txtOffiIntTransaCajInt.Text + "-" + txtIDFechaTransa.Text + "-" + txtNumPagoTransa.Text;

            sValComision = lblValorPor.Text;
            sValPor = lblTipValPor.Text;

            if (rblPagoEfectivo.Checked == true)
            {
                sFormaPago = "EFECTIVO";
            }

            if (rblPagoCheque.Checked == true)
            {
                sFormaPago = "CHEQUE";

                sDecripBanco = ddlBancos.SelectedItem.ToString();
                sCodPais = txtCodigoPais.Text;
            }

            sMontoPagarSRP = lblMontoPagaIP.Text;

            //*********************************FIN DATOS PARA GUARDAR LA RECAUDACION PUBLICA SRP**********************************************



            //************************************DATOS PARA EL ENVIO DE LA INFORMACION AL WEB SERVICES DE LA EMPRESA ELECTRICA********************

            Decimal sMontoTot, sMonTotPagar, sMonto, sMontoP = 0;
            DateTime dFechaActual;
            dFechaActual = System.DateTime.Now;
            string sIden = "", Moneda = "", Tipo, Ident, Numero, Mensaje, Logo_no, Log_msg_no, Message_v1, Message_v2, Message_v3, Message_v4, Parametro, sROW, Field, Sistema;
            string GrupoIden = "", TransaIdenEMP = "", ItemText = "", sNomBanco = "", sCierre, sTipoError;

            DataTable dtSeries = new DataTable();
            string sNumBilletes, sNumBilletes50; ;

            dtSeries.Columns.Add("Pn_codigo_Desglose");
            dtSeries.Columns.Add("pv_serie_billete");

            if (lblBanAnula.Text == "1")//***************VALIDACION PARA LA ANULACION DE LA TRANSACCION*******
            {
                sVariables();
                string val;
                ValidaAnulacion(out val);
                if (val.Length == 0)
                {
                    sIden = ((objUsario)Session["usuarios"]).SNomEmp;
                    dFechaActual = System.DateTime.Now;
                    GrupoIden = txtGrupOffiInternaCajaInt.Text + "-" + txtFecAgruPagos.Text + txtNumGrup.Text;
                    TransaIdenEMP = txtPid.Text + "-" + txtOffiIntTransaCajInt.Text + "-" + txtIDFechaTransa.Text + "-" + txtNumPagoTransa.Text;
                }
                else
                {
                    OKMessageBox1.ShowMessage(val, "VALIDA ANULACIÓN");
                    return;
                }
            }
            else
            {
                if (rblPagoEfectivo.Checked == true)
                {
                    sVariables();

                    string valida;


                    ValidarPagoEfectivo(out valida);

                    if (txtcedulaSocio.Text.Length == 0 || txtNomBeneficiario.Text.Length == 0 ||
                        ddlSocio.Text.Length == 0 || txtTelefonoSocio.Text.Length == 0 || txtEmailBeneficiario.Text.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Tiene que Completar los datos del Beneficiario...");
                        return;
                    }

                    if (txtNombreRealizaTransa.Text.Length == 0 || txtCedulaPersonaRealzaTransa.Text.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Tiene que ingresar los datos de la persona que realiza la transacción.");
                        return;
                    }

                    if (ddlSocio.SelectedValue == "0")
                    {
                        OKMessageBox1.ShowMessage("Tiene que seleccionar si es socio de la Cooperativa...");
                        return;
                    }

                    if (sMontoEfecOT.Trim().Length == 0)
                    {
                        OKMessageBox1.ShowMessage("No existe el valor de la comisión. Por favor verifique la información.");
                        return;
                    }

                    if (ddlSocio.SelectedValue == "S")
                    {
                        if (lblExclusionComision.Text != "N")
                        {
                            string sValComisionS = "0.51";
                            if (Convert.ToDecimal(sMontoEfecOT) != Convert.ToDecimal(sValComisionS))
                            {
                                OKMessageBox1.ShowMessage("El valor de la comisión no corresponde al tipo de socio...");
                                return;
                            }
                        }

                        //DataSet ds = ((new clsCoopFunciones(objGen)).CargarDatosSql("select * from socios where codigo_socio=" + txtCodSocioBene.Text, out sError));
                        DataSet ds = ((new clsCoopFunciones(objGen)).CargarDatosSql("select codigo_socio from v_datos_socios where codigo_socio=" + txtCodSocioBene.Text, out sError));
                        if (sError.Length == 0)
                        {
                            if (ds.Tables[0].Rows.Count == 0)
                            {
                                OKMessageBox1.ShowMessage("El código del socio ingresado es incorrecto...");
                                return;
                            }
                        }
                        else
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SOCIO");
                                return;
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                return;
                            }
                        }
                    }

                    if (ddlSocio.SelectedValue == "N")
                    {
                        if (lblExclusionComision.Text != "N")
                        {
                            string sValComisionN = "0.59";
                            if (Convert.ToDecimal(sMontoEfecOT) != Convert.ToDecimal(sValComisionN))
                            {
                                OKMessageBox1.ShowMessage("El valor de la comisión no corresponde al tipo de socio...");
                                return;
                            }
                        }
                    }



                    if (valida.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(valida);
                        return;
                    }

                    sMontoTot = Convert.ToDecimal(lblTotPagar.Text);
                    sMonTotPagar = Convert.ToDecimal(txtMontoPagar.Text);
                    sMonto = Convert.ToDecimal(lblMonTotPartAbiertas.Text);

                    if (sMonTotPagar > sMontoTot)
                    {
                        OKMessageBox1.ShowMessage("El Monto a Pagar es Mayor al Monto Total...");
                        return;
                    }

                    //***VALIDAMOS EL HORARIO DE LA RECAUDACION****************
                    ConsultaCierreCaja(System.DateTime.Now.ToString("dd/MM/yyyy"), out sCierre, out sMensajeError, out sTipoError);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sTipoError);
                        return;
                    }

                    if (sCierre == "S")
                    {
                        dFechaActual = System.DateTime.Now.AddDays(1);
                        TransaIdenEMP = txtPid.Text + "-" + txtOffiIntTransaCajInt.Text + "-" + dFechaActual.Year.ToString() + dFechaActual.ToString("MM") + dFechaActual.ToString("dd") + "-" + txtNumPagoTransa.Text;
                        lblNumTransa.Text = TransaIdenEMP;
                        TransaIdenOT = TransaIdenEMP;
                        TransaIdenSRP = TransaIdenEMP;
                        GrupoIden = txtGrupOffiInternaCajaInt.Text + "-" + dFechaActual.Year.ToString() + dFechaActual.ToString("MM") + dFechaActual.ToString("dd") + txtNumGrup.Text;
                    }
                    else
                    {
                        GrupoIden = txtGrupOffiInternaCajaInt.Text + "-" + txtFecAgruPagos.Text + txtNumGrup.Text;
                        TransaIdenEMP = txtPid.Text + "-" + txtOffiIntTransaCajInt.Text + "-" + txtIDFechaTransa.Text + "-" + txtNumPagoTransa.Text;
                        lblNumTransa.Text = TransaIdenEMP;
                    }

                    Moneda = "USD";
                    sIden = ((objUsario)Session["usuarios"]).SNomEmp;
                    ItemText = lblItemText.Text;

                    //**********************************
                    if (sMonto != 0)
                    {
                        sMontoP = sMonTotPagar - Convert.ToDecimal(lblValorPor.Text);
                        lblMontoPagaIP.Text = sMontoP.ToString();
                    }
                    else
                    {
                        sMontoP = Convert.ToDecimal(lblMonTotPartAbiertas.Text);
                        lblMontoPagaIP.Text = sMontoP.ToString();
                    }
                    //********************************

                    sNumBilletes = ((TextBox)grdBilletes.Rows[0].FindControl("txtCantidad")).Text;

                    for (int i = 0; i < grdSeries.Rows.Count; i++)
                    {
                        DataRow dw = dtSeries.NewRow();

                        dw["Pn_codigo_Desglose"] = ((Label)grdSeries.Rows[i].FindControl("lblCodigoGRDSERIES")).Text;
                        dw["pv_serie_billete"] = ((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text;

                        dtSeries.Rows.Add(dw);
                    }

                    if (sNumBilletes.Length != 0)
                    {
                        if (Convert.ToDecimal(sNumBilletes) != 0 && dtSeries.Rows.Count == 0)
                        {
                            btnSavePagoEfectivo.Enabled = true;
                            OKMessageBox1.ShowMessage("Tiene que Registrar la Serie de los Billetes de 100.");
                            return;
                        }
                    }

                    // billetes 50
                    sNumBilletes50 = ((TextBox)grdBilletes.Rows[1].FindControl("txtCantidad")).Text;

                    for (int i = 0; i < grdSeries50.Rows.Count; i++)
                    {
                        DataRow dw = dtSeries.NewRow();

                        dw["Pn_codigo_Desglose"] = ((Label)grdSeries50.Rows[i].FindControl("lblCodigoGRDSERIES50")).Text;
                        dw["pv_serie_billete"] = ((TextBox)grdSeries50.Rows[i].FindControl("txtSerieGRDSERIES50")).Text.Trim();
                        //dw["pv_denominacion_billete"] = ((Label)grdSeries50.Rows[i].FindControl("lblDenominacionGRDSERIES50")).Text;

                        dtSeries.Rows.Add(dw);
                    }

                    if (sNumBilletes50.Length != 0)
                    {
                        if (Convert.ToDecimal(sNumBilletes50) != 0 && dtSeries.Rows.Count == 0)
                        {
                            btnSavePagoEfectivo.Enabled = true;
                            OKMessageBox1.ShowMessage("Tiene que Registrar la Serie de los Billetes de 50.");
                            return;
                        }
                    }

                }


                //*********************************DATOS PARA EL INGRESO DEL PAGO EN CHEQUE DE LA EMPRESA ELECTRICA********************
                if (rblPagoCheque.Checked == true)
                {
                    sVariables();
                    lblCodSMS.Text = null;
                    string MSGValDat, MSGValDatCheque, ErrorCed;

                    //objUsario objUse = (objUsario)Session["usuarios"];
                    //objGeneral objGen = (objGeneral)Session["servidor"];
                    //Decimal sMontoTot, sMonTotPagar;

                    ValidarPagoEfectivo(out MSGValDat);
                    ValidarPagoCheque(out MSGValDatCheque);//-----

                    sMontoTot = Convert.ToDecimal(lblTotPagar.Text);
                    sMonTotPagar = Convert.ToDecimal(txtMontoPagar.Text);

                    //DataTable dtB = new DataTable();

                    if (txtcedulaSocio.Text.Length == 0 || txtNomBeneficiario.Text.Length == 0 ||
                        ddlSocio.Text.Length == 0 || txtTelefonoSocio.Text.Length == 0 || txtEmailBeneficiario.Text.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Tiene que Completar los datos del Beneficiario...");
                        return;
                    }

                    if (ddlSocio.SelectedValue == "0")
                    {
                        OKMessageBox1.ShowMessage("Tiene que seleccionar si es socio de la Cooperativa...");
                        return;
                    }


                    if (MSGValDat.Length == 0)
                    {
                        if (MSGValDatCheque.Length == 0)
                        {
                            if (sMonTotPagar != sMontoTot)
                            {
                                OKMessageBox1.ShowMessage("El Monto a Pagar es diferente del Monto Total...");
                                return;
                            }

                            if (txtcedulaSocio.Text.Length == 0 || txtNomBeneficiario.Text.Length == 0 ||
                                ddlSocio.Text.Length == 0 || txtTelefonoSocio.Text.Length == 0 || txtEmailBeneficiario.Text.Length == 0)
                            {
                                OKMessageBox1.ShowMessage("Tiene que Completar los datos del Beneficiario...");
                                return;
                            }

                            if (ddlSocio.SelectedValue == "0")
                            {
                                OKMessageBox1.ShowMessage("Tiene que seleccionar si es socio de la Cooperativa...");
                                return;
                            }

                            //DateTime dFechaActual;
                            Decimal MontoPago = Convert.ToDecimal(txtMontoPagar.Text) - Convert.ToDecimal(lblValorPor.Text);
                            //string sIden, GrupoIden, TransaIden, TipoMoneda, ItemText, sNomBanco;

                            //GenSecuencia();
                            //txtNumPagoTransa_TextChanged(null, null);

                            sIden = ((objUsario)Session["usuarios"]).SNomEmp;
                            //dFechaActual = System.DateTime.Now;
                            GrupoIden = txtGrupOffiInternaCajaInt.Text + "-" + txtFecAgruPagos.Text + txtNumGrup.Text;
                            TransaIdenEMP = txtPid.Text + "-" + txtOffiIntTransaCajInt.Text + "-" + txtIDFechaTransa.Text + "-" + txtNumPagoTransa.Text;
                            lblNumTransa.Text = TransaIdenEMP;

                            Moneda = "USD";
                            ItemText = lblItemText.Text;
                            sNomBanco = txtCodBanco.Text;

                            sMonto = Convert.ToDecimal(lblMonTotPartAbiertas.Text);

                            //**********************************
                            if (sMonto != 0)
                            {
                                sMontoP = sMonTotPagar - Convert.ToDecimal(lblValorPor.Text);
                                lblMontoPagaIP.Text = sMontoP.ToString();
                            }
                            else
                            {
                                sMontoP = Convert.ToDecimal(lblMonTotPartAbiertas.Text);
                                lblMontoPagaIP.Text = sMontoP.ToString();
                            }
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(MSGValDatCheque);
                            return;
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(MSGValDat);
                        return;
                    }
                    //***********************************************************************************************************
                }
            }

            //**************VERIFICAR SI EXISTE LOS CODIGO DE LA TRANSACCION Y CONCEPTO PARA EL INGRESO DE LA COISION******
            if (lblBanAnula.Text != "1")
            {
                TransaOTSinIvaConIva();
                if (lblCodOTTransaComi.Text.Length == 0 || lblCodOtConcepComi.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede realizar la Transacción debido a que no existe el código de Transacción y Concepto para el ingreso de la comsión...");
                    return;
                }
            }
            //*********************************************************
            decimal dvalordepositoaltadenominacion = 0;
            decimal dvalordeposito50billete = 0;
            decimal dvalordeposito100billete = 0;
            if (lblValorDesgloseSeries.Text != "NEW")
            {
                dvalordeposito100billete = Convert.ToDecimal(lblValorDesgloseSeries.Text);
            }
            if (lblValorDesgloseSeries50.Text != "NEW")
            {
                dvalordeposito50billete = Convert.ToDecimal(lblValorDesgloseSeries50.Text);
            }
            dvalordepositoaltadenominacion = Convert.ToDecimal(dvalordeposito100billete) + Convert.ToDecimal(dvalordeposito50billete);

            //*********************************************************

            if (txtCuentaContrato.Text.Length != 12)
            {
                OKMessageBox1.ShowMessage("El Número Contrato Ingresado es incorrecto <br>" +
                                          "Para realizar las consultas y pagos se puede hacer con el número de contrato el cual tiene 12 dígitos.");
                return;
            }

            //******************************************************************

            //**************NO TRANSACCIONAR SI EL VALOR DE LOS SERVICIOS ES MAYOR A 76******
            Decimal verificar = Convert.ToDecimal(lblTotPagar.Text);
            if(verificar > 76)
            {
                OKMessageBox1.ShowMessage("Según la normativa vigente no se puede realizar el pago en efectivo de un " + "<br>" + "servicio básico cuando la deuda sea superior a $76.00." + "<br>" +
                                             "El pago se debe hacer por APP o WEB.", "INFORMACIÓN");
                return;
            }
            //******************************************************************

            GuardaAuditoria("0", "V", "0", "0", "0", TransaIdenEMP, txtCuentaContrato.Text, sMontoP.ToString().Length == 0 ? "0" : sMontoP.ToString(), sMontoEfecOT.Length == 0 ? "0" : sMontoEfecOT, 
                "SP", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", out sMensajeError, out sEtiqueta);



            if ((new clsCoopFunciones(objGen)).GuardarRecaudacion(objUse.SCodigoEmp, "1", "1", objUse.SCodSuc, objUse.SCodAge,
                                                                   sCodProducto, sCodTransaccion, sCodConcepto, "", lblNumCuentaIP.Text,
                                                                   lblID.Text, txtNumPagoTransa.Text, sMontoEfec, sMontoCheque, "Nom:" + lblNombre.Text + "-NumCon:" + lblNumContrato.Text + "-IDTransa:" + TransaIdenEMP,
                                                                   objUse.SNombreMaquina, objUse.SCodigoUser, dtB, lblCodBancoCOOP.Text, sEfec, txtIdCheque.Text, txtIdInterBanco.Text, sEfecChe,
                                                                   out sDevNumeTransaccion,

                                                                   //*****************DATOS PARA GUARDAR LA COMISION---TRANSACCIONES OT*********************
                                                                   lblCodOTTransaComi.Text, lblCodOtConcepComi.Text, "N", TransaIdenOT, sMontoEfecOT, "0", txtCuentaContrato.Text + "-" + lblNombre.Text,
                                                                    objUse.SCodSuc, dtBOT, out sDevFechaOT, out sDevNumeTransaccionOT,
                                                                    //************************************************************************************


                                                                    //******************DATOS PARA GUARDAR RECAUDACION PUBLICA SRP**************************
                                                                    lblAccion.Text, lblPartyRef.Text, lblNumContrato.Text, "1", txtMontoPagar.Text, sValComision,
                                                                    sValPor, lblTipoProceso.Text, sFormaPago, lblNumTransaInt.Text, TransaIdenSRP,
                                                                    txtObsPagoEfec.Text, sEstado, txtIdCheque.Text, txtCodBanco.Text, sDecripBanco, txtIdInterBanco.Text,
                                                                    sCodPais, lblNumCuentaIP.Text, lblCodConcepIngreIP.Text, lblPartyRef.Text, lblNombre.Text,
                                                                    sMontoP.ToString(), lblCodMovimiento.Text, GrupoIden,
                                                                    lblItemText.Text, lblCuentaActivaEmpElec.Text, lblNumMedidor.Text, lblDirServicio.Text,
                                                                    lblDirDistritoCanton.Text, lblValConsumoKWH.Text, lblLecturaActual.Text, lblCliHorario.Text,
                                                                    lblMesPagoDet.Text, lblMontEnergia.Text, lblMontoSubsidios.Text, lblMontoComercializacion.Text,
                                                                    lblMontoAlumPub.Text, lblTotServiElecAlumPub.Text, lblTotValPendientes.Text, lblMontoContriBomberos.Text, lblMontoTasaRecoBasura.Text,
                                                                    lblTotValRecuaTerceros.Text, lblTotRubElectricos.Text, lblTotPagarRubElecTerceros.Text, lblMontoSubsidiosCocELectrica.Text,
                                                                    lblMontoSubCalenAgua.Text, lblMontoSubTariElec.Text, lblMontoSubTarifaDignidad.Text, txtcedulaSocio.Text, txtTelefonoSocio.Text,
                                                                    txtNomBeneficiario.Text, txtEmailBeneficiario.Text, txtCodSocioBene.Text, ddlSocio.Text, lblCodTransaOTComi.Text, ddlTipoIdentificacion.SelectedValue,
                                                                    //****************************************************************************************************

                                                                    //*****************************DATOS PAGO EN EFECTIVO EMPRESA ELECTRICA**********************************
                                                                    sUser, sPassword, sIden, dFechaActual, lblCodCaja.Text, lblCodEmpresa.Text, GrupoIden, TransaIdenEMP, sMontoP, Moneda,
                                                                    ItemText, lblNumContrato.Text, TIMEOUT, out Tipo, out Ident, out Numero, out Mensaje, out Logo_no, out Log_msg_no,
                                                                    out Message_v1, out Message_v2, out Message_v3, out Message_v4, out Parametro, out sROW, out Field, out Sistema,out sExceptionWS,
                                                                    //****************************************************************************************************

                                                                    //**************************DATOS PAGO EN CHEQUE EMPRESA ELECTRICA***********************************************
                                                                    txtIdCheque.Text, sNomBanco, txtIdInterBanco.Text, txtCodigoPais.Text,
                                                                     //*******************************************************************************************


                                                                     //***********************DATOS PARA LA ELIMINACION Y ANULACION DE LA TRANSACCION*****************
                                                                     lblCodTransaOTComi.Text,
                                                                     //*****************************************************************************************

                                                                     //***************************PARAMETROS PARA LA PERSONA QUE REALIZA LA TRANSACCION******************
                                                                     dtSeries, dvalordepositoaltadenominacion.ToString(), txtNombreRealizaTransa.Text, txtCedulaPersonaRealzaTransa.Text,
                                                                     
                                                                     //*************PARAMETRO PARA EXCLUSION DE LA COMISION*****
                                                                     lblExclusionComision.Text,

                                                                     out sPVError, out sDevFecha, out sDevConcepto, out sError))
            {
                sDevNumeTransaccionAUDi = sDevNumeTransaccion;
                sDevNumeTransaccionOTAUDi = sDevNumeTransaccionOT;
                TransaIdenEMPAUDi = TransaIdenEMP;
                sMontoPAUDi = sMontoP.ToString();
                sMontoEfecOTAUDi = sMontoEfecOT;
                TipoAUDi = Tipo;
                IdentAUDi = Ident;
                NumeroAUDi = Numero;
                MensajeAUDi = Mensaje;
                Logo_noAUDi = Logo_no;
                Log_msg_noAUDi = Log_msg_no;
                Message_v1AUDi = Message_v1;
                Message_v2AUDi = Message_v2;
                Message_v3AUDI = Message_v3;
                Message_v4AUDi = Message_v4;
                ParametroAUDi = Parametro;
                sROWAUDi = sROW;
                FieldAUDi = Field;
                SistemaAUDi = Sistema;

                if (sPVError.Length == 0)
                {
                    if (sExceptionWS.Length == 0)
                    {
                        Tipo = Tipo.Substring(Tipo.Length - 1, 1);
                        if (Tipo == "S")
                        {
                            GuardaAuditoria("0", "V", sDevNumeTransaccion, sDevNumeTransaccionOT, "0", TransaIdenEMP, txtCuentaContrato.Text, sMontoP.ToString().Length == 0 ? "0" : sMontoP.ToString(), sMontoEfecOT.Length == 0 ? "0" : sMontoEfecOT,
                            "EP", Tipo, Ident, Numero, Mensaje, Logo_no, Log_msg_no, Message_v1, Message_v2, Message_v3, Message_v4, Parametro, sROW, Field, Sistema, "TRANSACCION EXITOSA", "OK", out sMensajeError, out sEtiqueta);


                            lblNumTransaInt.Text = sDevNumeTransaccion;

                            lblMenCoop.Text = "Se Genero Correctamente la Transaccion Numero: " + sDevNumeTransaccion + " Presione OK para Imprimir el Comprobante...";

                            OKMessageBox4.ShowMessage(Mensaje);
                            btnSavePagoEfectivo.Enabled = false;
                            btnSavePagoCheque.Enabled = false;
                            ListaTransaAnula();
                            CargarDatos(txtCuentaContrato.Text);
                            TotalCierre();
                        }
                        else
                        {
                            GuardaAuditoria("0", "V", sDevNumeTransaccion, sDevNumeTransaccionOT, "0", TransaIdenEMP, txtCuentaContrato.Text, sMontoP.ToString().Length == 0 ? "0" : sMontoP.ToString(), sMontoEfecOT.Length == 0 ? "0" : sMontoEfecOT,
                            "EP", Tipo, Ident, Numero, Mensaje, Logo_no, Log_msg_no, Message_v1, Message_v2, Message_v3, Message_v4, Parametro, sROW, Field, Sistema, "MENSAJE ERROR WEB SERVICES", Mensaje, out sMensajeError, out sEtiqueta);

                            OKMessageBox1.ShowMessage(Mensaje);
                        }
                    }
                    else
                    {
                        GuardaAuditoria("0", "V", sDevNumeTransaccion, sDevNumeTransaccionOT, "0", TransaIdenEMP, txtCuentaContrato.Text, sMontoP.ToString().Length == 0 ? "0" : sMontoP.ToString(), sMontoEfecOT.Length == 0 ? "0" : sMontoEfecOT,
                            "EP", Tipo, Ident, Numero, Mensaje, Logo_no, Log_msg_no, Message_v1, Message_v2, Message_v3, Message_v4, Parametro, sROW, Field, Sistema, "Exception WEB SERVICES", sExceptionWS, out sMensajeError, out sEtiqueta);


                        if (sExceptionWS == "TIMEOUT")
                        {
                            OKMessageBox1.ShowMessage("Ha excedido el tiempo de espera, por favor actualice la página y proceda con el pago.");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sExceptionWS, "Exception WS : PAGO");
                        }
                    }
                }
                else
                {
                    GuardaAuditoria("0", "V", sDevNumeTransaccion, sDevNumeTransaccionOT, "0", TransaIdenEMP, txtCuentaContrato.Text, sMontoP.ToString().Length == 0 ? "0" : sMontoP.ToString(), sMontoEfecOT.Length == 0 ? "0" : sMontoEfecOT,
                        "EP", Tipo, Ident, Numero, Mensaje, Logo_no, Log_msg_no, Message_v1, Message_v2, Message_v3, Message_v4, Parametro, sROW, Field, Sistema, "MENSAJE BD : GUARDAR RECAUDACION", sPVError, out sMensajeError, out sEtiqueta);

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR RECAUDACION", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : SOCIO");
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
                GuardaAuditoria("0", "V", sDevNumeTransaccion, sDevNumeTransaccionOT, "0", TransaIdenEMP, txtCuentaContrato.Text, sMontoP.ToString().Length == 0 ? "0" : sMontoP.ToString(), sMontoEfecOT.Length == 0 ? "0" : sMontoEfecOT,
                        "EP", Tipo, Ident, Numero, Mensaje, Logo_no, Log_msg_no, Message_v1, Message_v2, Message_v3, Message_v4, Parametro, sROW, Field, Sistema, "ERROR : GUARDAR RECAUDACION", sError, out sMensajeError, out sEtiqueta);
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR RECAUDACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SOCIO");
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
            GuardaAuditoria("0", "V", sDevNumeTransaccionAUDi, sDevNumeTransaccionOTAUDi, "0", TransaIdenEMPAUDi, txtCuentaContrato.Text, sMontoPAUDi.ToString().Length == 0 ? "0" : sMontoPAUDi.ToString(), sMontoEfecOTAUDi.Length == 0 ? "0" : sMontoEfecOTAUDi,
                        "SP", TipoAUDi, IdentAUDi, NumeroAUDi, MensajeAUDi, Logo_noAUDi, Log_msg_noAUDi, Message_v1AUDi, Message_v2AUDi, Message_v3AUDI, Message_v4AUDi, ParametroAUDi, sROWAUDi, FieldAUDi, SistemaAUDi, "Exception : GUARDAR RECAUDACION", "" + ex, out sMensajeError, out sEtiqueta);
            
            OKMessageBox1.ShowMessage("" + ex.Message, "Exception : GUARDAR RECAUDACION");
        }

    }

    void CalcularPagoRM()
    {
        decimal sSumaRM = 0, sSumaComisiones = 0;
        try
        {
            for (int i = 0; i < grdInfoSocio.Rows.Count; i++)
            {
                sSumaRM = sSumaRM + Convert.ToDecimal(((TextBox)grdInfoSocio.Rows[i].FindControl("txtMontoPagarGRDINFOSO")).Text);
                sSumaComisiones = sSumaComisiones + Convert.ToDecimal(((Label)grdInfoSocio.Rows[i].FindControl("lblComisionGRDINFOSO")).Text);

                grdInfoSocio.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#F4FA58");
            }

            txtMontoPagar.Text = Convert.ToDecimal(sSumaRM).ToString("#####0.00");
            lblTotalComisiones.Text = Convert.ToDecimal(sSumaComisiones).ToString("#####0.00");
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: CALCULAR RECAUDACION MULTIPLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CALCULAR RECAUDACION MULTIPLE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GuardarRecaudacionesRM()
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        int aux = 0, aux1 = 0;
        string sExceptionWS;

        dsEmpresaElectrica dtInfoDetRecaudacion = (dsEmpresaElectrica)ViewState["infoDetalleRecaudacion"];

        try
        {
            //**************VERIFICAR SI EXISTE LOS CODIGO DE LA TRANSACCION Y CONCEPTO PARA EL INGRESO DE LA COMISION******
            if (lblCodOTTransaComi.Text.Length == 0 || lblCodOtConcepComi.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede realizar la Transacción debido a que no existe el código de Transacción y Concepto para el ingreso de la comsión...");
                return;
            }

            //*********************************************************


            //************************INICIO*******************
            string TransaIden;


            Decimal sMontoP = 0;
            string sPVError, sError, sDevFecha, sDevNumeTransaccion, sDevConcepto, sMontoCheque = "", sEfec = "", sEfecChe = "";
            string sCodProducto, sCodTransaccion, sCodConcepto, sMontoEfec = "", sNombre = "", sNumContrato, sMontoEfecOTValComision = "", sDevFechaOT, sDevNumeTransaccionOT;
            string sPartyRef, sMontoPagar, sValPor, sFormaPago = "", sObservaciones, sCuentaActiva, sNumeroMedidor, sDecripBanco = "", sEstado, sCodPais = "";
            string sDirServcio, sDirDistritoCanto, sValConsumoKWH, sLecturaActual, sClienteHorario, sMesPagoPendiente, sMontoEnergia;
            string sMontoSubsidios, sMontoComercializacion, sMontoAlumbradoPublico, sTotServicioElectricoAlumbrado, sTotalValPendientes, sMontoContriBomberos;
            string sMontoTasaRecoBasura, sTotValRecauTerceros, sTotRubrosElectricos, sTotPagarRubElectricos, sMontoSubsidiosCocElectrica, sMontoSubsiCalenAgua;
            string sMontoSubsiTarifaElec, sMontoSubsidioTarifaDignidad, GrupoIden;
            string sCedulaBeneficiario, sTelefonoSocio, sNombreBeneficiario, sEmailBeneficiario, sCodSocioBeneficiario, sSocioSN, Moneda;
            string sIden = "", Tipo, Ident, Numero, Mensaje, Logo_no, Log_msg_no, Message_v1, Message_v2, Message_v3, Message_v4, Parametro, sROW, Field, Sistema;
            string sTipoIdentificacion, sCierre, sMensajeError, sTipoError, sExclusionComision;

            Decimal sPorcentajePago = 0, sValorEmpElec = 0, sValorPorcentaje = 0;

            string sNombrePersonaRealizaTransa = "", sCedulaPersonaRealizaTransa = "", sValorMinimo;

            DataTable dtSeries = new DataTable();

            dtSeries.Columns.Add("Pn_codigo_Desglose");
            dtSeries.Columns.Add("pv_serie_billete");

            string sNumBilletes, sNumBilletes50;

            DataTable dtB = new DataTable();
            DataTable dtBOT = new DataTable();

            dtB = null;
            dtBOT = null;

            lblMesPagoDet.Text = lblMesesPendientes.Text;
            lblCodSMS.Text = null;
            lblMensajeCoop.Text = null;
            lblMSGErrorCoop.Text = null;

            sCodProducto = lblCodProIP.Text;
            sCodTransaccion = lblCodTransaIP.Text;
            sCodConcepto = lblCodConceptoIP.Text;

            //*************
            lblAccion.Text = "GRABAR";
            sEstado = "N";
            lblTipoProceso.Text = "R";

            sValPor = lblTipValPor.Text;

            sIden = ((objUsario)Session["usuarios"]).SNomEmp;
            DateTime dFechaActual;
            dFechaActual = System.DateTime.Now;

            Moneda = "USD";

            for (int j = 0; j < grdInfoSocio.Rows.Count; j++)
            {
                if (((Label)grdInfoSocio.Rows[j].FindControl("lblCuentaContratoGRDINFOSO")).Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Uno de los registro no tiene el código de contrato. Por favor verifique la información...");
                    return;
                }

                if (((Label)grdInfoSocio.Rows[j].FindControl("lblCuentaContratoGRDINFOSO")).Text.Trim().Length != 12)
                {
                    OKMessageBox1.ShowMessage("El Número Contrato Ingresado es incorrecto <br>" +
                                              "Para realizar las consultas y pagos se puede hacer con el número de contrato el cual tiene 12 dígitos.");
                    return;
                }

                if (((Label)grdInfoSocio.Rows[j].FindControl("lblCedulaBeneficiarioGRDINFOSO")).Text.Trim().Length == 0 ||
                    ((Label)grdInfoSocio.Rows[j].FindControl("lblTelefonoGRDINFOSO")).Text.Trim().Length == 0 ||
                    ((Label)grdInfoSocio.Rows[j].FindControl("lblNombreBeneficiarioGRDINFOSO")).Text.Trim().Length == 0 ||
                    ((Label)grdInfoSocio.Rows[j].FindControl("lblEmailGRDINFOSO")).Text.Trim().Length == 0 ||
                    ((Label)grdInfoSocio.Rows[j].FindControl("lblCodigoSocioGRDINFOSO")).Text.Trim().Length == 0 ||
                    ((Label)grdInfoSocio.Rows[j].FindControl("lblEsSocioGRDINFOSO")).Text.Trim().Length == 0 ||
                    ((Label)grdInfoSocio.Rows[j].FindControl("lblTipoIdentificacion")).Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que complear la información del beneficiario.." + "<br>" +
                                              "Código del Contrato: " + ((Label)grdInfoSocio.Rows[j].FindControl("lblCuentaContratoGRDINFOSO")).Text);
                    return;
                }

                if (((Label)grdInfoSocio.Rows[j].FindControl("lblEsSocioGRDINFOSO")).Text.Trim() == "0")
                {
                    OKMessageBox1.ShowMessage("Tiene que seleccionar si es socio de la Cooperativa." + "<br>" +
                                              "Código del Contrato: " + ((Label)grdInfoSocio.Rows[j].FindControl("lblCuentaContratoGRDINFOSO")).Text);
                    return;
                }

                if (((Label)grdInfoSocio.Rows[j].FindControl("lblComisionGRDINFOSO")).Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe el valor de la comisión. Por favor verifique la información." + "<br>" +
                                              "Código del Contrato: " + ((Label)grdInfoSocio.Rows[j].FindControl("lblCuentaContratoGRDINFOSO")).Text);
                    return;
                }

                if (((Label)grdInfoSocio.Rows[j].FindControl("lblEsSocioGRDINFOSO")).Text.Trim() == "S")
                {
                    if (((Label)grdInfoSocio.Rows[j].FindControl("lblExclusionComisionGRD")).Text.Trim() != "N")
                    {
                        string sValComision = "0.51";
                        if (Convert.ToDecimal(((Label)grdInfoSocio.Rows[j].FindControl("lblComisionGRDINFOSO")).Text) != Convert.ToDecimal(sValComision))
                        {
                            OKMessageBox1.ShowMessage("El valor de la comisión no corresponde al tipo de socio...");
                            return;
                        }
                    }

                    //DataSet ds = ((new clsCoopFunciones(objGen)).CargarDatosSql("select * from socios where codigo_socio=" + ((Label)grdInfoSocio.Rows[j].FindControl("lblCodigoSocioGRDINFOSO")).Text, out sError));
                    DataSet ds = ((new clsCoopFunciones(objGen)).CargarDatosSql("select * from v_datos_socios where codigo_socio = " + ((Label)grdInfoSocio.Rows[j].FindControl("lblCodigoSocioGRDINFOSO")).Text, out sError));
                    if (sError.Length == 0)
                    {
                        if (ds.Tables[0].Rows.Count == 0)
                        {
                            OKMessageBox1.ShowMessage("El código del socio ingresado es incorrecto..." + "<br>" +
                                                      "Código del Contrato: " + ((Label)grdInfoSocio.Rows[j].FindControl("lblCuentaContratoGRDINFOSO")).Text);
                            return;
                        }
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR SOCIO:", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: SOCIO:");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }
                }

                if (((Label)grdInfoSocio.Rows[j].FindControl("lblEsSocioGRDINFOSO")).Text.Trim() == "N")
                {
                    if (((Label)grdInfoSocio.Rows[j].FindControl("lblExclusionComisionGRD")).Text.Trim() != "N")
                    {
                        string sValComision = "0.59";
                        if (Convert.ToDecimal(((Label)grdInfoSocio.Rows[j].FindControl("lblComisionGRDINFOSO")).Text) != Convert.ToDecimal(sValComision))
                        {
                            OKMessageBox1.ShowMessage("El valor de la comisión no corresponde al tipo de socio...");
                            return;
                        }
                    }
                }
            }



            for (int i = 0; i < grdInfoSocio.Rows.Count; i++)
            {
                aux = i;
                aux1 = aux1 + 1;
                GenSecuencia();

                txtNumPagoTransa.Text = lblSecuencia.Text;
                txtNumPagoTransa.Text = txtNumPagoTransa.Text.PadLeft(12, '0');


                //******************************DATOS PARA TRANSACCIONES TN******************************** 

                if (rblPagoEfectivo.Checked == true)
                {
                    sMontoEfec = Convert.ToDecimal(Convert.ToDecimal(((TextBox)grdInfoSocio.Rows[i].FindControl("txtMontoPagarGRDINFOSO")).Text) -
                                                   Convert.ToDecimal(((Label)grdInfoSocio.Rows[i].FindControl("lblComisionGRDINFOSO")).Text)).ToString("#####0.00");

                    sMontoCheque = "0";
                    sEfec = "N";
                    sEfecChe = "0";

                    sFormaPago = "EFECTIVO";

                    if (Convert.ToDecimal(sMontoEfec) <= 0)
                    {
                        OKMessageBox1.ShowMessage("El valor a pagar tiene que ser mayor a cero(0). Verifique la información...");
                        return;
                    }


                    if (lblTipoPago.Text == "P")
                    {
                        sPorcentajePago = Convert.ToDecimal(lblPorcetejePago.Text);
                        sValorEmpElec = Convert.ToDecimal(((Label)grdInfoSocio.Rows[i].FindControl("lblMontoTotalPartidaGRDINFOSO")).Text);

                        sValorPorcentaje = (sPorcentajePago * sValorEmpElec) / 100;
                        sValorMinimo = Convert.ToDecimal(sValorPorcentaje).ToString("#####0.00");

                        if (Convert.ToDecimal(sMontoEfec) < Convert.ToDecimal(sValorMinimo))
                        {
                            OKMessageBox1.ShowMessage("El valor a pagar tiene que ser mayor o igual al " + sPorcentajePago + "%" + " del valor total de la empresa eléctica.");
                            return;
                        }
                    }
                    else
                    {
                        if (Convert.ToDecimal(((TextBox)grdInfoSocio.Rows[i].FindControl("txtMontoPagarGRDINFOSO"))) != Convert.ToDecimal(((Label)grdInfoSocio.Rows[i].FindControl("lblTotalPagarGRDINFOSO"))))
                        {
                            OKMessageBox1.ShowMessage("El monto a pagar es diferente al monto total...");
                            return;
                        }
                    }

                    dtSeries.Clear();

                    if (aux1 == 1)
                    {
                        sNumBilletes = ((TextBox)grdBilletes.Rows[0].FindControl("txtCantidad")).Text;

                        for (int k = 0; k < grdSeries.Rows.Count; k++)
                        {
                            DataRow dw = dtSeries.NewRow();

                            dw["Pn_codigo_Desglose"] = ((Label)grdSeries.Rows[k].FindControl("lblCodigoGRDSERIES")).Text;
                            dw["pv_serie_billete"] = ((TextBox)grdSeries.Rows[k].FindControl("txtSerieGRDSERIES")).Text;

                            dtSeries.Rows.Add(dw);
                        }

                        if (sNumBilletes.Length != 0)
                        {
                            if (Convert.ToDecimal(sNumBilletes) != 0 && dtSeries.Rows.Count == 0)
                            {
                                btnSavePagoEfectivo.Enabled = true;
                                OKMessageBox1.ShowMessage("Tiene que Registrar la Serie de los Billetes de 100.");
                                return;
                            }
                        }
                        // billetes 50
                        sNumBilletes50 = ((TextBox)grdBilletes.Rows[1].FindControl("txtCantidad")).Text;

                        for (int m = 0; m < grdSeries50.Rows.Count; i++)
                        {
                            DataRow dw = dtSeries.NewRow();

                            dw["Pn_codigo_Desglose"] = ((Label)grdSeries50.Rows[m].FindControl("lblCodigoGRDSERIES50")).Text;
                            dw["pv_serie_billete"] = ((TextBox)grdSeries50.Rows[m].FindControl("txtSerieGRDSERIES50")).Text.Trim();
                            //dw["pv_denominacion_billete"] = ((Label)grdSeries50.Rows[i].FindControl("lblDenominacionGRDSERIES50")).Text;

                            dtSeries.Rows.Add(dw);
                        }

                        if (sNumBilletes50.Length != 0)
                        {
                            if (Convert.ToDecimal(sNumBilletes50) != 0 && dtSeries.Rows.Count == 0)
                            {
                                btnSavePagoEfectivo.Enabled = true;
                                OKMessageBox1.ShowMessage("Tiene que Registrar la Serie de los Billetes de 50.");
                                return;
                            }
                        }
                    }

                    sNombrePersonaRealizaTransa = ((Label)grdInfoSocio.Rows[i].FindControl("lblNombreRealizaTransaGRDINFOSO")).Text;
                    sCedulaPersonaRealizaTransa = ((Label)grdInfoSocio.Rows[i].FindControl("lblCedulaRealizaTransaGRDINFOSO")).Text;
                }

                if (rblPagoCheque.Checked == true)
                {
                    sMontoCheque = Convert.ToDecimal(Convert.ToDecimal(((TextBox)grdInfoSocio.Rows[i].FindControl("txtMontoPagarGRDINFOSO")).Text) -
                                                     Convert.ToDecimal(((Label)grdInfoSocio.Rows[i].FindControl("lblComisionGRDINFOSO")).Text)).ToString("#####0.00");

                    sMontoEfec = "0";
                    sEfec = "6";
                    sEfecChe = "1";

                    dtB = null;

                    sFormaPago = "CHEQUE";

                    sDecripBanco = ddlBancos.SelectedItem.ToString();
                    sCodPais = txtCodigoPais.Text;
                }

                sNombre = ((Label)grdInfoSocio.Rows[i].FindControl("lblNombreGRDINFOSO")).Text;
                sNumContrato = ((Label)grdInfoSocio.Rows[i].FindControl("lblCuentaContratoGRDINFOSO")).Text;
                TransaIden = txtPid.Text + "-" + txtOffiIntTransaCajInt.Text + "-" + txtIDFechaTransa.Text + "-" + txtNumPagoTransa.Text;

                //**********************************FIN DATOS TRANSACCIONES TN*************************************************************



                //*****************************DATOS PARA EL INGRESO DE LAS COMISIONES************************************

                sMontoEfecOTValComision = ((Label)grdInfoSocio.Rows[i].FindControl("lblComisionGRDINFOSO")).Text;

                //****************************FIN DATOS PARA EL INGRESO DE LAS COMISIONES*********************************



                //***********************DATOS PARA GUARDAR LA RECAUDACION PUBLICA SRP*****************************************

                sPartyRef = ((Label)grdInfoSocio.Rows[i].FindControl("lblPartyRefGRDINFOSO")).Text;
                sMontoPagar = Convert.ToDecimal(((TextBox)grdInfoSocio.Rows[i].FindControl("txtMontoPagarGRDINFOSO")).Text).ToString("#####0.00");

                sObservaciones = ((TextBox)grdInfoSocio.Rows[i].FindControl("txtObservacionesGRDINFOSO")).Text;

                sMontoP = Convert.ToDecimal(((TextBox)grdInfoSocio.Rows[i].FindControl("txtMontoPagarGRDINFOSO")).Text) -
                                                  Convert.ToDecimal(((Label)grdInfoSocio.Rows[i].FindControl("lblComisionGRDINFOSO")).Text);


                sCuentaActiva = ((Label)grdInfoSocio.Rows[i].FindControl("lblCuentaActivaGRDINFOSO")).Text;
                sNumeroMedidor = ((Label)grdInfoSocio.Rows[i].FindControl("lblNumeroMedidorGRDINFOSO")).Text;
                sDirServcio = ((Label)grdInfoSocio.Rows[i].FindControl("lblDireccionServicioGRDINFOSO")).Text;
                sDirDistritoCanto = ((Label)grdInfoSocio.Rows[i].FindControl("lblDireccionDistriCantonGRDINFOSO")).Text;
                sValConsumoKWH = ((Label)grdInfoSocio.Rows[i].FindControl("lblValConsumoKWHGRDINFOSO")).Text;
                sLecturaActual = ((Label)grdInfoSocio.Rows[i].FindControl("lblLecturaActualGRDINFOSO")).Text;
                sClienteHorario = ((Label)grdInfoSocio.Rows[i].FindControl("lblClienteHorarioGRDINFOSO")).Text;
                sMesPagoPendiente = ((Label)grdInfoSocio.Rows[i].FindControl("lblMesesPedientesGRDINFOSO")).Text;
                sMontoEnergia = ((Label)grdInfoSocio.Rows[i].FindControl("lblMontoEnergiaGRDINFOSO")).Text;
                sMontoSubsidios = ((Label)grdInfoSocio.Rows[i].FindControl("lblMontoSubsidiosGRDINFOSO")).Text;
                sMontoComercializacion = ((Label)grdInfoSocio.Rows[i].FindControl("lblMontoComercializacionGRDINFOSO")).Text;
                sMontoAlumbradoPublico = ((Label)grdInfoSocio.Rows[i].FindControl("lblMontoAlumbradoGRDINFOSO")).Text;
                sTotServicioElectricoAlumbrado = ((Label)grdInfoSocio.Rows[i].FindControl("lblTotSerElectAlumPubGRDINFOSO")).Text;
                sTotalValPendientes = ((Label)grdInfoSocio.Rows[i].FindControl("lblTotPedientesGRDINFOSO")).Text;
                sMontoContriBomberos = ((Label)grdInfoSocio.Rows[i].FindControl("lblMontoBomberosGRDINFOSO")).Text;
                sMontoTasaRecoBasura = ((Label)grdInfoSocio.Rows[i].FindControl("lblMontoBasuraGRDINFOSO")).Text;
                sTotValRecauTerceros = ((Label)grdInfoSocio.Rows[i].FindControl("lblTotalTercerosGRDINFOSO")).Text;
                sTotRubrosElectricos = ((Label)grdInfoSocio.Rows[i].FindControl("lblTotalElectricidadGRDINFOSO")).Text;
                sTotPagarRubElectricos = ((Label)grdInfoSocio.Rows[i].FindControl("lblTotalPagarDetGRDINFOSO")).Text;
                sMontoSubsidiosCocElectrica = ((Label)grdInfoSocio.Rows[i].FindControl("lblMontoCoccionElectricaGRDINFOSO")).Text;
                sMontoSubsiCalenAgua = ((Label)grdInfoSocio.Rows[i].FindControl("lblMontoCalentamientoAguaGRDINFOSO")).Text;
                sMontoSubsiTarifaElec = ((Label)grdInfoSocio.Rows[i].FindControl("lblMontoTarifaElectricaGRDINFOSO")).Text;
                sMontoSubsidioTarifaDignidad = ((Label)grdInfoSocio.Rows[i].FindControl("lblMontoTarifaDignidadGRDINFOSO")).Text;

                sCedulaBeneficiario = ((Label)grdInfoSocio.Rows[i].FindControl("lblCedulaBeneficiarioGRDINFOSO")).Text;//--
                sTelefonoSocio = ((Label)grdInfoSocio.Rows[i].FindControl("lblTelefonoGRDINFOSO")).Text;//--
                sNombreBeneficiario = ((Label)grdInfoSocio.Rows[i].FindControl("lblNombreBeneficiarioGRDINFOSO")).Text;//--
                sEmailBeneficiario = ((Label)grdInfoSocio.Rows[i].FindControl("lblEmailGRDINFOSO")).Text;//--
                sCodSocioBeneficiario = ((Label)grdInfoSocio.Rows[i].FindControl("lblCodigoSocioGRDINFOSO")).Text;//--
                sSocioSN = ((Label)grdInfoSocio.Rows[i].FindControl("lblEsSocioGRDINFOSO")).Text;//--
                sTipoIdentificacion = ((Label)grdInfoSocio.Rows[i].FindControl("lblTipoIdentificacion")).Text;//--
                sExclusionComision = ((Label)grdInfoSocio.Rows[i].FindControl("lblExclusionComisionGRD")).Text;//--

                //***********************FIN DATOS PARA GUARDAR LA RECAUDACION PUBLICA SRP*****************************************



                //*************************DATOS PARA EL ENVIO DE LA INFORMACION AL WEBS SERVICES********************************

                sVariables();

                GrupoIden = txtGrupOffiInternaCajaInt.Text + "-" + txtFecAgruPagos.Text + txtNumGrup.Text;

                decimal dvalordepositoaltadenominacion = 0;
                decimal dvalordeposito50billete = 0;
                decimal dvalordeposito100billete = 0;
                if (lblValorDesgloseSeries.Text != "NEW")
                {
                    dvalordeposito100billete = Convert.ToDecimal(lblValorDesgloseSeries.Text);
                }
                if (lblValorDesgloseSeries50.Text != "NEW")
                {
                    dvalordeposito50billete = Convert.ToDecimal(lblValorDesgloseSeries50.Text);
                }
                dvalordepositoaltadenominacion = Convert.ToDecimal(dvalordeposito100billete) + Convert.ToDecimal(dvalordeposito50billete);

                //***VALIDAMOS EL HORARIO DE LA RECAUDACION****************
                ConsultaCierreCaja(System.DateTime.Now.ToString("dd/MM/yyyy"), out sCierre, out sMensajeError, out sTipoError);
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sTipoError);
                    return;
                }

                if (sCierre == "S")
                {
                    dFechaActual = System.DateTime.Now.AddDays(1);
                    TransaIden = txtPid.Text + "-" + txtOffiIntTransaCajInt.Text + "-" + dFechaActual.Year.ToString() + dFechaActual.ToString("MM") + dFechaActual.ToString("dd") + "-" + txtNumPagoTransa.Text;
                    lblNumTransa.Text = TransaIden;
                    GrupoIden = txtGrupOffiInternaCajaInt.Text + "-" + dFechaActual.Year.ToString() + dFechaActual.ToString("MM") + dFechaActual.ToString("dd") + txtNumGrup.Text;
                }
                
                if ((new clsCoopFunciones(objGen)).GuardarRecaudacionRM(objUse.SCodigoEmp, "1", "1", objUse.SCodSuc, objUse.SCodAge,
                                                                    sCodProducto, sCodTransaccion, sCodConcepto, "", lblNumCuentaIP.Text,
                                                                    lblID.Text, txtNumPagoTransa.Text, sMontoEfec, sMontoCheque, "Nom:" + sNombre + "-NumCon:" + sNumContrato + "-IDTransa:" + TransaIden,
                                                                    objUse.SNombreMaquina, objUse.SCodigoUser, dtB, lblCodBancoCOOP.Text, sEfec, txtIdCheque.Text, txtIdInterBanco.Text, sEfecChe,
                                                                    out sDevNumeTransaccion,

                                                                   //*****************DATOS PARA GUARDAR LA COMISION---TRANSACCIONES OT*********************
                                                                   lblCodOTTransaComi.Text, lblCodOtConcepComi.Text, "N", TransaIden, sMontoEfecOTValComision, "0", sNumContrato + "-" + sNombre,
                                                                    objUse.SCodSuc, dtBOT, out sDevFechaOT, out sDevNumeTransaccionOT,
                                                                    //************************************************************************************


                                                                    //******************DATOS PARA GUARDAR RECAUDACION PUBLICA SRP**************************
                                                                    lblAccion.Text, sPartyRef, sNumContrato, "1", sMontoPagar, sMontoEfecOTValComision,
                                                                    sValPor, lblTipoProceso.Text, sFormaPago, TransaIden,
                                                                    sObservaciones, sEstado, txtIdCheque.Text, txtCodBanco.Text, sDecripBanco, txtIdInterBanco.Text,
                                                                    sCodPais, lblNumCuentaIP.Text, lblCodConcepIngreIP.Text, sPartyRef, sNombre,
                                                                    sMontoP.ToString(), lblCodMovimiento.Text, GrupoIden,
                                                                    lblItemText.Text, sCuentaActiva, sNumeroMedidor, sDirServcio,
                                                                    sDirDistritoCanto, sValConsumoKWH, sLecturaActual, sClienteHorario,
                                                                    sMesPagoPendiente, sMontoEnergia, sMontoSubsidios, sMontoComercializacion,
                                                                    sMontoAlumbradoPublico, sTotServicioElectricoAlumbrado, sTotalValPendientes, sMontoContriBomberos, sMontoTasaRecoBasura,
                                                                    sTotValRecauTerceros, sTotRubrosElectricos, sTotPagarRubElectricos, sMontoSubsidiosCocElectrica,
                                                                    sMontoSubsiCalenAgua, sMontoSubsiTarifaElec, sMontoSubsidioTarifaDignidad, sCedulaBeneficiario, sTelefonoSocio,
                                                                    sNombreBeneficiario, sEmailBeneficiario, sCodSocioBeneficiario, sSocioSN,
                                                                    //****************************************************************************************************

                                                                    //*****************************DATOS PAGO EN EFECTIVO EMPRESA ELECTRICA**********************************
                                                                    sUser, sPassword, sIden, dFechaActual, lblCodCaja.Text, lblCodEmpresa.Text, GrupoIden, TransaIden, sMontoP, Moneda,
                                                                    lblItemText.Text, sNumContrato, TIMEOUT, out Tipo, out Ident, out Numero, out Mensaje, out Logo_no, out Log_msg_no,
                                                                    out Message_v1, out Message_v2, out Message_v3, out Message_v4, out Parametro, out sROW, out Field, out Sistema, out sExceptionWS,
                                                                    //****************************************************************************************************

                                                                    //**************************DATOS PAGO EN CHEQUE EMPRESA ELECTRICA***********************************************
                                                                    txtIdCheque.Text, txtCodBanco.Text, txtIdInterBanco.Text, txtCodigoPais.Text,
                                                                     //*******************************************************************************************


                                                                     //***********************DATOS PARA LA ELIMINACION Y ANULACION DE LA TRANSACCION*****************
                                                                     lblCodTransaOTComi.Text,
                                                                     //*****************************************************************************************

                                                                     //***************************PARAMETROS PARA LA PERSONA QUE REALIZA LA TRANSACCION******************
                                                                     dtSeries, dvalordepositoaltadenominacion.ToString(), sNombrePersonaRealizaTransa, sCedulaPersonaRealizaTransa, sTipoIdentificacion,

                                                                     //******EXCLUSION COMISION*****
                                                                     sExclusionComision,

                                                                     out sPVError, out sDevFecha, out sDevConcepto, out sError))
                {
                    if (sPVError.Length == 0)
                    {
                        if (sExceptionWS.Length == 0)
                        {
                            Tipo = Tipo.Substring(Tipo.Length - 1, 1);
                            if (Tipo == "S")
                            {
                                grdInfoSocio.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#82FA58");//---
                                ((Label)grdInfoSocio.Rows[i].FindControl("lbEstadoTransaccionGRDINFOSO")).Text = "PROCESADO";
                                dtInfoDetRecaudacion.dtEmpresaCab.Rows[i]["ESTADO_TRANSACCION"] = "PROCESADO";

                                ((Label)grdInfoSocio.Rows[i].FindControl("lbCodigoMovimientoGRDINFOSO")).Text = sDevNumeTransaccion;
                                dtInfoDetRecaudacion.dtEmpresaCab.Rows[i]["CODIGO_MOVIMIENTO"] = sDevNumeTransaccion;

                                lblNumTransaInt.Text = sDevNumeTransaccion;

                                OKMessageBox1.ShowMessage("El proceso de Pago ha finalizado. Por favor verificar el estado de cado registro.");

                                btnSavePagoEfectivo.Enabled = false;
                                btnSavePagoCheque.Enabled = false;
                                ListaTransaAnula();
                                CargarDatos(((Label)grdInfoSocio.Rows[i].FindControl("lblCuentaContratoGRDINFOSO")).Text);
                                TotalCierre();

                                ((Label)grdInfoSocio.Rows[i].FindControl("lbValorDespuesPagoGRDINFOSO")).Text = lblMonTotPartAbiertas.Text;
                                ((Label)grdInfoSocio.Rows[i].FindControl("lbMesesPendientesGRDINFOSO")).Text = lblMesesPendientes.Text;

                                dtInfoDetRecaudacion.dtEmpresaCab.Rows[i]["MONTO_DESPUES_PAGO"] = lblMonTotPartAbiertas.Text;
                                dtInfoDetRecaudacion.dtEmpresaCab.Rows[i]["MES_PENDIENTE"] = lblMesesPendientes.Text;
                            }
                            else
                            {
                                grdInfoSocio.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#F6CECE");
                                ((Label)grdInfoSocio.Rows[i].FindControl("lbEstadoTransaccionGRDINFOSO")).Text = "ERROR EM..." + Mensaje;
                                dtInfoDetRecaudacion.dtEmpresaCab.Rows[i]["ESTADO_TRANSACCION"] = "ERROR EMP.ELEC..." + Mensaje;
                            }
                        }
                        else
                        {
                            if (sExceptionWS == "TIMEOUT")
                            {
                                grdInfoSocio.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#F6CECE");
                                ((Label)grdInfoSocio.Rows[i].FindControl("lbEstadoTransaccionGRDINFOSO")).Text = "Ha excedido el tiempo de espera, por favor actualice la página y proceda con el pago.";
                                dtInfoDetRecaudacion.dtEmpresaCab.Rows[i]["ESTADO_TRANSACCION"] = "Ha excedido el tiempo de espera, por favor actualice la página y proceda con el pago.";
                            }
                            else
                            {
                                grdInfoSocio.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#F6CECE");
                                ((Label)grdInfoSocio.Rows[i].FindControl("lbEstadoTransaccionGRDINFOSO")).Text = "Exception WS: " + sExceptionWS;
                                dtInfoDetRecaudacion.dtEmpresaCab.Rows[i]["ESTADO_TRANSACCION"] = "Exception WS: " + sExceptionWS;
                            }
                        }
                    }
                    else
                    {
                        grdInfoSocio.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#F6CECE");
                        ((Label)grdInfoSocio.Rows[i].FindControl("lbEstadoTransaccionGRDINFOSO")).Text = "MENSAJE BD : GUARDAR RECAUDACION " + sPVError;
                        dtInfoDetRecaudacion.dtEmpresaCab.Rows[i]["ESTADO_TRANSACCION"] = "MENSAJE BD : GUARDAR RECAUDACION " + sPVError;

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR RECAUDACION", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    }
                }
                else
                {
                    grdInfoSocio.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#F6CECE");
                    ((Label)grdInfoSocio.Rows[i].FindControl("lbEstadoTransaccionGRDINFOSO")).Text = "ERROR : GUARDAR RECAUDACION " + sError;
                    dtInfoDetRecaudacion.dtEmpresaCab.Rows[i]["ESTADO_TRANSACCION"] = "MENSAJE BD : GUARDAR RECAUDACION " + sError;

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR RECAUDACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    /*if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: SOCIO:");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }*/
                }
            }
        }
        catch (Exception ex)
        {
            grdInfoSocio.Rows[aux].BackColor = System.Drawing.ColorTranslator.FromHtml("#F6CECE");
            ((Label)grdInfoSocio.Rows[aux].FindControl("lbEstadoTransaccionGRDINFOSO")).Text = "Exception : GUARDAR RECAUDACION" + ex.Message;
            dtInfoDetRecaudacion.dtEmpresaCab.Rows[aux]["ESTADO_TRANSACCION"] = "Exception : GUARDAR RECAUDACION" + ex.Message;

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: GUARDAR RECAUDACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                /*OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CALCULAR RECAUDACION MULTIPLE");
                return;*/
            }
            else
            {
                /*OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;*/
            }
            //OKMessageBox1.ShowMessage("" + ex, "Exception : GUARDAR RECAUDACION");
        }

    }




    //*********************************************FIN FUNCIONES PARA EL INGRESO DE LAS TRANSACCIONES EN LA BASE DE DATOS***************************
    //*************************************************************************************************************************************************

    private void preparaImpresionComandos()
    {
        if (WebClientPrint.ProcessPrintJob(Request))
        {

            //////////////////////////////////////
            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);

            //full path of the txt file to be printed

            string sIP = Request["id"]; //  Request.UserHostAddress;
            string txtFilePath = @"c:\tmpo\EmpElec_" + sIP + ".txt";

            //create a temp file name for our txt file...
            string fileName = Guid.NewGuid().ToString("N") + System.IO.Path.GetExtension(txtFilePath);

            //Create a PrintFile object with the txt file
            PrintFile file = new PrintFile(txtFilePath, fileName);
            //Create a ClientPrintJob and send it back to the client!  
            
            ClientPrintJob cpj = new ClientPrintJob();
            
            //set file to print...
            cpj.BinaryPrinterCommands = System.IO.File.ReadAllBytes(txtFilePath);

            ////set ESC/POS commands to print...
            HttpApplicationState app = HttpContext.Current.Application;
            object printerCommands = app[PRINTER_COMMANDS];
            cpj.PrinterCommands = printerCommands.ToString();
            cpj.FormatHexValues = true;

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

    private void agregarTexto(List<string> L)
    {
        //string texto = "";
        //string NewLine = "0x0A"; //LF byte in hex notation

        //for (int i = 0; i < L.Count; i++)
        //    texto += L[i] + NewLine;
        //HttpApplicationState app = HttpContext.Current.Application;
        //app[PRINTER_COMMANDS] = texto;
        //ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);

        string sIP = Guid.NewGuid().ToString();// Request.UserHostAddress;
        string fic = @"c:\tmpo\EmpElec_" + sIP + ".txt";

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

        HttpApplicationState app = HttpContext.Current.Application;
        app[PRINTER_COMMANDS] = texto;
        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val() + '&id=" + sIP + "');</script>", false);

    }

    r2d2 r = new r2d2();
    //*****PARA VERIFICAR EN FORMATO .txt********
    /*private void agregarTexto(List<string> L)
    {
        string sIP = Request.UserHostAddress;

        string fic = r.pathTemp + @"temp\ImpComEempElec_" + sIP + ".txt";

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

    clsTexto t = new clsTexto();

    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
    }

    void ImprimirComprobante()
    {
        //objUsario obj = (objUsario)Session["usuarios"];

        try
        {
            objUsario obj = (objUsario)Session["usuarios"];

            string s;
            List<string> L = new List<string>();

            //s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);//elije recibo en TMU
            //L.Add(s);
            string ESC = "0x1B"; //ESC byte in hex notation

            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);

            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);

            s = ("    " + obj.SNomEmp);
            L.Add(s);

            s = (" COMPROBANTE DE PAGO EMPRESA ELECTRICA");
            L.Add(s);

            s = (" Tipo de Pago: " + lblTipoPagoImp.Text);
            L.Add(s);

            s = (" Comp. Pago Nro: " + lblNumTransa.Text);
            L.Add(s);

            s = (" # Transaccion: " + lblNumTransaInt.Text);
            L.Add(s);

            s = (" Socio: " + lblNombre.Text);
            L.Add(s);

            s = (" Cli.Cod./Cuenta Contrato: " + txtCuentaContrato.Text);
            L.Add(s);

            s = (" Cuenta Contrato: " + lblNumContrato.Text);
            L.Add(s);

            s = (" Medidor: " + lblNumMedidor.Text);
            L.Add(s);

            s = (" Dir.Servicio: " + lblDirServicio.Text);
            L.Add(s);

            s = (" Dir.Distr.Canton: " + lblDirDistritoCanton.Text);
            L.Add(s);

            s = ("");
            L.Add(s);

            s = (" DATOS DEL BENEFICIARIO");
            L.Add(s);

            s = (" Cédula/RUC: " + txtcedulaSocio.Text);
            L.Add(s);

            s = (" Nombres: " + txtNomBeneficiario.Text);
            L.Add(s);

            s = (" Telefono: " + txtTelefonoSocio.Text);
            L.Add(s);

            s = (" E-Mail: " + txtEmailBeneficiario.Text);
            L.Add(s);

            if (rblPagoCheque.Checked == true)
            {
                s = (" Numero de Cheque: " + txtIdCheque.Text);
                L.Add(s);

                s = (" Codigo del Banco: " + txtCodBanco.Text);
                L.Add(s);

                s = (" Nombre del Banco: " + ddlBancos.SelectedItem.ToString());
                L.Add(s);

                s = (" Cuenta del Banco: " + txtIdInterBanco.Text);
                L.Add(s);

                s = (" Cod. Pais Banco: " + txtCodigoPais.Text);
                L.Add(s);
            }

            s = "";
            L.Add(s);
            s = (" Valor Consumo:                   " + lblMontoPagaIP.Text.PadLeft(7));
            L.Add(s);
            s = (" Saldo Pendiente:                 " + lblMonTotPartAbiertas.Text.PadLeft(7));
            L.Add(s);
            s = (" Meses Cancelados:                " + lblMesPagoDet.Text.PadLeft(7));
            L.Add(s);
            s = (" Meses Pendientes:                " + lblMesesPendientes.Text.PadLeft(7));
            L.Add(s);
            s = (" Comision:                        " + lblValorPor.Text.PadLeft(7));
            L.Add(s);
            s = (" TOTAL CANCELADO:                 " + txtMontoPagar.Text.PadLeft(7));
            L.Add(s);

            s = "";
            L.Add(s);

            s = (" *******DELTALLE DE LA ULTIMA FACTURA*******");
            L.Add(s);

            s = (" (1) SERVICIO ELECTRICO Y ALUMBRADO");
            L.Add(s);
            s = (" Monto Energia:                 " + lblMontEnergia.Text.PadLeft(7));
            L.Add(s);
            s = (" Subsidios:                     " + lblMontoSubsidios.Text.PadLeft(7));
            L.Add(s);
            s = (" Comercializacion:              " + lblMontoComercializacion.Text.PadLeft(7));
            L.Add(s);
            s = (" Alumbrado Publico:             " + lblMontoAlumPub.Text.PadLeft(7));
            L.Add(s);
            s = (" TOTAL SERVICIO Y ALUM. PUB.:   " + lblTotServiElecAlumPub.Text.PadLeft(7));
            L.Add(s);

            s = ("");
            L.Add(s);

            s = (" (2) TOTAL VALORES PENDIENTES.: " + lblTotValPendientes.Text.PadLeft(7));
            L.Add(s);
            s = (" TOTAL RUBROS ELECTRICOS(1)+(2):" + lblTotRubElectricos.Text.PadLeft(7));
            L.Add(s);

            s = ("");
            L.Add(s);

            s = (" (3) RECAUDACION POR TERCEROS");
            L.Add(s);
            s = (" Contribucion Bomberos:         " + lblMontoContriBomberos.Text.PadLeft(7));
            L.Add(s);
            s = (" Recoleccion de Basura:         " + lblMontoTasaRecoBasura.Text.PadLeft(7));
            L.Add(s);
            s = (" TOTAL RECAUDACION POR TERCEROS:" + lblTotValRecuaTerceros.Text.PadLeft(7));
            L.Add(s);

            s = ("");
            L.Add(s);

            s = (" SUBSIDIOS DEL ESTADO");
            L.Add(s);
            s = (" Cocción Electrica:             " + lblMontoSubsidiosCocELectrica.Text.PadLeft(7));
            L.Add(s);
            s = (" Calentamiento de Agua:         " + lblMontoSubCalenAgua.Text.PadLeft(7));
            L.Add(s);
            s = (" Tarifa Electrica:              " + lblMontoSubTariElec.Text.PadLeft(7));
            L.Add(s);
            s = (" Tarifa Dignidad:               " + lblMontoSubTarifaDignidad.Text.PadLeft(7));
            L.Add(s);

            s = ("");
            L.Add(s);

            s = (" Fecha de pago: " + System.DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt"));
            L.Add(s);

            s = "";
            L.Add(s);

            s = "";
            L.Add(s);

            s = ("     __________________________");
            L.Add(s);
            s = ("             Cajero(a) ---");
            L.Add(s);
            s = ("            " + obj.SNomApe);
            L.Add(s);

            s = ("    ");
            L.Add(s);

            s = ("    ");
            L.Add(s);
            s = "";
            L.Add(s);

            s = (" ~~~~~GRACIAS POR SU PAGO~~~~~");
            L.Add(s);

            s = "";
            L.Add(s);
            s = (" Descargue sus facturas de la pagina web");
            L.Add(s);
            s = ("       www.centrosur.gob.ec");
            L.Add(s);

            //s = @"" + chr(27) + @"" + chr(105);//corta en TMU
            //L.Add(s);
            //s = @"" + chr(27) + @"" + chr(64);
            //L.Add(s);
            //s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
            //L.Add(s);
            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = @"" + chr(27) + @"" + chr(105) + @"" + chr(27) + @"" + chr(64) + @"" + chr(27) + @"" + chr(33) + @"" + chr(0);//corta en TMU
            L.Add(s);


            agregarTexto(L);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: IMPRIMIR COMPROBANTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR COMPROBANTE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ImprimirAnulacionComprobante()
    {
        //objUsario obj = (objUsario)Session["usuarios"];

        try
        {
            objUsario obj = (objUsario)Session["usuarios"];

            string s;
            List<string> L = new List<string>();

            //s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);//elije recibo en TMU
            //L.Add(s);
            string ESC = "0x1B"; //ESC byte in hex notation

            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);

            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);

            s = ("    " + obj.SNomEmp);
            L.Add(s);

            s = ("    COMPROBANTE DE PAGO EMPRESA ELECTRICA");
            L.Add(s);

            s = ("    Tipo de Pago: " + lblTipoPagoImp.Text);
            L.Add(s);

            s = ("    # Transaccion: " + lblNumTransa.Text);
            L.Add(s);

            s = ("    # Transaccion Interna: " + lblNumTransaInt.Text);
            L.Add(s);

            s = ("    Socio: " + lblNombre.Text);
            L.Add(s);

            s = ("    Cli.Cod./Cuenta Contrato: " + txtCuentaContrato.Text);
            L.Add(s);

            s = ("    Cuenta Contrato: " + lblNumContrato.Text);
            L.Add(s);

            s = ("    Medidor: " + lblNumMedidor.Text);
            L.Add(s);

            s = ("    Dir.Servicio: " + lblDirServicio.Text);
            L.Add(s);

            s = ("    Dir.Distr.Canton: " + lblDirDistritoCanton.Text);
            L.Add(s);

            s = ("");
            L.Add(s);

            s = ("    DATOS DEL BENEFICIARIO");
            L.Add(s);

            s = ("    Cédula/RUC: " + txtcedulaSocio.Text);
            L.Add(s);

            s = ("    Nombres: " + txtNomBeneficiario.Text);
            L.Add(s);

            s = ("    Telefono: " + txtTelefonoSocio.Text);
            L.Add(s);

            s = ("    E-Mail: " + txtEmailBeneficiario.Text);
            L.Add(s);

            if (rblPagoCheque.Checked == true)
            {
                s = ("    Numero de Cheque: " + txtIdCheque.Text);
                L.Add(s);

                s = ("    Código del Banco: " + txtCodBanco.Text);
                L.Add(s);

                s = ("    Nombre del Banco: " + ddlBancos.SelectedItem.ToString());
                L.Add(s);

                s = ("    Cuenta del Banco: " + txtIdInterBanco.Text);
                L.Add(s);

                s = ("    Cod. Pais Banco: " + txtCodigoPais.Text);
                L.Add(s);
            }

            s = ("    Monto Anulado: " + txtMontoPagar.Text);
            L.Add(s);

            s = ("    Fecha de Anulacion: " + System.DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt"));
            L.Add(s);

            s = "";
            L.Add(s);

            s = "";
            L.Add(s);

            s = ("       __________________________");
            L.Add(s);
            s = ("               Cajero(a) ---");
            L.Add(s);
            s = ("            " + obj.SNomApe);
            L.Add(s);

            s = ("    ");
            L.Add(s);

            s = ("    ");
            L.Add(s);
            s = "";
            L.Add(s);

            /*s = ("    ~~~~~GRACIAS POR SU PAGO~~~~~");
            L.Add(s);*/

            //s = @"" + chr(27) + @"" + chr(105);//corta en TMU
            //L.Add(s);
            //s = @"" + chr(27) + @"" + chr(64);
            //L.Add(s);
            //s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
            //L.Add(s);

            agregarTexto(L);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: IMPRIMIR COMPROBANTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR COMPROBANTE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void Reimprimir()
    {
        //objUsario obj = (objUsario)Session["usuarios"];

        try
        {
            objUsario obj = (objUsario)Session["usuarios"];

            string s;
            List<string> L = new List<string>();
            t.fConsolas("");
            //s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);//elije recibo en TMU
            //L.Add(s);
            string ESC = "0x1B"; //ESC byte in hex notation

            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);

            s = ESC + "SP" + "0x20";
            L.Add(s);

            s = ESC + "!" + "0x21";
            L.Add(s);

            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);

            s = ("    " + obj.SNomEmp);
            L.Add(s);

            s = (" COMPROBANTE DE PAGO EMPRESA ELECTRICA");
            L.Add(s);

            s = (" Tipo de Pago: " + lblTipoPagoImp.Text);
            L.Add(s);

            s = (" Comp. Pago Nro: " + lblNumTransa.Text);
            L.Add(s);

            s = (" # Transaccion: " + lblNumTransaInt.Text);
            L.Add(s);

            s = (" Socio: " + lblNombre.Text);
            L.Add(s);

            s = (" Cli.Cod./Cuenta Contrato: " + txtCuentaContrato.Text);
            L.Add(s);

            s = (" Cuenta Contrato: " + lblNumContrato.Text);
            L.Add(s);

            s = (" Medidor: " + lblNumMedidor.Text);
            L.Add(s);

            s = (" Dir.Servicio: " + lblDirServicio.Text);
            L.Add(s);

            s = (" Dir.Distr.Canton: " + lblDirDistritoCanton.Text);
            L.Add(s);

            s = ("");
            L.Add(s);

            s = (" DATOS DEL BENEFICIARIO");
            L.Add(s);

            s = (" Cedula/RUC: " + txtcedulaSocio.Text);
            L.Add(s);

            s = (" Nombres: " + txtNomBeneficiario.Text);
            L.Add(s);

            s = (" Telefono: " + txtTelefonoSocio.Text);
            L.Add(s);

            s = (" E-Mail: " + txtEmailBeneficiario.Text);
            L.Add(s);


            if (rblPagoCheque.Checked == true)
            {
                s = (" Numero de Cheque: " + txtIdCheque.Text);
                L.Add(s);

                s = (" Codigo del Banco: " + txtCodBanco.Text);
                L.Add(s);

                s = (" Nombre del Banco: " + ddlBancos.SelectedItem.ToString());
                L.Add(s);

                s = (" Cuenta del Banco: " + txtIdInterBanco.Text);
                L.Add(s);

                s = (" Cod. Pais Banco: " + txtCodigoPais.Text);
                L.Add(s);
            }

            s = "";
            L.Add(s);
            s = (" Valor Consumo:                 " + lblMonTotPartAbiertas.Text.PadLeft(7));
            L.Add(s);
            s = (" Saldo Pendiente:               " + lblSaldoPenImprime.Text.PadLeft(7));
            L.Add(s);
            s = (" Meses Pendientes:              " + lblMesesPendientes.Text.PadLeft(7));
            L.Add(s);
            s = (" Comision:                      " + lblValorPor.Text.PadLeft(7));
            L.Add(s);
            s = (" TOTAL CANCELADO:               " + txtMontoPagar.Text.PadLeft(7));
            L.Add(s);

            s = "";
            L.Add(s);

            s = (" *******DELTALLE DE A ULTIMA FACTURA*******");
            L.Add(s);

            s = (" (1) SERVICIO ELECTRICO Y ALUMBRADO");
            L.Add(s);
            s = (" Monto Energia:                 " + lblMontEnergia.Text.PadLeft(7));
            L.Add(s);
            s = (" Subsidios:                     " + lblMontoSubsidios.Text.PadLeft(7));
            L.Add(s);
            s = (" Comercializacion:              " + lblMontoComercializacion.Text.PadLeft(7));
            L.Add(s);
            s = (" Alumbrado Publico:             " + lblMontoAlumPub.Text.PadLeft(7));
            L.Add(s);
            s = (" TOTAL SERVICIO Y ALUM. PUB.:   " + lblTotServiElecAlumPub.Text.PadLeft(7));
            L.Add(s);

            s = ("");
            L.Add(s);

            s = (" (2) TOTAL VALORES PENDIENTES.: " + lblTotValPendientes.Text.PadLeft(7));//12
            L.Add(s);
            s = (" TOTAL RUBROS ELECTRICOS(1)+(2):" + lblTotRubElectricos.Text.PadLeft(7));
            L.Add(s);

            s = ("");
            L.Add(s);

            s = (" (3) RECAUDACION POR TERCEROS");
            L.Add(s);
            s = (" Contribucion Bomberos:         " + lblMontoContriBomberos.Text.PadLeft(7));
            L.Add(s);
            s = (" Recoleccion de Basura:         " + lblMontoTasaRecoBasura.Text.PadLeft(7));
            L.Add(s);
            s = (" TOTAL RECAUDACION POR TERCEROS:" + lblTotValRecuaTerceros.Text.PadLeft(7));
            L.Add(s);

            s = ("");
            L.Add(s);

            s = (" SUBSIDIOS DEL ESTADO");
            L.Add(s);
            s = (" Coccion Electrica:             " + lblMontoSubsidiosCocELectrica.Text.PadLeft(7));
            L.Add(s);
            s = (" Calentamiento de Agua:         " + lblMontoSubCalenAgua.Text.PadLeft(7));
            L.Add(s);
            s = (" Tarifa Electrica:              " + lblMontoSubTariElec.Text.PadLeft(7));
            L.Add(s);
            s = (" Tarifa Dignidad:               " + lblMontoSubTarifaDignidad.Text.PadLeft(7));
            L.Add(s);

            s = ("");
            L.Add(s);

            s = (" Fecha de pago: " + lblFechaPago.Text);
            L.Add(s);

            s = (" Fecha de Impresion: " + System.DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt"));
            L.Add(s);

            s = "";
            L.Add(s);

            s = "";
            L.Add(s);

            s = "";
            L.Add(s);

            s = ("     __________________________");
            L.Add(s);
            s = ("             Cajero(a) ---");
            L.Add(s);
            s = ("            " + obj.SNomApe);
            L.Add(s);

            s = ("    ");
            L.Add(s);

            s = ("    ");
            L.Add(s);
            s = "";
            L.Add(s);

            s = (" ~~~~~GRACIAS POR SU PAGO~~~~~");
            L.Add(s);

            s = "";
            L.Add(s);
            s = (" Descargue sus facturas de la pagina web");
            L.Add(s);
            s = ("       www.centrosur.gob.ec");
            L.Add(s);

            //s = @"" + chr(27) + @"" + chr(105);//corta en TMU
            //L.Add(s);
            //s = @"" + chr(27) + @"" + chr(64);
            //L.Add(s);
            //s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
            //L.Add(s);
            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = @"" + chr(27) + @"" + chr(105) + @"" + chr(27) + @"" + chr(64) + @"" + chr(27) + @"" + chr(33) + @"" + chr(0);//corta en TMU
            L.Add(s);

            agregarTexto(L);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: IMPRIMIR COMPROBANTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR COMPROBANTE");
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
        //PagarEfectivo();

        GuardarRecaudaciones();
    }

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        //PagarCheque();

        GuardarRecaudaciones();
    }

    void omb_SI3ButtonPressed(object sender, EventArgs args)
    {
        //AnularNumPago();
        GuardarRecaudaciones();
    }

    void omb_SI4ButtonPressed(object sender, EventArgs args)
    {
        CierreCaja();
    }

    void omb_SI5ButtonPressed(object sender, EventArgs args)
    {
        AnulaCionCierreCaja();
    }

    void omb_SI6ButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Configuraciones/RubrosTransacciones.aspx");
    }

    void omb_SI7ButtonPressed(object sender, EventArgs args)
    {
        GeneraTransa();
    }

    void omb_SI8ButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/APERTURACAJA.aspx");
    }

    void omb_NO8ButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Default2.aspx");
    }

    void omb_OK4ButtonPressed(object sender, EventArgs args)
    {
        OKMessageBox5.ShowMessage(lblMenCoop.Text);
    }

    void omb_OK5ButtonPressed(object sender, EventArgs args)
    {
        if (lblBanAnula.Text != "1")
        {
            RecuperaDatosPago(lblNumTransaInt.Text);

            ImprimirComprobante();
        }
        else
        {
            ImprimirAnulacionComprobante();
        }
    }

    protected void btnRecuperarDatos_Click(object sender, EventArgs e)
    {
        CargarDatos(txtCuentaContrato.Text);
        txtcedulaSocio.Text = null;
        lblValorPor.Text = lblAuxValorComision.Text;
        Decimal Comision = 0, TotPagar = 0, sum;
        //chkConsumidorFinal.Checked = false;

        try
        {
            Comision = Convert.ToDecimal(lblValorPor.Text);
            TotPagar = Convert.ToDecimal(lblMonTotPartAbiertas.Text);
        }
        catch { }

        if (lblMonTotPartAbiertas.Text != "0.00")
        {
            lblMontoPagaIP.Text = Convert.ToDecimal(TotPagar).ToString("#####0.00");
        }

        if (lblErrorWS.Text == "1" && lblBanAnula.Text != "1")
        {
            DatosBeneficiario();
            TransaOTSinIvaConIva();

            lblAccion.Text = "GRABAR";
            lblTipoProceso.Text = "C";
            GuardarTransaRecuaPub();
        }

        Comision = Convert.ToDecimal(lblValorPor.Text);
        sum = Comision + TotPagar;

        lblTotPagar.Text = Convert.ToDecimal(sum).ToString("#####0.00");

        //*****************

        if (lblErrorWS.Text == "1")
        {
            if (rblTipoRecaudacion.SelectedValue == "RM")
            {
                if (grdInfoSocio.Rows.Count > 0)
                {
                    if (((Label)grdInfoSocio.Rows[grdInfoSocio.Rows.Count - 1].FindControl("lblTelefonoGRDINFOSO")).Text.Length == 0 || ((Label)grdInfoSocio.Rows[grdInfoSocio.Rows.Count - 1].FindControl("lblEmailGRDINFOSO")).Text.Length == 0 ||
                        ((Label)grdInfoSocio.Rows[grdInfoSocio.Rows.Count - 1].FindControl("lblCedulaBeneficiarioGRDINFOSO")).Text.Length == 0 || ((Label)grdInfoSocio.Rows[grdInfoSocio.Rows.Count - 1].FindControl("lblNombreBeneficiarioGRDINFOSO")).Text.Length == 0)
                    {
                        txtCuentaContrato.Text = null;
                        lblSMSNumContrato.Text = null;
                        OKMessageBox1.ShowMessage("Tiene que completar los datos del Beneficiario ingresado anteriormente para agregar un nuevo registro...");
                        return;
                    }
                }

                btnAgregar_Click(null, null);
            }
            else
            {
                dsEmpresaElectrica dtInfoDetRecaudacion = (dsEmpresaElectrica)ViewState["infoDetalleRecaudacion"];
                dtInfoDetRecaudacion.dtEmpresaCab.Clear();
            }
        }
    }
    protected void txtCuentaContrato_TextChanged(object sender, EventArgs e)
    {
        btnRecuperarDatos_Click(null, null);
    }
    protected void rblPagoEfectivo_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            lblTipoPagoImp.Text = null;
            lblTipoPagoImp.Text = "Pago en Efectivo";

            LinkButton1.Visible = true;
            txtMontoPagar.Enabled = false;

            rblPagoCheque.Checked = false;
            btnSavePagoEfectivo.Visible = true;
            BtnNuevo.Visible = true;

            PnlCheque.Visible = false;

            txtIdCheque.Text = null;
            txtIdInterBanco.Text = null;

            pnlEfectivo1.Visible = true;
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: SELECCIONA PAGO EN EFECTIVO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONA PAGO EN EFECTIVO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void rblPagoCheque_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            lblTipoPagoImp.Text = null;
            lblTipoPagoImp.Text = "Pago en Cheque";

            LinkButton1.Visible = false;
            txtMontoPagar.Enabled = true;

            rblPagoEfectivo.Checked = false;
            PnlCheque.Visible = true;
            btnSavePagoEfectivo.Visible = false;
            BtnNuevo.Visible = false;

            txtIdCheque.Text = null;
            txtIdInterBanco.Text = null;

            pnlEfectivo1.Visible = false;

            ddlBancos_SelectedIndexChanged(null, null);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: SELECCIONA PAGO EN CHEQUE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONA PAGO EN CHEQUE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnSavePagoEfectivo_Click(object sender, EventArgs e)
    {
        if (rblTipoRecaudacion.SelectedValue == "RN")
            GuardarRecaudaciones();
        else
            GuardarRecaudacionesRM();

    }

    protected void btnSavePagoCheque_Click(object sender, EventArgs e)
    {
        if (rblTipoRecaudacion.SelectedValue == "RN")
            GuardarRecaudaciones();
        else
            GuardarRecaudacionesRM();
    }

    protected void btnCerrarCaja_Click(object sender, EventArgs e)
    {
        SINOMessageBox4.ShowMessage("Esta Seguro Realizar el Cierre de Caja?" + "<br><br>" +
                                     "<table border=" + "1px" + " width=" + "100%" + ">" +
                                        "<tr>" +
                                            "<td align=" + "center" + ">" +
                                               "MONTO" +
                                            "</td>" +
                                            "<td>" +
                                             txtMontoCierre.Text +
                                            "</td>" +
                                        "</tr>" +
                                    "</table>");
    }
    protected void btnMonAnuCierreCaja_Click(object sender, EventArgs e)
    {
        SINOMessageBox5.ShowMessage("Esta Seguro de Realizar la Anulación del Cierre de Caja?" + "<br><br>" +
                                    "<table border=" + "1px" + " width=" + "100%" + ">" +
                                       "<tr>" +
                                           "<td align=" + "center" + ">" +
                                              "MONTO" +
                                           "</td>" +
                                           "<td>" +
                                            txtMontoAnulaCierreCaja.Text +
                                           "</td>" +
                                       "</tr>" +
                                   "</table>");
    }
    protected void ddlBancos_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txtCodBanco.Text = ddlBancos.SelectedValue;

            string sPVError, sError;
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = (new clsSRP(objGen)).ListaBancos("1", txtCodBanco.Text, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        if (ds.Tables[0].Rows[0]["CODIGO_BANCO_COOP"].ToString().Length != 0)
                        {
                            lblCodBancoCOOP.Text = ds.Tables[0].Rows[0]["CODIGO_BANCO_COOP"].ToString();
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage("No existe el Código del Banco. Verificar en la Tabla --CAPTA_SRP_BANCOS--");
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Verificar los Datos del Banco en la tabla --CAPTA_SRP_BANCOS--");
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CODIGO BANCO COOP.", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CODIGO BANCO COOP.");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CODIGO BANCO COOP.", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CODIGO BANCO COOP.");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: CODIGO BANCO COOP", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CODIGO BANCO COOP");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void txtNumPagoTransa_TextChanged(object sender, EventArgs e)
    {
        txtNumPagoTransa.Text = lblSecuencia.Text;
        txtNumPagoTransa.Text = txtNumPagoTransa.Text.PadLeft(12, '0');
    }
    protected void BtnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/EmpresaElectrica/RecaudacionMultipleEmpresaElectrica.aspx");
    }
    protected void grdTransaccionesAnula_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            lblBanAnula.Text = "0";
            try
            {
                lblBanAnula.Text = "1";

                for (int i = 0; i < grdTransaccionesAnula.Rows.Count; i++)
                    grdTransaccionesAnula.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdTransaccionesAnula.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                string sIdTransaccionIP, sEfecCheque;
                Decimal sMonto = 0;

                txtCuentaContrato.Text = ((Label)grdTransaccionesAnula.Rows[rowNum].FindControl("lblCodContratoGRDTRANSAANULA")).Text;
                //txtCuentaContrato_TextChanged(null, null);
                sIdTransaccionIP = ((Label)grdTransaccionesAnula.Rows[rowNum].FindControl("lblCodTransaIPGRDTRANSAANULA")).Text;
                sEfecCheque = ((Label)grdTransaccionesAnula.Rows[rowNum].FindControl("lblFormaPagoGRDTRANSAANULA")).Text;
                lblCodMovimiento.Text = ((Label)grdTransaccionesAnula.Rows[rowNum].FindControl("lblCodMoviTransaGRDTRANSAANULA")).Text;

                lblNumTransa.Text = ((Label)grdTransaccionesAnula.Rows[rowNum].FindControl("lblCodTransaIPGRDTRANSAANULA")).Text;

                txtcedulaSocio.Text = ((Label)grdTransaccionesAnula.Rows[rowNum].FindControl("lblIdBeneficiarioGRDTRANSAANULA")).Text;
                txtNomBeneficiario.Text = ((Label)grdTransaccionesAnula.Rows[rowNum].FindControl("lblNomBeneficiarioGRDTRANSAANULA")).Text;
                txtCodSocioBene.Text = ((Label)grdTransaccionesAnula.Rows[rowNum].FindControl("lblCodSocioBeneGRDTRANSAANULA")).Text;
                ddlSocio.SelectedValue = ((Label)grdTransaccionesAnula.Rows[rowNum].FindControl("lblSocioBeneGRDTRANSAANULA")).Text;
                txtTelefonoSocio.Text = ((Label)grdTransaccionesAnula.Rows[rowNum].FindControl("lblTelefonoBeneGRDTRANSAANULA")).Text;
                txtEmailBeneficiario.Text = ((Label)grdTransaccionesAnula.Rows[rowNum].FindControl("lblEmailBeneGRDTRANSAANULA")).Text;

                lblCodTransaOTComi.Text = ((Label)grdTransaccionesAnula.Rows[rowNum].FindControl("lblCodTransaOTComiGRDTRANSAANULA")).Text;

                lblValorPor.Text = ((Label)grdTransaccionesAnula.Rows[rowNum].FindControl("lblValorComisionGRDTRANSAANULA")).Text;

                if (sEfecCheque == "EFECTIVO")
                {
                    LinkButton1.Enabled = true;
                    txtMontoPagar.Text = ((Label)grdTransaccionesAnula.Rows[rowNum].FindControl("lblValorGRDTRANSAANULA")).Text;
                    lblTotPagar.Text = txtMontoPagar.Text;
                    sMonto = Convert.ToDecimal(((Label)grdTransaccionesAnula.Rows[rowNum].FindControl("lblValorGRDTRANSAANULA")).Text) - (Convert.ToDecimal(lblValorPor.Text));

                    lblMonTotPartAbiertas.Text = Convert.ToDecimal(sMonto).ToString("#####0.00");

                    ListaDesgloseEfectivo();
                }
                else
                {
                    txtMontoPagar.Text = ((Label)grdTransaccionesAnula.Rows[rowNum].FindControl("lblValorGRDTRANSAANULA")).Text;
                    sMonto = Convert.ToDecimal(((Label)grdTransaccionesAnula.Rows[rowNum].FindControl("lblValorGRDTRANSAANULA")).Text) - (Convert.ToDecimal(lblValorPor.Text));
                    lblMonTotPartAbiertas.Text = Convert.ToDecimal(sMonto).ToString("#####0.00");

                    LinkButton1.Enabled = false;
                    CargarBilletes();
                    TotalTotal.Text = null;
                    //txtMontoPagar.Text = null;
                    txtObsPagoEfec.Text = null;
                }

                if (sEfecCheque == "EFECTIVO" || sEfecCheque == "CHEQUE")
                {
                    rblPagoEfectivo.Checked = true;
                    rblPagoEfectivo.Enabled = true;
                    rblPagoCheque.Checked = false;
                    rblPagoCheque.Enabled = false;

                    rblPagoEfectivo_CheckedChanged(null, null);
                }
                /*else 
                {
                    rblPagoCheque.Checked = true;
                    rblPagoCheque.Enabled = true;
                    rblPagoEfectivo.Checked = false;
                    rblPagoEfectivo.Enabled = false;

                    rblPagoCheque_CheckedChanged(null, null);

                    txtIdCheque.Text = ((Label)grdTransaccionesAnula.Rows[rowNum].FindControl("lblNumChequeGRDTRANSAANULA")).Text;
                    ddlBancos.SelectedValue = ((Label)grdTransaccionesAnula.Rows[rowNum].FindControl("lblCodBancoGRDTRANSAANULA")).Text;
                    ddlBancos_SelectedIndexChanged(null, null);
                    txtIdInterBanco.Text = ((Label)grdTransaccionesAnula.Rows[rowNum].FindControl("lblNumCtaBancoGRDTRANSAANULA")).Text;
                    txtCodigoPais.Text = ((Label)grdTransaccionesAnula.Rows[rowNum].FindControl("lblCodPaisBancoGRDTRANSAANULA")).Text;
                }*/
                string[] IDTransaIP = new string[3];

                char[] delimiterChars = { '-' };
                string[] words = sIdTransaccionIP.Split(delimiterChars);

                txtPid.Text = words[0];
                txtOffiIntTransaCajInt.Text = words[1];
                txtIDFechaTransa.Text = words[2];
                txtNumPagoTransa.Text = words[3];

                RecuperaDatos(((Label)grdTransaccionesAnula.Rows[rowNum].FindControl("lblCodMoviTransaGRDTRANSAANULA")).Text);

                ControlesAnulacionPago();
                TabContainer1.ActiveTabIndex = 0;

                btnImprimir.Visible = false;
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: SELECCIONAR ANULAR PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR ANULAR PAGO");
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
    protected void btnAnulaPago_Click(object sender, EventArgs e)
    {
        OKMessageBox1.ShowMessage("No tiene permisos para anular las transacciones");
        return;

        GuardarRecaudaciones();
    }
    protected void btnAnulaPagoCheque_Click(object sender, EventArgs e)
    {
        OKMessageBox1.ShowMessage("No tiene permisos para anular las transacciones");
        return;

        GuardarRecaudaciones();
    }
    protected void imgProcesar_Click(object sender, ImageClickEventArgs e)
    {
        Busqueda();
        ModalPopupExtender5.Show();
    }
    protected void btnImprimir_Click(object sender, EventArgs e)
    {
        Reimprimir();
    }
    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        btnAnulaPago.Visible = false;
        btnAnulaPagoCheque.Visible = false;

        txtFechaInicio.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        imgProcesar_Click(null, null);
    }
    protected void grdBusqueda_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            lblBanAnula.Text = "0";
            try
            {
                //***12345
                for (int i = 0; i < grdBusqueda.Rows.Count; i++)
                    grdBusqueda.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdBusqueda.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                string sIdTransaccionIP, sEfecCheque;

                txtCuentaContrato.Text = ((Label)grdBusqueda.Rows[rowNum].FindControl("lblCodContratoBUSGRDTRANSAANULA")).Text;
                CargarDatosReimprime();
                sIdTransaccionIP = ((Label)grdBusqueda.Rows[rowNum].FindControl("lblCodTransaBUSIPGRDTRANSAANULA")).Text;
                txtMontoPagar.Text = ((Label)grdBusqueda.Rows[rowNum].FindControl("lblValorBUSGRDTRANSAANULA")).Text;
                sEfecCheque = ((Label)grdBusqueda.Rows[rowNum].FindControl("lblFormaPagoBUSGRDTRANSAANULA")).Text;
                lblCodMovimiento.Text = ((Label)grdBusqueda.Rows[rowNum].FindControl("lblCodMoviTransaBUSGRDTRANSAANULA")).Text;
                lblFechaPago.Text = ((Label)grdBusqueda.Rows[rowNum].FindControl("lblFechaBUSGRDTRANSAANULA")).Text;

                lblNumTransa.Text = ((Label)grdBusqueda.Rows[rowNum].FindControl("lblCodTransaBUSIPGRDTRANSAANULA")).Text;
                lblNumTransaInt.Text = ((Label)grdBusqueda.Rows[rowNum].FindControl("lblCodMoviTransaBUSGRDTRANSAANULA")).Text;

                if (sEfecCheque == "EFECTIVO")
                {
                    rblPagoEfectivo.Checked = true;
                    rblPagoEfectivo.Enabled = true;
                    rblPagoCheque.Checked = false;
                    rblPagoCheque.Enabled = false;

                    rblPagoEfectivo_CheckedChanged(null, null);

                    btnSavePagoEfectivo.Enabled = false;
                }
                else
                {
                    rblPagoCheque.Checked = true;
                    rblPagoCheque.Enabled = true;
                    rblPagoEfectivo.Checked = false;
                    rblPagoEfectivo.Enabled = false;

                    rblPagoCheque_CheckedChanged(null, null);

                    btnSavePagoCheque.Enabled = false;

                    txtIdCheque.Text = ((Label)grdBusqueda.Rows[rowNum].FindControl("lblNumChequeBUSGRDTRANSAANULA")).Text;
                    ddlBancos.SelectedValue = ((Label)grdBusqueda.Rows[rowNum].FindControl("lblCodBancoBUSGRDTRANSAANULA")).Text;
                    ddlBancos_SelectedIndexChanged(null, null);
                    txtIdInterBanco.Text = ((Label)grdBusqueda.Rows[rowNum].FindControl("lblNumCtaBancoBUSGRDTRANSAANULA")).Text;
                    txtCodigoPais.Text = ((Label)grdBusqueda.Rows[rowNum].FindControl("lblCodPaisBancoBUSGRDTRANSAANULA")).Text;
                }
                string[] IDTransaIP = new string[3];

                char[] delimiterChars = { '-' };
                string[] words = sIdTransaccionIP.Split(delimiterChars);

                txtPid.Text = words[0];
                txtOffiIntTransaCajInt.Text = words[1];
                txtIDFechaTransa.Text = words[2];
                txtNumPagoTransa.Text = words[3];

                RecuperaDatos(((Label)grdBusqueda.Rows[rowNum].FindControl("lblCodMoviTransaBUSGRDTRANSAANULA")).Text);
                TabContainer1.ActiveTabIndex = 0;

                btnImprimir.Visible = true;
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: SELECCIONAR BUSQUEDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR BUSQUEDA");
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
    protected void btnGenArchivo_Click(object sender, EventArgs e)
    {
        try
        {
            if (fupArchivo.HasFile)
            {
                // Se verifica que la extensión sea de un formato válido
                string ext = fupArchivo.PostedFile.FileName;
                ext = ext.Substring(ext.LastIndexOf(".") + 1).ToLower();
                string[] formatos =
                  new string[] { "csv" };
                if (Array.IndexOf(formatos, ext) < 0)
                    OKMessageBox1.ShowMessage("Formato de archivo no valido...");
                else
                    GuardarArchivo(fupArchivo.PostedFile);
                //else
                //    GuardarBD(fileUploader1.PostedFile);
            }
            else
                OKMessageBox1.ShowMessage("Seleccione un archivo del disco duro...");
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: SELECCIONAR ARCHIVO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR ARCHIVO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void GuardarArchivo(HttpPostedFile file)
    {
        // Se carga la ruta física de la carpeta temp del sitio
        string ruta = Server.MapPath("~/csv");

        // Si el directorio no existe, crearlo
        if (!Directory.Exists(ruta))
            Directory.CreateDirectory(ruta);

        string archivo = String.Format("{0}\\{1}", ruta, file.FileName);

        file.SaveAs(archivo);

        GuardarDatos(archivo);
    }

    DataTable DevolverDatos(string sFile)
    {
        WorkBook m_book = new WorkBook();
        m_book.readCSV(sFile);

        //Read data from spreadsheet.
        DataTable customersTable = m_book.ExportDataTable();
        return customersTable;
    }

    private void agregarTexto1(List<string> L)
    {
        string sIP = Request.UserHostAddress;
        //string fic = @"tmpo\gecla_" + sIP + ".txt";
        string fic = r.pathTemp + @"temp\AJUSTES_" + txtGrupOffiInternaCajaInt.Text + "-" + txtFecAgruPagos.Text + txtNumGrup.Text + ".csv";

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

        Response.Redirect("~/printxls.aspx?archivo=" + fic);

    }

    private void GuardarDatos(string sFile)
    {
        try
        {
            string sMensajeRed, sPVError, sError;
            DataTable dt = DevolverDatos(sFile);

            objGeneral objGen = (objGeneral)Session["servidor"];

            if ((new clsSRP((objGeneral)Session["servidor"])).GuardaTransaEMELEC(dt, out sMensajeRed, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {//
                    DataSet ds = (new clsSRP(objGen)).ListTransaAjustes(System.DateTime.Now.ToString("dd/MM/yyyy"), out sPVError, out sError);
                    {
                        clsTexto t = new clsTexto();

                        string s;
                        List<string> L = new List<string>();

                        if (ds.Tables[0].Rows.Count != 0)
                        {
                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                s = ("" + "R," +
                                          ds.Tables[0].Rows[i]["CODIGO_EMP_ELEC"] + "," +
                                          ds.Tables[0].Rows[i]["CODIGO_CAJA"] + "," +
                                          ds.Tables[0].Rows[i]["CODIGO_TRANSACCION_IP"] + "," +
                                          System.DateTime.Now.ToString("yyyy-MM-dd")
                                          );
                                L.Add(s);
                            }
                        }

                        if (ds.Tables[1].Rows.Count != 0)
                        {
                            for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                            {
                                s = ("" + "P," +
                                          lblCodEmpresa.Text + "," +
                                          lblCodCaja.Text + "," +
                                          txtGrupOffiInternaCajaInt.Text + "-" + txtFecAgruPagos.Text + txtNumGrup.Text + "," +
                                          ds.Tables[1].Rows[i]["CODIGO_TRANSACCION_IP"].ToString() + "," +
                                          ds.Tables[1].Rows[i]["VALOR_RECAUDACION"].ToString() + "," +
                                          System.DateTime.Now.ToString("yyyy-MM-dd") + "," +
                                          ds.Tables[1].Rows[i]["ITEM_TEXT"].ToString() + "," +
                                          ds.Tables[1].Rows[i]["CODIGO_CONTRATO"].ToString());
                                L.Add(s);
                            }
                        }
                        t.cierra();
                        agregarTexto1(L);
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR TRANSA. EMP. ELEC.", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR TRANSA. EMP. ELEC.");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR TRANSA. EMP. ELEC.", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR TRANSA. EMP. ELEC.");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: VERIFICAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VERIFICAR DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnDesgloseEmpElec_Click(object sender, EventArgs e)
    {
        ModalPopupExtender3.Show();
    }
    protected void txtcedulaSocio_TextChanged(object sender, EventArgs e)
    {
        string ErrorCed;

        lblValorPor.Text = lblAuxValorComision.Text;

        ddlSocio.SelectedIndex = 0;
        ddlSocio_SelectedIndexChanged(null, null);

        if (txtcedulaSocio.Text =="2222222222" || txtcedulaSocio.Text == "5555555555" || txtcedulaSocio.Text == "6666666666" || txtcedulaSocio.Text == "7777777777")
        {
            OKMessageBox1.ShowMessage("Cedula no valida");
            return;
        }

        ValidaCedulaRUC(txtcedulaSocio.Text, out ErrorCed);
        if (ErrorCed.Length == 0)
        {
            DatosBeneficiario();
        }
        else
        {
            lblValorPor.Text = lblAuxValorComision.Text;
            OKMessageBox1.ShowMessage(ErrorCed, "VALIDA CEDULA RUC");
            txtNomBeneficiario.Text = null;
            txtCodSocioBene.Text = null;
            ddlSocio.SelectedIndex = 0;
            ddlSocio_SelectedIndexChanged(null, null);
            txtTelefonoSocio.Text = null;
            txtEmailBeneficiario.Text = null;
        }
    }

    protected void btnGenerarTransacciones_Click(object sender, EventArgs e)
    {
        SINOMessageBox7.ShowMessage("¿Esta Seguro de Generar las Transacciones?");
    }

    protected void ddlSocio_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlSocio.SelectedValue == "N")
            {
                if (lblValorPor.Text.Length != 0)
                {
                    decimal sIva = 0, sValorIVa = 0;

                    //--Para validar si se cobra o no la comision
                    if (lblExclusionComision.Text == "N")
                        lblValorPor.Text = "0.00";
                    else
                        lblValorPor.Text = lblAuxValorComision.Text;


                    sIva = Convert.ToDecimal(Convert.ToDecimal(ddlPorcentajeIVA.SelectedValue) / 100);

                    sValorIVa = Convert.ToDecimal(Convert.ToDecimal(lblValorPor.Text) * sIva);

                    lblValorPor.Text = Convert.ToDecimal(Convert.ToDecimal(lblValorPor.Text) + sValorIVa).ToString("#####0.00");

                    decimal Comision, TotPagar = 0, sum;

                    try
                    {
                        Comision = Convert.ToDecimal(lblValorPor.Text);
                        TotPagar = Convert.ToDecimal(lblMonTotPartAbiertas.Text);
                    }
                    catch { }


                    Comision = Convert.ToDecimal(lblValorPor.Text);
                    sum = Comision + TotPagar;

                    lblTotPagar.Text = Convert.ToDecimal(sum).ToString("#####0.00");
                }
                else
                {
                    OKMessageBox1.ShowMessage("No existe el Valor de la Comisión...", "MESNAJE : CALCULA IVA");
                }
            }
            else
            {

                decimal Comision, TotPagar = 0, sum;

                lblValorPor.Text = lblAuxValorComision.Text;

                //--Para validar si se cobra o no la comision
                if (lblExclusionComision.Text == "N")
                    lblValorPor.Text = "0.00";
                else

                    lblValorPor.Text = lblAuxValorComision.Text;
                try
                {
                    Comision = Convert.ToDecimal(lblValorPor.Text);
                    TotPagar = Convert.ToDecimal(lblMonTotPartAbiertas.Text);
                }
                catch { }


                Comision = Convert.ToDecimal(lblValorPor.Text);
                sum = Comision + TotPagar;

                lblTotPagar.Text = Convert.ToDecimal(sum).ToString("#####0.00");
            }

            TransaOTSinIvaConIva();//*********LLAMA A LA FUNCION PARA CARGAR LOS CODIGOS DE TRANSACCION Y CONCEPTO PARA LA COMISION
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: CALCULAR IVA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CALCULAR IVA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    protected void rblTipoRecaudacion_SelectedIndexChanged(object sender, EventArgs e)
    {
        pnldatosIndividual.Visible = false;
        pnlDatosMultiple.Visible = false;
        btnAgregar.Visible = false;

        rblPagoCheque.Enabled = false;

        rblPagoEfectivo.Checked = true;

        LinkButton1.Enabled = false;

        if (rblTipoRecaudacion.SelectedValue == "RN")
        {
            pnldatosIndividual.Visible = true;
            rblPagoCheque.Enabled = true;
            LinkButton1.Enabled = true;
        }
        else
        {
            pnlDatosMultiple.Visible = true;
            btnAgregar.Visible = true;
        }
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        try
        {
            string sNombre = "", sCedula = "", sTelefono = "", sEmail = "";
            dsEmpresaElectrica dtInfoDetRecaudacion = (dsEmpresaElectrica)ViewState["infoDetalleRecaudacion"];

            sNombre = txtNomBeneficiario.Text;
            sCedula = txtcedulaSocio.Text;
            sTelefono = txtTelefonoSocio.Text;
            sEmail = txtEmailBeneficiario.Text;
            if (lblNumContrato.Text.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la cuenta del contrato...");
                return;
            }

            if (lblNewReg.Text == "NEW")
            {
                for (int i = 0; i < grdInfoSocio.Rows.Count; i++)
                {
                    if (lblNumContrato.Text == ((Label)grdInfoSocio.Rows[i].FindControl("lblCuentaContratoGRDINFOSO")).Text)
                    {
                        lblNumContrato.Text = null;
                        txtCuentaContrato.Text = null;
                        lblSMSNumContrato.Text = null;
                        txtcedulaSocio.Text = null;
                        txtNomBeneficiario.Text = null;//--Nombre Beneficiario
                        txtCodSocioBene.Text = null;//----Codigo Socio
                        ddlSocio.SelectedValue = null;//---Socio = S No es socios = N
                        txtTelefonoSocio.Text = null;//---Telefono del Beneficiario
                        txtEmailBeneficiario.Text = null;//---Email del Beneficiario
                        chkConsumidorFinal.Checked = false;
                        lblNewReg.Text = "NEW";

                        OKMessageBox1.ShowMessage("La cuenta contrato que desea ingresar ya se agrego anteriormente...");
                        return;
                    }
                }
            }


            if (lblNewReg.Text == "NEW")
            {
                if (txtcedulaSocio.Text.Length == 0)
                {
                    chkConsumidorFinal.Checked = true;

                    ddlTipoIdentificacion_SelectedIndexChanged(null, null);
                }

                if (Convert.ToDecimal(lblMonTotPartAbiertas.Text) == 0)
                {
                    txtCuentaContrato.Text = null;
                    OKMessageBox1.ShowMessage("No se puede agregar al Socio debido a que el costo de la Energía Eléctrica es cero (0)");
                    return;
                }


                dtInfoDetRecaudacion.dtEmpresaCab.Rows.Add(lblNombre.Text,//--Nombre
                                                           lblNumContrato.Text,//---Codigo Contrato
                                                           txtcedulaSocio.Text,//---Cedula Beneficiario
                                                           txtNomBeneficiario.Text,//--Nombre Beneficiario
                                                           txtCodSocioBene.Text,//----Codigo Socio
                                                           ddlSocio.SelectedValue,//---Socio = S No es socios = N
                                                           txtTelefonoSocio.Text,//---Telefono del Beneficiario
                                                           txtEmailBeneficiario.Text,//---Email del Beneficiario
                                                           lblMonTotPartAbiertas.Text,//---Monto Total partidas Abiertas
                                                           lblValorPor.Text,//---Valor de la Comision
                                                           lblTotPagar.Text,//---Total
                                                           lblTotPagar.Text,//---Monto a Pagar
                                                           ".",//--Observaciones
                                                           "",//----Codigo PID
                                                           lblCuentaActivaEmpElec.Text,//---CUENTA_ACTIVA
                                                           lblNumMedidor.Text,//----NUMERO_MEDIDOR
                                                           lblDirServicio.Text,//--DIRECCION_SERVICIO
                                                           lblDirDistritoCanton.Text,//----DIR_DISTRITO_CANTON
                                                           lblValConsumoKWH.Text,//---VAL_CONSUMO_KWH
                                                           lblLecturaActual.Text,//----LECTURA_ACTUAL
                                                           lblCliHorario.Text,//----CLIENTE_HORARIO
                                                           lblMesesPendientes.Text,//---MESES_PENDIENTES
                                                           lblMontEnergia.Text,//---MONTO_ENERGIA
                                                           lblMontoSubsidios.Text,//----MONTO_SUBSIDIOS
                                                           lblMontoComercializacion.Text,//---MONTO_COMERCIALIZACION
                                                           lblMontoAlumPub.Text,//----MONTO_ALUMBRADO
                                                           lblTotServiElecAlumPub.Text,//---TOT_SER_ELEC_ALUM_PUB
                                                           lblTotValPendientes.Text,//---TOTAL_PENDIENTES
                                                           lblMontoContriBomberos.Text,//---MONTO_BOMBEROS
                                                           lblMontoTasaRecoBasura.Text,//--MONTO_BASURA
                                                           lblTotValRecuaTerceros.Text,//--TOTAL_TERCEROS
                                                           lblTotRubElectricos.Text,//---TOTAL_ELECTRICIDAD
                                                           lblTotPagarRubElecTerceros.Text,//---TOTAL_PAGAR
                                                           lblMontoSubsidiosCocELectrica.Text,//---MONTO_COCCION_ELECTRICA
                                                           lblMontoSubCalenAgua.Text,//--MONTO_CALENTAMIENTO_AGUA
                                                           lblMontoSubTariElec.Text,//--MONTO_TARIFA_ELECTRICA
                                                           lblMontoSubTarifaDignidad.Text,//--MONTO_TARIFA_DIGNIDAD
                                                           lblPartyRef.Text,//---CODIGO_CLIENTE
                                                           "PENDIENTE", //----ESTADO_TRANSACCION
                                                           "",//--CODIGO_MOVIMIENTO
                                                           "",//--MONTO_DESPUES_PAGO
                                                           "",//--MES_PENDIENTE
                                                           txtNombreRealizaTransa.Text,//---NOMBRE_REALIZA_TRANSA
                                                           txtCedulaPersonaRealzaTransa.Text,//---CEDULA_REALIZA_TRANSA
                                                           ddlTipoIdentificacion.SelectedValue, //--CODIGO QUE IDENTIFICA EL TIPO DE DOCUMETO CEDULA, PASAPORTE, RUC, CONSUMIDOR FINAL
                                                           lblExclusionComision.Text //---EXCLUSION_COMISION
                                                           );
            }
            else
            {
                int rowNum = Convert.ToInt32(lblNewReg.Text);

                dtInfoDetRecaudacion.dtEmpresaCab.Rows[rowNum]["CEDULA_BENEFICIARIO"] = txtcedulaSocio.Text;
                dtInfoDetRecaudacion.dtEmpresaCab.Rows[rowNum]["NOMBRE_BENEFICIARIO"] = txtNomBeneficiario.Text;
                dtInfoDetRecaudacion.dtEmpresaCab.Rows[rowNum]["CODIGO_SOCIO"] = txtCodSocioBene.Text;
                dtInfoDetRecaudacion.dtEmpresaCab.Rows[rowNum]["TELEFONO"] = txtTelefonoSocio.Text;
                dtInfoDetRecaudacion.dtEmpresaCab.Rows[rowNum]["E_MAIL"] = txtEmailBeneficiario.Text;
                dtInfoDetRecaudacion.dtEmpresaCab.Rows[rowNum]["COMISION"] = lblValorPor.Text;
                dtInfoDetRecaudacion.dtEmpresaCab.Rows[rowNum]["TOTAL"] = lblTotPagar.Text;
                dtInfoDetRecaudacion.dtEmpresaCab.Rows[rowNum]["MONTO_PAGAR"] = lblMontoaPagar.Text;
                dtInfoDetRecaudacion.dtEmpresaCab.Rows[rowNum]["ESTADO_TRANSACCION"] = "PENDIENTE";

                dtInfoDetRecaudacion.dtEmpresaCab.Rows[rowNum]["NOMBRE_REALIZA_TRANSA"] = txtNombreRealizaTransa.Text;
                dtInfoDetRecaudacion.dtEmpresaCab.Rows[rowNum]["CEDULA_REALIZA_TRANSA"] = txtCedulaPersonaRealzaTransa.Text;
                
            }

            ViewState["infoInventario"] = dtInfoDetRecaudacion;
            grdInfoSocio.DataSource = dtInfoDetRecaudacion.dtEmpresaCab;
            grdInfoSocio.DataBind();

            CalcularPagoRM();

            txtCuentaContrato.Text = null;
            lblSMSNumContrato.Text = null;
            txtcedulaSocio.Text = null;
            txtNomBeneficiario.Text = null;//--Nombre Beneficiario
            txtCodSocioBene.Text = null;//----Codigo Socio
            ddlSocio.SelectedValue = null;//---Socio = S No es socios = N
            txtTelefonoSocio.Text = null;//---Telefono del Beneficiario
            txtEmailBeneficiario.Text = null;//---Email del Beneficiario
            chkConsumidorFinal.Checked = false;
            lblNewReg.Text = "NEW";
            lblMontoaPagar.Text = null;
            txtNombreRealizaTransa.Text = null;
            txtCedulaPersonaRealzaTransa.Text = null;

            if (sNombre.Length == 0 || sCedula.Length == 0 || sTelefono.Length == 0 || sEmail.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Completar los Datos de Beneficiario...");
            }

        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: AGREGAR RECAUDACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR RECAUDACIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdInfoSocio_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdInfoSocio.Rows.Count; i++)
                    grdInfoSocio.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdInfoSocio.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNewReg.Text = rowNum.ToString();

                txtcedulaSocio.Text = ((Label)grdInfoSocio.Rows[rowNum].FindControl("lblCedulaBeneficiarioGRDINFOSO")).Text;
                txtNomBeneficiario.Text = ((Label)grdInfoSocio.Rows[rowNum].FindControl("lblNombreBeneficiarioGRDINFOSO")).Text;
                txtCodSocioBene.Text = ((Label)grdInfoSocio.Rows[rowNum].FindControl("lblCodigoSocioGRDINFOSO")).Text;
                ddlSocio.SelectedValue = ((Label)grdInfoSocio.Rows[rowNum].FindControl("lblEsSocioGRDINFOSO")).Text;
                ddlSocio_SelectedIndexChanged(null, null);
                txtTelefonoSocio.Text = ((Label)grdInfoSocio.Rows[rowNum].FindControl("lblTelefonoGRDINFOSO")).Text;
                txtEmailBeneficiario.Text = ((Label)grdInfoSocio.Rows[rowNum].FindControl("lblEmailGRDINFOSO")).Text;

                txtNombreRealizaTransa.Text = ((Label)grdInfoSocio.Rows[rowNum].FindControl("lblNombreRealizaTransaGRDINFOSO")).Text;
                txtCedulaPersonaRealzaTransa.Text = ((Label)grdInfoSocio.Rows[rowNum].FindControl("lblCedulaRealizaTransaGRDINFOSO")).Text;

                if (((Label)grdInfoSocio.Rows[rowNum].FindControl("lblCedulaBeneficiarioGRDINFOSO")).Text == "9999999999999")
                    chkConsumidorFinal.Checked = true;
                else
                    chkConsumidorFinal.Checked = false;


                lblValorPor.Text = ((Label)grdInfoSocio.Rows[rowNum].FindControl("lblComisionGRDINFOSO")).Text;
                lblTotPagar.Text = ((Label)grdInfoSocio.Rows[rowNum].FindControl("lblTotalPagarGRDINFOSO")).Text;
                lblMontoaPagar.Text = ((TextBox)grdInfoSocio.Rows[rowNum].FindControl("txtMontoPagarGRDINFOSO")).Text;
                ddlTipoIdentificacion.SelectedValue = ((Label)grdInfoSocio.Rows[rowNum].FindControl("lblTipoIdentificacion")).Text;
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: SELECCIONAR REGISTRO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR REGISTRO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "eliminar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                dsEmpresaElectrica dtInfoDetRecaudacion = (dsEmpresaElectrica)ViewState["infoDetalleRecaudacion"];

                dtInfoDetRecaudacion.dtEmpresaCab.Rows.RemoveAt(rowNum);
                ViewState["infoDetalleRecaudacion"] = dtInfoDetRecaudacion;

                grdInfoSocio.DataSource = dtInfoDetRecaudacion.dtEmpresaCab;
                grdInfoSocio.DataBind();

                CalcularPagoRM();

                btnValorCambio_Click(null, null);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: ELIMINAR REGISTRO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR REGISTRO");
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

    protected void btnImprimirMultiple_Click(object sender, EventArgs e)
    {
        try
        {
            objUsario obj = (objUsario)Session["usuarios"];

            string s;
            List<string> L = new List<string>();
            string PV_Error, sError;

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];


            if (grdInfoSocio.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No hay registros que imprimir...");
                return;
            }

            for (int i = 0; i < grdInfoSocio.Rows.Count; i++)
            {
                if (((Label)grdInfoSocio.Rows[i].FindControl("lbCodigoMovimientoGRDINFOSO")).Text.Length != 0)
                {
                    DataSet ds = null;
                    ds = (new clsCoopFunciones(objGen)).BuscaDatosTransa(((Label)grdInfoSocio.Rows[i].FindControl("lbCodigoMovimientoGRDINFOSO")).Text, out PV_Error, out sError);
                    {
                        if (sError.Length == 0)
                        {
                            if (PV_Error.Length != 0)
                            {
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : RECUPERA INFORMACION", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : RECUPERA INFORMACION");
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
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RECUPERA INFORMACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RECUPERA INFORMACION");
                                return;
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                return;
                            }
                        }
                    }

                    s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);//elije recibo en TMU
                    L.Add(s);

                    s = ("    " + obj.SNomEmp);
                    L.Add(s);

                    s = (" COMPROBANTE DE PAGO EMPRESA ELECTRICA");
                    L.Add(s);

                    s = ("Tipo de Pago: " + ds.Tables[0].Rows[0]["FORMA_PAGO"].ToString());//--EFECTIVO CHEQUE
                    L.Add(s);

                    s = ("Comp. Pago Nro: " + ds.Tables[0].Rows[0]["CODIGO_TRANSACCION_IP"].ToString());
                    L.Add(s);

                    s = ("#Transaccion: " + ds.Tables[0].Rows[0]["CODIGO_MOVIMIENTO"].ToString());
                    L.Add(s);

                    s = ("Socio: " + ds.Tables[0].Rows[0]["REFERENCIA_TEXTO_RECAUDACION"].ToString());
                    L.Add(s);

                    s = ("Cli.Cod./Cuenta Contrato: " + ds.Tables[0].Rows[0]["CODIGO_CONTRATO"].ToString());
                    L.Add(s);

                    s = ("Cuenta Contrato: " + ds.Tables[0].Rows[0]["CODIGO_CONTRATO"].ToString());
                    L.Add(s);

                    s = ("Medidor: " + ds.Tables[0].Rows[0]["NUMERO_MEDIDOR"].ToString());
                    L.Add(s);

                    s = ("Dir.Servicio: " + ds.Tables[0].Rows[0]["DIRECCION_SERVICIO"].ToString());
                    L.Add(s);

                    s = ("Dir.Distr.Canton: " + ds.Tables[0].Rows[0]["DIR_DISTRITO_CANTON"].ToString());
                    L.Add(s);

                    s = ("");
                    L.Add(s);

                    s = (" DATOS DEL BENEFICIARIO");
                    L.Add(s);

                    s = ("Cedula/RUC: " + ds.Tables[0].Rows[0]["ID_BENEFICIARIO"].ToString());
                    L.Add(s);

                    s = ("Nombres: " + ds.Tables[0].Rows[0]["NOMBRES_BENEFICIARIO"].ToString());
                    L.Add(s);

                    s = ("Telefono: " + ds.Tables[0].Rows[0]["TELEFONO_BENEFICIARIO"].ToString());
                    L.Add(s);

                    s = ("E-Mail: " + ds.Tables[0].Rows[0]["EMAIL_BENEFICIARIO"].ToString());
                    L.Add(s);

                    if (rblPagoCheque.Checked == true)
                    {
                        ddlBancos.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_BANCO"].ToString();
                        ddlBancos_SelectedIndexChanged(null, null);

                        s = ("Numero de Cheque: " + ds.Tables[0].Rows[0]["NUMERO_CHEQUE"].ToString());
                        L.Add(s);

                        s = ("Codigo del Banco: " + ds.Tables[0].Rows[0]["CODIGO_BANCO"].ToString());
                        L.Add(s);

                        s = ("Nombre del Banco: " + ddlBancos.SelectedItem.ToString());
                        L.Add(s);

                        s = ("Cuenta del Banco: " + ds.Tables[0].Rows[0]["NUM_CTA_BANCO"].ToString());
                        L.Add(s);

                        s = ("Cod. Pais Banco: " + ds.Tables[0].Rows[0]["COD_PAIS_BANCO"].ToString());
                        L.Add(s);
                    }

                    s = "";
                    L.Add(s);
                    s = ("Valor Consumo:                 " + ds.Tables[0].Rows[0]["VALOR_RECAUDACION"].ToString().PadLeft(7));
                    L.Add(s);
                    s = ("Saldo Pendiente:               " + ((Label)grdInfoSocio.Rows[i].FindControl("lbValorDespuesPagoGRDINFOSO")).Text.PadLeft(7));
                    L.Add(s);
                    s = ("Meses Cancelados:              " + ds.Tables[0].Rows[0]["MESES_PENDIENTES"].ToString().PadLeft(7));
                    L.Add(s);
                    s = ("Meses Pendientes:              " + ((Label)grdInfoSocio.Rows[i].FindControl("lbMesesPendientesGRDINFOSO")).Text.PadLeft(7));
                    L.Add(s);
                    s = ("Comision:                      " + Convert.ToDecimal(ds.Tables[0].Rows[0]["VALOR_COMISION"].ToString()).ToString("#####0.00").PadLeft(7));
                    L.Add(s);
                    s = ("TOTAL CANCELADO:               " + Convert.ToDecimal(ds.Tables[0].Rows[0]["VALOR"].ToString()).ToString("#####0.00").PadLeft(7));
                    L.Add(s);

                    s = "";
                    L.Add(s);

                    s = (" *******DELTALLE DE LA ULTIMA FACTURA*******");
                    L.Add(s);

                    s = (" (1) SERVICIO ELECTRICO Y ALUMBRADO");
                    L.Add(s);
                    s = ("Monto Energia:                 " + Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_ENERGIA"].ToString()).ToString("#####0.00").PadLeft(7));
                    L.Add(s);
                    s = ("Subsidios:                     " + Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_SUBSIDIOS"].ToString()).ToString("#####0.00").PadLeft(7));
                    L.Add(s);
                    s = ("Comercializacion:              " + Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_COMERCIALIZACION"].ToString()).ToString("#####0.00").PadLeft(7));
                    L.Add(s);
                    s = ("Alumbrado Publico:             " + Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_ALUMBRADO"].ToString()).ToString("#####0.00").PadLeft(7));
                    L.Add(s);
                    s = ("TOTAL SERVICIO Y ALUM. PUB.:   " + Convert.ToDecimal(ds.Tables[0].Rows[0]["TOT_SER_ELEC_ALUM_PUB"].ToString()).ToString("#####0.00").PadLeft(7));
                    L.Add(s);

                    s = ("");
                    L.Add(s);

                    s = ("(2)TOTAL VALORES PENDIENTES.: " + Convert.ToDecimal(ds.Tables[0].Rows[0]["TOTAL_PENDIENTES"].ToString()).ToString("#####0.00").PadLeft(7));
                    L.Add(s);
                    s = ("TOTAL RUBROS ELECTRICOS(1)+(2):" + Convert.ToDecimal(ds.Tables[0].Rows[0]["TOTAL_ELECTRICIDAD"].ToString()).ToString("#####0.00").PadLeft(7));
                    L.Add(s);

                    s = ("");
                    L.Add(s);

                    s = ("(3)RECAUDACION POR TERCEROS");
                    L.Add(s);
                    s = ("Contribucion Bomberos:         " + Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_BOMBEROS"].ToString()).ToString("#####0.00").PadLeft(7));
                    L.Add(s);
                    s = ("Recoleccion de Basura:         " + Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_BASURA"].ToString()).ToString("#####0.00").PadLeft(7));
                    L.Add(s);
                    s = ("TOTAL RECAUDACION POR TERCEROS:" + Convert.ToDecimal(ds.Tables[0].Rows[0]["TOTAL_TERCEROS"].ToString()).ToString("#####0.00").PadLeft(7));
                    L.Add(s);

                    s = ("");
                    L.Add(s);

                    s = (" SUBSIDIOS DEL ESTADO");
                    L.Add(s);
                    s = ("Coccion Electrica:             " + Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_COCCION_ELECTRICA"].ToString()).ToString("#####0.00").PadLeft(7));
                    L.Add(s);
                    s = ("Calentamiento de Agua:         " + Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_CALENTAMIENTO_AGUA"].ToString()).ToString("#####0.00").PadLeft(7));
                    L.Add(s);
                    s = ("Tarifa Electrica:              " + Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_TARIFA_ELECTRICA"].ToString()).ToString("#####0.00").PadLeft(7));
                    L.Add(s);
                    s = ("Tarifa Dignidad:               " + Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_TARIFA_DIGNIDAD"].ToString()).ToString("#####0.00").PadLeft(7));
                    L.Add(s);

                    s = ("");
                    L.Add(s);

                    s = ("Fecha de pago: " + System.DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt"));
                    L.Add(s);

                    s = "";
                    L.Add(s);

                    s = "";
                    L.Add(s);

                    s = ("     __________________________");
                    L.Add(s);
                    s = ("             Cajero(a) ---");
                    L.Add(s);
                    s = ("            " + obj.SNomApe);
                    L.Add(s);

                    s = ("    ");
                    L.Add(s);

                    s = ("    ");
                    L.Add(s);
                    s = "";
                    L.Add(s);

                    s = (" ~~~~~GRACIAS POR SU PAGO~~~~~");
                    L.Add(s);

                    s = "";
                    L.Add(s);
                    s = (" Descargue sus facturas de la pagina web");
                    L.Add(s);
                    s = ("       www.centrosur.gob.ec");
                    L.Add(s);

                    s = (" ");
                    L.Add(s);

                    s = (" ");
                    L.Add(s);

                    s = (" ");
                    L.Add(s);

                    s = (" ");
                    L.Add(s);

                    s = (" ");
                    L.Add(s);

                    s = (" ");
                    L.Add(s);

                    s = (" ");
                    L.Add(s);

                    s = (" ");
                    L.Add(s);

                    s = (" ");
                    L.Add(s);

                    s = (" ");
                    L.Add(s);


                    s = @"" + chr(27) + @"" + chr(105) + @"" + chr(27) + @"" + chr(64) + @"" + chr(27) + @"" + chr(33) + @"" + chr(0);//corta en TMU
                    L.Add(s);
                }
            }
            agregarTexto(L);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: IMPRESION MULTIPLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRESION MULTIPLE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtMontoPagarGRDINFOSO_TextChanged(object sender, EventArgs e)
    {
        CalcularPagoRM();
        btnValorCambio_Click(null, null);
    }

    protected void btnAceptar_Click(object sender, EventArgs e)
    {
        try
        {
            lblCantidadBilletes.Text = ((TextBox)grdBilletes.Rows[0].FindControl("txtCantidad")).Text;
            lblCantidadBilletes50.Text = ((TextBox)grdBilletes.Rows[1].FindControl("txtCantidad")).Text;

            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "CALCULA", "botonok();", true);
        }
        catch (Exception ex)
        {
            lblMensajeDesgloseEfec.Text = "Exception : SALIR DESGLOSE <br>" + ex;
        }
    }

    protected void txtNumeroBilletes100_TextChanged(object sender, EventArgs e)
    {
        btnGenerarFilas_Click(null, null);
    }

    protected void btnGenerarFilas_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtDetalle = (DataTable)ViewState["serie"];
            int sValor = 100, sSuma = 0;
            lblMensajeDesglose.Text = null;

            #region billetes 100
            if (grdSeries.Rows.Count == 0)//genera solo la primera vez
            {
                if (lblCantidadBilletes.Text.Length != 0)
                {
                    if (Convert.ToDecimal(txtNumeroBilletes100.Text) < Convert.ToDecimal(lblCantidadBilletes.Text))
                    {
                        txtNumeroBilletes100.Text = lblCantidadBilletes.Text;

                        lblValorDesgloseSeries.Text = null;


                        dtDetalle.Clear();
                        ViewState["serie"] = dtDetalle;
                        grdSeries.DataSource = dtDetalle;
                        grdSeries.DataBind();

                        for (int i = 0; i < int.Parse(txtNumeroBilletes100.Text); i++)
                        {
                            dtDetalle.Rows.Add("1",//**codigo_desglose
                                               "BILLETES",//***denominacion
                                               "100",//***valor
                                               ""//***serie_billete
                                                );

                            sSuma = sSuma + sValor;
                        }

                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                        ViewState["serie"] = dtDetalle;
                        grdSeries.DataSource = dtDetalle;
                        grdSeries.DataBind();
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                        lblMensajeDesglose.Text = "El Número de Billetes de $100.00 no puede ser menor al Número ingresado en el Desglose.  " + lblCantidadBilletes.Text;
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        dtDetalle.Clear();
                        ViewState["serie"] = dtDetalle;
                        grdSeries.DataSource = dtDetalle;
                        grdSeries.DataBind();

                        for (int i = 0; i < int.Parse(txtNumeroBilletes100.Text); i++)
                        {
                            dtDetalle.Rows.Add("1",//**codigo_desglose
                                               "BILLETES",//***denominacion
                                               "100",//***valor
                                               ""//***serie_billete
                                                );

                            sSuma = sSuma + sValor;
                        }


                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                        ViewState["serie"] = dtDetalle;
                        grdSeries.DataSource = dtDetalle;
                        grdSeries.DataBind();
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                        ModalPopupExtender6.Show();
                        //return;
                    }
                }
                else
                {
                    dtDetalle.Clear();
                    ViewState["serie"] = dtDetalle;
                    grdSeries.DataSource = dtDetalle;
                    grdSeries.DataBind();

                    for (int i = 0; i < int.Parse(txtNumeroBilletes100.Text); i++)
                    {
                        dtDetalle.Rows.Add("1",//**codigo_desglose
                                           "BILLETES",//***denominacion
                                           "100",//***valor
                                           ""//***serie_billete
                                            );

                        sSuma = sSuma + sValor;
                    }


                    lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                    ViewState["serie"] = dtDetalle;
                    grdSeries.DataSource = dtDetalle;
                    grdSeries.DataBind();
                    lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                    ModalPopupExtender6.Show();
                    //return;
                }
                #endregion

            }
            else
            {
                if (Convert.ToDecimal(txtNumeroBilletes100.Text) < Convert.ToDecimal(lblCantidadBilletes.Text))
                {
                    lblMensajeDesglose.Text = "El Número de Billetes de $100.00 no puede ser menor al Número ingresado en el Desglose.  " + lblCantidadBilletes.Text;
                    txtNumeroBilletes100.Text = grdSeries.Rows.Count.ToString();//lblCantidadBilletes.Text;
                    sSuma = 100 * Convert.ToInt16(txtNumeroBilletes100.Text);
                    lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                    ModalPopupExtender6.Show();
                    return;
                }
                else
                {
                    if (Convert.ToDecimal(txtNumeroBilletes100.Text) < grdSeries.Rows.Count)
                    {
                        lblMensajeDesglose.Text = "Para eliminar filas debe realizar desde la opcion X   ";
                        txtNumeroBilletes100.Text = grdSeries.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma = 100 * Convert.ToInt16(txtNumeroBilletes100.Text);
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        int cont100 = grdSeries.Rows.Count;
                        dtDetalle.Clear();

                        for (int i = 0; i < grdSeries.Rows.Count; i++)
                        {
                            dtDetalle.Rows.Add("1",//**codigo_desglose
                                          "BILLETES",//***denominacion
                                          "100",//***valor
                                          ((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text.Trim()//***serie_billete
                                           );

                        }

                        for (int i = 0; i < int.Parse(txtNumeroBilletes100.Text) - cont100; i++) //agrega la diferencia entre la grilla y txtNumeroBilletes100
                        {
                            dtDetalle.Rows.Add("1",//**codigo_desglose
                                           "BILLETES",//***denominacion
                                           "100",//***valor
                                           ""//***serie_billete
                                            );

                            sSuma = 100 * Convert.ToInt16(txtNumeroBilletes100.Text);

                            ViewState["serie"] = dtDetalle;
                            grdSeries.DataSource = dtDetalle;
                            grdSeries.DataBind();
                            lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                        }
                        ModalPopupExtender6.Show();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lblMensajeDesglose.Text = "Exception : GENERAR REGISTROS BILLETES $100.00 <br>" + ex;
        }
    }



    protected void btnRegistrarBilletes_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtDetalle = (DataTable)ViewState["serie"];
            DataTable dtDetalle50 = (DataTable)ViewState["serie50"];
            int sValor = 100, sSuma = 0;
            int sValor50 = 50, sSuma50 = 0;

            //if (modo.Text != "b")
            //{
            //if (cmbCodigoTRX.SelectedValue == "2")//*******Solo cuando es un Ingreso.
            //{
            txtNumeroBilletes100.Text = lblCantidadBilletes.Text;

            dtDetalle.Clear();
            ViewState["serie"] = dtDetalle;
            grdSeries.DataSource = dtDetalle;
            grdSeries.DataBind();

            if (txtNumeroBilletes100.Text.Length != 0)
            {
                for (int i = 0; i < int.Parse(txtNumeroBilletes100.Text); i++)
                {
                    dtDetalle.Rows.Add("1",//**codigo_desglose
                                       "BILLETES",//***denominacion
                                       "100",//***valor
                                       ""//***serie_billete
                                        );

                    sSuma = sSuma + sValor;
                }
            }

            lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

            ViewState["serie"] = dtDetalle;
            grdSeries.DataSource = dtDetalle;
            grdSeries.DataBind();
            lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
            #region billetes 50
            //if (grdSeries50.Rows.Count == 0)
            {
                txtNumeroBilletes50.Text = lblCantidadBilletes50.Text;

                dtDetalle50.Clear();
                ViewState["serie50"] = dtDetalle50;
                grdSeries50.DataSource = dtDetalle50;
                grdSeries50.DataBind();

                if (txtNumeroBilletes50.Text.Length != 0)
                {
                    for (int i = 0; i < int.Parse(txtNumeroBilletes50.Text); i++)
                    {
                        dtDetalle50.Rows.Add("2",//**codigo_desglose
                                           "BILLETES",//***denominacion
                                           "50",//***valor
                                           ""//***serie_billete
                                            );

                        sSuma50 = sSuma50 + sValor50;
                    }
                }



                ViewState["serie50"] = dtDetalle50;
                grdSeries50.DataSource = dtDetalle50;
                grdSeries50.DataBind();
                lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);
            }
            #endregion
            ModalPopupExtender6.Show();
            //}
            //else
            //{
            //    OKMessageBox1.ShowMessage("Solo se debe registrar los Billetes de 100 dolares cuando es un depósito.");
            //}
            //}
            //else
            //{
            //    ModalPopupExtender6.Show();
            //}
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: REGISTRO BILLETES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REGISTRO BILLETES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlTipoIdentificacion_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (Convert.ToDecimal(ddlTipoIdentificacion.SelectedValue) == 07)
        {
            lblValorPor.Text = lblAuxValorComision.Text;
            txtcedulaSocio.Text = "9999999999999";
            txtNomBeneficiario.Text = "CONSUMIDOR FINAL";
            txtCodSocioBene.Text = "0";
            ddlSocio.SelectedValue = "N";
            ddlSocio_SelectedIndexChanged(null, null);
            txtTelefonoSocio.Text = "";
            txtEmailBeneficiario.Text = "";
        }
        else
        {
            txtcedulaSocio.Text = null;
            txtNomBeneficiario.Text = null;
            txtCodSocioBene.Text = null;
            ddlSocio.SelectedValue = "0";
            ddlSocio_SelectedIndexChanged(null, null);
            txtTelefonoSocio.Text = null;
            txtEmailBeneficiario.Text = null;
        }
    }

    protected void txtNumeroBilletes50_TextChanged(object sender, EventArgs e)
    {
        btnGenerarFilas50_Click(null, null);
    }
    protected void btnGenerarFilas50_Click(object sender, EventArgs e)
    {
        try
        {

            DataTable dtDetalle50 = (DataTable)ViewState["serie50"];
            int sValor50 = 50, sSuma50 = 0;
            lblMensajeDesglose.Text = null;
            #region billetes 50

            if (grdSeries50.Rows.Count == 0)
            {

                if (lblCantidadBilletes50.Text.Length != 0)
                {
                    if (Convert.ToDecimal(txtNumeroBilletes50.Text) < Convert.ToDecimal(lblCantidadBilletes50.Text))
                    {
                        txtNumeroBilletes50.Text = lblCantidadBilletes50.Text;

                        lblValorDesgloseSeries50.Text = null;

                        dtDetalle50.Clear();
                        ViewState["serie50"] = dtDetalle50;
                        grdSeries50.DataSource = dtDetalle50;
                        grdSeries50.DataBind();

                        for (int i = 0; i < int.Parse(txtNumeroBilletes50.Text); i++)
                        {
                            dtDetalle50.Rows.Add("2",//**codigo_desglose
                                               "BILLETES",//***denominacion
                                               "50",//***valor
                                               ""//***serie_billete
                                                );

                            sSuma50 = sSuma50 + sValor50;
                        }

                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                        ViewState["serie50"] = dtDetalle50;
                        grdSeries50.DataSource = dtDetalle50;
                        grdSeries50.DataBind();
                        //lblValorDesgloseSeries.Text = Convert.ToString(sSuma50);

                        lblMensajeDesglose.Text = "El Número de Billetes de $50.00 no puede ser menor al Número ingresado en el Desglose." + lblCantidadBilletes50.Text;
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        dtDetalle50.Clear();
                        ViewState["serie50"] = dtDetalle50;
                        grdSeries50.DataSource = dtDetalle50;
                        grdSeries50.DataBind();

                        for (int i = 0; i < int.Parse(txtNumeroBilletes50.Text); i++)
                        {
                            dtDetalle50.Rows.Add("2",//**codigo_desglose
                                               "BILLETES",//***denominacion
                                               "50",//***valor
                                               ""//***serie_billete
                                                );

                            sSuma50 = sSuma50 + sValor50;
                        }


                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                        ViewState["serie50"] = dtDetalle50;
                        grdSeries50.DataSource = dtDetalle50;
                        grdSeries50.DataBind();
                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                        ModalPopupExtender6.Show();
                        //return;
                    }
                }
                else
                {
                    dtDetalle50.Clear();
                    ViewState["serie50"] = dtDetalle50;
                    grdSeries50.DataSource = dtDetalle50;
                    grdSeries50.DataBind();

                    for (int i = 0; i < int.Parse(txtNumeroBilletes50.Text); i++)
                    {
                        dtDetalle50.Rows.Add("2",//**codigo_desglose
                                       "BILLETES",//***denominacion
                                       "50",//***valor
                                       ""//***serie_billete
                                        );

                        sSuma50 = sSuma50 + sValor50;
                    }


                    lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                    ViewState["serie50"] = dtDetalle50;
                    grdSeries50.DataSource = dtDetalle50;
                    grdSeries50.DataBind();
                    lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                    ModalPopupExtender6.Show();
                    //return;
                }

                #endregion

            }
            else
            {
                if (Convert.ToDecimal(txtNumeroBilletes50.Text) < Convert.ToDecimal(lblCantidadBilletes50.Text))
                {
                    lblMensajeDesglose.Text = "El Número de Billetes de $50.00 no puede ser menor al Número ingresado en el Desglose." + lblCantidadBilletes50.Text;
                    txtNumeroBilletes50.Text = grdSeries50.Rows.Count.ToString();//lblCantidadBilletes50.Text;
                    sSuma50 = 50 * Convert.ToInt16(txtNumeroBilletes50.Text);
                    lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);
                    ModalPopupExtender6.Show();
                    return;
                }
                else
                {

                    if (Convert.ToInt16(txtNumeroBilletes50.Text) < grdSeries50.Rows.Count) // la grilla tiene mas registros que el numero de billetes 50 elimina la diferencia
                    {
                        lblMensajeDesglose.Text = "Para eliminar filas debe realizar desde la opcion X   ";
                        txtNumeroBilletes50.Text = grdSeries50.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma50 = 50 * Convert.ToInt16(txtNumeroBilletes50.Text);
                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        int cont50 = grdSeries50.Rows.Count;
                        dtDetalle50.Clear();
                        for (int i = 0; i < grdSeries50.Rows.Count; i++)
                        {
                            dtDetalle50.Rows.Add("2",//**codigo_desglose
                                          "BILLETES",//***denominacion
                                          "50",//***valor
                                          ((TextBox)grdSeries50.Rows[i].FindControl("txtSerieGRDSERIES50")).Text.Trim()//***serie_billete
                                           );

                        }
                        for (int i = 0; i < int.Parse(txtNumeroBilletes50.Text) - cont50; i++) //agrega la diferencia entre la grilla y txtNumeroBilletes100
                        {
                            dtDetalle50.Rows.Add("2",//**codigo_desglose
                                           "BILLETES",//***denominacion
                                           "50",//***valor
                                           ""//***serie_billete
                                            );

                            sSuma50 = 50 * Convert.ToInt16(txtNumeroBilletes50.Text);

                            ViewState["serie50"] = dtDetalle50;
                            grdSeries50.DataSource = dtDetalle50;
                            grdSeries50.DataBind();
                            lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                            ModalPopupExtender6.Show();
                        }
                    }
                }
            }

        }
        catch (Exception ex)
        {
            lblMensajeDesglose.Text = "Exception : GENERAR REGISTROS BILLETES 50 <br>" + ex;
        }
    }

    protected void grdSeries50_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int sSuma50 = 0;
        try
        {
            if (lblCantidadBilletes50.Text == "")
            {
                lblCantidadBilletes50.Text = "0";
            }
            if (e.CommandName == "eliminar50")
            {
                if (grdSeries50.Rows.Count > 0)
                {
                    if (Convert.ToDecimal(grdSeries50.Rows.Count - 1) < Convert.ToDecimal(lblCantidadBilletes50.Text))
                    {
                        lblMensajeDesglose.Text = "El Número de Billetes de $50.00 no puede ser menor al Número ingresado en el Desglose.  " + lblCantidadBilletes50.Text;
                        txtNumeroBilletes50.Text = grdSeries50.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma50 = 50 * Convert.ToInt16(txtNumeroBilletes50.Text);
                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        DataTable dtDetalle50 = (DataTable)ViewState["serie50"];
                        ViewState["serie50"] = dtDetalle50;
                        dtDetalle50.Clear();

                        for (int i = 0; i < grdSeries50.Rows.Count; i++)
                        {
                            dtDetalle50.Rows.Add("2",//**codigo_desglose
                                          "BILLETES",//***denominacion
                                          "50",//***valor
                                          ((TextBox)grdSeries50.Rows[i].FindControl("txtSerieGRDSERIES50")).Text.Trim()//***serie_billete
                                           );

                        }
                        int rowNum = int.Parse(e.CommandArgument.ToString());
                        dtDetalle50.Rows.RemoveAt(rowNum);
                        ViewState["serie50"] = dtDetalle50;
                        grdSeries50.DataSource = dtDetalle50;
                        grdSeries50.DataBind();
                        txtNumeroBilletes50.Text = grdSeries50.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma50 = 50 * Convert.ToInt16(txtNumeroBilletes50.Text);
                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);
                        ModalPopupExtender6.Show();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: ELIMINAR DETALLE DENOMINACION  $50.00", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DETALLE DENOMINACION  $50.00");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    protected void grdSeries_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int sSuma = 0;
        try
        {
            if (lblCantidadBilletes.Text == "")
            {
                lblCantidadBilletes.Text = "0";
            }
            if (e.CommandName == "eliminar100")
            {
                if (grdSeries.Rows.Count > 0)
                {
                    if (Convert.ToDecimal(grdSeries.Rows.Count - 1) < Convert.ToDecimal(lblCantidadBilletes.Text))
                    {
                        lblMensajeDesglose.Text = "El Número de Billetes de $100.00 no puede ser menor al Número ingresado en el Desglose.  " + lblCantidadBilletes.Text;
                        txtNumeroBilletes100.Text = grdSeries.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma = 100 * Convert.ToInt16(txtNumeroBilletes100.Text);
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        DataTable dtDetalle = (DataTable)ViewState["serie"];
                        ViewState["serie"] = dtDetalle;
                        dtDetalle.Clear();

                        for (int i = 0; i < grdSeries.Rows.Count; i++)
                        {
                            dtDetalle.Rows.Add("1",//**codigo_desglose
                                          "BILLETES",//***denominacion
                                          "100",//***valor
                                          ((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text.Trim()//***serie_billete
                                           );

                        }
                        int rowNum = int.Parse(e.CommandArgument.ToString());
                        dtDetalle.Rows.RemoveAt(rowNum);
                        ViewState["serie"] = dtDetalle;
                        grdSeries.DataSource = dtDetalle;
                        grdSeries.DataBind();
                        txtNumeroBilletes100.Text = grdSeries.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma = 100 * Convert.ToInt16(txtNumeroBilletes100.Text);
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                        ModalPopupExtender6.Show();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: ELIMINAR DETALLE DENOMINACION  $100.00", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DETALLE DENOMINACION  $100.00");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnSalir_Click(object sender, EventArgs e)
    {
        try
        {
            lblMensajeDesglose.Text = null;
            //txtNumeroBilletes100.Text = null;
            //txtNumeroBilletes50.Text = null;
            //if (modo.Text != "b")
            //{
            for (int i = 0; i < grdSeries.Rows.Count; i++)
            {
                if (((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text.Length == 0)
                {
                    lblMensajeDesglose.Text = "Tiene que Ingresar la Serie de todos los Billetes  de alta denominacion ($100.00)...";
                    ModalPopupExtender6.Show();
                }
            }
            for (int i = 0; i < grdSeries50.Rows.Count; i++)
            {
                if (((TextBox)grdSeries50.Rows[i].FindControl("txtSerieGRDSERIES50")).Text.Trim().Length == 0)
                {
                    lblMensajeDesglose.Text = "Tiene que Ingresar la Serie de todos los Billetes de alta denominacion ($50.00)...";
                    ModalPopupExtender6.Show();
                }
            }

            if (rblTipoRecaudacion.SelectedValue == "RN")
                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "CALCULA", "botonok();", true);

            //}
        }
        catch (Exception ex)
        {
            lblMensajeDesglose.Text = "Exception : REGISTRO SERIE <br>" + ex;
            ModalPopupExtender6.Show();
        }
    }

    protected void btnValorCambio_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtValorRecibido.Text.Length > 0)
            {
                txtCambio.Text = Convert.ToDecimal(Convert.ToDecimal(txtValorRecibido.Text) - Convert.ToDecimal(txtMontoPagar.Text)).ToString("#####0.00");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("tiene que ingrsar el moto a pagar y el valor recibido...");
        }
    }
}