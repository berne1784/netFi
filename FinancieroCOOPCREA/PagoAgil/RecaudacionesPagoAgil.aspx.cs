using CapaDatosExtremeMediator;
using CapaDatosExtremeMediator.Modelos.Generales;
using CapaDatosExtremeMediator.Modelos.PagoAgil;
using CapaDatosObjetos;
using CapaDatosPagoServicios;
using CapaDeDatos;
using CapaDeValidacion;
using CapaWebService;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Script.Serialization;
using CapaDatosExtremeMediator.Modelos;
using Neodynamic.SDK.Web;
using System.Net;
using System.Text;

public partial class PagoAgil_RecaudacionesPagoAgil : System.Web.UI.Page
{
    string sPVError = ""; string sError = "";
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI, sPuntoRecaudacion, sDireccionSucursal, sMensajeErrorFuncion;
    string maquinaIP = ConfigurationManager.AppSettings["canalVentanilla"];
    const string CODIGO_OPCION = "PAGO_MENU";
    const string sCodigoIP = "105";
    clsValidacionConsultasEM ejecutaConsultasEM = new clsValidacionConsultasEM();
    List<rubrosPagar> sParametrosRubrosMasDeDos = new List<rubrosPagar>();
    CapaDatosExtremeMediator.Modelos.Generales.RubrosAPagar sParametrosJSONDetallesIESS = new RubrosAPagar();
    string codigoServicioIESS = ConfigurationManager.AppSettings["codServicioIESS"];
    string codigoServicioIESSEfectivo = ConfigurationManager.AppSettings["codServicioIESSEfectivo"];
    string tipoAmbiente = ConfigurationManager.AppSettings["ambientePagoAgil"];//Desarrollo ->0, Produccion->1
    Boolean[] arraySeleccionados = null;
    private Boolean divRegistroCivil = true;
    string opcionRegCivil = ConfigurationManager.AppSettings["codigoRegistroCivil"];
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            ServicePointManager.ServerCertificateValidationCallback += delegate (object sender1, System.Security.Cryptography.X509Certificates.X509Certificate certificate,
            System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
            {
                return true;
            };
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            preparaImpresionNeo();
            //preparaImpresionNeoLibreta();

            SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);


