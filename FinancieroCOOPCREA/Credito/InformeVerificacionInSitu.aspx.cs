using CapaDatosObjetos;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatos;
using CapaDeDatosCredito;
using CapaDeDatosDocumentologia;
using CapaDeValidacion;
using System.Web.UI.WebControls.WebParts;

public partial class Credito_InformeVerificacionInSitu : System.Web.UI.Page
{
    r2d2 r = new r2d2();
    string sCodigoOpcion = "D1_F_CRE_SOL";
    string sSubCodigo = "SOLICITUD_CREDITO";
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "INFO_IN_SITU";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            TabContainer2.ActiveTabIndex = 0;
        }

        if (!IsPostBack && Request.QueryString["sNumeroCredito"] != null)
        {
            txtNumeroCredito.Text = Request.QueryString["sNumeroCredito"];
            txtNumeroCredito_TextChanged(null, null);
        }
    }

    private void InformacionGarantes(out string sMensajeError, out string sEtqueta)
    {
        sEtqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dsGar = (new clsInformacionInSitu((objGeneral)Session["servidor"])).InformacionGarantes(((objUsario)Session["usuarios"]).SCodigoEmp, txtNumeroCredito.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdGarantesInfo.DataSource = dsGar.Tables[0];
                    grdGarantesInfo.DataBind();
                }
                else
                {
                    sEtqueta = "MENSAJE_BD : DATOS GARANTE";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtqueta = "ERROR : DATOS GARANTE";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtqueta = "Exception : INFORMACIÓN GARANTES";
            sMensajeError = "" + ex;
        }
    }

    private void InfoAdicionalGarante(string sCodigoSocioGarante, string sCedulaGarante, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sTotalActivos, sTotalPasivos, sPatrimonio, sTotalIngresos, sTotalEgresos, sTotalImgMenosGastos;
        try
        {
            DataSet dsGar = (new clsInformacionInSitu((objGeneral)Session["servidor"])).InformacionGarantes(((objUsario)Session["usuarios"]).SCodigoEmp, txtNumeroCredito.Text, out sPV_Error, out sError);

            DataSet ds = (new clsInformacionInSitu((objGeneral)Session["servidor"])).InformacionAdicionalGarantes(((objUsario)Session["usuarios"]).SCodigoEmp, lblCodigoSocio.Text, sCodigoSocioGarante, sCedulaGarante,
                                                                                     out sTotalActivos, out sTotalPasivos, out sPatrimonio, out sTotalIngresos, out sTotalEgresos, out sTotalImgMenosGastos,
                                                                                     out sPV_Error, out sError);
            if (sError.Length == 0)
            {

                // Se comprueba si existe garante adicional

                string estadoCiv = dsGar.Tables[0].Rows[0]["ESTADO_CIVIL_GARANTE"].ToString();

                if (dsGar.Tables[0].Rows[0]["FIRMA_CONY_GARANTE"].ToString() == "S" && (estadoCiv == "2" || estadoCiv == "3" || estadoCiv == "4"))
                {
                    //Se consulta la informacion adicional del garante adicional
                    DataSet dtDatosAdic = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select codigo_socio from v_datos_socios where mcli_numero_id = '" + dsGar.Tables[0].Rows[0]["CEDULA_CONY_GARANTE"].ToString() + "'", out sError));

                    string codGarAdic = dtDatosAdic.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();

                    string totalActivos, totalPasivos, totalPatrimonio, totalIngresos, totalEgresos;

                    DataSet dsGarAdic = (new clsInformacion((objGeneral)Session["servidor"])).p_FlujoInfoFin(((objUsario)Session["usuarios"]).SCodigoEmp, codGarAdic, out totalActivos, out totalPasivos,
                                                            out totalPatrimonio, out totalIngresos, out totalEgresos, out sError);

                    // Se combina la informacion con el garante adicional para presentarla como una sola

                    sTotalActivos = (Convert.ToDecimal(sTotalActivos) + Convert.ToDecimal(totalActivos)).ToString();
                    sTotalPasivos = (Convert.ToDecimal(sTotalPasivos) + Convert.ToDecimal(totalPasivos)).ToString();
                    sPatrimonio = (Convert.ToDecimal(sPatrimonio) + Convert.ToDecimal(totalPatrimonio)).ToString();
                    sTotalIngresos = (Convert.ToDecimal(sTotalIngresos) + Convert.ToDecimal(totalIngresos)).ToString();
                    sTotalEgresos = (Convert.ToDecimal(sTotalEgresos) + Convert.ToDecimal(totalEgresos)).ToString();

                    ds.Tables[0].Merge(dsGarAdic.Tables[0]);
                    ds.Tables[1].Merge(dsGarAdic.Tables[1]);
                    ds.Tables[2].Merge(dsGarAdic.Tables[2]);
                    ds.Tables[3].Merge(dsGarAdic.Tables[3]);
                }

                if (sPV_Error.Length == 0)
                {
                    //************DATOS DIRECCION DEL GARANTE**************
                    lblNomProvinGarante.Text = ds.Tables[4].Rows[0]["provincia"].ToString();
                    lblNomCantGarante.Text = ds.Tables[4].Rows[0]["canton"].ToString();
                    lblNumeroCalleGarante.Text = ds.Tables[4].Rows[0]["gara_numerocasa"].ToString();
                    lblNomCallePrinGarante.Text = ds.Tables[4].Rows[0]["gara_calle_prin"].ToString();
                    lblNomCalleSecuGarante.Text = ds.Tables[4].Rows[0]["gara_calle_secu"].ToString();
                    lblNomTipoViviendaGarante.Text = ds.Tables[4].Rows[0]["residencia"].ToString();
                    lblObsRefDomiGarante.Text = ds.Tables[4].Rows[0]["gara_sector"].ToString();


                    //*************DATOS ACTIVOS DEL GARANTE****************
                    grdActivosGar.DataSource = ds.Tables[0];
                    grdActivosGar.DataBind();

                    //*************DATOS PASIVOS DEL GARANTE****************
                    grdPasivoGar.DataSource = ds.Tables[1];
                    grdPasivoGar.DataBind();

                    //*************DATOS INGRESOS DEL GARANTE****************
                    grdIngresosGar.DataSource = ds.Tables[2];
                    grdIngresosGar.DataBind();

                    //*************DATOS EGRESOS DEL GARANTE****************
                    grdEgresosGar.DataSource = ds.Tables[3];
                    grdEgresosGar.DataBind();


                    //*************TOTALES GARANTES***************
                    lblTotalActivosGar.Text = Convert.ToDecimal(sTotalActivos).ToString("###,##0.00");
                    lblTotalPasivoGar.Text = Convert.ToDecimal(sTotalPasivos).ToString("###,##0.00");
                    lblTotalPatrimonioGar.Text = Convert.ToDecimal(sPatrimonio).ToString("###,##0.00");
                    lblTotalIngresosGar.Text = Convert.ToDecimal(sTotalIngresos).ToString("###,##0.00");
                    lblTotalEgresosGar.Text = Convert.ToDecimal(sTotalEgresos).ToString("###,##0.00");
                    lblTotalIngresoMenosEgresosGar.Text = Convert.ToDecimal(sTotalImgMenosGastos).ToString("###,##0.00");
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : INFORMACIÓN ADICIONAL GARANTE";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : INFORMACIÓN ADICIONAL GARANTE";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : INFORMACIÓN ADICIONAL GARANTE";
            sMensajeError = "" + ex;
        }
    }

    private void GuardarImagenes(string sNumeroCredito, string sCodigoSocio, string sCodigoSocioGarante,
                                 string sSocioGarante, string sMotivoOtorgaCredito, string sAccion, DataTable dt,
                                 out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if ((new clsInformacionInSitu((objGeneral)Session["servidor"])).GrabarImagenesInsitu(sNumeroCredito, sCodigoSocio,
                                                                            sCodigoSocioGarante, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                            ((objUsario)Session["usuarios"]).SCodigoUser, sSocioGarante, sMotivoOtorgaCredito, sAccion, dt, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR IMAGENES";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR IMAGENES";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : GUARDAR IMAGENES";
            sMensajeError = "" + ex;
        }
    }

    private void FiltroDocumentos(string sCodigoSocio, string sNumeroOperacion, string sCodigoOpcion, string sCodigoSubOpcion, string sCodigoGrupo, string sDocuCarga, out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsDocumentologia((objGeneral)Session["servidor"])).FiltroGrupos(sCodigoSocio, sNumeroOperacion, sCodigoOpcion, sCodigoSubOpcion, sCodigoGrupo, sDocuCarga, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdDocumentos.DataSource = ds.Tables[0];
                    grdDocumentos.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : FILTRO DUCUMENTOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : FILTRO DUCUMENTOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : FILTRO DUCUMENTOS";
            sMensajeError = "" + ex;
        }
    }

    private void ImprimirInfoPDF()
    {
        try
        {
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\InfoVerificacion_" + sIP + "_" + ((objUsario)Session["usuarios"]).SCodigoUser + ".pdf";


            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string pdfpath = Server.MapPath("PDFs");

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

            Doc.SetMargins(45, 40, 30, 18);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));

            Doc.Open();


            //*********************TITULO******************
            try
            {
                Font LetTitulo = FontFactory.GetFont(FontFactory.TIMES, 15, Font.BOLDITALIC, BaseColor.BLACK);
                Font LetTitulopeq = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLDITALIC, BaseColor.BLACK);

                PdfPTable tTitCuadro = new PdfPTable(2);
                tTitCuadro.WidthPercentage = 100;
                tTitCuadro.HorizontalAlignment = 0;
                float[] widthsTitCuadro = new float[] { .2f, .5f };
                tTitCuadro.SetWidths(widthsTitCuadro);

                PdfPTable tTit1 = new PdfPTable(2);
                tTit1.WidthPercentage = 100;
                tTit1.TotalWidth = page.Width - 90;
                tTit1.HorizontalAlignment = 0;
                float[] widthsTit1 = new float[] { .2f, .2f };
                tTit1.SetWidths(widthsTit1);


                PdfPCell celdT1 = new PdfPCell(new Phrase("INFORME DE VERIFICACIÓN IN SITU \nY LISTADO DE CHEQUEO", LetTitulo));
                celdT1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdT1.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdT1.UseVariableBorders = true;
                celdT1.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                celdT1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                celdT1.Colspan = 2;
                tTit1.AddCell(celdT1);

                PdfPCell celdT2 = new PdfPCell(new Phrase("FO-NE-009  V:01\n", LetTitulopeq));
                celdT2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdT2.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdT2.UseVariableBorders = true;
                celdT2.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                celdT2.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                celdT2.Colspan = 2;
                tTit1.AddCell(celdT2);

                PdfPCell celda1 = new PdfPCell((tTit1));
                celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celda1.HorizontalAlignment = Element.ALIGN_RIGHT;
                celda1.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                //tTitCuadro.AddCell(celda1);

                iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\CreaLogo.png");
                imagen.BorderWidth = 0;
                imagen.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                imagen.UseVariableBorders = true;
                imagen.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                float percentage = 0.0f;
                percentage = 100 / imagen.Width;
                imagen.ScalePercent(percentage * 100);
                //imagen.ScaleAbsolute(150, 70);
                imagen.ScaleAbsolute(90, 50);

                PdfPCell celdaImg = new PdfPCell((imagen));
                celdaImg.HorizontalAlignment = Element.ALIGN_LEFT;
                celdaImg.UseVariableBorders = true;
                celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                celdaImg.PaddingTop = 1f;
                celdaImg.PaddingBottom = 1f;
                //celdaImg.PaddingLeft = 1f;
                celdaImg.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                tTitCuadro.AddCell(celdaImg);

                tTitCuadro.AddCell(celda1);

                Doc.Add(tTitCuadro);
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TITULO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TITULO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //************************FIN TITULO***************


            //**********************NOTA INCIO***************************
            try
            {
                Font TipoLetra = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL, BaseColor.BLACK);

                PdfPTable tNotaIni = new PdfPTable(1);
                tNotaIni.WidthPercentage = 100;
                tNotaIni.TotalWidth = page.Width - 90;
                tNotaIni.HorizontalAlignment = 0;
                float[] widthsNotaIni = new float[] { .1f, };
                tNotaIni.SetWidths(widthsNotaIni);

                PdfPCell celd1 = new PdfPCell(new Phrase("Por medio del presente informe, pongo en consideración información encontrada durante la visita " +
                                                         "y observación de la vivienda y/o negocio del socio solicitante para el análisis del crédito", TipoLetra));
                celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd1.UseVariableBorders = true;
                celd1.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                celd1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                tNotaIni.AddCell(celd1);

                Doc.Add(tNotaIni);
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : NOTA INICIAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : NOTA INICIAL");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //**********************FIN NOTA INCIO***************************


            //*********************INFORMACIÓN BÁSICA********************
            try
            {
                Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                Font TipoLetraBold = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);

                PdfPTable tInfoBasica = new PdfPTable(6);
                tInfoBasica.WidthPercentage = 100;
                tInfoBasica.TotalWidth = page.Width - 90;
                tInfoBasica.HorizontalAlignment = 0;
                float[] widthsInfoBasica = new float[] { .1f, .1f, .1f, .1f, .1f, .1f };
                tInfoBasica.SetWidths(widthsInfoBasica);

                PdfPCell celd1 = new PdfPCell(new Phrase("INFORMACIÓN BÁSICA", TipoLetraTitulo));
                celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd1.BackgroundColor = new BaseColor(36, 113, 163);
                celd1.HorizontalAlignment = Element.ALIGN_CENTER;
                celd1.Colspan = 6;
                tInfoBasica.AddCell(celd1);

                //----------------------------------

                PdfPCell celd2 = new PdfPCell(new Phrase("USUARIO: ", TipoLetraSubTitulo));
                celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd2.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase(lblNombreUsuario.Text, TipoLetraBold));
                celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd3.HorizontalAlignment = Element.ALIGN_CENTER;
                celd3.Colspan = 3;
                tInfoBasica.AddCell(celd3);

                PdfPCell celdNC1 = new PdfPCell(new Phrase("Nro. CRÉDITO: ", TipoLetraSubTitulo));
                celdNC1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdNC1.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celdNC1);

                PdfPCell celdNC2 = new PdfPCell(new Phrase(txtNumeroCredito.Text, TipoLetraBold));
                celdNC2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdNC2.HorizontalAlignment = Element.ALIGN_CENTER;
                tInfoBasica.AddCell(celdNC2);

                //--------------------------------

                PdfPCell celd4 = new PdfPCell(new Phrase("FECHA: ", TipoLetraSubTitulo));
                celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd4.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd4);

                PdfPCell celd5 = new PdfPCell(new Phrase(lblFechaCredito.Text, TipoLetraBold));
                celd5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd5.HorizontalAlignment = Element.ALIGN_CENTER;
                tInfoBasica.AddCell(celd5);

                PdfPCell celd6 = new PdfPCell(new Phrase("HORA: ", TipoLetraSubTitulo));
                celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd6.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd6);

                PdfPCell celd7 = new PdfPCell(new Phrase(System.DateTime.Now.ToString("hh:mm:ss"), TipoLetraBold));
                celd7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd7.HorizontalAlignment = Element.ALIGN_CENTER;
                tInfoBasica.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase("AGENCIA: ", TipoLetraSubTitulo));
                celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd8.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd8);

                PdfPCell celd9 = new PdfPCell(new Phrase(lblAgencia.Text, TipoLetraBold));
                celd9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd9.HorizontalAlignment = Element.ALIGN_CENTER;
                tInfoBasica.AddCell(celd9);

                Doc.Add(tInfoBasica);
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACIÓN BÁSICA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACIÓN BÁSICA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //*********************FIN INFORMACIÓN BÁSICA********************


            //**********************CONDICIONES DEL CRÉDITO*************************
            try
            {
                Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                Font TipoLetraBold = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);

                PdfPTable tCondiCred = new PdfPTable(9);
                tCondiCred.WidthPercentage = 100;
                tCondiCred.TotalWidth = page.Width - 90;
                tCondiCred.HorizontalAlignment = 0;
                float[] widthsCondiCred = new float[] { .3f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                tCondiCred.SetWidths(widthsCondiCred);

                PdfPCell celd0 = new PdfPCell(new Phrase("CONDICIONES DEL CRÉDITO", TipoLetraTitulo));
                celd0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd0.BackgroundColor = new BaseColor(36, 113, 163);
                celd0.HorizontalAlignment = Element.ALIGN_CENTER;
                celd0.Colspan = 9;
                tCondiCred.AddCell(celd0);

                //--------------------------------

                PdfPCell celd1 = new PdfPCell(new Phrase("CAPITAL SOLICITADO: ", TipoLetraSubTitulo));
                celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd1.HorizontalAlignment = Element.ALIGN_RIGHT;
                tCondiCred.AddCell(celd1);

                PdfPCell celd2 = new PdfPCell(new Phrase(lblCapitalSolicitada.Text, TipoLetraBold));
                celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd2.HorizontalAlignment = Element.ALIGN_RIGHT;
                tCondiCred.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase("PLAZO: ", TipoLetraSubTitulo));
                celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                tCondiCred.AddCell(celd3);

                PdfPCell celd4 = new PdfPCell(new Phrase(lblPlazo.Text, TipoLetraBold));
                celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd4.HorizontalAlignment = Element.ALIGN_RIGHT;
                tCondiCred.AddCell(celd4);

                PdfPCell celd5 = new PdfPCell(new Phrase("TASA: ", TipoLetraSubTitulo));
                celd5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                tCondiCred.AddCell(celd5);

                PdfPCell celd6 = new PdfPCell(new Phrase(lblTasa.Text, TipoLetraBold));
                celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd6.HorizontalAlignment = Element.ALIGN_RIGHT;
                tCondiCred.AddCell(celd6);

                PdfPCell celd7 = new PdfPCell(new Phrase("CUOTA: ", TipoLetraSubTitulo));
                celd7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd7.HorizontalAlignment = Element.ALIGN_RIGHT;
                tCondiCred.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase(lblCuota.Text, TipoLetraBold));
                celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd8.HorizontalAlignment = Element.ALIGN_RIGHT;
                tCondiCred.AddCell(celd8);

                PdfPCell celd9 = new PdfPCell(new Phrase(lblTipoTabla.Text, TipoLetraBold));
                celd9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd9.HorizontalAlignment = Element.ALIGN_CENTER;
                tCondiCred.AddCell(celd9);

                //---------------------------------------------

                PdfPCell celd10 = new PdfPCell(new Phrase("CLASIFICACIÓN: ", TipoLetraSubTitulo));
                celd10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd10.HorizontalAlignment = Element.ALIGN_RIGHT;
                tCondiCred.AddCell(celd10);

                PdfPCell celd11 = new PdfPCell(new Phrase(lblClasificacion.Text, TipoLetraBold));
                celd11.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                celd11.Colspan = 5;
                tCondiCred.AddCell(celd11);

                PdfPCell celd12 = new PdfPCell(new Phrase(lblTipoFondos.Text, TipoLetraBold));
                celd12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd12.HorizontalAlignment = Element.ALIGN_CENTER;
                celd12.Colspan = 3;
                celd12.Rowspan = 2;
                tCondiCred.AddCell(celd12);

                //--------------------------------------------

                PdfPCell celd13 = new PdfPCell(new Phrase("TIPO DE GARANTÍA: ", TipoLetraSubTitulo));
                celd13.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd13.HorizontalAlignment = Element.ALIGN_RIGHT;
                tCondiCred.AddCell(celd13);

                string sDescripcionGar = "";
                for (int i = 0; i < grdGarantias.Rows.Count; i++)
                {
                    sDescripcionGar = sDescripcionGar + ((Label)grdGarantias.Rows[i].FindControl("lblDescripcionGRDTIPGAR")).Text + "\n";
                }

                PdfPCell celd14 = new PdfPCell(new Phrase(sDescripcionGar, TipoLetraBold));
                celd14.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                celd14.Colspan = 5;
                tCondiCred.AddCell(celd14);

                //----------------------------------------

                PdfPCell celd15 = new PdfPCell(new Phrase("DESTINO: ", TipoLetraSubTitulo));
                celd15.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd15.HorizontalAlignment = Element.ALIGN_RIGHT;
                //celd15.Rowspan = 1;
                tCondiCred.AddCell(celd15);

                PdfPCell celd16 = new PdfPCell(new Phrase(lblDestino1.Text, TipoLetraNormal));
                celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                celd16.Colspan = 2;
                tCondiCred.AddCell(celd16);

                PdfPCell celd17 = new PdfPCell(new Phrase("Observaciones del Destino: ", TipoLetraSubTitulo));
                celd17.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd17.HorizontalAlignment = Element.ALIGN_LEFT;
                celd17.Colspan = 2;
                tCondiCred.AddCell(celd17);

                PdfPCell celd18 = new PdfPCell(new Phrase(lblObsDestino.Text, TipoLetraNormal));
                celd18.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd18.HorizontalAlignment = Element.ALIGN_LEFT;
                celd18.Colspan = 4;
                tCondiCred.AddCell(celd18);

                //-------------------------------------------------

                PdfPCell celd19 = new PdfPCell(new Phrase("SECTOR ECONOMICO", TipoLetraSubTitulo));
                celd19.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd19.HorizontalAlignment = Element.ALIGN_RIGHT;
                tCondiCred.AddCell(celd19);

                PdfPCell celd20 = new PdfPCell(new Phrase(lblSectorEconomico.Text, TipoLetraNormal));
                celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                celd20.Colspan = 8;
                tCondiCred.AddCell(celd20);

                /*PdfPCell celd21 = new PdfPCell(new Phrase(lblValorDestino2.Text + "scac", TipoLetraNormal));
                celd21.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd21.HorizontalAlignment = Element.ALIGN_RIGHT;
                tCondiCred.AddCell(celd21);

                PdfPCell celd22 = new PdfPCell(new Phrase("we", TipoLetraNormal));
                celd22.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd22.HorizontalAlignment = Element.ALIGN_RIGHT;
                celd22.Colspan = 4;
                tCondiCred.AddCell(celd22);*/

                Doc.Add(tCondiCred);
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONDICIONES DEL CRÉDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONDICIONES DEL CRÉDITO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //*********************FIN CONDICIONES DEL CRÉDITO******************************


            //**************************INFORMACIÓN DEUDOR************************
            try
            {
                Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);

                Font TipoLetraFinanEcoTit = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);
                Font TipoLetraFinanEcoNormal = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL, BaseColor.BLACK);

                PdfPTable tInfoDeudor = new PdfPTable(7);
                tInfoDeudor.WidthPercentage = 100;
                tInfoDeudor.TotalWidth = page.Width - 90;
                tInfoDeudor.HorizontalAlignment = 0;
                float[] widthsInfoDeudor = new float[] { .2f, .1f, .1f, .1f, .1f, .1f, .1f };
                tInfoDeudor.SetWidths(widthsInfoDeudor);

                PdfPCell celd0 = new PdfPCell(new Phrase("INFORMACIÓN DEUDOR", TipoLetraTitulo));
                celd0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd0.BackgroundColor = new BaseColor(36, 113, 163);
                celd0.HorizontalAlignment = Element.ALIGN_CENTER;
                celd0.Colspan = 7;
                tInfoDeudor.AddCell(celd0);

                //----------------------------------------

                PdfPCell celd1 = new PdfPCell(new Phrase("DEUDOR: ", TipoLetraSubTitulo));
                celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd1.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoDeudor.AddCell(celd1);

                PdfPCell celd2 = new PdfPCell(new Phrase(lblNombreDeudor.Text, TipoLetraNormal));
                celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                celd2.Colspan = 6;
                tInfoDeudor.AddCell(celd2);

                //------------------------------------------

                PdfPCell celd3 = new PdfPCell(new Phrase("DIRECCIÓN DOMICILIO: ", TipoLetraSubTitulo));
                celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd3.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoDeudor.AddCell(celd3);

                PdfPCell celd4 = new PdfPCell(new Phrase("PROVINCIA: ", TipoLetraSubTitulo));
                celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd4.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoDeudor.AddCell(celd4);

                PdfPCell celd5 = new PdfPCell(new Phrase(lblNombreProvincia.Text, TipoLetraNormal));
                celd5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd5.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoDeudor.AddCell(celd5);

                PdfPCell celd6 = new PdfPCell(new Phrase("CANTÓN: ", TipoLetraSubTitulo));
                celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd6.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoDeudor.AddCell(celd6);

                PdfPCell celd7 = new PdfPCell(new Phrase(lblNombreCanton.Text, TipoLetraNormal));
                celd7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd7.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoDeudor.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase("CALLE Nro.: ", TipoLetraSubTitulo));
                celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd8.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoDeudor.AddCell(celd8);

                PdfPCell celd9 = new PdfPCell(new Phrase(lblNombreCalle.Text, TipoLetraNormal));
                celd9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd9.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoDeudor.AddCell(celd9);

                //------------------------------

                PdfPCell celd10 = new PdfPCell(new Phrase("CALLE PRINCIPAL: ", TipoLetraSubTitulo));
                celd10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd10.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoDeudor.AddCell(celd10);

                PdfPCell celd11 = new PdfPCell(new Phrase(lblNomCallePrincipal.Text, TipoLetraNormal));
                celd11.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                celd11.Colspan = 6;
                tInfoDeudor.AddCell(celd11);

                //------------------------------

                PdfPCell celd12 = new PdfPCell(new Phrase("CALLE SECUNDARIA: ", TipoLetraSubTitulo));
                celd12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd12.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoDeudor.AddCell(celd12);

                PdfPCell celd13 = new PdfPCell(new Phrase(lblNomCalleSecundaria.Text, TipoLetraNormal));
                celd13.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd13.HorizontalAlignment = Element.ALIGN_LEFT;
                celd13.Colspan = 6;
                tInfoDeudor.AddCell(celd13);

                //----------------------------------------

                PdfPCell celd14 = new PdfPCell(new Phrase("VIVIENDA: ", TipoLetraSubTitulo));
                celd14.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd14.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoDeudor.AddCell(celd14);

                PdfPCell celd15 = new PdfPCell(new Phrase(lblNomtipoVivienda.Text, TipoLetraNormal));
                celd15.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd15.Colspan = 2;
                celd15.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoDeudor.AddCell(celd15);

                PdfPCell celd16 = new PdfPCell(new Phrase("", TipoLetraNormal));
                celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd16.HorizontalAlignment = Element.ALIGN_RIGHT;
                celd16.Colspan = 3;
                tInfoDeudor.AddCell(celd16);

                PdfPCell celd17 = new PdfPCell(new Phrase("", TipoLetraNormal));
                celd17.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd17.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoDeudor.AddCell(celd17);

                //--------------------------------------------

                PdfPCell celd18 = new PdfPCell(new Phrase("OBSERVACIONES Y REFERENCIAS DEL DOMICILIO: ", TipoLetraSubTitulo));
                celd18.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd18.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoDeudor.AddCell(celd18);

                PdfPCell celd19 = new PdfPCell(new Phrase(lblRefObsDomicilio.Text, TipoLetraNormal));
                celd19.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd19.HorizontalAlignment = Element.ALIGN_LEFT;
                celd19.Colspan = 6;
                tInfoDeudor.AddCell(celd19);

                Doc.Add(tInfoDeudor);
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACIÓN DEUDOR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACIÓN DEUDOR");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //****************************FIN INFORMACIÓN DEUDOR************************


            //***************************SITUACION FINANCIERA ECONIMICA*************

            if (grdActivos.Rows.Count != 0 || grdPasivos.Rows.Count != 0 || grdIngresos.Rows.Count != 0 || grdEgresos.Rows.Count != 0)
            {
                try
                {
                    Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                    Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);

                    PdfPTable tInfoFinanDeudor = new PdfPTable(4);
                    tInfoFinanDeudor.WidthPercentage = 100;
                    tInfoFinanDeudor.TotalWidth = page.Width - 90;
                    tInfoFinanDeudor.HorizontalAlignment = 0;
                    float[] widthsInfoFinanDeudor = new float[] { .1f, .1f, .1f, .1f };
                    tInfoFinanDeudor.SetWidths(widthsInfoFinanDeudor);

                    PdfPTable tInfoActivos = new PdfPTable(2);
                    tInfoActivos.WidthPercentage = 100;
                    tInfoActivos.TotalWidth = page.Width - 90;
                    tInfoActivos.HorizontalAlignment = 0;
                    float[] widthsActivos = new float[] { .3f, .1f };
                    tInfoActivos.SetWidths(widthsActivos);

                    PdfPTable tInfoPasivos = new PdfPTable(2);
                    tInfoPasivos.WidthPercentage = 100;
                    tInfoPasivos.TotalWidth = page.Width - 90;
                    tInfoPasivos.HorizontalAlignment = 0;
                    float[] widthsPasivos = new float[] { .3f, .1f };
                    tInfoPasivos.SetWidths(widthsPasivos);

                    PdfPCell celd1 = new PdfPCell(new Phrase("SITUACIÓN FINANCIERA ECONOMICA", TipoLetraTitulo));
                    celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1.BackgroundColor = new BaseColor(36, 113, 163);
                    celd1.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd1.Colspan = 4;
                    tInfoFinanDeudor.AddCell(celd1);

                    //---------------------------------------ACTIVOS Y PASIVOS-------------------

                    PdfPCell celd2 = new PdfPCell(new Phrase("ACTIVOS", TipoLetraSubTitulo));
                    celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd2.Colspan = 2;
                    tInfoFinanDeudor.AddCell(celd2);

                    PdfPCell celd3 = new PdfPCell(new Phrase("PASIVOS", TipoLetraSubTitulo));
                    celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd3.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd3.Colspan = 2;
                    tInfoFinanDeudor.AddCell(celd3);

                    //-------------------------------------

                    //*****ACTIVOS
                    for (int i = 0; i < grdActivos.Rows.Count; i++)
                    {
                        PdfPCell celdA1 = new PdfPCell(new Phrase(((Label)grdActivos.Rows[i].FindControl("lblDescripcionGRDACTIVOS")).Text, TipoLetraNormal));
                        celdA1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdA1.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoActivos.AddCell(celdA1);

                        PdfPCell celdA2 = new PdfPCell(new Phrase("$  " + Convert.ToDecimal(((Label)grdActivos.Rows[i].FindControl("lblValorGRDACTIVOS")).Text).ToString("###,##0.00"), TipoLetraNormal));
                        celdA2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdA2.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoActivos.AddCell(celdA2);
                    }

                    PdfPCell celda4 = new PdfPCell((tInfoActivos));
                    celda4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celda4.HorizontalAlignment = Element.ALIGN_LEFT;
                    celda4.Colspan = 2;
                    celda4.PaddingRight = 10;
                    celda4.PaddingLeft = 10f;
                    celda4.PaddingTop = 10f;
                    tInfoFinanDeudor.AddCell(celda4);

                    //*****PASIVOS
                    for (int i = 0; i < grdPasivos.Rows.Count; i++)
                    {
                        PdfPCell celdP1 = new PdfPCell(new Phrase(((Label)grdPasivos.Rows[i].FindControl("lblDescripcionGRDPASIVOS")).Text, TipoLetraNormal));
                        celdP1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdP1.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoPasivos.AddCell(celdP1);

                        PdfPCell celdP2 = new PdfPCell(new Phrase("$  " + Convert.ToDecimal(((Label)grdPasivos.Rows[i].FindControl("lblValorGRDPASIVOS")).Text).ToString("###,##0.00"), TipoLetraNormal));
                        celdP2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdP2.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoPasivos.AddCell(celdP2);
                    }

                    PdfPCell celda5 = new PdfPCell((tInfoPasivos));
                    celda5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celda5.HorizontalAlignment = Element.ALIGN_LEFT;
                    celda5.Colspan = 2;
                    celda5.PaddingRight = 10;
                    celda5.PaddingLeft = 10f;
                    celda5.PaddingTop = 10f;
                    tInfoFinanDeudor.AddCell(celda5);

                    //-----------------------------------------------

                    PdfPCell celd6 = new PdfPCell(new Phrase("\n" + "TOTAL ACTIVOS", TipoLetraSubTitulo));
                    celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd6.UseVariableBorders = true;
                    celd6.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                    tInfoFinanDeudor.AddCell(celd6);

                    PdfPCell celd7 = new PdfPCell(new Phrase("\n" + lblTotalActivosDeudor.Text, TipoLetraSubTitulo));
                    celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd7.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd7.UseVariableBorders = true;
                    celd7.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tInfoFinanDeudor.AddCell(celd7);

                    PdfPCell celd8 = new PdfPCell(new Phrase("\n" + "TOTAL PASIVOS", TipoLetraSubTitulo));
                    celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd8.UseVariableBorders = true;
                    celd8.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                    tInfoFinanDeudor.AddCell(celd8);

                    PdfPCell celd9 = new PdfPCell(new Phrase("\n" + lblTotalPasivosDeudor.Text, TipoLetraSubTitulo));
                    celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd9.UseVariableBorders = true;
                    celd9.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tInfoFinanDeudor.AddCell(celd9);

                    //----------------------------------------

                    PdfPCell celd10 = new PdfPCell(new Phrase("\n" + "PATRIMONIO(Activos - Pasivos)", TipoLetraSubTitulo));
                    celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd10.UseVariableBorders = true;
                    celd10.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                    tInfoFinanDeudor.AddCell(celd10);

                    PdfPCell celd11 = new PdfPCell(new Phrase("\n" + "$ " + Convert.ToDecimal(lblPatrimonioDeudor.Text).ToString("###,##0.00"), TipoLetraSubTitulo));
                    celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd11.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd11.UseVariableBorders = true;
                    celd11.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tInfoFinanDeudor.AddCell(celd11);

                    PdfPCell celd12 = new PdfPCell(new Phrase("\n" + "", TipoLetraSubTitulo));//TOTAL PASIVO + PATRIMONIO
                    celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd12.UseVariableBorders = true;
                    celd12.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                    tInfoFinanDeudor.AddCell(celd12);

                    PdfPCell celd13 = new PdfPCell(new Phrase("\n" + "", TipoLetraSubTitulo));
                    celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd13.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd13.UseVariableBorders = true;
                    celd13.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tInfoFinanDeudor.AddCell(celd13);

                    //-------------------------------FIN ACTIVOS PASIVOS-------------------------------------


                    //-------------------------------INGRESOS ESGRESOS---------------------------------

                    PdfPTable tInfoIngresos = new PdfPTable(2);
                    tInfoIngresos.WidthPercentage = 100;
                    tInfoIngresos.TotalWidth = page.Width - 90;
                    tInfoIngresos.HorizontalAlignment = 0;
                    float[] widthsIngresos = new float[] { .3f, .1f };
                    tInfoIngresos.SetWidths(widthsIngresos);

                    PdfPTable tInfoEgresos = new PdfPTable(2);
                    tInfoEgresos.WidthPercentage = 100;
                    tInfoEgresos.TotalWidth = page.Width - 90;
                    tInfoEgresos.HorizontalAlignment = 0;
                    float[] widthsEgresos = new float[] { .3f, .1f };
                    tInfoEgresos.SetWidths(widthsEgresos);

                    PdfPCell celd14 = new PdfPCell(new Phrase("INGRESOS", TipoLetraSubTitulo));
                    celd14.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd14.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd14.Colspan = 2;
                    tInfoFinanDeudor.AddCell(celd14);

                    PdfPCell celd15 = new PdfPCell(new Phrase("EGRESOS", TipoLetraSubTitulo));
                    celd15.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd15.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd15.Colspan = 2;
                    tInfoFinanDeudor.AddCell(celd15);

                    //-------------------------------------------------

                    //*****INGRESOS
                    for (int i = 0; i < grdIngresos.Rows.Count; i++)
                    {
                        PdfPCell celdI1 = new PdfPCell(new Phrase(((Label)grdIngresos.Rows[i].FindControl("lblDescripcionGRDPINGRE")).Text, TipoLetraNormal));
                        celdI1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdI1.HorizontalAlignment = Element.ALIGN_LEFT;

                        tInfoIngresos.AddCell(celdI1);

                        PdfPCell celdI2 = new PdfPCell(new Phrase("$  " + Convert.ToDecimal(((Label)grdIngresos.Rows[i].FindControl("lblValorGRDINGRE")).Text).ToString("###,##0.00"), TipoLetraNormal));
                        celdI2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdI2.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoIngresos.AddCell(celdI2);
                    }

                    PdfPCell celda16 = new PdfPCell((tInfoIngresos));
                    celda16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celda16.HorizontalAlignment = Element.ALIGN_LEFT;
                    celda16.UseVariableBorders = true;
                    celda16.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    celda16.Colspan = 2;
                    celda16.PaddingRight = 10;
                    celda16.PaddingLeft = 10f;
                    celda16.PaddingTop = 10f;
                    tInfoFinanDeudor.AddCell(celda16);

                    //*****EGRESOS
                    for (int i = 0; i < grdEgresos.Rows.Count; i++)
                    {
                        PdfPCell celdE1 = new PdfPCell(new Phrase(((Label)grdEgresos.Rows[i].FindControl("lblDescripcionGRDPEGRE")).Text, TipoLetraNormal));
                        celdE1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdE1.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoEgresos.AddCell(celdE1);

                        PdfPCell celdE2 = new PdfPCell(new Phrase("$  " + Convert.ToDecimal(((Label)grdEgresos.Rows[i].FindControl("lblValorGRDEGRE")).Text).ToString("###,##0.00"), TipoLetraNormal));
                        celdE2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdE2.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoEgresos.AddCell(celdE2);
                    }

                    PdfPCell celda17 = new PdfPCell((tInfoEgresos));
                    celda17.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celda17.HorizontalAlignment = Element.ALIGN_LEFT;
                    celda17.UseVariableBorders = true;
                    celda17.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    celda17.PaddingRight = 10;
                    celda17.PaddingLeft = 10f;
                    celda17.PaddingTop = 10f;
                    //celda17.PaddingBottom = 10f;
                    celda17.Colspan = 2;
                    tInfoFinanDeudor.AddCell(celda17);

                    //-----------------------------------------------

                    PdfPCell celd18 = new PdfPCell(new Phrase("\nTOTAL INGRESOS", TipoLetraSubTitulo));
                    celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd18.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd18.UseVariableBorders = true;
                    celd18.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                    tInfoFinanDeudor.AddCell(celd18);

                    PdfPCell celd19 = new PdfPCell(new Phrase("\n" + lblTotalIngresosDeudor.Text, TipoLetraSubTitulo));
                    celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd19.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd19.UseVariableBorders = true;
                    celd19.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tInfoFinanDeudor.AddCell(celd19);

                    PdfPCell celd20 = new PdfPCell(new Phrase("\nTOTAL EGRESOS", TipoLetraSubTitulo));
                    celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd20.UseVariableBorders = true;
                    celd20.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                    tInfoFinanDeudor.AddCell(celd20);

                    PdfPCell celd21 = new PdfPCell(new Phrase("\n" + lblTotalEgresosDeudor.Text, TipoLetraSubTitulo));
                    celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd21.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd21.UseVariableBorders = true;
                    celd21.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tInfoFinanDeudor.AddCell(celd21);

                    //----------------------------------------

                    PdfPCell celd22 = new PdfPCell(new Phrase("\nTOTAL INGRESOS - EGRESOS", TipoLetraSubTitulo));
                    celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd22.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd22.UseVariableBorders = true;
                    celd22.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                    tInfoFinanDeudor.AddCell(celd22);

                    PdfPCell celd23 = new PdfPCell(new Phrase("\n" + "$ " + Convert.ToDecimal(lblTotalIngreMenosEgresos.Text).ToString("###,##0.00"), TipoLetraSubTitulo));
                    celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd23.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd23.UseVariableBorders = true;
                    celd23.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tInfoFinanDeudor.AddCell(celd23);

                    PdfPCell celd24 = new PdfPCell(new Phrase("", TipoLetraSubTitulo));
                    celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd24.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd24.UseVariableBorders = true;
                    celd24.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                    tInfoFinanDeudor.AddCell(celd24);

                    PdfPCell celd25 = new PdfPCell(new Phrase("", TipoLetraSubTitulo));
                    celd25.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd25.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd25.UseVariableBorders = true;
                    celd25.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tInfoFinanDeudor.AddCell(celd25);

                    //----------------------FIN INGRSOS EGRESOS

                    Doc.Add(tInfoFinanDeudor);
                }
                catch (Exception ex)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SITUACIÓN FINANCIERA ECONOMICA DEL DEUDOR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SITUACIÓN FINANCIERA ECONOMICA DEL DEUDOR");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

            }
            //***************************FIN SITUACION FINANCIERA ECONIMICA*************


            //***************************INFORMACIÓN DEL GARANTE************************
            if (grdGarantesInfo.Rows.Count != 0)//***VERIFICAMOS SI EXISTEN GARANTES
            {
                try
                {
                    Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                    Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);

                    Font TipoLetraFinanEcoTit = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraFinanEcoNormal = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL, BaseColor.BLACK);

                    PdfPTable tInfoGarante = new PdfPTable(7);
                    tInfoGarante.WidthPercentage = 100;
                    tInfoGarante.TotalWidth = page.Width - 90;
                    tInfoGarante.HorizontalAlignment = 0;
                    float[] widthsInfoGarante = new float[] { .2f, .1f, .1f, .1f, .1f, .1f, .1f };
                    tInfoGarante.SetWidths(widthsInfoGarante);

                    //----------------------------------------
                    string sCodigoSocioGarante, sCedulaGarante, sTotalActivos, sTotalPasivos, sPatrimonio, sTotalIngresos, sTotalEgresos, sTotalImgMenosGastos;

                    for (int i = 0; i < grdGarantesInfo.Rows.Count; i++)
                    {
                        PdfPCell celd0 = new PdfPCell(new Phrase("INFORMACIÓN DEL GARANTE: " + ((Label)grdGarantesInfo.Rows[i].FindControl("lblIdGaranteGRDGAR")).Text + " " + ((Label)grdGarantesInfo.Rows[i].FindControl("lblNombreGaranteGRDGAR")).Text, TipoLetraTitulo));
                        celd0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd0.BackgroundColor = new BaseColor(36, 113, 163);
                        celd0.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd0.Colspan = 7;
                        tInfoGarante.AddCell(celd0);

                        sCodigoSocioGarante = ((Label)grdGarantesInfo.Rows[i].FindControl("lblCodigoGarGRDGAR")).Text;
                        sCedulaGarante = ((Label)grdGarantesInfo.Rows[i].FindControl("lblIdGaranteGRDGAR")).Text;

                        //--------------------DATOS DIRECCIÓN DEL GARANTE-----------------
                        DataSet ds = null;

                        try
                        {
                            ds = (new clsInformacionInSitu((objGeneral)Session["servidor"])).InformacionAdicionalGarantes(((objUsario)Session["usuarios"]).SCodigoEmp, lblCodigoSocio.Text, sCodigoSocioGarante, sCedulaGarante,
                                                                                              out sTotalActivos, out sTotalPasivos, out sPatrimonio, out sTotalIngresos, out sTotalEgresos, out sTotalImgMenosGastos,
                                                                                              out sPV_Error, out sError);
                            if (sError.Length == 0)
                            {
                                if (sPV_Error.Length != 0)
                                {

                                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : RECUPERA INFORMACIÓN DEL GARANTE", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                    if (sMensajeErrorAUDI.Length == 0)
                                    {
                                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : RECUPERA INFORMACIÓN DEL GARANTE");
                                        return;
                                    }
                                    else
                                    {
                                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                        return;
                                    }
                                }
                                DataSet dsGar = (new clsInformacionInSitu((objGeneral)Session["servidor"])).InformacionGarantes(((objUsario)Session["usuarios"]).SCodigoEmp, txtNumeroCredito.Text, out sPV_Error, out sError);

                                // Se comprueba si existe garante adicional

                                string estadoCiv = dsGar.Tables[0].Rows[0]["ESTADO_CIVIL_GARANTE"].ToString();

                                if (dsGar.Tables[0].Rows[0]["FIRMA_CONY_GARANTE"].ToString() == "S" && (estadoCiv == "2" || estadoCiv == "3" || estadoCiv == "4"))
                                {
                                    //Se consulta la informacion adicional del garante adicional
                                    DataSet dtDatosAdic = ((new clsInformacion(objGen)).CargarDatosSql("select codigo_socio from v_datos_socios where mcli_numero_id = '" + dsGar.Tables[0].Rows[0]["CEDULA_CONY_GARANTE"].ToString() + "'", out sError));

                                    string codGarAdic = dtDatosAdic.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();

                                    string totalActivos, totalPasivos, totalPatrimonio, totalIngresos, totalEgresos;

                                    DataSet dsGarAdic = (new clsInformacion(objGen)).p_FlujoInfoFin(objUse.SCodigoEmp, codGarAdic, out totalActivos, out totalPasivos,
                                                                            out totalPatrimonio, out totalIngresos, out totalEgresos, out sError);

                                    // Se combina la informacion con el garante adicional para presentarla como una sola

                                    sTotalActivos = (Convert.ToDecimal(sTotalActivos) + Convert.ToDecimal(totalActivos)).ToString();
                                    sTotalPasivos = (Convert.ToDecimal(sTotalPasivos) + Convert.ToDecimal(totalPasivos)).ToString();
                                    sPatrimonio = (Convert.ToDecimal(sPatrimonio) + Convert.ToDecimal(totalPatrimonio)).ToString();
                                    sTotalIngresos = (Convert.ToDecimal(sTotalIngresos) + Convert.ToDecimal(totalIngresos)).ToString();
                                    sTotalEgresos = (Convert.ToDecimal(sTotalEgresos) + Convert.ToDecimal(totalEgresos)).ToString();

                                    ds.Tables[0].Merge(dsGarAdic.Tables[0]);
                                    ds.Tables[1].Merge(dsGarAdic.Tables[1]);
                                    ds.Tables[2].Merge(dsGarAdic.Tables[2]);
                                    ds.Tables[3].Merge(dsGarAdic.Tables[3]);
                                }
                            }
                            else
                            {
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RECUPERA INFORMACIÓN DEL GARANTE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RECUPERA INFORMACIÓN DEL GARANTE");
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

                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECUPERA INFORMACIÓN DEL GARANTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECUPERA INFORMACIÓN DEL GARANTE");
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
                            string sMensajeError, sEtiqueta;

                            InfoAdicionalGarante(sCodigoSocioGarante, sCedulaGarante, out sMensajeError, out sEtiqueta);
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
                        catch (Exception ex)
                        {

                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS DEL GARANTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS DEL GARANTE");
                                return;
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                return;
                            }
                        }

                        PdfPCell celd3 = new PdfPCell(new Phrase("DIRECCIÓN DOMICILIO: ", TipoLetraSubTitulo));
                        celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd3.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoGarante.AddCell(celd3);

                        PdfPCell celd4 = new PdfPCell(new Phrase("PROVINCIA: ", TipoLetraSubTitulo));
                        celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd4.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoGarante.AddCell(celd4);

                        PdfPCell celd5 = new PdfPCell(new Phrase(ds.Tables[4].Rows[0]["provincia"].ToString(), TipoLetraNormal));
                        celd5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd5.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoGarante.AddCell(celd5);

                        PdfPCell celd6 = new PdfPCell(new Phrase("CANTÓN: ", TipoLetraSubTitulo));
                        celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd6.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoGarante.AddCell(celd6);

                        PdfPCell celd7 = new PdfPCell(new Phrase(ds.Tables[4].Rows[0]["canton"].ToString(), TipoLetraNormal));
                        celd7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd7.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoGarante.AddCell(celd7);

                        PdfPCell celd8 = new PdfPCell(new Phrase("CALLE Nro.: ", TipoLetraSubTitulo));
                        celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd8.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoGarante.AddCell(celd8);

                        PdfPCell celd9 = new PdfPCell(new Phrase(ds.Tables[4].Rows[0]["gara_numerocasa"].ToString(), TipoLetraNormal));
                        celd9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd9.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoGarante.AddCell(celd9);

                        //------------------------------

                        PdfPCell celd10 = new PdfPCell(new Phrase("CALLE PRINCIPAL: ", TipoLetraSubTitulo));
                        celd10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd10.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoGarante.AddCell(celd10);

                        PdfPCell celd11 = new PdfPCell(new Phrase(ds.Tables[4].Rows[0]["gara_calle_prin"].ToString(), TipoLetraNormal));
                        celd11.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd11.Colspan = 6;
                        tInfoGarante.AddCell(celd11);

                        //------------------------------

                        PdfPCell celd12 = new PdfPCell(new Phrase("CALLE SECUNDARIA: ", TipoLetraSubTitulo));
                        celd12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd12.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoGarante.AddCell(celd12);

                        PdfPCell celd13 = new PdfPCell(new Phrase(ds.Tables[4].Rows[0]["gara_calle_secu"].ToString(), TipoLetraNormal));
                        celd13.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd13.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd13.Colspan = 6;
                        tInfoGarante.AddCell(celd13);

                        //----------------------------------------

                        PdfPCell celd14 = new PdfPCell(new Phrase("VIVIENDA: ", TipoLetraSubTitulo));
                        celd14.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd14.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoGarante.AddCell(celd14);

                        PdfPCell celd15 = new PdfPCell(new Phrase(ds.Tables[4].Rows[0]["residencia"].ToString(), TipoLetraNormal));
                        celd15.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd15.Colspan = 2;
                        celd15.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoGarante.AddCell(celd15);

                        PdfPCell celd16 = new PdfPCell(new Phrase("", TipoLetraNormal));
                        celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd16.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd16.Colspan = 3;
                        tInfoGarante.AddCell(celd16);

                        PdfPCell celd17 = new PdfPCell(new Phrase("", TipoLetraNormal));
                        celd17.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd17.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoGarante.AddCell(celd17);

                        //--------------------------------------------

                        PdfPCell celd18 = new PdfPCell(new Phrase("OBSERVACIONES Y REFERENCIAS DEL DOMICILIO: ", TipoLetraSubTitulo));
                        celd18.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd18.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoGarante.AddCell(celd18);

                        PdfPCell celd19 = new PdfPCell(new Phrase(ds.Tables[4].Rows[0]["gara_sector"].ToString(), TipoLetraNormal));
                        celd19.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd19.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd19.Colspan = 6;
                        tInfoGarante.AddCell(celd19);

                        //------------------------SITUACION FINANCIERA ECONOMICA DEL GARANTE-----------------------
                        PdfPTable tInfoFinanGarante = new PdfPTable(4);
                        tInfoFinanGarante.WidthPercentage = 100;
                        tInfoFinanGarante.TotalWidth = page.Width - 90;
                        tInfoFinanGarante.HorizontalAlignment = 0;
                        float[] widthsInfoFinanGarante = new float[] { .1f, .1f, .1f, .1f };
                        tInfoFinanGarante.SetWidths(widthsInfoFinanGarante);

                        try
                        {
                            PdfPTable tInfoActivosGar = new PdfPTable(2);
                            tInfoActivosGar.WidthPercentage = 100;
                            tInfoActivosGar.TotalWidth = page.Width - 90;
                            tInfoActivosGar.HorizontalAlignment = 0;
                            float[] widthsActivosGar = new float[] { .3f, .1f };
                            tInfoActivosGar.SetWidths(widthsActivosGar);

                            PdfPTable tInfoPasivosGar = new PdfPTable(2);
                            tInfoPasivosGar.WidthPercentage = 100;
                            tInfoPasivosGar.TotalWidth = page.Width - 90;
                            tInfoPasivosGar.HorizontalAlignment = 0;
                            float[] widthsPasivosGar = new float[] { .3f, .1f };
                            tInfoPasivosGar.SetWidths(widthsPasivosGar);

                            PdfPCell celdG1 = new PdfPCell(new Phrase("SITUACIÓN FINANCIERA ECONOMICA", TipoLetraTitulo));
                            celdG1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celdG1.BackgroundColor = new BaseColor(36, 113, 163);
                            celdG1.HorizontalAlignment = Element.ALIGN_CENTER;
                            celdG1.Colspan = 4;
                            tInfoFinanGarante.AddCell(celdG1);

                            //---------------------------------------ACTIVOS Y PASIVOS-------------------

                            PdfPCell celdG2 = new PdfPCell(new Phrase("ACTIVOS", TipoLetraSubTitulo));
                            celdG2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celdG2.HorizontalAlignment = Element.ALIGN_CENTER;
                            celdG2.Colspan = 2;
                            tInfoFinanGarante.AddCell(celdG2);

                            PdfPCell celdG3 = new PdfPCell(new Phrase("PASIVOS", TipoLetraSubTitulo));
                            celdG3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celdG3.HorizontalAlignment = Element.ALIGN_CENTER;
                            celdG3.Colspan = 2;
                            tInfoFinanGarante.AddCell(celdG3);

                            //*****ACTIVOS
                            for (int a = 0; a < ds.Tables[0].Rows.Count; a++)
                            {
                                PdfPCell celdA1 = new PdfPCell(new Phrase(ds.Tables[0].Rows[a]["DESCRIPCION"].ToString(), TipoLetraNormal));
                                celdA1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdA1.HorizontalAlignment = Element.ALIGN_LEFT;
                                tInfoActivosGar.AddCell(celdA1);

                                PdfPCell celdA2 = new PdfPCell(new Phrase("$  " + Convert.ToDecimal(ds.Tables[0].Rows[a]["VALOR"].ToString()).ToString("###,##0.00"), TipoLetraNormal));
                                celdA2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdA2.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tInfoActivosGar.AddCell(celdA2);
                            }


                            PdfPCell celda4 = new PdfPCell((tInfoActivosGar));
                            celda4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celda4.HorizontalAlignment = Element.ALIGN_LEFT;
                            celda4.Colspan = 2;
                            celda4.PaddingRight = 10;
                            celda4.PaddingLeft = 10f;
                            celda4.PaddingTop = 10f;
                            celda4.PaddingBottom = 10f;
                            tInfoFinanGarante.AddCell(celda4);

                            //*****PASIVOS
                            for (int p = 0; p < grdPasivoGar.Rows.Count; p++)
                            {
                                PdfPCell celdP1 = new PdfPCell(new Phrase(((Label)grdPasivoGar.Rows[p].FindControl("lblDescripcionGRDPASIVOSGAR")).Text, TipoLetraNormal));
                                celdP1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdP1.HorizontalAlignment = Element.ALIGN_LEFT;
                                tInfoPasivosGar.AddCell(celdP1);

                                PdfPCell celdP2 = new PdfPCell(new Phrase("$  " + Convert.ToDecimal(((Label)grdPasivoGar.Rows[p].FindControl("lblValorGRDPASIVOSGAR")).Text).ToString("###,##0.00"), TipoLetraNormal));
                                celdP2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdP2.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tInfoPasivosGar.AddCell(celdP2);
                            }

                            PdfPCell celda5 = new PdfPCell((tInfoPasivosGar));
                            celda5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celda5.HorizontalAlignment = Element.ALIGN_LEFT;
                            celda5.PaddingRight = 1;
                            celda5.Colspan = 2;
                            celda5.PaddingLeft = 10f;
                            celda5.PaddingTop = 10f;
                            tInfoFinanGarante.AddCell(celda5);

                            //------------------------------
                            PdfPCell celd26 = new PdfPCell(new Phrase("\n" + "TOTAL ACTIVOS", TipoLetraSubTitulo));
                            celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd26.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd26.UseVariableBorders = true;
                            celd26.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd26);

                            PdfPCell celd27 = new PdfPCell(new Phrase("\n" + lblTotalActivosGar.Text, TipoLetraSubTitulo));
                            celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd27.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tInfoFinanGarante.AddCell(celd27);

                            PdfPCell celd28 = new PdfPCell(new Phrase("\n" + "TOTAL PASIVOS", TipoLetraSubTitulo));
                            celd28.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd28.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd28.UseVariableBorders = true;
                            celd28.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd28);

                            PdfPCell celd29 = new PdfPCell(new Phrase("\n" + lblTotalPasivoGar.Text, TipoLetraSubTitulo));
                            celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd29.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd29.UseVariableBorders = true;
                            celd29.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd29);

                            //-----------------------------------------

                            PdfPCell celd30 = new PdfPCell(new Phrase("\n" + "PATRIMONIO(Activos - Pasivos)", TipoLetraSubTitulo));
                            celd30.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd30.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd30.UseVariableBorders = true;
                            celd30.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd30);

                            PdfPCell celd31 = new PdfPCell(new Phrase("\n" + "$ " + Convert.ToDecimal(lblTotalPatrimonioGar.Text).ToString("###,##0.00"), TipoLetraSubTitulo));
                            celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd31.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tInfoFinanGarante.AddCell(celd31);


                            PdfPCell celd32 = new PdfPCell(new Phrase("", TipoLetraSubTitulo));
                            celd32.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd32.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd32.UseVariableBorders = true;
                            celd32.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd32);

                            PdfPCell celd33 = new PdfPCell(new Phrase("", TipoLetraSubTitulo));
                            celd33.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd33.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd33.UseVariableBorders = true;
                            celd33.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd33);

                            //-------------------------------INGRESOS ESGRESOS GARANTE---------------------------------

                            PdfPTable tInfoIngresosGar = new PdfPTable(2);
                            tInfoIngresosGar.WidthPercentage = 100;
                            tInfoIngresosGar.TotalWidth = page.Width - 90;
                            tInfoIngresosGar.HorizontalAlignment = 0;
                            float[] widthsIngresosGar = new float[] { .3f, .1f };
                            tInfoIngresosGar.SetWidths(widthsIngresosGar);

                            PdfPTable tInfoEgresosGar = new PdfPTable(2);
                            tInfoEgresosGar.WidthPercentage = 100;
                            tInfoEgresosGar.TotalWidth = page.Width - 90;
                            tInfoEgresosGar.HorizontalAlignment = 0;
                            float[] widthsEgresosGar = new float[] { .3f, .1f };
                            tInfoEgresosGar.SetWidths(widthsEgresosGar);

                            PdfPCell celdGI = new PdfPCell(new Phrase("INGRESOS", TipoLetraSubTitulo));
                            celdGI.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celdGI.HorizontalAlignment = Element.ALIGN_CENTER;
                            celdGI.Colspan = 2;
                            tInfoFinanGarante.AddCell(celdGI);

                            PdfPCell celdGE = new PdfPCell(new Phrase("EGRESOS", TipoLetraSubTitulo));
                            celdGE.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celdGE.HorizontalAlignment = Element.ALIGN_CENTER;
                            celdGE.Colspan = 2;
                            tInfoFinanGarante.AddCell(celdGE);


                            //*****INGRESOS
                            for (int g = 0; g < grdIngresosGar.Rows.Count; g++)
                            {
                                PdfPCell celdIG1 = new PdfPCell(new Phrase(((Label)grdIngresosGar.Rows[g].FindControl("lblDescripcionGRDPINGREGAR")).Text, TipoLetraNormal));
                                celdIG1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdIG1.HorizontalAlignment = Element.ALIGN_LEFT;
                                tInfoIngresosGar.AddCell(celdIG1);

                                PdfPCell celdIG2 = new PdfPCell(new Phrase("$  " + Convert.ToDecimal(((Label)grdIngresosGar.Rows[g].FindControl("lblValorGRDINGREGAR")).Text).ToString("###,##0.00"), TipoLetraNormal));
                                celdIG2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdIG2.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tInfoIngresosGar.AddCell(celdIG2);
                            }

                            PdfPCell celdaIGI1 = new PdfPCell((tInfoIngresosGar));
                            celdaIGI1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celdaIGI1.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdaIGI1.UseVariableBorders = true;
                            celdaIGI1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            celdaIGI1.Colspan = 2;
                            celdaIGI1.PaddingLeft = 10f;
                            celdaIGI1.PaddingTop = 10f;
                            tInfoFinanGarante.AddCell(celdaIGI1);

                            //*****EGRESOS
                            for (int e = 0; e < grdEgresosGar.Rows.Count; e++)
                            {
                                PdfPCell celdEG1 = new PdfPCell(new Phrase(((Label)grdEgresosGar.Rows[e].FindControl("lblDescripcionGRDPEGREGAR")).Text, TipoLetraNormal));
                                celdEG1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdEG1.HorizontalAlignment = Element.ALIGN_LEFT;
                                tInfoEgresosGar.AddCell(celdEG1);

                                PdfPCell celdEG2 = new PdfPCell(new Phrase("$  " + Convert.ToDecimal(((Label)grdEgresosGar.Rows[e].FindControl("lblValorGRDEGREGAR")).Text).ToString("###,##0.00"), TipoLetraNormal));
                                celdEG2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdEG2.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tInfoEgresosGar.AddCell(celdEG2);
                            }

                            PdfPCell celdaIGE1 = new PdfPCell((tInfoEgresosGar));
                            celdaIGE1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celdaIGE1.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdaIGE1.UseVariableBorders = true;
                            celdaIGE1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            celdaIGE1.Colspan = 2;
                            celdaIGE1.PaddingLeft = 10f;
                            celdaIGE1.PaddingRight = 10f;
                            celdaIGE1.PaddingTop = 10f;
                            tInfoFinanGarante.AddCell(celdaIGE1);

                            //-----------------------------------------------

                            PdfPCell celd34 = new PdfPCell(new Phrase("\nTOTAL INGRESOS", TipoLetraSubTitulo));
                            celd34.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd34.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd34.UseVariableBorders = true;
                            celd34.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd34);

                            PdfPCell celd35 = new PdfPCell(new Phrase("\n" + lblTotalIngresosGar.Text, TipoLetraSubTitulo));
                            celd35.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd35.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd35.UseVariableBorders = true;
                            celd35.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd35);

                            PdfPCell celd36 = new PdfPCell(new Phrase("\nTOTAL EGRESOS", TipoLetraSubTitulo));
                            celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd36.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd36.UseVariableBorders = true;
                            celd36.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd36);

                            PdfPCell celd37 = new PdfPCell(new Phrase("\n" + lblTotalEgresosGar.Text, TipoLetraSubTitulo));
                            celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd37.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd37.UseVariableBorders = true;
                            celd37.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd37);

                            //----------------------------------------

                            PdfPCell celd38 = new PdfPCell(new Phrase("\nTOTAL INGRESOS - EGRESOS", TipoLetraSubTitulo));
                            celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd38.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd38.UseVariableBorders = true;
                            celd38.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd38);

                            PdfPCell celd39 = new PdfPCell(new Phrase("\n" + "$ " + Convert.ToDecimal(lblTotalIngresoMenosEgresosGar.Text).ToString("###,##0.00"), TipoLetraSubTitulo));
                            celd39.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd39.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd39.UseVariableBorders = true;
                            celd39.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd39);

                            PdfPCell celd40 = new PdfPCell(new Phrase("", TipoLetraSubTitulo));
                            celd40.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd40.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd40.UseVariableBorders = true;
                            celd40.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd40);

                            PdfPCell celd41 = new PdfPCell(new Phrase("", TipoLetraSubTitulo));
                            celd41.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd41.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd41.UseVariableBorders = true;
                            celd41.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd41);
                        }
                        catch (Exception ex)
                        {

                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SITUACIÓN FINANCIERA ECONOMICA DEL GARANTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SITUACIÓN FINANCIERA ECONOMICA DEL GARANTE");
                                return;
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                return;
                            }
                        }

                        PdfPCell celd20 = new PdfPCell((tInfoFinanGarante));
                        celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd20.Colspan = 7;
                        tInfoGarante.AddCell(celd20);
                    }

                    Doc.Add(tInfoGarante);
                }
                catch (Exception ex)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACIÓN GARANTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACIÓN GARANTE");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            //*******************************FIN INFORMACIÓN GARANTE**********************************


            //*****************************LISTA DE CHEQUEO************************************
            if (grdDocumentos.Rows.Count != 0)
            {
                try
                {
                    Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                    Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                    Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);

                    PdfPTable tInfoCHK = new PdfPTable(2);
                    tInfoCHK.WidthPercentage = 100;
                    tInfoCHK.TotalWidth = page.Width - 90;
                    tInfoCHK.HorizontalAlignment = 0;
                    float[] widthsInfoCHK = new float[] { .2f, .2f };
                    tInfoCHK.SetWidths(widthsInfoCHK);

                    PdfPCell celd0 = new PdfPCell(new Phrase("LISTA DE DOCUMENTOS DIGITALIZADOS", TipoLetraTitulo));
                    celd0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd0.BackgroundColor = new BaseColor(36, 113, 163);
                    celd0.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd0.Colspan = 2;
                    tInfoCHK.AddCell(celd0);

                    //-------------------------------

                    for (int i = 0; i < grdDocumentos.Rows.Count; i++)
                    {
                        PdfPCell celd1 = new PdfPCell(new Phrase(((Label)grdDocumentos.Rows[i].FindControl("lblDescripcionGRDDOC")).Text, TipoLetraNormal));
                        celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd1.UseVariableBorders = true;
                        celd1.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                        tInfoCHK.AddCell(celd1);

                        PdfPCell celd2 = new PdfPCell(new Phrase(((Label)grdDocumentos.Rows[i].FindControl("lblDescripcionDocumentoGRDDOC")).Text, TipoLetraNormal));
                        celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd2.UseVariableBorders = true;
                        celd2.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        tInfoCHK.AddCell(celd2);
                    }

                    Doc.Add(tInfoCHK);

                }
                catch (Exception ex)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA DE CHEQUEO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA DE CHEQUEO");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            //*****************************FIN LISTA DE CHEQUEO************************************


            //****************************OBSERVACIONES Y MOTIVO PARA OTORGAR EL CREDITO******************
            if (txtObsMotivoOtorCred.Text.Length != 0)
            {
                try
                {
                    Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                    Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL, BaseColor.BLACK);
                    Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);

                    PdfPTable tObsMotivoOtorCred = new PdfPTable(1);
                    tObsMotivoOtorCred.WidthPercentage = 100;
                    tObsMotivoOtorCred.TotalWidth = page.Width - 90;
                    tObsMotivoOtorCred.HorizontalAlignment = 0;
                    float[] widthsObdMotivoOtorCred = new float[] { .3f };
                    tObsMotivoOtorCred.SetWidths(widthsObdMotivoOtorCred);

                    PdfPCell celd0 = new PdfPCell(new Phrase("OBSERVACIONES", TipoLetraTitulo));
                    celd0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd0.BackgroundColor = new BaseColor(36, 113, 163);
                    celd0.HorizontalAlignment = Element.ALIGN_CENTER;
                    tObsMotivoOtorCred.AddCell(celd0);

                    PdfPCell celd1 = new PdfPCell(new Phrase(txtObsMotivoOtorCred.Text, TipoLetraNormal));
                    celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tObsMotivoOtorCred.AddCell(celd1);


                    Doc.Add(tObsMotivoOtorCred);
                }
                catch (Exception ex)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : MOTIVO OTORGAMIENTO CRÉDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : MOTIVO OTORGAMIENTO CRÉDITO");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            //********************FIN OBSERVACIONES Y MOTIVO PARA OTORGAR EL CREDITO******************


            //**********************NOTA FINAL Y FIRMA***********************
            try
            {
                Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);
                Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);

                PdfPTable tNotaFinFirma = new PdfPTable(3);
                tNotaFinFirma.WidthPercentage = 100;
                tNotaFinFirma.TotalWidth = page.Width - 90;
                tNotaFinFirma.HorizontalAlignment = 0;
                float[] widthsNotaFinFirma = new float[] { .3f, .1f, .2f };
                tNotaFinFirma.SetWidths(widthsNotaFinFirma);

                PdfPCell celd1 = new PdfPCell(new Phrase("Declaro bajo juramento que la información y documentación entregada por el socio fue validada, " +
                                                         "la cual se adjunta para la revisión y análisis correspondiente.", TipoLetraNormal));
                celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tNotaFinFirma.AddCell(celd1);

                PdfPCell celd2 = new PdfPCell(new Phrase("\n\nFIRMA", TipoLetraTitulo));
                celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                celd2.VerticalAlignment = Element.ALIGN_CENTER;
                tNotaFinFirma.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase("", TipoLetraTitulo));
                celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd3.HorizontalAlignment = Element.ALIGN_CENTER;
                tNotaFinFirma.AddCell(celd3);

                Doc.Add(tNotaFinFirma);
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : FIRMA INFORMACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : FIRMA INFORMACIÓN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //**********************FIN NOTA FINAL Y FIRMA***********************


            //******************************************************************************
            //**********************INICIO IMPRIMIR IMAGENES ANEXO**************************
            //******************************************************************************

            Doc.NewPage();//*****NUEVA PAGINA

            //*********************TITULO IMAGENES******************
            try
            {
                Font LetTitulo = FontFactory.GetFont(FontFactory.TIMES, 15, Font.BOLDITALIC, BaseColor.BLACK);
                Font LetTitulopeq = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLDITALIC, BaseColor.BLACK);

                PdfPTable tTitCuadro = new PdfPTable(2);
                tTitCuadro.WidthPercentage = 100;
                tTitCuadro.HorizontalAlignment = 0;
                float[] widthsTitCuadro = new float[] { .2f, .5f };
                tTitCuadro.SetWidths(widthsTitCuadro);

                PdfPTable tTit1 = new PdfPTable(2);
                tTit1.WidthPercentage = 100;
                tTit1.TotalWidth = page.Width - 90;
                tTit1.HorizontalAlignment = 0;
                float[] widthsTit1 = new float[] { .2f, .2f };
                tTit1.SetWidths(widthsTit1);


                PdfPCell celdT1 = new PdfPCell(new Phrase("ANEXO DE VERIFICACIÓN IN SITU \nFOTOS DE DOMICILIO Y/O NEGOCIO", LetTitulo));
                celdT1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdT1.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdT1.UseVariableBorders = true;
                celdT1.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                celdT1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                celdT1.Colspan = 2;
                tTit1.AddCell(celdT1);

                PdfPCell celdT2 = new PdfPCell(new Phrase("FO-NE-009  V:01\n", LetTitulopeq));
                celdT2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdT2.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdT2.UseVariableBorders = true;
                celdT2.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                celdT2.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                celdT2.Colspan = 2;
                tTit1.AddCell(celdT2);

                PdfPCell celda1 = new PdfPCell((tTit1));
                celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celda1.HorizontalAlignment = Element.ALIGN_RIGHT;
                celda1.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                //tTitCuadro.AddCell(celda1);

                iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\CreaLogo.png");
                imagen.BorderWidth = 0;
                imagen.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                float percentage = 0.0f;
                percentage = 100 / imagen.Width;
                imagen.ScalePercent(percentage * 100);
                //imagen.ScaleAbsolute(150, 70);
                imagen.ScaleAbsolute(90, 50);

                PdfPCell celdaImg = new PdfPCell((imagen));
                celdaImg.HorizontalAlignment = Element.ALIGN_LEFT;
                celdaImg.UseVariableBorders = true;
                celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                celdaImg.PaddingTop = 1f;
                celdaImg.PaddingBottom = 1f;
                //celdaImg.PaddingLeft = 1f;
                celdaImg.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                tTitCuadro.AddCell(celdaImg);

                tTitCuadro.AddCell(celda1);
                Doc.Add(tTitCuadro);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TITULO IMAGENES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TITULOS IMAGENES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //************************FIN TITULO***************

            //**********************FOTOS INFORMACIÓN DEL DEUDOR***************
            try
            {
                Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);

                PdfPTable tFotoInfoDeudor = new PdfPTable(2);
                tFotoInfoDeudor.WidthPercentage = 100;
                tFotoInfoDeudor.TotalWidth = page.Width - 90;
                tFotoInfoDeudor.HorizontalAlignment = 0;
                float[] widthsFotoInfoDeudor = new float[] { .1f, .3f };
                tFotoInfoDeudor.SetWidths(widthsFotoInfoDeudor);

                PdfPCell celd1 = new PdfPCell(new Phrase("INFORMACIÓN DEUDOR", TipoLetraTitulo));
                celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd1.BackgroundColor = new BaseColor(36, 113, 163);
                celd1.HorizontalAlignment = Element.ALIGN_CENTER;
                celd1.Colspan = 2;
                tFotoInfoDeudor.AddCell(celd1);

                //-----------------------------------------

                PdfPCell celd2 = new PdfPCell(new Phrase("DEUDOR: ", TipoLetraSubTitulo));
                celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd2.HorizontalAlignment = Element.ALIGN_RIGHT;
                tFotoInfoDeudor.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase(lblNombreDeudorImagen.Text, TipoLetraSubTitulo));
                celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd3.HorizontalAlignment = Element.ALIGN_CENTER;
                tFotoInfoDeudor.AddCell(celd3);

                Doc.Add(tFotoInfoDeudor);
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : FOTOS INFORMACIÓN DEL DEUDOR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : FOTOS INFORMACIÓN DEL DEUDOR");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //**********************FIN FOTOS INFORMACIÓN DEL DEUDOR***************


            //**********************FOTOS DOMICILIO NEGOCIO DEL DEUDOR***************
            try
            {
                Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);

                PdfPTable tFotoDomiNegDeudor = new PdfPTable(2);
                tFotoDomiNegDeudor.WidthPercentage = 100;
                tFotoDomiNegDeudor.TotalWidth = page.Width - 90;
                tFotoDomiNegDeudor.HorizontalAlignment = 0;
                float[] widthsFotoDomiNegDeudor = new float[] { .3f, .3f };
                tFotoDomiNegDeudor.SetWidths(widthsFotoDomiNegDeudor);

                DataSet ds = null;

                try
                {
                    ds = (new clsInformacionInSitu((objGeneral)Session["servidor"])).ImagenesInSitu(txtNumeroCredito.Text,
                                                                                       lblCedulaDeudor.Text, "S", ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                       out sPV_Error, out sError);
                    if (sError.Length == 0)
                    {
                        if (sPV_Error.Length != 0)
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR IMAGENES DEUDOR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR IMAGENES DEUDOR");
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
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR IMAGENES DEUDOR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR IMAGENES DEUDOR");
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

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR IMAGENES DEUDOR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR IMAGENES DEUDOR");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }


                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    PdfPTable tFotoImgDeudor = new PdfPTable(1);
                    tFotoImgDeudor.WidthPercentage = 100;
                    tFotoImgDeudor.TotalWidth = page.Width - 90;
                    tFotoImgDeudor.HorizontalAlignment = 0;
                    float[] widthsFotoImgDeudor = new float[] { .3f };
                    tFotoImgDeudor.SetWidths(widthsFotoImgDeudor);

                    byte[] bits = ((byte[])(ds.Tables[0].Rows[i]["imagen"]));
                    var ms1 = new MemoryStream(bits, 0, bits.Length);
                    ms1.Write(bits, 0, bits.Length);
                    var vImage = System.Drawing.Image.FromStream(ms1, true);

                    iTextSharp.text.Image imagenPDF1 = iTextSharp.text.Image.GetInstance(vImage, System.Drawing.Imaging.ImageFormat.Jpeg);
                    imagenPDF1.BorderWidth = 0;
                    imagenPDF1.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
                    float percentage1 = 0.0f;
                    percentage1 = 100 / imagenPDF1.Width;
                    imagenPDF1.ScalePercent(percentage1 * 100);
                    imagenPDF1.ScaleAbsolute(120, 40);
                    tFotoImgDeudor.AddCell(imagenPDF1);


                    PdfPCell celdObs1 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["observaciones"].ToString(), TipoLetraSubTitulo));
                    celdObs1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celdObs1.HorizontalAlignment = Element.ALIGN_CENTER;
                    tFotoImgDeudor.AddCell(celdObs1);


                    tFotoDomiNegDeudor.AddCell(tFotoImgDeudor);
                }

                if (ds.Tables[0].Rows.Count == 1 || ds.Tables[0].Rows.Count == 3)
                {
                    PdfPCell celd0 = new PdfPCell(new Phrase("", TipoLetraSubTitulo));
                    celd0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd0.HorizontalAlignment = Element.ALIGN_CENTER;
                    tFotoDomiNegDeudor.AddCell(celd0);
                }

                Doc.Add(tFotoDomiNegDeudor);
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMAGENES DEUDOR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMAGENES DEUDOR");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //**********************FIN DOMICILIO NEGOCIO DEL DEUDOR***************


            //**********************FOTOS DOMICILIO NEGOCIO DEL GARANTE***************
            if (grdGarantesInfo.Rows.Count != 0)//********VERIFICAMOS SI EXITE GARANTES
            {
                try
                {
                    Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                    Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                    Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);

                    PdfPTable tFotoDomiNegGarante = new PdfPTable(2);
                    tFotoDomiNegGarante.WidthPercentage = 100;
                    tFotoDomiNegGarante.TotalWidth = page.Width - 90;
                    tFotoDomiNegGarante.HorizontalAlignment = 0;
                    float[] widthsFotoDomiNegGarante = new float[] { .3f, .3f };
                    tFotoDomiNegGarante.SetWidths(widthsFotoDomiNegGarante);

                    DataSet ds = null;

                    for (int i = 0; i < grdGarantesInfo.Rows.Count; i++)
                    {
                        string sNumeroIdenSocioGar = "";

                        sNumeroIdenSocioGar = ((Label)grdGarantesInfo.Rows[i].FindControl("lblIdGaranteGRDGAR")).Text;


                        PdfPCell celd1 = new PdfPCell(new Phrase("INFORMACIÓN GARANTE", TipoLetraTitulo));
                        celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd1.BackgroundColor = new BaseColor(36, 113, 163);
                        celd1.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd1.Colspan = 2;
                        tFotoDomiNegGarante.AddCell(celd1);

                        //-----------------------------------------

                        PdfPCell celd2 = new PdfPCell(new Phrase("GARANTE: ", TipoLetraSubTitulo));
                        celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd2.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tFotoDomiNegGarante.AddCell(celd2);

                        PdfPCell celd3 = new PdfPCell(new Phrase(((Label)grdGarantesInfo.Rows[i].FindControl("lblNombreGaranteGRDGAR")).Text, TipoLetraSubTitulo));
                        celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd3.HorizontalAlignment = Element.ALIGN_CENTER;
                        tFotoDomiNegGarante.AddCell(celd3);

                        try
                        {
                            ds = (new clsInformacionInSitu((objGeneral)Session["servidor"])).ImagenesInSitu(txtNumeroCredito.Text,
                                                                                               sNumeroIdenSocioGar, "G", ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                               out sPV_Error, out sError);
                            if (sError.Length == 0)
                            {
                                if (sPV_Error.Length != 0)
                                {
                                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR IMAGENES DEUDOR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                    if (sMensajeErrorAUDI.Length == 0)
                                    {
                                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR IMAGENES DEUDOR");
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

                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR IMAGENES DEUDOR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR IMAGENES DEUDOR");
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

                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR IMAGENES DEUDOR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR IMAGENES DEUDOR");
                                return;
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                return;
                            }
                        }

                        for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                        {
                            PdfPTable tFotoImgGarante = new PdfPTable(1);
                            tFotoImgGarante.WidthPercentage = 100;
                            tFotoImgGarante.TotalWidth = page.Width - 90;
                            tFotoImgGarante.HorizontalAlignment = 0;
                            float[] widthsFotoImgGarante = new float[] { .3f };
                            tFotoImgGarante.SetWidths(widthsFotoImgGarante);

                            byte[] bits = ((byte[])(ds.Tables[0].Rows[j]["imagen"]));
                            var ms1 = new MemoryStream(bits, 0, bits.Length);
                            ms1.Write(bits, 0, bits.Length);
                            var vImage = System.Drawing.Image.FromStream(ms1, true);

                            iTextSharp.text.Image imagenPDF1 = iTextSharp.text.Image.GetInstance(vImage, System.Drawing.Imaging.ImageFormat.Jpeg);
                            imagenPDF1.BorderWidth = 0;
                            imagenPDF1.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
                            float percentage1 = 0.0f;
                            percentage1 = 100 / imagenPDF1.Width;
                            imagenPDF1.ScalePercent(percentage1 * 100);
                            imagenPDF1.ScaleAbsolute(120, 40);
                            tFotoImgGarante.AddCell(imagenPDF1);

                            PdfPCell celdObs1 = new PdfPCell(new Phrase(ds.Tables[0].Rows[j]["observaciones"].ToString(), TipoLetraSubTitulo));
                            celdObs1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celdObs1.HorizontalAlignment = Element.ALIGN_CENTER;
                            tFotoImgGarante.AddCell(celdObs1);

                            tFotoDomiNegGarante.AddCell(tFotoImgGarante);
                        }

                        if (ds.Tables[0].Rows.Count == 1 || ds.Tables[0].Rows.Count == 3)
                        {
                            PdfPCell celd0 = new PdfPCell(new Phrase("", TipoLetraSubTitulo));
                            celd0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd0.HorizontalAlignment = Element.ALIGN_CENTER;
                            tFotoDomiNegGarante.AddCell(celd0);
                        }

                    }

                    Doc.Add(tFotoDomiNegGarante);
                }
                catch (Exception ex)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMAGENES GARANTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMAGENES GARANTE");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            //**********************FIN DOMICILIO NEGOCIO DEL GARANTE***************


            //**********************NOTA FINAL Y FIRMA FOTOS***********************
            try
            {
                Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);
                Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);

                PdfPTable tNotaFinFirmaFotos = new PdfPTable(3);
                tNotaFinFirmaFotos.WidthPercentage = 100;
                tNotaFinFirmaFotos.TotalWidth = page.Width - 90;
                tNotaFinFirmaFotos.HorizontalAlignment = 0;
                float[] widthsNotaFinFirmaFotos = new float[] { .3f, .1f, .2f };
                tNotaFinFirmaFotos.SetWidths(widthsNotaFinFirmaFotos);

                PdfPCell celd1 = new PdfPCell(new Phrase("Declaro bajo juramento que la información y documentación entregada por el socio fue validada, " +
                                                         "la cual se adjunta para la revisión y análisis correspondiente.", TipoLetraNormal));
                celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tNotaFinFirmaFotos.AddCell(celd1);

                PdfPCell celd2 = new PdfPCell(new Phrase("\n\nFIRMA", TipoLetraTitulo));
                celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                celd2.VerticalAlignment = Element.ALIGN_CENTER;
                tNotaFinFirmaFotos.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase("", TipoLetraTitulo));
                celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd3.HorizontalAlignment = Element.ALIGN_CENTER;
                tNotaFinFirmaFotos.AddCell(celd3);

                Doc.Add(tNotaFinFirmaFotos);
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : FIRMA FOTOS");
                return;
            }
            //**********************FIN NOTA FINAL Y FIRMA FOTOS***********************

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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR PDF", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR PDF");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void CargaObservaciones(string sNumeroCredito, string sCedulaDeudorGarante, string sDeudorGarante,
                                    out DataSet Outds, out string sMensajeError, out string sEtiqueta)
    {
        Outds = null;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsInformacionInSitu((objGeneral)Session["servidor"])).ImagenesInSitu(sNumeroCredito,
                                                                                         sCedulaDeudorGarante, sDeudorGarante, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                         out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    Outds = ds;
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : CARGAR OBSERVACIONES";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : CARGAR OBSERVACIONES";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : CARGAR OBSERVACIONES";
            sMensajeError = "" + ex;
        }
    }

    private void RecargaImagenesGarantes()
    {
        DataSet dsOBS = null;
        string sMensajeError, sEtiqueta;

        ImgFotoGarante1.Visible = false;
        ImgFotoGarante2.Visible = false;
        ImgFotoGarante3.Visible = false;
        ImgFotoGarante4.Visible = false;

        txtObsImgGarante1.Text = "";
        txtObsImgGarante2.Text = "";
        txtObsImgGarante3.Text = "";
        txtObsImgGarante4.Text = "";

        try
        {
            InfoAdicionalGarante(lblCodigoSocioGarante.Text, lblCedulaGarante.Text, out sMensajeError, out sEtiqueta);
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


            /*ImgFotoGarante1.ImageUrl = "~/ImagenesDeudorGarante.ashx?sNumeroCredito=" + txtNumeroCredito.Text +
                                                                       "&sNumeroIdentificacion=" + lblCedulaGarante.Text +
                                                                       "&sNumeroImagen=" + "1" +
                                                                       "&sCodigoEmpresa=" + ((objUsario)Session["usuarios"]).SCodigoEmp +
                                                                       "&sDeudorGarante=" + "G";

            ImgFotoGarante2.ImageUrl = "~/ImagenesDeudorGarante.ashx?sNumeroCredito=" + txtNumeroCredito.Text +
                                                                       "&sNumeroIdentificacion=" + lblCedulaGarante.Text +
                                                                       "&sNumeroImagen=" + "2" +
                                                                       "&sCodigoEmpresa=" + ((objUsario)Session["usuarios"]).SCodigoEmp +
                                                                       "&sDeudorGarante=" + "G";

            ImgFotoGarante3.ImageUrl = "~/ImagenesDeudorGarante.ashx?sNumeroCredito=" + txtNumeroCredito.Text +
                                                                       "&sNumeroIdentificacion=" + lblCedulaGarante.Text +
                                                                       "&sNumeroImagen=" + "3" +
                                                                       "&sCodigoEmpresa=" + ((objUsario)Session["usuarios"]).SCodigoEmp +
                                                                       "&sDeudorGarante=" + "G";

            ImgFotoGarante4.ImageUrl = "~/ImagenesDeudorGarante.ashx?sNumeroCredito=" + txtNumeroCredito.Text +
                                                                       "&sNumeroIdentificacion=" + lblCedulaGarante.Text +
                                                                       "&sNumeroImagen=" + "4" +
                                                                       "&sCodigoEmpresa=" + ((objUsario)Session["usuarios"]).SCodigoEmp +
                                                                       "&sDeudorGarante=" + "G";*/

            CargaObservaciones(txtNumeroCredito.Text, lblCedulaGarante.Text, "G", out dsOBS, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                try
                {
                    for (int i = 0; i < dsOBS.Tables[0].Rows.Count; i++)
                    {
                        if (dsOBS.Tables[0].Rows[i]["numero_imagen"].ToString() == "1")
                        {
                            txtObsImgGarante1.Text = dsOBS.Tables[0].Rows[i]["observaciones"].ToString();
                            ImgFotoGarante1.Visible = true;
                        }

                        if (dsOBS.Tables[0].Rows[i]["numero_imagen"].ToString() == "2")
                        {
                            txtObsImgGarante2.Text = dsOBS.Tables[0].Rows[i]["observaciones"].ToString();
                            ImgFotoGarante2.Visible = true;
                        }

                        if (dsOBS.Tables[0].Rows[i]["numero_imagen"].ToString() == "3")
                        {
                            txtObsImgGarante3.Text = dsOBS.Tables[0].Rows[i]["observaciones"].ToString();
                            ImgFotoGarante3.Visible = true;
                        }

                        if (dsOBS.Tables[0].Rows[i]["numero_imagen"].ToString() == "4")
                        {
                            txtObsImgGarante4.Text = dsOBS.Tables[0].Rows[i]["observaciones"].ToString();
                            ImgFotoGarante4.Visible = true;
                        }
                    }
                }
                catch (Exception ex)
                { }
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECARGAR FOTOS GARANTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECARGAR FOTOS GARANTE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    void ImagenesNULL()
    {
        ImgFotoDeudor1.Visible = false;
        ImgFotoDeudor2.Visible = false;
        ImgFotoDeudor3.Visible = false;
        ImgFotoDeudor4.Visible = false;

        ImgFotoGarante1.Visible = false;
        ImgFotoGarante2.Visible = false;
        ImgFotoGarante3.Visible = false;
        ImgFotoGarante4.Visible = false;

        txtObsImgDeudor1.Text = null;
        txtObsImgDeudor2.Text = null;
        txtObsImgDeudor3.Text = null;
        txtObsImgDeudor4.Text = null;

        txtObsImgGarante1.Text = null;
        txtObsImgGarante2.Text = null;
        txtObsImgGarante3.Text = null;
        txtObsImgGarante4.Text = null;

        txtObsMotivoOtorCred.Text = null;
    }

    protected void btnBuscarCredito_Click(object sender, EventArgs e)
    {
        ModalPopupExtender4.Show();
    }

    protected void btnImprimirInfo_Click(object sender, EventArgs e)
    {
        if (txtNumeroCredito.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No se puede imprimir la información debido a que no existe el número de crédito...");
            return;
        }

        if (lblCodigoSocio.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No se puede imprimir la información debido a que no existe el código del socio...");
            return;
        }

        ImprimirInfoPDF();
    }

    protected void btnDigitalizacion_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtNumeroCredito.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede cargar la documentación porque no existe el número de crédito.");
                return;
            }

            if (lblCodigoSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del socio...");
                return;
            }

            IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + lblCodigoSocio.Text + "&NUMERO_OPERACION=" + txtNumeroCredito.Text;
            ModalPopupExtender_DOCUFIN.Show();
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DIGITALIZACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DIGITALIZACIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtNumeroCredito_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ImagenesNULL();
            string sTieneGarante, sMensajeError, sEtiqueta;
            DataSet dsOBS = null;
            DataSet ds = (new clsInformacionInSitu((objGeneral)Session["servidor"])).InformacionInSitu(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, txtNumeroCredito.Text, out sTieneGarante, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    lblCodigoSocio.Text = ds.Tables[2].Rows[0]["codigo_socio"].ToString();

                    if (sTieneGarante == "S")
                    {
                        InformacionGarantes(out sMensajeError, out sEtiqueta);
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

                        TabContainer1.ActiveTabIndex = 0;

                        //*********SELECCIONAMOS EL PRIMER GARANTE POR DEFECTO***
                        grdGarantesInfo.Rows[0].BackColor = System.Drawing.Color.Yellow;

                        lblNombreGarante.Text = ((Label)grdGarantesInfo.Rows[0].FindControl("lblNombreGaranteGRDGAR")).Text;
                        lblCodigoSocioGarante.Text = ((Label)grdGarantesInfo.Rows[0].FindControl("lblCodigoGarGRDGAR")).Text;
                        lblCedulaGarante.Text = ((Label)grdGarantesInfo.Rows[0].FindControl("lblIdGaranteGRDGAR")).Text;

                        InfoAdicionalGarante(lblCodigoSocioGarante.Text, lblCedulaGarante.Text, out sMensajeError, out sEtiqueta);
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


                        /*ImgFotoGarante1.ImageUrl = "~/ImagenesDeudorGarante.ashx?sNumeroCredito=" + txtNumeroCredito.Text +
                                                                                   "&sNumeroIdentificacion=" + lblCedulaGarante.Text +
                                                                                   "&sNumeroImagen=" + "1" +
                                                                                   "&sCodigoEmpresa=" + ((objUsario)Session["usuarios"]).SCodigoEmp +
                                                                                   "&sDeudorGarante=" + "G";

                        ImgFotoGarante2.ImageUrl = "~/ImagenesDeudorGarante.ashx?sNumeroCredito=" + txtNumeroCredito.Text +
                                                                                   "&sNumeroIdentificacion=" + lblCedulaGarante.Text +
                                                                                   "&sNumeroImagen=" + "2" +
                                                                                   "&sCodigoEmpresa=" + ((objUsario)Session["usuarios"]).SCodigoEmp +
                                                                                   "&sDeudorGarante=" + "G";

                        ImgFotoGarante3.ImageUrl = "~/ImagenesDeudorGarante.ashx?sNumeroCredito=" + txtNumeroCredito.Text +
                                                                                   "&sNumeroIdentificacion=" + lblCedulaGarante.Text +
                                                                                   "&sNumeroImagen=" + "3" +
                                                                                   "&sCodigoEmpresa=" + ((objUsario)Session["usuarios"]).SCodigoEmp +
                                                                                   "&sDeudorGarante=" + "G";

                        ImgFotoGarante4.ImageUrl = "~/ImagenesDeudorGarante.ashx?sNumeroCredito=" + txtNumeroCredito.Text +
                                                                                   "&sNumeroIdentificacion=" + lblCedulaGarante.Text +
                                                                                   "&sNumeroImagen=" + "4" +
                                                                                   "&sCodigoEmpresa=" + ((objUsario)Session["usuarios"]).SCodigoEmp +
                                                                                   "&sDeudorGarante=" + "G";
                        */
                        CargaObservaciones(txtNumeroCredito.Text, lblCedulaGarante.Text, "G", out dsOBS, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length == 0)
                        {
                            try
                            {
                                for (int i = 0; i < dsOBS.Tables[0].Rows.Count; i++)
                                {
                                    if (dsOBS.Tables[0].Rows[i]["numero_imagen"].ToString() == "1")
                                    {
                                        txtObsImgGarante1.Text = dsOBS.Tables[0].Rows[i]["observaciones"].ToString();
                                        ImgFotoGarante1.Visible = true;
                                    }

                                    if (dsOBS.Tables[0].Rows[i]["numero_imagen"].ToString() == "2")
                                    {
                                        txtObsImgGarante2.Text = dsOBS.Tables[0].Rows[i]["observaciones"].ToString();
                                        ImgFotoGarante2.Visible = true;
                                    }

                                    if (dsOBS.Tables[0].Rows[i]["numero_imagen"].ToString() == "3")
                                    {
                                        txtObsImgGarante3.Text = dsOBS.Tables[0].Rows[i]["observaciones"].ToString();
                                        ImgFotoGarante3.Visible = true;
                                    }

                                    if (dsOBS.Tables[0].Rows[i]["numero_imagen"].ToString() == "4")
                                    {
                                        txtObsImgGarante4.Text = dsOBS.Tables[0].Rows[i]["observaciones"].ToString();
                                        ImgFotoGarante4.Visible = true;
                                    }
                                }
                            }
                            catch (Exception ex)
                            { }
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
                        grdGarantesInfo.DataSource = null;
                        grdGarantesInfo.DataBind();
                    }

                    //************DATOS CABECERA*******
                    lblNombreUsuario.Text = ds.Tables[0].Rows[0]["nombre_usuario_cred"].ToString();
                    lblFechaCredito.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_credito"].ToString()).ToString("dd/MM/yyyy");
                    //lblHoraCredito.Text = ds.Tables[0].Rows[0][""].ToString();
                    lblAgencia.Text = ds.Tables[0].Rows[0]["sucursal"].ToString();


                    //**********DATOS CONDICIONES DE CREDITO**********
                    lblCapitalSolicitada.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["cant_soli"].ToString()).ToString("###,##0.00");
                    lblPlazo.Text = ds.Tables[0].Rows[0]["num_cuotas"].ToString();
                    lblTasa.Text = ds.Tables[0].Rows[0]["tasa_interes"].ToString() + "%";
                    lblCuota.Text = "$" + ds.Tables[0].Rows[0]["cuota"].ToString();
                    lblTipoTabla.Text = ds.Tables[0].Rows[0]["tipo_tabla"].ToString();
                    lblClasificacion.Text = ds.Tables[0].Rows[0]["descripcion_producto"].ToString();
                    lblTipoFondos.Text = ds.Tables[0].Rows[0]["origen_recursos"].ToString();

                    grdGarantias.DataSource = ds.Tables[1];
                    grdGarantias.DataBind();

                    lblDestino1.Text = ds.Tables[0].Rows[0]["destino_financiero"].ToString();
                    lblObsDestino.Text = ds.Tables[0].Rows[0]["obs"].ToString();
                    lblSectorEconomico.Text = ds.Tables[0].Rows[0]["sector_economico"].ToString();

                    //***************DATOS INFORMACIÓN DEL DEUDOR***************

                    lblNombreDeudor.Text = ds.Tables[2].Rows[0]["nombre_socio"].ToString();
                    lblNombreDeudorImagen.Text = ds.Tables[2].Rows[0]["nombre_socio"].ToString();
                    lblCedulaDeudor.Text = ds.Tables[2].Rows[0]["mcli_numero_id"].ToString();

                    //***********DIRECCION DEUDOR****
                    lblNombreProvincia.Text = ds.Tables[3].Rows[0]["provincia"].ToString();
                    lblNombreCanton.Text = ds.Tables[3].Rows[0]["canton"].ToString();
                    lblNombreCalle.Text = ds.Tables[3].Rows[0]["mcli_numerocasa"].ToString();
                    lblNomCallePrincipal.Text = ds.Tables[3].Rows[0]["mcli_calle_prin"].ToString();
                    lblNomCalleSecundaria.Text = ds.Tables[3].Rows[0]["mcli_calle_secu"].ToString();
                    lblNomtipoVivienda.Text = ds.Tables[3].Rows[0]["residencia"].ToString();

                    //lblValorMueblesElectrodomesticos.Text = ds.Tables[0].Rows[0][""].ToString(); FALTA
                    lblRefObsDomicilio.Text = ds.Tables[3].Rows[0]["mcli_barrio"].ToString();

                    txtObsMotivoOtorCred.Text = ds.Tables[0].Rows[0]["observaciones_in_situ"].ToString();

                    //*************DATOS SITUACION FINACIERA ECONOMICA DEUDOR*******************

                    //*******************
                    //14-03-2024
                    //CODEUDOR

                    string sActivosCodeudor, sPasivosCodeudor, sPatrimonioCodeudor, sIngresosCodeudor, EgresosCodeudor;
                    string codCodeudor = "";
                    DataSet dtCodeudor = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT MAX(CGC.CODIGO_PERSONA_CODEUDOR) CodCodeudor FROM CRED_GARANTIAS_CREDITOS CGC " +
                                                                                                "WHERE CGC.TIPO_CODEUDOR = 'D'" +
                                                                                                "AND CGC.FIRMA_CONY_SOCIO = 'S'" +
                                                                                                "AND CGC.NUMERO_CREDITO = " + txtNumeroCredito.Text, out sError));

                    if (dtCodeudor.Tables[0].Rows.Count > 0 && dtCodeudor.Tables[0].Rows[0]["CodCodeudor"].ToString() != "")
                    {
                        codCodeudor = dtCodeudor.Tables[0].Rows[0]["CodCodeudor"].ToString();

                        DataSet dtFluFinCod = (new clsInformacion((objGeneral)Session["servidor"])).p_FlujoInfoFin(lblCodigoSocio.Text, codCodeudor, out sActivosCodeudor, out sPasivosCodeudor,
                                                                            out sPatrimonioCodeudor, out sIngresosCodeudor, out EgresosCodeudor, out sError);

                        for (int i = 0; i < dtFluFinCod.Tables[0].Rows.Count; i++) dtFluFinCod.Tables[0].Rows[i]["DESCRIPCION"] += " CODEUDOR";
                        for (int i = 0; i < dtFluFinCod.Tables[1].Rows.Count; i++) dtFluFinCod.Tables[1].Rows[i]["DESCRIPCION"] += " CODEUDOR";
                        for (int i = 0; i < dtFluFinCod.Tables[2].Rows.Count; i++) dtFluFinCod.Tables[2].Rows[i]["DESCRIPCION"] += " CODEUDOR";
                        for (int i = 0; i < dtFluFinCod.Tables[3].Rows.Count; i++) dtFluFinCod.Tables[3].Rows[i]["DESCRIPCION"] += " CODEUDOR";
                        //for (int i = 0; i < dtFluFinCod.Tables[3].Rows.Count; i++) dtFluFinCod.Tables[4].Rows[i]["DESCRIPCION"] += " CODEUDOR";

                        ds.Tables[0].Rows[0]["total_activos"] = (Convert.ToDecimal(sActivosCodeudor) + Convert.ToDecimal(ds.Tables[0].Rows[0]["total_activos"].ToString())).ToString();
                        ds.Tables[0].Rows[0]["total_pasivos"] = (Convert.ToDecimal(sPasivosCodeudor) + Convert.ToDecimal(ds.Tables[0].Rows[0]["total_pasivos"].ToString())).ToString();
                        //sPatrimonio = (Convert.ToDecimal(sPatrimonioCodeudor) + Convert.ToDecimal(sPatrimonio)).ToString();
                        ds.Tables[0].Rows[0]["total_ingresos"] = (Convert.ToDecimal(sIngresosCodeudor) + Convert.ToDecimal(ds.Tables[0].Rows[0]["total_ingresos"].ToString())).ToString();
                        ds.Tables[0].Rows[0]["total_egresos"] = (Convert.ToDecimal(EgresosCodeudor) + Convert.ToDecimal(ds.Tables[0].Rows[0]["total_egresos"].ToString())).ToString();

                        dtFluFinCod.Tables[2].Columns["VALOR"].ColumnName = "VALOR_INGRESO";
                        //dtFluFinCod.Tables[3].Columns["VALOR"].ColumnName = "VALOR_EGRESO";

                        ds.Tables[4].Merge(dtFluFinCod.Tables[0]);
                        ds.Tables[5].Merge(dtFluFinCod.Tables[1]);
                        ds.Tables[6].Merge(dtFluFinCod.Tables[2]);
                        ds.Tables[7].Merge(dtFluFinCod.Tables[3]);
                    }

                    grdActivos.DataSource = ds.Tables[4];
                    grdActivos.DataBind();

                    grdPasivos.DataSource = ds.Tables[5];
                    grdPasivos.DataBind();

                    grdIngresos.DataSource = ds.Tables[6];
                    grdIngresos.DataBind();

                    grdEgresos.DataSource = ds.Tables[7];
                    grdEgresos.DataBind();

                    lblTotalActivosDeudor.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["total_activos"].ToString()).ToString("###,##0.00");
                    lblTotalPasivosDeudor.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["total_pasivos"].ToString()).ToString("###,##0.00");
                    lblTotalIngresosDeudor.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["total_ingresos"].ToString()).ToString("###,##0.00");
                    lblTotalEgresosDeudor.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["total_egresos"].ToString()).ToString("###,##0.00");

                    lblPatrimonioDeudor.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["patrimonio"].ToString()).ToString("###,##0.00");
                    lblTotalIngreMenosEgresos.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["ing_menos_egr"].ToString()).ToString("###,##0.00");

                    FiltroDocumentos(lblCodigoSocio.Text, txtNumeroCredito.Text, sCodigoOpcion, sSubCodigo, "0", "C", out sMensajeError, out sEtiqueta);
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

                    /*
                    ImgFotoDeudor1.ImageUrl = "~/ImagenesDeudorGarante.ashx?sNumeroCredito=" + txtNumeroCredito.Text +
                                                                           "&sNumeroIdentificacion=" + lblCedulaDeudor.Text +
                                                                           "&sNumeroImagen=" + "1" +
                                                                           "&sCodigoEmpresa=" + ((objUsario)Session["usuarios"]).SCodigoEmp +
                                                                           "&sDeudorGarante=" + "S";

                    ImgFotoDeudor2.ImageUrl = "~/ImagenesDeudorGarante.ashx?sNumeroCredito=" + txtNumeroCredito.Text +
                                                                           "&sNumeroIdentificacion=" + lblCedulaDeudor.Text +
                                                                           "&sNumeroImagen=" + "2" +
                                                                           "&sCodigoEmpresa=" + ((objUsario)Session["usuarios"]).SCodigoEmp +
                                                                           "&sDeudorGarante=" + "S";

                    ImgFotoDeudor3.ImageUrl = "~/ImagenesDeudorGarante.ashx?sNumeroCredito=" + txtNumeroCredito.Text +
                                                                           "&sNumeroIdentificacion=" + lblCedulaDeudor.Text +
                                                                           "&sNumeroImagen=" + "3" +
                                                                           "&sCodigoEmpresa=" + ((objUsario)Session["usuarios"]).SCodigoEmp +
                                                                           "&sDeudorGarante=" + "S";

                    ImgFotoDeudor4.ImageUrl = "~/ImagenesDeudorGarante.ashx?sNumeroCredito=" + txtNumeroCredito.Text +
                                                                           "&sNumeroIdentificacion=" + lblCedulaDeudor.Text +
                                                                           "&sNumeroImagen=" + "4" +
                                                                           "&sCodigoEmpresa=" + ((objUsario)Session["usuarios"]).SCodigoEmp +
                                                                           "&sDeudorGarante=" + "S";
                    */
                    CargaObservaciones(txtNumeroCredito.Text, lblCedulaDeudor.Text, "S", out dsOBS, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length == 0)
                    {
                        try
                        {
                            for (int i = 0; i < dsOBS.Tables[0].Rows.Count; i++)
                            {
                                if (dsOBS.Tables[0].Rows[i]["numero_imagen"].ToString() == "1")
                                {
                                    txtObsImgDeudor1.Text = dsOBS.Tables[0].Rows[i]["observaciones"].ToString();
                                    ImgFotoDeudor1.Visible = true;
                                }

                                if (dsOBS.Tables[0].Rows[i]["numero_imagen"].ToString() == "2")
                                {
                                    txtObsImgDeudor2.Text = dsOBS.Tables[0].Rows[i]["observaciones"].ToString();
                                    ImgFotoDeudor2.Visible = true;
                                }

                                if (dsOBS.Tables[0].Rows[i]["numero_imagen"].ToString() == "3")
                                {
                                    txtObsImgDeudor3.Text = dsOBS.Tables[0].Rows[i]["observaciones"].ToString();
                                    ImgFotoDeudor3.Visible = true;
                                }

                                if (dsOBS.Tables[0].Rows[i]["numero_imagen"].ToString() == "4")
                                {
                                    txtObsImgDeudor4.Text = dsOBS.Tables[0].Rows[i]["observaciones"].ToString();
                                    ImgFotoDeudor4.Visible = true;
                                }
                            }
                        }
                        catch (Exception ex)
                        { }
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

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS INFORMACIÓN IN SITU", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS INFORMACIÓN IN SITU");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS INFORMACIÓN IN SITU", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS INFORMACIÓN IN SITU");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS INFORMACIÓN IN SITU", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS INFORMACIÓN IN SITU");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdGarantesInfo_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "informacion")
        {
            try
            {
                ImgFotoGarante1.Visible = false;
                ImgFotoGarante2.Visible = false;
                ImgFotoGarante3.Visible = false;
                ImgFotoGarante4.Visible = false;

                txtObsImgGarante1.Text = "";
                txtObsImgGarante2.Text = "";
                txtObsImgGarante3.Text = "";
                txtObsImgGarante4.Text = "";

                DataSet dsOBS = null;
                string sMensajeError, sEtiqueta;

                for (int i = 0; i < grdGarantesInfo.Rows.Count; i++)
                    grdGarantesInfo.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdGarantesInfo.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNombreGarante.Text = ((Label)grdGarantesInfo.Rows[rowNum].FindControl("lblNombreGaranteGRDGAR")).Text;
                lblCodigoSocioGarante.Text = ((Label)grdGarantesInfo.Rows[rowNum].FindControl("lblCodigoGarGRDGAR")).Text;
                lblCedulaGarante.Text = ((Label)grdGarantesInfo.Rows[rowNum].FindControl("lblIdGaranteGRDGAR")).Text;

                InfoAdicionalGarante(lblCodigoSocioGarante.Text, lblCedulaGarante.Text, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                }

                /*
                ImgFotoGarante1.ImageUrl = "~/ImagenesDeudorGarante.ashx?sNumeroCredito=" + txtNumeroCredito.Text +
                                                                           "&sNumeroIdentificacion=" + lblCedulaGarante.Text +
                                                                           "&sNumeroImagen=" + "1" +
                                                                           "&sCodigoEmpresa=" + ((objUsario)Session["usuarios"]).SCodigoEmp +
                                                                           "&sDeudorGarante=" + "G";

                ImgFotoGarante2.ImageUrl = "~/ImagenesDeudorGarante.ashx?sNumeroCredito=" + txtNumeroCredito.Text +
                                                                           "&sNumeroIdentificacion=" + lblCedulaGarante.Text +
                                                                           "&sNumeroImagen=" + "2" +
                                                                           "&sCodigoEmpresa=" + ((objUsario)Session["usuarios"]).SCodigoEmp +
                                                                           "&sDeudorGarante=" + "G";

                ImgFotoGarante3.ImageUrl = "~/ImagenesDeudorGarante.ashx?sNumeroCredito=" + txtNumeroCredito.Text +
                                                                           "&sNumeroIdentificacion=" + lblCedulaGarante.Text +
                                                                           "&sNumeroImagen=" + "3" +
                                                                           "&sCodigoEmpresa=" + ((objUsario)Session["usuarios"]).SCodigoEmp +
                                                                           "&sDeudorGarante=" + "G";

                ImgFotoGarante4.ImageUrl = "~/ImagenesDeudorGarante.ashx?sNumeroCredito=" + txtNumeroCredito.Text +
                                                                           "&sNumeroIdentificacion=" + lblCedulaGarante.Text +
                                                                           "&sNumeroImagen=" + "4" +
                                                                           "&sCodigoEmpresa=" + ((objUsario)Session["usuarios"]).SCodigoEmp +
                                                                           "&sDeudorGarante=" + "G";
                */
                CargaObservaciones(txtNumeroCredito.Text, lblCedulaGarante.Text, "G", out dsOBS, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    try
                    {
                        for (int i = 0; i < dsOBS.Tables[0].Rows.Count; i++)
                        {
                            if (dsOBS.Tables[0].Rows[i]["numero_imagen"].ToString() == "1")
                            {
                                txtObsImgGarante1.Text = dsOBS.Tables[0].Rows[i]["observaciones"].ToString();
                                ImgFotoGarante1.Visible = true;
                            }

                            if (dsOBS.Tables[0].Rows[i]["numero_imagen"].ToString() == "2")
                            {
                                txtObsImgGarante2.Text = dsOBS.Tables[0].Rows[i]["observaciones"].ToString();
                                ImgFotoGarante2.Visible = true;
                            }

                            if (dsOBS.Tables[0].Rows[i]["numero_imagen"].ToString() == "3")
                            {
                                txtObsImgGarante3.Text = dsOBS.Tables[0].Rows[i]["observaciones"].ToString();
                                ImgFotoGarante3.Visible = true;
                            }

                            if (dsOBS.Tables[0].Rows[i]["numero_imagen"].ToString() == "4")
                            {
                                txtObsImgGarante4.Text = dsOBS.Tables[0].Rows[i]["observaciones"].ToString();
                                ImgFotoGarante4.Visible = true;
                            }
                        }
                    }
                    catch (Exception ex)
                    { }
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACIÓN ADICIONAL GARANTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACIÓN ADICIONAL GARANTE");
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

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtNumeroCredito.Text.Length == 0 || lblCodigoSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede guardar las imagenes debido a que no existe el número de crédito o no existe el código del socio...");
                return;
            }


            DataTable dt = new DataTable();

            DataColumn colum1 = dt.Columns.Add("num_iden_soc_gar");
            DataColumn colum2 = dt.Columns.Add("imagen", typeof(byte[]));
            DataColumn colum3 = dt.Columns.Add("nombre_archivo");
            DataColumn colum4 = dt.Columns.Add("observaciones");
            DataColumn colum5 = dt.Columns.Add("numero_imagen");

            if (fuFotoDeudor1.HasFile)
            {
                using (BinaryReader reader1 = new BinaryReader(fuFotoDeudor1.PostedFile.InputStream))
                {
                    byte[] image1 = reader1.ReadBytes(fuFotoDeudor1.PostedFile.ContentLength);

                    DataRow dr = dt.NewRow();
                    dr["num_iden_soc_gar"] = lblCedulaDeudor.Text;
                    dr["imagen"] = image1;
                    dr["nombre_archivo"] = fuFotoDeudor1.FileName;
                    dr["observaciones"] = txtObsImgDeudor1.Text;
                    dr["numero_imagen"] = "1";

                    dt.Rows.Add(dr);

                    ImgFotoDeudor1.Visible = true;
                }
            }

            if (fuFotoDeudor2.HasFile)
            {
                using (BinaryReader reader2 = new BinaryReader(fuFotoDeudor2.PostedFile.InputStream))
                {
                    byte[] image2 = reader2.ReadBytes(fuFotoDeudor2.PostedFile.ContentLength);

                    DataRow dr = dt.NewRow();
                    dr["num_iden_soc_gar"] = lblCedulaDeudor.Text;
                    dr["imagen"] = image2;
                    dr["nombre_archivo"] = fuFotoDeudor2.FileName;
                    dr["observaciones"] = txtObsImgDeudor2.Text;
                    dr["numero_imagen"] = "2";

                    dt.Rows.Add(dr);

                    ImgFotoDeudor2.Visible = true;
                }
            }

            if (fuFotoDeudor3.HasFile)
            {
                using (BinaryReader reader3 = new BinaryReader(fuFotoDeudor3.PostedFile.InputStream))
                {
                    byte[] image3 = reader3.ReadBytes(fuFotoDeudor3.PostedFile.ContentLength);

                    DataRow dr = dt.NewRow();
                    dr["num_iden_soc_gar"] = lblCedulaDeudor.Text;
                    dr["imagen"] = image3;
                    dr["nombre_archivo"] = fuFotoDeudor3.FileName;
                    dr["observaciones"] = txtObsImgDeudor3.Text;
                    dr["numero_imagen"] = "3";

                    dt.Rows.Add(dr);

                    ImgFotoDeudor3.Visible = true;
                }
            }

            if (fuFotoDeudor4.HasFile)
            {
                using (BinaryReader reader4 = new BinaryReader(fuFotoDeudor4.PostedFile.InputStream))
                {
                    byte[] image4 = reader4.ReadBytes(fuFotoDeudor4.PostedFile.ContentLength);

                    DataRow dr = dt.NewRow();
                    dr["num_iden_soc_gar"] = lblCedulaDeudor.Text;
                    dr["imagen"] = image4;
                    dr["nombre_archivo"] = fuFotoDeudor4.FileName;
                    dr["observaciones"] = txtObsImgDeudor4.Text;
                    dr["numero_imagen"] = "4";

                    dt.Rows.Add(dr);

                    ImgFotoDeudor4.Visible = true;
                }
            }

            string sMensajeError, sEtiqueta;

            GuardarImagenes(txtNumeroCredito.Text, lblCodigoSocio.Text, "0", "S", txtObsMotivoOtorCred.Text, "GRABAR", dt,
                            out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                OKMessageBox1.ShowMessage("Las Imagenes se Guardaron Exitosamente...");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR IMAGENES DEUDOR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR IMAGENES DEUDOR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnGuardarImagenGarante_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtNumeroCredito.Text.Length == 0 || lblCodigoSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede guardar la imagenes del garante porque no existe el número de crédito...");
                return;
            }

            if (lblCodigoSocioGarante.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Para guardar las imagenes tiene que seleccionar al garante...");
                return;
            }


            DataTable dt = new DataTable();

            DataColumn colum1 = dt.Columns.Add("num_iden_soc_gar");
            DataColumn colum2 = dt.Columns.Add("imagen", typeof(byte[]));
            DataColumn colum3 = dt.Columns.Add("nombre_archivo");
            DataColumn colum4 = dt.Columns.Add("observaciones");
            DataColumn colum5 = dt.Columns.Add("numero_imagen");

            if (fuFotoGarante1.HasFile)
            {
                using (BinaryReader reader1 = new BinaryReader(fuFotoGarante1.PostedFile.InputStream))
                {
                    byte[] image1 = reader1.ReadBytes(fuFotoGarante1.PostedFile.ContentLength);

                    DataRow dr = dt.NewRow();
                    dr["num_iden_soc_gar"] = lblCedulaGarante.Text;
                    dr["imagen"] = image1;
                    dr["nombre_archivo"] = fuFotoGarante1.FileName;
                    dr["observaciones"] = txtObsImgGarante1.Text;
                    dr["numero_imagen"] = "1";

                    dt.Rows.Add(dr);

                    ImgFotoGarante1.Visible = true;
                }
            }

            if (fuFotoGarante2.HasFile)
            {
                using (BinaryReader reader2 = new BinaryReader(fuFotoGarante2.PostedFile.InputStream))
                {
                    byte[] image2 = reader2.ReadBytes(fuFotoGarante2.PostedFile.ContentLength);

                    DataRow dr = dt.NewRow();
                    dr["num_iden_soc_gar"] = lblCedulaGarante.Text;
                    dr["imagen"] = image2;
                    dr["nombre_archivo"] = fuFotoGarante2.FileName;
                    dr["observaciones"] = txtObsImgGarante2.Text;
                    dr["numero_imagen"] = "2";

                    dt.Rows.Add(dr);

                    ImgFotoGarante2.Visible = true;
                }
            }

            if (fuFotoGarante3.HasFile)
            {
                using (BinaryReader reader3 = new BinaryReader(fuFotoGarante3.PostedFile.InputStream))
                {
                    byte[] image3 = reader3.ReadBytes(fuFotoGarante3.PostedFile.ContentLength);

                    DataRow dr = dt.NewRow();
                    dr["num_iden_soc_gar"] = lblCedulaGarante.Text;
                    dr["imagen"] = image3;
                    dr["nombre_archivo"] = fuFotoGarante3.FileName;
                    dr["observaciones"] = txtObsImgGarante3.Text;
                    dr["numero_imagen"] = "3";

                    dt.Rows.Add(dr);

                    ImgFotoGarante3.Visible = true;
                }
            }

            if (fuFotoGarante4.HasFile)
            {
                using (BinaryReader reader4 = new BinaryReader(fuFotoGarante4.PostedFile.InputStream))
                {
                    byte[] image4 = reader4.ReadBytes(fuFotoGarante4.PostedFile.ContentLength);

                    DataRow dr = dt.NewRow();
                    dr["num_iden_soc_gar"] = lblCedulaGarante.Text;
                    dr["imagen"] = image4;
                    dr["nombre_archivo"] = fuFotoGarante4.FileName;
                    dr["observaciones"] = txtObsImgGarante4.Text;
                    dr["numero_imagen"] = "4";

                    dt.Rows.Add(dr);

                    ImgFotoGarante4.Visible = true;
                }
            }

            string sMensajeError, sEtiqueta;

            GuardarImagenes(txtNumeroCredito.Text, lblCodigoSocio.Text, lblCodigoSocioGarante.Text, "G", "", "GRABAR", dt,
                            out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                OKMessageBox1.ShowMessage("Las Imagenes se Guardaron Exitosamente...");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR IMAGENES GARANTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR IMAGENES GARANTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnEliminaIMG1_Click(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;

            DataTable dt = new DataTable();

            DataColumn colum1 = dt.Columns.Add("num_iden_soc_gar");
            DataColumn colum2 = dt.Columns.Add("imagen", typeof(byte[]));
            DataColumn colum3 = dt.Columns.Add("nombre_archivo");
            DataColumn colum4 = dt.Columns.Add("observaciones");
            DataColumn colum5 = dt.Columns.Add("numero_imagen");

            if (lblCedulaDeudor.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la cédula del socio...");
                return;
            }

            if (txtNumeroCredito.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No  existe el número de crédito...");
                return;
            }

            if (lblCodigoSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del socio...");
                return;
            }

            DataRow dr = dt.NewRow();
            dr["num_iden_soc_gar"] = lblCedulaDeudor.Text;
            dr["imagen"] = null;
            dr["nombre_archivo"] = "";
            dr["observaciones"] = "";
            dr["numero_imagen"] = "1";

            dt.Rows.Add(dr);

            GuardarImagenes(txtNumeroCredito.Text, lblCodigoSocio.Text, "0", "S", txtObsMotivoOtorCred.Text, "ELIMINAR", dt,
                            out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                txtNumeroCredito_TextChanged(null, null);
                OKMessageBox1.ShowMessage("La Imagen se Elimino Exitosamente...");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR IMAGEN 1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR IMAGEN 1");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnEliminaIMG2_Click(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;

            DataTable dt = new DataTable();

            DataColumn colum1 = dt.Columns.Add("num_iden_soc_gar");
            DataColumn colum2 = dt.Columns.Add("imagen", typeof(byte[]));
            DataColumn colum3 = dt.Columns.Add("nombre_archivo");
            DataColumn colum4 = dt.Columns.Add("observaciones");
            DataColumn colum5 = dt.Columns.Add("numero_imagen");

            if (lblCedulaDeudor.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la cédula del socio...");
                return;
            }

            if (txtNumeroCredito.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No  existe el número de crédito...");
                return;
            }

            if (lblCodigoSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del socio...");
                return;
            }

            DataRow dr = dt.NewRow();
            dr["num_iden_soc_gar"] = lblCedulaDeudor.Text;
            dr["imagen"] = null;
            dr["nombre_archivo"] = "";
            dr["observaciones"] = "";
            dr["numero_imagen"] = "2";

            dt.Rows.Add(dr);

            GuardarImagenes(txtNumeroCredito.Text, lblCodigoSocio.Text, "0", "S", txtObsMotivoOtorCred.Text, "ELIMINAR", dt,
                            out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                txtNumeroCredito_TextChanged(null, null);
                OKMessageBox1.ShowMessage("La Imagen se Elimino Exitosamente...");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR IMAGEN 2", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR IMAGEN 2");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnEliminaIMG3_Click(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;

            DataTable dt = new DataTable();

            DataColumn colum1 = dt.Columns.Add("num_iden_soc_gar");
            DataColumn colum2 = dt.Columns.Add("imagen", typeof(byte[]));
            DataColumn colum3 = dt.Columns.Add("nombre_archivo");
            DataColumn colum4 = dt.Columns.Add("observaciones");
            DataColumn colum5 = dt.Columns.Add("numero_imagen");

            if (lblCedulaDeudor.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la cédula del socio...");
                return;
            }

            if (txtNumeroCredito.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No  existe el número de crédito...");
                return;
            }

            if (lblCodigoSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del socio...");
                return;
            }

            DataRow dr = dt.NewRow();
            dr["num_iden_soc_gar"] = lblCedulaDeudor.Text;
            dr["imagen"] = null;
            dr["nombre_archivo"] = "";
            dr["observaciones"] = "";
            dr["numero_imagen"] = "3";

            dt.Rows.Add(dr);

            GuardarImagenes(txtNumeroCredito.Text, lblCodigoSocio.Text, "0", "S", txtObsMotivoOtorCred.Text, "ELIMINAR", dt,
                            out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                txtNumeroCredito_TextChanged(null, null);
                OKMessageBox1.ShowMessage("La Imagen se Elimino Exitosamente...");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR IMAGEN 3", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR IMAGEN 3");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnEliminaIMG4_Click(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;

            DataTable dt = new DataTable();

            DataColumn colum1 = dt.Columns.Add("num_iden_soc_gar");
            DataColumn colum2 = dt.Columns.Add("imagen", typeof(byte[]));
            DataColumn colum3 = dt.Columns.Add("nombre_archivo");
            DataColumn colum4 = dt.Columns.Add("observaciones");
            DataColumn colum5 = dt.Columns.Add("numero_imagen");

            if (lblCedulaDeudor.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la cédula del socio...");
                return;
            }

            if (txtNumeroCredito.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No  existe el número de crédito...");
                return;
            }

            if (lblCodigoSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del socio...");
                return;
            }

            DataRow dr = dt.NewRow();
            dr["num_iden_soc_gar"] = lblCedulaDeudor.Text;
            dr["imagen"] = null;
            dr["nombre_archivo"] = "";
            dr["observaciones"] = "";
            dr["numero_imagen"] = "4";

            dt.Rows.Add(dr);

            GuardarImagenes(txtNumeroCredito.Text, lblCodigoSocio.Text, "0", "S", txtObsMotivoOtorCred.Text, "ELIMINAR", dt,
                            out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                txtNumeroCredito_TextChanged(null, null);
                OKMessageBox1.ShowMessage("La Imagen se Elimino Exitosamente...");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR IMAGEN 2", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR IMAGEN 2");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnEliminarIMGGar1_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        try
        {
            DataTable dt = new DataTable();

            DataColumn colum1 = dt.Columns.Add("num_iden_soc_gar");
            DataColumn colum2 = dt.Columns.Add("imagen", typeof(byte[]));
            DataColumn colum3 = dt.Columns.Add("nombre_archivo");
            DataColumn colum4 = dt.Columns.Add("observaciones");
            DataColumn colum5 = dt.Columns.Add("numero_imagen");

            if (lblCedulaGarante.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la cédula del Garante...");
                return;
            }

            if (txtNumeroCredito.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No  existe el número de crédito...");
                return;
            }

            if (lblCodigoSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del socio...");
                return;
            }

            DataRow dr = dt.NewRow();
            dr["num_iden_soc_gar"] = lblCedulaGarante.Text;
            dr["imagen"] = null;
            dr["nombre_archivo"] = "";
            dr["observaciones"] = "";
            dr["numero_imagen"] = "1";

            dt.Rows.Add(dr);

            GuardarImagenes(txtNumeroCredito.Text, lblCodigoSocio.Text, lblCodigoSocioGarante.Text, "G", "", "ELIMINAR", dt,
                                out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                RecargaImagenesGarantes();
                OKMessageBox1.ShowMessage("La Imagen se Elimino Exitosamente...");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR IMAGEN 1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR IMAGEN 1");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnEliminarIMGGar2_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        try
        {
            DataTable dt = new DataTable();

            DataColumn colum1 = dt.Columns.Add("num_iden_soc_gar");
            DataColumn colum2 = dt.Columns.Add("imagen", typeof(byte[]));
            DataColumn colum3 = dt.Columns.Add("nombre_archivo");
            DataColumn colum4 = dt.Columns.Add("observaciones");
            DataColumn colum5 = dt.Columns.Add("numero_imagen");

            if (lblCedulaGarante.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la cédula del Garante...");
                return;
            }

            if (txtNumeroCredito.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No  existe el número de crédito...");
                return;
            }

            if (lblCodigoSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del socio...");
                return;
            }

            DataRow dr = dt.NewRow();
            dr["num_iden_soc_gar"] = lblCedulaGarante.Text;
            dr["imagen"] = null;
            dr["nombre_archivo"] = "";
            dr["observaciones"] = "";
            dr["numero_imagen"] = "2";

            dt.Rows.Add(dr);

            GuardarImagenes(txtNumeroCredito.Text, lblCodigoSocio.Text, lblCodigoSocioGarante.Text, "G", "", "ELIMINAR", dt,
                                out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                RecargaImagenesGarantes();
                OKMessageBox1.ShowMessage("La Imagen se Elimino Exitosamente...");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR IMAGEN 2", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR IMAGEN 2");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnEliminarIMGGar3_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        try
        {
            DataTable dt = new DataTable();

            DataColumn colum1 = dt.Columns.Add("num_iden_soc_gar");
            DataColumn colum2 = dt.Columns.Add("imagen", typeof(byte[]));
            DataColumn colum3 = dt.Columns.Add("nombre_archivo");
            DataColumn colum4 = dt.Columns.Add("observaciones");
            DataColumn colum5 = dt.Columns.Add("numero_imagen");

            if (lblCedulaGarante.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la cédula del Garante...");
                return;
            }

            if (txtNumeroCredito.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No  existe el número de crédito...");
                return;
            }

            if (lblCodigoSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del socio...");
                return;
            }

            DataRow dr = dt.NewRow();
            dr["num_iden_soc_gar"] = lblCedulaGarante.Text;
            dr["imagen"] = null;
            dr["nombre_archivo"] = "";
            dr["observaciones"] = "";
            dr["numero_imagen"] = "3";

            dt.Rows.Add(dr);

            GuardarImagenes(txtNumeroCredito.Text, lblCodigoSocio.Text, lblCodigoSocioGarante.Text, "G", "", "ELIMINAR", dt,
                                out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                RecargaImagenesGarantes();
                OKMessageBox1.ShowMessage("La Imagen se Elimino Exitosamente...");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR IMAGEN 3", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR IMAGEN 3");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnEliminarIMGGar4_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        try
        {
            DataTable dt = new DataTable();

            DataColumn colum1 = dt.Columns.Add("num_iden_soc_gar");
            DataColumn colum2 = dt.Columns.Add("imagen", typeof(byte[]));
            DataColumn colum3 = dt.Columns.Add("nombre_archivo");
            DataColumn colum4 = dt.Columns.Add("observaciones");
            DataColumn colum5 = dt.Columns.Add("numero_imagen");

            if (lblCedulaGarante.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la cédula del Garante...");
                return;
            }

            if (txtNumeroCredito.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No  existe el número de crédito...");
                return;
            }

            if (lblCodigoSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del socio...");
                return;
            }

            DataRow dr = dt.NewRow();
            dr["num_iden_soc_gar"] = lblCedulaGarante.Text;
            dr["imagen"] = null;
            dr["nombre_archivo"] = "";
            dr["observaciones"] = "";
            dr["numero_imagen"] = "4";

            dt.Rows.Add(dr);

            GuardarImagenes(txtNumeroCredito.Text, lblCodigoSocio.Text, lblCodigoSocioGarante.Text, "G", "", "ELIMINAR", dt,
                                out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                RecargaImagenesGarantes();
                OKMessageBox1.ShowMessage("La Imagen se Elimino Exitosamente...");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR IMAGEN 4", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR IMAGEN 4");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnGuardarObsInSitu_Click(object sender, EventArgs e)
    {
        string sMensaje;
        try
        {
            if (txtNumeroCredito.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede guardar las observaciones por que no existe el número de crédito...");
                return;
            }

            if (txtObsMotivoOtorCred.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones para guardar...");
                return;
            }

            if ((new clsInformacionInSitu((objGeneral)Session["servidor"])).GrabarObservacionesInsitu(txtNumeroCredito.Text, txtObsMotivoOtorCred.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                            ((objUsario)Session["usuarios"]).SNombreMaquina, out sMensaje, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    txtNumeroCredito_TextChanged(null, null);
                    OKMessageBox1.ShowMessage(sMensaje);
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR OBSERVACIONES IN SITU", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: GUARDAR OBSERVACIONES IN SITU");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR OBSERVACIONES IN SITU", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: GUARDAR OBSERVACIONES IN SITU");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR OBSERVACIONES IN SITU", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR OBSERVACIONES IN SITU");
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
        Response.Redirect("InformeVerificacionInSitu.aspx");
    }
}