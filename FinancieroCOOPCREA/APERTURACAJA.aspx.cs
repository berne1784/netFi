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
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "C1_F_CAJ01_APERTURA";


    protected void Page_Load(object sender, EventArgs e)
    {
        preparaImpresionNeo();


        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            txtFecha.Text = System.DateTime.Now.ToString("dd/MM/yyyy H:mm:ss");

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dti=(new clsInformacion(objGen)).CargarMonedaTipo(objUse.SCodigoEmp, out sError);
            cmbMoneda.DataSource = dti.Tables[0];
            cmbMoneda.DataTextField = "descripcion_moneda";
            cmbMoneda.DataValueField = "CODIGO_MONEDA";
            cmbMoneda.DataBind();
            cmbMoneda_TextChanged(null, null);

            string vError = (new clsInformacion(objGen)).validaAperturaCajaAP(objUse.SCodigoUser, objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, txtMoneda0.Text, out sError);
            if (vError.Trim().Length == 0 && sError.Trim().Length == 0)
            {
                CargarBilletes();
                CargarChequesDesglose();
            }
            else
            {
                if (vError.Trim().Length != 0)
                {
                    SINOMessageBox2.ShowMessage(vError + ", ¿Desea ir a Cierre de Caja?");
                    //OKMessageBox1.ShowMessage(vError);
                    lblmensaje.Text = vError;
                }
                if (sError.Trim().Length != 0)
                {
                    
                    lblmensaje.Text = sError;
                    OKMessageBox1.ShowMessage(sError);
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA APERTURA CAJA", "" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA APERTURA CAJA");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }

                }
                cmdAceptar.Enabled = false;
               
            }
            //cmdImprime.Attributes.Add("style", "Display:none;");
            //txtNumAper.Attributes.Add("style", "Display:none;");
            Button1.Attributes.Add("style", "Display:none;");
            cmdReimprimir.Attributes.Add("style", "Display:none;");
            txtNumAper.Attributes.Add("readonly", "readonly");

            txtFecha.Attributes.Add("style", "TEXT-ALIGN: right");
            txtNumAper.Attributes.Add("style", "TEXT-ALIGN: right");            
            txtEfectivo.Attributes.Add("style", "TEXT-ALIGN: right");
            txtCheques.Attributes.Add("style", "TEXT-ALIGN: right");
            txtTotal.Attributes.Add("style", "TEXT-ALIGN: right");

            txtTotalEfectivoT.Attributes.Add("readonly", "readonly");
            txtTotal.Attributes.Add("readonly", "readonly");
            txtTotalCheques.Attributes.Add("readonly", "readonly");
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
            string txtFilePath = @"c:\tmpo\ApCaj_" + sIP + ".txt";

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
        string fic = @"c:\tmpo\ApCaj_" + sIP + ".txt";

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


    private void CargarChequesDesglose() 
    {//
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        Session.Add("servidor", objGen);
        DataSet dt = (new clsInformacion(objGen)).CargarDatosChequesDesglose(objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, out sError);
        grdChequesD.DataSource = dt.Tables[0];
       
        ViewState["CurrentTable"] = dt;
        grdChequesD.DataBind();

        if (dt.Tables[0].Rows.Count == 0)
        {
            lblmensaCheques.Text = "Atención: no hay cheques registrados para esta apertura";
            LinkButton2.Enabled = false;
        }
    }

    private void recarga()
    {
        CargarBilletes();
        CargarChequesDesglose();
    }
    
    protected void cmbMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            txtMoneda0.Text = cmbMoneda.SelectedValue.ToString();           
            lblMenMoneda.Text = "";            
        }
        catch
        {
            lblMenMoneda.Text = "No Existe la Moneda";
            txtMoneda0.Focus();            
        }
        
    }

    protected void txtMoneda0_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbMoneda.SelectedValue = txtMoneda0.Text;            
            lblMenMoneda.Text = "";            
        }
        catch
        {
            lblMenMoneda.Text = "No Existe la Moneda";
            txtMoneda0.Focus();            
        }
    }

    protected void btnOkay_Click(object sender, EventArgs e)
    {
        ClientScript.RegisterStartupScript(this.GetType(), "onload", "onSuccess();", true);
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

    

    [System.Web.Services.WebMethodAttribute(), System.Web.Script.Services.ScriptMethodAttribute()]
    public static string GetDynamicContent(string contextKey)
    {
        return default(string);
    }

  

    
    protected void txtTotal_TextChanged(object sender, EventArgs e)
    {
        if (txtTotal.Text != "0.00")
        {
            cmdAceptar.Enabled = true;
        }
    }


    private DataTable revierte()
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        Session.Add("servidor", objGen);
        DataSet dtp = (new clsInformacion(objGen)).CargarDatosChequesDesglose(objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, out sError);
        DataTable dtx1 = dtp.Tables[0];
        DataTable dtx2 = new DataTable();

        dtx2 = dtx1.Clone();

        DataTable dt = new DataTable();        

        // add the columns to the datatable            
        if (grdChequesD.HeaderRow != null)
        {
            for (int i = 0; i < grdChequesD.HeaderRow.Cells.Count; i++)
            {
                dt.Columns.Add(grdChequesD.HeaderRow.Cells[i].Text);
            }
        }
        int j = 0;
        //  add each of the data rows to the table
        foreach (GridViewRow row in grdChequesD.Rows)
        {
            DataRow dr;
            dr = dt.NewRow();

            CheckBox che = (CheckBox)grdChequesD.Rows[j].FindControl("ChkCheque");
            if (che.Checked)
            {
                for (int i = 0; i < row.Cells.Count; i++)
                {
                    dr[i] = row.Cells[i].Text.Replace("&nbsp;", "");
                }
                dtx2.ImportRow(dtx1.Rows[j]);               
                dt.Rows.Add(dr);
            }
            j++;
        }

        //  add the footer row to the table
        //if (GridView1.FooterRow != null)
        //{
        //    DataRow dr;
        //    dr = dt.NewRow();
        //    CheckBox che = (CheckBox)GridView1.Rows[j].Cells[6].FindControl("ChkCheque");
        //    if (che.Checked)
        //    {
        //        for (int i = 0; i < GridView1.FooterRow.Cells.Count; i++)
        //        {
        //            dr[i] = GridView1.FooterRow.Cells[i].Text.Replace("&nbsp;", "");
        //        }
        //        dt.Rows.Add(dr);
        //    }
        //}
        return dtx2;
    }


    protected void cmdAceptar_Click(object sender, EventArgs e)
    {//graba apertura y regresa a ventana de menu (?)

        string sPVError;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        txtEfectivo.Text = txtTotalEfectivoT.Text;
        txtCheques.Text = txtTotalCheques.Text;
       
        DataTable dtB = new DataTable();
        DataTable dtC = new DataTable();
        if (txtEfectivo.Text.Trim().Length == 0)
        {
            txtEfectivo.Text = "0";
        }
        else
        {
            //Define the Columns
            dtB.Columns.Add(new DataColumn("codigo", typeof(string)));
            dtB.Columns.Add(new DataColumn("cantidad", typeof(string)));
            for (int i = 0; i < grdBilletes.Rows.Count; i++)
            {
                string sCodigo = ((TextBox)grdBilletes.Rows[i].FindControl("txtCodigo")).Text;
                string sCantidad = ((TextBox)grdBilletes.Rows[i].FindControl("txtCantidad")).Text;
                if (sCantidad.Trim().Length != 0)
                    dtB.Rows.Add(sCodigo, sCantidad);
            }
        }

        if (txtCheques.Text.Trim().Length == 0)
            txtCheques.Text = "0";
        else
        {                        
            dtC = revierte();
        }

        string sSecuMov;

        if ((new clsTransaccion(objGen)).GrabarApertura(objUse.SCodigoEmp, txtMoneda0.Text, objUse.SCodSuc, objUse.SCodAge,
            txtEfectivo.Text, txtCheques.Text, txtFecha.Text, objUse.SNombreMaquina, objUse.SCodigoUser, dtB, dtC, out sSecuMov, out sPVError, out sError))
        {
            if (sPVError.Length != 0)
            {
                lblmensaje.Text = sPVError;
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GRABAR APERTURA", "" + sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR APERTURA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            else
            {
                txtNumAper.Text = sSecuMov;
                preparaImpresion();
                lblmensaje.Text = "Apertura Aceptada, Gracias";                
                SINOMessageBox1.ShowMessage("La apertura se ha realizado correctamente, ¿Desea imprimir?");
                grdChequesD.DataSource = null;
                grdChequesD.DataBind();
                CargarChequesDesglose();
                txtTotal.Enabled = false;
                txtEfectivo.Enabled = false;
                txtCheques.Enabled = false;
                cmbMoneda.Enabled = false;
                txtMoneda0.Enabled = false;
                cmdAceptar.Enabled = false;
            }
        }
        else
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR APERTURA", "" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR APERTURA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }      
       
    }
    
    
    protected void ChkCheque_CheckedChanged(object sender, EventArgs e)
    {//vamos a leer el grid, si las filas estan checked, entonces suma valores   
        if (ViewState["CurrentTable"] != null)
        {
            float toto = 0;
            for (int i = 0; i < grdChequesD.Rows.Count; i++)
            {
                CheckBox che = (CheckBox)grdChequesD.Rows[i].FindControl("ChkCheque");
                if (che.Checked)
                {
                    float n = float.Parse(grdChequesD.Rows[i].Cells[5].Text);
                    toto = toto + n;
                }
            }

            r2d2 r = new r2d2();

            txtTotalCheques.Text = r.solo(toto.ToString(), ".");
        }
    }

    private void preparaImpresion()
    {
        //objUsario objUse = (objUsario)Session["usuarios"];

        ////cmdImprime.Attributes.Remove("style");
        //ReportParameterCollection reportpa = new ReportParameterCollection();
        //reportpa.Add(new ReportParameter("rp01", objUse.SNomApe));
        //reportpa.Add(new ReportParameter("rp02", txtFecha.Text));
        //reportpa.Add(new ReportParameter("rp03", objUse.SNomAge));
        //reportpa.Add(new ReportParameter("rp04", cmbMoneda.SelectedItem.Text));
        //reportpa.Add(new ReportParameter("rp05", "0"));
        //reportpa.Add(new ReportParameter("rp06", txtTotal.Text));
        //ReportViewer1.LocalReport.SetParameters(reportpa);

        //dsCertficados ds = new dsCertficados();
        //DataTable dt = ds.Tables[1];
        //dt.Rows.Clear();
        //for (int i = 0; i < grdChequesD.Rows.Count; i++)
        //{
        //    CheckBox chk = (CheckBox)grdChequesD.Rows[i].Cells[6].FindControl("ChkCheque");
        //    if (chk.Checked)
        //    {
        //        DataRow fila = dt.NewRow();
        //        fila["Efec"] = grdChequesD.Rows[i].Cells[0].Text;
        //        fila["Dias"] = grdChequesD.Rows[i].Cells[1].Text;
        //        fila["Bco"] = grdChequesD.Rows[i].Cells[2].Text;
        //        fila["Nombre_del_Banco"] = grdChequesD.Rows[i].Cells[3].Text;
        //        fila["Nro_Cheque"] = grdChequesD.Rows[i].Cells[4].Text;
        //        fila["Nro_Cuenta"] = grdChequesD.Rows[i].Cells[5].Text;
        //        fila["Valor"] = grdChequesD.Rows[i].Cells[6].Text;

        //        dt.Rows.Add(fila);
        //    }
        //}
        //ReportDataSource rp = new ReportDataSource("DataSet1", dt);
        ////ReportViewer1.LocalReport.DataSources.Clear();
        //ReportViewer1.LocalReport.DataSources.Add(rp);

        //DataTable dt1 = ds.Tables[2];
        //dt1.Rows.Clear();
        //for (int i = 0; i < grdBilletes.Rows.Count; i++)
        //{
        //    TextBox txtb = (TextBox)grdBilletes.Rows[i].Cells[3].FindControl("txtCantidad");
        //    if (txtb.Text.Trim().Length != 0)
        //    {
        //        DataRow fila = dt1.NewRow();
        //        TextBox tx1 = (TextBox)grdBilletes.Rows[i].Cells[0].FindControl("txtCodigo");
        //        fila["Codigo"] = tx1.Text;
        //        fila["Denominacion"] = grdBilletes.Rows[i].Cells[1].Text;
        //        tx1 = (TextBox)grdBilletes.Rows[i].Cells[2].FindControl("TextBox1");
        //        fila["Valor"] = tx1.Text;
        //        tx1 = (TextBox)grdBilletes.Rows[i].Cells[3].FindControl("txtCantidad");
        //        fila["Cantidad"] = tx1.Text;
        //        tx1 = (TextBox)grdBilletes.Rows[i].Cells[4].FindControl("txtTotal0");
        //        fila["Total"] = tx1.Text;
        //        dt1.Rows.Add(fila);
        //    }
        //}
        //ReportDataSource rp1 = new ReportDataSource("DataSet2", dt1);
        //ReportViewer1.LocalReport.DataSources.Add(rp1);
        //ReportViewer1.LocalReport.Refresh();
    }

    protected void Button1_Click(object sender, EventArgs e)
    {//cuando recupera busqueda

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        string aperefe, aperche;

        try
        {
            DataSet dt1 = (new clsInformacion(objGen)).devuelveChequesBApertura(objUse.SCodigoEmp, txtMoneda0.Text, objUse.SCodSuc, objUse.SCodAge, objUse.SCodigoUser, txtNumAper.Text,
                txtFecha.Text, out aperefe, out aperche, out sError);

            DataSet dt2 = (new clsInformacion(objGen)).devuelveEfectivoBuscaApertura(objUse.SCodigoEmp, txtMoneda0.Text, txtNumAper.Text, out sError);

            if (aperefe.Trim().Length == 0)
                aperefe = "0";
            if (aperche.Trim().Length == 0)
                aperche = "0";

            txtEfectivo.Text = aperefe;
            txtTotalEfectivoT.Text = aperefe;
            txtCheques.Text = aperche;
            txtTotalCheques.Text = aperche;
            txtTotal.Text = (float.Parse(aperefe) + float.Parse(aperche)).ToString();

            grdChequesD.DataSource = dt1.Tables[0];
            grdChequesD.DataBind();

            grdBilletes.DataSource = dt2.Tables[0];
            grdBilletes.Columns[3].Visible = true;
            grdBilletes.Columns[4].Visible = true;
            grdBilletes.Columns[5].Visible = true;
            grdBilletes.Columns[6].Visible = false;
            grdBilletes.Columns[7].Visible = false;
            
            grdBilletes.DataBind();

            cmdAceptar.Enabled = false;

            cmdReimprimir.Attributes.Remove("style");

            //preparaImpresion();
        }
        catch
        {
            
        }


    }
    
    protected void cmdImprime2_Click(object sender, EventArgs e)
    {//con ireports
        

    }

    

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {//LOGICA DE IMPRESIÓN AQUÍ

        imprime();
        ////objUsario obj = (objUsario)Session["usuarios"];
        ////r2d2 r2d2 = new r2d2();

        ////string sParametros = "{impresora=" + obj.SImpresora + "^Empresa=" + obj.SCodigoEmp + "^Moneda=" + cmbMoneda.SelectedValue + "^Sucursal=" + obj.SCodSuc
        ////    + "^Agencia=" + obj.SCodAge + "^Usuario=" + obj.SCodigoUser + "^Secuencia=" + txtNumAper.Text + "^FechaSistema=" + System.DateTime.Now.ToShortDateString() + "}";

        ////ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:ImpReporte('http://" + r2d2.c3p0() + "/WebReport/AperturaCaja?parametros=" + sParametros + "');</script>", false);
        
        //Iframe3.Attributes["src"] = "printpdfemergente.aspx?pagina=printpdfaperturacaja.aspx&hoja=V&parametros={moneda=" + cmbMoneda.SelectedValue.ToString() + "^totalefectivo=" + txtEfectivo.Text +
        //                                                   "^totalecheque=" + txtCheques.Text + "^numapertura=" + txtNumAper.Text + "^fecha=" + Convert.ToDateTime(txtFecha.Text).ToString(clsVariables.SFormatoFecha) + "}";
        //ModalPopupExtender4.Show();
               
    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        //DESEA EFECTUAR OTRA OPERACIÓN?
    }

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {//??
        Response.Redirect("CierreCaja.aspx");
    }

    void omb_NO2ButtonPressed(object sender, EventArgs args)
    {
        //DESEA ?
    }

   
    protected void cmdReimprimir_Click(object sender, EventArgs e)
    {//reimprime la busqueda

        imprime();
        //Iframe3.Attributes["src"] = "printpdfemergente.aspx?pagina=printpdfaperturacaja.aspx&hoja=V&parametros={moneda=" + cmbMoneda.SelectedValue.ToString() + "^totalefectivo=" + txtEfectivo.Text +
        //                                                    "^totalecheque=" + txtCheques.Text + "^numapertura=" + txtNumAper.Text + "^fecha=" + Convert.ToDateTime(txtFecha.Text).ToString(clsVariables.SFormatoFecha) + "}";
        //ModalPopupExtender4.Show();
    }

    private void imprime()
    {
      
        objUsario obj = (objUsario)Session["usuarios"];

        //objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        DataSet dt = (new clsImpresiones(objGen)).CargarImpresionApertura(obj.SCodigoEmp, txtMoneda0.Text, obj.SCodSuc, obj.SCodAge, obj.SCodigoUser, txtNumAper.Text, Convert.ToDateTime(txtFecha.Text).ToString(clsVariables.SFormatoFecha), out sError);

        string s;
        List<string> L = new List<string>();

        s = ("         " + obj.SNomEmp);
        L.Add(s);

        s = (" Apertura #: " + dt.Tables[0].Rows[0]["codigo_apertura"].ToString());
        L.Add(s);

        s = (" Oficina: " + dt.Tables[0].Rows[0]["agencia"].ToString());
        L.Add(s);
          
        s = (" Fecha/Hora Apertura: "+ dt.Tables[0].Rows[0]["fecha_apertura"].ToString());
        L.Add(s);

         s = (" Fecha/Hora Impresion: "+ dt.Tables[0].Rows[0]["fecha_impresion"].ToString());
        L.Add(s);

        s = (" Moneda: " + dt.Tables[0].Rows[0]["moneda"].ToString());
        L.Add(s);

        s = (" Num. Secuencia: " + dt.Tables[0].Rows[0]["secuencia"].ToString());
        L.Add(s);

        //--------------------

        L.Add("");
        clsTexto t = new clsTexto();

        if (dt.Tables[1].Rows.Count > 0)
        {
            s = t.igualaDer("Denominacion", 15) + t.igualaDer("Valor", 15) + t.igualaDer("Cantidad", 15);
            L.Add(s);
            s = "--------------------------------------------------------------------------";
            L.Add(s);


            for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
            {
                s = t.igualaDer(dt.Tables[1].Rows[i]["denominacion"].ToString().Trim(), 15) + t.igualaDer(dt.Tables[1].Rows[i]["valor"].ToString().Trim(), 15) + t.igualaDer(dt.Tables[1].Rows[i]["cantidad"].ToString().Trim(), 15);
                L.Add(s);
            }

            L.Add("");
            s = " Total Desgloce Moneda: " + txtEfectivo.Text;
            L.Add(s);
           
        }
        s = " Total Moneda: " + txtTotalEfectivoT.Text;
        L.Add(s);

        //--------------------

        if (dt.Tables[2].Rows.Count > 0)
        {
            L.Add("");

            s = t.igualaDer("Banco", 13) + t.igualaDer("Valor", 13) + t.igualaDer("Nro.Cheque", 13) + t.igualaDer("Nro.Cuenta", 13);
            L.Add(s);
            s = "------------------------------------------------------------------------------";
            L.Add(s);

            for (int i = 0; i < dt.Tables[2].Rows.Count; i++)
            {
                s = t.igualaDer(dt.Tables[2].Rows[i]["banco"].ToString().Trim(), 15) + t.igualaDer(dt.Tables[2].Rows[i]["valor"].ToString().Trim(), 15) + t.igualaDer(dt.Tables[2].Rows[i]["numero_cheque"].ToString().Trim(), 15) + t.igualaDer(dt.Tables[2].Rows[i]["numero_cuenta"].ToString().Trim(), 15);
                L.Add(s);
            }

            L.Add("");
           
        }
        s = " Total Desgloce Cheque: " + txtCheques.Text;
        L.Add(s);

        //--------------------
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

        agregarTexto(L);
    }

}


    