            if (!IsPostBack)
            {
                string sMensajeError, sEtiqueta, sAux;

                aperturaCaja(out sMensajeError, out sEtiqueta, out sAux);
                if (sAux == "0")
                {
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError + "<br>" + "Debe de  Aperturar la Caja para realizar el proceso", sEtiqueta);
                        return;
                    }
                }

                //cargarlistaServicios();

                TipoBusquedaIdentificacion(out sMensajeError, out sEtiqueta); //
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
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

                ObtienePuntoRecaudacionEfectivo(((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser, out sPuntoRecaudacion, out sDireccionSucursal, out sMensajeErrorFuncion, out sEtiqueta);
                if (sMensajeErrorFuncion.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorFuncion, sEtiqueta);
                    return;
                }
                else
                {
                    lblPuntoRecaudacionPA.Text = sPuntoRecaudacion;
                    lblDireccionRecaudacionPA.Text = sDireccionSucursal;
                }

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
                TabPagoDebito.Enabled = false;
                TabPagoEfectivo.Enabled = false;
                btnRegBilletes.Enabled = false;
                btnGuardarPago.Enabled = false;

                opcRegistroCivil.Visible = false;


            }
            //OKCartolaCabecera.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(ombCartolaCabecera_OkButtonPressed);
            OKCartolaCara2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(ombCartolaCara2_OkButtonPressed);

            SINOMessageBox3.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(ombCartolaCabecera_OkButtonPressed);
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: PAGO AGIL.");
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;
        string sCodigoSucursal, sCodigoTipoID, sCodigoAgencia, sTipoError, sTipoCuenta;

        try
        {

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

            //ejecutaConsultasEM.sTipoCuentaSocio(txtCedulaDebito.Text, out sCodigoSucursal, out sCodigoTipoID, out sCodigoAgencia, out sEtiqueta,
            //                                        out sMensajeError, out sTipoError, (objGeneral)Session["servidor"], out sTipoCuenta);
            if (lblTipoCuenta.Text.Equals("T"))
            {
                //OKCartolaCabecera.ShowMessage("El Pago se realizo exitosamente. ¿Desea imprimir el comprobante y actualizar la libreta?");
                SINOMessageBox3.ShowMessage("El Pago se realizo exitosamente. ¿Desea actualizar la libreta?");
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de imprimir  la cartola. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Agil.");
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
            string txtFilePath = @"c:\tmpo\PagoAgil_" + sIP + ".txt";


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
    /*
    private void preparaImpresionNeoLibreta()
    {

        if (WebClientPrint.ProcessPrintJob(Request))
        {

            //agregarTexto();

            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);

            //full path of the txt file to be printed



            string sIP = Request["id"]; //  Request.UserHostAddress;
            string txtFilePath = @"c:\tmpo\trn_" + sIP + ".txt";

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
    */
    /*
    void cargarlistaServicios()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        DataSet dtServicio = new clsConsultasPagoAgil(objGen).listadoPagoServicios(out sPVError, out sError);
        if (sPVError.Length == 0 && sError.Length == 0)
        {
            ddlServEmp.DataValueField = "CODIGO_SERVICIO_PAGO_AGIL";
            ddlServEmp.DataTextField = "SERVICIO_NOMBRE";
            ddlServEmp.DataSource = dtServicio.Tables[0];
            ddlServEmp.DataBind();
            //ddlServEmp_SelectedIndexChanged(null, null);
        }
        else
        {
            OKMessageBox1.ShowMessage("Ocurrió un error, por favor inténtelo más tarde", "INFORMACIÓN");
            log.Error("Ocurrio un error al listar servicios de facilito " + sPVError + " " + sError);
        }
    }
    */
    void cargarlistaServicios(string canal, string ambiente)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        DataSet dtServicio = new clsConsultasPagoAgil(objGen).listadoPagoServicios(canal, ambiente, out sPVError, out sError);
        if (sPVError.Length == 0 && sError.Length == 0)
        {
            if (dtServicio.Tables[0].Rows.Count > 0)
            {
                ddlServEmp.DataValueField = "CODIGO_SERVICIO_PAGO_AGIL";
                ddlServEmp.DataTextField = "SERVICIO_NOMBRE";
                ddlServEmp.DataSource = dtServicio.Tables[0];
                ddlServEmp.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage("No existe servicios para la FORMA DE PAGO seleccionado", "INFORMACIÓN");
                log.Error("Ocurrio un error al listar servicios de facilito " + sPVError + " " + sError);
                return;
            }

        }
        else
        {
            OKMessageBox1.ShowMessage("Ocurrió un error, por favor inténtelo más tarde", "INFORMACIÓN");
            log.Error("Ocurrio un error al listar servicios de facilito " + sPVError + " " + sError);
        }
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        try
        {
            string sMsgError = "", sMappedRespCode = "", sRetCode = "", jsonExtreme = "", datosTerminalPA;



            if (txtReferencia.Text.Length == 0)
            {

                OKMessageBox1.ShowMessage("Ingresar referencia para la busqueda");
                return;
            }

            DatosTerminal sdatoTerminal = new DatosTerminal();
            sdatoTerminal.sDireccionIp = ((objUsario)Session["usuarios"]).SNombreMaquina;// Request.UserHostAddress;
            sdatoTerminal.sPuntoRecaudacion = lblPuntoRecaudacionPA.Text;
            sdatoTerminal.sLogonUsuario = ((objUsario)Session["usuarios"]).SCodigoUser;
            sdatoTerminal.sDireccionAgencia = lblDireccionRecaudacionPA.Text;
            sdatoTerminal.sServicioCatalogo = ddlServicioRC.SelectedValue;
            sdatoTerminal.sDireccionCliente = txtDireccionRC.Text;
            sdatoTerminal.sEmailCliente = txtEmailRC.Text;
            sdatoTerminal.sTelefonoCliente = txtTelefonfoRC.Text;
            datosTerminalPA = encriptarJson(sdatoTerminal);


            RespuestaConsultaServicios RespuestaDatos = (new clsConsultas((objGeneral)Session["servidor"])).consultaExtremeJsonHttps<RespuestaConsultaServicios>(maquinaIP, "10500",
                                                                     "1000", ddlServEmp.SelectedValue.ToString(), txtReferencia.Text, datosTerminalPA, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                     out jsonExtreme, out sMsgError, out sMappedRespCode, out sRetCode);
            if (sRetCode.Equals("0"))
            {
                DataTable dataSDTDATOS = new DataTable();
                dataSDTDATOS.Columns.Add(new DataColumn("id", typeof(string)));
                dataSDTDATOS.Columns.Add(new DataColumn("identificacion", typeof(string)));
                dataSDTDATOS.Columns.Add(new DataColumn("razonsocial", typeof(string)));

                DataRow dw = dataSDTDATOS.NewRow();

                dw["id"] = RespuestaDatos.Identificacion;
                dw["identificacion"] = RespuestaDatos.Identificacion;
                dw["razonsocial"] = RespuestaDatos.Propietario;

                dataSDTDATOS.Rows.Add(dw);

                grdSDTDATOS.DataSource = dataSDTDATOS;
                grdSDTDATOS.DataBind();

                lblNombreContribuyente.Text = RespuestaDatos.Propietario;
                lblIdentificacionContribuyente.Text = RespuestaDatos.Identificacion;

                ConsultaXML xml = JsonConvert.DeserializeObject<ConsultaXML>(jsonExtreme);

                Session["respuesta"] = xml.consulta_xml;

                if (ddlServEmp.SelectedValue.ToString().Equals(codigoServicioIESS) || ddlServEmp.SelectedValue.ToString().Equals(codigoServicioIESSEfectivo)) //IESS
                {
                    RespuestaDetalleIESS lstDetalleIess = JsonConvert.DeserializeObject<RespuestaDetalleIESS>(jsonExtreme);
                    if (lstDetalleIess != null)
                    {
                        DataTable dataSDTDATOSIESS = new DataTable();
                        dataSDTDATOSIESS.Columns.Add(new DataColumn("Secuencia", typeof(string)));
                        dataSDTDATOSIESS.Columns.Add(new DataColumn("Documento", typeof(string)));
                        dataSDTDATOSIESS.Columns.Add(new DataColumn("Tipo", typeof(string)));
                        dataSDTDATOSIESS.Columns.Add(new DataColumn("Periodo", typeof(string)));
                        dataSDTDATOSIESS.Columns.Add(new DataColumn("Valor", typeof(string)));
                        dataSDTDATOSIESS.Columns.Add(new DataColumn("Check", typeof(string)));

                        foreach (DetalleIESS detiess in lstDetalleIess.detalleiess)
                        {


                            DataRow dwiess = dataSDTDATOSIESS.NewRow();

                            dwiess["Secuencia"] = detiess.numero_comprobante;
                            dwiess["Documento"] = detiess.prioridad_comprobante;
                            dwiess["Tipo"] = detiess.tipo_comprobante;
                            dwiess["Periodo"] = detiess.periodo_comprobante;
                            dwiess["Valor"] = detiess.monto_comprobante;
                            dwiess["Check"] = "";

                            dataSDTDATOSIESS.Rows.Add(dwiess);


                        }
                        grdSDTDATOSIESS.DataSource = dataSDTDATOSIESS;
                        grdSDTDATOSIESS.DataBind();
                    }
                    else
                    {

                    }

                    //txtTotalRubros.Text = RespuestaDatos.Valor;
                    txtValorComision.Text = RespuestaDatos.Comision;
                    txtTotalPagar.Text = Convert.ToDecimal(Convert.ToDecimal(txtTotalRubros.Text) + Convert.ToDecimal(txtValorComision.Text)).ToString();

                }
                else
                {
                    if (RespuestaDatos.Valor.Equals("0"))
                    {
                        OKMessageBox1.ShowMessage("No existen deudas pendientes", "INFORMACION");
                    }
                    else
                    {
                        List<RespuestaConsultaServicios> list = new List<RespuestaConsultaServicios>();
                        list.Add(RespuestaDatos);
                        //  list.Add(test2);

                        grdServicios.DataSource = list;
                        grdServicios.DataBind();

                        clsUtils.RemoveEmptyColumns(grdServicios);

                        //grdServicios.Columns.RemoveAt(19);

                        lblAutorizacion.Text = RespuestaDatos.Autorizacion_SRI;

                        //grdServicios.Rows[1].Visible = false;

                        //int columnas = grdServicios.Columns.Count;

                        //Recorremos las filas

                        RespuestaDetalle detalle = JsonConvert.DeserializeObject<RespuestaDetalle>(jsonExtreme);

                        List<DetalleConsultaAgil> listdetalle = new List<DetalleConsultaAgil>();
                        listdetalle.Add(detalle.detalle);

                        int existe = listdetalle.Count;

                        if (detalle.detalle != null)
                        {

                            grdDetalle.DataSource = listdetalle;
                            grdDetalle.DataBind();

                            clsUtils.RemoveEmptyColumns(grdDetalle);

                            lblIva.Text = detalle.detalle.Iva;

                        }
                        else
                        {
                            pnlServicios.Visible = false;
                            lblServicio.Visible = false;
                        }
                        /*
                        DataTable dataSDTDATOS = new DataTable();
                        dataSDTDATOS.Columns.Add(new DataColumn("id", typeof(string)));
                        dataSDTDATOS.Columns.Add(new DataColumn("identificacion", typeof(string)));
                        dataSDTDATOS.Columns.Add(new DataColumn("razonsocial", typeof(string)));

                        DataRow dw = dataSDTDATOS.NewRow();

                        dw["id"] = RespuestaDatos.Identificacion;
                        dw["identificacion"] = RespuestaDatos.Identificacion;
                        dw["razonsocial"] = RespuestaDatos.Propietario;

                        dataSDTDATOS.Rows.Add(dw);

                        grdSDTDATOS.DataSource = dataSDTDATOS;
                        grdSDTDATOS.DataBind();

                        lblNombreContribuyente.Text = RespuestaDatos.Propietario;
                        lblIdentificacionContribuyente.Text = RespuestaDatos.Identificacion;

                        ConsultaXML xml = JsonConvert.DeserializeObject<ConsultaXML>(jsonExtreme);

                        Session["respuesta"] = xml.consulta_xml;
                        */
                        txtTotalRubros.Text = RespuestaDatos.Valor;
                        txtValorComision.Text = RespuestaDatos.Comision;
                        txtTotalPagar.Text = Convert.ToDecimal(Convert.ToDecimal(txtTotalRubros.Text) + Convert.ToDecimal(txtValorComision.Text)).ToString();
                    }
                }

            }
            else
            {
                OKMessageBox1.ShowMessage("HUBO UN ERROR AL CONSULTAR LA DEUDA,INFORMAR A SISTEMAS: </BR> Codigo: "+ sMsgError+" Mensaje: "+RespuestaDatos.mensaje_respuesta, "INFORMACIÓN");
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();



            log.Error("Ha ocurrido un error al momento de realizar la consulta. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: PAGO AGIL");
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

    protected void ddlServEmp_SelectedIndexChanged(object sender, EventArgs e)
    {
        limpiarComponentes();
        var seleccionRegistroCivil = ddlServEmp.SelectedValue;
        string[] arrayOpcion = opcionRegCivil.Split(',');
        if (seleccionRegistroCivil.Equals(arrayOpcion[0]) || seleccionRegistroCivil.Equals(arrayOpcion[1]))
        {
            opcRegistroCivil.Visible = true;
            getServicioRegistroCivil(seleccionRegistroCivil);
        }
        else 
        {
            opcRegistroCivil.Visible = false;
        }
        

        //DataTable dtCategoria = (DataTable)Session["dtServicio"];

        /*
         var sIdProvincia = ddlProvincia.SelectedValue;

        string sMensajeError, sEtiqueta;
        DataTable respuesta = getCiudad(sIdProvincia, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            return;
        }
        else
        {
            ddlCiudad.DataSource = respuesta;
            ddlCiudad.DataValueField = "Id";
            ddlCiudad.DataTextField = "Descripcion";
            ddlCiudad.DataBind();
        }
         */
    }

    protected void chkEfectivo_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            ddlServEmp.Items.Clear();

            limpiarComponentes();
           
            
            //Consulta de servicios por canales presenciales. 
            cargarlistaServicios("E", tipoAmbiente);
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

                lblCuentaDeposito.Text = outCuentaDeposito;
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


            log.Error("Ha ocurrido un error al momento de realizar la consulta. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: PAGO AGIL");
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

    protected void chkDebito_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            limpiarComponentes();

            cargarlistaServicios("D",tipoAmbiente);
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
                lblIdentificacionDeposito.Text = lblIdentificacionEntidad;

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


            log.Error("Ha ocurrido un error al momento de realizar la consulta. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: PAGO AGIL");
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
            //CalcularIVA(out sMensajeError, out sEtiqueta);
            //if (sMensajeError.Length != 0)
            //    return;
            //sValorComision = Convert.ToDecimal(lblValorComisionAUXValor.Text);

            //txtTotalPagar.Text = Convert.ToDecimal(Convert.ToDecimal(txtTotalRubros.Text) + Convert.ToDecimal(sValorComision)).ToString();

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
            //txtTotalPagar.Text = "0.00";
            //txtValorComision.Text = "0.00";
        }

        txtApellidosEfectivo.Text = null;
        txtTelefonoEfectivo.Text = null;
        txtCelularEfectivo.Text = null;
        txtEmailEfectivo.Text = null;
        txtDireccionEfectivo.Text = null;
        txtNombrePerRealTRX.Text = null;
        txtIDPersonaRealiTRX.Text = null;

    }

    private void TipoBusquedaIdentificacion(out string sMensajeError, out string sEtiqueta)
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

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: PAGO AGIL.");

            sEtiqueta = "Exception : TIPO BUSQUEDA";
            sMensajeError = "Ha ocurrido un error al momento de obtener los datos." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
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

        if (ddlTipoIdentificacion.SelectedValue == "PAS")
        {
            generarDatos(txtcedulaSocioEfectivo.Text, out MsgError, out CodeError);
            return;
        }

        if (txtcedulaSocioEfectivo.Text.Length == 10 && !ddlTipoIdentificacion.SelectedItem.ToString().ToUpper().Equals("CEDULA"))
        {
            OKMessageBox1.ShowMessage("#Cedula no válido, según tipo de identificación seleccionada", "DATOS INCORRECTOS");
            return;
        }
        else if (txtcedulaSocioEfectivo.Text.Length == 13 && !ddlTipoIdentificacion.SelectedItem.ToString().ToUpper().Equals("RUC"))
        {
            OKMessageBox1.ShowMessage("#RUC no válido, según tipo de identificación seleccionada", "DATOS INCORRECTOS");
            return;
        }
        else
        {
            ValidaCedulaRUC(txtcedulaSocioEfectivo.Text, out ErrorCed);
            if (ErrorCed.Length == 0)
            {
                generarDatos(txtcedulaSocioEfectivo.Text, out MsgError, out CodeError);
                return;
            }
            else
            {
                txtNombreSocioEfectivo.Text = null;
                txtApellidosEfectivo.Text = null;
                txtCodigoSocioEfectivo.Text = null;
                ddlSocioEfectivo.SelectedValue = "0";
                txtTelefonoEfectivo.Text = null;
                txtCelularEfectivo.Text = null;
                txtEmailEfectivo.Text = null;
                txtDireccionEfectivo.Text = null;
                txtcedulaSocioEfectivo.Text = null;
                OKMessageBox1.ShowMessage("Cedula/RUC no válido", "DATOS INCORRECTOS");
                return;
            }
        }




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
            //lblComisionCoop.Text = ds.Tables[0].Rows[0]["COOP"].ToString().ToString();
            //log.Info("Comision Cooperativa: " + lblComisionCoop.Text);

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
            //if (!ds.Tables[0].Rows[0]["TIPO_IDENTIFICACION"].ToString().Equals("-1"))
            //    ddlTipoIdentificacion.SelectedValue = ds.Tables[0].Rows[0]["TIPO_IDENTIFICACION"].ToString();

            //if (ddlSocioEfectivo.SelectedValue == "N")
            //{
            //    CalcularIVA(out sMensajeError, out sEtiqueta);
            //    if (sMensajeError.Length != 0)
            //        return;
            //}
            //else
            //{
                //txtcedulaSocioEfectivo.Text = ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
                //if (lblComisionCoop.Text == "1")
                //{
                //    lblValorComisionAUXValor.Text = "0.00";
                //    txtValorComision.Text = "0.00";
                //    //txtTotalPagar.Text = "0.00";
                //    //txtTotalRubros.Text = "0.00";
                //}
                //else
                //{
                //    lblValorComisionAUXValor.Text = lblValorComisionAUX.Text;
                //    txtValorComision.Text = lblValorComisionAUX.Text;
                //    //txtTotalPagar.Text = "0.00";
                //    //txtTotalRubros.Text = "0.00";
                //}

          //  }

        }
    }

    protected void btNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("RecaudacionesPagoAgil.aspx");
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

            log.Error("Ha ocurrido un error al momento de recuperar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: PAGO AGIL");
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

            log.Error("Ha ocurrido un error al momento en el desglose: " + ex.Message + "Número Línea: " + linea + " Proyecto: PAGO AGIL");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SALIR DESGLOSE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesgloseEfec.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : SALIR DESGLOSE " + ex;

                return;
            }
            else
            {

                lblMensajeDesgloseEfec.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            // lblMensajeDesglose.Text = "Exception : GENERAR REGISTROS BILLETES $100.00 <br>";

            log.Error("Ha ocurrido un error al momento de registrar $100.00: " + ex.Message + "Número Línea: " + linea + " Proyecto: PAGO AGIL");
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



            log.Error("ELIMINAR DETALLE DENOMINACION: " + ex.Message + "Número Línea: " + linea + " Proyecto: PAGO AGIL");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            // lblMensajeDesglose.Text = "Exception : GENERAR REGISTROS BILLETES 50 <br>";

            log.Error("Ha ocurrido un error al momento de registrar $50.00: " + ex.Message + "Número Línea: " + linea + " Proyecto: PAGO AGIL");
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



            log.Error("ELIMINAR DETALLE DENOMINACION: " + ex.Message + "Número Línea: " + linea + " Proyecto: PAGO AGIL");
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

            log.Error("Ha ocurrido un error al momento en el registo de serie: " + ex.Message + "Número Línea: " + linea + " Proyecto: PAGO AGIL");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REGISTRO SERIE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesglose.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : REGISTRO SERIE " + ex;

                return;
            }
            else
            {

                lblMensajeDesglose.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }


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

            log.Error("Ha ocurrido un error al momento de recuperar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: PAGO AGIL");
        }
    }

    protected void CargarDatos_Click(object sender, EventArgs e)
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

            //txtValorComision.Text = lblValorComisionAUXValor.Text;
            //Decimal sValorComision = Convert.ToDecimal(lblValorComisionAUXValor.Text);
            //txtTotalPagar.Text = Convert.ToDecimal(Convert.ToDecimal(txtTotalRubros.Text) + sValorComision).ToString();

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



            log.Error("Ha ocurrido un error al momento de registrar la serie de los billetes: " + ex.Message + "Número Línea: " + linea + " Proyecto: PAGO AGIL");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REGISTRAR SERIE BILLETES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

        //ImprimirComprobante(lblSecuenciaPago.Text, out sMensajeError, out sEtiqueta);
        //if (sMensajeError.Length != 0)
        //{
        //    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
        //    if (sMensajeErrorAUDI.Length == 0)
        //    {
        //        OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
        //        return;
        //    }
        //    else
        //    {
        //        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
        //        return;
        //    }
        //}
    }

    public String encriptarJson(Object clase)
    {

        var sDatosTransaccion = new JavaScriptSerializer().Serialize(clase);
        var plainTextBytesTran = System.Text.Encoding.UTF8.GetBytes(sDatosTransaccion);
        string JsonDatosTransaccion = System.Convert.ToBase64String(plainTextBytesTran);

        return JsonDatosTransaccion;
    }
    public void PagoDebitoCuenta()
    {
        string sMensajeError, sEtiqueta;

        //Datos para realizar el pago

        string datosTransaRevePagoString, datosComisionString, datosNotaCreditoString, datosTransaccionString, dtSerieJson = "", sJsonPago;

        //Repuesta de pago
        string sActionCode, sMappedRespCode, sRespuesta, sSecuenciaPagoRespuesta, sRespuestaReverso, MsgErr, sRespCode, sMesajeCore;

        //Secuencia para macas
        string sSecuenciaPagoTransa;
        bool noPagar = false;

        //Datos de socio
        string sCodigoSucursal, sCodigoTipoID, sCodigoAgencia, sTipoError, sTipoCuenta;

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

        if (txtTotalPagar.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el valor total a pagar.");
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

        //ejecutaConsultasEM.sSucursalSocio(txtCedulaDebito.Text, out sCodigoSucursal, out sCodigoTipoID, out sCodigoAgencia, out sEtiqueta,
        //                                    out sMensajeError, out sTipoError, (objGeneral)Session["servidor"]);

        ejecutaConsultasEM.sTipoCuentaSocio(txtCedulaDebito.Text, out sCodigoSucursal, out sCodigoTipoID, out sCodigoAgencia, out sEtiqueta,
                                            out sMensajeError, out sTipoError, (objGeneral)Session["servidor"], out sTipoCuenta);
        lblTipoCuenta.Text = sTipoCuenta;
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sTipoError);
            return;
        }

        if (ddlServEmp.SelectedValue.ToString().Equals(codigoServicioIESS)) //Servicio IESS
        {
            sParametrosJSON.rubros = sParametrosRubrosMasDeDos;
            sJsonPago = encriptarJson(sParametrosJSON);

            sParametrosRubros = sParametrosRubrosMasDeDos;


            string detalleIESS = lblDetalleSeleccionado.Text;
            string valueDetalleIESS = Encoding.UTF8.GetString(System.Convert.FromBase64String(detalleIESS));

            object aux = new JavaScriptSerializer().DeserializeObject(valueDetalleIESS);

            sParametrosJSON = new JavaScriptSerializer().Deserialize<RubrosAPagar>(valueDetalleIESS);

            foreach (rubrosPagar rubaux in sParametrosJSON.rubros)
            {
                sParametrosRubros.Add(new rubrosPagar()
                {
                    DeudaId = rubaux.DeudaId,
                    Valor = rubaux.Valor,
                    SolicitudId = rubaux.SolicitudId.Length == 0 ? "0" : rubaux.SolicitudId,
                    iva = lblIva.Text.Length == 0 ? "0" : lblIva.Text,
                    mora = "0",
                    descuento = "0",
                    multas = "0",
                    fecha = rubaux.fecha,
                    descripcion = ddlServEmp.SelectedValue.ToString() + ":" + ddlServEmp.SelectedItem,
                    direccion = txtReferencia.Text,
                    impuestoID = "0",
                    impuestoNom = rubaux.impuestoNom
                });
            }

            sParametrosJSON.rubros = sParametrosRubros;
            sJsonPago = encriptarJson(sParametrosJSON);
        }
        else
        {
            sParametrosRubros.Add(new rubrosPagar()
            {
                DeudaId = txtReferencia.Text,
                Valor = txtTotalPagar.Text,
                SolicitudId = ddlServEmp.SelectedValue.ToString(),//lblAutorizacion.Text.Length == 0 ? "0" : txtCodigoSocioEfectivo.Text,
                iva = lblIva.Text.Length == 0 ? "0" : lblIva.Text,
                mora = "0",
                descuento = "0",
                multas = "0",
                fecha = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"),
                descripcion = ddlServEmp.SelectedValue.ToString() + ":" + ddlServEmp.SelectedItem,
                direccion = txtReferencia.Text,
                impuestoID = "0",
                impuestoNom = ddlServEmp.SelectedValue.ToString()
            });

            sParametrosJSON.rubros = sParametrosRubros;
            sJsonPago = encriptarJson(sParametrosJSON);
        }
        /*
        sParametrosRubros.Add(new rubrosPagar()
        {
            DeudaId = txtReferencia.Text,
            Valor = txtTotalPagar.Text,
            SolicitudId = ddlServEmp.SelectedValue.ToString(),//lblAutorizacion.Text.Length == 0 ? "0" : txtCodigoSocioEfectivo.Text,
            iva = lblIva.Text.Length == 0 ? "0" : lblIva.Text,
            mora = "0",
            descuento = "0",
            multas = "0",
            fecha = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"),
            descripcion = ddlServEmp.SelectedValue.ToString() + ":" + ddlServEmp.SelectedItem,
            direccion = txtReferencia.Text,
            impuestoID = "0",
            impuestoNom = ddlServEmp.SelectedValue.ToString()
        });
        */
        if (sParametrosRubrosMasDeDos.Count > 0)
        {
            sParametrosRubros = sParametrosRubrosMasDeDos;
        }

        sParametrosJSON.rubros = sParametrosRubros;
        sJsonPago = encriptarJson(sParametrosJSON);

        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            return;
        }

        var xmlConsulta = Session["respuesta"];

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
        datosTransaRevePago.sValorEfectivo = txtTotalRubros.Text;// txtTotalRubros.Text;
        datosTransaRevePago.sValorCheque = "0";
        datosTransaRevePago.sObservaciones = "Contribuyente: " + lblNombreContribuyente.Text + " ID: " + lblIdentificacionContribuyente.Text + " Secuencia Pago: " + sSecuenciaPagoTransa + " REF: " + txtReferencia.Text + " CANAL: Ventanilla-DEB" + ", Usuario: " + ((objUsario)Session["usuarios"]).SCodigoUser;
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
        datosComision.sValorEfectivoOT = txtValorComision.Text;
        datosComision.sValorChequeOT = "0";
        datosComision.sObservacionesOT = "Contribuyente: " + txtClienteDebito.Text + " ID: " + txtCedulaDebito.Text + " Secuencia Pago: " + " REF: " + txtReferencia.Text + " CANAL: Ventanilla-DEBITO" + ", Usuario: " + ((objUsario)Session["usuarios"]).SCodigoUser;
        datosComision.sCodigoSucursalDestinoOT = "0";
        datosComision.sCodTransaOTElimina = "0";
        datosComision.dtDineroOT = null;
        datosComision.sExclusivoComision = "1";// lblComisionCoop.Text;
        datosComisionString = encriptarJson(datosComision);

        // -- DatosNotaCredito
        DatosNotaCredito datosNotaCredito = new DatosNotaCredito();
        datosNotaCredito.sCodigoProductoNC = lblCodigoProductoDT.Text;
        datosNotaCredito.sCodigoTransaccionNC = lblCodigoTransaccionDT.Text;
        datosNotaCredito.sCodigoConceptoNC = lblCodigoConceptoDT.Text;
        datosNotaCredito.sNumeroCuentaNC = lblCuentaDeposito.Text; // |CUEN_NUMERO_CUENTA info cuentas
        datosNotaCredito.sIdentificacionEmpresaNC = lblIdentificacionDeposito.Text; // IDENTIFICACION
        datosNotaCredito.sObservacionesNC = "Contribuyente: " + txtClienteDebito.Text + " ID: " + txtCedulaDebito.Text + " Secuencia Pago: " + sSecuenciaPagoTransa + " REF: " + txtReferencia.Text + " CANAL: Ventanilla-DEB" + ", Usuario: " + ((objUsario)Session["usuarios"]).SCodigoUser;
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
        datosTransaccion.sObservacionesAnula = xmlConsulta.ToString();
        datosTransaccion.sSecuencia = "";
        datosTransaccion.sCodigoIP = sCodigoIP;
        datosTransaccion.sCanal = "2";
        datosTransaccion.sIDPropietario = lblIdentificacionContribuyente.Text.Length == 0 ? "0000000000" : lblIdentificacionContribuyente.Text;
        datosTransaccion.sNombrePropietario = lblNombreContribuyente.Text.Length == 0 ? txtClienteDebito.Text :  lblNombreContribuyente.Text;
        datosTransaccion.sCodigoUsuarioDebito = ((objUsario)Session["usuarios"]).SCodigoUser;
        datosTransaccionString = encriptarJson(datosTransaccion);

        new clsPagosReverso((objGeneral)Session["servidor"]).pagoDebitoCuentaHttps("0", "10501", "3000",
                                                                          "2000", datosTransaRevePagoString, datosComisionString, datosTransaccionString, datosNotaCreditoString,
                                                                          sJsonPago, "", sSecuenciaPagoTransa, Convert.ToDouble(txtTotalPagar.Text), txtCedulaDebito.Text, txtReferencia.Text, "",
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
                    SINOMessageBox1.ShowMessage("El Pago se realizo exitosamente. ¿Desea imprimir el comprobante?");

                }
                else
                {
                    log.Error("Ha ocurrido un error al momento de registrar el pago. " + sMesajeCore + " Proyecto: PAGO AGIL");
                    OKMessageBox1.ShowMessage("Ocurrió un error al hacer el pago por débito a la cuenta, INFORMAR AL SISTEMA", "ERROR DEL PAGO");
                }
            }
            else
            {
                if (sMesajeCore == "TRANSACCION OK")
                {
                    log.Info("Se produjo un error en PAGO AGIL.  Se realiza reverso automatico. Proyecto: PAGO AGIL");
                    OKMessageBox1.ShowMessage("Se produjo un error en PAGO AGIL, intentelo más tarde.", "ERROR DEL PAGO");
                }
                else
                {
                    log.Error("Ha ocurrido un error al momento de registrar el pago. " + sMesajeCore + " Proyecto: PAGO AGIL");
                    OKMessageBox1.ShowMessage("Ocurrió un error al hacer el pago por débito a la cuenta, INFORMAR AL SISTEMA", "ERROR DEL PAGO");
                }
            }
        }
        else
        {
            log.Error("Ha ocurrido un error al momento de registrar el pago. MsgError vacio Proyecto: PAGO AGIL");
            OKMessageBox1.ShowMessage("Ocurrió un error al hacer el pago por débito a la cuenta, INFORMAR AL SISTEMA", "ERROR DEL PAGO");

        }
    }
    public void PagoEfectivo()
    {
        GridView GVChildDet;

        string sMensajeErrorFuncion, sEtiqueta, dtBJson = "", dtSerieJson = "", sJsonPago, sSecuenciaPagoTransa,
               sNumBilletes, sNumBilletes50, sTipoID = "",
               datosTransaRevePago, datosComision, datosTransaccion, datosReverso, sMappedRespCode, sRetCode,
               sRespuesta, sSecuenciaPagoRespuesta, sRespuestaReverso, comisionTrasa, comisionConcep, sMsgErr, sMensajeCore, datosTerminalPA;

        decimal dvalordepositoaltadenominacion = 0, dvalordeposito50billete = 0, dvalordeposito100billete = 0;


        try
        {
            Decimal valorFinal = Convert.ToDecimal(txtTotalRubros.Text);

            if (valorFinal > 76)
            {
                OKMessageBox1.ShowMessage("Según la normativa vigente no se puede realizar el pago en efectivo de un " + "<br>" + "servicio básico cuando la deuda sea superior a $76.00." + "<br>" +
                                            "El pago se debe hacer por débito a la cuenta.", "INFORMACIÓN");
                return;
            }
            CapaDatosExtremeMediator.Modelos.Generales.RubrosAPagar sParametrosJSON = new RubrosAPagar();
            List<rubrosPagar> sParametrosRubros = new List<rubrosPagar>();

            if (ddlTipoIdentificacion.SelectedValue != "CFI")
            {
                if (txtNombreSocioEfectivo.Text.Length == 0 || txtApellidosEfectivo.Text.Length == 0 || txtDireccionEfectivo.Text.Length == 0 ||
                    lblNombreContribuyente.Text.Length == 0 || ddlSocioEfectivo.SelectedValue == "0" || txtTelefonoEfectivo.Text.Length == 0 || txtEmailEfectivo.Text.Length == 0 ||
                    txtCelularEfectivo.Text.Length == 0 || txtcedulaSocioEfectivo.Text.Length == 0)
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

            if (ddlSocioEfectivo.SelectedValue != "0")
            {
                comisionTrasa = lblCodigoTransaccionOT.Text;
                comisionConcep = lblCodigoConceptoOT.Text;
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

            if (ddlServEmp.SelectedValue.ToString().Equals(codigoServicioIESSEfectivo)) //Servicio IESS
            {
                sParametrosJSON.rubros = sParametrosRubrosMasDeDos;
                sJsonPago = encriptarJson(sParametrosJSON);

                sParametrosRubros = sParametrosRubrosMasDeDos;


                string detalleIESS = lblDetalleSeleccionado.Text;
                string valueDetalleIESS = Encoding.UTF8.GetString(System.Convert.FromBase64String(detalleIESS)) ;

                object aux = new JavaScriptSerializer().DeserializeObject(valueDetalleIESS);

                sParametrosJSON = new JavaScriptSerializer().Deserialize<RubrosAPagar>(valueDetalleIESS);

                foreach(rubrosPagar rubaux in sParametrosJSON.rubros)
                {
                    sParametrosRubros.Add(new rubrosPagar()
                    {
                        DeudaId = rubaux.DeudaId,
                        Valor = rubaux.Valor,
                        SolicitudId = rubaux.SolicitudId.Length == 0 ? "0" : rubaux.SolicitudId,
                        iva = lblIva.Text.Length == 0 ? "0" : lblIva.Text,
                        mora = "0",
                        descuento = "0",
                        multas = "0",
                        fecha = rubaux.fecha,
                        descripcion = ddlServEmp.SelectedValue.ToString() + ":" + ddlServEmp.SelectedItem,
                        direccion = txtReferencia.Text,
                        impuestoID = "0",
                        impuestoNom = rubaux.impuestoNom
                    });
                }

                sParametrosJSON.rubros = sParametrosRubros;
                sJsonPago = encriptarJson(sParametrosJSON);
            }
            else
            {
                sParametrosRubros.Add(new rubrosPagar()
                {
                    DeudaId = txtReferencia.Text,
                    Valor = txtTotalPagar.Text,
                    SolicitudId = lblAutorizacion.Text.Length == 0 ? "0" : txtCodigoSocioEfectivo.Text,
                    iva = lblIva.Text.Length == 0 ? "0" : lblIva.Text,
                    mora = "0",
                    descuento = "0",
                    multas = "0",
                    fecha = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"),
                    descripcion = ddlServEmp.SelectedValue.ToString() + ":" + ddlServEmp.SelectedItem,
                    direccion = txtReferencia.Text,
                    impuestoID = "0",
                    impuestoNom = ddlServEmp.SelectedValue.ToString()
                });

                sParametrosJSON.rubros = sParametrosRubros;
                sJsonPago = encriptarJson(sParametrosJSON);
            }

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

            var xmlConsulta = Session["respuesta"];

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
            sdatosTransaRP.sValorEfectivo = txtTotalRubros.Text; //txtTotalRubros.Text;
            sdatosTransaRP.sValorCheque = "0";
            sdatosTransaRP.sObservaciones = "Contribuyente: " + lblNombreContribuyente.Text + " ID: " + lblIdentificacionContribuyente.Text + " Secuencia Pago: " + sSecuenciaPagoTransa + " REF: " + txtReferencia.Text + " CANAL: Ventanilla"+", Usuario: "+ ((objUsario)Session["usuarios"]).SCodigoUser;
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
            sdatosComision.sValorEfectivoOT = txtValorComision.Text;//lblValorComisionAUXValor.Text;
            sdatosComision.sValorChequeOT = "0";
            sdatosComision.sObservacionesOT = "Contribuyente: " + lblNombreContribuyente.Text + " ID: " + lblIdentificacionContribuyente.Text + " Secuencia Pago: " + sSecuenciaPagoTransa + " REF: " + txtReferencia.Text + " CANAL: Ventanilla" + ", Usuario: " + ((objUsario)Session["usuarios"]).SCodigoUser;
            sdatosComision.sCodigoSucursalDestinoOT = ((objUsario)Session["usuarios"]).SCodSuc;
            sdatosComision.sCodTransaOTElimina = "0";
            sdatosComision.dtDineroOT = null;
            sdatosComision.sExclusivoComision = "1";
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
            sdatosTransa.sPorcentajeIVA = "";
            sdatosTransa.sTotalRubros = txtTotalRubros.Text;
            sdatosTransa.sTotalPagar = txtTotalPagar.Text;
            sdatosTransa.sPlataforma = "V";
            sdatosTransa.sTelefonoContribuyente = txtTelefonoEfectivo.Text;
            sdatosTransa.sEmailContribuyente = txtEmailEfectivo.Text;
            sdatosTransa.dsRubros = "";
            sdatosTransa.sObservacionesAnula = xmlConsulta.ToString();            
            sdatosTransa.sCodigoIP = sCodigoIP;
            sdatosTransa.sCanal = "2";
            sdatosTransa.sIDPropietario = lblIdentificacionContribuyente.Text.Length == 0 ? "0000000000" : lblIdentificacionContribuyente.Text;
            sdatosTransa.sNombrePropietario = lblNombreContribuyente.Text;
            datosTransaccion = encriptarJson(sdatosTransa);

            DatosReverso sdatosReverso = new DatosReverso();
            sdatosReverso.sCodigoUsuarioTransaccion = "0";
            sdatosReverso.sCodigoSucursalTransaccion = "0";
            sdatosReverso.sCodigoAgenciaTransaccion = "0";
            datosReverso = encriptarJson(sdatosReverso);

            DatosTerminal sdatoTerminal = new DatosTerminal();
            sdatoTerminal.sDireccionIp = ((objUsario)Session["usuarios"]).SNombreMaquina;// Request.UserHostAddress;
            sdatoTerminal.sPuntoRecaudacion = sPuntoRecaudacion;
            sdatoTerminal.sLogonUsuario = ((objUsario)Session["usuarios"]).SCodigoUser;
            sdatoTerminal.sDireccionAgencia = sDireccionSucursal;
            datosTerminalPA = encriptarJson(sdatoTerminal);

            new clsPagosReverso((objGeneral)Session["servidor"]).pagoEtapaPagoAgilHttps(maquinaIP, "10501", "1000",
                                                                            "2000", datosTransaRevePago, datosComision, datosTransaccion, datosReverso, dtSerieJson, dtBJson,
                                                                            sJsonPago, "", sSecuenciaPagoTransa, Convert.ToDouble(txtTotalPagar.Text), ((objUsario)Session["usuarios"]).SCodigoUser, txtReferencia.Text, datosTerminalPA,
                                                                            out sRetCode, out sMappedRespCode, out sRespuesta, out sSecuenciaPagoRespuesta, out sRespuestaReverso, out sMsgErr, out sMensajeCore);

            if (sMappedRespCode == "0")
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
                        log.Error("Ha ocurrido un error al momento de registrar el pago. " + sMappedRespCode + " Proyecto: PAGO AGIL");
                        OKMessageBox1.ShowMessage("Lo sentimos, ocurrió un error al momento de realizar el pago " + " INFORMAR AL SISTEMA", "ERROR");
                    }
                }
                else
                {
                    if (sMensajeCore == "TRANSACCION OK")
                    {
                        log.Info("Se produjo un error en PAGO AGIL. Se realiza reverso automatico. Proyecto: PAGO AGIL");
                        OKMessageBox1.ShowMessage("PAGO AGIL informa: " + sMsgErr + " intentelo más tarde.", "ERROR");
                    }
                    else
                    {
                        log.Error("Ha ocurrido un error al momento de registrar el pago. " + sMappedRespCode + " Proyecto: PAGO AGIL");
                        OKMessageBox1.ShowMessage("Ocurrio un error, INFORMAR AL SISTEMA", "ERROR");
                    }
                }
            }
            else
            {
                log.Error("Ha ocurrido un error al momento de registrar el pago. MsgError vacio Proyecto: PAGO AGIL");
                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de registrar el pago, INFORMAR AL SISTEMA", "ERROR");
            }

        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();



            log.Error("Ha ocurrido un error al momento de registrar el pago: " + ex.Message + "Número Línea: " + linea + " Proyecto: PAGO AGIL");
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
            log.Error("Ha ocurrido un error al momento de generar la secuencia: " + ex.Message + "Número Línea: " + linea + " Proyecto: PAGO AGIL");
        }
    }

    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
    }

    void ImprimirComprobante(string sSecuenciaPago, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError, sDescripcion, sCodigoRubro;

        string fechaImpresion;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = ((new clsConsultasPagoAgil((objGeneral)Session["servidor"])).P_CONSULTA_PAGOS_IMPRESION_ING_EFECTIVO(sSecuenciaPago, out sPVError, out sError));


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

            s = ("         " + obj.SNomEmp);
            L.Add(s);

            s = ("       Oficina:     " + ds.Tables[0].Rows[0]["nombre_sucursal"]);
            L.Add(s);

            s = ("     COMPROBANTE DE PAGO ");
            L.Add(s);

            s = ("      "+ ddlServEmp.SelectedItem.ToString());
            L.Add(s);

            s = (" Numero de Transaccion: " + ds.Tables[0].Rows[0]["nro_transaccion"]);
            L.Add(s);
            s = (" Codigo de Instalacion: " + ds.Tables[0].Rows[0]["referencia"]);
            L.Add(s);
            s = (" Nombre:                " + ds.Tables[0].Rows[0]["nombre_propietario"].ToString());
            L.Add(s);
            s = (" Identificacion:        " + ds.Tables[0].Rows[0]["identificacion"].ToString());
            L.Add(s);
            s = (" Fecha de Pago:         " + ds.Tables[0].Rows[0]["fecha_pago"].ToString());
            L.Add(s);
            s = (" Forma de Pago:         " + ds.Tables[0].Rows[0]["forma_pago"].ToString());
            L.Add(s);

            if (!ds.Tables[0].Rows[0]["forma_pago"].ToString().Equals("EFECTIVO"))
            {
                s = (" Cuenta a Debitar:      " + ds.Tables[0].Rows[0]["CUENTA_DEBITO"].ToString());
                L.Add(s);
                s = (" Titular de la cuenta:  " + ds.Tables[0].Rows[0]["nombre_contribuyente"].ToString());
                L.Add(s);
            }

            s = "";
            L.Add(s);
            s = (" VALOR A CANCELAR:      " + ds.Tables[0].Rows[0]["valor_cancelar"].ToString().PadLeft(7));
            L.Add(s);
            s = (" COMISION:              " + ds.Tables[0].Rows[0]["comision"].ToString().PadLeft(7));
            L.Add(s);
            s = (" TOTAL A PAGAR:         " + ds.Tables[0].Rows[0]["total_pagar"].ToString().PadLeft(7));
            L.Add(s);

            s = (" Tipo de Servicio:      " + ds.Tables[0].Rows[0]["secuencia_pago"].ToString() + " ORDEN DE PAGO");
            L.Add(s);
            s = (" Valor:                 " + ds.Tables[0].Rows[0]["total_pagar"].ToString());
            L.Add(s);

            s = "";
            L.Add(s);

            s = "";
            L.Add(s);

            s = ("     __________________________");
            L.Add(s);
            s = ("             Cajero(a) ---");
            L.Add(s);
            s = ("       " + ds.Tables[0].Rows[0]["nombre_usuario"].ToString());
            L.Add(s);
            s = ("     ~~~~~GRACIAS POR SU PAGO~~~~~");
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

            log.Error("Ha ocurrido un error al momento de imprimir el comprobante: " + ex.Message + "Número Línea: " + linea + " Proyecto: Loja");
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

    private void agregarTexto(List<string> L)
    {
        string sIP = Guid.NewGuid().ToString();
        string fic = @"c:\tmpo\PagoAgil_" + sIP + ".txt";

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

    void ombCartolaCabecera_OkButtonPressed(object sender, EventArgs args)
    {

        string valor = "";
        string sMensaje, sError;
        DataSet dt = (new clsTransaccion((objGeneral)Session["servidor"])).CargarP_IMP_LIBRETA(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                "1",/*txtMoneda.Text,*/ "1",/*txtTipoPersona.Text,*/ "1",/*txtProducto.Text,*/ txtNoCuentaDebito.Text,/*txtCuenta.Text,*/
                                                                                "-1",/*txtNumLibreta.Text,*/ ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                out sMensaje, out sError);

        ViewState["cartola"] = dt;
        //DataSet dt = (DataSet)ViewState["cartola"];
        objUsario obj = (objUsario)Session["usuarios"];

        string s;
        List<string> L = new List<string>();

        string sValor, sMensajeCartola = "";

        int ban = 0;
        for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
        {
            if (dt.Tables[1].Rows[i]["texto_linea"].ToString().Trim().Length == 0)
                if (i == 0)
                {
                    sValor = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5) + "  ";
                    ban = 1;
                }
                else
                    sValor = "  ";
            else
                if (i == 0)
            {
                sValor = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5) + " " + (dt.Tables[1].Rows[i]["texto_linea"].ToString());
                ban = 1;
            }
            else
                sValor = " " + (dt.Tables[1].Rows[i]["texto_linea"].ToString());

            L.Add(sValor);

            if (dt.Tables[1].Rows[i]["mensaje"].ToString().Trim().Length != 0)
            {
                OKMessageBox1.ShowMessage("Atención. Favor Asigne otra Libreta ...");
                sMensajeCartola = "Atención.Favor Asigne otra Libreta ...";
            }

        }
        if (ban == 1)
        {
            s = chr(27) + chr(64);
            L.Add(s);
            s = chr(27) + chr(33) + chr(0);
            L.Add(s);
        }

        agregarTextoLibreta(L);



        if (dt.Tables[2].Rows.Count > 0)
        {
            OKCartolaCara2.ShowMessage("Atención. !! Coloque la Libreta de forma adecuada !!  *** El sistema va imprimir la Segunda Cara de la Libreta", "Cartola");

        }

        else
        {
            string sMensajeError, sEtiqueta, sExistenBoletos;
            DataSet ds = null;
            /*
            if (sMensajeCartola.Length == 0)
            {
                if (lblCodigoCampania.Text != "0" && lblCodigoCampania.Text.Length != 0)
                {
                    VerificarCampaniaCondiciones(lblCodigoCampania.Text, txtNumTransaccion.Text, "S", out sExistenBoletos, out ds, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length == 0)
                    {
                        if (sExistenBoletos == "S")
                        {
                            OKMessageBox6.ShowMessage("Atención!!! Prepare la impresora para imprimir los boletos.");
                        }
                        else
                        {
                            if (lblBloqueoPagosCredito.Text == "BLOQUEO")
                            {
                                OKMessageBox9.ShowMessage("Impresión de Autorización de Bloqueo");
                            }
                            else
                            {
                                if (lblConcep.Text.Equals("S"))
                                    OKMessageBox3.ShowMessage("Tiene que Llenar Licitud de Fondos", "Concep");
                                else
                                    NuevaTransaccion();
                            }
                        }
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox2.ShowMessage(sMensajeAUDI, sEtiqueta);
                            return;
                        }
                        else
                        {
                            OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }
                }
                else
                {
                    if (lblBloqueoPagosCredito.Text == "BLOQUEO")
                    {
                        OKMessageBox9.ShowMessage("Impresión de Autorización de Bloqueo");
                    }
                    else
                    {
                        if (lblConcep.Text.Equals("S"))
                            OKMessageBox3.ShowMessage("Tiene que Llenar Licitud de Fondos", "Concep");
                        else
                            NuevaTransaccion();
                    }
                }
            }
            else
            {
                OKMessageBox8.ShowMessage(sMensajeCartola);
            }
            */
        }

    }

    /*protected void grdSDTDATOSIESS_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        CheckBox chkMes;
        String valor = "";
        double suma = 0.00;
        try
        {


            foreach (GridViewRow grvRow in grdSDTDATOSIESS.Rows)
            {
                chkMes = (CheckBox)grvRow.FindControl("chbItem");

                if (chkMes != null && chkMes.Checked)
                {
                    valor = ((Label)grvRow.FindControl("lblValorGRDDATOS")).Text;
                    suma = suma + Convert.ToDouble(valor);
                }
            }
            txtTotalPagar.Text = suma.ToString("0.00");
        }
        catch (Exception)
        {
            ;
        }
    }
    */

    protected void lnkContar_Click(object sender, EventArgs e)
    {
        CheckBox chkMes;
        Label periodo;
        Label [] lstPerido = null; ;
        //string periodo = "";
        int contador = 0;
        RubrosAPagar sParametrosJSONIESS = new RubrosAPagar();
        List<rubrosPagar> sParametrosRubros = new List<rubrosPagar>();

        foreach (GridViewRow grvRow in grdSDTDATOSIESS.Rows)
        {
            chkMes = (CheckBox)grvRow.FindControl("chbItem");

            if (chkMes!=null && chkMes.Checked)
            {
                contador++;
                lblPeriodo.Text = ((Label)grvRow.FindControl("lblSecuenciaGRDDATOS")).Text;

                sParametrosRubros.Add(new rubrosPagar()
                {
                    DeudaId = ((Label)grvRow.FindControl("lblSecuenciaGRDDATOS")).Text,
                    Valor = ((Label)grvRow.FindControl("lblValorGRDDATOS")).Text,
                    SolicitudId = ((Label)grvRow.FindControl("lblDocumentoGRDDATOS")).Text,
                    iva = lblIva.Text.Length == 0 ? "0" : lblIva.Text,
                    mora = "0",
                    descuento = "0",
                    multas = "0",
                    fecha = ((Label)grvRow.FindControl("lblPeriodoGRDDATOS")).Text,
                    descripcion = ddlServEmp.SelectedValue.ToString() + ":" + ddlServEmp.SelectedItem,
                    direccion = ((Label)grvRow.FindControl("lblTipoGRDDATOS")).Text,
                    impuestoID = "0",
                    impuestoNom = ddlServEmp.SelectedValue.ToString()
                });

                sParametrosJSONIESS.rubros = sParametrosRubros;


            }
        }
        lblMensaje.Text = "En número de meses seleccionados son: " + contador+" - TamGridIESS: "+ grdSDTDATOSIESS.Rows.Count;
    }

    protected List<rubrosPagar> getRubroSeleccionado()
    {
        CheckBox chkMes;
        Label periodo;
        Label[] lstPerido = null; ;
        //string periodo = "";
        int contador = 0;
        RubrosAPagar sParametrosJSONIESS = new RubrosAPagar();
        List<rubrosPagar> sParametrosRubros = new List<rubrosPagar>();

        foreach (GridViewRow grvRow in grdSDTDATOSIESS.Rows)
        {
            chkMes = (CheckBox)grvRow.FindControl("chbItem");

            if (chkMes != null && chkMes.Checked)
            {
                contador++;
                lblPeriodo.Text = ((Label)grvRow.FindControl("lblSecuenciaGRDDATOS")).Text;

                sParametrosRubros.Add(new rubrosPagar()
                {
                    DeudaId = ((Label)grvRow.FindControl("lblSecuenciaGRDDATOS")).Text,
                    Valor = ((Label)grvRow.FindControl("lblValorGRDDATOS")).Text,
                    SolicitudId = ((Label)grvRow.FindControl("lblDocumentoGRDDATOS")).Text,
                    iva = lblIva.Text.Length == 0 ? "0" : lblIva.Text,
                    mora = "0",
                    descuento = "0",
                    multas = "0",
                    fecha = ((Label)grvRow.FindControl("lblPeriodoGRDDATOS")).Text,
                    descripcion = ddlServEmp.SelectedValue.ToString() + ":" + ddlServEmp.SelectedItem,
                    direccion = ((Label)grvRow.FindControl("lblTipoGRDDATOS")).Text,
                    impuestoID = "0",
                    impuestoNom = ddlServEmp.SelectedValue.ToString()
                });

                //sParametrosJSONIESS.rubros = sParametrosRubros;


            }
        }
        lblMensaje.Text = "En número de meses seleccionados son: " + contador + " - TamGridIESS: " + grdSDTDATOSIESS.Rows.Count;
        return sParametrosRubros;
    }

    protected void chbItem_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chkMes;
        String valor = "";
        double suma = 0.00;
        GridView GVChildDet;
        Decimal sSumaRubros = 0;

        sParametrosRubrosMasDeDos = new List<rubrosPagar>();

        double sumatotal = 0.00;
        int nroDeudas = 0;
        try
        {           


            foreach (GridViewRow grvRow in grdSDTDATOSIESS.Rows)
            {
                chkMes = (CheckBox)grvRow.FindControl("chbItem");
                int rowindex = grvRow.RowIndex;

                
                arraySeleccionados = new Boolean[grdSDTDATOSIESS.Rows.Count];
                
                /*for (int i = 0; i < grdSDTDATOSIESS.Rows.Count; i++)
                {
                    grdSDTDATOSIESS[i]
                    arraySeleccionados[i] = false;
                }*/




                if (chkMes != null && chkMes.Checked)
                {                    
                    
                    arraySeleccionados[rowindex] = true;
                    if (rowindex > 0) 
                    {
                        if (arraySeleccionados[rowindex - 1] == false)
                        {
                            chkMes.Checked = false;
                            txtTotalPagar.Text = suma.ToString("0.00");
                            txtTotalRubros.Text = suma.ToString("0.00");
                            OKMessageBox1.ShowMessage("Solo puede seleccionar una deuda, y esta debe ser la mas antigua", "Información");
                            return;
                        }
                    }
                    
                    valor = ((Label)grvRow.FindControl("lblValorGRDDATOS")).Text;
                    suma = suma + Convert.ToDouble(valor);

                    sParametrosRubrosMasDeDos.Add(new rubrosPagar()
                    {
                        DeudaId = ((Label)grvRow.FindControl("lblSecuenciaGRDDATOS")).Text,
                        Valor = ((Label)grvRow.FindControl("lblValorGRDDATOS")).Text,
                        SolicitudId = ((Label)grvRow.FindControl("lblDocumentoGRDDATOS")).Text,
                        iva = lblIva.Text.Length == 0 ? "0" : lblIva.Text,
                        mora = "0",
                        descuento = "0",
                        multas = "0",
                        fecha = ((Label)grvRow.FindControl("lblPeriodoGRDDATOS")).Text,
                        descripcion = ddlServEmp.SelectedValue.ToString() + ":" + ddlServEmp.SelectedItem,
                        direccion = ((Label)grvRow.FindControl("lblTipoGRDDATOS")).Text,
                        impuestoID = "0",
                        impuestoNom = ddlServEmp.SelectedValue.ToString()
                    });

                }
            }
            txtTotalPagar.Text = suma.ToString("0.00");
            txtTotalRubros.Text = suma.ToString("0.00");

            sParametrosJSONDetallesIESS.rubros = sParametrosRubrosMasDeDos;
            string sJsonPagoDetalles = encriptarJson(sParametrosJSONDetallesIESS);
            lblDetalleSeleccionado.Text = sJsonPagoDetalles;
        }
        catch (Exception)
        {
            ;
        }
    }

    protected void grdSDTDATOSIESS_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        CheckBox chkMes;
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            double sumatotal = 0.00;
            int nroDeudas = 0;
            try
            {

                //OKMessageBox1.ShowMessage("INGRESA A ESTE METODO DEL IESS: "+grdSDTDATOSIESS.Rows.Count);
                for (int i = 0; i < grdSDTDATOSIESS.Rows.Count; i++)
                {
                    sumatotal = sumatotal + Convert.ToDouble(((Label)grdSDTDATOSIESS.Rows[i].FindControl("lblValorGRDDATOS")).Text);
                    nroDeudas = i;
                }
                txtTotalRubros.Text = sumatotal.ToString();
                foreach (GridViewRow grvRow in grdSDTDATOSIESS.Rows)
                {
                    chkMes = (CheckBox)grvRow.FindControl("chbItem");

                    if (chkMes != null && chkMes.Checked)
                    {
                        //valor = ((Label)grvRow.FindControl("lblValorGRDDATOS")).Text;
                        //suma = suma + Convert.ToDouble(valor);
                    }
                }

            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();


                log.Error("Ha ocurrido un error al momento de realizar la consulta: " + ex.Message + "Número Línea: " + linea + " Proyecto: PagoAgil");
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
            log.Error("Ha ocurrido un error al momento de recuperar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: PagoAgil");
        }

    }

    private void agregarTextoLibreta(List<string> L)
    {
        string sIP = Guid.NewGuid().ToString();// Request.UserHostAddress;
        string fic = @"c:\tmpo\PagoAgil_" + sIP + ".txt";
        //string fic = @"c:\tmpo\trn_" + sIP + ".txt";
        //string txtFilePath = @"c:\tmpo\PagoAgil_" + sIP + ".txt";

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

    void ombCartolaCara2_OkButtonPressed(object sender, EventArgs args)
    {
        DataSet dt = (DataSet)ViewState["cartola"];
        objUsario obj = (objUsario)Session["usuarios"];

        string sMensajeCartola = "";

        try
        {
            List<string> L = new List<string>();
            string s = "";
            string sValor;
            int ban = 0;
            for (int i = 0; i < dt.Tables[2].Rows.Count; i++)
            {
                if (dt.Tables[2].Rows[i]["texto_linea"].ToString().Trim().Length == 0)
                    if (i == 0)
                    {
                        sValor = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5) + "  ";
                        ban = 1;
                    }
                    else
                        sValor = "  ";
                else
                    if (i == 0)
                {
                    sValor = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5) + " " + (dt.Tables[2].Rows[i]["texto_linea"].ToString());
                    ban = 1;
                }
                else
                    sValor = " " + (dt.Tables[2].Rows[i]["texto_linea"].ToString());

                L.Add(sValor);

                if (dt.Tables[2].Rows[i]["mensaje"].ToString().Trim().Length != 0)
                {
                    OKMessageBox1.ShowMessage("Atención. Favor Asigne otra Libreta ...");
                    sMensajeCartola = "Atención. Favor Asigne otra Libreta ...";
                }
            }
            if (ban == 1)
            {
                s = chr(27) + chr(64);
                L.Add(s);
                s = chr(27) + chr(33) + chr(0);
                L.Add(s);
            }
            agregarTextoLibreta(L);

        }
        catch { }

    }

    public void limpiarComponentes() 
    {        

        grdSDTDATOS.DataSource = null;
        grdSDTDATOS.DataBind();

        grdServicios.DataSource = null;
        grdServicios.DataBind();        

        grdDetalle.DataSource = null;
        grdDetalle.DataBind();

        if (grdSDTDATOSIESS != null) 
        {
            grdSDTDATOSIESS.DataSource = null;
            grdSDTDATOSIESS.DataBind();
        }
        

        txtReferencia.Text = "";
        txtTotalRubros.Text = "";
        txtTotalPagar.Text = "";
        txtValorComision.Text = "";

        txtReferencia.Text = "";
        txtTotalPagar.Text = "";
        txtNoCuentaDebito.Text = "";
        txtNombreCuenta.Text = "";
        txtNorLibretaDebito.Text = "";
        txtCedulaDebito.Text = "";
        txtMailDebito.Text = "";
        txtClienteDebito.Text = "";
        txtSaldoDisponible.Text = "";
        txtCeluDebito.Text = "";
        txtTotal.Text = "";

        txtcedulaSocioEfectivo.Text = "";

        opcRegistroCivil.Visible = false;
        txtDireccionRC.Text = "";
        txtEmailRC.Text = "";
        txtTelefonfoRC.Text = "";
    }

    private void ObtienePuntoRecaudacionEfectivo(string codigo_sucursal, string codigo_usuario, out string punto_recaudacion,  out string direccionSucursal, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        direccionSucursal = "";
        sEtiqueta = "";
        sMensajeError = "";
        punto_recaudacion = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsConsultasPagoAgil(objGen)).P_PUNTO_RECAUDACION_VENTANILLA_PAGO_AGIL(codigo_sucursal, codigo_usuario, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    direccionSucursal = ds.Tables[0].Rows[0]["direccion"].ToString();
                    punto_recaudacion = ds.Tables[0].Rows[0]["codigo_punto"].ToString();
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

            sEtiqueta = "Exception : PUNTO DE RECAUDACION";
            sMensajeError = "Ha ocurrido un error al momento de obtener PUNTO DE RECAUDACION. " +
                            "INFORMAR AL SISTEMA: ";
            log.Error("Ha ocurrido un error al momento de obtener PUNTO DE RECAUDACION " + ex.Message + "Número Línea: " + linea + " Proyecto: PAGO AGIL");
        }
    }

    private void getServicioRegistroCivil(string sCodigo)
    {
        string sPVError, sError;        
        
        try
        {
            DataSet dtServicio = (new clsConsultasPagoAgil((objGeneral)Session["servidor"])).ObtenerServiciosRegistroCivil(sCodigo, out sPVError, out sError);

            if (dtServicio.Tables[0].Rows.Count > 0)
            {
                ddlServicioRC.DataValueField = "codigo";
                ddlServicioRC.DataTextField = "descripcion";
                ddlServicioRC.DataSource = dtServicio.Tables[0];
                ddlServicioRC.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage("No existe servicios para la opción selccionada", "INFORMACIÓN");
                log.Error("No existe servicios para la opción selccionada " + sPVError + " " + sError);
            }


            
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Billetera Electrónica.");           
        }

        
    }

}
