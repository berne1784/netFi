using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatosSRP;
using Neodynamic.SDK.Web;
using System.Diagnostics;

public partial class SRP_SRPRecaudacionANT : System.Web.UI.Page
{
    const string PRINTER_COMMANDS = "-PrinterCommands";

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
            ds = (new clsRecaudacionANT(objGen)).ListarRubrosANT(out sError);
            if (sError.Trim().Length == 0)
            {
                grdDetalle.DataSource = ds.Tables[0];
                grdDetalle.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage("Error Listar Detalle Rubro: " + sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Error Excepcion: " + ex);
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
            ds = (new clsRecaudacionANT(objGen)).CargarDatosCabeceraANT("1", Id, out sError);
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
                OKMessageBox1.ShowMessage("Error cargar Datos Cabecera: " + sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Error Excepcion: " + ex);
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
            ds = (new clsRecaudacionANT(objGen)).CargarRecaudacionDiariaANT("1", out sError);

            if (sError.Length == 0)
            {
                grdAnulacion.DataSource = ds.Tables[0];
                grdAnulacion.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage("Error Cargar Datos Anulacion: " + sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Error Excepcion Cargar Datos Anulacion: " + ex);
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
            ds = (new clsRecaudacionANT(objGen)).CargarRecaudacionDiariaANT("1", out sError);

            if (sError.Length == 0)
            {
                grdReimpresionPagos.DataSource = ds.Tables[0];
                grdReimpresionPagos.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage("Error Cargar Datos Reimpresion: " + sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Error Excepcion Cargar Datos Reimpresion: " + ex);
        }
    }

    protected void txtId_OnTextChanged(object sender, EventArgs e)
    {
        if (txtId.Text != null)
            cargarDatosCabecera(txtId.Text);
    }
    protected void btnCargarRecDiaria_OnClick(object sender, EventArgs e)
    {
        cargarDatosAnulacion();

    }

    private void sumarTotalesRubros(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        Decimal suma = 0;

        try
        {
            for (int i = 0; i < grdDetalle.Rows.Count; i++)
            {
                if (((CheckBox)grdDetalle.Rows[i].FindControl("chkSeleccionaPend")).Checked == true)
                {
                    suma += Convert.ToDecimal(((Label)grdDetalle.Rows[i].FindControl("lblValorGrdDetalle")).Text);
                    grdDetalle.Rows[i].BackColor = System.Drawing.Color.Yellow;
                }
                else
                {
                    grdDetalle.Rows[i].BackColor = System.Drawing.Color.White;
                }
               
            }

            txtTotalRubros.Text = Convert.ToDecimal(Convert.ToString(suma)).ToString("######.00");

            if (txtValComision.Text.Length > 0)
            {
                txtTotalPagar.Text = Convert.ToString(Convert.ToDecimal(txtValComision.Text) + Convert.ToDecimal(txtTotalRubros.Text));
            }
            else
            {
                for (int i = 0; i < grdDetalle.Rows.Count; i++)
                    ((CheckBox)grdDetalle.Rows[i].FindControl("chkSeleccionaPend")).Checked = false;

                sMensajeError = "Debe Cargar los datos de la cabecera...";
                txtTotalRubros.Text = "";
                return;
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

            sEtiqueta = "Exception : SUMA RUBROS";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void btnGrabar_OnClick(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta, sNumPago;

        if (Convert.ToDecimal(txtTotalRubros.Text.Equals("") ? "0" : txtTotalRubros.Text) > 0 && Convert.ToDecimal(txtTotalPagar.Text.Equals("") ? "0" : txtTotalPagar.Text) > 0)
        {
            grabarRecaudacionPucara(out sNumPago, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {

                SINOMessageBox2.ShowMessage("La recaudación se guardó exitosamente. ¿Desea Imprimir el Comprobante?");
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("No ha ingresado ningun rubro!");
        }

        limpiarCampos();
    }

    void grabarRecaudacionPucara(out string sNumPago, out string sMensajeError, out string sEtiqueta)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUser = (objUsario)Session["usuarios"];
        bool r = true;
        sMensajeError = ""; sEtiqueta = "";
        sNumPago = "";

        string sPVError, sError;

        DataTable dtDetalle = new DataTable();
        dtDetalle.Columns.Add("CodRubro");
        dtDetalle.Columns.Add("DescRubro");
        dtDetalle.Columns.Add("ValorRubro");

        for (int i = 0; i < grdDetalle.Rows.Count; i++)
        {
            if (((CheckBox)grdDetalle.Rows[i].FindControl("chkSeleccionaPend")).Checked == true)
            {
                DataRow dtFila = dtDetalle.NewRow();

                dtFila["CodRubro"] = ((Label)grdDetalle.Rows[i].FindControl("lblCodGrdDetalle")).Text;
                dtFila["DescRubro"] = ((Label)grdDetalle.Rows[i].FindControl("lblDescGrdDetalle")).Text;
                dtFila["ValorRubro"] = ((Label)grdDetalle.Rows[i].FindControl("lblValorGrdDetalle")).Text;

                dtDetalle.Rows.Add(dtFila);
            }
        }

        try
        {
            r = (new clsRecaudacionANT(objGen)).GrabarRecaudacionANT("1",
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
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    //Para la impresion
                    lblNumPago.Text = sNumPago;
                }
                else
                {
                    sEtiqueta = "MENSAJE BD : GUARDAR RECAUDACIÓN";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR RECAUDACIÓN";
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

            sEtiqueta = "Exception : GUARDAR RECAUDACIÓN";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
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
                OKMessageBox1.ShowMessage("Excepcion Anulacion: " + ex);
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
            r = (new clsRecaudacionANT(objGen)).AnularPagoRecaudadoANT("1", objUser.SCodigoUser, numPago, out sPVerror, out sError);

            if (r && sError.Length == 0)
            {
                if (sPVerror.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Pago Anulado exitosamente.");
                    cargarDatosAnulacion();
                }
                else
                {
                    OKMessageBox1.ShowMessage("Error BD: Anular Pago Recaudacion: " + sPVerror);
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Error Anular Pago Recaudacion: " + sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Excepcion Anular Pago Recaudacion: " + ex);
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
            ds = (new clsRecaudacionANT(objGen)).DatosImpresionANT("1", lblNumPago.Text, out sError);

            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage("Error Cargar Datos Impresion: " + sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Excepcion Cargar Datos Impresion: " + ex);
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

            s = (" PAGO DE AGENCIA NACIONAL DE TRANSITO");
            L.Add(s);

            s = (" Codigo: " + ds.Tables[0].Rows[0]["CODIGO_IDENTIFICADOR"].ToString());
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
            OKMessageBox1.ShowMessage(ex.Message, "Exception : IMPRIMIR COMPROBANTE");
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
                OKMessageBox1.ShowMessage("Excepcion Reimprimir Detalle: " + ex);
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

    protected void chkSeleccionaPend_CheckedChanged(object sender, EventArgs e)
    {
        string sMensajeError = "", sEtiqueta = "";

        sumarTotalesRubros(out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
        }
    }
}