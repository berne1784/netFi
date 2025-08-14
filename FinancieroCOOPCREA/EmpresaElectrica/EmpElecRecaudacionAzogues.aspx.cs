using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosEmpElecAzogues;
using CapaDatosObjetos;
using System.Diagnostics;
using CapaDeValidacion;
using CapaDeDatos;
using Neodynamic.SDK.Web;
using System.IO;
using SmartXLS;

public partial class EmpresaElectrica_EmpElecRecaudacionAzogues : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string sCodigoIP = "6";
    const string PRINTER_COMMANDS = "-PrinterCommands";
    const string CODIGO_OPCION = "SRP2_RE_EMP_ELEC_AZO";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        preparaImpresionComandos();

        ScriptResourceDefinition myScriptResDef = new ScriptResourceDefinition();
        myScriptResDef.Path = "~/jquery/jquery.min.js";
        myScriptResDef.DebugPath = "~/jquery/jquery-1.8.2.js";
        myScriptResDef.CdnPath = "http://ajax.microsoft.com/ajax/jQuery/jquery-1.8.2.min.js";
        myScriptResDef.CdnDebugPath = "http://ajax.microsoft.com/ajax/jQuery/jquery-1.8.2.js";
        ScriptManager.ScriptResourceMapping.AddDefinition("jquery", null, myScriptResDef);


        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            TxtFechaCierre.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaArchivo.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            CargarCredenciales(out sMensajeError, out sEtiqueta);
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

            CargarBilletes(out sMensajeError, out sEtiqueta);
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

            TransaccionesUsuario(out sMensajeError, out sEtiqueta);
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

            btnGuardar.Enabled = false;
            btnImprimir.Enabled = false;
            btnImprimir.Visible = false;

            btnAnularPago.Visible = false;

            divObservacionesAnula.Visible = false;

            txtCodigoSocio.Enabled = false;
        }
    }

    private void CargarCredenciales(out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsProcedimientosEMPELECAZO((objGeneral)Session["servidor"])).CargarCredenciales(sCodigoIP, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        lblUsuario.Text = ds.Tables[0].Rows[0]["USUARIO"].ToString();
                        lblContrasena.Text = ds.Tables[0].Rows[0]["CONTRASENA"].ToString();
                        lblCodCaja.Text = ds.Tables[0].Rows[0]["CODIGO_CAJA"].ToString();
                        lblCodEmpresa.Text = ds.Tables[0].Rows[0]["CODIGO_EMP_ELEC"].ToString();
                        txtComision.Text = ds.Tables[0].Rows[0]["VALOR_RUBRO"].ToString();
                        lblPorcentajeIVA.Text = ds.Tables[0].Rows[0]["porcentaje_iva"].ToString();
                        lblAuxValorComision.Text = ds.Tables[0].Rows[0]["VALOR_RUBRO"].ToString();
                        lblPid.Text = ds.Tables[0].Rows[0]["PID"].ToString();
                        lblCodOifIntCodCajaInt.Text = ds.Tables[0].Rows[0]["COD_OFI_INT_CAJA_INT"].ToString();
                        lblNumGruSec.Text = ds.Tables[0].Rows[0]["NUM_SECUENCIAL"].ToString();
                        lblCodConcepIngreIP.Text = ds.Tables[0].Rows[0]["CODIGO_CONCEPTO_INGRESO"].ToString();

                        lblCodigoProductoTN.Text = ds.Tables[0].Rows[0]["CODIGO_PRODUCTO_I"].ToString();
                        lblCodigoTransaccionTN.Text = ds.Tables[0].Rows[0]["CODIGO_TRANSACCION_I"].ToString();
                        lblCodigoConceptoTN.Text = ds.Tables[0].Rows[0]["CODIGO_CONCEPTO_I"].ToString();
                        //lblCodigoTransaccionOT.Text = ds.Tables[0].Rows[0]["CODIGO_OT_TRANSA_COMISION"].ToString();
                        //lblCodigoConceptoOT.Text = ds.Tables[0].Rows[0]["CODIGO_OT_CONCEP_COMISION"].ToString();
                        lblCuentaEMPELEC.Text = ds.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();

                        lblCodigoProdReverso.Text = ds.Tables[0].Rows[0]["CODIGO_PROD_REVERSO"].ToString();
                        lblCodigoTransaReverso.Text = ds.Tables[0].Rows[0]["CODIGO_TRANSA_REVERSO"].ToString();
                        lblCodigoConceptoReverso.Text = ds.Tables[0].Rows[0]["CODIGO_CONCEPTO_REVERSO"].ToString();

                        if (ds.Tables[0].Rows[0]["PORCENTAJE_PAGO"].ToString().Length != 0 && ds.Tables[0].Rows[0]["TIPO_PAGO"].ToString().Length != 0)
                        {
                            lblPorcetejePago.Text = ds.Tables[0].Rows[0]["PORCENTAJE_PAGO"].ToString();
                            lblTipoPago.Text = ds.Tables[0].Rows[0]["TIPO_PAGO"].ToString();
                        }
                        else
                        {
                            sEtiqueta = "MENSAJE";
                            sMensajeError = "Tiene que completar la información de la parametrización. Por favor informar a sistemas.";
                        }
                    }
                    else
                    {
                        sEtiqueta = "MENSAJE";
                        sMensajeError = "No existe la configuración de las credenciales. Informe a sistemas. ";
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : CREDENCIALES";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : CREDENCIALES";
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

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void sConceptosComision(string sSocio, out string sCodigoOTTransaccion, out string sCodigoOTConcepto, out string sMensajeError, out string sEtiqueta)
    {
        string sError;
        sCodigoOTTransaccion = "";
        sCodigoOTConcepto = "";
        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            if (sSocio == "S")//--Es socio
            {
                DataSet ds = ((new clsProcedimientosEMPELECAZO((objGeneral)Session["servidor"])).CargarDatosSql("select * from CAPTA_CONF_TRANSA_COMISION_IP where tipo = 'SINIVA' and codigo_ip = " + sCodigoIP, out sError));
                if (sError.Length == 0)
                {
                    sCodigoOTTransaccion = ds.Tables[0].Rows[0]["CODIGO_OT_TRANSA_COMISION"].ToString();
                    sCodigoOTConcepto = ds.Tables[0].Rows[0]["CODIGO_OT_CONCEP_COMISION"].ToString();
                }
                else
                {
                    sEtiqueta = "ERROR : CONCEPTOS COMISIÓN";
                    sMensajeError = sError;
                }
            }

            if (sSocio == "N")//--No es Socio
            {
                DataSet ds = ((new clsProcedimientosEMPELECAZO((objGeneral)Session["servidor"])).CargarDatosSql("select * from CAPTA_CONF_TRANSA_COMISION_IP where tipo = 'CONIVA' and codigo_ip = " + sCodigoIP, out sError));
                if (sError.Length == 0)
                {
                    sCodigoOTTransaccion = ds.Tables[0].Rows[0]["CODIGO_OT_TRANSA_COMISION"].ToString();
                    sCodigoOTConcepto = ds.Tables[0].Rows[0]["CODIGO_OT_CONCEP_COMISION"].ToString();
                }
                else
                {
                    sEtiqueta = "ERROR : CONCEPTOS COMISIÓN";
                    sMensajeError = sError;
                }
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

            sEtiqueta = "Exception : CONCEPTOS COMISIÓN";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void TransaccionesUsuario(out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsProcedimientosEMPELECAZO((objGeneral)Session["servidor"]))._transaccionesUsuairo(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                            ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                            ((objUsario)Session["usuarios"]).SCodigoUser, System.DateTime.Now.ToString("dd/MM/yyyy"), out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdRegistroPagos.DataSource = ds.Tables[0];
                    grdRegistroPagos.DataBind();

                    lblTotRecauda.Text = ds.Tables[1].Rows[0]["valor_recaudacion"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA TRANSACIONES";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA TRANSACIONES";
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

            sEtiqueta = "Exception : LISTA TRANSACIONES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    #region CONSULTA
    private void CargarDatos(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            string sAccID, sReference, sFormattedName, sCodCompany, sBussArea, sTotOpen, sTotOverdue;
            string sErrType, sErrID, sErrNumber, sErrMessage, sErrLogNo, sErrLogMsgNo, sErrMsgV1, sErrMsgV2, sErrMsgV3, sErrMsgV4,
                   sErrParameter, sErrField, sErrSystem, sTipoErrorFact, sErrorFact;
            int sErrRow;
            DateTime sFecActual;

            sFecActual = System.DateTime.Now;
            (new clsWSEmpElecAzogues()).ConsultPatidasAbiertas(lblUsuario.Text, lblContrasena.Text, ((objUsario)Session["usuarios"]).SNomEmp, sFecActual, lblCodCaja.Text, lblCodEmpresa.Text, txtCuentaContrato.Text,
                                         out sAccID, out sReference, out sFormattedName, out sCodCompany, out sBussArea, out sTotOpen, out sTotOverdue,
                                         out sErrType, out sErrID, out sErrNumber, out sErrMessage, out sErrLogNo, out sErrLogMsgNo, out sErrMsgV1,
                                         out sErrMsgV2, out sErrMsgV3, out sErrMsgV4, out sErrParameter, out sErrRow, out sErrField, out sErrSystem);
            if (sErrType == "")
            {
                DetalleFactura(txtCuentaContrato.Text, out sTipoErrorFact, out sErrorFact);
                if (sTipoErrorFact == "" && sErrorFact == "")
                {
                    lblCuentaContrato.Text = sAccID;
                    lblNombreTitular.Text = sFormattedName;
                    txtTotalPlanilla.Text = sTotOpen;
                    lblPartyRef.Text = sReference;
                }
                else
                {
                    sEtiqueta = "MENSAJE ERROR DETALLE";
                    sMensajeError = sErrorFact;
                }
            }
            else
            {
                sEtiqueta = "CONSULTA MENSAJE ERROR";
                sMensajeError = sErrMessage;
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

            sEtiqueta = "Exception : CONSULTA";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex + "<br>" +
                            "Número Línea: " + linea;
        }

    }

    private void DetalleFactura(string sCuentaContrato, out string sTipoError, out string sError)
    {
        try
        {
            sTipoError = "";
            sError = "";

            string sErrorType, sErrorID, sNumError, sMessageError, sLog_No, sLog_Msg_NO, sMessage_v1, sMessage_v2, sMessage_v3, sMessage_v4, sParameter, sField, sSystem;
            int sRow;

            string sCuentaActiva, sNumMedidor, sDirServicio, sDirDistrCant, sClienteHorario;
            decimal dValComsumoKWH, dLecActual, dMontoEnergia, dMontoSubsidios, dMontoComerci, dMontoAlumbrado, dTotSerElecyAlumPub,
                    dTotPendientes, dMontoBomberos, dMontoBasura, dTotTerceros, dTotElectricidad, dTotPagar, dMontoCoccionElec, dMontoCalenAgua, dMontoTarifaElec, dMontoTariDignidad;
            int intMesesPedientes;

            (new clsWSEmpElecAzogues()).DetalleUltFactura(lblUsuario.Text, lblContrasena.Text, ((objUsario)Session["usuarios"]).SNomEmp, System.DateTime.Now, lblCodCaja.Text, lblCodEmpresa.Text, sCuentaContrato,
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


                lblTotPagarRubElecTerceros.Text = Convert.ToDecimal(Convert.ToDecimal(dTotPagar) + Convert.ToDecimal(txtComision.Text)).ToString("#####0.00");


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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sTipoError = "";
            sError = "Exception : Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
            return;
        }
    }

    private void DatosFeneficiario(out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            //txtCodigoSocio.Enabled = true;
            txtNmbreBene.Enabled = true;
            txtTelefonoBene.Enabled = true;
            txtEmailBene.Enabled = true;
            txtDireccionBene.Enabled = true;

            DataSet ds = (new clsProcedimientosEMPELECAZO((objGeneral)Session["servidor"]))._datosBeneficiario(txtIndetificacionBene.Text, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlSocio.SelectedValue = ds.Tables[0].Rows[0]["socio"].ToString();
                    txtCodigoSocio.Text = ds.Tables[0].Rows[0]["codigo_socio"].ToString();
                    txtNmbreBene.Text = ds.Tables[0].Rows[0]["nombres"].ToString();
                    txtTelefonoBene.Text = ds.Tables[0].Rows[0]["telefono"].ToString();
                    txtEmailBene.Text = ds.Tables[0].Rows[0]["email"].ToString();
                    txtDireccionBene.Text = ds.Tables[0].Rows[0]["direccion"].ToString();

                    txtNombrePersonaTransa.Text = ds.Tables[0].Rows[0]["nombres"].ToString();
                    txtCedulaPersonaTransa.Text = ds.Tables[0].Rows[0]["mcli_numero_id"].ToString();

                    if (ddlSocio.SelectedValue == "S")
                    {
                        txtCodigoSocio.Enabled = false;
                        txtNmbreBene.Enabled = false;
                        txtTelefonoBene.Enabled = false;
                        txtEmailBene.Enabled = false;
                        txtDireccionBene.Enabled = false;
                    }

                    if (ddlSocio.SelectedValue == "N")
                    {
                        CalcularIVA(out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                            return;
                    }
                    else
                        txtComision.Text = lblAuxValorComision.Text;

                    txtTotalPagar.Text = Convert.ToDecimal(Convert.ToDecimal(txtTotalPlanilla.Text) + Convert.ToDecimal(txtComision.Text)).ToString("#####0.00");
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DATOS BENEFICIARIO";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS BENEFICIARIO";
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

            sEtiqueta = "Exception : DATOS BENEFICIARIO";
            sMensajeError = "Exception : Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }

    }

    private void CalcularIVA(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            decimal sIva = 0, sValorIVa = 0;

            sIva = Convert.ToDecimal(Convert.ToDecimal(lblPorcentajeIVA.Text) / 100);

            sValorIVa = Convert.ToDecimal(Convert.ToDecimal(lblAuxValorComision.Text) * sIva);

            txtComision.Text = Convert.ToDecimal(Convert.ToDecimal(lblAuxValorComision.Text) + sValorIVa).ToString("#####0.00");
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

            sEtiqueta = "Exception : CALCULAR IVA";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        CargarDatos(out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            btnGuardar.Enabled = false;
            btnImprimir.Enabled = false;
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
        else
        {
            btnConsultar.Enabled = false;
            btnGuardar.Enabled = true;
            btnImprimir.Enabled = true;

            try
            {
                txtTotalPagar.Text = Convert.ToDecimal(Convert.ToDecimal(txtTotalPlanilla.Text) + Convert.ToDecimal(txtComision.Text)).ToString("#####0.00");
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("Error al momento de obtener el total a pagar. Verifique los datos.");
            }
        }
    }

    protected void txtIndetificacionBene_TextChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        if (lblNombreTitular.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Por favor realice la busqueda de la planilla.");
            return;
        }

        if (ddlTipoIdentificacion.SelectedValue == "-1")
        {
            txtIndetificacionBene.Text = "";
            OKMessageBox1.ShowMessage("Tiene que seleccionar el tipo de identificación");
            return;
        }

        if (txtIndetificacionBene.Text.Length == 0)
        {
            txtIndetificacionBene.Text = "";
            OKMessageBox1.ShowMessage("Tiene que ingresar la identificación del beneficiario.");
            return;
        }

        (new clsValidacion()).ValidaCedulaRUC(txtIndetificacionBene.Text, (objGeneral)Session["servidor"], out sMensajeError);
        if (sMensajeError.Length != 0)
        {
            txtIndetificacionBene.Text = "";
            OKMessageBox1.ShowMessage(sMensajeError);
            return;
        }


        DatosFeneficiario(out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            btnGuardar.Enabled = false;
            btnImprimir.Enabled = false;

            txtIndetificacionBene.Text = "";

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
        else
        {
            btnGuardar.Enabled = true;
            btnImprimir.Enabled = true;
        }
    }

    #endregion



    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("EmpElecRecaudacionAzogues.aspx");
    }

    #region DESGLOSE DE BILLETES
    void CargarBilletes(out string sMensajeError, out string sEtiqueta)
    {
        string sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt1 = (new clsInformacion(objGen)).CargarDatosEfectivo(objUse.SCodigoEmp, "1", out sError);
            if (sError.Length == 0)
            {
                grdBilletes.DataSource = dt1.Tables[0];
                grdBilletes.Visible = true;
                grdBilletes.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : CARGAR BILLETES";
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

            sEtiqueta = "Exception : CARGAR BILLETES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SALIR DESGLOSE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesgloseEfec.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : SALIR DESGLOSE";

                return;
            }
            else
            {

                lblMensajeDesgloseEfec.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }
    #endregion

    #region REGISTRO DE SERIE DE BILLETES
    protected void btnRegBilletes_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtDetalle = (DataTable)ViewState["serie"];
            DataTable dtDetalle50 = (DataTable)ViewState["serie50"];
            int sValor = 100, sSuma = 0;
            int sValor50 = 50, sSuma50 = 0;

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

            ViewState["serie"] = dtDetalle;
            grdSeries.DataSource = dtDetalle;
            grdSeries.DataBind();
            lblValorDesgloseSeries.Text = Convert.ToString(sSuma);


            #region billetes 50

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

            #endregion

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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REGISTRO SERIE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REGISTRO SERIE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtNumeroBilletes100_TextChanged(object sender, EventArgs e)
    {
        if (txtNumeroBilletes100.Text.Length == 0)
            return;

        btnGenerarFilas_Click(null, null);
    }

    protected void txtNumeroBilletes50_TextChanged(object sender, EventArgs e)
    {
        if (txtNumeroBilletes50.Text.Length == 0)
            return;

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
            //lblMensajeDesglose.Text = "Exception : GENERAR REGISTROS BILLETES 50 <br>" + ex;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR REGISTROS BILLETES 50", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesglose.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : GENERAR REGISTROS BILLETES 50 " + ex.Message;

                return;
            }
            else
            {

                lblMensajeDesglose.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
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
            //lblMensajeDesglose.Text = "Exception : GENERAR REGISTROS BILLETES $100.00 <br>" + ex;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR REGISTROS BILLETES $100.00", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesglose.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : GENERAR REGISTROS BILLETES $100.00 " + ex.Message;

                return;
            }
            else
            {

                lblMensajeDesglose.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR DETALLE DENOMINACION  $100.00", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: ELIMINAR DETALLE DENOMINACION  $50.00", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void btnSalir_Click(object sender, EventArgs e)
    {
        try
        {
            lblMensajeDesglose.Text = null;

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
        }
        catch (Exception ex)
        {
            //lblMensajeDesglose.Text = "Exception : REGISTRO SERIE <br>" + ex;
            ModalPopupExtender6.Show();
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REGISTRO SERIE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesglose.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : REGISTRO SERIE " + ex.Message;

                return;
            }
            else
            {

                lblMensajeDesglose.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }
    #endregion

    #region GUARDAR
    private void GenSecuencia(out string sSecuencia, out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error, sError;

        sSecuencia = "";

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = ((new clsProcedimientosEMPELECAZO(objGen))._secuenciaPago(out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    sSecuencia = ds.Tables[0].Rows[0]["SECUENCIA"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : GENERAR SECUENCIA";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GENERAR SECUENCIA";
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

            sEtiqueta = "Exception : GENERAR SECUENCIA";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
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
            DataSet ds = (new clsProcedimientosEMPELECAZO((objGeneral)Session["servidor"])).verificaCierre(sFechaCierre, sCodigoIP, out sCierre, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sMensajeError = sError;
                    sTipoError = "MENSAJE_BD : VERIFICAR CIERRE CAJA";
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

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sDevNumeTransaccion, sDevFecha, sDevConcep, sDevFechaOT, sDevNumeTransaccionOT, sNumBilletes, sNumBilletes50, sPVError, sError,
               sSecuencia, sMensajeError, sEtiqueta, sCodigoTransaIP, TransaIden, sCodigoGrupoID, Tipo, Ident, NumeroEMELEC, MensajeErroEMELEC, Logo_no,
               Log_msg_no, Message_v1, Message_v2, Message_v3, Message_v4, Parametro, sROW, Field, Sistema, sMontoEfec, sValorMinimo, sCodigoOTTransaccion,
               sCodigoOTConcepto, sCierre, sTipoError;

        Decimal sPorcentajePago, sValorEmpElec, sValorPorcentaje;
        DateTime dFechaActual;

        try
        {
            lblMesPagoDet.Text = lblMesesPendientes.Text;

            if (lblCodigoProductoTN.Text.Length == 0 || lblCodigoTransaccionTN.Text.Length == 0 || lblCodigoConceptoTN.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe los datos la transacción, actualice la pagina o informe a sistemas.");
                return;
            }

            if (lblCuentaEMPELEC.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No exiate la cuenta de la institucion. Por favor informar a sistemas.");
                return;
            }

            if (txtTotalPlanilla.Text.Length == 0 || txtComision.Text.Length == 0 || txtValorRecibido.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe valores para realizar el pago. Verifique la información.");
                return;
            }

            if (Convert.ToDecimal(txtTotalPlanilla.Text) <= 0 || Convert.ToDecimal(txtComision.Text) <= 0 || Convert.ToDecimal(txtValorRecibido.Text) <= 0)
            {
                OKMessageBox1.ShowMessage("Los montos de la recaudación tienen que ser mayor a cero.");
                return;
            }

            sMontoEfec = Convert.ToDecimal(Convert.ToDecimal(txtValorRecibido.Text) - Convert.ToDecimal(txtComision.Text)).ToString("#####0.00");

            if (lblTipoPago.Text == "P")
            {
                sPorcentajePago = Convert.ToDecimal(lblPorcetejePago.Text);
                sValorEmpElec = Convert.ToDecimal(txtTotalPlanilla.Text);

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
                if (Convert.ToDecimal(txtValorRecibido.Text) != Convert.ToDecimal(txtTotalPagar.Text))
                {
                    OKMessageBox1.ShowMessage("El monto a pagar es diferente al monto total...");
                    return;
                }
            }

            /*if (Convert.ToDecimal(txtValorRecibido.Text) > Convert.ToDecimal(txtTotalPagar.Text))
            {
                OKMessageBox1.ShowMessage("El valor recibido es mayor al total de pago.");
                return;
            }*/

            if (ddlSocio.SelectedValue == "S")
            {
                if (Convert.ToDecimal(txtComision.Text) != Convert.ToDecimal(lblAuxValorComision.Text))
                {
                    OKMessageBox1.ShowMessage("Verificar el valor de la comisión.", "SOCIO");
                    return;
                }

                if (txtCodigoSocio.Text.Length != 0)
                {
                    //DataSet ds = ((new clsProcedimientosEMPELECAZO((objGeneral)Session["servidor"])).CargarDatosSql("select * from socios where codigo_socio = " + txtCodigoSocio.Text, out sError));
                    DataSet ds = ((new clsProcedimientosEMPELECAZO((objGeneral)Session["servidor"])).CargarDatosSql("select codigo_socio from v_datos_socios where codigo_socio = " + txtCodigoSocio.Text, out sError));
                    if (sError.Length == 0)
                    {
                        if (ds.Tables[0].Rows.Count == 0)
                        {
                            OKMessageBox1.ShowMessage("El código del socio no valido.");
                            return;
                        }
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VERIFICAR SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VERIFICAR SOCIO");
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
                    OKMessageBox1.ShowMessage("No existe el código del socio. Verifique la información.");
                    return;
                }
            }

            if (ddlSocio.SelectedValue == "N")
            {
                decimal sIva = 0, sValorIVa = 0;
                string sComsion;

                sIva = Convert.ToDecimal(Convert.ToDecimal(lblPorcentajeIVA.Text) / 100);

                sValorIVa = Convert.ToDecimal(Convert.ToDecimal(lblAuxValorComision.Text) * sIva);

                sComsion = Convert.ToDecimal(Convert.ToDecimal(lblAuxValorComision.Text) + sValorIVa).ToString("#####0.00");

                if (Convert.ToDecimal(txtComision.Text) != Convert.ToDecimal(sComsion))
                {
                    OKMessageBox1.ShowMessage("Verificar el valor de la comisión.", "NO SOCIO");
                    return;
                }
            }

            if (ddlTipoIdentificacion.SelectedValue == "-1")
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar de identificación");
                return;
            }

            if (txtIndetificacionBene.Text.Length == 0 || txtCodigoSocio.Text.Length == 0 || txtNmbreBene.Text.Length == 0 || txtTelefonoBene.Text.Length == 0 ||
                txtEmailBene.Text.Length == 0 || txtDireccionBene.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que completar los datos del beneficiario");
                return;
            }

            if (txtNombrePersonaTransa.Text.Length == 0 || txtCedulaPersonaTransa.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene ingresar los datos de la persona que realiza la transacción.");
                return;
            }

            GenSecuencia(out sSecuencia, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                sCodigoTransaIP = sSecuencia.PadLeft(12, '0');
            }
            else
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

            //--Verficamos el cierre 
            //--Si existe el cierre se sumamos un dia a la fecha.
            ConsultaCierreCaja(System.DateTime.Now.ToString("dd/MM/yyyy"), out sCierre, out sMensajeError, out sTipoError);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sTipoError, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sTipoError);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            if (sCierre == "S")
            {
                dFechaActual = System.DateTime.Now.AddDays(1);
                TransaIden = lblPid.Text + "-" + lblCodOifIntCodCajaInt.Text + "-" + dFechaActual.Year.ToString() + dFechaActual.ToString("MM") + dFechaActual.ToString("dd") + "-" + sCodigoTransaIP;
                sCodigoGrupoID = lblCodOifIntCodCajaInt.Text + "-" + dFechaActual.Year.ToString() + dFechaActual.ToString("MM") + dFechaActual.ToString("dd") + lblNumGruSec.Text;
            }
            else
            {
                dFechaActual = System.DateTime.Now;
                TransaIden = lblPid.Text + "-" + lblCodOifIntCodCajaInt.Text + "-" + System.DateTime.Now.ToString("yyyyMMdd") + "-" + sCodigoTransaIP;
                sCodigoGrupoID = lblCodOifIntCodCajaInt.Text + "-" + System.DateTime.Now.ToString("yyyyMMdd") + lblNumGruSec.Text;
            }

            //-- DESGLOSE DE BILLETES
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
            //----FIN DESGLOS DE BILLETES

            //----SERIE DE BILLETES
            DataTable dtSeries = new DataTable();

            dtSeries.Columns.Add("Pn_codigo_Desglose");
            dtSeries.Columns.Add("pv_serie_billete");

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
                    OKMessageBox1.ShowMessage("Tiene que Registrar la Serie de los Billetes de 100.");
                    return;
                }
            }

            sNumBilletes50 = ((TextBox)grdBilletes.Rows[1].FindControl("txtCantidad")).Text;

            for (int i = 0; i < grdSeries50.Rows.Count; i++)
            {
                DataRow dw = dtSeries.NewRow();

                dw["Pn_codigo_Desglose"] = ((Label)grdSeries50.Rows[i].FindControl("lblCodigoGRDSERIES50")).Text;
                dw["pv_serie_billete"] = ((TextBox)grdSeries50.Rows[i].FindControl("txtSerieGRDSERIES50")).Text.Trim();

                dtSeries.Rows.Add(dw);
            }

            if (sNumBilletes50.Length != 0)
            {
                if (Convert.ToDecimal(sNumBilletes50) != 0 && dtSeries.Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Registrar la Serie de los Billetes de 50.");
                    return;
                }
            }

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
            //---FIN SERIES

            //--Obenemos la configuracion para el deposito de la comision de acuerdo a si es socio o no de la cooperativa.
            sConceptosComision(ddlSocio.SelectedValue, out sCodigoOTTransaccion, out sCodigoOTConcepto, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblCodigoTransaccionOT.Text = sCodigoOTTransaccion;
                lblCodigoConceptoOT.Text = sCodigoOTConcepto;
            }
            else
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

            if (lblCodigoTransaccionOT.Text.Length == 0 || lblCodigoConceptoOT.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la transacción y concepto de la comisión, actualice la pagina o informe a sistemas.");
                return;
            }

            if ((new clsProcedimientosEMPELECAZO((objGeneral)Session["servidor"])).GuardarRecaudacion("GRABAR", ((objUsario)Session["usuarios"]).SCodigoEmp, "1", "1", ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                    ((objUsario)Session["usuarios"]).SCodAge, lblCodigoProductoTN.Text, lblCodigoTransaccionTN.Text, lblCodigoConceptoTN.Text,
                                                                                    "", lblCuentaEMPELEC.Text, lblRUCEMPELEC.Text, "EEAZO-" + sCodigoTransaIP,
                                                                                    sMontoEfec, "0", "Nom:" + lblNombreTitular.Text + "-NumCon:" + lblCuentaContrato.Text + "-IDTransa:" + TransaIden, ((objUsario)Session["usuarios"]).SNombreMaquina, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                    dtB, "-1", "-1", "-1", "-1",
                                                                                    out sDevNumeTransaccion, out sDevFecha, out sDevConcep,

                                                                                    //---PARAMETROS PARA EL INGRESO DE LA COMISION EN OTRAS TRANSACCIONES
                                                                                    lblCodigoTransaccionOT.Text, lblCodigoConceptoOT.Text, "N", "EEAZO-" + sCodigoTransaIP,
                                                                                    txtComision.Text, "0", "Nom:" + lblNombreTitular.Text + "-NumCon:" + lblCuentaContrato.Text + "-IDTransa:" + TransaIden, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                    null, out sDevFechaOT, out sDevNumeTransaccionOT,


                                                                                    //---PARAMETROS TRANSACCIONES
                                                                                    sCodigoIP, sSecuencia, lblCuentaContrato.Text, lblNombreTitular.Text, ddlTipoIdentificacion.SelectedValue,
                                                                                    txtIndetificacionBene.Text, ddlSocio.SelectedValue, txtCodigoSocio.Text, txtNmbreBene.Text, txtTelefonoBene.Text, txtEmailBene.Text,
                                                                                    txtDireccionBene.Text, txtTotalPlanilla.Text, txtTotalPagar.Text, txtValorRecibido.Text, "EFECTIVO", TransaIden, "V", "-1",
                                                                                    "-1", "-1", "-1", "-1", sCodigoGrupoID, "VENTANILLA",
                                                                                    txtObservaciones.Text, lblPartyRef.Text, lblCodConcepIngreIP.Text,


                                                                                    //----PARAMETROS DETALLE ULTIMA FACTURA
                                                                                    lblCuentaActivaEmpElec.Text, lblNumMedidor.Text, lblDirServicio.Text, lblDirDistritoCanton.Text, lblValConsumoKWH.Text, lblLecturaActual.Text,
                                                                                    lblCliHorario.Text, lblMesesPendientes.Text, lblMontEnergia.Text, lblMontoSubsidios.Text, lblMontoComercializacion.Text, lblMontoAlumPub.Text,
                                                                                    lblTotServiElecAlumPub.Text, lblTotValPendientes.Text, lblMontoContriBomberos.Text, lblMontoTasaRecoBasura.Text, lblTotValRecuaTerceros.Text, lblTotRubElectricos.Text,
                                                                                    lblMontoSubsidiosCocELectrica.Text, lblMontoSubCalenAgua.Text, lblMontoSubTariElec.Text, lblMontoSubTarifaDignidad.Text,


                                                                                    //---PARAMETROS PARA EL INGRESO DE PAGO EN EFECTIVO EN LA EMPRESA ELECTRICA
                                                                                    "E", lblUsuario.Text, lblContrasena.Text, ((objUsario)Session["usuarios"]).SNomEmp, dFechaActual, lblCodCaja.Text,
                                                                                    lblCodEmpresa.Text, sCodigoGrupoID, TransaIden, Convert.ToDecimal(sMontoEfec),
                                                                                    "USD", "VENTANILLA", lblCuentaContrato.Text,
                                                                                    out Tipo, out Ident, out NumeroEMELEC, out MensajeErroEMELEC, out Logo_no,
                                                                                    out Log_msg_no, out Message_v1, out Message_v2, out Message_v3, out Message_v4,
                                                                                    out Parametro, out sROW, out Field, out Sistema,


                                                                                    //---PARAMETROS PARA EL INGRESO  DE PAGO EN CHEQUE DE LA EMPRESA ELECTRICA*********************
                                                                                    "0", "", "0", "0",


                                                                                    //---PARAMENTROS PAR ELIMINAR Y ANULAR LA TRNASACCION
                                                                                    "-1",

                                                                                    //---PARAMETROS PARA LA PERSONA QUE REALIZA LA TRANSACCION******************
                                                                                    dtSeries, dvalordepositoaltadenominacion.ToString(), txtNombrePersonaTransa.Text, txtCedulaPersonaTransa.Text,

                                                                                    out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    Tipo = Tipo.Substring(Tipo.Length - 1, 1);
                    if (Tipo == "S")
                    {
                        lblCodigoTransaIP.Text = TransaIden;
                        lblCodigoMovimientoTN.Text = sDevNumeTransaccion;

                        btnGuardar.Enabled = false;

                        SINOMessageBox1.ShowMessage("Se Genero Correctamente la Transacción Numero: " + sDevNumeTransaccion + " ¿Desea Imprimir el Comprobante?");

                        TransaccionesUsuario(out sMensajeError, out sEtiqueta);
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
                    else
                    {
                        OKMessageBox1.ShowMessage(MensajeErroEMELEC);
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR PAGO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR PAGO");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR PAGO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR PAGO");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR PAGO");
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

    protected void grdRegistroPagos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "verPago")
        {
            try
            {
                for (int i = 0; i < grdRegistroPagos.Rows.Count; i++)
                    grdRegistroPagos.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdRegistroPagos.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                txtObservaciones.Text = null;

                txtCuentaContrato.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCuentaContratoGRDREGPAG")).Text;
                lblNombreTitular.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblNombreTitularGRDREGPAG")).Text;
                lblCuentaContrato.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCuentaContratoGRDREGPAG")).Text;

                ddlTipoIdentificacion.SelectedValue = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblTipoIDGRDREGPAG")).Text;
                txtIndetificacionBene.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblNumeroIDGRDREGPAG")).Text;
                ddlSocio.SelectedValue = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblEsSocioGRDREGPAG")).Text;
                txtCodigoSocio.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCodigoSocioGRDREGPAG")).Text;
                txtNmbreBene.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblNombreBeneficiarioGRDREGPAG")).Text;
                txtTelefonoBene.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblTelefonoGRDREGPAG")).Text;
                txtEmailBene.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblEmailGRDREGPAG")).Text;
                txtDireccionBene.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblDireccionGRDREGPAG")).Text;

                txtTotalPlanilla.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblTotalPlanillaGRDREGPAG")).Text;
                txtComision.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblComisionGRDREGPAG")).Text;
                txtTotalPagar.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblTotalGRDREGPAG")).Text;
                txtValorRecibido.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblTotalPagadoGRDREGPAG")).Text;

                txtNombrePersonaTransa.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblNomRealizaTransaGRDREGPAG")).Text;
                txtCedulaPersonaTransa.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCedRealizaTransaGRDREGPAG")).Text;

                lblCuentaActivaEmpElec.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCuentaActivaGRDREGPAG")).Text;
                lblDirServicio.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblDireccionServicioGRDREGPAG")).Text;
                lblDirDistritoCanton.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblDirDistritoCantonGRDREGPAG")).Text;
                lblNumMedidor.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblMedidorGRDREGPAG")).Text;
                lblValConsumoKWH.Text = Convert.ToDecimal(((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblValConsumokwhGRDREGPAG")).Text).ToString("#####0.00");
                lblLecturaActual.Text = Convert.ToDecimal(((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblLecturaActualGRDREGPAG")).Text).ToString("#####0.00");
                lblCliHorario.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblClienteHorarioGRDREGPAG")).Text;
                lblMesesPendientes.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblMesPendientesGRDREGPAG")).Text;
                lblMesPagoDet.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblMesPendientesGRDREGPAG")).Text;
                lblMontEnergia.Text = Convert.ToDecimal(((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblMontoEnergiaGRDREGPAG")).Text).ToString("#####0.00");
                lblMontoSubsidios.Text = Convert.ToDecimal(((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblMontoSubsidiosGRDREGPAG")).Text).ToString("#####0.00");
                lblMontoComercializacion.Text = Convert.ToDecimal(((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblMontoComercializacionGRDREGPAG")).Text).ToString("#####0.00");
                lblMontoAlumPub.Text = Convert.ToDecimal(((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblMontoAlumbradoGRDREGPAG")).Text).ToString("#####0.00");
                lblTotServiElecAlumPub.Text = Convert.ToDecimal(((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lbltotSerElecAlumPubGRDREGPAG")).Text).ToString("#####0.00");
                lblTotValPendientes.Text = Convert.ToDecimal(((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblTotalPendientesGRDREGPAG")).Text).ToString("#####0.00");
                lblMontoContriBomberos.Text = Convert.ToDecimal(((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblMontoBomberosGRDREGPAG")).Text).ToString("#####0.00");
                lblMontoTasaRecoBasura.Text = Convert.ToDecimal(((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblMontoBasuraGRDREGPAG")).Text).ToString("#####0.00");
                lblTotValRecuaTerceros.Text = Convert.ToDecimal(((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblTotalTercerosGRDREGPAG")).Text).ToString("#####0.00");
                lblTotRubElectricos.Text = Convert.ToDecimal(((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblTotalElectricidadGRDREGPAG")).Text).ToString("#####0.00");
                lblMontoSubsidiosCocELectrica.Text = Convert.ToDecimal(((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblMontoCoccionElectricaGRDREGPAG")).Text).ToString("#####0.00");
                lblMontoSubCalenAgua.Text = Convert.ToDecimal(((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblMontoCalentamientoAguaGRDREGPAG")).Text).ToString("#####0.00");
                lblMontoSubTariElec.Text = Convert.ToDecimal(((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblMontoTarifaElectricaGRDREGPAG")).Text).ToString("#####0.00");
                lblMontoSubTarifaDignidad.Text = Convert.ToDecimal(((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblMontoTarifaDignidadGRDREGPAG")).Text).ToString("#####0.00");

                lblTotPagarRubElecTerceros.Text = Convert.ToDecimal(Convert.ToDecimal(txtTotalPlanilla.Text) + Convert.ToDecimal(txtComision.Text)).ToString("#####0.00");

                lblCodigoMovimientoTN.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCodigoMovimientoGRDREGPAG")).Text;
                lblCodigoMovimientoOT.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCodigoMovimientoOTGRDREGPAG")).Text;
                lblCodigoTransaIP.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCodigoTransaIPGRDREGPAG")).Text;
                lblSecuenciaPago.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblSecuenciaPagoGRDREGPAG")).Text;

                lblValorTransaccionAnula.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblValorRercaudacionGRDREGPAG")).Text;

                btnConsultar.Visible = false;
                btnGuardar.Visible = false;
                btnImprimir.Visible = true;
                btnImprimir.Enabled = true;
                btnRegBilletes.Visible = false;
                //btnAnularPago.Visible = true;

                txtCuentaContrato.Enabled = false;
                lblNombreTitular.Enabled = false;
                lblCuentaContrato.Enabled = false;
                ddlTipoIdentificacion.Enabled = false;
                txtIndetificacionBene.Enabled = false;
                ddlSocio.Enabled = false;
                txtCodigoSocio.Enabled = false;
                txtNmbreBene.Enabled = false;
                txtTelefonoBene.Enabled = false;
                txtEmailBene.Enabled = false;
                txtDireccionBene.Enabled = false;
                txtTotalPlanilla.Enabled = false;
                txtComision.Enabled = false;
                txtTotalPagar.Enabled = false;
                txtValorRecibido.Enabled = false;

                LinkButton1.Enabled = false;

                divObservacionesAnula.Visible = true;

                TabContainer1.ActiveTabIndex = 0;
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VER PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VER PAGO");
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

    protected void btnAnularPago_Click(object sender, EventArgs e)
    {
        string sDevNumeTransaccion, sDevFecha, sDevConcep, sDevFechaOT, sDevNumeTransaccionOT, sCodigoGrupoID, Tipo, Ident, NumeroEMELEC, MensajeErroEMELEC, Logo_no,
               Log_msg_no, Message_v1, Message_v2, Message_v3, Message_v4, Parametro, sROW, Field, Sistema, sPVError, sError, sMensajeError, sEtiqueta;

        try
        {
            OKMessageBox1.ShowMessage("No tiene permisos para anular pagos");
            return;

            if (txtObservaciones.Text.Length < 5)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones de la anulación");
                return;
            }

            if (lblCodigoProdReverso.Text.Length == 0 || lblCodigoTransaReverso.Text.Length == 0 || lblCodigoConceptoReverso.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe los datos la transacción para la anulación del pago, actualice la pagina o informe a sistemas.");
                return;
            }

            if (lblCuentaEMPELEC.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No exiate la cuenta de la institucion. Por favor informar a sistemas.");
                return;
            }

            if (txtTotalPlanilla.Text.Length == 0 || txtComision.Text.Length == 0 || txtValorRecibido.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe valores para realizar el pago. Verifique la información.");
                return;
            }

            if (Convert.ToDecimal(txtTotalPlanilla.Text) <= 0 || Convert.ToDecimal(txtComision.Text) <= 0 || Convert.ToDecimal(txtValorRecibido.Text) <= 0)
            {
                OKMessageBox1.ShowMessage("Los montos de la recaudación tienen que ser mayor a cero.");
                return;
            }

            if (lblValorTransaccionAnula.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el valor para anular el pago.");
                return;
            }

            if (Convert.ToDecimal(lblValorTransaccionAnula.Text) <= 0)
            {
                OKMessageBox1.ShowMessage("El valor de la anulacin no puede ser menor o igual cero.");
                return;
            }

            sCodigoGrupoID = lblCodOifIntCodCajaInt.Text + "-" + System.DateTime.Now.ToString("yyyyMMdd") + lblNumGruSec.Text;

            if ((new clsProcedimientosEMPELECAZO((objGeneral)Session["servidor"])).GuardarRecaudacion("REVERSO", ((objUsario)Session["usuarios"]).SCodigoEmp, "1", "1", ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                    ((objUsario)Session["usuarios"]).SCodAge, lblCodigoProdReverso.Text, lblCodigoTransaReverso.Text, lblCodigoConceptoReverso.Text,
                                                                                    "", lblCuentaEMPELEC.Text, lblRUCEMPELEC.Text, "AEEAZO-" + lblSecuenciaPago.Text.PadLeft(12, '0'),
                                                                                    lblValorTransaccionAnula.Text, "0", "Reverso-Nom:" + lblNombreTitular.Text + "-NumCon:" + lblCuentaContrato.Text + "-IDTransa:" + lblCodigoTransaIP.Text, ((objUsario)Session["usuarios"]).SNombreMaquina, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                    null, "-1", "-1", "-1", "-1",
                                                                                    out sDevNumeTransaccion, out sDevFecha, out sDevConcep,

                                                                                    //---PARAMETROS PARA EL INGRESO DE LA COMISION EN OTRAS TRANSACCIONES
                                                                                    "-1", "-1", "N", "AEEAZO-" + lblSecuenciaPago.Text.PadLeft(12, '0'),
                                                                                    txtComision.Text, "0", "Reverso-Nom:" + lblNombreTitular.Text + "-NumCon:" + lblCuentaContrato.Text + "-IDTransa:" + lblCodigoTransaIP.Text, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                    null, out sDevFechaOT, out sDevNumeTransaccionOT,


                                                                                    //---PARAMETROS TRANSACCIONES
                                                                                    sCodigoIP, lblSecuenciaPago.Text, lblCuentaContrato.Text, lblNombreTitular.Text, ddlTipoIdentificacion.SelectedValue,
                                                                                    txtIndetificacionBene.Text, ddlSocio.SelectedValue, txtCodigoSocio.Text, txtNmbreBene.Text, txtTelefonoBene.Text, txtEmailBene.Text,
                                                                                    txtDireccionBene.Text, txtTotalPlanilla.Text, txtTotalPagar.Text, txtValorRecibido.Text, "EFECTIVO", lblCodigoTransaIP.Text, "V", "-1",
                                                                                    "-1", "-1", "-1", "-1", "", "VENTANILLA",
                                                                                    txtObservaciones.Text, lblPartyRef.Text, lblCodConcepIngreIP.Text,


                                                                                    //----PARAMETROS DETALLE ULTIMA FACTURA
                                                                                    lblCuentaActivaEmpElec.Text, lblNumMedidor.Text, lblDirServicio.Text, lblDirDistritoCanton.Text, lblValConsumoKWH.Text, lblLecturaActual.Text,
                                                                                    lblCliHorario.Text, lblMesesPendientes.Text, lblMontEnergia.Text, lblMontoSubsidios.Text, lblMontoComercializacion.Text, lblMontoAlumPub.Text,
                                                                                    lblTotServiElecAlumPub.Text, lblTotValPendientes.Text, lblMontoContriBomberos.Text, lblMontoTasaRecoBasura.Text, lblTotValRecuaTerceros.Text, lblTotRubElectricos.Text,
                                                                                    lblMontoSubsidiosCocELectrica.Text, lblMontoSubCalenAgua.Text, lblMontoSubTariElec.Text, lblMontoSubTarifaDignidad.Text,


                                                                                    //---PARAMETROS PARA EL INGRESO DE PAGO EN EFECTIVO EN LA EMPRESA ELECTRICA
                                                                                    "E", lblUsuario.Text, lblContrasena.Text, ((objUsario)Session["usuarios"]).SNomEmp, System.DateTime.Now, lblCodCaja.Text,
                                                                                    lblCodEmpresa.Text, sCodigoGrupoID, lblCodigoTransaIP.Text, Convert.ToDecimal(lblValorTransaccionAnula.Text),
                                                                                    "USD", "VENTANILLA", lblCuentaContrato.Text,
                                                                                    out Tipo, out Ident, out NumeroEMELEC, out MensajeErroEMELEC, out Logo_no,
                                                                                    out Log_msg_no, out Message_v1, out Message_v2, out Message_v3, out Message_v4,
                                                                                    out Parametro, out sROW, out Field, out Sistema,


                                                                                    //---PARAMETROS PARA EL INGRESO  DE PAGO EN CHEQUE DE LA EMPRESA ELECTRICA*********************
                                                                                    "0", "", "0", "0",


                                                                                    //---PARAMENTROS PAR ELIMINAR Y ANULAR LA TRNASACCION
                                                                                    lblCodigoMovimientoOT.Text,

                                                                                    //---PARAMETROS PARA LA PERSONA QUE REALIZA LA TRANSACCION******************
                                                                                    null, "0".ToString(), txtNombrePersonaTransa.Text, txtCedulaPersonaTransa.Text,

                                                                                    out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    Tipo = Tipo.Substring(Tipo.Length - 1, 1);
                    if (Tipo == "S")
                    {
                        btnAnularPago.Enabled = false;
                        btnImprimir.Enabled = false;
                        OKMessageBox1.ShowMessage("La transaccion se anulo exitosamente.");

                        TransaccionesUsuario(out sMensajeError, out sEtiqueta);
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
                    else
                    {
                        OKMessageBox1.ShowMessage(MensajeErroEMELEC);
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ANULAR PAGO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ANULAR PAGO");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ANULAR PAGO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ANULAR PAGO");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ANULAR PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ANULAR PAGO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    #region IMPRESION

    private void preparaImpresionComandos()
    {
        if (WebClientPrint.ProcessPrintJob(Request))
        {

            //////////////////////////////////////
            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);

            //full path of the txt file to be printed

            string sIP = Request["id"]; //  Request.UserHostAddress;
            string txtFilePath = @"c:\tmpo\EmpElecAZO_" + sIP + ".txt";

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
        string fic = @"c:\tmpo\EmpElecAZO_" + sIP + ".txt";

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
            string sValorPagado = "";

            sValorPagado = Convert.ToDecimal(Convert.ToDecimal(txtValorRecibido.Text) - Convert.ToDecimal(txtComision.Text)).ToString("#####0.00");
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

            s = (" Tipo de Pago: " + "EFECTIVO");
            L.Add(s);

            s = (" Comp. Pago Nro: " + lblCodigoTransaIP.Text);
            L.Add(s);

            s = (" # Transaccion: " + lblCodigoMovimientoTN.Text);
            L.Add(s);

            s = (" Titular: " + lblNombreTitular.Text);
            L.Add(s);

            s = (" Cli.Cod./Cuenta Contrato: " + txtCuentaContrato.Text);
            L.Add(s);

            s = (" Cuenta Contrato: " + lblCuentaContrato.Text);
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

            s = (" Cédula/RUC: " + txtIndetificacionBene.Text);
            L.Add(s);

            s = (" Nombres: " + txtNmbreBene.Text);
            L.Add(s);

            s = (" Telefono: " + txtTelefonoBene.Text);
            L.Add(s);

            s = (" E-Mail: " + txtEmailBene.Text);
            L.Add(s);

            s = "";
            L.Add(s);
            s = (" Valor Consumo:                   " + sValorPagado.PadLeft(7));
            L.Add(s);
            s = (" Saldo Pendiente:                 " + txtTotalPlanilla.Text.PadLeft(7));
            L.Add(s);
            s = (" Meses Cancelados:                " + lblMesPagoDet.Text.PadLeft(7));
            L.Add(s);
            s = (" Meses Pendientes:                " + lblMesesPendientes.Text.PadLeft(7));
            L.Add(s);
            s = (" Comision:                        " + txtComision.Text.PadLeft(7));
            L.Add(s);
            s = (" TOTAL CANCELADO:                 " + txtValorRecibido.Text.PadLeft(7));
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR COMPROBANTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
        ImprimirComprobante();
    }

    protected void btnImprimir_Click(object sender, EventArgs e)
    {
        ImprimirComprobante();
    }
    #endregion

    #region CIERRE CAJA
    protected void btnCerrarCaja_Click(object sender, EventArgs e)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            string sPVError, sError;

            if (txtMontoCierre.Text.Length != 0)
            {
                if (Convert.ToDecimal(txtMontoCierre.Text) <= 0)
                {
                    OKMessageBox1.ShowMessage("El monto del cierre tiene que ser mayor a cero.");
                    return;
                }

                string Tipo, Ident, Numero, Mensaje, Logo_no, Log_msg_no, Message_v1, Message_v2, Message_v3, Message_v4, Parametro, sROW, Field, Sistema;
                string sIDEN, GrupoIden;

                string sMontoRecaudado, sMonRecaEsp, sNumTotPagos, sNumTotPagEsp;

                Decimal Monto = Convert.ToDecimal(txtMontoCierre.Text);
                sIDEN = ((objUsario)Session["usuarios"]).SNomEmp;

                GrupoIden = lblCodOifIntCodCajaInt.Text + "-" + Convert.ToDateTime(TxtFechaCierre.Text).ToString("yyyyMMdd") + lblNumGruSec.Text;

                if ((new clsProcedimientosEMPELECAZO(objGen)).GenerarAnularCierre("GRABAR", ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                txtMontoCierre.Text, sCodigoIP, TxtFechaCierre.Text,

                                                                                lblUsuario.Text, lblContrasena.Text, sIDEN, lblCodCaja.Text, lblCodEmpresa.Text, GrupoIden,
                                                                                 out Tipo, out Ident, out Numero, out Mensaje, out Logo_no, out Log_msg_no,
                                                                                 out Message_v1, out Message_v2, out Message_v3,
                                                                                 out Message_v4, out Parametro, out sROW, out Field, out Sistema,
                                                                                 out sMontoRecaudado, out sMonRecaEsp, out sNumTotPagos, out sNumTotPagEsp,

                                                                                out sPVError, out sError))
                {
                    if (sPVError.Length == 0)
                    {
                        if (Mensaje.Length == 0)
                        {
                            OKMessageBox1.ShowMessage("El Cierre se Realizo Exitosamente.<br>" +
                                                  "Monto Recaudado: " + sMontoRecaudado + "<br>" +
                                                  "Número Total de Pagos: " + sNumTotPagos);
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(Mensaje);
                        }
                        /*(new clsWSEmpElecAzogues()).CerrarCaja(lblUsuario.Text, lblContrasena.Text, sIDEN, System.DateTime.Now, lblCodCaja.Text, lblCodEmpresa.Text, GrupoIden, Convert.ToDecimal(txtMontoCierre.Text), "USD", Convert.ToDateTime(TxtFechaCierre.Text),
                                 out Tipo, out Ident, out Numero, out Mensaje, out Logo_no, out Log_msg_no, out Message_v1, out Message_v2, out Message_v3,
                                 out Message_v4, out Parametro, out sROW, out Field, out Sistema,
                                 out sMontoRecaudado, out sMonRecaEsp, out sNumTotPagos, out sNumTotPagEsp);
                        if (Mensaje.Length == 0)
                        {
                            OKMessageBox1.ShowMessage("El Cierre se Realizo Exitosamente.<br>" +
                                              "Monto Recaudado: " + sMontoRecaudado + "<br>" +
                                              "Número Total de Pagos: " + sNumTotPagos);
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(Mensaje);
                        }*/
                    }
                    else
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CIERRE CAJA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CIERRE CAJA");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CIERRE CAJA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
                OKMessageBox1.ShowMessage("Tiene que Ingresar el Monto para el Cierre de Caja...");
            }
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CIERRE CAJA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void TxtFechaCierre_TextChanged(object sender, EventArgs e)
    {
        string sPVError, sError;
        try
        {
            btnCerrarCaja.Enabled = true;
            btnGenerarTransacciones.Enabled = true;

            DataSet ds = (new clsProcedimientosEMPELECAZO((objGeneral)Session["servidor"]))._TotalRecaudacion(TxtFechaCierre.Text, sCodigoIP, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    lblTotRecauda.Text = ds.Tables[0].Rows[0]["valor_recaudacion"].ToString();
                }
                else
                {
                    btnCerrarCaja.Enabled = false;
                    btnGenerarTransacciones.Enabled = false;
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : TOTAL CIERRE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : TOTAL CIERRE");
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
                btnCerrarCaja.Enabled = false;
                btnGenerarTransacciones.Enabled = false;
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : TOTAL CIERRE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            btnCerrarCaja.Enabled = false;
            btnGenerarTransacciones.Enabled = false;

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TOTAL CIERRE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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


    protected void btnGenerarTransacciones_Click(object sender, EventArgs e)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            string sPVError, sError;

            if ((new clsProcedimientosEMPELECAZO(objGen)).GeneraTransacciones(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                    lblTotRecauda.Text, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                    ((objUsario)Session["usuarios"]).SCodigoUser, sCodigoIP, TxtFechaCierre.Text, out sPVError, out sError))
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
                OKMessageBox1.ShowMessage(sError, "ERROR : GENERAR TRANSACCIONES");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : GENERAR TRANSACCIONES");
        }
    }

    #endregion


    protected void btnMonAnuCierreCaja_Click(object sender, EventArgs e)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            string sPVError, sError;

            if (txtMontoCierre.Text.Length != 0)
            {
                string Tipo, Ident, Numero, Mensaje, Logo_no, Log_msg_no, Message_v1, Message_v2, Message_v3, Message_v4, Parametro, sROW, Field, Sistema;
                string sIDEN, GrupoIden;

                Decimal Monto = Convert.ToDecimal(txtMontoCierre.Text);
                sIDEN = ((objUsario)Session["usuarios"]).SNomEmp;

                GrupoIden = lblCodOifIntCodCajaInt.Text + "-" + Convert.ToDateTime(TxtFechaCierre.Text).ToString("yyyyMMdd") + lblNumGruSec.Text;

                if ((new clsProcedimientosEMPELECAZO(objGen)).GenerarAnulacionCierre("ELIMINAR", ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                txtMontoCierre.Text, sCodigoIP, TxtFechaCierre.Text,

                                                                                lblUsuario.Text, lblContrasena.Text, sIDEN, lblCodCaja.Text, lblCodEmpresa.Text, GrupoIden,
                                                                                 out Tipo, out Ident, out Numero, out Mensaje, out Logo_no, out Log_msg_no,
                                                                                 out Message_v1, out Message_v2, out Message_v3,
                                                                                 out Message_v4, out Parametro, out sROW, out Field, out Sistema,


                                                                                out sPVError, out sError))
                {
                    if (sPVError.Length == 0)
                    {
                        if (Mensaje.Length == 0)
                        {
                            OKMessageBox1.ShowMessage("La anulacion se realizo exitosamente.");
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(Mensaje);
                        }

                        /*(new clsWSEmpElecAzogues()).CierreCajaAnulacion(lblUsuario.Text, lblContrasena.Text, sIDEN, System.DateTime.Now, lblCodCaja.Text, lblCodEmpresa.Text, GrupoIden, Convert.ToDecimal(txtMontoCierre.Text), "USD",
                                      out Tipo, out Ident, out Numero, out Mensaje, out Logo_no, out Log_msg_no, out Message_v1, out Message_v2, out Message_v3,
                                      out Message_v4, out Parametro, out sROW, out Field, out Sistema);
                        if (Mensaje.Length == 0)
                        {
                            OKMessageBox1.ShowMessage("La anulacion se realizo exitosamente.");
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(Mensaje);
                        }*/
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ANULAR CIERRE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ANULAR CIERRE");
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

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ANULAR CIERRE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ANULAR CIERRE");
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
                OKMessageBox1.ShowMessage("Tiene que ingresar el monto para anular el cierre.");
            }
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ANULAR CIERRE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ANULAR CIERRE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    DataTable DevolverDatos(string sFile)
    {
        WorkBook m_book = new WorkBook();
        m_book.readCSV(sFile);

        //Read data from spreadsheet.
        DataTable customersTable = m_book.ExportDataTable();
        return customersTable;
    }
    r2d2 r = new r2d2();
    private void agregarTexto1(List<string> L)
    {
        string sIP = Request.UserHostAddress;
        string GrupoIden = lblCodOifIntCodCajaInt.Text + "-" + Convert.ToDateTime(txtFechaArchivo.Text).ToString("yyyyMMdd") + lblNumGruSec.Text;
        //string fic = @"tmpo\gecla_" + sIP + ".txt";
        string fic = r.pathTemp + @"temp\AJUSTES_" + GrupoIden + ".csv";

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
            string sMensajeRed, sPVError, sError, GrupoIden;
            DataTable dt = DevolverDatos(sFile);

            objGeneral objGen = (objGeneral)Session["servidor"];
            GrupoIden = lblCodOifIntCodCajaInt.Text + "-" + Convert.ToDateTime(txtFechaArchivo.Text).ToString("yyyyMMdd") + lblNumGruSec.Text;
            if ((new clsProcedimientosEMPELECAZO((objGeneral)Session["servidor"])).GuardaTransaEMELEC(dt, out sMensajeRed, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {//
                    DataSet ds = (new clsProcedimientosEMPELECAZO(objGen)).ListTransaAjustes(txtFechaArchivo.Text, out sPVError, out sError);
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
                                          Convert.ToDateTime(txtFechaArchivo.Text).ToString("yyyy-MM-dd"));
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
                                          GrupoIden + "," +
                                          ds.Tables[1].Rows[i]["CODIGO_TRANSACCION_IP"].ToString() + "," +
                                          ds.Tables[1].Rows[i]["VALOR_RECAUDACION"].ToString() + "," +
                                          Convert.ToDateTime(txtFechaArchivo.Text).ToString("yyyy-MM-dd") + "," +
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VERIFICAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR ARCHIVO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void ddlTipoIdentificacion_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta, sTotalPlanilla = "";

        try
        {
            ddlSocio.SelectedIndex = 0;
            txtIndetificacionBene.Enabled = true;
            //txtCodigoSocio.Enabled = true;
            txtNmbreBene.Enabled = true;
            txtTelefonoBene.Enabled = true;
            txtEmailBene.Enabled = true;
            txtDireccionBene.Enabled = true;

            txtIndetificacionBene.Text = "";
            txtCodigoSocio.Text = "";
            txtNmbreBene.Text = "";
            txtTelefonoBene.Text = "";
            txtEmailBene.Text = "";
            txtDireccionBene.Text = "";



            if (ddlTipoIdentificacion.SelectedValue == "F")
            {
                txtIndetificacionBene.Enabled = false;
                ddlSocio.Enabled = false;
                txtCodigoSocio.Enabled = false;
                txtNmbreBene.Enabled = false;
                txtTelefonoBene.Enabled = false;
                txtEmailBene.Enabled = false;
                txtDireccionBene.Enabled = false;


                txtIndetificacionBene.Text = "9999999999999";
                ddlSocio.SelectedValue = "N";
                txtCodigoSocio.Text = "0";
                txtTelefonoBene.Text = ".";
                txtEmailBene.Text = ".";
                txtDireccionBene.Text = ".";
                txtNmbreBene.Text = "CONSUMIDOR FINAL";
            }

            if (ddlTipoIdentificacion.SelectedValue == "E")
            {
                ddlSocio.Enabled = false;
                ddlSocio.SelectedValue = "N";
                txtCodigoSocio.Text = "0";
            }

            if (ddlSocio.SelectedValue == "N")
            {
                CalcularIVA(out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                    return;
            }
            else
                txtComision.Text = lblAuxValorComision.Text;

            sTotalPlanilla = txtTotalPlanilla.Text.Length == 0 ? "0" : txtTotalPlanilla.Text;

            txtTotalPagar.Text = Convert.ToDecimal(Convert.ToDecimal(sTotalPlanilla) + Convert.ToDecimal(txtComision.Text)).ToString("#####0.00");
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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TIPO IDENTIFICACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TIPO IDENTIFICACIÓN");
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