using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;
using SmartXLS;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Net;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "R_CFRMDIAGEN";
    decimal grdTotalD = 0, grdTotalC = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            DataSet dt = (new clsMonedas((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, "", "", out sError);
            cmbMoneda.DataValueField = "mon_codigo";
            cmbMoneda.DataTextField = "mon_descripcion";
            cmbMoneda.DataSource = dt.Tables[0];
            cmbMoneda.DataBind();
            cmbMoneda_SelectedIndexChanged(null, null);
            txtFechaI_CalendarExtender.SelectedDate = DateTime.Today;
            txtFechaF_CalendarExtender.SelectedDate = DateTime.Today;
            txtFechaI.Attributes.Add("readonly", "readonly");
            txtFechaF.Attributes.Add("readonly", "readonly");
            pnlImprimir.Visible = false;
            pnlVer.Visible = false;
        }
    }
    protected void cmbMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtMoneda.Text = cmbMoneda.SelectedValue.ToString();
        lblMensajeMoneda.Text = "";
        DataSet dt = (new clsTipoDocumento((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                    ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                    txtMoneda.Text, "", "", out sError);
        cmbTipoDocI.DataValueField = "tip_doc_codigo";
        cmbTipoDocI.DataTextField = "tip_doc_descripcion";
        cmbTipoDocI.DataSource = dt.Tables[0];
        cmbTipoDocI.DataBind();

        cmbTipoDocF.DataValueField = "tip_doc_codigo";
        cmbTipoDocF.DataTextField = "tip_doc_descripcion";
        cmbTipoDocF.DataSource = dt.Tables[0];
        cmbTipoDocF.DataBind();
        cmbTipoDocF.SelectedIndex = cmbTipoDocF.Items.Count - 1;

        //ViewState.Add("tipodocumentos", dt.Tables[0]);
        cmbTipoDocI_SelectedIndexChanged(null, null);
        cmbTipoDocF_SelectedIndexChanged(null, null);
        txtTipoDocF_TextChanged(null, null);
    }
    protected void txtMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbMoneda.SelectedValue = txtMoneda.Text;
            lblMensajeMoneda.Text = "";
            cmbMoneda_SelectedIndexChanged(null, null);
        }
        catch
        {
            lblMensajeMoneda.Text = "No Existe la Moneda";
        }
    }
    protected void cmbTipoDocI_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoDocI.Text = cmbTipoDocI.SelectedValue.ToString();
    }
    protected void cmbTipoDocF_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoDocF.Text = cmbTipoDocF.SelectedValue.ToString();
    }
    protected void txtTipoDocI_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbTipoDocI.SelectedValue = txtTipoDocI.Text;
            lblMensajeTipoDocI.Text = "";
            cmbTipoDocI_SelectedIndexChanged(null, null);
        }
        catch
        {
            lblMensajeTipoDocI.Text = "No Existe la Tipo Documento";
        }
    }
    protected void txtTipoDocF_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbTipoDocF.SelectedValue = txtTipoDocF.Text;
            lblMensajeTipoDocF.Text = "";
            cmbTipoDocF_SelectedIndexChanged(null, null);
        }
        catch
        {
            lblMensajeTipoDocF.Text = "No Existe la  Tipo Documento";
        }
    }
    protected void cmdVerPantalla_Click(object sender, EventArgs e)
    {
        txtFechaI_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaI.Text);
        DateTime sFechaI = txtFechaI_CalendarExtender.SelectedDate.Value;
        txtFechaF_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaF.Text);
        DateTime sFechaF = txtFechaF_CalendarExtender.SelectedDate.Value;

        string sTGD, sTGC;
        DataSet dt = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosDiarioGeneral(
                            ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                            ((objUsario)Session["usuarios"]).SCodSuc, txtTipoDocI.Text, txtTipoDocF.Text,
                            sFechaI.ToString(clsVariables.SFormatoFecha), sFechaF.ToString(clsVariables.SFormatoFecha),
                            optTipos.SelectedValue.ToString(), out sTGD, out sTGC, out sError);

        ViewState.Add("grilla", dt.Tables[1]);
        dtLstDiarioGeneral.DataSource = dt.Tables[0];
        dtLstDiarioGeneral.DataBind();
        lblTotalGD.Text = sTGD;
        lblTotalGC.Text = sTGC;
        pnlVer.Visible = true;
        pnlImprimir.Visible = false;
    }
    protected void dtLstDiarioGeneral_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        GridView gridResponses = (GridView)e.Item.FindControl("grdDetalle");
        BindGrid(gridResponses, (string)dtLstDiarioGeneral.DataKeys[e.Item.ItemIndex]); 
    }
    private void BindGrid(GridView GridView, string questionId)
    {
        DataTable dt = (DataTable)ViewState["grilla"];
        EnumerableRowCollection<DataRow> queryAllCustomers = from order
                                                                    in dt.AsEnumerable()
                                                             where order.Field<string>("COM_NUMERO") == questionId
                                                             select order;
        grdTotalD = 0;
        grdTotalC = 0;
        DataView view = queryAllCustomers.AsDataView();
        GridView.DataSource = view;
        GridView.DataBind();
    }
    protected void grdDetalle_RowDataBound(object sender, GridViewRowEventArgs e)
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

    private void SetStandardPageSize(iTextSharp.text.Document doc)
    {
        // Set margins and page size for the document
        doc.SetMargins(40, 40, 10, 10);
        // There are a huge number of possible page sizes, including such sizes as
        // EXECUTIVE, POSTCARD, LEDGER, LEGAL, LETTER_LANDSCAPE, and NOTE
        doc.SetPageSize(new iTextSharp.text.Rectangle(iTextSharp.text.PageSize.A4));
    }
    r2d2 r = new r2d2();
    
    protected void cmdPDF_Click(object sender, EventArgs e)
    {
        /*txtFechaI_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaI.Text);
        DateTime sFechaI = txtFechaI_CalendarExtender.SelectedDate.Value;
        txtFechaF_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaF.Text);
        DateTime sFechaF = txtFechaF_CalendarExtender.SelectedDate.Value;

        IframeImprimir.Attributes["src"] = "printpdf.aspx?pagina=printpdfdiariogeneral.aspx&hoja=H&parametros={tipodoci=" + txtTipoDocI.Text +
                                            "^tipodocf=" + txtTipoDocF.Text + "^fechai=" + sFechaI.ToString(clsVariables.SFormatoFecha) +
                                            "^fechaf=" + sFechaF.ToString(clsVariables.SFormatoFecha) + "^estado=" + optTipos.SelectedValue.ToString() + "}";

        pnlImprimir.Visible = true;
        pnlVer.Visible = false;
        return;
        iTextSharp.text.Document doc = null;*/

        try
        {
            
            txtFechaI_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaI.Text);
            DateTime sFechaI = txtFechaI_CalendarExtender.SelectedDate.Value;
            txtFechaF_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaF.Text);
            DateTime sFechaF = txtFechaF_CalendarExtender.SelectedDate.Value;
            
            string sTGD, sTGC;
            DataSet dt = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosDiarioGeneral(
                                ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                ((objUsario)Session["usuarios"]).SCodSuc, txtTipoDocI.Text, txtTipoDocF.Text,
                                sFechaI.ToString(clsVariables.SFormatoFecha), sFechaF.ToString(clsVariables.SFormatoFecha),
                                optTipos.SelectedValue.ToString(), out sTGD, out sTGC, out sError);
            if (sError.Length != 0)
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS DIARIO GENERAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS DIARIO GENERAL");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\diarioGeneral" + sIP + ".pdf";

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Wlater Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

            Doc.SetMargins(40f, 40f, 10f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));

            Doc.Open();

           
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.WHITE);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
            Font letraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
            Font letraDetTotal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letraDetTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);

            Font letraTotalGen = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);

            PdfPTable tTitulos = new PdfPTable(1);
            tTitulos.WidthPercentage = 100;
            tTitulos.HorizontalAlignment = 0;
            float[] widthstTitulos = new float[] { .1f };
            tTitulos.SetWidths(widthstTitulos);
            tTitulos.SpacingBefore = 10f;
            tTitulos.SpacingAfter = 10f;

            //tfinf.SpacingAfter = 30f;

            //        /////**************INICIO CABECERA******************************

            PdfPCell celd = new PdfPCell(new Phrase("Cooperativa de Ahorro y Crédito " + ((objUsario)Session["usuarios"]).SNomEmp, letraDetTitulo));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            tTitulos.AddCell(celd);

            PdfPCell celd1 = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomSuc, letraDetTitulo));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_CENTER;
            tTitulos.AddCell(celd1);

            PdfPCell celd2 = new PdfPCell(new Phrase("DIRARIO GENERAL "
            + Convert.ToDateTime(txtFechaI.Text).ToString("dd/MM/yyyy") + "  AL  " + Convert.ToDateTime(txtFechaF.Text).ToString("dd/MM/yyyy") + "\n", letraDetTitulo));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_CENTER;
            tTitulos.AddCell(celd2);

            Doc.Add(tTitulos);

            for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
            {
                PdfPTable tcab = new PdfPTable(6);
                tcab.WidthPercentage = 100;
                tcab.HorizontalAlignment = 0;
                float[] widthstcab = new float[] { .1f, .1f, .1f, .1f, .1f, .1f };
                tcab.SetWidths(widthstcab);
                tcab.SpacingBefore = 10f;

                PdfPCell celda1 = new PdfPCell(new Phrase("Fecha: ", letraDetalle));
                celda1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celda1.HorizontalAlignment = Element.ALIGN_LEFT;
                celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tcab.AddCell(celda1);

                PdfPCell celda = new PdfPCell(new Phrase(Convert.ToDateTime(dt.Tables[0].Rows[i]["COM_FECHA"].ToString()).ToString("dd/MM/yyyy"), letraDetalle));
                celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celda.HorizontalAlignment = Element.ALIGN_LEFT;
                celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tcab.AddCell(celda);

                PdfPCell celdb = new PdfPCell(new Phrase("Comprobante: ", letraDetalle));
                celdb.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tcab.AddCell(celdb);

                PdfPCell celdc = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["COM_NUMERO"].ToString(), letraDetalle));
                celdc.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdc.HorizontalAlignment = Element.ALIGN_CENTER;
                celdc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tcab.AddCell(celdc);

                PdfPCell celdd = new PdfPCell(new Phrase("Estado: ", letraDetalle));
                celdd.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdd.HorizontalAlignment = Element.ALIGN_CENTER;
                celdd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tcab.AddCell(celdd);

                PdfPCell celde = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["COM_ESTADO"].ToString(), letraDetalle));
                celde.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celde.HorizontalAlignment = Element.ALIGN_CENTER;
                celde.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tcab.AddCell(celde);
                //--

                //--
                PdfPCell celda2 = new PdfPCell(new Phrase("Código", letravalorTot));
                celda2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celda2.HorizontalAlignment = Element.ALIGN_LEFT;
                celda2.BackgroundColor = new BaseColor(46, 107, 175);
                tcab.AddCell(celda2);

                PdfPCell celd3 = new PdfPCell(new Phrase("Descripción", letravalorTot));
                celd3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                celd3.BackgroundColor = new BaseColor(46, 107, 175);
                tcab.AddCell(celd3);

                PdfPCell celd4 = new PdfPCell(new Phrase("Concepto", letravalorTot));
                celd4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                celd4.BackgroundColor = new BaseColor(46, 107, 175);
                celd4.Colspan = 2;
                tcab.AddCell(celd4);

                PdfPCell celd5 = new PdfPCell(new Phrase("Débito", letravalorTot));
                celd5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd5.HorizontalAlignment = Element.ALIGN_CENTER;
                celd5.BackgroundColor = new BaseColor(46, 107, 175);
                tcab.AddCell(celd5);

                PdfPCell celd6 = new PdfPCell(new Phrase("Crédito", letravalorTot));
                celd6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd6.HorizontalAlignment = Element.ALIGN_CENTER;
                celd6.BackgroundColor = new BaseColor(46, 107, 175);
                tcab.AddCell(celd6);

                DataTable dt1 = dt.Tables[1];
                EnumerableRowCollection<DataRow> queryAllCustomers = from order
                                                                            in dt1.AsEnumerable()
                                                                     where order.Field<string>("COM_NUMERO") == dt.Tables[0].Rows[i]["COM_NUMERO"].ToString()
                                                                     select order;
                DataView view = queryAllCustomers.AsDataView();
                foreach (DataRowView drv in view)
                {
                    try
                    {
                        grdTotalD += Convert.ToDecimal(drv["DEBITO"].ToString());
                    }
                    catch { }
                    try
                    {
                        grdTotalC += Convert.ToDecimal(drv["CREDITO"].ToString());
                    }
                    catch { }

                    PdfPCell celda7 = new PdfPCell(new Phrase(drv["CUE_CODIGO"].ToString(), letravalorPat));
                    celda7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celda7.HorizontalAlignment = Element.ALIGN_CENTER;
                    tcab.AddCell(celda7);

                    PdfPCell celd8 = new PdfPCell(new Phrase(drv["CUE_DESCRIPCION"].ToString(), letravalorPat));
                    celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tcab.AddCell(celd8);

                    PdfPCell celd9 = new PdfPCell(new Phrase(drv["COM_CONCEPTO"].ToString(), letravalorPat));
                    celd9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd9.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celd9.Colspan = 2;
                    tcab.AddCell(celd9);

                    PdfPCell celd10 = new PdfPCell(new Phrase(Convert.ToDecimal(drv["DEBITO"].ToString()).ToString("###,###.00"), letravalorPat));
                    celd10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd10.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tcab.AddCell(celd10);

                    PdfPCell celd11 = new PdfPCell(new Phrase(Convert.ToDecimal(drv["CREDITO"].ToString()).ToString("###,###.00"), letravalorPat));
                    celd11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd11.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tcab.AddCell(celd11);
                }
                //---

                //---
                PdfPCell celd12 = new PdfPCell(new Phrase("TOTAL=====>", letraDetTotal));
                celd12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd12.HorizontalAlignment = Element.ALIGN_RIGHT;
                celd12.BackgroundColor = new BaseColor(235, 237, 239);
                celd12.Colspan = 4;
                tcab.AddCell(celd12);

                PdfPCell celd13 = new PdfPCell(new Phrase(grdTotalD.ToString("###,###.00"), letraDetTotal));
                celd13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd13.HorizontalAlignment = Element.ALIGN_RIGHT;
                celd13.BackgroundColor = new BaseColor(235, 237, 239);
                tcab.AddCell(celd13);

                PdfPCell celd14 = new PdfPCell(new Phrase(grdTotalC.ToString("###,###.00"), letraDetTotal));
                celd14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd14.HorizontalAlignment = Element.ALIGN_RIGHT;
                celd14.BackgroundColor = new BaseColor(235, 237, 239);
                tcab.AddCell(celd14);
                
                grdTotalD = 0;
                grdTotalC = 0;

                Doc.Add(tcab);
            }
            //--
            PdfPTable tTotal = new PdfPTable(6);
            tTotal.WidthPercentage = 100;
            tTotal.HorizontalAlignment = 0;
            float[] widthstTotal = new float[] { .1f, .1f, .1f, .1f, .1f, .1f };
            tTotal.SetWidths(widthstTotal);
            tTotal.SpacingBefore = 10f;
            //--

            //--
            PdfPCell celd15 = new PdfPCell(new Phrase("TOTAL=====>", letraDetTitulo));
            celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd15.HorizontalAlignment = Element.ALIGN_RIGHT;
            celd15.Colspan = 4;
            tTotal.AddCell(celd15);
 
            PdfPCell celd16 = new PdfPCell(new Phrase(sTGD, letraDetTitulo));
            celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd16.HorizontalAlignment = Element.ALIGN_RIGHT;
            tTotal.AddCell(celd16);

            PdfPCell celd17 = new PdfPCell(new Phrase(sTGC, letraDetTitulo));
            celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd17.HorizontalAlignment = Element.ALIGN_RIGHT;
            tTotal.AddCell(celd17);

            Doc.Add(tTotal);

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
        { }
    }
    protected void cmdExcel_Click(object sender, EventArgs e)
    {
        txtFechaI_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaI.Text);
        DateTime sFechaI = txtFechaI_CalendarExtender.SelectedDate.Value;
        txtFechaF_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaF.Text);
        DateTime sFechaF = txtFechaF_CalendarExtender.SelectedDate.Value;

        string sTGD, sTGC;
        DataSet dt = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosDiarioGeneral(
                            ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                            ((objUsario)Session["usuarios"]).SCodSuc, txtTipoDocI.Text, txtTipoDocF.Text,
                            sFechaI.ToString(clsVariables.SFormatoFecha), sFechaF.ToString(clsVariables.SFormatoFecha),
                            optTipos.SelectedValue.ToString(), out sTGD, out sTGC, out sError);

        DataTable dtp = new DataTable();
        dtp.Columns.Add("Codigo");
        dtp.Columns.Add("Descripcion");
        dtp.Columns.Add("Concepto");
        dtp.Columns.Add("Debito");
        dtp.Columns.Add("Credito");

       // sTGD = 0; sTGC = 0;
        for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
        {
            dtp.Rows.Add("Fecha: " + dt.Tables[0].Rows[i]["COM_FECHA"].ToString(), "", "Comprobante: " + dt.Tables[0].Rows[i]["COM_NUMERO"].ToString(), "", "Estado: " + dt.Tables[0].Rows[i]["COM_ESTADO"].ToString());

            DataTable dt1 = dt.Tables[1];
            EnumerableRowCollection<DataRow> queryAllCustomers = from order
                                                                        in dt1.AsEnumerable()
                                                                 where order.Field<string>("COM_NUMERO") == dt.Tables[0].Rows[i]["COM_NUMERO"].ToString()
                                                                 select order;

            grdTotalD = 0;
            grdTotalC = 0;
            DataView view = queryAllCustomers.AsDataView();
            dtp.Rows.Add("Codigo", "Descripcion", "Concepto", "Debito", "Credito");
            foreach (DataRowView drv in view)
            {
                try
                {
                    grdTotalD += Convert.ToDecimal(drv["DEBITO"].ToString());
                }
                catch { }
                try
                {
                    grdTotalC += Convert.ToDecimal(drv["CREDITO"].ToString());
                }
                catch { }
                dtp.Rows.Add(drv["CUE_CODIGO"].ToString(),
                                drv["CUE_DESCRIPCION"].ToString(),
                                drv["COM_CONCEPTO"].ToString(),
                                Convert.ToDecimal(drv["DEBITO"].ToString()).ToString("###,###.00"),
                                Convert.ToDecimal(drv["CREDITO"].ToString()).ToString("###,###.00"));
            }
            dtp.Rows.Add("", "", "Totales======>", grdTotalD.ToString("###,###.00"), grdTotalC.ToString("###,###.00"));
            //sTGD += grdTotalD; sTGC += grdTotalC;
            dtp.Rows.Add("", "", "", "", "");
        }
        dtp.Rows.Add("", "", "", "", "");
        dtp.Rows.Add("", "", "", "", "");
        dtp.Rows.Add("", "", "Total======>", sTGD, sTGC);

        WorkBook m_book = new WorkBook();
        m_book.ImportDataTable(dtp, true, 0, 0, -1, -1);
        String file = Server.MapPath("~/xls/Diariogeneral" + ((objUsario)Session["usuarios"]).SCodigoUser + ".xls");
        m_book.write(file);

        Response.Redirect("~/printxls.aspx?archivo=" + file);
    }
}