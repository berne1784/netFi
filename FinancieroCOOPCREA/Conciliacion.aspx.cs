using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;
using System.Globalization;
using Neodynamic.SDK.Web;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string PRINTER_COMMANDS = "-PrinterCommands";
    const string CODIGO_OPCION = "Conciliacion";

    protected void Page_Init(object sender, EventArgs e)
    {
        preparaImpresionComandos();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        //ScriptManager1.RegisterPostBackControl(UpdatePanel2);

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            DataSet dt = (new clsMonedas((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, "", "", out sError);
            cmbMoneda.DataValueField = "mon_codigo";
            cmbMoneda.DataTextField = "mon_descripcion";
            cmbMoneda.DataSource = dt.Tables[0];
            cmbMoneda.DataBind();

        }
    }
    protected void lnkCtaI_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes["src"] = "Contabilidad/listadoPlanCuentas.aspx?tipoCuenta=3&codigomoneda=" + cmbMoneda.SelectedValue.ToString() + "&textoretorno=hdI";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkay()";
        ModalPopupExtender1.OnCancelScript = "Cancelar()";
        ModalPopupExtender1.Show();
    }
    protected void LinkButton2_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes["src"] = "listadoConciliacion.aspx?textoretorno=hdI";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkay1()";
        ModalPopupExtender1.OnCancelScript = "Cancelar1()";
        ModalPopupExtender1.Show();
    }
    protected void cmdCTAI_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtCtaInicial.Text.Length == 0)
            {
                lblNomCuentaPlanI.Text = "Cuenta En Blanco";
                return;
            }
            DataSet dt = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                            ((objUsario)Session["usuarios"]).SCodSuc, cmbMoneda.SelectedValue.ToString(), "3",
                                                                                                            txtCtaInicial.Text, "", "C", out sError);
            lblNomCuentaPlanI.Text = dt.Tables[0].Rows[0]["cue_descripcion"].ToString();
        }
        catch
        {
            lblNomCuentaPlanI.Text = "Cuenta No Existe";
        }
    }
    protected void cmdRecupera_Click(object sender, EventArgs e)
    {
        if (txtNumCon.Text.Trim().Length == 0)
        {
            if (txtFechaInicio.Text.Trim().Length == 0 || txtFechaFinal.Text.Trim().Length == 0)
                return;
            txtFechaInicio_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaInicio.Text);
            txtFechaFinal_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaFinal.Text);
            DateTime sFechaI = txtFechaInicio_CalendarExtender.SelectedDate.Value;
            DateTime sFechaF = txtFechaFinal_CalendarExtender.SelectedDate.Value;

            try
            {
                lblMensaje.Text = "";

                DataSet dt = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosEstadoCuenta(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                            ((objUsario)Session["usuarios"]).SCodigoUser, txtCtaInicial.Text, txtCtaInicial.Text, "T", sFechaI.ToString(clsVariables.SFormatoFecha),
                                                            sFechaF.ToString(clsVariables.SFormatoFecha), ((objUsario)Session["usuarios"]).SCodigoPer, "S", out sError);
                lblMensaje.Text = "";
                grdDatos.DataSource = dt.Tables[1];
                grdDatos.DataBind();

                txtSaldoInicial.Text = dt.Tables[0].Rows[0]["saldo_anterior"].ToString();
                CalcularDatos();
            }
            catch (Exception ex)
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS ESTADO CUENTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : CARGAR DATOS ESTADO CUENTA "+ex.Message;

                    return;
                }
                else
                {

                    lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                    return;
                }
            }
        }
        else
        {
            try
            {
                lblMensaje.Text = "";
                string sMensaje;
                DataSet dt = (new clsConciliacion((objGeneral)Session["servidor"])).CargaP_CONSULTA_CONCILIACION(txtNumCon.Text, out sMensaje, out sError);
                lblMensaje.Text = "";
                grdDatos.DataSource = dt.Tables[1];
                grdDatos.DataBind();
                txtFechaInicio_CalendarExtender.SelectedDate = Convert.ToDateTime(dt.Tables[0].Rows[0]["fecha_inicial"].ToString());
                txtFechaFinal_CalendarExtender.SelectedDate = Convert.ToDateTime(dt.Tables[0].Rows[0]["fecha_final"].ToString());
                txtCtaInicial.Text = dt.Tables[0].Rows[0]["cue_codigo"].ToString();
                lblNomCuentaPlanI.Text = dt.Tables[0].Rows[0]["descripcion_cuenta"].ToString();
                txtSaldoInicial.Text = dt.Tables[0].Rows[0]["saldo_inicial"].ToString();

                txtSaldoFinalEstadoCuenta.Text = dt.Tables[0].Rows[0]["saldo_fin_est_cue"].ToString();
                txtTotalCheqMesAntNoCob.Text = dt.Tables[0].Rows[0]["totcheq_mes_ant_no_cob"].ToString();
                txtTotalDepMesAntNoReg.Text = dt.Tables[0].Rows[0]["tot_dep_mes_ant_no_reg"].ToString();

                txtDepReg.Text = dt.Tables[0].Rows[0]["depositos_reg"].ToString();
                txtCheqCob.Text = dt.Tables[0].Rows[0]["cheques_cob"].ToString();
                txtSaldoFinalRegistrado.Text = dt.Tables[0].Rows[0]["saldo_fin_reg"].ToString();

                txtDepNoReg.Text = dt.Tables[0].Rows[0]["depositos_no_reg"].ToString();
                txtCheqNoCob.Text = dt.Tables[0].Rows[0]["cheques_no_cob"].ToString();
                txtValorConciliado.Text = dt.Tables[0].Rows[0]["valor_conciliado"].ToString();
                //CalcularDatos();
            }
            catch (Exception ex)
            {
              //  lblMensaje.Text = sError + "  " + ee.Message;
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA CONCILIACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : CONSULTA CONCILIACION";

                    return;
                }
                else
                {

                    lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                    return;
                }
            }
        }
    }
    void CalcularDatos()
    {
        DataTable dt = new DataTable("cheque");
        dt.Columns.Add("COM_FECHA");
        dt.Columns.Add("com_numero");
        dt.Columns.Add("com_concepto");
        dt.Columns.Add("com_cheque");
        dt.Columns.Add("debito");
        dt.Columns.Add("credito");
        dt.Columns.Add("saldo");
        dt.Columns.Add("com_estado");
        dt.Columns.Add("r");
        for (int i = 0; i < grdDatos.Rows.Count; i++)
        {
            DataRow dw = dt.NewRow();
            dw["COM_FECHA"] = grdDatos.Rows[i].Cells[0].Text;
            dw["com_numero"] = grdDatos.Rows[i].Cells[1].Text;
            dw["com_concepto"] = grdDatos.Rows[i].Cells[2].Text;
            dw["com_cheque"] = grdDatos.Rows[i].Cells[3].Text;
            dw["debito"] = grdDatos.Rows[i].Cells[4].Text;
            dw["credito"] = grdDatos.Rows[i].Cells[5].Text;
            dw["saldo"] = grdDatos.Rows[i].Cells[6].Text;
            dw["com_estado"] = grdDatos.Rows[i].Cells[8].Text;
            CheckBox che = (CheckBox)grdDatos.Rows[i].FindControl("chkR");
            if (che.Checked)
                dw["r"] = "1";
            else
                dw["r"] = "0";

            dt.Rows.Add(dw);
        }

        decimal sNoDp = 0, sNoCheq = 0, sDp = 0, sCheq = 0;
        CultureInfo culture;
        culture = CultureInfo.CreateSpecificCulture("en-US");

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            if (dt.Rows[i]["R"].ToString().Equals("0"))
            {
                try
                {
                    sNoDp += Convert.ToDecimal(dt.Rows[i]["DEBITO"].ToString(), culture);
                }
                catch { }
                try
                {
                    sNoCheq += Convert.ToDecimal(dt.Rows[i]["CREDITO"].ToString(), culture);
                }
                catch { }
            }
            else
            {
                try
                {
                    sDp += Convert.ToDecimal(dt.Rows[i]["DEBITO"].ToString(), culture);
                }
                catch { }
                try
                {
                    sCheq += Convert.ToDecimal(dt.Rows[i]["CREDITO"].ToString(), culture);
                }
                catch { }
            }
        }
        txtDepNoReg.Text = sNoDp.ToString();
        txtCheqNoCob.Text = sNoCheq.ToString();
        txtDepReg.Text = sDp.ToString();
        txtCheqCob.Text = sCheq.ToString();
        txtSaldoFinalRegistrado.Text = dt.Rows[dt.Rows.Count - 1]["saldo"].ToString().Trim();
        decimal result;
        if (!Decimal.TryParse(txtSaldoFinalEstadoCuenta.Text, out result))
            txtSaldoFinalEstadoCuenta.Text = "0";
        if (!Decimal.TryParse(txtTotalCheqMesAntNoCob.Text, out result))
            txtTotalCheqMesAntNoCob.Text = "0";
        if (!Decimal.TryParse(txtTotalDepMesAntNoReg.Text, out result))
            txtTotalDepMesAntNoReg.Text = "0";

        Decimal sConc = (Convert.ToDecimal(txtSaldoFinalEstadoCuenta.Text) - Convert.ToDecimal(txtTotalCheqMesAntNoCob.Text) + Convert.ToDecimal(txtTotalDepMesAntNoReg.Text)) + Convert.ToDecimal(txtDepNoReg.Text) - Convert.ToDecimal(txtCheqNoCob.Text);
        txtValorConciliado.Text = sConc.ToString();
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        CalcularDatos();
    }
    protected void cmdGrabar_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable("cheque");
        dt.Columns.Add("COM_FECHA");
        dt.Columns.Add("com_numero");
        dt.Columns.Add("com_concepto");
        dt.Columns.Add("com_cheque");
        dt.Columns.Add("debito");
        dt.Columns.Add("credito");
        dt.Columns.Add("saldo");
        dt.Columns.Add("com_estado");
        dt.Columns.Add("r");
        for (int i = 0; i < grdDatos.Rows.Count; i++)
        {
            DataRow dw = dt.NewRow();
            dw["COM_FECHA"] = grdDatos.Rows[i].Cells[0].Text;
            dw["com_numero"] = grdDatos.Rows[i].Cells[1].Text;
            dw["com_concepto"] = HttpUtility.HtmlDecode(grdDatos.Rows[i].Cells[2].Text);
            dw["com_cheque"] = grdDatos.Rows[i].Cells[3].Text;
            dw["debito"] = grdDatos.Rows[i].Cells[4].Text;
            dw["credito"] = grdDatos.Rows[i].Cells[5].Text;
            dw["saldo"] = grdDatos.Rows[i].Cells[6].Text;
            dw["com_estado"] = grdDatos.Rows[i].Cells[7].Text;
            CheckBox che = (CheckBox)grdDatos.Rows[i].FindControl("chkR");
            if (che.Checked)
                dw["r"] = "1";
            else
                dw["r"] = "0";

            dt.Rows.Add(dw);
        }
        txtFechaInicio_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaInicio.Text);
        txtFechaFinal_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaFinal.Text);
        DateTime sFechaI = txtFechaInicio_CalendarExtender.SelectedDate.Value;
        DateTime sFechaF = txtFechaFinal_CalendarExtender.SelectedDate.Value;
        string sNumCon, sMensaje, sNumConsiliacion = "";
        //txtNumCon.Text = "";
        if (txtNumCon.Text.Trim().Length == 0)
            sNumConsiliacion = "0";
        else
            sNumConsiliacion = txtNumCon.Text;

        if ((new clsConciliacion((objGeneral)Session["servidor"])).GrabarDatos(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                ((objUsario)Session["usuarios"]).SCodAge, sFechaI.ToString(clsVariables.SFormatoFecha), sFechaF.ToString(clsVariables.SFormatoFecha), txtCtaInicial.Text,
                                                                lblNomCuentaPlanI.Text, txtSaldoInicial.Text, txtSaldoFinalEstadoCuenta.Text, txtTotalCheqMesAntNoCob.Text, txtTotalDepMesAntNoReg.Text, txtDepReg.Text,
                                                                txtCheqCob.Text, txtDepNoReg.Text, txtCheqNoCob.Text, txtSaldoFinalRegistrado.Text, txtValorConciliado.Text, sNumConsiliacion, cmbMoneda.SelectedValue.ToString(), 
                                                                dt, out sNumCon, out sMensaje, out sError))
        {
            if (sMensaje.Trim().Length > 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR DATOS", sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : GRABAR DATOS";

                    return;
                }
                else
                {

                    lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                    return;
                }


            }
           

            else
            {
                lblMensaje.Text = "Se grabo exitosamente";
                txtNumCon.Text = sNumCon;
            }
        }
        else
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : GRABAR DATOS";

                return;
            }
            else
            {

                lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }
    protected void chkR_CheckedChanged(object sender, EventArgs e)
    {
        CalcularDatos();
    }
    private void preparaImpresionNeo()
    {

        if (WebClientPrint.ProcessPrintJob(Request))
        {

            //agregarTexto();

            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);

            //full path of the txt file to be printed



            string sIP = Request.UserHostAddress;
            string txtFilePath = Server.MapPath("~/tmpo/trn_" + sIP + ".txt");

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


    protected void Button4_Click(object sender, EventArgs e)
    {


        DataSet dtDatos = (new clsImpresiones((objGeneral)Session["servidor"])).
                    sacarEmpresaSusursalAgenciaUsuarioPeriodo(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser, out sError);


        DateTime fechaIni = Convert.ToDateTime(txtFechaInicio.Text.ToString());
        DateTime fechaFin = Convert.ToDateTime(txtFechaFinal.Text.ToString());
        

        List<string> L = new List<string>();
        string s;
        string ESC = "0x1B"; //ESC byte in hex notation

        s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
        L.Add(s);
        s = ESC + "!" + "0x16" + "0x08"; //NEGRITA Y DOBLE
        L.Add(s);
        s = ("\t\t\t\t" + dtDatos.Tables[0].Rows[0]["empresa"].ToString());
        L.Add(s);

        s = ESC + "!" + "0x04"; //LETRA CONDENSADA
        L.Add(s);
        s = ("            CONCILIACION BANCARIA #: " + txtNumCon.Text.ToString() + "  DESDE EL " + fechaIni.Day.ToString() + "/" + fechaIni.Month.ToString() + "/" + fechaIni.Year.ToString() + "  HASTA " + fechaFin.Day.ToString() + "/" + fechaFin.Month.ToString() + "/" + fechaFin.Year.ToString());
        L.Add(s);

        s = ("Código : " + txtCtaInicial.Text.ToString() + "                                                  Fecha de Elavoración: " + System.DateTime.Now.ToShortDateString());
        L.Add(s);
        s = ("Cuenta : " + lblNomCuentaPlanI.Text.ToString() + "                                          Saldo Anterior : " + txtSaldoFinalEstadoCuenta.Text.ToString());
        L.Add(s);
        ////            s = ESC + "C"+"0x43"; //HOJA DE 33 LINEAS
        ////            L.Add(s);

        //s = ESC + "!" + "0x04"; //LETRA CONDENSADA
        //L.Add(s);
        s = ("__________________________________________________________________________________________________________________________________");
        L.Add(s);
        s = ("|  FECHA   | # COMPROBANTE |   CONCEPTO                                 | CHEQUE DEPOSITO |   DEBITO   |   CREDITO   |   SALDO   |");
        L.Add(s);
        s = ("__________________________________________________________________________________________________________________________________");
        L.Add(s);

        for (int i = 0; i < grdDatos.Rows.Count; i++)
        {
            s = "|" + grdDatos.Rows[i].Cells[0].Text.Substring(0, 13);
            s += grdDatos.Rows[i].Cells[1].Text.Length > (int)13 ? grdDatos.Rows[i].Cells[1].Text.Substring(0, 13).PadRight(13) : grdDatos.Rows[i].Cells[1].Text.PadRight(13);
            s += "  ";
            s += grdDatos.Rows[i].Cells[2].Text.Length > (int)40 ? HttpUtility.HtmlDecode(grdDatos.Rows[i].Cells[2].Text.Substring(0, 15).PadRight(40)) : HttpUtility.HtmlDecode(grdDatos.Rows[i].Cells[2].Text.PadRight(40));
            s += "  ";
            s += grdDatos.Rows[i].Cells[3].Text.Length > (int)14 ? grdDatos.Rows[i].Cells[3].Text.PadLeft(16) : grdDatos.Rows[i].Cells[3].Text.PadLeft(16);
            s += " ";
            s += grdDatos.Rows[i].Cells[4].Text.PadLeft(12);
            s += " ";
            s += grdDatos.Rows[i].Cells[5].Text.PadLeft(12);
            s += " ";
            s += grdDatos.Rows[i].Cells[6].Text.PadLeft(12);
            s += "  ";
            L.Add(s);
        }
        s += "  ";
        L.Add(s);
        s = "                                                                                        Depositos Reg.    :   " + txtDepReg.Text.ToString().PadLeft(12) ;
        L.Add(s);
        s = "                                                                                        Cheques Reg.      :   " + txtCheqCob.Text.ToString().PadLeft(12);
        L.Add(s);
        s = "_______________________________________                                                 Saldo Final Reg.  :   " + txtSaldoFinalRegistrado.Text.ToString().PadLeft(12);
        L.Add(s);
        s = "Elavorado por: María de Lourdes Vasquez                                                 Depositos NR.     :   " + txtDepNoReg.Text.ToString().PadLeft(12);
        L.Add(s);
        s = "                                                                                        Cheques NR.       :   " + txtCheqNoCob.Text.ToString().PadLeft(12);
        L.Add(s);
        s = "                                                                                        Valor Consolidado. :  " + txtValorConciliado.Text.ToString().PadLeft(12);
        L.Add(s);
        s = " ";
        L.Add(s);
        s = " ";
        L.Add(s);
        s = "_______________________________________ ";
        L.Add(s);
        s = "Aprovado por: Econ. Pedro Jarrin ";
        L.Add(s);


        if (Convert.ToDecimal(txtCheqNoCob.Text) > 0)
            s = "0x0C"; //AVANCE DE PAGINA
            L.Add(s);
            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);

            s = ESC + "!" + "0x16" + "0x08"; //NEGRITA Y DOBLE
            L.Add(s);
            s = ("\t\t\t" + dtDatos.Tables[0].Rows[0]["empresa"].ToString());
            L.Add(s);

            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);
            s = ("----CHEQUES NO COBRADOS----   CONCILIACION BANCARIA #: " + txtNumCon.Text.ToString() + "  DESDE EL " + fechaIni.Day.ToString() + "/" + fechaIni.Month.ToString() + "/" + fechaIni.Year.ToString() + "  HASTA " + fechaFin.Day.ToString() + "/" + fechaFin.Month.ToString() + "/" + fechaFin.Year.ToString());
            L.Add(s);

            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);
            s = ("___________________________________________________________________________________________________________________________________");
            L.Add(s);
            s = ("|  FECHA   | # COMPROBANTE |   CONCEPTO                                 | CHEQUE DEPOS.|     VALOR     |       BENEFICIARIO       |");
            L.Add(s);
            s = ("___________________________________________________________________________________________________________________________________");
            L.Add(s);


        {
            DataSet dt = (new clsConciliacion((objGeneral)Session["servidor"])).CargaP_CHEQUES_NO_REG_CONCI(txtNumCon.Text, out sError);
            decimal sTotal = 0;
            for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
            {
                DateTime sFecha = Convert.ToDateTime(dt.Tables[0].Rows[i]["com_fecha"].ToString());

                s = "|" + sFecha.Day.ToString("00") + "/" + sFecha.Month.ToString() + "/" + sFecha.Year.ToString().PadLeft(3);
                s += "  ";
                s += dt.Tables[0].Rows[i]["com_numero"].ToString().Length > (int)14 ? dt.Tables[0].Rows[i]["com_numero"].ToString().Substring(0, 14).PadLeft(14) : dt.Tables[0].Rows[i]["com_numero"].ToString().PadLeft(14);
                s += "   ";
                s += dt.Tables[0].Rows[i]["com_concepto"].ToString().Length > (int)40 ? HttpUtility.HtmlDecode(dt.Tables[0].Rows[i]["com_concepto"].ToString().Substring(0, 40).PadRight(40)) : HttpUtility.HtmlDecode(dt.Tables[0].Rows[i]["com_concepto"].ToString().PadRight(40));
                s += "  ";
                s += dt.Tables[0].Rows[i]["che_dep"].ToString().Length > (int)15 ? dt.Tables[0].Rows[i]["che_dep"].ToString().Substring(0, 15).PadLeft(15) : dt.Tables[0].Rows[i]["che_dep"].ToString().PadLeft(15);
                s += " ";
                s += dt.Tables[0].Rows[i]["valor"].ToString().PadLeft(16);
                sTotal += Convert.ToDecimal(dt.Tables[0].Rows[i]["valor"].ToString());
                s += "   ";
                s += dt.Tables[0].Rows[i]["com_beneficiario"].ToString().Length > (int)26 ? HttpUtility.HtmlDecode(dt.Tables[0].Rows[i]["com_beneficiario"].ToString().Substring(0, 20).PadRight(20)) : HttpUtility.HtmlDecode(dt.Tables[0].Rows[i]["com_beneficiario"].ToString().PadRight(26));
                s += "|";
                L.Add(s);
            }
            s = ESC + "!" + "0x04" + "0x08"; //LETRA CONDENSADA
            L.Add(s);
            s += " ";
            L.Add(s);
            s = ("                                                                                             ▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀");
            L.Add(s);
            s = " Total de Cheques no Cobrados Meses Anteriores " + txtTotalCheqMesAntNoCob.Text + "                        TOTAL:              " + sTotal;
            L.Add(s);
            s = ("                                                                                             ▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀");
            L.Add(s);

            s = "0x0C"; //para expulsar la hoja.
            L.Add(s);
        }



        agregarTexto(L);
    }
    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
    }

    protected void txtSaldoFinalRegistrado_TextChanged(object sender, EventArgs e)
    {

    }
}