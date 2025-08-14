using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
// para configuración de idioma y puntos decimales
using System.Globalization;
using System.Threading;
using Neodynamic.SDK.Web;
using System.Diagnostics;
using CapaDeValidacion;

//
public partial class Default3 : System.Web.UI.Page
{
    const string PRINTER_COMMANDS = "-PrinterCommands";

    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "C12_F_CAJ10_LC";

    protected void Page_Load(object sender, EventArgs e)
    {
        preparaImpresionComandos();

        //para que tome el punto como separador de decimal.
        Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-US", false);
        CultureInfo forceDotCulture = new CultureInfo("en-US", true);
        forceDotCulture.NumberFormat.DigitSubstitution = DigitShapes.NativeNational;
        forceDotCulture.NumberFormat.NumberDecimalSeparator = ".";
        Thread.CurrentThread.CurrentCulture = forceDotCulture;

        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);
        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OkButtonPressed);

        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);

        OKMessageBox3.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb3_OkButtonPressed);

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            DataSet dt1 = (new clsInformacion((objGeneral)Session["servidor"])).CargarMoneda(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            lstMoneda.DataTextField = "descripcion_moneda";
            lstMoneda.DataValueField = "codigo_moneda";
            lstMoneda.DataSource = dt1.Tables[0];
            lstMoneda.DataBind();
            lstMoneda_SelectedIndexChanged(null, null);
            Panel2.Style.Add("display", "none");
            Panel3.Style.Add("display", "none");
            Panel4.Style.Add("display", "none");
            txtTotal.Attributes.Add("readonly", "readonly");
            TotalTotal.Attributes.Add("readonly", "readonly");
            txtPagarTotal.Attributes.Add("readonly", "readonly");
            txtSaldo.Attributes.Add("readonly", "readonly");
            txtLiquidacion.Attributes.Add("readonly", "readonly");
            txtDesglose.Attributes.Add("readonly", "readonly");

            txtTotal.Attributes.Add("style", "TEXT-ALIGN: right");
            txtValorDevolucion.Attributes.Add("style", "TEXT-ALIGN: right");
            txtDesglose.Attributes.Add("style", "TEXT-ALIGN: right");
            txtLiquidacion.Attributes.Add("style", "TEXT-ALIGN: right");
            TotalTotal.Attributes.Add("style", "TEXT-ALIGN: right");
            txtPagarTotal.Attributes.Add("style", "TEXT-ALIGN: right");
            txtSaldo.Attributes.Add("style", "TEXT-ALIGN: right");

            try
            {
                string sPv_Error;
                DataSet dt2 = (new clsLiquidacionCuentas((objGeneral)Session["servidor"])).ListarMotivoSalida(out sError, out sPv_Error);
                if (sError.Length == 0)
                {
                    if (sPv_Error.Length == 0)
                    {
                        ddMotivoSalida.DataValueField = "CODIGO";
                        ddMotivoSalida.DataTextField = "DESCRIPCION";
                        ddMotivoSalida.DataSource = dt2.Tables[0];
                        ddMotivoSalida.DataBind();

                        ddMotivoSalida_SelectedIndexChanged(null, null);
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR MOTIVO SALIDA", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR MOTIVO SALIDA");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR MOTIVO SALIDA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR MOTIVO SALIDA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR MOTIVO SALIDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR MOTIVO SALIDA");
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

    #region CIERRE CUENTAS
    private void consultaUsuarioWeb(out int existe,out string mensajeError, out string etiqueta)
    {
        string sPV_Error;

        existe = 0;
        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = (new clsLiquidacionCuentas((objGeneral)Session["servidor"])).verificaUsuarioWeb(txtSocio.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                        existe = 1;
                    else
                        existe = 0;
                }
                else
                {
                    etiqueta = "MENSAJE_BD : CONSULTA USUARIO WEB";
                    mensajeError = sPV_Error;
                }
            }
            else
            {
                etiqueta = "ERROR : CONSULTA USUARIO WEB";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: CONSULTA USUARIO WEB";
            mensajeError = "" + ex;
        }
    }
    #endregion

    r2d2 r = new r2d2();

    protected void txtMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            lstMoneda.SelectedValue = txtMoneda.Text;
            lstMoneda_SelectedIndexChanged(null, null);
        }
        catch
        {
            txtMoneda.Text = "";
        }
    }
    protected void lstMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtMoneda.Text = lstMoneda.SelectedValue;
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        if (txtSocio.Text.Trim().Length == 0)
        {
            txtCodigoLiquidacion.Text = "";
            txtSocio.Text = "";
            txtNombreSocio.Text = "";
            txtNumeroID.Text = "";
            grdCuentas.DataSource = null;
            grdCuentas.DataBind();
            Panel2.Style.Add("display", "none");
            Panel3.Style.Add("display", "none");
            Panel4.Style.Add("display", "none");
            return;
        }
        try
        {
            string sNombre, sId;
            DataSet dt = (new clsLiquidacionCuentas((objGeneral)Session["servidor"])).CargarP_OBTIENE_CUENTAS(
                                        ((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text, txtSocio.Text, out sNombre,
                                        out sId, out sError);


            txtCodigoLiquidacion.Text = "";
            txtNombreSocio.Text = sNombre;
            txtNumeroID.Text = sId;
            txtFechaLiquidacion.Text = System.DateTime.Today.ToString();

            grdCuentas.DataSource = dt.Tables[0];
            grdCuentas.DataBind();

            grdNoLiquidar.DataSource = dt.Tables[2];
            grdNoLiquidar.DataBind();

            lblLiquidaCuentas.Text = dt.Tables[1].Rows.Count.ToString();
            grdLiquidar.DataSource = dt.Tables[1];
            grdLiquidar.Enabled = true;
            grdLiquidar.DataBind();

            Panel2.Style.Add("display", "");
            Panel3.Style.Add("display", "");
            Panel4.Style.Add("display", "");
            btnEfectivo.Style.Add("display", "");
            if (dt.Tables[1].Rows.Count != 0)
            {
                txtObservacion.Text = dt.Tables[1].Rows[0]["OBSERVACION"].ToString();
                txtMotivoDevolucion.Text = dt.Tables[1].Rows[0]["MOTIVO_SALIDA"].ToString();
            }
            txtDesglose.Attributes.Remove("readonly");
            txtMotivoDevolucion.Attributes.Remove("readonly");
            txtObservacion.Attributes.Remove("readonly");
            txtTotal.Text = "0.00";
            txtPagarTotal.Text = "0.00";
            TotalTotal.Text = "0.00";
            txtSaldo.Text = "0.00";
            txtDesglose.Text = "0.00";
            txtLiquidacion.Text = "0.00";
            txtValorDevolucion.Text = "0.00";
            CargarBilletes();
            
            //--OJO requerimiento 2019
            /*if (dt.Tables[1].Rows[0]["ESTADO_APROBACION"].ToString().Equals("A"))
            {
                chkLiquidarTodasCuentas.Checked = true;
                chkLiquidarTodasCuentas_CheckedChanged(null, null);
                chkLiquidarTodasCuentas.Enabled = false;
                grdLiquidar.Enabled = false;
            }*/
            //else
            //{
            //    cmdNuevo_Click(null,null);
            //    OKMessageBox1.ShowMessage("Aún no existe aprobacion para liquidar esta Cuenta...", "Atención");
            //    return;

            //}
        }
        catch (Exception ee)
        {
            txtCodigoLiquidacion.Text = "";
            txtSocio.Text = "";
            txtNombreSocio.Text = "";
            txtNumeroID.Text = "";
            txtFechaLiquidacion.Text = ee.Message + sError;
            grdCuentas.DataSource = null;
            grdCuentas.DataBind();
            Panel2.Style.Add("display", "none");
            Panel3.Style.Add("display", "none");
            Panel4.Style.Add("display", "none");
        }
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
    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
    }
    private void agregarTextoFile(List<string> L)
    {
        string sIP = Request.UserHostAddress;
        string fic = Server.MapPath("~/tmpo/LiqCta_" + sIP + ".txt");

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

    }



    protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
    {
        int count = 0;
        CheckBox dd = (CheckBox)sender;
        if (dd.Checked)
        {
            GridViewRow objFila = (GridViewRow)dd.Parent.Parent;
            TextBox tCodProd = (TextBox)objFila.FindControl("txtCodigoProducto");
            TextBox tCuen = (TextBox)objFila.FindControl("txtNumeroCuenta");
            string sPVError = (new clsLiquidacionCuentas((objGeneral)Session["servidor"])).CargarP_VALIDACIONES_GENERALES(((objUsario)Session["usuarios"]).SCodigoEmp, txtSocio.Text, tCuen.Text, tCodProd.Text, out sError).Trim();
            if (sPVError.Length != 0)
            {
                dd.Checked = false;
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : VALIDACIÓN GENERAL", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : VALIDACIÓN GENERAL");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        Decimal dValor = 0;
        for (int i = 0; i < grdLiquidar.Rows.Count; i++)
        {
            if (((CheckBox)grdLiquidar.Rows[i].FindControl("CheckBox1")).Checked)
            {
                dValor += Convert.ToDecimal(((TextBox)grdLiquidar.Rows[i].FindControl("txtTotal")).Text);

                count++;
            }
        }
        txtTotal.Text = r.solo((dValor - Convert.ToDecimal(txtValorDevolucion.Text)).ToString(), ".");
        if (Convert.ToDecimal(TotalTotal.Text) > Convert.ToDecimal(txtTotal.Text))
        {
            CargarBilletes();
            TotalTotal.Text = "0.00";
        }
        txtPagarTotal.Text = r.solo((dValor - Convert.ToDecimal(txtValorDevolucion.Text)).ToString(), ".");
        txtSaldo.Text = r.solo((Convert.ToDecimal(txtPagarTotal.Text) - Convert.ToDecimal(TotalTotal.Text)).ToString(), ".");


        if (count == int.Parse(lblLiquidaCuentas.Text))
            chkLiquidarTodasCuentas.Checked = true;
        else
            chkLiquidarTodasCuentas.Checked = false;
    }

    public void CargarBilletes()
    {
        if (txtMoneda.Text.Length == 0)
            return;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet dt1 = (new clsInformacion(objGen)).
                    CargarDatosEfectivo(objUse.SCodigoEmp, txtMoneda.Text, out sError);
        grdBilletes.DataSource = dt1.Tables[0];
        grdBilletes.Visible = true;
        grdBilletes.DataBind();
    }

    protected void grdBilletes_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            TextBox txt = (TextBox)e.Row.FindControl("TextBox1");
            TextBox txt1 = (TextBox)e.Row.FindControl("txtCantidad");
            txt1.Attributes.Add("onBlur", "concatenar(" + txt.Text + ");");
        }
    }

    #region CIERRE CUENTAS
    private void guardarLiquidacion(out string mensajeError, out string etiqueta)
    {
        string sLicitudOUT, sNumeroLicitud, sCuentaLicitudOUT, sCodProdLicitudOUT, sValorLicitudOUT;
        
        etiqueta = "";
        mensajeError = "";

        try
        {

            if (Convert.ToDecimal(txtSaldo.Text) == 0)
            {
                DataTable dtCuentasLiquidadas = new DataTable();
                dtCuentasLiquidadas.Columns.Add(new DataColumn("CodProducto", typeof(string)));
                dtCuentasLiquidadas.Columns.Add(new DataColumn("NumCuenta", typeof(string)));
                dtCuentasLiquidadas.Columns.Add(new DataColumn("NombreCuenta", typeof(string)));
                dtCuentasLiquidadas.Columns.Add(new DataColumn("SaldoTotalCuenta", typeof(string)));
                dtCuentasLiquidadas.Columns.Add(new DataColumn("SaldoDispoCuenta", typeof(string)));
                dtCuentasLiquidadas.Columns.Add(new DataColumn("ProvisionCuenta", typeof(string)));
                #region CIERRE CUENTAS
                dtCuentasLiquidadas.Columns.Add(new DataColumn("Estado", typeof(string)));
                #endregion

                #region CIERRE CUENTAS
                for (int i = 0; i < grdLiquidar.Rows.Count; i++)
                {
                    if (((CheckBox)grdLiquidar.Rows[i].FindControl("CheckBox1")).Checked)
                    {
                        if (((TextBox)grdLiquidar.Rows[i].FindControl("txtCodigoProducto")).Text != "2")
                        {
                            string sCodProducto = ((TextBox)grdLiquidar.Rows[i].FindControl("txtCodigoProducto")).Text;
                            string sNumCuenta = ((TextBox)grdLiquidar.Rows[i].FindControl("txtNumeroCuenta")).Text;
                            string sNomCuenta = ((TextBox)grdLiquidar.Rows[i].FindControl("txtNombreCuenta")).Text;
                            string sSaldoTotalCuenta = ((TextBox)grdLiquidar.Rows[i].FindControl("txtSaldo")).Text;
                            string sSaldoDisponible = ((TextBox)grdLiquidar.Rows[i].FindControl("txtTotal")).Text;
                            string sProvision = ((TextBox)grdLiquidar.Rows[i].FindControl("txtProvision")).Text;
                            string estado = ((TextBox)grdLiquidar.Rows[i].FindControl("txtEstado")).Text;
                            dtCuentasLiquidadas.Rows.Add(sCodProducto, sNumCuenta, sNomCuenta, sSaldoTotalCuenta, sSaldoDisponible, sProvision, estado);
                        }
                    }
                }

                for (int i = 0; i < grdLiquidar.Rows.Count; i++)
                {
                    if (((CheckBox)grdLiquidar.Rows[i].FindControl("CheckBox1")).Checked)
                    {
                        if (((TextBox)grdLiquidar.Rows[i].FindControl("txtCodigoProducto")).Text == "2")
                        {
                            string sCodProducto = ((TextBox)grdLiquidar.Rows[i].FindControl("txtCodigoProducto")).Text;
                            string sNumCuenta = ((TextBox)grdLiquidar.Rows[i].FindControl("txtNumeroCuenta")).Text;
                            string sNomCuenta = ((TextBox)grdLiquidar.Rows[i].FindControl("txtNombreCuenta")).Text;
                            string sSaldoTotalCuenta = ((TextBox)grdLiquidar.Rows[i].FindControl("txtSaldo")).Text;
                            string sSaldoDisponible = ((TextBox)grdLiquidar.Rows[i].FindControl("txtTotal")).Text;
                            string sProvision = ((TextBox)grdLiquidar.Rows[i].FindControl("txtProvision")).Text;
                            string estado = ((TextBox)grdLiquidar.Rows[i].FindControl("txtEstado")).Text;
                            dtCuentasLiquidadas.Rows.Add(sCodProducto, sNumCuenta, sNomCuenta, sSaldoTotalCuenta, sSaldoDisponible, sProvision, estado);
                        }
                    }
                }
                #endregion

                if (dtCuentasLiquidadas.Rows.Count == 0)
                {
                    etiqueta = "MENSAJE";
                    mensajeError = "No existen cuentas para liquidar.";
                    return;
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

                r2d2 r = new r2d2();

                string sDevCodigoLiquidacion, sPVError;
                objUsario objUse = (objUsario)Session["usuarios"];
                if ((new clsLiquidacionCuentas((objGeneral)Session["servidor"])).GrabarLiquidacion(objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge,
                                                        txtMoneda.Text, txtSocio.Text, txtMotivoDevolucion.Text, txtTotal.Text, txtValorDevolucion.Text,
                                                        txtDesglose.Text, txtLiquidacion.Text, txtObservacion.Text, dtCuentasLiquidadas, dtB, "1", "1", "1",
                                                        objUse.SCodigoUser, objUse.SNombreMaquina, out sLicitudOUT, out sNumeroLicitud,
                                                        out sCuentaLicitudOUT, out sCodProdLicitudOUT, out sValorLicitudOUT, out sDevCodigoLiquidacion, txtCodMotivoSalida.Text, chkLiquidarTodasCuentas.Checked ? "S" : "N",
                                                        out sPVError, out sError))
                {
                    if (sPVError.Trim().Length == 0)
                    {
                        lblCodigoProLicitud.Text = sCodProdLicitudOUT;
                        lblCuentaLicitud.Text = sCuentaLicitudOUT;
                        lblValorLicitud.Text = sValorLicitudOUT;
                        lblTieneLicitud.Text = sLicitudOUT;
                        lblNumeroLicitud.Text = sNumeroLicitud;

                        txtCodigoLiquidacion.Text = sDevCodigoLiquidacion;
                        lblCodLiquidacion.Text = sDevCodigoLiquidacion;

                        //SINOMessageBox1.ShowMessage("Operación ejecutada exitosamente, ¿Desea Imprimir?");
                    }
                    else
                    {
                        etiqueta = "MENSAJE_BD : GUARDAR LIQUIDACIÓN";
                        mensajeError = sPVError;
                    }
                }
                else
                {
                    etiqueta = "ERROR : GUARDAR LIQUIDACIÓN";
                    mensajeError = sError;
                }
            }
            else
            {
                etiqueta = "MENSAJE";
                mensajeError = "Aún existe un saldo de " + txtSaldo.Text + ". Realize el respectivo desglose.";
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception : GUARDAR LIQUIDACIÓN";
            mensajeError = "" + ex;
        }
    }
    #endregion

    protected void cmdGrabar_Click(object sender, EventArgs e)
    {
        int existe = 0, cuentaCertificado = 0;
        string mensajeError, etiqueta, validaTC = "";

        for (int i = 0; i < grdLiquidar.Rows.Count; i++)
        {
            if (((CheckBox)grdLiquidar.Rows[i].FindControl("CheckBox1")).Checked)
            {
                if (((TextBox)grdLiquidar.Rows[i].FindControl("txtCodigoProducto")).Text == "2")
                {
                    cuentaCertificado = 1;
                    break;
                }
            }
        }


        if (cuentaCertificado == 1)
        {
            consultaUsuarioWeb(out existe, out mensajeError, out etiqueta);
            if (mensajeError.Length == 0)
            {
                if (existe == 1)
                {
                    SINOMessageBox2.ShowMessage("SOCIO MANTIENE HABILITADOS USUARIOS DE CREA MOVIL/VIRTUAL DESEA DESHABILITAR");
                }
                else
                {
                    guardarLiquidacion(out mensajeError, out etiqueta);
                    if (mensajeError.Length == 0)
                    {
                        SINOMessageBox1.ShowMessage("Operación ejecutada exitosamente, ¿Desea Imprimir?");
                    }
                    else
                    {
                        if (etiqueta == "MENSAJE")
                        {
                            OKMessageBox1.ShowMessage(mensajeError, etiqueta);
                        }
                        else
                        {
                            if (validaTC == "TCR")
                            {
                                mensajeError = mensajeError.Substring(3, mensajeError.Length);
                                OKMessageBox3.ShowMessage(mensajeError);
                            }
                            else
                            {
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError + validaTC, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, etiqueta);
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
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, etiqueta);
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
            guardarLiquidacion(out mensajeError, out etiqueta);
            if (mensajeError.Length == 0)
            {
                SINOMessageBox1.ShowMessage("Operación ejecutada exitosamente, ¿Desea Imprimir?");
            }
            else
            {
                if (etiqueta == "MENSAJE")
                {
                    OKMessageBox1.ShowMessage(mensajeError, etiqueta);
                }
                else
                {
                    validaTC = mensajeError.Substring(0, 3);
                    if (validaTC == "TCR")
                    {
                        mensajeError = mensajeError.Substring(3, mensajeError.Length - 3);
                        OKMessageBox3.ShowMessage(mensajeError);
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, etiqueta);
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
    }

    void omb3_OkButtonPressed(object sender, EventArgs args)
    {
        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "BLOQUEO DESBLOQUEO", "NuevaPestanaBloqDesbloqTC('" + txtSocio.Text + "');", true);
    }

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        string mensajeError, etiqueta;

        guardarLiquidacion(out mensajeError, out etiqueta);
        if (mensajeError.Length == 0)
        {
            SINOMessageBox1.ShowMessage("Operación ejecutada exitosamente, ¿Desea Imprimir?");
        }
        else
        {
            if (etiqueta == "MENSAJE")
            {
                OKMessageBox1.ShowMessage(mensajeError, etiqueta);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, etiqueta);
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
    //private void imprimirLiquidacion()
    //{

    //}
    protected void cmdNuevo_Click(object sender, EventArgs e)
    {
        txtCodigoLiquidacion.Text = "";
        txtSocio.Text = "";
        txtNombreSocio.Text = "";
        txtNumeroID.Text = "";
        txtFechaLiquidacion.Text = System.DateTime.Today.ToString();
        grdCuentas.DataSource = null;
        grdCuentas.DataBind();
        grdNoLiquidar.DataSource = null;
        grdNoLiquidar.DataBind();
        grdLiquidar.DataSource = null;
        grdLiquidar.DataBind();
        Panel2.Style.Add("display", "none");
        Panel3.Style.Add("display", "none");
        Panel4.Style.Add("display", "none");
        txtTotal.Text = "0.00";
        txtPagarTotal.Text = "0.00";
        TotalTotal.Text = "0.00";
        txtSaldo.Text = "0.00";
        txtDesglose.Text = "0.00";
        txtLiquidacion.Text = "0.00";
        txtValorDevolucion.Text = "0.00";
        btnEfectivo.Style.Add("display", "");
        txtDesglose.Attributes.Add("readonly", "");
        txtMotivoDevolucion.Attributes.Add("readonly", "");
        txtObservacion.Attributes.Add("readonly", "");
        chkLiquidarTodasCuentas.Checked = false;
    }
    protected void cmdBuscarLiquidacion_Click(object sender, EventArgs e)
    {
        DataSet dt = (new clsLiquidacionCuentas((objGeneral)Session["servidor"])).CargarP_LISTA_LIQUIDACION(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                    txtSocio.Text, out sError);
        grdBusqueda.DataSource = dt.Tables[0];
        grdBusqueda.DataBind();
        ModalPopupExtender3.Show();
    }
    protected void grdBusqueda_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                string sCodigo = ((TextBox)grdBusqueda.Rows[rowNum].FindControl("txtCodigoLiquidacionB")).Text;
                DataSet dt = (new clsLiquidacionCuentas((objGeneral)Session["servidor"])).CargarP_BUSCA_LIQUIDACION(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                            sCodigo, out sError);
                txtCodigoLiquidacion.Text = dt.Tables[0].Rows[0]["codigo_liquidacion"].ToString();
                txtMoneda.Text = dt.Tables[0].Rows[0]["codigo_moneda"].ToString();
                txtMoneda_TextChanged(null, null);
                txtFechaLiquidacion.Text = dt.Tables[0].Rows[0]["fecha_liquidacion"].ToString();
                txtMotivoDevolucion.Text = dt.Tables[0].Rows[0]["motivo_deduccion"].ToString();
                txtValorDevolucion.Text = r.solo(dt.Tables[0].Rows[0]["valor_deduccion"].ToString(), ".");
                txtTotal.Text = r.solo(dt.Tables[0].Rows[0]["saldo_total_cuenta"].ToString(), ".");
                txtDesglose.Text = r.solo(dt.Tables[0].Rows[0]["total_liquidacion"].ToString(), ".");
                txtLiquidacion.Text = r.solo(dt.Tables[0].Rows[0]["total_liquidacion"].ToString(), ".");
                txtObservacion.Text = dt.Tables[0].Rows[0]["observaciones"].ToString();

                ddMotivoSalida.SelectedValue = dt.Tables[0].Rows[0]["motivo_salida"].ToString();
                ddMotivoSalida_SelectedIndexChanged(null, null);

                grdLiquidar.DataSource = dt.Tables[1];
                grdLiquidar.Enabled = false;
                grdLiquidar.DataBind();
                grdNoLiquidar.DataSource = null;
                grdNoLiquidar.DataBind();
                Panel4.Style.Add("display", "none");
                btnEfectivo.Style.Add("display", "none");
                txtDesglose.Attributes.Add("readonly", "readonly");
                txtMotivoDevolucion.Attributes.Add("readonly", "readonly");
                txtObservacion.Attributes.Add("readonly", "readonly");
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("Error en Búsqueda liquidación " + ex + " ", "Atención");
            }
        }
    }
    protected void cmdReimprimir_Click(object sender, EventArgs e)
    {//lógica de impresión


        if (txtCodigoLiquidacion.Text.Trim().Length != 0)
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsLiquidacionCuentas(objGen)).CargarP_BUSCA_LIQUIDACION(objUse.SCodigoEmp, txtCodigoLiquidacion.Text, out sError);

            string s;
            List<string> L = new List<string>();
            s = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5);// +"         " + obj.SNomEmp;
            L.Add(s);

            L.Add("           " + objUse.SNomEmp);
            s = ("           LIQUIDACIÓN DE CUENTA ");
            L.Add(s);
            s = (" ");
            L.Add(s);

            s = ("Socio(a)   :  " + dt.Tables[0].Rows[0]["nombres"].ToString() + "     Codigo : " + dt.Tables[0].Rows[0]["codigo_socio"].ToString());
            L.Add(s);
            s = ("Sucursal   :  " + objUse.SNomSuc);
            L.Add(s);
            s = ("Usuario    :  " + objUse.SNomApe);
            L.Add(s);
            s = ("Fecha Liquidación : " + dt.Tables[0].Rows[0]["fecha_liquidacion"].ToString() + "         Impresión : " + System.DateTime.Now.ToString("dd/MM/yyyy H:mm:ss"));
            L.Add(s);

            s = ("  _____________________________________________________________________________");
            L.Add(s);
            s = "     PRODUCTO                | CUENTA # |    SALDO    |  INTERES |    SUBTOTAL  ";
            L.Add(s);
            s = ("  -----------------------------------------------------------------------------");
            L.Add(s);

            clsTexto t = new clsTexto();
            for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
            {
                s = t.igualaIzq(dt.Tables[1].Rows[i]["nombre_producto"].ToString().Trim(), 22)
                    + t.igualaIzq(dt.Tables[1].Rows[i]["cuen_numero_cuenta"].ToString().Trim(), 15)
                    + "        " + t.igualaDer(Convert.ToDecimal(dt.Tables[1].Rows[i]["cuen_saldo_total"].ToString()).ToString("###,###.00").Trim(), 15)
                    + t.igualaDer(Convert.ToDecimal(dt.Tables[1].Rows[i]["provision"].ToString()).ToString("###,###.00").Trim(), 9)
                    + t.igualaDer(Convert.ToDecimal(dt.Tables[1].Rows[i]["total"].ToString()).ToString("###,###.00").Trim(), 15);
                L.Add(s);
            }

            s = ("  -----------------------------------------------------------------------------");
            L.Add(s);
            s = ("                                              SubTotal    :    " + t.igualaIzq(Convert.ToDecimal(dt.Tables[0].Rows[0]["total_liquidacion"].ToString()).ToString("###,###.00").Trim(), 12));
            L.Add(s);
            s = ("                                              Deducciones :    " + t.igualaIzq(Convert.ToDecimal(dt.Tables[0].Rows[0]["valor_deduccion"].ToString()).ToString("###,###.00").Trim(), 12));
            L.Add(s);
            s = ("                                Transferencias a Reservas :            0.00 ");//+ t.igualaIzq(dt.Tables[1].Rows[0]["nombre_producto"].ToString().Trim(), 12));
            L.Add(s);
            s = ("                                                           --------------------");
            L.Add(s);
            s = ("                                        Total a Recibir   :    " + t.igualaIzq(Convert.ToDecimal(dt.Tables[0].Rows[0]["saldo_total_cuenta"].ToString()).ToString("###,###.00").Trim(), 12));
            L.Add(s);
            s = ("Deducción : " + t.igualaDer(dt.Tables[0].Rows[0]["motivo_deduccion"].ToString().Trim(), 50));
            L.Add(s);
            s = (" ");
            L.Add(s);
            s = (" ");
            L.Add(s);
            s = ("                          -------------------------------  ");
            L.Add(s);
            s = ("                                    RECIBIDO               ");
            L.Add(s);

            s = chr(27) + chr(64) + chr(27) + chr(33) + chr(0);
            L.Add(s);

            agregarTexto(L);


        }
        else
        {
            OKMessageBox1.ShowMessage("Código de liquidación NO válido", "Atención");
        }
    }



    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {//LOGICA DE IMPRESIÓN AQUÍ
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        DataSet dt = (new clsLiquidacionCuentas(objGen)).CargarP_BUSCA_LIQUIDACION(objUse.SCodigoEmp, txtCodigoLiquidacion.Text, out sError);

        string s;
        List<string> L = new List<string>();
        s = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5);// +"         " + obj.SNomEmp;
        L.Add(s);

        L.Add("           " + objUse.SNomEmp);
        s = ("           LIQUIDACIÓN DE CUENTA ");
        L.Add(s);
        s = (" ");
        L.Add(s);

        s = ("Socio(a)   :  " + dt.Tables[0].Rows[0]["nombres"].ToString() + "     Codigo : " + dt.Tables[0].Rows[0]["codigo_socio"].ToString());
        L.Add(s);
        s = ("Sucursal   :  " + objUse.SNomSuc);
        L.Add(s);
        s = ("Usuario    :  " + objUse.SNomApe);
        L.Add(s);
        s = ("Fecha Liquidación : " + dt.Tables[0].Rows[0]["fecha_liquidacion"].ToString() + "         Impresión : " + System.DateTime.Now.ToString("dd/MM/yyyy H:mm:ss"));
        L.Add(s);

        s = ("  _____________________________________________________________________________");
        L.Add(s);
        s = "     PRODUCTO                | CUENTA # |    SALDO    |  INTERES |    SUBTOTAL  ";
        L.Add(s);
        s = ("  -----------------------------------------------------------------------------");
        L.Add(s);

        clsTexto t = new clsTexto();
        for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
        {
            s = t.igualaIzq(dt.Tables[1].Rows[i]["nombre_producto"].ToString().Trim(), 22)
                + t.igualaIzq(dt.Tables[1].Rows[i]["cuen_numero_cuenta"].ToString().Trim(), 15)
                + "        " + t.igualaDer(Convert.ToDecimal(dt.Tables[1].Rows[i]["cuen_saldo_total"].ToString()).ToString("###,###.00").Trim(), 15)
                + t.igualaDer(Convert.ToDecimal(dt.Tables[1].Rows[i]["provision"].ToString()).ToString("###,###.00").Trim(), 9)
                + t.igualaDer(Convert.ToDecimal(dt.Tables[1].Rows[i]["total"].ToString()).ToString("###,###.00").Trim(), 15);
            L.Add(s);
        }

        s = ("  -----------------------------------------------------------------------------");
        L.Add(s);
        s = ("                                              SubTotal    :    " + t.igualaIzq(Convert.ToDecimal(dt.Tables[0].Rows[0]["total_liquidacion"].ToString()).ToString("###,###.00").Trim(), 12));
        L.Add(s);
        s = ("                                              Deducciones :    " + t.igualaIzq(Convert.ToDecimal(dt.Tables[0].Rows[0]["valor_deduccion"].ToString()).ToString("###,###.00").Trim(), 12));
        L.Add(s);
        s = ("                                Transferencias a Reservas :            0.00 ");//+ t.igualaIzq(dt.Tables[1].Rows[0]["nombre_producto"].ToString().Trim(), 12));
        L.Add(s);
        s = ("                                                           --------------------");
        L.Add(s);
        s = ("                                        Total a Recibir   :    " + t.igualaIzq(Convert.ToDecimal(dt.Tables[0].Rows[0]["saldo_total_cuenta"].ToString()).ToString("###,###.00").Trim(), 12));
        L.Add(s);
        s = ("Deducción : " + t.igualaDer(dt.Tables[0].Rows[0]["motivo_deduccion"].ToString().Trim(), 50));
        L.Add(s);
        s = (" ");
        L.Add(s);
        s = (" ");
        L.Add(s);
        s = ("                          -------------------------------  ");
        L.Add(s);
        s = ("                                    RECIBIDO               ");
        L.Add(s);

        s = chr(27) + chr(64) + chr(27) + chr(33) + chr(0);
        L.Add(s);

        agregarTexto(L);

        s = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5);// +"         " + obj.SNomEmp;
        L.Add(s);

        L.Add("           " + objUse.SNomEmp);
        s = ("           LIQUIDACIÓN DE CUENTA ");
        L.Add(s);
        s = (" ");
        L.Add(s);

        s = ("Socio(a)   :  " + dt.Tables[0].Rows[0]["nombres"].ToString() + "     Codigo : " + dt.Tables[0].Rows[0]["codigo_socio"].ToString());
        L.Add(s);
        s = ("Sucursal   :  " + objUse.SNomSuc);
        L.Add(s);
        s = ("Usuario    :  " + objUse.SNomApe);
        L.Add(s);
        s = ("Fecha Liquidación : " + dt.Tables[0].Rows[0]["fecha_liquidacion"].ToString() + "         Impresión : " + System.DateTime.Now.ToString("dd/MM/yyyy H:mm:ss"));
        L.Add(s);

        s = ("  _____________________________________________________________________________");
        L.Add(s);
        s = "     PRODUCTO                | CUENTA # |    SALDO    |  INTERES |    SUBTOTAL  ";
        L.Add(s);
        s = ("  -----------------------------------------------------------------------------");
        L.Add(s);

        //clsTexto t = new clsTexto();
        for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
        {
            s = t.igualaIzq(dt.Tables[1].Rows[i]["nombre_producto"].ToString().Trim(), 22)
                + t.igualaIzq(dt.Tables[1].Rows[i]["cuen_numero_cuenta"].ToString().Trim(), 15)
                + "        " + t.igualaDer(Convert.ToDecimal(dt.Tables[1].Rows[i]["cuen_saldo_total"].ToString()).ToString("###,###.00").Trim(), 15)
                + t.igualaDer(Convert.ToDecimal(dt.Tables[1].Rows[i]["provision"].ToString()).ToString("###,###.00").Trim(), 9)
                + t.igualaDer(Convert.ToDecimal(dt.Tables[1].Rows[i]["total"].ToString()).ToString("###,###.00").Trim(), 15);
            L.Add(s);
        }

        s = ("  -----------------------------------------------------------------------------");
        L.Add(s);
        s = ("                                              SubTotal    :    " + t.igualaIzq(Convert.ToDecimal(dt.Tables[0].Rows[0]["total_liquidacion"].ToString()).ToString("###,###.00").Trim(), 12));
        L.Add(s);
        s = ("                                              Deducciones :    " + t.igualaIzq(Convert.ToDecimal(dt.Tables[0].Rows[0]["valor_deduccion"].ToString()).ToString("###,###.00").Trim(), 12));
        L.Add(s);
        s = ("                                Transferencias a Reservas :            0.00 ");//+ t.igualaIzq(dt.Tables[1].Rows[0]["nombre_producto"].ToString().Trim(), 12));
        L.Add(s);
        s = ("                                                           --------------------");
        L.Add(s);
        s = ("                                        Total a Recibir   :    " + t.igualaIzq(Convert.ToDecimal(dt.Tables[0].Rows[0]["saldo_total_cuenta"].ToString()).ToString("###,###.00").Trim(), 12));
        L.Add(s);
        s = ("Deducción : " + t.igualaDer(dt.Tables[0].Rows[0]["motivo_deduccion"].ToString().Trim(), 50));
        L.Add(s);
        s = (" ");
        L.Add(s);
        s = (" ");
        L.Add(s);
        s = ("                          -------------------------------  ");
        L.Add(s);
        s = ("                                    RECIBIDO               ");
        L.Add(s);

        s = chr(27) + chr(64) + chr(27) + chr(33) + chr(0);
        L.Add(s);

        agregarTexto(L);
        limpia();
        //  OKMessageBox2.ShowMessage("El sistema va imprimir la Copia de Liquidacion de Cuenta", "Liquidacion de Cuentas");
    }

    void omb_OkButtonPressed(object sender, EventArgs args)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        DataSet dt = (new clsLiquidacionCuentas(objGen)).CargarP_BUSCA_LIQUIDACION(objUse.SCodigoEmp, lblCodLiquidacion.Text, out sError);//txtCodigoLiquidacion.Text

        string s;
        List<string> L = new List<string>();
        s = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5);// +"         " + obj.SNomEmp;
        L.Add(s);

        L.Add("           " + objUse.SNomEmp);
        s = ("           LIQUIDACIÓN DE CUENTA ");
        L.Add(s);
        s = (" ");
        L.Add(s);

        s = ("Socio(a)   :  " + dt.Tables[0].Rows[0]["nombres"].ToString() + "     Codigo : " + dt.Tables[0].Rows[0]["codigo_socio"].ToString());
        L.Add(s);
        s = ("Sucursal   :  " + objUse.SNomSuc);
        L.Add(s);
        s = ("Usuario    :  " + objUse.SUser);
        L.Add(s);
        s = ("Fecha Liquidación : " + dt.Tables[0].Rows[0]["fecha_liquidacion"].ToString() + "         Impresión : " + System.DateTime.Now.ToString("dd/MM/yyyy H:mm:ss"));
        L.Add(s);

        s = ("  _____________________________________________________________________________");
        L.Add(s);
        s = "     PRODUCTO                | CUENTA # |    SALDO    |  INTERES |    SUBTOTAL  ";
        L.Add(s);
        s = ("  -----------------------------------------------------------------------------");
        L.Add(s);

        clsTexto t = new clsTexto();
        for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
        {
            s = t.igualaIzq(dt.Tables[1].Rows[i]["nombre_producto"].ToString().Trim(), 22)
                + t.igualaIzq(dt.Tables[1].Rows[i]["cuen_numero_cuenta"].ToString().Trim(), 15)
                + "        " + t.igualaDer(Convert.ToDecimal(dt.Tables[1].Rows[i]["cuen_saldo_total"].ToString()).ToString("###,###.00").Trim(), 15)
                + t.igualaDer(Convert.ToDecimal(dt.Tables[1].Rows[i]["provision"].ToString()).ToString("###,###.00").Trim(), 9)
                + t.igualaDer(Convert.ToDecimal(dt.Tables[1].Rows[i]["total"].ToString()).ToString("###,###.00").Trim(), 15);
            L.Add(s);
        }

        s = ("  -----------------------------------------------------------------------------");
        L.Add(s);
        s = ("                                              SubTotal    :    " + t.igualaIzq(Convert.ToDecimal(dt.Tables[0].Rows[0]["total_liquidacion"].ToString()).ToString("###,###.00").Trim(), 12));
        L.Add(s);
        s = ("                                              Deducciones :    " + t.igualaIzq(Convert.ToDecimal(dt.Tables[0].Rows[0]["valor_deduccion"].ToString()).ToString("###,###.00").Trim(), 12));
        L.Add(s);
        s = ("                                Transferencias a Reservas :            0.00 ");//+ t.igualaIzq(dt.Tables[1].Rows[0]["nombre_producto"].ToString().Trim(), 12));
        L.Add(s);
        s = ("                                                           --------------------");
        L.Add(s);
        s = ("                                        Total a Recibir   :    " + t.igualaIzq(Convert.ToDecimal(dt.Tables[0].Rows[0]["saldo_total_cuenta"].ToString()).ToString("###,###.00").Trim(), 12));
        L.Add(s);
        s = ("Deducción : " + t.igualaDer(dt.Tables[0].Rows[0]["motivo_deduccion"].ToString().Trim(), 50));
        L.Add(s);
        s = (" ");
        L.Add(s);
        s = (" ");
        L.Add(s);
        s = ("                          -------------------------------  ");
        L.Add(s);
        s = ("                                    RECIBIDO               ");
        L.Add(s);

        s = chr(27) + chr(64) + chr(27) + chr(33) + chr(0);
        L.Add(s);

        agregarTexto(L);
        limpia();

    }



    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        //DESEA EFECTUAR OTRA OPERACIÓN?
    }

    private void limpia()
    {
        //Response.Redirect("LIQUIDACIONDECUENTAS.ASPX");

        Panel2.Style.Add("display", "none");
        Panel3.Style.Add("display", "none");
        Panel4.Style.Add("display", "none");
        txtTotal.Text = "";
        txtValorDevolucion.Text = "";
        txtDesglose.Text = "";
        txtLiquidacion.Text = "";
        txtFechaLiquidacion.Text = "";
        txtNumeroID.Text = "";
        txtNombreSocio.Text = "";
        txtSocio.Text = "";
        txtCodigoLiquidacion.Text = "";
    }
    protected void ddMotivoSalida_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodMotivoSalida.Text = ddMotivoSalida.SelectedValue;
    }

    protected void btnEfectivo_Click(object sender, EventArgs e)
    {
        if (txtPagarTotal.Text.Trim().Length > 0 || Convert.ToDecimal(txtTotal.Text) > 0)
        {
            ModalPopupExtender2.Show();
        }
    }

    protected void chkLiquidarTodasCuentas_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            Decimal dValor = 0;

            if (chkLiquidarTodasCuentas.Checked == true)
            {
                for (int i = 0; i < grdLiquidar.Rows.Count; i++)
                {
                    ((CheckBox)grdLiquidar.Rows[i].FindControl("CheckBox1")).Checked = true;

                    TextBox tCodProd = (TextBox)grdLiquidar.Rows[i].FindControl("txtCodigoProducto");
                    TextBox tCuen = (TextBox)grdLiquidar.Rows[i].FindControl("txtNumeroCuenta");
                    string sPVError = (new clsLiquidacionCuentas((objGeneral)Session["servidor"])).CargarP_VALIDACIONES_GENERALES(((objUsario)Session["usuarios"]).SCodigoEmp, txtSocio.Text, tCuen.Text, tCodProd.Text, out sError).Trim();
                    if (sPVError.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : VALIDACIÓN GENERAL", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : VALIDACIÓN GENERAL");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }

                    dValor += Convert.ToDecimal(((TextBox)grdLiquidar.Rows[i].FindControl("txtTotal")).Text);
                }

                txtTotal.Text = r.solo((dValor - Convert.ToDecimal(txtValorDevolucion.Text)).ToString(), ".");
                if (Convert.ToDecimal(TotalTotal.Text) > Convert.ToDecimal(txtTotal.Text))
                {
                    CargarBilletes();
                    TotalTotal.Text = "0.00";
                }
                txtPagarTotal.Text = r.solo((dValor - Convert.ToDecimal(txtValorDevolucion.Text)).ToString(), ".");
                txtSaldo.Text = r.solo((Convert.ToDecimal(txtPagarTotal.Text) - Convert.ToDecimal(TotalTotal.Text)).ToString(), ".");
            }
            else
            {
                txtTotal.Text = "0.00";
                txtPagarTotal.Text = "0.00";
                txtSaldo.Text = "0.00";
                for (int i = 0; i < grdLiquidar.Rows.Count; i++)
                {
                    ((CheckBox)grdLiquidar.Rows[i].FindControl("CheckBox1")).Checked = false;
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR TODAS LAS CUENTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR TODAS LAS CUENTAS");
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