using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using Neodynamic.SDK.Web;
using CapaDeValidacion;

public partial class ImpresionComprobantesRetencion : System.Web.UI.Page
{
    string sError, PV_Error, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string PRINTER_COMMANDS = "-PrinterCommands";
    const string CODIGO_OPCION = "ImpresionComprobantesRetencion";
    protected void Page_Load(object sender, EventArgs e)
    {
        preparaImpresionNeo();
        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb2_OkButtonPressed);
        if (!IsPostBack)
        {        
            CargarDatos();           
        }
    }
    void omb2_OkButtonPressed(object sender, EventArgs args)
    {
        CreaRetencion();
    }
    void CargarDatos()
    {
        try
        {
            DataSet dt = (new clsCertificados((objGeneral)Session["servidor"])).CargarDatosImprimeComRetencion(((objUsario)Session["usuarios"]).SCodSuc,out sError);
            if (sError.Length == 0)
            {
                grdImpComReten.DataSource = dt.Tables[0];
                grdImpComReten.DataBind();
            }
            else
            {
                 (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS IMPRIME", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS IMPRIME");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS IMPRIME", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS IMPRIME");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GrabarRetencion()
    {
        try
        {
            if ((new clsCertificados((objGeneral)Session["servidor"])).GuardarRetencionPF(lblCodPlazo.Text, lblNPago.Text, lblNumAut.Text, lblNumComprobante.Text,
                                                                        ((objUsario)Session["usuarios"]).SCodigoUser, out PV_Error, out sError))
            {
                if (PV_Error.Length == 0)
                {
                    OKMessageBox2.ShowMessage("Datos Guardados...");

                    //lblCodPlazo.Text = null;
                    //lblNPago.Text = null;
                    //lblNumAut.Text = null;
                    //lblNumComprobante.Text = null;
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DATOS", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR DATOS");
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
        catch (Exception ex)
        {
            


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CreaRetencion()
    {
        string fecha = System.DateTime.Now.ToString("dd/MM/yyyy");
        string sComp = "";
        string sRaz = "";
        string sDir = "";
        string sCedu = "";
        string sConcep = "";

        sComp +=   "Periodo Fiscal: "+lblPerioFisAnioFecPa.Text.Trim().PadRight(45)+"Codigo Plazo: " + lblCodPlazo.Text.Trim();
        sRaz +=    "Nombre o Razón Social: "+lblNomSocioRS.Text.Trim().PadRight(38)+"Telefono:" + lblTelefo.Text.Trim();
        sDir +=    "Dirección: "+lblDireccionSocion.Text.Trim().PadRight(50)+"Fecha: " + fecha.Trim();
        sCedu +=   "C.I. / RUC : "+lblCedRuc.Text.Trim().PadRight(48)+"Oficina:" + ((objUsario)Session["usuarios"]).SNomAge.Trim();
        sConcep += "CONCEPTO: " + lblConCabecera.Text.Trim();

        List<string> L = new List<string>();
        string s;
        string ESC = "0x1B"; //ESC byte in hex notation

        s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
        L.Add(s);
        //            s = ESC + "C"+"0x43"; //HOJA DE 33 LINEAS
        //            L.Add(s);
        s = ESC + "!" + "0x04"; //LETRA CONDENSADA
        L.Add(s);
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
        s = ("" + sComp);
        L.Add(s);
        s = ("" + sRaz);
        L.Add(s);
        s = ("" + sDir);
        L.Add(s);
        s = ("" + sCedu);
        L.Add(s);
        s = ("" + sConcep);
        L.Add(s);
        s = " ";//elije recibo en TMU
        L.Add(s);
        s = ("________________________________________________________________________________________");
        L.Add(s);
        s =   "TIPO     CLASE        CONCEPTO            BASE     RENDIMIENTO  PORC.  VALOR RETENIDO  ";
        L.Add(s);
        s = ("________________________________________________________________________________________");
        L.Add(s);

        s = (lblTip.Text.Trim().PadRight(8)+" "+lblClas.Text.Trim().PadRight(7)+" "+lblConDet.Text.Trim().PadRight(24)+" "+lblBas.Text.Trim().PadRight(10)+" "+lblRen.Text.Trim().PadRight(10)+" "+lblPorcen.Text.Trim().PadRight(10)+" "+lblValRete.Text.Trim().PadRight(10));
        L.Add(s);

        s = ("________________________________________________________________________________________");
        L.Add(s); s = "\n\n";
        s = ("                                                        TOTAL RETENIDO :   "+lblValRete.Text.Trim()+"  ");
        L.Add(s);
        s = ("________________________________________________________________________________________");
        L.Add(s); s = " ";
        L.Add(s); s = " ";
        L.Add(s); s = " ";
        s = "   __________________________________                 __________________________________                 ";
        L.Add(s);
        s = "        AGENTE DE RETENCIóN                               RECEPTOR DEL COMPROBANTE                       ";
        L.Add(s);

        s = "0x0C"; //para expulsar la hoja.
        L.Add(s);
        agregarTexto(L);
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

    //private void agregarTexto(List<string> L)
    //{
    //    string sIP = Request.UserHostAddress;
    //    string fic = @"c:\tmpo\renten_" + sIP + ".txt";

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
    
    protected void rbSelecciona_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            for (int i = 0; i < grdImpComReten.Rows.Count; i++)
            {

                if (((RadioButton)grdImpComReten.Rows[i].FindControl("rbSelecciona")).Checked)
                {
                    lblCodPlazo.Text = ((Label)grdImpComReten.Rows[i].FindControl("lblCodigoPlazoGRD")).Text;
                    lblNumComprobante.Text = ((TextBox)grdImpComReten.Rows[i].FindControl("txtNumComprobanteGRD")).Text;
                    lblNPago.Text = ((Label)grdImpComReten.Rows[i].FindControl("lblNumeroPagoGRD")).Text;
                    lblNumAut.Text = ((TextBox)grdImpComReten.Rows[i].FindControl("txtAUTGRD")).Text;

                    lblPerioFisAnioFecPa.Text = ((Label)grdImpComReten.Rows[i].FindControl("lblPeriodoFiscalGRD")).Text;
                    lblNomSocioRS.Text = ((Label)grdImpComReten.Rows[i].FindControl("lblNomSociosGRD")).Text;
                    lblDireccionSocion.Text = ((Label)grdImpComReten.Rows[i].FindControl("lblDireccionGRD")).Text;
                    lblCedRuc.Text = ((Label)grdImpComReten.Rows[i].FindControl("lblIDRUCGRD")).Text;
                    lblConCabecera.Text = ((Label)grdImpComReten.Rows[i].FindControl("lblConcepCabGRD")).Text;
                    lblTelefo.Text = ((Label)grdImpComReten.Rows[i].FindControl("lblTelefonoGRD")).Text;

                    lblTip.Text = ((Label)grdImpComReten.Rows[i].FindControl("lblTipoGRD")).Text;
                    lblClas.Text = ((Label)grdImpComReten.Rows[i].FindControl("lblClaseGRD")).Text;
                    lblConDet.Text = ((Label)grdImpComReten.Rows[i].FindControl("lblConcepto_detalleGRD")).Text;
                    lblBas.Text = ((Label)grdImpComReten.Rows[i].FindControl("lblCapitalGRD")).Text;
                    lblRen.Text = ((Label)grdImpComReten.Rows[i].FindControl("lblInteresGRD")).Text;
                    lblPorcen.Text = ((Label)grdImpComReten.Rows[i].FindControl("lblPorcentajeGRD")).Text;
                    lblValRete.Text = ((Label)grdImpComReten.Rows[i].FindControl("lblRectImpRentaGRD")).Text;
                }
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnImprimir_Click(object sender, EventArgs e)
    {
        
    
        try
        {
            if (lblNumAut.Text.Length != 0 && lblNumComprobante.Text.Length != 0)
            {                    
                GrabarRetencion();
                CargarDatos();
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar el NÚMERO DE --AUTORIZACION-- , --COMPROBANTE-- y Seleccionar para la Impresion...");
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR");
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
}