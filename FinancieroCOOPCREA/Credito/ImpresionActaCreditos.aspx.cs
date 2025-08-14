using CapaDatosObjetos;
using CapaDeDatosCredito;
using CapaDeDatosDocumentologia;
using Ionic.Zip;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using iTextSharp.text.pdf.security;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Pkcs;
using Org.BouncyCastle.X509;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeValidacion;

public partial class Credito_ImpresionActaCreditos : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CRED_IMP_ACT_CRED_ANL_CRED";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OkButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            //--ANL_CRED: Analista de credito
            //--DIR_NEG: Director de negocios
            //--GERENCIA: Genrente

            if (((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "ANL_CRED" &&
                ((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "DIGIT")
            {
                OKMessageBox2.ShowMessage("Estimado usuario no tiene permisos para esta opción." + ((objUsario)Session["usuarios"]).SCodigoRol);
                return;
            }

            btnGenPdf.Enabled = false;
            btnFirmarDocumento.Enabled = false;
            td_ImgDoc.Visible = false;
            ImgBtnExitFullScreem.Visible = false;
            btnRegresar.Visible = false;
            TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            TxtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            rblBusquedaActas_SelectedIndexChanged(null, null);

            rblTipoBusqueda_SelectedIndexChanged(null, null);
        }
    }

    void omb_OkButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Default2.aspx");
    }

    private void _listaActasCredito(string sBusquedaActas,string sNumeroActa,string sCodigoUsuario, string sFechaIncial, string sFechaFinal, string sCabDetalle, out DataSet dsOUT, out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error;

        sEtiqueta = "";
        sMensajeError = "";

        dsOUT = null;

        try
        {
            DataSet ds = (new clsActasCredito((objGeneral)Session["servidor"]))._listaActas(sBusquedaActas,sCodigoUsuario, ((objUsario)Session["usuarios"]).SCodigoRol,
                                                                                            sNumeroActa, sFechaIncial, sFechaFinal, sCabDetalle, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    dsOUT = ds;
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : CONSULTA ACTAS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : CONSULTA ACTAS";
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

            sEtiqueta = "Exception : CONSULTA ACTAS";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void rblBusquedaActas_SelectedIndexChanged(object sender, EventArgs e)
    {
        divReferencia.Visible = false;
        divFechas.Visible = false;

        txtReferencia.Text = "";
        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        TxtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        if (rblBusquedaActas.SelectedValue == "NA" || rblBusquedaActas.SelectedValue == "NC")
            divReferencia.Visible = true;

        if (rblBusquedaActas.SelectedValue == "FE")
            divFechas.Visible = true;
    }
    protected void btnBuscarCredAprob_Click(object sender, EventArgs e)
    {

        /*Byte[] bytes = File.ReadAllBytes(@"C:\Firmas\JOHANNA MARIBEL CALDERON REGALADO 180621151158.p12");
        String file = Convert.ToBase64String(bytes);
        txtObservacion.Text = file;
        return;*/
        /*txtObservacion.Text = clsEncryptAES.EncryptStringAES(txtObservacion.Text);
        return;*/

       DataSet ds = (new clsActasCredito((objGeneral)Session["servidor"])).ListaBandejaAnalistas(
            ((objUsario)Session["usuarios"]).SCodigoEmp,
            ((objUsario)Session["usuarios"]).SCodigoUser,
            TxtFechaInicial.Text,
            TxtFechaFinal.Text,
            out sError);

        Session.Add("ds_impresion_acta_creditos", ds);

        if (sError.Length == 0)
        {
            grdCreditosApro.DataSource = (Session["ds_impresion_acta_creditos"] as DataSet).Tables[0];
            grdCreditosApro.DataBind();
            if (ds.Tables[0].Rows.Count > 0)
            {

            }
        }
        else
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ATENCIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ATENCIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    r2d2 r = new r2d2();

    class PdfWriterEvents : IPdfPageEvent
    {
        string watermarkText = string.Empty;

        public PdfWriterEvents(string watermark)
        {
            watermarkText = "COOP. CREA LTDA.";
        }

        public void OnOpenDocument(PdfWriter writer, Document document) { }
        public void OnCloseDocument(PdfWriter writer, Document document) { }
        public void OnStartPage(PdfWriter writer, Document document)
        {
            float fontSize = 60;
            float xPosition = 350;
            float yPosition = 270;
            float angle = 45;
            try
            {
                PdfContentByte under = writer.DirectContentUnder;
                BaseFont baseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.WINANSI, BaseFont.EMBEDDED);
                under.BeginText();
                under.SetColorFill(BaseColor.LIGHT_GRAY);
                under.SetFontAndSize(baseFont, fontSize);
                under.ShowTextAligned(PdfContentByte.ALIGN_CENTER, watermarkText, xPosition, yPosition, angle);
                under.EndText();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
            }
        }
        public void OnEndPage(PdfWriter writer, Document document) { }
        public void OnParagraph(PdfWriter writer, Document document, float paragraphPosition) { }
        public void OnParagraphEnd(PdfWriter writer, Document document, float paragraphPosition) { }
        public void OnChapter(PdfWriter writer, Document document, float paragraphPosition, Paragraph title) { }
        public void OnChapterEnd(PdfWriter writer, Document document, float paragraphPosition) { }
        public void OnSection(PdfWriter writer, Document document, float paragraphPosition, int depth, Paragraph title) { }
        public void OnSectionEnd(PdfWriter writer, Document document, float paragraphPosition) { }
        public void OnGenericTag(PdfWriter writer, Document document, Rectangle rect, String text) { }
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
                PdfPTable HeaderTable = new PdfPTable(0);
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
                HeaderTable.WriteSelectedRows(0, -1, pageSize.GetLeft(20), pageSize.GetTop(30), cb);
            }
        }

        // write on end of each page
        int cont, suma;

        public override void OnEndPage(PdfWriter writer, Document Doc)
        {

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
            //  PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(@"C:\vimasistem\COOP_CREA_VERSION2\financiero\imagenes\LogoCrea.jpg"), true);
            //PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(@"C:\server\financieroAlterno\imagenes\LogoCrea.jpg"), true);
            //imghead.HorizontalAlignment = Element.ALIGN_RIGHT;
            //imghead.Border = Rectangle.NO_BORDER;
            //head.AddCell(imghead);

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

    protected void btnbtnGuardar_Click(object sender, EventArgs e)
    {
        string sPV_Error = "";
        string msg = string.Empty;
        string msgError = string.Empty;
        string observacion = txtObservacion.Text;

        if (observacion.Length == 0)
        {
            OKMessageBox1.ShowMessage("Debe ingresar una observación.", "ATENCIÓN");
            return;
        }

        DataTable dt = (Session["ds_impresion_acta_creditos"] as DataSet).Tables[0];

        if (TxtFechaInicial.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Por favor ingrese la fecha inicial que sera considerado para la fecha del acta.");
            return;
        }


        bool trxOk = (new clsActasCredito((objGeneral)Session["servidor"])).GrabaActaAnalistas(dt, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, observacion, ((objUsario)Session["usuarios"]).SNombreMaquina,TxtFechaInicial.Text,out sPV_Error, out sError);
        if (trxOk)
        {
            if (sPV_Error.Length == 0)
            {
                OKMessageBox1.ShowMessage("Acta generada correctamente.", "ATENCIÓN");
                btnGenPdf.Visible = true;
                return;
            }
            else
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR ACTAS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR ACTAS");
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
          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ATENCIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ATENCIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void cmbEstado_SelectedIndexChanged(object sdocandoender, EventArgs e)
    {
        //txtNumCredAprobados.Text = "0";
        //txtTotalCredAprobados.Text = "0";

        for (int i = 0; i < grdCreditosApro.Rows.Count; i++)
        {
            string sEstado = ((DropDownList)grdCreditosApro.Rows[i].FindControl("cmbEstado")).SelectedValue.ToString();
            string sValor = ((LinkButton)grdCreditosApro.Rows[i].FindControl("lnkValorGRDDAT")).Text;
            if (sEstado.Equals("A"))
            {
                grdCreditosApro.Rows[i].BackColor = System.Drawing.Color.LightGreen;

                //txtTotalCredAprobados.Text = (Convert.ToDecimal(txtTotalCredAprobados.Text) + Convert.ToDecimal(sValor)).ToString();
                //txtNumCredAprobados.Text = (Convert.ToDecimal(txtNumCredAprobados.Text) + 1).ToString();
            }

            if (sEstado.Equals("N"))
            {
                grdCreditosApro.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#FA5858");
            }

            if (sEstado == "P" || sEstado == "T")
            {
                grdCreditosApro.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#F4FA58");
            }
        }
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        divBC.Visible = false;
        divBA.Visible = false;
        divBusquedaActas.Visible = false;
        divReferencia.Visible = false;
        divFechas.Visible = false;

        grdCreditosApro.Visible = false;
        grdListaCreditoActa.Visible = false;

        grdCreditosApro.DataSource = null;
        grdCreditosApro.DataBind();

        grdListaCreditoActa.DataSource = null;
        grdListaCreditoActa.DataBind();

        if (rblTipoBusqueda.SelectedValue == "BC")
        {
            divBC.Visible = true;
            divFechas.Visible = true;
            grdCreditosApro.Visible = true;
        }
        else
        {
            divBA.Visible = true;
            divBusquedaActas.Visible = true;
            divReferencia.Visible = true;
            grdListaCreditoActa.Visible = true;
        }
    }

    protected void btnBuscaActas_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        DataSet dsOUT = null;
        try
        {
            _listaActasCredito(rblBusquedaActas.SelectedValue, txtReferencia.Text.Length == 0 ? "-1" : txtReferencia.Text, ((objUsario)Session["usuarios"]).SCodigoUser, TxtFechaInicial.Text, TxtFechaFinal.Text, "C", out dsOUT, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                grdListaActas.DataSource = dsOUT.Tables[0];
                grdListaActas.DataBind();
            }
            else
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
        catch (Exception ex)
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSQUEDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSQUEDA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdListaActas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "detalle")
        {
            grdCreditosApro.Visible = false;

            grdCreditosApro.DataSource = null;
            grdCreditosApro.DataBind();

            DataSet dsOUT = null;
            string sMensajeError, sEtiqueta;

            try
            {
                for (int i = 0; i < grdListaActas.Rows.Count; i++)
                    grdListaActas.Rows[i].BackColor = System.Drawing.Color.White;


                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdListaActas.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
                lblCodigoActa.Text = ((Label)grdListaActas.Rows[rowNum].FindControl("lblNumeroActaGRDLSTACT")).Text;
                lblCodigoUsuarioF1.Text = ((Label)grdListaActas.Rows[rowNum].FindControl("lblCodigoUsuarioGRDLSTACT")).Text;
                lblCodigoUsuarioF2.Text = ((Label)grdListaActas.Rows[rowNum].FindControl("lblCodigoUsuDirectosNegoGRDLSTACT")).Text;
                lblFirma1.Text = ((Label)grdListaActas.Rows[rowNum].FindControl("lblFirma1GRDLSTACT")).Text;
                lblFirma2.Text = ((Label)grdListaActas.Rows[rowNum].FindControl("lblFirma2GRDLSTACT")).Text;
                lblFirma3.Text = ((Label)grdListaActas.Rows[rowNum].FindControl("lblFirma3GRDLSTACT")).Text;

                _listaActasCredito("",((Label)grdListaActas.Rows[rowNum].FindControl("lblNumeroActaGRDLSTACT")).Text, ((Label)grdListaActas.Rows[rowNum].FindControl("lblCodigoUsuarioGRDLSTACT")).Text, TxtFechaInicial.Text, TxtFechaFinal.Text, "D", out dsOUT, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    grdListaCreditoActa.DataSource = dsOUT.Tables[0];
                    grdListaCreditoActa.DataBind();

                    btnGenPdf.Enabled = true;
                    btnFirmarDocumento.Enabled = true;
                }
                else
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
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "pdf")
        {
            try
            {
                for (int i = 0; i < grdListaActas.Rows.Count; i++)
                    grdListaActas.Rows[i].BackColor = System.Drawing.Color.White;


                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdListaActas.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
                lblCodigoActa.Text = ((Label)grdListaActas.Rows[rowNum].FindControl("lblNumeroActaGRDLSTACT")).Text;
                lblCodigoUsuarioF1.Text = ((Label)grdListaActas.Rows[rowNum].FindControl("lblCodigoUsuarioGRDLSTACT")).Text;
                lblCodigoUsuarioF2.Text = ((Label)grdListaActas.Rows[rowNum].FindControl("lblCodigoUsuDirectosNegoGRDLSTACT")).Text;
                lblFirma1.Text = ((Label)grdListaActas.Rows[rowNum].FindControl("lblFirma1GRDLSTACT")).Text;
                lblFirma2.Text = ((Label)grdListaActas.Rows[rowNum].FindControl("lblFirma2GRDLSTACT")).Text;
                lblFirma3.Text = ((Label)grdListaActas.Rows[rowNum].FindControl("lblFirma3GRDLSTACT")).Text;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "IMP TABLA DE AMORTIZACION", "ImprimePDF();", true);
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : PDF", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : PDF");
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

    private void ImprimirActas(string sCodigoUsuario, string sImprime,out string sNombreArchvio, out string sRuta, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        sRuta = "";
        sNombreArchvio = "";

        try
        {
            string pathV = r.pathTemp;
            string sIP = Request.UserHostAddress;
            string filePdf = "Reporte_" + DateTime.Now.Ticks + ".pdf";
            sNombreArchvio = "Reporte_" + DateTime.Now.Ticks + "F.pdf";

            string rutaPrin;
            DataSet dsOUT = null;
            rutaPrin = @"C:\tempFirmasActasCreditos";
            Directory.CreateDirectory(rutaPrin);
            string fic = rutaPrin + @"\" + filePdf;

            _listaActasCredito("",lblCodigoActa.Text, sCodigoUsuario,TxtFechaInicial.Text, TxtFechaFinal.Text, "D", out dsOUT, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
                return;

            Document document = new Document(iTextSharp.text.PageSize.LETTER);
            document.SetMargins(40.0f, 35.0f, 95.0f, 60f);
            iTextSharp.text.Rectangle page = document.PageSize; //Obtenemos el tamaño total 
            //Doc.AddAuthor("Juancar Barrera");
            document.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

            PdfWriter writer = PdfWriter.GetInstance(document, new System.IO.FileStream(fic, System.IO.FileMode.Create));
            writer.PageEvent = new PDFFooter();   ///funcion para numeros de pagina
            document.Open();
            PdfContentByte cb = writer.DirectContent;

            Font LetTitulos = FontFactory.GetFont(FontFactory.TIMES, 14, Font.BOLD);
            Font LetSubt = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
            Font fontTextHead = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

            Font letraTablaCab = FontFactory.GetFont(FontFactory.TIMES, 5, Font.BOLD, BaseColor.WHITE);
            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 16, Font.BOLD);
            Font letravalorencabeza = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraestado = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);

            Font SubtitulosCabDet = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.WHITE);

            PdfPTable tcab = new PdfPTable(1);
            tcab.WidthPercentage = 100;
            //tcab.TotalWidth = page.Width - 120;
            tcab.HorizontalAlignment = 0;
            float[] widthstcab = new float[] { .3f };
            tcab.SetWidths(widthstcab);
            tcab.SpacingBefore = 5;
            tcab.SpacingAfter = 5;

            iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(pathV + @"imagenes\CreaLogo.png");
            imagen.BorderWidth = 0;
            imagen.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
            //float percentage = 0.0f;
            //percentage = 50 / imagen.Width;
            imagen.ScalePercent(0.9f * 100);
            //imagen.ScaleAbsolute(imagen.Width, imagen.Height);

            //--TITULO--
            PdfPCell titulo = new PdfPCell(new Phrase("ACTA DE CREDITOS APROBADOS\n\n", LetTitulos));
            titulo.BorderColor = iTextSharp.text.BaseColor.WHITE;
            titulo.HorizontalAlignment = Element.ALIGN_CENTER;
            tcab.AddCell(titulo);

            PdfPCell NumAct = new PdfPCell(new Phrase("ACTA DE APROBACIÓN Nro. " + dsOUT.Tables[0].Rows[0]["numero_acta"].ToString() + " DE COMITÉ DE CRÉDITO DE LA COOPERATIVA DE AHORRO Y CRÉDITO CREA LTDA.", LetSubt));
            NumAct.BorderColor = iTextSharp.text.BaseColor.WHITE;
            NumAct.HorizontalAlignment = Element.ALIGN_CENTER;
            tcab.AddCell(NumAct);

            PdfPCell cel = new PdfPCell(new Phrase("\n" + "En la Agencia Matriz de la Cooperativa de Ahorro y Crédito \"CREA\" con base al procedimiento de  revisión  del Comité  de  Crédito, " +
                "se procede  a  considerar  los  créditos  con el afán de revisar y aprobar las   solicitudes  de  crédito de los siguientes socios mismos que una vez  que  han sido analizadas y " +
                "firmadas se dará por entendido que han cumplido con todos los requisitos necesarios para su aprobación:", fontTextHead));
            cel.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            cel.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tcab.AddCell(cel);

            //System.IO.StringWriter sw = new System.IO.StringWriter();
            //string html = sw.ToString();
            document.Add(tcab);


            PdfPTable DatDet = new PdfPTable(12);
            DatDet.WidthPercentage = 100;
            DatDet.TotalWidth = page.Width - 70;
            DatDet.LockedWidth = true;
            DatDet.HorizontalAlignment = 0;
            float[] widthstDatCred = new float[] { .05f, .1f, .3f, .1f, .1f, .1f, .1f, .1f, .1f, .3f, .1f, .2f };
            DatDet.SetWidths(widthstDatCred);
            DatDet.SpacingBefore = 10f;

            PdfPCell celd10 = new PdfPCell(new Phrase(("Nro"), letraTablaCab));
            celd10.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd10.BackgroundColor = new BaseColor(0, 100, 191, 1);
            celd10.HorizontalAlignment = Element.ALIGN_CENTER;
            DatDet.AddCell(celd10);

            PdfPCell celd101 = new PdfPCell(new Phrase(("FECHA APROB."), letraTablaCab));
            celd101.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd101.BackgroundColor = new BaseColor(0, 100, 191, 1);
            celd101.HorizontalAlignment = Element.ALIGN_CENTER;
            DatDet.AddCell(celd101);

            PdfPCell celd15 = new PdfPCell(new Phrase(("NOMBRE SOCIO"), letraTablaCab));
            celd15.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd15.BackgroundColor = new BaseColor(0, 100, 191, 1);
            celd15.HorizontalAlignment = Element.ALIGN_CENTER;
            DatDet.AddCell(celd15);

            PdfPCell celd12 = new PdfPCell(new Phrase(("NRO. SOLICITUD DE CRÉDITO"), letraTablaCab));
            celd12.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd12.BackgroundColor = new BaseColor(0, 100, 191, 1);
            celd12.HorizontalAlignment = Element.ALIGN_CENTER;
            DatDet.AddCell(celd12);

            PdfPCell celd16 = new PdfPCell(new Phrase(("AGENCIA"), letraTablaCab));
            celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd16.BackgroundColor = new BaseColor(0, 100, 191, 1);
            celd16.HorizontalAlignment = Element.ALIGN_CENTER;
            DatDet.AddCell(celd16);

            PdfPCell celd13 = new PdfPCell(new Phrase(("TIPO CRÉDITO"), letraTablaCab));
            celd13.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd13.BackgroundColor = new BaseColor(0, 100, 191, 1);
            celd13.HorizontalAlignment = Element.ALIGN_CENTER;
            DatDet.AddCell(celd13);

            PdfPCell celd14 = new PdfPCell(new Phrase(("MONTO SOLICITADO"), letraTablaCab));
            celd14.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd14.BackgroundColor = new BaseColor(0, 100, 191, 1);
            celd14.HorizontalAlignment = Element.ALIGN_CENTER;
            DatDet.AddCell(celd14);

            PdfPCell celd11 = new PdfPCell(new Phrase(("MONTO APROBADO"), letraTablaCab));
            celd11.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd11.BackgroundColor = new BaseColor(0, 100, 191, 1);
            celd11.HorizontalAlignment = Element.ALIGN_CENTER;
            DatDet.AddCell(celd11);

            PdfPCell celd17 = new PdfPCell(new Phrase(("PLAZO"), letraTablaCab));
            celd17.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd17.BackgroundColor = new BaseColor(0, 100, 191, 1);
            celd17.HorizontalAlignment = Element.ALIGN_CENTER;
            DatDet.AddCell(celd17);

            PdfPCell celd18 = new PdfPCell(new Phrase(("OBSERVACIONES"), letraTablaCab));
            celd18.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd18.BackgroundColor = new BaseColor(0, 100, 191, 1);
            celd18.HorizontalAlignment = Element.ALIGN_CENTER;
            DatDet.AddCell(celd18);

            PdfPCell celd19 = new PdfPCell(new Phrase(("SCORE"), letraTablaCab));
            celd19.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd19.BackgroundColor = new BaseColor(0, 100, 191, 1);
            celd19.HorizontalAlignment = Element.ALIGN_CENTER;
            DatDet.AddCell(celd19);

            PdfPCell celd20 = new PdfPCell(new Phrase(("OFICIAL DE CREDITO"), letraTablaCab));
            celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd20.BackgroundColor = new BaseColor(0, 100, 191, 1);
            celd20.HorizontalAlignment = Element.ALIGN_CENTER;
            DatDet.AddCell(celd20);
            int aux = 1;
            for (int i = 0; i < dsOUT.Tables[0].Rows.Count; i++)
            {
                PdfPCell celdd20 = new PdfPCell(new Phrase(("" + aux), letravalor));
                celdd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdd20.HorizontalAlignment = Element.ALIGN_LEFT;
                DatDet.AddCell(celdd20);

                PdfPCell celdd201 = new PdfPCell(new Phrase((Convert.ToDateTime(dsOUT.Tables[0].Rows[i]["fecha_acta"].ToString()).ToString("dd/MM/yyyy")), letravalor));
                celdd201.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdd201.HorizontalAlignment = Element.ALIGN_LEFT;
                DatDet.AddCell(celdd201);

                PdfPCell celd21 = new PdfPCell(new Phrase((dsOUT.Tables[0].Rows[i]["nombre_socio"].ToString()), letravalor));
                celd21.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd21.HorizontalAlignment = Element.ALIGN_LEFT;
                DatDet.AddCell(celd21);

                PdfPCell celd22 = new PdfPCell(new Phrase((dsOUT.Tables[0].Rows[i]["numero_credito"].ToString()), letravalor));
                celd22.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd22.HorizontalAlignment = Element.ALIGN_LEFT;
                DatDet.AddCell(celd22);

                PdfPCell celd23 = new PdfPCell(new Phrase((dsOUT.Tables[0].Rows[i]["sucursal"].ToString()), letravalor));
                celd23.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd23.HorizontalAlignment = Element.ALIGN_LEFT;
                DatDet.AddCell(celd23);

                PdfPCell celd24 = new PdfPCell(new Phrase((dsOUT.Tables[0].Rows[i]["tipo_credito"].ToString()), letravalor));
                celd24.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd24.HorizontalAlignment = Element.ALIGN_LEFT;
                DatDet.AddCell(celd24);

                PdfPCell celd25 = new PdfPCell(new Phrase(("$ " + dsOUT.Tables[0].Rows[i]["valor_credito"].ToString()), letravalor));
                celd25.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd25.HorizontalAlignment = Element.ALIGN_RIGHT;
                DatDet.AddCell(celd25);

                PdfPCell celd26 = new PdfPCell(new Phrase(("$ " + dsOUT.Tables[0].Rows[i]["valor_credito"].ToString()), letravalor));
                celd26.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd26.HorizontalAlignment = Element.ALIGN_RIGHT;
                DatDet.AddCell(celd26);

                PdfPCell celd27 = new PdfPCell(new Phrase((dsOUT.Tables[0].Rows[i]["num_cuotas"].ToString() + " " + dsOUT.Tables[0].Rows[i]["descripcion_periodo"].ToString()), letravalor));
                celd27.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd27.HorizontalAlignment = Element.ALIGN_LEFT;
                DatDet.AddCell(celd27);

                PdfPCell celd28 = new PdfPCell(new Phrase((dsOUT.Tables[0].Rows[i]["observaciones"].ToString()), letravalor));
                celd28.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd28.HorizontalAlignment = Element.ALIGN_LEFT;
                DatDet.AddCell(celd28);

                PdfPCell celd29 = new PdfPCell(new Phrase((dsOUT.Tables[0].Rows[i]["calificacion"].ToString()), letravalor));
                celd29.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd29.HorizontalAlignment = Element.ALIGN_LEFT;
                DatDet.AddCell(celd29);

                PdfPCell celd30 = new PdfPCell(new Phrase((dsOUT.Tables[0].Rows[i]["nombre_ofi_cred"].ToString()), letravalor));
                celd30.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd30.HorizontalAlignment = Element.ALIGN_LEFT;
                DatDet.AddCell(celd30);

                aux++;
            }
            
            document.Add(DatDet);
            document.Close();

            if (sImprime == "S")
                Response.Redirect("~/printxls.aspx?archivo=" + fic);
            else
                sRuta = fic;
        }
        catch (ThreadAbortException ex)
        {
            sEtiqueta = "Exception 1 : IMPRIMIR";
            sMensajeError = "" + ex;
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : IMPRIMIR";
            sMensajeError = "" + ex;
        }
    }

    protected void btnGenPdf_Click(object sender, EventArgs e)
    {
        string sRuta, sMensajeError, sEtiqueta, sNombreArchivo, sFirma = "", sCodigoUsuario = "", sFirmaDoc = "";

        if (lblFirma1.Text == "N")
        {
            ImprimirActas(((objUsario)Session["usuarios"]).SCodigoUser, "S", out sNombreArchivo, out sRuta, out sMensajeError, out sEtiqueta);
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
        else
        {
            _recuperaDocumentos(lblCodigoActa.Text, ((objUsario)Session["usuarios"]).SCodigoUser, "F1", out sRuta, out sNombreArchivo, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                Response.Redirect("~/printxls.aspx?archivo=" + sRuta);
            }
            else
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
    }

    #region FIRMA
    private void CrearCamposFirmas(String src, string sFirma, String dest, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            PdfReader reader = new PdfReader(src);
            MemoryStream outputStream = new MemoryStream();
            PdfStamper stamper = new PdfStamper(reader, new FileStream(dest, FileMode.Create));

            int n = reader.NumberOfPages;
            Rectangle pageSize = reader.GetPageSize(n);
            Rectangle rect = getOutputPageSize(pageSize, reader, 1);

            float marginBottom = rect.Bottom;

            if (sFirma == "F1")
            {
                //Margen inferior
                //Campo de firma 1
                if (!comprobarEspacio(marginBottom))
                {
                    // No hay espacio, se debe agregar una nueva hoja para campo firma 1
                    stamper.InsertPage(n + 1, pageSize);
                    marginBottom = 800;
                }

                PdfFormField firma1 = PdfFormField.CreateSignature(stamper.Writer);

                firma1.FieldName = "F1";
                //firma1.SetWidget(new Rectangle(250, 100, 40, marginBottom - 40), PdfAnnotation.HIGHLIGHT_OUTLINE);
                firma1.SetWidget(new Rectangle(210, 70, 40, 40), PdfAnnotation.HIGHLIGHT_OUTLINE);
                firma1.SetFieldFlags(PdfAnnotation.FLAGS_PRINT);
                stamper.AddAnnotation(firma1, reader.NumberOfPages);
            }


            if (sFirma == "F2")
            {
                //Campo de firma 2
                //Resta 40 por cada campo firma agregado
                /*marginBottom = marginBottom - 40;

                if (!comprobarEspacio(marginBottom))
                {
                    //No hay espacio, se debe agregar una nueva hoja para campo firma 2
                    stamper.InsertPage(n + 1, pageSize);
                    marginBottom = 800;
                    //System.exit(1);
                }*/

                PdfFormField firma2 = PdfFormField.CreateSignature(stamper.Writer);
                firma2.FieldName = "F2";
                //firma2.SetWidget(new Rectangle(250, marginBottom - 10, 40, marginBottom - 40), PdfAnnotation.HIGHLIGHT_OUTLINE);
                firma2.SetWidget(new Rectangle(220, 70, 390, 40), PdfAnnotation.HIGHLIGHT_OUTLINE);
                firma2.SetFieldFlags(PdfAnnotation.FLAGS_PRINT);
                stamper.AddAnnotation(firma2, reader.NumberOfPages);
            }

            if (sFirma == "F3")
            {
                /*
                //Campo de firma 3
                //Resta 40 por cada campo firma agregado
                marginBottom = marginBottom - 40;

                if (!comprobarEspacio(marginBottom))
                {
                    //No hay espacio, se debe agregar una nueva hoja para campo firma 3
                    stamper.InsertPage(n + 1, pageSize);
                    marginBottom = 800;
                    //System.exit(1);
                }
                */
                PdfFormField firma3 = PdfFormField.CreateSignature(stamper.Writer);
                firma3.FieldName = "F3";
                firma3.SetWidget(new Rectangle(400, 70, 570, 40), PdfAnnotation.HIGHLIGHT_OUTLINE);
                firma3.SetFieldFlags(PdfAnnotation.FLAGS_PRINT);
                stamper.AddAnnotation(firma3, reader.NumberOfPages);
            }

            stamper.Close();
            reader.Close();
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

            sEtiqueta = "Exception : CREA CAMPOS";
            sMensajeError = "Ha ocurrido un error al momento de crear los campos de firma." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private Rectangle getOutputPageSize(Rectangle pageSize, PdfReader reader, int page)
    {
        PdfReaderContentParser parser = new PdfReaderContentParser(reader);
        TextMarginFinder finder = parser.ProcessContent(page, new TextMarginFinder());
        Rectangle result = new Rectangle(finder.GetLlx(), finder.GetLly(), finder.GetUrx(), finder.GetUry());
        return result;
    }

    private Boolean comprobarEspacio(float marginBottom)
    {
        Boolean espacio = true;

        if (marginBottom < 20)
            espacio = false;

        return espacio;
    }

    private void SignPDF(string keystore, string password, int level, string src, string name, string dest, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            FileStream storeFileStream = new FileStream(keystore, FileMode.Open);
            Pkcs12Store store = new Pkcs12Store(storeFileStream, password.ToCharArray());
            String alias = "";
            ICollection<X509Certificate> chain = new List<X509Certificate>();

            // searching for private key
            foreach (string al in store.Aliases)
                if (store.IsKeyEntry(al) && store.GetKey(al).Key.IsPrivate)
                {
                    alias = al;
                    break;
                }
            AsymmetricKeyEntry pk = store.GetKey(alias);
            foreach (X509CertificateEntry c in store.GetCertificateChain(alias))
                chain.Add(c.Certificate);
            RsaPrivateCrtKeyParameters parameters = pk.Key as RsaPrivateCrtKeyParameters;

            // Creating the reader and the stamper
            PdfReader reader = new PdfReader(src);
            FileStream os = new FileStream(dest, FileMode.Create);
            PdfStamper stamper = PdfStamper.CreateSignature(reader, os, '\0', null, true);

            // Creating the appearance
            PdfSignatureAppearance appearance = stamper.SignatureAppearance;
            appearance.SetVisibleSignature(name);
            appearance.SignatureRenderingMode = PdfSignatureAppearance.RenderingMode.DESCRIPTION;
            //Image obj_pic = Image.getInstance(pathFirma);
            //appearance.setSignatureGraphic(obj_pic);
            appearance.CertificationLevel = level;

            // Creating the signature
            IExternalSignature pks = new PrivateKeySignature(parameters, DigestAlgorithms.SHA256);
            MakeSignature.SignDetached(appearance, pks, chain, null, null, null, 0, CryptoStandard.CMS);

            stamper.Close();
            reader.Close();
            storeFileStream.Close();

            //deleteFile(src);
            //File.Move(dest, src);
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : FIRMA DOCUMENTO";
            sMensajeError = "" + ex;
        }
    }
    #endregion

    protected void btnFirmarDocumento_Click(object sender, EventArgs e)
    {
        ZipFile zip = new ZipFile();

        string sRuta, sRutaZip,sMensajeError, sEtiqueta, sRutaDestino, sNombreArchivo, sFirma = "", sFirmaD = "", sRutaCertificado, sPassword, sCodigoUsuario = "";
        DataSet ds = null;
        DataSet dsDoc = new DataSet();

        DataTable dtDocRutas = new DataTable();

        dtDocRutas.Columns.Add("NUMERO_ACTA");
        dtDocRutas.Columns.Add("CODIGO_USUARIO");
        dtDocRutas.Columns.Add("NOMBRE_ARCHIVO");
        dtDocRutas.Columns.Add("RUTA");

        DataTable dtDocumentos = new DataTable();
        dtDocumentos.TableName = "ACTAS_FIRMAS";
        dtDocumentos.Columns.Add("NUMERO_ACTA");
        dtDocumentos.Columns.Add("DOCUMENTO");

        DataTable dt = new DataTable();
        dt.TableName = "ACTAS_TECNICAS";

        dt.Columns.Add("numero_acta");
        dt.Columns.Add("documento");
        dt.Columns.Add("numero_credito");

        try
        {
            sFirma = "F1";

            ImprimirActas(((objUsario)Session["usuarios"]).SCodigoUser, "N", out sNombreArchivo, out sRuta, out sMensajeError, out sEtiqueta);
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

            DataRow dw = dtDocRutas.NewRow();

            dw["NUMERO_ACTA"] = lblCodigoActa.Text;
            dw["CODIGO_USUARIO"] = ((objUsario)Session["usuarios"]).SCodigoUser;
            dw["NOMBRE_ARCHIVO"] = sNombreArchivo;
            dw["RUTA"] = sRuta;

            dtDocRutas.Rows.Add(dw);

            sRutaDestino = @"\tempDocumentoFirmaCampos";
            Directory.CreateDirectory(sRutaDestino);

            for (int i = 0; i < dtDocRutas.Rows.Count; i++)
            {
                CrearCamposFirmas(dtDocRutas.Rows[i]["RUTA"].ToString(), sFirma, sRutaDestino + @"\" + dtDocRutas.Rows[i]["NOMBRE_ARCHIVO"].ToString(), out sMensajeError, out sEtiqueta);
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

                //--firma es por usuario por lo que no se pasa como parametro el codigo del usuario siempres sera el de la sesion
                _recuperaFirmas("1", out sRutaCertificado, out sPassword, out sMensajeError, out sEtiqueta);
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
                //SignPDF(@"C:\Firmas\firma_digital_luis.p12", "Luisvima2020", PdfSignatureAppearance.CERTIFIED_FORM_FILLING, sRutaDestino + @"\" + sNombreArchivo, sFirma, sRuta, out sMensajeError, out sEtiqueta);
                SignPDF(sRutaCertificado, sPassword, PdfSignatureAppearance.CERTIFIED_FORM_FILLING, sRutaDestino + @"\" + dtDocRutas.Rows[i]["NOMBRE_ARCHIVO"].ToString(), sFirma, dtDocRutas.Rows[i]["RUTA"].ToString(), out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    Byte[] bytes = File.ReadAllBytes(dtDocRutas.Rows[i]["RUTA"].ToString());
                    String file = Convert.ToBase64String(bytes);


                    _firmasDocumentos(dtDocRutas.Rows[i]["NUMERO_ACTA"].ToString(), dtDocRutas.Rows[i]["CODIGO_USUARIO"].ToString(), out ds, out sMensajeError, out sEtiqueta);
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



                    _guardarDocumento(dtDocRutas.Rows[i]["NUMERO_ACTA"].ToString(), sFirma, file, "Observaciones: " + sFirma, ds, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length == 0)
                    {
                        DataSet dsOUT = null;

                        _listaActasCredito("", "-1", lblCodigoUsuarioF1.Text, TxtFechaInicial.Text, TxtFechaFinal.Text, "C", out dsOUT, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length == 0)
                        {
                            grdListaActas.DataSource = dsOUT.Tables[0];
                            grdListaActas.DataBind();
                        }
                        else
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

                        Response.Redirect("~/printxls.aspx?archivo=" + dtDocRutas.Rows[i]["RUTA"].ToString());
                    }
                    else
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
                else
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
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERA FIRMA", ""+ex,out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERA FIRMA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GenSecuencia(out string sSecuencia,out string sMensajeError, out string sEtiqueta)
    {
        string sError;
        sSecuencia = "";
        sEtiqueta = "";
        sMensajeError = "";
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = ((new clsActasCredito(objGen)).CargarDatosSql("select SEQ_ACTAS.NEXTVAL SECUENCIA from dual", out sError));
            if (sError.Length == 0)
            {
                sSecuencia = ds.Tables[0].Rows[0]["SECUENCIA"].ToString();
            }
            else
            {
                sEtiqueta = "ERROR : GENERAR SECUENCIA";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : GENERAR SECUENCIA";
            sMensajeError = "" + ex;
        }
    }

    private void _guardarDocumento(string sNumeroActa, string sFirma, string sDocumento, string sObservaciones, DataSet ds,out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sPV_Error, sSecuencia;

        try
        {
            GenSecuencia(out sSecuencia, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
                return;

            if ((new clsActasCredito((objGeneral)Session["servidor"])).GuardarDocumentosFirmados(sNumeroActa, sFirma, sDocumento, ((objUsario)Session["usuarios"]).SCodigoRol, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                           ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                           ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                           sObservaciones,ds, sSecuencia, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR DOCUMENTO";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR DOCUMENTO";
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

            sEtiqueta = "Exception :GUARDAR DOCUMENTO";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    private void _guardarActasMasiva(string sFirma, string sObservaciones, DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sPV_Error, sSecuencia;

        try
        {
            GenSecuencia(out sSecuencia, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
                return;

            if ((new clsActasCredito((objGeneral)Session["servidor"]))._guardarActas(sFirma, ((objUsario)Session["usuarios"]).SCodigoRol, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                      ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                      ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                      sObservaciones, ds, sSecuencia, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDA DOCUMENTOS MASIVOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDA DOCUMENTOS MASIVOS";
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

            sEtiqueta = "Exception :GUARDA DOCUMENTOS MASIVOS";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    private void _recuperaDocumentos(string sNumeroActa, string sCodigoUsuario, string sFirma, out string sRutaDocFirma, out string sNombreActa, out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error;

        sNombreActa = "";
        sEtiqueta = "";
        sMensajeError = "";
        sRutaDocFirma = "";

        try
        {
            DataSet ds = (new clsActasCredito((objGeneral)Session["servidor"]))._DocumentosFirmados(sNumeroActa, sCodigoUsuario,sFirma,out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    string sNombreArchivoPDF = "Acta_";
                    string sUnidad = "C", //***Nombre de la Unidad en donde se va almacenar los archivos descargado
                                           sNombreDirectorio = "temActasFirmadas", //****nombre de la carpeta en donde se va guardar los archivos.
                                           sNombreArchivo = sNombreArchivoPDF + "_" + DateTime.Now.Ticks;//***nombre del archivo
                    string rutaPrin = sUnidad + @":\" + sNombreDirectorio;
                    Directory.CreateDirectory(rutaPrin);

                    string sFile = rutaPrin + @"\" + sNombreArchivo + ".pdf";

                    File.Delete(sFile);//***Eliminamos el Archivo 

                    byte[] bytes = Convert.FromBase64String(ds.Tables[0].Rows[0]["DOCUMENTO"].ToString());
                    File.WriteAllBytes(rutaPrin + @"\" + sNombreArchivo + ".pdf", bytes);

                    sRutaDocFirma = sFile;
                    sNombreActa = sNombreArchivo + "F.pdf";
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DOCUMENTOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DOCUMENTOS";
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

            sEtiqueta = "Exception : DOCUMENTOS";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    private void _recuperaFirmas(string sCodigoBandeja, out string sFirma, out string sPassword, out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error;

        sFirma = "";
        sEtiqueta = "";
        sMensajeError = "";
        sPassword = "";

        try
        {
            DataSet ds = (new clsActasCredito((objGeneral)Session["servidor"]))._Firmas(sCodigoBandeja, ((objUsario)Session["usuarios"]).SCodigoUser, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    //C:\Firmas\firma_digital_luis.p12
                    string sNombreArchivoPDF = "FirmaUsuario_" + ((objUsario)Session["usuarios"]).SCodigoUser;
                    string sUnidad = "C", //***Nombre de la Unidad en donde se va almacenar los archivos descargado
                                           sNombreDirectorio = "temFirmas", //****nombre de la carpeta en donde se va guardar los archivos.
                                           sNombreArchivo = sNombreArchivoPDF + "_" + DateTime.Now.Ticks;//***nombre del archivo
                    string rutaPrin = sUnidad + @":\" + sNombreDirectorio;
                    Directory.CreateDirectory(rutaPrin);

                    string sFile = rutaPrin + @"\" + sNombreArchivo + ".p12";

                    File.Delete(sFile);//***Eliminamos el Archivo 
                    byte[] bits = ((byte[])(ds.Tables[0].Rows[0].ItemArray[2]));
                    //byte[] bytes = Convert.FromBase64String(ds.Tables[0].Rows[0]["ARCHIVO_FIRMA"].ToString());
                    File.WriteAllBytes(rutaPrin + @"\" + sNombreArchivo + ".p12", bits);

                    sFirma = sFile;
                    sPassword = clsEncryptAES.DecryptStringAES(ds.Tables[0].Rows[0]["CLAVE"].ToString());// ds.Tables[0].Rows[0]["CLAVE"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DOCUMENTOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DOCUMENTOS";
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

            sEtiqueta = "Exception : DOCUMENTOS";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    #region ACTA TECNICA
    private void ListaDocumentos(string sCodigoOpcion, string sCodigoSubOpcion, string sCodigoGrupo, string sCodigoDocumento,
                                 string sCodigoSocio, string sNumeroOperacion, string sCodigoAdicional, out DataSet dsOut, out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error;

        dsOut = null;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsDocumentologia((objGeneral)Session["servidor"])).ListaDocumentos(sCodigoOpcion, sCodigoSubOpcion, sCodigoGrupo, sCodigoDocumento, sCodigoSocio,
                                                                                  sNumeroOperacion, sCodigoAdicional, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                  out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    dsOut = ds;
                }
                else
                {
                    sEtiqueta = "MENSAJE BD : LISTADO IMAGENES DOCUMENTOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTADO IMAGENES DOCUMENTOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTA IMAGENES DOCUMENTOS ";
            sMensajeError = "" + ex;
        }
    }

    private void VerDocumentos(string sCodigoOpcion, string sCodigoSubopcion, string sCodigoGrupo, string sCodigoDocumento,
                               string sCodigoSocio, string sNumeroOperacion, string sNumeroImagen, string sCodigoAdicional,string sFirma, 
                               out string sRutaArchivo, out string sNombreArchivoFirma)
    {
        IframePDF.Visible = false;

        string sPV_Error, sNombreArchivoPDF;
        sRutaArchivo = "";
        sNombreArchivoFirma = "";
        try
        {
            DataSet ds = (new clsDocumentologia((objGeneral)Session["servidor"])).VerDocumentos(sCodigoOpcion, sCodigoSubopcion, sCodigoGrupo, sCodigoDocumento, sCodigoSocio,
                                                                                  sNumeroOperacion, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                  ((objUsario)Session["usuarios"]).SCodigoUser, sNumeroImagen, sCodigoAdicional,
                                                                                  out sPV_Error, out sError);
            {
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        if (ds.Tables[0].Rows.Count == 0)
                        {
                            OKMessageBox1.ShowMessage("No se ha ingresado ningun registro para la opción seleccionada.");
                            return;
                        }

                        lblFechaCarga.Text = ds.Tables[0].Rows[0]["FECHA_CARGA"].ToString();
                        lblNombreDocumento.Text = ds.Tables[0].Rows[0]["NOMBRE_ARCHIVO"].ToString();
                        lblFechaVigencia.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_VIGENCIA"].ToString()).ToString("dd/MM/yyyy");

                        try
                        {
                            sNombreArchivoPDF = lblNombreDocumento.Text.Substring(0, lblNombreDocumento.Text.Length - 4);
                            sNombreArchivoFirma = lblNombreDocumento.Text.Substring(0, lblNombreDocumento.Text.Length - 4) + ".pdf";
                        }
                        catch (Exception ex)//****Cuando existe un error le toma el nombre de la descripcion que se encuentra en la base de datos.
                        {
                            sNombreArchivoPDF = "InformeTecnico" + "_" + sNumeroOperacion;
                            sNombreArchivoFirma = "InformeTecnico" + "_" + sNumeroOperacion + ".pdf";
                        }

                        string sUnidad = "C", //***Nombre de la Unidad en donde se va almacenar los archivos descargado
                               sNombreDirectorio = "tempActasTecnicas", //****nombre de la carpeta en donde se va guardar los archivos.
                               sNombreArchivo = sNombreArchivoPDF + "_" + ((objUsario)Session["usuarios"]).SCodigoUser;//***nombre del archivo
                        string rutaPrin = sUnidad + @":\" + sNombreDirectorio;
                        Directory.CreateDirectory(rutaPrin);

                        byte[] bits = ((byte[])(ds.Tables[0].Rows[0].ItemArray[6]));
                        string sFile = rutaPrin + @"\" + sNombreArchivo + ".pdf";
                        if (Directory.Exists(sFile))
                        {
                            Directory.Delete(sFile, true);
                        }

                        File.Delete(sFile);//***Eliminamos el Archivo 

                        FileStream fs = new FileStream(sFile, FileMode.Create);

                        fs.Write(bits, 0, Convert.ToInt32(bits.Length));
                        fs.Close();

                        if (sFirma == "S")//--Cuando es S obtenemos la ruta del archivo para realizar la firma F1
                            sRutaArchivo = sUnidad + @":\" + sNombreDirectorio + @"\" + sNombreArchivo + ".pdf";
                        else
                        {
                            IframePDF.Visible = true;

                            //IframePDF.Attributes["src"] = @"../Documentologia/VisualizarPDF.aspx?UNIDAD=" + sUnidad + "&NOMBRE_DIRECTORIO=" + sNombreDirectorio + "&NOMBRE_ARCHIVO=" + sNombreArchivo;
                            IframePDF.Attributes["src"] = @"../Documentologia/VisualizarPDF.aspx?UNIDAD=" + clsBase64Helper.TextoABase64(sUnidad) + "&NOMBRE_DIRECTORIO=" + clsBase64Helper.TextoABase64(sNombreDirectorio) + "&NOMBRE_ARCHIVO=" + clsBase64Helper.TextoABase64(sNombreArchivo);
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : VER DOCUMENTOS");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : VER DOCUMENTOS");
                }
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : VER DOCUMENTOS");
        }
    }

    protected void grdCreditosApro_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "NumCredito")
        {
            string sRutaArchivo = "", sNombreArchvioFirma = "";

            try
            {
                divGuardadoBusqueda.Visible = false;
                td_ImgDoc.Visible = true;
                btnRegresar.Visible = true;

                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string id = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDAPRO")).Text;
                string sCodProducto = ((Label)row.FindControl("lblCodigoProductoGRDCREDAPRO")).Text;
                string sCodSocio = ((LinkButton)row.FindControl("lnkCodigoSocioGRDCREDAPRO")).Text;

                divCreditosAprobados.Attributes.Add("style", "width:50%");
                td_ImgDoc.Attributes.Add("style", "width:50%");

                VerDocumentos("D1_F_CRE_SOL", "SOLICITUD_CREDITO", "5", "25", sCodSocio, id, "1", "0","N",out sRutaArchivo,out sNombreArchvioFirma);
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR NUMERO DE CREDITO");
            }
        }

        //if (e.CommandName == "CodigoSocio")
        //{
        //    try
        //    {
        //        GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
        //        string sCodSocio = ((LinkButton)row.FindControl("lnkCodigoSocioGRDCREDAPRO")).Text;

        //        //ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "INFORMACION_SOCIO", "NuevaPestanaInfoSocio('" + sCodSocio + "');", true);
        //    }
        //    catch (Exception ex)
        //    {
        //        OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR CODIGO DEL SOCIO");
        //    }
        //}

        //if (e.CommandName == "mensaje")
        //{
        //    string sPV_Error;
        //    try
        //    {
        //        for (int i = 0; i < grdCreditosApro.Rows.Count; i++)
        //            grdCreditosApro.Rows[i].BackColor = System.Drawing.Color.White;


        //        int rowNum = int.Parse(e.CommandArgument.ToString());

        //        grdCreditosApro.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
        //        string sMensaje, sCodigoUsuario = "";

        //        sMensaje = "Estimado(a) " + ((Label)grdCreditosApro.Rows[rowNum].FindControl("lblNomOficialCreditoGRDCREDAPRO")).Text + ", el crédito num.: " + ((LinkButton)grdCreditosApro.Rows[rowNum].FindControl("lnkNumCreditoGRDCREDAPRO")).Text + " esta en espera de ser LIQUIDADO.";

        //        sCodigoUsuario = ((Label)grdCreditosApro.Rows[rowNum].FindControl("lblOficialCreditoGRDCREDAPRO")).Text;

        //        DataSet dt = (new clsActasCredito((objGeneral)Session["servidor"])).sMensajeBandeja(sCodigoUsuario, sMensaje, out sPV_Error, out sError);
        //        if (sError.Length == 0)
        //        {
        //            if (sPV_Error.Length == 0)
        //            {
        //                OKMessageBox1.ShowMessage("Mensaje enviado exitosamente...");
        //            }
        //            else
        //            {
        //                OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : ENVIAR MENSAJE");
        //            }
        //        }
        //        else
        //        {
        //            OKMessageBox1.ShowMessage(sError, "ERROR : ENVIAR MENSAJE");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        StackTrace st = new StackTrace(ex, true);
        //        StackFrame frame = st.GetFrame(st.FrameCount - 1);
        //        // Los datos separados de nuestra excepción 
        //        // se encuentran en la variable frame.

        //        //Obtener el nombre de archivo
        //        string fileName = frame.GetFileName();

        //        //Obtener el nombre del método
        //        string nombreMetodo = frame.GetMethod().DeclaringType.Name;

        //        //Obtener el número de línea
        //        int linea = frame.GetFileLineNumber();

        //        //Obtener el número de columna
        //        int columna = frame.GetFileColumnNumber();

        //        //Obtener código del error
        //        int codigo = frame.GetHashCode();

        //        OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de enviar el mensaje." + "<br>" +
        //                                  "Mensaje de Error: " + ex.Message + "<br>" +
        //                                  "Numero Linea: " + linea + "<br>" +
        //                                  "Nombre del Archivo: " + fileName + "<br>", "Exception :  ENVIAR MENSAJE");
        //    }
        //}

        //if (e.CommandName == "valor_credito")
        //{
        //    try
        //    {
        //        GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
        //        string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDAPRO")).Text;
        //        string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDCREDAPRO")).Text;

        //        ///IframeEx.Attributes["src"] = "PopupEstadosCredito.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
        //        //ModalPopupExtenderEx.Show();
        //    }
        //    catch (Exception ex)
        //    {
        //        OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR VALOR CRÉDITOS APROBADOS");
        //    }
        //}

        //if (e.CommandName == "ObsCreditoAPRO")
        //{
        //    try
        //    {
        //        GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
        //        string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDAPRO")).Text;
        //        string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDCREDAPRO")).Text;

        //        //IframeOBS.Attributes["src"] = "PopupObservacionesCreditosBandeja.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
        //        //ModalPopupExtenderOBS.Show();
        //    }
        //    catch (Exception ex)
        //    {
        //        OKMessageBox1.ShowMessage("" + ex, "Exception : OBSERVACIONES CRÉDITOS APROBADOS");
        //    }
        //}
    }

    protected void imgBtnFullScreem_Click(object sender, ImageClickEventArgs e)
    {
        imgBtnFullScreem.Visible = false;
        ImgBtnExitFullScreem.Visible = true;

        IframePDF.Attributes.Add("style", "width:100%;height:480px;");
        td_ImgDoc.Attributes.Add("style", "width:100%");

        divCreditosAprobados.Visible = false;
    }

    protected void ImgBtnExitFullScreem_Click(object sender, ImageClickEventArgs e)
    {
        imgBtnFullScreem.Visible = true;
        ImgBtnExitFullScreem.Visible = false;

        IframePDF.Attributes.Add("style", "width:100%;height:520px;");
        td_ImgDoc.Attributes.Add("style", "width:50%");

        divCreditosAprobados.Visible = true;
    }

    protected void btnRegresar_Click(object sender, EventArgs e)
    {
        divGuardadoBusqueda.Visible = true;
        td_ImgDoc.Visible = false;
        btnRegresar.Visible = false;

        divCreditosAprobados.Attributes.Add("style", "width:60%");
    }
    #endregion

    #region FIRMA ACTAS TECNICAS
    private void CrearCamposFirmasACTEC(String src, string sFirma, String dest, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            PdfReader reader = new PdfReader(src);
            MemoryStream outputStream = new MemoryStream();
            PdfStamper stamper = new PdfStamper(reader, new FileStream(dest, FileMode.Create));

            int n = reader.NumberOfPages;
            Rectangle pageSize = reader.GetPageSize(n);
            Rectangle rect = getOutputPageSize(pageSize, reader, 1);

            float marginBottom = rect.Bottom;

            if (sFirma == "F1")
            {
                PdfFormField firma3 = PdfFormField.CreateSignature(stamper.Writer);
                firma3.FieldName = "F1";
                firma3.SetWidget(new Rectangle(450, 120, 570, 80), PdfAnnotation.HIGHLIGHT_OUTLINE);
                firma3.SetFieldFlags(PdfAnnotation.FLAGS_PRINT);
                stamper.AddAnnotation(firma3, reader.NumberOfPages);
            }


            if (sFirma == "F2")
            {
                PdfFormField firma2 = PdfFormField.CreateSignature(stamper.Writer);
                firma2.FieldName = "F2";
                //firma2.SetWidget(new Rectangle(250, marginBottom - 10, 40, marginBottom - 40), PdfAnnotation.HIGHLIGHT_OUTLINE);
                firma2.SetWidget(new Rectangle(250, 117, 390, 80), PdfAnnotation.HIGHLIGHT_OUTLINE);
                firma2.SetFieldFlags(PdfAnnotation.FLAGS_PRINT);
                stamper.AddAnnotation(firma2, reader.NumberOfPages);
            }

            if (sFirma == "F3")
            {
                //Margen inferior
                //Campo de firma 1
                if (!comprobarEspacio(marginBottom))
                {
                    // No hay espacio, se debe agregar una nueva hoja para campo firma 1
                    stamper.InsertPage(n + 1, pageSize);
                    marginBottom = 800;
                }

                PdfFormField firma1 = PdfFormField.CreateSignature(stamper.Writer);

                firma1.FieldName = "F3";
                //firma1.SetWidget(new Rectangle(250, 100, 40, marginBottom - 40), PdfAnnotation.HIGHLIGHT_OUTLINE);
                firma1.SetWidget(new Rectangle(200, 116, 65, 80), PdfAnnotation.HIGHLIGHT_OUTLINE);
                firma1.SetFieldFlags(PdfAnnotation.FLAGS_PRINT);
                stamper.AddAnnotation(firma1, reader.NumberOfPages);
            }

            stamper.Close();
            reader.Close();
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

            sEtiqueta = "Exception : CREA CAMPOS";
            sMensajeError = "Ha ocurrido un error al momento de crear los campos de firma." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void SignACTEC(string keystore, string password, int level, string src, string name, string dest, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            FileStream storeFileStream = new FileStream(keystore, FileMode.Open);
            Pkcs12Store store = new Pkcs12Store(storeFileStream, password.ToCharArray());
            String alias = "";
            ICollection<X509Certificate> chain = new List<X509Certificate>();

            // searching for private key
            foreach (string al in store.Aliases)
                if (store.IsKeyEntry(al) && store.GetKey(al).Key.IsPrivate)
                {
                    alias = al;
                    break;
                }
            AsymmetricKeyEntry pk = store.GetKey(alias);
            foreach (X509CertificateEntry c in store.GetCertificateChain(alias))
                chain.Add(c.Certificate);
            RsaPrivateCrtKeyParameters parameters = pk.Key as RsaPrivateCrtKeyParameters;

            // Creating the reader and the stamper
            PdfReader reader = new PdfReader(src);
            FileStream os = new FileStream(dest, FileMode.Create);
            PdfStamper stamper = PdfStamper.CreateSignature(reader, os, '\0', null, true);

            // Creating the appearance
            PdfSignatureAppearance appearance = stamper.SignatureAppearance;
            appearance.SetVisibleSignature(name);
            appearance.SignatureRenderingMode = PdfSignatureAppearance.RenderingMode.DESCRIPTION;
            //Image obj_pic = Image.getInstance(pathFirma);
            //appearance.setSignatureGraphic(obj_pic);
            appearance.CertificationLevel = level;

            // Creating the signature
            IExternalSignature pks = new PrivateKeySignature(parameters, DigestAlgorithms.SHA256);
            MakeSignature.SignDetached(appearance, pks, chain, null, null, null, 0, CryptoStandard.CMS);

            stamper.Close();
            reader.Close();
            storeFileStream.Close();

            //deleteFile(src);
            //File.Move(dest, src);
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : FIRMA DOCUMENTO";
            sMensajeError = "" + ex;
        }
    }

    private void _documentosActasTecnicas(string sTipoBusqueda, string sNumeroActa, string sFirma,string sNumeroCredito, string sCodigoUsuario, out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error;

        sEtiqueta = "";
        sMensajeError = "";

        ds = new DataSet();
        try
        {
            ds = (new clsActasCredito((objGeneral)Session["servidor"]))._actasTecFirmadas(sTipoBusqueda,sNumeroActa, sFirma, sNumeroCredito,sCodigoUsuario,out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE BD : ACTAS TÉCNICAS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : ACTAS TÉCNICAS";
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

            sEtiqueta = "Exception : ACTAS TÉCNICAS";
            sMensajeError = "Ha ocurrido un error al momento de recupera la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea;
        }
    }

    private void _crearActasTecnicas(string sDocumento,out string sRutaDocFirma, out string sNombreActa, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        sRutaDocFirma = "";
        sNombreActa = "";

        try
        {
            string sNombreArchivoPDF = "ActaTecnica_";
            string sUnidad = "C", //***Nombre de la Unidad en donde se va almacenar los archivos descargado
                                   sNombreDirectorio = "temActasTecnicasFirmadas", //****nombre de la carpeta en donde se va guardar los archivos.
                                   sNombreArchivo = sNombreArchivoPDF + "_" + DateTime.Now.Ticks;//***nombre del archivo
            string rutaPrin = sUnidad + @":\" + sNombreDirectorio;
            Directory.CreateDirectory(rutaPrin);

            string sFile = rutaPrin + @"\" + sNombreArchivo + ".pdf";

            File.Delete(sFile);//***Eliminamos el Archivo 

            byte[] bytes = Convert.FromBase64String(sDocumento);
            File.WriteAllBytes(rutaPrin + @"\" + sNombreArchivo + ".pdf", bytes);

            sRutaDocFirma = sFile;
            sNombreActa = sNombreArchivo + "F.pdf";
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

            sEtiqueta = "Exception : CREAR ACTAS TÉCNICAS";
            sMensajeError = "Ha ocurrido un error al momento de recupera la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea;
        }
    }

    private void _firmasDocumentos(string sCodigoActa,string sCodigoUsuario,out DataSet ds,out string sMensajeError, out string sEtiqueta)
    {
        string sRutaArchivo = "", sFirma = "", sFirmaDoc = "",sRutaDestino = "", sNombreArchvioFirma = "", sRutaCertificado, sPassword, sRutaDocFirma = "", sNombreActa = "";
        DataSet dsLstCred;
        sMensajeError = "";
        sEtiqueta = "";
        ds = new DataSet();
        try
        {
            DataTable dt = new DataTable();
            dt.TableName = "ACTAS_TECNICAS";
            dt.Columns.Add("documento");
            dt.Columns.Add("numero_credito");

            sFirma = "F1";

            _listaActasCredito("", lblCodigoActa.Text, ((objUsario)Session["usuarios"]).SCodigoUser, TxtFechaInicial.Text, TxtFechaFinal.Text, "D", out dsLstCred, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
                return;

            for (int i = 0; i < dsLstCred.Tables[0].Rows.Count; i++)
            {
                string sNumeroCredito = dsLstCred.Tables[0].Rows[i]["numero_credito"].ToString();
                string sCodSocio = dsLstCred.Tables[0].Rows[i]["codigo_socio"].ToString();

                //--Recuperamos el documento de la base de datos
                VerDocumentos("D1_F_CRE_SOL", "SOLICITUD_CREDITO", "5", "25", sCodSocio, sNumeroCredito, "1", "0", "S", out sRutaArchivo, out sNombreArchvioFirma);

                sRutaDestino = @"\tempDocumentoFirmaCampos";
                Directory.CreateDirectory(sRutaDestino);

                if (sRutaArchivo.Length != 0)
                {
                    CrearCamposFirmasACTEC(sRutaArchivo, sFirma, sRutaDestino + @"\" + sNombreArchvioFirma, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                        return;

                    _recuperaFirmas("1", out sRutaCertificado, out sPassword, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                        return;

                    SignACTEC(sRutaCertificado, sPassword, PdfSignatureAppearance.CERTIFIED_FORM_FILLING, sRutaDestino + @"\" + sNombreArchvioFirma, sFirma, sRutaArchivo, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length == 0)
                    {
                        Byte[] bytes = File.ReadAllBytes(sRutaArchivo);
                        String file = Convert.ToBase64String(bytes);

                        DataRow dw = dt.NewRow();

                        dw["documento"] = file;
                        dw["numero_credito"] = sNumeroCredito;

                        dt.Rows.Add(dw);
                    }
                    else
                        return;
                }

            }
            ds.Tables.Add(dt);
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

            sEtiqueta = "Exception : FIRMA ACTAS";
            sMensajeError = "Ha ocurrido un error al momento de firmar los documentos." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea;
        }
        
    }

    private void _recuperaActasTecFirmadas(string sNumeroActa, string sFirma, string sNumeroCredito, out string sRutaDocFirma, out string sNombreActa, out string sMensajeError, out string sEtiqueta)
    {
        sNombreActa = "";
        sEtiqueta = "";
        sMensajeError = "";
        sRutaDocFirma = "";
        DataSet ds = new DataSet();
        try
        {
            _documentosActasTecnicas("CR", sNumeroActa, sFirma, sNumeroCredito, ((objUsario)Session["usuarios"]).SCodigoUser,out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                string sNombreArchivoPDF = "Acta_Tec";
                string sUnidad = "C", //***Nombre de la Unidad en donde se va almacenar los archivos descargado
                                       sNombreDirectorio = "temActasTecFirmadas", //****nombre de la carpeta en donde se va guardar los archivos.
                                       sNombreArchivo = sNombreArchivoPDF + "_" + DateTime.Now.Ticks;//***nombre del archivo
                string rutaPrin = sUnidad + @":\" + sNombreDirectorio;
                Directory.CreateDirectory(rutaPrin);

                string sFile = rutaPrin + @"\" + sNombreArchivo + ".pdf";

                File.Delete(sFile);//***Eliminamos el Archivo 

                byte[] bytes = Convert.FromBase64String(ds.Tables[0].Rows[0]["DOCUMENTO"].ToString());
                File.WriteAllBytes(rutaPrin + @"\" + sNombreArchivo + ".pdf", bytes);

                sRutaDocFirma = sFile;
                sNombreActa = sNombreArchivo + "F.pdf";
            }
            else
                return;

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

            sEtiqueta = "Exception : DOCUMENTOS";
            sMensajeError = "Ha ocurrido un error al momento de recuperar el documento." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void _verDocumentosFirmados(string sNumeroActa,string sFirmaDoc, string sNumeroCredito,string sCodigoUsuario, out string sNombreArchivoFirma, out string sRutaArchivo, out string sMensajeError, out string sEtiqueta)
    {
        string sNombreArchivoPDF;
        sNombreArchivoFirma = ""; sRutaArchivo = "";
        sEtiqueta = ""; sMensajeError = "";

        DataSet ds = new DataSet();
        try
        {
            IframePDF.Visible = true;
            _documentosActasTecnicas("CR", sNumeroActa, sFirmaDoc, sNumeroCredito, sCodigoUsuario,out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count == 0)
                {
                    IframePDF.Visible = false;
                    return;
                }
                
                lblFechaCarga.Text = ds.Tables[0].Rows[0]["FECHA_SISTEMA"].ToString();
                lblNombreDocumento.Text = "ActaTecnica_" + sNumeroCredito;// ds.Tables[0].Rows[0]["NOMBRE_ARCHIVO"].ToString();
                lblFechaVigencia.Text = "...";

                try
                {
                    sNombreArchivoPDF = lblNombreDocumento.Text;// lblNombreDocumento.Text.Substring(0, lblNombreDocumento.Text.Length - 4);
                    sNombreArchivoFirma = lblNombreDocumento.Text;// lblNombreDocumento.Text.Substring(0, lblNombreDocumento.Text.Length - 4) + ".pdf";
                }
                catch (Exception ex)//****Cuando existe un error le toma el nombre de la descripcion que se encuentra en la base de datos.
                {
                    sNombreArchivoPDF = "InformeTecnico" + "_" + ds.Tables[0].Rows[0]["NUMERO_CREDITO"].ToString();
                    sNombreArchivoFirma = "InformeTecnico" + "_" + ds.Tables[0].Rows[0]["NUMERO_CREDITO"].ToString() + ".pdf";
                }

                string sUnidad = "C", //***Nombre de la Unidad en donde se va almacenar los archivos descargado
                       sNombreDirectorio = "tempActasTecnicas", //****nombre de la carpeta en donde se va guardar los archivos.
                       sNombreArchivo = sNombreArchivoPDF + "_" + ((objUsario)Session["usuarios"]).SCodigoUser;//***nombre del archivo
                string rutaPrin = sUnidad + @":\" + sNombreDirectorio;
                Directory.CreateDirectory(rutaPrin);

                /*byte[] bits = ((byte[])(ds.Tables[0].Rows[0].ItemArray[6]));
                string sFile = rutaPrin + @"\" + sNombreArchivo + ".pdf";
                */
                byte[] bytes = Convert.FromBase64String(ds.Tables[0].Rows[0]["DOCUMENTO"].ToString());
                File.WriteAllBytes(rutaPrin + @"\" + sNombreArchivo + ".pdf", bytes);
                string sFile = rutaPrin + @"\" + sNombreArchivo + ".pdf";
                if (Directory.Exists(sFile))
                {
                    Directory.Delete(sFile, true);
                }

                //File.Delete(sFile);//***Eliminamos el Archivo 

                /*FileStream fs = new FileStream(sFile, FileMode.Create);

                fs.Write(bits, 0, Convert.ToInt32(bits.Length));
                fs.Close();*/

                if (sFirmaDoc == "S")//--Cuando es S obtenemos la ruta del archivo para realizar la firma F1
                    sRutaArchivo = sUnidad + @":\" + sNombreDirectorio + @"\" + sNombreArchivo + ".pdf";
                else
                {
                    IframePDF.Visible = true;

                    //IframePDF.Attributes["src"] = @"../Documentologia/VisualizarPDF.aspx?UNIDAD=" + sUnidad + "&NOMBRE_DIRECTORIO=" + sNombreDirectorio + "&NOMBRE_ARCHIVO=" + sNombreArchivo;
                    IframePDF.Attributes["src"] = @"../Documentologia/VisualizarPDF.aspx?UNIDAD=" + clsBase64Helper.TextoABase64(sUnidad) + "&NOMBRE_DIRECTORIO=" + clsBase64Helper.TextoABase64(sNombreDirectorio) + "&NOMBRE_ARCHIVO=" + clsBase64Helper.TextoABase64(sNombreArchivo);
                }
            }
            else
                return;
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

            sEtiqueta = "Exception : RECUPERAR DOCUMENTOS";
            sMensajeError = "Ha ocurrido un error al momento de recuperar el documento." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }
    protected void grdListaCreditoActa_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sRutaArchivo, sNombreArchvioFirma, sFirma = "", sMensajeError, sEtiqueta, sCodigoUsuario = "", sFirmaDoc = "";

        try
        {
            divGuardadoBusqueda.Visible = false;
            td_ImgDoc.Visible = true;
            btnRegresar.Visible = true;

            GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
            string id = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDACT")).Text;
            string sCodSocio = ((Label)row.FindControl("lblCodigoSocioGRDCREDACT")).Text;
            string sNumeroActa = ((Label)row.FindControl("lblNumeroActaGRDCREDACT")).Text;

            divCreditosAprobados.Attributes.Add("style", "width:50%");
            td_ImgDoc.Attributes.Add("style", "width:50%");

            if (lblFirma1.Text == "N")
                VerDocumentos("D1_F_CRE_SOL", "SOLICITUD_CREDITO", "5", "25", sCodSocio, id, "1", "0", "N", out sRutaArchivo, out sNombreArchvioFirma);
            else
            {
                sFirma = "F1";

                _verDocumentosFirmados(sNumeroActa, sFirma, id, ((objUsario)Session["usuarios"]).SCodigoUser, out sNombreArchvioFirma, out sRutaArchivo, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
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
            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de revisar el documento." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Numero Linea: " + linea, "Exception : VER ACTAS TECNICAS");
        }
    }
    #endregion
}