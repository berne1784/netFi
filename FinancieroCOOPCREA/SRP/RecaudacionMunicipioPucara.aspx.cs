using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatosSRP;
using CapaDeValidacion;
using Neodynamic.SDK.Web;

public partial class SRP_RecaudacionMunicipioPucara : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string PRINTER_COMMANDS = "-PrinterCommands";
    const string CODIGO_OPCION = "SRP_RE_MUNI_PUCARA";
    protected void Page_Load(object sender, EventArgs e)
    {
        preparaImpresionComandos();

        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            TabContainer1.ActiveTabIndex = 0;

            //Listar Detalle Rubro
            listarDetalleRubro();
        }
    }

    void listarDetalleRubro()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUser = (objUsario)Session["usuarios"];
        DataSet ds = null;
        string sError = "";

        try
        {
            ds = (new clsSRP(objGen)).ListarRubrosPucara(out sError);
            if (sError.Trim().Length == 0)
            {
                grdDetalle.DataSource = ds.Tables[0];
                grdDetalle.DataBind();
            }
            else
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA DETALLE RUBRO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA DETALLE RUBRO");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA DETALLE RUBRO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA DETALLE RUBRO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void cargarDatosCabecera(string Id)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objuser = (objUsario)Session["usuarios"];
        DataSet ds = null;
        string sError = "";

        try
        {
            ds = (new clsSRP(objGen)).CargarDatosCabeceraPucara("1", Id, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    txtNombre.Text = ds.Tables[0].Rows[0]["NOMBRES"].ToString();
                    txtCodSocio.Text = ds.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();
                    txtTelefono.Text = ds.Tables[0].Rows[0]["telefono"].ToString();
                    txtEmail.Text = ds.Tables[0].Rows[0]["EMAIL"].ToString();
                    txtValComision.Text = ds.Tables[0].Rows[0]["ValorComision"].ToString();

                    if (ds.Tables[0].Rows[0]["ES_SOCIO"].ToString().Equals("S"))
                    {
                        rdSocio.SelectedValue = "S";
                    }
                    else
                    {
                        rdSocio.SelectedValue = "N";
                    }
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS CABECERA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS CABECERA");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS CABECERA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS CABECERA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void cargarDatosAnulacion()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objuser = (objUsario)Session["usuarios"];
        DataSet ds = null;
        string sError = "";

        try
        {
            ds = (new clsSRP(objGen)).CargarRecaudacionDiariaPucara("1", out sError);

            if (sError.Length == 0)
            {
                grdAnulacion.DataSource = ds.Tables[0];
                grdAnulacion.DataBind();
            }
            else
            {
          
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS ANULACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS ANULACION");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS ANULACION", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS ANULACION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void cargarDatosReimpresion()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objuser = (objUsario)Session["usuarios"];
        DataSet ds = null;
        string sError = "";

        try
        {
            ds = (new clsSRP(objGen)).CargarRecaudacionDiariaPucara("1", out sError);

            if (sError.Length == 0)
            {
                grdReimpresionPagos.DataSource = ds.Tables[0];
                grdReimpresionPagos.DataBind();
            }
            else
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS REIMPRESION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS REIMPRESION");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS REIMPRESION", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS REIMPRESION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    protected void txtId_OnTextChanged(object sender, EventArgs e)
    {
        //if (txtId.Text != null)
        string sMensajeError;

        if (ddlTipoIdentificacion.SelectedValue =="05" || ddlTipoIdentificacion.SelectedValue == "04") 
        {
            string sValidaCedula = (new clsValidacion()).ValidaCedulaRUC(txtId.Text, ((objGeneral)Session["servidor"]), out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, "VALIDA IDENTIFICACION");
                return;
            }
            cargarDatosCabecera(txtId.Text);
        }


            
    }
    protected void btnCargarRecDiaria_OnClick(object sender, EventArgs e)
    {
        cargarDatosAnulacion();

    }

    void sumarTotalesRubros()
    {
        Decimal suma = 0;

        for (int i = 0; i < grdDetalle.Rows.Count; i++)
        {
            if (((TextBox)grdDetalle.Rows[i].FindControl("txtValGrdDetalle")).Enabled)
            {
                suma += Convert.ToDecimal(((TextBox)grdDetalle.Rows[i].FindControl("txtValGrdDetalle")).Text);
            }
        }

        txtTotalRubros.Text = Convert.ToDecimal(Convert.ToString(suma)).ToString("######.00");

        if (txtValComision.Text.Length > 0)
        {
            txtTotalPagar.Text = Convert.ToString(Convert.ToDecimal(txtValComision.Text) + Convert.ToDecimal(txtTotalRubros.Text));
        }
        else
        {
            OKMessageBox1.ShowMessage("Debe Cargar los datos de la cabecera...");
            txtTotalRubros.Text = "";
            return;
        }

    }

    protected void txtValGrdDetalle_OnTextChanged(object sender, EventArgs e)
    {
        sumarTotalesRubros();
    }
    protected void grdDetalle_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "editar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                ((TextBox)grdDetalle.Rows[rowNum].FindControl("txtValGrdDetalle")).Enabled = true;

            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : EDITAR DETALLE", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : EDITAR DETALLE");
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

    protected void btnGrabar_OnClick(object sender, EventArgs e)
    {
        string sPVerror, sError, sNumPago;

        if (Convert.ToDecimal(txtTotalRubros.Text.Equals("") ? "0" : txtTotalRubros.Text) > 0 && Convert.ToDecimal(txtTotalPagar.Text.Equals("") ? "0" : txtTotalPagar.Text) > 0)
        {
            grabarRecaudacionPucara(out sNumPago, out sPVerror, out sError);
            if (sError.Length == 0)
            {
                if (sPVerror.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Datos grabados exitosamente.");
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GRABAR RECAUDACION", sPVerror, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR RECAUDACION");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR RECAUDACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR RECAUDACION");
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
            OKMessageBox1.ShowMessage("No ha ingresado ningun rubro!");
        }

        limpiarCampos();
    }

    void grabarRecaudacionPucara(out string sNumPago, out string sPVError, out string sError)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUser = (objUsario)Session["usuarios"];
        bool r = true;
        sPVError = ""; sError = "";
        sNumPago = "";

        DataTable dtDetalle = new DataTable();
        dtDetalle.Columns.Add("CodRubro");
        dtDetalle.Columns.Add("DescRubro");
        dtDetalle.Columns.Add("ValorRubro");

        for (int i = 0; i < grdDetalle.Rows.Count; i++)
        {
            if (Convert.ToDecimal(((TextBox)grdDetalle.Rows[i].FindControl("txtValGrdDetalle")).Text) > 0)
            {
                DataRow dtFila = dtDetalle.NewRow();
                dtFila["CodRubro"] = ((Label)grdDetalle.Rows[i].FindControl("lblCodGrdDetalle")).Text;
                dtFila["DescRubro"] = ((Label)grdDetalle.Rows[i].FindControl("lblDescGrdDetalle")).Text;
                dtFila["ValorRubro"] = ((TextBox)grdDetalle.Rows[i].FindControl("txtValGrdDetalle")).Text;

                dtDetalle.Rows.Add(dtFila);
            }
        }

        try
        {
            r = (new clsSRP(objGen)).GrabarRecaudacionPucara("1",
                                                                 objUser.SCodSuc,
                                                                 txtCodSocio.Text,
                                                                 txtId.Text,
                                                                 txtNombre.Text,
                                                                 rdSocio.SelectedValue,
                                                                 txtClaveCatastral.Text,
                                                                 txtTotalRubros.Text,
                                                                 txtValComision.Text,
                                                                 txtTotalPagar.Text,
                                                                 txtTelefono.Text,
                                                                 txtEmail.Text,
                                                                 objUser.SCodigoUser,
                                                                 txtCedPersonaTran.Text,
                                                                 txtNomPersonaTran.Text,
                                                                 ddlTipoIdentificacion.SelectedValue,
                                                                 out sNumPago,
                                                                 out sPVError, out sError,
                                                                 dtDetalle);

            //Para la impresion
            lblNumPago.Text = sNumPago;

            SINOMessageBox2.ShowMessage("Desea Imprimir el Comprobante?");
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABAR RECAUDACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GRABAR RECAUDACION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb_SI2ButtonPressed(object sender, EventArgs e)
    {
        ImprimirComprobante();
    }

    void limpiarCampos()
    {
        txtClaveCatastral.Text = null;
        txtId.Text = null;
        txtNombre.Text = null;
        txtCodSocio.Text = null;
        txtTelefono.Text = null;
        txtEmail.Text = null;
        txtNomPersonaTran.Text = null;
        txtCedPersonaTran.Text = null;

        listarDetalleRubro();
        txtValComision.Text = null;
        txtTotalPagar.Text = null;
        txtTotalRubros.Text = null;
    }

    protected void TabContainer1_ActiveTabChanged(object sender, EventArgs e)
    {
        if (TabContainer1.ActiveTabIndex.ToString() == "1")
        {
            cargarDatosAnulacion();
        }

        if (TabContainer1.ActiveTabIndex.ToString() == "2")
        {
            cargarDatosReimpresion();
        }
    }

    protected void grdAnulacion_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.Equals("anular"))
        {
            try
            {
                lblNumFilaAnulacion.Text = e.CommandArgument.ToString();
                int rowNum = int.Parse(lblNumFilaAnulacion.Text);

                string numPago = ((Label)grdAnulacion.Rows[rowNum].FindControl("lblPagoGrdAnulacion")).Text;


                SINOMessageBox1.ShowMessage("Desea anular el pago # " + numPago + "?");


            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ANULACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ANULACION");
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

    void omb_SI1ButtonPressed(object sender, EventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUser = (objUsario)Session["usuarios"];

        string sError, sPVerror;
        bool r = true;

        int rowNum = int.Parse(lblNumFilaAnulacion.Text);

        string numPago = ((Label)grdAnulacion.Rows[rowNum].FindControl("lblPagoGrdAnulacion")).Text;

        try
        {
            r = (new clsSRP(objGen)).AnularPagoRecaudadoPucara("1", objUser.SCodigoUser, numPago, out sPVerror, out sError);

            if (r && sError.Length == 0)
            {
                if (sPVerror.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Pago Anulado exitosamente.");
                    cargarDatosAnulacion();
                }
                else
                {
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ANULAR PAGO RECAUDACION", sPVerror, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ANULAR PAGO RECAUDACION");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ANULAR PAGO RECAUDACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ANULAR PAGO RECAUDACION");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ANULAR PAGO RECAUDACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ANULAR PAGO RECAUDACION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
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

    r2d2 r = new r2d2();

    clsTexto t = new clsTexto();

    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
    }

    void ImprimirComprobante()
    {

        /*
         * Datos Impresion         
         */
        string sError;
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet ds = null;
        try
        {
            ds = (new clsSRP(objGen)).DatosImpresionPucara("1", lblNumPago.Text, out sError);

            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS IMPRESION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS IMPRESION");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS IMPRESION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS IMPRESION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        /*
         * Fin Datos Impresion         
         */

        try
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

            s = ("    " + obj.SNomEmp);
            L.Add(s);

            s = (" PAGO DE TITULOS MUNICIPALES");
            L.Add(s);

            s = (" Clave Catastral: " + ds.Tables[0].Rows[0]["CLAVE_CATASTRAL"].ToString());
            L.Add(s);

            s = (" Identificacion: " + ds.Tables[0].Rows[0]["IDENTIFICACION"].ToString());
            L.Add(s);

            s = (" Nombres: " + ds.Tables[0].Rows[0]["NOMBRES"].ToString());
            L.Add(s);

            s = (" E-mail: " + ds.Tables[0].Rows[0]["EMAIL"].ToString());
            L.Add(s);

            s = ("");
            L.Add(s);

            s = (" DETALLE DE RUBROS");
            L.Add(s);

            s = ("   ___________________________________________________________");
            L.Add(s);
            s = "  |  CODIGO  | DESCRIPCION                  |    VALOR      |";
            L.Add(s);
            //s = ("  |             |                              |_______________|");
            //L.Add(s);

            for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
            {
                s = "  |";
                s += ds.Tables[1].Rows[i]["CODIGO"].ToString().Length > (int)10 ? ds.Tables[1].Rows[i]["CODIGO"].ToString().PadRight(10) : ds.Tables[1].Rows[i]["CODIGO"].ToString().PadRight(10);
                s += "|";
                s += ds.Tables[1].Rows[i]["DESCRIPCION"].ToString().Length > (int)30 ? ds.Tables[1].Rows[i]["DESCRIPCION"].ToString().Substring(0, 30).PadRight(30) : ds.Tables[1].Rows[i]["DESCRIPCION"].ToString().PadRight(30);
                s += "|" + Convert.ToDecimal(ds.Tables[1].Rows[i]["VALOR"].ToString()).ToString("###,###.00").PadLeft(15) + "|";
                L.Add(s);
            }

            s = ("   ___________________________________________________________");
            L.Add(s);

            s = ("  TOTAL RUBROS ====>   " + Convert.ToDecimal(ds.Tables[0].Rows[0]["TOTAL_RUBROS"].ToString()).ToString("###,###.00").PadLeft(15) + "|");
            L.Add(s);
            s = ("  COMISION     ====>   " + Convert.ToDecimal(ds.Tables[0].Rows[0]["COMISION"].ToString()).ToString("###,###.00").PadLeft(15) + "|");
            L.Add(s);
            s = ("  TOTAL        ====>   " + Convert.ToDecimal(ds.Tables[0].Rows[0]["TOTAL"].ToString()).ToString("###,###.00").PadLeft(15) + "|");
            L.Add(s);
            //s = ("  |_____________|______________________________|_______________|");

            s = ("");
            L.Add(s);

            s = (" Fecha de pago: " + System.DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt"));
            L.Add(s);

            s = "";
            L.Add(s);

            s = "";
            L.Add(s);

            s = ("     __________________________");
            L.Add(s);
            s = ("             Cajero(a) ---");
            L.Add(s);
            s = ("            " + obj.SNomApe);
            L.Add(s);

            s = ("    ");
            L.Add(s);

            s = ("    ");
            L.Add(s);
            s = "";
            L.Add(s);

            s = (" ~~~~~GRACIAS POR SU PAGO~~~~~");
            L.Add(s);

            agregarTexto(L);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR COMPROBANTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR COMPROBANTE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void ibImprime_Click(object sender, EventArgs e)
    {
        ImprimirComprobante();
    }

    protected void grdReimpresionPagos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.Equals("reimprimir"))
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                lblNumPago.Text = ((Label)grdReimpresionPagos.Rows[rowNum].FindControl("lblPagoGrdReimpresion")).Text;

                ImprimirComprobante();
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REIMPRIMIR DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REIMPRIMIR DETALLE");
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

    protected void ddlTipoIdentificacion_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (Convert.ToDecimal(ddlTipoIdentificacion.SelectedValue) == 07)
        {

            txtId.Text = "9999999999999";
            txtNombre.Text = "CONSUMIDOR FINAL";
            txtCodSocio.Text = "0";
            rdSocio.SelectedValue = "N";
            txtTelefono.Text = "";
            txtEmail.Text = "";
        }
        else
        {
            txtId.Text = null;
            txtNombre.Text = null;
            txtCodSocio.Text = null;
            rdSocio.SelectedValue = "N";
            txtTelefono.Text = null;
            txtEmail.Text = null;
        }

    }

	protected void txtNombre_TextChanged(object sender, EventArgs e)
	{
        if (txtNombre.Text.Length < 4)
        {
            OKMessageBox1.ShowMessage("Ingresar un Nombre Correcto..." );
            txtNombre.Text = "";
            txtNombre.Focus();
        }

    }
}