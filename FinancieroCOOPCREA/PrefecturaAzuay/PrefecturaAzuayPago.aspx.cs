using CapaDatosObjetos;
using CapaDeDatos;
using Neodynamic.SDK.Web;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using CapaDeValidacion;
using CapaWebService;
using CapaDatosExtremeMediator;
using CapaDatosPagoServicios;
using CapaDatosExtremeMediator.Modelos;
using CapaDatosExtremeMediator.Modelos.Generales;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using System.Linq;

public partial class PrefecturaAzuay_PrefecturaAzuayPago : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "C__PAGOS_PREFECTURA_AZUAY";
    const string sCodigoIP = "111";
    string maquinaIP = ConfigurationManager.AppSettings["canalVentanilla"];
    clsValidacionConsultasEM ejecutaConsultasEM = new clsValidacionConsultasEM();

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    protected void Page_Load(object sender, EventArgs e)
    {
        try { 
        preparaImpresionNeo();

        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "GRD", "AbrirGRD();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta, sAux;

            CargarBilletes(out sMensajeError, out sEtiqueta); //carga billetes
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

            IVA(out sMensajeError, out sEtiqueta); //Carga el iva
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

            string sError = "";
            DatosProductos(out sError); //Carga productos por entidad
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error al cargar productos");
                return;
            }

            TipoBusqueda(out sMensajeError, out sEtiqueta); //
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            txtTotalRubros.Text = "0.00";
            lblValorComisionAUXValor.Text = "0.00";
            txtValorComision.Text = "0.00";

            lblComisionCoop.Text = "0";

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


            btnImprimir.Visible = false;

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

                TabContainer1.ActiveTabIndex = 0;

                TabPagoDebito.Enabled = false;
                TabPagoEfectivo.Enabled = false;
                btnRegBilletes.Enabled = false;
                btnGuardarPago.Enabled = false;

            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: PrefecturaAzuay.");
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

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/APERTURACAJA.aspx");
    }

    void omb_NO2ButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Default2.aspx");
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

                   // ddlTipoBusqueda_SelectedIndexChanged(null, null);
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

            sEtiqueta = "Exception : TIPO BUSQUEDA";
            sMensajeError = "Ha ocurrido un error al momento de obtener los datos." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: PrefecturaAzuay.");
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
            string txtFilePath = @"c:\tmpo\GPA_" + sIP + ".txt";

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
               

                log.Error("Ha ocurrido un error al momento de seleccionar el tipo de busqueda. Mensaje de Error: " + sError + " Proyecto: PrefecturaAzuay.");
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

        

            log.Error("Ha ocurrido un error al momento de seleccionar el tipo de busqueda. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: PrefecturaAzuay.");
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
        DataTable dtProductos = (DataTable)Session["dtProductos"];
        for (int i = 0; i < dtProductos.Rows.Count; i++)
        {
            if (ddlTipoImpuesto.SelectedValue == dtProductos.Rows[i]["CODIGO_PRODUCTO"].ToString())
            {
                lblbusqueda.Text = dtProductos.Rows[i]["ETIQUETA_PRODUCTO"].ToString().ToUpper();
                txtSeleccion.Text = dtProductos.Rows[i]["ID_BUSQUEDA"].ToString().ToUpper();
                txtSeleccionTipo.Text = dtProductos.Rows[i]["CODIGO_PRODUCTO"].ToString(); 
            }
        }        
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        string MsgError, CodeError;
      
        try
        {
            string sMsgError = "";
            int impuestoIdentificador = 0;
            string sRetCode = "";
            string sMappedRespCode;

            CabeceraExtreme respuestaConsulta = null;

            if (txtReferencia.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Ingresar regerencia para la busqueda");
                return;
            }

            if (ddlTipoImpuesto.SelectedValue == "CED")
            {
                if (txtReferencia.Text.Length > 14)
                {
                    OKMessageBox1.ShowMessage("La cédula ingresada no es correcta.");
                    return;
                }
            }
         
            //sacar el codigo de la entidad
            
            respuestaConsulta = (new clsConsultas((objGeneral)Session["servidor"])).consultaEntidades<CabeceraExtreme>(maquinaIP, "10700", "1000", txtSeleccion.Text,
                                                                                                txtReferencia.Text, impuestoIdentificador.ToString(), ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                                out sMsgError, out sMappedRespCode, out sRetCode);

            if (sMsgError.Equals("ALL: TRANSACCION CORRECTA") && sRetCode.Equals("0"))
            {


                if (respuestaConsulta.detallesList.Count > 0)
                {
                    if (respuestaConsulta.detallesList[0].valorTotal.ToString() == "0" || respuestaConsulta.detallesList[0].valorTotal.ToString() == "")
                    {
                        OKMessageBox1.ShowMessage(respuestaConsulta.mensaje, "Información");
                        return;
                    }
                }


            

                //Session["respuestaPrefectura"] = respuestaConsulta.detallesList;


                //Datos del Deudor

                DataTable dtDeudasCliente = new DataTable();

                dtDeudasCliente.Columns.Add("Interes");
                dtDeudasCliente.Columns.Add("Identificador");
                dtDeudasCliente.Columns.Add("Codigo");
                dtDeudasCliente.Columns.Add("Descripcion");
                dtDeudasCliente.Columns.Add("Fecha");
                dtDeudasCliente.Columns.Add("Emision");
                dtDeudasCliente.Columns.Add("Referencia");
                dtDeudasCliente.Columns.Add("Total");
                dtDeudasCliente.Columns.Add("Descuento");
                dtDeudasCliente.Columns.Add("ValorTotal");




                for (int j = 0; j < respuestaConsulta.detallesList.Count; j++)
                {

                    if (Convert.ToDecimal(respuestaConsulta.detallesList[j].valor) > 0)
                    {
                        DataRow dw = dtDeudasCliente.NewRow();


                        string descuentoStr = respuestaConsulta.detallesList[j].descuento;
                        descuentoStr = descuentoStr.Replace(",", ".");
                        decimal descuento = Convert.ToDecimal(descuentoStr);

                        string valorTotalStr = respuestaConsulta.detallesList[j].valorTotal;
                        valorTotalStr = valorTotalStr.Replace(",", ".");
                        decimal valorTotal = Convert.ToDecimal(valorTotalStr);

                        log.Error("Descuento:::::");
                        log.Error(respuestaConsulta.detallesList[j].descuento);


                        string valorDescuentoStr = respuestaConsulta.detallesList[j].descuento;
                        valorDescuentoStr = valorDescuentoStr.Replace(",", ".");
                        decimal valorDescuento = 0 ;


                        int countConDeuda = respuestaConsulta.detallesList.Count(rubro => Convert.ToDecimal(rubro.valor.Replace(",",".")) > 0);
                        log.Error("valores mayores a 0 :::::");
                        log.Error(countConDeuda);

                        if (countConDeuda > 1)
                        {
                           
                            valorDescuento = Convert.ToDecimal(valorDescuentoStr) / 2;
                        }
                        else
                        {
                            valorDescuento = Convert.ToDecimal(valorDescuentoStr);
                        }

                        //double medidor = Convert.ToDouble(respuestaConsulta.medidor.Replace(",", "."));
                        //double interesPago = medidor / respuestaConsulta.detallesList.Count;
                        //dw["Interes"] = interesPago.ToString("###,##0.00");
                        dw["Interes"] = respuestaConsulta.medidor ?? "";
                        dw["Identificador"] = respuestaConsulta.detallesList[j].impuestoIdentificador ?? "";
                        dw["Codigo"] = respuestaConsulta.detallesList[j].codigo ?? "";
                        dw["Descripcion"] = respuestaConsulta.detallesList[j].descripcion ?? "";
                        dw["Fecha"] = respuestaConsulta.detallesList[j].fecha ?? "";
                        dw["Emision"] = respuestaConsulta.detallesList[j].emision == "S" ? "SI" : "NO";
                        dw["Referencia"] = respuestaConsulta.detallesList[j].referencia == "S" ? "SI" : "NO";
                        dw["Total"] = respuestaConsulta.detallesList[j].valor.Replace(",", ".") ?? "";//descuento + valorTotal;
                        dw["Descuento"] = valorDescuento; //(respuestaConsulta.detallesList[j].descuento.Replace(",", ".") ?? "");
                        dw["ValorTotal"] = respuestaConsulta.detallesList[j].valor.Replace(",", ".") ?? ""; //respuestaConsulta.detallesList[j].valorTotal.Replace(",",".") ?? "";
                        dtDeudasCliente.Rows.Add(dw);


                    }

                }


                grdRubrosPrefectura.DataSource = dtDeudasCliente;
                grdRubrosPrefectura.DataBind();



                btnConsultar.Enabled = false;
                ddlTipoImpuesto.Enabled = false;


                lblNombreContribuyente.Text = respuestaConsulta.nombreDeudor.ToUpper();
                lblIdentificacionContribuyente.Text = respuestaConsulta.cedulaDeudor.ToUpper();

                //Session["nombreDeudor"] = respuestaConsulta.nombreDeudor.ToUpper();
                //Session["cedulaDeudor"] = respuestaConsulta.cedulaDeudor.ToUpper();


                lblTotalRubroAux.Text = Convert.ToDecimal(respuestaConsulta.detallesList[0].valorTotal.Replace(",", ".")).ToString("###,##0.00");
                txtTotalRubros.Text = Convert.ToDecimal(respuestaConsulta.detallesList[0].valorTotal.Replace(",", ".")).ToString("###,##0.00");
                double interes = Convert.ToDouble(respuestaConsulta.medidor.Replace(",", "."));
                double rubrosAux = Convert.ToDouble(respuestaConsulta.detallesList[0].valorTotal.Replace(",", "."));
                double total = rubrosAux - interes;
                txtValorInteres.Text = Convert.ToDecimal(respuestaConsulta.medidor.Replace(",", ".")).ToString("###,##0.00");
                txtTotalRubrosAux.Text = Convert.ToDecimal(total).ToString("###,##0.00");
                if (Convert.ToDecimal(lblValorComisionAUXValor.Text) > 0)
                {
                    txtTotalRubros.Text = Convert.ToDecimal(respuestaConsulta.detallesList[0].valorTotal.Replace(",", ".")).ToString("###,##0.00");
                    txtValorComision.Text = Convert.ToDecimal(lblValorComisionAUXValor.Text).ToString("###,##0.00");
                    txtTotalPagar.Text = Convert.ToDecimal(Convert.ToDecimal(txtTotalRubros.Text) + Convert.ToDecimal(txtValorComision.Text)).ToString("###,##0.00");

                }

            }
            else
            {
                log.Error("Ha ocurrido un error al momento de realizar la consulta. Mensaje de Error: " + sMsgError + " Proyecto: PrefecturaAzuay");
                OKMessageBox1.ShowMessage(sMsgError + "<br>" +
                        "Inténtelo nuevamente ", "INFORMACIÓN");

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CONSULTA DATOS", sMsgError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
               
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();


            log.Error("Ha ocurrido un error al momento de realizar la consulta. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: PrefecturaAzuay");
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

            if (!ds.Tables[0].Rows[0]["TIPO_IDENTIFICACION"].ToString().Equals("-1"))
                ddlTipoIdentificacion.SelectedValue = ds.Tables[0].Rows[0]["TIPO_IDENTIFICACION"].ToString();

            ddlTipoImpuesto.Enabled = false;

            if (ddlSocioEfectivo.SelectedValue == "N")
            {
                IVA(out sMensajeError, out sEtiqueta); //Carga el iva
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
                }
                else
                {
                    lblValorComisionAUXValor.Text = lblValorComisionAUX.Text;
                    txtValorComision.Text = lblValorComisionAUX.Text;
                    ddlPorcentajeIVA.SelectedValue = "0";
                }
            }
        }
    }

    protected void txtcedulaSocio_TextChanged(object sender, EventArgs e)
    {
        string ErrorCed;
        string MsgError, CodeError;

        ddlSocioEfectivo.SelectedIndex = 0;

        if (txtcedulaSocioEfectivo.Text == "2222222222" || txtcedulaSocioEfectivo.Text == "5555555555" || txtcedulaSocioEfectivo.Text == "6666666666" 
            | txtcedulaSocioEfectivo.Text == "7777777777" || txtcedulaSocioEfectivo.Text == "0000000000" || txtcedulaSocioEfectivo.Text == "9999999999999")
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

        ValidaCedulaRUC(txtcedulaSocioEfectivo.Text, out ErrorCed);
        if (ErrorCed.Length == 0)
        {
            generarDatos(txtcedulaSocioEfectivo.Text, out MsgError, out CodeError);           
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
            // txtcedulaSocio.Text = null;
        }
       txtTotalPagar.Text = Convert.ToDecimal(Convert.ToDecimal(txtTotalRubros.Text) + Convert.ToDecimal(txtValorComision.Text)).ToString();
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

            log.Error("Ha ocurrido un error al momento de recuperar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Prefectura del Azuay");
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

            log.Error("Ha ocurrido un error al momento de recuperar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: PrefecturaAzuay");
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

            log.Error("Ha ocurrido un error al momento de recuperar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: PrefecturaAzuay");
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
            log.Error("Ha ocurrido un error al momento de recuperar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: PrefecturaAzuay");
        }
    }

    protected void btNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("PrefecturaAzuayPago.aspx");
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



            log.Error("Ha ocurrido un error al momento de registrar la serie de los billetes: " + ex.Message + "Número Línea: " + linea + " Proyecto: PrefecturaAzuay");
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

            log.Error("Ha ocurrido un error al momento en el desglose: " + ex.Message + "Número Línea: " + linea + " Proyecto: PrefecturaAzuay");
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

           
            ModalPopupExtender6.Show();

            log.Error("Ha ocurrido un error al momento en el registo de serie: " + ex.Message + "Número Línea: " + linea + " Proyecto: PrefecturaAzuay");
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
    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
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

        //Secuencia para prefectura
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

        if (ddlTipoImpuesto.SelectedValue == "CLV")
            rubrosClave(sParametrosRubros, "D", out noPagar);
        else
            rubrosCedula(sParametrosRubros, "D", out noPagar);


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
        datosComision.sValorEfectivoOT = txtValorComision.Text;
        datosComision.sValorChequeOT = "0";
        datosComision.sObservacionesOT = "Contribuyente: " + txtClienteDebito.Text + " ID: " + txtCedulaDebito.Text + " Secuencia Pago: " + sSecuenciaPagoTransa;
        datosComision.sCodigoSucursalDestinoOT = "0";
        datosComision.sCodTransaOTElimina = "0";
        datosComision.dtDineroOT = null;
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

        new clsPagosReverso((objGeneral)Session["servidor"]).pagoDebitoCuenta(maquinaIP, "10701", "3000",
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
                    //(new clsEnvioNotificaciones((objGeneral)Session["servidor"])).sendMailSMSServicios(sMesajeCore, sRespuestaReverso, "Municipio Gualaceo", sSecuenciaPagoRespuesta, txtValorComision.Text, txtTotalRubros.Text, txtTotalPagar.Text,
                    //                                                        txtClienteDebito.Text, txtCedulaDebito.Text, lblCodigoSocioDebito.Text, sParametrosRubros, false);
                    SINOMessageBox1.ShowMessage("El Pago se realizo exitosamente. ¿Desea imprimir el comprobante?");
                }
                else
                {
                    log.Error("Ha ocurrido un error al momento de registrar el pago. " + sMesajeCore + " Proyecto: PrefecturaAzuay");
                    OKMessageBox1.ShowMessage("Ocurrió un error al hacer el pago por débito a la cuenta, INFORMAR AL SISTEMA", "ERROR DEL PAGO");
                }
            }
            else
            {
                if (sMesajeCore == "TRANSACCION OK")
                {
                    log.Info("Se produjo un error en PrefecturaAzuay. Se realiza reverso automatico. Proyecto: PrefecturaAzuay");
                    OKMessageBox1.ShowMessage("Se produjo un error en PrefecturaAzuay, intentelo más tarde.", "ERROR DEL PAGO");
                }
                else
                {
                    log.Error("Ha ocurrido un error al momento de registrar el pago. " + sMesajeCore + " Proyecto: PrefecturaAzuay");
                    OKMessageBox1.ShowMessage("Ocurrió un error al hacer el pago por débito a la cuenta, INFORMAR AL SISTEMA", "ERROR DEL PAGO");
                }
            }
        }
        else
        {
            log.Error("Ha ocurrido un error al momento de registrar el pago. MsgError vacio Proyecto: PrefecturaAzuay");
            OKMessageBox1.ShowMessage("Ocurrió un error al hacer el pago por débito a la cuenta, INFORMAR AL SISTEMA", "ERROR DEL PAGO");

        }
    }
    public void PagoEfectivo()
    {     
        try
        {
            GridView GVChildDet, GVChildDetSD;

            string sSecuenciaPago, sMensajeErrorFuncion, dtBJson = "", dtSerieJson = "", sJsonPago, sSecuenciaPagoTransa,
                   sNumBilletes, sNumBilletes50, datosTransaRevePago, datosComision, datosTransaccion, datosReverso, sMappedRespCode, sRetCode,
                   sRespuesta, sSecuenciaPagoRespuesta, sRespuestaReverso, comisionTrasa, comisionConcep, sActionCode, sMensajeCore;

            //Respuesta de Pago

            string MsgErr, sRespCode;

            string sMensajeError, sEtiqueta;

            decimal dvalordepositoaltadenominacion = 0, dvalordeposito50billete = 0, dvalordeposito100billete = 0;

            //Datos Conta
            //string lblCodigoProductoTN = "", lblCodigoTransaccionTN = "", lblCodigoConceptoTN = "";
            //string lblCodigoTransaccionOT = "", lblCodigoConceptoOT = "";
            //string lblCodigoTransaccionSI = "", lblCodigoConceptoSI = "";
            //string outCuentaDeposito = "", outValorComision = "";

            RubrosAPagar sParametrosJSON = new RubrosAPagar();
            List<rubrosPagar> sParametrosRubros = new List<rubrosPagar>();

            if (ddlTipoIdentificacion.SelectedValue != "CFI")
            {
                if (txtNombreSocioEfectivo.Text.Length == 0 || txtApellidosEfectivo.Text.Length == 0 || txtDireccionEfectivo.Text.Length == 0 || lblIdentificacionContribuyente.Text.Length == 0 ||
                     lblNombreContribuyente.Text.Length == 0 || ddlSocioEfectivo.SelectedValue == "0" || txtTelefonoEfectivo.Text.Length == 0 || txtEmailEfectivo.Text.Length == 0 ||
                     lblIdentificacionContribuyente.Text.Length == 0 || txtCelularEfectivo.Text.Length == 0 || txtcedulaSocioEfectivo.Text.Length == 0)
                {
                    if (txtNombreSocioEfectivo.Text.Length == 0)
                        txtNombreSocioEfectivo.BorderColor = System.Drawing.Color.Red;
                    else
                        txtNombreSocioEfectivo.BorderColor = System.Drawing.Color.Gray;

                    if (txtcedulaSocioEfectivo.Text.Length == 0)
                        txtcedulaSocioEfectivo.BorderColor = System.Drawing.Color.Red;
                    else
                        txtcedulaSocioEfectivo.BorderColor = System.Drawing.Color.Gray;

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
                    txtcedulaSocioEfectivo.BorderColor = System.Drawing.Color.Gray;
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

            //validaciones();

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
            if (lblValorComisionAUX.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe configurado el valor de la comisión.");
                return;
            }

            if (Convert.ToDecimal(txtTotalPagar.Text) != Convert.ToDecimal(txtValorRecibido.Text))
            {
                OKMessageBox1.ShowMessage("El Total a Pagar es diferente al Valor Recibido.");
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

            //verificar rubros seleccionados
            if (ddlTipoImpuesto.SelectedValue == "CLV")
                rubrosClave(sParametrosRubros, "E", out noPagar);
            else
                rubrosCedula(sParametrosRubros,"E", out noPagar);

            if (noPagar)
            {
                OKMessageBox1.ShowMessage("Según la normativa vigente no se puede realizar el pago en efectivo de un " + "<br>" + "servicio básico cuando la deuda sea superior a $76.00." + "<br>" +
                                            "El pago se debe hacer por APP o WEB" + "<br>" + "Realizar el pago con débito a la cuenta.", "INFORMACIÓN");
                TabPagoDebito.Enabled = true;
                TabPagoEfectivo.Enabled = false;
                chkDebito.Checked = true;
                return;
            }

            sParametrosJSON.rubros = sParametrosRubros;

            sJsonPago = encriptarJson(sParametrosJSON);

            if (sParametrosRubros.Count == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ningun rubro para el pago.");
                return;
            }

            GenerarSecuenciaPago(out sSecuenciaPagoTransa, out sMensajeErrorFuncion, out sEtiqueta);
            if (sMensajeErrorFuncion.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeErrorFuncion, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
                OKMessageBox1.ShowMessage("No existen las transacciones de la comisión. Por favor informar a sistemas.", "ERROR");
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
            if (txtSeleccionTipo.Text.Equals("CEDULA")) {
                sdatosTransa.sTipoID = "C";
            }
            else {
                sdatosTransa.sTipoID = txtSeleccionTipo.Text;
            }
            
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
            /*
             out string sActionCode, out string sMappedRespCode, out string sRespuesta, out string sSecuenciaPago, 
									out string sRespuestaReverso, out string MsgErr, out string sRespCode*/

            new clsPagosReverso((objGeneral)Session["servidor"]).pagoRevEntidades(maquinaIP, "10701", "1000",
                                                                          "2000", datosTransaRevePago, datosComision, datosTransaccion, datosReverso, dtSerieJson, dtBJson,
                                                                          sJsonPago, "", sSecuenciaPagoTransa, Convert.ToDouble(txtTotalPagar.Text), ((objUsario)Session["usuarios"]).SCodigoUser, txtReferencia.Text,
                                                                          out sActionCode, out sMappedRespCode, out sRespuesta, out sSecuenciaPagoRespuesta, out sRespuestaReverso, out MsgErr, out sRespCode, out sMensajeCore);
            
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
                        log.Error("Ha ocurrido un error al momento de registrar el pago. " + sMensajeCore + " Proyecto: PrefecturaAzuay");
                        OKMessageBox1.ShowMessage("Ocurrio un error, INFORMAR AL SISTEMA", "ERROR");
                    }
                }
                else
                {
                    if (sMensajeCore == "TRANSACCION OK")
                    {
                        log.Info("Se produjo un error en Prefectura Azuay. Se realiza reverso automatico. Proyecto: PrefecturaAzuay");
                        OKMessageBox1.ShowMessage("Se produjo un error se realizo el reverso automatico en Prefectura Azuay, intentelo más tarde.", "ERROR");
                    }
                    else
                    {
                        log.Error("Ha ocurrido un error al momento de registrar el pago. " + sMensajeCore + " Proyecto: PrefecturaAzuay");
                        OKMessageBox1.ShowMessage("Ocurrio un error, INFORMAR AL SISTEMA", "ERROR");
                    }
                }
            }
            else
            {
                log.Error("Ha ocurrido un error al momento de registrar el pago. MsgError vacio Proyecto: PrefecturaAzuay");
                OKMessageBox1.ShowMessage("Ocurrio un error, INFORMAR AL SISTEMA", "ERROR");

            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();



            log.Error("Ha ocurrido un error al momento de registrar el pago: " + ex.Message + "Número Línea: " + linea + " Proyecto: PrefecturaAzuay");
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
    public void rubrosCedula(List<rubrosPagar> sParametrosRubros, string tipo, out bool noPagar)
    {
        GridView GVChildDet, GVChildDetSD;

        string sSecuenciaPago, sMensajeErrorFuncion, sEtiqueta;

      
        noPagar = false;


        if (tipo.Equals("E"))
        {
            if (Convert.ToDecimal(txtTotalRubros.Text) > 76)
            {
                noPagar = true;
                return;
            }

        }
        if (!noPagar)
        {
            GenerarSecuencia("111", out sSecuenciaPago, out sMensajeErrorFuncion, out sEtiqueta);
            if (sMensajeErrorFuncion.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeErrorFuncion, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

            DateTime fechaHoy = DateTime.Today;
            string fechaFormateada = fechaHoy.ToString("yyyyMMdd");

            /*List<DetalleCabecera> ltsDetallePago = new List<DetalleCabecera>();
            ltsDetallePago = (List<DetalleCabecera>)Session["respuestaPrefectura"];

            foreach (DetalleCabecera item in ltsDetallePago)
            {
                rubrosPagar obj = new rubrosPagar();
                obj.DeudaId = item.codigo;
                obj.descripcion = "Tasa de Movilidad Ecológica y Sostenible";
                obj.descuento = item.descuento;
                obj.direccion = "Prefectura Azuay";
                obj.fecha = fechaFormateada;
                obj.impuestoID = item.impuestoIdentificador;
                obj.impuestoNom = "020609400";
                obj.iva = "0";
                obj.mora = "0";
                obj.multas = "0";
                obj.SolicitudId = "76";
                obj.Valor = item.valorTotal.Replace(",",".");
                sParametrosRubros.Add(obj);
            }*/

            log.Info("Inicia verificacion rubros::::");

            foreach (GridViewRow row in grdRubrosPrefectura.Rows)
            {
                log.Info("rowww::::");
                
                //int valor;
                //if (int.TryParse(((Label)row.FindControl("lblvalor")).Text, out valor) && valor > 0)
                //{
                    // Crear un objeto rubrosPagar para cada fila
                    log.Info("ifffff");
                    rubrosPagar obj = new rubrosPagar();

                    // Asignar los valores de los controles de la fila actual al objeto rubrosPagar
                    obj.DeudaId = ((Label)row.FindControl("lblCodigo")).Text;
                    obj.descripcion = ((Label)row.FindControl("lblDescripcion")).Text; 
                    obj.descuento = ((Label)row.FindControl("lblDescuento")).Text;
                    obj.direccion = "Prefectura Azuay";
                    obj.fecha = fechaFormateada;
                    obj.impuestoID = ((Label)row.FindControl("lblIdentificador")).Text;
                    obj.impuestoNom = "020609400";
                    obj.iva = "0";
                    obj.mora = ((Label)row.FindControl("lblInteres")).Text;
                    obj.multas = ((Label)row.FindControl("lblFecha")).Text;
                    obj.SolicitudId = "PLC";
                    obj.Valor = ((Label)row.FindControl("lblvalor")).Text; //((Label)grdRubrosPrefectura.Rows[0].FindControl("lblvalor")).Text; // Ajuste en Valor si es necesario

                    // Agregar el objeto rubrosPagar a la lista
                    sParametrosRubros.Add(obj);


                //}

            }

            //((Label)grdRubrosPrefectura.Rows[0].FindControl("lblvalor")).Text

            /*sParametrosRubros.Add(new rubrosPagar()
            {
                DeudaId = ((Label)grdRubrosPrefectura.Rows[0].FindControl("lblCodigo")).Text,
                descripcion = "Tasa de Movilidad Ecológica y Sostenible",
                descuento = ((Label)grdRubrosPrefectura.Rows[0].FindControl("lblDescuento")).Text,
                direccion = "Prefectura Azuay",
                fecha = fechaFormateada,
                impuestoID = ((Label)grdRubrosPrefectura.Rows[0].FindControl("lblIdentificador")).Text,
                impuestoNom = "020609400",
                iva = "0",
                mora = "0",
                multas = "0",
                SolicitudId = "PLC",
                Valor = Convert.ToInt32(Math.Round(Convert.ToDecimal(txtTotalRubros.Text))).ToString()

            });*/
        }

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        string sError="";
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
            Panel5.Style.Add("display", "");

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
                OKMessageBox1.ShowMessage(sPv_Error,"ERROR");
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
    public void rubrosClave(List<rubrosPagar> sParametrosRubros, string tipo, out bool noPagar)
    {

        string sSecuenciaPago = "";
        string sMensajeErrorFuncion = "";
        string sEtiqueta = "";
        noPagar =false;


        if (tipo.Equals("E"))
        {
            if ( Convert.ToDecimal(txtTotalRubros.Text) > 76)
            {
                noPagar = true;
                return;
            }

        }
        if (!noPagar)
        {
            GenerarSecuencia("111", out sSecuenciaPago, out sMensajeErrorFuncion, out sEtiqueta);
            if (sMensajeErrorFuncion.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeErrorFuncion, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

            DateTime fechaHoy = DateTime.Today;
            string fechaFormateada = fechaHoy.ToString("yyyyMMdd");

            /*List<DetalleCabecera> ltsDetallePago = new List<DetalleCabecera>();
            ltsDetallePago = (List<DetalleCabecera>)Session["respuestaPrefectura"];

            foreach (DetalleCabecera item in ltsDetallePago)
            {
                rubrosPagar obj = new rubrosPagar();
                obj.DeudaId = item.codigo;
                obj.descripcion = "Tasa de Movilidad Ecológica y Sostenible";
                obj.descuento = item.descuento;
                obj.direccion = "Prefectura Azuay";
                obj.fecha = fechaFormateada;
                obj.impuestoID = item.impuestoIdentificador;
                obj.impuestoNom = "020609400";
                obj.iva = "0";
                obj.mora = "0";
                obj.multas = "0";
                obj.SolicitudId = "76";
                obj.Valor = item.valorTotal.Replace(",",".");
                sParametrosRubros.Add(obj);
            }*/

            foreach (GridViewRow row in grdRubrosPrefectura.Rows)
            {
                int valor;
                if (int.TryParse(((Label)row.FindControl("lblvalor")).Text, out valor) && valor > 0)
                {
                    // Crear un objeto rubrosPagar para cada fila
                    rubrosPagar obj = new rubrosPagar();

                    // Asignar los valores de los controles de la fila actual al objeto rubrosPagar
                    obj.DeudaId = ((Label)row.FindControl("lblCodigo")).Text;
                    obj.descripcion = ((Label)row.FindControl("lblDescripcion")).Text;
                    obj.descuento = ((Label)row.FindControl("lblDescuento")).Text;
                    obj.direccion = "Prefectura Azuay";
                    obj.fecha = fechaFormateada;
                    obj.impuestoID = ((Label)row.FindControl("lblIdentificador")).Text;
                    obj.impuestoNom = "020609400";
                    obj.iva = "0";
                    obj.mora = ((Label)row.FindControl("lblInteres")).Text;
                    obj.multas = ((Label)row.FindControl("lblFecha")).Text;
                    obj.SolicitudId = "PLC";
                    obj.Valor = ((Label)row.FindControl("lblvalor")).Text; //((Label)grdRubrosPrefectura.Rows[0].FindControl("lblvalor")).Text; // Ajuste en Valor si es necesario

                    // Agregar el objeto rubrosPagar a la lista
                    sParametrosRubros.Add(obj);


                }

            }


            /*sParametrosRubros.Add(new rubrosPagar()
            {
                DeudaId = ((Label)grdRubrosPrefectura.Rows[0].FindControl("lblCodigo")).Text,
                descripcion = "Tasa de Movilidad Ecológica y Sostenible",
                descuento = ((Label)grdRubrosPrefectura.Rows[0].FindControl("lblDescuento")).Text,
                direccion = "Prefectura Azuay",
                fecha = fechaFormateada,
                impuestoID = ((Label)grdRubrosPrefectura.Rows[0].FindControl("lblIdentificador")).Text,
                impuestoNom = "020609400",
                iva = "0",
                mora = "0",
                multas = "0",
                SolicitudId = sSecuenciaPago,
                Valor = ((Label)grdRubrosPrefectura.Rows[0].FindControl("lblvalor")).Text
            });*/

        }

    }

    public String encriptarJson(Object clase)
    {

        var sDatosTransaccion = new JavaScriptSerializer().Serialize(clase);
        var plainTextBytesTran = System.Text.Encoding.UTF8.GetBytes(sDatosTransaccion);
        string JsonDatosTransaccion = System.Convert.ToBase64String(plainTextBytesTran);

        return JsonDatosTransaccion;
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

            log.Error("Ha ocurrido un error al momento de cargar las transacciones: " + ex.Message + "Número Línea: " + linea + " Proyecto: PrefecturaAzuay");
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

                log.Info(((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblSecuenciaPagoGRDREGPAG")).Text);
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

                        btnConsultar.Visible = false;
                        btnGuardarPago.Visible = false;
                        btnRegBilletes.Visible = false;
                        btnImprimir.Visible = true;

                        TabContainer1.ActiveTabIndex = 0;

                    }
                    else
                    {
                        
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DETALLE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DETALLE");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DETALLE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DETALLE");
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


                log.Error("Ha ocurrido un error al momento de revisar el detalle: " + ex.Message + "Número Línea: " + linea + " Proyecto: PrefecturaAzuay");
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    private void GenerarSecuencia(string sEntidad, out string sSecuencia, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sSecuencia = "";
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsConsultaPagoServicios(objGen)).Secuencia(sEntidad, out sPVError, out sError));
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
            log.Error("Ha ocurrido un error al momento de generar la secuencia: " + ex.Message + "Número Línea: " + linea + " Proyecto: PrefecturaAzuy");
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
            log.Error("Ha ocurrido un error al momento de generar la secuencia: " + ex.Message + "Número Línea: " + linea + " Proyecto: PrefecturaAzuay");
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

            log.Error("Ha ocurrido un error al momento de registrar $100.00: " + ex.Message + "Número Línea: " + linea + " Proyecto: PrefecturaAzuay");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR REGISTROS BILLETES $100.00", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesglose.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : GENERAR REGISTROS BILLETES $100.00";

                return;
            }
            else
            {

                lblMensajeDesglose.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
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

            //lblMensajeDesglose.Text = "Exception : GENERAR REGISTROS BILLETES 50 <br>";

            log.Error("Ha ocurrido un error al momento de registrar $50.00: " + ex.Message + "Número Línea: " + linea + " Proyecto: PrefecturaAzuay");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR REGISTROS BILLETES $50", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesglose.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : GENERAR REGISTROS BILLETES $50";

                return;
            }
            else
            {

                lblMensajeDesglose.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }
    protected void txtNumeroBilletes100_TextChanged(object sender, EventArgs e)
    {
        btnGenerarFilas_Click(null, null);
    }
    protected void txtNumeroBilletes50_TextChanged(object sender, EventArgs e)
    {
        btnGenerarFilas50_Click(null, null);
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
            //txtTotalPagar.Text = Convert.ToDecimal(Convert.ToDecimal(txtTotalRubros.Text) + sValorComision).ToString();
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

           

            log.Error("ELIMINAR DETALLE DENOMINACION: " + ex.Message + "Número Línea: " + linea + " Proyecto: PrefecturaAzuay");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            

            log.Error("ELIMINAR DETALLE DENOMINACION: " + ex.Message + "Número Línea: " + linea + " Proyecto: PrefecturaAzuay");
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

    private void institucionesNormativa(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPVError, sError;

        DataTable dtrubros= new DataTable();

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

                if (Convert.ToDecimal(txtTotalRubros.Text) > 0)
                {
                    txtValorComision.Text = outValorComision;
                    txtTotalPagar.Text = Convert.ToDecimal(Convert.ToDecimal(txtTotalRubros.Text) + Convert.ToDecimal(txtValorComision.Text)).ToString("###,##0.00");

                }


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


            log.Error("Ha ocurrido un error al momento de realizar la consulta. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: PrefecturaAzuay");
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
            txtcedulaSocioEfectivo.Text = "";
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

                if (Convert.ToDecimal(txtTotalRubros.Text) > 0)
                {
                    txtValorComision.Text = outValorComision;
                    txtTotalPagar.Text = Convert.ToDecimal(Convert.ToDecimal(txtTotalRubros.Text) + Convert.ToDecimal(txtValorComision.Text)).ToString("###,##0.00");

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


            log.Error("Ha ocurrido un error al momento de realizar la consulta. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: PrefecturaAzuay");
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


            //string nombreDeudor = "";
            //string cedulaDeudor = "";

            /*if (Session["nombreDeudor"] != null && Session["cedulaDeudor"] != null) 
            {
                nombreDeudor = Session["nombreDeudor"].ToString();
                cedulaDeudor = Session["cedulaDeudor"].ToString();
            }
            else
            {
                nombreDeudor = ds.Tables[0].Rows[0]["nombre_contribuyente"].ToString();
                cedulaDeudor = ds.Tables[0].Rows[0]["id_contribuyente"].ToString();
            }*/

            //log.Error("VALORES: " + Convert.ToDecimal(ds.Tables[0].Rows[0]["total_rubros"].ToString().Replace(",", ".")));
            //log.Error("MORA: " + Convert.ToDecimal(ds.Tables[1].Rows[0]["mora"].ToString().Replace(",", ".")));

            //decimal totalRubros = Convert.ToDecimal(ds.Tables[0].Rows[0]["total_rubros"].ToString().Replace(",", "."));
            //decimal interesGenerado = Convert.ToDecimal(ds.Tables[1].Rows[0]["mora"].ToString().Replace(",", "."));
            //decimal rubrosSinInteres = totalRubros - interesGenerado;

            string s;
            List<string> L = new List<string>();

            s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);//elije recibo en TMU
            L.Add(s);

            s = ("                          " + obj.SNomEmp);
            L.Add(s);

            s = ("                COMPROBANTE DE PAGO DE SERVICIOS ");
            L.Add(s);
            s = ("                  GOBIERNO PROVINCIAL DEL AZUAY");
            L.Add(s);

            s = "";
            L.Add(s);

            s = (" Cliente: " + ds.Tables[0].Rows[0]["NOMBRE_PROPIETARIO"].ToString());
            L.Add(s);

            s = (" Cedula/RUC: " + ds.Tables[0].Rows[0]["ID_PROPIETARIO"].ToString());
            L.Add(s);

            s = (" Fecha de pago: " + ds.Tables[0].Rows[0]["fecha_registro"].ToString());
            L.Add(s);

            s = "";
            L.Add(s);

            s = ("                     ****** DETALLE ******");
            L.Add(s);

            s = ("      PLACA         |    ANIO      |      VALOR    ");
            L.Add(s);

            for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
            {
                s = ("    " + ds.Tables[1].Rows[i]["referencia"].ToString().PadRight(9) + "       | " + ds.Tables[1].Rows[i]["multa"].ToString().PadLeft(8).PadRight(12) + "  | " + ds.Tables[1].Rows[i]["valor_adeudado"].ToString().PadLeft(9));
                L.Add(s);

                s = "";
                s = (" Descripcion: " + ds.Tables[1].Rows[i]["descripcion"].ToString().PadRight(9));
                L.Add(s);

            }

            s = "";
            L.Add(s);
            s = (" TOTAL RUBROS:       " + ds.Tables[0].Rows[0]["total_rubros"].ToString().PadLeft(7));
            L.Add(s);
            s = (" COMISION:           " + ds.Tables[0].Rows[0]["comision"].ToString().PadLeft(7));
            L.Add(s);
            s = (" TOTAL CANCELADO:    " + ds.Tables[0].Rows[0]["total_pagar"].ToString().PadLeft(7));
            L.Add(s);



            s = "";
            L.Add(s);

            s = "";
            L.Add(s);

            s = ("                  __________________________");
            L.Add(s);
            s = ("                       Cajero(a) ---");
            L.Add(s);
            s = ("             " + ds.Tables[0].Rows[0]["nombre_usuario"].ToString());
            L.Add(s);

            s = ("");
            L.Add(s);

            s = (" ------------------------------");
            L.Add(s);
            s = ("");
            L.Add(s);
            s = ("             Este comprobante es valido para");
            L.Add(s);
            s = ("         tramites del Gobierno Provincial del Azuay.");
            L.Add(s);
            s = ("");
            L.Add(s);

            s = ("");
            L.Add(s);

            s = ("               ~~~~~GRACIAS POR SU PAGO~~~~~");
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


            log.Error("Ha ocurrido un error al momento de imprimir el comprobante: " + ex.Message + "Número Línea: " + linea + " Proyecto: PrefecturaAzuay");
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
        string fic = @"c:\tmpo\GPA_" + sIP + ".txt";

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
}
  