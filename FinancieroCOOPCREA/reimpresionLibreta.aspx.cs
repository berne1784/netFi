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
    const string CODIGO_OPCION = "C15_F_CAJ13_RL";
    protected void Page_Load(object sender, EventArgs e)
    {

        preparaImpresionNeo();

        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        OKCartolaCabecera.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(ombCartolaCabecera_OkButtonPressed);
        OKCartolaCara1.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(ombCartolaCara1_OkButtonPressed);
        OKCartolaCara2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(ombCartolaCara2_OkButtonPressed);


        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");


        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dti = (new clsInformacion(objGen)).CargarMonedaTipo(objUse.SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                cmbMoneda.DataSource = dti.Tables[0];
                cmbMoneda.DataTextField = "descripcion_moneda";
                cmbMoneda.DataValueField = "CODIGO_MONEDA";
                cmbMoneda.DataBind();
                cmbMoneda_TextChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: CARGAR MONEDA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: MONEDA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataSet dtj = (new clsInformacion(objGen)).CargarProducto(objUse.SCodigoUser, txtMoneda0.Text, "1", objUse.SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                cmbProducto.DataSource = dtj.Tables[0];
                cmbProducto.DataTextField = "DESCRIPCION";
                cmbProducto.DataValueField = "CODIGO_PRODUCTO";
                cmbProducto.DataBind();
                cmbProducto_TextChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: CARGAR PRODUCTO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: PRODUCTO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            txtCuenta2.Attributes.Add("readonly", "readonly");
            txtOriCuenta1.Attributes.Add("readonly", "readonly");
            txtOriCuenta2.Attributes.Add("readonly", "readonly");
            txtOriCuenta3.Attributes.Add("readonly", "readonly");
            txtOriCuenta4.Attributes.Add("readonly", "readonly");
            txtNumLibreta.Attributes.Add("readonly", "readonly");
            txtNumeroCliente.Attributes.Add("readonly", "readonly");
            txtCliente.Attributes.Add("readonly", "readonly");
            txtId.Attributes.Add("readonly", "readonly");
            txtSinomCuen.Attributes.Add("readonly", "readonly");
            txtBenefCuenta.Attributes.Add("readonly", "readonly");
            txtCedulaBenef.Attributes.Add("readonly", "readonly");
            txtEstadoCu.Attributes.Add("readonly", "readonly");
            txtEstadoCu2.Attributes.Add("readonly", "readonly");


            txtCuenta1.Focus();

            fsocio.Visible = false;
            ffirma.Visible = false;
            vegrill.Visible = false;
            treimp.Visible = false;


            txtCuenta1.Text = Request.QueryString["codSocio"];

            if (txtCuenta1.Text.Trim().Length != 0)
                txtCuenta1_TextChanged(null, null);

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
            string txtFilePath = @"c:\tmpo\ReimpLib_" + sIP + ".txt";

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
        string sIP = Guid.NewGuid().ToString();//Request.UserHostAddress;
        string fic = @"c:\tmpo\ReimpLib_" + sIP + ".txt";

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

        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val()+ '&id=" + sIP + "');</script>", false);

    }

    #region carga Combos y más

    protected void txtMoneda0_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbMoneda.SelectedValue = txtMoneda0.Text;
            cargaCuenta();
        }
        catch
        {
            txtMoneda0.Focus();
        }
    }

    protected void cmbMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            txtMoneda0.Text = cmbMoneda.SelectedValue.ToString();
            cargaCuenta();

        }
        catch
        {
            txtMoneda0.Focus();
        }
    }

    protected void cmbProducto_TextChanged(object sender, EventArgs e)
    {
        try
        {
            txtProducto.Text = cmbProducto.SelectedValue.ToString();
            cargaCuenta();
        }
        catch
        {
            txtProducto.Focus();
        }
    }

    protected void txtProducto_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbProducto.SelectedValue = txtProducto.Text;
            cargaCuenta();
        }
        catch
        {
            txtProducto.Focus();
        }
    }


    #endregion




    protected void Button1_Click(object sender, EventArgs e)
    {

        //string sPVError;
        //objUsario objUse = (objUsario)Session["usuarios"];
        //objGeneral objGen = (objGeneral)Session["servidor"];

        //ttabla1.Visible = true;
        //ttabla2.Visible = true;
        //Panel2.Visible = true;

        //DataSet dt1 = (new clsInformacion(objGen)).cargarSocioAhorro(objUse.SCodigoEmp, txtMoneda0.Text, "1", txtCliente.Text, out sError);

        //txtNumeroCuenta.Text = dt1.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();
        ////txtCliente.Text = dt1.Tables[0].Rows[0]["NOMBRES"].ToString();
        //txtId.Text = dt1.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();

        //DataSet dt = (new clsInformacion(objGen)).CargarConceptosTRX(objUse.SCodigoUser, txtProducto.Text, txtMoneda0.Text, "1", cmbCodigoTRX.SelectedValue.ToString(), objUse.SCodigoEmp, out sError);
        //cmbConceptoTRX.DataTextField = "descripcion";
        //cmbConceptoTRX.DataValueField = "codigo_concepto";
        //cmbConceptoTRX.DataSource = dt.Tables[0];
        //cmbConceptoTRX.DataBind();
        //cmbConceptoTRX_SelectedIndexChanged(null, null);

        ////carga cuentas
        //dt1 = (new clsInformacion(objGen)).cargarCuentasSocioAhorro(objUse.SCodigoEmp, txtMoneda0.Text, txtNumeroCuenta.Text, out sError, out sPVError);
        //grdCuentasSocio.DataSource = dt1.Tables[0];
        //grdCuentasSocio.DataBind();

        //for (int i = 0; i < grdCuentasSocio.Rows.Count; i++)
        //{
        //    if (grdCuentasSocio.Rows[i].Cells[2].Text.Equals("AHORRO PROGRAMADO"))
        //    {
        //        DropDownList box2 = (DropDownList)grdCuentasSocio.Rows[i].Cells[6].FindControl("ddlCuentaDC");
        //        box2.SelectedIndex = 2;
        //        break;
        //    }
        //}
        ////carga datos contrato
        //dt1 = (new clsInformacion(objGen)).cargarActividadProducto(objUse.SCodigoEmp, txtMoneda0.Text, out sError);
        //ddlPeriodo.DataSource = dt1.Tables[1];
        //ddlPeriodo.DataTextField = "DESCRIPCION";
        //ddlPeriodo.DataValueField = "CODIGO";
        //ddlPeriodo.DataBind();

        //dpFInicial.CalendarDate = System.DateTime.Now;
        //calcular1();

        ////carga Ahorros anteriores si los tiene el socio

        //dt1 = null;
        //dt1 = (new clsInformacion(objGen)).seleccionaAhorroProgramado(objUse.SCodigoEmp, txtNumeroCuenta.Text, out sError);
        //grdListaAhorros.DataSource = dt1.Tables[0];
        //grdListaAhorros.DataBind();
        //cmdBuscaTrans.Attributes.Remove("style");
        //cmdEliminaAhorroP.Attributes.Remove("style");

        //cmdVerAmortiza.Attributes.Remove("style");
        //cmdGrabaTrans.Attributes.Remove("style");

        //blanco();
    }


    private void cargaCuenta()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt1 = (new clsInformacion(objGen)).devuelveCabeceraReimp(objUse.SCodigoEmp, txtMoneda0.Text, "1", txtProducto.Text, txtCuenta1.Text, out sError);
            //if (sError.Length == 0)
            //{
                DataTable dt = dt1.Tables[0];

                lblCanal.Text = dt1.Tables[0].Rows[0]["DESCRIPCION_CANAL"].ToString();

                if (dt1.Tables[0].Rows[0]["CANAL"].ToString() == "T")
                {
                    divCanal.Attributes.Add("style", "background-color: #b6f75d");
                    divAsignacionLibreta.Visible = true;
                    btnImprimir.Enabled = true;
                    grdTransaCheq.Enabled = true;
                }
                else
                {
                    divCanal.Attributes.Add("style", "background-color:#f7e55d");
                    divAsignacionLibreta.Visible = false;
                    btnImprimir.Enabled = false;
                    grdTransaCheq.Enabled = false;
                }

                txtCuenta2.Text = dt.Rows[0][0].ToString();
                txtOriCuenta1.Text = dt.Rows[0][1].ToString();
                txtOriCuenta2.Text = dt.Rows[0][2].ToString();
                txtOriCuenta3.Text = dt.Rows[0][3].ToString();
                txtOriCuenta4.Text = dt.Rows[0][4].ToString();

                txtNumLibreta.Text = dt.Rows[0][10].ToString();
                txtNumeroCliente.Text = dt.Rows[0][5].ToString();
                txtCliente.Text = dt.Rows[0][6].ToString();
                txtId.Text = dt.Rows[0][7].ToString();
                txtSinomCuen.Text = txtCuenta1.Text;
                txtBenefCuenta.Text = dt.Rows[0][8].ToString();
                txtCedulaBenef.Text = dt.Rows[0][9].ToString();
                txtEstadoCu.Text = dt.Rows[0][11].ToString();
                txtEstadoCu2.Text = dt.Rows[0][12].ToString();

                DataSet dt2 = (new clsInformacion(objGen)).devuelveMovimientosReimp(objUse.SCodigoEmp, txtMoneda0.Text, txtProducto.Text, txtCuenta1.Text, txtNumLibreta.Text, out sError);
                grdTransaCheq.DataSource = dt2.Tables[0];
                grdTransaCheq.DataBind();
                grdTransaCheq.Focus();

                fsocio.Visible = true;
                ffirma.Visible = true;
                vegrill.Visible = true;
                treimp.Visible = true;

                lblMensaje.Text = "";
                //if (txtNumLibreta.Text.Trim().Length == 0)
                //{

                //    OKMessageBox2.ShowMessage("Atención: Debe asignar un número de libreta.");

                //    //fsocio.Visible = false;
                //    //ffirma.Visible = false;
                //    //vegrill.Visible = false;
                //    treimp.Visible = false;
                //}
            //}
            //else
            //{
            //    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: DATOS CUENTAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            //    if (sMensajeErrorAUDI.Length == 0)
            //    {
            //        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: DATOS CUENTAS");
            //        return;
            //    }
            //    else
            //    {
            //        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
            //        return;
            //    }
            //}
        }
        catch (Exception ex)
        {
            txtCuenta2.Text = "No encontrado";

            txtOriCuenta1.Text = "";
            txtOriCuenta2.Text = "";
            txtOriCuenta3.Text = "";
            txtOriCuenta4.Text = "";

            txtNumLibreta.Text = "";
            txtNumeroCliente.Text = "";
            txtCliente.Text = "";
            txtId.Text = "";
            txtSinomCuen.Text = "";
            txtBenefCuenta.Text = "";
            txtCedulaBenef.Text = "";
            txtEstadoCu.Text = "";
            txtEstadoCu2.Text = "";

            grdTransaCheq.DataSource = null;
            grdTransaCheq.DataBind();

            fsocio.Visible = false;
            ffirma.Visible = false;
            vegrill.Visible = false;
            treimp.Visible = false;
        }
    }


    protected void txtCuenta1_TextChanged(object sender, EventArgs e)
    {
        cargaCuenta();
    }



    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        try { 
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        string sComodinIn = "";
        string sNumLineaIn = "0";
        string sComodinFi = "";
        string sNumLineaFi = "0";
        string sMensaje = "";
        string sNumLib = "";
        string sPV_Error = "";
        bool comenzo = false;

        for (int i = 0; i < grdTransaCheq.Rows.Count; i++)
        {
            TextBox box2 = (TextBox)grdTransaCheq.Rows[i].FindControl("txtImpLinea");
            string sx = box2.Text.ToUpper();

            string j = grdTransaCheq.Rows[i].Cells[10].Text;
            string li = grdTransaCheq.Rows[i].Cells[8].Text;
            sUU.Text = "0";

            if (sx.Trim().Equals("I"))
            {
                sComodinIn = "I";
                sNumLineaIn = j;
                sNumLib = li;
                comenzo = true;
            }
            else if (sx.Trim().Equals("F"))
            {
                if (comenzo)
                {
                    sComodinFi = "F";
                    sNumLineaFi = j;
                    sNumLib = li;
                    comenzo = false;
                }
                else
                    break;
            }
            else if (sx.Trim().Equals("*"))
            {
                sComodinIn = "*";
                sNumLineaIn = j;
                sNumLib = li;
                sComodinFi = "";
                sNumLineaFi = "0";
                break;
            }
            else if (sx.Trim().Equals("U"))
            {
                sComodinIn = "U";
                sNumLineaIn = j;
                sNumLib = li;
                sComodinFi = "";
                sNumLineaFi = "0";
                sUU.Text = "1";
                break;
            }
        }

        sComodinInO.Text = sComodinIn;
        sNumLineaInO.Text = sNumLineaIn;
        sComodinFiO.Text = sComodinFi;
        sNumLineaFiO.Text = sNumLineaFi;

        if (!comenzo)
        {

            DataSet dt = (new clsTransaccion(objGen)).DevuelveReimpresion(objUse.SCodigoEmp, txtMoneda0.Text, "1", txtProducto.Text, txtCuenta1.Text, objUse.SCodigoUser, txtNumLibreta.Text,
                    sNumLib, sComodinIn, sNumLineaIn, sComodinFi, sNumLineaFi, out sMensaje, out sPV_Error,out sError);

            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    lblMensaje.Text = sMensaje;
                    ViewState["cartola"] = dt;

                    bool haycabeza = false;
                    try
                    {
                        if (dt.Tables[0].Rows.Count > 0)
                        {
                            if (dt.Tables[0].Rows.Count == 1 && dt.Tables[0].Rows[0][0].ToString().Trim().Length == 0)
                                haycabeza = false;
                            else
                                haycabeza = true;
                        }
                    }
                    catch
                    {
                        haycabeza = false;
                    }


                    if (haycabeza)
                        OKCartolaCabecera.ShowMessage("Imprimir la Cabecera de la Cartola Preparar", "Cartola");
                    else
                    {
                        if (dt.Tables[1].Rows.Count > 0)
                            OKCartolaCara1.ShowMessage("Atención. !! Coloque la Libreta de forma adecuada !!  *** El sistema va imprimir la Primera Cara de la Libreta", "Cartola");
                        else
                            if (dt.Tables[2].Rows.Count > 0)
                            OKCartolaCara2.ShowMessage("Atención. !! Coloque la Libreta de forma adecuada !!  *** El sistema va imprimir la Segunda Cara de la Libreta", "Cartola");
                        else
                        {
                            if (sMensaje.Trim().Length > 0)
                            {
                                OKMessageBox1.ShowMessage(lblMensaje.Text, "Cartola");
                            }
                        }
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: DATOS IMPRESION", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: DATOS IMPRESION");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: DATOS IMPRESION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: DATOS IMPRESION");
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
            OKMessageBox1.ShowMessage("Revise los parámetros de impresión.", "Atención");


        }
        catch (Exception ex)
        { OKMessageBox1.ShowMessage("Error:" + ex); }

    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {//Otra transacción
        ScriptManager.RegisterStartupScript(this, typeof(Page), "scr00", "findPrinters();", true);

    }

    r2d2 r2d2 = new r2d2();

    #region docs imprime

    void ombCartolaCabecera_OkButtonPressed(object sender, EventArgs args)
    {
        //if (txtNumLibreta.Text.Trim().Length == 0)
        //{
        //    OKMessageBox1.ShowMessage("Atención: Debe asignar un número de libreta.");            
        //    return;
        //}

        DataSet dt = (DataSet)ViewState["cartola"];
        objUsario obj = (objUsario)Session["usuarios"];

        string s;
        List<string> L = new List<string>();
        //  s = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5);
        //  L.Add(s);

        string sValor;
        int ban = 0;
        for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
        {
            if (dt.Tables[1].Rows[i]["texto_linea"].ToString().Trim().Length == 0)
                if (i == 0)
                {
                    sValor = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5) + "  ";
                    ban = 1;
                }
                else
                    sValor = "  ";
            else
                if (i == 0)
            {
                sValor = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5) + " " + (dt.Tables[1].Rows[i]["texto_linea"].ToString());
                ban = 1;
            }
            else
                sValor = " " + (dt.Tables[1].Rows[i]["texto_linea"].ToString());

            L.Add(sValor);

            if (dt.Tables[1].Rows[i]["mensaje"].ToString().Trim().Length != 0)
                OKMessageBox1.ShowMessage("Atención. Favor Asigne otra Libreta ...");

        }
        if (ban == 1)
        {
            s = chr(27) + chr(64);
            L.Add(s);
            s = chr(27) + chr(33) + chr(0);
            L.Add(s);
        }

        agregarTexto(L);

        if (dt.Tables[2].Rows.Count > 0)
            OKCartolaCara2.ShowMessage("Atención. !! Coloque la Libreta de forma adecuada !!  *** El sistema va imprimir la Segunda Cara de la Libreta", "Cartola");


    }

    void ombCartolaCara2_OkButtonPressed(object sender, EventArgs args)
    {
        //if (txtNumLibreta.Text.Trim().Length == 0)
        //{
        //    OKMessageBox1.ShowMessage("Atención: Debe asignar un número de libreta.");
        //    return;
        //}

        DataSet dt = (DataSet)ViewState["cartola"];
        objUsario obj = (objUsario)Session["usuarios"];
        //string sParametros = "{tipo=DOS^impresora=" + obj.SImpresora + "^CodProd=" + txtProducto.Text + "^NroCta=" + txtCuenta1.Text + "^CodUsr=" + obj.SCodigoUser + "}";
        //string sParametros = "{tipo=DOS^impresora=" + obj.SImpresora + "^NroCta=" + txtCuenta1.Text + "^CodSocio=" + txtNumeroCliente.Text + "}";

        //ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:ImpReporte('http://" + r2d2.c3p0() + "/WebReport/ReimpLibreta?parametros=" + sParametros + "');</script>", false);

        string s;
        List<string> L = new List<string>();
        int ban = 0;

        try
        {

            string sValor;
            for (int i = 0; i < dt.Tables[2].Rows.Count; i++)
            {
                if (dt.Tables[2].Rows[i]["texto_linea"].ToString().Trim().Length == 0)
                    if (i == 0)
                    {
                        sValor = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5) + "  ";
                        ban = 1;
                    }
                    else
                        sValor = "  ";
                else
                 if (i == 0)
                {
                    sValor = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5) + " " + (dt.Tables[2].Rows[i]["texto_linea"].ToString());
                    ban = 1;
                }
                else
                    sValor = " " + (dt.Tables[2].Rows[i]["texto_linea"].ToString());

                L.Add(sValor);

                if (dt.Tables[2].Rows[i]["mensaje"].ToString().Trim().Length != 0)
                    OKMessageBox1.ShowMessage("Atención. Favor Asigne otra Libreta ...");
            }

            if (ban == 1)
            {
                s = chr(27) + chr(64);
                L.Add(s);
                s = chr(27) + chr(33) + chr(0);
                L.Add(s);
            }
            agregarTexto(L);

            if (lblMensaje.Text.Trim().Length != 0)
                OKMessageBox1.ShowMessage(lblMensaje.Text, "Cartola");
        }
        catch { }

    }

    void ombCartolaCara1_OkButtonPressed(object sender, EventArgs args)
    {
        //if (txtNumLibreta.Text.Trim().Length == 0)
        //{
        //    OKMessageBox1.ShowMessage("Atención: Debe asignar un número de libreta.");
        //    return;
        //}

        DataSet dt = (DataSet)ViewState["cartola"];
        objUsario obj = (objUsario)Session["usuarios"];
        //string sParametros = "{tipo=UNO^impresora=" + obj.SImpresora + "^CodProd=" + txtProducto.Text + "^NroCta=" + txtCuenta1.Text + "^CodUsr=" + obj.SCodigoUser + "}";
        //string sParametros = "{tipo=UNO^impresora=" + obj.SImpresora + "^NroCta=" + txtCuenta1.Text + "^CodSocio=" + txtNumeroCliente.Text + "}";

        //ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:ImpReporte('http://" + r2d2.c3p0() + "/WebReport/ReimpLibreta?parametros=" + sParametros + "');</script>", false);

        string s;
        List<string> L = new List<string>();

        sUU.Text = "1";

        string sValor;
        int ban = 0;
        for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
        {
            if (dt.Tables[1].Rows[i]["texto_linea"].ToString().Trim().Length == 0)
                if (i == 0)
                {
                    sValor = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5) + "  ";
                    ban = 1;
                }
                else
                    sValor = "  ";
            else
                if (i == 0)
            {
                sValor = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5) + " " + (dt.Tables[1].Rows[i]["texto_linea"].ToString());
                ban = 1;
            }
            else
                sValor = " " + (dt.Tables[1].Rows[i]["texto_linea"].ToString());

            L.Add(sValor);
            if (dt.Tables[1].Rows[i]["mensaje"].ToString().Trim().Length != 0)
                OKMessageBox1.ShowMessage("Atención. Favor Asigne otra Libreta ...");
        }
        if (ban == 1)
        {
            s = chr(27) + chr(64);
            L.Add(s);
            s = chr(27) + chr(33) + chr(0);
            L.Add(s);
        }
        agregarTexto(L);

        if (dt.Tables[2].Rows.Count > 0)
            OKCartolaCara2.ShowMessage("Atención. !! Coloque la Libreta de forma adecuada !!  *** El sistema va imprimir la Segunda Cara de la Libreta", "Cartola");

    }


    #endregion

    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
    }

    protected void cmd_Click(object sender, EventArgs e)
    {

    }

    protected void lnkbaja_Click(object sender, EventArgs e)
    {
        Response.Redirect("wcpp20-installer.exe");
    }
    protected void btnCargarLibretas_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarHistLibreta(txtMoneda0.Text, txtProducto.Text, txtCuenta1.Text, out sError);
            grdNumLibretas.DataSource = dt.Tables[0];
            grdNumLibretas.DataBind();
            ModalPopupExtender3.Show();
        }
        catch (Exception ex)
        { }

    }
    protected void grdNumLibretas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                string sNumeroLibreta = ((Label)grdNumLibretas.Rows[rowNum].FindControl("lblNumLibreta")).Text;

                DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarMovimientosLibreta(txtMoneda0.Text, txtProducto.Text, txtCuenta1.Text, sNumeroLibreta, out sError);
                txtNumLibreta.Text = sNumeroLibreta;
                grdTransaCheq.DataSource = dt.Tables[0];
                grdTransaCheq.DataBind();
            }
            catch (Exception ex)
            { }
        }
    }

    protected void btnImprimir_Click(object sender, EventArgs e)
    {
        int ii = 0;
        int ff = 0;
        int ast = 0;
        int uu = 0;

        for (int i = 0; i < grdTransaCheq.Rows.Count; i++)
        {
            TextBox box2 = (TextBox)grdTransaCheq.Rows[i].FindControl("txtImpLinea");
            string sx = box2.Text.ToUpper();

            if (sx.Trim().Equals("I"))
                ii++;
            else if (sx.Trim().Equals("F"))
                ff++;
            else if (sx.Trim().Equals("*"))
                ast++;
            else if (sx.Trim().Equals("U"))
                uu++;
        }

        //if ((ii == 0) && (ff == 0) && (ast == 0) && (uu == 0))
        //    OKMessageBox1.ShowMessage("Debe elegir una opción de impresión...", "Atención");
        //else
        //{
            if ((uu > 1) || (ii > 1) || (ff > 1) || (ast > 1))
                OKMessageBox1.ShowMessage("No se puede imprimir, hay un Indicador repetido", "Atención");
            else
            {
                SINOMessageBox1.ShowMessage("¿Desea Re-imprimir con estos parámetros?");
                //imprimir();
            }
        //}
    }

	protected void btnAsignaNumLib_Click(object sender, EventArgs e)
	{
        try
        {
            string sCodigoProd = txtProducto.Text;
            string sNumCuenta = txtCuenta1.Text;
            txtCodProdAsigLib.Text = sCodigoProd;
            txtNumCuentaAsigLib.Text = sNumCuenta;
            ModalPopupExtender2.Show();

            txtNumLibAsignada.Text = "";
            lblMensaje2.Text = "";
        }
        catch (Exception ex)
        { }
    }

    protected void bntOk11_Click(object sender, EventArgs e)
    {
        string sPVError;
        if ((new clsAsignacionCuentas((objGeneral)Session["servidor"])).GrabarAsignarNumeroLibreta(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                        txtMoneda0.Text, "1", "1", txtCodProdAsigLib.Text, txtNumeroCliente.Text, txtNumCuentaAsigLib.Text,
                                                        txtNumLibAsignada.Text, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                        ((objUsario)Session["usuarios"]).SNombreMaquina, out sPVError, out sError))
        {
            if (sPVError.Trim().Length == 0)
            {
                txtNumLibAsigna.Text = txtNumLibAsignada.Text; //este valor viene de modal y se coloca en caja de texto principal
                txtNumLibAsigna.BorderColor = System.Drawing.Color.FromArgb(69, 170, 242);
                txtNumLibAsigna.BackColor = System.Drawing.Color.FromArgb(255, 255, 102);
                txtNumLibAsigna.Font.Bold = true;
                cargaCuenta();
                ModalPopupExtender2.Hide();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: GRABAR ASIGNAR NUMERO LIBRETAS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensaje2.Text = "MENSAJE_BD: GRABAR ASIGNAR NUMERO LIBRETAS : " + sMensajeAUDI;
                    ModalPopupExtender2.Show();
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: GRABAR ASIGNAR NUMERO LIBRETAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje2.Text = "ERROR: GRABAR ASIGNAR NUMERO LIBRETAS : " + sMensajeAUDI;
                ModalPopupExtender2.Show();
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

