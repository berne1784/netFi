using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCaja;
using ClosedXML.Excel;
using Ionic.Zip;
using iTextSharp.text;
using iTextSharp.text.pdf;
using CapaDeValidacion;
using Org.BouncyCastle.Pkcs;
using Org.BouncyCastle.Crypto.Parameters;
using iTextSharp.text.pdf.security;
using iTextSharp.text.pdf.parser;
using Org.BouncyCastle.X509;

public partial class Caja_CajaConfirmacionDPFDesmaterializado : System.Web.UI.Page
{
    r2d2 r = new r2d2();
    const string CODIGOOPCION = "C_DPF_DEMATERIALIZADO_CON";
    string sPV_Error, sError, sMensajeError, sEtiqueta, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "C_DPF_DEMATERIALIZADO_CON";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            TabContainer1.ActiveTabIndex = 0;

            divUsuariosFirma.Visible = false;
            divFirmaReportes.Visible = false;
            divConfirmacion.Visible = true;
            divbtnRegFirmaReporte.Visible = false;


            txtFechaIniRep.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinRep.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFecIniBusqueda.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFecFinBusqueda.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            ddlTipoReporte_SelectedIndexChanged(null, null);
            rblTipoBusqueda_SelectedIndexChanged(null, null);

            usuarioFirma(out sMensajeError, out sEtiqueta);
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

