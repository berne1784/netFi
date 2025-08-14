using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using Neodynamic.SDK.Web;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.IO;
using System.Net;
using CapaDeDatosCaja;
using System.Diagnostics;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sPVError, sLicitud, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "C26_TRANF_ENTRE_CUENTAS";

    protected void Page_Load(object sender, EventArgs e)
    {
        OKMessageBox3.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb3_OkButtonPressed);
        OKMessageBox4.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb4_OkButtonPressed);

        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);

        preparaImpresionNeo();

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            btnNuevo.Visible = true;
            Panel1.Style.Add("display", "none");
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt1 = (new clsInformacion(objGen)).CargarMoneda(objUse.SCodigoEmp, out sError);

            cmbMoneda.DataTextField = "descripcion_moneda";
            cmbMoneda.DataValueField = "codigo_moneda";
            cmbMoneda.DataSource = dt1.Tables[0];
            cmbMoneda.DataBind();
            cmbMoneda_SelectedIndexChanged(null, null);

            cmbMoneda0.DataTextField = "descripcion_moneda";
            cmbMoneda0.DataValueField = "codigo_moneda";
            cmbMoneda0.DataSource = dt1.Tables[0];
            cmbMoneda0.DataBind();
            cmbMoneda0_SelectedIndexChanged(null, null);


            dt1 = (new clsInformacion(objGen)).CargarTipoPersona(objUse.SCodigoEmp, out sError);

            cmbTipoPersona.DataTextField = "descripcion";
            cmbTipoPersona.DataValueField = "codigo_tipo_cli";
            cmbTipoPersona.DataSource = dt1.Tables[0];
            cmbTipoPersona.DataBind();
            cmbTipoPersona.SelectedValue = "1";
            cmbTipoPersona_SelectedIndexChanged(null, null);

            cmbTipoPersona0.DataTextField = "descripcion";
            cmbTipoPersona0.DataValueField = "codigo_tipo_cli";
            cmbTipoPersona0.DataSource = dt1.Tables[0];
            cmbTipoPersona0.DataBind();
            cmbTipoPersona0.SelectedValue = "1";
            cmbTipoPersona0_SelectedIndexChanged(null, null);

            txtFecha.Text = System.DateTime.Now.ToString();
            txtValorTransferir.Text = "0";
            txtTotalTransferir.Text = "0";
            txtMoneda.Focus();

            cmdImprimir.Visible = false;
            btnImpPDF.Visible = false;
        }

    }

    r2d2 r = new r2d2();
    void omb3_OkButtonPressed(object sender, EventArgs args)
    {
        if (lblTieneLicitud.Text == "S")
            OKMessageBox4.ShowMessage("Tiene Licitud de Fondos...", "ATENCIÓN");

        /*try
        {
            string sPV_Error;

            DataSet d = ((new clsCaja((objGeneral)Session["servidor"])).LicitudFondos(lblCodSocio.Text, txtProducto0.Text, txtMoneda0.Text, txtNoCuenta0.Text,
                                                                                         ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                         ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                         System.DateTime.Now.ToString("MM"), ((objUsario)Session["usuarios"]).SCodigoPer, "TRANSFERENCIA ENTRE CUENTAS Nro." + txtCodigo.Text,
                                                                                         out sLicitud, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (sLicitud == "S")
                    {
                        OKMessageBox4.ShowMessage("Tiene Licitud de Fondos...", "ATENCIÓN");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : LICITUD DE FONDOS");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : LICITUD DE FONDOS");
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de verificar la licitud de fondos..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName, "Exception : LICITUD DE FONDOS");
        } */
    }

    void omb4_OkButtonPressed(object sender, EventArgs args)
    {
        string sEfectivo = "S", sCheque = "N";
        Iframe2.Attributes.Add("src", "Impresiones/rptImprConcep.aspx?sNumC=" + txtNoCuenta0.Text + "&sProd=" + txtProducto0.Text + "&sMod=" + txtMoneda.Text + "&sCodSocio=" + lblCodSocio.Text + "&sSaldoTransa=" + txtTotalTransferir.Text + "&sConcepto=" + "TRANSFERECIA" + "&sCodTransa=T" + "&sEfectivo=" + sEfectivo + "&sCheque=" + sCheque + "&sSecuenciaLicitud=" + lblSecuenciaLicitud.Text);
        ModalPopupExtender4.Show();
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
            string txtFilePath = @"c:\tmpo\transfer_" + sIP + ".txt";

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

    private void agregarTexto(List<string> L)
    {
        string sIP = Guid.NewGuid().ToString();// Request.UserHostAddress;
        string fic = @"c:\tmpo\transfer_" + sIP + ".txt";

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

    protected void txtMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbMoneda.SelectedValue = txtMoneda.Text;
            lblMenMoneda.Text = "";
            txtTipoPersona.Focus();
        }
        catch
        {
            lblMenMoneda.Text = "No Existe la Moneda " + txtMoneda.Text;
            cmbMoneda_SelectedIndexChanged(null, null);
            txtMoneda.Focus();
        }
    }
    protected void cmbMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtMoneda.Text = cmbMoneda.SelectedValue.ToString();
    }
    protected void txtTipoPersona_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbTipoPersona.SelectedValue = txtTipoPersona.Text;
            cmbTipoPersona_SelectedIndexChanged(null, null);
            lblTipoPersona.Text = "";
            txtProducto.Focus();
        }
        catch
        {
            lblTipoPersona.Text = "No Existe la Persona " + txtTipoPersona.Text;
            cmbTipoPersona_SelectedIndexChanged(null, null);
            txtTipoPersona.Focus();
        }
    }
    protected void cmbTipoPersona_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoPersona.Text = cmbTipoPersona.SelectedValue.ToString();
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet dt = (new clsInformacion(objGen)).CargarProductoOrigen(txtMoneda.Text, txtTipoPersona.Text, objUse.SCodigoEmp, out sError);
        cmbProducto.DataTextField = "descripcion";
        cmbProducto.DataValueField = "codigo_producto";
        cmbProducto.DataSource = dt.Tables[0];
        cmbProducto.DataBind();
        cmbProducto_SelectedIndexChanged(null, null);
    }
    protected void txtProducto_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbProducto.SelectedValue = txtProducto.Text;
            cmbProducto_SelectedIndexChanged(null, null);
            lblProducto.Text = "";
            txtCodigoTRX.Focus();
        }
        catch
        {
            lblTipoPersona.Text = "No Existe la Producto " + txtProducto.Text;
            cmbProducto_SelectedIndexChanged(null, null);
            txtProducto.Focus();
        }
    }
    protected void cmbProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtProducto.Text = cmbProducto.SelectedValue.ToString();
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet dt = (new clsInformacion(objGen)).CargarP_TRANSACCIONESOrigen(objUse.SCodigoEmp, txtMoneda.Text, txtTipoPersona.Text, txtProducto.Text, out sError);
        cmbCodigoTRX.DataTextField = "descripcion";
        cmbCodigoTRX.DataValueField = "codigo_transaccion";
        cmbCodigoTRX.DataSource = dt.Tables[0];
        cmbCodigoTRX.DataBind();
        cmbCodigoTRX_SelectedIndexChanged(null, null);
    }
    protected void txtCodigoTRX_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbCodigoTRX.SelectedValue = txtCodigoTRX.Text;
            cmbCodigoTRX_SelectedIndexChanged(null, null);
            lblCodigoTRX.Text = "";
            txtCodigoTRX.Focus();
        }
        catch
        {
            lblCodigoTRX.Text = "No Existe la Transferencia " + txtCodigoTRX.Text;
            cmbCodigoTRX_SelectedIndexChanged(null, null);
            txtConceptoTRX.Focus();
        }
    }
    protected void cmbCodigoTRX_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoTRX.Text = cmbCodigoTRX.SelectedValue.ToString();
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet dt = (new clsInformacion(objGen)).CargarP_CONCEPTOS_TRANSACCIONOrigen(objUse.SCodigoEmp, txtMoneda.Text, txtTipoPersona.Text,
                                                                        txtProducto.Text, txtCodigoTRX.Text, out sError);
        cmbConceptoTRX.DataTextField = "descripcion";
        cmbConceptoTRX.DataValueField = "codigo_concepto";
        cmbConceptoTRX.DataSource = dt.Tables[0];
        cmbConceptoTRX.DataBind();
        cmbConceptoTRX_SelectedIndexChanged(null, null);
    }
    protected void txtConceptoTRX_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbConceptoTRX.SelectedValue = txtConceptoTRX.Text;
            cmbConceptoTRX_SelectedIndexChanged(null, null);
            lblConceptoTRX.Text = "";
            txtNoCuenta.Focus();
        }
        catch
        {
            lblConceptoTRX.Text = "No Existe la Concepto " + txtConceptoTRX.Text;
            cmbConceptoTRX_SelectedIndexChanged(null, null);
            txtConceptoTRX.Focus();
        }
    }
    protected void cmbConceptoTRX_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtConceptoTRX.Text = cmbConceptoTRX.SelectedValue.ToString();
    }
    protected void txtMoneda0_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbMoneda0.SelectedValue = txtMoneda0.Text;
            lblMenMoneda0.Text = "";
            txtTipoPersona0.Focus();
        }
        catch
        {
            lblMenMoneda0.Text = "No Existe la Moneda " + txtMoneda.Text;
            cmbMoneda0_SelectedIndexChanged(null, null);
            txtMoneda0.Focus();
        }
    }
    protected void cmbMoneda0_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtMoneda0.Text = cmbMoneda0.SelectedValue.ToString();
    }
    protected void txtTipoPersona0_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbTipoPersona0.SelectedValue = txtTipoPersona0.Text;
            cmbTipoPersona0_SelectedIndexChanged(null, null);
            lblTipoPersona0.Text = "";
            txtProducto0.Focus();
        }
        catch
        {
            lblTipoPersona0.Text = "No Existe la Persona " + txtTipoPersona0.Text;
            cmbTipoPersona0_SelectedIndexChanged(null, null);
            txtTipoPersona0.Focus();
        }

    }
    protected void cmbTipoPersona0_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoPersona0.Text = cmbTipoPersona0.SelectedValue.ToString();
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet dt = (new clsInformacion(objGen)).CargarProductoDestino(txtMoneda0.Text, txtTipoPersona0.Text, objUse.SCodigoEmp, out sError);
        cmbProducto0.DataTextField = "descripcion";
        cmbProducto0.DataValueField = "codigo_producto";
        cmbProducto0.DataSource = dt.Tables[0];
        cmbProducto0.DataBind();
        cmbProducto0_SelectedIndexChanged(null, null);
    }
    protected void txtProducto0_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbProducto0.SelectedValue = txtProducto0.Text;
            cmbProducto0_SelectedIndexChanged(null, null);
            lblProducto0.Text = "";
            txtCodigoTRX0.Focus();
        }
        catch
        {
            lblTipoPersona0.Text = "No Existe la Producto " + txtProducto.Text;
            cmbProducto0_SelectedIndexChanged(null, null);
            txtProducto0.Focus();
        }
    }
    protected void cmbProducto0_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtProducto0.Text = cmbProducto0.SelectedValue.ToString();
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet dt = (new clsInformacion(objGen)).CargarP_TRANSACCIONESDestino(objUse.SCodigoEmp, txtMoneda0.Text, txtTipoPersona0.Text, txtProducto0.Text, out sError);
        cmbCodigoTRX0.DataTextField = "descripcion";
        cmbCodigoTRX0.DataValueField = "codigo_transaccion";
        cmbCodigoTRX0.DataSource = dt.Tables[0];
        cmbCodigoTRX0.DataBind();
        cmbCodigoTRX0_SelectedIndexChanged(null, null);
    }
    protected void txtCodigoTRX0_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbCodigoTRX0.SelectedValue = txtCodigoTRX0.Text;
            cmbCodigoTRX0_SelectedIndexChanged(null, null);
            lblCodigoTRX0.Text = "";
            txtCodigoTRX0.Focus();
        }
        catch
        {
            lblCodigoTRX0.Text = "No Existe la Transferencia " + txtCodigoTRX0.Text;
            cmbCodigoTRX0_SelectedIndexChanged(null, null);
            txtConceptoTRX0.Focus();
        }
    }
    protected void cmbCodigoTRX0_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoTRX0.Text = cmbCodigoTRX0.SelectedValue.ToString();
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet dt = (new clsInformacion(objGen)).CargarP_CONCEPTOS_TRANSACCIONDestino(objUse.SCodigoEmp, txtMoneda0.Text, txtTipoPersona0.Text,
                                                                        txtProducto0.Text, txtCodigoTRX0.Text, out sError);
        cmbConceptoTRX0.DataTextField = "descripcion";
        cmbConceptoTRX0.DataValueField = "codigo_concepto";
        cmbConceptoTRX0.DataSource = dt.Tables[0];
        cmbConceptoTRX0.DataBind();
        cmbConceptoTRX0_SelectedIndexChanged(null, null);
    }
    protected void txtConceptoTRX0_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbConceptoTRX0.SelectedValue = txtConceptoTRX0.Text;
            cmbConceptoTRX0_SelectedIndexChanged(null, null);
            lblConceptoTRX0.Text = "";
            txtNoCuenta0.Focus();
        }
        catch
        {
            lblConceptoTRX0.Text = "No Existe la Concepto " + txtConceptoTRX0.Text;
            cmbConceptoTRX0_SelectedIndexChanged(null, null);
            txtConceptoTRX0.Focus();
        }
    }
    protected void cmbConceptoTRX0_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtConceptoTRX0.Text = cmbConceptoTRX0.SelectedValue.ToString();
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
        }
        try
        {
            string sMensajeria, sPv_Error;
            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).Cargar_Cuenta_Socio(txtProducto.Text, txtMoneda.Text,
                                                                                    txtTipoPersona.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                    txtNoCuenta.Text, out sMensajeria, out sPv_Error, out sError);
            if (sMensajeria.Trim().Length > 0)
                OKMessageBox2.ShowMessage(sMensajeria);
            if (sPv_Error.Trim().Length > 0)
            {
                OKMessageBox2.ShowMessage(sPv_Error);
                cmdNuevo_Click(null, null);
                return;
            }
            txtNombreCuenta.Text = dt.Tables[0].Rows[0]["cuen_nombre"].ToString();
            txtNorLibreta.Text = dt.Tables[0].Rows[0]["cuen_numero_libreta"].ToString();
            txtCliente.Text = dt.Tables[0].Rows[0]["nombres_socio"].ToString();
            txtCedula.Text = dt.Tables[0].Rows[0]["mcli_numero_id"].ToString();
            txtSaldoDisponible.Text = dt.Tables[0].Rows[0]["cuen_saldo_disp"].ToString();
            txtTotal.Text = dt.Tables[0].Rows[0]["cuen_saldo_total"].ToString();
            Panel1.Style.Add("display", "");
            cmdTransferir.Style.Add("display", "");
            lblCodigoSocio.Text = dt.Tables[0].Rows[0]["codigo_socio"].ToString();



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
        }
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        if (txtNoCuenta0.Text.Trim().Length == 0)
        {
            lblCodSocio.Text = "";
            txtNombreCuenta0.Text = "";
            txtNorLibreta0.Text = "";
            txtCliente0.Text = "";
            txtCedula0.Text = "";
            txtSaldoDisponible0.Text = "";
            txtTotal0.Text = "";
        }
        try
        {
            string sMensajeria, sPv_Error;
            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).Cargar_Cuenta_Socio(txtProducto0.Text, txtMoneda0.Text,
                                                                                    txtTipoPersona0.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                    txtNoCuenta0.Text, out sMensajeria, out sPv_Error, out sError);
            if (sMensajeria.Trim().Length > 0)
                OKMessageBox2.ShowMessage(sMensajeria);
            if (sPv_Error.Trim().Length > 0)
            {
                OKMessageBox2.ShowMessage(sPv_Error);
                cmdNuevo_Click(null, null);
                return;
            }
            lblCodSocio.Text = dt.Tables[0].Rows[0]["codigo_socio"].ToString();
            txtNombreCuenta0.Text = dt.Tables[0].Rows[0]["cuen_nombre"].ToString();
            txtNorLibreta0.Text = dt.Tables[0].Rows[0]["cuen_numero_libreta"].ToString();
            txtCliente0.Text = dt.Tables[0].Rows[0]["nombres_socio"].ToString();
            txtCedula0.Text = dt.Tables[0].Rows[0]["mcli_numero_id"].ToString();
            txtSaldoDisponible0.Text = dt.Tables[0].Rows[0]["cuen_saldo_disp"].ToString();
            txtTotal0.Text = dt.Tables[0].Rows[0]["cuen_saldo_total"].ToString();
        }
        catch (Exception ee)
        {
            string codigoSocio = txtNoCuenta0.Text;

            lblCodSocio.Text = "";
            txtNombreCuenta0.Text = "";
            txtNorLibreta0.Text = "";
            txtCliente0.Text = sError;
            txtCedula0.Text = "";
            txtSaldoDisponible0.Text = "";
            txtTotal0.Text = "";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", codigoSocio.Length == 0 ? "0" : codigoSocio, "ERROR : CARGAR CUENTA SOCIO", "" + ee, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            /*if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR CUENTA SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }*/
        }
    }
    protected void Button3_Click(object sender, EventArgs e)
    {
        if (Convert.ToDecimal(txtValorTransferir.Text) > Convert.ToDecimal(txtTotal.Text))
        {
            OKMessageBox1.ShowMessage("Tiene Saldo Insuficiente", "Elegir");
            txtValorTransferir.Text = "0";
            txtTotalTransferir.Text = "0";
            txtValorTransferir.Focus();
        }
        else
            txtTotalTransferir.Text = txtValorTransferir.Text;
    }
    protected void cmdTransferir_Click(object sender, EventArgs e)
    {
        string sLicitudOUT;


        if (txtNoCuenta0.Text.Trim().Length == 0)
        {
            OKMessageBox1.ShowMessage("Elegir a Quien Transferir", "Elegir");
            return;
        }
        if (txtNoCuenta.Text.Trim().Equals(txtNoCuenta0.Text.Trim()) && txtProducto.Text.Trim().Equals(txtProducto0.Text.Trim()))
        {
            OKMessageBox1.ShowMessage("No Puede Transferir a la misma Cuenta si el producto es el mismo.", "Elegir");
            return;
        }
        if (Convert.ToDecimal(txtValorTransferir.Text) < 0)
        {
            OKMessageBox1.ShowMessage("Tiene Saldo de Cero", "Elegir");
            txtValorTransferir.Text = "0";
            txtValorTransferir.Focus();
            return;
        }
        if (Convert.ToDecimal(txtValorTransferir.Text) > Convert.ToDecimal(txtTotal.Text))
        {
            OKMessageBox1.ShowMessage("Tiene Saldo Insuficiente", "Elegir");
            txtValorTransferir.Text = "0";
            txtValorTransferir.Focus();
            return;
        }
        if (txtNorComrobante.Text.Trim().Length == 0)
        {
            OKMessageBox1.ShowMessage("Digite un Número de Comprobante", "Elegir");
            return;
        }
        //licitud fondos
        string sMensajesLicitud = "";
        lblauxLicitud.Text = "";
        if (((objUsario)Session["usuarios"]).SCodigoRol == "AUX_CONTA" || ((objUsario)Session["usuarios"]).SCodigoRol == "ASIS_CONTA" || ((objUsario)Session["usuarios"]).SCodigoRol == "ANI_ESTR" || ((objUsario)Session["usuarios"]).SCodigoRol == "ANA_OPE" || ((objUsario)Session["usuarios"]).SCodigoRol == "ASIS_OPE" || ((objUsario)Session["usuarios"]).SCodigoRol == "AUX_TESOR") // EXONERA RESTRUCCION DE LICITUD
        {

        }
        else
        {
            DataSet dtLicitud = (new ClsLicitudFondos((objGeneral)Session["servidor"])).ListaLicitudPendientes(((objUsario)Session["usuarios"]).SCodigoEmp, lblCodigoSocio.Text, txtCedula.Text.Trim(), ((objUsario)Session["usuarios"]).SCodigoUser, out sMensajesLicitud, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    lblauxLicitud.Text = sMensajesLicitud;
                    if (lblauxLicitud.Text.Length > 0)
                    {
                        OKMessageBox1.ShowMessage("Error: No se puede Guardar " + lblauxLicitud.Text);
                        return;
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

        }
        //fin licitud
        string sNumTransOrigen, sNumTransDestino, sNumTransferencia;
        objUsario objUser = (objUsario)Session["usuarios"];

        if (txtSecuencial.Text.Trim().Length != 0 || txtSecuencial0.Text.Trim().Length != 0)
        {
            OKMessageBox1.ShowMessage("Ya se realizo una transferencia con estos datos. Por favor presione el boton nuevo para generar una nueva transferencia.");
            return;
        }

        if ((new clsTransaccion((objGeneral)Session["servidor"])).GrabarTransferenciaCuentas(objUser.SCodigoEmp, txtMoneda.Text, txtTipoPersona.Text, objUser.SCodSuc, objUser.SCodAge,
                                                                                txtProducto.Text, txtCodigoTRX.Text, txtConceptoTRX.Text, txtNoCuenta.Text, txtNorLibreta.Text,
                                                                                txtProducto0.Text, txtCodigoTRX0.Text, txtConceptoTRX0.Text, txtNoCuenta0.Text, txtNorLibreta0.Text,
                                                                                txtCedula.Text, txtCedula0.Text, txtNorComrobante.Text, txtValorTransferir.Text, txtObservacion.Text,
                                                                                objUser.SNombreMaquina, objUser.SCodigoUser, out sNumTransOrigen, out sNumTransDestino, out sNumTransferencia,
                                                                                out sLicitudOUT, out sPVError, out sError))
        {
            if (sPVError.Trim().Length == 0)
            {
                try
                {
                    lblTieneLicitud.Text = sLicitudOUT.ToString().Substring(0, 1);
                    lblSecuenciaLicitud.Text = sLicitudOUT.ToString().Substring(1, sLicitudOUT.Length - 1);
                }
                catch (Exception ex)
                {
                    lblTieneLicitud.Text = "N";
                    lblSecuenciaLicitud.Text = "";
                }

                txtCodigo.Text = sNumTransferencia;
                txtSecuencial.Text = sNumTransOrigen;
                txtSecuencial0.Text = sNumTransDestino;
                OKMessageBox3.ShowMessage("Operación Exitosa, presione Imprimir" + lblTieneLicitud.Text + " " + lblSecuenciaLicitud.Text, "Atención");
                cmdImprimir.Visible = true;
                btnImpPDF.Visible = true;
                cmdTransferir.Enabled = false;
                txtValorTransferir.Enabled = false;
            }
            else
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR TRANSFERENCIA CUENTA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR TRANSFERENCIAS CUENTA");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR TRANSFERENCIA CUENTA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR TRANSFERENCIAS CUENTA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void cmdBuscar_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtNoCuenta.Text.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("No Existe Ningun Socio Para la Busqueda", "Busqueda");
                return;
            }
            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarP_LISTA_TRANSFER(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                            txtNoCuenta.Text, out sError);
            grdBusqueda.DataSource = dt.Tables[0];
            grdBusqueda.DataBind();
            if (grdBusqueda.Rows.Count != 0)
                btnNuevo.Visible = false;
            else
                btnNuevo.Visible = true;

            ModalPopupExtender3.Show();
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }

    protected void grdBusqueda_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = ((TextBox)grdBusqueda.Rows[rowNum].FindControl("txtNumtransfer")).Text;
            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarP_BUSCA_TRANSFER(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigo, out sError);
            txtCodigo.Text = dt.Tables[0].Rows[0]["numero_transfer"].ToString();
            txtFecha.Text = dt.Tables[0].Rows[0]["fecha"].ToString();

            txtMoneda.Text = ((TextBox)grdBusqueda.Rows[rowNum].FindControl("txtCodMonedaOGRD")).Text;// dt.Tables[0].Rows[0]["codigo_moneda_o"].ToString();//
            txtMoneda_TextChanged(null, null);
            txtTipoPersona.Text = ((TextBox)grdBusqueda.Rows[rowNum].FindControl("txtCodigoTipoClioGRD")).Text;//dt.Tables[0].Rows[0]["codigo_tipo_cli_o"].ToString();//
            txtTipoPersona_TextChanged(null, null);
            txtProducto.Text = ((TextBox)grdBusqueda.Rows[rowNum].FindControl("txtCodigoProdOGRD")).Text;//dt.Tables[0].Rows[0]["codigo_producto_o"].ToString();//
            txtProducto_TextChanged(null, null);
            txtCodigoTRX.Text = ((TextBox)grdBusqueda.Rows[rowNum].FindControl("txtCodigoTransaOGRD")).Text;//dt.Tables[0].Rows[0]["codigo_transaccion_o"].ToString();//
            txtCodigoTRX_TextChanged(null, null);
            txtConceptoTRX.Text = ((TextBox)grdBusqueda.Rows[rowNum].FindControl("txtCodigoConceptoOGRD")).Text;//dt.Tables[0].Rows[0]["codigo_concepto_o"].ToString();//
            txtConceptoTRX_TextChanged(null, null);
            txtNoCuenta.Text = dt.Tables[1].Rows[0]["cuen_numero_cuenta"].ToString();
            txtNombreCuenta.Text = dt.Tables[1].Rows[0]["cuen_nombre"].ToString();
            txtNorLibreta.Text = dt.Tables[1].Rows[0]["cuen_numero_libreta"].ToString();
            txtSecuencial.Text = ((TextBox)grdBusqueda.Rows[rowNum].FindControl("txtSecuenciaOGRD")).Text;//dt.Tables[0].Rows[0]["secuencia_ori"].ToString();//
            txtCliente.Text = dt.Tables[1].Rows[0]["nombres_socio"].ToString();
            txtCedula.Text = dt.Tables[1].Rows[0]["mcli_numero_id"].ToString();
            txtSaldoDisponible.Text = dt.Tables[1].Rows[0]["cuen_saldo_disp"].ToString();
            txtTotal.Text = dt.Tables[1].Rows[0]["cuen_saldo_total"].ToString();

            txtMoneda0.Text = ((TextBox)grdBusqueda.Rows[rowNum].FindControl("txtCodigoMonedaDGRD")).Text;//dt.Tables[0].Rows[0]["codigo_moneda_d"].ToString();//
            txtMoneda0_TextChanged(null, null);
            txtTipoPersona0.Text = ((TextBox)grdBusqueda.Rows[rowNum].FindControl("txtCodigoTipoCliDGRD")).Text;//dt.Tables[0].Rows[0]["codigo_tipo_cli_d"].ToString();//
            txtTipoPersona0_TextChanged(null, null);
            txtProducto0.Text = ((TextBox)grdBusqueda.Rows[rowNum].FindControl("txtCodigoProdDGRD")).Text;//dt.Tables[0].Rows[0]["codigo_producto_d"].ToString();//
            txtProducto0_TextChanged(null, null);
            txtCodigoTRX0.Text = ((TextBox)grdBusqueda.Rows[rowNum].FindControl("txtCodigoTransaDGRD")).Text;//dt.Tables[0].Rows[0]["codigo_transaccion_d"].ToString();//
            txtCodigoTRX0_TextChanged(null, null);
            txtConceptoTRX0.Text = ((TextBox)grdBusqueda.Rows[rowNum].FindControl("txtCodigoConceptoDGRD")).Text;//dt.Tables[0].Rows[0]["codigo_concepto_d"].ToString();//
            txtConceptoTRX0_TextChanged(null, null);
            txtNoCuenta0.Text = dt.Tables[2].Rows[0]["cuen_numero_cuenta"].ToString();
            txtNombreCuenta0.Text = dt.Tables[2].Rows[0]["cuen_nombre"].ToString();
            txtNorLibreta0.Text = dt.Tables[2].Rows[0]["cuen_numero_libreta"].ToString();
            txtSecuencial0.Text = dt.Tables[0].Rows[0]["secuencia_dest"].ToString();
            txtCliente0.Text = dt.Tables[2].Rows[0]["nombres_socio"].ToString();
            txtCedula0.Text = dt.Tables[2].Rows[0]["mcli_numero_id"].ToString();
            txtSaldoDisponible0.Text = dt.Tables[2].Rows[0]["cuen_saldo_disp"].ToString();
            txtTotal0.Text = dt.Tables[2].Rows[0]["cuen_saldo_total"].ToString();

            txtNorComrobante.Text = ((TextBox)grdBusqueda.Rows[rowNum].FindControl("txtNumComprobanteDGRD")).Text;//dt.Tables[0].Rows[0]["num_comprobante"].ToString();//
            txtValorTransferir.Text = ((Label)grdBusqueda.Rows[rowNum].FindControl("lblValorGRD")).Text;//dt.Tables[0].Rows[0]["valor_transf"].ToString();//Valor
            txtObservacion.Text = ((TextBox)grdBusqueda.Rows[rowNum].FindControl("txtObservacionesGRD")).Text;//dt.Tables[0].Rows[0]["observaciones"].ToString();//
            txtTotalTransferir.Text = ((TextBox)grdBusqueda.Rows[rowNum].FindControl("txtTotalTransaGRD")).Text;//dt.Tables[0].Rows[0]["total_transaccion"].ToString();//

            txtNorComrobante.Attributes.Add("readonly", "readonly");
            txtValorTransferir.Attributes.Add("readonly", "readonly");
            txtObservacion.Attributes.Add("readonly", "readonly");
            txtNoCuenta0.Attributes.Add("readonly", "readonly");

            Panel2.Enabled = false;
            Panel3.Enabled = false;

            LinkButton1.Style.Add("display", "none");
            lnkSocio.Style.Add("display", "none");
            cmdTransferir.Style.Add("display", "none");
            cmdNuevo.Style.Add("display", "");
            cmdImprimir.Visible = true;
            btnImpPDF.Visible = true;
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
        cmbMoneda.SelectedIndex = 0;
        cmbMoneda_SelectedIndexChanged(null, null);
        cmbTipoPersona.SelectedValue = "1";
        cmbTipoPersona_SelectedIndexChanged(null, null);

        txtSecuencial.Text = "";

        txtNoCuenta0.Text = "";
        txtNombreCuenta0.Text = "";
        txtNorLibreta0.Text = "";
        txtCliente0.Text = "";
        txtCedula0.Text = "";
        txtSaldoDisponible0.Text = "";
        txtTotal0.Text = "";
        cmbMoneda0.SelectedIndex = 0;
        cmbMoneda0_SelectedIndexChanged(null, null);
        cmbTipoPersona0.SelectedValue = "1";
        cmbTipoPersona0_SelectedIndexChanged(null, null);

        txtSecuencial0.Text = "";

        txtNorComrobante.Text = "";
        txtObservacion.Text = "";
        txtValorTransferir.Text = "0";
        txtTotalTransferir.Text = "0";

        txtNorComrobante.Attributes.Remove("readonly");
        txtValorTransferir.Attributes.Remove("readonly");
        txtObservacion.Attributes.Remove("readonly");
        txtNoCuenta0.Attributes.Remove("readonly");
        LinkButton1.Style.Add("display", "");
        lnkSocio.Style.Add("display", "");

        Panel2.Enabled = true;
        Panel3.Enabled = true;
        cmdNuevo.Style.Add("display", "none");
        Panel1.Style.Add("display", "none");

        cmdImprimir.Visible = false;
        btnImpPDF.Visible = false;
    }
    protected void cmdNuevo_Click(object sender, EventArgs e)
    {
        nuevo();
    }
    protected void cmdImprimirLibreta_Click(object sender, EventArgs e)
    {
        Response.Redirect("reimpresionLibreta.aspx?codSocio=" + txtNoCuenta.Text);
    }
    protected void cmdImprimir_Click(object sender, EventArgs e)
    {
        ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + "Click" + "');", true);
        imprime();
        //  nuevo();
    }

    private void imprime()
    {
        ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + "Entra a impresión..." + "');", true);

        try
        {
            if (txtNoCuenta.Text.Trim().Length == 0)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + "Nro. De cuenta no válido." + "');", true);
                return;
            }

            objUsario obj = (objUsario)Session["usuarios"];

            string s;
            List<string> L = new List<string>();
            ////s = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5);// +"         " + obj.SNomEmp;

            s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);//elije recibo en TMU
            L.Add(s);
            s = ("" + obj.SNomEmp);
            L.Add(s);
            s = ("   Oficina: " + obj.SNomAge);
            L.Add(s);
            s = "TRANSFERENCIA# " + txtCodigo.Text;
            L.Add(s);
            s = "Cuenta de origen: " + txtNoCuenta.Text;
            L.Add(s);
            s = txtCliente.Text;
            L.Add(s);
            s = ("Cuenta de Destino: " + txtNoCuenta0.Text);
            L.Add(s);
            s = txtCliente0.Text;
            L.Add(s);
            s = (" Transaccion: " + txtConceptoTRX.Text + "  " + cmbConceptoTRX.SelectedItem.Text);
            L.Add(s);
            s = (" Comprobante #: " + txtNorComrobante.Text);
            L.Add(s);
            s = "Fecha y Hora: " + txtFecha.Text;
            L.Add(s);

            s = "Valor: USD " + txtValorTransferir.Text;
            L.Add(s);
            s = "Observaciones: " + txtObservacion.Text;
            L.Add(s);
            s = (" ");
            L.Add(s);
            s = (" ");
            L.Add(s);
            s = ("                __________________________");
            L.Add(s);
            s = ("                       Cajero(a) ---");
            L.Add(s);
            s = ("                    " + obj.SNomApe);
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



            //s = chr(27) + chr(100) + chr(1);
            //L.Add(s);
            //s = chr(27) + chr(100) + chr(1);
            //L.Add(s);
            //s = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5);// +"         " + obj.SNomEmp;
            //L.Add(s);

            //s = (" ");
            //L.Add(s);
            //s = (" ");
            //L.Add(s);
            //s = ("                __________________________");
            //L.Add(s);
            //s = ("                       Firma Socio ");
            //L.Add(s);

            //s = (" ");
            //L.Add(s);
            //s = (" ");
            //L.Add(s);
            //s = ("                __________________________");
            //L.Add(s);
            //s = ("                       Cajero(a) ---");
            //L.Add(s);
            //s = ("                    " + obj.SNomApe);
            //L.Add(s);

            //s = chr(27) + chr(64) + chr(27) + chr(33) + chr(0);
            //L.Add(s);

            agregarTexto(L);
            SINOMessageBox2.ShowMessage("Desea Imprimir la Papeleta", "Transferencia entre Cuentas");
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
    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/TRANSFERENCIASENTRECUENTAS.aspx");
    }

    protected void btnImpPDF_Click(object sender, EventArgs e)
    {
        try
        {
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\ImpTransfCuentas_" + sIP + ".pdf";

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(10.0f, 10.0f, 10.0f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));

            Doc.Open();

            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);

            PdfPTable tcab = new PdfPTable(2);
            tcab.WidthPercentage = 100;
            tcab.TotalWidth = page.Width - 90;
            tcab.LockedWidth = true;
            tcab.HorizontalAlignment = 0;
            float[] widthsCab = new float[] { .2f, .2f };
            tcab.SetWidths(widthsCab);

            PdfPCell celd3 = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, letravalor));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_CENTER;
            celd3.Colspan = 2;
            tcab.AddCell(celd3);

            //--------
            PdfPCell celd4 = new PdfPCell(new Phrase("OFICINA: " + ((objUsario)Session["usuarios"]).SNomAge, letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_CENTER;
            tcab.AddCell(celd4);

            PdfPCell celd5 = new PdfPCell(new Phrase("TRANSFERENCIA # " + txtCodigo.Text, letravalor));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_CENTER;
            tcab.AddCell(celd5);

            Doc.Add(tcab);

            //---------------
            Font TituloCabDet = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
            Font SubtitulosCabDet = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);

            PdfPTable tDetTran = new PdfPTable(4);
            tDetTran.WidthPercentage = 100;
            tDetTran.TotalWidth = page.Width - 90;
            tDetTran.HorizontalAlignment = 0;
            float[] widthstDetTran = new float[] { .05f, .2f, .05f, .2f };
            tDetTran.SetWidths(widthstDetTran);
            tDetTran.SpacingBefore = 10f;

            PdfPCell celd1Det = new PdfPCell(new Phrase("Cuenta de origen" + "\n", SubtitulosCabDet));
            celd1Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
            celd1Det.Colspan = 2;
            tDetTran.AddCell(celd1Det);

            PdfPCell celd2Det = new PdfPCell(new Phrase("Cuenta de Destino" + "\n", SubtitulosCabDet));
            celd2Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd2Det.HorizontalAlignment = Element.ALIGN_CENTER;
            celd2Det.Colspan = 2;
            tDetTran.AddCell(celd2Det);

            //-----------------------

            PdfPCell celd3Det = new PdfPCell(new Phrase("# Cuenta" + "\n", SubtitulosCabDet));
            celd3Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd3Det.HorizontalAlignment = Element.ALIGN_CENTER;
            tDetTran.AddCell(celd3Det);

            PdfPCell celd3DetB = new PdfPCell(new Phrase("Nombre Socio" + "\n", SubtitulosCabDet));
            celd3DetB.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd3DetB.HorizontalAlignment = Element.ALIGN_CENTER;
            tDetTran.AddCell(celd3DetB);

            PdfPCell celd4Det = new PdfPCell(new Phrase("# Cuenta" + "\n", SubtitulosCabDet));
            celd4Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd4Det.HorizontalAlignment = Element.ALIGN_CENTER;
            tDetTran.AddCell(celd4Det);

            PdfPCell celd5Det = new PdfPCell(new Phrase("Nombre Socio" + "\n", SubtitulosCabDet));
            celd5Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd5Det.HorizontalAlignment = Element.ALIGN_CENTER;
            tDetTran.AddCell(celd5Det);

            Doc.Add(tDetTran);

            //----------------------------------------------------

            PdfPTable tRecuadro = new PdfPTable(3);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .4f, .1f, .1f };
            tRecuadro.SetWidths(widthstRecuadro);


            Font LetraContenido = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

            PdfPTable tDetInfComp = new PdfPTable(4);
            tDetInfComp.WidthPercentage = 100;
            tDetInfComp.TotalWidth = page.Width - 90;
            tDetInfComp.HorizontalAlignment = 0;
            float[] widthstDetInfComp = new float[] { .05f, .2f, .05f, .2f };
            tDetInfComp.SetWidths(widthstDetInfComp);

            PdfPCell celd1Det1 = new PdfPCell(new Phrase("\n\n" + txtNoCuenta.Text + "\n\n\n", LetraContenido));
            celd1Det1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1Det1.HorizontalAlignment = Element.ALIGN_CENTER;
            tDetInfComp.AddCell(celd1Det1);

            PdfPCell celd2Det2 = new PdfPCell(new Phrase("\n\n" + txtCliente.Text + "\n\n\n", LetraContenido));
            celd2Det2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2Det2.HorizontalAlignment = Element.ALIGN_LEFT;
            tDetInfComp.AddCell(celd2Det2);

            PdfPCell celd3Det3 = new PdfPCell(new Phrase("\n\n" + txtNoCuenta0.Text + "\n\n\n", LetraContenido));
            celd3Det3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3Det3.HorizontalAlignment = Element.ALIGN_CENTER;
            tDetInfComp.AddCell(celd3Det3);

            PdfPCell celd4Det4 = new PdfPCell(new Phrase("\n\n" + txtCliente0.Text + "\n\n\n", LetraContenido));
            celd4Det4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4Det4.HorizontalAlignment = Element.ALIGN_LEFT;
            tDetInfComp.AddCell(celd4Det4);

            PdfPCell celda = new PdfPCell((tDetInfComp));
            celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celda.HorizontalAlignment = Element.ALIGN_CENTER;
            celda.BorderWidth = 1f;
            celda.Colspan = 3;
            tRecuadro.AddCell(celda);

            Doc.Add(tRecuadro);

            //-------------------------------------------------

            Font LetraValorTit = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font LetraValorDet = FontFactory.GetFont(FontFactory.TIMES, 17, Font.BOLD);
            Font LetraDetOBS = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
            Font LetraDetOBSTit = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);

            PdfPTable tTabValor = new PdfPTable(2);
            tTabValor.WidthPercentage = 100;
            tTabValor.TotalWidth = page.Width - 90;
            tTabValor.HorizontalAlignment = 0;
            float[] widthstTabValor = new float[] { .2f, .2f };
            tTabValor.SetWidths(widthstTabValor);
            //tTabValor.SpacingBefore = 10f;

            PdfPCell celd1Valor = new PdfPCell(new Phrase("VALOR", LetraValorTit));
            celd1Valor.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd1Valor.HorizontalAlignment = Element.ALIGN_CENTER;
            tTabValor.AddCell(celd1Valor);

            PdfPCell celd2Valor = new PdfPCell(new Phrase("Observaciones", LetraDetOBSTit));
            celd2Valor.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd2Valor.HorizontalAlignment = Element.ALIGN_CENTER;
            tTabValor.AddCell(celd2Valor);

            //-------------

            PdfPCell celd3Valor = new PdfPCell(new Phrase(Convert.ToDecimal(txtValorTransferir.Text).ToString("#####0.00"), LetraValorDet));
            celd3Valor.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd3Valor.HorizontalAlignment = Element.ALIGN_CENTER;
            tTabValor.AddCell(celd3Valor);

            PdfPCell celd4Valor = new PdfPCell(new Phrase(txtObservacion.Text, LetraDetOBS));
            celd4Valor.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd4Valor.HorizontalAlignment = Element.ALIGN_LEFT;
            tTabValor.AddCell(celd4Valor);

            Doc.Add(tTabValor);


            Font LetraFechas = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);

            PdfPTable tFecha = new PdfPTable(2);
            tFecha.WidthPercentage = 100;
            tFecha.TotalWidth = page.Width - 90;
            tFecha.HorizontalAlignment = 0;
            float[] widthstFechas = new float[] { .2f, .2f };
            tFecha.SetWidths(widthstFechas);
            tFecha.SpacingBefore = 10f;

            PdfPCell celd1Fechas = new PdfPCell(new Phrase("Fecha y Hora: " + txtFecha.Text, LetraFechas));
            celd1Fechas.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1Fechas.HorizontalAlignment = Element.ALIGN_LEFT;
            celd1Fechas.Colspan = 2;
            tFecha.AddCell(celd1Fechas);

            //--------------------

            PdfPCell celd2Fechas = new PdfPCell(new Phrase("\n\n\n" + "_____________________________________________" + "\n\n" +
                                                                      "Socio: " + txtCliente.Text + "\n" +
                                                                      "C.I/RUC: " + txtCedula.Text, LetraFechas));
            celd2Fechas.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2Fechas.HorizontalAlignment = Element.ALIGN_LEFT;
            tFecha.AddCell(celd2Fechas);

            PdfPCell celd3Fechas = new PdfPCell(new Phrase("\n\n\n" + "_____________________________________________" + "\n\n" +
                                                                      "Usuario: " + ((objUsario)Session["usuarios"]).SCodigoUser + " " + ((objUsario)Session["usuarios"]).SNomApe, LetraFechas));
            celd3Fechas.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3Fechas.HorizontalAlignment = Element.ALIGN_LEFT;
            tFecha.AddCell(celd3Fechas);

            Doc.Add(tFecha);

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
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR PDF ");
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
    {//PAPELETA

        try
        {
            if (txtNoCuenta.Text.Trim().Length == 0)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + "Nro. De cuenta no válido." + "');", true);
                return;
            }

            objUsario obj = (objUsario)Session["usuarios"];

            string s;
            List<string> L = new List<string>();
            s = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5);// +"         " + obj.SNomEmp;
            L.Add(s);
            s = ("" + obj.SNomEmp + "   Oficina: " + obj.SNomAge);
            L.Add(s);
            s = "TRANSFERENCIA# " + txtCodigo.Text;
            L.Add(s);
            s = "Cuenta de origen: " + txtNoCuenta.Text + "                   Cuenta de Destino: " + txtNoCuenta0.Text;
            L.Add(s);
            s = txtCliente.Text + "               " + txtCliente0.Text;
            L.Add(s);
            s = "Fecha y Hora: " + txtFecha.Text;
            L.Add(s);
            //s = "";
            //L.Add(s);
            s = "Valor: USD " + txtValorTransferir.Text;
            L.Add(s);
            s = "Observaciones: " + txtObservacion.Text;
            L.Add(s);
            s = chr(27) + chr(100) + chr(1);
            L.Add(s);
            s = chr(27) + chr(100) + chr(1);
            L.Add(s);
            s = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5);// +"         " + obj.SNomEmp;
            L.Add(s);

            //s = (" ");
            //L.Add(s);
            //s = (" ");
            //L.Add(s);
            //s = ("                __________________________");
            //L.Add(s);
            //s = ("                       Firma Socio ");
            //L.Add(s);
            s = (obj.SNomApe + "                                                   " + txtCedula.Text);
            L.Add(s);
            //s = (" ");
            //L.Add(s);
            //s = (" ");
            //L.Add(s);
            //s = ("                __________________________");
            //L.Add(s);
            //s = ("                       Cajero(a) ---");
            //L.Add(s);
            //s = ("                    " + obj.SNomApe);
            //L.Add(s);

            s = chr(27) + chr(64) + chr(27) + chr(33) + chr(0);
            L.Add(s);

            agregarTexto(L);
        }
        catch (Exception ex)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + ex.Message + "');", true);
        }
    }
    void omb_NO2ButtonPressed(object sender, EventArgs args)
    {
        //SINOMessageBox2.ShowMessage("Desea Imprimir la Papeleta", "Transacciones");
    }
}