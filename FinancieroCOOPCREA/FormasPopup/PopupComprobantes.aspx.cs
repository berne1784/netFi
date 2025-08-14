using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;
using iTextSharp.text;
using System.Globalization;
using iTextSharp.text.pdf;
using Neodynamic.SDK.Web;

public partial class FormasPopup_PopupComprobantes : System.Web.UI.Page
{
    string sError;
    const string PRINTER_COMMANDS = "-PrinterCommands";
    protected void Page_Load(object sender, EventArgs e)
    {
        preparaImpresionComandos();

        if (!IsPostBack)
        {
            DataSet dt = (new clsMonedas((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, "", "", out sError);
            cmbMoneda.DataValueField = "mon_codigo";
            cmbMoneda.DataTextField = "mon_descripcion";
            cmbMoneda.DataSource = dt.Tables[0];
            cmbMoneda.DataBind();
            cmbMoneda_SelectedIndexChanged(null, null);
            txtFecha.Attributes.Add("readonly", "readonly");

            dt = (new clsAgencias((objGeneral)Session["servidor"])).CargarDatosUsuariosAgencia(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, out sError);
            cmbRevisado.DataTextField = "nombres";
            cmbRevisado.DataValueField = "codigo_usuario";
            cmbRevisado.DataSource = dt.Tables[1];
            cmbRevisado.DataBind();
        }

        //CARGA LOS COMPROBANTES QUE VIENE DESDE LAS COMPRAS.ASPX
        lblC.Text = Request.QueryString["valor1"];
        if (Page.Request.QueryString["valor1"] != null && !Page.IsPostBack)
        {
            txtNumComprobantes.Text = Request["NumCompra"].ToString();
            lblCodSucursal.Text = Request["CodSucursal"].ToString();
            lblPeriodoCOM.Text = Request["Periodo"].ToString();
            CargarDatosCompras();
        }
    }

    void CargarDatosCompras()
    {
        try
        {
            //txtNumComprobantes.Text = "CC000000001";
            DataSet dt = (new clsComprobantes((objGeneral)Session["servidor"])).CargarDatos("SOLO", "0", "0", DateTime.Now.ToString(clsVariables.SFormatoFecha),
                                                                                    DateTime.Now.ToString(clsVariables.SFormatoFecha), "",
                                                                                    lblPeriodoCOM.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                    lblCodSucursal.Text, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                    txtMoneda.Text, txtNumComprobantes.Text, "-1", "-1", out sError);
            if (sError.Length == 0)
            {
                cmbMoneda.SelectedValue = dt.Tables[0].Rows[0]["mon_codigo"].ToString();
                cmbMoneda_SelectedIndexChanged(null, null);
                cmbTipoDoc.SelectedValue = dt.Tables[0].Rows[0]["tip_doc_codigo"].ToString();
                cmbTipoDoc_SelectedIndexChanged(null, null);
                lblNumComprobante.Text = dt.Tables[0].Rows[0]["com_numero"].ToString();
                txtFecha_CalendarExtender.SelectedDate = Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString());
                
                if (dt.Tables[0].Rows[0]["com_estado"].ToString().Equals("M"))
                {
                    lblEstado.Text = "MAYORIZADO";
                }
                if (dt.Tables[0].Rows[0]["com_estado"].ToString().Equals("A"))
                {
                    lblEstado.Text = "ANULADO";
                }
                if (dt.Tables[0].Rows[0]["com_estado"].ToString().Equals("P"))
                    lblEstado.Text = "PENDIENTE";
                if (dt.Tables[0].Rows[0]["com_estado"].ToString().Equals("I"))
                    lblEstado.Text = "INCOMPLETO";
                txtConceptoCabecera.Text = dt.Tables[0].Rows[0]["com_concepto"].ToString();
                txtFuente.Text = dt.Tables[0].Rows[0]["com_fuente"].ToString();
                txtCodigoContabilizado.Text = dt.Tables[0].Rows[0]["com_contabilizado"].ToString();
                txtNombreContabilizado.Text = dt.Tables[0].Rows[0]["nomcontabilizado"].ToString();
                cmbRevisado.SelectedValue = dt.Tables[0].Rows[0]["com_revisado"].ToString();
                cmbRevisado_SelectedIndexChanged(null, null);
                txtBeneficiarioDeudor.Text = dt.Tables[0].Rows[0]["com_beneficiario"].ToString();
                txtNumFactura.Text = dt.Tables[0].Rows[0]["com_factura"].ToString();
                txtCodigoBanco.Text = dt.Tables[0].Rows[0]["ban_codigo"].ToString();
                txtNombreBanco.Text = dt.Tables[0].Rows[0]["nombanco"].ToString();
                txtNumCheque.Text = dt.Tables[0].Rows[0]["com_cheque"].ToString();
                txtNumCuenta.Text = dt.Tables[0].Rows[0]["cue_numero"].ToString();
                txtClienteProveedor.Text = dt.Tables[0].Rows[0]["com_cliprov"].ToString();
                dtDatos.detalleTransaccionesDataTable dtDetalle = new dtDatos.detalleTransaccionesDataTable();
                dtDetalle.Merge(dt.Tables[1]);
                grdDetalle.DataSource = dtDetalle;
                grdDetalle.DataBind();
                ViewState.Add("detalle", dtDetalle);
                decimal dD = 0, dC = 0;
                decimal dCom = 0, dDG = 0, dDI = 0;
                for (int i = 0; i < dtDetalle.Rows.Count; i++)
                {
                    if (dtDetalle.Rows[i]["codigotipocuenta"].ToString().Equals("3"))
                    {
                        if (dtDetalle.Rows[i]["DC"].ToString().Equals("D"))
                            dD += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                        else
                            dC += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                    }
                    if (dtDetalle.Rows[i]["C"].ToString().Equals("S"))
                        dCom += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                    if (dtDetalle.Rows[i]["DG"].ToString().Equals("S"))
                        dDG += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                    if (dtDetalle.Rows[i]["DI"].ToString().Equals("S"))
                        dDI += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                }
                txtDebito.Text = dD.ToString();
                txtCredito.Text = dC.ToString();
                txtDiferencia.Text = (dD - dC).ToString();
                txtComprometivo.Text = dCom.ToString();
                txtDevengadoG.Text = dDG.ToString();
                txtDevengadoI.Text = dDI.ToString();
                lblNumReteComp.Text = "";
                cmdImprimir.Visible = true;
                // cmdImprimir0.Visible = true;
                cmdImpCheq.Visible = true;

                if (dt.Tables[0].Rows[0]["retencion"].ToString().Equals("1"))
                {
                    lblNumReteComp.Visible = true;
                    lblNumReteComp.Text = "Tiene " + dt.Tables[0].Rows[0]["numretencion"].ToString() + " Reten";
                }
                else
                {
                    lblNumReteComp.Visible = false;
                }

            }
            else
            {
                OKMessageBox1.ShowMessage(sError,"ERROR : DATOS COMPROBANTE");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : DATOS COMPROBANTES");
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

    private void SetStandardPageSize(iTextSharp.text.Document doc)
    {
        // Set margins and page size for the document
        doc.SetMargins(40, 40, 10, 10);
        // There are a huge number of possible page sizes, including such sizes as
        // EXECUTIVE, POSTCARD, LEDGER, LEGAL, LETTER_LANDSCAPE, and NOTE
        doc.SetPageSize(new iTextSharp.text.Rectangle(iTextSharp.text.PageSize.A4));
    }

    private void AddParagraph(Document doc, int alignment, iTextSharp.text.Font font, iTextSharp.text.IElement content)
    {
        Paragraph paragraph = new Paragraph();
        paragraph.SetLeading(0f, 1.2f);
        paragraph.Alignment = alignment;
        paragraph.Font = font;
        paragraph.Add(content);
        doc.Add(paragraph);
    }

    private void AddPageWithBasicFormatting(iTextSharp.text.Document doc)
    {
        iTextSharp.text.Font _largeFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.COURIER, 14, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);
        iTextSharp.text.Font _standardFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.COURIER, 10, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);
        iTextSharp.text.Font _smallFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.COURIER, 10, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);
        iTextSharp.text.Font _smallFont1 = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.COURIER, 10, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);

        DataSet dtDatos = (new clsImpresiones((objGeneral)Session["servidor"])).
                                    sacarEmpresaSusursalAgenciaUsuarioPeriodo(lblPeriodoCOM.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, lblCodSucursal.Text,
                                                                ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser, out sError);


        //lblAgencia.Text = dtDatos.Tables[0].Rows[0]["agencia"].ToString();

        DataSet dt = (new clsComprobantes((objGeneral)Session["servidor"])).
                         CargarDatos("SOLO", "0", "0", DateTime.Now.ToString(clsVariables.SFormatoFecha), DateTime.Now.ToString(clsVariables.SFormatoFecha), "",
                                     lblPeriodoCOM.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, lblCodSucursal.Text,
                                     ((objUsario)Session["usuarios"]).SCodAge, txtMoneda.Text, lblNumComprobante.Text, "-1", "-1", out sError);

        DataSet dtTD = (new clsTipoDocumento((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                        ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, txtMoneda.Text, "", "", out sError);
        string sComp = "";
        for (int i = 0; i < dtTD.Tables[0].Rows.Count; i++)
            if (dtTD.Tables[0].Rows[i]["tip_doc_codigo"].ToString().Equals(dt.Tables[0].Rows[0]["tip_doc_codigo"].ToString()))
            {
                sComp = dtTD.Tables[0].Rows[i]["tip_doc_descripcion"].ToString();
                break;
            }
        sComp += " No: " + dt.Tables[0].Rows[0]["com_numero"].ToString();
        string sFec = Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString()).Day.ToString() + " De " +
                        (new clsComun()).DevolverMes(Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString()).Month) + " De " +
                        Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString()).Year.ToString();

