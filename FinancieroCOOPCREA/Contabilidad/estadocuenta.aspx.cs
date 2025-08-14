using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Text;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.IO.Ports;
using System.Net;
using ClosedXML.Excel;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI
        ;
    decimal grdTotalD = 0, grdTotalC = 0;
    const string CODIGO_OPCION = "R_CFRMESTCUE";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {


            string sCodigo = "1";
            DataSet dtSucursal = (new CapaDeDatos.clsAccesos((objGeneral)Session["servidor"])).CargarDatosSucursal(sCodigo, out sError);
            cmbSucursal.DataTextField = "descripcion";
            cmbSucursal.DataValueField = "codigo_sucursal";
            cmbSucursal.DataSource = dtSucursal.Tables[0];
            cmbSucursal.DataBind();
            cmbSucursal.SelectedValue = ((objUsario)Session["usuarios"]).SCodSuc;


            DataSet dt = (new clsMonedas((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, "", "", out sError);
            cmbMoneda.DataValueField = "mon_codigo";
            cmbMoneda.DataTextField = "mon_descripcion";
            cmbMoneda.DataSource = dt.Tables[0];
            cmbMoneda.DataBind();
            txtFechaI.Attributes.Add("readonly", "readonly");
            txtFechaI_CalendarExtender.SelectedDate = Convert.ToDateTime("January 1, " + ((objUsario)Session["usuarios"]).SCodigoPer);
            txtFecha.Attributes.Add("readonly", "readonly");
            txtFecha_CalendarExtender.SelectedDate = System.DateTime.Today;

            string sNomInicio, sNomFinal;
            DataSet dt1 = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosCTAIF(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, out sNomInicio, out sNomFinal,
                                                                                                        out sError);
            txtCtaInicial.Text = dt1.Tables[0].Rows[0]["minimo"].ToString();
            lblNomCuentaPlanI.Text = sNomInicio;
            txtCtaFinal.Text = dt1.Tables[0].Rows[0]["maximo"].ToString();
            lblNomCuentaPlanF.Text = sNomFinal;

            pnlVer.Visible = false;
            pnlImprimir.Visible = false;
            if (Session["uno"] != null)
            {
                cmbMoneda.SelectedValue = Session["uno"].ToString();
                txtCtaInicial.Text = Session["dos"].ToString();
                txtCtaFinal.Text = Session["tres"].ToString();
                txtFecha.Text = Session["cuatro"].ToString();
                txtFechaI.Text = Session["cinco"].ToString();
                chkConsolidado.Checked = Convert.ToBoolean(Session["seis"].ToString());
                optEstado.SelectedValue = Session["siete"].ToString();
                cmdVerPantalla_Click(null, null);
            }
        }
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
            DataSet dt = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                            ((objUsario)Session["usuarios"]).SCodSuc, cmbMoneda.SelectedValue.ToString(), "3",
                                                                                                            txtCtaInicial.Text, "", "C", out sError);
            lblNomCuentaPlanI.Text = dt.Tables[0].Rows[0]["cue_descripcion"].ToString();
        }
        catch
        {
            lblNomCuentaPlanI.Text = "Cuenta No Existe";
        }
    }
    protected void cmdCTAF_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtCtaFinal.Text.Length == 0)
            {
                lblNomCuentaPlanF.Text = "Cuenta En Blanco";
                return;
            }
            DataSet dt = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                            ((objUsario)Session["usuarios"]).SCodSuc, cmbMoneda.SelectedValue.ToString(), "3",
                                                                                                            txtCtaFinal.Text, "", "C", out sError);
            lblNomCuentaPlanF.Text = dt.Tables[0].Rows[0]["cue_descripcion"].ToString();
        }
        catch
        {
            lblNomCuentaPlanF.Text = "Cuenta No Existe";
        }
    }
    
    protected void cmdVerPantalla_Click(object sender, EventArgs e)
    {
        txtFecha_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFecha.Text);
        txtFechaI_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaI.Text);
        DateTime sFecha = txtFecha_CalendarExtender.SelectedDate.Value;
        DateTime sFechaI = txtFechaI_CalendarExtender.SelectedDate.Value;


        string sCodigoSuc;

        if (chkConsolidado.Checked)
            sCodigoSuc = "0";
        else
            sCodigoSuc = cmbSucursal.SelectedValue;

        try
        {
            DataSet dt = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosEstadoCuenta(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoSuc,
                                                        ((objUsario)Session["usuarios"]).SCodigoUser, txtCtaInicial.Text, txtCtaFinal.Text, optEstado.SelectedValue.ToString(),
                                                        sFechaI.ToString(clsVariables.SFormatoFecha), sFecha.ToString(clsVariables.SFormatoFecha), ((objUsario)Session["usuarios"]).SCodigoPer,
                                                        chkConsolidado.Checked ? "S" : "N", out sError);

            ViewState.Add("grilla", dt.Tables[1]);
            dtlEstadoCta.DataSource = dt.Tables[0];
            dtlEstadoCta.DataBind();
            pnlVer.Visible = true;
            pnlImprimir.Visible = false;
        }
        catch (Exception ex)
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VER PANTALLA", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VER PANTALLA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public class PDFFooter : PdfPageEventHelper
    {
        // This is the contentbyte object of the writer
        PdfContentByte cb;
        // we will put the final number of pages in a template
        PdfTemplate template;
        // this is the BaseFont we are going to use for the header / footer
        BaseFont bf = null;
        // This keeps track of the creation time
        DateTime PrintTime = DateTime.Now;
        #region Properties
        private string _Title;
        public string Title
        {
            get { return _Title; }
            set { _Title = value; }
        }

        private string _HeaderLeft;
        public string HeaderLeft
        {
            get { return _HeaderLeft; }
            set { _HeaderLeft = value; }
        }
        private string _HeaderRight;
        public string HeaderRight
        {
            get { return _HeaderRight; }
            set { _HeaderRight = value; }
        }
        private Font _HeaderFont;
        public Font HeaderFont
        {
            get { return _HeaderFont; }
            set { _HeaderFont = value; }
        }
        private Font _FooterFont;
        public Font FooterFont
        {
            get { return _FooterFont; }
            set { _FooterFont = value; }
        }

        #endregion

        // write on top of document
        public override void OnOpenDocument(PdfWriter writer, Document document)
        {
            try
            {
                PrintTime = DateTime.Now;
                bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                cb = writer.DirectContent;
                template = cb.CreateTemplate(50, 50);
            }
            catch (DocumentException de)
            {
            }
            catch (System.IO.IOException ioe)
            {
            }

        }

        // write on start of each page
        public override void OnStartPage(PdfWriter writer, Document Doc)
        {

            base.OnStartPage(writer, Doc);
            Rectangle pageSize = Doc.PageSize;

            if (HeaderLeft + HeaderRight != string.Empty)
            {
                PdfPTable HeaderTable = new PdfPTable(2);
                HeaderTable.DefaultCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                HeaderTable.TotalWidth = pageSize.Width - 80;
                HeaderTable.SetWidthPercentage(new float[] { 45, 45 }, pageSize);

                PdfPCell HeaderLeftCell = new PdfPCell(new Phrase(8, HeaderLeft, HeaderFont));
                HeaderLeftCell.Padding = 5;
                HeaderLeftCell.PaddingBottom = 8;
                HeaderLeftCell.BorderWidthRight = 0;
                HeaderTable.AddCell(HeaderLeftCell);
                PdfPCell HeaderRightCell = new PdfPCell(new Phrase(8, HeaderRight, HeaderFont));
                HeaderRightCell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                HeaderRightCell.Padding = 5;
                HeaderRightCell.PaddingBottom = 8;
                HeaderRightCell.BorderWidthLeft = 0;
                HeaderTable.AddCell(HeaderRightCell);
                cb.SetRGBColorFill(0, 0, 0);
                HeaderTable.WriteSelectedRows(0, -1, pageSize.GetLeft(40), pageSize.GetTop(50), cb);
            }
        }

        // write on end of each page
        int cont, suma;

        public override void OnEndPage(PdfWriter writer, Document Doc)
        {
            r2d2 rRuta = new r2d2();

            base.OnEndPage(writer, Doc);
            int pageN = writer.PageNumber;
            String text = "Pagina " + pageN + " de ";
            float len = bf.GetWidthPoint(text, 8);
            Rectangle pageSize = Doc.PageSize;
            cb.SetRGBColorFill(100, 100, 100);
            cb.BeginText();
            cb.SetFontAndSize(bf, 8);
            cb.SetTextMatrix(pageSize.GetRight(100), pageSize.GetBottom(30));
            cb.ShowText(text);
            cb.EndText();
            cb.AddTemplate(template, pageSize.GetRight(100) + len, pageSize.GetBottom(30));

            ///   PARA IMAGEN EN CABECERA
            Rectangle page = Doc.PageSize;
            // Step 2 - create two column table;
            PdfPTable head = new PdfPTable(1);
            head.TotalWidth = page.Width / 8;

            // add header image; PdfPCell() overload sizes image to fit cell
            //PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(@"C:\vimasistem\COOP_CREA_NET\financiero\imagenes\CreaLogo.png"), true); 
            PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(rRuta.pathTemp + @"\imagenes\CreaLogo.png"), true);
            imghead.HorizontalAlignment = Element.ALIGN_RIGHT;
            imghead.Border = Rectangle.NO_BORDER;
            head.AddCell(imghead);

            head.WriteSelectedRows(0, -1, page.Width / 8, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
        }

        //write on close of document
        public override void OnCloseDocument(PdfWriter writer, Document document)
        {
            //base.OnCloseDocument(writer, document);
            base.OnCloseDocument(writer, document);
            template.BeginText();
            template.SetFontAndSize(bf, 8);
            template.SetTextMatrix(0, 0);
            template.ShowText("" + (writer.PageNumber - 1));
            template.EndText();

        }
    }

    r2d2 r = new r2d2();

    protected void cmdPDF_Click(object sender, EventArgs e)
    {
        txtFecha_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFecha.Text);
        txtFechaI_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaI.Text);
        DateTime sFecha = txtFecha_CalendarExtender.SelectedDate.Value;
        DateTime sFechaI = txtFechaI_CalendarExtender.SelectedDate.Value;
        string sConso = "";
        if (chkConsolidado.Checked)
            sConso = "S";
        else
            sConso = "N";

        /*
        string sMes = sFecha.Month.ToString().Length == 1 ? "0" + sFecha.Month.ToString() : sFecha.Month.ToString();
        IframeImprimir.Attributes["src"] = "printpdf.aspx?pagina=printpdfestadocuenta.aspx&hoja=H&parametros={ctaincial=" + txtCtaInicial.Text + "^ctafinal=" + txtCtaFinal.Text + "^estado=" + optEstado.SelectedValue.ToString() +
                                                                                                        "^fechainicial=" + sFechaI.ToString(clsVariables.SFormatoFecha) + "^fechafinal=" + sFecha.ToString(clsVariables.SFormatoFecha) +
                                                                                                        "^consolidado=" + sConso + "}";

        pnlVer.Visible = false;
        pnlImprimir.Visible = true;
        */
        try
        {
            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\EstadoCuenta" + sIP + ".pdf";

            string sCodigoSuc;

            if (chkConsolidado.Checked)
                sCodigoSuc = "0";
            else
                sCodigoSuc = cmbSucursal.SelectedValue;

            DataSet dt = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosEstadoCuenta(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoSuc,
                                                    ((objUsario)Session["usuarios"]).SCodigoUser, txtCtaInicial.Text, txtCtaFinal.Text, optEstado.SelectedValue.ToString(), sFechaI.ToString(clsVariables.SFormatoFecha), sFecha.ToString(clsVariables.SFormatoFecha),
                                                    ((objUsario)Session["usuarios"]).SCodigoPer, sConso, out sError);
            if (sError.Length != 0)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            
            Doc.SetMargins(10f, 9f, 10f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));

            Doc.Open();

            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.BOLDITALIC);
            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
            Font letraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);

            PdfPTable tTitulos = new PdfPTable(1);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tTitulos.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
                                                                    //tcab.TotalWidth = page.Width - 120;                 //Le damos el tamaño de la tabla
                                                                    // tcab.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tTitulos.HorizontalAlignment = 0;
            float[] widthstTitulos = new float[] { .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tTitulos.SetWidths(widthstTitulos);                            //Agregamos los anchos a nuestra tabla
            tTitulos.SpacingBefore = 5f;
            tTitulos.SpacingAfter = 5f;
            PdfPTable tcab = new PdfPTable(4);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tcab.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
                                                                //tcab.TotalWidth = page.Width - 120;                 //Le damos el tamaño de la tabla
                                                                // tcab.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tcab.HorizontalAlignment = 0;
            float[] widthstcab = new float[] { .08f, .2f, .1f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tcab.SetWidths(widthstcab);                            //Agregamos los anchos a nuestra tabla
            tcab.SpacingBefore = 05f;
            //tfinf.SpacingAfter = 30f;



            //        /////**************INICIO CABECERA******************************

            PdfPCell celd = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, letravalorTot));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 4;
            tTitulos.AddCell(celd);

            if (chkConsolidado.Checked == true)
            {
                PdfPCell celd1 = new PdfPCell(new Phrase("CONSOLIDADO", letravalorTot));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_CENTER;
                celd1.Colspan = 4;
                tTitulos.AddCell(celd1);
            }
            else
            {
                PdfPCell celd1 = new PdfPCell(new Phrase(cmbSucursal.SelectedItem.Text, letravalorTot));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_CENTER;
                celd1.Colspan = 4;
                tTitulos.AddCell(celd1);
            }

            PdfPCell celd2 = new PdfPCell(new Phrase("ESTADO DE CUENTA\n\n"
            + "DEL " + Convert.ToDateTime(txtFechaI.Text).ToString("dd/MM/yyyy") + "  AL  " + Convert.ToDateTime(txtFecha.Text).ToString("dd/MM/yyyy") + "\n", letravalorTot));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_CENTER;
            tTitulos.AddCell(celd2);

            Doc.Add(tTitulos);

            string sCuentaCodigo = "";
            int aux = 0;
            Decimal sDebito = 0, sCredito = 0;

            for (int j = 0; j < dt.Tables[0].Rows.Count; j++)
            {
                sCuentaCodigo = dt.Tables[0].Rows[j]["cue_codigo"].ToString();
                sDebito = 0; sCredito = 0;
                try
                {
                    PdfPTable tCab = new PdfPTable(3);
                    tCab.WidthPercentage = 100;
                    tCab.TotalWidth = page.Width - 100;
                    tCab.HorizontalAlignment = 0;
                    float[] widths = new float[] { .1f, .1f, .1f };
                    tCab.SetWidths(widths);
                    tCab.SpacingBefore = 10;

                    PdfPCell celda1 = new PdfPCell(new Phrase("Cuenta: " + dt.Tables[0].Rows[j]["cue_codigo"].ToString(), letraDetalle));
                    celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celda1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCab.AddCell(celda1);

                    PdfPCell celda = new PdfPCell(new Phrase("Saldo A: " + dt.Tables[0].Rows[j]["saldo_anterior"].ToString(), letraDetalle));
                    celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celda.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCab.AddCell(celda);

                    PdfPCell celdb = new PdfPCell(new Phrase("" + dt.Tables[0].Rows[j]["descripcion"].ToString(), letraDetalle));
                    celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCab.AddCell(celdb);

                    Doc.Add(tCab);
                }
                catch (Exception ex)
                {

                }

                try
                {
                    PdfPTable tCabCal = new PdfPTable(10);
                    tCabCal.WidthPercentage = 100;
                    tCabCal.TotalWidth = page.Width - 100;
                    tCabCal.HorizontalAlignment = 0;
                    float[] widths = new float[] { .1f, .1f, .1f, .2f, .2f, .1f, .1f, .1f, .1f, .05f };
                    tCabCal.SetWidths(widths);
                    tCabCal.SpacingBefore = 3;

                    PdfPCell celda1 = new PdfPCell(new Phrase("", letraDetalle));
                    celda1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celda1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCabCal.AddCell(celda1);

                    PdfPCell celda = new PdfPCell(new Phrase("Fecha", letraDetalle));
                    celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celda.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCabCal.AddCell(celda);

                    PdfPCell celdb = new PdfPCell(new Phrase("Comprobante", letraDetalle));
                    celdb.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCabCal.AddCell(celdb);

                    PdfPCell celdc = new PdfPCell(new Phrase("Beneficiario", letraDetalle));
                    celdc.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdc.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabCal.AddCell(celdc);

                    PdfPCell celdd = new PdfPCell(new Phrase("Concepto", letraDetalle));
                    celdd.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdd.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabCal.AddCell(celdd);

                    PdfPCell celde = new PdfPCell(new Phrase("Documento", letraDetalle));
                    celde.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celde.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabCal.AddCell(celde);

                    PdfPCell celdf = new PdfPCell(new Phrase("Débito", letraDetalle));
                    celdf.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdf.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabCal.AddCell(celdf);

                    PdfPCell celdg = new PdfPCell(new Phrase("Crédito", letraDetalle));
                    celdg.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdg.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabCal.AddCell(celdg);

                    PdfPCell celdf1 = new PdfPCell(new Phrase("Saldo", letraDetalle));
                    celdf1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdf1.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabCal.AddCell(celdf1);

                    PdfPCell celdf2 = new PdfPCell(new Phrase("E", letraDetalle));
                    celdf2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdf2.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabCal.AddCell(celdf2);


                    Doc.Add(tCabCal);
                }
                catch (Exception ex)
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : Etiqueta Detalles");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                try
                {
                    PdfPTable tDetCal = new PdfPTable(10);
                    tDetCal.WidthPercentage = 100;
                    tDetCal.TotalWidth = page.Width - 100;
                    tDetCal.HorizontalAlignment = 0;
                    float[] widthsDet = new float[] { .1f, .1f, .1f, .2f, .2f, .1f, .1f, .1f, .1f, .05f };
                    tDetCal.SetWidths(widthsDet);

                    for (int i = aux; i < dt.Tables[1].Rows.Count; i++)
                    {
                        if (sCuentaCodigo == dt.Tables[1].Rows[i]["cue_codigo"].ToString())
                        {
                            PdfPCell celda1 = new PdfPCell(new Phrase(dt.Tables[1].Rows[i]["cue_codigo"].ToString(), letravalorPat));
                            celda1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celda1.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetCal.AddCell(celda1);

                            PdfPCell celda = new PdfPCell(new Phrase(dt.Tables[1].Rows[i]["com_fecha"].ToString(), letravalorPat));
                            celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celda.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetCal.AddCell(celda);

                            PdfPCell celdb = new PdfPCell(new Phrase(dt.Tables[1].Rows[i]["com_numero"].ToString(), letravalorPat));
                            celdb.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetCal.AddCell(celdb);

                            PdfPCell celdc = new PdfPCell(new Phrase(dt.Tables[1].Rows[i]["com_beneficiario"].ToString(), letravalorPat));
                            celdc.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celdc.HorizontalAlignment = Element.ALIGN_CENTER;
                            tDetCal.AddCell(celdc);

                            PdfPCell celdd = new PdfPCell(new Phrase(dt.Tables[1].Rows[i]["com_concepto"].ToString(), letravalorPat));
                            celdd.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celdd.HorizontalAlignment = Element.ALIGN_CENTER;
                            tDetCal.AddCell(celdd);

                            PdfPCell celde = new PdfPCell(new Phrase(dt.Tables[1].Rows[i]["com_cheque"].ToString(), letravalorPat));
                            celde.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celde.HorizontalAlignment = Element.ALIGN_CENTER;
                            tDetCal.AddCell(celde);

                            PdfPCell celdf = new PdfPCell(new Phrase(dt.Tables[1].Rows[i]["debito"].ToString(), letravalorPat));
                            celdf.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celdf.HorizontalAlignment = Element.ALIGN_CENTER;
                            tDetCal.AddCell(celdf);

                            PdfPCell celdg = new PdfPCell(new Phrase(dt.Tables[1].Rows[i]["credito"].ToString(), letravalorPat));
                            celdg.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celdg.HorizontalAlignment = Element.ALIGN_CENTER;
                            tDetCal.AddCell(celdg);

                            PdfPCell celdf1 = new PdfPCell(new Phrase(dt.Tables[1].Rows[i]["saldo"].ToString(), letravalorPat));
                            celdf1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celdf1.HorizontalAlignment = Element.ALIGN_CENTER;
                            tDetCal.AddCell(celdf1);

                            PdfPCell celdf2 = new PdfPCell(new Phrase(dt.Tables[1].Rows[i]["com_Estado"].ToString(), letravalorPat));
                            celdf2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celdf2.HorizontalAlignment = Element.ALIGN_CENTER;
                            tDetCal.AddCell(celdf2);

                            sDebito = sDebito + Convert.ToDecimal(dt.Tables[1].Rows[i]["debito"].ToString());
                            sCredito = sCredito + Convert.ToDecimal(dt.Tables[1].Rows[i]["credito"].ToString());

                            if (dt.Tables[1].Rows.Count -1 == i)
                            {
                                PdfPCell celdeT1 = new PdfPCell(new Phrase("TOTALES ---->>", letraDetalle));
                                celdeT1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celdeT1.HorizontalAlignment = Element.ALIGN_RIGHT;
                                celdeT1.Colspan = 6;
                                tDetCal.AddCell(celdeT1);

                                PdfPCell celdeT2 = new PdfPCell(new Phrase(sDebito.ToString(), letraDetalle));
                                celdeT2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celdeT2.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tDetCal.AddCell(celdeT2);

                                PdfPCell celdeT3 = new PdfPCell(new Phrase(sCredito.ToString(), letraDetalle));
                                celdeT3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celdeT3.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tDetCal.AddCell(celdeT3);

                                PdfPCell celdeT4 = new PdfPCell(new Phrase("", letravalorPat));
                                celdeT4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celdeT4.HorizontalAlignment = Element.ALIGN_CENTER;
                                tDetCal.AddCell(celdeT4);

                                PdfPCell celdeT5 = new PdfPCell(new Phrase("", letravalorPat));
                                celdeT5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celdeT5.HorizontalAlignment = Element.ALIGN_CENTER;
                                tDetCal.AddCell(celdeT5);
                            }
                        }
                        else
                        {
                            PdfPCell celdeT1 = new PdfPCell(new Phrase("TOTALES ---->>", letraDetalle));
                            celdeT1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celdeT1.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celdeT1.Colspan = 6;
                            tDetCal.AddCell(celdeT1);

                            PdfPCell celdeT2 = new PdfPCell(new Phrase(sDebito.ToString(), letraDetalle));
                            celdeT2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celdeT2.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tDetCal.AddCell(celdeT2);

                            PdfPCell celdeT3 = new PdfPCell(new Phrase(sCredito.ToString(), letraDetalle));
                            celdeT3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celdeT3.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tDetCal.AddCell(celdeT3);

                            PdfPCell celdeT4 = new PdfPCell(new Phrase("", letravalorPat));
                            celdeT4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celdeT4.HorizontalAlignment = Element.ALIGN_CENTER;
                            tDetCal.AddCell(celdeT4);

                            PdfPCell celdeT5 = new PdfPCell(new Phrase("", letravalorPat));
                            celdeT5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celdeT5.HorizontalAlignment = Element.ALIGN_CENTER;
                            tDetCal.AddCell(celdeT5);

                            aux = i;
                            break;
                        }
                    }

                    Doc.Add(tDetCal);
                }
                catch (Exception ex)
                {
                
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLES", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLES");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }

            Doc.Close();
            string path = fic;
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                Response.TransmitFile(path);
            }
        }
        catch (Exception ex)
        {

        }
    }
    protected void cmdExcel_Click(object sender, EventArgs e)
    {
        txtFecha_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFecha.Text);
        txtFechaI_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaI.Text);
        DateTime sFecha = txtFecha_CalendarExtender.SelectedDate.Value;
        DateTime sFechaI = txtFechaI_CalendarExtender.SelectedDate.Value;
        string sCodigoSuc = "";

        if (chkConsolidado.Checked)
            sCodigoSuc = "0";
        else
            sCodigoSuc = cmbSucursal.SelectedValue;
        try
        {
            DataSet dt = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosEstadoCuenta(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoSuc,
                                            ((objUsario)Session["usuarios"]).SCodigoUser, txtCtaInicial.Text, txtCtaFinal.Text, optEstado.SelectedValue.ToString(),
                                            sFechaI.ToString(clsVariables.SFormatoFecha), sFecha.ToString(clsVariables.SFormatoFecha), ((objUsario)Session["usuarios"]).SCodigoPer,
                                            chkConsolidado.Checked ? "S" : "N", out sError);

            if (sError.Length != 0)
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR ARCHIVO EXCEL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR ARCHIVO EXCEL");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            DataTable dtp = new DataTable();
            dtp.Columns.Add("Fecha");
            dtp.Columns.Add("Comprobante");
            dtp.Columns.Add("Beneficiario");
            dtp.Columns.Add("Concepto");
            dtp.Columns.Add("Documento");

            dtp.Columns.Add("compDeducible");

            dtp.Columns.Add("Debito");
            dtp.Columns.Add("Credito");
            dtp.Columns.Add("Saldo");
            dtp.Columns.Add("Estado");
            dtp.Columns.Add("CodigoSucursal");
            dtp.Columns.Add("Observaciones");
            //

            string sSaldo = "0";
            decimal dDebito = 0, dCredito = 0;
            for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
            {

                dtp.Rows.Add("Cuenta", "" + dt.Tables[0].Rows[i]["cue_codigo"].ToString(), "", "", "", "Saldo A", dt.Tables[0].Rows[i]["saldo_anterior"].ToString(),"","");
                dtp.Rows.Add("Descripcion", dt.Tables[0].Rows[i]["descripcion"].ToString(), "", "", "", "", "", "", "");

                //dDebito += Convert.ToDecimal(dt.Tables[1].Rows[i]["Debito"].ToString());
                //dCredito += Convert.ToDecimal(dt.Tables[1].Rows[i]["Credito"].ToString());

                DataTable dt1 = dt.Tables[1];
                EnumerableRowCollection<DataRow> queryAllCustomers = from order
                                                                            in dt1.AsEnumerable()
                                                                     where order.Field<string>("cue_codigo") == dt.Tables[0].Rows[i]["cue_codigo"].ToString()
                                                                     select order;

                grdTotalD = 0;
                grdTotalC = 0;
                DataView view = queryAllCustomers.AsDataView();

                dtp.Rows.Add("Fecha", "numero", "Beneficiario", "Concepto", "Documento", "compDeducible", "Debito", "Credito", "Saldo", "Estado","CodigoSucursal", "Observaciones");

                foreach (DataRowView drv in view)
                {
                    grdTotalD += Convert.ToDecimal(drv["Debito"].ToString());
                    grdTotalC += Convert.ToDecimal(drv["Credito"].ToString());
                    dtp.Rows.Add(drv["COM_FECHA"].ToString(),
                                    drv["COM_NUMERO"].ToString(),
                                    drv["COM_BENEFICIARIO"].ToString(),
                                    drv["COM_CONCEPTO"].ToString(),
                                    drv["COM_CHEQUE"].ToString(),

                                     drv["com_deducible"].ToString(),

                                    Convert.ToDecimal(drv["Debito"].ToString()),
                                    Convert.ToDecimal(drv["Credito"].ToString()),
                                    Convert.ToDecimal(drv["saldo"].ToString()),
                                    drv["COM_ESTADO"].ToString(),
                                    drv["codigo_sucursal"].ToString(),
                                    drv["movi_observac"].ToString()
                                    );
                }
                dtp.Rows.Add("", "", "", "","", "Total=====>", Convert.ToDecimal(grdTotalD), Convert.ToDecimal(grdTotalC), "", "");
                dtp.Rows.Add("", "", "", "", "", "", "", "", "");
            }

            dtp.Rows.Add("", "", "", "", "", "", "", "", "");
            dtp.Rows.Add("", "", "","", "", "TOTALES", Convert.ToDecimal(dDebito), Convert.ToDecimal(dCredito), "", "");
            
            var workbook = new XLWorkbook();
            var currentRow = 1;
            var worksheet = workbook.Worksheets.Add("Estado de Cuenta");
                
            for (var i = 0; i < dtp.Columns.Count; i++) 
            {
                worksheet.Cell(currentRow, i + 1).SetValue(dtp.Columns[i].ColumnName);
                worksheet.Cell(currentRow, i + 1).Style
                                                    .Font.SetFontSize(12)
                                                    .Font.SetBold(true)
                                                    .Font.SetFontColor(XLColor.White)
                                                    .Fill.SetBackgroundColor(XLColor.FromArgb(1, 0, 100, 191))
                                                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center);
            }

            // Generacion de cuerpo/contenido
            for (int i = 0; i < dtp.Rows.Count; i++)
            {
                currentRow++;
                for (var j = 0; j < dtp.Columns.Count; j++)
                {
                    double n;
                    var isNumeric = double.TryParse(dtp.Rows[i][j].ToString(), out n);
                    worksheet.Cell(currentRow, j + 1).SetValue(dtp.Rows[i][j]);

                    if (isNumeric)
                    {
                        if (j == 1 || j == 9)
                        {
                            if (j == 1)
                            {
                                worksheet.Cell(currentRow, j + 1).Style.ToString();
                                worksheet.Cell(currentRow, j + 1).DataType = XLCellValues.Text;
                            }
                            else
                            {
                                worksheet.Cell(currentRow, j + 1).Style.NumberFormat.Format = "0";
                                worksheet.Cell(currentRow, j + 1).DataType = XLCellValues.Number;
                            }
                        }
                        else
                        {
                            worksheet.Cell(currentRow, j + 1).Style
                                        .NumberFormat.Format = "0.00";
                            worksheet.Cell(currentRow, j + 1).DataType = XLCellValues.Number;
                        }
                    } 

                }
            }

            // Ajustamos ancho de columnas al contenido
            worksheet.Columns().AdjustToContents();

            var file = Server.MapPath("~/xls/estadocuenta" + ((objUsario)Session["usuarios"]).SCodigoUser + ".xlsx");
            workbook.SaveAs(file);
            Response.Redirect("~/printxls.aspx?archivo=" + file);

        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXECEL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR EXECEL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void dtlEstadoCta_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        GridView gridResponses = (GridView)e.Item.FindControl("grdEstadoCta");
        BindGrid(gridResponses, (string)dtlEstadoCta.DataKeys[e.Item.ItemIndex]); 
    }
    private void BindGrid(GridView GridView, string questionId)
    {
        DataTable dt = (DataTable)ViewState["grilla"];
        EnumerableRowCollection<DataRow> queryAllCustomers = from order
                                                                    in dt.AsEnumerable()
                                                             where order.Field<string>("cue_codigo") == questionId
                                                             select order;

        grdTotalD = 0;
        grdTotalC = 0;
        DataView view = queryAllCustomers.AsDataView();
        GridView.DataSource = view;
        GridView.DataBind();
    }
    protected void grdBalance_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                grdTotalD += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "DEBITO"));
            }
            catch { }
            try
            {
                grdTotalC += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "CREDITO"));
            }
            catch { }
        }
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            ((Label)e.Row.FindControl("lblTotalDebito")).Text = grdTotalD.ToString();
            ((Label)e.Row.FindControl("lblTotalCredito")).Text = grdTotalC.ToString();
        }
    }

    protected void grdEstadoCta_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "select")
        {
           // int rowNum = int.Parse(e.CommandArgument.ToString());
            GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
            string id = ((LinkButton)row.FindControl("linkButton1")).Text;
            string sPeriodo = Convert.ToDateTime(((Label)row.FindControl("lblFechaGRD")).Text).ToString("yyyy");
            string sCodigoSucursal= ((Label)row.FindControl("lblCodigoSucursalGRD")).Text;

            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "COMPROBANTES", "NuevaPestanaContabilidad('" + id + "','" + sCodigoSucursal + "','" + sPeriodo + "');", true);
        }
    }

    protected void btnCtaI_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes["src"] = "listadoPlanCuentas.aspx?tipoCuenta=3&codigomoneda=" + cmbMoneda.SelectedValue.ToString() + "&textoretorno=hdI";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkay()";
        ModalPopupExtender1.OnCancelScript = "Cancelar()";
        ModalPopupExtender1.Show();
    }

    protected void btnCtaF_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes["src"] = "listadoPlanCuentas.aspx?tipoCuenta=3&codigomoneda=" + cmbMoneda.SelectedValue.ToString() + "&textoretorno=hdF";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkay1()";
        ModalPopupExtender1.OnCancelScript = "Cancelar1()";
        ModalPopupExtender1.Show();
    }
}