    private void usuarioFirma(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).listaUsuariosCertificados("US", "-1", CODIGOOPCION, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    ddlUsuariosFirmas.DataValueField = "codigo_usuario";
                    ddlUsuariosFirmas.DataTextField = "nombre_usuario";

                    ddlUsuariosFirmas.DataSource = ds.Tables[0];
                    ddlUsuariosFirmas.DataBind();

                    ddlUsuariosFirmaReportes.DataValueField = "codigo_usuario";
                    ddlUsuariosFirmaReportes.DataTextField = "nombre_usuario";

                    ddlUsuariosFirmaReportes.DataSource = ds.Tables[0];
                    ddlUsuariosFirmaReportes.DataBind();

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        if (((objUsario)Session["usuarios"]).SCodigoUser == ds.Tables[0].Rows[i]["codigo_usuario"].ToString())
                        {
                            divUsuariosFirma.Visible = true;
                            divFirmaReportes.Visible = true;
                            divConfirmacion.Visible = false;
                            divbtnRegFirmaReporte.Visible = true;

                            ddlUsuariosFirmaReportes.SelectedValue = ((objUsario)Session["usuarios"]).SCodigoUser;
                            ddlUsuariosFirmas.SelectedValue = ((objUsario)Session["usuarios"]).SCodigoUser;
                            break;
                        }
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA USUARIO";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA USUARIO";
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

            sEtiqueta = "Exception : LISTA USUARIO";
            sMensajeError = "Ha ocurrido un error al momento de recuperar la Información" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void _recuperaCertificados(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sParamNumeric = "";
        try
        {
            if (rblTipoBusqueda.SelectedValue == "SC")
                sParamNumeric = txtFiltro.Text;

            if (rblTipoBusqueda.SelectedValue == "CP")
                sParamNumeric = txtCodigoPlazo.Text;


            DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).listaDPFDematerializado(((objUsario)Session["usuarios"]).SCodigoEmp, rblTipoBusqueda.SelectedValue,
                                                                    txtFiltro.Text, sParamNumeric.Length == 0 ? "0" : sParamNumeric, TxtFechaInicial.Text, txtFechaFinal.Text, "R",
                                                                    out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdCertificados.DataSource = ds.Tables[0];
                    grdCertificados.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA CERTIFICADOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CERTIFICADOS";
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

            sEtiqueta = "Exception : LISTA CERTIFICADOS";
            sMensajeError = "Ha ocurrido un error al momento de recuperar la Información" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtFiltro.Text = "";
        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtCodigoPlazo.Text = "";

        divSocio.Visible = false;
        pnlFechas.Visible = false;
        divCodigoPlazo.Visible = false;

        if (rblTipoBusqueda.SelectedValue == "SN" || rblTipoBusqueda.SelectedValue == "SC" || rblTipoBusqueda.SelectedValue == "SI")
            divSocio.Visible = true;

        if (rblTipoBusqueda.SelectedValue == "FE")
            pnlFechas.Visible = true;

        if (rblTipoBusqueda.SelectedValue == "CP")
            divCodigoPlazo.Visible = true;
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        _recuperaCertificados(out sMensajeError, out sEtiqueta);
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

    protected void btnConfirmar_Click(object sender, EventArgs e)
    {
        string sDevCodigoPlazo, sDevNumCert, sOUTLicitud, sMensajeError = "";

        try
        {
            for (int i = 0; i < grdCertificados.Rows.Count; i++)
            {
                if (((CheckBox)grdCertificados.Rows[i].FindControl("chkSeleccionaPend")).Checked == true)
                {
                    if ((new clsCertificados((objGeneral)Session["servidor"])).GrabarCertificadoLargoPlazo(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                    ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, "1",
                                                    ((Label)grdCertificados.Rows[i].FindControl("lblCodigoActividadFinanGRDCER")).Text, ((Label)grdCertificados.Rows[i].FindControl("lblCodigoProductoGRDCER")).Text, "1",
                                                    ((Label)grdCertificados.Rows[i].FindControl("lblCodigoSocioGRDCER")).Text, ((Label)grdCertificados.Rows[i].FindControl("lblCodigoProdCuentaGRDCER")).Text,
                                                    ((Label)grdCertificados.Rows[i].FindControl("lblNumeroCuentaGRDCER")).Text,
                                                    ((objUsario)Session["usuarios"]).SCodigoUser, ((Label)grdCertificados.Rows[i].FindControl("lblCapitalGRDCER")).Text,
                                                    ((Label)grdCertificados.Rows[i].FindControl("lblDiasPlazoGRDCER")).Text, ((Label)grdCertificados.Rows[i].FindControl("lblTasaInteresGRDCER")).Text,
                                                    ((Label)grdCertificados.Rows[i].FindControl("lblTasaInteresGRDCER")).Text, ((Label)grdCertificados.Rows[i].FindControl("lblTieneRetencioGRDCER")).Text,
                                                    ((Label)grdCertificados.Rows[i].FindControl("lblRenovacionGRDCER")).Text, ((Label)grdCertificados.Rows[i].FindControl("lblFormaPagoInteresGRDCER")).Text,
                                                    ((objUsario)Session["usuarios"]).SNombreMaquina, ((Label)grdCertificados.Rows[i].FindControl("lblCodigoUsuAsesorGRDCER")).Text,
                                                    ((Label)grdCertificados.Rows[i].FindControl("lblPorceImpRentaGRDCER")).Text, "0",
                                                    ((TextBox)grdCertificados.Rows[i].FindControl("txtObservacionesGRDCER")).Text, ((Label)grdCertificados.Rows[i].FindControl("lblTipoPolizaGRDCER")).Text,
                                                    ((Label)grdCertificados.Rows[i].FindControl("lblPolizaRenovadaGRDCER")).Text, null, null, ((Label)grdCertificados.Rows[i].FindControl("lblCodigoPlazoGRDCER")).Text,
                                                    ((Label)grdCertificados.Rows[i].FindControl("lblNumeroCertificadoGRDCER")).Text, "99", "D", "A",
                                                    out sDevCodigoPlazo, out sDevNumCert, out sOUTLicitud, out sPV_Error, out sError))
                    {
                        if (sPV_Error.Length != 0)
                        {
                            sMensajeError = sMensajeError + " Código Plazo: " + ((Label)grdCertificados.Rows[i].FindControl("lblCodigoPlazoGRDCER")).Text +
                                                            " Socio:" + ((Label)grdCertificados.Rows[i].FindControl("lblCodigoSocioGRDCER")).Text + " " +
                                                                        ((Label)grdCertificados.Rows[i].FindControl("lblNombreSocioGRDCER")).Text +
                                                            " MENSAJE BD GUARDAR: " + sPV_Error + "<br>";
                        }
                    }
                    else
                    {
                        sMensajeError = sMensajeError + " Código Plazo: " + ((Label)grdCertificados.Rows[i].FindControl("lblCodigoPlazoGRDCER")).Text +
                                                        " Socio:" + ((Label)grdCertificados.Rows[i].FindControl("lblCodigoSocioGRDCER")).Text + " " +
                                                                    ((Label)grdCertificados.Rows[i].FindControl("lblNombreSocioGRDCER")).Text +
                                                        " ERROR GUARDAR: " + sError + "<br>";
                    }
                }
            }

            if (sMensajeError.Length == 0)
                OKMessageBox1.ShowMessage("Los certificados se procesaron exitosamente.");
            else
            {
                OKMessageBox1.ShowMessage("Algunos certificados no se procesaron, por favor verifique la información.<br>" +
                                           sMensajeError);
                btnBuscar_Click(null, null);
                /*(new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CERTIFICADOS NO PROSESADOS", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CERTIFICADOS NO PROSESADOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }*/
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnRechazar_Click(object sender, EventArgs e)
    {
        string sMensajeError = "";

        try
        {
            for (int i = 0; i < grdCertificados.Rows.Count; i++)
            {
                if (((CheckBox)grdCertificados.Rows[i].FindControl("chkSeleccionaPend")).Checked == true)
                {
                    if ((new clsCaja((objGeneral)Session["servidor"])).confirmaNegarDPFDesma(((Label)grdCertificados.Rows[i].FindControl("lblCodigoPlazoGRDCER")).Text,
                                                                        ((TextBox)grdCertificados.Rows[i].FindControl("txtObservacionesGRDCER")).Text, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                        ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                        ((objUsario)Session["usuarios"]).SNombreMaquina, ((objUsario)Session["usuarios"]).SCodigoUser, "N", out sPV_Error, out sError))
                    {
                        if (sPV_Error.Length != 0)
                        {
                            sMensajeError = sMensajeError + " Código Plazo: " + ((Label)grdCertificados.Rows[i].FindControl("lblCodigoPlazoGRDCER")).Text +
                                                            " Socio:" + ((Label)grdCertificados.Rows[i].FindControl("lblCodigoSocioGRDCER")).Text + " " +
                                                                        ((Label)grdCertificados.Rows[i].FindControl("lblNombreSocioGRDCER")).Text +
                                                            " MENSAJE BD GUARDAR: " + sPV_Error + "<br>";
                        }
                    }
                    else
                    {
                        sMensajeError = sMensajeError + " Código Plazo: " + ((Label)grdCertificados.Rows[i].FindControl("lblCodigoPlazoGRDCER")).Text +
                                                        " Socio:" + ((Label)grdCertificados.Rows[i].FindControl("lblCodigoSocioGRDCER")).Text + " " +
                                                                    ((Label)grdCertificados.Rows[i].FindControl("lblNombreSocioGRDCER")).Text +
                                                        " ERROR GUARDAR: " + sError + "<br>";
                    }
                }
            }

            if (sMensajeError.Length == 0)

                OKMessageBox1.ShowMessage("Los certificados se procesaron exitosamente.");
            else
            {
                OKMessageBox1.ShowMessage("Algunos certificados no se anularon, por favor verifique la información.<br>" +
                                           sMensajeError);

                btnBuscar_Click(null, null);
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CERTIFICADOS NO ANULADOS", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                /*if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CERTIFICADOS NO ANULADOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }*/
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    #region IMPRESION PERSONA JURIDICA
    private void impresionJuridica(string sImprime, string sCodigoSocio, string sCodigoPlazo, out string sNombreArchvioOUT, out string sRutaPDF, out string sMensajeError, out string sEtiqueta)
    {
        string sCodigoUsuFirma = "";
        sEtiqueta = "";
        sMensajeError = "";
        sRutaPDF = "";
        sNombreArchvioOUT = "";

        DataSet ds;

        try
        {
            if (divUsuariosFirma.Visible == true)
                sCodigoUsuFirma = ddlUsuariosFirmas.SelectedValue;
            else
                sCodigoUsuFirma = "-1";

            ds = (new clsCaja((objGeneral)Session["servidor"])).datosImpresionDPFDesmaDoc(sCodigoSocio, ((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoPlazo, sCodigoUsuFirma, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : DATOS IMPRESION";
                    sMensajeError = sPV_Error;
                    return;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS IMPRESION";
                sMensajeError = sError;
                return;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : DATOS IMPRESION";
            sMensajeError = "" + ex;
            return;
        }

        try
        {
            sNombreArchvioOUT = System.DateTime.Now.ToString("dd-MM-yyyy") + "_" + ds.Tables[0].Rows[0]["nombre_socio"].ToString() + "_" + DateTime.Now.Ticks + "F.pdf";

            string fic = r.pathTemp + @"temp\" + sNombreArchvioOUT;
            sRutaPDF = fic;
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

            PdfContentByte cb = writer.DirectContent;

            try
            {
                Font TituloNomEmpresa = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font letraCod = FontFactory.GetFont(FontFactory.TIMES, 7, Font.BOLD);

                PdfPTable tcab = new PdfPTable(1);
                tcab.WidthPercentage = 100;
                tcab.TotalWidth = page.Width - 120;
                tcab.HorizontalAlignment = 0;
                float[] widthstcab = new float[] { .3f };
                tcab.SetWidths(widthstcab);
                tcab.SpacingBefore = 10f;

                /*PdfPCell celd2 = new PdfPCell(new Phrase("COOPERATIVA DE AHORRO Y CRÉDITO CREA LTDA.", letravalor));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab.AddCell(celd2);*/

                PdfPCell celd3 = new PdfPCell(new Phrase("FORMULARIO ÚNICO PARA SOLICITAR LA CREACIÓN DE SUBCUENTAS DE VALOR EN EL DCV - BCE", letravalor));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab.AddCell(celd3);

                //-----

                //----

                PdfPTable tCod = new PdfPTable(1);
                tCod.WidthPercentage = 100;
                tCod.TotalWidth = page.Width - 120;
                tCod.HorizontalAlignment = 0;
                float[] widthstCod = new float[] { .3f };
                tCod.SetWidths(widthstCod);
                tCod.SpacingBefore = 10f;

                PdfPCell celCO1 = new PdfPCell(new Phrase("Código: F-DNDCV-002", letraCod));
                celCO1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celCO1.HorizontalAlignment = Element.ALIGN_LEFT;
                tCod.AddCell(celCO1);

                PdfPCell celCO2 = new PdfPCell(new Phrase("Fecha de vigencia: 28/11/2019", letraCod));
                celCO2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celCO2.HorizontalAlignment = Element.ALIGN_LEFT;
                tCod.AddCell(celCO2);

                PdfPCell celCO3 = new PdfPCell(new Phrase("Versión: 2.0", letraCod));
                celCO3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celCO3.HorizontalAlignment = Element.ALIGN_LEFT;
                tCod.AddCell(celCO3);
                //--

                //--
                PdfPTable tTabCaja = new PdfPTable(1);
                tTabCaja.WidthPercentage = 100;
                tTabCaja.TotalWidth = page.Width - 120;
                tTabCaja.HorizontalAlignment = 0;
                float[] widthstTabCaja = new float[] { .3f };
                tTabCaja.SetWidths(widthstTabCaja);
                //--

                //--
                PdfPCell celTabCa = new PdfPCell(tCod);
                celTabCa.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celTabCa.HorizontalAlignment = Element.ALIGN_CENTER;
                tTabCaja.AddCell(celTabCa);

                //-----

                //-----

                PdfPTable tCaja = new PdfPTable(2);
                tCaja.WidthPercentage = 100;
                tCaja.TotalWidth = page.Width - 120;
                tCaja.HorizontalAlignment = 0;
                float[] widthstCaja = new float[] { .3f, .07f };
                tCaja.SetWidths(widthstCaja);
                tCaja.SpacingBefore = 10f;

                PdfPCell celC1 = new PdfPCell(tcab);
                celC1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celC1.HorizontalAlignment = Element.ALIGN_CENTER;
                celC1.Padding = 2;
                tCaja.AddCell(celC1);

                PdfPCell celC2 = new PdfPCell(tTabCaja);
                celC2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celC2.HorizontalAlignment = Element.ALIGN_CENTER;
                celC2.Padding = 2;
                tCaja.AddCell(celC2);

                Doc.Add(tCaja);
            }
            catch (Exception ex)
            {
                sEtiqueta = "Exception : DATOS EMPRESA";
                sMensajeError = "" + ex;
                return;
            }

            try
            {
                Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font letras = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                PdfPTable tcab1 = new PdfPTable(4);
                tcab1.WidthPercentage = 100;
                tcab1.TotalWidth = page.Width - 120;
                tcab1.HorizontalAlignment = 0;
                float[] widthstcab1 = new float[] { .3f, .2f, .2f, .2f };
                tcab1.SetWidths(widthstcab1);
                tcab1.SpacingBefore = 10f;

                PdfPCell celd2 = new PdfPCell(new Phrase("NOMBRE:", Subtitulos));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase("[" + r.chew(ds.Tables[0].Rows[0]["nombre_socio"].ToString()) + "]", letras));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.Colspan = 3;
                celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd3);

                //---------------------------------------------------

                PdfPCell celd7 = new PdfPCell(new Phrase("RUC: ", Subtitulos));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase("[" + ds.Tables[0].Rows[0]["mcli_numero_id"].ToString() + "]", letras));
                celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                celd8.Colspan = 3;
                tcab1.AddCell(celd8);

                //----------------------------------------------------------

                PdfPCell celd11 = new PdfPCell(new Phrase("NOMBRE DE LA PERSONA AUTORIZADA: ", Subtitulos));
                celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd11);

                PdfPCell celd12 = new PdfPCell(new Phrase("[" + r.chew(ds.Tables[0].Rows[0]["nombre_socio"].ToString()) + "]", letras));
                celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                celd12.Colspan = 3;
                tcab1.AddCell(celd12);

                //----------------------------------------------------------

                PdfPCell celd13 = new PdfPCell(new Phrase("TELÉFONO: ", Subtitulos));
                celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd13.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd13);

                PdfPCell celd14 = new PdfPCell(new Phrase("[" + ds.Tables[0].Rows[0]["mcli_telefonos"].ToString() + "]", letras));
                celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd14);

                PdfPCell celd15 = new PdfPCell(new Phrase("TELÉFONO CELULAR: ", Subtitulos));
                celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd15.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd15);

                PdfPCell celd16 = new PdfPCell(new Phrase("[" + ds.Tables[0].Rows[0]["numero_celular"].ToString() + "]", letras));
                celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd16);

                //-------------------------------

                PdfPCell celd17 = new PdfPCell(new Phrase("E-MAIL: ", Subtitulos));
                celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd17.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd17);

                PdfPCell celd18 = new PdfPCell(new Phrase("[" + ds.Tables[0].Rows[0]["email"].ToString() + "]", letras));
                celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd18.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd18);

                //------

                //------

                PdfPTable tCaja = new PdfPTable(1);
                tCaja.WidthPercentage = 100;
                tCaja.TotalWidth = page.Width - 120;
                tCaja.HorizontalAlignment = 0;
                float[] widthstCaja = new float[] { .3f };
                tCaja.SetWidths(widthstCaja);

                PdfPCell celC1 = new PdfPCell(new Phrase("DATOS GENERALES DEL DEPOSITANTE DIRECTO", Subtitulos));
                celC1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celC1.HorizontalAlignment = Element.ALIGN_CENTER;
                celC1.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                tCaja.AddCell(celC1);

                PdfPCell celC2 = new PdfPCell(tcab1);
                celC2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celC2.HorizontalAlignment = Element.ALIGN_CENTER;
                celC2.Padding = 2;
                tCaja.AddCell(celC2);

                Doc.Add(tCaja);
            }
            catch (Exception ex)
            {
                sEtiqueta = "Exception : INFORMACION DATOS GENRALES";
                sMensajeError = "" + ex;
                return;
            }

            try
            {
                Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font letras = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
                Font letrasPieTab = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLDITALIC);

                PdfPTable tInfSocio = new PdfPTable(4);
                tInfSocio.WidthPercentage = 100;
                tInfSocio.TotalWidth = page.Width - 120;
                tInfSocio.HorizontalAlignment = 0;
                float[] widthstcab1 = new float[] { .3f, .2f, .2f, .2f };
                tInfSocio.SetWidths(widthstcab1);
                tInfSocio.SpacingBefore = 10f;

                PdfPCell celd2 = new PdfPCell(new Phrase("RAZON SOCIAL:", Subtitulos));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase("[" + r.chew(ds.Tables[1].Rows[0]["nombre_cooperativa"].ToString()) + "]", letras));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.Colspan = 3;
                celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd3);

                //---------------------------------------------------

                PdfPCell celd7 = new PdfPCell(new Phrase("NÚMERO RUC: ", Subtitulos));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase("[" + ds.Tables[1].Rows[0]["ruc"].ToString() + "]", letras));
                celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                celd8.Colspan = 3;
                tInfSocio.AddCell(celd8);

                //----------------------------------------------------------

                PdfPCell celd11 = new PdfPCell(new Phrase("NOMBRE DEL REPRESENTANTE LEGAL:", Subtitulos));
                celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd11);

                PdfPCell celd12 = new PdfPCell(new Phrase("[" + r.chew(ds.Tables[1].Rows[0]["nombre_representante"].ToString()) + "]", letras));
                celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                celd12.Colspan = 3;
                tInfSocio.AddCell(celd12);

                //----------------------------------------------------------