        decimal dH = 0, dD = 0;

        DataTable dtt = new DataTable("Detalle");
        dtt.Columns.Add("Codigo");
        dtt.Columns.Add("Cuenta");
        dtt.Columns.Add("Debe");
        dtt.Columns.Add("Haber");

        for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
        {
            if (dt.Tables[1].Rows[i]["codigotipocuenta"].ToString().Equals("3"))
                if (dt.Tables[1].Rows[i]["dc"].ToString().Equals("D"))
                {
                    dtt.Rows.Add(dt.Tables[1].Rows[i]["numerocuentaplan"].ToString(), dt.Tables[1].Rows[i]["nombrecuentaplan"].ToString(), dt.Tables[1].Rows[i]["valor"].ToString(), "");
                    dD += Convert.ToDecimal(dt.Tables[1].Rows[i]["valor"].ToString());
                }
                else
                {
                    dtt.Rows.Add(dt.Tables[1].Rows[i]["numerocuentaplan"].ToString(), dt.Tables[1].Rows[i]["nombrecuentaplan"].ToString(), "", dt.Tables[1].Rows[i]["valor"].ToString());
                    dH += Convert.ToDecimal(dt.Tables[1].Rows[i]["valor"].ToString());
                }
        }
        string sLec = "";
        try
        {
            string sSep = new CultureInfo("es-ES").NumberFormat.NumberDecimalSeparator;
            sLec = Numalet.ToString(dH.ToString());
        }
        catch (Exception ex)
        {
            sLec = ex.Message;
        }
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_CENTER, _largeFont, new Chunk(dtDatos.Tables[0].Rows[0]["empresa"].ToString()));
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_CENTER, _largeFont, new Chunk(sComp));
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_CENTER, _largeFont, new Chunk(dtDatos.Tables[0].Rows[0]["agencia"].ToString()));
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_CENTER, _standardFont, new Chunk("\n\n"));
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_RIGHT, _smallFont, new Chunk(sFec));
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_LEFT, _standardFont, new Chunk("BENEFIC: \t" + dt.Tables[0].Rows[0]["com_beneficiario"].ToString()));
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_LEFT, _standardFont, new Chunk("LA SUMA DE: \t" + sLec));
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_LEFT, _standardFont, new Chunk("Concepto: \t" + dt.Tables[0].Rows[0]["com_concepto"].ToString()));
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_LEFT, _standardFont, new Chunk("D. Fuente: \t" + dt.Tables[0].Rows[0]["com_fuente"].ToString()));
        string sTe = "Banco: " + dt.Tables[0].Rows[0]["nombanco"].ToString() + "\t\t Nro Cta: " + dt.Tables[0].Rows[0]["cue_numero"].ToString() + "Nro Cheque: " + dt.Tables[0].Rows[0]["com_cheque"].ToString();
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_LEFT, _standardFont, new Chunk(sTe));

        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_CENTER, _standardFont, new Chunk("AFECTACION CONTABLE"));

        var PdfTable = new PdfPTable(4);


        PdfTable.HorizontalAlignment = 0;
        PdfTable.SpacingBefore = 10;
        PdfTable.SpacingAfter = 10;
        PdfTable.DefaultCell.BorderWidth = 1;
        PdfTable.DefaultCell.Padding = 3;
        PdfTable.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
        PdfTable.SetWidths(new int[] { 1, 4, 1, 1 });

        PdfPCell PdfPCell = new PdfPCell();
        PdfPCell.BorderColorLeft = new BaseColor(255, 255, 0, 0);
        PdfPCell.BorderColorRight = new iTextSharp.text.BaseColor(255, 255, 0, 0);


        //relative col widths in proportions - 1/3 and 2/3
        //float[] widths = new float[] { 100f, 400f, 100f, 100f };
        //PdfTable.SetWidths(widths);
        PdfTable.WidthPercentage = 100;

        PdfPCell = new PdfPCell(new Phrase(new Chunk("Código", _smallFont1)));
        PdfTable.AddCell(PdfPCell);
        PdfPCell = new PdfPCell(new Phrase(new Chunk("Descripción", _smallFont1)));
        PdfTable.AddCell(PdfPCell);
        PdfPCell = new PdfPCell(new Phrase(new Chunk("DEBE", _smallFont1)));
        PdfTable.AddCell(PdfPCell);
        PdfPCell = new PdfPCell(new Phrase(new Chunk("HABER", _smallFont1)));
        PdfTable.AddCell(PdfPCell);


        for (int i = 0; i < dtt.Rows.Count; i++)
        {

            PdfPCell = new PdfPCell(new Phrase(new Chunk(dtt.Rows[i]["Codigo"].ToString(), _smallFont1)));
            PdfTable.AddCell(PdfPCell);
            PdfPCell = new PdfPCell(new Phrase(new Chunk(dtt.Rows[i]["Cuenta"].ToString(), _smallFont1)));
            PdfTable.AddCell(PdfPCell);
            PdfPCell = new PdfPCell(new Phrase(new Chunk(dtt.Rows[i]["Debe"].ToString(), _smallFont1)));
            PdfTable.AddCell(PdfPCell);
            PdfPCell = new PdfPCell(new Phrase(new Chunk(dtt.Rows[i]["Haber"].ToString(), _smallFont1)));
            PdfTable.AddCell(PdfPCell);

        }
        PdfPCell = new PdfPCell(new Phrase(new Chunk("", _smallFont1)));
        PdfTable.AddCell(PdfPCell);
        PdfPCell = new PdfPCell(new Phrase(new Chunk("", _smallFont1)));
        PdfTable.AddCell(PdfPCell);
        PdfPCell = new PdfPCell(new Phrase(new Chunk("", _smallFont1)));
        PdfTable.AddCell(PdfPCell);
        PdfPCell = new PdfPCell(new Phrase(new Chunk("", _smallFont1)));
        PdfTable.AddCell(PdfPCell);

        doc.Add(PdfTable);

        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_CENTER, _standardFont, new Chunk("\n\n"));

        DataSet dt1 = (new clsAgencias((objGeneral)Session["servidor"])).
                CargarDatosUsuariosAgencia(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, out sError);
        string sEla = "";
        for (int i = 0; i < dt1.Tables[0].Rows.Count; i++)
            if (dt1.Tables[1].Rows[i]["codigo_usuario"].ToString().Equals(dt.Tables[0].Rows[0]["com_revisado"].ToString()))
            {
                sEla = dt1.Tables[1].Rows[i]["nombres"].ToString();
                break;
            }


        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_CENTER, _standardFont, new Chunk("\n\n"));

        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_CENTER, _standardFont, new Chunk(" _________________   _________________   _________________    _________________ "));
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_CENTER, _standardFont, new Chunk("  ELABORADO            REVISADO             GERENTE             BENEFICIARIO  "));
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_LEFT, _standardFont, new Chunk(sEla + "" + dt.Tables[0].Rows[0]["com_beneficiario"].ToString()));
        string ruta = Server.MapPath("../pdf/rpMiRpt_comprobantes" + ((objUsario)Session["usuarios"]).SCodigoUser + ".pdf");
        Iframe3.Attributes["src"] = "../Contabilidad/printpdfarchivo.aspx?pagina=" + ruta;
        ModalPopupExtender4.Show();
    }

    void cargarpdfcomprobantes()
    {
        iTextSharp.text.Document doc = null;
        try
        {
            // Initialize the PDF document
            doc = new Document();
            string ruta = Server.MapPath("../pdf/rpMiRpt_comprobantes" + ((objUsario)Session["usuarios"]).SCodigoUser + ".pdf");
            iTextSharp.text.pdf.PdfWriter writer = iTextSharp.text.pdf.PdfWriter.GetInstance(doc, new System.IO.FileStream(ruta, System.IO.FileMode.Create));

            // Set the margins and page size
            this.SetStandardPageSize(doc);

            // Add metadata to the document.  This information is visible when viewing the 
            // document properities within Adobe Reader.
            doc.AddTitle("Comprobantes");
            doc.AddHeader("title", "Comprobantes");
            doc.AddHeader("author", "Juan Barrera");
            doc.AddCreator("J.Barrera");
            doc.AddKeywords("paper airplanes");
            doc.AddHeader("subject", "paper airplanes");

            //// Add Xmp metadata to the document.
            //this.CreateXmpMetadata(writer);

            //// Open the document for writing content
            doc.Open();

            //// Add pages to the document
            this.AddPageWithBasicFormatting(doc);
            //this.AddPageWithInternalLinks(doc);
            //this.AddPageWithBulletList(doc);

            //// Add a page with an image to the document.  The page will be sized to match the image size.
            //this.AddPageWithImage(doc, System.IO.Directory.GetCurrentDirectory() + "\\FinalGraph.jpg");

            //// Add a final page
            //this.SetStandardPageSize(doc);  // Reset the margins and page size
            //this.AddPageWithExternalLinks(doc);

            // Add page labels to the document
            iTextSharp.text.pdf.PdfPageLabels pdfPageLabels = new iTextSharp.text.pdf.PdfPageLabels();
            pdfPageLabels.AddPageLabel(1, iTextSharp.text.pdf.PdfPageLabels.EMPTY, "Basic Formatting");
            pdfPageLabels.AddPageLabel(2, iTextSharp.text.pdf.PdfPageLabels.EMPTY, "Internal Links");
            pdfPageLabels.AddPageLabel(3, iTextSharp.text.pdf.PdfPageLabels.EMPTY, "Bullet List");
            pdfPageLabels.AddPageLabel(4, iTextSharp.text.pdf.PdfPageLabels.EMPTY, "Image");
            pdfPageLabels.AddPageLabel(5, iTextSharp.text.pdf.PdfPageLabels.EMPTY, "External Links");
            writer.PageLabels = pdfPageLabels;
        }
        catch (iTextSharp.text.DocumentException dex)
        {
            // Handle iTextSharp errors
        }
        finally
        {
            // Clean up
            doc.Close();
            doc = null;
        }
    }

    protected void cmbMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtMoneda.Text = cmbMoneda.SelectedValue.ToString();
        lblMensajeMoneda.Text = "";
        DataSet dt = (new clsTipoDocumento((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                    ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                    txtMoneda.Text, "", "", out sError);
        cmbTipoDoc.DataValueField = "tip_doc_codigo";
        cmbTipoDoc.DataTextField = "tip_doc_descripcion";
        cmbTipoDoc.DataSource = dt.Tables[0];
        cmbTipoDoc.DataBind();
        ViewState.Add("tipodocumentos", dt.Tables[0]);
        cmbTipoDoc_SelectedIndexChanged(null, null);
    }

    protected void cmbTipoDoc_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoDoc.Text = cmbTipoDoc.SelectedValue.ToString();
        DataRow dr = ((DataTable)ViewState["tipodocumentos"]).Rows[cmbTipoDoc.SelectedIndex];
        if (dr["tip_con_codigo"].ToString().Equals("1") || dr["tip_con_codigo"].ToString().Equals("2"))
        {
            Panel1.Visible = true;
            Panel2.Visible = false;
            Panel3.Visible = true;
            DataSet dt = (new clsTipoDocumento((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                        txtMoneda.Text, txtTipoDoc.Text, "", out sError);
            try
            {
                txtCodigoBanco.Text = dt.Tables[1].Rows[0]["ban_codigo"].ToString();
                txtNombreBanco.Text = dt.Tables[1].Rows[0]["banco"].ToString();
                txtNumCuenta.Text = dt.Tables[1].Rows[0]["cue_numero"].ToString();
            }
            catch
            {
                txtCodigoBanco.Text = "";
                txtNombreBanco.Text = "";
                txtNumCuenta.Text = "";
            }
            if (dr["tip_con_codigo"].ToString().Equals("1"))
                lblBeneficiarioDeudor.Text = "Beneficiario";
            else
                if (dr["tip_con_codigo"].ToString().Equals("2"))
                lblBeneficiarioDeudor.Text = "Deudor";
        }
        else
        {
            if (dr["tip_con_codigo"].ToString().Equals("4") || dr["tip_con_codigo"].ToString().Equals("5"))
            {
                Panel1.Visible = false;
                Panel2.Visible = true;
                Panel3.Visible = false;
                txtCodigoBanco.Text = "";
                txtNombreBanco.Text = "";
                txtNumCuenta.Text = "";
                if (dr["tip_con_codigo"].ToString().Equals("4"))
                    lblClienteProveedor.Text = "Cliente";
                else
                    if (dr["tip_con_codigo"].ToString().Equals("5"))
                    lblClienteProveedor.Text = "Proveedor";
            }
            else
            {
                Panel1.Visible = false;
                Panel2.Visible = false;
                Panel3.Visible = false;
                txtCodigoBanco.Text = "";
                txtNombreBanco.Text = "";
                txtNumCuenta.Text = "";
            }
        }
        lblMensajeTipoDoc.Text = "";

    }

    protected void cmbRevisado_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoRevisado.Text = cmbRevisado.SelectedValue.ToString();
        lblMensajeRevisado.Text = "";
    }

    protected void cmdImprimir1_Click(object sender, EventArgs e)
    {
        cargarpdfcomprobantes();
    }

    protected void cmdImprimir0_Click(object sender, EventArgs e)
    {

        DataSet dtDatos = (new clsImpresiones((objGeneral)Session["servidor"])).
                            sacarEmpresaSusursalAgenciaUsuarioPeriodo(lblPeriodoCOM.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, lblCodSucursal.Text,
                                                        ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser, out sError);


        //lblAgencia.Text = dtDatos.Tables[0].Rows[0]["agencia"].ToString();

        DataSet dt = (new clsComprobantes((objGeneral)Session["servidor"])).
                        CargarDatos("SOLO", "0", "0", DateTime.Now.ToString(clsVariables.SFormatoFecha),
                                                                        DateTime.Now.ToString(clsVariables.SFormatoFecha), "",
                                                                        lblPeriodoCOM.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, lblCodSucursal.Text,
                                                                ((objUsario)Session["usuarios"]).SCodAge, txtMoneda.Text, lblNumComprobante.Text, "-1", "-1", out sError);

        DataSet dtTD = (new clsTipoDocumento((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                        ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, txtMoneda.Text, "", "", out sError);

        //DataSet dt2 = (new clsComprobantes((objGeneral)Session["servidor"])).CargarDatosComprobantes("","", out sError);


        string sComp = "";
        string sTipoComp = "";

        for (int i = 0; i < dtTD.Tables[0].Rows.Count; i++)
            if (dtTD.Tables[0].Rows[i]["tip_doc_codigo"].ToString().Equals(dt.Tables[0].Rows[0]["tip_doc_codigo"].ToString()))
            {
                sComp = dtTD.Tables[0].Rows[i]["tip_doc_descripcion"].ToString();
                sTipoComp = dtTD.Tables[0].Rows[i]["tip_con_codigo"].ToString();
                break;
            }
        sComp += " No: " + dt.Tables[0].Rows[0]["com_numero"].ToString();
        string sFec = Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString()).Day.ToString() + " De " +
                        (new clsComun()).DevolverMes(Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString()).Month) + " De " +
                        Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString()).Year.ToString();

        decimal dH = 0, dD = 0;

        DataTable dtt = new DataTable("Detalle");
        dtt.Columns.Add("Codigo");
        dtt.Columns.Add("Cuenta");
        dtt.Columns.Add("Debe");
        dtt.Columns.Add("Haber");

        for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
        {
            if (dt.Tables[1].Rows[i]["codigotipocuenta"].ToString().Equals("3"))
                if (dt.Tables[1].Rows[i]["dc"].ToString().Equals("D"))
                {
                    dtt.Rows.Add(dt.Tables[1].Rows[i]["numerocuentaplan"].ToString(), dt.Tables[1].Rows[i]["nombrecuentaplan"].ToString(), Convert.ToDecimal(dt.Tables[1].Rows[i]["valor"].ToString()).ToString("###,###.00"), " ");
                    dD += Convert.ToDecimal(dt.Tables[1].Rows[i]["valor"].ToString());
                }
                else
                {
                    dtt.Rows.Add(dt.Tables[1].Rows[i]["numerocuentaplan"].ToString(), dt.Tables[1].Rows[i]["nombrecuentaplan"].ToString(), " ", Convert.ToDecimal(dt.Tables[1].Rows[i]["valor"].ToString()).ToString("###,###.00"));
                    dH += Convert.ToDecimal(dt.Tables[1].Rows[i]["valor"].ToString());
                }
        }
        string sLec = "", sTo = "";
        try
        {
            //string sSep = new CultureInfo("es-ES").NumberFormat.NumberDecimalSeparator;
            Numalet let = new Numalet();
            let.MascaraSalidaDecimal = "00/100";
            let.ConvertirDecimales = false;
            let.Decimales = 0;
            let.ApocoparUnoParteEntera = true;
            sLec = let.ToCustomString(dH.ToString()).ToUpper();
            if (Math.Round((dH - Math.Truncate(dH)), 2) > 0)
            {
                sTo = Math.Round((dH - Math.Truncate(dH)), 2).ToString().Substring(2, Math.Round((dH - Math.Truncate(dH)), 2).ToString().Length - 2);
                if (sTo.Length == 1)
                    sTo += "0/100";
                else
                    sTo += "/100";
            }
            else
                sTo = "00/100";
        }
        catch (Exception ex)
        {
            sLec = ex.Message;
        }
        sLec += " " + sTo;

        //for (int i = 0; i < dtTD.Tables[0].Rows.Count; i++)
        //    if (sTipoComp.Equals(dt2.Tables[0].Rows[0]["tip_con_codigo"].ToString()))
        //    {
        //        sTipoComp = dt2.Tables[0].Rows[i]["tip_con_codigo"].ToString();
        //        break;
        //    }


        if (sTipoComp.Equals("1"))
        {
            List<string> L = new List<string>();
            //string s;
            //s = chr(27) + chr(64);//REINICIA LA IMPRESORA
            //L.Add(s);
            //s = chr(27) + chr(14);//NEGRILLA
            //L.Add(s);
            //s = chr(27) + chr(74);//NEGRILLA
            //L.Add(s);

            string s;
            string ESC = "0x1B"; //ESC byte in hex notation


            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);
            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);

            s = ESC + "0x6C"; //justificar texto
            L.Add(s);
            s = ("  ");
            L.Add(s);
            s = ("  ");
            L.Add(s);
            s = ("  ");
            L.Add(s);
            s = ("  ");
            L.Add(s);

            s = ("  " + dtDatos.Tables[0].Rows[0]["empresa"].ToString());
            L.Add(s);
            s = ("  " + sComp);
            L.Add(s);
            s = ("  FECHA: " + sFec);
            L.Add(s);
            s = ("  POR: " + dH.ToString("###,###.00"));
            L.Add(s);
            s = ("  BENEFIC:    " + dt.Tables[0].Rows[0]["com_beneficiario"].ToString());
            L.Add(s);
            s = ("  LA SUMA DE: " + sLec);
            L.Add(s);
            s = ("  ");
            L.Add(s);
            s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
            L.Add(s);
            s = ("  ");
            L.Add(s);
            s = ("  D. Fuente: " + dt.Tables[0].Rows[0]["com_fuente"].ToString());
            L.Add(s);
            string sTe = "  Banco: " + dt.Tables[0].Rows[0]["nombanco"].ToString() + "\t Nro Cta: " + dt.Tables[0].Rows[0]["cue_numero"].ToString() + "\tNro Cheque: " + dt.Tables[0].Rows[0]["com_cheque"].ToString();
            s = (sTe);
            L.Add(s);
            s = ("  \t\t\t\t               AFECTACION CONTABLE");
            L.Add(s);
            s = ("   __________________________________________________________________________________________________________________");
            L.Add(s);
            s = "  |  CODIGO            | DESCRIPCION                                                           |  DEBE    |   HABER  |";
            L.Add(s);
            s = ("  |____________________|_______________________________________________________________________|__________|__________|");
            L.Add(s);
            for (int i = 0; i < dtt.Rows.Count; i++)
            {
                s = "  |";
                s += dtt.Rows[i]["Codigo"].ToString().Length > (int)20 ? dtt.Rows[i]["Codigo"].ToString().PadRight(20) : dtt.Rows[i]["Codigo"].ToString().PadRight(20);
                s += "|";
                s += dtt.Rows[i]["Cuenta"].ToString().Length > (int)71 ? dtt.Rows[i]["Cuenta"].ToString().Substring(0, 71).PadRight(71) : dtt.Rows[i]["Cuenta"].ToString().PadRight(71);
                s += "|" + dtt.Rows[i]["Debe"].ToString().PadLeft(10) + "|" + dtt.Rows[i]["Haber"].ToString().PadLeft(10) + "|";
                L.Add(s);
            }
            for (int i = 0; i < 25 - dtt.Rows.Count; i++)
            {
                s = ("  |                    |                                                                       |          |          |");
                L.Add(s);
            }
            s = ("  |                    |    TOTALES==========================>                                 |" + dD.ToString("###,###.00").PadLeft(10) + "|" + dH.ToString("###,###.00").PadLeft(10) + "|");
            L.Add(s);
            s = ("  |____________________|_______________________________________________________________________|__________|__________|");
            L.Add(s);
            s = "  \n\n";
            L.Add(s);
            s = "          _______________________________          _______________________________          _______________________________          ";
            L.Add(s);
            s = "                  CONTADOR                                   GERENTE                                PRESIDENTE";
            L.Add(s);
            DataSet dt1 = (new clsAgencias((objGeneral)Session["servidor"])).
                    CargarDatosUsuariosAgencia(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, out sError);
            string sEla = "             ";
            for (int i = 0; i < dt1.Tables[1].Rows.Count; i++)
                if (dt1.Tables[1].Rows[i]["codigo_usuario"].ToString().Equals(dt.Tables[0].Rows[0]["com_revisado"].ToString()))
                {
                    sEla = dt1.Tables[1].Rows[i]["nombres"].ToString();
                    break;
                }

            //s = sEla.Length > (int)52 ? sEla.Substring(0, 52).PadRight(52) : sEla.PadRight(52);
            //s += "            ECO. PEDRO JARRIN ";
            //L.Add(s);
            s = ("                      ____________________________________________________________________________________");
            L.Add(s);
            s = ("                     |                   RECIBI CONFORME                                                  |");
            L.Add(s);
            s = ("                     |                                                                                    |");
            L.Add(s);
            s = ("                     |                                                                                    |");
            L.Add(s);
            s = ("                     |                                                                                    |");
            L.Add(s);
            s = "                      |";
            s += dt.Tables[0].Rows[0]["com_beneficiario"].ToString().Length > 50 ? dt.Tables[0].Rows[0]["com_beneficiario"].ToString().Substring(0, 50).PadRight(50) : dt.Tables[0].Rows[0]["com_beneficiario"].ToString().PadRight(50);
            s += "  C.C./R.U.C.                       |";
            L.Add(s);
            s = ("                     |____________________________________________________________________________________|");
            L.Add(s);
            s = "0x0C"; //para expulsar la hoja.
            L.Add(s);
            agregarTexto(L);


        }
        else
        {
            List<string> L = new List<string>();
            string s;
            string ESC = "0x1B"; //ESC byte in hex notation

            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);
            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);
            s = ESC + "0x6C"; //justificar texto
            L.Add(s);
            s = ("  " + dtDatos.Tables[0].Rows[0]["empresa"].ToString());
            L.Add(s);
            s = ("  " + sComp);
            L.Add(s);
            s = ("  " + dtDatos.Tables[0].Rows[0]["agencia"].ToString());
            L.Add(s);
            s = ("  BENEFIC:    " + dt.Tables[0].Rows[0]["com_beneficiario"].ToString() + "                                                            FECHA: " + sFec);
            L.Add(s);
            s = ("  LA SUMA DE: " + sLec);
            L.Add(s);
            s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString());
            L.Add(s);
            s = ("  D. Fuente: " + dt.Tables[0].Rows[0]["com_fuente"].ToString());
            L.Add(s);
            string sTe = "  Banco: " + dt.Tables[0].Rows[0]["nombanco"].ToString() + "\t Nro Cta: " + dt.Tables[0].Rows[0]["cue_numero"].ToString() + "\tNro Cheque: " + dt.Tables[0].Rows[0]["com_cheque"].ToString();
            s = (sTe);
            L.Add(s);
            s = ("                                                       AFECTACION CONTABLE");
            L.Add(s);
            s = ("   __________________________________________________________________________________________________________________");
            L.Add(s);
            s = "  |  CODIGO            | DESCRIPCION                                                           |  DEBE    |   HABER  |";
            L.Add(s);
            s = ("  |____________________|_______________________________________________________________________|__________|__________|");
            L.Add(s);
            for (int i = 0; i < dtt.Rows.Count; i++)
            {
                s = "  |";
                s += dtt.Rows[i]["Codigo"].ToString().Length > (int)20 ? dtt.Rows[i]["Codigo"].ToString().PadRight(20) : dtt.Rows[i]["Codigo"].ToString().PadRight(20);
                s += "|";
                s += dtt.Rows[i]["Cuenta"].ToString().Length > (int)71 ? dtt.Rows[i]["Cuenta"].ToString().Substring(0, 71).PadRight(71) : dtt.Rows[i]["Cuenta"].ToString().PadRight(71);
                s += "|" + dtt.Rows[i]["Debe"].ToString().PadLeft(10) + "|" + dtt.Rows[i]["Haber"].ToString().PadLeft(10) + "|";
                L.Add(s);
            }
            for (int i = 0; i < 10 - dtt.Rows.Count; i++)
            {
                s = ("  |                    |                                                                       |          |          |");
                L.Add(s);
            }
            s = ("  |                    |    TOTALES==========================>                                 |" + dD.ToString("###,###.00").PadLeft(10) + "|" + dH.ToString("###,###.00").PadLeft(10) + "|");
            L.Add(s);
            s = ("  |____________________|_______________________________________________________________________|__________|__________|");
            L.Add(s);
            s = "  \n\n";
            L.Add(s);
            s = "                                              __________________________________                                    ";
            L.Add(s);
            s = "                                                       ELABORADO POR                                                ";
            L.Add(s);
            //DataSet dt1 = (new clsAgencias((objGeneral)Session["servidor"])).
            //        CargarDatosUsuariosAgencia(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, out sError);
            //string sEla = "             ";
            //for (int i = 0; i < dt1.Tables[1].Rows.Count; i++)
            //    if (dt1.Tables[1].Rows[i]["codigo_usuario"].ToString().Equals(dt.Tables[0].Rows[0]["com_revisado"].ToString()))
            //    {
            //        sEla = dt1.Tables[1].Rows[i]["nombres"].ToString();
            //        break;
            //    }

            ////s = sEla.Length > (int)52 ? sEla.Substring(0, 52).PadRight(52) : sEla.PadRight(52);
            ////s += "            ECO. PEDRO JARRIN ";
            ////L.Add(s);
            //s = ("                      ____________________________________________________________________________________");
            //L.Add(s);
            //s = ("                     |                   RECIBI CONFORME                                                  |");
            //L.Add(s);
            //s = ("                     |                                                                                    |");
            //L.Add(s);
            //s = ("                     |                                                                                    |");
            //L.Add(s);
            //s = ("                     |                                                                                    |");
            //L.Add(s);
            //s = "                     |";
            //s += dt.Tables[0].Rows[0]["com_beneficiario"].ToString().Length > 50 ? dt.Tables[0].Rows[0]["com_beneficiario"].ToString().Substring(0, 50).PadRight(50) : dt.Tables[0].Rows[0]["com_beneficiario"].ToString().PadRight(50);
            //s += "  C.C./R.U.C.                       |";
            //L.Add(s);
            //s = ("                     |____________________________________________________________________________________|");
            //L.Add(s);

            s = "0x0C"; //para expulsar la hoja.
            L.Add(s);
            agregarTexto(L);

        }
    }

    protected void cmdImpCheq_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet dtDatos = (new clsImpresiones((objGeneral)Session["servidor"])).
                               sacarEmpresaSusursalAgenciaUsuarioPeriodo(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                           ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser, out sError);


            //lblAgencia.Text = dtDatos.Tables[0].Rows[0]["agencia"].ToString();

            DataSet dt = (new clsComprobantes((objGeneral)Session["servidor"])).
                            CargarDatos("SOLO", "0", "0", DateTime.Now.ToString(clsVariables.SFormatoFecha),
                                                                            DateTime.Now.ToString(clsVariables.SFormatoFecha), "",
                                                                            ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                    ((objUsario)Session["usuarios"]).SCodAge, txtMoneda.Text, lblNumComprobante.Text, "-1", "-1", out sError);

            DataSet dtTD = (new clsTipoDocumento((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                            ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, txtMoneda.Text, "", "", out sError);
            string sComp = "";
            for (int i = 0; i < dtTD.Tables[0].Rows.Count; i++)
                if (dtTD.Tables[0].Rows[i]["tip_doc_codigo"].ToString().Equals(dt.Tables[0].Rows[0]["tip_doc_codigo"].ToString()))
                {
                    sComp = dtTD.Tables[0].Rows[i]["tip_doc_descripcion"].ToString();
                    break;
                }
            sComp += " No: " + dt.Tables[0].Rows[0]["com_numero"].ToString();

            string sFec = DateTime.Today.Year.ToString() + "/"
                + DateTime.Today.Month.ToString().Trim().PadLeft(2, '0')
                  + "/" + DateTime.Today.Day.ToString().Trim().PadLeft(2, '0');


            //string sFec = Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString()).Day.ToString() + " de " +
            //                (new clsComun()).DevolverMes(Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString()).Month) + " del " +
            //                Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString()).Year.ToString();

            decimal dH = 0, dD = 0;

            DataTable dtt = new DataTable("Detalle");
            dtt.Columns.Add("Codigo");
            dtt.Columns.Add("Cuenta");
            dtt.Columns.Add("Debe");
            dtt.Columns.Add("Haber");

            for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
            {
                int largo_cuenta = 0;
                largo_cuenta = dtTD.Tables[0].Rows[0]["tip_doc_cueparasum"].ToString().Trim().Length;
                if (dt.Tables[1].Rows[i]["codigotipocuenta"].ToString().Equals("3"))
                    if (dt.Tables[1].Rows[i]["numerocuentaplan"].ToString().Substring(0, largo_cuenta).Equals(dtTD.Tables[0].Rows[0]["tip_doc_cueparasum"].ToString()) && dt.Tables[1].Rows[i]["dc"].ToString().Equals("C"))
                        if (dt.Tables[1].Rows[i]["dc"].ToString().Equals("D"))
                        {
                            dtt.Rows.Add(dt.Tables[1].Rows[i]["numerocuentaplan"].ToString(), dt.Tables[1].Rows[i]["nombrecuentaplan"].ToString(), dt.Tables[1].Rows[i]["valor"].ToString(), " ");
                            dD += Convert.ToDecimal(dt.Tables[1].Rows[i]["valor"].ToString());
                        }
                        else
                        {
                            dtt.Rows.Add(dt.Tables[1].Rows[i]["numerocuentaplan"].ToString(), dt.Tables[1].Rows[i]["nombrecuentaplan"].ToString(), " ", dt.Tables[1].Rows[i]["valor"].ToString());
                            dH += Convert.ToDecimal(dt.Tables[1].Rows[i]["valor"].ToString());
                        }
            }
            if (dH > 0)
            {
                string sLec = "";
                string sTo = "";
                try
                {
                    //string sSep = new CultureInfo("es-ES").NumberFormat.NumberDecimalSeparator;
                    Numalet let = new Numalet();
                    let.MascaraSalidaDecimal = "00/100";
                    let.ConvertirDecimales = false;
                    let.Decimales = 0;
                    let.ApocoparUnoParteEntera = true;
                    sLec = let.ToCustomString(dH.ToString()).ToUpper();
                    if (Math.Round((dH - Math.Truncate(dH)), 2) > 0)
                    {
                        sTo = Math.Round((dH - Math.Truncate(dH)), 2).ToString().Substring(2, Math.Round((dH - Math.Truncate(dH)), 2).ToString().Length - 2);
                        if (sTo.Length == 1)
                            sTo += "0/100";
                        else
                            sTo += "/100";
                    }
                    else
                        sTo = "00/100";
                }
                catch (Exception ex)
                {
                    sLec = ex.Message;
                }

                sLec += " " + sTo;
                List<string> L = new List<string>();
                string s;
                string ESC = "0x1B"; //ESC byte in hex notation

                s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
                L.Add(s);

                s = ESC + "!" + "0x04"; //LETRA CONDENSADA
                L.Add(s);

                s = " ";
                L.Add(s);

                //s += sBene.Length > 54 ? sBene.Substring(0, 58).PadRight(60) + ESC + "0x42" : "              " + sBene.PadRight(54) + ESC + "0x42";
                //s += "            " + dH.ToString("###,###.00"); 

                s += dt.Tables[0].Rows[0]["com_beneficiario"].ToString().Length > 54 ? dt.Tables[0].Rows[0]["com_beneficiario"].ToString().Substring(0, 54).PadRight(54) + ESC + "0x42" : "            " + dt.Tables[0].Rows[0]["com_beneficiario"].ToString().PadRight(54) + ESC + "0x42";
                s += "                 " + dH.ToString("###,###.00");
                L.Add(s);



                s = "            " + (sLec);//cantidad en letras
                L.Add(s);

                s = ("");
                L.Add(s);
                s = ("");
                L.Add(s);

                s = ("   CUENCA, " + sFec.ToUpper());
                L.Add(s);


                //            s = "0x0C"; //para expulsar la hoja.
                //            L.Add(s);


                agregarTexto(L);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : IMPRIMIR CHEQUE");
        }
    }
}