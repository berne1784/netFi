using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using Neodynamic.SDK.Web;
using CapaDeDatosCredito;
using CapaDeDatosCaja;
using CapaDeValidacion;
using AjaxControlToolkit;
using CapaDeDatosCompras;
using System.Diagnostics;
using DocumentFormat.OpenXml.Spreadsheet;


public partial class SolicitudCondonaciones : System.Web.UI.Page
{

    string sNumeroCredi;
    string sPVError, sPv_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CRED_SOLI_CONDONACIONES";

    const string PRINTER_COMMANDS = "-PrinterCommands";
    protected void Page_Load(object sender, EventArgs e)
    {
        //preparaImpresionNeo();
        preparaImpresionComandos();
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);
        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_okButtonPressed);

        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dti = (new clsInformacion(objGen)).CargarMonedaTipo(objUse.SCodigoEmp, out sError);
            cmbMoneda.DataSource = dti.Tables[0];
            cmbMoneda.DataTextField = "descripcion_moneda";
            cmbMoneda.DataValueField = "CODIGO_MONEDA";
            cmbMoneda.DataBind();
            cmbMoneda_TextChanged(null, null);

            cmbMoneda.DataBind();

            tgrilla.Visible = false;
            tdatos.Visible = false;
            tdivi.Visible = false;

            txtId.Attributes.Add("readonly", "readonly");
            txtTasaInteres.Attributes.Add("readonly", "readonly");
            txtCliente.Attributes.Add("readonly", "readonly");

            //txtDet2.Attributes.Add("readonly", "readonly");
            //txtDet3.Attributes.Add("readonly", "readonly");
            //txtDet4.Attributes.Add("readonly", "readonly");
            //txtDet5.Attributes.Add("readonly", "readonly");
            //txtDet6.Attributes.Add("readonly", "readonly");
            //txtDet7.Attributes.Add("readonly", "readonly");
            //txtDet8.Attributes.Add("readonly", "readonly");
            //txtDet9.Attributes.Add("readonly", "readonly");

            txtTasaInteres.Attributes.Add("style", "TEXT-ALIGN: right");
            //txtDet0.Attributes.Add("style", "TEXT-ALIGN: right");
            //txtCuotAntCuota.Attributes.Add("style", "TEXT-ALIGN: right");
            //txtValor.Attributes.Add("style", "TEXT-ALIGN: right");
            //txtDet2.Attributes.Add("style", "TEXT-ALIGN: right");
            //txtDet3.Attributes.Add("style", "TEXT-ALIGN: right");
            //txtDet4.Attributes.Add("style", "TEXT-ALIGN: right");
            //txtDet5.Attributes.Add("style", "TEXT-ALIGN: right");
            //txtDet6.Attributes.Add("style", "TEXT-ALIGN: right");
            //txtDet7.Attributes.Add("style", "TEXT-ALIGN: right");
            //txtDet8.Attributes.Add("style", "TEXT-ALIGN: right");
            //txtDet9.Attributes.Add("style", "TEXT-ALIGN: right");

            txtNumeroCuenta.Focus();

            //DataSet dt = (new clsAnticipoCredito((objGeneral)Session["servidor"])).CargarP_TIPO_PAGOS_CRED(out sError);
            //if (sError.Length == 0)
            //{
            //    cmbTipoPago.DataTextField = "DESCRIPCION";
            //    cmbTipoPago.DataValueField = "CODIGO_TIPO_PAGO";
            //    cmbTipoPago.DataSource = dt.Tables[0];
            //    cmbTipoPago.SelectedValue = "0";
            //    cmbTipoPago.DataBind();
            //    ViewState.Add("pagoscredito", dt.Tables[0]);
            //    cmbTipoPago_SelectedIndexChanged(null, null);
            //    if (dt.Tables[1].Rows.Count != 0)
            //    {

            //    }
            //    else
            //    {
            //        tgrilla.Visible = false;
            //        tdatos.Visible = false;

            //        OKMessageBox3.ShowMessage("No existe configuración para el pago adelantado de Creditos en la tabla -- CON_PARAMETROS-- MODULO PAG_CRE...");
            //        return;
            //    }
            //}
            //else
            //{
            //    tgrilla.Visible = false;
            //    tdatos.Visible = false;
            //    OKMessageBox3.ShowMessage(sError, "ERROR : CARGAR TIPOS PAGO CREDITO");
            //    return;
            //}

            //rblTipoAnticipo_SelectedIndexChanged(null, null);

            if ((((objUsario)Session["usuarios"]).SCodigoRol == "DIR_NEG") || (((objUsario)Session["usuarios"]).SCodigoRol == "ASIS_NEG") || (((objUsario)Session["usuarios"]).SCodigoRol == "COOR_NEG"))
            {
                TabPanel2.Visible = true;
                TabPanel1.Visible = false;
            }
            else
            {
                TabPanel2.Visible = false;
            }

        }


        /*///////////////////////////////////////////////////////////////////////////////////
         //////////////////////////////CODIGO AGREGADO///////////////////////////////////////////////*/
        lblN.Text = Request.QueryString["valor2"];

        if (Page.Request.QueryString["valor2"] != null && !Page.IsPostBack)
        {
            txtNumeroCuenta.Text = Request.QueryString["valor1"];
            sNumeroCredi = Request.QueryString["valor3"];
            cmdRegistrarPago.Visible = false;

            //cargarDatosCredito();
        }
        /*////////////////////////////////////////////////////////////////////////////////////////
         ////////////////////////////////////////////////////////////////////////////////////////*/

    }

    private void omb_okButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Credito/SolicitudCondonaciones.aspx");
    }

    private void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        throw new NotImplementedException();
    }

    /*////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//////////////////////CODIGO PERMITE CARGAR LOS DATOS////////////////////////////////////
///////////////////////////////////////////////////////////////////////////////////////*/


    private void CargaDatos()
    {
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

            string sDevuelveCancelados = "0";

            limpia();

            string sNoCuenta = txtNumeroCuenta.Text;

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt1 = ((new clsInformacion(objGen)).CargarDatosSql("SELECT * FROM v_datos_socios WHERE CODIGO_SOCIO=" + sNoCuenta, out sError));


            txtCliente.Text = dt1.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString().Trim();
            txtId.Text = dt1.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();

            string sMensajeria1 = "", sPv_Error;
            try
            {

                DataSet dt2 = (new clsSolicitudCredito(objGen)).devuelveCreditosCondonacion(objUse.SCodigoEmp, "1", sNoCuenta, out sPv_Error, out sError);

                if (sMensajeria1.Trim().Length > 0 && sMensajeria1.Trim() != "null")
                    OKMessageBox1.ShowMessage(sMensajeria1);
                if (sPv_Error.Trim().Length > 0 && sPv_Error.Trim() != "null")
                {
                    OKMessageBox1.ShowMessage(sPv_Error);
                    limpia();
                    return;
                }

                grdCreditos.DataSource = dt2.Tables[0];
                grdCreditos.DataBind();

                txtTasaInteres.Text = dt2.Tables[0].Rows[Convert.ToInt16(oculto2.Text)][14].ToString();

                //txtNumCrediSelec.Text = dt2.Tables[0].Rows[Convert.ToInt16(oculto2.Text)]["NUMERO_CREDITO"].ToString();
                //txtCuentaSelec.Text = dt2.Tables[0].Rows[Convert.ToInt16(oculto2.Text)]["CUEN_NUMERO_CUENTA"].ToString();


                tdivi.Visible = true;
                if (grdCreditos.Rows.Count != 0)
                    tgrilla.Visible = true;
                tdatos.Visible = true;

                cargaRestos(0);

                if (grdCreditos.Rows.Count < 3)
                    pcred.ScrollBars = System.Web.UI.WebControls.ScrollBars.None;
                else
                    pcred.ScrollBars = System.Web.UI.WebControls.ScrollBars.Vertical;

                cmdRegistrarPago.Enabled = true;

                //txtValor.Focus();
            }
            catch
            {

                if (sMensajeria1.Trim().Length > 0 && sMensajeria1.Trim() != "null")
                {
                    OKMessageBox1.ShowMessage("No hay créditos registrados para esta cuenta...<br/>" + sMensajeria1);
                }
                else
                {
                    OKMessageBox1.ShowMessage("No hay créditos registrados para esta cuenta...");
                }
                //limpia();
            }

        }
        catch
        {
            txtNumeroCuenta.Text = "";
            if (sError.Trim().Length == 0)
                txtCliente.Text = "Cuenta no válida";
            else
                txtCliente.Text = sError;
            limpia();
        }


    }
    /*/////////////////////////////////////////////////////////////////////////////////////////////////
     //////////////////////////////////////////////////////////////////////////////////////////////////*/




    /*//////////////////////////////////////////////////////////////////////////////////////////////////////////
     ///////////////////////////////////////////////////////////////////////////////////////////////////////////
     ///////////////////////PERMITE CARGAR LOS DATOS DE CADA UNO DE LOS CREDITO////////////////////////////////
     /////////////////////////////////////////////////////////////////////////////////////////////////////////*/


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
    private void agregarTextoFile(List<string> L)
    {
        string sIP = Request.UserHostAddress;
        string fic = Server.MapPath("~/tmpo/trn_" + sIP + ".txt");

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

        ScriptManager.RegisterStartupScript((System.Web.UI.Page)HttpContext.Current.Handler, typeof(System.Web.UI.Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);

    }
    r2d2 r = new r2d2();

    //descomentar este codigo para dejar en produccion
    private void agregarTexto(List<string> L)
    {
        string texto = "";
        string NewLine = "0x0A"; //LF byte in hex notation

        for (int i = 0; i < L.Count; i++)
            texto += L[i] + NewLine;
        HttpApplicationState app = HttpContext.Current.Application;
        app[PRINTER_COMMANDS] = texto;
        ScriptManager.RegisterStartupScript((System.Web.UI.Page)HttpContext.Current.Handler, typeof(System.Web.UI.Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);

    }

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

    protected void txtCliente_TextChanged(object sender, EventArgs e)
    {//Cargalo!!
        limpia();
        /*CARGAR LOS DATOS*/
        CargaDatos();

    }
    private void limpia()
    {
        txtPorcentInteres.Text = "";
        txtPorcentMora.Text = "";
        txtObservCondonacion.Text = "";
        lblinteresPagar.Text = "0.00";
        lblmoraPagar.Text = "0.00";
        txtEstadoBandeja.Text = "";
        lblObservCondonancion.Visible = false;
        txtObservCondonacion.Visible = false;
        txtCliente.Text = "";
        //txtCuotAntCuota.Text = "";
        //txtValor.Text = "";

        //txtDet2.Text = "";
        //txtDet7.Text = "";
        //txtDet8.Text = "";
        //txtDet9.Text = "";
        grdCreditos.DataSource = null;
        grdCreditos.DataBind();

        tdivi.Visible = false;
        tgrilla.Visible = false;
        tdatos.Visible = false;
        txtTasaInteres.Text = "0.00";

        txtId.Text = "";
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        limpia();
        /*CARGAR LOS DATOS*/
        CargaDatos();
    }
    protected void lnkSocio0_Click(object sender, EventArgs e)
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
        lblmonbresocio.Text = txtCliente.Text;
        lblCodSocio.Text = txtNumeroCuenta.Text;
        lblagencia.Text = objUse.SNomAge;
        lblNumCuentaPC.Text = null;

        if (e.CommandName == "selecc")
        {
            for (int i = 0; i < grdCreditos.Rows.Count; i++)
                grdCreditos.Rows[i].BackColor = System.Drawing.Color.White;
            int rowNum = int.Parse(e.CommandArgument.ToString());
            Label1.Text = grdCreditos.Rows[rowNum].Cells[3].Text;
            Label2.Text = grdCreditos.Rows[rowNum].Cells[6].Text;
            lblNumCredito.Text = grdCreditos.Rows[rowNum].Cells[6].Text;
            Label3.Text = grdCreditos.Rows[rowNum].Cells[7].Text;
            lblFechaCon.Text = grdCreditos.Rows[rowNum].Cells[8].Text;

            lblNumCuentaPC.Text = grdCreditos.Rows[rowNum].Cells[9].Text;

            oculto2.Text = rowNum.ToString();
            //WebControl style = new WebControl(HtmlTextWriterTag);
            grdCreditos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

            string sNumeroCredito = "";

            verificaCondonacionDevuelta(out sNumeroCredito);

            if (sNumeroCredito.Trim() == "N")
            {
                cargaRestos(rowNum);
            }
            else
            {
                OKMessageBox1.ShowMessage("El socio tiene una solicitud de Condonación en proceso..", "Atención");
                cargaRestos(rowNum);
                cargarCredDevolucionCond();
            }
            ////////////////////////////////////////////////////////////////////////////////////////////////////
            /////////////////////////CODIGO AGREGADO PERMITE CARGAR LA TASA DE INTERES//////////////////////////
            ////////////////////////////////////////////////////////////////////////////////////////////////////*/
            string sDevuelveCancelados = "N";
            //string sDevuelveCancelados;


            string sMensajeria, sPv_Error;
            DataSet dt2 = (new clsInformacion(objGen)).devuelveCreditos(objUse.SCodigoEmp, "1", sNoCuenta, sDevuelveCancelados, out sMensajeria, out sPv_Error, out sError);
            grdCreditos.DataSource = dt2.Tables[0];

            txtTasaInteres.Text = dt2.Tables[0].Rows[Convert.ToInt16(oculto2.Text)][14].ToString();

        }

    }

    private void cargarCredDevolucionCond()
    {
        string sPv_Error;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        DataSet dt2 = (new clsSolicitudCredito(objGen)).devuelveCreditosCondonacion(objUse.SCodigoEmp, "1", txtNumeroCuenta.Text, out sPv_Error, out sError);

        if (dt2.Tables[0].Rows.Count != 0 && dt2.Tables[1].Rows.Count != 0)
        {

            txtPorcentInteres.Text = dt2.Tables[1].Rows[0]["PORC_INTERES_CONDONAR"].ToString().Trim();
            lblinteresPagar.Text = dt2.Tables[1].Rows[0]["VALOR_INTERES_CONDONAR"].ToString().Trim();
            txtPorcentMora.Text = dt2.Tables[1].Rows[0]["PORC_MORA_CONDONAR"].ToString().Trim();
            lblmoraPagar.Text = dt2.Tables[1].Rows[0]["VALOR_MORA_CONDONAR"].ToString().Trim();
            lbldiasMora.Text = dt2.Tables[0].Rows[0]["NRO_DIAS_VENCIDOS"].ToString().Trim();
            txtObservCondonacion.Text = dt2.Tables[1].Rows[0]["OBSERVACION"].ToString().Trim();
            lblObservCondonancion.Visible = true;
            txtObservCondonacion.Visible = true;
            txtEstadoBandeja.Text = dt2.Tables[1].Rows[0]["ESTADO_BANDEJA"].ToString().Trim();

            //SON COMO EL HUEVO
            calculosVReal();
            calculosValorPagar();
        }
        else
        {
            string sNumCredito = "0";
        }


    }

    private void verificaCondonacionDevuelta(out string sNumCredito)
    {
        sNumCredito = "";
        string sPv_Error;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        DataSet dt2 = (new clsSolicitudCredito(objGen)).devuelveCreditosCondonacion(objUse.SCodigoEmp, "1", txtNumeroCuenta.Text, out sPv_Error, out sError);
        lbldiasMora.Text = dt2.Tables[0].Rows[0]["NRO_DIAS_VENCIDOS"].ToString().Trim();
        lblprovProyect.Text = dt2.Tables[0].Rows[0]["PROVISION_PROYECTADA"].ToString().Trim();
        lblprovInicial.Text = dt2.Tables[0].Rows[0]["PROVISION_INICIAL"].ToString().Trim();
        lblprovActual.Text = dt2.Tables[0].Rows[0]["PROVISION_ACTUAL"].ToString().Trim();

        if (dt2.Tables[1].Rows.Count != 0)
            sNumCredito = dt2.Tables[1].Rows[0]["NUMERO_CREDITO"].ToString().Trim();
        else
            sNumCredito = "N";

        if (sNumCredito == "N")
        {
            txtPorcentInteres.Text = "";
            txtPorcentMora.Text = "";
            lblinteresPagar.Text = "0.00";
            lblmoraPagar.Text = "0.00";
            lbltotalValorPagar.Text = "0.00";
        }

    }

    private void cargaRestos(int rowNum)
    {//datos del resto de la pantalla
        try
        {
            sNumeroCredi = grdCreditos.Rows[rowNum].Cells[6].Text;
            oculto.Text = sNumeroCredi;

            string pCuotaPend = "";
            string pCuotaPendTotal = "";
            string pFecCuotaPend = "";
            string pCapitalPend = "";
            string pTotalPendiente = "";

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt2 = (new clsSolicitudCredito(objGen)).devuelveCuotasCondonacion(sNumeroCredi, out sPv_Error, out sError);
            //++++++++++++++++++++++++++++++++++++++++++
            DataTable dtCuotasCd = dt2.Tables[0];

            DataSet dt3 = (new clsAnticipoCredito(objGen)).devuelvePagosCuotasCreditos(objUse.SCodigoEmp, txtMoneda0.Text, txtNumeroCuenta.Text, sNumeroCredi,
                                                out pCuotaPend, out pCuotaPendTotal, out pFecCuotaPend, out pCapitalPend, out pTotalPendiente, out sError);
            //++++++++++++++++++++++++++++++++++++++++++
            DataTable dt = dt3.Tables[3];


            //carga de valores condonacion
            lblCapital.Text = formatea(dtCuotasCd.Rows[0]["CAPITALCAL"].ToString());
            lblinteres.Text = formatea(dtCuotasCd.Rows[0]["INTERESCAL"].ToString());
            lblmora.Text = formatea(dtCuotasCd.Rows[0]["MORACAL"].ToString());
            lblrubros.Text = formatea(dtCuotasCd.Rows[0]["RUBROSCAL"].ToString());
            lblrubrosPagar.Text = formatea(dt.Rows[0]["RUBROS"].ToString());
            lblFechaCredito.Text = System.DateTime.Now.ToString("dd/MM/yyyy"); //Convert.ToDateTime(grdCreditos.Rows[rowNum].Cells[8].Text).ToShortDateString();
            /*lblgestionMora.Text = formatea(grdCreditos.Rows[rowNum].Cells[11].Text);
            lblgestionMoraPagar.Text = formatea(grdCreditos.Rows[rowNum].Cells[11].Text);*/
            lblgestionMora.Text = formatea(dtCuotasCd.Rows[0]["GESTION_COBRO"].ToString());
            lblgestionMoraPagar.Text = formatea(dtCuotasCd.Rows[0]["GESTION_COBRO"].ToString());

            lbltotalintDis.Text = formatea(dtCuotasCd.Rows[0]["INTERES_DISTRIBUIO"].ToString());
            lblNotificaciones.Text = formatea(dtCuotasCd.Rows[0]["NOTIFICACIONES"].ToString());
            lblJudicial.Text = formatea(dtCuotasCd.Rows[0]["COSTO_JUDICIAL"].ToString());

            lbltotalintDisPagar.Text = formatea(dtCuotasCd.Rows[0]["INTERES_DISTRIBUIO"].ToString());
            lblNotificacionesPagar.Text = formatea(dtCuotasCd.Rows[0]["NOTIFICACIONES"].ToString());
            lblJudicialPagar.Text = formatea(dtCuotasCd.Rows[0]["COSTO_JUDICIAL"].ToString());

            oculto1.Text = formatea(dt.Rows[0]["VALOR_CUOTA"].ToString());
            lblrubrosPagar.Text = formatea(dtCuotasCd.Rows[0]["RUBROSCAL"].ToString());
            lblCapitalPagar.Text = formatea(dtCuotasCd.Rows[0]["CAPITALCAL"].ToString());


            //SON COMO EL HUEVO
            calculosVReal();

        }
        catch (Exception ex)
        {
            oculto1.Text = "0.00";

            if (sError.Trim().Length != 0)
                OKMessageBox1.ShowMessage(sError, "Atención");
            else
            {
            }
        }

    }


    protected void Chkcancelados_CheckedChanged(object sender, EventArgs e)
    {
        limpia();
        Button1_Click(null, null);
    }

    protected void cmdRegistrarPago_Click(object sender, EventArgs e)
    {//guarda crédito      
        SINOMessageBox2.ShowMessage("¿Está seguro de registrar esta Condonación ?");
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
        string sEstadoBandeja = "";
        try
        {
            if (txtEstadoBandeja.Text.Equals("D"))
            {
                sEstadoBandeja = txtEstadoBandeja.Text;
            }
            else
            {
                sEstadoBandeja = "P";
                txtObservCondonacion.Text = "";
            }

            string sPVError = "";
            bool b = (new clsSolicitudCredito(objGen)).guardarCondonacion(objUse.SCodigoEmp, lblNumCredito.Text, txtNumeroCuenta.Text, sEstadoBandeja, txtPorcentInteres.Text, lblinteresPagar.Text,
                                                                          txtPorcentMora.Text, lblmoraPagar.Text, objUse.SCodigoUser, txtObservCondonacion.Text, objUse.SCodSuc, out sPVError, out sError);

            if (b && sPVError.Trim().Length == 0 && sError.Trim().Length == 0)
            {
                OKMessageBox2.ShowMessage("Solicitud de Condonación Registrada");
            }
            else
            {
                OKMessageBox1.ShowMessage(sPVError + "." + sError, "Atención");
            }

        }
        catch (Exception ee) { OKMessageBox1.ShowMessage(ee.Message + "." + sError, "Atención"); }
    }

    void omb_NO2ButtonPressed(object sender, EventArgs args)
    {
        //DESEA EFECTUAR OTRA OPERACIÓN?
        limpia();
    }


    protected void cmbTipoPago_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dt = (DataTable)ViewState["pagoscredito"];
    }


    protected void Buttoni_Click(object sender, EventArgs e)
    {

    }

    protected void btnBuscaSocio_Click(object sender, EventArgs e)
    {
        lnkSocio0_ModalPopupExtender.Show();
    }


    protected void txtValorInteres_TextChanged(object sender, EventArgs e)
    {
        if (Convert.ToDecimal(txtPorcentInteres.Text) >= 0 && Convert.ToDecimal(txtPorcentInteres.Text) <= 100)
        {
            decimal dValorInteres = 0;
            //dValorInteres = decimal.Round(Convert.ToDecimal(lblinteres.Text) - ((Convert.ToDecimal(txtPorcentInteres.Text) / 100) * Convert.ToDecimal(lblinteres.Text)), 2);
            dValorInteres = Convert.ToDecimal(lblinteres.Text) - decimal.Round((Convert.ToDecimal(lblinteres.Text) * (Convert.ToDecimal(txtPorcentInteres.Text)) / 100), 2);
            lblinteresPagar.Text = Convert.ToString(dValorInteres);
            calculosValorPagar();
        }
        else
        {
            OKMessageBox1.ShowMessage("El porcentaje debe estar entre 1 - 100 % ", "Atención");
            lblinteresPagar.Text = "0.00";
            calculosValorPagar();
            lbltotalValorPagar.Text = "0.00";
            return;
        }
    }

    protected void txtValorMora_TextChanged(object sender, EventArgs e)
    {
        if (Convert.ToDecimal(txtPorcentMora.Text) >= 0 && Convert.ToDecimal(txtPorcentMora.Text) <= 100)
        {
            decimal dValorMora = 0;
            //dValorMora = decimal.Round(Convert.ToDecimal(lblmora.Text) - ((Convert.ToDecimal(txtPorcentMora.Text) / 100) * Convert.ToDecimal(lblmora.Text)), 2);
            dValorMora = Convert.ToDecimal(lblmora.Text) - decimal.Round((Convert.ToDecimal(lblmora.Text) * (Convert.ToDecimal(txtPorcentMora.Text)) / 100), 2);
            lblmoraPagar.Text = Convert.ToString(dValorMora);
            calculosValorPagar();
        }
        else
        {
            OKMessageBox1.ShowMessage("El porcentaje debe estar entre 1 - 100 % ", "Atención");
            lblmoraPagar.Text = "0.00";
            calculosValorPagar();
            lbltotalValorPagar.Text = "0.00";
            return;
        }
    }


    void calculosVReal()
    {
        decimal dTotalVReal = 0;
        dTotalVReal = decimal.Round(Convert.ToDecimal(lblCapital.Text) 
            + Convert.ToDecimal(lblinteres.Text) + Convert.ToDecimal(lblmora.Text) 
            + Convert.ToDecimal(lblrubros.Text) + Convert.ToDecimal(lblgestionMora.Text)
                + Convert.ToDecimal(lblJudicial.Text) + Convert.ToDecimal(lblNotificaciones.Text) + Convert.ToDecimal(lbltotalintDis.Text), 2);
        lbltotalVReal.Text = Convert.ToString(dTotalVReal);
    }

    void calculosValorPagar()
    {
        decimal dTotalValorPagar = 0;
        dTotalValorPagar = decimal.Round(Convert.ToDecimal(lblCapital.Text) 
            + Convert.ToDecimal(lblinteresPagar.Text) + Convert.ToDecimal(lblmoraPagar.Text) 
            + Convert.ToDecimal(lblrubrosPagar.Text) + Convert.ToDecimal(lblgestionMoraPagar.Text)
                + Convert.ToDecimal(lblJudicialPagar.Text) + Convert.ToDecimal(lblNotificacionesPagar.Text) 
                + Convert.ToDecimal(lbltotalintDisPagar.Text), 2);
        lbltotalValorPagar.Text = Convert.ToString(dTotalValorPagar);
    }

    void calculosVRealInfo()
    {
        decimal dTotalVRealInfo = 0;
        dTotalVRealInfo = decimal.Round(Convert.ToDecimal(lblCapitalInfo.Text) +
            Convert.ToDecimal(lblinteresInfo.Text) + Convert.ToDecimal(lblmoraInfo.Text) 
            + Convert.ToDecimal(lblrubrosInfo.Text) + Convert.ToDecimal(lblgestionMoraInfo.Text) 
            + Convert.ToDecimal(lblNotificacionesPagarInfo.Text)
            + Convert.ToDecimal(lbltotalintDisInfo.Text)
            + Convert.ToDecimal(lblJudicialInfo.Text), 2);
        lbltotalVRealInfo.Text = Convert.ToString(dTotalVRealInfo);
    }

    void calculosValorPagarInfo()
    {
        decimal dTotalValorPagarInfo = 0;
        dTotalValorPagarInfo = decimal.Round(Convert.ToDecimal(lblCapitalInfo.Text) + Convert.ToDecimal(lblinteresPagarInfo.Text) 
            + Convert.ToDecimal(lblmoraPagarInfo.Text) 
            + Convert.ToDecimal(lblrubrosPagarInfo.Text) 
            + Convert.ToDecimal(lblJudicialPagarInfo.Text)
            + Convert.ToDecimal(lblgestionMoraPagarInfo.Text)
            + Convert.ToDecimal(lblNotificacionesPagarInfo.Text)
            + Convert.ToDecimal(lbltotalintDisPagarInfo.Text)
            , 2);
        lbltotalValorPagarInfo.Text = Convert.ToString(dTotalValorPagarInfo);
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        solicitudesConodonacion();
    }


    protected void grdCredSoliCondonacion_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string mensajeError, etiqueta;

        if (e.CommandName == "guardar")
        {
            try
            {
                for (int i = 0; i < grdCredSoliCondonacion.Rows.Count; i++)
                    grdCredSoliCondonacion.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdCredSoliCondonacion.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                if (((DropDownList)grdCredSoliCondonacion.Rows[rowNum].FindControl("ddlEstadosGRD")).SelectedValue == "-1")
                {
                    OKMessageBox1.ShowMessage("Tiene que seleccionar el estado del registro.");
                    return;
                }

                if ((((DropDownList)grdCredSoliCondonacion.Rows[rowNum].FindControl("ddlEstadosGRD")).SelectedValue == "N" ||
                      ((DropDownList)grdCredSoliCondonacion.Rows[rowNum].FindControl("ddlEstadosGRD")).SelectedValue == "D")
                      && ((TextBox)grdCredSoliCondonacion.Rows[rowNum].FindControl("txtObservacionesGRD")).Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones.");
                    return;
                }
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = grdCredSoliCondonacion.Rows[index];
                LinkButton lnk = (LinkButton)row.FindControl("lblNumCreditoGRD");

                //GridViewRow numCred = (LinkButton)grdCredSoliCondonacion.Rows[rowNum].FindControl("lblNumCreditoGRD");
                //((Label)grdCredSoliCondonacion.Rows[rowNum].FindControl("lblNumCreditoGRD")).Text,
                AceptarCondonacion(//((Label)grdCredSoliCondonacion.Rows[rowNum].FindControl("lblNumCreditoGRD")).Text,
                                    lnk.Text,
                                    ((Label)grdCredSoliCondonacion.Rows[rowNum].FindControl("lblCodSocioGRD")).Text,
                                    ((DropDownList)grdCredSoliCondonacion.Rows[rowNum].FindControl("ddlEstadosGRD")).SelectedValue,
                                    ((Label)grdCredSoliCondonacion.Rows[rowNum].FindControl("lblPorcInterCondGRD")).Text,
                                    ((Label)grdCredSoliCondonacion.Rows[rowNum].FindControl("lblValInterCondGRD")).Text,
                                    ((Label)grdCredSoliCondonacion.Rows[rowNum].FindControl("lblValMoraCondGRD")).Text,
                                    ((Label)grdCredSoliCondonacion.Rows[rowNum].FindControl("lblPorcMoraCondGRD")).Text,
                                    ((TextBox)grdCredSoliCondonacion.Rows[rowNum].FindControl("txtObservacionesGRD")).Text,
                                    out mensajeError, out etiqueta);

                //private void AceptarCondonacion(string sNumeroCredito, string sCodigoSocio, string sEstadoBandeja, string sPorcValorInteres, string sValInteresPagar,
                //                string sValorMoraPagar, string sPorcMoraPagar, string sObservaciones, out string mensajeError, out string etiqueta)

                if (mensajeError.Length == 0)
                {
                    solicitudesConodonacion();
                    OKMessageBox1.ShowMessage("La información se guardo exitosamente.");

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
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR REGISTRO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

        if (e.CommandName == "numero_credito")
        {
            GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
            string sNumeroCreditoInfo = ((LinkButton)row.FindControl("lblNumCreditoGRD")).Text;
            string sCodigoSocioInfo = ((Label)row.FindControl("lblCodSocioGRD")).Text;
            cargaRestosInfo(sNumeroCreditoInfo, sCodigoSocioInfo);
            ModalPopupExtender2.Show();
        }
    }

    private void cargaRestosInfo(string sNumeroCreditoInfo, string sCodigoSocioInfo)
    {
        //sNumeroCreditoInfo = "";
        //sCodigoSocioInfo = "";
        string sPv_Error;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        DataSet dt2 = (new clsSolicitudCredito(objGen)).devuelveCreditosCondonacion(objUse.SCodigoEmp, "1", sCodigoSocioInfo, out sPv_Error, out sError);

        DataSet dt3 = (new clsSolicitudCredito(objGen)).devuelveCuotasCondonacion(sNumeroCreditoInfo, out sPv_Error, out sError);
        DataTable dtCuotasCd = dt3.Tables[0];

        lblmonbresocioInfo.Text = dt2.Tables[1].Rows[0]["NOMBRE_SOCIO"].ToString().Trim();
        lblCodSocioInfo.Text = sCodigoSocioInfo;
        lblNumCreditoInfo.Text = sNumeroCreditoInfo;
        lblagenciaInfo.Text = objUse.SNomAge;
        lblFechaCreditoInfo.Text = dt2.Tables[1].Rows[0]["FECHA_CONDONACION"].ToString().Trim();

        lbldiasMoraInfo.Text = dt2.Tables[0].Rows[0]["NRO_DIAS_VENCIDOS"].ToString().Trim();
        lblprovProyectInfo.Text = dt2.Tables[0].Rows[0]["PROVISION_PROYECTADA"].ToString().Trim();
        lblprovInicialInfo.Text = dt2.Tables[0].Rows[0]["PROVISION_INICIAL"].ToString().Trim();
        lblprovActualInfo.Text = dt2.Tables[0].Rows[0]["PROVISION_ACTUAL"].ToString().Trim();

        DataSet dt2Info = (new clsSolicitudCredito(objGen)).devuelveCuotasCondonacion(sNumeroCreditoInfo, out sPv_Error, out sError);

        lblCapitalInfo.Text = formatea(dt2Info.Tables[0].Rows[0]["CAPITALCAL"].ToString().Trim());
        lblinteresInfo.Text = formatea(dt2Info.Tables[0].Rows[0]["INTERESCAL"].ToString().Trim());
        txtPorcentInteresInfo.Text = formatea(dt2.Tables[1].Rows[0]["PORC_INTERES_CONDONAR"].ToString().Trim());
        lblinteresPagarInfo.Text = formatea(dt2.Tables[1].Rows[0]["VALOR_INTERES_CONDONAR"].ToString().Trim());
        lblmoraPagarInfo.Text = formatea(dt2.Tables[1].Rows[0]["VALOR_MORA_CONDONAR"].ToString().Trim());
        lblmoraInfo.Text = formatea(dt2Info.Tables[0].Rows[0]["MORACAL"].ToString().Trim());
        txtPorcentMoraInfo.Text = formatea(dt2.Tables[1].Rows[0]["PORC_MORA_CONDONAR"].ToString().Trim());
        lblrubrosInfo.Text = formatea(dt2Info.Tables[0].Rows[0]["RUBROSCAL"].ToString().Trim());
        lblrubrosPagarInfo.Text = formatea(dt2Info.Tables[0].Rows[0]["RUBROSCAL"].ToString().Trim()); ;
        /*lblgestionMoraInfo.Text = formatea(dt2.Tables[0].Rows[0]["GESTION_COBRO"].ToString().Trim());
        lblgestionMoraPagarInfo.Text = formatea(dt2.Tables[0].Rows[0]["GESTION_COBRO"].ToString().Trim());*/
        lblgestionMoraInfo.Text = formatea(dtCuotasCd.Rows[0]["GESTION_COBRO"].ToString());
        lblgestionMoraPagarInfo.Text = formatea(dtCuotasCd.Rows[0]["GESTION_COBRO"].ToString());
        lblCapitalPagarInfo.Text = formatea(dt2Info.Tables[0].Rows[0]["CAPITALCAL"].ToString().Trim());

        lbltotalintDisInfo.Text = formatea(dtCuotasCd.Rows[0]["INTERES_DISTRIBUIO"].ToString());
        lblNotificacionesInfo.Text = formatea(dtCuotasCd.Rows[0]["NOTIFICACIONES"].ToString());
        lblJudicialInfo.Text = formatea(dtCuotasCd.Rows[0]["COSTO_JUDICIAL"].ToString());

        lbltotalintDisPagarInfo.Text = formatea(dtCuotasCd.Rows[0]["INTERES_DISTRIBUIO"].ToString());
        lblNotificacionesPagarInfo.Text = formatea(dtCuotasCd.Rows[0]["NOTIFICACIONES"].ToString());
        lblJudicialPagarInfo.Text = formatea(dtCuotasCd.Rows[0]["COSTO_JUDICIAL"].ToString());

        lbltotalVRealInfo.Text = "";
        lbltotalValorPagarInfo.Text = "";

        calculosVRealInfo();
        calculosValorPagarInfo();
    }

    private void solicitudesConodonacion()
    {
        string sPVError = "";
        try
        {
            DataSet ds = (new clsSolicitudCredito((objGeneral)Session["servidor"])).devuelveSolicitudesCondonacion(rblTipoBusqueda.SelectedValue, TxtFechaInicial.Text, txtFechaFinal.Text, out sPVError, out sError);
            if (sError.Length == 0)
            {
                grdCredSoliCondonacion.DataSource = ds.Tables[0];
                grdCredSoliCondonacion.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR DOCUMENTOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CONDONACION DE CREDITOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR DOCUMENTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR CONDONACIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void rblTipoBusqueda_SelectedIndexChanged1(object sender, EventArgs e)
    {
        pnlFechas.Enabled = false;
        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        if (rblTipoBusqueda.SelectedValue == "F")
            pnlFechas.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "T")
            pnlFechas.Enabled = false;
    }

    protected void ddlEstadosGRD_SelectedIndexChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdCredSoliCondonacion.Rows.Count; i++)
        {
            if (((DropDownList)grdCredSoliCondonacion.Rows[i].FindControl("ddlEstadosGRD")).SelectedValue == "N" ||
                ((DropDownList)grdCredSoliCondonacion.Rows[i].FindControl("ddlEstadosGRD")).SelectedValue == "D")
            {
                ((TextBox)grdCredSoliCondonacion.Rows[i].FindControl("txtObservacionesGRD")).Enabled = true;
                ((TextBox)grdCredSoliCondonacion.Rows[i].FindControl("txtObservacionesGRD")).Focus();
            }
            if (((DropDownList)grdCredSoliCondonacion.Rows[i].FindControl("ddlEstadosGRD")).SelectedValue == "A" )
            {
                ((TextBox)grdCredSoliCondonacion.Rows[i].FindControl("txtObservacionesGRD")).Enabled = true;
                ((TextBox)grdCredSoliCondonacion.Rows[i].FindControl("txtObservacionesGRD")).Focus();
                ((TextBox)grdCredSoliCondonacion.Rows[i].FindControl("txtObservacionesGRD")).Text = "";
            }
           /* else
            {
                ((TextBox)grdCredSoliCondonacion.Rows[i].FindControl("txtObservacionesGRD")).Enabled = false;
            }*/
        }
    }

    private void AceptarCondonacion(string sNumeroCredito, string sCodigoSocio, string sEstadoBandeja, string sPorcValorInteres, string sValInteresPagar,
                                    string sValorMoraPagar, string sPorcMoraPagar, string sObservaciones, out string mensajeError, out string etiqueta)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        etiqueta = "";
        mensajeError = "";

        try
        {
            if ((new clsSolicitudCredito(objGen)).guardarCondonacion(objUse.SCodigoEmp, sNumeroCredito, sCodigoSocio, sEstadoBandeja, sPorcValorInteres, sValInteresPagar,
                                                                      sPorcMoraPagar, sValorMoraPagar, objUse.SCodigoUser, sObservaciones, objUse.SCodSuc, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    etiqueta = "MENSAJE_BD: ACEPTAR CONDONACIÓN";
                    mensajeError = sPVError;
                }
            }
            else
            {
                etiqueta = "ERROR: ACEPTAR CONDONACIÓN";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: ACEPTAR CONDONACIÓN";
            mensajeError = "" + ex;
        }


    }

    protected void grdCredSoliCondonacion_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlEstadosGRD");
                DropDownList1.SelectedValue = ((Label)e.Row.FindControl("lblEstadoBandejaGRD")).Text;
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


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  ESTADOS VISUALIZACCIÓN BANDEJA AUTORIZA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  ESTADOS VISUALIZACCIÓN BANDEJA SOLICITUD CONDONACIÓN");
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