                PdfPCell celd13 = new PdfPCell(new Phrase("CÉDULA DE CIUDADANÍA DEL REPRESENTANTE LEGAL: ", Subtitulos));
                celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd13.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd13);

                PdfPCell celd14 = new PdfPCell(new Phrase("[" + ds.Tables[1].Rows[0]["mcli_numero_id"].ToString() + "]", letras));
                celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                celd14.Colspan = 3;
                tInfSocio.AddCell(celd14);

                //-----------------

                /*PdfPCell celd15 = new PdfPCell(new Phrase("ESTADO CIVIL: ", Subtitulos));
                celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd15.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd15);

                PdfPCell celd16 = new PdfPCell(new Phrase("", letras));
                celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                celd16.Colspan = 3;
                tInfSocio.AddCell(celd16);

                //-------------------------------

                PdfPCell celd17 = new PdfPCell(new Phrase("APELLIDOS Y NOMBRES  CÓNYUGE: ", Subtitulos));
                celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd17.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd17);

                PdfPCell celd18 = new PdfPCell(new Phrase("", letras));
                celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd18.HorizontalAlignment = Element.ALIGN_LEFT;
                celd18.Colspan = 3;
                tInfSocio.AddCell(celd18);

                //-------------------------------

                PdfPCell celd19 = new PdfPCell(new Phrase("NACIONALIDAD: ", Subtitulos));
                celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd19.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd19);

                PdfPCell celd20 = new PdfPCell(new Phrase("", letras));
                celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd20);

                PdfPCell celd21 = new PdfPCell(new Phrase("OCUPACION: ", Subtitulos));
                celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd21.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd21);

                PdfPCell celd22 = new PdfPCell(new Phrase("", letras));
                celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd22.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd22);*/

                //-------------------------------

                PdfPCell celd23 = new PdfPCell(new Phrase("DIRECCIÓN: ", Subtitulos));
                celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd23.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd23);

                PdfPCell celd24 = new PdfPCell(new Phrase("[" + r.chew(ds.Tables[1].Rows[0]["direccion"].ToString()) + "]", letras));
                celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd24.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd24);

                PdfPCell celd25 = new PdfPCell(new Phrase("CIUDAD: ", Subtitulos));
                celd25.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd25.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd25);

                PdfPCell celd26 = new PdfPCell(new Phrase("[" + r.chew(ds.Tables[1].Rows[0]["ciudad"].ToString()) + "]", letras));
                celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd26.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd26);

                //-------------------------------

                PdfPCell celd27 = new PdfPCell(new Phrase("TELÉFONO OFICINA: ", Subtitulos));
                celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd27.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd27);

                PdfPCell celd28 = new PdfPCell(new Phrase("[" + ds.Tables[1].Rows[0]["telefono"].ToString() + "]", letras));
                celd28.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd28.HorizontalAlignment = Element.ALIGN_LEFT;
                celd28.Colspan = 3;
                tInfSocio.AddCell(celd28);

                //-------------------------------

                PdfPCell celd29 = new PdfPCell(new Phrase("TELÉFONO CELULAR DEL REPRESENTANTE LEGAL: ", Subtitulos));
                celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd29.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd29);

                PdfPCell celd30 = new PdfPCell(new Phrase("[" + ds.Tables[1].Rows[0]["numero_celular"].ToString() + "]", letras));
                celd30.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd30.HorizontalAlignment = Element.ALIGN_LEFT;
                celd30.Colspan = 3;
                tInfSocio.AddCell(celd30);

                //-------------------------------

                PdfPCell celd31 = new PdfPCell(new Phrase("CORREO ELECTRÓNICO: ", Subtitulos));
                celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd31.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd31);

                PdfPCell celd32 = new PdfPCell(new Phrase("[" + ds.Tables[1].Rows[0]["email"].ToString() + "]", letras));
                celd32.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd32.HorizontalAlignment = Element.ALIGN_LEFT;
                celd32.Colspan = 3;
                tInfSocio.AddCell(celd32);

                //-------------------------------

                PdfPCell celd33 = new PdfPCell(new Phrase("INSTITUCIÓN BANCARIA: ", Subtitulos));
                celd33.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd33.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd33);

                PdfPCell celd34 = new PdfPCell(new Phrase("[" + ds.Tables[1].Rows[0]["nombre_cooperativa"].ToString() + "]", letras));
                celd34.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd34.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd34);

                PdfPCell celd35 = new PdfPCell(new Phrase("CTA. CTE. N°: ", Subtitulos));
                celd35.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd35.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd35);

                PdfPCell celd36 = new PdfPCell(new Phrase("[]", letras));
                celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd36.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd36);

                //-------------------------------

                PdfPCell celd37 = new PdfPCell(new Phrase("", Subtitulos));
                celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd37.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd37);

                PdfPCell celd38 = new PdfPCell(new Phrase("", letras));
                celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd38.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd38);

                PdfPCell celd39 = new PdfPCell(new Phrase("O/ CTA.AHORRO. N°:", Subtitulos));
                celd39.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd39.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd39);

                PdfPCell celd40 = new PdfPCell(new Phrase("[" + ds.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString() + "]", letras));
                celd40.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd40.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd40);

                //--------------------

                PdfPCell celd41 = new PdfPCell(new Phrase("Declaro que los valores que se negociarán a través del DCV-BCE serán de origen lícito", letrasPieTab));
                celd41.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd41.HorizontalAlignment = Element.ALIGN_LEFT;
                celd41.Colspan = 4;
                tInfSocio.AddCell(celd41);

                //---------------

                //---------------

                PdfPTable tCaja = new PdfPTable(1);
                tCaja.WidthPercentage = 100;
                tCaja.TotalWidth = page.Width - 120;
                tCaja.HorizontalAlignment = 0;
                float[] widthstCaja = new float[] { .3f };
                tCaja.SetWidths(widthstCaja);

                PdfPCell celC1 = new PdfPCell(new Phrase("DATOS REFERENCIALES DEL COMITENTE", Subtitulos));
                celC1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celC1.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celC1.HorizontalAlignment = Element.ALIGN_CENTER;
                tCaja.AddCell(celC1);

                PdfPCell celC2 = new PdfPCell(tInfSocio);
                celC2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celC2.HorizontalAlignment = Element.ALIGN_CENTER;
                celC2.Padding = 2;
                tCaja.AddCell(celC2);

                Doc.Add(tCaja);
            }
            catch (Exception ex)
            {
                sEtiqueta = "Exception : DATOS REFERENCIALES";
                sMensajeError = "" + ex;
                return;
            }

            try
            {
                Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font letras = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
                Font letrasPieTab = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);

                PdfPTable tFec = new PdfPTable(4);
                tFec.WidthPercentage = 100;
                tFec.TotalWidth = page.Width - 120;
                tFec.HorizontalAlignment = 0;
                float[] widthstcab1 = new float[] { .3f, .2f, .2f, .2f };
                tFec.SetWidths(widthstcab1);
                tFec.SpacingBefore = 10f;

                PdfPCell celd7 = new PdfPCell(new Phrase("LUGAR Y FECHA DE SOLICITUD: ", Subtitulos));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                tFec.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase("[" + ds.Tables[1].Rows[0]["ciudad_realiza_dpf"].ToString() + " " + System.DateTime.Now.ToString("dd-MM-yyyy") + "]", letras));
                celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                celd8.Colspan = 3;
                tFec.AddCell(celd8);

                //----------------------------------------------------------

                PdfPCell celd11 = new PdfPCell(new Phrase("LA CASA DE VALORES REMITIRÁ ESTE FORMULARIO CON FIRMA ELECTRÓNICA A LA SIGUIENTE DIRECCION: dcv@bce.ec", Subtitulos));
                celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                celd11.Colspan = 4;
                tFec.AddCell(celd11);

                //----------------------------------------------------------

                PdfPCell celd12 = new PdfPCell(new Phrase("La información proporcionada en este formulario es de estricta responsabilidad de la Casa de Valores", letrasPieTab));
                celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                celd12.Colspan = 4;
                tFec.AddCell(celd12);

                //---------------

                //---------------

                PdfPTable tCaja = new PdfPTable(1);
                tCaja.WidthPercentage = 100;
                tCaja.TotalWidth = page.Width - 120;
                tCaja.HorizontalAlignment = 0;
                float[] widthstCaja = new float[] { .3f };
                tCaja.SetWidths(widthstCaja);

                PdfPCell celC1 = new PdfPCell(tFec);
                celC1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celC1.HorizontalAlignment = Element.ALIGN_CENTER;
                celC1.Padding = 2;
                tCaja.AddCell(celC1);

                Doc.Add(tCaja);
            }
            catch (Exception ex)
            {
                sEtiqueta = "Exception : FECHA LUGAR";
                sMensajeError = "" + ex;
                return;
            }


            Doc.Close();

            if (sImprime == "S")
            {
                Response.Redirect("~/printxls.aspx?archivo=" + fic, false);

                /*string path = fic;
                WebClient client = new WebClient();
                Byte[] buffer = client.DownloadData(path);

                if (buffer != null)
                {
                    Response.ContentType = "application/pdf";

                    Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                    Response.TransmitFile(path);
                }*/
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

            sEtiqueta = "Exception : IMPRIMIR";
            sMensajeError = "Ha ocurrido un error al momento de procesar la Información" + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea;
        }
    }
    #endregion

    #region IMPRESION PERSONAS NATURALES
    private void impresionNaturales(string sImprime, string sCodigoSocio, string sCodigoPlazo, out string sNombreArchvioOUT, out string sRutaPDF, out string sMensajeError, out string sEtiqueta)
    {
        string sCodigoUsuFirma = "";

        sEtiqueta = "";
        sMensajeError = "";
        sRutaPDF = "";
        sNombreArchvioOUT = "";

        DataSet ds;

        try
        {
            if (divUsuariosFirma.Visible == true)
                sCodigoUsuFirma = ddlUsuariosFirmas.SelectedValue;
            else
                sCodigoUsuFirma = "-1";

            ds = (new clsCaja((objGeneral)Session["servidor"])).datosImpresionDPFDesmaDoc(sCodigoSocio, ((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoPlazo, sCodigoUsuFirma, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : DATOS IMPRESION";
                    sMensajeError = sPV_Error;
                    return;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS IMPRESION";
                sMensajeError = sError;
                return;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : DATOS IMPRESION";
            sMensajeError = "" + ex;
            return;
        }

        try
        {
            sNombreArchvioOUT = System.DateTime.Now.ToString("dd-MM-yyyy") + "_" + ds.Tables[0].Rows[0]["nombre_socio"].ToString() + "_" + DateTime.Now.Ticks + "F.pdf";

            string fic = r.pathTemp + @"temp\" + System.DateTime.Now.ToString("dd-MM-yyyy") + "_" + ds.Tables[0].Rows[0]["nombre_socio"].ToString() + "_" + DateTime.Now.Ticks + ".pdf";
            sRutaPDF = fic;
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

            PdfContentByte cb = writer.DirectContent;

            try
            {
                Font TituloNomEmpresa = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font letraCod = FontFactory.GetFont(FontFactory.TIMES, 7, Font.BOLD);

                PdfPTable tcab = new PdfPTable(1);
                tcab.WidthPercentage = 100;
                tcab.TotalWidth = page.Width - 120;
                tcab.HorizontalAlignment = 0;
                float[] widthstcab = new float[] { .3f };
                tcab.SetWidths(widthstcab);
                tcab.SpacingBefore = 10f;

                /*PdfPCell celd2 = new PdfPCell(new Phrase("COOPERATIVA DE AHORRO Y CRÉDITO CREA LTDA.", letravalor));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab.AddCell(celd2);*/

                PdfPCell celd3 = new PdfPCell(new Phrase("FORMULARIO ÚNICO PARA SOLICITAR LA CREACIÓN DE SUBCUENTAS DE VALOR EN EL DCV - BCE", letravalor));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab.AddCell(celd3);

                //-----

                //----

                PdfPTable tCod = new PdfPTable(1);
                tCod.WidthPercentage = 100;
                tCod.TotalWidth = page.Width - 120;
                tCod.HorizontalAlignment = 0;
                float[] widthstCod = new float[] { .3f };
                tCod.SetWidths(widthstCod);
                tCod.SpacingBefore = 10f;

                PdfPCell celCO1 = new PdfPCell(new Phrase("Código: F-DNDCV-002", letraCod));
                celCO1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celCO1.HorizontalAlignment = Element.ALIGN_LEFT;
                tCod.AddCell(celCO1);

                PdfPCell celCO2 = new PdfPCell(new Phrase("Fecha de vigencia: 28/11/2019", letraCod));
                celCO2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celCO2.HorizontalAlignment = Element.ALIGN_LEFT;
                tCod.AddCell(celCO2);

                PdfPCell celCO3 = new PdfPCell(new Phrase("Versión: 2.0", letraCod));
                celCO3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celCO3.HorizontalAlignment = Element.ALIGN_LEFT;
                tCod.AddCell(celCO3);
                //--

                //--
                PdfPTable tTabCaja = new PdfPTable(1);
                tTabCaja.WidthPercentage = 100;
                tTabCaja.TotalWidth = page.Width - 120;
                tTabCaja.HorizontalAlignment = 0;
                float[] widthstTabCaja = new float[] { .3f };
                tTabCaja.SetWidths(widthstTabCaja);
                //tTabCaja.SpacingBefore = 10f;
                //--

                //--
                PdfPCell celTabCa = new PdfPCell(tCod);
                celTabCa.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celTabCa.HorizontalAlignment = Element.ALIGN_CENTER;
                celTabCa.Padding = 2;
                tTabCaja.AddCell(celTabCa);
                //-----

                //-----

                PdfPTable tCaja = new PdfPTable(2);
                tCaja.WidthPercentage = 100;
                tCaja.TotalWidth = page.Width - 120;
                tCaja.HorizontalAlignment = 0;
                float[] widthstCaja = new float[] { .3f, .07f };
                tCaja.SetWidths(widthstCaja);
                tCaja.SpacingBefore = 10f;

                PdfPCell celC1 = new PdfPCell(tcab);
                celC1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celC1.HorizontalAlignment = Element.ALIGN_CENTER;
                celC1.Padding = 2;
                tCaja.AddCell(celC1);

                PdfPCell celC2 = new PdfPCell(tTabCaja);
                celC2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celC2.HorizontalAlignment = Element.ALIGN_CENTER;
                celC2.Padding = 2;
                tCaja.AddCell(celC2);

                Doc.Add(tCaja);
            }
            catch (Exception ex)
            {
                sEtiqueta = "Exception : DATOS EMPRESA";
                sMensajeError = "" + ex;
                return;
            }

            try
            {
                Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font letras = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                PdfPTable tcab1 = new PdfPTable(4);
                tcab1.WidthPercentage = 100;
                tcab1.TotalWidth = page.Width - 120;
                tcab1.HorizontalAlignment = 0;
                float[] widthstcab1 = new float[] { .3f, .2f, .2f, .2f };
                tcab1.SetWidths(widthstcab1);
                tcab1.SpacingBefore = 10f;

                PdfPCell celd2 = new PdfPCell(new Phrase("NOMBRE DE LA CASA DE VALORES:", Subtitulos));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase("[" + ds.Tables[1].Rows[0]["nombre_cooperativa"].ToString() + "]", letras));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.Colspan = 3;
                celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd3);

                //---------------------------------------------------

                PdfPCell celd7 = new PdfPCell(new Phrase("RUC: ", Subtitulos));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase("[" + ds.Tables[1].Rows[0]["ruc"].ToString() + "]", letras));
                celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                celd8.Colspan = 3;
                tcab1.AddCell(celd8);

                //----------------------------------------------------------

                PdfPCell celd11 = new PdfPCell(new Phrase("NOMBRE DE LA PERSONA AUTORIZADA: ", Subtitulos));
                celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd11);

                string personaAutoriza;

                if (ds.Tables[1].Rows[0]["persona_autoriza"].ToString().Length == 0)
                    personaAutoriza = "……………………………..";
                else
                    personaAutoriza = r.chew(ds.Tables[1].Rows[0]["persona_autoriza"].ToString());

                PdfPCell celd12 = new PdfPCell(new Phrase("[" + personaAutoriza + "]", letras));
                celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                celd12.Colspan = 3;
                tcab1.AddCell(celd12);

                //----------------------------------------------------------

                PdfPCell celd13 = new PdfPCell(new Phrase("TELÉFONO: ", Subtitulos));
                celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd13.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd13);

                string numeroTelefono = "";

                if (ds.Tables[1].Rows[0]["numero_tel_autoriza"].ToString().Length == 0)
                    numeroTelefono = "……………………………..";
                else
                    numeroTelefono = ds.Tables[1].Rows[0]["numero_tel_autoriza"].ToString();

                PdfPCell celd14 = new PdfPCell(new Phrase("[" + numeroTelefono + "]", letras));
                celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd14);

                PdfPCell celd15 = new PdfPCell(new Phrase("TELÉFONO CELULAR: ", Subtitulos));
                celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd15.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd15);

                PdfPCell celd16 = new PdfPCell(new Phrase("[" + ds.Tables[1].Rows[0]["numero_cel_autoriza"].ToString() + "]", letras));
                celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd16);

                //-------------------------------

                PdfPCell celd17 = new PdfPCell(new Phrase("E-MAIL: ", Subtitulos));
                celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd17.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd17);

                string email = "";

                if (ds.Tables[1].Rows[0]["email_autoriza"].ToString().Length == 0)
                    email = "……………………………..";
                else
                    ds.Tables[1].Rows[0]["email_autoriza"].ToString();

                PdfPCell celd18 = new PdfPCell(new Phrase("[" + email + "]", letras));
                celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd18.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd18);

                //------

                //------

                PdfPTable tCaja = new PdfPTable(1);
                tCaja.WidthPercentage = 100;
                tCaja.TotalWidth = page.Width - 120;
                tCaja.HorizontalAlignment = 0;
                float[] widthstCaja = new float[] { .3f };
                tCaja.SetWidths(widthstCaja);

                PdfPCell celC1 = new PdfPCell(new Phrase("DATOS GENERALES DEL DEPOSITANTE DIRECTO", Subtitulos));
                celC1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celC1.HorizontalAlignment = Element.ALIGN_CENTER;
                celC1.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                tCaja.AddCell(celC1);

                PdfPCell celC2 = new PdfPCell(tcab1);
                celC2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celC2.HorizontalAlignment = Element.ALIGN_CENTER;
                celC2.Padding = 2;
                tCaja.AddCell(celC2);

                Doc.Add(tCaja);
            }
            catch (Exception ex)
            {
                sEtiqueta = "Exception : INFORMACION DATOS GENERALES";
                sMensajeError = "" + ex;
                return;
            }

            try
            {
                Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font letras = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
                Font letrasPieTab = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLDITALIC);

                PdfPTable tInfSocio = new PdfPTable(4);
                tInfSocio.WidthPercentage = 100;
                tInfSocio.TotalWidth = page.Width - 120;
                tInfSocio.HorizontalAlignment = 0;
                float[] widthstcab1 = new float[] { .3f, .2f, .2f, .2f };
                tInfSocio.SetWidths(widthstcab1);
                tInfSocio.SpacingBefore = 10f;

                PdfPCell celd2 = new PdfPCell(new Phrase("APELLIDOS Y NOMBRES: ", Subtitulos));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase("[" + r.chew(ds.Tables[0].Rows[0]["nombre_socio"].ToString()) + "]", letras));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.Colspan = 3;
                celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd3);

                //---------------------------------------------------

                if (ds.Tables[0].Rows[0]["codigo_identificacion"].ToString().Trim() == "C")
                {
                    PdfPCell celd7 = new PdfPCell(new Phrase("No. CÉDULA DE CIUDADANÍA: ", Subtitulos));
                    celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfSocio.AddCell(celd7);

                    PdfPCell celd8 = new PdfPCell(new Phrase("[" + ds.Tables[0].Rows[0]["mcli_numero_id"].ToString() + "]", letras));
                    celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd8.Colspan = 3;
                    tInfSocio.AddCell(celd8);
                    //----

                    //----
                    PdfPCell celd11 = new PdfPCell(new Phrase("PASAPORTE (exclusivo para ciudadanos  extranjeros):", Subtitulos));
                    celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfSocio.AddCell(celd11);

                    PdfPCell celd12 = new PdfPCell(new Phrase("[…………………………………………………………………………………]", letras));
                    celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd12.Colspan = 3;
                    tInfSocio.AddCell(celd12);
                }
                else
                {
                    PdfPCell celd7 = new PdfPCell(new Phrase("No. CÉDULA DE CIUDADANÍA: ", Subtitulos));
                    celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfSocio.AddCell(celd7);

                    PdfPCell celd8 = new PdfPCell(new Phrase("[…………………………………………………………………………………]", letras));
                    celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd8.Colspan = 3;
                    tInfSocio.AddCell(celd8);
                    //----

                    //----
                    PdfPCell celd11 = new PdfPCell(new Phrase("PASAPORTE (exclusivo para ciudadanos  extranjeros):", Subtitulos));
                    celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfSocio.AddCell(celd11);

                    PdfPCell celd12 = new PdfPCell(new Phrase("[" + ds.Tables[0].Rows[0]["mcli_numero_id"].ToString() + "]", letras));
                    celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd12.Colspan = 3;
                    tInfSocio.AddCell(celd12);
                }

                //----------------------------------------------------------

                PdfPCell celd13 = new PdfPCell(new Phrase("CÓDIGO DACTILAR: ", Subtitulos));
                celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd13.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd13);

                string codigoDactilar = "";

                if (ds.Tables[0].Rows[0]["codigo_dactilar"].ToString().Length == 0)
                    codigoDactilar = "……………………………..";
                else
                    codigoDactilar = ds.Tables[0].Rows[0]["codigo_dactilar"].ToString();

                PdfPCell celd14 = new PdfPCell(new Phrase("[" + codigoDactilar + "]", letras));
                celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                celd14.Colspan = 3;
                tInfSocio.AddCell(celd14);

                //-----------------

                PdfPCell celd15 = new PdfPCell(new Phrase("ESTADO CIVIL: ", Subtitulos));
                celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd15.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd15);

                PdfPCell celd16 = new PdfPCell(new Phrase("[" + ds.Tables[0].Rows[0]["estado_civil"].ToString() + "]", letras));
                celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                celd16.Colspan = 3;
                tInfSocio.AddCell(celd16);

                //-------------------------------
                if (ds.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim() == "1" || ds.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim() == "5")
                {
                    PdfPCell celd17 = new PdfPCell(new Phrase("APELLIDOS Y NOMBRES  CÓNYUGE(si aplica): ", Subtitulos));
                    celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd17.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfSocio.AddCell(celd17);

                    PdfPCell celd18 = new PdfPCell(new Phrase("[" + r.chew(ds.Tables[0].Rows[0]["nombres_conyuge"].ToString()) + "]", letras));
                    celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd18.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd18.Colspan = 3;
                    tInfSocio.AddCell(celd18);
                }
                else
                {
                    PdfPCell celd17 = new PdfPCell(new Phrase("APELLIDOS Y NOMBRES  CÓNYUGE(si aplica): ", Subtitulos));
                    celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd17.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfSocio.AddCell(celd17);

                    PdfPCell celd18 = new PdfPCell(new Phrase("[……………………………………………………………………]", letras));
                    celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd18.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd18.Colspan = 3;
                    tInfSocio.AddCell(celd18);
                }
                //-------------------------------

                PdfPCell celd19 = new PdfPCell(new Phrase("NACIONALIDAD: ", Subtitulos));
                celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd19.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd19);

                PdfPCell celd20 = new PdfPCell(new Phrase("[" + ds.Tables[0].Rows[0]["nacionalidad"].ToString() + "]", letras));
                celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd20);

                PdfPCell celd21 = new PdfPCell(new Phrase("OCUPACION: ", Subtitulos));
                celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd21.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd21);

                string ocupacion = "";
                if (ds.Tables[0].Rows[0]["descripcion_profesion"].ToString().Length == 0)
                    ocupacion = "NINGUNA";
                else
                    ocupacion = ds.Tables[0].Rows[0]["descripcion_profesion"].ToString();

                PdfPCell celd22 = new PdfPCell(new Phrase("[" + r.chew(ocupacion) + "]", letras));
                celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd22.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd22);

                //-------------------------------

                PdfPCell celd23 = new PdfPCell(new Phrase("DIRECCIÓN: ", Subtitulos));
                celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd23.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd23);

                PdfPCell celd24 = new PdfPCell(new Phrase("[" + r.chew(ds.Tables[0].Rows[0]["direccion_socio"].ToString()) + "]", letras));
                celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd24.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd24);

                PdfPCell celd25 = new PdfPCell(new Phrase("CIUDAD: ", Subtitulos));
                celd25.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd25.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd25);

                PdfPCell celd26 = new PdfPCell(new Phrase("[" + r.chew(ds.Tables[0].Rows[0]["ciudad"].ToString()) + "]", letras));
                celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd26.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd26);

                //-------------------------------

                PdfPCell celd27 = new PdfPCell(new Phrase("TELÉFONO: (Domicilio - Oficina): ", Subtitulos));
                celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd27.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd27);

                string telefono = "";
                if (ds.Tables[0].Rows[0]["mcli_telefonos"].ToString().Trim().Length == 0)
                    telefono = "SN";
                else
                    telefono = ds.Tables[0].Rows[0]["mcli_telefonos"].ToString();

                PdfPCell celd28 = new PdfPCell(new Phrase("[" + telefono + "]", letras));
                celd28.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd28.HorizontalAlignment = Element.ALIGN_LEFT;
                celd28.Colspan = 3;
                tInfSocio.AddCell(celd28);

                //-------------------------------

                PdfPCell celd29 = new PdfPCell(new Phrase("TELÉFONO CELULAR: ", Subtitulos));
                celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd29.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd29);

                PdfPCell celd30 = new PdfPCell(new Phrase("[" + ds.Tables[0].Rows[0]["numero_celular"].ToString() + "]", letras));
                celd30.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd30.HorizontalAlignment = Element.ALIGN_LEFT;
                celd30.Colspan = 3;
                tInfSocio.AddCell(celd30);

                //-------------------------------

                PdfPCell celd31 = new PdfPCell(new Phrase("CORREO ELECTRÓNICO: ", Subtitulos));
                celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd31.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd31);

                PdfPCell celd32 = new PdfPCell(new Phrase("[" + ds.Tables[0].Rows[0]["email"].ToString() + "]", letras));
                celd32.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd32.HorizontalAlignment = Element.ALIGN_LEFT;
                celd32.Colspan = 3;
                tInfSocio.AddCell(celd32);

                //-------------------------------

                PdfPCell celd33 = new PdfPCell(new Phrase("INSTITUCIÓN BANCARIA: ", Subtitulos));
                celd33.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd33.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd33);

                PdfPCell celd34 = new PdfPCell(new Phrase("[" + ds.Tables[1].Rows[0]["nombre_cooperativa"].ToString() + "]", letras));
                celd34.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd34.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd34);

                PdfPCell celd35 = new PdfPCell(new Phrase("CTA. CTE. N°: ", Subtitulos));
                celd35.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd35.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd35);

                PdfPCell celd36 = new PdfPCell(new Phrase("[]", letras));
                celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd36.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd36);

                //-------------------------------

                PdfPCell celd37 = new PdfPCell(new Phrase("", Subtitulos));
                celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd37.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd37);

                PdfPCell celd38 = new PdfPCell(new Phrase("", letras));
                celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd38.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd38);

                PdfPCell celd39 = new PdfPCell(new Phrase("O/ CTA.AHORRO. N°:", Subtitulos));
                celd39.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd39.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd39);

                PdfPCell celd40 = new PdfPCell(new Phrase("[" + ds.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString() + "]", letras));
                celd40.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd40.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfSocio.AddCell(celd40);

                //--------------------

                PdfPCell celd41 = new PdfPCell(new Phrase("Declaro que los valores que se negociarán a través del DCV-BCE serán de origen lícito", letrasPieTab));
                celd41.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd41.HorizontalAlignment = Element.ALIGN_LEFT;
                celd41.Colspan = 4;
                tInfSocio.AddCell(celd41);

                //---------------

                //---------------

                PdfPTable tCaja = new PdfPTable(1);
                tCaja.WidthPercentage = 100;
                tCaja.TotalWidth = page.Width - 120;
                tCaja.HorizontalAlignment = 0;
                float[] widthstCaja = new float[] { .3f };
                tCaja.SetWidths(widthstCaja);

                PdfPCell celC1 = new PdfPCell(new Phrase("DATOS REFERENCIALES DEL COMITENTE", Subtitulos));
                celC1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celC1.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celC1.HorizontalAlignment = Element.ALIGN_CENTER;
                tCaja.AddCell(celC1);

                PdfPCell celC2 = new PdfPCell(tInfSocio);
                celC2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celC2.HorizontalAlignment = Element.ALIGN_CENTER;
                celC2.Padding = 2;
                tCaja.AddCell(celC2);

                Doc.Add(tCaja);
            }
            catch (Exception ex)
            {
                sEtiqueta = "Exception : DATOS REFERENCIALES";
                sMensajeError = "" + ex;
                return;
            }

            try
            {
                Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font letras = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
                Font letrasPieTab = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);

                PdfPTable tFec = new PdfPTable(4);
                tFec.WidthPercentage = 100;
                tFec.TotalWidth = page.Width - 120;
                tFec.HorizontalAlignment = 0;
                float[] widthstcab1 = new float[] { .3f, .2f, .2f, .2f };
                tFec.SetWidths(widthstcab1);
                tFec.SpacingBefore = 10f;

                PdfPCell celd7 = new PdfPCell(new Phrase("LUGAR Y FECHA DE SOLICITUD: ", Subtitulos));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                tFec.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase("[" + ds.Tables[1].Rows[0]["ciudad_realiza_dpf"].ToString() + ", " + System.DateTime.Now.ToString("dd-MM-yyyy") + "]", letras));//
                celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                celd8.Colspan = 3;
                tFec.AddCell(celd8);

                //----------------------------------------------------------

                PdfPCell celd11 = new PdfPCell(new Phrase("LA CASA DE VALORES REMITIRÁ ESTE FORMULARIO CON FIRMA ELECTRÓNICA A LA SIGUIENTE DIRECCION: dcv@bce.ec", Subtitulos));
                celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                celd11.Colspan = 4;
                tFec.AddCell(celd11);

                //----------------------------------------------------------

                PdfPCell celd12 = new PdfPCell(new Phrase("La información proporcionada en este formulario es de estricta responsabilidad de la Casa de Valores", letrasPieTab));
                celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                celd12.Colspan = 4;
                tFec.AddCell(celd12);

                //---------------

                //---------------

                PdfPTable tCaja = new PdfPTable(1);
                tCaja.WidthPercentage = 100;
                tCaja.TotalWidth = page.Width - 120;
                tCaja.HorizontalAlignment = 0;
                float[] widthstCaja = new float[] { .3f };
                tCaja.SetWidths(widthstCaja);
                tCaja.SpacingBefore = 20;

                PdfPCell celC1 = new PdfPCell(tFec);
                celC1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celC1.HorizontalAlignment = Element.ALIGN_CENTER;
                celC1.Padding = 2;
                tCaja.AddCell(celC1);

                Doc.Add(tCaja);
            }
            catch (Exception ex)
            {
                sEtiqueta = "Exception : FECHA LUGAR";
                sMensajeError = "" + ex;
                return;
            }


            Doc.Close();

            if (sImprime == "S")
            {
                Response.Redirect("~/printxls.aspx?archivo=" + fic, false);

                /*string path = fic;
                WebClient client = new WebClient();
                Byte[] buffer = client.DownloadData(path);

                if (buffer != null)
                {
                    Response.ContentType = "application/pdf";

                    Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                    Response.TransmitFile(path);
                }*/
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

            sEtiqueta = "Exception : IMPRIMIR";
            sMensajeError = "Ha ocurrido un error al momento de procesar la Información" + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea;
        }
    }
    #endregion

    #region IMPRESION REPORTE
    private void impresionPDFReporte(string sImprime, out DataSet dsOUT, out string sNombreArchvioOUT, out string sRutaPDF, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        sRutaPDF = "";
        sNombreArchvioOUT = "";
        dsOUT = new DataSet();
        DataSet ds, dsDatosSuc;

        try
        {
            (new clsValidacion()).ValidaFecha("2", txtFechaIniRep.Text, txtFechaFinRep.Text, out sMensajeError);
            if (sMensajeError.Length != 0)
                return;
            //select * from sifv_sucursales where codigo_sucursal = 1
            ds = (new clsCaja((objGeneral)Session["servidor"])).ReportesDPFDesmaterializado(ddlTipoReporte.SelectedValue, ((objUsario)Session["usuarios"]).SCodigoEmp, txtFechaIniRep.Text, txtFechaFinRep.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : DATOS IMPRESION";
                    sMensajeError = sPV_Error;
                    return;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS IMPRESION";
                sMensajeError = sError;
                return;
            }
            dsOUT = ds;

            if (ds.Tables[0].Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No existe ningun registro para generar el documento.");
                return;
            }

            dsDatosSuc = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select * from sifv_sucursales where codigo_sucursal = " + ((objUsario)Session["usuarios"]).SCodSuc, out sError));
            if (sError.Length != 0)
            {
                sEtiqueta = "ERROR : DATOS SUCURSAL";
                sMensajeError = sError;
                return;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : DATOS IMPRESION";
            sMensajeError = "" + ex;
            return;
        }

        try
        {
            sNombreArchvioOUT = "DPF_Reporte_" + DateTime.Now.Ticks + "_" + ((objUsario)Session["usuarios"]).SCodigoUser + "F.pdf";

            string fic = r.pathTemp + @"temp\DPF_Reporte_" + DateTime.Now.Ticks + "_" + ((objUsario)Session["usuarios"]).SCodigoUser + ".pdf";
            sRutaPDF = fic;
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string pdfpath = Server.MapPath("PDFs");

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

            Doc.SetMargins(45, 30, 30, 18);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));

            Doc.Open();

            PdfContentByte cb = writer.DirectContent;

            try
            {
                Font TituloNomEmpresa = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font letraCod = FontFactory.GetFont(FontFactory.TIMES, 7, Font.BOLD);

                iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\LogoBCE.png");
                imagen.BorderWidth = 0;
                imagen.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
                imagen.UseVariableBorders = true;
                imagen.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                float percentage = 0.0f;
                percentage = 100 / imagen.Width;
                imagen.ScalePercent(percentage * 100);
                imagen.ScaleAbsolute(110, 60);

                //---

                //---

                PdfPTable tcab = new PdfPTable(1);
                tcab.WidthPercentage = 100;
                tcab.TotalWidth = page.Width - 120;
                tcab.HorizontalAlignment = 0;
                float[] widthstcab = new float[] { .3f };
                tcab.SetWidths(widthstcab);
                tcab.SpacingBefore = 10f;

                PdfPCell celd2 = new PdfPCell(new Phrase("", letravalor));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase("FORMULARIO REGISTRO DE NEGOCIACIONES PARA EMISORES", letravalor));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab.AddCell(celd3);

                //-----

                //----

                PdfPTable tCod = new PdfPTable(1);
                tCod.WidthPercentage = 100;
                tCod.TotalWidth = page.Width - 120;
                tCod.HorizontalAlignment = 0;
                float[] widthstCod = new float[] { .3f };
                tCod.SetWidths(widthstCod);
                tCod.SpacingBefore = 10f;

                PdfPCell celCO1 = new PdfPCell(new Phrase("Código: F-DNDCV-002", letraCod));
                celCO1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celCO1.HorizontalAlignment = Element.ALIGN_LEFT;
                tCod.AddCell(celCO1);

                PdfPCell celCO2 = new PdfPCell(new Phrase("Fecha de vigencia: 28/11/2019", letraCod));
                celCO2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celCO2.HorizontalAlignment = Element.ALIGN_LEFT;
                tCod.AddCell(celCO2);

                PdfPCell celCO3 = new PdfPCell(new Phrase("Versión: 2.0", letraCod));
                celCO3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celCO3.HorizontalAlignment = Element.ALIGN_LEFT;
                tCod.AddCell(celCO3);

                //-----

                //-----

                PdfPTable tCaja = new PdfPTable(3);
                tCaja.WidthPercentage = 100;
                tCaja.TotalWidth = page.Width - 120;
                tCaja.HorizontalAlignment = 0;
                float[] widthstCaja = new float[] { .1f, .3f, .07f };
                tCaja.SetWidths(widthstCaja);
                tCaja.SpacingBefore = 10f;

                PdfPCell celCI = new PdfPCell(imagen);
                celCI.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celCI.HorizontalAlignment = Element.ALIGN_CENTER;
                celCI.Padding = 2;
                tCaja.AddCell(celCI);

                PdfPCell celC1 = new PdfPCell(tcab);
                celC1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celC1.HorizontalAlignment = Element.ALIGN_CENTER;
                celC1.Padding = 2;
                tCaja.AddCell(celC1);

                PdfPCell celC2 = new PdfPCell(tCod);
                celC2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celC2.HorizontalAlignment = Element.ALIGN_CENTER;
                celC2.Padding = 2;
                tCaja.AddCell(celC2);

                Doc.Add(tCaja);
            }
            catch (Exception ex)
            {
                sEtiqueta = "Exception : DATOS EMPRESA";
                sMensajeError = "" + ex;
                return;
            }

            try
            {
                Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font letras = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                PdfPTable tDatCoop = new PdfPTable(2);
                tDatCoop.WidthPercentage = 100;
                tDatCoop.TotalWidth = page.Width - 120;
                tDatCoop.HorizontalAlignment = 0;
                float[] widthstDatCoop = new float[] { .1f, .3f };
                tDatCoop.SetWidths(widthstDatCoop);
                tDatCoop.SpacingBefore = 10f;

                PdfPCell celdC1 = new PdfPCell(new Phrase("INSTITUCIÓN EMISORA:", Subtitulos));
                celdC1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC1.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatCoop.AddCell(celdC1);


                PdfPCell celdC2 = new PdfPCell(new Phrase("COOPERATIVA DE AHORRO Y CRÉDITO CREA LTDA.", letras));
                celdC2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCoop.AddCell(celdC2);
                //----

                //----
                PdfPCell celdC3 = new PdfPCell(new Phrase("FECHA DE NEGOCIACIÓN:", Subtitulos));
                celdC3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC3.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatCoop.AddCell(celdC3);


                PdfPCell celdC4 = new PdfPCell(new Phrase(dsDatosSuc.Tables[0].Rows[0]["CIUDAD"].ToString() + " " + System.DateTime.Now.ToString("dd-MM-yyyy"), letras));
                celdC4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCoop.AddCell(celdC4);

                Doc.Add(tDatCoop);
            }
            catch (Exception ex)
            { }

            try
            {
                Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font letras = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                PdfPTable tcab1 = new PdfPTable(9);
                tcab1.WidthPercentage = 100;
                tcab1.TotalWidth = page.Width - 120;
                tcab1.HorizontalAlignment = 0;
                float[] widthstcab1 = new float[] { .2f, .2f, .2f, .2f, .2f, .2f, .2f, .2f, .2f };
                tcab1.SetWidths(widthstcab1);
                tcab1.SpacingBefore = 10f;

                PdfPCell celd2 = new PdfPCell(new Phrase("CASA DE VALORES", Subtitulos));
                celd2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab1.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase("TIPO DE  VALOR", Subtitulos));
                celd3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd3.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab1.AddCell(celd3);

                PdfPCell celd7 = new PdfPCell(new Phrase("MONTO NEGOCIADO", Subtitulos));
                celd7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd7.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab1.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase("PLAZO EN DIAS", Subtitulos));
                celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd8.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab1.AddCell(celd8);

                PdfPCell celd11 = new PdfPCell(new Phrase("TASA DE INTERES", Subtitulos));
                celd11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd11.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab1.AddCell(celd11);

                PdfPCell celd12 = new PdfPCell(new Phrase("FECHA DE VENCIMIENTO", Subtitulos));
                celd12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd12.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab1.AddCell(celd12);

                PdfPCell celd13 = new PdfPCell(new Phrase("N°.- LIQ. BOLSA", Subtitulos));
                celd13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd13.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab1.AddCell(celd13);

                PdfPCell celd14 = new PdfPCell(new Phrase("BENEFICIARIO FINAL", Subtitulos));
                celd14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd14.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab1.AddCell(celd14);

                PdfPCell celd15 = new PdfPCell(new Phrase("VALOR DE INTERES", Subtitulos));
                celd15.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd15.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab1.AddCell(celd15);

                Doc.Add(tcab1);
            }
            catch (Exception ex)
            {
                sEtiqueta = "Exception : INFORMACIÓN CABECERA";
                sMensajeError = "" + ex;
                return;
            }

            try
            {
                Decimal sumaMontoNego = 0;

                Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font letras = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                Font letrasPieTab = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLDITALIC);

                PdfPTable tInfSocio = new PdfPTable(9);
                tInfSocio.WidthPercentage = 100;
                tInfSocio.TotalWidth = page.Width - 120;
                tInfSocio.HorizontalAlignment = 0;
                float[] widthstcab1 = new float[] { .2f, .2f, .2f, .2f, .2f, .2f, .2f, .2f, .2f };
                tInfSocio.SetWidths(widthstcab1);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    PdfPCell celd7 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["CASA_VALORES"].ToString(), letras));
                    celd7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfSocio.AddCell(celd7);

                    PdfPCell celd8 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["TIPO_VALOR"].ToString(), letras));
                    celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfSocio.AddCell(celd8);

                    PdfPCell celd13 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["MONTO_NEGOCIADO"].ToString(), letras));
                    celd13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd13.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfSocio.AddCell(celd13);

                    sumaMontoNego += Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_NEGOCIADO"].ToString());

                    PdfPCell celd14 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["PLAZO_DIAS"].ToString(), letras));
                    celd14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd14.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfSocio.AddCell(celd14);

                    PdfPCell celd15 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["TASA_INTERES"].ToString(), letras));
                    celd15.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd15.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfSocio.AddCell(celd15);

                    PdfPCell celd16 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_VENCIMIENTO"].ToString()).ToString("dd/MM/yyyy"), letras));
                    celd16.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd16.HorizontalAlignment = Element.ALIGN_CENTER;
                    tInfSocio.AddCell(celd16);

                    PdfPCell celd17 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["NUM_LIQ_BOLSA"].ToString(), letras));
                    celd17.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd17.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfSocio.AddCell(celd17);

                    PdfPCell celd18 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["BENEFICIARIO_FINAL"].ToString(), letras));
                    celd18.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd18.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfSocio.AddCell(celd18);

                    PdfPCell celd19 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["VALOR_INTERES"].ToString(), letras));
                    celd19.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd19.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfSocio.AddCell(celd19);
                }

                PdfPCell celd20 = new PdfPCell(new Phrase("TOTAL", Subtitulos));
                celd20.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                celd20.Colspan = 2;
                tInfSocio.AddCell(celd20);

                PdfPCell celd21 = new PdfPCell(new Phrase(sumaMontoNego.ToString("#####0.00"), Subtitulos));
                celd21.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd21.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfSocio.AddCell(celd21);

                PdfPCell celd22 = new PdfPCell(new Phrase(" ", Subtitulos));
                celd22.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd22.HorizontalAlignment = Element.ALIGN_RIGHT;
                celd22.Colspan = 6;
                tInfSocio.AddCell(celd22);

                Doc.Add(tInfSocio);
            }
            catch (Exception ex)
            {
                sEtiqueta = "Exception : INFORMACIÓN DETALLE";
                sMensajeError = "" + ex;
                return;
            }

            try
            {
                Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font letras = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
                Font letrasPieTab = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);

                PdfPTable tFec = new PdfPTable(4);
                tFec.WidthPercentage = 100;
                tFec.TotalWidth = page.Width - 120;
                tFec.HorizontalAlignment = 0;
                float[] widthstcab1 = new float[] { .3f, .2f, .2f, .2f };
                tFec.SetWidths(widthstcab1);
                tFec.SpacingBefore = 10f;

                PdfPCell celd7 = new PdfPCell(new Phrase("LUGAR Y FECHA DE SOLICITUD: ", Subtitulos));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                tFec.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase(dsDatosSuc.Tables[0].Rows[0]["CIUDAD"].ToString() + " " + System.DateTime.Now.ToString("dd-MM-yyyy"), letras));//
                celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                celd8.Colspan = 3;
                tFec.AddCell(celd8);

                //----------------------------------------------------------

                /*PdfPCell celd11 = new PdfPCell(new Phrase("LA CASA DE VALORES REMITIRÁ ESTE FORMULARIO CON FIRMA ELECTRÓNICA A LA SIGUIENTE DIRECCION: dcv@bce.ec", Subtitulos));
                celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                celd11.Colspan = 4;
                tFec.AddCell(celd11);*/

                //----------------------------------------------------------

                PdfPCell celd12 = new PdfPCell(new Phrase("Favor remitir CON FIRMA DIGITAL a la siguiente dirección: dcv@bce.ec", letrasPieTab));
                celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                celd12.Colspan = 4;
                tFec.AddCell(celd12);

                //---------------

                //---------------

                PdfPTable tCaja = new PdfPTable(1);
                tCaja.WidthPercentage = 100;
                tCaja.TotalWidth = page.Width - 120;
                tCaja.HorizontalAlignment = 0;
                float[] widthstCaja = new float[] { .3f };
                tCaja.SetWidths(widthstCaja);
                tCaja.SpacingBefore = 20;

                PdfPCell celC1 = new PdfPCell(tFec);
                celC1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celC1.HorizontalAlignment = Element.ALIGN_CENTER;
                celC1.Padding = 2;
                tCaja.AddCell(celC1);

                Doc.Add(tCaja);
            }
            catch (Exception ex)
            {
                sEtiqueta = "Exception : FECHA LUGAR";
                sMensajeError = "" + ex;
                return;
            }


            Doc.Close();

            if (sImprime == "S")
            {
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

            sEtiqueta = "Exception : IMPRIMIR PDF REPORTE";
            sMensajeError = "Ha ocurrido un error al momento de procesar la Información" + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea;
        }
    }
    #endregion

    protected void grdCertificados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "imprimir")
        {
            for (int i = 0; i < grdCertificados.Rows.Count; i++)
                grdCertificados.Rows[i].BackColor = System.Drawing.Color.White;

            int sNUMROW = int.Parse(e.CommandArgument.ToString());

            grdCertificados.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "IMPRIMIR DOCUMENTO", "ImprimePDF();", true);
        }
    }

    protected void grdCertificados_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onclick", "myButton_onclick(" + e.Row.RowIndex + ")");
        }
    }

    protected void btnImpPDFTab_Click(object sender, EventArgs e)
    {
        string sRutaPDF, sNombreArchivoOUT;

        if (((Label)grdCertificados.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("lblCodigoIdentifiacionGRDCER")).Text.Trim() == "R")
        {
            if (((Label)grdCertificados.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("lblFirmaDigitalGRDCER")).Text.Trim() == "S")
            {
                DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).documentosFirmados(((Label)grdCertificados.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("lblCodigoPlazoGRDCER")).Text.Trim(), "D", out sPV_Error, out sError);
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        string sNombreArchivoPDF = "DPF_" + ((Label)grdCertificados.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("lblCodigoPlazoGRDCER")).Text.Trim() + "_" + ((objUsario)Session["usuarios"]).SCodigoUser;
                        string sUnidad = "C", //***Nombre de la Unidad en donde se va almacenar los archivos descargado
                                               sNombreDirectorio = "temDPFFirmados", //****nombre de la carpeta en donde se va guardar los archivos.
                                               sNombreArchivo = sNombreArchivoPDF + "_" + DateTime.Now.Ticks;//***nombre del archivo
                        string rutaPrin = sUnidad + @":\" + sNombreDirectorio;
                        Directory.CreateDirectory(rutaPrin);

                        string sFile = rutaPrin + @"\" + sNombreArchivo + ".pdf";

                        File.Delete(sFile);//***Eliminamos el Archivo 
                        byte[] bytes = Convert.FromBase64String(ds.Tables[0].Rows[0]["DOCUMENTO"].ToString());
                        File.WriteAllBytes(rutaPrin + @"\" + sNombreArchivo + ".pdf", bytes);

                        Response.Redirect("~/printxls.aspx?archivo=" + sFile);
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD J: RECUPERAR DOCUMENTO FIRMADO", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD J: RECUPERAR DOCUMENTO FIRMADO");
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

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR J: RECUPERAR DOCUMENTO FIRMADO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR J: RECUPERAR DOCUMENTO FIRMADO");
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
                impresionJuridica("S", ((Label)grdCertificados.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("lblCodigoSocioGRDCER")).Text, ((Label)grdCertificados.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("lblCodigoPlazoGRDCER")).Text, out sNombreArchivoOUT, out sRutaPDF, out sMensajeError, out sEtiqueta);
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
        else
        {
            if (((Label)grdCertificados.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("lblFirmaDigitalGRDCER")).Text.Trim() == "S")
            {
                DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).documentosFirmados(((Label)grdCertificados.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("lblCodigoPlazoGRDCER")).Text.Trim(), "D", out sPV_Error, out sError);
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        string sNombreArchivoPDF = "DPF_" + ((Label)grdCertificados.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("lblCodigoPlazoGRDCER")).Text.Trim() + "_" + ((objUsario)Session["usuarios"]).SCodigoUser;
                        string sUnidad = "C", //***Nombre de la Unidad en donde se va almacenar los archivos descargado
                                               sNombreDirectorio = "temDPFFirmados", //****nombre de la carpeta en donde se va guardar los archivos.
                                               sNombreArchivo = sNombreArchivoPDF + "_" + DateTime.Now.Ticks;//***nombre del archivo
                        string rutaPrin = sUnidad + @":\" + sNombreDirectorio;
                        Directory.CreateDirectory(rutaPrin);

                        string sFile = rutaPrin + @"\" + sNombreArchivo + ".pdf";

                        File.Delete(sFile);//***Eliminamos el Archivo 
                        byte[] bytes = Convert.FromBase64String(ds.Tables[0].Rows[0]["DOCUMENTO"].ToString());
                        File.WriteAllBytes(rutaPrin + @"\" + sNombreArchivo + ".pdf", bytes);

                        Response.Redirect("~/printxls.aspx?archivo=" + sFile);
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : RECUPERAR DOCUMENTO FIRMADO", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : RECUPERAR DOCUMENTO FIRMADO");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RECUPERAR DOCUMENTO FIRMADO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RECUPERAR DOCUMENTO FIRMADO");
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
                impresionNaturales("S", ((Label)grdCertificados.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("lblCodigoSocioGRDCER")).Text, ((Label)grdCertificados.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("lblCodigoPlazoGRDCER")).Text, out sNombreArchivoOUT, out sRutaPDF, out sMensajeError, out sEtiqueta);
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
    }

    protected void btnGenerar_Click(object sender, EventArgs e)
    {
        DataSet ds;
        string sReporte = "", sCodigo = "";

        (new clsValidacion()).ValidaFecha("2", txtFechaIniRep.Text, txtFechaFinRep.Text, out sMensajeError);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError);
            return;
        }

        try
        {
            try
            {
                ds = (new clsCaja((objGeneral)Session["servidor"])).ReportesDPFDesmaterializado(ddlTipoReporte.SelectedValue, ((objUsario)Session["usuarios"]).SCodigoEmp, txtFechaIniRep.Text, txtFechaFinRep.Text, out sPV_Error, out sError);
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS IMPRESION", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS IMPRESION");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS IMPRESION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS IMPRESION");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS IMPRESION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS IMPRESION");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            if (ds.Tables[0].Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No existe ningun registro para generar el reporte.");
                return;

            }

            if (ddlTipoReporte.SelectedValue == "R1")
            {
                sReporte = "H";
                sCodigo = "I";

                ds.Tables[0].Columns.Remove("codigo_plazo");
                ds.Tables[0].Columns.Remove("clase_poliza");
            }
            else
            {
                sReporte = "R";
                sCodigo = "S";
            }

            string ruta = @"C:\temReporteDPFDematerializado";
            Directory.CreateDirectory(ruta);
            string sNombreArchivo = "Reporte_" + DateTime.Now.Ticks + ".xlsx";
            string a1 = ruta + "\\" + sNombreArchivo;

            Directory.CreateDirectory(ruta);

            var workbook = new XLWorkbook(XLEventTracking.Disabled);
            var worksheet = workbook.Worksheets.Add(ddlTipoReporte.SelectedItem.ToString().Substring(0, 31));

            int aux1 = 1, aux2 = 3;

            worksheet.Cell("A" + aux1).SetValue(ddlTipoReporte.SelectedItem.ToString()).Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
            worksheet.Range("A" + aux1, sReporte + aux2).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            //var Columnas = worksheet.Column(9).Width = 50;

            if (ddlTipoReporte.SelectedValue == "R1")
            {
                worksheet.Cell(sCodigo + aux1).SetValue("Código: F-DNDCV-006 \r\n" +
                                                 "Fecha de vigencia: 28/11/2019 \r\n" +
                                                 "Versión: 2.0").Style.Font.SetFontSize(8).Font.SetBold(true).Font.FontName = "Arial";
                worksheet.Range(sCodigo + aux1, sCodigo + aux2).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
            }
            else
            {
                worksheet.Cell(sCodigo + aux1).SetValue("Código: F-DNDCV-010 \r\n" +
                                                 "Fecha de vigencia: 26/11/2020 \r\n" +
                                                 "Versión: 1.0").Style.Font.SetFontSize(8).Font.SetBold(true).Font.FontName = "Arial";
                worksheet.Range(sCodigo + aux1, sCodigo + aux2).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
            }

            aux1++;
            aux1++;
            aux1++;

            worksheet.Cell("A" + aux1).InsertTable(ds.Tables[0].AsEnumerable());
            worksheet.Columns().AdjustToContents();

            //worksheet.Cell("A" + (aux1 + 3)).Value = ds.Tables[0].AsEnumerable();

            workbook.SaveAs(ruta + "\\" + sNombreArchivo);

            Response.Redirect("~/printxls.aspx?archivo=" + a1, false);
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR REPORTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR REPORTE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    #region FIRMA DIGITAL
    protected void btnGenerarFirma_Click(object sender, EventArgs e)
    {
        string sNombreArchivoOUT, sRutaPDF, sFirma = "F1", sRutaCertificado, sPassword, sRutaZip;

        ZipFile zip = new ZipFile();

        try
        {
            DataSet ds = new DataSet();

            string sRutaDestino = @"\tempDocDPFCampos";
            Directory.CreateDirectory(sRutaDestino);

            sRutaZip = sRutaDestino + "\\" + "ActasFirmadasDPF" + "_" + ((objUsario)Session["usuarios"]).SCodigoUser;

            if (grdCertificados.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que realizar la busqueda para generar la firma.");
                return;
            }

            DataTable dt = new DataTable();
            dt.TableName = "DOCUMENTOS_FIRMAS";

            dt.Columns.Add("CODIGO_PLAZO");
            dt.Columns.Add("DOCUMENTO");
            dt.Columns.Add("USU_FIRMA");

            for (int i = 0; i < grdCertificados.Rows.Count; i++)
            {
                if (((Label)grdCertificados.Rows[i].FindControl("lblFirmaDigitalGRDCER")).Text.Trim() == "N")
                {
                    if (((CheckBox)grdCertificados.Rows[i].FindControl("chkSeleccionaPend")).Checked == true)
                    {
                        if (((Label)grdCertificados.Rows[i].FindControl("lblCodigoIdentifiacionGRDCER")).Text.Trim() == "R")
                        {
                            impresionJuridica("N", ((Label)grdCertificados.Rows[i].FindControl("lblCodigoSocioGRDCER")).Text, ((Label)grdCertificados.Rows[i].FindControl("lblCodigoPlazoGRDCER")).Text, out sNombreArchivoOUT, out sRutaPDF, out sMensajeError, out sEtiqueta);
                            if (sMensajeError.Length != 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                            }
                        }
                        else
                        {
                            impresionNaturales("N", ((Label)grdCertificados.Rows[i].FindControl("lblCodigoSocioGRDCER")).Text, ((Label)grdCertificados.Rows[i].FindControl("lblCodigoPlazoGRDCER")).Text, out sNombreArchivoOUT, out sRutaPDF, out sMensajeError, out sEtiqueta);
                            if (sMensajeError.Length != 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                            }
                        }

                        CrearCamposFirmas(sRutaPDF, sFirma, sRutaDestino + @"\" + sNombreArchivoOUT, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                            return;
                        }

                        _recuperaFirmas(ddlUsuariosFirmas.SelectedValue, out sRutaCertificado, out sPassword, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                            return;
                        }

                        SignPDF(sRutaCertificado, sPassword, PdfSignatureAppearance.CERTIFIED_FORM_FILLING, sRutaDestino + @"\" + sNombreArchivoOUT, sFirma, sRutaPDF, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length == 0)
                        {
                            Byte[] bytes = File.ReadAllBytes(sRutaPDF);
                            String file = Convert.ToBase64String(bytes);

                            DataRow dw = dt.NewRow();

                            dw["CODIGO_PLAZO"] = ((Label)grdCertificados.Rows[i].FindControl("lblCodigoPlazoGRDCER")).Text;
                            dw["DOCUMENTO"] = file;
                            dw["USU_FIRMA"] = ddlUsuariosFirmas.SelectedValue;

                            dt.Rows.Add(dw);

                            zip.AddFile(sRutaPDF, "");
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                        }
                    }
                }
            }

            if (dt.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ningun registro");
                return;
            }

            if (Directory.Exists(sRutaZip))
            {
                Directory.Delete(sRutaZip, true);
            }

            zip.Save(sRutaZip + ".zip");

            ds.Tables.Add(dt);

            _guardarDocumento("D", "DOCUMENTOS FIRMADOS: USUARIO FIRMA: " + ddlUsuariosFirmas.SelectedValue, ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                for (int i = 0; i < grdCertificados.Rows.Count; i++)
                {
                    for (int j = 0; j < dt.Rows.Count; j++)
                    {
                        if (((Label)grdCertificados.Rows[i].FindControl("lblCodigoPlazoGRDCER")).Text == dt.Rows[j]["CODIGO_PLAZO"].ToString())
                            ((Label)grdCertificados.Rows[i].FindControl("lblFirmaDigitalGRDCER")).Text = "S";
                    }

                }

                Response.Redirect("~/printxls.aspx?archivo=" + sRutaZip + ".zip");
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de generar la firma" + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea, "Exception : GENERAR FIRMA");
        }
    }

    private void _recuperaFirmas(string sCodigoUsuario, out string sFirma, out string sPassword, out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error;

        sFirma = "";
        sEtiqueta = "";
        sMensajeError = "";
        sPassword = "";

        try
        {
            DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).listaUsuariosCertificados("FI", sCodigoUsuario, CODIGOOPCION, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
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
                    sEtiqueta = "MENSAJE BD : FIRMAS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : FIRMAS";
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

            sEtiqueta = "Exception : FIRMAS";
            sMensajeError = "Ha ocurrido un error al momento de recuperar la información de las firmas." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void _guardarDocumento(string sClasePoliza, string sObservaciones, DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sPV_Error;

        try
        {
            if ((new clsCaja((objGeneral)Session["servidor"])).guardarDocumentosDPFFirmados(sClasePoliza, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                           ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                           ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                           sObservaciones, ds, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE BD : GUARDAR DOCUMENTO";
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
            sMensajeError = "Ha ocurrido un error al momento de guardar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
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
    #endregion

    private void base64()
    {
        Byte[] bytes = File.ReadAllBytes(@"C:\Firmas\ADRIANA ALEXANDRA ZEA COYAGO 121021101957.p12");
        String file = Convert.ToBase64String(bytes);
        txtDocumento64.Text = file;

        txtClaveEncriptada.Text = clsEncryptAES.EncryptStringAES(txtClaveEncriptada.Text);
    }

    protected void ddlTipoReporte_SelectedIndexChanged(object sender, EventArgs e)
    {
        divbtnGenPDFRep.Visible = false;
        divbtnRegFirmaReporte.Visible = false;

        if (ddlTipoReporte.SelectedValue == "R1")
        {
            divbtnGenPDFRep.Visible = true;

            if (divUsuariosFirma.Visible == true)
                divbtnRegFirmaReporte.Visible = true;
        }
    }

    protected void btnGeneraPDF_Click(object sender, EventArgs e)
    {
        string sNombreArchivoOUT, sRutaPDF;
        DataSet dsOUT = new DataSet();
        try
        {
            impresionPDFReporte("S", out dsOUT, out sNombreArchivoOUT, out sRutaPDF, out sMensajeError, out sEtiqueta);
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR DOCUMENTO PDF", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR DOCUMENTO PDF");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnFirmaReportes_Click(object sender, EventArgs e)
    {
        string sNombreArchivoOUT, sRutaPDF, sFirma = "F1", sRutaCertificado, sPassword, sOutSecuenciaRep;

        try
        {
            DataSet ds = new DataSet();

            string sRutaDestino = @"\tempRepDPFCampos";
            Directory.CreateDirectory(sRutaDestino);

            impresionPDFReporte("N", out ds, out sNombreArchivoOUT, out sRutaPDF, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            }

            if (ds.Tables[0].Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No existe ningun registro para generar la firma.");
                return;
            }

            CrearCamposFirmas(sRutaPDF, sFirma, sRutaDestino + @"\" + sNombreArchivoOUT, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            _recuperaFirmas(ddlUsuariosFirmaReportes.SelectedValue, out sRutaCertificado, out sPassword, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            SignPDF(sRutaCertificado, sPassword, PdfSignatureAppearance.CERTIFIED_FORM_FILLING, sRutaDestino + @"\" + sNombreArchivoOUT, sFirma, sRutaPDF, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                Byte[] bytes = File.ReadAllBytes(sRutaPDF);
                String file = Convert.ToBase64String(bytes);

                if ((new clsCaja((objGeneral)Session["servidor"])).GuardaReportesFirmados("GRABAR", ddlTipoReporte.SelectedValue, ddlTipoReporte.SelectedItem.ToString(), ddlUsuariosFirmaReportes.SelectedValue, "REPORTE GENERADO POR EL USUARIO: " + ((objUsario)Session["usuarios"]).SCodigoUser + " " + ((objUsario)Session["usuarios"]).SNomApe + " FECHA: " + System.DateTime.Now, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                           ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                           ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                           "N", file, "-1", out sOutSecuenciaRep, ds, out sPV_Error, out sError))
                {
                    if (sPV_Error.Length == 0)
                    {
                        Response.Redirect("~/printxls.aspx?archivo=" + sRutaPDF);
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DOCUMENTO REPORTE", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR DOCUMENTO REPORTE");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DOCUMENTO REPORTE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR DOCUMENTO REPORTE");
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR FIRMA REPORTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR FIRMA REPORTE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscarReportes_Click(object sender, EventArgs e)
    {
        try
        {
            grdDetalleReportes.DataSource = null;
            grdDetalleReportes.DataBind();

            (new clsValidacion()).ValidaFecha("2", txtFecIniBusqueda.Text, txtFecFinBusqueda.Text, out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError);
                return;
            }

            DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).listaReportesFirmados("CAB", "-1", txtFecIniBusqueda.Text, txtFecFinBusqueda.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdReportesFirmados.DataSource = ds.Tables[0];
                    grdReportesFirmados.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD :LISTA REPORTES FIRMADOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD :LISTA REPORTES FIRMADOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :LISTA REPORTES FIRMADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :LISTA REPORTES FIRMADOS");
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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :LISTA REPORTES FIRMADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :LISTA REPORTES FIRMADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdReportesFirmados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "detalle")
        {
            try
            {
                for (int i = 0; i < grdReportesFirmados.Rows.Count; i++)
                    grdReportesFirmados.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdReportesFirmados.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).listaReportesFirmados("DET", ((Label)grdReportesFirmados.Rows[sNUMROW].FindControl("lblSecuenciaRepGRDREPFIR")).Text, "01/01/1900", "01/01/1900", out sPV_Error, out sError);
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        grdDetalleReportes.DataSource = ds.Tables[0];
                        grdDetalleReportes.DataBind();
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DETALLE REPORTES", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DETALLES REPORTES");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DETALLE REPORTES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DETALLES REPORTES");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE REPORTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLES REPORTES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "imprimir")
        {
            for (int i = 0; i < grdReportesFirmados.Rows.Count; i++)
                grdReportesFirmados.Rows[i].BackColor = System.Drawing.Color.White;

            int sNUMROW = int.Parse(e.CommandArgument.ToString());

            grdReportesFirmados.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "IMPRIMIR DOCUMENTO", "ImprimePDFReporte();", true);
        }
    }

    protected void grdReportesFirmados_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onclick", "myButtonRep(" + e.Row.RowIndex + ")");
        }
    }

    protected void btnGenRepFirmado_Click(object sender, EventArgs e)
    {
        try
        {
            string sNombreArchivoPDF = "ReporteDPF_" + ((objUsario)Session["usuarios"]).SCodigoUser;
            string sUnidad = "C", //***Nombre de la Unidad en donde se va almacenar los archivos descargado
                                   sNombreDirectorio = "temReporteDPF", //****nombre de la carpeta en donde se va guardar los archivos.
                                   sNombreArchivo = sNombreArchivoPDF + "_" + DateTime.Now.Ticks;//***nombre del archivo
            string rutaPrin = sUnidad + @":\" + sNombreDirectorio;
            Directory.CreateDirectory(rutaPrin);

            string sFile = rutaPrin + @"\" + sNombreArchivo + ".pdf";

            File.Delete(sFile);//***Eliminamos el Archivo 
            byte[] bytes = Convert.FromBase64String(((Label)grdReportesFirmados.Rows[int.Parse(txtNumRegGRDREP.Text)].FindControl("lblDocumentoGRDREPFIR")).Text);
            File.WriteAllBytes(rutaPrin + @"\" + sNombreArchivo + ".pdf", bytes);

            Response.Redirect("~/printxls.aspx?archivo=" + sFile);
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR REPORTE FIRMADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR REPORTE FIRMADO");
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