using CapaDatosExtremeMediator;
using CapaDatosObjetos;
using CapaDatosPagoServicios;
using CapaDeDatos;
using CapaDeValidacion;
using CapaSPI;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Neodynamic.SDK.Web;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class BanRed_TransferenciasExternas : System.Web.UI.Page
{
    string sError, sMensajeErrorAUDI, sMensajeAUDI, sEtiquetaAUDI, sCodigoErrorAUDI, sPVError;
    const string CODIGO_OPCION = "BR_TRANS_EXTER";
    const string PRINTER_COMMANDS = "-PrinterCommands";
    string maquinaIP = ConfigurationManager.AppSettings["canalVentanilla"];
    clsValidacionConsultasEM ejecutaConsultasEM = new clsValidacionConsultasEM();
    r2d2 r = new r2d2();

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    protected void Page_Load(object sender, EventArgs e)
    {
      //  OKMessageBoxLCIMP.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(ombLCIMP_OkButtonPressed);
        OKMessageBox4.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OkButtonPressed);

        preparaImpresionComandos();
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            btnNuevo.Visible = true;

            Panel1.Style.Add("display", "none");
            Panel5.Style.Add("display", "none");

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            txtFecha.Text = System.DateTime.Now.ToString();
            txtValorTransferir.Text = "0";
            txtTotalTransferir.Text = "0";
            //txtMoneda.Focus();

            CargarInstituciones();

            //cmdImprimir.Visible = false;


            //***CARGAR SPI1
            //CargarOrigOrdeSPI();
            //CargarConcepOrdeSPI();
            //CargarTiposInstituciones();
            CargarTipoCuentas();
            //obtenerConta();
            string valorComision, sMensajeError, sEtiqueta;
            ejecutaConsultasEM.cosultaComisiones("103", "2", out valorComision, out sMensajeError, out sEtiqueta, (objGeneral)Session["servidor"]);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
            txtValorComision.Text = valorComision;
        }
    }

    private void preparaImpresionComandos()
    {
        if (WebClientPrint.ProcessPrintJob(Request))
        {

            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);


            //Create a ClientPrintJob and send it back to the client!
            ClientPrintJob cpj = new ClientPrintJob();
            //set ESC/POS commands to print...
            HttpApplicationState app = HttpContext.Current.Application;
            object printerCommands = app[PRINTER_COMMANDS];
            cpj.PrinterCommands = printerCommands.ToString();
            cpj.FormatHexValues = true;

            //set client printer...
            if (useDefaultPrinter || printerName == "null")
                cpj.ClientPrinter = new DefaultPrinter();
            else
                cpj.ClientPrinter = new InstalledPrinter(printerName);
            //send it...
            cpj.SendToClient(Response);

        }
    }
    void omb_OkButtonPressed(object sender, EventArgs args)
    {
        if (lblLicitud.Text == "S")
            OKMessageBoxLCIMP.ShowMessage("Tiene licitud de fondos.");
    }

    //void ombLCIMP_OkButtonPressed(object sender, EventArgs args)
    //{
    //    string sEfectivo = "S", sCheque = "N";
    //    string url = "../Impresiones/rptImprConcep.aspx?sNumC=" + txtNoCuenta.Text + "&sProd=" + cmbProducto.SelectedValue + "&sMod=" + "1" + "&sCodSocio=" + lblCodigoSocio.Text + "&sSaldoTransa=" + txtValorTransferir.Text + "&sConcepto=" + "SolicitudSpi" + "&sCodTransa=D" + "&sEfectivo=" + sEfectivo + "&sCheque=" + sCheque + "&sSecuenciaLicitud=" + lblSecuenciaLicitud.Text;
    //    IframeLICIFONDOS.Attributes["src"] = url;
    //    ModalPopupExtenderLICIFONDOS.Show();
    //}
    //protected void txtMoneda_TextChanged(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        cmbMoneda.SelectedValue = txtMoneda.Text;
    //        lblMenMoneda.Text = "";
    //        txtTipoPersona.Focus();
    //    }
    //    catch
    //    {
    //        lblMenMoneda.Text = "No Existe la Moneda " + txtMoneda.Text;
    //        cmbMoneda_SelectedIndexChanged(null, null);
    //        txtMoneda.Focus();
    //    }
    //}
    //protected void cmbMoneda_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    txtMoneda.Text = cmbMoneda.SelectedValue.ToString();
    //}
    //protected void txtTipoPersona_TextChanged(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        cmbTipoPersona.SelectedValue = txtTipoPersona.Text;
    //        cmbTipoPersona_SelectedIndexChanged(null, null);
    //        lblTipoPersona.Text = "";
    //        txtProducto.Focus();
    //    }
    //    catch
    //    {
    //        lblTipoPersona.Text = "No Existe la Persona " + txtTipoPersona.Text;
    //        cmbTipoPersona_SelectedIndexChanged(null, null);
    //        txtTipoPersona.Focus();
    //    }
    //}
    //protected void cargarProductos(object sender, EventArgs e)
    //{        
    //    objUsario objUse = (objUsario)Session["usuarios"];
    //    objGeneral objGen = (objGeneral)Session["servidor"];
    //    DataSet dt = (new clsInformacion(objGen)).CargarProductoOrigen("1", "1", objUse.SCodigoEmp, out sError);
    //    cmbProducto.DataTextField = "descripcion";
    //    cmbProducto.DataValueField = "codigo_producto";
    //    cmbProducto.DataSource = dt.Tables[0];
    //    cmbProducto.DataBind();
    //    txtProducto.Text = cmbProducto.SelectedValue.ToString();
    //    //cmbProducto_SelectedIndexChanged(null, null);
    //}
    //protected void cmbProducto_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    txtProducto.Text = cmbProducto.SelectedValue.ToString();
        
    //}
    //protected void cmbCodigoTRX_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    txtCodigoTRX.Text = cmbCodigoTRX.SelectedValue.ToString();
    //    objUsario objUse = (objUsario)Session["usuarios"];
    //    objGeneral objGen = (objGeneral)Session["servidor"];
    //    DataSet dt = (new clsInformacion(objGen)).CargarP_CONCEPTOS_TRANSACCIONOrigen(objUse.SCodigoEmp, txtMoneda.Text, txtTipoPersona.Text,
    //                                                                    txtProducto.Text, txtCodigoTRX.Text, out sError);
    //    cmbConceptoTRX.DataTextField = "descripcion";
    //    cmbConceptoTRX.DataValueField = "codigo_concepto";
    //    cmbConceptoTRX.DataSource = dt.Tables[0];
    //    cmbConceptoTRX.DataBind();
    //    cmbConceptoTRX_SelectedIndexChanged(null, null);
    //}
    //protected void cmbConceptoTRX_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    txtConceptoTRX.Text = cmbConceptoTRX.SelectedValue.ToString();
    //}
    //protected void txtProducto_TextChanged(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        cmbProducto.SelectedValue = txtProducto.Text;
    //        cmbProducto_SelectedIndexChanged(null, null);
    //        lblProducto.Text = "";
    //     //   txtCodigoTRX.Focus();
    //    }
    //    catch
    //    {
    //        //lblTipoPersona.Text = "No Existe la Producto " + txtProducto.Text;
    //        cmbProducto_SelectedIndexChanged(null, null);
    //        txtProducto.Focus();
    //    }
    //}
    //protected void txtCodigoTRX_TextChanged(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        cmbCodigoTRX.SelectedValue = txtCodigoTRX.Text;
    //        cmbCodigoTRX_SelectedIndexChanged(null, null);
    //        lblCodigoTRX.Text = "";
    //        txtCodigoTRX.Focus();
    //    }
    //    catch
    //    {
    //        lblCodigoTRX.Text = "No Existe la Transferencia " + txtCodigoTRX.Text;
    //        cmbCodigoTRX_SelectedIndexChanged(null, null);
    //        txtConceptoTRX.Focus();
    //    }
    //}
    //protected void txtConceptoTRX_TextChanged(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        cmbConceptoTRX.SelectedValue = txtConceptoTRX.Text;
    //        cmbConceptoTRX_SelectedIndexChanged(null, null);
    //        lblConceptoTRX.Text = "";
    //        txtNoCuenta.Focus();
    //    }
    //    catch
    //    {
    //        lblConceptoTRX.Text = "No Existe la Concepto " + txtConceptoTRX.Text;
    //        cmbConceptoTRX_SelectedIndexChanged(null, null);
    //        txtConceptoTRX.Focus();
    //    }
    //}
    //protected void ddlOriOrdenPago_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    txtCodOriOrdenPago.Text = ddlOriOrdenPago.SelectedValue;
    //}
    protected void btnBuscaIns_Click(object sender, EventArgs e)
    {
        ModalPopupExtender2.Show();
    }

    protected void ddlTipCuentas_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodTipCuenta.Text = ddlTipCuentas.SelectedValue;
    }
    protected void ddlInstitucion_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodInstitucion.Text = ddlInstitucion.SelectedValue;
    }   
    protected void Button1_Click(object sender, EventArgs e)
    {
        if (txtNoCuenta.Text.Trim().Length == 0)
        {
            txtNombreCuenta.Text = "";
            txtNorLibreta.Text = "";
            txtCliente.Text = "";
            txtCedula.Text = "";
            txtSaldoDisponible.Text = "";
            txtTotal.Text = "";
            Panel1.Style.Add("display", "none");
            Panel5.Style.Add("display", "none");
        }

        try
        {
            string sMensajeria, sPv_Error;
            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).Cargar_Cuenta_Socio("1", "1",
                                                                                    "1", ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                    txtNoCuenta.Text, out sMensajeria, out sPv_Error, out sError);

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
                cmdNuevo_Click(null, null);
                return;
            }
            if (dt.Tables[0].Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : CUENTA NO ENCONTRADA");
                cmdNuevo_Click(null, null);
                return;
            }
            txtNombreCuenta.Text = dt.Tables[0].Rows[0]["cuen_nombre"].ToString();
            txtNorLibreta.Text = dt.Tables[0].Rows[0]["cuen_numero_libreta"].ToString();
            txtCliente.Text = dt.Tables[0].Rows[0]["nombres_socio"].ToString();
            txtCedula.Text = dt.Tables[0].Rows[0]["mcli_numero_id"].ToString();
            txtSaldoDisponible.Text = dt.Tables[0].Rows[0]["cuen_saldo_disp"].ToString();
            txtTotal.Text = dt.Tables[0].Rows[0]["cuen_saldo_total"].ToString();
            lblCodigoSocio.Text = dt.Tables[0].Rows[0]["codigo_socio"].ToString();
            txtTelefono.Text = dt.Tables[0].Rows[0]["numero_celular"].ToString();
            txtMail.Text = dt.Tables[0].Rows[0]["email"].ToString();
            Panel1.Style.Add("display", "");
            Panel5.Style.Add("display", "");

          //  btnGrabar.Style.Add("display", "");

            cmdImprimir.Visible = false;
            cmdImprimirPDF.Visible = false;
        }
        catch (Exception ee)
        {
            txtNombreCuenta.Text = "";
            txtNorLibreta.Text = "";
            txtCliente.Text = sError;
            txtCedula.Text = "";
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
    protected void grdBusqueda_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            try
            {
                lblTotal.Text = "Valor Transferido:";
                int rowNum = int.Parse(e.CommandArgument.ToString());
                string sCodigoMovi = ((Label)grdBusqueda.Rows[rowNum].FindControl("lblCodMoviGRD")).Text;
                string sMovNumeroCom = ((Label)grdBusqueda.Rows[rowNum].FindControl("lblMovNumComGRD")).Text;

               DataSet dt = (new clsConsultaPagoDirecto((objGeneral)Session["servidor"])).Cargar_Datos_Transferencia(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoMovi, sMovNumeroCom, out sError);
                if (sError.Length == 0)
                {
                    /*******DATOS ORIGEN******/
                    txtCodigo.Text = dt.Tables[0].Rows[0]["CODIGO_MOVIMIENTO"].ToString();
                    txtFecha.Text = dt.Tables[0].Rows[0]["MOVI_FECHA_TRANSA"].ToString();

                    //txtMoneda.Text = dt.Tables[0].Rows[0]["CODIGO_MONEDA"].ToString();
                    //txtMoneda_TextChanged(null, null);
                    //txtTipoPersona.Text = dt.Tables[0].Rows[0]["CODIGO_TIPO_CLI"].ToString();
                    //txtTipoPersona_TextChanged(null, null);
                    //txtProducto.Text = dt.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString();
                    //txtProducto_TextChanged(null, null);
                    //txtCodigoTRX.Text = dt.Tables[0].Rows[0]["CODIGO_TRANSACCION"].ToString();
                    //txtCodigoTRX_TextChanged(null, null);
                    //txtConceptoTRX.Text = dt.Tables[0].Rows[0]["CODIGO_CONCEPTO"].ToString();
                    //txtConceptoTRX_TextChanged(null, null);
                    txtNoCuenta.Text = dt.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();

                    Button1_Click(null, null);

                    txtNorComrobante.Text = dt.Tables[0].Rows[0]["MOVI_NUMERO_COMPROB"].ToString();
                    txtValorTransferir.Text = dt.Tables[0].Rows[0]["MOVI_TOTAL_EFEC"].ToString();
                    txtObservacion.Text = dt.Tables[0].Rows[0]["MOVI_OBSERVAC"].ToString();
                    txtTotalTransferir.Text = dt.Tables[0].Rows[0]["MOVI_TOTAL_EFEC"].ToString();



                    /******DATOS DESTINO*****************/

                    //ddlOriOrdenPago.SelectedValue = dt.Tables[0].Rows[0]["ORIGEN_ORDEN_PAGO"].ToString();
                    //ddlOriOrdenPago_SelectedIndexChanged(null, null);

                    //ddlConcepOrdenPago.SelectedValue = dt.Tables[0].Rows[0]["CONCEPTO_ORDEN_PAGO"].ToString();
                    //ddlConcepOrdenPago_SelectedIndexChanged(null, null);

                    //ddlTipInsFinan.SelectedValue = dt.Tables[0].Rows[0]["TIPO_INSTITUCION_FINANCIERA"].ToString();
                    //ddlTipInsFinan_SelectedIndexChanged(null, null);

                    ddlInstitucion.SelectedValue = dt.Tables[0].Rows[0]["CODIGO_BANCO"].ToString();
                    ddlInstitucion_SelectedIndexChanged(null, null);

                    ddlTipCuentas.SelectedValue = dt.Tables[0].Rows[0]["TIPCUE_DEP"].ToString();
                    ddlTipCuentas_SelectedIndexChanged(null, null);

                    txtCtaInsFinan.Text = dt.Tables[0].Rows[0]["CUENTA_DEP"].ToString();

                    txtCliCtaInsFinan.Text = dt.Tables[0].Rows[0]["DUENIO_DEP"].ToString();

                    txtIDDestino.Text = dt.Tables[0].Rows[0]["CEDULA_DESTINO"].ToString();

                    txtNorComrobante.Attributes.Add("readonly", "readonly");
                    txtValorTransferir.Attributes.Add("readonly", "readonly");
                    txtObservacion.Attributes.Add("readonly", "readonly");


                    Panel2.Enabled = false;
                    Panel3.Enabled = false;


                    btnSocio.Style.Add("display", "none");
                    //btnGrabar.Style.Add("display", "none");
                    //cmdNuevo.Style.Add("display", "");
                    cmdImprimir.Visible = true;
                    cmdImprimirPDF.Visible = true;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR DATOS");
                    btnSocio.Style.Add("display", "none");
                ///    btnGrabar.Style.Add("display", "none");
                    cmdNuevo.Style.Add("display", "");
                }
            }
            catch (Exception ex)
            {
                btnSocio.Style.Add("display", "none");
                btnGrabar.Style.Add("display", "none");
                cmdNuevo.Style.Add("display", "");

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
    }
    protected void grdBusquedaInsituciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                ddlInstitucion.SelectedValue = ((Label)grdBusquedaInsituciones.Rows[rowNum].FindControl("lblCtaCorrienteGRDINS")).Text;
                ddlInstitucion_SelectedIndexChanged(null, null);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR INSTITUCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR INSTITUCIONES");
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
    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsConsultaPagoDirecto(objGen)).BuscaInstituciones(txtNomBusInsFinanciera.Text, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdBusquedaInsituciones.DataSource = dt.Tables[0];
                    grdBusquedaInsituciones.DataBind();

                    ModalPopupExtender2.Show();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSCAR INSTITUCIONES SPI1", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSCAR INSTITUCIONES SPI1");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR INSTITUCIONES SPI1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR INSTITUCIONES SPI1");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR INSTITUCIONES SPI1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR INSTITUCIONES SPI1");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void cmdNuevo_Click(object sender, EventArgs e)
    {
        nuevo();        

    }
    protected void btnBusTran_Click(object sender, EventArgs e)
    {
        Buscar();
    }

    void Buscar()
    {
        try
        {
            DataSet dt = (new clsConsultaPagoDirecto((objGeneral)Session["servidor"])).Cargar_Lista_Transferencia(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, out sError);
            if (sError.Length == 0)
            {
                grdBusqueda.DataSource = dt.Tables[0];
                grdBusqueda.DataBind();

                ModalPopupExtender3.Show();
            }
            else
            {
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSQUEDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
    void CargarInstituciones()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsConsultaPagoDirecto(objGen)).Instituciones(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdBusquedaInsituciones.DataSource = dt.Tables[0];
                    grdBusquedaInsituciones.DataBind();

                    ddlInstitucion.DataValueField = "ENT";
                    ddlInstitucion.DataTextField = "NOMBRE";
                    ddlInstitucion.DataSource = dt.Tables[0];
                    ddlInstitucion.DataBind();

                    ddlInstitucion_SelectedIndexChanged(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: LISTAR INSTITUCIONES SPI1", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR INSTITUCIONES SPI1");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: LISTAR INSTITUCIONES SPI1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR INSTITUCIONES SPI1");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR INSTITUCIONES SPI1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR INSTITUCIONES SPI1");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void GenerarSecuenciaPD(out string sSecuencia)
    {
        string sPVError, sError;

        sSecuencia = "";       

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsConsultaPagoDirecto(objGen)).getSecuencialPagoDirecto(out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sSecuencia = ds.Tables[0].Rows[0]["SECUENCIA"].ToString();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: LISTAR TIPO CUENTAS SPI1", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR TIPO CUENTAS SPI1");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: LISTAR TIPO CUENTAS SPI1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR TIPO CUENTAS SPI1");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR TIPO CUENTAS SPI1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR TIPO CUENTAS SPI1");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarTipoCuentas()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsConsultaPagoDirecto(objGen)).ListarTipCuentasFian(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {

                    ddlTipCuentas.DataValueField = "DESC";
                    ddlTipCuentas.DataTextField = "NOMBRE";
                    ddlTipCuentas.DataSource = dt.Tables[0];
                    ddlTipCuentas.DataBind();

                    ddlTipCuentas_SelectedIndexChanged(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: LISTAR TIPO CUENTAS SPI1", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR TIPO CUENTAS SPI1");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: LISTAR TIPO CUENTAS SPI1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR TIPO CUENTAS SPI1");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR TIPO CUENTAS SPI1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR TIPO CUENTAS SPI1");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    void nuevo()
    {
        txtCodigo.Text = "";

        txtNoCuenta.Text = "";
        txtNombreCuenta.Text = "";
        txtNorLibreta.Text = "";
        txtCliente.Text = "";
        txtCedula.Text = "";
        txtSaldoDisponible.Text = "";
        txtTotal.Text = "";
        //cmbMoneda.SelectedIndex = 0;
        //cmbMoneda_SelectedIndexChanged(null, null);
        //cmbTipoPersona.SelectedValue = "1";
        //cmbTipoPersona_SelectedIndexChanged(null, null);

        txtSecuencial.Text = "";

        txtNorComrobante.Text = "";
        txtObservacion.Text = "";
        txtValorTransferir.Text = "0";
        txtTotalTransferir.Text = "0";

        txtNorComrobante.Attributes.Remove("readonly");
        txtValorTransferir.Attributes.Remove("readonly");
        txtObservacion.Attributes.Remove("readonly");
        btnSocio.Style.Add("display", "");

        Panel2.Enabled = true;
        Panel3.Enabled = true;
        cmdNuevo.Style.Add("display", "none");
        Panel1.Style.Add("display", "none");
        Panel5.Style.Add("display", "none");

    }

    private void descripcionError(string codError, out string sMensajeError, out string sEtiqueta, out string sErrorDescripcion)
    {
        sEtiqueta = "";
        sMensajeError = "";
        sErrorDescripcion = "";
        string sPVError, sError, serror;
        try
        {

            DataSet dsCuentas = (new clsConsultaPagoDirecto((objGeneral)Session["servidor"])).errorDescripcion(codError, out sError, out serror, out sPVError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                    sErrorDescripcion = serror;
                else
                {
                    sEtiqueta = "ERROR";
                    sMensajeError = "Ocurrió un error en BANRED, por favor inténtelo nuevamente.";
                    log.Error("Ocurrió un error al obtener error de banred" + sPVError + " Proyecto: PagoDirecto." + codError);
                }
            }
            else
            {
                sEtiqueta = "ERROR";
                sMensajeError = "Ocurrió un error en BANRED, por favor inténtelo nuevamente";
                log.Error("Ocurrió un error al obtener error de banred" + sError + " Proyecto: PagoDirecto.");
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "ERROR";
            sMensajeError = "Ocurrió un error por favor inténtelo nuevamente";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR PAGO DIRECTO", "Ocurrio Error en la consulta", out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage("Ocurrió un error por favor inténtelo nuevamente.", "ERROR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage("Ocurrió un error por favor inténtelo nuevamente.", "ERROR");
                return;
            }         
        }
    }

    protected void btnGrabar_Click(object sender, EventArgs e)
    {
        string numComprobanteConsulta, numComprobanteTransa, sRetCode, sMensajeCore, sMappedRespCode, sMsgErr, sRespuestaReverso,
            sRetCodeTrf, sMensajeCoreTrf, sMappedRespCodeTrf, sMsgErrTrf , sRespuestaReversoTrf, sNumTrans,
            sRetCodeRevTrf, sMensajeCoreRevTrf, sMappedRespCodeRevTrf, sMsgErrRevTrf, sRespuestaReversoRevTrf, sCodTRansaccionRevTrf,
            sCodTRansaccion, sCodTRansaccionTrf,  sMensajeError, sEtiqueta, sErrorDescripcion,
            phoneRecTrama, nomRecTrama, phoneRecTramaTrf, nomRecTramaTrf, idMgeOrg, orgnIEndToEndId,
            idMgeOrgTrf, orgnIEndToEndIdTrf, idMgeOrgRev, orgnIEndToEndIdRev;


        if (txtNoCuenta.Text.Length != 0 && txtCedula.Text.Length != 0 && txtValorTransferir.Text.Length != 0
            && txtObservacion.Text.Length != 0 && txtCtaInsFinan.Text.Length != 0 && txtCliCtaInsFinan.Text.Length != 0 && txtCodInstitucion.Text.Length != 0
            && txtCodTipCuenta.Text.Length != 0 && txtIDDestino.Text.Length != 0)
        {
            //GuardarSPI1();
            GenerarSecuenciaPD(out numComprobanteConsulta);

            string nomSocio = Regex.Replace(txtCliente.Text, @"[^0-9A-Za-z ]", "", RegexOptions.None);
            string nomDestino = Regex.Replace(txtCliCtaInsFinan.Text, @"[^0-9A-Za-z ]", "", RegexOptions.None);

            objUsario objSessionUsuario = (objUsario)Session["usuarios"];
            string sIpPublica = objSessionUsuario.SIP;

            (new clsConsultas((objGeneral)Session["servidor"])).consultaPagoDirecto(maquinaIP, "10210",
                                                                                       lblCodigoSocio.Text, Convert.ToDouble(txtValorTransferir.Text), nomSocio, txtCedula.Text, nomDestino, 
                                                                                       txtIDDestino.Text, txtTelefono.Text, "consulta", "00002", "CCR", txtCodInstitucion.Text, numComprobanteConsulta, 
                                                                                       txtValorTransferir.Text, txtNoCuenta.Text, txtCtaInsFinan.Text, txtCodTipCuenta.Text, "Cuenca", 
                                                                                       ((objUsario)Session["usuarios"]).SCodigoUser, txtTelDestino.Text, "","", 
                                                                                       out sRetCode, out sMensajeCore, out sMappedRespCode, out sMsgErr, out sRespuestaReverso, out sNumTrans, out sCodTRansaccion,
                                                                                       out phoneRecTrama, out nomRecTrama, out idMgeOrg, out orgnIEndToEndId);

            if (sRetCode == "0")
            {
                if (sMensajeCore == "TRANSACCION OK")
                {
                    string numTelefonoReceptor = "0000000000";
                    if (phoneRecTrama.Equals("0000000000"))
                        numTelefonoReceptor = txtTelDestino.Text;
                    else
                        numTelefonoReceptor = phoneRecTrama;
                    GenerarSecuenciaPD(out numComprobanteTransa);
                    txtNorComrobante.Text = numComprobanteTransa;
                    nomRecTrama = Regex.Replace(nomRecTrama, @"[^0-9A-Za-z ]", "", RegexOptions.None);

                    (new clsConsultas((objGeneral)Session["servidor"])).consultaPagoDirecto(maquinaIP, "10211",
                                                                                       lblCodigoSocio.Text, Convert.ToDouble(txtValorTransferir.Text), txtCliente.Text, txtCedula.Text, nomRecTrama, 
                                                                                       txtIDDestino.Text, txtTelefono.Text, "trf", "00002", "CCR", txtCodInstitucion.Text, numComprobanteTransa, 
                                                                                       txtValorTransferir.Text, txtNoCuenta.Text, txtCtaInsFinan.Text, txtCodTipCuenta.Text, "Cuenca", 
                                                                                       ((objUsario)Session["usuarios"]).SCodigoUser, numTelefonoReceptor, "","", 
                                                                                       out sRetCodeTrf, out sMensajeCoreTrf, out sMappedRespCodeTrf, out sMsgErrTrf, out sRespuestaReversoTrf, out sNumTrans, 
                                                                                       out sCodTRansaccionTrf, out phoneRecTramaTrf, out nomRecTramaTrf, out idMgeOrgTrf, out orgnIEndToEndIdTrf);
                    if (sRetCodeTrf == "0")
                    {
                        if (sRespuestaReversoTrf != "1")
                        {
                            if (sMensajeCoreTrf == "TRANSACCION OK")
                            {
                                txtCodigo.Text = sNumTrans;
                                OKMessageBox4.ShowMessage("Se realizó la transacción exitosamente", "TRANSACCIÓN EXITOSA");
                                (new clsConsultas((objGeneral)Session["servidor"])).sendMailSMS(txtMail.Text, txtNombreCuenta.Text, txtTelefono.Text, txtCodigo.Text, txtNoCuenta.Text, txtCtaInsFinan.Text, txtValorTransferir.Text, txtCliCtaInsFinan.Text);

                                cmdImprimir.Visible = true;
                                cmdImprimirPDF.Visible = true;
                                btnGrabar.Enabled = false;
                            }
                            else
                            {
                                cmdImprimir.Visible = false;
                                cmdImprimirPDF.Visible = false;
                                log.Error("Ha ocurrido un error al momento de registrar la transferencia. " + sMappedRespCode + " Proyecto: PagoDirecto");
                                OKMessageBox1.ShowMessage("Ocurrió un error, INFORMAR AL SISTEMA", "ERROR");
                            }
                        }
                        else
                        {
                            if (sMensajeCoreTrf == "TRANSACCION OK")
                            {
                                log.Info("Se produjo un error en PagoDirecto. Se realiza reverso automatico. Proyecto: PagoDirecto");
                                OKMessageBox1.ShowMessage("Se produjo un error en Banred, intentelo más tarde.", "ERROR");
                            } 
                            else
                            {
                                log.Error("Ha ocurrido un error al momento de registrar el pago. " + sMensajeCoreTrf + " Proyecto: PagoDirecto");
                                OKMessageBox1.ShowMessage("Ocurrió un error, INFORMAR AL SISTEMA", "ERROR");
                            }
                        }
                    }
                    else
                    {
                        if (sRetCodeTrf == "10205")
                        {
                            (new clsConsultas((objGeneral)Session["servidor"])).consultaPagoDirecto(maquinaIP, "10213",
                                                                                       lblCodigoSocio.Text, Convert.ToDouble(txtValorTransferir.Text), txtCliente.Text, txtCedula.Text, txtCliCtaInsFinan.Text, 
                                                                                       txtIDDestino.Text, txtTelefono.Text, "rctrf", "00002", "CCR", txtCodInstitucion.Text, numComprobanteTransa, 
                                                                                       txtValorTransferir.Text, txtNoCuenta.Text, txtCtaInsFinan.Text, txtCodTipCuenta.Text, "Cuenca", 
                                                                                       ((objUsario)Session["usuarios"]).SCodigoUser, txtTelDestino.Text, idMgeOrgTrf, orgnIEndToEndIdTrf, 
                                                                                       out sRetCodeRevTrf, out sMensajeCoreRevTrf, out sMappedRespCodeRevTrf, out sMsgErrRevTrf, out sRespuestaReversoRevTrf, out sNumTrans, out sCodTRansaccionRevTrf,
                                                                                       out phoneRecTramaTrf, out nomRecTramaTrf, out idMgeOrgRev, out orgnIEndToEndIdRev);

                            if (sRetCodeRevTrf == "0")
                            {
                                if (sMensajeCoreRevTrf == "TRANSACCION OK")
                                {
                                    OKMessageBox4.ShowMessage("Ha ocurrido un error al momento de registrar la transacción, inténtelo más tarde", "ERROR");
                                    cmdImprimir.Visible = true;
                                    cmdImprimirPDF.Visible = true;
                                    btnGrabar.Enabled = false;
                                }
                                else
                                {
                                    cmdImprimir.Visible = false;
                                    cmdImprimirPDF.Visible = false;
                                    
                                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR PAGO DIRECTO", sMappedRespCodeRevTrf, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                    OKMessageBox1.ShowMessage("Se produjo un error en Banred, inténtelo más tarde.", "ERROR");
                                }
                                log.Error("Ha ocurrido un error al momento de registrar la transacción. Se manda un reverso desde ventanilla" + sMappedRespCodeRevTrf + " Proyecto: PagoDirecto");
                            }
                            else
                            {
                                log.Error("Ha ocurrido un error al momento de registrar el pago. " + sMappedRespCodeRevTrf + " Proyecto: PagoDirecto");
                                OKMessageBox1.ShowMessage("Se produjo un error en Banred, intentelo más tarde.", "ERROR");

                            }
                        }
                        else
                        {
                        if (sRetCodeTrf == "10250")
                        {
                            log.Error("Revisar la información ingresada. " + sMensajeCoreTrf + " Proyecto: PagoDirecto");
                            descripcionError(sCodTRansaccionTrf, out sMensajeError, out sEtiqueta, out sErrorDescripcion);
                            if (sMensajeError.Length != 0)
                            {
                                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                                    return;
                                }
                                else
                                    OKMessageBox1.ShowMessage("BanRed informa: " + sErrorDescripcion, "INFORMACIÓN");

                            }
                            else if (sRetCodeTrf == "10200" || sRetCodeTrf == "10201" || sRetCodeTrf == "10202" || sRetCodeTrf == "10203")
                            {
                                log.Error("Ocurrió el siguiente error: " + sMensajeCoreTrf + " Proyecto: PagoDirecto");
                                OKMessageBox1.ShowMessage(sMensajeCoreTrf, "ERROR");

                            }
                            else
                            {
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR PAGO DIRECTO", "Ocurrio Error en la transferencia", out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR");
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
                }
                else
                {
                    cmdImprimir.Visible = false;
                    cmdImprimirPDF.Visible = false;

                    log.Error("Ha ocurrido un error al momento de registrar el pago. " + sMappedRespCode + " Proyecto: PagoDirecto");
                    OKMessageBox1.ShowMessage("Ocurrió un error, INFORMAR AL SISTEMA", "ERROR");
                }
                
            }
            else
            {

                if (sRetCode == "10250")
                {
                    log.Error("Revisar la información ingresada. " + sMappedRespCode + " Proyecto: PagoDirecto");
                    descripcionError(sCodTRansaccion, out sMensajeError, out sEtiqueta, out sErrorDescripcion);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                        return;
                    }
                    else
                        OKMessageBox1.ShowMessage("BanRed informa: " + sErrorDescripcion, "INFORMACIÓN");

                }
                else if (sRetCode == "10200" || sRetCode == "10201" || sRetCode == "10202" || sRetCode == "10203")
                {
                    log.Error("Ocurrió el siguiente error: " + sMensajeCore + " Proyecto: PagoDirecto");
                    OKMessageBox1.ShowMessage(sMensajeCore, "ERROR");
                    
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR PAGO DIRECTO", "Ocurrio Error en la consulta", out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR");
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
            OKMessageBox1.ShowMessage("Los Datos No estan Completos Verifique", "ERROR");
        }
    }
    
    protected void txtValorTransferir_TextChanged(object sender, EventArgs e) 
    {
        //if (txtValorTransferir.Text.Contains("."))
        //{
        //    string[] subs = txtValorTransferir.Text.Split('.');
        //    if (subs[1].Length > 2)
        //    {
        //        OKMessageBox1.ShowMessage("Ingrese un número válido.", "Error");
        //    }
        //}
        if (!validarDecimal())
        {
            OKMessageBox1.ShowMessage("Ingrese un número válido.", "Error");
            txtValorTransferir.Text = "";
        }
        else
            Button3_Click(null, null);
        
    }
    private bool validarDecimal()
    {
        int count = 0, len = txtValorTransferir.Text.Length;
        //Si el punto está en el inicio o final del texto ...     
        //txtValorTransferir.Text[len - 3] != '.'

        for (int i = 0; i != len; ++i)
        {
            //Si es un punto, contamos ...
            if (txtValorTransferir.Text[i] == '.')
                ++count;

            if (count > 1) //Si hay más de un punto decimal.
                return false;
        }

        if (txtValorTransferir.Text.Contains("."))
        {
            if (txtValorTransferir.Text[0] == '.' || txtValorTransferir.Text[len - 1] == '.')
                return false;

            string[] subs = txtValorTransferir.Text.Split('.');
            if (subs[1].Length > 2)
                return false;

            //if (txtValorTransferir.Text[len - 3] != '.')
            //    return false;
        }
        
        return true;
    }
    protected void Button3_Click(object sender, EventArgs e)
    {
        Decimal valorTotal = Convert.ToDecimal(txtValorTransferir.Text) + Convert.ToDecimal(txtValorComision.Text);
        if (txtValorTransferir.Text.Length > 0)
        {
            if(Convert.ToDecimal(txtValorTransferir.Text) > 15000)
            {
                OKMessageBox1.ShowMessage("No se puede transferir un valor mayor a $15000", "Error");
                txtValorTransferir.Text = "";
                return;
            }

            if (Convert.ToDecimal(txtValorTransferir.Text) < 1)
            {
                OKMessageBox1.ShowMessage("No se puede transferir un valor menores a $1", "Error");
                txtValorTransferir.Text = "";
                return;
            }

            if (valorTotal > Convert.ToDecimal(txtSaldoDisponible.Text))
            {
                OKMessageBox1.ShowMessage("Tiene Saldo Insuficiente", "SALDO INSUFICIENTE");
                txtValorTransferir.Text = "0";
                txtTotalTransferir.Text = "0";
                txtValorTransferir.Focus();
                return;
            }
            if (Convert.ToDecimal(txtValorTransferir.Text) == 0)
                txtTotalTransferir.Text = "0";
            else
                txtTotalTransferir.Text = valorTotal.ToString();
        }
        else
            OKMessageBox1.ShowMessage("Ingresar valor a transferir", "Ingresar");
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/BanRed/TransferenciasExternas.aspx");        
    }

    protected void cmdImprimir_Click(object sender, EventArgs e)
    {
        imprime();
    }
    protected void cmdImprimirPDF_Click(object sender, EventArgs e)
    {
        ImprimirPDF();
    }

    private void imprime()
    {

        //ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + "Entra a impresión..." + "');", true);

        try
        {
            clsTexto t = new clsTexto();
            if (txtNoCuenta.Text.Trim().Length == 0)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + "Nro. De cuenta no válido." + "');", true);
                return;
            }

            objUsario obj = (objUsario)Session["usuarios"];

            string s;
            List<string> L = new List<string>();

            string ESC = "0x1B"; //ESC byte in hex notation

            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);

            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);

            s = "ORDEN DE TRANSFERENCIA INTERBANCARIA";
            L.Add(s);
            s = ("" + t.igualaDer(obj.SNomEmp, 40) + "  Oficina: " + obj.SNomAge);
            L.Add(s);
            s = "TRANSFERENCIA# " + txtCodigo.Text;
            L.Add(s);
            s = "Cuenta de origen: " + t.igualaDer(txtNoCuenta.Text, 25) + "Cuenta de Destino: " + txtCtaInsFinan.Text;
            L.Add(s);
            s = t.igualaDer(txtCliente.Text, 43) + t.igualaDer(txtCliCtaInsFinan.Text, 40);
            L.Add(s);
            s = "Fecha y Hora: " + txtFecha.Text;
            L.Add(s);
            //s = "";
            //L.Add(s);
            s = "Valor: USD " + txtValorTransferir.Text;
            L.Add(s);
            s = "Observaciones: " + txtObservacion.Text;
            L.Add(s);
            s = ("");
            L.Add(s);
            s = ("");
            L.Add(s);
            s = ("");
            L.Add(s);
            s = ("");
            L.Add(s);

            s = ("________________________________________             ________________________________________");
            L.Add(s);
            s = ("Elaborado: " + t.igualaDer(obj.SNomApe, 42) + "Ordenante: " + txtCliente.Text);
            L.Add(s);

            s = (t.igualaDer("", 60) + "ID: " + t.igualaDer(txtCedula.Text, 20));
            L.Add(s);

            t.cierra();

            s = @"" + chr(27) + @"" + chr(64);
            L.Add(s);
            s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
            L.Add(s);


            agregarTexto(L);
        }
        catch (Exception ex)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + ex.Message + "');", true);
        }        
    }

    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
    }

    private void agregarTexto(List<string> L)
    {
        string texto = "";
        string NewLine = "0x0A"; //LF byte in hex notation

        for (int i = 0; i < L.Count; i++)
            texto += L[i] + NewLine;
        HttpApplicationState app = HttpContext.Current.Application;
        app[PRINTER_COMMANDS] = texto;
        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);

    }

    void ImprimirPDF()
    {
        try
        {
            log.Info("Entrooo");
            objGeneral objGen = (objGeneral)Session["servidor"];
            string scodigosuc = ((objUsario)Session["usuarios"]).SCodSuc;
            //DataSet dtCodSocio = ((new clsInformacion(objGen)).CargarDatosSql(" select (SELECT BAN_COSTO_TRANSF FROM CON_BANCOS_SEC WHERE BAN_CODIGO=1) as BAN_COSTO_TRANSF " +
            //", (SELECT ciudad FROM SIFV_SUCURSALES where codigo_sucursal=" + scodigosuc + ") ciudad" +
            //" ,sing_tipopersona from socios_solisoc_datos_generales d where d.codigo_socio in " +
            //"(select codigo_socio from capta_cuentas_socios " +
            //"where cuen_numero_cuenta =" + txtNoCuenta.Text + " and codigo_producto = 1 )", out sError));

            DataSet dtCodSocio = ((new clsInformacion(objGen)).CargarDatosSql(@" select (SELECT BAN_COSTO_TRANSF FROM CON_BANCOS_SEC WHERE BAN_CODIGO=1) as BAN_COSTO_TRANSF , 
                                                                                 (SELECT ciudad FROM SIFV_SUCURSALES where codigo_sucursal="+ scodigosuc + @") ciudad,
                                                                                 d.codigo_tipo_persona sing_tipopersona from  VIMACOOP.pers_personas d where d.codigo_persona in   
                                                                                 (select codigo_socio from capta_cuentas_socios  where cuen_numero_cuenta = "+ txtNoCuenta.Text + " and codigo_producto = 1 )", out sError));

            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: CARGAR CODIGO DEL GARANTE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR CODIGO DEL GARANTE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\SolTranSPI1_" + sIP + ".pdf";
           // string fic = @"C:\tmpo\SolTranSPI1_" + "1" + ".pdf";

            //string txtFilePath = @"c:\tmpo\MMAC_" + sIP + ".txt";
            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Diana Sinchi");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            //Doc.SetMargins(10.0f, 10.0f, 10.0f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();

            Doc.Open();

            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.BOLDITALIC);
            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD, BaseColor.BLACK);
            Font letraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
            Font letraDeclaFondos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
            Font letraDecFonTexto = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
            Font letraSubtitulos = FontFactory.GetFont(FontFactory.TIMES, 12, Font.NORMAL, BaseColor.WHITE);
            Font letraTitulos1 = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);

            PdfPTable tTitulos = new PdfPTable(4);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tTitulos.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            //tcab.TotalWidth = page.Width - 120;                 //Le damos el tamaño de la tabla
            // tcab.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tTitulos.HorizontalAlignment = 0;
            float[] widthstTitulos = new float[] { .08f, .2f, .1f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tTitulos.SetWidths(widthstTitulos);                            //Agregamos los anchos a nuestra tabla
            tTitulos.SpacingBefore = 5f;
            tTitulos.SpacingAfter = 5f;

            PdfPTable tRecuadro = new PdfPTable(1);// 
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .1f };
            tRecuadro.SetWidths(widthstRecuadro);

            PdfPTable tRecuadro2 = new PdfPTable(1);// 
            tRecuadro2.WidthPercentage = 100;
            tRecuadro2.TotalWidth = page.Width - 90;
            float[] widthstRecuadro2 = new float[] { .1f };
            tRecuadro2.SetWidths(widthstRecuadro2);

            PdfPTable tCabCal = new PdfPTable(4);//DATOS DEL ORDENANTE
            tCabCal.WidthPercentage = 80;
            tCabCal.TotalWidth = page.Width - 80;
            //   tCabCal.LockedWidth = true;
            tCabCal.HorizontalAlignment = 0;
            float[] widths = new float[] { .2f, .2f, .1f, .3f };
            tCabCal.SetWidths(widths);

            PdfPTable tCabCal1 = new PdfPTable(4);//// DATOS DEL BENEFICIARIO
            tCabCal1.WidthPercentage = 100;
            tCabCal1.TotalWidth = page.Width - 80;
            //   tCabCal.LockedWidth = true;
            tCabCal1.HorizontalAlignment = 0;
            float[] widths1 = new float[] { .2f, .2f, .1f, .3f };
            tCabCal1.SetWidths(widths1);

            PdfPTable tCabvacio = new PdfPTable(1);//// 
            tCabvacio.WidthPercentage = 100;
            tCabvacio.TotalWidth = page.Width - 80;
            //   tCabCal.LockedWidth = true;
            tCabvacio.HorizontalAlignment = 0;
            float[] widthsvacio = new float[] { .2f };
            tCabvacio.SetWidths(widthsvacio);

            PdfPTable tDETALLE1 = new PdfPTable(1);//// 
            tDETALLE1.WidthPercentage = 100;
            tDETALLE1.TotalWidth = page.Width - 80;
            //   tCabCal.LockedWidth = true;
            tDETALLE1.HorizontalAlignment = 0;
            float[] widthsDETALLE1 = new float[] { .2f };
            tDETALLE1.SetWidths(widthsDETALLE1);

            PdfPTable tDatDecFondos = new PdfPTable(1);
            tDatDecFondos.WidthPercentage = 100;
            tDatDecFondos.HorizontalAlignment = 0;
            float[] widthsDatDecFondos = new float[] { .1f };
            tDatDecFondos.SetWidths(widthsDatDecFondos);

            /////PARA IMAGEN---
            PdfPTable tTitCuadro = new PdfPTable(2);
            tTitCuadro.WidthPercentage = 100;
            tTitCuadro.TotalWidth = page.Width - 90;
            tTitCuadro.HorizontalAlignment = 0;
            float[] widthsTitCuadro = new float[] { .1f, .1f };
            tTitCuadro.SetWidths(widthsTitCuadro);

            PdfPTable tTit1 = new PdfPTable(1);
            tTit1.WidthPercentage = 100;
            tTit1.TotalWidth = page.Width - 90;
            tTit1.HorizontalAlignment = 0;
            float[] widthsTit1 = new float[] { .2f };
            tTit1.SetWidths(widthsTit1);

            PdfPTable tTitulo = new PdfPTable(1);
            tTitulo.WidthPercentage = 100;
            tTitulo.TotalWidth = page.Width - 90;
            //tTitulo.LockedWidth = true;
            tTitulo.HorizontalAlignment = 0;
            float[] widthstTitulo = new float[] { .6f };
            tTitulo.SetWidths(widthstTitulo);
            tTitulo.SpacingBefore = .10f;

            iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\CreaLogo.png");
           // iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(@"C:\CreaLogo.png");
            imagen.BorderWidth = 0;
            imagen.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
            float percentage = 0.0f;
            percentage = 100 / imagen.Width;
            imagen.ScalePercent(percentage * 100);
            imagen.ScaleAbsolute(130, 60);

            PdfPCell celdaImg = new PdfPCell((imagen));
            celdaImg.HorizontalAlignment = Element.ALIGN_LEFT;
            celdaImg.UseVariableBorders = true;
            //celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
            celdaImg.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdaImg.PaddingTop = 1f;
            tTitCuadro.AddCell(celdaImg);

            PdfPCell celltit = new PdfPCell(new Phrase("\nFORMULARIO DE TRANSFERENCIAS PAGO DIRECTO\n"
            + "FO-OP-014 \n\n", letraTitulos1));
            celltit.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celltit.HorizontalAlignment = Element.ALIGN_LEFT;
            tTitulo.AddCell(celltit);

            PdfPCell celda1 = new PdfPCell((tTitulo));
            celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celda1.HorizontalAlignment = Element.ALIGN_LEFT;
            celda1.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
            tTitCuadro.AddCell(celda1);

            Doc.Add(tTitCuadro);



            //PdfPCell celd = new PdfPCell(new Phrase("\nFORMULARIO DE TRANSFERENCIAS BANCO CENTRAL DEL ECUADOR (SPI)", letravalorPat));
            //celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //celd.HorizontalAlignment = Element.ALIGN_CENTER;
            //celd.Colspan = 4;
            //tTitulos.AddCell(celd);

            PdfPCell celd1 = new PdfPCell(new Phrase("\nFECHA :", letravalorTot));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_CENTER;
            tTitulos.AddCell(celd1);

            PdfPCell celd2 = new PdfPCell(new Phrase("\n" + dtCodSocio.Tables[0].Rows[0]["ciudad"].ToString() + ", " + txtFecha.Text, letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
            tTitulos.AddCell(celd2);

            PdfPCell celd3 = new PdfPCell(new Phrase("\nAGENCIA :", letravalorTot));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_LEFT;
            tTitulos.AddCell(celd3);

            PdfPCell celd4 = new PdfPCell(new Phrase("\n" + ((objUsario)Session["usuarios"]).SNomSuc, letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_LEFT;
            tTitulos.AddCell(celd4);

            PdfPCell celd5 = new PdfPCell(new Phrase("Autorizo a la Cooperativa de Ahorro y Crédito Crea Ltda., realizar el debito a mi cuenta por el valor a transferir según detalle:", letraDecFonTexto));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_LEFT;
            celd5.Colspan = 4;
            tTitulos.AddCell(celd5);

            Doc.Add(tTitulos);

            PdfPCell celdV1 = new PdfPCell(new Phrase(" ", letravalor));
            celdV1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdV1.HorizontalAlignment = Element.ALIGN_LEFT;
            celdV1.Colspan = 4;
            tCabvacio.AddCell(celdV1);

            Doc.Add(tCabvacio);




            //INICIO DATOS DE ORDENANTE
            PdfPCell celdO1 = new PdfPCell(new Phrase("DATOS DEL ORDENANTE", letravalorPat));
            celdO1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdO1.HorizontalAlignment = Element.ALIGN_CENTER;
            celdO1.Colspan = 4;
            tCabCal.AddCell(celdO1);

            PdfPCell celdO2 = new PdfPCell(new Phrase("Socio / Representante legal:", letravalorTot));
            celdO2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdO2.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabCal.AddCell(celdO2);

            PdfPCell celdO3 = new PdfPCell(new Phrase(txtCliente.Text, letravalor));
            celdO3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdO3.HorizontalAlignment = Element.ALIGN_LEFT;
            celdO3.Colspan = 3;
            tCabCal.AddCell(celdO3);


            if (dtCodSocio.Tables[0].Rows[0]["sing_tipopersona"].ToString() == "1")// 1 CEDULA
            {
                PdfPCell celdO4 = new PdfPCell(new Phrase("P. Natural: X                      P. Jurídica: ", letravalorTot));
                celdO4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdO4.HorizontalAlignment = Element.ALIGN_LEFT;
                celdO4.Colspan = 2;
                tCabCal.AddCell(celdO4);
            }

            if (dtCodSocio.Tables[0].Rows[0]["sing_tipopersona"].ToString() == "2")// 1 CEDULA
            {
                PdfPCell celdO4 = new PdfPCell(new Phrase("P. Natural:                       P. Jurídica:     X", letravalorTot));
                celdO4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdO4.HorizontalAlignment = Element.ALIGN_LEFT;
                celdO4.Colspan = 2;
                tCabCal.AddCell(celdO4);
            }





            PdfPCell celdO6 = new PdfPCell(new Phrase("Ciudad: ", letravalorTot));
            celdO6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdO6.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabCal.AddCell(celdO6);

            PdfPCell celdO7 = new PdfPCell(new Phrase((dtCodSocio.Tables[0].Rows[0]["ciudad"].ToString().ToUpper()), letravalor));
            celdO7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdO7.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabCal.AddCell(celdO7);

            PdfPCell celdO8 = new PdfPCell(new Phrase("N°. Identificación: ", letravalorTot));
            celdO8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdO8.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabCal.AddCell(celdO8);

            PdfPCell celdO9 = new PdfPCell(new Phrase(txtCedula.Text, letravalor));
            celdO9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdO9.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabCal.AddCell(celdO9);

            PdfPCell celdO10 = new PdfPCell(new Phrase("Valor USD.:", letravalorTot));
            celdO10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdO10.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabCal.AddCell(celdO10);

            PdfPCell celdO11 = new PdfPCell(new Phrase(Convert.ToDecimal(txtValorTransferir.Text).ToString("###,###.00"), letravalor));
            celdO11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdO11.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabCal.AddCell(celdO11);

            PdfPCell celdO12 = new PdfPCell(new Phrase("Costo USD:", letravalorTot));
            celdO12.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdO12.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabCal.AddCell(celdO12);

            PdfPCell celdO13 = new PdfPCell(new Phrase(Convert.ToDecimal(dtCodSocio.Tables[0].Rows[0]["BAN_COSTO_TRANSF"].ToString()).ToString("###,###.00"), letravalor));
            celdO13.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdO13.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabCal.AddCell(celdO13);

            PdfPCell celdO14 = new PdfPCell(new Phrase("Total debito:", letravalorTot));
            celdO14.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdO14.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabCal.AddCell(celdO14);

            decimal dtdebito = 0;
            dtdebito = Convert.ToDecimal(txtValorTransferir.Text) + Convert.ToDecimal(dtCodSocio.Tables[0].Rows[0]["BAN_COSTO_TRANSF"].ToString());

            PdfPCell celdO15 = new PdfPCell(new Phrase(Convert.ToDecimal(dtdebito).ToString("###,###.00"), letravalor));
            celdO15.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdO15.HorizontalAlignment = Element.ALIGN_LEFT;
            celdO15.Colspan = 3;
            tCabCal.AddCell(celdO15);



            PdfPCell celVacia = new PdfPCell((tCabCal));
            celVacia.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celVacia.HorizontalAlignment = Element.ALIGN_CENTER;
            celVacia.BorderWidth = 1f;
            celVacia.Padding = 10f;
            //celVacia.PaddingTop = 10f;
            //celVacia.PaddingBottom = 10f;
            //celVacia.PaddingLeft = 10f;
            celVacia.HorizontalAlignment = Element.ALIGN_CENTER;
            //celVacia.Colspan = 2;
            tRecuadro.AddCell(celVacia);
            Doc.Add(tRecuadro);



            Doc.Add(tCabvacio);//AGREGA CELDA VACIA


            //INICIO DATOS BENEFICIARIO
            PdfPCell celdB1 = new PdfPCell(new Phrase("DATOS DEL BENEFICIARIO", letravalorPat));
            celdB1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdB1.HorizontalAlignment = Element.ALIGN_CENTER;
            celdB1.Colspan = 4;
            tCabCal1.AddCell(celdB1);

            PdfPCell celdB2 = new PdfPCell(new Phrase("Nombre de la Institución:", letravalorTot));
            celdB2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdB2.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabCal1.AddCell(celdB2);

            PdfPCell celdB3 = new PdfPCell(new Phrase(ddlInstitucion.SelectedItem.Text, letravalor));
            celdB3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdB3.HorizontalAlignment = Element.ALIGN_LEFT;
            celdB3.Colspan = 3;
            tCabCal1.AddCell(celdB3);

            PdfPCell celdB4 = new PdfPCell(new Phrase("Nombre del Beneficiario:", letravalorTot));
            celdB4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdB4.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabCal1.AddCell(celdB4);

            PdfPCell celdB5 = new PdfPCell(new Phrase(txtCliCtaInsFinan.Text, letravalor));
            celdB5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdB5.HorizontalAlignment = Element.ALIGN_LEFT;
            celdB5.Colspan = 3;
            tCabCal1.AddCell(celdB5);

            PdfPCell celdB6 = new PdfPCell(new Phrase("N°. Identificación:", letravalorTot));
            celdB6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdB6.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabCal1.AddCell(celdB6);

            PdfPCell celdB7 = new PdfPCell(new Phrase(txtIDDestino.Text, letravalor));
            celdB7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdB7.HorizontalAlignment = Element.ALIGN_LEFT;
            celdB7.Colspan = 3;
            tCabCal1.AddCell(celdB7);

            PdfPCell celdB8 = new PdfPCell(new Phrase("N°. Cuenta de Beneficiario:", letravalorTot));
            celdB8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdB8.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabCal1.AddCell(celdB8);

            PdfPCell celdB9 = new PdfPCell(new Phrase(txtCtaInsFinan.Text, letravalor));
            celdB9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdB9.HorizontalAlignment = Element.ALIGN_LEFT;
            celdB9.Colspan = 3;
            tCabCal1.AddCell(celdB9);

            PdfPCell celdB10 = new PdfPCell(new Phrase("Tipo de Cuenta:", letravalorTot));
            celdB10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdB10.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabCal1.AddCell(celdB10);


            PdfPCell celdB11 = new PdfPCell(new Phrase(ddlTipCuentas.SelectedItem.Text, letravalor));
            celdB11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdB11.HorizontalAlignment = Element.ALIGN_LEFT;
            celdB11.Colspan = 3;
            tCabCal1.AddCell(celdB11);


            PdfPCell celdB15 = new PdfPCell(new Phrase("Declaro que los fondos transferidos serán destinados a:", letravalorTot));
            celdB15.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdB15.HorizontalAlignment = Element.ALIGN_LEFT;
            celdB15.Colspan = 2;
            tCabCal1.AddCell(celdB15);

            PdfPCell celdB16 = new PdfPCell(new Phrase(txtObservacion.Text, letravalor));
            celdB16.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdB16.HorizontalAlignment = Element.ALIGN_LEFT;
            celdB16.Colspan = 2;
            tCabCal1.AddCell(celdB16);


            PdfPCell celda2 = new PdfPCell((tCabCal1)); // 
            celda2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celda2.HorizontalAlignment = Element.ALIGN_CENTER;
            celda2.BorderWidth = 1f;
            celda2.PaddingLeft = 10f;
            celda2.PaddingBottom = 10f;
            celda2.PaddingRight = 10f;
            celda2.PaddingTop = 10f;
            tRecuadro2.AddCell(celda2);
            Doc.Add(tRecuadro2);

            Doc.Add(tCabvacio);//AGREGA CELDA VACIA

            PdfPCell celdDecFondos = new PdfPCell(new Phrase("4. Declaración de fondos:", letraSubtitulos));
            celdDecFondos.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdDecFondos.BackgroundColor = iTextSharp.text.BaseColor.GRAY;
            celdDecFondos.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatDecFondos.AddCell(celdDecFondos);

            PdfPCell celdDecFondos1 = new PdfPCell(new Phrase("RECEPCIÓN DE FONDOS", letraDeclaFondos));
            celdDecFondos1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdDecFondos1.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatDecFondos.AddCell(celdDecFondos1);

            PdfPCell celdDecFondos2 = new PdfPCell(new Phrase("Declaro que los fondos entregados a la Cooperativa de Ahorro y Credito CREA.Ltda, no provienen de ninguna actividad ilícita, " +
                                                              " ligada al narcotráfico, lavado de dinero o cualquier otra actividad tipificada en la ley de Sustancias Estupefacientes Psicotropicas o " +
                                                              "en la Ley de Prevención, Detección y Erradicación del delito de Lavado de Ativos y del Financiamiento de delitos. Igualmente que los " +
                                                              "recursos que poseeo provienen de actividades que no se encuentran dentro de las contempladas por la Ley como ilícitas, por lo que eximo a la " +
                                                              "Cooperativa de Ahorro y Credito CREA.Ltda., de toda responsabilidad, inclusive respecto a terceros, si esta información fuese falsa o erronea.", letraDecFonTexto));
            celdDecFondos2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdDecFondos2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tDatDecFondos.AddCell(celdDecFondos2);

            PdfPCell celdDecFondos3 = new PdfPCell(new Phrase("DESTINO DE FONDOS", letraDeclaFondos));
            celdDecFondos3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdDecFondos3.HorizontalAlignment = Element.ALIGN_LEFT;
            tDatDecFondos.AddCell(celdDecFondos3);

            PdfPCell celdDecFondos4 = new PdfPCell(new Phrase("Declaro que los fondos recibidos de la Cooperativa de Ahorro y Crédito CREA.Ltda. no seran destinados a ninguna actividad ilícita, " +
                                                              "ligada al narcotráfico, lavado de dinero o cualquier otra actividad tipificada en la Ley de Sustancias estupefacientes Psicotropicas o " +
                                                              "en la Ley de Prevención, Detección y Erradicación del delito de Lavado de Activos y del Financiamiento de delitos.", letraDecFonTexto));
            celdDecFondos4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdDecFondos4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tDatDecFondos.AddCell(celdDecFondos4);

            Doc.Add(tDatDecFondos);

            Doc.Add(tCabvacio);//AGREGA CELDA VACIA

            //*********************INICIO AUTORIZACIÓN*******************************************
            try
            {
                Font letraAutoriza = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                //Font letraDeclaFondos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                //Font letraDecFonTexto = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);




                PdfPTable tDatAutoriza1 = new PdfPTable(3);
                tDatAutoriza1.WidthPercentage = 100;
                tDatAutoriza1.HorizontalAlignment = 0;
                float[] widthstDatAutoriza1 = new float[] { .04f, .04f, .04f };
                tDatAutoriza1.SetWidths(widthstDatAutoriza1);



                //*************************SUBTITULO*****************************
                PdfPCell celdAutoiza = new PdfPCell(new Phrase("5. Autorización:", letraSubtitulos));
                celdAutoiza.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdAutoiza.BackgroundColor = iTextSharp.text.BaseColor.GRAY;
                celdAutoiza.HorizontalAlignment = Element.ALIGN_LEFT;
                celdAutoiza.Colspan = 3;
                tDatAutoriza1.AddCell(celdAutoiza);


                PdfPCell celdAutoiza1 = new PdfPCell(new Phrase("Conocedor(a) de las disposiciones de la ley para prevenir el Lavado de Activos, autorizo expresamente a la Cooperativa de Ahorro y Crédito CREA Ltda., " +
                                  "a realizar los análisis y verificaciones que considere necesarios; así como a las autoridades competentes en caso de llegar a determinar la existencia de operaciones " +
                                  "y/o transacciones inusuales e injustificadas.\n\n\n\n\n", letraDecFonTexto));
                celdAutoiza1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdAutoiza1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdAutoiza1.Colspan = 3;
                tDatAutoriza1.AddCell(celdAutoiza1);

                PdfPCell celdAutoiza2 = new PdfPCell(new Phrase("___________________________________", letraDeclaFondos));
                celdAutoiza2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdAutoiza2.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatAutoriza1.AddCell(celdAutoiza2);

                tDatAutoriza1.AddCell(celdAutoiza2);
                tDatAutoriza1.AddCell(celdAutoiza2);



                PdfPCell celdAutoiza3 = new PdfPCell(new Phrase("Firma del Socio:", letraDeclaFondos));
                celdAutoiza3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdAutoiza3.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatAutoriza1.AddCell(celdAutoiza3);

                PdfPCell celdAutoiza4 = new PdfPCell(new Phrase("Firma del Funcionario que realiza la transaccion:", letraDeclaFondos));
                celdAutoiza4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdAutoiza4.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatAutoriza1.AddCell(celdAutoiza4);

                PdfPCell celdAutoiza5 = new PdfPCell(new Phrase("Verificado por :", letraDeclaFondos));
                celdAutoiza5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdAutoiza5.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatAutoriza1.AddCell(celdAutoiza5);

                PdfPCell celdAutoiza6 = new PdfPCell(new Phrase(txtCliente.Text, letraDeclaFondos));
                celdAutoiza6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdAutoiza6.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatAutoriza1.AddCell(celdAutoiza6);

                PdfPCell celdAutoiza7 = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomApe, letraDeclaFondos));
                celdAutoiza7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdAutoiza7.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatAutoriza1.AddCell(celdAutoiza7);

                PdfPCell celdAutoiza8 = new PdfPCell(new Phrase("JEFE DE AGENCIA", letraDeclaFondos));
                celdAutoiza8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdAutoiza8.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatAutoriza1.AddCell(celdAutoiza8);

                PdfPCell celdAutoiza9 = new PdfPCell(new Phrase(txtCedula.Text, letraDeclaFondos));
                celdAutoiza9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdAutoiza9.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatAutoriza1.AddCell(celdAutoiza9);

                //PdfPCell celdAutoiza10 = new PdfPCell(new Phrase("USUARIO", letraDeclaFondos));
                //celdAutoiza10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdAutoiza10.HorizontalAlignment = Element.ALIGN_CENTER;

                //tDatAutoriza1.AddCell(celdAutoiza10);

                PdfPCell celdAutoiza11 = new PdfPCell(new Phrase("", letraDeclaFondos));
                celdAutoiza11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdAutoiza11.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatAutoriza1.AddCell(celdAutoiza11);


                Doc.Add(tDatAutoriza1);




            }
            catch (Exception ex)
            {
                //lblmensaje.Text = "Exception : AUTORIZACIÓN <br>" + ex;
                return;
            }



            //Doc.Add(tCabCal);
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR PDF", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR PDF");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public class PDFFooter : PdfPageEventHelper
    {
        // This is the contentbyte object of the writer
        PdfContentByte cb;
        // we will put the final number of pages in a template
        PdfTemplate template;
        // this is the BaseFont we are going to use for the header / footer
        BaseFont bf = null;
        // This keeps track of the creation time
        DateTime PrintTime = DateTime.Now;
        #region Properties
        private string _Title;
        public string Title
        {
            get { return _Title; }
            set { _Title = value; }
        }

        private string _HeaderLeft;
        public string HeaderLeft
        {
            get { return _HeaderLeft; }
            set { _HeaderLeft = value; }
        }
        private string _HeaderRight;
        public string HeaderRight
        {
            get { return _HeaderRight; }
            set { _HeaderRight = value; }
        }
        private Font _HeaderFont;
        public Font HeaderFont
        {
            get { return _HeaderFont; }
            set { _HeaderFont = value; }
        }
        private Font _FooterFont;
        public Font FooterFont
        {
            get { return _FooterFont; }
            set { _FooterFont = value; }
        }

        #endregion

        // write on top of document
        public override void OnOpenDocument(PdfWriter writer, Document document)
        {
            try
            {
                PrintTime = DateTime.Now;
                bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                cb = writer.DirectContent;
                template = cb.CreateTemplate(50, 50);
            }
            catch (DocumentException de)
            {
            }
            catch (System.IO.IOException ioe)
            {
            }

        }

        // write on start of each page
        public override void OnStartPage(PdfWriter writer, Document Doc)
        {

            base.OnStartPage(writer, Doc);
            Rectangle pageSize = Doc.PageSize;

            if (HeaderLeft + HeaderRight != string.Empty)
            {
                PdfPTable HeaderTable = new PdfPTable(2);
                HeaderTable.DefaultCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                HeaderTable.TotalWidth = pageSize.Width - 80;
                HeaderTable.SetWidthPercentage(new float[] { 45, 45 }, pageSize);

                PdfPCell HeaderLeftCell = new PdfPCell(new Phrase(8, HeaderLeft, HeaderFont));
                HeaderLeftCell.Padding = 5;
                HeaderLeftCell.PaddingBottom = 8;
                HeaderLeftCell.BorderWidthRight = 0;
                HeaderTable.AddCell(HeaderLeftCell);
                PdfPCell HeaderRightCell = new PdfPCell(new Phrase(8, HeaderRight, HeaderFont));
                HeaderRightCell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                HeaderRightCell.Padding = 5;
                HeaderRightCell.PaddingBottom = 8;
                HeaderRightCell.BorderWidthLeft = 0;
                HeaderTable.AddCell(HeaderRightCell);
                cb.SetRGBColorFill(0, 0, 0);
                HeaderTable.WriteSelectedRows(0, -1, pageSize.GetLeft(40), pageSize.GetTop(50), cb);
            }
        }

        // write on end of each page
        int cont, suma;
        public override void OnEndPage(PdfWriter writer, Document Doc)
        {
            r2d2 r = new r2d2();

            base.OnEndPage(writer, Doc);
            int pageN = writer.PageNumber;
            String text = "Pagina " + pageN + " de ";
            float len = bf.GetWidthPoint(text, 8);
            Rectangle pageSize = Doc.PageSize;
            cb.SetRGBColorFill(100, 100, 100);
            cb.BeginText();
            cb.SetFontAndSize(bf, 8);
            cb.SetTextMatrix(pageSize.GetRight(100), pageSize.GetBottom(30));
            cb.ShowText(text);
            cb.EndText();
            cb.AddTemplate(template, pageSize.GetRight(100) + len, pageSize.GetBottom(30));

            ///   PARA IMAGEN EN CABECERA
            Rectangle page = Doc.PageSize;
            // Step 2 - create two column table;
            PdfPTable head = new PdfPTable(1);
            head.TotalWidth = page.Width / 8;

            // add header image; PdfPCell() overload sizes image to fit cell
            //PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\CreaLogo.png"), true);
            //PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(@"C:\server\financiero\imagenes\CredLogo.png"), true);
            //imghead.HorizontalAlignment = Element.ALIGN_RIGHT;
            //imghead.Border = Rectangle.NO_BORDER;
            //head.AddCell(imghead);

            head.WriteSelectedRows(0, -1, page.Width / 8, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
        }

        //write on close of document
        public override void OnCloseDocument(PdfWriter writer, Document document)
        {
            //base.OnCloseDocument(writer, document);
            base.OnCloseDocument(writer, document);
            template.BeginText();
            template.SetFontAndSize(bf, 8);
            template.SetTextMatrix(0, 0);
            template.ShowText("" + (writer.PageNumber - 1));
            template.EndText();

        }
    }
}