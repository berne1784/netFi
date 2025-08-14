using CapaDatosExtremeMediator;
using CapaDatosExtremeMediator.Modelos.Etapa;
using CapaDatosExtremeMediator.Modelos.Generales;
using CapaDatosExtremeMediator.Modelos;
using CapaDatosObjetos;
using CapaDeDatos;
using Neodynamic.SDK.Web;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Script.Serialization;
using System.Configuration;
using CapaWebService;
using CapaDeValidacion;
using CapaDatosPagoServicios;

public partial class RecaudacionesPublicas_Etapa : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "D1_F_CRE_SOL";
    const string sCodigoIP = "101";
    string maquinaIP = ConfigurationManager.AppSettings["canalVentanilla"];
    clsValidacionConsultasEM ejecutaConsultasEM = new clsValidacionConsultasEM();

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            preparaImpresionNeo();

            SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

            if (IsPostBack)
            {
                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "GRD", "AbrirGRD();", true); //HABILITADO 
            }
            if (!IsPostBack)
            {
                string sMensajeError, sEtiqueta, sAux, sSucursal;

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

                institucionesNormativa(out sMensajeError, out sEtiqueta); //obtener rubros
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

                ListaTransacciones(out sMensajeError, out sEtiqueta); //lista todas las transacciones por usuario cajera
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

                IVA(out sMensajeError, out sEtiqueta);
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

                TipoBusqueda(out sMensajeError, out sEtiqueta); //
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }

                aperturaCaja(out sMensajeError, out sEtiqueta, out sAux);
                if (sAux == "0")
                {
                    if (sMensajeError.Length != 0)
                    {
                        SINOMessageBox2.ShowMessage(sMensajeError + "<br>" +
                                                   "¿Desea Aperturar Caja?", sEtiqueta);
                        return;
                    }
                }

                string sError = "";
                DatosProductos(out sError);
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR PRODUCTOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR PRODUCTOS");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                txtTotalRubros.Text = "0.00";
                lblValorComisionAUXValor.Text = "0.00";
                txtValorComision.Text = "0.00";

                lblComisionCoop.Text = "0";

                lblValorDesgloseSeries50.Text = "NEW";

                dsTransacciones.dtSeriesBilletesDataTable dtSerie = new dsTransacciones.dtSeriesBilletesDataTable();
                ViewState.Add("serie", dtSerie);
                grdSeries.DataSource = dtSerie;
                grdSeries.DataBind();

                lblValorDesgloseSeries.Text = "NEW";

                dsTransacciones.dtSeriesBilletesDataTable dtSerie50 = new dsTransacciones.dtSeriesBilletesDataTable();
                ViewState.Add("serie50", dtSerie50);
                grdSeries50.DataSource = dtSerie50;
                grdSeries50.DataBind();

              
                btnImprimir.Visible = false;
                TabContainer1.ActiveTabIndex = 0;
                TabPagoDebito.Enabled = false;
                TabPagoEfectivo.Enabled = false;
                btnRegBilletes.Enabled = false;
                btnGuardarPago.Enabled = false;

                //ddlTipoImpuesto_SelectedIndexChanged(null, null);
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa.");
        }
    
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;
         
        ImprimirComprobante(lblSecuenciaPago.Text, out sMensajeError, out sEtiqueta);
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

    private void TipoBusqueda(out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsConsultaPagoServicios(objGen)).CargarTipoBusqueda(out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlTipoIdentificacion.DataValueField = "CODIGO";
                    ddlTipoIdentificacion.DataTextField = "DESCRIPCION";

                    ddlTipoIdentificacion.DataSource = ds.Tables[0];
                    ddlTipoIdentificacion.DataBind();

                    //ddlTipoIdentificacion_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE BD : TIPO BUSQUEDA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : TIPO BUSQUEDA";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa.");

            sEtiqueta = "Exception : TIPO BUSQUEDA";
            sMensajeError = "Ha ocurrido un error al momento de obtener los datos." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void ddlTipoIdentificacion_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        Decimal sValorComision = 0;
        if (ddlTipoIdentificacion.SelectedValue == "CFI")
        {
            txtcedulaSocioEfectivo.Text = "9999999999999";
            txtNombreSocioEfectivo.Text = "CONSUMIDOR FINAL";
            txtCodigoSocioEfectivo.Text = "0";
            ddlSocioEfectivo.SelectedValue = "N";
            CalcularIVA(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
                return;
            sValorComision = Convert.ToDecimal(lblValorComisionAUXValor.Text);

            txtTotalPagar.Text = Convert.ToDecimal(Convert.ToDecimal(txtTotalRubros.Text) + Convert.ToDecimal(sValorComision)).ToString();

            txtApellidosEfectivo.Enabled = false;
            txtTelefonoEfectivo.Enabled = false;
            txtCelularEfectivo.Enabled = false;
            txtEmailEfectivo.Enabled = false;
            txtDireccionEfectivo.Enabled = false;
            txtNombreSocioEfectivo.Enabled = false;
            txtcedulaSocioEfectivo.Enabled = false;
        }
        else
        {
            txtNombreSocioEfectivo.Text = null;
            txtCodigoSocioEfectivo.Text = null;
            ddlSocioEfectivo.SelectedValue = "0";
            txtcedulaSocioEfectivo.Enabled = true;
            txtcedulaSocioEfectivo.Text = null;
            txtTotalPagar.Text = "0.00";
            txtValorComision.Text = "0.00";
        }

        txtApellidosEfectivo.Text = null;
        txtTelefonoEfectivo.Text = null;
        txtCelularEfectivo.Text = null;
        txtEmailEfectivo.Text = null;
        txtDireccionEfectivo.Text = null;
        txtNombrePerRealTRX.Text = null;
        txtIDPersonaRealiTRX.Text = null;
        
    }

    protected void txtcedulaSocio_TextChanged(object sender, EventArgs e)
    {
        string ErrorCed;
        string MsgError, CodeError;
        Decimal sValorComision = 0;
        //lblValorPor.Text = lblAuxValorComision.Text;

        ddlSocioEfectivo.SelectedIndex = 0;
        //ddlSocio_SelectedIndexChanged(null, null);

        if (txtcedulaSocioEfectivo.Text == "2222222222" || txtcedulaSocioEfectivo.Text == "5555555555" || txtcedulaSocioEfectivo.Text == "6666666666" || txtcedulaSocioEfectivo.Text == "7777777777"
            || txtcedulaSocioEfectivo.Text == "0000000000" || txtcedulaSocioEfectivo.Text == "9999999999999")
        {
            txtcedulaSocioEfectivo.Text = null;
            OKMessageBox1.ShowMessage("Cedula/RUC no válido", "DATOS INCORRECTOS");
            return;
        }

        if(ddlTipoIdentificacion.SelectedValue == "PAS")
        {
            generarDatos(txtcedulaSocioEfectivo.Text, out MsgError, out CodeError);
            sValorComision = Convert.ToDecimal(lblValorComisionAUXValor.Text);
            txtTotalPagar.Text = Convert.ToDecimal(Convert.ToDecimal(txtTotalRubros.Text) + sValorComision).ToString();
            return;
        }


        ValidaCedulaRUC(txtcedulaSocioEfectivo.Text, out ErrorCed);
        if (ErrorCed.Length == 0)
        {
            generarDatos(txtcedulaSocioEfectivo.Text, out MsgError, out CodeError);
            sValorComision = Convert.ToDecimal(lblValorComisionAUXValor.Text);
            txtTotalPagar.Text = Convert.ToDecimal(Convert.ToDecimal(txtTotalRubros.Text) + sValorComision).ToString();
            return;
        }
        else
        {
            txtNombreSocioEfectivo.Text = null;
            txtApellidosEfectivo.Text = null;
            txtCodigoSocioEfectivo.Text = null;
            ddlSocioEfectivo.SelectedValue = "0";
            //ddlSocio(null, null);          
            txtTelefonoEfectivo.Text = null;
            txtCelularEfectivo.Text = null;
            txtEmailEfectivo.Text = null;
            txtDireccionEfectivo.Text = null;
            txtcedulaSocioEfectivo.Text = null;
            OKMessageBox1.ShowMessage("Cedula/RUC no válido", "DATOS INCORRECTOS");
            return;
            // txtcedulaSocio.Text = null;
        }
    }

    public void ValidaCedulaRUC(string CedulaRUC, out string Error)
    {
        string spverr, sError;
        Error = "";
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        if (CedulaRUC.Length != 0)
        {
            if (CedulaRUC.Trim().Length <= 10)
            {
                try
                {
                  //  bool b = (new clsCoopFunciones(objGen)).ValidaRUC_ID(CedulaRUC, out spverr, out sError);
                    bool b = (new clsProcedimientosValidacion(objGen)).ValidaRUC_ID(CedulaRUC, out spverr, out sError);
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
   
    private void preparaImpresionNeo()
    {

        if (WebClientPrint.ProcessPrintJob(Request))
        {
            //agregarTexto();
            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);

            //full path of the txt file to be printed
            string sIP = Request["id"]; //  Request.UserHostAddress;
            string txtFilePath = @"c:\tmpo\ETAPA_" + sIP + ".txt";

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
            int linea = frame.GetFileLineNumber();

            sEtiqueta = "Exception : CARGAR BILLETES";
            sMensajeError = "INFORMAR AL SISTEMA.";

            log.Error("Ha ocurrido un error al momento de recuperar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa");
        }
    }   
    private void ListaTransacciones(out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = ((new clsConsultaPagoServicios((objGeneral)Session["servidor"])).LisTransacciones(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, sCodigoIP, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdRegistroPagos.DataSource = ds.Tables[0];
                    grdRegistroPagos.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA TRANSACCIONES";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA TRANSACCIONES";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            sEtiqueta = "Exception : LISTA TRANSACCIONES";
            sMensajeError = "Ha ocurrido un error al momento de cargar las transacciones. " +
                            "INFORMAR AL SISTEMA: ";

            log.Error("Ha ocurrido un error al momento de cargar las transacciones: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa");
        }
    }
    private void IVA(out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsConsultaPagoServicios(objGen)).DatosIVA(out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        ddlPorcentajeIVA.DataTextField = "descrip_cod_secun";
                        ddlPorcentajeIVA.DataValueField = "valor";
                        ddlPorcentajeIVA.DataSource = ds.Tables[0];
                        ddlPorcentajeIVA.DataBind();
                    }
                    else
                    {
                        sEtiqueta = "";
                        sMensajeError = "Falta Parametrización de % IVA tabla.";
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : IVA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : IVA";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            int linea = frame.GetFileLineNumber();

            sEtiqueta = "Exception : IVA";
            sMensajeError = "INFORMAR AL SISTEMA.";

            log.Error("Ha ocurrido un error al momento de recuperar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa");
        }
    }
    public void aperturaCaja(out string sMensajeError, out string sEtiqueta, out string sAux)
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            int linea = frame.GetFileLineNumber();

            sAux = "1";
            sEtiqueta = "Exception : APERTURA CAJA";
            sMensajeError = "INFORMAR AL SISTEMA";
            log.Error("Ha ocurrido un error al momento de recuperar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa");
        }

    }
    protected void txtNumeroBilletes50_TextChanged(object sender, EventArgs e)
    {
        btnGenerarFilas50_Click(null, null);
    }
    protected void txtNumeroBilletes100_TextChanged(object sender, EventArgs e)
    {
        btnGenerarFilas_Click(null, null);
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

           // lblMensajeDesglose.Text = "Exception : GENERAR REGISTROS BILLETES 50 <br>";

            log.Error("Ha ocurrido un error al momento de registrar $50.00: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR REGISTROS BILLETES $50.00", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesglose.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " GENERAR REGISTROS BILLETES $50.00";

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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

           // lblMensajeDesglose.Text = "Exception : GENERAR REGISTROS BILLETES $100.00 <br>";

            log.Error("Ha ocurrido un error al momento de registrar $100.00: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR REGISTROS BILLETES $100.00", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesglose.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " GENERAR REGISTROS BILLETES $100.00";

                return;
            }
            else
            {

                lblMensajeDesglose.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }
    protected void btNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("Etapa.aspx");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

           // lblMensajeDesglose.Text = "Exception : REGISTRO SERIE <br>" + ex;
            ModalPopupExtender6.Show();

            log.Error("Ha ocurrido un error al momento en el registo de serie: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REGISTRO SERIE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesglose.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : REGISTRO SERIE "+ex;

                return;
            }
            else
            {

                lblMensajeDesglose.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }


        }
    }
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
            int linea = frame.GetFileLineNumber();

            

            log.Error("Ha ocurrido un error al momento de registrar la serie de los billetes: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REGISTRAR SERIE BILLETES", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REGISTRAR SERIE BILLETES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void btnImprimir_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        if (lblSecuenciaPago.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe la secuencia del pago.", "IMPRIMIR");
            return;
        }

        ImprimirComprobante(lblSecuenciaPago.Text, out sMensajeError, out sEtiqueta);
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
    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
    }

    protected void chkDebito_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            //Datos Conta
            string sCodigoProductoTN = "", sCodigoTransaccionTN = "", sCodigoConceptoTN = "";
            string sCodigoTransaccionOT = "", sCodigoConceptoOT = "", sCodigoProductoOT = "";
            string sCodigoProductoDT = "", sCodigoTransaccionDT = "", sCodigoConceptoDT = "";
            string outCuentaDeposito = "", outValorComision = "";          

            //mensaje de error
            string sMensajeError = "", sEtiqueta = "";

            //Info entidad
            string lblNombreEntidad = "", lblIdentificacionEntidad = "";


            if (chkDebito.Checked)
            {
                ejecutaConsultasEM.getDataContabilidadDebito(sCodigoIP, out sCodigoProductoTN, out sCodigoTransaccionTN, out sCodigoConceptoTN,
                            out sCodigoProductoOT, out sCodigoTransaccionOT, out sCodigoConceptoOT,
                            out sCodigoProductoDT, out sCodigoTransaccionDT, out sCodigoConceptoDT,
                            out outCuentaDeposito, out outValorComision,
                            out sMensajeError, out sEtiqueta, (objGeneral)Session["servidor"]);

                ejecutaConsultasEM.getInfoEntidad(sCodigoIP, out lblNombreEntidad, out lblIdentificacionEntidad, out sMensajeError, out sEtiqueta, (objGeneral)Session["servidor"]);
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }

                lblCodigoProductoTN.Text = sCodigoProductoTN;
                lblCodigoTransaccionTN.Text = sCodigoTransaccionTN;
                lblCodigoConceptoTN.Text = sCodigoConceptoTN;

                lblCodigoTransaccionOT.Text = sCodigoTransaccionOT;
                lblCodigoConceptoOT.Text = sCodigoConceptoOT;
                lblCodigoProductoOT.Text = sCodigoProductoOT;

                lblCodigoTransaccionDT.Text = sCodigoTransaccionDT;
                lblCodigoConceptoDT.Text = sCodigoConceptoDT;
                lblCodigoProductoDT.Text = sCodigoProductoDT;

                lblCuentaDeposito.Text = outCuentaDeposito;
                lblValorComisionAUX.Text = outValorComision;
                lblIdentificacionDeposito.Text = lblIdentificacionEntidad;

                lblValorComisionAUXValor.Text = outValorComision;

                TabPagoDebito.Enabled = true;
                TabPagoEfectivo.Enabled = false;
                btnRegBilletes.Enabled = false;
                btnGuardarPago.Enabled = true;
            }
            else
            {
                TabPagoDebito.Enabled = false;
                TabPagoEfectivo.Enabled = true;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();


            log.Error("Ha ocurrido un error al momento de realizar la consulta. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTA DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkEfectivo_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            //Datos para la conta
            string sCodigoProductoTN = "", sCodigoTransaccionTN = "", sCodigoConceptoTN = "";
            string sCodigoTransaccionOT = "", sCodigoConceptoOT = "";
            string sCodigoTransaccionSI = "", sCodigoConceptoSI = "";
            string outCuentaDeposito = "", outValorComision = "";

            //mensaje de error
            string sMensajeError = "", sEtiqueta = "";
            if (chkEfectivo.Checked)
            {
                ejecutaConsultasEM.getDataContabilidadEfectivo(sCodigoIP, out sCodigoProductoTN, out sCodigoTransaccionTN, out sCodigoConceptoTN,
                                  out sCodigoTransaccionOT, out sCodigoConceptoOT,
                                  out sCodigoTransaccionSI, out sCodigoConceptoSI,
                                  out outCuentaDeposito, out outValorComision,
                                  out sMensajeError, out sEtiqueta, (objGeneral)Session["servidor"]);
               
                lblCodigoProductoTN.Text = sCodigoProductoTN;
                lblCodigoTransaccionTN.Text = sCodigoTransaccionTN;
                lblCodigoConceptoTN.Text = sCodigoConceptoTN;

                lblCodigoTransaccionOT.Text = sCodigoTransaccionOT;
                lblCodigoConceptoOT.Text = sCodigoConceptoOT;
                lblCodigoProductoOT.Text = "";

                lblCodigoTransaccionDT.Text = "";
                lblCodigoConceptoDT.Text = "";
                lblCodigoProductoDT.Text = "";

                lblCodigoTransaccionOTSI.Text = sCodigoTransaccionSI;
                lblCodigoConceptoOTSI.Text = sCodigoConceptoSI;

                lblCuentaDeposito.Text = outCuentaDeposito;
                lblValorComisionAUXValor.Text = outValorComision;
                lblValorComisionAUX.Text = outValorComision;

                btnRegBilletes.Enabled = true;
                btnGuardarPago.Enabled = true;

                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }

                TabPagoDebito.Enabled = false;
                TabPagoEfectivo.Enabled = true;
            }
            else
            {
                TabPagoDebito.Enabled = true;
                TabPagoEfectivo.Enabled = false;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();


            log.Error("Ha ocurrido un error al momento de realizar la consulta. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTA DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ImprimirComprobante(string sSecuenciaPago, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError, sDescripcion, sCodigoRubro;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = ((new clsConsultaPagoServicios((objGeneral)Session["servidor"])).DatosImpresion(sSecuenciaPago, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : DATOS IMPRESIÓN";
                    sMensajeError = sPVError;
                    return;
                }
            }
            else
            {
                sEtiqueta = "MENSAJE_BD : DATOS IMPRESIÓN";
                sMensajeError = sPVError;
                return;
            }

            objUsario obj = (objUsario)Session["usuarios"];

            string s;
            List<string> L = new List<string>();

            s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);
            L.Add(s);

            s = ("                " + obj.SNomEmp.ToUpper());
            L.Add(s);

            s = ("            COMPROBANTE DE PAGO ");
            L.Add(s);
            s = ("                  ETAPA         ");
            L.Add(s);

            s = "CANAL\t\tVENTANILLAS";
            L.Add(s);

            s = "OFICINA\t\t" + obj.SNomAge.ToUpper();
            L.Add(s);

            s = "CAJERO\t\t" + ds.Tables[0].Rows[0]["nombre_usuario"].ToString().ToUpper();
            L.Add(s);

            s = "FECHA Y HORA\t" + ds.Tables[0].Rows[0]["fecha_registro"].ToString();
            L.Add(s);

            s = "*********************************************";
            L.Add(s);

            s = "SERVICIO\t\t" + ObtenerServicio(txtSeleccionTipo.Text);
            L.Add(s);

            s = "CODIGO\t\t" + txtReferencia.Text.ToUpper();
            L.Add(s);

            s = "NOMBRE\t\t" + ds.Tables[0].Rows[0]["nombre_propietario"].ToString();
            L.Add(s);

            s = "VALOR\t\t$" + ds.Tables[0].Rows[0]["total_rubros"].ToString().PadLeft(7);
            L.Add(s);

            s = "COMISIÓN\t\t$" + ds.Tables[0].Rows[0]["comision"].ToString().PadLeft(7);
            L.Add(s);

            s = "TOTAL A PAGAR\t$" + ds.Tables[0].Rows[0]["total_pagar"].ToString().PadLeft(7);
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

          


            log.Error("Ha ocurrido un error al momento de imprimir el comprobante: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa");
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

    private string ObtenerServicio(string tipo)
    {
        string tipoServicio = tipo.ToUpper();
        switch (tipoServicio)
        {
            case "TLF":
                return "TELEFONIA";
            case "AGP":
                return "AGUA POTABLE";
            case "INT":
                return "INTERNET";
            default:
                return "Opción no válida. Ingrese TLF, AGP o INT.";
        }
    }

    private void agregarTexto(List<string> L)
    {
        string sIP = Guid.NewGuid().ToString();
        string fic = @"c:\tmpo\ETAPA_" + sIP + ".txt";

        try
        {
            System.IO.File.Delete(fic);
        }
        catch { }

        string texto = "";

        System.IO.StreamWriter sw = new System.IO.StreamWriter(fic, true);
        for (int j = 0; j < 2; j++)
        {
            for (int i = 0; i < L.Count; i++)
            {
                texto = L[i];

                sw.WriteLine(texto);
            }
        }
        sw.Close();

        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val() + '&id=" + sIP + "');</script>", false);

    }
    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        string MsgError, CodeError;

        string valorDeuda = "";
        try
        {
            string sMsgError = "", sMappedRespCode = "", sRetCode = ""; 
            int impuestoIdentificador = 0;

            if (txtReferencia.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Ingresar referencia para la busqueda");
                return;
            }

            List<RespuestaConsulta> RespuestaDatos = (new clsConsultas((objGeneral)Session["servidor"])).consultaEntidades<List<RespuestaConsulta>>(maquinaIP, "10100",
                                                                    "1000", txtSeleccion.Text, txtReferencia.Text, impuestoIdentificador.ToString(), ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                    out sMsgError, out sMappedRespCode, out sRetCode);
            if (sRetCode.Equals("0"))
            {
                if (RespuestaDatos[0].deudaActual.Equals("0"))
                {
                    OKMessageBox1.ShowMessage("No existen deudas pendientes", "INFORMACION");
                }
                else
                {
                    Session["respuesta"] = RespuestaDatos;

                    lblNombreContribuyente.Text = RespuestaDatos[0].nombreRazonSocial;
                    lblIdentificacionContribuyente.Text = RespuestaDatos[0].clienteCRP;

                    DataTable dataSDTDATOS = new DataTable();

                    dataSDTDATOS.Columns.Add(new DataColumn("id", typeof(string)));
                    dataSDTDATOS.Columns.Add(new DataColumn("identificacion", typeof(string)));
                    dataSDTDATOS.Columns.Add(new DataColumn("razonsocial", typeof(string)));

                    DataTable dataIMPUESTOS = new DataTable();

                    dataIMPUESTOS.Columns.Add(new DataColumn("denominacion", typeof(string)));
                    dataIMPUESTOS.Columns.Add(new DataColumn("deudaId", typeof(string)));
                    dataIMPUESTOS.Columns.Add(new DataColumn("impuestoId", typeof(string)));
                    dataIMPUESTOS.Columns.Add(new DataColumn("valorAPagar", typeof(string)));
                    dataIMPUESTOS.Columns.Add(new DataColumn("deudaSD", typeof(string)));

                    DataRow dw = dataSDTDATOS.NewRow();

                    dw["id"] = RespuestaDatos[0].clienteCod;
                    dw["identificacion"] = RespuestaDatos[0].clienteCRP;
                    dw["razonsocial"] = RespuestaDatos[0].nombreRazonSocial;

                    dataSDTDATOS.Rows.Add(dw);

                    for (int i = 0; i < RespuestaDatos.Count; i++)
                    {
                        DataRow dwi = dataIMPUESTOS.NewRow();

                        valorDeuda = convertirTotales(RespuestaDatos[i].deudaActual);

                        dwi["deudaId"] = RespuestaDatos[i].idReferencia;
                        dwi["impuestoId"] = RespuestaDatos[i].identificacionDeuda;
                        dwi["denominacion"] = RespuestaDatos[i].servicioNombre;
                        dwi["valorAPagar"] = valorDeuda;
                        dwi["deudaSD"] = RespuestaDatos[i].deudaActual;

                        dataIMPUESTOS.Rows.Add(dwi);
                    }

                    grdSDTDATOS.DataSource = dataSDTDATOS;
                    grdSDTDATOS.DataBind();
                    grdSDTCABSERV.DataSource = dataIMPUESTOS;
                    grdSDTCABSERV.DataBind();
                    //generarDatos(lblIdentificacionContribuyente.Text, out MsgError, out CodeError);
                    txtTotalRubros.Text = Convert.ToDecimal(valorDeuda).ToString("#####0.00");
                   // txtTotalPagar.Text = Convert.ToDecimal(Convert.ToDecimal(txtTotalRubros.Text) + sValorComision).ToString();

                }

            }
            else
            {
                log.Error("Ha ocurrido un error al momento de realizar la consulta. Mensaje de Error: " + sMsgError + " Proyecto: Etapa");
                OKMessageBox1.ShowMessage(sMsgError, "INFORMACION");

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CONSULTA", sMsgError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                

            }
            btnConsultar.Enabled = false;
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

         

            log.Error("Ha ocurrido un error al momento de realizar la consulta. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void DatosProductos(out string sError)
    {
        string sPVError;

        sError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];



            DataSet dt = (new clsConsultaPagoServicios(objGen)).ProductosEntidad(sCodigoIP, out sPVError, out sError);
            if (sError.Length == 0)
            {
                ddlTipoImpuesto.DataValueField = "codigo_producto";
                ddlTipoImpuesto.DataTextField = "nombre_producto";
                ddlTipoImpuesto.DataSource = dt.Tables[0];
                ddlTipoImpuesto.DataBind();

                lblbusqueda.Text = dt.Tables[0].Rows[0]["ETIQUETA_PRODUCTO"].ToString();

                DataTable dtProductos = new DataTable();
                dtProductos = dt.Tables[0];

                Session["dtProductos"] = dtProductos;
                ddlTipoImpuesto_SelectedIndexChanged(null, null);
            }
            else
            {
               

                log.Error("Ha ocurrido un error al momento de seleccionar el tipo de busqueda. Mensaje de Error: " + sError + " Proyecto: Etapa.");
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR TIPOS SERVICIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR TIPOS SERVICIOS");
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
            int linea = frame.GetFileLineNumber();

          

            log.Error("Ha ocurrido un error al momento de seleccionar el tipo de busqueda. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa.");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR TIPOS SERVICIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR TIPOS SERVICIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void ddlTipoImpuesto_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DataTable dtProductos = (DataTable)Session["dtProductos"];
            for (int i = 0; i < dtProductos.Rows.Count; i++)
            {
                if (ddlTipoImpuesto.SelectedValue == dtProductos.Rows[i]["CODIGO_PRODUCTO"].ToString())
                {
                    lblbusqueda.Text = dtProductos.Rows[i]["ETIQUETA_PRODUCTO"].ToString();
                    txtSeleccion.Text = dtProductos.Rows[i]["ID_BUSQUEDA"].ToString();
                    txtSeleccionTipo.Text = dtProductos.Rows[i]["CODIGO_PRODUCTO"].ToString();                   
                }
            }

        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();


            log.Error("Ha ocurrido un error al momento de seleccionar el tipo de busqueda. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa.");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TIPO BUSQUEDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TIPO BUSQUEDA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    public string convertirTotales(string sTotal)
    {
        decimal sConvertir = 0;
        sConvertir = Convert.ToDecimal(sTotal) / 100;
        return sConvertir.ToString();
    }

    public void generarDatos(string idbeneficiado, out string sMensajeError, out string sEtiqueta)
    {
        DataSet ds, dsDatosRC;

        CargarDatos(idbeneficiado, out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            txtTelefonoEfectivo.Enabled = true;
            txtEmailEfectivo.Enabled = true;
            txtNombreSocioEfectivo.Enabled = true;
            txtApellidosEfectivo.Enabled = true;
            txtCelularEfectivo.Enabled = true;
            txtDireccionEfectivo.Enabled = true;

            ddlSocioEfectivo.SelectedValue = ds.Tables[0].Rows[0]["SOCIO"].ToString();

            txtCodigoSocioEfectivo.Text = ds.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();
            txtNombreSocioEfectivo.Text = ds.Tables[0].Rows[0]["NOMBRES"].ToString();
            txtApellidosEfectivo.Text = ds.Tables[0].Rows[0]["APELLIDOS"].ToString();
            txtTelefonoEfectivo.Text = ds.Tables[0].Rows[0]["TELEFONO"].ToString();
            txtCelularEfectivo.Text = ds.Tables[0].Rows[0]["CELULAR"].ToString();
            txtEmailEfectivo.Text = ds.Tables[0].Rows[0]["EMAIL"].ToString();
            txtDireccionEfectivo.Text = ds.Tables[0].Rows[0]["DIRECCION"].ToString();
            lblComisionCoop.Text = ds.Tables[0].Rows[0]["COOP"].ToString().ToString();
            log.Info("Comision Cooperativa: " + lblComisionCoop.Text);

            txtNombrePerRealTRX.Text = ds.Tables[0].Rows[0]["APELLIDOS"].ToString() + " " + ds.Tables[0].Rows[0]["NOMBRES"].ToString();
            txtIDPersonaRealiTRX.Text = ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();

            if (ds.Tables[0].Rows[0]["TELEFONO"].ToString().Trim().Length == 0)
                txtTelefonoEfectivo.Enabled = true;

            if (ds.Tables[0].Rows[0]["CELULAR"].ToString().Trim().Length == 0)
                txtCelularEfectivo.Enabled = true;

            if (ds.Tables[0].Rows[0]["EMAIL"].ToString().Trim().Length == 0)
                txtEmailEfectivo.Enabled = true;

            if (ds.Tables[0].Rows[0]["DIRECCION"].ToString().Trim().Length == 0)
                txtDireccionEfectivo.Enabled = true;

          // if (ds.Tables[0].Rows[0]["TIPO_IDENTIFICACION"].ToString().Trim().Length > 0 || ds.Tables[0].Rows[0]["TIPO_IDENTIFICACION"].ToString().Equals("-1"))
            if (!ds.Tables[0].Rows[0]["TIPO_IDENTIFICACION"].ToString().Equals("-1"))
                ddlTipoIdentificacion.SelectedValue = ds.Tables[0].Rows[0]["TIPO_IDENTIFICACION"].ToString();

            if (ddlSocioEfectivo.SelectedValue == "N")
            {
                CalcularIVA(out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                    return;
            }
            else
            {
                txtcedulaSocioEfectivo.Text = ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
                if (lblComisionCoop.Text == "1")
                {
                    lblValorComisionAUXValor.Text = "0.00";
                    txtValorComision.Text = "0.00";
                    //txtTotalPagar.Text = "0.00";
                    //txtTotalRubros.Text = "0.00";
                }
                else
                {
                    lblValorComisionAUXValor.Text = lblValorComisionAUX.Text;
                    txtValorComision.Text = lblValorComisionAUX.Text;
                    //txtTotalPagar.Text = "0.00";
                    //txtTotalRubros.Text = "0.00";
                }

            }
        }
    }
    private void CalcularIVA(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            decimal sIva = 0, sValorIVa = 0;

            sIva = Convert.ToDecimal(Convert.ToDecimal(ddlPorcentajeIVA.SelectedValue) / 100);

            sValorIVa = Convert.ToDecimal(Convert.ToDecimal(lblValorComisionAUX.Text) * sIva);

            lblValorComisionAUXValor.Text = Convert.ToDecimal(Convert.ToDecimal(lblValorComisionAUX.Text) + sValorIVa).ToString("#####0.00");
            txtValorComision.Text = lblValorComisionAUXValor.Text;
            //txtTotalPagar.Text = "0.00";
            //txtTotalRubros.Text = "0.00";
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

    private void CargarDatos(string sNumeroIdentificacion, out DataSet dsOUT, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        dsOUT = null;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsConsultaPagoServicios(objGen)).DatosConsulta(sNumeroIdentificacion, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                    dsOUT = ds;
                else
                {
                    sEtiqueta = "MENSAJE_BD : DATOS RUBROS";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS RUBROS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            sEtiqueta = "ERROR : DATOS RUBROS";
            sMensajeError = "INFORMAR AL SISTEMA.";

            log.Error("Ha ocurrido un error al momento de recuperar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa");
        }
    }
    protected void btnGuardarPago_Click(object sender, EventArgs e)
    {
        if (chkEfectivo.Checked)
            PagoEfectivo();
        else
            if (chkDebito.Checked)
            PagoDebitoCuenta();
        else
            OKMessageBox1.ShowMessage("Ocurrió un error, por favor informe a Sistemas", "ERROR");

    }
    public void PagoDebitoCuenta()
    {
        string sMensajeError, sEtiqueta;

        //Datos para realizar el pago

        string datosTransaRevePagoString, datosComisionString, datosNotaCreditoString, datosTransaccionString, dtSerieJson = "", sJsonPago;

        //Repuesta de pago
        string sActionCode, sMappedRespCode, sRespuesta, sSecuenciaPagoRespuesta, sRespuestaReverso, MsgErr, sRespCode, sMesajeCore;

        //Datos Conta
        //string lblCodigoProductoTN = "", lblCodigoTransaccionTN = "", lblCodigoConceptoTN = "";
        //string lblCodigoTransaccionOT = "", lblCodigoConceptoOT = "", lblCodigoProductoOT = "";
        //string lblCodigoProductoDT = "", lblCodigoTransaccionDT = "", lblCodigoConceptoDT = "";
        //string outCuentaDeposito = "", outValorComision = "", outidentifificacionEntidad = "";

        //Secuencia para macas
        string sSecuenciaPagoTransa;
        bool noPagar = false;

        //Datos de socio
        string sCodigoSucursal, sCodigoTipoID, sCodigoAgencia, sTipoError;

        RubrosAPagar sParametrosJSON = new RubrosAPagar();
        List<rubrosPagar> sParametrosRubros = new List<rubrosPagar>();

        
        //validaciones
        if (txtNoCuentaDebito.Text.Length == 0)
        {
            txtNoCuentaDebito.BorderColor = System.Drawing.Color.Red;
            OKMessageBox1.ShowMessage("Los datos del socio no estan completos. Complete la información.");
            return;
        }

        if (txtTotalRubros.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el valor total de rubros.");
            return;
        }

        if (Convert.ToDecimal(txtTotalRubros.Text) <= 0)
        {
            OKMessageBox1.ShowMessage("El valor total de rubros tiene que ser mayor a cero(0).");
            return;
        }

        if (txtValorComision.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el valor de la comisión.");
            return;
        }

        if (lblComisionCoop.Text == "")
        {
            if (Convert.ToDecimal(txtValorComision.Text) <= 0)
            {
                OKMessageBox1.ShowMessage("El valor de la comisión tiene que ser mayor a cero(0).");
                return;
            }
        }

        if (txtTotalPagar.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el valor total a pagar.");
            return;
        }

        if (lblValorComisionAUX.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe configurado el valor de la comisión.");
            return;
        }

        if (Convert.ToDecimal(txtSaldoDisponible.Text) < Convert.ToDecimal(txtTotalPagar.Text))
        {
            OKMessageBox1.ShowMessage("No se procede hacer el pago saldo insuficiente.", "SALDO INSUFICIENTE");

            return;
        }
        GenerarSecuenciaPago(out sSecuenciaPagoTransa, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0",
                                                        sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

        ejecutaConsultasEM.sSucursalSocio(txtCedulaDebito.Text, out sCodigoSucursal, out sCodigoTipoID, out sCodigoAgencia, out sEtiqueta,
                                            out sMensajeError, out sTipoError, (objGeneral)Session["servidor"]);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sTipoError);
            return;
        }

        rubrosEtapa(sParametrosRubros, "D", out noPagar);

        //if (ddlTipoImpuesto.SelectedValue == "CLV")
        //    rubrosClave(sParametrosRubros, out noPagar);
        //else
        //    rubrosCedula(sParametrosRubros, out noPagar);

        //ejecutaConsultasEM.getDataContabilidadDebito(sCodigoIP, out lblCodigoProductoTN, out lblCodigoTransaccionTN, out lblCodigoConceptoTN,
        //                    out lblCodigoProductoOT, out lblCodigoTransaccionOT, out lblCodigoConceptoOT,
        //                    out lblCodigoProductoDT, out lblCodigoTransaccionDT, out lblCodigoConceptoDT,
        //                    out outCuentaDeposito, out outValorComision, out outidentifificacionEntidad,
        //                    out sMensajeError, out sEtiqueta, (objGeneral)Session["servidor"]);

        sParametrosJSON.rubros = sParametrosRubros;
        sJsonPago = encriptarJson(sParametrosJSON);

        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            return;
        }

        DatosTransaRevePago datosTransaRevePago = new DatosTransaRevePago();
        datosTransaRevePago.sAccion = "GRABAR";
        datosTransaRevePago.sCodigoEmpresa = "1";
        datosTransaRevePago.sCodigoMoneda = "1";
        datosTransaRevePago.sCodigoTipoCliente = "1";
        datosTransaRevePago.sCodigoSucursal = sCodigoSucursal;
        datosTransaRevePago.sCodigoAgencia = sCodigoAgencia;
        datosTransaRevePago.sCodigoProductoTN = lblCodigoProductoTN.Text;
        datosTransaRevePago.sCodigoTransaccionTN = lblCodigoTransaccionTN.Text;
        datosTransaRevePago.sCodigoConceptoTN = lblCodigoConceptoTN.Text;
        datosTransaRevePago.sCuentaBancos = "";
        datosTransaRevePago.sNumeroCuenta = txtNoCuentaDebito.Text;
        datosTransaRevePago.sIdentificacion = txtCedulaDebito.Text;
        datosTransaRevePago.sNumeroComprobante = "";
        datosTransaRevePago.sValorEfectivo = txtTotalRubros.Text;
        datosTransaRevePago.sValorCheque = "0";
        datosTransaRevePago.sObservaciones = "Contribuyente: " + lblNombreContribuyente.Text + " ID: " + lblIdentificacionContribuyente.Text + " Secuencia Pago: " + sSecuenciaPagoTransa;
        datosTransaRevePago.sNombreMaquina = ((objUsario)Session["usuarios"]).SNombreMaquina;
        datosTransaRevePago.sCodigoUsuario = "3";
        datosTransaRevePago.sCedulaPersonaRealizaTransa = txtCedulaDebito.Text;
        datosTransaRevePago.sNombrePersonaRealizaTransa = txtClienteDebito.Text;
        datosTransaRevePago.sValorTransaCodDesglose = "";
        datosTransaRevePagoString = encriptarJson(datosTransaRevePago);

        // -- DatosComision
        DatosComision datosComision = new DatosComision();
        datosComision.sCodigoOTProductoOT = lblCodigoProductoOT.Text;
        datosComision.sCodigoOTTransaccionesOT = lblCodigoTransaccionOT.Text;
        datosComision.sCodigoConceptoOT = lblCodigoConceptoOT.Text;
        datosComision.sCuentaBancosOT = "N";
        datosComision.sNumeroComprobanteOT = "";
        datosComision.sValorEfectivoOT = lblValorComisionAUXValor.Text;
        datosComision.sValorChequeOT = "0";
        datosComision.sObservacionesOT = "Contribuyente: " + txtClienteDebito.Text + " ID: " + txtCedulaDebito.Text + " Secuencia Pago: " + sSecuenciaPagoTransa;
        datosComision.sCodigoSucursalDestinoOT = "0";
        datosComision.sCodTransaOTElimina = "0";
        datosComision.dtDineroOT = null;
        datosComision.sExclusivoComision = lblComisionCoop.Text;
        datosComisionString = encriptarJson(datosComision);

        // -- DatosNotaCredito
        DatosNotaCredito datosNotaCredito = new DatosNotaCredito();
        datosNotaCredito.sCodigoProductoNC = lblCodigoProductoDT.Text;
        datosNotaCredito.sCodigoTransaccionNC = lblCodigoTransaccionDT.Text;
        datosNotaCredito.sCodigoConceptoNC = lblCodigoConceptoDT.Text;
        datosNotaCredito.sNumeroCuentaNC = lblCuentaDeposito.Text; // |CUEN_NUMERO_CUENTA info cuentas
        datosNotaCredito.sIdentificacionEmpresaNC = lblIdentificacionDeposito.Text; // IDENTIFICACION
        datosNotaCredito.sObservacionesNC = "Contribuyente: " + txtClienteDebito.Text + " ID: " + txtCedulaDebito.Text + " Secuencia Pago: " + sSecuenciaPagoTransa;
        datosNotaCreditoString = encriptarJson(datosNotaCredito);

        // -- DatosTransaccion
        DatosTransaccion datosTransaccion = new DatosTransaccion();
        string sTipoID = "C";
        if (txtCedulaDebito.Text.Length == 13) sTipoID = "R";
        datosTransaccion.sTipoID = sTipoID; // C // R
        datosTransaccion.sIDContribuyente = txtCedulaDebito.Text;
        datosTransaccion.sNombreContribuyente = txtClienteDebito.Text;
        datosTransaccion.sEsSocio = "S";
        datosTransaccion.sCodigoSocio = lblCodigoSocioDebito.Text;
        datosTransaccion.sPorcentajeIVA = "";
        datosTransaccion.sTotalRubros = txtTotalRubros.Text;
        datosTransaccion.sTotalPagar = txtTotalPagar.Text; //Total rubro mas comision
        datosTransaccion.sPlataforma = "V";
        datosTransaccion.sTelefonoContribuyente = txtCeluDebito.Text;
        datosTransaccion.sEmailContribuyente = txtMailDebito.Text;
        datosTransaccion.dsRubros = "";
        datosTransaccion.sObservacionesAnula = "Contribuyente: " + txtClienteDebito.Text + " ID: " + txtCedulaDebito.Text + " Secuencia Pago: " + sSecuenciaPagoTransa;
        datosTransaccion.sSecuencia = "";
        datosTransaccion.sCodigoIP = sCodigoIP;
        datosTransaccion.sCanal = "2";
        datosTransaccion.sIDPropietario = lblIdentificacionContribuyente.Text;
        datosTransaccion.sNombrePropietario = lblNombreContribuyente.Text;
        datosTransaccion.sCodigoUsuarioDebito = ((objUsario)Session["usuarios"]).SCodigoUser;
        datosTransaccionString = encriptarJson(datosTransaccion);

        log.Info("**** PAGO DE DEBITO A SOCIO COMISION A TRANSACCIONAR: ***: " + txtValorComision.Text + ", ES/NO SOCIO: " + datosTransaccion.sEsSocio);

        new clsPagosReverso((objGeneral)Session["servidor"]).pagoDebitoCuenta("0", "10101", "3000",
                                                                          "2000", datosTransaRevePagoString, datosComisionString, datosTransaccionString, datosNotaCreditoString,
                                                                          sJsonPago, "", sSecuenciaPagoTransa, Convert.ToDouble(txtTotalPagar.Text), txtCedulaDebito.Text, txtReferencia.Text,
                                                                          out sActionCode, out sMappedRespCode, out sRespuesta, out sSecuenciaPagoRespuesta, out sRespuestaReverso,
                                                                          out MsgErr, out sRespCode, out sMesajeCore);
        if (sMappedRespCode != "")
        {
            if (sRespuestaReverso != "1")
            {
                if (sMesajeCore == "TRANSACCION OK")
                {
                    lblSecuenciaPago.Text = sSecuenciaPagoRespuesta;
                    btnGuardarPago.Enabled = false;
                    (new clsEnvioNotificaciones((objGeneral)Session["servidor"])).sendMailSMSServicios(sMesajeCore, sRespuestaReverso, "ETAPA EP", sSecuenciaPagoRespuesta, txtValorComision.Text, txtTotalRubros.Text, txtTotalPagar.Text,
                                                                            txtClienteDebito.Text, txtCedulaDebito.Text, lblCodigoSocioDebito.Text, sParametrosRubros, false);
                    SINOMessageBox1.ShowMessage("El Pago se realizo exitosamente. ¿Desea imprimir el comprobante?");
                }
                else
                {
                    log.Error("Ha ocurrido un error al momento de registrar el pago. " + sMesajeCore + " Proyecto: Etapa");
                    OKMessageBox1.ShowMessage("Ocurrió un error al hacer el pago por débito a la cuenta, INFORMAR AL SISTEMA", "ERROR DEL PAGO");
                }
            }
            else
            {
                if (sMesajeCore == "TRANSACCION OK")
                {
                    log.Info("Se produjo un error en ETAPA EP. Se realiza reverso automatico. Proyecto: Etapa");
                    OKMessageBox1.ShowMessage("Se produjo un error en ETAPA EP, intentelo más tarde.", "ERROR DEL PAGO");
                }
                else
                {
                    log.Error("Ha ocurrido un error al momento de registrar el pago. " + sMesajeCore + " Proyecto: Etapa");
                    OKMessageBox1.ShowMessage("Ocurrió un error al hacer el pago por débito a la cuenta, INFORMAR AL SISTEMA", "ERROR DEL PAGO");
                }
            }
        }
        else
        {
            log.Error("Ha ocurrido un error al momento de registrar el pago. MsgError vacio Proyecto: Etapa");
            OKMessageBox1.ShowMessage("Ocurrió un error al hacer el pago por débito a la cuenta, INFORMAR AL SISTEMA", "ERROR DEL PAGO");

        }
    }
    public void PagoEfectivo()
    {
        GridView GVChildDet;

        string sMensajeErrorFuncion, sEtiqueta, dtBJson = "", dtSerieJson = "", sJsonPago, sSecuenciaPagoTransa,
               sNumBilletes, sNumBilletes50, sTipoID = "",
               datosTransaRevePago, datosComision, datosTransaccion, datosReverso, sMappedRespCode, sRetCode,
               sRespuesta, sSecuenciaPagoRespuesta, sRespuestaReverso, comisionTrasa, comisionConcep, sMsgErr, sMensajeCore;

        decimal dvalordepositoaltadenominacion = 0, dvalordeposito50billete = 0, dvalordeposito100billete = 0;

        //Mejora para limitar el pago de comisión cuando no son socios.
        //Fecha de implementacion: 03 de septiembre del 2024
        if (ddlSocioEfectivo.SelectedValue.Equals("N"))
        {
            if (txtValorComision.Text.Equals("0.51") || txtValorComision.Text.Equals("0.27")) {
                log.Info("**** NO SOCIO COMISION A TRANSACCIONAR EFECTIVO: ***: "+ txtValorComision.Text);
                OKMessageBox1.ShowMessage("El valor de comisión "+txtValorComision.Text+" no coincide para el tipo de socio seleccionado. \n Refresque la página y vuelva a intertarlo.. ");
                return;
            }            
        }

            try
        {
            RubrosAPagar sParametrosJSON = new RubrosAPagar();
            List<rubrosPagar> sParametrosRubros = new List<rubrosPagar>();

            if (ddlTipoIdentificacion.SelectedValue != "CFI")
            {
                if (txtNombreSocioEfectivo.Text.Length == 0 || txtApellidosEfectivo.Text.Length == 0 || txtDireccionEfectivo.Text.Length == 0 || lblIdentificacionContribuyente.Text.Length == 0 ||
                    lblNombreContribuyente.Text.Length == 0 || ddlSocioEfectivo.SelectedValue == "0" || txtTelefonoEfectivo.Text.Length == 0 || txtEmailEfectivo.Text.Length == 0 ||
                    lblIdentificacionContribuyente.Text.Length == 0 || txtCelularEfectivo.Text.Length == 0 || txtcedulaSocioEfectivo.Text.Length == 0)
                {

                    if (txtcedulaSocioEfectivo.Text.Length == 0)
                        txtcedulaSocioEfectivo.BorderColor = System.Drawing.Color.Red;
                    else
                        txtcedulaSocioEfectivo.BorderColor = System.Drawing.Color.Gray;

                    if (txtNombreSocioEfectivo.Text.Length == 0)
                        txtNombreSocioEfectivo.BorderColor = System.Drawing.Color.Red;
                    else
                        txtNombreSocioEfectivo.BorderColor = System.Drawing.Color.Gray;

                    if (txtCelularEfectivo.Text.Length == 0)
                        txtCelularEfectivo.BorderColor = System.Drawing.Color.Red;
                    else
                        txtCelularEfectivo.BorderColor = System.Drawing.Color.Gray;

                    if (txtDireccionEfectivo.Text.Length == 0)
                        txtDireccionEfectivo.BorderColor = System.Drawing.Color.Red;
                    else
                        txtDireccionEfectivo.BorderColor = System.Drawing.Color.Gray;

                    if (txtApellidosEfectivo.Text.Length == 0)
                        txtApellidosEfectivo.BorderColor = System.Drawing.Color.Red;
                    else
                        txtApellidosEfectivo.BorderColor = System.Drawing.Color.Gray;

                    if (lblIdentificacionContribuyente.Text.Length == 0)
                        lblIdentificacionContribuyente.BorderColor = System.Drawing.Color.Red;
                    else
                        lblIdentificacionContribuyente.BorderColor = System.Drawing.Color.Gray;

                    if (lblNombreContribuyente.Text.Length == 0)
                        lblNombreContribuyente.BorderColor = System.Drawing.Color.Red;
                    else
                        lblNombreContribuyente.BorderColor = System.Drawing.Color.Gray;

                    if (txtTelefonoEfectivo.Text.Length == 0)
                        txtTelefonoEfectivo.BorderColor = System.Drawing.Color.Red;
                    else
                        txtTelefonoEfectivo.BorderColor = System.Drawing.Color.Gray;

                    if (txtEmailEfectivo.Text.Length == 0)
                        txtEmailEfectivo.BorderColor = System.Drawing.Color.Red;
                    else
                        txtEmailEfectivo.BorderColor = System.Drawing.Color.Gray;

                    if (lblIdentificacionContribuyente.Text.Length == 0)
                        lblIdentificacionContribuyente.BorderColor = System.Drawing.Color.Red;
                    else
                        lblIdentificacionContribuyente.BorderColor = System.Drawing.Color.Gray;

                    if (ddlSocioEfectivo.SelectedValue == "0")
                        ddlSocioEfectivo.BorderColor = System.Drawing.Color.Red;
                    else
                        ddlSocioEfectivo.BorderColor = System.Drawing.Color.Gray;

                    OKMessageBox1.ShowMessage("Los datos del contribuyente no estan completos. Verifique la información.");
                    return;
                }
                else
                {
                    txtNombreSocioEfectivo.BorderColor = System.Drawing.Color.Gray;
                    txtCelularEfectivo.BorderColor = System.Drawing.Color.Gray;
                    txtDireccionEfectivo.BorderColor = System.Drawing.Color.Gray;
                    txtApellidosEfectivo.BorderColor = System.Drawing.Color.Gray;
                    lblNombreContribuyente.BorderColor = System.Drawing.Color.Gray;
                    txtTelefonoEfectivo.BorderColor = System.Drawing.Color.Gray;
                    txtEmailEfectivo.BorderColor = System.Drawing.Color.Gray;
                    lblIdentificacionContribuyente.BorderColor = System.Drawing.Color.Gray;
                    ddlSocioEfectivo.BorderColor = System.Drawing.Color.Gray;
                }
            }

            if (txtNombrePerRealTRX.Text.Length <= 2 || txtIDPersonaRealiTRX.Text.Length == 0)
            {
                if (txtNombrePerRealTRX.Text.Length <= 2)
                    txtNombrePerRealTRX.BorderColor = System.Drawing.Color.Red;
                else
                    txtNombrePerRealTRX.BorderColor = System.Drawing.Color.Gray;

                if (txtIDPersonaRealiTRX.Text.Length == 0)
                    txtIDPersonaRealiTRX.BorderColor = System.Drawing.Color.Red;
                else
                    txtIDPersonaRealiTRX.BorderColor = System.Drawing.Color.Gray;

                OKMessageBox1.ShowMessage("Tiene que ingresar la información de la persona que realiza la transacción.");
                return;
            }
            else
            {
                txtNombrePerRealTRX.BorderColor = System.Drawing.Color.Gray;
                txtIDPersonaRealiTRX.BorderColor = System.Drawing.Color.Gray;
            }
            

            if (txtTotalRubros.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el valor total de rubros.");
                return;
            }

            if (Convert.ToDecimal(txtTotalRubros.Text) <= 0)
            {
                OKMessageBox1.ShowMessage("El valor total de rubros tiene que ser mayor a cero(0).");
                return;
            }

            if (txtValorComision.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el valor de la comisión.");
                return;
            }

            if (lblComisionCoop.Text == "")
            {
                if (Convert.ToDecimal(txtValorComision.Text) <= 0)
                {
                    OKMessageBox1.ShowMessage("El valor de la comisión tiene que ser mayor a cero(0).");
                    return;
                }
            }

            if (txtTotalPagar.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el valor total a pagar.");
                return;
            }

            if (txtValorRecibido.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el valor recibido.");
                return;
            }

            if (Convert.ToDecimal(txtTotalPagar.Text) != Convert.ToDecimal(txtValorRecibido.Text))
            {
                OKMessageBox1.ShowMessage("El Total a Pagar es diferente al Valor Recibido.");
                return;
            }

            if (lblValorComisionAUX.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe configurado el valor de la comisión.");
                return;
            }

            if (ddlSocioEfectivo.SelectedValue != "0")
            {
                if (ddlSocioEfectivo.SelectedValue == "S")
                {
                    comisionTrasa = lblCodigoTransaccionOTSI.Text;
                    comisionConcep = lblCodigoConceptoOTSI.Text;
                }
                else
                {
                    comisionTrasa = lblCodigoTransaccionOT.Text;
                    comisionConcep = lblCodigoConceptoOT.Text;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Por favor verificar si es socio de la cooperativa.");
                return;
            }

            if (lblCodigoTransaccionOT.Text.Length == 0 || lblCodigoConceptoOT.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existen las transacciones de la comisión. Por favor informar a sistemas.");
                return;
            }
        

            //-- DESGLOSE DE BILLETES
            List<dtB> dtB = new List<dtB>();

            for (int i = 0; i < grdBilletes.Rows.Count; i++)
            {
                string sCodigo = ((TextBox)grdBilletes.Rows[i].FindControl("txtCodigo")).Text;
                string sCantidad = ((TextBox)grdBilletes.Rows[i].FindControl("txtCantidad")).Text;
                if (sCantidad.Trim().Length != 0)
                    dtB.Add(new dtB()
                    {
                        codigo = sCodigo,
                        cantidad = sCantidad
                    });
            }
            if (dtB.Count != 0)
                dtBJson = encriptarJson(dtB);
            string dtBJson1 = new JavaScriptSerializer().Serialize(dtB);
            //----FIN DESGLOS DE BILLETES


            //----SERIE DE BILLETES

            List<dtSeries> dtSeries = new List<dtSeries>();

            sNumBilletes = ((TextBox)grdBilletes.Rows[0].FindControl("txtCantidad")).Text;

            for (int i = 0; i < grdSeries.Rows.Count; i++)
            {
                dtSeries.Add(new dtSeries()
                {
                    codigoDesglose = ((Label)grdSeries.Rows[i].FindControl("lblCodigoGRDSERIES")).Text,
                    serieBillete = ((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text,
                });
            }

            if (sNumBilletes.Length != 0)
            {
                if (Convert.ToDecimal(sNumBilletes) != 0 && dtSeries.Count == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Registrar la Serie de los Billetes de 100.");
                    return;
                }
            }

            sNumBilletes50 = ((TextBox)grdBilletes.Rows[1].FindControl("txtCantidad")).Text;

            for (int i = 0; i < grdSeries50.Rows.Count; i++)
            {
                dtSeries.Add(new dtSeries()
                {
                    codigoDesglose = ((Label)grdSeries50.Rows[i].FindControl("lblCodigoGRDSERIES50")).Text,
                    serieBillete = ((TextBox)grdSeries50.Rows[i].FindControl("txtSerieGRDSERIES50")).Text
                });
            }

            if (sNumBilletes50.Length != 0)
            {
                if (Convert.ToDecimal(sNumBilletes50) != 0 && dtSeries.Count == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Registrar la Serie de los Billetes de 50.");
                    return;
                }
            }

            if (lblValorDesgloseSeries.Text != "NEW")
            {
                dvalordeposito100billete = Convert.ToDecimal(lblValorDesgloseSeries.Text);
            }
            if (lblValorDesgloseSeries50.Text != "NEW")
            {
                dvalordeposito50billete = Convert.ToDecimal(lblValorDesgloseSeries50.Text);
            }
            dvalordepositoaltadenominacion = Convert.ToDecimal(dvalordeposito100billete) + Convert.ToDecimal(dvalordeposito50billete);

            bool noPagar = false;

            if (dtSeries.Count != 0)
                dtSerieJson = encriptarJson(dtSeries);
            //---FIN SERIES

           // ---VERIFICAMOS LOS RUBROS SELECCIONADOS PARA EL PAGO
           
            rubrosEtapa(sParametrosRubros, "E", out noPagar);

            if (noPagar)
            {
                OKMessageBox1.ShowMessage("Según la normativa vigente no se puede realizar el pago en efectivo de un " + "<br>" + "servicio básico cuando la deuda sea superior a $76.00." + "<br>" +
                                            "El pago se debe hacer por débito a la cuenta.", "INFORMACIÓN");
                return;
            }

            sParametrosJSON.rubros = sParametrosRubros;
            sJsonPago = encriptarJson(sParametrosJSON);
            //----FIN RUBROS
            sTipoID = "REF";

            if (sParametrosRubros.Count == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ningun rubro para el pago.");
                return;
            }

            GenerarSecuenciaPago(out sSecuenciaPagoTransa, out sMensajeErrorFuncion, out sEtiqueta);
            if (sMensajeErrorFuncion.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeErrorFuncion, sEtiqueta);
                return;
            }

            DatosTransaRevePago sdatosTransaRP = new DatosTransaRevePago();
            sdatosTransaRP.sAccion = "GRABAR";
            sdatosTransaRP.sCodigoEmpresa = ((objUsario)Session["usuarios"]).SCodigoEmp;
            sdatosTransaRP.sCodigoMoneda = "1";
            sdatosTransaRP.sCodigoTipoCliente = "1";
            sdatosTransaRP.sCodigoSucursal = ((objUsario)Session["usuarios"]).SCodSuc;
            sdatosTransaRP.sCodigoAgencia = ((objUsario)Session["usuarios"]).SCodAge;
            sdatosTransaRP.sCodigoProductoTN = lblCodigoProductoTN.Text;
            sdatosTransaRP.sCodigoTransaccionTN = lblCodigoTransaccionTN.Text;
            sdatosTransaRP.sCodigoConceptoTN = lblCodigoConceptoTN.Text;
            sdatosTransaRP.sCuentaBancos = "";
            sdatosTransaRP.sNumeroCuenta = lblCuentaDeposito.Text;
            sdatosTransaRP.sIdentificacion = "";
            sdatosTransaRP.sNumeroComprobante = "";
            sdatosTransaRP.sValorEfectivo = txtTotalRubros.Text;
            sdatosTransaRP.sValorCheque = "0";
            sdatosTransaRP.sObservaciones = "Contribuyente: " + lblNombreContribuyente.Text + " ID: " + lblIdentificacionContribuyente.Text + " Secuencia Pago: " + sSecuenciaPagoTransa;
            sdatosTransaRP.sNombreMaquina = ((objUsario)Session["usuarios"]).SNombreMaquina;
            sdatosTransaRP.sCodigoUsuario = ((objUsario)Session["usuarios"]).SCodigoUser;
            sdatosTransaRP.sCedulaPersonaRealizaTransa = txtIDPersonaRealiTRX.Text;
            sdatosTransaRP.sNombrePersonaRealizaTransa = txtNombrePerRealTRX.Text;
            sdatosTransaRP.sValorTransaCodDesglose = dvalordepositoaltadenominacion.ToString();
            datosTransaRevePago = encriptarJson(sdatosTransaRP);

            DatosComision sdatosComision = new DatosComision();
            sdatosComision.sCodigoOTTransaccionesOT = comisionTrasa;
            sdatosComision.sCodigoConceptoOT = comisionConcep;
            sdatosComision.sCuentaBancosOT = "N";
            sdatosComision.sNumeroComprobanteOT = "";
            sdatosComision.sValorEfectivoOT = lblValorComisionAUXValor.Text;
            sdatosComision.sValorChequeOT = "0";
            sdatosComision.sObservacionesOT = "Contribuyente: " + lblNombreContribuyente.Text + " ID: " + lblIdentificacionContribuyente.Text + " Secuencia Pago: " + sSecuenciaPagoTransa;
            sdatosComision.sCodigoSucursalDestinoOT = ((objUsario)Session["usuarios"]).SCodSuc;
            sdatosComision.sCodTransaOTElimina = "0";
            sdatosComision.dtDineroOT = null;
            sdatosComision.sExclusivoComision = lblComisionCoop.Text;
            datosComision = encriptarJson(sdatosComision);

            DatosTransaccion sdatosTransa = new DatosTransaccion();
            sdatosTransa.sTipoID = sTipoID;
            sdatosTransa.sIDContribuyente = txtcedulaSocioEfectivo.Text;
            if (ddlTipoIdentificacion.SelectedValue == "CFI")
                sdatosTransa.sNombreContribuyente = txtNombreSocioEfectivo.Text;
            else
                sdatosTransa.sNombreContribuyente = txtApellidosEfectivo.Text + " " + txtNombreSocioEfectivo.Text;
            sdatosTransa.sEsSocio = ddlSocioEfectivo.SelectedValue;
            sdatosTransa.sCodigoSocio = txtCodigoSocioEfectivo.Text.Length == 0 ? "0" : txtCodigoSocioEfectivo.Text;
            sdatosTransa.sPorcentajeIVA = ddlPorcentajeIVA.SelectedValue;
            sdatosTransa.sTotalRubros = txtTotalRubros.Text;
            sdatosTransa.sTotalPagar = txtTotalPagar.Text;
            sdatosTransa.sPlataforma = "V";
            sdatosTransa.sTelefonoContribuyente = txtTelefonoEfectivo.Text;
            sdatosTransa.sEmailContribuyente = txtEmailEfectivo.Text;
            sdatosTransa.dsRubros = "";
            sdatosTransa.sObservacionesAnula = "";
            sdatosTransa.sCodigoIP = sCodigoIP;
            sdatosTransa.sCanal = "2";
            sdatosTransa.sIDPropietario = lblIdentificacionContribuyente.Text;
            sdatosTransa.sNombrePropietario = lblNombreContribuyente.Text;
            datosTransaccion = encriptarJson(sdatosTransa);

            DatosReverso sdatosReverso = new DatosReverso();
            sdatosReverso.sCodigoUsuarioTransaccion = "0";
            sdatosReverso.sCodigoSucursalTransaccion = "0";
            sdatosReverso.sCodigoAgenciaTransaccion = "0";
            datosReverso = encriptarJson(sdatosReverso);

            log.Info("***** COMISION A TRANSACCIONAR EFECTIVO   ***********: " + txtValorComision.Text+", ES/NO SOCIO: "+ sdatosTransa.sEsSocio);
            
            new clsPagosReverso((objGeneral)Session["servidor"]).pagoEtapa(maquinaIP, "10101", "1000",
                                                                          "2000", datosTransaRevePago, datosComision, datosTransaccion, datosReverso, dtSerieJson, dtBJson,
                                                                          sJsonPago, "", sSecuenciaPagoTransa, Convert.ToDouble(txtTotalPagar.Text), ((objUsario)Session["usuarios"]).SCodigoUser, txtReferencia.Text,
                                                                          out sRetCode, out sMappedRespCode, out sRespuesta, out sSecuenciaPagoRespuesta, out sRespuestaReverso, out sMsgErr, out sMensajeCore);

            if (sMappedRespCode != "")
            {
                if (sRespuestaReverso != "1")
                {
                    if (sMensajeCore == "TRANSACCION OK")
                    {
                        lblSecuenciaPago.Text = sSecuenciaPagoRespuesta;
                        btnGuardarPago.Enabled = false;
                        SINOMessageBox1.ShowMessage("El Pago se realizo exitosamente. ¿Desea imprimir el comprobante?");
                    }
                    else
                    {
                        log.Error("Ha ocurrido un error al momento de registrar el pago. " + sMappedRespCode + " Proyecto: Etapa");
                        OKMessageBox1.ShowMessage("Ocurrio un error " + sMappedRespCode + " INFORMAR AL SISTEMA", "ERROR");
                    }
                }
                else
                {
                    if (sMensajeCore == "TRANSACCION OK")
                    {
                        log.Info("Se produjo un error en ETAPA. Se realiza reverso automatico. Proyecto: Etapa");
                        OKMessageBox1.ShowMessage("ETAPA informa: " + sMsgErr + " intentelo más tarde.", "ERROR");
                    }
                    else
                    {
                        log.Error("Ha ocurrido un error al momento de registrar el pago. " + sMappedRespCode + " Proyecto: Etapa");
                        OKMessageBox1.ShowMessage("Ocurrio un error, INFORMAR AL SISTEMA", "ERROR");
                    }
                }
            }
            else
            {
                log.Error("Ha ocurrido un error al momento de registrar el pago. MsgError vacio Proyecto: Etapa");
                OKMessageBox1.ShowMessage("Ocurrio un error, INFORMAR AL SISTEMA", "ERROR");
            }
            
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();



            log.Error("Ha ocurrido un error al momento de registrar el pago: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REGISTRA PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REGISTRA PAGO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void rubrosEtapa(List<rubrosPagar> sParametrosRubros, string tipo, out bool noPagar) 
    {
        GridView GVChildDet;
        noPagar = false;

        for (int i = 0; i < grdSDTCABSERV.Rows.Count; i++)
        {
            GVChildDet = ((GridView)grdSDTCABSERV.Rows[i].FindControl("grdSDTDETSERV"));
            if (tipo.Equals("E"))
            {
                for (int d = 0; d < grdDetRubros.Rows.Count; d++)
                {
                    Decimal valor = Convert.ToDecimal(((Label)grdSDTCABSERV.Rows[i].FindControl("lblTotalGRDCABSER")).Text);
                    if (((Label)GVChildDet.Rows[i].FindControl("lblIdRubroContGRDDETSERV")).Text.Equals(((Label)grdDetRubros.Rows[d].FindControl("lblIdRubroGRDRUBRO")).Text) &&
                        valor > 76)
                        noPagar = true;
                }
            }
            if (!noPagar)
            {
                sParametrosRubros.Add(new rubrosPagar()
                {
                    DeudaId = ((Label)grdSDTCABSERV.Rows[i].FindControl("lblDeudaIdGRDCABSER")).Text,
                    Valor = ((Label)grdSDTCABSERV.Rows[i].FindControl("lblTotalGRDCABSER")).Text,
                    SolicitudId = ((Label)GVChildDet.Rows[i].FindControl("lblTipoServGRDDETSERV")).Text,
                    iva = ((Label)GVChildDet.Rows[i].FindControl("lblIvaGRDDETSERV")).Text,
                    mora = ((Label)GVChildDet.Rows[i].FindControl("lblDeudasIntGRDDETSERV")).Text,
                    descuento = "0",
                    multas = "0",
                    fecha = ((Label)GVChildDet.Rows[i].FindControl("lblFecUltPagoGRDDETSERV")).Text,
                    descripcion = ((Label)grdSDTCABSERV.Rows[i].FindControl("lblDescripcionGRDCABSER")).Text,
                    impuestoID = ((Label)GVChildDet.Rows[i].FindControl("lblIdRubroContGRDDETSERV")).Text,
                    impuestoNom = ((Label)GVChildDet.Rows[i].FindControl("lblIdDeudaGRDDETSERV")).Text
                });
            }
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        string sError = "";
        ImgFotoFirma.Visible = true;

        if (txtNoCuentaDebito.Text.Trim().Length == 0)
        {
            txtNombreCuenta.Text = "";
            txtNorLibretaDebito.Text = "";
            txtClienteDebito.Text = "";
            txtCedulaDebito.Text = "";
            txtSaldoDisponible.Text = "";
            txtTotal.Text = "";
            txtMailDebito.Text = "";
            txtCedulaDebito.Text = "";
            Panel1.Style.Add("display", "none");
            Panel5.Style.Add("display", "none");
        }

        try
        {
            string sMensajeria, sPv_Error;
            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).Cargar_Cuenta_Socio("1", "1",
                                                                                    "1", ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                    txtNoCuentaDebito.Text, out sMensajeria, out sPv_Error, out sError);

            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: CARGAR CUENTAS SOCIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR CUENTAS SOCIOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            if (sMensajeria.Trim().Length > 0)
                OKMessageBox1.ShowMessage(sMensajeria);
            if (sPv_Error.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sPv_Error);
                // cmdNuevo_Click(null, null);
                return;
            }
            if (dt.Tables[0].Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : CUENTA NO ENCONTRADA");
                //cmdNuevo_Click(null, null);
                return;
            }
            txtNombreCuenta.Text = dt.Tables[0].Rows[0]["cuen_nombre"].ToString();
            txtNorLibretaDebito.Text = dt.Tables[0].Rows[0]["cuen_numero_libreta"].ToString();
            txtClienteDebito.Text = dt.Tables[0].Rows[0]["nombres_socio"].ToString();
            txtCedulaDebito.Text = dt.Tables[0].Rows[0]["mcli_numero_id"].ToString();
            txtSaldoDisponible.Text = dt.Tables[0].Rows[0]["cuen_saldo_disp"].ToString();
            txtTotal.Text = dt.Tables[0].Rows[0]["cuen_saldo_total"].ToString();
            lblCodigoSocioDebito.Text = dt.Tables[0].Rows[0]["codigo_socio"].ToString();
            txtCeluDebito.Text = dt.Tables[0].Rows[0]["numero_celular"].ToString();
            txtMailDebito.Text = dt.Tables[0].Rows[0]["email"].ToString();
            Panel1.Style.Add("display", "");
            Panel5.Style.Add("display", "");

            txtValorComision.Text = lblValorComisionAUXValor.Text;
            Decimal sValorComision = Convert.ToDecimal(lblValorComisionAUXValor.Text);
            txtTotalPagar.Text = Convert.ToDecimal(Convert.ToDecimal(txtTotalRubros.Text) + sValorComision).ToString();

            //  btnGrabar.Style.Add("display", "");
            DataSet dtFirma = (new clsConsultaPagoServicios((objGeneral)Session["servidor"])).DatosRegistroCivil(txtCedulaDebito.Text, out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    try
                    {
                        Byte[] bytes = ((byte[])(dtFirma.Tables[0].Rows[0]["FIRMA"]));
                        string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                        ImgFotoFirma.ImageUrl = "data:image/png;base64," + base64String;
                    }
                    catch (Exception ex)
                    {
                        OKMessageBox1.ShowMessage("No existe la foto de la firma...");
                    }
                }
                else
                    OKMessageBox1.ShowMessage("Ocurrio un error al obtener firma del socio");

            }
            else
            {
                OKMessageBox1.ShowMessage(sPv_Error, "ERROR");
            }
        }
        catch (Exception ee)
        {
            txtNombreCuenta.Text = "";
            txtNorLibretaDebito.Text = "";
            txtClienteDebito.Text = sError;
            txtCedulaDebito.Text = "";
            txtSaldoDisponible.Text = "";
            txtTotal.Text = "";
            Panel1.Style.Add("display", "none");
            Panel5.Style.Add("display", "none");

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR CUENTAS SOCIOS", "" + ee, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR CUENTAS SOCIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    public String encriptarJson(Object clase)
    {

        var sDatosTransaccion = new JavaScriptSerializer().Serialize(clase);
        var plainTextBytesTran = System.Text.Encoding.UTF8.GetBytes(sDatosTransaccion);
        string JsonDatosTransaccion = System.Convert.ToBase64String(plainTextBytesTran);

        return JsonDatosTransaccion;
    }
    private void GenerarSecuenciaPago(out string sSecuencia, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sSecuencia = "";
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsConsultaPagoServicios(objGen)).getSecuencialTransaRecaudacion(out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sSecuencia = ds.Tables[0].Rows[0]["SECUENCIA"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : SECUENCIA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : SECUENCIA";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            sEtiqueta = "Exception : SECUENCIA";
            sMensajeError = "Ha ocurrido un error al momento de generar la secuencia. " +
                            "INFORMAR AL SISTEMA: ";
            log.Error("Ha ocurrido un error al momento de generar la secuencia: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa");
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
                        txtNumeroBilletes100.Text = grdSeries.Rows.Count.ToString();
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
                                          ((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text.Trim()
                                           );

                        }
                        int rowNum = int.Parse(e.CommandArgument.ToString());
                        dtDetalle.Rows.RemoveAt(rowNum);
                        ViewState["serie"] = dtDetalle;
                        grdSeries.DataSource = dtDetalle;
                        grdSeries.DataBind();
                        txtNumeroBilletes100.Text = grdSeries.Rows.Count.ToString();
                        sSuma = 100 * Convert.ToInt16(txtNumeroBilletes100.Text);
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                        ModalPopupExtender6.Show();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

       

            log.Error("ELIMINAR DETALLE DENOMINACION: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa");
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
                        txtNumeroBilletes50.Text = grdSeries50.Rows.Count.ToString();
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
                        txtNumeroBilletes50.Text = grdSeries50.Rows.Count.ToString();
                        sSuma50 = 50 * Convert.ToInt16(txtNumeroBilletes50.Text);
                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);
                        ModalPopupExtender6.Show();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            

            log.Error("ELIMINAR DETALLE DENOMINACION: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR DETALLE DENOMINACION  $50.00", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
    protected void grdSDTCABSERV_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        DataSet ds = null;
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                GridView gv_Child = (GridView)e.Row.FindControl("grdSDTDETSERV");

                int j = e.Row.RowIndex;

                List<RespuestaConsulta> RespuestaDatos = (List<RespuestaConsulta>)Session["respuesta"];

                DataTable dataCuentasSDTDATOS = new DataTable();

                dataCuentasSDTDATOS.Columns.Add(new DataColumn("tipoServicio", typeof(string)));
                dataCuentasSDTDATOS.Columns.Add(new DataColumn("clienteCod", typeof(string)));
                dataCuentasSDTDATOS.Columns.Add(new DataColumn("fechaUltimoPago", typeof(string)));
                dataCuentasSDTDATOS.Columns.Add(new DataColumn("documentosPendientes", typeof(string)));
                dataCuentasSDTDATOS.Columns.Add(new DataColumn("deudaDocumentos", typeof(string)));
                dataCuentasSDTDATOS.Columns.Add(new DataColumn("deudaIntereses", typeof(string)));
                dataCuentasSDTDATOS.Columns.Add(new DataColumn("deudaCoactiva", typeof(string)));
                dataCuentasSDTDATOS.Columns.Add(new DataColumn("deudaActual", typeof(string)));
                dataCuentasSDTDATOS.Columns.Add(new DataColumn("ultLectura", typeof(string)));
                dataCuentasSDTDATOS.Columns.Add(new DataColumn("iva", typeof(string)));
                dataCuentasSDTDATOS.Columns.Add(new DataColumn("ice", typeof(string)));
                dataCuentasSDTDATOS.Columns.Add(new DataColumn("deudaId", typeof(string)));
                dataCuentasSDTDATOS.Columns.Add(new DataColumn("idRubro", typeof(string)));

                DataRow dwc = dataCuentasSDTDATOS.NewRow();

                dwc["tipoServicio"] = RespuestaDatos[j].tipoServicio;
                dwc["clienteCod"] = RespuestaDatos[j].clienteCod;
                dwc["fechaUltimoPago"] = RespuestaDatos[j].fechaUltimoPago;
                dwc["documentosPendientes"] = RespuestaDatos[j].documentosPendientes;
                dwc["deudaDocumentos"] = convertirTotales(RespuestaDatos[j].deudaDocumentos);
                dwc["deudaIntereses"] = convertirTotales(RespuestaDatos[j].deudaIntereses);
                dwc["deudaCoactiva"] = convertirTotales(RespuestaDatos[j].deudaCoactiva);
                dwc["deudaActual"] = convertirTotales(RespuestaDatos[j].deudaActual);
                dwc["ultLectura"] = RespuestaDatos[j].ultLectura;
                dwc["iva"] = convertirTotales(RespuestaDatos[j].iva);
                dwc["ice"] = RespuestaDatos[j].ice;
                dwc["deudaId"] = RespuestaDatos[j].idReferencia;
                dwc["idRubro"] = RespuestaDatos[j].codigoRubroConta;

                dataCuentasSDTDATOS.Rows.Add(dwc);
                gv_Child.DataSource = dataCuentasSDTDATOS;
                gv_Child.DataBind();
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();


                log.Error("Ha ocurrido un error al momento de realizar la consulta: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa");
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE");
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
    protected void grdRegistroPagos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sPVError, sError;

        if (e.CommandName == "verPago")
        {
            try
            {
                lblSecuenciaPago.Text = "";

                for (int i = 0; i < grdRegistroPagos.Rows.Count; i++)
                    grdRegistroPagos.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdRegistroPagos.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                lblSecuenciaPago.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblSecuenciaPagoGRDREGPAG")).Text;
                lblCodigoTRXComisionOT.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCodigoMovimientoOTGRDREGPAG")).Text;

                DataSet ds = ((new clsConsultaPagoServicios((objGeneral)Session["servidor"])).DatosImpresion(((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblSecuenciaPagoGRDREGPAG")).Text, out sPVError, out sError));
                if (sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        txtReferencia.Text = ds.Tables[0].Rows[0]["ID_PROPIETARIO"].ToString();
                        lblIdentificacionContribuyente.Text = ds.Tables[0].Rows[0]["ID_PROPIETARIO"].ToString();
                        lblNombreContribuyente.Text = ds.Tables[0].Rows[0]["NOMBRE_PROPIETARIO"].ToString();

                        txtTotalRubros.Text = ds.Tables[0].Rows[0]["total_rubros"].ToString();
                        txtValorComision.Text = ds.Tables[0].Rows[0]["comision"].ToString();
                        txtTotalPagar.Text = ds.Tables[0].Rows[0]["total_pagar"].ToString();
                        txtValorRecibido.Text = ds.Tables[0].Rows[0]["total_pagar"].ToString();

                        if (ds.Tables[0].Rows[0]["tipo_pago"].ToString().Equals("E"))
                        {
                            TabPagoDebito.Enabled = false;
                            TabPagoEfectivo.Enabled = true;


                            txtCodigoSocioEfectivo.Text = ds.Tables[0].Rows[0]["codigo_socio"].ToString();
                            ddlSocioEfectivo.SelectedValue = ds.Tables[0].Rows[0]["es_socio"].ToString();
                            ddlPorcentajeIVA.SelectedValue = ds.Tables[0].Rows[0]["porcentaje_iva"].ToString();
                            txtTelefonoEfectivo.Text = ds.Tables[0].Rows[0]["telefono"].ToString();
                            txtEmailEfectivo.Text = ds.Tables[0].Rows[0]["e_mail"].ToString();

                            txtNombreSocioEfectivo.Text = ds.Tables[0].Rows[0]["nombre_contribuyente"].ToString();
                            txtApellidosEfectivo.Text = ds.Tables[0].Rows[0]["nombre_contribuyente"].ToString();
                            txtcedulaSocioEfectivo.Text = ds.Tables[0].Rows[0]["id_contribuyente"].ToString();

                            txtIDPersonaRealiTRX.Text = ds.Tables[0].Rows[0]["cedula_realiza_transa"].ToString();
                            txtNombrePerRealTRX.Text = ds.Tables[0].Rows[0]["nombre_realiza_transa"].ToString();


                        }
                        if (ds.Tables[0].Rows[0]["tipo_pago"].ToString().Equals("D"))
                        {
                            TabPagoDebito.Enabled = true;
                            TabPagoEfectivo.Enabled = false;

                            txtNoCuentaDebito.Text = ds.Tables[0].Rows[0]["CUENTA_DEBITO"].ToString();
                            txtNombreCuenta.Text = ds.Tables[0].Rows[0]["nombre_contribuyente"].ToString();
                            txtCedulaDebito.Text = ds.Tables[0].Rows[0]["id_contribuyente"].ToString();
                            txtClienteDebito.Text = ds.Tables[0].Rows[0]["nombre_contribuyente"].ToString();
                            txtMailDebito.Text = ds.Tables[0].Rows[0]["e_mail"].ToString();
                            txtCeluDebito.Text = ds.Tables[0].Rows[0]["telefono"].ToString();
                        }

                        grdDetallePagos.DataSource = ds.Tables[1];
                        grdDetallePagos.DataBind();


                        btnConsultar.Visible = false;
                        btnGuardarPago.Visible = false;
                        btnRegBilletes.Visible = false;
                        grdSDTCABSERV.Visible = false;

                        grdDetallePagos.Visible = true;
                        btnImprimir.Visible = true;

                        TabContainer1.ActiveTabIndex = 0;
                    }
                    else
                    {
        
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DETALLE PAGO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DETALLE PAGO");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DETALLE PAGO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DETALLE PAGO");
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
                int linea = frame.GetFileLineNumber();

      

                log.Error("Ha ocurrido un error al momento de revisar el detalle: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa");
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE PAGO");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

           // lblMensajeDesgloseEfec.Text = "Exception : SALIR DESGLOSE <br>" + ex;

            log.Error("Ha ocurrido un error al momento en el desglose: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SALIR DESGLOSE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesgloseEfec.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : SALIR DESGLOSE "+ex;

                return;
            }
            else
            {

                lblMensajeDesgloseEfec.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }
    private void institucionesNormativa(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPVError, sError;

        DataTable dtrubros = new DataTable();

        dtrubros.Columns.Add("Id");
        dtrubros.Columns.Add("Descripcion");

        try
        {
            DataSet ds = (new clsConsultaPagoServicios((objGeneral)Session["servidor"])).rubrosAnulacion(out sPVError, out sError);
            if (sError.Length == 0 && sPVError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    Session["respuestaEntidades"] = ds;
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        DataRow row = dtrubros.NewRow();
                        row["Id"] = ds.Tables[0].Rows[i]["CODIGO_CONCEPTO"].ToString();
                        row["Descripcion"] = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString();
                        dtrubros.Rows.Add(row);
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeError = "No existe entidades parametrizadas";
                }

                grdDetRubros.DataSource = dtrubros;
                grdDetRubros.DataBind();
            }
            else
            {
                sEtiqueta = "MENSAJE BD : CREDENCIALES";
                sMensajeError = sPVError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: ConciliacionServicios.");

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
        }
    }
}