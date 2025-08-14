using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosTarjetasCredito;
using CapaDeValidacion;
using iTextSharp.text;
using iTextSharp.text.pdf;

public partial class TarjetasCredito_TCCambioPin : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "TAR_CAMBIO_PIN";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            txtNumeroTarjeta.Enabled = false;
            txtIdentificacion.Enabled = false;
            btnImprimr.Enabled = false;

            credencialesLstTarjetas(out sMensajeError, out sEtiqueta);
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

            CargarCredenciales(out sMensajeError, out sEtiqueta);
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
            rblTipoBusqueda_SelectedIndexChanged(null, null);
        }
    }

    private void credencialesLstTarjetas(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sError, sPVError;

        try
        {
            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarCredenciales("1", out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    lbllink.Text = ds.Tables[0].Rows[0]["URL"].ToString();
                    lblUser.Text = ds.Tables[0].Rows[0]["USUARIO"].ToString();
                    lblPassowrd.Text = ds.Tables[0].Rows[0]["CONTRASENA"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : CREDENCIALES";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : CREDENCIALES";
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

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void CargarCredenciales(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sError, sPVError;

        try
        {
            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarCredenciales("2", out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    lblURL.Text = ds.Tables[0].Rows[0]["URL"].ToString();
                    lblUsuario.Text = ds.Tables[0].Rows[0]["USUARIO"].ToString();
                    lblContrasena.Text = ds.Tables[0].Rows[0]["CONTRASENA"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : CREDENCIALES";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : CREDENCIALES";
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

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    #region CAMBIO PIN
    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        txtNumeroTarjeta.Text = "";
        txtIdentificacion.Text = "";
        txtpinActual.Text = "";
        txtPinNuevo.Text = "";
    }

    protected void btnCabiarPin_Click(object sender, EventArgs e)
    {
        string sRespuesta = "", sMensajeError, sEtiqueta, sCodigoError, sMensajeErrorWebServices, sMensajeWS, sOUTSecuenciaPin, codigoError, sPVError, sErrorDB;

        try
        {
            if (txtNumeroTarjeta.Text.Length == 0 || txtIdentificacion.Text.Length == 0 || txtpinActual.Text.Length == 0 || txtPinNuevo.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que completar la información.");
                return;
            }

            #region Se valida que el Usuario logeado no pueda realizar transacciones sobre su misma tarjeta
            var clsComun = new clsComun();
            Boolean validateTransactionTC = clsComun.ValidateUserTransactionTC(((objGeneral)Session["servidor"]), ((objUsario)Session["usuarios"]).SCodigoUser, txtCodigoSocio.Text);
            if (!validateTransactionTC)
            {
                OKMessageBox1.ShowMessage(clsComun.MsgValidateTransactionTC(), "Información");
                return;
            }
            #endregion

            //--Validamos la tarjeta
            (new clsWSCaptec())._cambioPin(lblURL.Text + @"validarTarjeta/" + txtIdentificacion.Text + "/" + txtNumeroTarjeta.Text.Substring(txtNumeroTarjeta.Text.Length - 4, 4) + "", lblUsuario.Text, lblContrasena.Text, out sRespuesta, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                var sError = new JavaScriptSerializer().Deserialize<clsJSONPin>(sRespuesta);
                sCodigoError = sError.status.codigoRespuesta;
                if (sCodigoError != "000")
                {
                    OKMessageBox1.ShowMessage(sCodigoError + " " + sError.status.mensajeRespuesta);
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            //--Validamos el pin
            (new clsWSCaptec())._cambioPin(lblURL.Text + @"validarPin/" + txtIdentificacion.Text + "/" + txtNumeroTarjeta.Text.Substring(txtNumeroTarjeta.Text.Length - 4, 4) + "/" + txtpinActual.Text, lblUsuario.Text, lblContrasena.Text, out sRespuesta, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                var sError = new JavaScriptSerializer().Deserialize<clsJSONPin>(sRespuesta);
                sCodigoError = sError.status.codigoRespuesta;
                if (sCodigoError != "000")
                {
                    OKMessageBox1.ShowMessage(sCodigoError + " " + sError.status.mensajeRespuesta);
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).guardarCambioPin(txtIDNumeroTarjeta.Text, txtpinActual.Text, txtPinNuevo.Text, "CP", txtObservaciones.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                            ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,

                                                                                                               //--DATOS WEB SERVICES
                                                                                                               lblURL.Text + @"cambiarPin/" + txtIdentificacion.Text + "/" + txtNumeroTarjeta.Text.Substring(txtNumeroTarjeta.Text.Length - 4, 4) + "/" + txtPinNuevo.Text, lblUsuario.Text, lblContrasena.Text, out sMensajeErrorWebServices, out sMensajeWS,
                                                                                                              out sOUTSecuenciaPin, out codigoError, out sPVError, out sErrorDB))
            {
                if (sPVError.Length == 0)
                {
                    if (sMensajeErrorWebServices.Length == 0)
                    {
                        if (sMensajeWS.Length == 0)
                        {
                            lblNumeroSecuencia.Text = sOUTSecuenciaPin;
                            btnImprimr.Enabled = true;
                            OKMessageBox1.ShowMessage("El cambio de pin se realizo exitosamente.");
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeWS);
                        }
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR_WS : CAMBIA PIN", sMensajeErrorWebServices, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR_WS : CAMBIA PIN");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CAMBIA PIN", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CAMBIA PIN");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CAMBIA PIN", sErrorDB, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CAMBIA PIN");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CAMBIA PIN", "" + ex + " - " + sRespuesta, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CAMBIA PIN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdListaTarjetas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdListaTarjetas.Rows.Count; i++)
                    grdListaTarjetas.Rows[i].BackColor = System.Drawing.Color.White;

                int numRow = int.Parse(e.CommandArgument.ToString());

                grdListaTarjetas.Rows[numRow].BackColor = System.Drawing.Color.Yellow;

                txtNumeroTarjeta.Text = ((Label)grdListaTarjetas.Rows[numRow].FindControl("lblNumTarRealEnmaGRDLSTTAR")).Text;
                txtIDNumeroTarjeta.Text = ((Label)grdListaTarjetas.Rows[numRow].FindControl("lblIDTarjetaGRDLSTTAR")).Text;

                txtIdentificacion.Text = lblIdentificacion.Text;
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR TARJETA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR TARJETA");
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

    protected void btnImprimr_Click(object sender, EventArgs e)
    {
        impresion(lblNumeroSecuencia.Text);
    }
    #endregion

    #region IMPRESION
    private void impresion(string secuencia)
    {
        try
        {
            string sPVError, sError, sSucursal = "", sNumCuenta = "", sNumTarjeta = "";

            r2d2 r = new r2d2();
            if (secuencia.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la secuencia");
                return;
            }

            string fic = r.pathTemp + @"temp\CambioPin" + DateTime.Now.Ticks + ".pdf";

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).listaCambioPin("NS", "-1", secuencia, "",
                                                                                                  "01/01/1900", "01/01/1900", out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS IMPRESION", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            iTextSharp.text.Document Doc = new iTextSharp.text.Document();

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            // writer.PageEvent = new PDFFooter();
            Doc.SetMargins(02, 02, 10, 10);
            Doc.Open();


            PdfContentByte cb = writer.DirectContent;
            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
            Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
            Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
            Font letraTitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.NORMAL);
            Font letracabs = FontFactory.GetFont(FontFactory.COURIER, 8, Font.ITALIC, BaseColor.WHITE);

            PdfPTable tTitIni = new PdfPTable(1);
            tTitIni.WidthPercentage = 100;
            tTitIni.TotalWidth = page.Width - 90;
            tTitIni.HorizontalAlignment = 0;
            float[] widthstTitIni = new float[] { .5f };
            tTitIni.SetWidths(widthstTitIni);

            PdfPTable tTitCuadro1 = new PdfPTable(2);
            tTitCuadro1.WidthPercentage = 100;
            //tTitCuadro.TotalWidth = page.Width - 80;
            tTitCuadro1.HorizontalAlignment = 0;
            float[] widthstTitCuadro1 = new float[] { .2f, .5f };
            tTitCuadro1.SetWidths(widthstTitCuadro1);


            iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\AvanDifBloc_cab.jpg");
            imagen.BorderWidth = 0;
            imagen.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
            imagen.UseVariableBorders = true;
            imagen.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
            float percentage = 0.0f;
            percentage = 100 / imagen.Width;
            imagen.ScalePercent(percentage * 100);
            imagen.ScaleAbsolute(130, 40);

            PdfPCell celd = new PdfPCell(new Phrase("CAMBIO DE PIN TARJETA DE CRÉDITO\n\n", letravalorTot));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            tTitIni.AddCell(celd);

            PdfPCell celdaImg = new PdfPCell((imagen));
            celdaImg.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdaImg.UseVariableBorders = true;
            celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
            celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
            celdaImg.PaddingTop = 0f;
            celdaImg.PaddingBottom = 0f;
            celdaImg.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
            celdaImg.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
            tTitCuadro1.AddCell(celdaImg);

            PdfPCell celdaImg1 = new PdfPCell((tTitIni));
            celdaImg1.HorizontalAlignment = Element.ALIGN_CENTER;
            celdaImg1.UseVariableBorders = true;
            celdaImg1.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
            celdaImg1.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
            celdaImg1.PaddingTop = 0f;
            celdaImg1.PaddingBottom = 0f;
            celdaImg1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
            celdaImg1.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
            tTitCuadro1.AddCell(celdaImg1);

            Doc.Add(tTitCuadro1);

            PdfPTable tInfoBasica = new PdfPTable(4);
            tInfoBasica.WidthPercentage = 60;
            tInfoBasica.TotalWidth = page.Width - 60;
            tInfoBasica.HorizontalAlignment = 1;
            float[] widthsInfoBasica = new float[] { .4f, .3f, .3f, .4f };
            tInfoBasica.SetWidths(widthsInfoBasica);


            PdfPCell celd1 = new PdfPCell(new Phrase("Fecha: ", letraTabla));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_RIGHT;
            tInfoBasica.AddCell(celd1);

            PdfPCell celd2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["fecha_sistema"].ToString(), letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
            celd2.UseVariableBorders = true;
            celd2.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
            celd2.Colspan = 3;
            tInfoBasica.AddCell(celd2);

            PdfPCell celdVACIA = new PdfPCell(new Phrase("  \n", letravalor));
            celdVACIA.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdVACIA.HorizontalAlignment = Element.ALIGN_LEFT;
            celdVACIA.Colspan = 4;
            tInfoBasica.AddCell(celdVACIA);

            PdfPCell celd3 = new PdfPCell(new Phrase("Número de Tarjeta: ", letraTabla));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_RIGHT;
            tInfoBasica.AddCell(celd3);

            PdfPCell celd4 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["id_numero_tarjeta"].ToString(), letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd4.HorizontalAlignment = Element.ALIGN_LEFT;
            celd4.UseVariableBorders = true;
            celd4.Colspan = 3;
            tInfoBasica.AddCell(celd4);

            PdfPCell celd7 = new PdfPCell(new Phrase("Tipo de tarjeta: ", letraTabla));
            celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd7.HorizontalAlignment = Element.ALIGN_RIGHT;
            tInfoBasica.AddCell(celd7);

            PdfPCell celd8 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["tipo_tarjeta"].ToString(), letravalor));
            celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd8.HorizontalAlignment = Element.ALIGN_LEFT;
            celd8.Colspan = 3;
            tInfoBasica.AddCell(celd8);

            PdfPCell celd9 = new PdfPCell(new Phrase("Modelo: ", letraTabla));
            celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd9.HorizontalAlignment = Element.ALIGN_RIGHT;
            tInfoBasica.AddCell(celd9);

            PdfPCell celd10 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["modelo"].ToString(), letravalor));
            celd10.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd10.HorizontalAlignment = Element.ALIGN_LEFT;
            celd10.UseVariableBorders = true;
            celd10.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
            celd10.Colspan = 3;
            tInfoBasica.AddCell(celd10);

            PdfPCell celdVACIA0 = new PdfPCell(new Phrase("  \n", letravalor));
            celdVACIA0.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdVACIA0.HorizontalAlignment = Element.ALIGN_LEFT;
            celdVACIA0.Colspan = 4;
            tInfoBasica.AddCell(celdVACIA0);

            PdfPCell celd15 = new PdfPCell(new Phrase("Identificación: ", letraTabla));
            celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd15.HorizontalAlignment = Element.ALIGN_RIGHT;
            tInfoBasica.AddCell(celd15);

            if (ds.Tables[0].Rows.Count > 0)
            {
                PdfPCell celd16 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["mcli_numero_id"].ToString(), letravalor));
                celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                celd16.Colspan = 3;
                tInfoBasica.AddCell(celd16);
            }
            else
            {
                PdfPCell celd16 = new PdfPCell(new Phrase(" ", letravalor));
                celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                celd16.Colspan = 3;
                tInfoBasica.AddCell(celd16);
            }

            PdfPCell celd19 = new PdfPCell(new Phrase("Socio: ", letraTabla));
            celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd19.HorizontalAlignment = Element.ALIGN_RIGHT;
            tInfoBasica.AddCell(celd19);

            if (ds.Tables[0].Rows.Count > 0)
            {
                PdfPCell celd20 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["nombre_socio"].ToString(), letravalor));
                celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                celd20.Colspan = 3;
                tInfoBasica.AddCell(celd20);
            }
            else
            {
                PdfPCell celd20 = new PdfPCell(new Phrase(" ", letravalor));
                celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                celd20.Colspan = 3;
                tInfoBasica.AddCell(celd20);
            }

            PdfPCell celd21 = new PdfPCell(new Phrase("Agencia: ", letraTabla));
            celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd21.HorizontalAlignment = Element.ALIGN_RIGHT;
            tInfoBasica.AddCell(celd21);

            PdfPCell celd22 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["descripcion_sucursal"].ToString(), letravalor));
            celd22.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd22.HorizontalAlignment = Element.ALIGN_LEFT;
            celd22.UseVariableBorders = true;
            celd22.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
            celd22.Colspan = 3;
            tInfoBasica.AddCell(celd22);

            PdfPCell celdVACIA1 = new PdfPCell(new Phrase("  \n", letravalor));
            celdVACIA1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdVACIA1.HorizontalAlignment = Element.ALIGN_LEFT;
            celdVACIA1.Colspan = 4;
            tInfoBasica.AddCell(celdVACIA1);

            PdfPCell celd29 = new PdfPCell(new Phrase("Observación: ", letraTabla));
            celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd29.HorizontalAlignment = Element.ALIGN_RIGHT;
            tInfoBasica.AddCell(celd29);

            PdfPCell celd30 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["observaciones"].ToString(), letravalor));
            celd30.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd30.HorizontalAlignment = Element.ALIGN_LEFT;
            celd30.UseVariableBorders = true;
            celd30.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
            celd30.Colspan = 3;
            tInfoBasica.AddCell(celd30);

            PdfPCell celdVACIA2 = new PdfPCell(new Phrase("  \n", letravalor));
            celdVACIA2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdVACIA2.HorizontalAlignment = Element.ALIGN_LEFT;
            celdVACIA2.Colspan = 4;
            tInfoBasica.AddCell(celdVACIA2);

            PdfPCell celd47 = new PdfPCell(new Phrase("Por la Cooperativa\n\n\n", letraTabla));
            celd47.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd47.HorizontalAlignment = Element.ALIGN_CENTER;
            celd47.Colspan = 2;
            tInfoBasica.AddCell(celd47);

            PdfPCell celd48 = new PdfPCell(new Phrase("Tarjeta habiente\n\n\n", letraTabla));
            celd48.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd48.HorizontalAlignment = Element.ALIGN_CENTER;
            celd48.Colspan = 2;
            tInfoBasica.AddCell(celd48);

            PdfPCell celd49 = new PdfPCell(new Phrase("__________________________________\n\n"
            + ds.Tables[0].Rows[0]["nombre_usuario"].ToString(), letraTabla));
            celd49.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd49.HorizontalAlignment = Element.ALIGN_CENTER;
            celd49.Colspan = 2;
            tInfoBasica.AddCell(celd49);

            if (ds.Tables[0].Rows.Count > 0)
            {
                PdfPCell celd50 = new PdfPCell(new Phrase("__________________________________\n\n"
                + ds.Tables[0].Rows[0]["nombre_socio"].ToString(), letraTabla));
                celd50.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd50.HorizontalAlignment = Element.ALIGN_CENTER;
                celd50.Colspan = 2;
                tInfoBasica.AddCell(celd50);
            }
            else
            {
                PdfPCell celd50 = new PdfPCell(new Phrase("__________________________________\n\n"
                + "\n"
                + "Socio", letraTabla));
                celd50.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd50.HorizontalAlignment = Element.ALIGN_CENTER;
                celd50.Colspan = 2;
                tInfoBasica.AddCell(celd50);
            }

            Doc.Add(tInfoBasica);

            PdfPTable tTitCuadro2 = new PdfPTable(2);
            tTitCuadro2.WidthPercentage = 150;
            //tTitCuadro.TotalWidth = page.Width - 80;
            tTitCuadro2.HorizontalAlignment = 0;
            float[] widthstTitCuadro2 = new float[] { .2f, .8f };
            tTitCuadro2.SetWidths(widthstTitCuadro2);

            iTextSharp.text.Image imagenPie = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\AvanDifBloc_pie.jpg");
            imagenPie.BorderWidth = 0;
            imagenPie.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
            imagenPie.UseVariableBorders = true;
            imagenPie.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
            float percentage1 = 20.20f;
            percentage1 = 100 / imagenPie.Width;
            imagenPie.ScalePercent(percentage1 * 100);
            imagenPie.ScaleAbsolute(592, 150);

            imagenPie.SetAbsolutePosition(0, 485);
            Doc.Add(imagenPie);

            Doc.Add(tTitCuadro2);

            System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new StringReader(html));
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
            OKMessageBox1.ShowMessage("Error: Revise los datos ingresados. " + ex.Message, "Atención");
        }
    }
    #endregion

    #region RESETEAR PIN
    protected void btnNuevoRP_Click(object sender, EventArgs e)
    {

    }

    protected void btnResetear_Click(object sender, EventArgs e)
    {
        string sRespuesta, sMensajeError, sEtiqueta, sCodigoError;

        if (txtNumeroTarjeta.Text.Length == 0 || lblIdentificacion.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que completar la información.");
            return;
        }

        #region Se valida que el Usuario logeado no pueda realizar transacciones sobre su misma tarjeta
        var clsComun = new clsComun();
        Boolean validateTransactionTC = clsComun.ValidateUserTransactionTC(((objGeneral)Session["servidor"]), ((objUsario)Session["usuarios"]).SCodigoUser, txtCodigoSocio.Text);
        if (!validateTransactionTC)
        {
            OKMessageBox1.ShowMessage(clsComun.MsgValidateTransactionTC(), "Información");
            return;
        }
        #endregion

        try
        {
            //--Validamos la tarjeta
            (new clsWSCaptec())._cambioPin(lblURL.Text + @"validarTarjeta/" + lblIdentificacion.Text + "/" + txtNumeroTarjeta.Text.Substring(txtNumeroTarjeta.Text.Length - 4, 4) + "", lblUsuario.Text, lblContrasena.Text, out sRespuesta, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                var sError = new JavaScriptSerializer().Deserialize<clsJSONPin>(sRespuesta);
                sCodigoError = sError.status.codigoRespuesta;
                if (sCodigoError != "000")
                {
                    OKMessageBox1.ShowMessage(sCodigoError + " " + sError.status.mensajeRespuesta);
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            //--Cambiar pin
            (new clsWSCaptec())._cambioPin(lblURL.Text + @"resetearPin/" + lblIdentificacion.Text + "/" + txtNumeroTarjeta.Text.Substring(txtNumeroTarjeta.Text.Length - 4, 4) + "", lblUsuario.Text, lblContrasena.Text, out sRespuesta, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                var sError = new JavaScriptSerializer().Deserialize<clsJSONResetPin>(sRespuesta);
                sCodigoError = sError.status.codigoRespuesta;
                if (sCodigoError != "000")
                {
                    OKMessageBox1.ShowMessage(sCodigoError + " " + sError.status.mensajeRespuesta);
                    return;
                }
                else
                {
                    txtPinGenerado.Text = sError.response;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            OKMessageBox1.ShowMessage("Cambio de PIN exitoso.");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RESETEAR PIN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RESETEAR PIN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    #endregion

    #region BUSQUEDA DE SOCIOS
    protected void btnBuscarSocio_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "~/ListadoSocioPopupIngre.aspx?tipo=1");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void btnConsultas_Click(object sender, EventArgs e)
    {
        string Respuestas, sMensajeError, sEtiqueta;

        string sPVError, sError;

        string tipoBusqueda = "CODIGO";
        string cedula = "";
        try
        {
            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).BuscarSocioPagos(tipoBusqueda, "", txtCodigoSocio.Text, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        cedula = ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
                        lblIdentificacion.Text = ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
                        lblNombreSocio.Text = ds.Tables[0].Rows[0]["mcli_apellido_pat"].ToString() + " " +
                                              ds.Tables[0].Rows[0]["mcli_apellido_mat"].ToString() + " " +
                                              ds.Tables[0].Rows[0]["mcli_nombres"].ToString();
                    }
                    else
                    {
                        sEtiqueta = "ERROR: BUSCAR SOCIO";
                        sMensajeError = "No se pudo encontrar";
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                        return;
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSCAR SOCIO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSCAR SOCIO");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR SOCIO");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR SOCIO");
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
            (new clsWSCaptec())._ConsumirWebServices(lbllink.Text + "servicio_avance_tarjeta.php?wsdl", lblUser.Text, lblPassowrd.Text, "ConsultaTarjetasActivas", "cedula", cedula, out Respuestas, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                int iposY = 0;
                int iposX = 0;

                iposX = Respuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = Respuestas.IndexOf("</return>");

                Respuestas = Respuestas.Substring(iposX, iposY - iposX);

                char[] delimiterChars = { '/' };
                string[] words = Respuestas.Split(delimiterChars);

                char[] sChars = { '|' };
                string[] sCharsVerificar = words[0].Split(sChars);

                if (sCharsVerificar.Length != 1)
                {
                    DataTable dataSDTDATOS = new DataTable();

                    dataSDTDATOS.Columns.Add(new DataColumn("ID_TARJETA"));
                    dataSDTDATOS.Columns.Add(new DataColumn("NUM_TARJETA_REAL_ENMASCARADA"));
                    dataSDTDATOS.Columns.Add(new DataColumn("ESTADO_PLASTICO"));
                    dataSDTDATOS.Columns.Add(new DataColumn("CUEN_NUMERO_CUENTA"));

                    for (int i = 0; i < words.Length; i++)
                    {

                        string[] wordsChars = words[i].Split(sChars);

                        DataRow dw = dataSDTDATOS.NewRow();

                        DataSet ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarDatosSql("select cuen_numero_cuenta from tc_tarjetas_activas where id_numero_tarjeta = " + wordsChars[0], out sError));

                        dw["ID_TARJETA"] = wordsChars[0];
                        dw["NUM_TARJETA_REAL_ENMASCARADA"] = wordsChars[1];
                        dw["ESTADO_PLASTICO"] = wordsChars[2];
                        dw["CUEN_NUMERO_CUENTA"] = ds.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString();

                        dataSDTDATOS.Rows.Add(dw);
                    }


                    grdListaTarjetas.DataSource = dataSDTDATOS;
                    grdListaTarjetas.DataBind();

                    btnBuscar_Click(null, null);
                }
                else
                {
                    OKMessageBox1.ShowMessage(Respuestas, "MENSAJE WS");
                }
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTAR TARJETAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTAR TARJETAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    #endregion

    #region CAMBIOS REALIZADOS
    private void listaCambiosRealizados(out string sMensajeError, out string sEtiqueta)
    {
        string sError, codigoSocio = "-1", numeroTarjeta = "", sPV_Error;

        sEtiqueta = "";
        sMensajeError = "";


        try
        {
            codigoSocio = txtCodigoSocio.Text;
            /*if (rblTipoBusqueda.SelectedValue == "SO")
                codigoSocio = txtReferencia.Text;
            if (rblTipoBusqueda.SelectedValue == "NT")
                numeroTarjeta = txtReferencia.Text;*/

            DataSet ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).listaCambioPin(rblTipoBusqueda.SelectedValue, codigoSocio, "-1", numeroTarjeta,
                                                                                                    TxtFechaInicial.Text, txtFechaFinal.Text, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdCambiosRealizados.DataSource = ds.Tables[0];
                    grdCambiosRealizados.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD: CAMBIOS REALIZADOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : CAMBIOS REALIZADOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception: CAMBIOS REALIZADOS";
            sMensajeError = "" + ex;
        }
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtReferencia.Text = "";
        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        divFechas.Visible = false;
        divReferencia.Visible = false;

        if (rblTipoBusqueda.SelectedValue == "FE")
            divFechas.Visible = true;
        else
            divReferencia.Visible = true;
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        listaCambiosRealizados(out sMensajeError, out sEtiqueta);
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

    protected void btnImprimirPDF_Click(object sender, EventArgs e)
    {
        try
        {
            impresion(((Label)grdCambiosRealizados.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("lblSecuenciaGRDCAM")).Text);
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }

    protected void grdCambiosRealizados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "imprimirPDF")
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "IMPRIMIR PDF", "imprimirPDF();", true);
        }
    }

    protected void grdCambiosRealizados_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onclick", "myButton_onclick(" + e.Row.RowIndex + ")");
        }
    }
    #endregion
}