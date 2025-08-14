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
using System.Collections.Specialized;
using Neodynamic.SDK.Web;
using CapaDeDatosCredito;
using System.IO;
using iTextSharp.text.pdf;
using System.Net;
using iTextSharp.text;
using CapaDeDatosCaja;
using CapaDatosExtremeMediator.Modelos.MunicipioGualaceo;
using CapaDeDatosSeguridades;
using System.Data.SqlClient;
using System.Activities.Statements;


public partial class PagosCreditoAntCap : System.Web.UI.Page
{
    string sError;
    string sNumeroCredi;

    const string PRINTER_COMMANDS = "-PrinterCommands";
    protected void Page_Load(object sender, EventArgs e)
    {
        //preparaImpresionNeo();
        preparaImpresionComandos();
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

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
            tcalcula.Visible = false;
            tdivi.Visible = false;

            DivAmortaCal.Visible = false;
            dvOriginal.Visible = false;
            dvPagoCuotas.Visible = false;
            //cmdAmortizaCalculada.Enabled = false;
            DivAnticipoCapital.Visible = false;
            divMensajeAnticipoCapital.Visible = false;
            DivPersRealizaAC.Visible = false;

            //DivVistaPreliminar.Visible = false;

            txtId.Attributes.Add("readonly", "readonly");
            txtNumero.Attributes.Add("readonly", "readonly");
            txtSaldoCuenta.Attributes.Add("readonly", "readonly");
            txtTasaInteres.Attributes.Add("readonly", "readonly");
            txtCliente.Attributes.Add("readonly", "readonly");
            txtPagoTotal.Attributes.Add("readonly", "readonly");

            txtDet2.Attributes.Add("readonly", "readonly");
            txtDet3.Attributes.Add("readonly", "readonly");
            txtDet4.Attributes.Add("readonly", "readonly");
            txtDet5.Attributes.Add("readonly", "readonly");
            txtDet6.Attributes.Add("readonly", "readonly");
            txtDet7.Attributes.Add("readonly", "readonly");
            txtDet8.Attributes.Add("readonly", "readonly");
            txtDet9.Attributes.Add("readonly", "readonly");
            txtCuantoPaga.Attributes.Add("readonly", "readonly");
            txtVCapital.Attributes.Add("readonly", "readonly");
            txtVInteres.Attributes.Add("readonly", "readonly");
            txtVMora.Attributes.Add("readonly", "readonly");
            txtVRubros.Attributes.Add("readonly", "readonly");
            txtVTotales.Attributes.Add("readonly", "readonly");
            txtVTotalesTotales.Attributes.Add("readonly", "readonly");
            txt1valor.Attributes.Add("readonly", "readonly");
            txt1rubros.Attributes.Add("readonly", "readonly");
            txt1pxmora.Attributes.Add("readonly", "readonly");
            txt1notif.Attributes.Add("readonly", "readonly");
            txt1mora.Attributes.Add("readonly", "readonly");
            txt1judi.Attributes.Add("readonly", "readonly");
            txt1Interes.Attributes.Add("readonly", "readonly");
            txt1capital.Attributes.Add("readonly", "readonly");
            txt2capi.Attributes.Add("readonly", "readonly");
            txt2intere.Attributes.Add("readonly", "readonly");
            txt2mora.Attributes.Add("readonly", "readonly");
            txt2rubro.Attributes.Add("readonly", "readonly");
            txt2total.Attributes.Add("readonly", "readonly");
            txt3capi.Attributes.Add("readonly", "readonly");
            txt3intere.Attributes.Add("readonly", "readonly");
            txt3pago.Attributes.Add("readonly", "readonly");
            txt3rubro.Attributes.Add("readonly", "readonly");
            txt3total.Attributes.Add("readonly", "readonly");

            txtSaldoCuenta.Attributes.Add("style", "TEXT-ALIGN: right");
            txtTasaInteres.Attributes.Add("style", "TEXT-ALIGN: right");
            txtDet0.Attributes.Add("style", "TEXT-ALIGN: right");
            txtCuotAntCuota.Attributes.Add("style", "TEXT-ALIGN: right");
            txtValor.Attributes.Add("style", "TEXT-ALIGN: right");
            txtDet2.Attributes.Add("style", "TEXT-ALIGN: right");
            txtDet3.Attributes.Add("style", "TEXT-ALIGN: right");
            txtDet4.Attributes.Add("style", "TEXT-ALIGN: right");
            txtDet5.Attributes.Add("style", "TEXT-ALIGN: right");
            txtDet6.Attributes.Add("style", "TEXT-ALIGN: right");
            txtDet7.Attributes.Add("style", "TEXT-ALIGN: right");
            txtDet8.Attributes.Add("style", "TEXT-ALIGN: right");
            txtDet9.Attributes.Add("style", "TEXT-ALIGN: right");
            txtCuantoPaga.Attributes.Add("style", "TEXT-ALIGN: right");
            txtVCapital.Attributes.Add("style", "TEXT-ALIGN: right");
            txtVInteres.Attributes.Add("style", "TEXT-ALIGN: right");
            txtVMora.Attributes.Add("style", "TEXT-ALIGN: right");
            txtVRubros.Attributes.Add("style", "TEXT-ALIGN: right");
            txtVTotales.Attributes.Add("style", "TEXT-ALIGN: right");
            txtVTotalesTotales.Attributes.Add("style", "TEXT-ALIGN: right");
            txt1valor.Attributes.Add("style", "TEXT-ALIGN: right");
            txt1rubros.Attributes.Add("style", "TEXT-ALIGN: right");
            txt1pxmora.Attributes.Add("style", "TEXT-ALIGN: right");
            txt1notif.Attributes.Add("style", "TEXT-ALIGN: right");
            txt1mora.Attributes.Add("style", "TEXT-ALIGN: right");
            txt1judi.Attributes.Add("style", "TEXT-ALIGN: right");
            txt1Interes.Attributes.Add("style", "TEXT-ALIGN: right");
            txt1capital.Attributes.Add("style", "TEXT-ALIGN: right");
            txt2capi.Attributes.Add("style", "TEXT-ALIGN: right");
            txt2intere.Attributes.Add("style", "TEXT-ALIGN: right");
            txt2mora.Attributes.Add("style", "TEXT-ALIGN: right");
            txt2rubro.Attributes.Add("style", "TEXT-ALIGN: right");
            txt2total.Attributes.Add("style", "TEXT-ALIGN: right");
            txt3capi.Attributes.Add("style", "TEXT-ALIGN: right");
            txt3intere.Attributes.Add("style", "TEXT-ALIGN: right");
            txt3pago.Attributes.Add("style", "TEXT-ALIGN: right");
            txt3rubro.Attributes.Add("style", "TEXT-ALIGN: right");
            txt3total.Attributes.Add("style", "TEXT-ALIGN: right");
            txtPagoTotal.Attributes.Add("style", "TEXT-ALIGN: right");

            txtNumeroCuenta.Focus();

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
                if (dt.Tables[1].Rows.Count != 0)
                {
                    if (dt.Tables[1].Rows[0]["PAR_TEXTO"].ToString() == "S")
                    {
                        chkRegPagoAdelantado.Checked = true;
                    }
                    else
                    {
                        chkRegPagoAdelantado.Checked = false;
                    }
                }
                else
                {
                    tgrilla.Visible = false;
                    tdatos.Visible = false;

                    OKMessageBox3.ShowMessage("No existe configuración para el pago adelantado de Creditos en la tabla -- CON_PARAMETROS-- MODULO PAG_CRE...");
                    return;
                }
            }
            else
            {
                tgrilla.Visible = false;
                tdatos.Visible = false;
                OKMessageBox3.ShowMessage(sError, "ERROR : CARGAR TIPOS PAGO CREDITO");
                return;
            }
            //QUITAR ANTES DE IMPRIMIR
            //Button4.Visible = false;
            //Button5.Visible = false;

