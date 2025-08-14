using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatosSuministros;
using CapaDeValidacion;
using CapaDeDatos;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Net;

public partial class Suministros_SumRecepcionSuministros : System.Web.UI.Page
{
    string sPv_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "SUM_RECEPCION_SUMINISTROS";
    r2d2 r = new r2d2();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");


        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb2_OkButtonPressed);


        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta, sCodigoSucursal;

            txtFecha.Enabled = false;
            txtFecha.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            btnGuardar.Enabled = true;

            DatosUsuario(((objUsario)Session["usuarios"]).SCodigoUser, out sCodigoSucursal, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sCodigoSucursal != ((objUsario)Session["usuarios"]).SCodSuc)
                {
                    OKMessageBox2.ShowMessage("El codigo de la sucursal es diferente a la sucursal que pertenece..." + "<br>" +
                                              "Cod.Suc.Pertenece:" + sCodigoSucursal + "<br>" +
                                              "Cod.Suc.Actual:" + ((objUsario)Session["usuarios"]).SCodSuc);
                    return;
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

    void omb2_OkButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Default2.aspx");
    }

    private void DatosUsuario(string sCodigoUsuario, out string sCodigoSucursal, out string sMensajeError, out string sEtiqueta)
    {
        sCodigoSucursal = "";
        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select * from sifv_usuarios_sistema where codigo_usuario=" + sCodigoUsuario, out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    sCodigoSucursal = ds.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString();
                }
                else
                {
                    sEtiqueta = "";
                    sMensajeError = "No se ha encontrado ningun registro con el usuario ingresado";
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS USUARIO";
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

            sEtiqueta = "Exception :  DATOS USUARIO";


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

    public void BuscarSuministros(string sTipoBusqueda, string sCodigoSolicitud, string sFechaInicial, string sFechaFinal,
                                  out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsSuministros((objGeneral)Session["servidor"])).ListaSolicitudRecepcion(sTipoBusqueda, sCodigoSolicitud.Length == 0 ? "-1" : sCodigoSolicitud, ((objUsario)Session["usuarios"]).SCodigoUser, sFechaInicial, sFechaFinal, txtTipoSoli.Text,out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    grdDetalleRecepcion.DataSource = ds.Tables[0];
                    grdDetalleRecepcion.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : BUSCAR SOLICITUD DETALLE";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : BUCAR SOLICITUD DETALLE";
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

            sEtiqueta = "Exception : BUSCAR SOLICITUD DETALLE";
           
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

    public void BuscarRecepcionSuministros(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsSuministros((objGeneral)Session["servidor"])).BuscaRecepcionSuministros("CD", lblCodigoRecepcion.Text, ((objUsario)Session["usuarios"]).SCodigoUser, "01/01/1900", "01/01/1900","U", out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    lblNumeroSolicitud.Text = ds.Tables[0].Rows[0]["sum_codigo_solicitud"].ToString();
                    txtFecha.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_recepcion"].ToString()).ToString("dd/MM/yyyy");
                    txtObservaciones.Text = ds.Tables[0].Rows[0]["observaciones"].ToString();

                    grdDetalleRecepcion.DataSource = ds.Tables[1];
                    grdDetalleRecepcion.DataBind();

                    btnGuardar.Enabled = false;
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : BUSCAR DATOS RECEPCIÓN";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : BUCAR DATOS RECEPCIÓN";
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

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("SumRecepcionSuministros.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        Decimal sTotalIngresosEgresos = 0;
        string sOutPutCodigoRecepcion, sMEnsajeError;
        try
        {
            string sValidaFecha = (new clsValidacion().ValidaFecha("1", txtFecha.Text, "", out sMEnsajeError));
            if (sMEnsajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMEnsajeError, "VALIDA FECHA");
                return;
            }

            if (lblNumeroSolicitud.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código de la Solicitud...");
                return;
            }

            if (grdDetalleRecepcion.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No existe el detalle de la Recepcióm...");
                return;
            }


            DataTable dtT = new DataTable();

            dtT.Columns.Add("PROD_CODIGO");
            dtT.Columns.Add("CANTIDAD");
            dtT.Columns.Add("COSTO");
            dtT.Columns.Add("TOTAL");

            for (int i = 0; i < grdDetalleRecepcion.Rows.Count; i++)
            {
                DataRow dw = dtT.NewRow();

                dw["PROD_CODIGO"] = ((Label)grdDetalleRecepcion.Rows[i].FindControl("lblProductoCodigoGRDDETRECEP")).Text;
                dw["CANTIDAD"] = ((Label)grdDetalleRecepcion.Rows[i].FindControl("lblCantidadEntregarGRDDETRECEP")).Text;
                dw["COSTO"] = ((Label)grdDetalleRecepcion.Rows[i].FindControl("lblCostoEntregarGRDDETRECEP")).Text;
                dw["TOTAL"] = Convert.ToDecimal(Convert.ToDecimal(((Label)grdDetalleRecepcion.Rows[i].FindControl("lblCantidadEntregarGRDDETRECEP")).Text) * Convert.ToDecimal(((Label)grdDetalleRecepcion.Rows[i].FindControl("lblCostoEntregarGRDDETRECEP")).Text)).ToString();

                sTotalIngresosEgresos = sTotalIngresosEgresos + Convert.ToDecimal(Convert.ToDecimal(((Label)grdDetalleRecepcion.Rows[i].FindControl("lblCantidadEntregarGRDDETRECEP")).Text) * Convert.ToDecimal(((Label)grdDetalleRecepcion.Rows[i].FindControl("lblCostoEntregarGRDDETRECEP")).Text));

                dtT.Rows.Add(dw);
            }

            if ((new clsSuministros((objGeneral)Session["servidor"])).GuardarRecepcion(lblNumeroSolicitud.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNomApe, txtFecha.Text,
                                                                       txtObservaciones.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                       ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, lblCodigoRecepcion.Text,
                                                                       txtTipoSoli.Text,dtT, sTotalIngresosEgresos.ToString(), "U","R",out sOutPutCodigoRecepcion, out sPv_Error, out sError))
            {
                if (sPv_Error.Length == 0)
                {
                    lblCodigoRecepcion.Text = sOutPutCodigoRecepcion;
                    btnGuardar.Enabled = false;
                    OKMessageBox1.ShowMessage("La información se guardó exitosamente");
                }
                else
                {
                    

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR RECEPCIÓN SUMINISTROS", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR RECEPCIÓN SUMINISTROS");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR RECEPCIÓN SUMINISTROS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR RECEPCIÓN SUMINISTROS");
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR RECEPCIÓN SUMINISTROS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR RECEPCIÓN SUMINISTROS");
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

    protected void btnImprimir_Click(object sender, EventArgs e)
    {
        DataSet ds = null;

        if (lblCodigoRecepcion.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No se puede imprimir debido a que no exite le código de la recepción...");
            return;
        }

        try
        {
            try
            {
                ds = (new clsSuministros((objGeneral)Session["servidor"])).BuscaRecepcionSuministros("CD", lblCodigoRecepcion.Text, ((objUsario)Session["usuarios"]).SCodigoUser, "01/01/1900", "01/01/1900", "U",out sPv_Error, out sError);
                if (sError.Length == 0)
                {
                    if (sPv_Error.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sPv_Error, "MENSAJE_BD : DATOS IMPRIMIR");
                        return;
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : DATOS IMPRIMIR");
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

                

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS IMPRIMIR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS IMPRIMIR");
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
            string fic = r.pathTemp + @"temp\RecepcionSuministros_" + sIP + "-" + lblCodigoRecepcion.Text + ".pdf";

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(30.0f, 30.0f, 60f, 30f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();

            Doc.Open();

            Chunk Titulo = new Chunk("RECEPCIÓN DE SUMINISTROS", FontFactory.GetFont("Verdana", 14, Font.BOLD));
            Paragraph pTitulo3 = new Paragraph();
            pTitulo3.Alignment = Element.ALIGN_CENTER;
            pTitulo3.Add(Titulo);
            Doc.Add(pTitulo3);

            Chunk NroRecepcion = new Chunk("NÚMERO:" + ds.Tables[0].Rows[0]["sum_codigo_recepcion"].ToString(), FontFactory.GetFont("Verdana", 12, Font.BOLD));
            Paragraph pRecep3 = new Paragraph();
            pRecep3.Alignment = Element.ALIGN_CENTER;
            pRecep3.Add(NroRecepcion);
            Doc.Add(pRecep3);


            try
            {
                Font LetTitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font LetNormal = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);

                //**************DATOS CABECERA************************
                PdfPTable DatCab = new PdfPTable(2);
                DatCab.WidthPercentage = 100;
                DatCab.TotalWidth = page.Width - 90;
                DatCab.LockedWidth = true;
                DatCab.HorizontalAlignment = 0;
                float[] widthstDatCred = new float[] { .1f, .3f };
                DatCab.SetWidths(widthstDatCred);
                DatCab.SpacingBefore = 10f;

                //---------------
                PdfPCell celd01 = new PdfPCell(new Phrase("Solicitud Nro.: ", LetTitulos));
                celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd01.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCab.AddCell(celd01);

                PdfPCell celd02 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["sum_codigo_solicitud"].ToString(), LetNormal));
                celd02.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd02.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCab.AddCell(celd02);
                //-----

                //-----
                PdfPCell celd03 = new PdfPCell(new Phrase("Fecha: ", LetTitulos));
                celd03.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd03.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCab.AddCell(celd03);

                PdfPCell celd04 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_recepcion"].ToString()).ToString("dd/MM/yyyy"), LetNormal));
                celd04.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd04.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCab.AddCell(celd04);
                //-----

                //-----
                PdfPCell celd05 = new PdfPCell(new Phrase("Observaciones: ", LetTitulos));
                celd05.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd05.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCab.AddCell(celd05);

                PdfPCell celd06 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["observaciones"].ToString(), LetNormal));
                celd06.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd06.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCab.AddCell(celd06);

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

                PdfPTable tDetCab = new PdfPTable(3);
                tDetCab.WidthPercentage = 100;
                tDetCab.TotalWidth = page.Width - 90;
                tDetCab.HorizontalAlignment = 0;
                float[] widthstDetComp = new float[] { .1f, .3f, .1f };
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

                PdfPTable tDetInf = new PdfPTable(3);
                tDetInf.WidthPercentage = 100;
                tDetInf.TotalWidth = page.Width - 90;
                tDetInf.HorizontalAlignment = 0;
                float[] widthstDetInfComp = new float[] { .1f, .3f, .1f };
                tDetInf.SetWidths(widthstDetInfComp);

                for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                {
                    PdfPCell celd1Det = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["prod_codigo"].ToString(), LetraContenido));
                    celd1Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInf.AddCell(celd1Det);

                    PdfPCell celd2Det = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["prod_descripcion"].ToString(), LetraContenido));
                    celd2Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetInf.AddCell(celd2Det);

                    PdfPCell celd3Det = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["cantidad"].ToString(), LetraContenido));
                    celd3Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInf.AddCell(celd3Det);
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

            //---FIRMAS---
            try
            {
                Font LetraFirmas = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);

                PdfPTable tFirmas = new PdfPTable(2);
                tFirmas.WidthPercentage = 100;
                tFirmas.TotalWidth = page.Width - 120;
                tFirmas.HorizontalAlignment = 0;
                float[] widthstFirmasComp = new float[] { .2f, .2f };
                tFirmas.SetWidths(widthstFirmasComp);
                tFirmas.SpacingBefore = 10f;

                PdfPCell celd1Fir1 = new PdfPCell(new Phrase("\n\n" + "______________________________" + "\n"
                                                                       + "ENTREGA" + "\n"
                                                                       + ds.Tables[0].Rows[0]["nom_usuario_responsable"].ToString(), LetraFirmas));
                celd1Fir1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1Fir1.HorizontalAlignment = Element.ALIGN_CENTER;
                tFirmas.AddCell(celd1Fir1);

                PdfPCell celd1Fir2 = new PdfPCell(new Phrase("\n\n" + "______________________________" + "\n"
                                                                       + "RECIBE" + "\n"
                                                                       + ds.Tables[0].Rows[0]["usuario_nombres"].ToString(), LetraFirmas));
                celd1Fir2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1Fir2.HorizontalAlignment = Element.ALIGN_CENTER;
                tFirmas.AddCell(celd1Fir2);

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

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "PopupSumBuscaRecepcionSuministros.aspx?tipoRecepcion=U");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayBR()";
        ModalPopupExtender1.OnCancelScript = "CancelarBR()";
        ModalPopupExtender1.Show();
    }

    protected void txtNumeroSolicitud_TextChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        lblNumeroSolicitud.Text = txtNumeroSolicitud.Text;
        BuscarSuministros("DET", lblNumeroSolicitud.Text, "01/01/1900", "01/01/1900", out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            return;
        }
    }

    protected void btnBuscaSolicitud_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes.Add("src", "PopupSumBuscaSumiRecepcion.aspx?forma=C");
        ModalPopupExtender2.OnOkScript = "NewExpanseOkayS()";
        ModalPopupExtender2.OnCancelScript = "CancelarS()";
        ModalPopupExtender2.Show();
    }

    protected void txtCodigoRecepcion_TextChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        lblCodigoRecepcion.Text = txtCodigoRecepcion.Text;

        BuscarRecepcionSuministros(out sMensajeError, out sEtiqueta);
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
}