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
using System.IO;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    /// <summary>
    /// </summary>
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "C8_F_CAJ06_GDB";
    protected void Page_Load(object sender, EventArgs e)
    {

        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        preparaImpresionNeo();

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            DPFecha.CalendarDate = System.DateTime.Now;

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dti = (new clsInformacion(objGen)).CargarMonedaTipo(objUse.SCodigoEmp, out sError);
            cmbMoneda.DataSource = dti.Tables[0];
            cmbMoneda.DataTextField = "descripcion_moneda";
            cmbMoneda.DataValueField = "CODIGO_MONEDA";
            cmbMoneda.DataBind();
            cmbMoneda_TextChanged(null, null);

            //NUEVO
            string ss = new clsInformacion(objGen).ValidaAperturaCaja_OT(
                    objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, txtMoneda0.Text, objUse.SCodigoUser, out sError);

            if (ss.Length > 0)
            {
                OKMessageBox1.ShowMessage("Debe aperturar caja para realizar esta operación.", "Atención");
                cmdReimprime.Enabled = false;
                cmdGrabar.Enabled = false;
                LinkButton1.Enabled = false;
            }
            else
            {
                CargarBilletes();
                cargaBancos();
            }

            txtEfectivo.Attributes.Add("readonly", "readonly");
            txtTotalCheques.Attributes.Add("readonly", "readonly");
            txtTotal.Attributes.Add("readonly", "readonly");
            txtTotalEfectivoT.Attributes.Add("readonly", "readonly");

            txtEfectivo.Attributes.Add("style", "TEXT-ALIGN: right");
            txtTotalCheques.Attributes.Add("style", "TEXT-ALIGN: right");
            txtTotal.Attributes.Add("style", "TEXT-ALIGN: right");
            txtTotalEfectivoT.Attributes.Add("style", "TEXT-ALIGN: right");

            cmdReimprime.Visible = false;

            chkImpD.Checked = true;
        }
    }


    protected void cmbMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            txtMoneda0.Text = cmbMoneda.SelectedValue.ToString();
            lblMenMoneda.Text = "";
            //if (!e.Equals(null))
            cargaCheques();
            cargaBancos();
        }
        catch
        {
            lblMenMoneda.Text = "No Existe la Moneda";
            //txtMoneda0.Focus();
        }
    }

    protected void txtMoneda0_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbMoneda.SelectedValue = txtMoneda0.Text;
            lblMenMoneda.Text = "";
            cargaCheques();
            cargaBancos();
        }
        catch
        {
            lblMenMoneda.Text = "No Existe la Moneda";
            //txtMoneda0.Focus();
        }
    }

    private void cargaCheques()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt1 = (new clsInformacion(objGen)).seleccionaChequesGuia(objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, txtMoneda0.Text,
                objUse.SCodigoUser, System.DateTime.Now.ToString().Substring(0, 10), out sError);
            grdCheques.DataSource = dt1.Tables[0];
            grdCheques.DataBind();
            if (grdCheques.Rows.Count > 0)
            {
                lblMensaje.Text = "";
                vegrill.Visible = true;
            }
            else
            {
                lblMensaje.Text = "Atención: No se han encontrado cheques para realizar estas operaciones.";
                vegrill.Visible = false;
            }
        }
        catch
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONAR CHEQUES GUIA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONAR CHEQUES GUIA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    private void cargaBancos()
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet dt1 = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosCuentasBancos(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);

        ddlBanco.DataTextField = "descripcion";
        ddlBanco.DataValueField = "cue_codigo";
        ddlBanco.DataSource = dt1.Tables[0];
        ddlBanco.DataBind();
        ViewState["bancos"] = dt1.Tables[0];
        ddlBanco.SelectedIndex = 0;
        ddlBanco_SelectedIndexChanged(null, null);
    }

    protected void ddlBanco_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DataTable dt1 = ((DataTable)ViewState["bancos"]);
            txtBanco1.Text = dt1.Rows[ddlBanco.SelectedIndex]["BAN_CODIGO"].ToString();
            txtCuentaBanco.Text = dt1.Rows[ddlBanco.SelectedIndex]["CUE_CODIGO"].ToString();

            cargaCheques();
        }
        catch
        {
            OKMessageBox1.ShowMessage("No hay Bancos registrados en la Base de Datos para esta operación");
            txtBanco1.Text = "No hay bancos";
        }
    }

    protected void txtBanco1_TextChanged(object sender, EventArgs e)
    {
        try
        {
            txtCuentaBanco.Text = ddlBanco.SelectedValue;
        }
        catch
        {
            txtBanco1.Text = "";
            txtCuentaBanco.Text = "No Existe el Banco";
        }
    }

    public void CargarBilletes()
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet dt1 = (new clsInformacion(objGen)).CargarDatosEfectivoAP(objUse.SCodigoEmp, txtMoneda0.Text, out sError);
        grdBilletes.DataSource = dt1.Tables[0];
        grdBilletes.Visible = true;
        grdBilletes.DataBind();
    }

    protected void dpAhora_DateChanged(object sender, DatePickerControl.DateChangedEventArgs e)
    {//al grabar agarrar fecha actual
        //DPFecha.CalendarDate = System.DateTime.Now;       
    }

    protected void cmdGrabar_Click(object sender, EventArgs e)
    {//buena grabada!!
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            
            if (txtTotal.Text.Trim().Equals("0") || txtTotal.Text.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("Debe seleccionar un valor para grabar.", "Atención");
                return;
            }
            else
            {

                DataSet dt1 = (new clsInformacion(objGen)).seleccionaChequesGuia(objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, txtMoneda0.Text,
                    objUse.SCodigoUser, System.DateTime.Now.ToString().Substring(0, 10), out sError);
                DataTable tcheque = dt1.Tables[0];

                DataTable tdinero = new DataTable();
                if (txtEfectivo.Text.Trim().Length == 0 || txtEfectivo.Text == "0")
                {
                    txtEfectivo.Text = "0";
                }
                else
                {
                    //Define the Columns
                    tdinero.Columns.Add(new DataColumn("codigo", typeof(string)));
                    tdinero.Columns.Add(new DataColumn("cantidad", typeof(string)));
                    for (int i = 0; i < grdBilletes.Rows.Count; i++)
                    {
                        string sCodigo = ((TextBox)grdBilletes.Rows[i].FindControl("txtCodigo")).Text;
                        string sCantidad = ((TextBox)grdBilletes.Rows[i].FindControl("txtCantidad")).Text;
                        if (sCantidad.Trim().Length != 0)
                            tdinero.Rows.Add(sCodigo, sCantidad);
                    }
                }

                List<int> sele = new List<int>();
                for (int i = 0; i < grdCheques.Rows.Count; i++)
                {
                    CheckBox che = (CheckBox)grdCheques.Rows[i].Cells[7].FindControl("ChkCheque");
                    if (che.Checked)
                        sele.Add(1);
                    else
                        sele.Add(0);
                }
                string numTrax, seq, sverror;

                r2d2 r = new r2d2();

                Boolean b = (new clsTransaccion(objGen)).grabaGuiasDeposito(objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, txtMoneda0.Text, DPFecha.CalendarDateString, txtEfectivo.Text,
                                                                            txtTotalCheques.Text, txtCuentaBanco.Text, objUse.SCodigoUser, objUse.SNombreMaquina, tcheque, tdinero, sele, out numTrax, out seq, out sverror, out sError);

                if (b)
                {
                    if (sverror.Trim().Length == 0 && sError.Trim().Length == 0)
                    {

                        txtDeposito.Text = numTrax;
                        SINOMessageBox1.ShowMessage("Operación Exitosa, ¿Desea Imprimir?");
                        cmdGrabar.Enabled = false;
                        cmdReimprime.Visible = true;
                        cmdReimprime.Text = "Imprimir";
                        lblMensa.Text = "Operación Exitosa";
                    }
                    else
                        OKMessageBox1.ShowMessage(sverror, sError);
                }
                else
                {
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR TRANASACCION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR TRANSACCION");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                    lblMensa.Text = "Error.";
                }
            }
        }
        catch(Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR GUIAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR GUIAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void limpia()
    {
        grdCheques.DataSource = null;
        grdCheques.DataBind();
        cargaCheques();
        txtEfectivo.Text = "0.00";
        txtTotalCheques.Text = "0.00";
        txtTotal.Text = "0.00";
        txtTotalEfectivoT.Text = "0.00";
        CargarBilletes();
        cargaBancos();
    }

    protected void ChkCheque_CheckedChanged(object sender, EventArgs e)
    {
        decimal toto = 0;
        for (int i = 0; i < grdCheques.Rows.Count; i++)
        {
            CheckBox che = (CheckBox)grdCheques.Rows[i].Cells[7].FindControl("ChkCheque");
            if (che.Checked)
            {
                decimal n = Convert.ToDecimal(grdCheques.Rows[i].Cells[4].Text);
                toto = toto + n;
            }
        }
        r2d2 r = new r2d2();
        txtTotalCheques.Text = r.solo(toto.ToString(), ".");
        suma();

    }

    private void suma()
    {
        try
        {
            r2d2 r = new r2d2();
            txtTotal.Text = r.solo((Convert.ToDecimal(txtTotalCheques.Text) + Convert.ToDecimal(txtEfectivo.Text)).ToString(), ".");
        }
        catch
        {
            txtTotal.Text = "0.00";
        }
    }

    protected void cmdReimprime_Click(object sender, EventArgs e)
    {
        imprimelo();
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {//LOGICA DE IMPRESIÓN AQUÍ
        imprimelo();

    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        //DESEA EFECTUAR OTRA OPERACIÓN?
        limpia();
    }

    #region impresiones

    private void preparaImpresionNeo()
    {

        if (WebClientPrint.ProcessPrintJob(Request))
        {

            //agregarTexto();

            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);

            //full path of the txt file to be printed



            string sIP = Request["id"]; //  Request.UserHostAddress;
            string txtFilePath = @"c:\tmpo\GuiDep_" + sIP + ".txt";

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

    private void agregarTexto(List<string> L, bool q)
    {
        r2d2 r = new r2d2();

        string sIP = Guid.NewGuid().ToString();// Request.UserHostAddress;
        string fic = @"c:\tmpo\GuiDep_" + sIP + ".txt";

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

        if (q)
        {
            //ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);
              ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val() + '&id=" + sIP + "');</script>", false);
        }
        else
        {
            try
            {
                Response.ContentType = "text/plain";
                
                FileInfo file = new FileInfo(fic); // full file path on disk
                Response.ClearContent(); // neded to clear previous (if any) written content
                Response.AddHeader("Content-Disposition",
                    "attachment; filename=" + file.Name);
                Response.AddHeader("Content-Length", file.Length.ToString());

                Response.TransmitFile(file.FullName);
                Response.End();

            }
            catch { }
        }
    }

    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
    }

    private void imprimelo()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            string s;
            List<string> L = new List<string>();

            clsTexto t = new clsTexto();

            s = @"" + chr(27) + @"" + "c0" + @"" + chr(4);
            L.Add(s);
            s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);
            L.Add(s);

            s = ("           " + objUse.SNomEmp);
            L.Add(s);

            s = ("           GUIA DE DEPOSITOS EN BANCOS");
            L.Add(s);

            s = ("           REIMPRESION DE GUIA DE DEPOSITOS");
            L.Add(s);

            s = ("         Oficina: " + objUse.SNomAge + " - " + objUse.SNomSuc);
            L.Add(s);

            s = "          Depositado en: " + ddlBanco.SelectedItem.Text;
            L.Add(s);

            s = "          Comprobante#: " + txtDeposito.Text + "  Fecha: " + DPFecha.CalendarDateString;
            L.Add(s);

            s = "------------------------------------------------------------------";
            L.Add(s);

            s = "     " + t.igualaDer("Ord.", 6) + t.igualaDer("Banco", 16) + t.igualaDer("#Cuenta", 14) + t.igualaDer("# Cheque", 20) + "Valor";
            L.Add(s);

            s = "------------------------------------------------------------------";
            L.Add(s);

            for (int i = 0; i < grdCheques.Rows.Count; i++)
            {
                CheckBox che = (CheckBox)grdCheques.Rows[i].Cells[7].FindControl("ChkCheque");
                if (che.Checked)
                {
                    s = "     " + t.igualaDer(grdCheques.Rows[i].Cells[0].Text, 6) + t.igualaDer(grdCheques.Rows[i].Cells[1].Text, 16) + t.igualaDer(grdCheques.Rows[i].Cells[2].Text, 14) + t.igualaDer(grdCheques.Rows[i].Cells[3].Text, 20) + grdCheques.Rows[i].Cells[4].Text;
                    L.Add(s);
                }
            }

            s = "------------------------------------------------------------------";
            L.Add(s);

            s = "        Valor en Cheque(s) : " + txtTotalCheques.Text;
            L.Add(s);

            s = "        Valor en Efectivo  : " + txtEfectivo.Text;
            L.Add(s);

            s = "        Total del Deposito : " + txtTotal.Text;
            L.Add(s);

            s = "";
            L.Add(s);

            s = "                             Cajero(a)";
            L.Add(s);

            s = "                        " + objUse.SUser;
            L.Add(s);

            s = @"" + chr(27) + @"" + chr(64);
            L.Add(s);
            s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
            L.Add(s);

            agregarTexto(L, chkImpD.Checked);

            limpia();

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : IMPRIMIR GUIAS");
            return;
        }
    }
    
    #endregion

    protected void txtCuentaBanco_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ddlBanco.SelectedValue = txtCuentaBanco.Text;
        }
        catch { }
    }
    void Buscar()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = (new clsInformacion(objGen)).p_busqueda_guia_deposito(objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, txtMoneda0.Text, objUse.SCodigoUser, DPFecha.CalendarDateString, txtDeposito.Text,
                out sError);

            if (ds.Tables[0].Rows.Count != 0)
            {
                txtCodDep.Text = ds.Tables[0].Rows[0]["COMPROBANTE"].ToString();
                DPFecha.CalendarDate = Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_HORA"].ToString());
                txtEfectivo.Text = ds.Tables[0].Rows[0]["TOTAL_EFECTIVO"].ToString();
                txtTotalCheques.Text = ds.Tables[0].Rows[0]["TOTAL_CHEQUE"].ToString();
                txtTotal.Text = ds.Tables[0].Rows[0]["TOTAL"].ToString();
                cmdReimprime.Visible = true;
                cmdReimprime.Text = "Imprimir";
                cmdGrabar.Visible = false;

                ddlBanco.SelectedValue = ds.Tables[0].Rows[0]["cue_codigo"].ToString();
                ddlBanco_SelectedIndexChanged(null, null);

                ddlBanco.Enabled = false;
                if (ds.Tables[1].Rows.Count != 0)
                {
                    grdCheques.DataSource = ds.Tables[1];
                    grdCheques.DataBind();
                    if (grdCheques.Rows.Count > 0)
                    {
                        lblMensaje.Text = "";
                        vegrill.Visible = true;
                        for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                        {
                            ((CheckBox)grdCheques.Rows[i].FindControl("ChkCheque")).Checked = true;
                            ((CheckBox)grdCheques.Rows[i].FindControl("ChkCheque")).Enabled = false;

                        }
                    }
                    else
                    {
                        lblMensaje.Text = "Atención: No se han encontrado cheques.";
                        vegrill.Visible = false;
                    }
                }
            }
            else
            {
                lblMensa.Text = "No hay Datos";
            }
        }
        catch (Exception ex)
        { 
       
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSQUEDA GUIA DEPOSITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensa.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : BUSQUEDA GUIA DEPOSITO";

                return;
            }
            else
            {

                lblMensa.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }


        }


    }
    
    protected void txtDeposito_TextChanged(object sender, EventArgs e)
    {
        Buscar();
    }
    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        Buscar();
    }
    protected void btnLimpiar_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/GUIASDEPOSITOBANCO.aspx");
    }
}