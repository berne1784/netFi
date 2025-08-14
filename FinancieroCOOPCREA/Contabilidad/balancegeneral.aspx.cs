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
using ClosedXML.Excel;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "R_CFRMBALGEN";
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
            DataSet dt1 = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosNiveles("PLA3", ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, out sError);
            lstNiveles.DataTextField = "par_descripcion";
            lstNiveles.DataValueField = "PAR_VALOR";
            lstNiveles.DataSource = dt1.Tables[0];
            lstNiveles.DataBind();
            lstNiveles.SelectedIndex = lstNiveles.Items.Count - 1;
            string sNomInicio, sNomFinal;
            dt1 = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosCTAIF(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, out sNomInicio,out sNomFinal,
                                                                                                        out sError);
            txtCtaInicial.Text = dt1.Tables[0].Rows[0]["minimo"].ToString();
            lblNomCuentaPlanI.Text = sNomInicio;
            txtCtaFinal.Text = dt1.Tables[0].Rows[0]["maximo"].ToString();
            lblNomCuentaPlanF.Text = sNomFinal;
            pnlVer.Visible = false;
            pnlImprimir.Visible = false;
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
        string sNiv = lstNiveles.SelectedValue.ToString();
        string sCodigoSuc = "", sNumNivel;

        if (chkConsolidado.Checked)
            sCodigoSuc = "";
        else
            sCodigoSuc = cmbSucursal.SelectedValue;
        try
        {
            DataSet dt = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosBGBR(sFecha.Month.ToString().Length == 1 ? "0" + sFecha.Month.ToString() : sFecha.Month.ToString(), txtCtaInicial.Text,
                                                                                            txtCtaFinal.Text, sFechaI.ToString(clsVariables.SFormatoFecha), sFecha.ToString(clsVariables.SFormatoFecha),
                                                                                            sNiv, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoSuc,
                                                                                            ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, 
                                                                                            chkExcluirCompCierre.Checked ? "0" : "1", "BG", chkSaldoCeros.Checked ? "S" : "N", chkSoloMov.Checked ? "M" : "G", 
                                                                                            out sNumNivel, out sError);

            if (dt.Tables.Count == 0)
            {
                OKMessageBox1.ShowMessage("No hay Datos...");
                return;
            }

            if (dt.Tables[0].Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No hay Datos..");
                return;
            }
            if (sNumNivel == "null" || sNumNivel == "")
            {
                sNumNivel = "0";
            }
            DataTable dtp = new DataTable();
            dtp.Columns.Add("Cuenta");
            dtp.Columns.Add("Descripcion");
            for (int i = Convert.ToInt32(sNumNivel); i > 0; i--)
                dtp.Columns.Add("Nivel" + i.ToString());
            DataRow dr;
            Boolean ban = true;
            for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
            {
                if (!dt.Tables[0].Rows[i]["tipo"].ToString().Equals("99") && dt.Tables[0].Rows[i]["tipo"].ToString().Length > 0)
                {
                    if (ban)
                    {
                        dr = dtp.NewRow();
                        dr["Cuenta"] = "Codigo";
                        dr["Descripcion"] = "Descripcion";
                        dtp.Rows.Add(dr);
                        ban = false;
                    }
                    dr = dtp.NewRow();
                    dr["Cuenta"] = dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString();
                    dr["Descripcion"] = dt.Tables[0].Rows[i]["DESCRIPCION"].ToString();
                    if (dt.Tables[0].Rows[i]["NIVEL"].ToString().Trim().Length > 0)
                    {
                        int pp = Convert.ToInt32(dt.Tables[0].Rows[i]["NIVEL"].ToString());
                        dr["Nivel" + pp] = dt.Tables[0].Rows[i]["TOTAL"].ToString();
                    }
                    if (i == dt.Tables[0].Rows.Count-1)
                        break;
                    dtp.Rows.Add(dr);

                    if (Convert.ToInt32(dt.Tables[0].Rows[i]["tipo"].ToString()) != Convert.ToInt32(dt.Tables[0].Rows[i + 1]["tipo"].ToString()))
                    {
                        for (int j = dt.Tables[0].Rows.Count - 1; j >= 0; j--)
                        {
                            if (dt.Tables[0].Rows[j]["tipo"].ToString().Equals("99"))
                            {
                                int largo = dt.Tables[0].Rows[i]["tipo"].ToString().Length;
                                if (dt.Tables[0].Rows[j]["CODIGO_CUENTA"].ToString().Substring(dt.Tables[0].Rows[j]["CODIGO_CUENTA"].ToString().Length - largo, largo).
                                    Equals(dt.Tables[0].Rows[i]["tipo"].ToString()))
                                {
                                    dr = dtp.NewRow();
                                    dr["Cuenta"] = " ";
                                    dr["Descripcion"] = dt.Tables[0].Rows[j]["DESCRIPCION"].ToString();
                                    dr["Nivel1"] = dt.Tables[0].Rows[j]["TOTAL"].ToString();
                                    dtp.Rows.Add(dr);
                                    dr = dtp.NewRow();
                                    dr["Cuenta"] = "";
                                    dtp.Rows.Add(dr);
                                    ban = true;
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            dr = dtp.NewRow();
            dr["Cuenta"] = "  ";
            dr["Descripcion"] = dt.Tables[0].Rows[dt.Tables[0].Rows.Count - 1]["DESCRIPCION"].ToString();
            dr["Nivel1"] = dt.Tables[0].Rows[dt.Tables[0].Rows.Count - 1]["TOTAL"].ToString();
            dtp.Rows.Add(dr);

            dr = dtp.NewRow();
            dr["Cuenta"] = "  ";
            dr["Descripcion"] ="TOTAL GENERAL";

            decimal activo = Convert.ToDecimal(dt.Tables[0].Rows[dt.Tables[0].Rows.Count - 4]["TOTAL"].ToString());
            decimal pasivo = Convert.ToDecimal(dt.Tables[0].Rows[dt.Tables[0].Rows.Count - 3]["TOTAL"].ToString());
            decimal patrimonio = Convert.ToDecimal(dt.Tables[0].Rows[dt.Tables[0].Rows.Count - 2]["TOTAL"].ToString());
            decimal res_operativo = Convert.ToDecimal(dt.Tables[0].Rows[dt.Tables[0].Rows.Count - 1]["TOTAL"].ToString());
            
            if (res_operativo > 0)
            {
                dr["Nivel1"] = (pasivo + patrimonio - Math.Abs(res_operativo)).ToString("###,###.00");                
                
            }
            else
            {
                dr["Nivel1"] = (pasivo + patrimonio + Math.Abs(res_operativo)).ToString("###,###.00");

            }


            dtp.Rows.Add(dr);

            grdBalance.ShowHeader = false;
            grdBalance.DataSource = dtp;
            grdBalance.DataBind();

            grdBalance.Rows[0].BackColor = System.Drawing.ColorTranslator.FromHtml("#45AAF2");

            pnlVer.Visible = true;
            pnlImprimir.Visible = false;            
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VER EN PANTALLA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VER EN PANTALLA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    
    protected void grdBalance_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.Cells[0].Text.ToString().Equals("Codigo")) 
            {
                e.Row.Font.Bold = true;
                e.Row.Font.Size = FontUnit.Larger;
            }
            if (e.Row.Cells[0].Text.ToString().Trim().Length==0)
            {
                //e.Row.BackColor = System.Drawing.Color.Cyan;
                e.Row.Font.Bold = true;
                e.Row.Font.Size = FontUnit.XLarge;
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
    /// <summary>
    /// 
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void cmdPDF_Click(object sender, EventArgs e)
    {
        //txtFecha_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFecha.Text);
        //txtFechaI_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaI.Text);
        //DateTime sFecha = txtFecha_CalendarExtender.SelectedDate.Value;
        //DateTime sFechaI = txtFechaI_CalendarExtender.SelectedDate.Value;
        //string sNiv = lstNiveles.SelectedValue;
        //string sCodigoSuc = "";
        //if (chkConsolidado.Checked)
        //    sCodigoSuc = "";
        //else
        //    sCodigoSuc = ((objUsario)Session["usuarios"]).SCodSuc;

        //string sMes = sFecha.Month.ToString().Length == 1 ? "0" + sFecha.Month.ToString() : sFecha.Month.ToString();
        //IframeImprimir.Attributes["src"] = "printpdf.aspx?pagina=printpdfbalancegeneral.aspx&hoja=H&parametros={mes=" + sMes + "^ctaincial=" + txtCtaInicial.Text + "^ctafinal=" + txtCtaFinal.Text +
        //                                                                                                "^fechainicial=" + sFechaI.ToString(clsVariables.SFormatoFecha) + "^fechafinal=" + sFecha.ToString(clsVariables.SFormatoFecha) +
        //                                                                                                "^nivel=" + sNiv + "^sucursal=" + sCodigoSuc + "^maquina=" + ((objUsario)Session["usuarios"]).SNombreMaquina + 
        //                                                                                                "^excluir=" + (chkExcluirCompCierre.Checked ? "0" : "1") + "^saldoceros=" + (chkSaldoCeros.Checked ? "S" : "N") + 
        //                                                                                                "^solomovimientos=" + (chkSoloMov.Checked ? "M" : "G") + "}";
        //pnlVer.Visible = false;
        //pnlImprimir.Visible = true;



        try
        {
            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\BalanGen_" + sIP + ".pdf";

            DataSet dt;
            try
            {
                txtFecha_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFecha.Text);
                txtFechaI_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaI.Text);
                DateTime sFecha = txtFecha_CalendarExtender.SelectedDate.Value;
                DateTime sFechaI = txtFechaI_CalendarExtender.SelectedDate.Value;
                string sNiv = lstNiveles.SelectedValue.ToString();
                string sCodigoSuc = "", sNumNivel;

                if (chkConsolidado.Checked)
                    sCodigoSuc = "";
                else
                    sCodigoSuc = cmbSucursal.SelectedValue;

                dt = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosBGBR(sFecha.Month.ToString().Length == 1 ? "0" + sFecha.Month.ToString() : sFecha.Month.ToString(), txtCtaInicial.Text,
                                                                                                txtCtaFinal.Text, sFechaI.ToString(clsVariables.SFormatoFecha), sFecha.ToString(clsVariables.SFormatoFecha),
                                                                                                sNiv, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoSuc,
                                                                                                ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                                chkExcluirCompCierre.Checked ? "0" : "1", "BG", chkSaldoCeros.Checked ? "S" : "N", chkSoloMov.Checked ? "M" : "G",
                                                                                                out sNumNivel, out sError);

                if (dt.Tables.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No hay Datos...");
                    return;
                }

                if (dt.Tables[0].Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No hay Datos..");
                    return;
                }
                if (sNumNivel == "null" || sNumNivel == "")
                {
                    sNumNivel = "0";
                }
            }
            catch(Exception ex)
            {
                

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS");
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
            // Doc.SetMargins(15.2f, 10.2f, 15.2f, 10f);
            Doc.SetMargins(10f, 9f, 10f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
          //  writer.PageEvent = new PDFFooter();

            Doc.Open();

            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.BOLDITALIC);
            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
            Font letraDetalle = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);

            PdfPTable tTitulos = new PdfPTable(1);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tTitulos.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
                                                                    //tcab.TotalWidth = page.Width - 120;                 //Le damos el tamaño de la tabla
                                                                    // tcab.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tTitulos.HorizontalAlignment = 0;
            float[] widthstTitulos = new float[] { .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tTitulos.SetWidths(widthstTitulos);                            //Agregamos los anchos a nuestra tabla
            tTitulos.SpacingBefore = 5f;
            tTitulos.SpacingAfter = 5f;

            //table = new PdfPTable(1);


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

            PdfPCell celd2 = new PdfPCell(new Phrase("BALANCE GENERAL\n\n" 
            +"DEL "+Convert.ToDateTime(txtFechaI.Text).ToString("dd/MM/yyyy")+"  AL  " + Convert.ToDateTime(txtFecha.Text).ToString("dd/MM/yyyy") + "\n", letravalorTot));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_CENTER;
            // celd3.Colspan = 3;      

            
            tTitulos.AddCell(celd2);

            Doc.Add(tTitulos);

            //        /////**************INICIO DETALLE ******************************

            try
            {
                PdfPTable tCabCal = new PdfPTable(7);
                tCabCal.WidthPercentage = 100;
                tCabCal.TotalWidth = page.Width - 100;
                //   tCabCal.LockedWidth = true;
                tCabCal.HorizontalAlignment = 0;
                // float[] widths = new float[] { .1f, .3f, .2f, .2f, .2f, .2f, .2f };
                float[] widths = new float[] { .08f, .4f, .1f, .1f, .1f, .1f, .1f };
                tCabCal.SetWidths(widths);
                tCabCal.SpacingAfter = 3f;


                PdfPCell celda = new PdfPCell(new Phrase("Nro Cta", letravalorPat));
                celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celda.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabCal.AddCell(celda);

                PdfPCell celdb = new PdfPCell(new Phrase("Descripción", letravalorPat));
                celdb.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabCal.AddCell(celdb);

                PdfPCell celdc = new PdfPCell(new Phrase(" ", letravalorPat));
                celdc.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdc.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabCal.AddCell(celdc);

                PdfPCell celdd = new PdfPCell(new Phrase(" ", letravalorPat));
                celdd.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdd.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabCal.AddCell(celdd);

                PdfPCell celde = new PdfPCell(new Phrase(" ", letravalorPat));
                celde.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celde.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabCal.AddCell(celde);

                PdfPCell celdf = new PdfPCell(new Phrase(" ", letravalorPat));
                celdf.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdf.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabCal.AddCell(celdf);

                PdfPCell celdg = new PdfPCell(new Phrase(" ", letravalorPat));
                celdg.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdg.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabCal.AddCell(celdg);

                //PdfPCell celdh = new PdfPCell(new Phrase("N6", letravalorPat));
                //celdh.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                //celdh.HorizontalAlignment = Element.ALIGN_CENTER;
                //tCabCal.AddCell(celdh);


                Doc.Add(tCabCal);


            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ETIQUETA DETALLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ETIQUETA DETALLES");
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
                PdfPTable tCabDet = new PdfPTable(7);
                tCabDet.WidthPercentage = 100;
               // tCabDet.TotalWidth = page.Width - 100;
                //tCabCal.LockedWidth = true;
                tCabDet.HorizontalAlignment = 0;
                //float[] widths = new float[] { .1f, .3f, .2f, .2f, .2f, .2f, .2f };
                float[] widths = new float[] { .08f, .4f, .1f, .1f, .1f, .1f, .1f };
                tCabDet.SetWidths(widths);
                
               
                PdfPTable tCabTot = new PdfPTable(1);
                tCabTot.WidthPercentage = 100;
                tCabTot.TotalWidth = page.Width - 90;
                //   tCabCal.LockedWidth = true;
                tCabTot.HorizontalAlignment = 0;
                float[] widtht = new float[] { .2f };
                tCabTot.SetWidths(widtht);
                int activo = 0;
                int pasivo = 0;
                int patrimonio = 0;
                int ctaorden = 0;

                for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                {
                    if (dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString() == "99999999991")
                    {
                        activo = i;
                    }
                    if (dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString() == "99999999992")
                    {
                        pasivo = i;
                    }
                    if (dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString() == "99999999993")
                    {
                        patrimonio = i;
                    }
                    if (dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString() == "999999999999")
                    {
                        ctaorden = i;
                    }
                }


                for (int i = 0; i < dt.Tables[0].Rows.Count; i++) ////Activos
                {

                    // va = dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString();
                    if (dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString().Substring(0, 1) == "1")

                    {
                        if (dt.Tables[0].Rows[i]["NIVEL"].ToString() == "1")
                        {
                            PdfPCell celda = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString(), letravalorPat));
                            celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celda.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celda);

                            PdfPCell celdb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letravalorPat));
                            celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdb);

                            PdfPCell celdd = new PdfPCell(new Phrase(" ", letravalorPat));
                            celdd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdd.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdd);
                            tCabDet.AddCell(celdd);
                            tCabDet.AddCell(celdd);
                            tCabDet.AddCell(celdd);
							decimal totActivo = Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]);
							decimal totalA = Math.Abs(totActivo); //.ToString("###,###.00");

							PdfPCell celdc = new PdfPCell(new Phrase(totalA.ToString("###,###,##0.00"), letravalorPat));
							//PdfPCell celdc = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["TOTAL"].ToString(), letravalorPat));//ToString("###,###.00")
                            celdc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdc.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tCabDet.AddCell(celdc);
                            //celdc.Colspan = 3;
                        }
                        if (dt.Tables[0].Rows[i]["NIVEL"].ToString() == "2")
                        {
                            PdfPCell celda = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString(), letravalorPat));
                            celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celda.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celda);

                            PdfPCell celdb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letravalorPat));
                            celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdb);

                            PdfPCell celdc = new PdfPCell(new Phrase(" ", letravalorPat));
                            celdc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdc.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);
							decimal totActivo = Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]);
							decimal totalA = Math.Abs(totActivo); //.ToString("###,###.00");

							PdfPCell celdd = new PdfPCell(new Phrase(totalA.ToString("###,###,##0.00"), letravalorPat));
							//PdfPCell celdd = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["TOTAL"].ToString(), letravalorPat));
                            celdd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdd.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tCabDet.AddCell(celdd);

                            tCabDet.AddCell(celdc);
                        }
                        if (dt.Tables[0].Rows[i]["NIVEL"].ToString() == "3")
                        {
                            PdfPCell celda = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString(), letravalorPat));
                            celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celda.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celda);

                            PdfPCell celdb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letravalorPat));
                            celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdb.HorizontalAlignment = Element.ALIGN_UNDEFINED;
                            tCabDet.AddCell(celdb);

                            PdfPCell celdc = new PdfPCell(new Phrase(" ", letravalorPat));
                            celdc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdc.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);
							decimal totActivo = Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]);
							decimal totalA = Math.Abs(totActivo); //.ToString("###,###.00");

							PdfPCell celdd = new PdfPCell(new Phrase(totalA.ToString("###,###,##0.00"), letravalorPat));
							//PdfPCell celdd = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["TOTAL"].ToString(), letravalorPat));
                            celdd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdd.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tCabDet.AddCell(celdd);

                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);
                        }

                        if (dt.Tables[0].Rows[i]["NIVEL"].ToString() == "4")
                        {
                            PdfPCell celda = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString(), letravalorPat));
                            celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celda.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celda);

                            PdfPCell celdb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letravalorPat));
                            celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdb.HorizontalAlignment = Element.ALIGN_UNDEFINED;
                            tCabDet.AddCell(celdb);

                            PdfPCell celdc = new PdfPCell(new Phrase(" ", letravalorPat));
                            celdc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdc.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdc);
							decimal totActivo = Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]);
							decimal totalA = Math.Abs(totActivo); //.ToString("###,###.00");

							PdfPCell celdd = new PdfPCell(new Phrase(totalA.ToString("###,###,##0.00"), letravalorPat));
							//PdfPCell celdd = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["TOTAL"].ToString(), letravalorPat));
                            celdd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdd.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tCabDet.AddCell(celdd);

                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);
                        }

                        if (dt.Tables[0].Rows[i]["NIVEL"].ToString() == "5")
                        {
                            PdfPCell celda = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString(), letravalorPat));
                            celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celda.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celda);

                            PdfPCell celdb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letravalorPat));
                            celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdb.HorizontalAlignment = Element.ALIGN_UNDEFINED;
                            tCabDet.AddCell(celdb);
							decimal totActivo = Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]);
							decimal totalA = Math.Abs(totActivo); //.ToString("###,###.00");

							PdfPCell celdd = new PdfPCell(new Phrase(totalA.ToString("###,###,##0.00"), letravalorPat));
							//PdfPCell celdd = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["TOTAL"].ToString(), letravalorPat));
                            celdd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdd.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tCabDet.AddCell(celdd);

                            PdfPCell celdc = new PdfPCell(new Phrase(" ", letravalorPat));
                            celdc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdc.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);

                        }
                    }
                    if (dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString() == "99999999991")
                    {
                        PdfPCell celdd = new PdfPCell(new Phrase(" ", letraDetalle));
                        celdd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdd.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCabDet.AddCell(celdd);

                        PdfPCell celdb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letraDetalle));
                        celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCabDet.AddCell(celdb);

                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
						decimal totActivo = Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]);
						decimal totalA = Math.Abs(totActivo); //.ToString("###,###.00");

						PdfPCell celdc = new PdfPCell(new Phrase(totalA.ToString("###,###,##0.00"), letravalorPat));
						//PdfPCell celdc = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["TOTAL"].ToString(), letraDetalle));
                        celdc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdc.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tCabDet.AddCell(celdc);

                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);

                    }
                }


                for (int i = 0; i < dt.Tables[0].Rows.Count; i++) ////PASIVOS
                {

                    // va = dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString();
                    if (dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString().Substring(0, 1) == "2")

                    {
                        if (dt.Tables[0].Rows[i]["NIVEL"].ToString() == "1")
                        {
                            PdfPCell celda = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString(), letravalorPat));
                            celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celda.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celda);

                            PdfPCell celdb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letravalorPat));
                            celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdb);

                            PdfPCell celdd = new PdfPCell(new Phrase(" ", letravalorPat));
                            celdd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdd.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdd);
                            tCabDet.AddCell(celdd);
                            tCabDet.AddCell(celdd);
                            tCabDet.AddCell(celdd);

                            decimal totPasivo = Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]);

                            decimal totalP = Math.Abs(totPasivo); //.ToString("###,###.00");

                            PdfPCell celdc = new PdfPCell(new Phrase(totalP.ToString("###,###,##0.00"), letravalorPat));
                            //PdfPCell celdc = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["TOTAL"].ToString(), letravalorPat));
                            celdc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdc.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tCabDet.AddCell(celdc);
                        }
                        if (dt.Tables[0].Rows[i]["NIVEL"].ToString() == "2")
                        {
                            PdfPCell celda = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString(), letravalorPat));
                            celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celda.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celda);

                            PdfPCell celdb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letravalorPat));
                            celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdb);

                            PdfPCell celdc = new PdfPCell(new Phrase(" ", letravalorPat));
                            celdc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdc.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);
                            decimal totPasivo = Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]);
                            decimal totalP = Math.Abs(totPasivo); //.ToString("###,###.00");

                            PdfPCell celdd = new PdfPCell(new Phrase(totalP.ToString("###,###,##0.00"), letravalorPat));

                            //PdfPCell celdd = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["TOTAL"].ToString(), letravalorPat));
                            celdd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdd.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tCabDet.AddCell(celdd);

                            tCabDet.AddCell(celdc);
                        }
                        if (dt.Tables[0].Rows[i]["NIVEL"].ToString() == "3")
                        {
                            PdfPCell celda = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString(), letravalorPat));
                            celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celda.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celda);

                            PdfPCell celdb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letravalorPat));
                            celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdb);

                            PdfPCell celdc = new PdfPCell(new Phrase(" ", letravalorPat));
                            celdc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdc.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);

                            decimal totPasivo = Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]);
                            decimal totalP = Math.Abs(totPasivo); //.ToString("###,###.00");

                            PdfPCell celdd = new PdfPCell(new Phrase(totalP.ToString("###,###,##0.00"), letravalorPat));

                            //PdfPCell celdd = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["TOTAL"].ToString(), letravalorPat));
                            celdd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdd.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tCabDet.AddCell(celdd);

                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);
                        }

                        if (dt.Tables[0].Rows[i]["NIVEL"].ToString() == "4")
                        {
                            PdfPCell celda = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString(), letravalorPat));
                            celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celda.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celda);

                            PdfPCell celdb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letravalorPat));
                            celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdb);

                            PdfPCell celdc = new PdfPCell(new Phrase(" ", letravalorPat));
                            celdc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdc.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdc);

                            decimal totPasivo = Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]);
                            decimal totalP = Math.Abs(totPasivo); //.ToString("###,###.00");

                            PdfPCell celdd = new PdfPCell(new Phrase(totalP.ToString("###,###,##0.00"), letravalorPat));

                            //PdfPCell celdd = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["TOTAL"].ToString(), letravalorPat));
                            celdd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdd.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tCabDet.AddCell(celdd);

                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);
                        }

                        if (dt.Tables[0].Rows[i]["NIVEL"].ToString() == "5")
                        {
                            PdfPCell celda = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString(), letravalorPat));
                            celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celda.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celda);

                            PdfPCell celdb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letravalorPat));
                            celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdb);

                            decimal totPasivo = Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]);
                            decimal totalP = Math.Abs(totPasivo); //.ToString("###,###.00");

                            PdfPCell celdd = new PdfPCell(new Phrase(totalP.ToString("###,###,##0.00"), letravalorPat));

                            //PdfPCell celdd = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]).ToString("##,###,##0.00"), letravalorPat));
                            celdd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdd.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tCabDet.AddCell(celdd);

                            PdfPCell celdc = new PdfPCell(new Phrase(" ", letravalorPat));
                            celdc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdc.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);

                        }
                    }
                    if (dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString() == "99999999992")
                    {
                        PdfPCell celdd = new PdfPCell(new Phrase(" ", letraDetalle));
                        celdd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdd.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCabDet.AddCell(celdd);

                        PdfPCell celdb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letraDetalle));
                        celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCabDet.AddCell(celdb);

                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);

                        decimal totPasivo = Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]);
                        decimal totalP = Math.Abs(totPasivo); //.ToString("###,###.00");

                        PdfPCell celdc = new PdfPCell(new Phrase(totalP.ToString("###,###,##0.00"), letraDetalle));

                        //PdfPCell celdc = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]).ToString("##,###,##0.00"), letraDetalle));
                        celdc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdc.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tCabDet.AddCell(celdc);

                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);

                    }
                }


                for (int i = 0; i < dt.Tables[0].Rows.Count; i++) ////PATRIMONIO
                {
                     if (dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString().Substring(0, 1) == "3")

                    {
                        if (dt.Tables[0].Rows[i]["NIVEL"].ToString() == "1")
                        {
                            PdfPCell celda = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString(), letravalorPat));
                            celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celda.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celda);

                            PdfPCell celdb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letravalorPat));
                            celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdb);

                            PdfPCell celdd = new PdfPCell(new Phrase(" ", letravalorPat));
                            celdd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdd.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdd);
                            tCabDet.AddCell(celdd);
                            tCabDet.AddCell(celdd);
                            tCabDet.AddCell(celdd);

                            decimal totPatrimonio = Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]);
                            decimal totalPG = Math.Abs(totPatrimonio); //.ToString("###,###.00");

                            PdfPCell celdc = new PdfPCell(new Phrase(totalPG.ToString("###,###,##0.00"), letravalorPat));
                            celdc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdc.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tCabDet.AddCell(celdc);
                        }
                        if (dt.Tables[0].Rows[i]["NIVEL"].ToString() == "2")
                        {
                            PdfPCell celda = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString(), letravalorPat));
                            celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celda.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celda);

                            PdfPCell celdb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letravalorPat));
                            celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdb);

                            PdfPCell celdc = new PdfPCell(new Phrase(" ", letravalorPat));
                            celdc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdc.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);

                            decimal totPatrimonio = Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]);
                            decimal totalPG = Math.Abs(totPatrimonio); //.ToString("###,###.00");

                            PdfPCell celdd = new PdfPCell(new Phrase(totalPG.ToString("###,###,##0.00"), letravalorPat));

                            //PdfPCell celdd = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]).ToString("##,###,##0.00"), letravalorPat));
                            celdd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdd.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tCabDet.AddCell(celdd);

                            tCabDet.AddCell(celdc);
                        }
                        if (dt.Tables[0].Rows[i]["NIVEL"].ToString() == "3")
                        {
                            PdfPCell celda = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString(), letravalorPat));
                            celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celda.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celda);

                            PdfPCell celdb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letravalorPat));
                            celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdb);

                            PdfPCell celdc = new PdfPCell(new Phrase(" ", letravalorPat));
                            celdc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdc.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);
                            decimal totPatrimonio = Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]);
                            decimal totalPG = Math.Abs(totPatrimonio); //.ToString("###,###.00");

                            PdfPCell celdd = new PdfPCell(new Phrase(totalPG.ToString("###,###,##0.00"), letravalorPat));

                            //PdfPCell celdd = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]).ToString("##,###,##0.00"), letravalorPat));
                            celdd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdd.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tCabDet.AddCell(celdd);

                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);
                        }

                        if (dt.Tables[0].Rows[i]["NIVEL"].ToString() == "4")
                        {
                            PdfPCell celda = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString(), letravalorPat));
                            celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celda.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celda);

                            PdfPCell celdb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letravalorPat));
                            celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdb);

                            PdfPCell celdc = new PdfPCell(new Phrase(" ", letravalorPat));
                            celdc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdc.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdc);
                            decimal totPatrimonio = Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]);
                            decimal totalPG = Math.Abs(totPatrimonio); //.ToString("###,###.00");

                            PdfPCell celdd = new PdfPCell(new Phrase(totalPG.ToString("###,###,##0.00"), letravalorPat));

                            //PdfPCell celdd = new PdfPCell(new Phrase( Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]).ToString("##,###,##0.00"), letravalorPat));
                            celdd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdd.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tCabDet.AddCell(celdd);

                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);
                        }

                        if (dt.Tables[0].Rows[i]["NIVEL"].ToString() == "5")
                        {
                            PdfPCell celda = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString(), letravalorPat));
                            celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celda.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celda);

                            PdfPCell celdb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letravalorPat));
                            celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdb);
                            decimal totPatrimonio = Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]);
                            decimal totalPG = Math.Abs(totPatrimonio); //.ToString("###,###.00");

                            PdfPCell celdd = new PdfPCell(new Phrase(totalPG.ToString("###,###,##0.00"), letravalorPat));

                            //PdfPCell celdd = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]).ToString("##,###,##0.00"), letravalorPat));
                            celdd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdd.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tCabDet.AddCell(celdd);

                            PdfPCell celdc = new PdfPCell(new Phrase(" ", letravalorPat));
                            celdc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdc.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);
                            tCabDet.AddCell(celdc);

                        }
                    }
                    if (dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString() == "99999999993")
                    {
                        PdfPCell celdd = new PdfPCell(new Phrase(" ", letraDetalle));
                        celdd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdd.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCabDet.AddCell(celdd);

                        PdfPCell celdb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letraDetalle));
                        celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdb.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tCabDet.AddCell(celdb);

                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);

                        decimal totPatrimonio = Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]);
                        decimal totalPG = Math.Abs(totPatrimonio); //.ToString("###,###.00");

                        PdfPCell celdc = new PdfPCell(new Phrase(totalPG.ToString("###,###,##0.00"), letraDetalle));

                        //PdfPCell celdc = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]).ToString("##,###,##0.00"), letraDetalle));
                        celdc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdc.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tCabDet.AddCell(celdc);

                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);

                    }
                }

                //INICIO CTAS DE ORDEN
                decimal activovalor;
                decimal pasivovalor = 0;
                decimal patrimoniovalor = 0;
                decimal res_operativo = 0;
                decimal totalgeneral = 0;

                for (int i = 0; i < dt.Tables[0].Rows.Count; i++) ////Cuentas de orden
                {
                    if (dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString().Substring(0, 1) == "6") //contingentes
                    {
                        if (dt.Tables[0].Rows[i]["NIVEL"].ToString() == "1")
                        {
                            PdfPCell Contgcelda = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString(), letravalorPat));
                            Contgcelda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            Contgcelda.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(Contgcelda);

                            PdfPCell Contgceldb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letravalorPat));
                            Contgceldb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            Contgceldb.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(Contgceldb);

                            PdfPCell Contgceldd = new PdfPCell(new Phrase(" ", letravalorPat));
                            Contgceldd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            Contgceldd.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(Contgceldd);
                            tCabDet.AddCell(Contgceldd);
                            tCabDet.AddCell(Contgceldd);
                            tCabDet.AddCell(Contgceldd);

                            PdfPCell Contgceldc = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]).ToString("##,###,##0.00"), letravalorPat));
                            Contgceldc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            Contgceldc.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tCabDet.AddCell(Contgceldc);
                        }
                        if (dt.Tables[0].Rows[i]["NIVEL"].ToString() == "2")
                        {
                            PdfPCell Contgcelda = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString(), letravalorPat));
                            Contgcelda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            Contgcelda.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(Contgcelda);

                            PdfPCell Contgceldb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letravalorPat));
                            Contgceldb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            Contgceldb.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(Contgceldb);

                            PdfPCell Contgceldc = new PdfPCell(new Phrase(" ", letravalorPat));
                            Contgceldc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            Contgceldc.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(Contgceldc);
                            tCabDet.AddCell(Contgceldc);
                            tCabDet.AddCell(Contgceldc);

                            PdfPCell Contgceldd = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]).ToString("##,###,##0.00"), letravalorPat));
                            Contgceldd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            Contgceldd.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tCabDet.AddCell(Contgceldd);

                            tCabDet.AddCell(Contgceldc);
                        }
                        if (dt.Tables[0].Rows[i]["NIVEL"].ToString() == "3")
                        {
                            PdfPCell Contgcelda = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString(), letravalorPat));
                            Contgcelda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            Contgcelda.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(Contgcelda);

                            PdfPCell Contgceldb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letravalorPat));
                            Contgceldb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            Contgceldb.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(Contgceldb);

                            PdfPCell Contgceldc = new PdfPCell(new Phrase(" ", letravalorPat));
                            Contgceldc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            Contgceldc.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(Contgceldc);
                            tCabDet.AddCell(Contgceldc);

                            PdfPCell Contgceldd = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]).ToString("##,###,##0.00"), letravalorPat));
                            Contgceldd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            Contgceldd.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tCabDet.AddCell(Contgceldd);

                            tCabDet.AddCell(Contgceldc);
                            tCabDet.AddCell(Contgceldc);
                        }
                        if (dt.Tables[0].Rows[i]["NIVEL"].ToString() == "4")
                        {
                            PdfPCell Contgcelda = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString(), letravalorPat));
                            Contgcelda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            Contgcelda.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(Contgcelda);

                            PdfPCell Contgceldb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letravalorPat));
                            Contgceldb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            Contgceldb.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(Contgceldb);

                            PdfPCell Contgceldc = new PdfPCell(new Phrase(" ", letravalorPat));
                            Contgceldc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            Contgceldc.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(Contgceldc);

                            PdfPCell Contgceldd = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]).ToString("##,###,##0.00"), letravalorPat));
                            Contgceldd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            Contgceldd.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tCabDet.AddCell(Contgceldd);

                            tCabDet.AddCell(Contgceldc);
                            tCabDet.AddCell(Contgceldc);
                            tCabDet.AddCell(Contgceldc);
                        }
                        if (dt.Tables[0].Rows[i]["NIVEL"].ToString() == "5")
                        {
                            PdfPCell Contgcelda = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString(), letravalorPat));
                            Contgcelda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            Contgcelda.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(Contgcelda);

                            PdfPCell Contgceldb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letravalorPat));
                            Contgceldb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            Contgceldb.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(Contgceldb);

                            PdfPCell Contgceldd = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]).ToString("##,###,##0.00"), letravalorPat));
                            Contgceldd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            Contgceldd.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tCabDet.AddCell(Contgceldd);

                            PdfPCell Contgceldc = new PdfPCell(new Phrase(" ", letravalorPat));
                            Contgceldc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            Contgceldc.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(Contgceldc);
                            tCabDet.AddCell(Contgceldc);
                            tCabDet.AddCell(Contgceldc);
                            tCabDet.AddCell(Contgceldc);

                        }
                    }


                    if (dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString().Substring(0, 1) == "7")
                    {
                              if (dt.Tables[0].Rows[i]["NIVEL"].ToString() == "1")
                            {
                                PdfPCell celda = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString(), letravalorPat));
                                celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celda.HorizontalAlignment = Element.ALIGN_LEFT;
                                tCabDet.AddCell(celda);

                                PdfPCell celdb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letravalorPat));
                                celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                                tCabDet.AddCell(celdb);

                                PdfPCell celdd = new PdfPCell(new Phrase(" ", letravalorPat));
                                celdd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdd.HorizontalAlignment = Element.ALIGN_LEFT;
                                tCabDet.AddCell(celdd);
                                tCabDet.AddCell(celdd);
                                tCabDet.AddCell(celdd);
                                tCabDet.AddCell(celdd);

                                PdfPCell celdc = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]).ToString("##,###,##0.00"), letravalorPat));
                                celdc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdc.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tCabDet.AddCell(celdc);
                            }
                            if (dt.Tables[0].Rows[i]["NIVEL"].ToString() == "2")
                            {
                                PdfPCell celda = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString(), letravalorPat));
                                celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celda.HorizontalAlignment = Element.ALIGN_LEFT;
                                tCabDet.AddCell(celda);

                                PdfPCell celdb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letravalorPat));
                                celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                                tCabDet.AddCell(celdb);

                                PdfPCell celdc = new PdfPCell(new Phrase(" ", letravalorPat));
                                celdc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdc.HorizontalAlignment = Element.ALIGN_LEFT;
                                tCabDet.AddCell(celdc);
                                tCabDet.AddCell(celdc);
                                tCabDet.AddCell(celdc);

                                PdfPCell celdd = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]).ToString("##,###,##0.00"), letravalorPat));
                                celdd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdd.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tCabDet.AddCell(celdd);

                                tCabDet.AddCell(celdc);
                            }
                            if (dt.Tables[0].Rows[i]["NIVEL"].ToString() == "3")
                            {
                                PdfPCell celda = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString(), letravalorPat));
                                celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celda.HorizontalAlignment = Element.ALIGN_LEFT;
                                tCabDet.AddCell(celda);

                                PdfPCell celdb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letravalorPat));
                                celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                                tCabDet.AddCell(celdb);

                                PdfPCell celdc = new PdfPCell(new Phrase(" ", letravalorPat));
                                celdc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdc.HorizontalAlignment = Element.ALIGN_LEFT;
                                tCabDet.AddCell(celdc);
                                tCabDet.AddCell(celdc);

                                PdfPCell celdd = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]).ToString("##,###,##0.00"), letravalorPat));
                                celdd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdd.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tCabDet.AddCell(celdd);

                                tCabDet.AddCell(celdc);
                                tCabDet.AddCell(celdc);
                            }

                            if (dt.Tables[0].Rows[i]["NIVEL"].ToString() == "4")
                            {
                                PdfPCell celda = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString(), letravalorPat));
                                celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celda.HorizontalAlignment = Element.ALIGN_LEFT;
                                tCabDet.AddCell(celda);

                                PdfPCell celdb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letravalorPat));
                                celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                                tCabDet.AddCell(celdb);

                                PdfPCell celdc = new PdfPCell(new Phrase(" ", letravalorPat));
                                celdc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdc.HorizontalAlignment = Element.ALIGN_LEFT;
                                tCabDet.AddCell(celdc);

                                PdfPCell celdd = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]).ToString("##,###,##0.00"), letravalorPat));
                                celdd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdd.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tCabDet.AddCell(celdd);

                                tCabDet.AddCell(celdc);
                                tCabDet.AddCell(celdc);
                                tCabDet.AddCell(celdc);
                            }

                            if (dt.Tables[0].Rows[i]["NIVEL"].ToString() == "5")
                            {
                                PdfPCell celda = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString(), letravalorPat));
                                celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celda.HorizontalAlignment = Element.ALIGN_LEFT;
                                tCabDet.AddCell(celda);

                                PdfPCell celdb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letravalorPat));
                                celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                                tCabDet.AddCell(celdb);

                                PdfPCell celdd = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]).ToString("##,###,##0.00"), letravalorPat));
                                celdd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdd.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tCabDet.AddCell(celdd);

                                PdfPCell celdc = new PdfPCell(new Phrase(" ", letravalorPat));
                                celdc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdc.HorizontalAlignment = Element.ALIGN_LEFT;
                                tCabDet.AddCell(celdc);
                                tCabDet.AddCell(celdc);
                                tCabDet.AddCell(celdc);
                                tCabDet.AddCell(celdc);

                            }

                        }
                    
                    if (dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString() == "999999999999")// RESULTADO OPERATIVO
                    {
                        PdfPCell celdd = new PdfPCell(new Phrase(" ", letraDetalle));
                        celdd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdd.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCabDet.AddCell(celdd);

                        PdfPCell celdb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["DESCRIPCION"].ToString(), letraDetalle));
                        celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCabDet.AddCell(celdb);

                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);

                        PdfPCell celdc = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]).ToString("##,###,##0.00"), letraDetalle));
                        celdc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdc.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tCabDet.AddCell(celdc);

                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        tCabDet.AddCell(celdd);
                        
                    }

                    
             
                    // TOTAL GENERAL
                    if (i==activo)
                    {
                        activovalor = Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]);
                    }
                    if (i == pasivo)
                    {
                        pasivovalor = Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]);
                    }
                    // if (dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString() == "99999999992")
                    if (i == patrimonio)
                    {
                        patrimoniovalor = Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]);
                    }
                    if (i == ctaorden)
                    {
                        res_operativo = Convert.ToDecimal(dt.Tables[0].Rows[i]["TOTAL"]);
                        

                        if (res_operativo > 0)
                        {
                            totalgeneral = pasivovalor + patrimoniovalor - Math.Abs(res_operativo); //.ToString("###,###.00");

                        }
                        else
                        {
                            totalgeneral = pasivovalor + patrimoniovalor + Math.Abs(res_operativo);//.ToString("###,###.00");

                        }

                        if (dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString() == "999999999999")//pasivos
                        {
                            PdfPCell celdd = new PdfPCell(new Phrase(" ", letraDetalle));
                            celdd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdd.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdd);

                            PdfPCell celdb = new PdfPCell(new Phrase("TOTAL GENERAL", letraDetalle));
                            celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                            tCabDet.AddCell(celdb);

                            tCabDet.AddCell(celdd);
                            tCabDet.AddCell(celdd);
                            tCabDet.AddCell(celdd);
                            tCabDet.AddCell(celdd);

                            PdfPCell celdc = new PdfPCell(new Phrase(totalgeneral.ToString(("###,###,##0.00")), letraDetalle));
                            celdc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdc.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tCabDet.AddCell(celdc);

                        }
                    }
                }


                Doc.Add(tCabDet);

                PdfPTable tFirmas = new PdfPTable(2);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
                tFirmas.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
                                                                       //tcab.TotalWidth = page.Width - 120;                 //Le damos el tamaño de la tabla
                                                                       // tcab.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
                tFirmas.HorizontalAlignment = 0;
                float[] widthstFirmas = new float[] { .1f , .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
                tFirmas.SetWidths(widthstFirmas);                            //Agregamos los anchos a nuestra tabla
                tFirmas.SpacingBefore = 5f;
                tFirmas.SpacingAfter = 5f;

                PdfPCell celdFirma = new PdfPCell(new Phrase("\n\n\n\n________________________", letravalorPat));
                celdFirma.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirma.HorizontalAlignment = Element.ALIGN_CENTER;

                PdfPCell celdFirma1 = new PdfPCell(new Phrase("\n\n\n\n________________________", letravalorPat));
                celdFirma1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirma1.HorizontalAlignment = Element.ALIGN_CENTER;

                PdfPCell celdFirma2 = new PdfPCell(new Phrase("CONTADOR", letravalorPat));
                celdFirma2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirma2.HorizontalAlignment = Element.ALIGN_CENTER;

                PdfPCell celdFirma3 = new PdfPCell(new Phrase("GERENTE", letravalorPat));
                celdFirma3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirma3.HorizontalAlignment = Element.ALIGN_CENTER;

                PdfPCell celdFirma4 = new PdfPCell(new Phrase("CPA. Gladys Chiluisa.", letravalorPat));
                celdFirma4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirma4.HorizontalAlignment = Element.ALIGN_CENTER;

                PdfPCell celdFirma5 = new PdfPCell(new Phrase("Eco. Patricia Pillacela C.", letravalorPat));
                celdFirma5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirma5.HorizontalAlignment = Element.ALIGN_CENTER;



                tFirmas.AddCell(celdFirma);
                tFirmas.AddCell(celdFirma1);
                tFirmas.AddCell(celdFirma2);
                tFirmas.AddCell(celdFirma3);
                tFirmas.AddCell(celdFirma4);
                tFirmas.AddCell(celdFirma5);


                //Doc.Add(tFirmas);


            }
            catch (Exception ex)
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ETIQUETA DETALLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ETIQUETA DETALLES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //        //**********************FIN PIE DE PAGINA********************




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
          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ESTADO CUENTA SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ESTADO CUENTA SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }
    protected void cmdExcel_Click(object sender, EventArgs e)
    {
        txtFecha_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFecha.Text);
        txtFechaI_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaI.Text);
        DateTime sFecha = txtFecha_CalendarExtender.SelectedDate.Value;
        DateTime sFechaI = txtFechaI_CalendarExtender.SelectedDate.Value;
        string sNiv = lstNiveles.SelectedValue.ToString();
        string sCodigoSuc = "", sNumNivel;
        if (chkConsolidado.Checked)
            sCodigoSuc = "";
        else
            sCodigoSuc = cmbSucursal.SelectedValue;
        try
        {
            DataSet dt = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosBGBR(sFecha.Month.ToString().Length == 1 ? "0" + sFecha.Month.ToString() : sFecha.Month.ToString(), txtCtaInicial.Text,
                                                                                            txtCtaFinal.Text, sFechaI.ToString(clsVariables.SFormatoFecha), sFecha.ToString(clsVariables.SFormatoFecha),
                                                                                            sNiv, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoSuc,
                                                                                            ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                            chkExcluirCompCierre.Checked ? "0" : "1", "BG", chkSaldoCeros.Checked ? "S" : "N", chkSoloMov.Checked ? "M" : "G",
                                                                                            out sNumNivel, out sError);

            DataTable dtp = new DataTable();
            dtp.Columns.Add("Cuenta");
            dtp.Columns.Add("Descripcion");
            for (int i = Convert.ToInt32(sNumNivel); i > 0; i--)
                dtp.Columns.Add("Nivel" + i.ToString(),typeof(Decimal));
            DataRow dr;
            Boolean ban = true;
            for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
            {
                if (!dt.Tables[0].Rows[i]["tipo"].ToString().Equals("99") && dt.Tables[0].Rows[i]["tipo"].ToString().Length > 0)
                {
                    if (ban)
                    {
                        dtp.Rows.Add("Balance general");
                        dr = dtp.NewRow();
                        dr["Cuenta"] = "Codigo";
                        dr["Descripcion"] = "Descripcion";
                        dtp.Rows.Add(dr);
                        ban = false;
                    }
                    dr = dtp.NewRow();
                    dr["Cuenta"] = dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString();
                    dr["Descripcion"] = dt.Tables[0].Rows[i]["DESCRIPCION"].ToString();
                    if (dt.Tables[0].Rows[i]["NIVEL"].ToString().Trim().Length > 0)
                    {
                        int pp = Convert.ToInt32(dt.Tables[0].Rows[i]["NIVEL"].ToString());
                        dr["Nivel" + pp] = dt.Tables[0].Rows[i]["TOTAL"].ToString();
                    }
                    if (i == dt.Tables[0].Rows.Count - 1)
                        break;
                    dtp.Rows.Add(dr);

                    if (Convert.ToInt32(dt.Tables[0].Rows[i]["tipo"].ToString()) != Convert.ToInt32(dt.Tables[0].Rows[i + 1]["tipo"].ToString()))
                    {
                        for (int j = dt.Tables[0].Rows.Count - 1; j >= 0; j--)
                        {
                            if (dt.Tables[0].Rows[j]["tipo"].ToString().Equals("99"))
                            {
                                int largo = dt.Tables[0].Rows[i]["tipo"].ToString().Length;
                                if (dt.Tables[0].Rows[j]["CODIGO_CUENTA"].ToString().Substring(dt.Tables[0].Rows[j]["CODIGO_CUENTA"].ToString().Length - largo, largo).
                                    Equals(dt.Tables[0].Rows[i]["tipo"].ToString()))
                                {
                                    dr = dtp.NewRow();
                                    dr["Cuenta"] = " ";
                                    dr["Descripcion"] = dt.Tables[0].Rows[j]["DESCRIPCION"].ToString();
                                    dr["Nivel1"] = dt.Tables[0].Rows[j]["TOTAL"].ToString();
                                    dtp.Rows.Add(dr);
                                    dr = dtp.NewRow();
                                    dr["Cuenta"] = "";
                                    dtp.Rows.Add(dr);
                                    ban = true;
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            dr = dtp.NewRow();
            dr["Cuenta"] = "  ";
            dr["Descripcion"] = dt.Tables[0].Rows[dt.Tables[0].Rows.Count - 1]["DESCRIPCION"].ToString();
            dr["Nivel1"] = dt.Tables[0].Rows[dt.Tables[0].Rows.Count - 1]["TOTAL"].ToString();
            dtp.Rows.Add(dr);

            dr = dtp.NewRow();
            dr["Cuenta"] = "  ";
            dr["Descripcion"] = "TOTAL GENERAL";

            decimal activo = Convert.ToDecimal(dt.Tables[0].Rows[dt.Tables[0].Rows.Count - 4]["TOTAL"].ToString());
            decimal pasivo = Convert.ToDecimal(dt.Tables[0].Rows[dt.Tables[0].Rows.Count - 3]["TOTAL"].ToString());
            decimal patrimonio = Convert.ToDecimal(dt.Tables[0].Rows[dt.Tables[0].Rows.Count - 2]["TOTAL"].ToString());
            decimal res_operativo = Convert.ToDecimal(dt.Tables[0].Rows[dt.Tables[0].Rows.Count - 1]["TOTAL"].ToString());

            if (res_operativo > 0)
            {
                dr["Nivel1"] = (pasivo + patrimonio - Math.Abs(res_operativo)).ToString("###,###.00");

            }
            else
            {
                dr["Nivel1"] = (pasivo + patrimonio + Math.Abs(res_operativo)).ToString("###,###.00");

            }

            dtp.Rows.Add(dr);

            var workbook = new XLWorkbook();
            var currentRow = 1;
            var worksheet = workbook.Worksheets.Add("Balance General");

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
                        if (j == 0)
                        {
                            if (j == 0)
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

            var file = Server.MapPath("~/xls/balancegeneral" + ((objUsario)Session["usuarios"]).SCodigoUser + ".xlsx");
            workbook.SaveAs(file);
            Response.Redirect("~/printxls.aspx?archivo=" + file);
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : EXCEL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : EXCEL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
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







    