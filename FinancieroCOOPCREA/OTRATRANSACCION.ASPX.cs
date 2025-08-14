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
using System.Drawing.Printing;
using Neodynamic.SDK.Web;
using System.Diagnostics;
using CapaDeDatosCaja;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "C3_F_CAJ03_OT";

    protected void Page_Load(object sender, EventArgs e)
    {        
        preparaImpresionNeo();

        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OkButtonPressed);
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            Panel1.Style.Add("display", "none");
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            divReverso.Visible = false;

            DataSet dt1 = (new clsInformacion(objGen)).CargarMoneda(objUse.SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                cmbMoneda.DataTextField = "descripcion_moneda";
                cmbMoneda.DataValueField = "codigo_moneda";
                cmbMoneda.DataSource = dt1.Tables[0];
                cmbMoneda.DataBind();
                cmbMoneda_SelectedIndexChanged(null, null);
                CargarCheques();
                CargarBilletes();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : MONEDA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : MONEDA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataSet dt = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosSucursal(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                cmbSucursal.DataTextField = "Descripcion";
                cmbSucursal.DataValueField = "codigo_sucursal";
                cmbSucursal.DataBind();
                cmbSucursal.SelectedValue = ((objUsario)Session["usuarios"]).SCodSuc;
                cmbSucursal_SelectedIndexChanged(null, null);
            }
            else
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SUCURSAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SUCURSAL");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            txtNumTransaccion.ReadOnly = true;
            cmdImprimirTrans.Style.Add("display", "none");

            //cmdNuevaTransaccion.Style.Add("display", "none");
            txtNumComprobante.Focus();

            cmdAceptarTransaccion.Enabled = true;

            txtFecha.Text = System.DateTime.Now.ToShortDateString();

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

            modo.Text = "n";
        }
    }

    private void ValidaSerieBilletes(string sCodigoMoneda, string sCodigoProducto, string sCodigoTransaccion, string sCodigoConcepto, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sOmiteRegBillete, sPV_Error;

        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsCaja(objGen)).VerificaRegSerieBilletes(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoMoneda, sCodigoProducto,
                                                                        sCodigoTransaccion, sCodigoConcepto, out sOmiteRegBillete, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    lblValidaRegBilletes.Text = sOmiteRegBillete;

                    if (sOmiteRegBillete == "S")
                        btnRegistrarBilletes.Enabled = false;
                    else
                        btnRegistrarBilletes.Enabled = true;
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : VALIDAR REGISTRO DE BILLETES";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : VALIDAR REGISTRO DE BILLETES";
                sMensajeError = sError;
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

            sEtiqueta = "Exception : VALIDAR REGISTRO DE BILLETES";

            sMensajeError = "Ha ocurrido un error al momento de Validar Registro de Billetes" + "<br>" +
                                       "Mensaje de Error: " + ex.Message + "<br>" +
                                       "Número Línea: " + linea + "<br>" +
                                       "Nombre del Archivo: " + fileName;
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



            string sIP = Request.UserHostAddress;
            string txtFilePath = @"c:\tmpo\otrn_" + sIP + ".txt";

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
        string sIP = Request.UserHostAddress;
        string fic = @"c:\tmpo\otrn_" + sIP + ".txt";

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

    private ArrayList GetDummyDataPE()
    {
        ArrayList arr = new ArrayList();
        DataTable dt = ((DataSet)ViewState["cheques"]).Tables[0];
        for (int i = 0; i < dt.Rows.Count; i++)
            arr.Add(new ListItem(dt.Rows[i]["descripcion"].ToString(), dt.Rows[i]["pech_codigo"].ToString()));
        return arr;
    }
    private ArrayList GetDummyDataBancos()
    {
        ArrayList arr = new ArrayList();
        DataTable dt = ((DataSet)ViewState["cheques"]).Tables[1];
        for (int i = 0; i < dt.Rows.Count; i++)
            arr.Add(new ListItem(dt.Rows[i]["nombre"].ToString(), dt.Rows[i]["codigo_banco"].ToString()));
        return arr;
    }
    private void FillDropDownListPE(DropDownList ddl)
    {
        ArrayList arr = GetDummyDataPE();
        foreach (ListItem item in arr)
        {
            ddl.Items.Add(item);
        }
    }
    private void FillDropDownListBancos(DropDownList ddl)
    {
        ArrayList arr = GetDummyDataBancos();
        foreach (ListItem item in arr)
        {
            ddl.Items.Add(item);
        }
    }
    private void SetInitialRow()
    {
        DataTable dt = new DataTable();
        DataRow dr = null;

        //Define the Columns
        dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
        dt.Columns.Add(new DataColumn("PE", typeof(string)));
        dt.Columns.Add(new DataColumn("Bancos", typeof(string)));
        dt.Columns.Add(new DataColumn("NumCheque", typeof(string)));
        dt.Columns.Add(new DataColumn("NumCuenta", typeof(string)));
        dt.Columns.Add(new DataColumn("Valor", typeof(string)));

        //Add a Dummy Data on Initial Load
        dr = dt.NewRow();
        dr["RowNumber"] = 1;
        dt.Rows.Add(dr);

        //Store the DataTable in ViewState
        ViewState["CurrentTable"] = dt;
        //Bind the DataTable to the Grid
        grdCheques.DataSource = dt;
        grdCheques.DataBind();

        //Extract and Fill the DropDownList with Data
        DropDownList ddl1 = (DropDownList)grdCheques.Rows[0].Cells[1].FindControl("cmbPE");
        DropDownList ddl2 = (DropDownList)grdCheques.Rows[0].Cells[2].FindControl("cmbBancos");
        FillDropDownListPE(ddl1);
        FillDropDownListBancos(ddl2);

    }
    private void AddNewRowToGrid(string sTipo)
    {

        if (ViewState["CurrentTable"] != null)
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
            DataRow drCurrentRow = null;

            if (dtCurrentTable.Rows.Count > 0)
            {
                drCurrentRow = dtCurrentTable.NewRow();
                drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                //add new row to DataTable
                dtCurrentTable.Rows.Add(drCurrentRow);
                //Store the current data to ViewState
                ViewState["CurrentTable"] = dtCurrentTable;
                int ii = 0;
                for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                {
                    //extract the DropDownList Selected Items
                    DropDownList ddl1 = (DropDownList)grdCheques.Rows[i].Cells[1].FindControl("cmbPE");
                    DropDownList ddl2 = (DropDownList)grdCheques.Rows[i].Cells[2].FindControl("cmbBancos");
                    TextBox box2 = (TextBox)grdCheques.Rows[i].Cells[2].FindControl("txtNumCheque");
                    TextBox box3 = (TextBox)grdCheques.Rows[i].Cells[1].FindControl("txtNumCuenta");
                    TextBox box4 = (TextBox)grdCheques.Rows[i].Cells[2].FindControl("txtValor");

                    if (ddl1.SelectedItem.Value == "-1" || ddl2.SelectedItem.Value == "-1" || box2.Text.Trim().Length == 0 || box3.Text.Trim().Length == 0 || box4.Text.Trim().Length == 0)
                        dtCurrentTable.Rows.RemoveAt(i);
                    else
                        if (!sTipo.Equals("NEW") && sTipo.Equals(i.ToString()))
                        dtCurrentTable.Rows.RemoveAt(i);
                    else
                    {
                        // Update the DataRow with the DDL Selected Items
                        dtCurrentTable.Rows[i]["RowNumber"] = ii + 1;
                        dtCurrentTable.Rows[i]["NumCheque"] = box2.Text;
                        dtCurrentTable.Rows[i]["NumCuenta"] = box3.Text;
                        dtCurrentTable.Rows[i]["Valor"] = box4.Text;
                        dtCurrentTable.Rows[i]["PE"] = ddl1.SelectedItem.Value;
                        dtCurrentTable.Rows[i]["Bancos"] = ddl2.SelectedItem.Value;
                    }
                }

                //Rebind the Grid with the current data
                grdCheques.DataSource = dtCurrentTable;
                grdCheques.DataBind();
            }
        }
        else
        {
            Response.Write("ViewState is null");
        }

        //Set Previous Data on Postbacks
        SetPreviousData();
        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:NewFila();</script>", false);
    }
    private void SetPreviousData()
    {
        int rowIndex = 0;
        if (ViewState["CurrentTable"] != null)
        {
            DataTable dt = (DataTable)ViewState["CurrentTable"];
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    //Set the Previous Selected Items on Each DropDownList on Postbacks
                    DropDownList ddl1 = (DropDownList)grdCheques.Rows[rowIndex].Cells[1].FindControl("cmbPE");
                    DropDownList ddl2 = (DropDownList)grdCheques.Rows[rowIndex].Cells[2].FindControl("cmbBancos");
                    TextBox box2 = (TextBox)grdCheques.Rows[i].Cells[2].FindControl("txtNumCheque");
                    TextBox box3 = (TextBox)grdCheques.Rows[i].Cells[1].FindControl("txtNumCuenta");
                    TextBox box4 = (TextBox)grdCheques.Rows[i].Cells[2].FindControl("txtValor");

                    //Fill the DropDownList with Data
                    FillDropDownListPE(ddl1);
                    FillDropDownListBancos(ddl2);

                    if (i < dt.Rows.Count - 1)
                    {
                        box2.Text = dt.Rows[i]["NumCheque"].ToString();
                        box3.Text = dt.Rows[i]["NumCuenta"].ToString();
                        box4.Text = dt.Rows[i]["Valor"].ToString();

                        ddl1.ClearSelection();
                        //ddl1.Items.FindByText(dt.Rows[i]["PE"].ToString()).Selected = true;
                        ddl1.SelectedValue = dt.Rows[i]["PE"].ToString();

                        ddl2.ClearSelection();
                        //ddl2.Items.FindByText(dt.Rows[i]["Bancos"].ToString()).Selected = true;
                        ddl2.SelectedValue = dt.Rows[i]["Bancos"].ToString();
                    }

                    rowIndex++;
                }
            }
        }
    }
    void omb_OkButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Default2.aspx");
    }


    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {

        objUsario obj = (objUsario)Session["usuarios"];
        //string sParametros = "{tipo=comprobanteOT^impresora=" + obj.SImpresora + "^empresa=" + obj.SNomEmp + "^oficina=" + obj.SNomAge + "^destino=" + cmbSucursal.SelectedItem.Text +
        //                "^concepto=" + txtConceptoTRX.Text + "  " + cmbConceptoTRX.SelectedItem.Text + "^transaccion=" + txtCodigoTRX.Text + "  " + cmbCodigoTRX.SelectedItem.Text +
        //                "^comprobante=" + txtNumComprobante.Text + " Fecha/Hora: " + txtFecha.Text + "^efectivo=" + txtEfectivo.Text + "^cheques=" + txtCheques.Text +
        //                "^total=" + txtTotalEfectivoCheques.Text + "^cajero= Cajero(" + obj.SNomApe + ")}";
        //r2d2 r2d2 = new r2d2();

        //ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:ImpReporte('http://" + r2d2.c3p0() + "/WebReport/comprobante?parametros=" + sParametros + "');</script>", false);

        try
        {

            string s;
            List<string> L = new List<string>();

            /*s = @"" + chr(27) + @"" + "c0" + @"" + chr(4);
            L.Add(s);
            s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);
            L.Add(s);*/
            s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);//elije recibo en TMU
            L.Add(s);

            s = ("       " + obj.SNomEmp);
            L.Add(s);

            s = ("      Otras Transacciones ");
            L.Add(s);

            s = ("    Oficina: " + obj.SNomAge);
            L.Add(s);


            if (((objUsario)Session["usuarios"]).STipoImpresora == "TMU950")
            {
                s = ("    Dest. de Transaccion: " + cmbSucursal.SelectedItem.Text);
                L.Add(s);

                s = ("    Conc. de Trans: " + txtConceptoTRX.Text + "  " + cmbConceptoTRX.SelectedItem.Text);
                L.Add(s);

                s = ("    Transaccion: " + txtCodigoTRX.Text + "  " + cmbCodigoTRX.SelectedItem.Text);
                L.Add(s);
                s = ("    Comprobante #: " + txtNumComprobante.Text);
                L.Add(s);
                s = ("    Fecha/Hora: " + txtFecha.Text);
                L.Add(s);
            }
            else
            {
                s = ("    Destino de Transaccion: " + cmbSucursal.SelectedItem.Text);
                L.Add(s);

                s = ("    Concepto de Transaccion: " + txtConceptoTRX.Text + "  " + cmbConceptoTRX.SelectedItem.Text);
                L.Add(s);

                s = ("    Transaccion: " + txtCodigoTRX.Text + "  " + cmbCodigoTRX.SelectedItem.Text);
                L.Add(s);
                s = ("    Comprobante #: " + txtNumComprobante.Text + " Fecha/Hora: " + txtFecha.Text);
                L.Add(s);
            }
            s = ("    Persona que Realiza la Transacción:");
            L.Add(s);

            s = ("    Nombre: " + txtNombreRealizaTransa.Text);
            L.Add(s);

            s = ("    Cédula: " + txtCedulaPersonaRealzaTransa.Text);
            L.Add(s);

            s = ("    # Transacciones: " + txtNumeroTransaccion.Text);
            L.Add(s);

            s = ("    Efectivo: " + tefec.Text);
            L.Add(s);

            s = ("    Cheques: " + tcheq.Text);
            L.Add(s);

            s = ("    Total: " + ttota.Text);
            L.Add(s);

            s = ("    Observaciones: " + txtObservacion.Text);
            L.Add(s);
            s = ("  ");
            L.Add(s);
            s = ("  ");
            L.Add(s);
            if (cmbConceptoTRX.SelectedValue =="16" || cmbConceptoTRX.SelectedValue == "31")
            {
                s = ("________________________      ________________________");
                L.Add(s);
                s = ("  CAJERO(A)                         RESPONSABLE ");
                L.Add(s);
                s = ("  " + obj.SNomApe);
                L.Add(s);
            } else
            {
                s = ("                   __________________________");
                L.Add(s);
                s = ("                          Cajero(a) ---");
                L.Add(s);
                s = ("                        " + obj.SNomApe);
                L.Add(s);
            }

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
            if (((objUsario)Session["usuarios"]).STipoImpresora == "TMU950")
            {
                for (int i = 0; i <= 9; i++)
                {
                    s = (" ");
                    L.Add(s);

                }
            }


            s = @"" + chr(27) + @"" + chr(105) + @"" + chr(27) + @"" + chr(64) + @"" + chr(27) + @"" + chr(33) + @"" + chr(0);//corta en TMU
            L.Add(s);
            /*s = @"" + chr(27) + @"" + chr(64);
            L.Add(s);
            s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
            L.Add(s);*/

            agregarTexto(L);

            nuevo();
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TRANASACCIONES " + ex.Message, ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TRANSACCIONES " +ex.Message);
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

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        nuevo();
    }

    protected void cmbMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoMoneda.Text = cmbMoneda.SelectedValue;

        DataSet dt1 = (new clsInformacion((objGeneral)Session["servidor"])).CargarCodigoTRX_OT(((objUsario)Session["usuarios"]).SCodigoUser,
                                                txtCodigoMoneda.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);

        txtCodigoTRX.Text = "";
        cmbCodigoTRX.DataTextField = "descripcion";
        cmbCodigoTRX.DataValueField = "codigo_ot_transaccion";
        cmbCodigoTRX.DataSource = dt1.Tables[0];
        cmbCodigoTRX.DataBind();
        txtConceptoTRX.Text = "";
        cmbConceptoTRX.Items.Clear();
        cmbCodigoTRX_SelectedIndexChanged(null, null);
    }
    protected void txtCodigoMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbMoneda.SelectedValue = txtCodigoMoneda.Text;
            cmbMoneda_SelectedIndexChanged(null, null);
        }
        catch
        {
            txtCodigoMoneda.Text = "";
            txtCodigoTRX.Text = "";
            txtConceptoTRX.Text = "";
            cmbCodigoTRX.Items.Clear();
            Panel1.Style.Add("display", "none");
        }
    }
    protected void cmbCodigoTRX_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoTRX.Text = cmbCodigoTRX.SelectedValue;
        if (txtCodigoTRX.Text.Trim().Length == 0)
        {
            OKMessageBox2.ShowMessage("No Tienen Permisos de Transaciones", "Alerta");
        }
        else
        {
            txtConceptoTRX.Text = "";
            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarConceptosTRX_OT(((objUsario)Session["usuarios"]).SCodigoUser,
                                        txtCodigoMoneda.Text, txtCodigoTRX.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            cmbConceptoTRX.DataTextField = "descripcion";
            cmbConceptoTRX.DataValueField = "codigo_concepto_ot";
            cmbConceptoTRX.DataSource = dt.Tables[0];
            cmbConceptoTRX.DataBind();
            cmbConceptoTRX_SelectedIndexChanged(null, null);
        }
    }
    protected void txtCodigoTRX_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbCodigoTRX.SelectedValue = txtCodigoTRX.Text;
            cmbCodigoTRX_SelectedIndexChanged(null, null);
        }
        catch
        {
            txtCodigoTRX.Text = "";
            txtConceptoTRX.Text = "";
            cmbConceptoTRX.Items.Clear();
            Panel1.Style.Add("display", "none");
        }
    }
    protected void cmbConceptoTRX_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        txtEfectivo.Text = "";
        CargarBilletes();

        tefec.Text = "";

        txtConceptoTRX.Text = cmbConceptoTRX.SelectedValue;

        if (txtConceptoTRX.Text.Trim().Length == 0)
            return;

        objUsario objUse = (objUsario)Session["usuarios"];
        string ss = (new clsInformacion((objGeneral)Session["servidor"])).ValidaAperturaCaja_OT(
                objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, txtCodigoMoneda.Text, objUse.SCodigoUser, out sError);

        if (ss.Length > 0)
        {
            Panel1.Style.Add("display", "none");
            OKMessageBox1.ShowMessage(ss, "Sistema Cooperativa");
            return;
        }
        else
            Panel1.Style.Add("display", "normal");

        DataSet dtSucu = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosSucursal(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
        cmbSucursal.DataTextField = "descripcion";
        cmbSucursal.DataValueField = "codigo_sucursal";
        cmbSucursal.DataSource = dtSucu.Tables[0];
        cmbSucursal.DataBind();
        cmbSucursal.SelectedValue = ((objUsario)Session["usuarios"]).SCodSuc;

        lblEfectivo.Style.Add("display", "none");
        txtEfectivo.Style.Add("display", "none");
        LinkButton1.Style.Add("display", "none");
        //LinkButton1.Style.Add("display", "none");
        lblBanco.Style.Add("display", "none");
        cmbBancos.Style.Add("display", "none");
        lblCheque.Style.Add("display", "none");
        txtCheques.Style.Add("display", "none");
        //LinkButton2.Style.Add("display", "none");
        LinkButton2.Style.Add("display", "none");
        lblObservaciones.Style.Add("display", "none");
        txtObservacion.Style.Add("display", "none");
        txtEfectivo.Attributes.Add("readonly", "readonly");
        txtCheques.Attributes.Add("readonly", "readonly");
        TotalTotal.Attributes.Add("readonly", "readonly");
        txtTotalCheques.Attributes.Add("readonly", "readonly");
        txtTotalEfectivoCheques.Attributes.Add("readonly", "readonly");

        DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosConfigurables_OT(
                objUse.SCodigoEmp, txtCodigoMoneda.Text, txtCodigoTRX.Text, txtConceptoTRX.Text, out sError);

        for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
        {
            if (dt.Tables[0].Rows[i]["CODIGO_CAMPO"].ToString().Equals("1"))
            {
                lblEfectivo.Style.Add("display", "");
                txtEfectivo.Style.Add("display", "");
                if (dt.Tables[0].Rows[i]["DESGLOSE"].ToString().Equals("S"))
                {
                    txtEfectivo.Attributes.Add("readonly", "readonly");
                    LinkButton1.Style.Add("display", "");
                    CargarBilletes();
                }
                else
                    txtEfectivo.Attributes.Remove("readonly");
                if (dt.Tables[0].Rows[i]["ID_TRANSA"].ToString().Equals("14"))
                {
                    lblBanco.Style.Add("display", "");
                    cmbBancos.Style.Add("display", "");
                    DataSet dt1 = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosCuentasBancos(
                                ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
                    cmbBancos.DataTextField = "descripcion";
                    cmbBancos.DataValueField = "cue_codigo";
                    cmbBancos.DataSource = dt1.Tables[0];
                    cmbBancos.DataBind();
                }
            }
            if (dt.Tables[0].Rows[i]["CODIGO_CAMPO"].ToString().Equals("2"))
            {
                lblCheque.Style.Add("display", "");
                txtCheques.Style.Add("display", "");
                LinkButton2.Style.Add("display", "");
                CargarCheques();


            }
            if (dt.Tables[0].Rows[i]["CODIGO_CAMPO"].ToString().Equals("3"))
            {
                lblObservaciones.Style.Add("display", "");
                txtObservacion.Style.Add("display", "");
            }

            lblEtiquetaNumTRX.Visible = false;
            txtNumeroTransaccion.Visible = false;
            txtNumeroTransaccion.Text = "";
            if (dt.Tables[0].Rows[i]["CODIGO_CAMPO"].ToString().Equals("4"))
            {
                lblEtiquetaNumTRX.Visible = true;
                txtNumeroTransaccion.Visible = true;
            }
        }

        txtConceptoTRX.Focus();

        ValidaSerieBilletes("1", "0", txtCodigoTRX.Text, txtConceptoTRX.Text, out sMensajeError, out sEtiqueta);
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
    protected void txtConceptoTRX_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbConceptoTRX.SelectedValue = txtConceptoTRX.Text;
            cmbConceptoTRX_SelectedIndexChanged(null, null);
        }
        catch
        {
            txtConceptoTRX.Text = "";
            Panel1.Style.Add("display", "none");
        }
    }
    public void CargarBilletes()
    {
        if (txtCodigoMoneda.Text.Length == 0)
            return;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet dt1 = (new clsInformacion(objGen)).
                    CargarDatosEfectivo(objUse.SCodigoEmp, txtCodigoMoneda.Text, out sError);
        grdBilletes.DataSource = dt1.Tables[0];
        grdBilletes.Visible = true;
        grdBilletes.DataBind();
    }
    public void CargarCheques()
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        DataSet dt2 = (new clsInformacion(objGen)).CargarDatosCheques(objUse.SCodigoEmp, out sError);
        ViewState["cheques"] = dt2;
        SetInitialRow();

    }
    protected void ButtonAdd_Click(object sender, EventArgs e)
    {
        AddNewRowToGrid("NEW");
        ModalPopupExtender2.Show();
    }
    protected void txtCodigoSucursal_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbSucursal.SelectedValue = txtCodigoSucursal.Text;
            cmbSucursal_SelectedIndexChanged(null, null);
        }
        catch
        {
            txtCodigoSucursal.Text = "";
        }
    }
    protected void cmbSucursal_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoSucursal.Text = cmbSucursal.SelectedValue;
        CalcularValores();
    }
    void nuevo()
    {
        txtNumComprobante.Text = "";
        cmbMoneda.SelectedIndex = 0;
        cmbMoneda_SelectedIndexChanged(null, null);
        cmbCodigoTRX.SelectedIndex = 0;
        cmbCodigoTRX_SelectedIndexChanged(null, null);
        cmbConceptoTRX.SelectedIndex = 0;
        cmbConceptoTRX_SelectedIndexChanged(null, null);
        CargarBilletes();
        CargarCheques();
        txtEfectivo.Text = "";
        txtCheques.Text = "";
        txtObservacion.Text = "";
        txtTotalEfectivoCheques.Text = "";

        tefec.Text = "";
        tcheq.Text = "";
        ttota.Text = "";

        try
        {
            cmbBancos.SelectedIndex = 0;
        }
        catch { }
        cmbSucursal.SelectedIndex = 0;
        cmbSucursal_SelectedIndexChanged(null, null);
        cmdImprimirTrans.Style.Add("display", "none");

        //Panel1.Style.Add("display", "none");
        txtNumComprobante.Focus();

        cmdAceptarTransaccion.Enabled = true;

        txtCedulaPersonaRealzaTransa.Text = null;
        txtNombreRealizaTransa.Text = null;

        txtNumeroBilletes100.Text = null;
        lblCantidadBilletes.Text = null;

        txtNumeroBilletes50.Text = null;
        lblCantidadBilletes50.Text = null;

        divReverso.Visible = false;

        txtCodigoTRX.Enabled = true;
        cmbCodigoTRX.Enabled = true;

        txtConceptoTRX.Enabled = true;
        cmbConceptoTRX.Enabled = true;

        LinkButton1.Enabled = true;

        txtNumTransaccion.Text = "";

        txtObservacionesRerverso.Text = "";

        modo.Text = "n";
    }
    protected void cmdAceptarTransaccion_Click(object sender, EventArgs e)
    {
        string sReverso = "N";
        try
        {
            if (Convert.ToDecimal(txtTotalEfectivoCheques.Text) == 0 || txtTotalEfectivoCheques.Text.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("Valor de Total NO válido", "Atención");
            }
            else
            {
                string sPVError, sDevNumeTransaccion, sDevFecha;
                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];

                if (divReverso.Visible == false)
                    CalcularValores();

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
                AddNewRowToGrid("NEW");
                if (txtCheques.Text.Trim().Length == 0)
                    txtCheques.Text = "0";
                else
                    dtC = (DataTable)ViewState["CurrentTable"];


                string sNumBilletes, sNumBilletes50;

                DataTable dtSeries = new DataTable();

                dtSeries.Columns.Add("Pn_codigo_Desglose");
                dtSeries.Columns.Add("pv_serie_billete");

                if (lblValidaRegBilletes.Text == "N")//***VALIDA SI REGISTRA LOS BILLETES DE 100 DEACUERDO AL PRODUCTO TRANSACCION Y CONCEPTO
                {
                    if (cmbCodigoTRX.SelectedValue == "2")//*******Solo cuando es un Ingreso.
                    {
                        sNumBilletes = ((TextBox)grdBilletes.Rows[0].FindControl("txtCantidad")).Text;

                        for (int i = 0; i < grdSeries.Rows.Count; i++)
                        {
                            DataRow dw = dtSeries.NewRow();

                            dw["Pn_codigo_Desglose"] = ((Label)grdSeries.Rows[i].FindControl("lblCodigoGRDSERIES")).Text;
                            dw["pv_serie_billete"] = ((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text.Trim();

                            dtSeries.Rows.Add(dw);
                        }

                        if (sNumBilletes.Length != 0)
                        {
                            if (Convert.ToDecimal(sNumBilletes) != 0 && dtSeries.Rows.Count == 0)
                            {
                                OKMessageBox1.ShowMessage("Tiene que Registrar la Serie de los Billetes de 100.");
                                return;
                            }
                        }

                        // billetes 50
                        sNumBilletes50 = ((TextBox)grdBilletes.Rows[1].FindControl("txtCantidad")).Text;

                        for (int i = 0; i < grdSeries50.Rows.Count; i++)
                        {
                            DataRow dw = dtSeries.NewRow();

                            dw["Pn_codigo_Desglose"] = ((Label)grdSeries50.Rows[i].FindControl("lblCodigoGRDSERIES50")).Text;
                            dw["pv_serie_billete"] = ((TextBox)grdSeries50.Rows[i].FindControl("txtSerieGRDSERIES50")).Text.Trim();
                            //dw["pv_denominacion_billete"] = ((Label)grdSeries50.Rows[i].FindControl("lblDenominacionGRDSERIES50")).Text;

                            dtSeries.Rows.Add(dw);
                        }

                        if (sNumBilletes50.Length != 0)
                        {
                            if (Convert.ToDecimal(sNumBilletes50) != 0 && dtSeries.Rows.Count == 0)
                            {
                                OKMessageBox2.ShowMessage("Tiene que Registrar la Serie de los Billetes de 50.");
                                return;
                            }
                        }
                    }
                }

                if (txtCedulaPersonaRealzaTransa.Text.Length == 0 || txtNombreRealizaTransa.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar los datos de la persona que realiza la transacción.");
                    return;
                }

                decimal dvalordepositoaltadenominacion = 0;
                decimal dvalordeposito50billete = 0;
                decimal dvalordeposito100billete = 0;
                if (lblValorDesgloseSeries.Text != "NEW")
                {
                    dvalordeposito100billete = Convert.ToDecimal(lblValorDesgloseSeries.Text);
                }
                if (lblValorDesgloseSeries50.Text != "NEW")
                {
                    dvalordeposito50billete = Convert.ToDecimal(lblValorDesgloseSeries50.Text);
                }
                dvalordepositoaltadenominacion = Convert.ToDecimal(dvalordeposito100billete) + Convert.ToDecimal(dvalordeposito50billete);


                if (divReverso.Visible == true)
                {
                    if (lblEstado.Text != "APROBADO")
                    {
                        OKMessageBox1.ShowMessage("La transacción no esta autorizada para el reverso.");
                        return;
                    }

                    sReverso = "S";
                }

                if (lblEtiquetaNumTRX.Visible == true)
                {
                    if (txtNumeroTransaccion.Text.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Tiene que ingresar el número de transacciones");
                        return;
                    }

                    try
                    {
                        if (int.Parse(txtNumeroTransaccion.Text) <= 0)
                        {
                            OKMessageBox1.ShowMessage("El numero de transacciones tiene que ser mayor a cero.");
                            return;
                        }
                    }
                    catch (Exception ex)
                    {
                        OKMessageBox1.ShowMessage("El numero de transacciones tiene que ser mayor a cero.","Exception");
                        return;
                    }
                }

                if ((new clsTransaccion(objGen)).GrabarTransaccionOT(objUse.SCodigoEmp, txtCodigoMoneda.Text, objUse.SCodSuc, objUse.SCodAge,
                            txtCodigoTRX.Text, txtConceptoTRX.Text, cmbBancos.SelectedValue, txtNumComprobante.Text, txtEfectivo.Text,
                            txtCheques.Text, txtObservacion.Text, objUse.SNombreMaquina, objUse.SCodigoUser, txtCodigoSucursal.Text, dtB, dtC,
                            dtSeries, "0", dvalordepositoaltadenominacion.ToString(), txtCedulaPersonaRealzaTransa.Text,
                            txtNombreRealizaTransa.Text, txtNumeroTransaccion.Text.Length == 0 ? "0" : txtNumeroTransaccion.Text, sReverso, txtNumTransaccion.Text,
                            out sDevFecha, out sDevNumeTransaccion, out sPVError, out sError))
                {
                    if (sPVError.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : TRANASACCIONES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : TRANSACCIONES");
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
                        txtNumTransaccion.Text = sDevNumeTransaccion;
                        SINOMessageBox1.ShowMessage("Se Genero Correctamente la Transaccion Numero: " + sDevNumeTransaccion + " Desea Imprimir la Transsaccion", "Transacciones");
                        cmdAceptarTransaccion.Enabled = false;

                        modo.Text = "n";
                    }
                }
                else
                {
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : TRANASACCIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : TRANSACCIONES");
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
        catch { OKMessageBox1.ShowMessage("Error de Ingreso"); }
    }
    void CalcularValores()
    {
        Double dTotalB = 0, dTotalC = 0;
        for (int i = 0; i < grdBilletes.Rows.Count; i++)
        {
            string sTotal = ((TextBox)grdBilletes.Rows[i].FindControl("txtTotal")).Text;
            if (sTotal.Trim().Length != 0)
                dTotalB += Convert.ToDouble(sTotal);
        }
        txtEfectivo.Text = dTotalB.ToString();
        TotalTotal.Text = dTotalB.ToString();
        for (int i = 0; i < grdCheques.Rows.Count; i++)
        {
            string sTotal = ((TextBox)grdCheques.Rows[i].FindControl("txtValor")).Text;
            if (sTotal.Trim().Length != 0)
                dTotalC += Convert.ToDouble(sTotal);
        }
        txtCheques.Text = dTotalC.ToString();
        txtTotalCheques.Text = dTotalC.ToString();
        txtTotalEfectivoCheques.Text = (dTotalB + dTotalC).ToString();

        tefec.Text = txtEfectivo.Text;
        tcheq.Text = txtTotalCheques.Text;
        ttota.Text = txtTotalEfectivoCheques.Text;


    }
    protected void cmdBuscarTransaccion_Click(object sender, EventArgs e)
    {
        txtFechaInicio_CalendarExtender.SelectedDate = System.DateTime.Today;
        txtFechaFinal_CalendarExtender.SelectedDate = System.DateTime.Today;
        btnBuscarTransacciones_Click(null, null);
    }

    protected void cmdNuevaTransaccion_Click(object sender, EventArgs e)
    {
        nuevo();
    }

    protected void grdBusqueda_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "salir")
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                string sCodigo = ((TextBox)grdBusqueda.Rows[rowNum].FindControl("txtCodigoMovimientoB")).Text;
                DataSet dt = (new clsTransaccion((objGeneral)Session["servidor"])).CargarP_BUSCA_TRANSACCIONES_OT(
                       ((objUsario)Session["usuarios"]).SCodigoEmp, txtCodigoMoneda.Text, sCodigo, out sError);
                txtFecha.Text = dt.Tables[0].Rows[0]["movi_fecha_sistema"].ToString();
                txtNumTransaccion.Text = dt.Tables[0].Rows[0]["codigo_movimiento_ot"].ToString();
                txtNumComprobante.Text = dt.Tables[0].Rows[0]["movi_numero_comprob"].ToString();
                txtCodigoMoneda.Text = dt.Tables[0].Rows[0]["codigo_moneda"].ToString();
                txtCodigoMoneda_TextChanged(null, null);
                txtCodigoTRX.Text = dt.Tables[0].Rows[0]["codigo_ot_transaccion"].ToString();
                txtCodigoTRX_TextChanged(null, null);

                DataSet dsConcepTRX = (new clsInformacion((objGeneral)Session["servidor"]))._listaConceptos(txtCodigoMoneda.Text, txtCodigoTRX.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
                if (sError.Length == 0)
                {
                    cmbConceptoTRX.DataTextField = "descripcion";
                    cmbConceptoTRX.DataValueField = "codigo_concepto_ot";
                    cmbConceptoTRX.DataSource = dsConcepTRX.Tables[0];
                    cmbConceptoTRX.DataBind();

                    txtConceptoTRX.Text = dt.Tables[0].Rows[0]["codigo_concepto_ot"].ToString();
                    txtConceptoTRX_TextChanged(null, null);
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CONCEPTO REVERSO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CONCEPTO REVERSO");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }

                }

                /*txtConceptoTRX.Text = dt.Tables[0].Rows[0]["codigo_concepto_ot"].ToString();
                txtConceptoTRX_TextChanged(null, null);*/

                txtCodigoSucursal.Text = dt.Tables[0].Rows[0]["codigo_sucursal_destino"].ToString();
                txtCodigoSucursal_TextChanged(null, null);

                try
                {
                    cmbBancos.SelectedValue = dt.Tables[0].Rows[0]["cue_codigo_banco"].ToString();
                }
                catch { }

                cmdAceptarTransaccion.Enabled = false;

                txtEfectivo.Text = dt.Tables[0].Rows[0]["movi_total_efec"].ToString();
                txtCheques.Text = dt.Tables[0].Rows[0]["movi_total_cheq"].ToString();
                txtObservacion.Text = dt.Tables[0].Rows[0]["movi_observac"].ToString();
                txtTotalEfectivoCheques.Text = dt.Tables[0].Rows[0]["movi_total_transa"].ToString();
                cmdImprimirTrans.Style.Add("display", "");

                tefec.Text = dt.Tables[0].Rows[0]["movi_total_efec"].ToString();
                tcheq.Text = dt.Tables[0].Rows[0]["movi_total_cheq"].ToString();
                ttota.Text = dt.Tables[0].Rows[0]["movi_total_transa"].ToString();

                //*************
                dsTransacciones.dtSeriesBilletesDataTable dtSerie = new dsTransacciones.dtSeriesBilletesDataTable();
                dtSerie.Merge(dt.Tables[1], true, MissingSchemaAction.Ignore);
                ViewState.Add("serie", dtSerie);
                grdSeries.DataSource = dtSerie;
                grdSeries.DataBind();

                DataTable dtDetalle = (DataTable)ViewState["serie"];
                dtDetalle.Clear();

                DataTable dtDetalle50 = (DataTable)ViewState["serie50"];
                dtDetalle50.Clear();

                int icant100 = 0; int icant50 = 0;
                for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
                {
                    if (dt.Tables[1].Rows[i]["CODIGO_DESGLOSE"].ToString() == "1") // 1 billtes de 100
                    {
                        dtDetalle.Rows.Add("1",//**codigo_desglose
                                           "BILLETES",//***denominacion
                                           "100",//***valor
                                           dt.Tables[1].Rows[i]["NUMERO_SERIE_BILLETES"].ToString()//***serie_billete
                                            );
                        icant100++;
                    }
                    if (dt.Tables[1].Rows[i]["CODIGO_DESGLOSE"].ToString() == "2") // 1 billtes de 100
                    {

                        dtDetalle50.Rows.Add("2",//**codigo_desglose
                                           "BILLETES",//***denominacion
                                           "50",//***valor
                                           dt.Tables[1].Rows[i]["NUMERO_SERIE_BILLETES"].ToString()//***serie_billete
                                            );
                        icant50++;
                    }

                }
                txtNumeroBilletes100.Text = icant100.ToString();
                ViewState["serie"] = dtDetalle;
                grdSeries.DataSource = dtDetalle;
                grdSeries.DataBind();
                grdSeries.Enabled = false;
                txtNumeroBilletes100.Enabled = false;

                txtNumeroBilletes50.Text = icant50.ToString();
                ViewState["serie50"] = dtDetalle50;
                grdSeries50.DataSource = dtDetalle50;
                grdSeries50.DataBind();
                grdSeries50.Enabled = false;
                txtNumeroBilletes50.Enabled = false;

                txtCedulaPersonaRealzaTransa.Text = dt.Tables[2].Rows[0]["CEDULA_REALIZA_TRANSA"].ToString();
                txtNombreRealizaTransa.Text = dt.Tables[2].Rows[0]["NOMBRE_REALIZA_TRANSA"].ToString();

                for (int i = 0; i < dt.Tables[3].Rows.Count; i++)
                {
                    for (int j = 0; j < 12; j++)
                    {
                        if (((TextBox)grdBilletes.Rows[j].FindControl("txtCodigo")).Text == dt.Tables[3].Rows[i]["CODIGO_DESGLOSE"].ToString())
                        {
                            ((TextBox)grdBilletes.Rows[j].FindControl("txtCantidad")).Text = dt.Tables[3].Rows[i]["EFEC_CANTIDAD"].ToString();
                        }
                    }
                }

                for (int k = 0; k < dt.Tables[4].Rows.Count; k++)
                {
                    ((DropDownList)grdCheques.Rows[k].FindControl("cmbPE")).SelectedValue = dt.Tables[4].Rows[k]["PECH_CODIGO"].ToString();
                    ((DropDownList)grdCheques.Rows[k].FindControl("cmbBancos")).SelectedValue = dt.Tables[4].Rows[k]["CODIGO_BANCO"].ToString();
                    ((TextBox)grdCheques.Rows[k].FindControl("txtNumCheque")).Text = dt.Tables[4].Rows[k]["NUMERO_CHEQUE"].ToString();
                    ((TextBox)grdCheques.Rows[k].FindControl("txtNumCuenta")).Text = dt.Tables[4].Rows[k]["NUMERO_CUENTA"].ToString();
                    ((TextBox)grdCheques.Rows[k].FindControl("txtValor")).Text = dt.Tables[4].Rows[k]["VALOR"].ToString();

                    AddNewRowToGrid("NEW");
                }

                DataSet ds = (new clsCaja((objGeneral)Session["servidor"]))._DatosReverso(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                            txtNumTransaccion.Text, txtCodigoTRX.Text, txtConceptoTRX.Text,
                                                                            out sError);
                if (sError.Length != 0)
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS REVERSO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS REVERSO");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                txtCodigoTRX.Enabled = true;
                cmbCodigoTRX.Enabled = true;

                txtConceptoTRX.Enabled = true;
                cmbConceptoTRX.Enabled = true;

                LinkButton1.Enabled = true;

                cmdAceptarTransaccion.Enabled = false;
                btnSoliReverso.Enabled = false;

                if (ds.Tables[0].Rows[0]["muestra_campo"].ToString() == "S")
                {

                    divReverso.Visible = true;
                    txtObservacionesRerverso.Text = ds.Tables[0].Rows[0]["observacion_reversa"].ToString();

                    /*cmbConceptoTRX.DataSource = null;
                    cmbConceptoTRX.DataBind();

                    cmbCodigoTRX.SelectedValue = ds.Tables[0].Rows[0]["CodTransaRev"].ToString();
                    txtCodigoTRX.Text = cmbCodigoTRX.SelectedValue;

                    cmbCodigoTRX_SelectedIndexChanged(null, null);

                    DataSet dsConcepTRX = (new clsInformacion((objGeneral)Session["servidor"]))._listaConceptos(txtCodigoMoneda.Text, txtCodigoTRX.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
                    if (sError.Length == 0)
                    {
                        cmbConceptoTRX.DataTextField = "descripcion";
                        cmbConceptoTRX.DataValueField = "codigo_concepto_ot";
                        cmbConceptoTRX.DataSource = dsConcepTRX.Tables[0];
                        cmbConceptoTRX.DataBind();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sError, "ERROR : CONCEPTOS REVERSO");
                        return;
                    }

                    cmbConceptoTRX.SelectedValue = ds.Tables[0].Rows[0]["CodConcepRev"].ToString();
                    txtConceptoTRX.Text = cmbConceptoTRX.SelectedValue;*/

                    lblEstado.Text = ds.Tables[0].Rows[0]["Desc_Estado"].ToString();

                    txtCodigoTRX.Enabled = false;
                    cmbCodigoTRX.Enabled = false;

                    txtConceptoTRX.Enabled = false;
                    cmbConceptoTRX.Enabled = false;

                    LinkButton1.Enabled = false;

                    if (lblEstado.Text == "APROBADO")
                    {
                        cmdAceptarTransaccion.Enabled = true;
                        btnSoliReverso.Enabled = false;
                    }

                    if (lblEstado.Text == "SIN PROCESO")
                    {
                        btnSoliReverso.Enabled = true;
                    }
                }
                else
                    divReverso.Visible = false;


                lblEtiquetaNumTRX.Visible = false;
                txtNumeroTransaccion.Visible = false;
                txtNumeroTransaccion.Text = "";

                if (dt.Tables[0].Rows[0]["TIENE_DESGLOSE"].ToString() == "S")
                {
                    lblEtiquetaNumTRX.Visible = true;
                    txtNumeroTransaccion.Visible = true;
                }

                txtNumeroTransaccion.Text = dt.Tables[0].Rows[0]["NUMERO_TRANSAC"].ToString();
                txtEfectivo.Text = dt.Tables[0].Rows[0]["movi_total_efec"].ToString();

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "CALCULAR", "concatenar();", true);

                modo.Text = "b";
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }
    protected void grdCheques_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            DataTable dt = (DataTable)ViewState["CurrentTable"];
            dt.Rows.RemoveAt(rowNum);
            ViewState["CurrentTable"] = dt;
            AddNewRowToGrid(rowNum.ToString());
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:NewFila();</script>", false);
            ModalPopupExtender2.Show();
        }
    }
    protected void cmdImprimirTrans_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("La Transaccion Numero: " + txtNumTransaccion.Text + " Desea Imprimir la Transsaccion", "Transacciones");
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
           // lblMensajeDesgloseEfec.Text = "Exception : SALIR DESGLOSE <br>" + ex;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SALIR DESGLOSE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesgloseEfec.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : SALIR DESGLOSE" +ex;

                return;
            }
            else
            {

                lblMensajeDesgloseEfec.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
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

                        lblMensajeDesglose.Text = "El Número de Billetes no puede ser menor al Número ingresado en el Desglose.";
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
                        return;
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
                    return;
                }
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
            #endregion
        }
        catch (Exception ex)
        {
            //lblMensajeDesglose.Text = "Exception : GENERAR REGISTROS BILLETES $100.00 <br>" + ex;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR REGISTROS BILLETES $100", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesglose.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : GENERAR REGISTROS BILLETES $100.00" + ex;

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

    protected void btnRegistrarBilletes_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtDetalle = (DataTable)ViewState["serie"];
            DataTable dtDetalle50 = (DataTable)ViewState["serie50"];
            int sValor = 100, sSuma = 0;
            int sValor50 = 50, sSuma50 = 0;

            if (modo.Text != "b")
            {
                if (cmbCodigoTRX.SelectedValue == "2")//*******Solo cuando es un Ingreso.
                {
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

                    lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                    ViewState["serie"] = dtDetalle;
                    grdSeries.DataSource = dtDetalle;
                    grdSeries.DataBind();
                    lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                    #region billetes 50
                    //if (grdSeries50.Rows.Count == 0)
                    {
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
                    }
                    #endregion

                    ModalPopupExtender6.Show();
                }
                else
                {
                    OKMessageBox1.ShowMessage("Solo se debe registrar los Billetes de 100 o 50 dolares cuando es un Ingreso.");
                }
            }
            else
            {
                ModalPopupExtender6.Show();
            }
        }
        catch (Exception ex)
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REGISTRO BILLETES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REGISTRO BILLETES");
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
            //txtNumeroBilletes100.Text = null;
            //txtNumeroBilletes50.Text = null;
            if (modo.Text != "b")
            {
                for (int i = 0; i < grdSeries.Rows.Count; i++)
                {
                    if (((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text.Length == 0)
                    {
                        lblMensajeDesglose.Text = "Tiene que Ingresar la Serie de todos los Billetes...";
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

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "CALCULA", "botonok();", true);
            }
        }
        catch (Exception ex)
        {
            //lblMensajeDesglose.Text = "Exception : REGISTRO SERIE <br>" + ex;
            ModalPopupExtender6.Show();
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REGISTRO SERIE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesglose.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : REGISTRO SERIE "+ex;

                return;
            }
            else
            {

                lblMensajeDesglose.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }

    protected void btnBuscarTransacciones_Click(object sender, EventArgs e)
    {
        try
        {
            txtFechaInicio_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaInicio.Text);
        }
        catch { }
        try
        {
            txtFechaFinal_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaFinal.Text);
        }
        catch { }
        DataSet dt = (new clsCaja((objGeneral)Session["servidor"])).CargarP_LISTA_TRANSACCIONES_OT(
                    ((objUsario)Session["usuarios"]).SCodigoEmp, txtCodigoMoneda.Text,
                    txtFechaInicio_CalendarExtender.SelectedDate.Value.ToString(clsVariables.SFormatoFecha),
                    txtFechaFinal_CalendarExtender.SelectedDate.Value.ToString(clsVariables.SFormatoFecha), ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser, out sError);
        grdBusqueda.DataSource = dt.Tables[0];
        grdBusqueda.DataBind();
        ModalPopupExtender5.Show();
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
           // lblMensajeDesglose.Text = "Exception : GENERAR REGISTROS BILLETES 50 <br>" + ex;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR REGISTROS BILLETES 50", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesglose.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : GENERAR REGISTROS BILLETES 50 " + ex;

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

    #region REVERSO
    protected void btnSoliReverso_Click(object sender, EventArgs e)
    {
        string sPV_Error;

        try
        {
            if (txtNumTransaccion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar una transacción.");
                return;
            }

            if (txtObservacionesRerverso.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones del reverso.");
                return;
            }

            if ((new clsCaja((objGeneral)Session["servidor"])).SolicitaReversoOT(((objUsario)Session["usuarios"]).SCodigoEmp, txtNumTransaccion.Text,
                                                               txtObservacionesRerverso.Text, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    btnSoliReverso.Enabled = false;
                    OKMessageBox1.ShowMessage("La solicitud se realizo exitosamente.");
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : SOLICITAR REVERSO", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : SOLICITAR REVERSO");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SOLICITAR REVERSO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SOLICITAR REVERSO");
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

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

       
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SOLICITAR REVERSO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SOLICITAR REVERSO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    #endregion
}