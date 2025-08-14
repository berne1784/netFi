using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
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
    const string CODIGO_OPCION = "R_CFRMBALCOM";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");


        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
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

    private void NuevoTotales()
    {
        lblSalAntDeudor.Text = "0.00";
        lblSalAntAcredor.Text = "0.00";
        lblMovPerDebitos.Text = "0.00";
        lblMovPerCreditos.Text = "0.00";
        lblSaldosDeudor.Text = "0.00";
        lblSaldosAcredor.Text = "0.00";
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
        string sCodigoSuc = "";
        if (chkConsolidado.Checked)
            sCodigoSuc = "";
        else
            sCodigoSuc = ((objUsario)Session["usuarios"]).SCodSuc;
        try
        {
            DataSet dt = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosBalaceComprobacion(txtCtaInicial.Text, txtCtaFinal.Text, sFechaI.ToString(clsVariables.SFormatoFecha),
                                                                                            sFecha.ToString(clsVariables.SFormatoFecha), sNiv, ((objUsario)Session["usuarios"]).SCodigoPer,
                                                                                            ((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                            ((objUsario)Session["usuarios"]).SNombreMaquina, chkSoloMov.Checked ? "M" : "G", chkSaldoCeros.Checked ? "S" : "N",
                                                                                            out sError);

            grdBalance.DataSource = dt.Tables[0];
            grdBalance.DataBind();

            lblSalAntDeudor.Text = dt.Tables[1].Rows[0]["TOTAL_SID"].ToString();
            lblSalAntAcredor.Text = dt.Tables[1].Rows[0]["TOTAL_SIA"].ToString();
            lblMovPerDebitos.Text = dt.Tables[1].Rows[0]["TOTAL_MOV_DEBITOS"].ToString();
            lblMovPerCreditos.Text = dt.Tables[1].Rows[0]["TOTAL_CREDITOS"].ToString();
            lblSaldosDeudor.Text = dt.Tables[1].Rows[0]["TOTAL_SALDO_DEUDOR"].ToString();
            lblSaldosAcredor.Text = dt.Tables[1].Rows[0]["TOTAL_SALDO_ACREEDOR"].ToString();

            pnlVer.Visible = true;
            pnlImprimir.Visible = false;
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VER EN PANTALLA", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    r2d2 r = new r2d2();

    protected void cmdPDF_Click(object sender, EventArgs e)
    {
        try
        {
            txtFecha_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFecha.Text);
            txtFechaI_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaI.Text);
            DateTime sFecha = txtFecha_CalendarExtender.SelectedDate.Value;
            DateTime sFechaI = txtFechaI_CalendarExtender.SelectedDate.Value;
            string sNiv = lstNiveles.SelectedValue.ToString();
            string sCodigoSuc = "";
            if (chkConsolidado.Checked)
                sCodigoSuc = "";
            else
                sCodigoSuc = ((objUsario)Session["usuarios"]).SCodSuc;
            /*
            string sMes = sFecha.Month.ToString().Length == 1 ? "0" + sFecha.Month.ToString() : sFecha.Month.ToString();
            IframeImprimir.Attributes["src"] = "printpdf.aspx?pagina=printpdfbalancecomprobacion.aspx&hoja=H&parametros={ctaincial=" + txtCtaInicial.Text + "^ctafinal=" + txtCtaFinal.Text +
                                                                                                            "^fechainicial=" + sFechaI.ToString(clsVariables.SFormatoFecha) + "^fechafinal=" + sFecha.ToString(clsVariables.SFormatoFecha) +
                                                                                                            "^nivel=" + sNiv + "^sucursal=" + sCodigoSuc + "^maquina=" + ((objUsario)Session["usuarios"]).SNombreMaquina +
                                                                                                            "^solomovimientos=" + (chkSoloMov.Checked ? "M" : "G") + "^saldoceros=" + (chkSaldoCeros.Checked ? "S" : "N") + "}";
            pnlVer.Visible = false;
            pnlImprimir.Visible = true;
            */

            try
            {
                clsTexto t = new clsTexto();
                string sIP = Request.UserHostAddress;
                string fic = r.pathTemp + @"temp\EstadoCuenta" + sIP + ".pdf";

                DataSet dt = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosBalaceComprobacion(txtCtaInicial.Text, txtCtaFinal.Text, sFechaI.ToString(clsVariables.SFormatoFecha),
                                                                                            sFecha.ToString(clsVariables.SFormatoFecha), sNiv, ((objUsario)Session["usuarios"]).SCodigoPer,
                                                                                            ((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                            ((objUsario)Session["usuarios"]).SNombreMaquina, chkSoloMov.Checked ? "M" : "G", chkSaldoCeros.Checked ? "S" : "N",
                                                                                            out sError);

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
                Doc.AddAuthor("Alexander Peñafiel");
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

                PdfPCell celd1 = new PdfPCell(new Phrase("Administración General", letravalorTot));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_CENTER;
                celd1.Colspan = 4;
                tTitulos.AddCell(celd1);

                PdfPCell celd2 = new PdfPCell(new Phrase("BALANCE DE COMPROBACION"
                + Convert.ToDateTime(txtFechaI.Text).ToString("dd/MM/yyyy") + "  AL  " + Convert.ToDateTime(txtFecha.Text).ToString("dd/MM/yyyy") + "\n", letravalorTot));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                tTitulos.AddCell(celd2);

                Doc.Add(tTitulos);

                string sCuentaCodigo = "";
                int aux = 0;
                Decimal sDebito = 0, sCredito = 0;

                // Cabecera del detalle
                try
                {
                    PdfPTable tCabCal = new PdfPTable(8);
                    tCabCal.WidthPercentage = 100;
                    tCabCal.TotalWidth = page.Width - 100;
                    tCabCal.HorizontalAlignment = 0;
                    float[] widths = new float[] { .1f, .2f, .1f, .1f, .1f, .1f, .1f, .1f };
                    tCabCal.SetWidths(widths);
                    tCabCal.SpacingBefore = 3;

                    PdfPCell celda1 = new PdfPCell(new Phrase("Codigo", letraDetalle));
                    celda1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celda1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCabCal.AddCell(celda1);

                    PdfPCell celda = new PdfPCell(new Phrase("Descripción", letraDetalle));
                    celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celda.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCabCal.AddCell(celda);

                    PdfPCell celdb = new PdfPCell(new Phrase("Sal Ant D", letraDetalle));
                    celdb.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCabCal.AddCell(celdb);

                    PdfPCell celdc = new PdfPCell(new Phrase("Sal Ant A", letraDetalle));
                    celdc.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdc.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabCal.AddCell(celdc);

                    PdfPCell celdd = new PdfPCell(new Phrase("Débitos", letraDetalle));
                    celdd.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdd.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabCal.AddCell(celdd);

                    PdfPCell celde = new PdfPCell(new Phrase("Créditos", letraDetalle));
                    celde.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celde.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabCal.AddCell(celde);

                    PdfPCell celdf = new PdfPCell(new Phrase("Sal D", letraDetalle));
                    celdf.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdf.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabCal.AddCell(celdf);

                    PdfPCell celdg = new PdfPCell(new Phrase("Sal A", letraDetalle));
                    celdg.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdg.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabCal.AddCell(celdg);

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
                    PdfPTable tDetCal = new PdfPTable(8);
                    tDetCal.WidthPercentage = 100;
                    tDetCal.TotalWidth = page.Width - 100;
                    tDetCal.HorizontalAlignment = 0;
                    float[] widthsDet = new float[] { .1f, .2f, .1f, .1f, .1f, .1f, .1f, .1f };
                    tDetCal.SetWidths(widthsDet);

                    for (int i = aux; i < dt.Tables[0].Rows.Count; i++)
                    {
                        PdfPCell celda1 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["cue_codigo"].ToString(), letravalorPat));
                        celda1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celda1.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDetCal.AddCell(celda1);

                        PdfPCell celda = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["cue_descripcion"].ToString(), letravalorPat));
                        celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celda.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDetCal.AddCell(celda);

                        PdfPCell celdb = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["sid"].ToString(), letravalorPat));
                        celdb.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDetCal.AddCell(celdb);

                        PdfPCell celdc = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["sia"].ToString(), letravalorPat));
                        celdc.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdc.HorizontalAlignment = Element.ALIGN_CENTER;
                        tDetCal.AddCell(celdc);

                        PdfPCell celdd = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["mov_debitos"].ToString(), letravalorPat));
                        celdd.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdd.HorizontalAlignment = Element.ALIGN_CENTER;
                        tDetCal.AddCell(celdd);

                        PdfPCell celde = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["mov_creditos"].ToString(), letravalorPat));
                        celde.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celde.HorizontalAlignment = Element.ALIGN_CENTER;
                        tDetCal.AddCell(celde);

                        PdfPCell celdf = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["saldo_deudor"].ToString(), letravalorPat));
                        celdf.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdf.HorizontalAlignment = Element.ALIGN_CENTER;
                        tDetCal.AddCell(celdf);

                        PdfPCell celdg = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["saldo_acreedor"].ToString(), letravalorPat));
                        celdg.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdg.HorizontalAlignment = Element.ALIGN_CENTER;
                        tDetCal.AddCell(celdg);
                    }

                    Doc.Add(tDetCal);

                }
                catch (Exception ex)
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

                if (dt.Tables[1].Rows.Count > 0)
                {
                    // Cabecera de totales
                    try
                    {
                        PdfPTable tCabCal = new PdfPTable(7);
                        tCabCal.WidthPercentage = 100;
                        tCabCal.TotalWidth = page.Width - 100;
                        tCabCal.HorizontalAlignment = 0;
                        float[] widths = new float[] { .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                        tCabCal.SetWidths(widths);
                        tCabCal.SpacingBefore = 3;

                        PdfPCell celda1 = new PdfPCell(new Phrase("", letraDetalle));
                        celda1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celda1.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCabCal.AddCell(celda1);

                        PdfPCell celda = new PdfPCell(new Phrase("Saldos Anteriores Deudor", letraDetalle));
                        celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celda.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCabCal.AddCell(celda);

                        PdfPCell celdb = new PdfPCell(new Phrase("Saldos Anteriores Acreedor", letraDetalle));
                        celdb.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCabCal.AddCell(celdb);

                        PdfPCell celdc = new PdfPCell(new Phrase("Mov. Per. Debitos", letraDetalle));
                        celdc.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdc.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabCal.AddCell(celdc);

                        PdfPCell celdd = new PdfPCell(new Phrase("Mov. Per. Creditos", letraDetalle));
                        celdd.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdd.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabCal.AddCell(celdd);

                        PdfPCell celde = new PdfPCell(new Phrase("Saldos Deudor", letraDetalle));
                        celde.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celde.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabCal.AddCell(celde);

                        PdfPCell celdf = new PdfPCell(new Phrase("Saldos Acreedor", letraDetalle));
                        celdf.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdf.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabCal.AddCell(celdf);


                        Doc.Add(tCabCal);
                    }
                    catch (Exception ex)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ETIQUETA TOTALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ETIQUETA TOTALES");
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
                        PdfPTable tDetCal = new PdfPTable(7);
                        tDetCal.WidthPercentage = 100;
                        tDetCal.TotalWidth = page.Width - 100;
                        tDetCal.HorizontalAlignment = 0;
                        float[] widthsDet = new float[] { .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                        tDetCal.SetWidths(widthsDet);

                        for (int i = aux; i < dt.Tables[1].Rows.Count; i++)
                        {
                            PdfPCell celdeT1 = new PdfPCell(new Phrase("TOTALES", letraDetalle));
                            celdeT1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celdeT1.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tDetCal.AddCell(celdeT1);

                            PdfPCell celdeT2 = new PdfPCell(new Phrase(dt.Tables[1].Rows[i]["total_sid"].ToString(), letraDetalle));
                            celdeT2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celdeT2.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tDetCal.AddCell(celdeT2);

                            PdfPCell celdeT3 = new PdfPCell(new Phrase(dt.Tables[1].Rows[i]["total_sia"].ToString(), letraDetalle));
                            celdeT3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celdeT3.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tDetCal.AddCell(celdeT3);

                            PdfPCell celdeT4 = new PdfPCell(new Phrase(dt.Tables[1].Rows[i]["total_mov_debitos"].ToString(), letraDetalle));
                            celdeT4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celdeT4.HorizontalAlignment = Element.ALIGN_CENTER;
                            tDetCal.AddCell(celdeT4);

                            PdfPCell celdeT5 = new PdfPCell(new Phrase(dt.Tables[1].Rows[i]["total_creditos"].ToString(), letraDetalle));
                            celdeT5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celdeT5.HorizontalAlignment = Element.ALIGN_CENTER;
                            tDetCal.AddCell(celdeT5);

                            PdfPCell celdeT6 = new PdfPCell(new Phrase(dt.Tables[1].Rows[i]["total_saldo_deudor"].ToString(), letraDetalle));
                            celdeT6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celdeT6.HorizontalAlignment = Element.ALIGN_CENTER;
                            tDetCal.AddCell(celdeT6);

                            PdfPCell celdeT7 = new PdfPCell(new Phrase(dt.Tables[1].Rows[i]["total_saldo_acreedor"].ToString(), letraDetalle));
                            celdeT7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celdeT7.HorizontalAlignment = Element.ALIGN_CENTER;
                            tDetCal.AddCell(celdeT7);
                        }

                        Doc.Add(tDetCal);

                    }
                    catch (Exception ex)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR PDF", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR PDF");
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
        string sCodigoSuc = "";
        if (chkConsolidado.Checked)
            sCodigoSuc = "";
        else
            sCodigoSuc = ((objUsario)Session["usuarios"]).SCodSuc;
        try
        {             
            DataSet dt = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosBalaceComprobacion(txtCtaInicial.Text, txtCtaFinal.Text, sFechaI.ToString(clsVariables.SFormatoFecha),
                                                                                            sFecha.ToString(clsVariables.SFormatoFecha), sNiv, ((objUsario)Session["usuarios"]).SCodigoPer,
                                                                                            ((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                            ((objUsario)Session["usuarios"]).SNombreMaquina, chkSoloMov.Checked ? "M" : "G", chkSaldoCeros.Checked ? "S" : "N",
                                                                                            out sError);

            dt.Tables[0].Columns.RemoveAt(0);
            dt.Tables[0].Columns.RemoveAt(0);
            dt.Tables[0].Columns.RemoveAt(0);
            dt.Tables[0].Columns.RemoveAt(0);
            dt.Tables[0].Columns.RemoveAt(2);
            dt.Tables[0].Columns.RemoveAt(2);
            dt.Tables[0].Columns.RemoveAt(2);
            WorkBook m_book = new WorkBook();
            m_book.ImportDataTable(dt.Tables[0], true, 0, 0, -1, -1);
            m_book.setFormula(dt.Tables[0].Rows.Count + 1, 2, "SUM(C2:C" + (dt.Tables[0].Rows.Count + 1) + ")");
            m_book.setFormula(dt.Tables[0].Rows.Count + 1, 3, "SUM(D2:D" + (dt.Tables[0].Rows.Count + 1) + ")");
            m_book.setFormula(dt.Tables[0].Rows.Count + 1, 4, "SUM(E2:E" + (dt.Tables[0].Rows.Count + 1) + ")");
            m_book.setFormula(dt.Tables[0].Rows.Count + 1, 5, "SUM(F2:F" + (dt.Tables[0].Rows.Count + 1) + ")");


            String file = Server.MapPath("~/xls/balancecomprobacion" + ((objUsario)Session["usuarios"]).SCodigoUser + ".xls");
            m_book.write(file);

            Response.Redirect("~/printxls.aspx?archivo=" + file);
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO EXCEL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO EXCEL");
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