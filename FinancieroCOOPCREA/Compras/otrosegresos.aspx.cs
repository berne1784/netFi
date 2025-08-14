using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosCredito;
using CapaDeDatosCompras;
using CapaDeDatosSuministros;
using System.Data;
using CapaDeDatos;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Globalization;
using Neodynamic.SDK.Web;
using System.Diagnostics;
using System.IO;
using System.Net;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "M2_OTRO_EG";
    r2d2 r = new r2d2();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            txtCodigoSucursal.Enabled = false;

            CargarDocumentos(out sMensajeError, out sEtiqueta);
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

            Sucursales(out sMensajeError, out sEtiqueta);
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

            dtDatos.detalleingresosDataTable dtG = new dtDatos.detalleingresosDataTable();
            ViewState.Add("ingresos", dtG);
            txtFecha.CalendarDate = System.DateTime.Today;
            
            txtCodDoc.Text = "NEW";
            txtCodDoc.Enabled = false;
            cmdGrabar.Enabled = true;
            txtTipoDoc.Enabled = false;
        }
    }

    public void CargarDocumentos(out string sMensajeError,out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsSuministros((objGeneral)Session["servidor"])).DocumentosIngresosEgreso(((objUsario)Session["usuarios"]).SCodigoEmp, "08", out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    cmbTipoDocumentos.DataTextField = "TIPO_DOC_DESCRIP";
                    cmbTipoDocumentos.DataValueField = "TIPO_DOC_CODIGO";
                    cmbTipoDocumentos.DataSource = dt.Tables[0];
                    cmbTipoDocumentos.DataBind();
                    cmbTipoDocumentos_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : CARGAR DOCUMENTO";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : CARGAR DOCUMENTO";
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

            sEtiqueta = "Exception : CARGAR DOCUMENTO";
          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI,sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void Sucursales(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosSucursal(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlSucursales.DataValueField = "CODIGO_SUCURSAL";
                ddlSucursales.DataTextField = "DESCRIPCION";

                ddlSucursales.DataSource = ds.Tables[0];
                ddlSucursales.DataBind();

                ddlSucursales_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : SUCURSALES";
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

            sEtiqueta = "Exception : Exception SUCURSALES";
          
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

    protected void txtTipoDoc_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbTipoDocumentos.SelectedValue = txtTipoDoc.Text;
            lblMenTipoDocumento.Text = "";
            cmbTipoDocumentos_SelectedIndexChanged(null, null);
        }
        catch
        {
            lblMenTipoDocumento.Text = "No Existe El Documento";
        }
    }
    protected void cmbTipoDocumentos_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoDoc.Text = cmbTipoDocumentos.SelectedValue;
        lblMenTipoDocumento.Text = "";
    }
    
    protected void cmdCargarProducto_Click(object sender, EventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet dti = (new clsCompras(objGen)).p_obtiene_producto(txtCodProd.Text, "", out sError);

        lblDescripcionProd.Text = dti.Tables[0].Rows[0]["PROD_DESCRIPCION"].ToString();
        txtPrecioUnitario.Text = "0";

        string sQl = "select round(sum(tran_costo_tot)/sum(tran_cantidad),2) from comp_transaccion where prod_codigo = " + txtCodProd.Text + " and tipo_doc_tipo = 'I' and codigo_sucursal=" + ddlSucursales.SelectedValue;

        DataSet dt = (new clsCompras((objGeneral)Session["servidor"])).CargaDatosSQL(sQl, out sError);
        try
        {
            txtPrecioUnitario.Text = dt.Tables[0].Rows[0][0].ToString();
        }
        catch
        {
            txtPrecioUnitario.Text = "";
        }
    }
    protected void cmdAgregar_Click(object sender, EventArgs e)
    {
        try
        {
            decimal dValor = Convert.ToDecimal(lblValor.Text);
            DataTable dtCtas = (DataTable)ViewState["ingresos"];
            dtCtas.Rows.Add(txtCodProd.Text, lblDescripcionProd.Text, txtCantidad.Text, chkIva.Checked ? "S" : "N", txtPrecioUnitario.Text, lblValor.Text);
            Session["ingresos"] = dtCtas;
            dtCtas = (DataTable)ViewState["ingresos"];
            decimal dSuma = 0, dSumaIva = 0, dSumaSinIva = 0;

            for (int i = 0; i < dtCtas.Rows.Count; i++)
            {
                if(dtCtas.Rows[i]["IVA"].ToString().Equals("S"))
                    dSumaIva += Convert.ToDecimal(dtCtas.Rows[i]["TOTALUNITARIO"].ToString());
                else
                    dSumaSinIva += Convert.ToDecimal(dtCtas.Rows[i]["TOTALUNITARIO"].ToString());

                dSuma += Convert.ToDecimal(dtCtas.Rows[i]["TOTALUNITARIO"].ToString());
            }

            lblTotalIva.Text = dSumaIva.ToString();
            lblTotalSinIva.Text = dSumaSinIva.ToString();
            lblValorIva.Text = ((dSumaIva * 12) / 100).ToString();
            lblTotalIngresos.Text = dSuma.ToString();

            grdDetalle.DataSource = dtCtas;
            grdDetalle.DataBind();
            txtCodProd.Text="";
            lblDescripcionProd.Text="";
            txtCantidad.Text="";
            chkIva.Checked=false;
            txtPrecioUnitario.Text="";
            lblValor.Text = "";
        }
        catch
        { 
        }
    }
    protected void txtPrecioUnitario_TextChanged(object sender, EventArgs e)
    {
        try
        {
            lblValor.Text = (Convert.ToDecimal(txtCantidad.Text) * Convert.ToDecimal(txtPrecioUnitario.Text)).ToString();
        }
        catch
        {
            lblValor.Text = "N/N";
        }
    }
    protected void txtCantidad_TextChanged(object sender, EventArgs e)
    {
        try
        {
            lblValor.Text = (Convert.ToDecimal(txtCantidad.Text) * Convert.ToDecimal(txtPrecioUnitario.Text)).ToString();
        }
        catch
        {
            lblValor.Text = "N/N";
        }
    }
    protected void grdDetalle_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            DataTable dtCtas = (DataTable)ViewState["ingresos"];
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtCtas.Rows.RemoveAt(rowNum);
            Session["ingresos"] = dtCtas;
            dtCtas = (DataTable)ViewState["ingresos"];
            grdDetalle.DataSource = dtCtas;
            grdDetalle.DataBind();
            decimal dSuma = 0, dSumaIva = 0, dSumaSinIva = 0;
            for (int i = 0; i < dtCtas.Rows.Count; i++)
            {
                if (dtCtas.Rows[i]["IVA"].ToString().Equals("S"))
                    dSumaIva += Convert.ToDecimal(dtCtas.Rows[i]["TOTALUNITARIO"].ToString());
                else
                    dSumaSinIva += Convert.ToDecimal(dtCtas.Rows[i]["TOTALUNITARIO"].ToString());

                dSuma += Convert.ToDecimal(dtCtas.Rows[i]["TOTALUNITARIO"].ToString());
            }

            lblTotalIva.Text = dSumaIva.ToString();
            lblTotalSinIva.Text = dSumaSinIva.ToString();
            lblValorIva.Text = ((dSumaIva * 12) / 100).ToString();
            lblTotalIngresos.Text = dSuma.ToString();

        }
    }
    protected void cmdGrabar_Click(object sender, EventArgs e)
    {
        try
        {
            string sDevTipoDocumento, sEstado = "", sPV_Error = "";
            sEstado = "N";

            if (grdDetalle.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar le detalle...");
                return;
            }

            if ((new clsCompras((objGeneral)Session["servidor"])).grabarP_INGRESOS_OTROS_ING_ENG(((objUsario)Session["usuarios"]).SCodigoEmp, ddlSucursales.SelectedValue,((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser, txtCodDoc.Text,
                                                                  cmbTipoDocumentos.Items[cmbTipoDocumentos.SelectedIndex].Text, txtTipoDoc.Text, txtFecha.CalendarDateString, "1", lblValorIva.Text, lblTotalSinIva.Text,
                                                                  lblProcentajeIva.Text, lblTotalIva.Text, txtMotivo.Text, sEstado, lblTotalIngresos.Text, "E", ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SNombreMaquina, (DataTable)ViewState["ingresos"], out sDevTipoDocumento, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Se Grabo Exitosamente");
                    txtCodDoc.Text = sDevTipoDocumento;
                    cmdGrabar.Enabled = false;
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: GUARDAR INFORMACIÓN", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR INFORMACIÓN");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR INFORMACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR INFORMACIÓN");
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

        
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR INFORMACIÓN", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR INFORMACIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void cmdNuevo(object sender, EventArgs e)
    {
        Response.Redirect("~/Compras/otrosegresos.aspx");

    }
    protected void cmdBuscar(object sender, EventArgs e)
    {
        Iframe2.Attributes.Add("src", "PopupBuscaOtroEgresos.aspx");
        ModalPopupExtender2.OnOkScript = "NewExpanseOkayBR()";
        ModalPopupExtender2.OnCancelScript = "CancelarBR()";
        ModalPopupExtender2.Show();
    }

    public class PDFFooter : PdfPageEventHelper
    {
        // This is the contentbyte object of the writer
        PdfContentByte cb, img;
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
            //******************NUMERACION  DE PAGINAS*************************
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

            //********************FIN NUMERACION DE PAGINA************************************

            //********************DATOS CABECERA**********************************************

            ///   PARA IMAGEN EN CABECERA
            Rectangle page = Doc.PageSize;
            // Step 2 - create two column table;
            PdfPTable head = new PdfPTable(1);
            head.TotalWidth = page.Width / 8;

            //*****PRODUCCION
            PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(rRuta.pathTemp + @"\imagenes\CreaLogo.png"), true);
            imghead.HorizontalAlignment = Element.ALIGN_RIGHT;

            imghead.Border = Rectangle.NO_BORDER;
            head.AddCell(imghead);

            head.WriteSelectedRows(0, -1, page.Width / 8, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);

            //*************************FIN DATOS CABECERA*********************************************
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

    protected void cmdImprimir(object sender, EventArgs e)
    {
        try
        {
            if (txtCodDoc.Text == "NEW")
            {
                OKMessageBox1.ShowMessage("No existe el código del egreso...");
                return;
            }

            DataSet ds = (new clsCompras((objGeneral)Session["servidor"])).BuscaOtrosEgresos("CD", txtCodDoc.Text, txtTipoDoc.Text, "01/01/1900", "01/01/1900", out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS IMPRIMIR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS IMPRIMIR");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS IMPRIMIR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS IMPRIMIR");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //---INICIO PDF
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\OtrosEgresos_" + sIP + "-" + txtCodDoc.Text + ".pdf";

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(30.0f, 30.0f, 60f, 30f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();

            Doc.Open();

            Chunk Titulo = new Chunk("OTROS EGRESOS", FontFactory.GetFont("Verdana", 14, Font.BOLD));
            Paragraph pTitulo3 = new Paragraph();
            pTitulo3.Alignment = Element.ALIGN_CENTER;
            pTitulo3.Add(Titulo);
            Doc.Add(pTitulo3);

            Chunk NroRecepcion = new Chunk("NÚMERO:" + txtCodDoc.Text, FontFactory.GetFont("Verdana", 12, Font.BOLD));
            Paragraph pRecep3 = new Paragraph();
            pRecep3.Alignment = Element.ALIGN_CENTER;
            pRecep3.Add(NroRecepcion);
            Doc.Add(pRecep3);

            try
            {
                Font LetTitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font LetNormal = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                //**************DATOS CABECERA************************
                PdfPTable DatCab = new PdfPTable(4);
                DatCab.WidthPercentage = 100;
                DatCab.TotalWidth = page.Width - 90;
                DatCab.LockedWidth = true;
                DatCab.HorizontalAlignment = 0;
                float[] widthstDatCred = new float[] { .2f, .6f, 1f, .8f };
                DatCab.SetWidths(widthstDatCred);
                DatCab.SpacingBefore = 10f;

                //---------------
                PdfPCell celd01 = new PdfPCell(new Phrase("Estado:", LetTitulos));
                celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd01.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCab.AddCell(celd01);

                PdfPCell celd02 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["ESTADO"].ToString().Equals("N") ? "NORMAL" : "ELIMINADO", LetNormal));
                celd02.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd02.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCab.AddCell(celd02);
                
                PdfPCell celd03 = new PdfPCell(new Phrase("Tipo de Documento:", LetTitulos));
                celd03.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd03.HorizontalAlignment = Element.ALIGN_RIGHT;
                DatCab.AddCell(celd03);

                PdfPCell celd04 = new PdfPCell(new Phrase(txtTipoDoc.Text + " " + cmbTipoDocumentos.SelectedItem, LetNormal));
                celd04.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd04.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCab.AddCell(celd04);
                //-----

                //-----
                PdfPCell celd05 = new PdfPCell(new Phrase("Fecha: ", LetTitulos));
                celd05.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd05.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCab.AddCell(celd05);

                PdfPCell celd06 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA"].ToString()).ToShortDateString(), LetNormal));
                celd06.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd06.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCab.AddCell(celd06);

                PdfPCell celd07 = new PdfPCell(new Phrase("Sucursal: ", LetTitulos));
                celd07.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd07.HorizontalAlignment = Element.ALIGN_RIGHT;
                DatCab.AddCell(celd07);

                ddlSucursales.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString();
                ddlSucursales_SelectedIndexChanged(null, null);

                PdfPCell celd08 = new PdfPCell(new Phrase(txtCodigoSucursal.Text + " " + ddlSucursales.SelectedItem, LetNormal));
                celd08.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd08.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCab.AddCell(celd08);
                //-----

                //-----
                PdfPCell celd09 = new PdfPCell(new Phrase("Motivo: ", LetTitulos));
                celd09.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd09.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCab.AddCell(celd09);

                PdfPCell celd010 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["MOTIVO"].ToString(), LetNormal));
                celd010.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd010.HorizontalAlignment = Element.ALIGN_LEFT;
                celd010.Colspan = 1;
                DatCab.AddCell(celd010);

                PdfPCell celd011 = new PdfPCell(new Phrase("", LetTitulos));
                celd011.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd011.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCab.AddCell(celd011);

                Doc.Add(DatCab);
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

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR CABECERA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR CABECERA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }



            //-----CABECERA DETALLE--
            try
            {
                Font TituloCabDet = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
                Font SubtitulosCabDet = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);

                PdfPTable tDetCab = new PdfPTable(6);
                tDetCab.WidthPercentage = 100;
                tDetCab.TotalWidth = page.Width - 90;
                tDetCab.HorizontalAlignment = 0;
                float[] widthstDetComp = new float[] { .1f, .3f, .1f, .1f, .1f, .1f };
                tDetCab.SetWidths(widthstDetComp);
                tDetCab.SpacingBefore = 10f;

                PdfPCell celd1Det = new PdfPCell(new Phrase("Código" + "\n", SubtitulosCabDet));
                celd1Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetCab.AddCell(celd1Det);

                PdfPCell celd2Det = new PdfPCell(new Phrase("Descripción" + "\n", SubtitulosCabDet));
                celd2Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd2Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetCab.AddCell(celd2Det);

                PdfPCell celd3Det = new PdfPCell(new Phrase("Cantidad" + "\n", SubtitulosCabDet));
                celd3Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd3Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetCab.AddCell(celd3Det);

                PdfPCell celd4Det = new PdfPCell(new Phrase("Iva" + "\n", SubtitulosCabDet));
                celd4Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd4Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetCab.AddCell(celd4Det);

                PdfPCell celd5Det = new PdfPCell(new Phrase("Pre.Uni." + "\n", SubtitulosCabDet));
                celd5Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd5Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetCab.AddCell(celd5Det);

                PdfPCell celd6Det = new PdfPCell(new Phrase("Tot.Ingre." + "\n", SubtitulosCabDet));
                celd6Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd6Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetCab.AddCell(celd6Det);

                Doc.Add(tDetCab);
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

             
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR CABECERA DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR CABECERA DETALLE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            PdfPTable tRecuadro = new PdfPTable(1);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .3f };
            tRecuadro.SetWidths(widthstRecuadro);

            //---DATAS DETALLE---
            try
            {
                Font LetraContenido = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                PdfPTable tDetInf = new PdfPTable(6);
                tDetInf.WidthPercentage = 100;
                tDetInf.TotalWidth = page.Width - 90;
                tDetInf.HorizontalAlignment = 0;
                float[] widthstDetInfComp = new float[] { .1f, .3f, .1f, .1f, .1f, .1f };
                tDetInf.SetWidths(widthstDetInfComp);

                for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                {
                    PdfPCell celd1Det = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["CODIGOPRODUCTO"].ToString(), LetraContenido));
                    celd1Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInf.AddCell(celd1Det);

                    PdfPCell celd2Det = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["PRODUCTO"].ToString(), LetraContenido));
                    celd2Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetInf.AddCell(celd2Det);

                    PdfPCell celd3Det = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["CANTIDAD"].ToString(), LetraContenido));
                    celd3Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInf.AddCell(celd3Det);

                    PdfPCell celd4Det = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["IVA"].ToString(), LetraContenido));
                    celd4Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd4Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetInf.AddCell(celd4Det);

                    PdfPCell celd5Det = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["PRECIOUNITARIO"].ToString(), LetraContenido));
                    celd5Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd5Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInf.AddCell(celd5Det);

                    PdfPCell celd6Det = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["TOTALUNITARIO"].ToString(), LetraContenido));
                    celd6Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd6Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInf.AddCell(celd6Det);
                }

                PdfPCell celda = new PdfPCell((tDetInf));
                celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celda.HorizontalAlignment = Element.ALIGN_CENTER;
                celda.BorderWidth = 1f;
                tRecuadro.AddCell(celda);

                Doc.Add(tRecuadro);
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR DETALLE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            //---TOTALES---
            try
            {
                Font LetraContenido = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);

                PdfPTable tDetInf = new PdfPTable(5);
                tDetInf.WidthPercentage = 100;
                tDetInf.TotalWidth = page.Width - 90;
                tDetInf.HorizontalAlignment = 0;
                float[] widthstDetInfComp = new float[] { .2f, .2f, .2f, .2f, .2f };
                tDetInf.SpacingBefore = 10f;
                tDetInf.SetWidths(widthstDetInfComp);


                PdfPCell celd1Det = new PdfPCell(new Phrase("Tot.con IVA" + "\n" + ds.Tables[0].Rows[0]["COSTO_IVA"].ToString(), LetraContenido));
                celd1Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetInf.AddCell(celd1Det);

                PdfPCell celd2Det = new PdfPCell(new Phrase("Tot.sin IVA" + "\n" + ds.Tables[0].Rows[0]["VALOR_SIN_IVA"].ToString(), LetraContenido));
                celd2Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetInf.AddCell(celd2Det);

                PdfPCell celd3Det = new PdfPCell(new Phrase("% IVA" + "\n" + "12", LetraContenido));
                celd3Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetInf.AddCell(celd3Det);

                PdfPCell celd4Det = new PdfPCell(new Phrase("Valor IVA" + "\n" + ds.Tables[0].Rows[0]["VALOR_IVA"].ToString(), LetraContenido));
                celd4Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetInf.AddCell(celd4Det);

                PdfPCell celd5Det = new PdfPCell(new Phrase("Total Egresos" + "\n" + ds.Tables[0].Rows[0]["TOTAL_EGRESO"].ToString(), LetraContenido));
                celd5Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetInf.AddCell(celd5Det);

                Doc.Add(tDetInf);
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR TOTALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR TOTALES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //---FIRMAS---
            try
            {
                Font LetraFirmas = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);

                PdfPTable tFirmas = new PdfPTable(1);
                tFirmas.WidthPercentage = 100;
                tFirmas.TotalWidth = page.Width - 120;
                tFirmas.HorizontalAlignment = 0;
                float[] widthstFirmasComp = new float[] { .2f };
                tFirmas.SetWidths(widthstFirmasComp);
                tFirmas.SpacingBefore = 10f;

                PdfPCell celd1Fir1 = new PdfPCell(new Phrase("\n\n" + "______________________________" + "\n"
                                                                       + "FIRMA" + "\n", LetraFirmas));
                celd1Fir1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1Fir1.HorizontalAlignment = Element.ALIGN_CENTER;
                tFirmas.AddCell(celd1Fir1);

                Doc.Add(tFirmas);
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR FIRMAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR FIRMAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            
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

    protected void ddlSucursales_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoSucursal.Text = ddlSucursales.SelectedValue;
    }

    protected void btnCargarDatos_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet ds = (new clsCompras((objGeneral)Session["servidor"])).BuscaOtrosEgresos("CD", txtCodDoc.Text, txtTipoDoc.Text, "01/01/1900", "01/01/1900", out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    cmbTipoDocumentos.SelectedValue = ds.Tables[0].Rows[0]["TIPO_DOCUMENTO"].ToString();
                    cmbTipoDocumentos_SelectedIndexChanged(null, null);
                    txtCodDoc.Text = ds.Tables[0].Rows[0]["CODIGO_DOCUMENTO"].ToString();
                    txtMotivo.Text = ds.Tables[0].Rows[0]["MOTIVO"].ToString();
                    txtFecha.CalendarDate = Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA"].ToString());
                    txtEstado.Text = ds.Tables[0].Rows[0]["ESTADO"].ToString().Equals("N") ? "NORMAL" : "ELIMINADO";
                    ddlSucursales.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString();
                    ddlSucursales_SelectedIndexChanged(null, null);

                    dtDatos.detalleingresosDataTable dtDetalle = new dtDatos.detalleingresosDataTable();
                    dtDetalle.Merge(ds.Tables[1], true, MissingSchemaAction.Ignore);
                    ViewState.Add("detalle", dtDetalle);
                    grdDetalle.DataSource = dtDetalle;
                    grdDetalle.DataBind();

                    lblTotalIva.Text = ds.Tables[0].Rows[0]["COSTO_IVA"].ToString();
                    lblTotalSinIva.Text = ds.Tables[0].Rows[0]["VALOR_SIN_IVA"].ToString();
                    lblValorIva.Text = ds.Tables[0].Rows[0]["VALOR_IVA"].ToString();
                    lblTotalIngresos.Text = ds.Tables[0].Rows[0]["TOTAL_EGRESO"].ToString();

                    cmdGrabar.Enabled = false;
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : RECUPERAR INFORMACIÓN", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : RECUPERAR INFORMACIÓN");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RECUPERAR INFORMACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RECUPERAR INFORMACIÓN");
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECUPERAR INFORMACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECUPERAR INFORMACIÓN");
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