            rblTipoAnticipo_SelectedIndexChanged(null, null);

        }


        /*///////////////////////////////////////////////////////////////////////////////////
         //////////////////////////////CODIGO AGREGADO///////////////////////////////////////////////*/
        lblN.Text = Request.QueryString["valor2"];

        if (Page.Request.QueryString["valor2"] != null && !Page.IsPostBack)
        {
            txtNumeroCuenta.Text = Request.QueryString["valor1"];
            sNumeroCredi = Request.QueryString["valor3"];
            btnRegEstEco.Visible = true;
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

            DataSet dt1 = ((new clsInformacion(objGen)).CargarDatosSql("SELECT * FROM v_datos_socios WHERE CODIGO_SOCIO=" + sNoCuenta, out sError));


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
                    lblError.Text = sMensajes;
                    grdCtas.Visible = false;
                    Panel2.Visible = false;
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
                        DivAnticipoCapital.Visible = false;
                        // DivVistaPreliminar.Visible = false;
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
                OKMessageBox1.ShowMessage(ee.Message + " " + sError);
                return;
            }


            ///////


            string sMensajeria1 = "", sPv_Error;
            try
            {

                DataSet dt2 = (new clsInformacion(objGen)).devuelveCreditos(objUse.SCodigoEmp, "1", sNoCuenta, sDevuelveCancelados, out sMensajeria1, out sPv_Error, out sError);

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

                /*try
                {
                    string sMensajes;
                    DataSet dt22 = (new clsInformacion(objGen)).CargaP_CUENTAS_COBRAR(objUse.SCodigoEmp, oculto3.Text, out sMensajes, out sError);
                    if (!sMensajes.Trim().ToUpper().Equals("NULL"))
                    {
                        lblError.Text = sMensajes;
                        grdCtas.Visible = false;
                        Panel2.Visible = false;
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
                    OKMessageBox1.ShowMessage(ee.Message + " " + sError);
                    return;
                }*/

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
                DivAnticipoCapital.Visible = true;
                //DivVistaPreliminar.Visible = true;
                cargaRestos(0);

                if (grdCreditos.Rows.Count < 3)
                    pcred.ScrollBars = System.Web.UI.WebControls.ScrollBars.None;
                else
                    pcred.ScrollBars = System.Web.UI.WebControls.ScrollBars.Vertical;

                txtNumero.Text = "";

                cmdRegistrarPago.Enabled = true;

                txtValor.Focus();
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

        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);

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
        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);

    }





    //quitar comentario para probar en impresion texto..
    //private void agregarTexto(List<string> L)
    //{
    //    string sIP = Request.UserHostAddress;
    //    //string fic = @"tmpo\gecla_" + sIP + ".txt";
    //    string fic = r.pathTemp + @"temp\ImpTab_" + sIP + ".txt";

    //    try
    //    {
    //        System.IO.File.Delete(fic);
    //    }
    //    catch { }

    //    string texto = "";

    //    System.IO.StreamWriter sw = new System.IO.StreamWriter(fic, true);
    //    for (int i = 0; i < L.Count; i++)
    //    {
    //        texto = L[i];
    //        sw.WriteLine(texto);
    //    }
    //    sw.Close();

    //    ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);

    //}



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

        /*CARGAR LOS DATOS*/
        CargaDatos();

    }
    private void limpia()
    {
        txtDet3.Text = "";
        txtDet4.Text = "";
        txtDet5.Text = "";
        txtDet6.Text = "";
        txtDet0.Text = "";
        txtCuotAntCuota.Text = "";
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
        dvPagoCuotas.Visible = false;
        DivAnticipoCapital.Visible = false;
        //DivVistaPreliminar.Visible = false;

        txtSaldoCuenta.Text = "0.00";
        txtTasaInteres.Text = "0.00";

        txtId.Text = "";
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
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

        lblNumCuentaPC.Text = null;

        if (e.CommandName == "selecc")
        {
            for (int i = 0; i < grdCreditos.Rows.Count; i++)
                grdCreditos.Rows[i].BackColor = System.Drawing.Color.White;
            int rowNum = int.Parse(e.CommandArgument.ToString());
            Label1.Text = grdCreditos.Rows[rowNum].Cells[3].Text;
            Label2.Text = grdCreditos.Rows[rowNum].Cells[6].Text;
            Label3.Text = grdCreditos.Rows[rowNum].Cells[7].Text;
            lblFechaCon.Text = grdCreditos.Rows[rowNum].Cells[8].Text;

            lblNumCuentaPC.Text = grdCreditos.Rows[rowNum].Cells[9].Text;

            oculto2.Text = rowNum.ToString();
            //WebControl style = new WebControl(HtmlTextWriterTag);
            grdCreditos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
            cargaRestos(rowNum);

            //int rowNum = int.Parse(e.CommandArgument.ToString());
            //oculto2.Text = rowNum.ToString();
            //cargaRestos(rowNum);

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
            for (int i = 0; i < grdPagoCuotas.Rows.Count; i++)
                grdPagoCuotas.Rows[i].BackColor = System.Drawing.Color.White;
            //int rowNum = int.Parse(e.CommandArgument.ToString());


            int rowNum = int.Parse(e.CommandArgument.ToString());
            cargaPagosCuotas(rowNum);

            txtFechaulPag.Text = grdPagoCuotas.Rows[rowNum].Cells[1].Text;
            txtNumpag.Text = grdPagoCuotas.Rows[rowNum].Cells[0].Text;

            grdPagoCuotas.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;


        }

        cmdVerPagosRealizados_ModalPopupExtender.Show();
    }
    private void cargaPagosCuotas(int rowNum)
    {//carga detalles de pagos aquí
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            DataSet dt3 = (new clsInformacion(objGen)).devuelvePagosCuotasDetalles(objUse.SCodigoEmp, oculto.Text, grdPagoCuotas.Rows[rowNum].Cells[0].Text, out sError);
            grdDetalleCuotas.DataSource = dt3.Tables[0];
            grdDetalleCuotas.DataBind();
            if (grdDetalleCuotas.Rows.Count > 0)
            {
                txt2capi.Text = totalColumna(grdDetalleCuotas, 1);
                txt2intere.Text = totalColumna(grdDetalleCuotas, 2);
                txt2mora.Text = totalColumna(grdDetalleCuotas, 3);
                txt2rubro.Text = totalColumna(grdDetalleCuotas, 4);
                txt2total.Text = totalColumna(grdDetalleCuotas, 5);
            }
        }
        catch { }
    }
    private string totalColumna(GridView grd, int c, string criterio, int col_criterio)
    {
        decimal d = 0;

        for (int i = 0; i < grd.Rows.Count; i++)
        {
            if (grd.Rows[i].Cells[col_criterio].Text.Trim().Equals(criterio))
                d = d + decimal.Parse(grd.Rows[i].Cells[c].Text);
        }
        return formatea(d.ToString());
    }
    private string totalColumna(GridView grd, int c)
    {
        decimal d = 0;

        for (int i = 0; i < grd.Rows.Count; i++)
        {
            d = d + decimal.Parse(grd.Rows[i].Cells[c].Text);
        }
        return formatea(d.ToString());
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


            DataSet dt3 = (new clsAnticipoCredito(objGen)).devuelvePagosCuotasCreditos(objUse.SCodigoEmp, txtMoneda0.Text, txtNumeroCuenta.Text, sNumeroCredi,
                out pCuotaPend, out pCuotaPendTotal, out pFecCuotaPend, out pCapitalPend, out pTotalPendiente, out sError);


            lblCuotas.Text = pCuotaPendTotal;
            lblCuotasACancelar.Text = pCuotaPend;
            lblCuotaVenceFecha.Text = pFecCuotaPend;

            grdAmortaC.DataSource = dt3.Tables[1];
            grdAmortaC.DataBind();
            pAmorta.Visible = true;

            if (grdAmortaC.Rows.Count == 0 || grdAmortaC == null)
            {
                lbAvisoAmortaCal.Text = "No hay datos al respecto";
            }
            else
            {
                txtVCapital.Text = totalColumna(grdAmortaC, 3, "P", 10);
                txtVInteres.Text = totalColumna(grdAmortaC, 5, "P", 10);
                txtVMora.Text = totalColumna(grdAmortaC, 7, "P", 10);
                txtVRubros.Text = totalColumna(grdAmortaC, 8, "P", 10);
                txtVTotales.Text = totalColumna(grdAmortaC, 9, "P", 10);
                txtVTotalesTotales.Text = txtVTotales.Text;
            }

            //if (dt3.Tables[0].Rows.Count > 0)
            //    cmdAmortizaCalculada.Enabled = true;
            //else
            //    cmdAmortizaCalculada.Enabled = false;


            //++++++++++++++++++++++++++++++++++++++++++

            grdPagoCuotas.DataSource = dt3.Tables[2];
            grdPagoCuotas.DataBind();
            txt1valor.Text = totalColumna(grdPagoCuotas, 2);
            txt1capital.Text = totalColumna(grdPagoCuotas, 3);
            txt1Interes.Text = totalColumna(grdPagoCuotas, 4);
            txt1mora.Text = totalColumna(grdPagoCuotas, 5);
            txt1rubros.Text = totalColumna(grdPagoCuotas, 6);
            txt1notif.Text = totalColumna(grdPagoCuotas, 7);
            txt1judi.Text = totalColumna(grdPagoCuotas, 8);
            txt1pxmora.Text = totalColumna(grdPagoCuotas, 9);

            cargaPagosCuotas(0);//detalles

            //++++++++++++++++++++++++++++++++++++++++++

            grdOriginal.DataSource = dt3.Tables[0];
            grdOriginal.DataBind();
            txt3capi.Text = totalColumna(grdOriginal, 3);
            txt3intere.Text = totalColumna(grdOriginal, 5);
            txt3pago.Text = totalColumna(grdOriginal, 6);
            txt3rubro.Text = totalColumna(grdOriginal, 7);
            txt3total.Text = totalColumna(grdOriginal, 8);

            //+++++++++++++++++++++++++++++++++++++++++++
            DataTable dt = dt3.Tables[3];

            txtDet3.Text = formatea(dt.Rows[0]["CAPITAL"].ToString());
            txtDet4.Text = formatea(dt.Rows[0]["INTERES"].ToString());
            txtDet5.Text = formatea(dt.Rows[0]["MORA"].ToString());
            txtDet6.Text = formatea(dt.Rows[0]["RUBROS"].ToString());
            txtDet0.Text = formatea(dt.Rows[0]["CUOTAS"].ToString());
            //txtCuotAntCuota.Text = formatea(dt.Rows[0]["CUOTAS_DISMINUIR"].ToString());
            txtValor.Text = formatea(dt.Rows[0]["VALOR_CUOTA"].ToString());
            oculto1.Text = formatea(dt.Rows[0]["VALOR_CUOTA"].ToString());
            txtPagoTotal.Text = formatea(dt.Rows[0]["PAGO_TOTAL_CRED"].ToString());

            txtDet2.Text = Convert.ToDateTime(grdCreditos.Rows[rowNum].Cells[8].Text).ToShortDateString();
            txtDet7.Text = formatea(grdCreditos.Rows[rowNum].Cells[10].Text);
            txtDet8.Text = formatea(grdCreditos.Rows[rowNum].Cells[11].Text);
            txtDet9.Text = formatea(grdCreditos.Rows[rowNum].Cells[12].Text);


            txtNumCrediSelec.Text = grdCreditos.Rows[rowNum].Cells[6].Text;
            txtCuentaSelec.Text = grdCreditos.Rows[rowNum].Cells[9].Text;

            //++++++++++Anticipo de Capital Carga Cuotas++++++++++++++
            DataSet dtAntipoCap = (new clsAnticipoCredito(objGen)).devuelvePagosCuotasCabAnticipoCapital(objUse.SCodigoEmp, sNumeroCredi, "0", out sError);
            grdAnticipoCapital.DataSource = dtAntipoCap.Tables[0];
            grdAnticipoCapital.DataBind();
            //+++++++++++++++++++++++++++++++++++++++++++

            //SON COMO EL HUEVO
            txtValor_TextChanged(null, null);

        }
        catch (Exception ex)
        {
            txtDet3.Text = "0.00";
            txtDet4.Text = "0.00";
            txtDet5.Text = "0.00";
            txtDet6.Text = "0.00";
            txtDet0.Text = "0.00";
            txtCuotAntCuota.Text = "0.00";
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
            DataSet ds = (new clsAnticipoCredito(objGen)).devuelveDatosCuotasApagar(objUse.SCodigoEmp, txtMoneda0.Text, oculto.Text, txtValor.Text, out vError, out sError);
            if (sError.Trim().Length == 0 && (vError.Trim().Length == 0 || vError.Trim().ToUpper().Equals("NULL")))
            {
                DataTable dt = ds.Tables[0];

                txtDet0.Text = formatea(dt.Rows[0]["num_cuotas"].ToString()); //cuotas
                //txtCuot1.Text = formatea(dt.Rows[0]["cuotas_dism"].ToString()); //cuotas
                txtValor.Text = formatea(dt.Rows[0]["valor_cancela"].ToString()); //valor
                txtDet2.Text = Convert.ToDateTime(dt.Rows[0]["FECHA"].ToString()).ToShortDateString(); //fecha
                txtDet3.Text = formatea(dt.Rows[0]["capital"].ToString()); //capital
                txtDet4.Text = formatea(dt.Rows[0]["interes"].ToString()); //interes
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
                OKMessageBox1.ShowMessage("Valor de Monto NO válido.", "Atención");
                txtValor.Text = oculto1.Text;
                txtValor.Focus();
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
        SINOMessageBox2.ShowMessage("¿Está seguro de registrar este pago?");
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {//LOGICA DE IMPRESIÓN AQUÍ
        try
        {

            objUsario obj = (objUsario)Session["usuarios"];
            string s;
            List<string> L = new List<string>();

            string ESC = "0x1B"; //ESC byte in hex notation

            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);

            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);

            s = ("   " + obj.SNomEmp);
            L.Add(s);
            s = ("    Comprobante de Pago de Credito ");
            L.Add(s);

            s = ("    Pago #: " + txtNumero.Text + "      Credito #: " + oculto.Text);
            L.Add(s);


            s = ("    " + TextBx6.Text); //cuota que cancela 
            L.Add(s);

            s = ("    Codigo de Socio: " + txtNumeroCuenta.Text);
            L.Add(s);
            s = ("    Socio: " + txtCliente.Text);
            L.Add(s);

            s = ("    Numero de ID: " + txtId.Text);
            L.Add(s);

            s = ("    Fecha de pago: " + TextBx1.Text);
            L.Add(s);

            s = ("    Fecha de impresion: " + System.DateTime.Now.ToShortDateString());
            L.Add(s);

            s = ("    Capital      :      " + txtDet3.Text);
            L.Add(s);
            s = ("    Interes      :      " + txtDet4.Text);
            L.Add(s);
            s = ("    Mora         :      " + txtDet5.Text);
            L.Add(s);
            s = ("    Rubros       :      " + txtDet6.Text);
            L.Add(s);
            s = ("    Prov.Mora    :      " + txtDet9.Text);
            L.Add(s);
            s = ("    Notifica.    :      " + txtDet7.Text);
            L.Add(s);
            s = ("    C.judicial   :      " + txtDet8.Text);
            L.Add(s);
            s = ("               ------------------");
            L.Add(s);
            s = ("    Total        :      " + txtValor.Text);
            L.Add(s);
            s = "";
            L.Add(s);

            s = ("       __________________________");
            L.Add(s);
            s = ("               Cajero(a) ---");
            L.Add(s);
            s = ("            " + obj.SNomApe);
            L.Add(s);


            //s = ("    " + lblCuotas.Text);
            //L.Add(s);

            s = ("    " + TextBx2.Text); //proxima cuota a cancelar
            L.Add(s);

            s = ("    Capital pendiente :      " + TextBx5.Text);
            L.Add(s);
            s = ("    " + lblCuotaVenceFecha.Text);
            L.Add(s);
            s = "";
            L.Add(s);

            s = ("    ~~~~~GRACIAS POR SU PAGO~~~~~");
            L.Add(s);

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
            string sCuotaCancela = "";

            string sPVError = "";

            bool b = (new clsAnticipoCredito(objGen)).GrabarPagosCreditoANT(objUse.SCodigoEmp, txtMoneda0.Text, txtValor.Text, txtNumeroCuenta.Text, txtNumCrediSelec.Text, txtCuentaSelec.Text,
             txtDet0.Text, txtCuotAntCuota.Text, objUse.SCodSuc, objUse.SCodigoUser, cmbTipoPago.SelectedValue.ToString(), out sSecuencia, out sFechaPago, out sCuotaCancela, out sCuotaPend, out sTotalCuotasPend,
            out sFechaCuotaPend, out sCapitalPend, out sPVError, out sError);

            if (b && sPVError.Trim().Length == 0 && sError.Trim().Length == 0)
            {
                txtNumero.Text = sSecuencia;

                TextBx1.Text = sFechaPago;//ocultos
                TextBx2.Text = sCuotaPend;
                TextBx3.Text = sTotalCuotasPend;
                TextBx4.Text = sFechaCuotaPend;
                TextBx5.Text = sCapitalPend;
                TextBx6.Text = sCuotaCancela;
                lblCuotaVenceFecha.Text = sFechaCuotaPend; //fecha de vencimiento de la siguiente cuota por vencer.

                SINOMessageBox1.ShowMessage("Pago Registrado, ¿Desea imprimir el registro?");
                //Button1_Click(null, null);//mover si jode para imprimir
                //cmdRegistrarPago.Enabled = false;
                //cmdRPagoTotal.Enabled = false;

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

                //s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);//elije recibo en TMU
                //L.Add(s);
                string ESC = "0x1B"; //ESC byte in hex notation

                s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
                L.Add(s);

                s = ESC + "!" + "0x04"; //LETRA CONDENSADA
                L.Add(s);

                s = ("   " + obj.SNomEmp);
                L.Add(s);
                s = ("    Comprobante de Pago de Credito ");
                L.Add(s);

                s = ("    Pago #: " + txtNumpag.Text + "      Credito #: " + oculto.Text);
                L.Add(s);

                string sC = "";
                for (int i = 0; i < grdDetalleCuotas.Rows.Count; i++)
                {
                    sC += grdDetalleCuotas.Rows[i].Cells[0].Text + ", ";
                }
                s = ("    Pago Cuota #: " + sC);
                L.Add(s);

                s = ("    Codigo de Socio: " + txtNumeroCuenta.Text);
                L.Add(s);
                s = ("    Socio: " + txtCliente.Text);
                L.Add(s);

                s = ("    Numero de ID: " + txtId.Text);
                L.Add(s);

                s = ("    Fecha de pago: " + txtFechaulPag.Text);
                L.Add(s);

                s = ("    Fecha de impresion: " + System.DateTime.Now.ToShortDateString());
                L.Add(s);

                s = ("    Capital      :      " + txt2capi.Text);   //grdDetalleCuotas.Rows[i].Cells[1].Text);
                L.Add(s);
                s = ("    Interes      :      " + txt2intere.Text);//grdDetalleCuotas.Rows[i].Cells[2].Text);
                L.Add(s);
                s = ("    Mora         :      " + txt2mora.Text);//grdDetalleCuotas.Rows[i].Cells[3].Text);
                L.Add(s);
                s = ("    Rubros       :      " + txt2rubro.Text);//grdDetalleCuotas.Rows[i].Cells[4].Text);
                L.Add(s);
                s = ("    Prov.Mora    :      0.0");
                L.Add(s);
                s = ("    Notifica.    :      0.0");
                L.Add(s);
                s = ("    C.judicial   :      0.0");
                L.Add(s);
                s = ("               ------------------");
                L.Add(s);
                s = ("    Total        :      " + txt2total.Text);//grdDetalleCuotas.Rows[i].Cells[5].Text);
                L.Add(s);

                s = "";
                L.Add(s);

                s = ("       __________________________");
                L.Add(s);
                s = ("               Cajero(a) ---");
                L.Add(s);
                s = ("            " + obj.SNomApe);
                L.Add(s);


                //s = ("    " + lblCuotas.Text);
                //L.Add(s);
                //s = ("    Capital pendiente :      " + TextBx5.Text);
                //L.Add(s);

                //s = ("    " + lblCuotaVenceFecha.Text);
                //L.Add(s);
                s = "";
                L.Add(s);

                s = ("    ~~~~~GRACIAS POR SU PAGO~~~~~");
                L.Add(s);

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

                s = t.igualaDer("   No.Pago", 13) + t.igualaDer("Fecha", 11) + t.igualaDer(" Total", 12) + t.igualaDer(" Capital", 11) + t.igualaDer(" Interes", 14) +
                    t.igualaDer(" Mora", 9) + t.igualaDer("Rubros", 9) + t.igualaDer("C.Judic", 11) + t.igualaDer("Notific", 10) + "G.Cobro";
                L.Add(s);

                s = "------------------------------------------------------------------------------------------------------------------";
                L.Add(s);

                for (int i = 0; i < grdPagoCuotas.Rows.Count; i++)
                {
                    s = "   " + t.igualaDer(grdPagoCuotas.Rows[i].Cells[0].Text, 13) + t.igualaDer(grdPagoCuotas.Rows[i].Cells[1].Text, 11) + t.igualaDer(grdPagoCuotas.Rows[i].Cells[2].Text, 12) + t.igualaDer(grdPagoCuotas.Rows[i].Cells[3].Text, 11) + t.igualaDer(grdPagoCuotas.Rows[i].Cells[4].Text, 14) +
                     t.igualaDer(grdPagoCuotas.Rows[i].Cells[5].Text, 9) + t.igualaDer(grdPagoCuotas.Rows[i].Cells[6].Text, 9) + t.igualaDer(grdPagoCuotas.Rows[i].Cells[7].Text, 11) + t.igualaDer(grdPagoCuotas.Rows[i].Cells[8].Text, 10) + grdPagoCuotas.Rows[i].Cells[9].Text;
                    L.Add(s);

                    cargaPagosCuotas(i);

                    for (int j = 0; j < grdDetalleCuotas.Rows.Count; j++)
                    {

                        s = "   " + t.igualaDer(" ", 13) + t.igualaDer(" ", 11) + t.igualaDer("Cuota:" + grdDetalleCuotas.Rows[j].Cells[0].Text, 12) + t.igualaDer(grdDetalleCuotas.Rows[j].Cells[1].Text, 11) + t.igualaDer(grdDetalleCuotas.Rows[j].Cells[2].Text, 14) + t.igualaDer(grdDetalleCuotas.Rows[j].Cells[3].Text, 9) +
                       t.igualaDer(grdDetalleCuotas.Rows[j].Cells[4].Text, 9) + grdDetalleCuotas.Rows[j].Cells[5].Text;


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
                lblError.Text = sMensajeError;
            else
                lblError.Text = "Exitosamente";
        }
        else
        {
            lblError.Text = sError;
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


            //s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);//elije recibo en TMU
            //L.Add(s);
            string ESC = "0x1B"; //ESC byte in hex notation

            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);

            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);

            //DataSet ds = (new clsSolicitudCredito(objGen)).p_imp_liquidacion(objUse.SCodigoEmp, sNumCreditox, sNroSociox, out sNomUsu, out sCuantosCred, out sPeriod,
            //       out sCuenta, out sCapitali, out sError);
            //DataSet d1;

            //try
            //{
            //    d1 = ((new clsInformacion(objGen)).CargarDatosSql("select DESCRIPCION from conf_productos WHERE CODIGO_PRODUCTO=" + ds.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString().Trim(), out sError));
            //}
            //catch { }

            //s = ("");
            //L.Add(s);

            /*t.fCourier("");
            t.centro("");
            t.grande("");*/

            s = ("");
            L.Add(s);

            //t.negrita(objUse.SNomEmp);
            //t.salto();

            s = (objUse.SNomEmp);
            L.Add(s);


            /*t.negrita("TABLA DE AMORTIZACIÓN ORIGINAL");
            t.salto();
            t.justificado("");

            t.salto();*/

            s = ("TABLA DE AMORTIZACIÓN ORIGINAL");
            L.Add(s);

            //t.normal("Crédito #: " + sNumCreditox);
            //t.salto();

            //t.normal("Fecha de Inicio: " + Convert.ToDateTime(ds.Tables[0].Rows[0]["FECINI"].ToString().Trim()).ToShortDateString() +
            //   "      Producto: " + d1.Tables[0].Rows[0][0].ToString().Trim());

            s = ("Socio : " + txtCliente.Text + "               Código Socio: " + txtNumeroCuenta.Text);
            L.Add(s);

            s = ("Número de Credito : " + t.igualaDer(Label2.Text, 12) + "   Tasa de Interes : " + txtTasaInteres.Text + "%");
            L.Add(s);

            s = ("Fecha de Otorgamiento : " + lblFechaCon.Text);
            L.Add(s);

            //t.normal("Fecha de Inicio: " + Convert.ToDateTime(ds.Tables[0].Rows[0]["FECINI"].ToString().Trim()).ToShortDateString() +
            //   "      Producto: " + d1.Tables[0].Rows[0][0].ToString().Trim());


            //t.normal("Fecha : " + System.DateTime.Now.ToShortDateString());// +   "      Producto: " + cmbProducto.SelectedItem.ToString());
            s = ("Fecha de Impresión : " + System.DateTime.Now.ToShortDateString());// +   "      Producto: " + cmbProducto.SelectedItem.ToString());
            //L.Add(s);
            //s = ("");
            L.Add(s);
            s = ("");
            L.Add(s);
            //t.normal("Código: " + sNroSociox + "      Beneficiario: " + txtNombreSocio.Text);
            //t.salto();
            //try
            //{
            //    t.normal("Destino: " + ds.Tables[0].Rows[0]["CODIGO_DESTINO_FINANCIERO"].ToString().Trim());
            //}
            //catch
            //{
            //    t.normal("Destino: .....");
            //}
            //t.salto();
            /*t.salto();

            t.grilla("");
            t.normal("----------------------------------------------------------------------------------------------------------------------");
            t.salto();
            t.normal("  Orden     F.Pago          Saldo        Capital       Interés       Pago      Rubros     Total");
            t.salto();
            t.normal("----------------------------------------------------------------------------------------------------------------------");
            */
            s = ("----------------------------------------------------------------------------------------------------------------------");
            L.Add(s);
            s = ("  Orden     F.Pago          Saldo        Capital    Días    Interés       Pago      Rubros     Total");
            L.Add(s);
            s = ("----------------------------------------------------------------------------------------------------------------------");
            L.Add(s);

            //DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_TABLAS(((objUsario)Session["usuarios"]).SCodigoEmp,
            //                          ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, txtMoneda.Text,
            //                          ((objUsario)Session["usuarios"]).SCodigoUser, txtTasaInteres.Text, txtNumCuotas.Text, txtNumDias.Text, txtPlazoMeses.Text,
            //                          txtCantSolSocio.Text, txtProducto.Text, sMismoDia, txtNumDiasPrimerPago.Text, txtPeriodosGracia.Text, cmbTablaArmotizada.SelectedValue.ToString(),
            //                          "0", "0", DateTime.Today.ToString(clsVariables.SFormatoFecha), sCargar, out sPerGraciaDev, out sError);
            //grdTablaAmortizacion.DataSource = dt.Tables[1];
            //grdTablaAmortizacion.DataBind();

            decimal v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0;

            /*
            t.grilla("");
            //t.negrita(t.igualaDer("Orden", 10) + t.igualaDer("Fecha", 13) + t.igualaDer("Saldo", 10) + t.igualaDer("Capital", 11) + t.igualaDer("Interés", 11) + t.igualaDer("Pago", 11) + t.igualaDer("Rubros", 11) + "Total");
            t.salto();
            //for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
            */

            for (int i = 0; i < grdOriginal.Rows.Count; i++)
            {
                //t.normal("  " + t.igualaDer(ds.Tables[2].Rows[i]["ORDEN"].ToString().Trim(), 10) + t.igualaDer(Convert.ToDateTime(ds.Tables[2].Rows[i]["FECHA"].ToString().Trim()).ToShortDateString(), 16) +
                //    t.igualaDer(ds.Tables[2].Rows[i]["SALDO"].ToString().Trim(), 12) + t.igualaDer(ds.Tables[2].Rows[i]["CAPITAL"].ToString().Trim(), 12) +
                //    t.igualaDer(ds.Tables[2].Rows[i]["INTERES"].ToString().Trim(), 12) + t.igualaDer(ds.Tables[2].Rows[i]["PAGO"].ToString().Trim(), 12) +
                //    t.igualaDer(ds.Tables[2].Rows[i]["RUBROS"].ToString().Trim(), 12) + t.igualaDer(ds.Tables[2].Rows[i]["TOTAL"].ToString().Trim(), 12));

                /*t.normal*/
                s = "   " + t.igualaDer(grdOriginal.Rows[i].Cells[0].Text, 8) + //ORDEN
                   t.igualaDer(Convert.ToDateTime(grdOriginal.Rows[i].Cells[1].Text).ToShortDateString(), 16) +//FECHA
                   t.igualaDer(Convert.ToDecimal(grdOriginal.Rows[i].Cells[2].Text).ToString("###,##0.00").PadLeft(8, ' '), 13) + //SALDO
                   t.igualaDer(Convert.ToDecimal(grdOriginal.Rows[i].Cells[3].Text).ToString("###,##0.00").PadLeft(8, ' '), 7) +//CAPITAL
                   t.igualaDer(grdOriginal.Rows[i].Cells[4].Text.PadLeft(8, ' '), 11) +//DIAS
                   t.igualaDer(Convert.ToDecimal(grdOriginal.Rows[i].Cells[5].Text).ToString("###,##0.00").PadLeft(8, ' '), 13) +//INTERES
                   t.igualaDer(Convert.ToDecimal(grdOriginal.Rows[i].Cells[6].Text).ToString("###,##0.00").PadLeft(8, ' '), 10) + //PAGO
                   t.igualaDer(Convert.ToDecimal(grdOriginal.Rows[i].Cells[7].Text).ToString("###,##0.00").PadLeft(8, ' '), 12) +//RUBROS
                   t.igualaDer(Convert.ToDecimal(grdOriginal.Rows[i].Cells[8].Text).ToString("###,##0.00").PadLeft(8, ' '), 12);//TOTAL
                L.Add(s);
                try
                {
                    v1 = v1 + Convert.ToDecimal(grdOriginal.Rows[i].Cells[3].Text);//CAPITAL
                    v2 = v2 + Convert.ToDecimal(grdOriginal.Rows[i].Cells[5].Text);//INTERES
                    v3 = v3 + Convert.ToDecimal(grdOriginal.Rows[i].Cells[6].Text);//PAGO
                    v4 = v4 + Convert.ToDecimal(grdOriginal.Rows[i].Cells[7].Text);//RUBROS
                    v5 = v5 + Convert.ToDecimal(grdOriginal.Rows[i].Cells[8].Text);//TOTAL

                    //v1 = v1 + Convert.ToDecimal(ds.Tables[2].Rows[0]["CAPITAL"].ToString().Trim());
                    //v2 = v2 + Convert.ToDecimal(ds.Tables[2].Rows[0]["INTERES"].ToString().Trim());
                    //v3 = v3 + Convert.ToDecimal(ds.Tables[2].Rows[0]["PAGO"].ToString().Trim());
                    //v4 = v4 + Convert.ToDecimal(ds.Tables[2].Rows[0]["RUBROS"].ToString().Trim());
                    //v5 = v5 + Convert.ToDecimal(ds.Tables[2].Rows[0]["TOTAL"].ToString().Trim());
                }
                catch { }

                //t.salto();

            }
            /* t.normal("----------------------------------------------------------------------------------------------------------------------");
             t.salto();
             t.normal(t.igualaDer(" ", 43) + t.igualaDer(v1.ToString(), 12) + t.igualaDer(v2.ToString(), 12) + t.igualaDer(v3.ToString(), 13) + t.igualaDer(v4.ToString(), 10) + v5.ToString());
             */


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
            OKMessageBox1.ShowMessage("No se puede ejecutar la impresión de este documento, revise los datos ingresados. " + ex.Message);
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

            //s = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5);// +"         " + obj.SNomEmp;
            //L.Add(s);


            //s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);//elije recibo en TMU
            //L.Add(s);
            string ESC = "0x1B"; //ESC byte in hex notation

            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);

            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);

            //DataSet ds = (new clsSolicitudCredito(objGen)).p_imp_liquidacion(objUse.SCodigoEmp, sNumCreditox, sNroSociox, out sNomUsu, out sCuantosCred, out sPeriod,
            //       out sCuenta, out sCapitali, out sError);
            //DataSet d1;

            //try
            //{
            //    d1 = ((new clsInformacion(objGen)).CargarDatosSql("select DESCRIPCION from conf_productos WHERE CODIGO_PRODUCTO=" + ds.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString().Trim(), out sError));
            //}
            //catch { }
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

            //t.normal("Fecha de Inicio: " + Convert.ToDateTime(ds.Tables[0].Rows[0]["FECINI"].ToString().Trim()).ToShortDateString() +
            //   "      Producto: " + d1.Tables[0].Rows[0][0].ToString().Trim());

            s = ("Fecha de Impresión: " + System.DateTime.Now.ToShortDateString());// +   "      Producto: " + cmbProducto.SelectedItem.ToString());
            L.Add(s);

            //s = ("");
            //L.Add(s);
            //los valores calculados en esta tabla son generados hasta la fecha de impresos de este documento
            s = ("");
            L.Add(s);//
            s = ("----------------------------------------------------------------------------------------------------------------------");
            L.Add(s);//
            s = ("  Orden     F.Pago        Saldo        Capital     Días    Interés    Mora   Rubros     Total     Estado");
            L.Add(s);//
            s = ("----------------------------------------------------------------------------------------------------------------------");
            L.Add(s);

            decimal v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0;
            string Estado = "";
            for (int i = 0; i < grdAmortaC.Rows.Count; i++)
            {
                if (grdAmortaC.Rows[i].Cells[10].Text == "C")
                {
                    Estado = "CANCELADO";
                }
                if (grdAmortaC.Rows[i].Cells[10].Text == "R")
                {
                    Estado = "RECALCULADO";
                }
                if (grdAmortaC.Rows[i].Cells[10].Text == "P")
                {
                    Estado = "PENDIENTE";
                }

                s = "   " + t.igualaDer(grdAmortaC.Rows[i].Cells[0].Text, 8) +
                            t.igualaDer(Convert.ToDateTime(grdAmortaC.Rows[i].Cells[1].Text).ToShortDateString(), 14) +
                            t.igualaDer(Convert.ToDecimal(grdAmortaC.Rows[i].Cells[2].Text).ToString("###,##0.00").PadLeft(8, ' '), 13) +
                            t.igualaDer(Convert.ToDecimal(grdAmortaC.Rows[i].Cells[3].Text).ToString("###,##0.00").PadLeft(8, ' '), 8) +
                            t.igualaDer(grdAmortaC.Rows[i].Cells[4].Text.PadLeft(8, ' '), 11) +
                            t.igualaDer(Convert.ToDecimal(grdAmortaC.Rows[i].Cells[5].Text).ToString("###,##0.00").PadLeft(8, ' '), 9) +
                            t.igualaDer(Convert.ToDecimal(grdAmortaC.Rows[i].Cells[7].Text).ToString("###,##0.00").PadLeft(8, ' '), 8) +
                            t.igualaDer(Convert.ToDecimal(grdAmortaC.Rows[i].Cells[8].Text).ToString("###,##0.00").PadLeft(8, ' '), 12) +
                            t.igualaDer(Convert.ToDecimal(grdAmortaC.Rows[i].Cells[9].Text).ToString("###,##0.00").PadLeft(8, ' '), 12) + Estado;
                L.Add(s);
                try
                {
                    /*v1 = v1 + Convert.ToDecimal(grdAmortaC.Rows[i].Cells[3].Text);//SUMA CAPITAL                    
                    v2 = v2 + Convert.ToDecimal(grdAmortaC.Rows[i].Cells[5].Text);//SUMA INTERES
                    v3 = v3 + Convert.ToDecimal(grdAmortaC.Rows[i].Cells[7].Text);//SUMA MORA
                    v4 = v4 + Convert.ToDecimal(grdAmortaC.Rows[i].Cells[8].Text);//SUMA RUBROS
                    v5 = v5 + Convert.ToDecimal(grdAmortaC.Rows[i].Cells[9].Text);//SUMA TOTAL*/
                }
                catch { }

                //s = ("");
                //L.Add(s);

            }
            s = ("----------------------------------------------------------------------------------------------------------------------");
            L.Add(s);
            s = ("");
            L.Add(s);

            s = t.igualaDer(" ", 38) + t.igualaDer(Convert.ToDecimal(txtVCapital.Text).ToString("###,##0.00").PadLeft(8, ' '), 19) + //CAPITAL
                                       t.igualaDer(Convert.ToDecimal(txtVInteres.Text).ToString("###,##0.00").PadLeft(8, ' '), 9) + //INTERES
                                       t.igualaDer(Convert.ToDecimal(txtVMora.Text).ToString("###,##0.00").PadLeft(8, ' '), 8) + //MORA
                                       t.igualaDer(Convert.ToDecimal(txtVRubros.Text).ToString("###,##0.00").PadLeft(8, ' '), 12) + //RUBROS
                                                   Convert.ToDecimal(txtVTotales.Text).ToString("###,##0.00").PadLeft(8, ' ');//TOTAL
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
            OKMessageBox1.ShowMessage("No se puede ejecutar la impresión de este documento, revise los datos ingresados. " + ex.Message);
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

            PdfPTable tCabCal = new PdfPTable(10);
            tCabCal.WidthPercentage = 100;
            tCabCal.TotalWidth = page.Width - 90;
            tCabCal.LockedWidth = true;
            tCabCal.HorizontalAlignment = 0;
            float[] widths = new float[] { .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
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
            tCabCal.AddCell(celd14);
            tCabCal.AddCell(celd15);
            Doc.Add(tCabCal);

            decimal v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0;
            string Estado = "";
            for (int i = 0; i < grdAmortaC.Rows.Count; i++)
            {
                if (grdAmortaC.Rows[i].Cells[10].Text == "C")
                {
                    Estado = "CANCELADO";
                }
                if (grdAmortaC.Rows[i].Cells[10].Text == "R")
                {
                    Estado = "RECALCULADO";
                }
                if (grdAmortaC.Rows[i].Cells[10].Text == "P")
                {
                    Estado = "PENDIENTE";
                }


                PdfPCell celd16 = new PdfPCell(new Phrase(grdAmortaC.Rows[i].Cells[0].Text, letravalor));
                celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd16.HorizontalAlignment = Element.ALIGN_CENTER;
                PdfPCell celd17 = new PdfPCell(new Phrase(Convert.ToDateTime(grdAmortaC.Rows[i].Cells[1].Text).ToShortDateString(), letravalor));
                celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd17.HorizontalAlignment = Element.ALIGN_LEFT;
                PdfPCell celd18 = new PdfPCell(new Phrase(Convert.ToDecimal(grdAmortaC.Rows[i].Cells[2].Text).ToString("###,##0.00").PadLeft(6, ' '), letravalor));
                celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd18.HorizontalAlignment = Element.ALIGN_RIGHT;
                PdfPCell celd19 = new PdfPCell(new Phrase(Convert.ToDecimal(grdAmortaC.Rows[i].Cells[3].Text).ToString("###,##0.00").PadLeft(9, ' '), letravalor));
                celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd19.HorizontalAlignment = Element.ALIGN_RIGHT;
                PdfPCell celd20 = new PdfPCell(new Phrase(grdAmortaC.Rows[i].Cells[4].Text.PadLeft(8, ' '), letravalor));
                celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd20.HorizontalAlignment = Element.ALIGN_CENTER;
                PdfPCell celd21 = new PdfPCell(new Phrase(Convert.ToDecimal(grdAmortaC.Rows[i].Cells[5].Text).ToString("###,##0.00"), letravalor));
                celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd21.HorizontalAlignment = Element.ALIGN_RIGHT;
                PdfPCell celd22 = new PdfPCell(new Phrase(Convert.ToDecimal(grdAmortaC.Rows[i].Cells[7].Text).ToString("###,##0.00"), letravalor));
                celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd22.HorizontalAlignment = Element.ALIGN_RIGHT;
                PdfPCell celd23 = new PdfPCell(new Phrase(Convert.ToDecimal(grdAmortaC.Rows[i].Cells[8].Text).ToString("###,##0.00"), letravalor));
                celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd23.HorizontalAlignment = Element.ALIGN_RIGHT;
                PdfPCell celd24 = new PdfPCell(new Phrase(Convert.ToDecimal(grdAmortaC.Rows[i].Cells[9].Text).ToString("###,##0.00"), letravalor));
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

            PdfPCell celd29 = new PdfPCell(new Phrase(Convert.ToDecimal(txtVCapital.Text).ToString("###,##0.00").PadLeft(10, ' '), letravalorTot));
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
            OKMessageBox1.ShowMessage("" + ex, "Exception : TABLA CALCULADA");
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

            PdfPTable tCabCal = new PdfPTable(9);
            tCabCal.WidthPercentage = 100;
            tCabCal.TotalWidth = page.Width - 90;
            tCabCal.LockedWidth = true;
            tCabCal.HorizontalAlignment = 0;
            float[] widths = new float[] { .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
            tCabCal.SetWidths(widths);

            PdfPTable tDetCal = new PdfPTable(9);
            tDetCal.WidthPercentage = 100;
            tDetCal.TotalWidth = page.Width - 90;
            tDetCal.LockedWidth = true;
            tDetCal.HorizontalAlignment = 0;
            float[] widthstDetCal = new float[] { .1f, .1f, .1f, .08f, .1f, .1f, .1f, .1f, .1f };
            tDetCal.SetWidths(widthstDetCal);
            tDetCal.SpacingBefore = 1f;

            PdfPTable ttotales = new PdfPTable(9);
            ttotales.WidthPercentage = 100;
            ttotales.TotalWidth = page.Width - 90;
            ttotales.LockedWidth = true;
            ttotales.HorizontalAlignment = 0;
            float[] widthsttotales = new float[] { .1f, .1f, .1f, .09f, .1f, .1f, .1f, .1f, .1f };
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
            PdfPCell celd10 = new PdfPCell(new Phrase("Días", letravalor));
            celd10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd10.HorizontalAlignment = Element.ALIGN_CENTER;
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
            tCabCal.AddCell(celd10);
            tCabCal.AddCell(celd11);
            tCabCal.AddCell(celd12);
            tCabCal.AddCell(celd13);
            tCabCal.AddCell(celd14);
            Doc.Add(tCabCal);


            //********************INICIO DETALLE*****************************

            decimal v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0;
            for (int i = 0; i < grdOriginal.Rows.Count; i++)
            {

                PdfPCell celd16 = new PdfPCell(new Phrase(grdOriginal.Rows[i].Cells[0].Text, letravalor));
                celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd16.HorizontalAlignment = Element.ALIGN_CENTER;
                PdfPCell celd17 = new PdfPCell(new Phrase(Convert.ToDateTime(grdOriginal.Rows[i].Cells[1].Text).ToShortDateString(), letravalor));
                celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd17.HorizontalAlignment = Element.ALIGN_LEFT;
                PdfPCell celd18 = new PdfPCell(new Phrase(Convert.ToDecimal(grdOriginal.Rows[i].Cells[2].Text).ToString("###,##0.00").PadLeft(6, ' '), letravalor));
                celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd18.HorizontalAlignment = Element.ALIGN_RIGHT;
                PdfPCell celd19 = new PdfPCell(new Phrase(Convert.ToDecimal(grdOriginal.Rows[i].Cells[3].Text).ToString("###,##0.00").PadLeft(9, ' '), letravalor));
                celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd19.HorizontalAlignment = Element.ALIGN_RIGHT;
                PdfPCell celd20 = new PdfPCell(new Phrase(grdOriginal.Rows[i].Cells[4].Text.PadLeft(8, ' '), letravalor));
                celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd20.HorizontalAlignment = Element.ALIGN_CENTER;
                PdfPCell celd21 = new PdfPCell(new Phrase(Convert.ToDecimal(grdOriginal.Rows[i].Cells[5].Text).ToString("###,##0.00"), letravalor));
                celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd21.HorizontalAlignment = Element.ALIGN_RIGHT;
                PdfPCell celd22 = new PdfPCell(new Phrase(Convert.ToDecimal(grdOriginal.Rows[i].Cells[6].Text).ToString("###,##0.00"), letravalor));
                celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd22.HorizontalAlignment = Element.ALIGN_RIGHT;
                PdfPCell celd23 = new PdfPCell(new Phrase(Convert.ToDecimal(grdOriginal.Rows[i].Cells[7].Text).ToString("###,##0.00"), letravalor));
                celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd23.HorizontalAlignment = Element.ALIGN_RIGHT;
                PdfPCell celd24 = new PdfPCell(new Phrase(Convert.ToDecimal(grdOriginal.Rows[i].Cells[8].Text).ToString("###,##0.00"), letravalor));
                celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd24.HorizontalAlignment = Element.ALIGN_RIGHT;

                tDetCal.AddCell(celd16);
                tDetCal.AddCell(celd17);
                tDetCal.AddCell(celd18);
                tDetCal.AddCell(celd19);
                tDetCal.AddCell(celd20);
                tDetCal.AddCell(celd21);
                tDetCal.AddCell(celd22);
                tDetCal.AddCell(celd23);
                tDetCal.AddCell(celd24);

                try
                {
                    v1 = v1 + Convert.ToDecimal(grdOriginal.Rows[i].Cells[3].Text);//CAPITAL
                    v2 = v2 + Convert.ToDecimal(grdOriginal.Rows[i].Cells[5].Text);//INTERES
                    v3 = v3 + Convert.ToDecimal(grdOriginal.Rows[i].Cells[6].Text);//PAGO
                    v4 = v4 + Convert.ToDecimal(grdOriginal.Rows[i].Cells[7].Text);//RUBROS
                    v5 = v5 + Convert.ToDecimal(grdOriginal.Rows[i].Cells[8].Text);//TOTAL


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
            ttotales.AddCell(celd30);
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
            OKMessageBox1.ShowMessage("" + ex, "Exception : TABLA ORIGINAL");
        }
    }
    protected void grdAmortaC_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                if (Label2.Text.Length != 0)
                {
                    string sNumCuota = "";

                    for (int i = 0; i < grdAmortaC.Rows.Count; i++)
                        grdAmortaC.Rows[i].BackColor = System.Drawing.Color.White;

                    int rowNum = int.Parse(e.CommandArgument.ToString());

                    cargaPagosCuotas(rowNum);

                    sNumCuota = grdAmortaC.Rows[rowNum].Cells[0].Text;

                    sNumCuota = sNumCuota.Replace("&nbsp;", "");

                    grdAmortaC.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                    if (sNumCuota.Length != 0)
                    {
                        Iframe1.Attributes.Add("src", "PagosCredTabOriCal.aspx?NumCredito=" + Label2.Text + "&sNumCuota=" + sNumCuota);
                        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
                        ModalPopupExtender1.OnCancelScript = "Cancelari()";
                        ModalPopupExtender1.Show();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("La Cuota seleccionada no tiene el Número de Pago...");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("No se ha seleccionado ningun Credito...");
                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR NÚMERO DE PAGO");
            }
        }
    }
    protected void Buttoni_Click(object sender, EventArgs e)
    {
        cmdAmortizaCalculada_ModalPopupExtender.Show();
    }

    protected void btnBuscaSocio_Click(object sender, EventArgs e)
    {
        lnkSocio0_ModalPopupExtender.Show();
    }

    protected void grdAnticipoCapital_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        grdAnticipoCapDetalle.DataSource = null;
        grdAnticipoCapDetalle.DataBind();

        limpiarcampos();
        //tDetallePago.Visible = false;

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];


        if (e.CommandName == "seleccPG")
        {
            for (int i = 0; i < grdAnticipoCapital.Rows.Count; i++)
                grdAnticipoCapital.Rows[i].BackColor = System.Drawing.Color.White;

            int rowNum = int.Parse(e.CommandArgument.ToString());
            txtNumpagAntCap.Text = ((Label)grdAnticipoCapital.Rows[rowNum].FindControl("lblNumeroPagoGRDCUOTAS")).Text;
            cargaPagosCuotasAnticipoCapital(rowNum);

            //txtFechaulPag.Text = ((Label)grdAnticipoCapital.Rows[rowNum].FindControl("lblFechaGRDCUOTAS")).Text;

            grdAnticipoCapital.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

            btnRegPersPago.Visible = true;
            DivPersRealizaAC.Visible = true;
            DataSet dt3 = (new clsAnticipoCredito(objGen)).devuelvePagosCuotasDetAnticipoCapital(objUse.SCodigoEmp, oculto.Text, txtNumpagAntCap.Text, out sError);

            try
            {
                if (dt3.Tables[1].Rows[0]["DEUDOR"].ToString().Equals("S"))
                {
                    chkDeudor.Checked = true;
                    chkCoDeudor.Checked = false;
                    chkGarante.Checked = false;
                    chkConyGarante.Checked = false;
                    chkApoderado.Checked = false;
                }

                if (dt3.Tables[1].Rows[0]["CODEUDOR"].ToString().Equals("S"))
                {
                    chkCoDeudor.Checked = true;
                    chkDeudor.Checked = false;
                    chkGarante.Checked = false;
                    chkConyGarante.Checked = false;
                    chkApoderado.Checked = false;
                }

                if (dt3.Tables[1].Rows[0]["GARANTE"].ToString().Equals("S"))
                {
                    chkGarante.Checked = true;
                    chkDeudor.Checked = false;
                    chkCoDeudor.Checked = false;
                    chkConyGarante.Checked = false;
                    chkApoderado.Checked = false;
                }

                if (dt3.Tables[1].Rows[0]["CONY_GARANTE"].ToString().Equals("S"))
                {
                    chkConyGarante.Checked = true;
                    chkDeudor.Checked = false;
                    chkCoDeudor.Checked = false;
                    chkGarante.Checked = false;
                    chkApoderado.Checked = false;
                }
                if (dt3.Tables[1].Rows[0]["APODERADO"].ToString().Equals("S"))
                {
                    chkApoderado.Checked = true;
                    chkDeudor.Checked = false;
                    chkCoDeudor.Checked = false;
                    chkGarante.Checked = false;
                    chkConyGarante.Checked = false;
                }
            }
            catch { }

        }

        cmdAnticipoCapital_ModalPopupExtender.Show();
    }

    private void limpiarcampos()
    {
        divMensajeAnticipoCapital.Visible = false;
        DivPersRealizaAC.Visible = false;
        btnRegPersPago.Visible = false;
        chkDeudor.Checked = false;
        chkCoDeudor.Checked = false;
        chkGarante.Checked = false;
        chkConyGarante.Checked = false;
        chkApoderado.Checked = false;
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
            //if (grdAnticipoCapDetalle.Rows.Count > 0)
            //{
            //    txt2capi.Text = totalColumna(grdDetalleCuotas, 1);
            //    txt2intere.Text = totalColumna(grdDetalleCuotas, 2);
            //    txt2mora.Text = totalColumna(grdDetalleCuotas, 3);
            //    txt2rubro.Text = totalColumna(grdDetalleCuotas, 4);
            //    txt2total.Text = totalColumna(grdDetalleCuotas, 5);
            //}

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
            + "           Fecha de A.C:  " + Convert.ToDateTime(dt3.Tables[0].Rows[0]["fecinical"].ToString()).ToShortDateString(), letravalor));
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
            //tCabCal.AddCell(celd10);
            tCabCal.AddCell(celd11);
            //tCabCal.AddCell(celd12);
            tCabCal.AddCell(celd13);
            tCabCal.AddCell(celd14);
            Doc.Add(tCabCal);


            //********************INICIO DETALLE*****************************

            decimal v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0;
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

            if (dt3.Tables[1].Rows[0]["deudor"].ToString().Equals("S"))
            {
                PdfPCell celd36 = new PdfPCell(new Phrase("\n\n\n\n" + "______________________________\n\n"
                + "Socio : " + dt3.Tables[1].Rows[0]["nombre_deudor"].ToString() + "\n"
                + "C.I. :     " + dt3.Tables[1].Rows[0]["ci_deudor"].ToString(), letraTabla));
                celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd36.HorizontalAlignment = Element.ALIGN_LEFT;
                celd36.Colspan = 3;
                tpie.AddCell(celd36);
            }

            if (dt3.Tables[1].Rows[0]["codeudor"].ToString().Equals("S"))
            {
                PdfPCell celd36 = new PdfPCell(new Phrase("\n\n\n\n" + "______________________________\n\n"
                + "Codeudor : "
                + dt3.Tables[1].Rows[0]["nombre_codeudor"].ToString() + "\n"
                + "C.I. :      " + dt3.Tables[1].Rows[0]["ci_codeudor"].ToString(), letraTabla));
                celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd36.HorizontalAlignment = Element.ALIGN_LEFT;
                celd36.Colspan = 3;
                tpie.AddCell(celd36);
            }

            if (dt3.Tables[1].Rows[0]["garante"].ToString().Equals("S"))
            {
                PdfPCell celd36 = new PdfPCell(new Phrase("\n\n\n\n" + "______________________________\n\n"
                + "Garante : "
                + dt3.Tables[1].Rows[0]["nombre_garante"].ToString() + "\n"
                + "C.I. :     " + dt3.Tables[1].Rows[0]["ci_garante"].ToString(), letraTabla));
                celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd36.HorizontalAlignment = Element.ALIGN_LEFT;
                celd36.Colspan = 3;
                tpie.AddCell(celd36);
            }

            if (dt3.Tables[1].Rows[0]["cony_garante"].ToString().Equals("S"))
            {
                PdfPCell celd36 = new PdfPCell(new Phrase("\n\n\n\n" + "______________________________\n\n"
                + "Conyuge Garante : "
                + dt3.Tables[1].Rows[0]["nombre_cony_garante"].ToString() + "\n"
                + "C.I. :             " + dt3.Tables[1].Rows[0]["ci_cony_garante"].ToString(), letraTabla));
                celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd36.HorizontalAlignment = Element.ALIGN_LEFT;
                celd36.Colspan = 3;
                tpie.AddCell(celd36);
            }

            if (dt3.Tables[1].Rows[0]["apoderado"].ToString().Equals("S"))
            {
                PdfPCell celd36 = new PdfPCell(new Phrase("\n\n\n\n" + "______________________________\n\n"
                + "Apoderado : " + dt3.Tables[1].Rows[0]["nombre_apoderado"].ToString() + "\n"
                + "C.I. :     " + dt3.Tables[1].Rows[0]["ci_deudor"].ToString() + "\n"
                + "Del Socio : " + dt3.Tables[1].Rows[0]["nombre_deudor"].ToString() + "\n"
                + "C.I. :     " + dt3.Tables[1].Rows[0]["ci_apoderado"].ToString(), letraTabla));
                celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd36.HorizontalAlignment = Element.ALIGN_LEFT;
                celd36.Colspan = 3;
                tpie.AddCell(celd36);
            }

            PdfPCell celd37 = new PdfPCell(new Phrase("\n\n\n\n"
                + "\n Nota: Los Valores Calculados en esta Tabla son Generados hasta la Fecha de Impresión de este Documento", letraTabla));
            celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd37.HorizontalAlignment = Element.ALIGN_LEFT;
            celd37.Colspan = 3;
            tpie.AddCell(celd37);

            PdfPCell celd38 = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomApe, letraTabla));
            celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd38.HorizontalAlignment = Element.ALIGN_LEFT;
            celd38.Colspan = 3;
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

    protected void rblTipoAnticipo_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rblTipoAnticipo.SelectedValue == "N") //APLICA AL NUMERO DE CUTOAS
        {
            AnticipoCuotas.Visible = true;
            txtCuotAntCuota.Text = "0";
        }
        else
        {
            AnticipoCuotas.Visible = false;
            txtCuotAntCuota.Text = "0";
        }
    }

    protected void cmdVistaPreeliminar_Click(object sender, EventArgs e)
    {
        try
        {
            string sPvError;
            if (rblTipoAnticipo.SelectedValue == "N")
            {
                if (txtCuotAntCuota.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Error: Debe ingresar el numero de cuotas que tendra el credito con el Anticipo al Capital");
                    return;
                }
            }
            else
            {
                txtCuotAntCuota.Text = "0";
            }
            if (Label2.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Error: Debe seleccionar un Credito para realizar el Anticipo al Capital");
                return;
            }
            if (txtValor.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Error: Debe ingresar el valor que se va a realizar el Anticipo al Capital");
                return;
            }

            DivVistaPreliminar.Visible = true;

            DataSet dt = (new clsAnticipoCredito((objGeneral)Session["servidor"])).CargaP_TABLAS_ANTICIPO(((objUsario)Session["usuarios"]).SCodigoEmp,
                                  ((objUsario)Session["usuarios"]).SCodigoUser, Label2.Text, txtValor.Text, txtCuotAntCuota.Text, out sPvError, out sError);
            if (sPvError.Length == 0 && sError.Length == 0)
            {
                if (dt.Tables[1].Rows.Count > 0)
                {
                    GrdVistaPreliminar.DataSource = dt.Tables[1];
                    GrdVistaPreliminar.DataBind();
                    DivVistaPreliminar.Visible = true;
                    ModalPopupExtender13.Show();
                }
                else
                {
                    GrdVistaPreliminar.DataSource = null;
                    GrdVistaPreliminar.DataBind();
                    DivVistaPreliminar.Visible = false;
                    OKMessageBox1.ShowMessage("Tabla Preliminar No generada, revise Negociacion");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Error:" + "BD:" + sPvError + " Error :" + sError);
                return;
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Error" + ex);
        }
    }


    protected void txtCuotAntCuota_TextChanged(object sender, EventArgs e)
    {

    }



    protected void btnRegPersPago_Click(object sender, EventArgs e)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            string sPVError = "";

            bool b = (new clsAnticipoCredito(objGen)).GrabarPersRealizaAntCapital(txtNumCrediSelec.Text, objUse.SCodSuc, objUse.SCodigoUser, txtDeudor.Text, txtCoDeudor.Text,
                                                                                  txtGarante.Text, txtConyGarante.Text, txtApoderado.Text, out sPVError, out sError);

            if (b && sPVError.Trim().Length == 0 && sError.Trim().Length == 0)
            {
                divMensajeAnticipoCapital.Visible = true;
                lblMensajeAnticipoCapital.Text = "Información Registrada...";
                cmdAnticipoCapital_ModalPopupExtender.Show();
            }
            else
            {
                divMensajeAnticipoCapital.Visible = true;
                lblMensajeAnticipoCapital.Text = sPVError + " . " + sError;
                cmdAnticipoCapital_ModalPopupExtender.Show();
            }
        }
        catch (Exception ee) { OKMessageBox1.ShowMessage(ee.Message + "." + sError, "Atención"); }
    }

    protected void chkDeudor_CheckedChanged(object sender, EventArgs e)
    {
        if (chkDeudor.Checked)
        {
            chkCoDeudor.Checked = false;
            chkGarante.Checked = false;
            chkConyGarante.Checked = false;
            chkApoderado.Checked = false;

            txtDeudor.Text = "S";
            txtCoDeudor.Text = "N";
            txtGarante.Text = "N";
            txtConyGarante.Text = "N";
            txtApoderado.Text = "N";
        }

        cmdAnticipoCapital_ModalPopupExtender.Show();
    }

    protected void chkCoDeudor_CheckedChanged(object sender, EventArgs e)
    {
        if (chkCoDeudor.Checked)
        {
            chkDeudor.Checked = false;
            chkGarante.Checked = false;
            chkConyGarante.Checked = false;
            chkApoderado.Checked = false;

            txtCoDeudor.Text = "S";
            txtDeudor.Text = "N";
            txtGarante.Text = "N";
            txtConyGarante.Text = "N";
            txtApoderado.Text = "N";
        }
        cmdAnticipoCapital_ModalPopupExtender.Show();
    }

    protected void chkGarante_CheckedChanged(object sender, EventArgs e)
    {
        if (chkGarante.Checked)
        {
            chkDeudor.Checked = false;
            chkCoDeudor.Checked = false;
            chkConyGarante.Checked = false;
            chkApoderado.Checked = false;

            txtGarante.Text = "S";
            txtCoDeudor.Text = "N";
            txtDeudor.Text = "N";
            txtConyGarante.Text = "N";
            txtApoderado.Text = "N";
        }
        cmdAnticipoCapital_ModalPopupExtender.Show();
    }

    protected void chkConyGarante_CheckedChanged(object sender, EventArgs e)
    {
        if (chkConyGarante.Checked)
        {
            chkDeudor.Checked = false;
            chkCoDeudor.Checked = false;
            chkGarante.Checked = false;
            chkApoderado.Checked = false;

            txtConyGarante.Text = "S";
            txtCoDeudor.Text = "N";
            txtDeudor.Text = "N";
            txtGarante.Text = "N";
            txtApoderado.Text = "N";

        }
        cmdAnticipoCapital_ModalPopupExtender.Show();
    }

    protected void chkApoderado_CheckedChanged(object sender, EventArgs e)
    {
        if (chkApoderado.Checked)
        {
            chkDeudor.Checked = false;
            chkCoDeudor.Checked = false;
            chkGarante.Checked = false;
            chkConyGarante.Checked = false;

            txtApoderado.Text = "S";
            txtCoDeudor.Text = "N";
            txtDeudor.Text = "N";
            txtGarante.Text = "N";
            txtConyGarante.Text = "N";
        }
        cmdAnticipoCapital_ModalPopupExtender.Show();
    }
}

