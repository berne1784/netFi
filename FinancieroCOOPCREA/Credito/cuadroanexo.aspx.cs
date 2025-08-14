using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using iTextSharp.text;
using iTextSharp.text.pdf;
using CapaDatosObjetos;
using CapaDeDatosContabilidad;
using System.Data;
using CapaDeDatosCredito;

public partial class Default3 : System.Web.UI.Page
{
    string sError;
    private iTextSharp.text.Font _TituloFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 18, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.BLACK);
    private iTextSharp.text.Font _SubTituloFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 16, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.BLACK);
    private iTextSharp.text.Font _largeFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 14, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.BLACK);
    private iTextSharp.text.Font _standardFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);
    private iTextSharp.text.Font _smallFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 7, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            txtFechaI_CalendarExtender.SelectedDate = DateTime.Today;
        }
    }


    protected void cmdProcesar_Click(object sender, EventArgs e)
    {
        cargarpdfcuadros();
    }
    void cargarpdfcuadros()
    {
        iTextSharp.text.Document doc = null;
        try
        {
            // Initialize the PDF document
            doc = new Document();
            string ruta = Server.MapPath("~/pdf/rpMiRpt_cuadrosfinancieros" + ((objUsario)Session["usuarios"]).SCodigoUser + ".pdf");
            iTextSharp.text.pdf.PdfWriter writer = iTextSharp.text.pdf.PdfWriter.GetInstance(doc, new System.IO.FileStream(ruta, System.IO.FileMode.Create));

            // Set the margins and page size
            this.SetStandardPageSize(doc);

            // Add metadata to the document.  This information is visible when viewing the 
            // document properities within Adobe Reader.
            doc.AddTitle("My Science Report");
            doc.AddHeader("title", "My Science Report");
            doc.AddHeader("author", "M. Lichtenberg");
            doc.AddCreator("M. Lichtenberg");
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
    private void AddPageWithBasicFormatting(iTextSharp.text.Document doc)
    {

        DataSet dtDatos = (new clsImpresiones((objGeneral)Session["servidor"])).sacarEmpresaSusursalAgenciaUsuarioPeriodo(((objUsario)Session["usuarios"]).SCodigoPer,((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                                            ((objUsario)Session["usuarios"]).SCodSuc,((objUsario)Session["usuarios"]).SCodAge,
                                                                                                                        ((objUsario)Session["usuarios"]).SCodigoUser,out sError);

        txtFechaI_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaI.Text);
        DateTime sFechaI = txtFechaI_CalendarExtender.SelectedDate.Value;

        string sPvError;
        DataSet dt = (new clsConsultas((objGeneral)Session["servidor"])).CargarDatosP_CUADRE_FINANCIERO_CONTABLE(((objUsario)Session["usuarios"]).SCodigoEmp, sFechaI.ToString(clsVariables.SFormatoFecha), ((objUsario)Session["usuarios"]).SCodigoUser, out sPvError, out sError);
        int iPagina = 1, iLinea = 1;

        string sSucursal = "", sProducto = "";
        sSucursal = dt.Tables[0].Rows[0]["descripcion_sucursal"].ToString();
        crearEncabezadoPagina(doc, dtDatos.Tables[0], sSucursal, iPagina.ToString());
        for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
        {
            if (!dt.Tables[0].Rows[i]["descripcion_sucursal"].ToString().Equals(sSucursal))
            {
                iPagina++;
                iLinea = 1;
                doc.NewPage();
                sSucursal = dt.Tables[0].Rows[i]["descripcion_sucursal"].ToString();
                sProducto = "";//dt.Tables[0].Rows[i]["codigo_producto"].ToString();
                crearEncabezadoPagina(doc, dtDatos.Tables[0], sSucursal, iPagina.ToString());
            }

            if (!dt.Tables[0].Rows[i]["codigo_producto"].ToString().Equals(sProducto))
            {
                sProducto = dt.Tables[0].Rows[i]["codigo_producto"].ToString();
                PdfPTable PdfTable = new PdfPTable(4);
                PdfPCell PdfPCell = null;
                float[] widths = new float[] { 400f, 100f, 400f, 100f };
                PdfTable.SetWidths(widths);
                PdfTable.WidthPercentage = 100;
                PdfTable.DefaultCell.BorderWidth = 0;
                PdfPCell = new PdfPCell(new Phrase(new Chunk(dt.Tables[0].Rows[i]["descripcion_producto"].ToString(), _smallFont)));
                PdfTable.AddCell(PdfPCell);
                PdfPCell = new PdfPCell(new Phrase(new Chunk(" ", _smallFont)));
                PdfTable.AddCell(PdfPCell);
                PdfPCell = new PdfPCell(new Phrase(new Chunk(dt.Tables[0].Rows[i]["descripcion_producto"].ToString(), _smallFont)));
                PdfTable.AddCell(PdfPCell);
                PdfPCell = new PdfPCell(new Phrase(new Chunk(" ", _smallFont)));
                PdfTable.AddCell(PdfPCell);
                doc.Add(PdfTable); // add pdf table to the document 

                PdfTable = new PdfPTable(4);
                PdfPCell = null;
                widths = new float[] { 400f, 100f, 400f, 100f };
                PdfTable.SetWidths(widths);
                PdfTable.WidthPercentage = 100;
                PdfTable.DefaultCell.BorderWidth = 0;
                PdfPCell = new PdfPCell(new Phrase(new Chunk(dt.Tables[0].Rows[i]["descripcion_cue_codigo"].ToString() + "  -  " + dt.Tables[0].Rows[i]["cue_codigo"].ToString(), _smallFont)));
                PdfTable.AddCell(PdfPCell);
                PdfPCell = new PdfPCell(new Phrase(new Chunk(dt.Tables[0].Rows[i]["saldo_financiero"].ToString(), _smallFont)));
                PdfTable.AddCell(PdfPCell);
                PdfPCell = new PdfPCell(new Phrase(new Chunk(dt.Tables[0].Rows[i]["descripcion_cue_codigo"].ToString(), _smallFont)));
                PdfTable.AddCell(PdfPCell);
                PdfPCell = new PdfPCell(new Phrase(new Chunk(dt.Tables[0].Rows[i]["saldo_contable"].ToString(), _smallFont)));
                PdfTable.AddCell(PdfPCell);
                doc.Add(PdfTable); // add pdf table to the document 
            }
            else
            {
                PdfPTable PdfTable = new PdfPTable(4);
                PdfPCell PdfPCell = null;
                float[] widths = new float[] { 400f, 100f, 400f, 100f };
                PdfTable.SetWidths(widths);
                PdfTable.WidthPercentage = 100;
                PdfTable.DefaultCell.BorderWidth = 0;
                PdfPCell = new PdfPCell(new Phrase(new Chunk(dt.Tables[0].Rows[i]["descripcion_cue_codigo"].ToString() + "  -  " + dt.Tables[0].Rows[i]["cue_codigo"].ToString(), _smallFont)));
                PdfTable.AddCell(PdfPCell);
                PdfPCell = new PdfPCell(new Phrase(new Chunk(dt.Tables[0].Rows[i]["saldo_financiero"].ToString(), _smallFont)));
                PdfTable.AddCell(PdfPCell);
                PdfPCell = new PdfPCell(new Phrase(new Chunk(dt.Tables[0].Rows[i]["descripcion_cue_codigo"].ToString(), _smallFont)));
                PdfTable.AddCell(PdfPCell);
                PdfPCell = new PdfPCell(new Phrase(new Chunk(dt.Tables[0].Rows[i]["saldo_contable"].ToString(), _smallFont)));
                PdfTable.AddCell(PdfPCell);
                doc.Add(PdfTable); // add pdf table to the document 
            }

        }

        
        //doc.NewPage();
        //iPagina++;
        //crearEncabezadoPagina(doc, dtDatos.Tables[0], iPagina.ToString());
        string ruta = Server.MapPath("~/pdf/rpMiRpt_cuadrosfinancieros" + ((objUsario)Session["usuarios"]).SCodigoUser + ".pdf");
        Iframe1.Attributes["src"] = "printpdf.aspx?pagina=" + ruta;
        
    }

    void crearEncabezadoPagina(iTextSharp.text.Document doc, DataTable dt,string sSucursal, string pagina)
    {
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_LEFT, _SubTituloFont, new Chunk(dt.Rows[0]["empresa"].ToString()));
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_LEFT, _SubTituloFont, new Chunk(sSucursal));
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_CENTER, _TituloFont, new Chunk("CONTROL DE CUADRE (DEPOSITOS)"));
        string sFecha = "Fecha de Emision: " + DateTime.Now.ToString() + "  -  USUARIO:  " + dt.Rows[0]["usuario"].ToString() + "                   Pagina 00"+pagina;
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_LEFT, _standardFont, new Chunk(sFecha));

        PdfPTable PdfTable = new PdfPTable(2);
        PdfPCell PdfPCell = null;
        float[] widths = new float[] { 500f, 500f };
        PdfTable.SetWidths(widths);
        PdfTable.WidthPercentage = 100;
        PdfTable.DefaultCell.BorderWidth = 0;
        PdfPCell = new PdfPCell(new Phrase(new Chunk("C O N T A B I L I D A D", _smallFont)));
        PdfTable.AddCell(PdfPCell);
        PdfPCell = new PdfPCell(new Phrase(new Chunk("A N E X O", _smallFont)));
        PdfTable.AddCell(PdfPCell);
        doc.Add(PdfTable); // add pdf table to the document 

        PdfTable = new PdfPTable(4);
        PdfPCell = null;
        widths = new float[] { 400f, 100f, 400f, 100f };
        PdfTable.SetWidths(widths);
        PdfTable.WidthPercentage = 100;
        PdfTable.DefaultCell.BorderWidth = 0;
        PdfPCell = new PdfPCell(new Phrase(new Chunk("D E T A L L E", _smallFont)));
        PdfTable.AddCell(PdfPCell);
        PdfPCell = new PdfPCell(new Phrase(new Chunk("V A L O R", _smallFont)));
        PdfTable.AddCell(PdfPCell);
        PdfPCell = new PdfPCell(new Phrase(new Chunk("D E T A L L E", _smallFont)));
        PdfTable.AddCell(PdfPCell);
        PdfPCell = new PdfPCell(new Phrase(new Chunk("V A L O R", _smallFont)));
        PdfTable.AddCell(PdfPCell);
        doc.Add(PdfTable); // add pdf table to the document 

    }

    private void SetStandardPageSize(iTextSharp.text.Document doc)
    {
        // Set margins and page size for the document
        doc.SetMargins(40, 20, 30, 20);
        // There are a huge number of possible page sizes, including such sizes as
        // EXECUTIVE, POSTCARD, LEDGER, LEGAL, LETTER_LANDSCAPE, and NOTE
        doc.SetPageSize(new iTextSharp.text.Rectangle(iTextSharp.text.PageSize.A4.Rotate()));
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




}