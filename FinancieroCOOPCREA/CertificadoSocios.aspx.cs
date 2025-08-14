using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatos;
using CapaDatosObjetos;
using System.Data;
using System.Collections.Specialized;
using System.IO;
using Neodynamic.SDK.Web;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Net;
using CapaDeDatosCaja;
using System.Diagnostics;
using CapaDeValidacion;
using Image = iTextSharp.text.Image;

public partial class CertificadoSocios : System.Web.UI.Page
{
    string Pverror;
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string sMensaje;
    const string PRINTER_COMMANDS = "-PrinterCommands";
    const string CODIGO_OPCION = "B21_F_CAJ_CERTIFICADO_SOCIO";

    protected void Page_Load(object sender, EventArgs e)
    {
        OKMessageBox1.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OkButtonPressed);
        //SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        //SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);

    }

    r2d2 r = new r2d2();

    protected void txtCodSocio_TextChanged(object sender, EventArgs e)
    {
        CargarDatos();
        CargarDatosReimpresion();
        CargarCuentas();
    }
    void CargarDatos()
    {
        string sPV_Error = "";
        try
        {
            if (txtCodSocio.Text.Length != 0)
            {

                grdDatosSocio.Visible = true;
                Button5.Visible = true;
                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];


                r2d2 rd = new r2d2();
                List<string> L = rd.sith(txtCodSocio.Text);
                txtCodSocio.Text = L[0].ToString();


                DataSet dt1 = ((new clsCaja(objGen)).DatosSocioCetificaciones(txtCodSocio.Text, out sPV_Error, out sError));

                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        txtNomSocio.Text = dt1.Tables[0].Rows[0]["NOMBRES"].ToString();
                        lblCedula.Text = dt1.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
                        lblTelef.Text = dt1.Tables[0].Rows[0]["Telefono"].ToString();
                        lblEmail.Text = dt1.Tables[0].Rows[0]["EMAIL"].ToString();
                        lblTipoPersona.Text = dt1.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();

                        grdDatosSocio.DataSource = dt1.Tables[0];
                        grdDatosSocio.DataBind();

                        if (grdDatosSocio.Rows.Count != 0)
                        {
                            btnImpCertificado.Enabled = true;
                        }
                        ddlTipoCertificado_SelectedIndexChanged(null, null);
                    }
                    else
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS SOCIOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS SOCIOS");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SOCIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SOCIOS");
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
                OKMessageBox1.ShowMessage("Tiene que Ingresar el Codigo del Socio...");
                txtNomSocio.Text = null;
                grdDatosSocio.Visible = false;
                btnImpCertificado.Enabled = false;

            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS SOCIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS SOCIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }
    private void CargarCuentas()
    {
        try
        {
            DataTable dtCuen = new DataTable();

            DataTable dtCuentas = new DataTable("CuentasSocio");
            dtCuentas.Columns.Add("codigo_producto");
            dtCuentas.Columns.Add("nombre_producto");
            dtCuentas.Columns.Add("cuen_numero_cuenta");
            dtCuentas.Columns.Add("cuen_numero_libreta");
            dtCuentas.Columns.Add("cuen_nombre");
            dtCuentas.Columns.Add("cuen_cedula_bene");
            dtCuentas.Columns.Add("cuen_nombre_bene");
            dtCuentas.Columns.Add("tipo_cuenta");
            dtCuentas.Columns.Add("cuen_fecha_apertura");
            dtCuentas.Columns.Add("cod_menor_edad");
            dtCuentas.Columns.Add("suc_socio");

            string sNombre, sID, sPVError;
            DataSet dt = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).CargarDatosCuentas(((objUsario)Session["usuarios"]).SCodigoEmp, "1",
                                                                                                    txtCodSocio.Text, out sNombre, out sID, out sPVError, out sError);

            for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
            {
                if (dt.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString() == "1" && dt.Tables[0].Rows[i]["TIPO_CUENTA"].ToString() != "OT")
                {
                    dtCuentas.Rows.Add(dt.Tables[0].Rows[i]["codigo_producto"].ToString(),
                                       dt.Tables[0].Rows[i]["nombre_producto"].ToString(),
                                       dt.Tables[0].Rows[i]["cuen_numero_cuenta"].ToString(),
                                       dt.Tables[0].Rows[i]["cuen_numero_libreta"].ToString(),
                                       dt.Tables[0].Rows[i]["cuen_nombre"].ToString(),
                                       dt.Tables[0].Rows[i]["cuen_cedula_bene"].ToString(),
                                       dt.Tables[0].Rows[i]["cuen_nombre_bene"].ToString(),
                                       dt.Tables[0].Rows[i]["tipo_cuenta"].ToString(),
                                       dt.Tables[0].Rows[i]["cuen_fecha_apertura"].ToString(),
                                       dt.Tables[0].Rows[i]["cod_menor_edad"].ToString(),
                                       dt.Tables[0].Rows[i]["suc_socio"].ToString());
                }
            }

            dtCuentas.DefaultView.Sort = "tipo_cuenta DESC";
            dtCuen = dtCuentas;


            ddlCtasSocios.DataTextField = "CUEN_NUMERO_CUENTA";
            ddlCtasSocios.DataValueField = "CUEN_NUMERO_CUENTA";
            ddlCtasSocios.DataSource = dtCuen;
            ddlCtasSocios.DataBind();
            ddlCtasSocios_SelectedIndexChanged(null, null);

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Socio no tiene Cuentas Activas para cargar...");
            return;
        }

    }
    private void CargarCuentasCedulas()
    {
        try
        {
            string sNombre, sID, sPVError;
            //DataSet dt = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).CargarDatosCuentas(((objUsario)Session["usuarios"]).SCodigoEmp, "1",
            //                                                                                        txtCodSocio.Text, out sNombre, out sID, out sPVError, out sError);

            DataSet dt = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT codigo_producto, "
                              + "(SELECT descripcion FROM conf_productos where codigo_producto =a.codigo_producto and codigo_act_financiera = a.codigo_act_financiera and codigo_empresa = a.codigo_empresa) nombre_producto, "
                                      + "cuen_numero_cuenta, cuen_numero_libreta, tipo_firm_codigo, "
                                      + "(SELECT TIPO_FIRM_DESCRIPCION FROM CRED_TIPOS_FIRMANTES WHERE TIPO_FIRM_CODIGO = A.TIPO_FIRM_CODIGO)TIPO_FIRMANTE, "
                                      + "cuen_nombre, cuen_cedula_bene, cuen_nombre_bene, "
                                      + "a.tipo_cuenta, a.cuen_fecha_apertura, nvl(a.cod_menor_edad,0) cod_menor_edad, "
                                      + "(select codigo_sucursal from socios where codigo_socio=a.codigo_socio and rownum=1) as suc_socio "
                              + "FROM CAPTA_CUENTAS_SOCIOS a "
                              + "WHERE codigo_socio = " + txtCodSocio.Text
                              + "AND codigo_estado = 1 AND codigo_act_financiera = 1 AND codigo_tipo_cli = 1 AND codigo_moneda = 1 "
                              + "AND codigo_empresa = 1 "
                              + "and (a.cuen_numero_cuenta) in ( select min(t.cuen_numero_cuenta) from capta_cuentas_socios t "
                                                             + "where t.codigo_socio = a.codigo_socio "
                                                             + "and t.codigo_producto = a.codigo_producto group by  cuen_cedula_bene) order by tipo_cuenta desc", out sError));

            ddlCtasSocios.DataTextField = "CUEN_CEDULA_BENE";
            ddlCtasSocios.DataValueField = "TIPO_CUENTA";
            ddlCtasSocios.DataSource = dt.Tables[0];
            ddlCtasSocios.DataBind();
            ddlCtasSocios_SelectedIndexChanged(null, null);

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Socio no tiene Cuentas Activas para cargar...");
            return;
        }

    }

    private void CargarDatosReimpresion()
    {
        string sPV_Error = "";
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        r2d2 rd = new r2d2();

        DataSet dtCertificadosImpresos = ((new clsCaja(objGen)).DatosCertificadosImpresos(txtCodSocio.Text, out sPV_Error, out sError));

        grdCertificadosImpresos.DataSource = dtCertificadosImpresos.Tables[0];
        grdCertificadosImpresos.DataBind();


    }
    protected void btnRegresar_Click(object sender, EventArgs e)
    {
        Response.Redirect("informaciosocio.aspx?valor10=" + lblCU.Text + "&valor11=" + txtCodSocio.Text);
    }

    protected void btnImpCertificado_Click(object sender, EventArgs e)
    {
        if (ddlTipoCertificado.SelectedValue.Equals("1"))
        {
            if (ddlPeriodicidad.SelectedValue == "0")
            {
                OKMessageBox1.ShowMessage("Tiene que Seleccionar la Periodicidad para Generar el Certificado...");
                return;
            }

            if (lblTipoCta.Text.Trim().Length != 0)
            {
                if (lblTipoCta.Text.Equals("PRINCIPAL") || ddlCtasSocios.SelectedValue.Length == 0)
                {
                    ImprimirPdf();
                }
                else
                {
                    ImprimirPdfMenor();

                }
            }
            else 
            {
                OKMessageBox1.ShowMessage("Es necesario actualizar el tipo de cuenta en la opción Creanción de Cuentas.");
            }
        }

        if (ddlTipoCertificado.SelectedValue.Equals("2"))
        {
            if (lblTipoCta.Text.Trim().Length != 0)
            {
                if (lblTipoCta.Text.Equals("PRINCIPAL"))
                {
                    ImprimirPdfCuentaActiva();
                }

                if (lblTipoCta.Text.Equals("MENOR"))
                {
                    ImprimirPdfCuentaActivaMenor();
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Es necesario actualizar el tipo de cuenta en la opción Creanción de Cuentas.");
            }
        }

        if (ddlTipoCertificado.SelectedValue.Equals("3"))
        {
            ImprimirPdfCredito();
        }

    }

    private void GeneraNDCertificado()
    {
        if (ddlTipoCertificado.SelectedValue.Equals("3"))
        {
            VerificaSocio(out sMensaje);
            if (sMensaje.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensaje, "CERTIFICADOS SOCIOS.");
                return;
            }
        }

        try
        {
            if (lblTipoCta.Text.Equals("MENOR"))
            {
                lblContadorImpresion.Text = "1";
                btnImpCertificado.Visible = true;
                Button5.Visible = false;
                OKMessageBox2.ShowMessage("No se puede generar una Nota de Débito por Certificaciones a una cuenta de Menor, por favor realice la impresión de su certificado.", "CERTIFICADOS SOCIOS.");
            }
            else
            {
                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];

                string sNumTrans, sPVError, sDevFecha, sDevConcep;
                decimal banContador = 0;
                DataTable dtB = new DataTable();
                DataTable dtC = new DataTable();
                DataTable dtSeries = new DataTable();

                if ((new clsCaja(objGen)).GrabarNDCertificacion(objUse.SCodigoEmp, "1", "1", objUse.SCodSuc,
                                                            objUse.SCodAge, "1", "4", "3", "0", ddlCtasSocios.SelectedItem.Text, lblCedula.Text,
                                                             txtCodSocio.Text + objUse.SCodSuc, "2.25", "0", "GENERADO DESDE CERTIFICADOS PARA SOCIOS", objUse.SNombreMaquina, objUse.SCodigoUser,
                                                             dtB, dtC, lblCedula.Text, txtNomSocio.Text, "0", dtSeries, out sNumTrans, out sPVError, out sDevFecha, out sDevConcep, out sError))
                {
                    if (sPVError.Length != 0)
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : TRANSACCIONES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : TRANSACCIONES");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }
                    else
                    {
                        lblNumTransaccion.Text = sNumTrans;
                        lblFecha.Text = sDevFecha;
                        lblContadorImpresion.Text = "1";
                        btnImpCertificado.Visible = true;
                        Button5.Visible = false;
                        OKMessageBox2.ShowMessage("Se Genero Correctamente la Transacción Número: " + sNumTrans + " Puede realizar la impresión", "Certificado Socios");

                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : TRANSACCIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : TRANSACCIONES");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR PAGO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    private void ImprimirPdfCuentaActiva()
    {
        DataSet ds = null;
        string sPV_Error;
        try
        {
            string FechaVence = System.DateTime.Now.ToString("dd/MM/yyyy"); ;
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\CertSocioCuentasAct_" + sIP + ".pdf";

            string sPatrimonio;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            try
            {
                ds = ((new clsCaja(objGen)).CertificadoCuentaActiva(txtCodSocio.Text, out sPV_Error, out sError));
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        if (ds.Tables[0].Rows.Count == 0)
                        {
                            OKMessageBox1.ShowMessage("El Socio no tiene cuentas activas...");
                            return;
                        }
                    }
                    else
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS CUENTA ACTIVA", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS CUENTA ACTIVA");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS CUENTA ACTIVA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS CUENTA ACTIVA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS CUENTA ACTIVA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS CUENTA ACTIVA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string sCadenaPerNaJu = "";

            if (lblTipoPersona.Text == "1")
                sCadenaPerNaJu = "Que el(la) Sr(ra). " + txtNomSocio.Text + " portador(a) de la cédula de identidad ";
            else
                sCadenaPerNaJu = "Que " + txtNomSocio.Text + " con RUC ";

            clsTexto t = new clsTexto();

            //--------------INICIO PDF----------------

            //Document Doc = new Document(iTextSharp.text.PageSize.A4);
            //Doc.AddAuthor("Juancar Barrera");
            //Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            //Doc.SetMargins( 15.0f, 05.0f, 10.0f, 50);

            //Doc.SetMargins(25, 30, 05, 05);

            //  PdfWriter.GetInstance(Doc, new FileStream(fics, FileMode.Create));

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            //iTextSharp.text.Document Doc = new iTextSharp.text.Document();
            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(45, 40, 45, 18);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();

            // MARCAS DE AGUA pedido por Patricia Ñauta 21/11/2024
            float pageHeight = Doc.PageSize.Height;
            float pageWidth = Doc.PageSize.Width;
            string imagePath = @"C:\server\FinancieroCore\imagenes\CREA1.png";
            string pieImagePath = @"C:\server\FinancieroCore\imagenes\pie_logo.png";
            Image watermarkImage = Image.GetInstance(imagePath);
            Image pieWatermarkImage = Image.GetInstance(pieImagePath);

            float scaleWidth = pageWidth;
            float scaleHeight = (watermarkImage.Height / watermarkImage.Width) * scaleWidth;
            float pieScaleWidth = pageWidth;
            float pieScaleHeight = (pieWatermarkImage.Height / pieWatermarkImage.Width) * pieScaleWidth;

            watermarkImage.ScaleToFit(scaleWidth, scaleHeight);
            pieWatermarkImage.ScaleToFit(pieScaleWidth, pieScaleHeight);

            PdfGState gs = new PdfGState();
            gs.FillOpacity = 0.3f;
            PdfGState pieGs = new PdfGState();
            pieGs.FillOpacity = 0.3f;

            PdfContentByte contentByte = writer.DirectContentUnder;
            contentByte.SaveState();
            contentByte.SetGState(gs);
            PdfContentByte contentBytePie = writer.DirectContentUnder;
            contentBytePie.SaveState();
            contentBytePie.SetGState(pieGs);

            float xPosition = (pageWidth - watermarkImage.ScaledWidth) / 2;
            float yPosition = pageHeight - watermarkImage.ScaledHeight;
            float pieXPosition = (pageWidth - pieWatermarkImage.ScaledWidth) / 2;
            float pieYPosition = 0;

            watermarkImage.SetAbsolutePosition(xPosition, yPosition);
            contentByte.AddImage(watermarkImage);
            pieWatermarkImage.SetAbsolutePosition(pieXPosition, pieYPosition);
            contentBytePie.AddImage(pieWatermarkImage);

            contentByte.RestoreState();
            contentBytePie.RestoreState();

            //fin MARCA DE AGUA

            //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)
            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD);
            Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
            Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL);
            Font letraTitulo = FontFactory.GetFont(FontFactory.HELVETICA, 12, Font.BOLD);

            PdfPTable tfinf = new PdfPTable(8);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tfinf.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tfinf.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
            tfinf.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tfinf.HorizontalAlignment = 0;
            float[] widths = new float[] { .1f, .2f, .1f, .1f, .1f, .1f, .1f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tfinf.SetWidths(widths);                            //Agregamos los anchos a nuestra tabla

            PdfPTable tcab = new PdfPTable(3);
            tcab.WidthPercentage = 100;
            tcab.TotalWidth = page.Width - 90;
            tcab.LockedWidth = true;
            tcab.HorizontalAlignment = 0;
            float[] widthsCab = new float[] { .3f, .5f, .3f };
            tcab.SetWidths(widthsCab);
            tcab.SpacingBefore = 10f;

            PdfPTable tpag1 = new PdfPTable(4);
            tpag1.WidthPercentage = 100;
            tpag1.HorizontalAlignment = 0;
            float[] widthstpag1 = new float[] { .1f, .3f, .1f, .1f };
            tpag1.SetWidths(widthstpag1);

            PdfPTable tpag2 = new PdfPTable(3);
            tpag2.WidthPercentage = 100;
            tpag2.HorizontalAlignment = 0;
            float[] widthstpag2 = new float[] { .1f, .2f, .1f };
            tpag2.SetWidths(widthstpag2);

            PdfPTable tpag3 = new PdfPTable(3);
            tpag3.WidthPercentage = 90;
            tpag3.HorizontalAlignment = 0;
            float[] widthstpag3 = new float[] { .4f, .2f, .3f };
            tpag3.SetWidths(widthstpag3);

            PdfPTable tTitCert = new PdfPTable(5);
            tTitCert.WidthPercentage = 100;
            tTitCert.TotalWidth = page.Width - 90;
            tTitCert.HorizontalAlignment = 0;
            float[] widthstTitCert = new float[] { 0.25f, .1f, 0.18f, .1f, .1f };
            tTitCert.SetWidths(widthstTitCert);

            PdfPTable tDetCert = new PdfPTable(5);
            tDetCert.WidthPercentage = 100;
            tDetCert.TotalWidth = page.Width - 90;
            tDetCert.HorizontalAlignment = 0;
            float[] widthstDetCert = new float[] { 0.25f, .1f, 0.18f, .1f, .1f };
            tDetCert.SetWidths(widthstDetCert);
            // tDetCert.SpacingAfter = 10f;

            PdfPTable tRecuadro = new PdfPTable(5);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .3f, .1f, .1f, .1f, .1f };

            PdfPCell celd = new PdfPCell(new Phrase("\n\n\n\nCOOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp, letraTabla));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;



            PdfPCell celd1 = new PdfPCell(new Phrase("\n\n\n\n C E R T I F I C O \n\n\n"
            + "\n\n", letraTitulo));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_CENTER;
            celd1.Colspan = 3;

            int cont = 0;
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                if (ddlCtasSocios.SelectedValue == ds.Tables[0].Rows[i]["cuen_numero_cuenta"].ToString())
                {
                    cont = i;
                    break;
                }
            }
           


            PdfPCell celd2 = new PdfPCell(new Phrase(sCadenaPerNaJu
            + " Nro. " + lblCedula.Text + ", es socio(a) de esta Cooperativa desde "
            + Convert.ToDateTime(ds.Tables[0].Rows[cont]["FECHA_APERTURA_CERTIFICADOS"].ToString()).ToString("dd")
            + " de " + Convert.ToDateTime(ds.Tables[0].Rows[cont]["FECHA_APERTURA_CERTIFICADOS"].ToString()).ToString("MMMM")
            + " de " + Convert.ToDateTime(ds.Tables[0].Rows[cont]["FECHA_APERTURA_CERTIFICADOS"].ToString()).ToString("yyyy") + ", manteniendo una cuenta de ahorros ACTIVA, "
            + "designada con el Nro. " + ds.Tables[0].Rows[cont]["CUENTA_AHORROS"].ToString(), letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2.Colspan = 3;

            PdfPCell celd3 = new PdfPCell(new Phrase("\nPD.: Cualquier alteración  en el presente, deja anulado este certificado. El (la) interesado (da) "
            + "puede hacer uso como a bien tuviere, sin responsabilidad, ni garantía de la COAC CREA LTDA., ni para ninguno de sus funcionarios.", letravalor));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd3.Colspan = 3;

            PdfPCell celd4 = new PdfPCell(new Phrase("\n\nFecha: " + Convert.ToDateTime(FechaVence).ToString("dd") + " de " + Convert.ToDateTime(FechaVence).ToString("MMMM") + " de " + Convert.ToDateTime(FechaVence).ToString("yyyy"), letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_RIGHT;
            celd4.Colspan = 3;

            tcab.AddCell(celd);
            tcab.AddCell(celd1);
            tcab.AddCell(celd2);
            tcab.AddCell(celd3);
            tcab.AddCell(celd4);

            Doc.Add(tcab);


            PdfPCell celd5 = new PdfPCell(new Phrase("\n\n\n\nAtentamente,\n\n"
            + "COOPERATIVISMO, AHORRO\n" + "PENSANDO EN EL FUTURO\n\n\n\n\n\n", letravalor));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_CENTER;
            celd5.Colspan = 3;

            PdfPCell celd6 = new PdfPCell(new Phrase("___________________________________\n\n"
            + "Cooperativa de Ahorro y Crédito " + objUse.SNomEmp + "\n\n\n\n", letravalor));
            celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd6.HorizontalAlignment = Element.ALIGN_CENTER;
            celd6.Colspan = 3;

            tpag2.AddCell(celd5);
            tpag2.AddCell(celd6);
            Doc.Add(tpag2);

            PdfPCell celd7 = new PdfPCell(new Phrase("\nRealizado por: " + objUse.SNomApe, letraFirmas));
            celd7.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd7.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd8 = new PdfPCell(new Phrase("\nFecha: " + FechaVence, letraFirmas));
            celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd8.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd9 = new PdfPCell(new Phrase("\nFirma:             ", letraFirmas));
            celd9.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd9.HorizontalAlignment = Element.ALIGN_LEFT;

            tpag3.AddCell(celd7);
            tpag3.AddCell(celd8);
            tpag3.AddCell(celd9);
            Doc.Add(tpag3);

            Doc.NewPage();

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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRESION CERTIFICADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRESION CERTIFICADO REVISE " + ex.Message);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    private void ImprimirPdfCuentaActivaMenor()
    {
        DataSet ds = null;
        string sPV_Error;
        try
        {
            string FechaVence = System.DateTime.Now.ToString("dd/MM/yyyy"); ;
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\CertSocioCuentasAct_" + sIP + ".pdf";

            string sPatrimonio;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            try
            {
                ds = ((new clsCaja(objGen)).CertificadoCuentaActiva(txtCodSocio.Text, out sPV_Error, out sError));
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        if (ds.Tables[0].Rows.Count == 0)
                        {
                            OKMessageBox1.ShowMessage("El Socio no tiene cuentas activas...");
                            return;
                        }
                    }
                    else
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS CUENTA ACTIVA", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS CUENTA ACTIVA");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS CUENTA ACTIVA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS CUENTA ACTIVA");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS CUENTA ACTIVA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS CUENTA ACTIVA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            string sNombre, sID, sPVError;
            DataSet dt = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).CargarDatosCuentas(((objUsario)Session["usuarios"]).SCodigoEmp, "1",
                                                                                                    txtCodSocio.Text, out sNombre, out sID, out sPVError, out sError);

            if (dt.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                {
                    if (dt.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString() == ddlCtasSocios.SelectedItem.ToString() && dt.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString() != "2")
                    {
                        lblNombreMenorEdad.Text = dt.Tables[0].Rows[i]["CUEN_NOMBRE"].ToString();
                        lblCedulaMenorEdad.Text = dt.Tables[0].Rows[i]["CUEN_CEDULA_BENE"].ToString();
                        lblCuenFechaApertura.Text = dt.Tables[0].Rows[i]["CUEN_FECHA_APERTURA"].ToString();
                        lblCodigoProducto.Text = dt.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString();
                        lblSucSocio.Text = dt.Tables[0].Rows[i]["SUC_SOCIO"].ToString();
                    }

                }
            }

			DataSet dtn = (new clsInformacion(objGen)).p_bsolingre_natural(dt.Tables[0].Rows[0]["COD_MENOR_EDAD"].ToString(), objUse.SCodigoEmp, out sError);
			if (sError.Length != 0)
			{
				OKMessageBox1.ShowMessage(sError, "ERROR DATOS SOCIO NATURAL");
				return;
			}

			string sCadenaPerNaJu = "";

            if (lblTipoPersona.Text == "1")
                sCadenaPerNaJu = "Que el(la) Sr(ra). " + lblNombreMenorEdad.Text + " portador(a) de la cédula de identidad ";
            else
                sCadenaPerNaJu = "Que " + txtNomSocio.Text + " con RUC ";

            clsTexto t = new clsTexto();

            //--------------INICIO PDF----------------

            //Document Doc = new Document(iTextSharp.text.PageSize.A4);
            //Doc.AddAuthor("Juancar Barrera");
            //Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            //Doc.SetMargins( 15.0f, 05.0f, 10.0f, 50);

            //Doc.SetMargins(25, 30, 05, 05);

            //  PdfWriter.GetInstance(Doc, new FileStream(fics, FileMode.Create));

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            //iTextSharp.text.Document Doc = new iTextSharp.text.Document();
            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(45, 40, 45, 18);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();
            //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)

            // MARCAS DE AGUA pedido por Patricia Ñauta 21/11/2024
            float pageHeight = Doc.PageSize.Height;
            float pageWidth = Doc.PageSize.Width;
            string imagePath = @"C:\server\FinancieroCore\imagenes\CREA1.png";
            string pieImagePath = @"C:\server\FinancieroCore\imagenes\pie_logo.png";
            Image watermarkImage = Image.GetInstance(imagePath);
            Image pieWatermarkImage = Image.GetInstance(pieImagePath);

            float scaleWidth = pageWidth;
            float scaleHeight = (watermarkImage.Height / watermarkImage.Width) * scaleWidth;
            float pieScaleWidth = pageWidth;
            float pieScaleHeight = (pieWatermarkImage.Height / pieWatermarkImage.Width) * pieScaleWidth;

            watermarkImage.ScaleToFit(scaleWidth, scaleHeight);
            pieWatermarkImage.ScaleToFit(pieScaleWidth, pieScaleHeight);

            PdfGState gs = new PdfGState();
            gs.FillOpacity = 0.3f;
            PdfGState pieGs = new PdfGState();
            pieGs.FillOpacity = 0.3f;

            PdfContentByte contentByte = writer.DirectContentUnder;
            contentByte.SaveState();
            contentByte.SetGState(gs);
            PdfContentByte contentBytePie = writer.DirectContentUnder;
            contentBytePie.SaveState();
            contentBytePie.SetGState(pieGs);

            float xPosition = (pageWidth - watermarkImage.ScaledWidth) / 2;
            float yPosition = pageHeight - watermarkImage.ScaledHeight;
            float pieXPosition = (pageWidth - pieWatermarkImage.ScaledWidth) / 2;
            float pieYPosition = 0;

            watermarkImage.SetAbsolutePosition(xPosition, yPosition);
            contentByte.AddImage(watermarkImage);
            pieWatermarkImage.SetAbsolutePosition(pieXPosition, pieYPosition);
            contentBytePie.AddImage(pieWatermarkImage);

            contentByte.RestoreState();
            contentBytePie.RestoreState();

            //fin MARCA DE AGUA

            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD);
            Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
            Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL);
            Font letraTitulo = FontFactory.GetFont(FontFactory.HELVETICA, 12, Font.BOLD);

            PdfPTable tfinf = new PdfPTable(8);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tfinf.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tfinf.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
            tfinf.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tfinf.HorizontalAlignment = 0;
            float[] widths = new float[] { .1f, .2f, .1f, .1f, .1f, .1f, .1f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tfinf.SetWidths(widths);                            //Agregamos los anchos a nuestra tabla

            PdfPTable tcab = new PdfPTable(3);
            tcab.WidthPercentage = 100;
            tcab.TotalWidth = page.Width - 90;
            tcab.LockedWidth = true;
            tcab.HorizontalAlignment = 0;
            float[] widthsCab = new float[] { .3f, .5f, .3f };
            tcab.SetWidths(widthsCab);
            tcab.SpacingBefore = 10f;

            PdfPTable tpag1 = new PdfPTable(2);
            tpag1.WidthPercentage = 100;
            tpag1.HorizontalAlignment = 0;
            float[] widthstpag1 = new float[] { .4f, .4f };
            tpag1.SetWidths(widthstpag1);
            tpag1.SpacingAfter = .10f;
            tpag1.SpacingBefore = .10f;

            PdfPTable tpag2 = new PdfPTable(3);
            tpag2.WidthPercentage = 100;
            tpag2.HorizontalAlignment = 0;
            float[] widthstpag2 = new float[] { .1f, .2f, .1f };
            tpag2.SetWidths(widthstpag2);

            PdfPTable tpag3 = new PdfPTable(3);
            tpag3.WidthPercentage = 90;
            tpag3.HorizontalAlignment = 0;
            float[] widthstpag3 = new float[] { .4f, .2f, .3f };
            tpag3.SetWidths(widthstpag3);


            PdfPTable tRecuadro = new PdfPTable(5);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .3f, .1f, .1f, .1f, .1f };

            PdfPCell celd = new PdfPCell(new Phrase("\n\n\n\nCOOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp, letraTabla));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;
            tcab.AddCell(celd);



            PdfPCell celd1 = new PdfPCell(new Phrase("\n\n\n\n C E R T I F I C O \n\n\n"
            + "\n\n\n\n", letraTitulo));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_CENTER;
            celd1.Colspan = 3;
            tcab.AddCell(celd1);

            PdfPCell celd2 = new PdfPCell(new Phrase(sCadenaPerNaJu
            + " Nro. " + lblCedulaMenorEdad.Text + ", manteniendo una cuenta de ahorros ACTIVA desde el "
            + Convert.ToDateTime(lblCuenFechaApertura.Text).ToString("dd")
            + " de " + Convert.ToDateTime(lblCuenFechaApertura.Text).ToString("MMMM")
            + " de " + Convert.ToDateTime(lblCuenFechaApertura.Text).ToString("yyyy") + ", designada con el Nro. " + lblSucSocio.Text.PadLeft(3, '0') + "-" + lblCodigoProducto.Text.PadLeft(3, '0') + "-" + ddlCtasSocios.SelectedItem.Text.PadLeft(7, '0') + "."
            + " Como representante el(la) Sr(ra). " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_REPRES"].ToString()
		    + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_REPRES"].ToString()
		    + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES_REPRESENTANTE"].ToString() + " portador(a) de la cédula de identidad Nro. " + dtn.Tables[0].Rows[0]["SING_CEDULA_REPRESENTANTE"].ToString(), letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2.Colspan = 3;
            tcab.AddCell(celd2);

            Doc.Add(tcab);

            /*PdfPCell celdCta0 = new PdfPCell(new Phrase("# Cuenta", letravalor));
            celdCta0.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celdCta0.HorizontalAlignment = Element.ALIGN_CENTER;
            tpag1.AddCell(celdCta0);

            PdfPCell celdCta1 = new PdfPCell(new Phrase("Representante Legal", letravalor));
            celdCta1.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celdCta1.HorizontalAlignment = Element.ALIGN_CENTER;
            tpag1.AddCell(celdCta1);

            PdfPCell celdCta2 = new PdfPCell(new Phrase(lblSucSocio.Text.PadLeft(3, '0') + "-" + lblCodigoProducto.Text.PadLeft(3, '0') + "-" + ddlCtasSocios.SelectedItem.Text.PadLeft(7, '0'), letravalor));
            celdCta2.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celdCta2.HorizontalAlignment = Element.ALIGN_CENTER;
            tpag1.AddCell(celdCta2);

            PdfPCell celdCta3 = new PdfPCell(new Phrase(txtNomSocio.Text, letravalor));
            celdCta3.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celdCta3.HorizontalAlignment = Element.ALIGN_CENTER;
            tpag1.AddCell(celdCta3);*/


            PdfPCell celd3 = new PdfPCell(new Phrase("\nPD.: Cualquier alteración  en el presente, deja anulado este certificado. El (la) interesado (da) "
            + "puede hacer uso como a bien tuviere, sin responsabilidad, ni garantía de la COAC CREA LTDA., ni para ninguno de sus funcionarios.", letravalor));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd3.Colspan = 2;
            tpag1.AddCell(celd3);

            PdfPCell celd4 = new PdfPCell(new Phrase("\n\nFecha: " + Convert.ToDateTime(FechaVence).ToString("dd") + " de " + Convert.ToDateTime(FechaVence).ToString("MMMM") + " de " + Convert.ToDateTime(FechaVence).ToString("yyyy"), letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_RIGHT;
            celd4.Colspan = 2;
            tpag1.AddCell(celd4);

            Doc.Add(tpag1);


            PdfPCell celd5 = new PdfPCell(new Phrase("\n\n\n\nAtentamente,\n\n"
            + "COOPERATIVISMO, AHORRO\n" + "PENSANDO EN EL FUTURO\n\n\n\n\n\n", letravalor));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_CENTER;
            celd5.Colspan = 3;

            PdfPCell celd6 = new PdfPCell(new Phrase("___________________________________\n\n"
            + "Cooperativa de Ahorro y Crédito " + objUse.SNomEmp + "\n\n\n\n", letravalor));
            celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd6.HorizontalAlignment = Element.ALIGN_CENTER;
            celd6.Colspan = 3;

            tpag2.AddCell(celd5);
            tpag2.AddCell(celd6);
            Doc.Add(tpag2);

            PdfPCell celd7 = new PdfPCell(new Phrase("\nRealizado por: " + objUse.SNomApe, letraFirmas));
            celd7.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd7.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd8 = new PdfPCell(new Phrase("\nFecha: " + FechaVence, letraFirmas));
            celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd8.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd9 = new PdfPCell(new Phrase("\nFirma:             ", letraFirmas));
            celd9.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd9.HorizontalAlignment = Element.ALIGN_LEFT;

            tpag3.AddCell(celd7);
            tpag3.AddCell(celd8);
            tpag3.AddCell(celd9);
            Doc.Add(tpag3);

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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRESION CERTIFICADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRESION CERTIFICADO REVISE " + ex.Message);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    private void ImprimirPdfCredito()
    {
        DataSet ds = null;
        DataSet dsCredIndMora = null;
        string sPV_Error;
        string sMensajeCredito = "";
        string sMensajeCredito1 = "";
        string sDiasMora = "";

        try
        {
            string sExisteCred, sExisteCredIndirecto, sMoroso;
            string FechaVence = System.DateTime.Now.ToString("dd/MM/yyyy"); ;
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\CertSocioCredito_" + sIP + ".pdf";

            string sPatrimonio;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            try
            {
                ds = ((new clsCaja(objGen)).CertificadoCuentaCreditos(txtCodSocio.Text, out sExisteCred, out sExisteCredIndirecto, out sMoroso, out sPV_Error, out sError));
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        if (ds.Tables[0].Rows.Count == 0)
                        {
                            OKMessageBox1.ShowMessage("El Socio no tiene cuentas activas...", "CREDITO");
                            return;
                        }

                        if ((int.Parse(sExisteCred) == 0) && (int.Parse(sExisteCredIndirecto) == 0))
                        {
                            {
                                sMensajeCredito = ", quien a la fecha no mantiene obligaciones directas, ni obligaciones indirectas con nuestra institución.";
                            }

                        }

                        if ((int.Parse(sExisteCred) > 0) && (int.Parse(sExisteCredIndirecto) == 0)) // si tiene credito y no garantias
                        {
                            if (sMoroso == "S")
                            {
                                OKMessageBox1.ShowMessage("El socio tiene cuotas pendientes de pago, no se puede generar el certificado de Credito.");
                                return;
                            }
                            else
                            {
                                sMensajeCredito = ", quien a la fecha se encuentra al día en sus obligaciones directas, no mantiene obligaciones indirectas con nuestra institución.";
                            }
                        }

                        if ((int.Parse(sExisteCred) == 0) && (int.Parse(sExisteCredIndirecto) > 0))
                        {
                            if (sMoroso == "S")
                            {
                                OKMessageBox1.ShowMessage("El socio mantiene obligaciones indirectas vencidas con nuestra Institución.", "CREDITO");
                                return;
                            }
                            else
                            {
                                sMensajeCredito = ", quien a la fecha no mantiene obligaciones directas ,se encuentra al día en sus obligaciones Indirectas, con nuestra institución.";

                            }

                        }
                        if ((int.Parse(sExisteCred) > 0) && (int.Parse(sExisteCredIndirecto) > 0))
                        {
                            if (sMoroso == "S")
                            {
                                OKMessageBox1.ShowMessage("El socio tiene cuotas pendientes de pago o creditos garantizados tiene cuotas pendientes de pago, no se puede generar el certificado de Credito.");
                                return;
                            }
                            else
                            {

                                dsCredIndMora = ((new clsInformacion(objGen)).CargarDatosSql("select * "
                                                              + "from (select "
                                                                      + "(select sum(v.DIASMORACAL) from cred_garantias_fiduciarias f, cred_creditos c, cred_tabla_amortiza_variable v "
                                                                      + "where  numero_id=s.numero_identificacion "
                                                                      + "and f.numero_credito=c.numero_credito "
                                                                      + "and f.numero_credito=v.numero_credito "
                                                                      + "and c.estado_cred in ('L') "
                                                                      + "and v.estadocal='P')"
                                                              + "from vimacoop.pers_personas s where codigo_persona = " + txtCodSocio.Text + ")", out sError));


                                if (dsCredIndMora.Tables[0].Rows.Count != 0)
                                {
                                    sDiasMora = dsCredIndMora.Tables[0].Rows[0][0].ToString().Trim();
                                }

                                if (int.Parse(sDiasMora) > 0)
                                {
                                    OKMessageBox1.ShowMessage("El socio mantiene obligaciones indirectas vencidas con nuestra Institución.", "CREDITO");
                                    return;
                                }
                                else
                                {
                                    sMensajeCredito = ", quien a la fecha se encuentra al día en sus obligaciones Directas e Indirectas, con nuestra Institución.";
                                }
                            }

                        }
                        //////    if (int.Parse(sExisteCred) > 0) //tiene creditos vigentes
                        //////    {
                        //////        if (sMoroso == "S")
                        //////        {
                        //////            OKMessageBox1.ShowMessage("El socio tiene cuotas pendientes de pago, no se puede generar el certificado de Credito.");
                        //////            return;
                        //////        }
                        //////        else
                        //////        {
                        //////            if (int.Parse(sExisteCredIndirecto) > 0)
                        //////            {
                        //////                dsCredIndMora = ((new clsInformacion(objGen)).CargarDatosSql("select * "
                        //////                                          + "from (select "
                        //////                                                  + "(select sum(v.DIASMORACAL) from cred_garantias_fiduciarias f, cred_creditos c, cred_tabla_amortiza_variable v "
                        //////                                                  + "where  numero_id=s.mcli_numero_id "
                        //////                                                  + "and f.numero_credito=c.numero_credito "
                        //////                                                  + "and f.numero_credito=v.numero_credito "
                        //////                                                  + "and c.estado_cred in ('L') "
                        //////                                                  + "and v.estadocal='P')" 
                        //////                                          + "from socios s where codigo_socio = " + txtCodSocio.Text + ")", out sError));


                        //////                        if (dsCredIndMora.Tables[0].Rows.Count != 0)
                        //////                        {
                        //////                            sDiasMora = dsCredIndMora.Tables[0].Rows[0][0].ToString().Trim();
                        //////                        }

                        //////                        if (int.Parse(sDiasMora) > 0)
                        //////                        {
                        //////                            OKMessageBox1.ShowMessage("El socio mantiene obligaciones indirectas vencidas con nuestra Institución.", "CREDITO");
                        //////                            return;
                        //////                        }
                        //////                        else
                        //////                        {
                        //////                            sMensajeCredito = ", quien a la fecha se encuentra al día en sus obligaciones Directas e Indirectas, con nuestra Institución.";
                        //////                        }
                        //////            }
                        //////            else
                        //////            {
                        //////                sMensajeCredito = ", el socio no mantiene obligaciones indirectas y a la fecha se encuentra al día en sus obligaciones directas, con nuestra Institución";
                        //////            }

                        //////                //sMensajeCredito1 = ", quien a la fecha se encuentra al día en sus obligaciones directas, con nuestra institución.";
                        //////        }
                        //////    }
                        //////    else // no tiene creditos
                        //////    {
                        //////        if (int.Parse(sExisteCredIndirecto) > 0) // es garante
                        //////        {
                        //////                dsCredIndMora = ((new clsInformacion(objGen)).CargarDatosSql("select * "
                        //////                                          + "from (select "
                        //////                                                  + "(select sum(v.DIASMORACAL) from cred_garantias_fiduciarias f, cred_creditos c, cred_tabla_amortiza_variable v "
                        //////                                                  + "where  numero_id=s.mcli_numero_id "
                        //////                                                  + "and f.numero_credito=c.numero_credito "
                        //////                                                  + "and f.numero_credito=v.numero_credito "
                        //////                                                  + "and c.estado_cred in ('L') "
                        //////                                                  + "and v.estadocal='P')"
                        //////                                          + "from socios s where codigo_socio = " + txtCodSocio.Text + ")", out sError));


                        //////                if (dsCredIndMora.Tables[0].Rows.Count != 0)
                        //////                {
                        //////                    sDiasMora = dsCredIndMora.Tables[0].Rows[0][0].ToString().Trim();
                        //////                }

                        //////                if (int.Parse(sDiasMora) > 0)
                        //////                {
                        //////                OKMessageBox1.ShowMessage("El socio mantiene obligaciones indirectas vencidas con nuestra Institución.", "CREDITO");
                        //////                return;
                        //////                }
                        //////                else
                        //////                {
                        //////                //sMensajeCredito = ", quien a la fecha se encuentra al día en sus obligaciones Directas e Indirectas, con nuestra Institución.";
                        //////                sMensajeCredito = ", quien a la fecha no tiene obligaciones directas y se encuentra al día en sus obligaciones Indirectas, con nuestra Institución.";

                        //////            }
                        //////        }
                        //////        else // socio no tiene garantias
                        //////        {
                        //////            sMensajeCredito = ", el socio no mantiene obligaciones indirectas, ni directas con nuestra Institución.";
                        //////        }


                        //////    }
                    }
                    else
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS CUENTA ACTIVA CREDITO", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS CUENTA ACTIVA CREDITO");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS CUENTA ACTIVA CREDITO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS CUENTA ACTIVA CREDITO");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS CUENTA ACTIVA CREDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS CUENTA ACTIVA CREDITO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            clsTexto t = new clsTexto();

            //--------------INICIO PDF----------------

            //Document Doc = new Document(iTextSharp.text.PageSize.A4);
            //Doc.AddAuthor("Juancar Barrera");
            //Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            //Doc.SetMargins( 15.0f, 05.0f, 10.0f, 50);

            //Doc.SetMargins(25, 30, 05, 05);

            //  PdfWriter.GetInstance(Doc, new FileStream(fics, FileMode.Create));

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            //iTextSharp.text.Document Doc = new iTextSharp.text.Document();
            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(45, 40, 45, 18);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();
            //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)

            // MARCAS DE AGUA pedido por Patricia Ñauta 21/11/2024
            float pageHeight = Doc.PageSize.Height;
            float pageWidth = Doc.PageSize.Width;
            string imagePath = @"C:\server\FinancieroCore\imagenes\CREA1.png";
            string pieImagePath = @"C:\server\FinancieroCore\imagenes\pie_logo.png";
            Image watermarkImage = Image.GetInstance(imagePath);
            Image pieWatermarkImage = Image.GetInstance(pieImagePath);

            float scaleWidth = pageWidth;
            float scaleHeight = (watermarkImage.Height / watermarkImage.Width) * scaleWidth;
            float pieScaleWidth = pageWidth;
            float pieScaleHeight = (pieWatermarkImage.Height / pieWatermarkImage.Width) * pieScaleWidth;

            watermarkImage.ScaleToFit(scaleWidth, scaleHeight);
            pieWatermarkImage.ScaleToFit(pieScaleWidth, pieScaleHeight);

            PdfGState gs = new PdfGState();
            gs.FillOpacity = 0.3f;
            PdfGState pieGs = new PdfGState();
            pieGs.FillOpacity = 0.3f;

            PdfContentByte contentByte = writer.DirectContentUnder;
            contentByte.SaveState();
            contentByte.SetGState(gs);
            PdfContentByte contentBytePie = writer.DirectContentUnder;
            contentBytePie.SaveState();
            contentBytePie.SetGState(pieGs);

            float xPosition = (pageWidth - watermarkImage.ScaledWidth) / 2;
            float yPosition = pageHeight - watermarkImage.ScaledHeight;
            float pieXPosition = (pageWidth - pieWatermarkImage.ScaledWidth) / 2;
            float pieYPosition = 0;

            watermarkImage.SetAbsolutePosition(xPosition, yPosition);
            contentByte.AddImage(watermarkImage);
            pieWatermarkImage.SetAbsolutePosition(pieXPosition, pieYPosition);
            contentBytePie.AddImage(pieWatermarkImage);

            contentByte.RestoreState();
            contentBytePie.RestoreState();

            //fin MARCA DE AGUA

            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD);
            Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
            Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL);
            Font letraTitulo = FontFactory.GetFont(FontFactory.HELVETICA, 12, Font.BOLD);

            PdfPTable tfinf = new PdfPTable(8);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tfinf.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tfinf.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
            tfinf.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tfinf.HorizontalAlignment = 0;
            float[] widths = new float[] { .1f, .2f, .1f, .1f, .1f, .1f, .1f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tfinf.SetWidths(widths);                            //Agregamos los anchos a nuestra tabla

            PdfPTable tcab = new PdfPTable(3);
            tcab.WidthPercentage = 100;
            tcab.TotalWidth = page.Width - 90;
            tcab.LockedWidth = true;
            tcab.HorizontalAlignment = 0;
            float[] widthsCab = new float[] { .3f, .5f, .3f };
            tcab.SetWidths(widthsCab);
            tcab.SpacingBefore = 10f;

            PdfPTable tpag1 = new PdfPTable(4);
            tpag1.WidthPercentage = 100;
            tpag1.HorizontalAlignment = 0;
            float[] widthstpag1 = new float[] { .1f, .3f, .1f, .1f };
            tpag1.SetWidths(widthstpag1);

            PdfPTable tpag2 = new PdfPTable(3);
            tpag2.WidthPercentage = 100;
            tpag2.HorizontalAlignment = 0;
            float[] widthstpag2 = new float[] { .1f, .2f, .1f };
            tpag2.SetWidths(widthstpag2);

            PdfPTable tpag3 = new PdfPTable(3);
            tpag3.WidthPercentage = 90;
            tpag3.HorizontalAlignment = 0;
            float[] widthstpag3 = new float[] { .4f, .2f, .3f };
            tpag3.SetWidths(widthstpag3);

            PdfPTable tTitCert = new PdfPTable(5);
            tTitCert.WidthPercentage = 100;
            tTitCert.TotalWidth = page.Width - 90;
            tTitCert.HorizontalAlignment = 0;
            float[] widthstTitCert = new float[] { 0.25f, .1f, 0.18f, .1f, .1f };
            tTitCert.SetWidths(widthstTitCert);

            PdfPTable tDetCert = new PdfPTable(5);
            tDetCert.WidthPercentage = 100;
            tDetCert.TotalWidth = page.Width - 90;
            tDetCert.HorizontalAlignment = 0;
            float[] widthstDetCert = new float[] { 0.25f, .1f, 0.18f, .1f, .1f };
            tDetCert.SetWidths(widthstDetCert);
            // tDetCert.SpacingAfter = 10f;

            PdfPTable tRecuadro = new PdfPTable(5);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .3f, .1f, .1f, .1f, .1f };

            PdfPCell celd = new PdfPCell(new Phrase("\n\n\n\nCOOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp, letraTabla));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;



            PdfPCell celd1 = new PdfPCell(new Phrase("\n\n\n\n C E R T I F I C O \n\n\n"
            + "\n\n\n\n", letraTitulo));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_CENTER;
            celd1.Colspan = 3;

            PdfPCell celd2 = new PdfPCell(new Phrase("Que el (la) Sr (ra). " + txtNomSocio.Text + " portador(a) de la cédula de identidad "
            + " Nro. " + lblCedula.Text + ", es socio(a) de esta Cooperativa desde "
            + Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_APERTURA_CERTIFICADOS"].ToString()).ToString("dd")
            + " de " + Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_APERTURA_CERTIFICADOS"].ToString()).ToString("MMMM")
            + " de " + Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_APERTURA_CERTIFICADOS"].ToString()).ToString("yyyy") + ", manteniendo una cuenta de ahorros ACTIVA, "
            + "designada con el Nro. " + ds.Tables[0].Rows[0]["CUENTA_AHORROS"].ToString() + sMensajeCredito, letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2.Colspan = 3;

            PdfPCell celd3 = new PdfPCell(new Phrase("\nPD.: Cualquier alteración  en el presente, deja anulado este certificado. El (la) interesado (da) "
            + "puede hacer uso como a bien tuviere, sin responsabilidad, ni garantía de la COAC CREA LTDA., ni para ninguno de sus funcionarios.", letravalor));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd3.Colspan = 3;

            PdfPCell celd4 = new PdfPCell(new Phrase("\n\nFecha: " + Convert.ToDateTime(FechaVence).ToString("dd") + " de " + Convert.ToDateTime(FechaVence).ToString("MMMM") + " de " + Convert.ToDateTime(FechaVence).ToString("yyyy"), letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_RIGHT;
            celd4.Colspan = 3;

            tcab.AddCell(celd);
            tcab.AddCell(celd1);
            tcab.AddCell(celd2);
            tcab.AddCell(celd3);
            tcab.AddCell(celd4);

            Doc.Add(tcab);


            PdfPCell celd5 = new PdfPCell(new Phrase("\n\n\n\nAtentamente,\n\n"
            + "COOPERATIVISMO, AHORRO\n" + "PENSANDO EN EL FUTURO\n\n\n\n\n\n", letravalor));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_CENTER;
            celd5.Colspan = 3;

            PdfPCell celd6 = new PdfPCell(new Phrase("___________________________________\n\n"
            + "Cooperativa de Ahorro y Crédito " + objUse.SNomEmp + "\n\n\n\n", letravalor));
            celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd6.HorizontalAlignment = Element.ALIGN_CENTER;
            celd6.Colspan = 3;

            tpag2.AddCell(celd5);
            tpag2.AddCell(celd6);
            Doc.Add(tpag2);

            PdfPCell celd7 = new PdfPCell(new Phrase("\nRealizado por: " + objUse.SNomApe, letraFirmas));
            celd7.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd7.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd8 = new PdfPCell(new Phrase("\nFecha: " + FechaVence, letraFirmas));
            celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd8.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd9 = new PdfPCell(new Phrase("\nFirma:             ", letraFirmas));
            celd9.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd9.HorizontalAlignment = Element.ALIGN_LEFT;

            tpag3.AddCell(celd7);
            tpag3.AddCell(celd8);
            tpag3.AddCell(celd9);
            Doc.Add(tpag3);


            Doc.NewPage();

            #region Comprobante

            Font letraCompTit = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
            Font letraCompDat = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.NORMAL);

            string sPv_Error = "";
            DataSet dsComprobante = (new clsCaja((objGeneral)Session["servidor"])).DatosTransacciones(((objUsario)Session["usuarios"]).SCodigoEmp, "1",
                                                       "1", ddlCtasSocios.SelectedItem.Text, lblNumTransaccion.Text, lblFecha.Text,
                                                       out sPv_Error, out sError);


            PdfPTable tTComprobante = new PdfPTable(3);
            tTComprobante.WidthPercentage = 100;
            tTComprobante.HorizontalAlignment = 0;
            float[] widthstTComprobante = new float[] { .1f, .3f, .1f };
            tTComprobante.SetWidths(widthstTComprobante);



            PdfPCell celComp = new PdfPCell(new Phrase("                  NOTA DE DEBITO POR CERTIFICACIONES\n\n"
            + "Oficina: " + objUse.SNomAge, letraCompTit));
            celComp.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp.Colspan = 3;
            tTComprobante.AddCell(celComp);

            PdfPCell celComp1 = new PdfPCell(new Phrase("Cuenta: ", letraCompTit));
            celComp1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp1.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp1);

            PdfPCell celComp2 = new PdfPCell(new Phrase(" 0000" + dsComprobante.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString(), letraCompDat));
            celComp2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp2.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp2.Colspan = 2;
            tTComprobante.AddCell(celComp2);

            PdfPCell celComp3 = new PdfPCell(new Phrase("Socio: ", letraCompTit));
            celComp3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp3.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp3);

            PdfPCell celComp4 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString(), letraCompDat));
            celComp4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp4.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp4.Colspan = 2;
            tTComprobante.AddCell(celComp4);

            PdfPCell celComp5 = new PdfPCell(new Phrase("         Persona que Realiza la Transacción:", letraCompTit));
            celComp5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp5.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp5.Colspan = 3;
            //tTComprobante.AddCell(celComp5);

            PdfPCell celComp6 = new PdfPCell(new Phrase("Nombre: ", letraCompTit));
            celComp6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp6.HorizontalAlignment = Element.ALIGN_LEFT;
            //tTComprobante.AddCell(celComp6);

            PdfPCell celComp7 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["NOMBRE_REALIZA_TRANSA"].ToString(), letraCompDat));
            celComp7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp7.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp7.Colspan = 2;
            //tTComprobante.AddCell(celComp7);

            PdfPCell celComp8 = new PdfPCell(new Phrase("Cédula: ", letraCompTit));
            celComp8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp8.HorizontalAlignment = Element.ALIGN_LEFT;
            //tTComprobante.AddCell(celComp8);

            PdfPCell celComp9 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["CEDULA_REALIZA_TRANSA"].ToString(), letraCompDat));
            celComp9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp9.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp9.Colspan = 2;
            //tTComprobante.AddCell(celComp9);

            PdfPCell celComp10 = new PdfPCell(new Phrase("Transaccion: ", letraCompTit));
            celComp10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp10.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp10);

            PdfPCell celComp11 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["CODIGO_CONCEPTO"].ToString() + "  " + dsComprobante.Tables[0].Rows[0]["DESC_CONCEPTO_TN"].ToString(), letraCompDat));
            celComp11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp11.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp11.Colspan = 2;
            tTComprobante.AddCell(celComp11);

            PdfPCell celComp12 = new PdfPCell(new Phrase("Comprobante #: ", letraCompTit));
            celComp12.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp12.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp12);

            PdfPCell celComp13 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_NUMERO_COMPROB"].ToString(), letraCompDat));
            celComp13.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp13.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp13.Colspan = 2;
            tTComprobante.AddCell(celComp13);

            PdfPCell celComp14 = new PdfPCell(new Phrase("Codigo Movimiento: ", letraCompTit));
            celComp14.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp14.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp14);

            PdfPCell celComp15 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["CODIGO_MOVIMIENTO"].ToString(), letraCompDat));
            celComp15.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp15.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp15.Colspan = 2;
            tTComprobante.AddCell(celComp15);

            PdfPCell celComp16 = new PdfPCell(new Phrase("Fecha/Hora: ", letraCompTit));
            celComp16.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp16.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp16);

            PdfPCell celComp17 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_FECHA_TRANSA"].ToString(), letraCompDat));
            celComp17.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp17.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp17.Colspan = 2;
            tTComprobante.AddCell(celComp17);

            PdfPCell celComp18 = new PdfPCell(new Phrase("Efectivo: ", letraCompTit));
            celComp18.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp18.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp18);

            PdfPCell celComp19 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_TOTAL_EFEC"].ToString(), letraCompDat));
            celComp19.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp19.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp19.Colspan = 2;
            tTComprobante.AddCell(celComp19);

            PdfPCell celComp20 = new PdfPCell(new Phrase("Cheques: ", letraCompTit));
            celComp20.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp20.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp20);

            PdfPCell celComp21 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_TOTAL_CHEQ"].ToString(), letraCompDat));
            celComp21.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp21.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp21.Colspan = 2;
            tTComprobante.AddCell(celComp21);

            PdfPCell celComp22 = new PdfPCell(new Phrase("Total: ", letraCompTit));
            celComp22.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp22.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp22);

            PdfPCell celComp23 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_TOTAL_TRANSA"].ToString(), letraCompDat));
            celComp23.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp23.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp23.Colspan = 2;
            tTComprobante.AddCell(celComp23);

            PdfPCell celComp24 = new PdfPCell(new Phrase("Observac: ", letraCompTit));
            celComp24.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp24.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp24);

            PdfPCell celComp25 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_OBSERVAC"].ToString(), letraCompDat));
            celComp25.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp25.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp25.Colspan = 2;
            tTComprobante.AddCell(celComp25);

            PdfPCell celComp26 = new PdfPCell(new Phrase("Usuario: ", letraCompTit));
            celComp26.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp26.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp26);

            PdfPCell celComp27 = new PdfPCell(new Phrase(objUse.SNomApe + "\n\n\n\n", letraCompDat));
            celComp27.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp27.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp27.Colspan = 2;
            tTComprobante.AddCell(celComp27);

            PdfPCell celComp28 = new PdfPCell(new Phrase("           ____________________________________\n"
            + "                " + dsComprobante.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString(), letraCompTit));
            celComp28.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp28.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp28.Colspan = 3;
            tTComprobante.AddCell(celComp28);

            Doc.Add(tTComprobante);

            #endregion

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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRESION CERTIFICADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRESION CERTIFICADO REVISE " + ex.Message);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ImprimirPdf()
    {
        DataSet ds = null;
        try
        {
            string FechaVence = System.DateTime.Now.ToString("dd/MM/yyyy"); ;
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\CertSocio_" + sIP + ".pdf";

            string sOutMeses, sOutDias;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];


            try
            {
                ds = ((new clsCaja(objGen)).CertificadoPromedio(((objUsario)Session["usuarios"]).SCodigoEmp, ddlPeriodicidad.SelectedValue, txtCodSocio.Text, out sOutMeses, out sOutDias, out sError));
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SALDO PROMEDIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SALDO PROMEDIO");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS SALDO PROMEDIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS SALDO PROMEDIO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            clsTexto t = new clsTexto();

            //--------------INICIO PDF----------------

            //Document Doc = new Document(iTextSharp.text.PageSize.A4);
            //Doc.AddAuthor("Juancar Barrera");
            //Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            //Doc.SetMargins( 15.0f, 05.0f, 10.0f, 50);

            //Doc.SetMargins(25, 30, 05, 05);

            //  PdfWriter.GetInstance(Doc, new FileStream(fics, FileMode.Create));

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            //iTextSharp.text.Document Doc = new iTextSharp.text.Document();
            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(45, 40, 45, 18);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();
            //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)

            // MARCAS DE AGUA pedido por Patricia Ñauta 21/11/2024
            float pageHeight = Doc.PageSize.Height;
            float pageWidth = Doc.PageSize.Width;
            string imagePath = @"C:\server\FinancieroCore\imagenes\CREA1.png";
            string pieImagePath = @"C:\server\FinancieroCore\imagenes\pie_logo.png";
            Image watermarkImage = Image.GetInstance(imagePath);
            Image pieWatermarkImage = Image.GetInstance(pieImagePath);

            float scaleWidth = pageWidth;
            float scaleHeight = (watermarkImage.Height / watermarkImage.Width) * scaleWidth;
            float pieScaleWidth = pageWidth;
            float pieScaleHeight = (pieWatermarkImage.Height / pieWatermarkImage.Width) * pieScaleWidth;

            watermarkImage.ScaleToFit(scaleWidth, scaleHeight);
            pieWatermarkImage.ScaleToFit(pieScaleWidth, pieScaleHeight);

            PdfGState gs = new PdfGState();
            gs.FillOpacity = 0.3f;
            PdfGState pieGs = new PdfGState();
            pieGs.FillOpacity = 0.3f;

            PdfContentByte contentByte = writer.DirectContentUnder;
            contentByte.SaveState();
            contentByte.SetGState(gs);
            PdfContentByte contentBytePie = writer.DirectContentUnder;
            contentBytePie.SaveState();
            contentBytePie.SetGState(pieGs);

            float xPosition = (pageWidth - watermarkImage.ScaledWidth) / 2;
            float yPosition = pageHeight - watermarkImage.ScaledHeight;
            float pieXPosition = (pageWidth - pieWatermarkImage.ScaledWidth) / 2;
            float pieYPosition = 0;

            watermarkImage.SetAbsolutePosition(xPosition, yPosition);
            contentByte.AddImage(watermarkImage);
            pieWatermarkImage.SetAbsolutePosition(pieXPosition, pieYPosition);
            contentBytePie.AddImage(pieWatermarkImage);

            contentByte.RestoreState();
            contentBytePie.RestoreState();

            //fin MARCA DE AGUA

            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD);
            Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
            Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL);

            PdfPTable tfinf = new PdfPTable(8);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tfinf.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tfinf.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
            tfinf.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tfinf.HorizontalAlignment = 0;
            float[] widths = new float[] { .1f, .2f, .1f, .1f, .1f, .1f, .1f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tfinf.SetWidths(widths);                            //Agregamos los anchos a nuestra tabla

            PdfPTable tcab = new PdfPTable(3);
            tcab.WidthPercentage = 100;
            tcab.TotalWidth = page.Width - 90;
            tcab.LockedWidth = true;
            tcab.HorizontalAlignment = 0;
            float[] widthsCab = new float[] { .3f, .5f, .3f };
            tcab.SetWidths(widthsCab);
            tcab.SpacingBefore = 10f;

            PdfPTable tpag1 = new PdfPTable(4);
            tpag1.WidthPercentage = 100;
            tpag1.HorizontalAlignment = 0;
            float[] widthstpag1 = new float[] { .1f, .3f, .1f, .1f };
            tpag1.SetWidths(widthstpag1);

            PdfPTable tpag2 = new PdfPTable(3);
            tpag2.WidthPercentage = 100;
            tpag2.HorizontalAlignment = 0;
            float[] widthstpag2 = new float[] { .1f, .2f, .1f };
            tpag2.SetWidths(widthstpag2);

            PdfPTable tpag3 = new PdfPTable(3);
            tpag3.WidthPercentage = 100;
            tpag3.HorizontalAlignment = 0;
            float[] widthstpag3 = new float[] { .3f, .3f, .3f };
            tpag3.SetWidths(widthstpag3);

            PdfPTable tTitCert = new PdfPTable(7);
            tTitCert.WidthPercentage = 100;
            tTitCert.TotalWidth = page.Width - 90;
            tTitCert.HorizontalAlignment = 0;
            float[] widthstTitCert = new float[] { 0.23f, 0.08f, .11f, 0.18f, 0.08f, 0.08f, .20f };
            tTitCert.SetWidths(widthstTitCert);

            PdfPTable tDetCert = new PdfPTable(7);
            tDetCert.WidthPercentage = 100;
            tDetCert.TotalWidth = page.Width - 90;
            tDetCert.HorizontalAlignment = 0;
            float[] widthstDetCert = new float[] { 0.23f, 0.08f, .11f, 0.18f, 0.08f, 0.08f, .20f };
            tDetCert.SetWidths(widthstDetCert);
            //tDetComp.SpacingAfter = 01f;

            PdfPTable tTitCertDep = new PdfPTable(5);
            tTitCertDep.WidthPercentage = 100;
            tTitCertDep.TotalWidth = page.Width - 90;
            tTitCertDep.HorizontalAlignment = 0;
            float[] widthstTitCertDep = new float[] { 0.25f, .1f, 0.18f, .1f, .1f };
            tTitCertDep.SetWidths(widthstTitCertDep);

            PdfPTable tDetCertDep = new PdfPTable(5);
            tDetCertDep.WidthPercentage = 100;
            tDetCertDep.TotalWidth = page.Width - 90;
            tDetCertDep.HorizontalAlignment = 0;
            float[] widthstDetCertDep = new float[] { 0.25f, .1f, 0.18f, .1f, .1f };
            tDetCertDep.SetWidths(widthstDetCertDep);

            PdfPTable tRecuadro = new PdfPTable(5);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .3f, .1f, .1f, .1f, .1f };
            tRecuadro.SpacingAfter = 30f;
            // tRecuadro.SpacingBefore = 30f;


            PdfPTable tRecuadro1 = new PdfPTable(5);
            tRecuadro1.WidthPercentage = 100;
            tRecuadro1.TotalWidth = page.Width - 90;
            float[] widthstRecuadro1 = new float[] { .3f, .1f, .1f, .1f, .1f };

            PdfPCell celd = new PdfPCell(new Phrase("\n\n\n\nCOOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp, letraTabla));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;
            tcab.AddCell(celd);

            PdfPCell celd1 = new PdfPCell(new Phrase("\n\nFecha: " + Convert.ToDateTime(FechaVence).ToString("dd") + " de " + Convert.ToDateTime(FechaVence).ToString("MMMM") + " de " + Convert.ToDateTime(FechaVence).ToString("yyyy"), letravalor));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_LEFT;
            celd1.Colspan = 3;
            tcab.AddCell(celd1);

            PdfPCell celd2 = new PdfPCell(new Phrase("\n\nSeñor (es) \n"
            + "A QUIEN INTERESE\n\n\n", letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
            celd2.Colspan = 3;
            tcab.AddCell(celd2);

            if (sOutMeses == "1")
            {
                PdfPCell celd3 = new PdfPCell(new Phrase("En atención a su pedido, emitimos a continuación el siguiente CERTIFICADO, sobre los saldos promedios del último mes que el socio en referencia mantiene con la COOPERATIVA DE AHORRO Y CRÉDITO " + ((objUsario)Session["usuarios"]).SNomEmp
             + objUse.SNomEmp + "\n\n", letravalor));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd3.Colspan = 3;
                tcab.AddCell(celd3);
            }
            else
            {
                PdfPCell celd3 = new PdfPCell(new Phrase("En atención a su pedido, emitimos a continuación el siguiente CERTIFICADO, sobre los saldos promedios de los último(s) " + sOutMeses + " mes(es) que el socio en referencia mantiene con la COOPERATIVA DE AHORRO Y CRÉDITO " + ((objUsario)Session["usuarios"]).SNomEmp
                + objUse.SNomEmp + "\n\n", letravalor));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd3.Colspan = 3;
                tcab.AddCell(celd3);
            }

            Doc.Add(tcab);

            if (ds.Tables[0].Rows.Count > 0)
            {

                PdfPCell celd4 = new PdfPCell(new Phrase("Titular : ", letraTabla));
                celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;

                PdfPCell celd5 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["TITULAR"].ToString(), letravalor));
                celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5.HorizontalAlignment = Element.ALIGN_JUSTIFIED;

                PdfPCell celd6 = new PdfPCell(new Phrase("C.I. : ", letraTabla));
                celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd6.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd7 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["IDENTIF_CEDULA"].ToString(), letravalor));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd8 = new PdfPCell(new Phrase("Nro. Socio: ", letraTabla));
                celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;

                PdfPCell celd9 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString(), letravalor));
                celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd9.Colspan = 3;

                PdfPCell celd10 = new PdfPCell(new Phrase("Oficina : ", letraTabla));
                celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd10.HorizontalAlignment = Element.ALIGN_JUSTIFIED;

                PdfPCell celd11 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["OFICINA"].ToString(), letravalor));
                celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd11.Colspan = 3;

                PdfPCell celd11a = new PdfPCell(new Phrase(" ", letravalor));
                celd11a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd11a.Colspan = 4;

                tpag1.AddCell(celd4);
                tpag1.AddCell(celd5);
                tpag1.AddCell(celd6);
                tpag1.AddCell(celd7);
                tpag1.AddCell(celd8);
                tpag1.AddCell(celd9);
                tpag1.AddCell(celd10);
                tpag1.AddCell(celd11);
                tpag1.AddCell(celd11a);

                Doc.Add(tpag1);
            }


            PdfPCell celTitCert = new PdfPCell(new Phrase("Producto", letravalor));
            celTitCert.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celTitCert.HorizontalAlignment = Element.ALIGN_CENTER;
            tTitCert.AddCell(celTitCert);

            PdfPCell celCuentaCer = new PdfPCell(new Phrase("# Cuenta", letravalor));
            celCuentaCer.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celCuentaCer.HorizontalAlignment = Element.ALIGN_CENTER;
            tTitCert.AddCell(celCuentaCer);

            PdfPCell celTitCert1 = new PdfPCell(new Phrase("F. Apertura", letravalor));
            celTitCert1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celTitCert1.HorizontalAlignment = Element.ALIGN_CENTER;
            tTitCert.AddCell(celTitCert1);

            PdfPCell celTitCert2 = new PdfPCell(new Phrase("Estado", letravalor));
            celTitCert2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celTitCert2.HorizontalAlignment = Element.ALIGN_CENTER;
            tTitCert.AddCell(celTitCert2);

            PdfPCell celTitCert3 = new PdfPCell(new Phrase("Num. Cifras", letravalor));
            celTitCert3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celTitCert3.HorizontalAlignment = Element.ALIGN_CENTER;
            tTitCert.AddCell(celTitCert3);

            PdfPCell celTitCert4 = new PdfPCell(new Phrase("Cifras", letravalor));
            celTitCert4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celTitCert4.HorizontalAlignment = Element.ALIGN_CENTER;
            tTitCert.AddCell(celTitCert4);

            PdfPCell celTitCert5 = new PdfPCell(new Phrase("Tipo", letravalor));
            celTitCert5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celTitCert5.HorizontalAlignment = Element.ALIGN_CENTER;
            tTitCert.AddCell(celTitCert5);


            Doc.Add(tTitCert);

            if (ds.Tables[1].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                {
                    PdfPCell celDetCert = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["DESCRIPCION_PRODUCTO"].ToString(), letravalor));
                    celDetCert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCert.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetCert.AddCell(celDetCert);

                    PdfPCell celDetCertCta = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["NUMERO_CUENTA"].ToString(), letravalor));
                    celDetCertCta.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCertCta.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetCert.AddCell(celDetCertCta);

                    PdfPCell celDetCert1 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[1].Rows[i]["FECHA_APERTURA"].ToString()).ToShortDateString(), letravalor));
                    celDetCert1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCert1.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetCert.AddCell(celDetCert1);

                    PdfPCell celDetCert2 = new PdfPCell(new Phrase(ds.Tables[1].Rows[0]["ESTADO_CUENTA"].ToString(), letravalor));
                    celDetCert2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCert2.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetCert.AddCell(celDetCert2);

                    PdfPCell celDetCert3 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["NUMERO_CIFRAS"].ToString(), letravalor));
                    celDetCert3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCert3.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetCert.AddCell(celDetCert3);

                    PdfPCell celDetCert4 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["CIFRAS"].ToString().PadRight(2, ' '), letravalor));
                    celDetCert4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCert4.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetCert.AddCell(celDetCert4);

                    if (ds.Tables[1].Rows[i]["TIPO_CUENTA"].ToString() == "PR")
                    {
                        PdfPCell celDetCert5 = new PdfPCell(new Phrase("TITULAR", letravalor));
                        celDetCert5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celDetCert5.HorizontalAlignment = Element.ALIGN_CENTER;
                        tDetCert.AddCell(celDetCert5);
                    }
                    else
                    {
                        if (ds.Tables[1].Rows[i]["TIPO_CUENTA"].ToString() == "ME" || ds.Tables[1].Rows[i]["TIPO_CUENTA"].ToString() == "RP")
                        {
                            PdfPCell celDetCert5 = new PdfPCell(new Phrase("REPRESENTANTE LEGAL", letravalor));
                            celDetCert5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celDetCert5.HorizontalAlignment = Element.ALIGN_CENTER;
                            tDetCert.AddCell(celDetCert5);
                        }
                        else
                        {
                            PdfPCell celDetCert5 = new PdfPCell(new Phrase(". ", letravalor));
                            celDetCert5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celDetCert5.HorizontalAlignment = Element.ALIGN_CENTER;
                            tDetCert.AddCell(celDetCert5);
                        }
                    }
                }

                PdfPCell celda = new PdfPCell((tDetCert));
                celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celda.HorizontalAlignment = Element.ALIGN_CENTER;
                celda.BorderWidth = 1f;
                celda.Colspan = 5;
                tRecuadro.AddCell(celda);

                Doc.Add(tRecuadro);
                if (ds.Tables[2].Rows.Count > 0)
                {
                    PdfPCell celTitCertDep = new PdfPCell(new Phrase("Producto", letravalor));
                    celTitCertDep.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celTitCertDep.HorizontalAlignment = Element.ALIGN_CENTER;
                    PdfPCell celTitCertDep1 = new PdfPCell(new Phrase("F. Captacion", letravalor));
                    celTitCertDep1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celTitCertDep1.HorizontalAlignment = Element.ALIGN_CENTER;
                    PdfPCell celTitCertDep2 = new PdfPCell(new Phrase("Estado", letravalor));
                    celTitCertDep2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celTitCertDep2.HorizontalAlignment = Element.ALIGN_CENTER;
                    PdfPCell celTitCertDep3 = new PdfPCell(new Phrase("Num. Cifras", letravalor));
                    celTitCertDep3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celTitCertDep3.HorizontalAlignment = Element.ALIGN_CENTER;
                    PdfPCell celTitCertDep4 = new PdfPCell(new Phrase("Cifras", letravalor));
                    celTitCertDep4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celTitCertDep4.HorizontalAlignment = Element.ALIGN_CENTER;

                    tTitCertDep.AddCell(celTitCertDep);
                    tTitCertDep.AddCell(celTitCertDep1);
                    tTitCertDep.AddCell(celTitCertDep2);
                    tTitCertDep.AddCell(celTitCertDep3);
                    tTitCertDep.AddCell(celTitCertDep4);

                    Doc.Add(tTitCertDep);
                }

                if (ds.Tables[2].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                    {

                        PdfPCell celDetCertDep = new PdfPCell(new Phrase(ds.Tables[2].Rows[i]["DESC_PRODUCTO"].ToString(), letravalor));
                        celDetCertDep.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celDetCertDep.HorizontalAlignment = Element.ALIGN_LEFT;
                        PdfPCell celDetCertDep1 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[2].Rows[i]["FECHA_CAPTACION"].ToString()).ToShortDateString(), letravalor));
                        celDetCertDep1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celDetCertDep1.HorizontalAlignment = Element.ALIGN_CENTER;
                        PdfPCell celDetCertDep2 = new PdfPCell(new Phrase(ds.Tables[2].Rows[i]["ESTADO"].ToString(), letravalor));
                        celDetCertDep2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celDetCertDep2.HorizontalAlignment = Element.ALIGN_CENTER;
                        PdfPCell celDetCertDep3 = new PdfPCell(new Phrase(ds.Tables[2].Rows[i]["NUMERO_CIFRAS"].ToString(), letravalor));
                        celDetCertDep3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celDetCertDep3.HorizontalAlignment = Element.ALIGN_CENTER;
                        PdfPCell celDetCertDep4 = new PdfPCell(new Phrase(ds.Tables[2].Rows[i]["CIFRAS"].ToString(), letravalor));
                        celDetCertDep4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celDetCertDep4.HorizontalAlignment = Element.ALIGN_LEFT;

                        tDetCertDep.AddCell(celDetCertDep);
                        tDetCertDep.AddCell(celDetCertDep1);
                        tDetCertDep.AddCell(celDetCertDep2);
                        tDetCertDep.AddCell(celDetCertDep3);
                        tDetCertDep.AddCell(celDetCertDep4);
                    }

                    PdfPCell celda1 = new PdfPCell((tDetCertDep));
                    celda1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celda1.HorizontalAlignment = Element.ALIGN_CENTER;
                    celda1.BorderWidth = 1f;
                    celda1.Colspan = 5;
                    tRecuadro1.AddCell(celda1);

                    Doc.Add(tRecuadro1);

                }

                PdfPCell celd12 = new PdfPCell(new Phrase("\n\n\n\nEste documento es de caracter informativo, y es estrictamente confidencial. "
                + "Se le otorga a petición expresa del socio. No implica para la Cooperativa de Ahorro y Crédito "
                + objUse.SNomEmp + ", ni para sus funcionarios, ningun tipo de garantia, ni de responsabilidad.\n\n\n\n\n\n\n", letravalor));
                celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd12.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd12.Colspan = 3;

                PdfPCell celd13 = new PdfPCell(new Phrase("Atentamente\n\n"
                + "Cooperativa de Ahorro y Crédito " + objUse.SNomEmp + "\n\n\n\n\n\n\n", letravalor));
                celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd13.HorizontalAlignment = Element.ALIGN_CENTER;
                celd13.Colspan = 3;

                tpag2.AddCell(celd12);
                tpag2.AddCell(celd13);

                Doc.Add(tpag2);

                PdfPCell celd7 = new PdfPCell(new Phrase("\nRealizado por: " + objUse.SNomApe, letraFirmas));
                celd7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd7.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd8 = new PdfPCell(new Phrase("\nFecha: " + FechaVence, letraFirmas));
                celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd9 = new PdfPCell(new Phrase("\nFirma:             ", letraFirmas));
                celd9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd9.HorizontalAlignment = Element.ALIGN_LEFT;

                tpag3.AddCell(celd7);
                tpag3.AddCell(celd8);
                tpag3.AddCell(celd9);
                Doc.Add(tpag3);

                Doc.NewPage();

                #region Comprobante

                Font letraCompTit = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
                Font letraCompDat = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.NORMAL);

                string sPv_Error = "";
                DataSet dsComprobante = (new clsCaja((objGeneral)Session["servidor"])).DatosTransacciones(((objUsario)Session["usuarios"]).SCodigoEmp, "1",
                                                           "1", ddlCtasSocios.SelectedItem.Text, lblNumTransaccion.Text, lblFecha.Text,
                                                           out sPv_Error, out sError);


                PdfPTable tTComprobante = new PdfPTable(3);
                tTComprobante.WidthPercentage = 100;
                tTComprobante.HorizontalAlignment = 0;
                float[] widthstTComprobante = new float[] { .1f, .3f, .1f };
                tTComprobante.SetWidths(widthstTComprobante);



                PdfPCell celComp = new PdfPCell(new Phrase("                  NOTA DE DEBITO POR CERTIFICACIONES\n\n"
                + "Oficina: " + objUse.SNomAge, letraCompTit));
                celComp.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp.Colspan = 3;
                tTComprobante.AddCell(celComp);

                PdfPCell celComp1 = new PdfPCell(new Phrase("Cuenta: ", letraCompTit));
                celComp1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp1.HorizontalAlignment = Element.ALIGN_LEFT;
                tTComprobante.AddCell(celComp1);

                PdfPCell celComp2 = new PdfPCell(new Phrase(" 0000" + dsComprobante.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString(), letraCompDat));
                celComp2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp2.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp2.Colspan = 2;
                tTComprobante.AddCell(celComp2);

                PdfPCell celComp3 = new PdfPCell(new Phrase("Socio: ", letraCompTit));
                celComp3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp3.HorizontalAlignment = Element.ALIGN_LEFT;
                tTComprobante.AddCell(celComp3);

                PdfPCell celComp4 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString(), letraCompDat));
                celComp4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp4.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp4.Colspan = 2;
                tTComprobante.AddCell(celComp4);

                PdfPCell celComp5 = new PdfPCell(new Phrase("         Persona que Realiza la Transacción:", letraCompTit));
                celComp5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp5.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp5.Colspan = 3;
                //tTComprobante.AddCell(celComp5);

                PdfPCell celComp6 = new PdfPCell(new Phrase("Nombre: ", letraCompTit));
                celComp6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp6.HorizontalAlignment = Element.ALIGN_LEFT;
                //tTComprobante.AddCell(celComp6);

                PdfPCell celComp7 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["NOMBRE_REALIZA_TRANSA"].ToString(), letraCompDat));
                celComp7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp7.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp7.Colspan = 2;
                //tTComprobante.AddCell(celComp7);

                PdfPCell celComp8 = new PdfPCell(new Phrase("Cédula: ", letraCompTit));
                celComp8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp8.HorizontalAlignment = Element.ALIGN_LEFT;
                //tTComprobante.AddCell(celComp8);

                PdfPCell celComp9 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["CEDULA_REALIZA_TRANSA"].ToString(), letraCompDat));
                celComp9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp9.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp9.Colspan = 2;
                //tTComprobante.AddCell(celComp9);

                PdfPCell celComp10 = new PdfPCell(new Phrase("Transaccion: ", letraCompTit));
                celComp10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp10.HorizontalAlignment = Element.ALIGN_LEFT;
                tTComprobante.AddCell(celComp10);

                PdfPCell celComp11 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["CODIGO_CONCEPTO"].ToString() + "  " + dsComprobante.Tables[0].Rows[0]["DESC_CONCEPTO_TN"].ToString(), letraCompDat));
                celComp11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp11.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp11.Colspan = 2;
                tTComprobante.AddCell(celComp11);

                PdfPCell celComp12 = new PdfPCell(new Phrase("Comprobante #: ", letraCompTit));
                celComp12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp12.HorizontalAlignment = Element.ALIGN_LEFT;
                tTComprobante.AddCell(celComp12);

                PdfPCell celComp13 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_NUMERO_COMPROB"].ToString(), letraCompDat));
                celComp13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp13.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp13.Colspan = 2;
                tTComprobante.AddCell(celComp13);

                PdfPCell celComp14 = new PdfPCell(new Phrase("Codigo Movimiento: ", letraCompTit));
                celComp14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp14.HorizontalAlignment = Element.ALIGN_LEFT;
                tTComprobante.AddCell(celComp14);

                PdfPCell celComp15 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["CODIGO_MOVIMIENTO"].ToString(), letraCompDat));
                celComp15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp15.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp15.Colspan = 2;
                tTComprobante.AddCell(celComp15);

                PdfPCell celComp16 = new PdfPCell(new Phrase("Fecha/Hora: ", letraCompTit));
                celComp16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp16.HorizontalAlignment = Element.ALIGN_LEFT;
                tTComprobante.AddCell(celComp16);

                PdfPCell celComp17 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_FECHA_TRANSA"].ToString(), letraCompDat));
                celComp17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp17.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp17.Colspan = 2;
                tTComprobante.AddCell(celComp17);

                PdfPCell celComp18 = new PdfPCell(new Phrase("Efectivo: ", letraCompTit));
                celComp18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp18.HorizontalAlignment = Element.ALIGN_LEFT;
                tTComprobante.AddCell(celComp18);

                PdfPCell celComp19 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_TOTAL_EFEC"].ToString(), letraCompDat));
                celComp19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp19.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp19.Colspan = 2;
                tTComprobante.AddCell(celComp19);

                PdfPCell celComp20 = new PdfPCell(new Phrase("Cheques: ", letraCompTit));
                celComp20.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp20.HorizontalAlignment = Element.ALIGN_LEFT;
                tTComprobante.AddCell(celComp20);

                PdfPCell celComp21 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_TOTAL_CHEQ"].ToString(), letraCompDat));
                celComp21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp21.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp21.Colspan = 2;
                tTComprobante.AddCell(celComp21);

                PdfPCell celComp22 = new PdfPCell(new Phrase("Total: ", letraCompTit));
                celComp22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp22.HorizontalAlignment = Element.ALIGN_LEFT;
                tTComprobante.AddCell(celComp22);

                PdfPCell celComp23 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_TOTAL_TRANSA"].ToString(), letraCompDat));
                celComp23.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp23.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp23.Colspan = 2;
                tTComprobante.AddCell(celComp23);

                PdfPCell celComp24 = new PdfPCell(new Phrase("Observac: ", letraCompTit));
                celComp24.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp24.HorizontalAlignment = Element.ALIGN_LEFT;
                tTComprobante.AddCell(celComp24);

                PdfPCell celComp25 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_OBSERVAC"].ToString(), letraCompDat));
                celComp25.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp25.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp25.Colspan = 2;
                tTComprobante.AddCell(celComp25);

                PdfPCell celComp26 = new PdfPCell(new Phrase("Usuario: ", letraCompTit));
                celComp26.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp26.HorizontalAlignment = Element.ALIGN_LEFT;
                tTComprobante.AddCell(celComp26);

                PdfPCell celComp27 = new PdfPCell(new Phrase(objUse.SNomApe + "\n\n\n\n", letraCompDat));
                celComp27.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp27.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp27.Colspan = 2;
                tTComprobante.AddCell(celComp27);

                PdfPCell celComp28 = new PdfPCell(new Phrase("           ____________________________________\n"
                + "                " + dsComprobante.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString(), letraCompTit));
                celComp28.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp28.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp28.Colspan = 3;
                tTComprobante.AddCell(celComp28);

                Doc.Add(tTComprobante);

                #endregion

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

                //Response.Redirect("~/CertificadoSocios.aspx");
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRESION CERTIFICADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRESION CERTIFICADO REVISE " + ex.Message);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    void ImprimirPdfMenor()
    {
        DataSet ds = null;
        try
        {
            string FechaVence = System.DateTime.Now.ToString("dd/MM/yyyy"); ;
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\CertSocioSaldosMenor_" + sIP + ".pdf";

            string sOutMeses, sOutDias;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];


            try
            {
                ds = ((new clsCaja(objGen)).CertificadoPromedio(((objUsario)Session["usuarios"]).SCodigoEmp, ddlPeriodicidad.SelectedValue, txtCodSocio.Text, out sOutMeses, out sOutDias, out sError));
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SALDO PROMEDIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SALDO PROMEDIO");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS SALDO PROMEDIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS SALDO PROMEDIO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string sNombre, sID, sPVError;
            DataSet dt = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).CargarDatosCuentas(((objUsario)Session["usuarios"]).SCodigoEmp, "1",
                                                                                                    txtCodSocio.Text, out sNombre, out sID, out sPVError, out sError);

            if (dt.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                {
                    if (dt.Tables[0].Rows[i]["CUEN_CEDULA_BENE"].ToString() == ddlCtasSocios.SelectedItem.ToString())
                    {
                        lblNombreMenorEdad.Text = dt.Tables[0].Rows[i]["CUEN_NOMBRE"].ToString();
                        lblCedulaMenorEdad.Text = dt.Tables[0].Rows[i]["CUEN_CEDULA_BENE"].ToString();
                        lblCuenFechaApertura.Text = dt.Tables[0].Rows[i]["CUEN_FECHA_APERTURA"].ToString();
                        lblCodigoProducto.Text = dt.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString();
                        lblSucSocio.Text = dt.Tables[0].Rows[i]["SUC_SOCIO"].ToString();
                    }

                }
            }

            clsTexto t = new clsTexto();

            //--------------INICIO PDF----------------

            //Document Doc = new Document(iTextSharp.text.PageSize.A4);
            //Doc.AddAuthor("Juancar Barrera");
            //Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            //Doc.SetMargins( 15.0f, 05.0f, 10.0f, 50);

            //Doc.SetMargins(25, 30, 05, 05);

            //  PdfWriter.GetInstance(Doc, new FileStream(fics, FileMode.Create));

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            //iTextSharp.text.Document Doc = new iTextSharp.text.Document();
            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(45, 40, 45, 18);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();
            //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)
            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD);
            Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
            Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL);

            PdfPTable tfinf = new PdfPTable(8);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tfinf.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tfinf.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
            tfinf.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tfinf.HorizontalAlignment = 0;
            float[] widths = new float[] { .1f, .2f, .1f, .1f, .1f, .1f, .1f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tfinf.SetWidths(widths);                            //Agregamos los anchos a nuestra tabla

            PdfPTable tcab = new PdfPTable(3);
            tcab.WidthPercentage = 100;
            tcab.TotalWidth = page.Width - 90;
            tcab.LockedWidth = true;
            tcab.HorizontalAlignment = 0;
            float[] widthsCab = new float[] { .3f, .5f, .3f };
            tcab.SetWidths(widthsCab);
            tcab.SpacingBefore = 10f;

            PdfPTable tpag1 = new PdfPTable(5);
            tpag1.WidthPercentage = 100;
            tpag1.HorizontalAlignment = 0;
            float[] widthstpag1 = new float[] { .1f, .1f, .4f, .1f, .1f };
            tpag1.SetWidths(widthstpag1);

            PdfPTable tpag2 = new PdfPTable(3);
            tpag2.WidthPercentage = 100;
            tpag2.HorizontalAlignment = 0;
            float[] widthstpag2 = new float[] { .1f, .2f, .1f };
            tpag2.SetWidths(widthstpag2);

            PdfPTable tpag3 = new PdfPTable(3);
            tpag3.WidthPercentage = 100;
            tpag3.HorizontalAlignment = 0;
            float[] widthstpag3 = new float[] { .3f, .3f, .3f };
            tpag3.SetWidths(widthstpag3);

            PdfPTable tTitCert = new PdfPTable(6);
            tTitCert.WidthPercentage = 100;
            tTitCert.TotalWidth = page.Width - 90;
            tTitCert.HorizontalAlignment = 0;
            float[] widthstTitCert = new float[] { 0.25f, .1f, .1f, 0.18f, .1f, .1f };
            tTitCert.SetWidths(widthstTitCert);

            PdfPTable tDetCert = new PdfPTable(6);
            tDetCert.WidthPercentage = 100;
            tDetCert.TotalWidth = page.Width - 90;
            tDetCert.HorizontalAlignment = 0;
            float[] widthstDetCert = new float[] { 0.25f, .1f, .1f, 0.18f, .1f, .1f };
            tDetCert.SetWidths(widthstDetCert);
            //tDetComp.SpacingAfter = 01f;

            PdfPTable tTitCertDep = new PdfPTable(5);
            tTitCertDep.WidthPercentage = 100;
            tTitCertDep.TotalWidth = page.Width - 90;
            tTitCertDep.HorizontalAlignment = 0;
            float[] widthstTitCertDep = new float[] { 0.25f, .1f, 0.18f, .1f, .1f };
            tTitCertDep.SetWidths(widthstTitCertDep);



            PdfPTable tDetCertDep = new PdfPTable(5);
            tDetCertDep.WidthPercentage = 100;
            tDetCertDep.TotalWidth = page.Width - 90;
            tDetCertDep.HorizontalAlignment = 0;
            float[] widthstDetCertDep = new float[] { 0.25f, .1f, 0.18f, .1f, .1f };
            tDetCertDep.SetWidths(widthstDetCertDep);

            PdfPTable tRecuadro = new PdfPTable(5);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .3f, .1f, .1f, .1f, .1f };
            tRecuadro.SpacingAfter = 30f;
            // tRecuadro.SpacingBefore = 30f;


            PdfPTable tRecuadro1 = new PdfPTable(5);
            tRecuadro1.WidthPercentage = 100;
            tRecuadro1.TotalWidth = page.Width - 90;
            float[] widthstRecuadro1 = new float[] { .3f, .1f, .1f, .1f, .1f };

            PdfPCell celd = new PdfPCell(new Phrase("COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp, letraTabla));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;
            tcab.AddCell(celd);

            PdfPCell celd1 = new PdfPCell(new Phrase("\n\nFecha: " + Convert.ToDateTime(FechaVence).ToString("dd") + " de " + Convert.ToDateTime(FechaVence).ToString("MMMM") + " de " + Convert.ToDateTime(FechaVence).ToString("yyyy"), letravalor));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_LEFT;
            celd1.Colspan = 3;
            tcab.AddCell(celd1);

            PdfPCell celd2 = new PdfPCell(new Phrase("\n\nSeñor (es) \n"
            + "A QUIEN INTERESE\n\n\n", letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
            celd2.Colspan = 3;
            tcab.AddCell(celd2);

            if (sOutMeses == "1")
            {
                PdfPCell celd3 = new PdfPCell(new Phrase("En atención a su pedido, emitimos a continuación el siguiente CERTIFICADO, sobre los saldos promedios del último mes que el socio en referencia mantiene con la COOPERATIVA DE AHORRO Y CRÉDITO "
                + objUse.SNomEmp + "\n\n", letravalor));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd3.Colspan = 3;
                tcab.AddCell(celd3);
            }
            else
            {
                PdfPCell celd3 = new PdfPCell(new Phrase("En atención a su pedido, emitimos a continuación el siguiente CERTIFICADO, sobre los saldos promedios de los último(s) " + sOutMeses + " mes(es) que el socio en referencia mantiene con la COOPERATIVA DE AHORRO Y CRÉDITO "
                + objUse.SNomEmp + "\n\n", letravalor));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd3.Colspan = 3;
                tcab.AddCell(celd3);
            }

            Doc.Add(tcab);

            if (ds.Tables[0].Rows.Count > 0)
            {
                PdfPCell celd4 = new PdfPCell(new Phrase("Titular : ", letraTabla));
                celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd4.Colspan = 2;

                PdfPCell celd5 = new PdfPCell(new Phrase(lblNombreMenorEdad.Text, letravalor));
                celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5.HorizontalAlignment = Element.ALIGN_JUSTIFIED;

                PdfPCell celd6 = new PdfPCell(new Phrase("C.I. : ", letraTabla));
                celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd6.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd7 = new PdfPCell(new Phrase(lblCedulaMenorEdad.Text, letravalor));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd4a = new PdfPCell(new Phrase("Representante Legal : ", letraTabla));
                celd4a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd4a.Colspan = 2;

                PdfPCell celd5a = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["TITULAR"].ToString(), letravalor));
                celd5a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;

                PdfPCell celd6a = new PdfPCell(new Phrase("C.I. : ", letraTabla));
                celd6a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd6a.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd7a = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["IDENTIF_CEDULA"].ToString(), letravalor));
                celd7a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7a.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd8 = new PdfPCell(new Phrase("Nro. Socio: ", letraTabla));
                celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd8.Colspan = 2;

                PdfPCell celd9 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString(), letravalor));
                celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd9.Colspan = 3;

                PdfPCell celd10 = new PdfPCell(new Phrase("Oficina : ", letraTabla));
                celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd10.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd10.Colspan = 2;

                PdfPCell celd11 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["OFICINA"].ToString(), letravalor));
                celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd11.Colspan = 3;

                PdfPCell celd11a = new PdfPCell(new Phrase(" ", letravalor));
                celd11a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd11a.Colspan = 5;

                tpag1.AddCell(celd4);
                tpag1.AddCell(celd5);
                tpag1.AddCell(celd6);
                tpag1.AddCell(celd7);
                tpag1.AddCell(celd4a);
                tpag1.AddCell(celd5a);
                tpag1.AddCell(celd6a);
                tpag1.AddCell(celd7a);
                tpag1.AddCell(celd8);
                tpag1.AddCell(celd9);
                tpag1.AddCell(celd10);
                tpag1.AddCell(celd11);
                tpag1.AddCell(celd11a);

                Doc.Add(tpag1);
            }


            PdfPCell celTitCert = new PdfPCell(new Phrase("Producto", letravalor));
            celTitCert.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celTitCert.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celCuentaCer = new PdfPCell(new Phrase("# Cuenta", letravalor));
            celCuentaCer.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celCuentaCer.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celTitCert1 = new PdfPCell(new Phrase("F. Apertura", letravalor));
            celTitCert1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celTitCert1.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celTitCert2 = new PdfPCell(new Phrase("Estado", letravalor));
            celTitCert2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celTitCert2.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celTitCert3 = new PdfPCell(new Phrase("Num. Cifras", letravalor));
            celTitCert3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celTitCert3.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celTitCert4 = new PdfPCell(new Phrase("Cifras", letravalor));
            celTitCert4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celTitCert4.HorizontalAlignment = Element.ALIGN_CENTER;

            tTitCert.AddCell(celTitCert);
            tTitCert.AddCell(celCuentaCer);
            tTitCert.AddCell(celTitCert1);
            tTitCert.AddCell(celTitCert2);
            tTitCert.AddCell(celTitCert3);
            tTitCert.AddCell(celTitCert4);

            Doc.Add(tTitCert);

            if (ds.Tables[1].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                {
                    if (ds.Tables[1].Rows[i]["TIPO_CUENTA"].ToString() == "ME" || ds.Tables[1].Rows[i]["TIPO_CUENTA"].ToString() == "RP")
                    {
                        PdfPCell celDetCert = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["DESCRIPCION_PRODUCTO"].ToString(), letravalor));
                        celDetCert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celDetCert.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celDetCertCta = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["NUMERO_CUENTA"].ToString(), letravalor));
                        celDetCertCta.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celDetCertCta.HorizontalAlignment = Element.ALIGN_RIGHT;

                        PdfPCell celDetCert1 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[1].Rows[i]["FECHA_APERTURA"].ToString()).ToShortDateString(), letravalor));
                        celDetCert1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celDetCert1.HorizontalAlignment = Element.ALIGN_CENTER;

                        PdfPCell celDetCert2 = new PdfPCell(new Phrase(ds.Tables[1].Rows[0]["ESTADO_CUENTA"].ToString(), letravalor));
                        celDetCert2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celDetCert2.HorizontalAlignment = Element.ALIGN_CENTER;

                        PdfPCell celDetCert3 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["NUMERO_CIFRAS"].ToString(), letravalor));
                        celDetCert3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celDetCert3.HorizontalAlignment = Element.ALIGN_RIGHT;

                        PdfPCell celDetCert4 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["CIFRAS"].ToString().PadRight(2, ' '), letravalor));
                        celDetCert4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celDetCert4.HorizontalAlignment = Element.ALIGN_CENTER;

                        tDetCert.AddCell(celDetCert);
                        tDetCert.AddCell(celDetCertCta);
                        tDetCert.AddCell(celDetCert1);
                        tDetCert.AddCell(celDetCert2);
                        tDetCert.AddCell(celDetCert3);
                        tDetCert.AddCell(celDetCert4);
                    }
                }

                PdfPCell celda = new PdfPCell((tDetCert));
                celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celda.HorizontalAlignment = Element.ALIGN_CENTER;
                celda.BorderWidth = 1f;
                celda.Colspan = 5;
                tRecuadro.AddCell(celda);

                Doc.Add(tRecuadro);
                //if (ds.Tables[2].Rows.Count > 0)
                //{
                //    PdfPCell celTitCertDep = new PdfPCell(new Phrase("Producto", letravalor));
                //    celTitCertDep.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                //    celTitCertDep.HorizontalAlignment = Element.ALIGN_CENTER;
                //    PdfPCell celTitCertDep1 = new PdfPCell(new Phrase("F. Captacion", letravalor));
                //    celTitCertDep1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                //    celTitCertDep1.HorizontalAlignment = Element.ALIGN_CENTER;
                //    PdfPCell celTitCertDep2 = new PdfPCell(new Phrase("Estado", letravalor));
                //    celTitCertDep2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                //    celTitCertDep2.HorizontalAlignment = Element.ALIGN_CENTER;
                //    PdfPCell celTitCertDep3 = new PdfPCell(new Phrase("Num. Cifras", letravalor));
                //    celTitCertDep3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                //    celTitCertDep3.HorizontalAlignment = Element.ALIGN_CENTER;
                //    PdfPCell celTitCertDep4 = new PdfPCell(new Phrase("Cifras", letravalor));
                //    celTitCertDep4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                //    celTitCertDep4.HorizontalAlignment = Element.ALIGN_CENTER;

                //    tTitCertDep.AddCell(celTitCertDep);
                //    tTitCertDep.AddCell(celTitCertDep1);
                //    tTitCertDep.AddCell(celTitCertDep2);
                //    tTitCertDep.AddCell(celTitCe  rtDep3);
                //    tTitCertDep.AddCell(celTitCertDep4);

                //    Doc.Add(tTitCertDep);
                //}

                //if (ds.Tables[2].Rows.Count > 0)
                //{
                //    for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                //    {

                //        PdfPCell celDetCertDep = new PdfPCell(new Phrase(ds.Tables[2].Rows[i]["DESC_PRODUCTO"].ToString(), letravalor));
                //        celDetCertDep.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //        celDetCertDep.HorizontalAlignment = Element.ALIGN_LEFT;
                //        PdfPCell celDetCertDep1 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[2].Rows[i]["FECHA_CAPTACION"].ToString()).ToShortDateString(), letravalor));
                //        celDetCertDep1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //        celDetCertDep1.HorizontalAlignment = Element.ALIGN_CENTER;
                //        PdfPCell celDetCertDep2 = new PdfPCell(new Phrase(ds.Tables[2].Rows[i]["ESTADO"].ToString(), letravalor));
                //        celDetCertDep2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //        celDetCertDep2.HorizontalAlignment = Element.ALIGN_CENTER;
                //        PdfPCell celDetCertDep3 = new PdfPCell(new Phrase(ds.Tables[2].Rows[i]["NUMERO_CIFRAS"].ToString(), letravalor));
                //        celDetCertDep3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //        celDetCertDep3.HorizontalAlignment = Element.ALIGN_RIGHT;
                //        PdfPCell celDetCertDep4 = new PdfPCell(new Phrase(ds.Tables[2].Rows[i]["CIFRAS"].ToString(), letravalor));
                //        celDetCertDep4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //        celDetCertDep4.HorizontalAlignment = Element.ALIGN_RIGHT;

                //        tDetCertDep.AddCell(celDetCertDep);
                //        tDetCertDep.AddCell(celDetCertDep1);
                //        tDetCertDep.AddCell(celDetCertDep2);
                //        tDetCertDep.AddCell(celDetCertDep3);
                //        tDetCertDep.AddCell(celDetCertDep4);
                //    }

                //    PdfPCell celda1 = new PdfPCell((tDetCertDep));
                //    celda1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                //    celda1.HorizontalAlignment = Element.ALIGN_CENTER;
                //    celda1.BorderWidth = 1f;
                //    celda1.Colspan = 5;
                //    tRecuadro1.AddCell(celda1);

                //    Doc.Add(tRecuadro1);

                //}

                PdfPCell celd12 = new PdfPCell(new Phrase("Este documento es de caracter informativo, y es estrictamente confidencial. "
                + "Se le otorga a petición expresa del socio. No implica para la Cooperativa de Ahorro y Crédito "
                + objUse.SNomEmp + ", ni para sus funcionarios, ningun tipo de garantia, ni de responsabilidad.\n\n\n\n\n\n\n", letravalor));
                celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd12.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd12.Colspan = 3;

                PdfPCell celd13 = new PdfPCell(new Phrase("Atentamente\n\n"
                + "Cooperativa de Ahorro y Crédito " + objUse.SNomEmp + "\n\n\n\n\n\n\n", letravalor));
                celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd13.HorizontalAlignment = Element.ALIGN_CENTER;
                celd13.Colspan = 3;

                tpag2.AddCell(celd12);
                tpag2.AddCell(celd13);

                Doc.Add(tpag2);

                PdfPCell celd7 = new PdfPCell(new Phrase("\nRealizado por: " + objUse.SNomApe, letraFirmas));
                celd7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd7.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd8 = new PdfPCell(new Phrase("\nFecha: " + FechaVence, letraFirmas));
                celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd9 = new PdfPCell(new Phrase("\nFirma:             ", letraFirmas));
                celd9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd9.HorizontalAlignment = Element.ALIGN_LEFT;

                tpag3.AddCell(celd7);
                tpag3.AddCell(celd8);
                tpag3.AddCell(celd9);
                Doc.Add(tpag3);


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

        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRESION CERTIFICADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRESION CERTIFICADO REVISE " + ex.Message);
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
        CargarDatos();
    }

    protected void ddlCtasSocios_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select nvl(tipo_cuenta,'PR') as tipo_cuenta from capta_cuentas_socios where codigo_socio = " + txtCodSocio.Text + " and codigo_producto = 1 and cuen_numero_cuenta = " + ddlCtasSocios.SelectedValue, out sError));
            if (sError.Length == 0)
            {

                if (ds.Tables[0].Rows[0]["tipo_cuenta"].ToString() == "PR")
                {
                    lblTipoCta.Text = "PRINCIPAL";
                    Button5.Visible = true;
                    btnImpCertificado.Visible = false;

                    ddlTipoCertificado.Enabled = true;
                    ddlTipoCertificado.SelectedIndex = 0;
                }

                if (ds.Tables[0].Rows[0]["tipo_cuenta"].ToString() == "ME" || ds.Tables[0].Rows[0]["tipo_cuenta"].ToString() == "RP")
                {
                    lblTipoCta.Text = "MENOR";
                    Button5.Visible = false;
                    btnImpCertificado.Visible = true;

                    ddlTipoCertificado.Enabled = false;
                    ddlTipoCertificado.SelectedValue = "2";
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS CUENTAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS CUENTAS" + sError);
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS CUENTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS CUENTAS" + ex.Message);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlTipoCertificado_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlTipoCertificado.SelectedValue == "2")
            {
                //CargarCuentas();
                Label5.Visible = false;
                Label6.Visible = true;
                lblCedEscoger.Visible = false;
                ddlCtasSocios.Visible = true;
                //ddlCtasSocios_SelectedIndexChanged(null, null);
            }
            else
            {
                if (ddlTipoCertificado.SelectedValue == "1")
                {
                    //CargarCuentas();
                    Label5.Visible = true;
                    Label6.Visible = false;
                    lblCedEscoger.Visible = true;
                    ddlCtasSocios.Visible = true;
                    //CargarCuentasCedulas();
                    //Label5.Visible = false;
                    //lblCedEscoger.Visible = false;
                    //ddlCtasSocios.Visible = false;
                    //ddlCtasSocios_SelectedIndexChanged(null, null);
                }
                else
                {
                    //CargarCuentas();
                    Label5.Visible = true;
                    Label6.Visible = false;
                    lblCedEscoger.Visible = true;
                    ddlCtasSocios.Visible = true;
                    //lblCedEscoger.Visible = false;
                    //Label5.Visible = false;
                    //ddlCtasSocios.Visible = false;
                    //lblTipoCta.Text = " ";
                }
            }

        }
        catch (Exception ex)
        { }
    }

    //void omb_SI2ButtonPressed(object sender, EventArgs args)
    //{
    //    lblContadorImpresion.Text = "0";
    //    GeneraNDCertificado();
    //}
    //void omb_NO2ButtonPressed(object sender, EventArgs args)
    //{
    //    Response.Redirect("~/CertificadoSocios.aspx");
    //}

    protected void Button5_Click(object sender, EventArgs e)
    {
        string sMensajesSocio = "", sMensajeActDat = "";
        if (ddlTipoCertificado.SelectedValue == "1")
        {
            #region Validar formulario Actualizacion de datos 

            string sEstaActulizaForm = "";
            ValidaActualizacionFormulario(out sEstaActulizaForm);
            ValidaActualizacionCampos(txtCodSocio.Text, out sMensajeActDat);

            if (Convert.ToDecimal(sEstaActulizaForm) > 0 || sMensajeActDat.Length > 0)
            {
                OKMessageBox1.ShowMessage(" LA PERSONA DEBE ACTUALIZAR SU INFORMACIÓN. " + "<br>" + sMensajeActDat.Replace("||", "<br>"));
                return;
            }

            else
            {
                if (Convert.ToDecimal(ddlTipoCertificado.SelectedValue) != 2)
                {
                    GeneraNDCertificado();
                }
                else
                {
                    btnImpCertificado.Visible = true;
                    Button5.Visible = false;
                    OKMessageBox2.ShowMessage("Puede realizar la impresión", "Certificado Socios");
                }
            }
            #endregion

        }
        else
        {
            if (Convert.ToDecimal(ddlTipoCertificado.SelectedValue) != 2)
            {
                GeneraNDCertificado();
            }
            else
            {
                btnImpCertificado.Visible = true;
                Button5.Visible = false;
                OKMessageBox2.ShowMessage("Puede realizar la impresión", "Certificado Socios");
            }
        }
    }

    void omb_OkButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/CertificadoSocios.aspx");
    }
    public void VerificaSocio(out string sMensaje)
    {
        sMensaje = "";

        DataSet ds = null;
        DataSet dsCredIndMora = null;
        string sPV_Error;
        string sMensajeCredito = "";
        string sMensajeCredito1 = "";
        string sDiasMora = "";

        string sExisteCred, sExisteCredIndirecto, sMoroso;
        string FechaVence = System.DateTime.Now.ToString("dd/MM/yyyy"); ;

        string sPatrimonio;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        {
            try
            {
                ds = ((new clsCaja(objGen)).CertificadoCuentaCreditos(txtCodSocio.Text, out sExisteCred, out sExisteCredIndirecto, out sMoroso, out sPV_Error, out sError));
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        if (ds.Tables[0].Rows.Count == 0)
                        {
                            //OKMessageBox1.ShowMessage("El Socio no tiene cuentas activas...", "CREDITO");
                            sMensaje = "El Socio no tiene cuentas activas...";
                        }

                        if ((int.Parse(sExisteCred) == 0) && (int.Parse(sExisteCredIndirecto) == 0))
                        {
                            {
                                sMensajeCredito = ", quien a la fecha no mantiene obligaciones directas, ni obligaciones indirectas con nuestra institución.";
                            }

                        }

                        if ((int.Parse(sExisteCred) > 0) && (int.Parse(sExisteCredIndirecto) == 0)) // si tiene credito y no garantias
                        {
                            if (sMoroso == "S")
                            {
                                //OKMessageBox1.ShowMessage("El socio tiene cuotas pendientes de pago, no se puede generar el certificado de Credito.");
                                sMensaje = "El socio tiene cuotas pendientes de pago, no se puede generar el certificado de Credito.";
                            }
                            else
                            {
                                sMensajeCredito = ", quien a la fecha se encuentra al día en sus obligaciones directas, no mantiene obligaciones indirectas con nuestra institución.";
                            }
                        }

                        if ((int.Parse(sExisteCred) == 0) && (int.Parse(sExisteCredIndirecto) > 0))
                        {
                            if (sMoroso == "S")
                            {
                                //OKMessageBox1.ShowMessage("El socio mantiene obligaciones indirectas vencidas con nuestra Institución.", "CREDITO");
                                sMensaje = "El socio mantiene obligaciones indirectas vencidas con nuestra Institución.";
                            }
                            else
                            {
                                sMensajeCredito = ", quien a la fecha no mantiene obligaciones directas ,se encuentra al día en sus obligaciones Indirectas, con nuestra institución.";

                            }

                        }
                        if ((int.Parse(sExisteCred) > 0) && (int.Parse(sExisteCredIndirecto) > 0))
                        {
                            if (sMoroso == "S")
                            {
                                //OKMessageBox1.ShowMessage("El socio tiene cuotas pendientes de pago o creditos garantizados tiene cuotas pendientes de pago, no se puede generar el certificado de Credito.");
                                sMensaje = "El socio tiene cuotas pendientes de pago o creditos garantizados tiene cuotas pendientes de pago, no se puede generar el certificado de Credito.";
                            }
                            else
                            {

                                dsCredIndMora = ((new clsInformacion(objGen)).CargarDatosSql("select * "
                                                              + "from (select "
                                                                      + "(select sum(v.DIASMORACAL) from cred_garantias_fiduciarias f, cred_creditos c, cred_tabla_amortiza_variable v "
                                                                      + "where  numero_id=s.numero_identificacion "
                                                                      + "and f.numero_credito=c.numero_credito "
                                                                      + "and f.numero_credito=v.numero_credito "
                                                                      + "and c.estado_cred in ('L') "
                                                                      + "and v.estadocal='P')"
                                                              + "from vimacoop.pers_personas s where codigo_persona = " + txtCodSocio.Text + ")", out sError));


                                if (dsCredIndMora.Tables[0].Rows.Count != 0)
                                {
                                    sDiasMora = dsCredIndMora.Tables[0].Rows[0][0].ToString().Trim();
                                }

                                if (int.Parse(sDiasMora) > 0)
                                {
                                    //OKMessageBox1.ShowMessage("El socio mantiene obligaciones indirectas vencidas con nuestra Institución.", "CREDITO");
                                    sMensaje = "El socio mantiene obligaciones indirectas vencidas con nuestra Institución.";
                                }
                                else
                                {
                                    sMensajeCredito = ", quien a la fecha se encuentra al día en sus obligaciones Directas e Indirectas, con nuestra Institución.";
                                }
                            }

                        }
                    }
                    else
                    {
                        //OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : DATOS CUENTA ACTIVA CREDITO");
                        sMensaje = sPV_Error;
                    }
                }
                else
                {
                    //OKMessageBox1.ShowMessage(sError, "ERROR : DATOS CUENTA ACTIVA CREDITO");
                    sMensaje = sError;
                }
            }
            catch (Exception ex)
            {
                //OKMessageBox1.ShowMessage("" + ex, "Exception : DATOS CUENTA ACTIVA CREDITO");
                sMensaje = " " + ex;
            }
        }
    }
    protected void cmbTipoCertificado_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void btnReImpCert_Click(object sender, EventArgs e)
    {
        string sFechaImpresion, sNumMovimiento, sNumCuenta;
        for (int i = 0; i < grdCertificadosImpresos.Rows.Count; i++)
        {

            bool bSelec = ((CheckBox)grdCertificadosImpresos.Rows[i].FindControl("chkSelec")).Checked;
            if (bSelec)
            {
                sFechaImpresion = ((Label)grdCertificadosImpresos.Rows[i].FindControl("lblfechaTransa")).Text;
                sNumMovimiento = ((Label)grdCertificadosImpresos.Rows[i].FindControl("lblMovimiento")).Text;
                sNumCuenta = ((Label)grdCertificadosImpresos.Rows[i].FindControl("lblNumCuenta")).Text;

                if (((DropDownList)grdCertificadosImpresos.Rows[i].FindControl("cmbTipoCertificado")).SelectedValue == "1")
                {
                    ReImprimirPdfSaldos(sFechaImpresion, sNumMovimiento, sNumCuenta);
                }              
                if (((DropDownList)grdCertificadosImpresos.Rows[i].FindControl("cmbTipoCertificado")).SelectedValue == "2")
                {
                    ReImprimirPdfCuentaActiva(sFechaImpresion, sNumMovimiento, sNumCuenta);//
                }
                if (((DropDownList)grdCertificadosImpresos.Rows[i].FindControl("cmbTipoCertificado")).SelectedValue == "3")
                {
                    ReImprimirPdfCredito(sFechaImpresion, sNumMovimiento, sNumCuenta);//
                }
            }
        }
    }
    private void ReImprimirPdfSaldos(string sFechaImpresion, string sNumMovimiento, string sNumCuenta)
    {
        DataSet ds = null;
        try
        {
            string FechaVence = Convert.ToDateTime(sFechaImpresion).ToString("dd/MM/yyyy");
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\CertSocioCopia_" + sIP + ".pdf";

            string sOutMeses, sOutDias;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];


            try
            {
                ds = ((new clsCaja(objGen)).CertificadoPromedio(((objUsario)Session["usuarios"]).SCodigoEmp, "M", txtCodSocio.Text, out sOutMeses, out sOutDias, out sError));
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SALDO PROMEDIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SALDO PROMEDIO");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS SALDO PROMEDIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS SALDO PROMEDIO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            clsTexto t = new clsTexto();

            //--------------INICIO PDF----------------

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            //iTextSharp.text.Document Doc = new iTextSharp.text.Document();
            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(45, 40, 45, 18);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();

            // MARCAS DE AGUA pedido por Patricia Ñauta 21/11/2024
            float pageHeight = Doc.PageSize.Height;
            float pageWidth = Doc.PageSize.Width;
            string imagePath = @"C:\server\FinancieroCore\imagenes\CREA1.png";
            string pieImagePath = @"C:\server\FinancieroCore\imagenes\pie_logo.png";
            Image watermarkImage = Image.GetInstance(imagePath);
            Image pieWatermarkImage = Image.GetInstance(pieImagePath);

            float scaleWidth = pageWidth;
            float scaleHeight = (watermarkImage.Height / watermarkImage.Width) * scaleWidth;
            float pieScaleWidth = pageWidth;
            float pieScaleHeight = (pieWatermarkImage.Height / pieWatermarkImage.Width) * pieScaleWidth;

            watermarkImage.ScaleToFit(scaleWidth, scaleHeight);
            pieWatermarkImage.ScaleToFit(pieScaleWidth, pieScaleHeight);

            PdfGState gs = new PdfGState();
            gs.FillOpacity = 0.3f;
            PdfGState pieGs = new PdfGState();
            pieGs.FillOpacity = 0.3f;

            PdfContentByte contentByte = writer.DirectContentUnder;
            contentByte.SaveState();
            contentByte.SetGState(gs);
            PdfContentByte contentBytePie = writer.DirectContentUnder;
            contentBytePie.SaveState();
            contentBytePie.SetGState(pieGs);

            float xPosition = (pageWidth - watermarkImage.ScaledWidth) / 2;
            float yPosition = pageHeight - watermarkImage.ScaledHeight;
            float pieXPosition = (pageWidth - pieWatermarkImage.ScaledWidth) / 2;
            float pieYPosition = 0;

            watermarkImage.SetAbsolutePosition(xPosition, yPosition);
            contentByte.AddImage(watermarkImage);
            pieWatermarkImage.SetAbsolutePosition(pieXPosition, pieYPosition);
            contentBytePie.AddImage(pieWatermarkImage);

            contentByte.RestoreState();
            contentBytePie.RestoreState();

            //fin MARCA DE AGUA

            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD);
            Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
            Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL);

            PdfPTable tfinf = new PdfPTable(8);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tfinf.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tfinf.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
            tfinf.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tfinf.HorizontalAlignment = 0;
            float[] widths = new float[] { .1f, .2f, .1f, .1f, .1f, .1f, .1f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tfinf.SetWidths(widths);                            //Agregamos los anchos a nuestra tabla

            PdfPTable tcab = new PdfPTable(3);
            tcab.WidthPercentage = 100;
            tcab.TotalWidth = page.Width - 90;
            tcab.LockedWidth = true;
            tcab.HorizontalAlignment = 0;
            float[] widthsCab = new float[] { .3f, .5f, .3f };
            tcab.SetWidths(widthsCab);
            tcab.SpacingBefore = 10f;

            PdfPTable tpag1 = new PdfPTable(4);
            tpag1.WidthPercentage = 100;
            tpag1.HorizontalAlignment = 0;
            float[] widthstpag1 = new float[] { .1f, .3f, .1f, .1f };
            tpag1.SetWidths(widthstpag1);

            PdfPTable tpag2 = new PdfPTable(3);
            tpag2.WidthPercentage = 100;
            tpag2.HorizontalAlignment = 0;
            float[] widthstpag2 = new float[] { .1f, .2f, .1f };
            tpag2.SetWidths(widthstpag2);

            PdfPTable tpag3 = new PdfPTable(3);
            tpag3.WidthPercentage = 100;
            tpag3.HorizontalAlignment = 0;
            float[] widthstpag3 = new float[] { .3f, .3f, .3f };
            tpag3.SetWidths(widthstpag3);

            PdfPTable tTitCert = new PdfPTable(7);
            tTitCert.WidthPercentage = 100;
            tTitCert.TotalWidth = page.Width - 90;
            tTitCert.HorizontalAlignment = 0;
            float[] widthstTitCert = new float[] { 0.23f, 0.08f, .11f, 0.18f, 0.08f, 0.08f, .20f };
            tTitCert.SetWidths(widthstTitCert);

            PdfPTable tDetCert = new PdfPTable(7);
            tDetCert.WidthPercentage = 100;
            tDetCert.TotalWidth = page.Width - 90;
            tDetCert.HorizontalAlignment = 0;
            float[] widthstDetCert = new float[] { 0.23f, 0.08f, .11f, 0.18f, 0.08f, 0.08f, .20f };
            tDetCert.SetWidths(widthstDetCert);
            //tDetComp.SpacingAfter = 01f;

            PdfPTable tTitCertDep = new PdfPTable(5);
            tTitCertDep.WidthPercentage = 100;
            tTitCertDep.TotalWidth = page.Width - 90;
            tTitCertDep.HorizontalAlignment = 0;
            float[] widthstTitCertDep = new float[] { 0.25f, .1f, 0.18f, .1f, .1f };
            tTitCertDep.SetWidths(widthstTitCertDep);

            PdfPTable tDetCertDep = new PdfPTable(5);
            tDetCertDep.WidthPercentage = 100;
            tDetCertDep.TotalWidth = page.Width - 90;
            tDetCertDep.HorizontalAlignment = 0;
            float[] widthstDetCertDep = new float[] { 0.25f, .1f, 0.18f, .1f, .1f };
            tDetCertDep.SetWidths(widthstDetCertDep);

            PdfPTable tRecuadro = new PdfPTable(5);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .3f, .1f, .1f, .1f, .1f };
            tRecuadro.SpacingAfter = 30f;
            // tRecuadro.SpacingBefore = 30f;


            PdfPTable tRecuadro1 = new PdfPTable(5);
            tRecuadro1.WidthPercentage = 100;
            tRecuadro1.TotalWidth = page.Width - 90;
            float[] widthstRecuadro1 = new float[] { .3f, .1f, .1f, .1f, .1f };

            PdfPCell celd = new PdfPCell(new Phrase("\n\n\n\nCOOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp, letraTabla));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;
            tcab.AddCell(celd);

            PdfPCell celd1 = new PdfPCell(new Phrase("\n\nFecha: " + Convert.ToDateTime(FechaVence).ToString("dd") + " de " + Convert.ToDateTime(FechaVence).ToString("MMMM") + " de " + Convert.ToDateTime(FechaVence).ToString("yyyy"), letravalor));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_LEFT;
            celd1.Colspan = 3;
            tcab.AddCell(celd1);

            PdfPCell celd2 = new PdfPCell(new Phrase("\n\nSeñor (es) \n"
            + "A QUIEN INTERESE\n\n\n", letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
            celd2.Colspan = 3;
            tcab.AddCell(celd2);

            if (sOutMeses == "1")
            {
                PdfPCell celd3 = new PdfPCell(new Phrase("En atención a su pedido, emitimos a continuación el siguiente CERTIFICADO, sobre los saldos promedios del último mes que el socio en referencia mantiene con la COOPERATIVA DE AHORRO Y CRÉDITO " + ((objUsario)Session["usuarios"]).SNomEmp
             + objUse.SNomEmp + "\n\n", letravalor));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd3.Colspan = 3;
                tcab.AddCell(celd3);
            }
            else
            {
                PdfPCell celd3 = new PdfPCell(new Phrase("En atención a su pedido, emitimos a continuación el siguiente CERTIFICADO, sobre los saldos promedios de los último(s) " + sOutMeses + " mes(es) que el socio en referencia mantiene con la COOPERATIVA DE AHORRO Y CRÉDITO " + ((objUsario)Session["usuarios"]).SNomEmp
                + objUse.SNomEmp + "\n\n", letravalor));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd3.Colspan = 3;
                tcab.AddCell(celd3);
            }

            Doc.Add(tcab);

            if (ds.Tables[0].Rows.Count > 0)
            {

                PdfPCell celd4 = new PdfPCell(new Phrase("Titular : ", letraTabla));
                celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;

                PdfPCell celd5 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["TITULAR"].ToString(), letravalor));
                celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5.HorizontalAlignment = Element.ALIGN_JUSTIFIED;

                PdfPCell celd6 = new PdfPCell(new Phrase("C.I. : ", letraTabla));
                celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd6.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd7 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["IDENTIF_CEDULA"].ToString(), letravalor));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd8 = new PdfPCell(new Phrase("Nro. Socio: ", letraTabla));
                celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;

                PdfPCell celd9 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString(), letravalor));
                celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd9.Colspan = 3;

                PdfPCell celd10 = new PdfPCell(new Phrase("Oficina : ", letraTabla));
                celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd10.HorizontalAlignment = Element.ALIGN_JUSTIFIED;

                PdfPCell celd11 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["OFICINA"].ToString(), letravalor));
                celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd11.Colspan = 3;

                PdfPCell celd11a = new PdfPCell(new Phrase(" ", letravalor));
                celd11a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd11a.Colspan = 4;

                tpag1.AddCell(celd4);
                tpag1.AddCell(celd5);
                tpag1.AddCell(celd6);
                tpag1.AddCell(celd7);
                tpag1.AddCell(celd8);
                tpag1.AddCell(celd9);
                tpag1.AddCell(celd10);
                tpag1.AddCell(celd11);
                tpag1.AddCell(celd11a);

                Doc.Add(tpag1);
            }


            PdfPCell celTitCert = new PdfPCell(new Phrase("Producto", letravalor));
            celTitCert.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celTitCert.HorizontalAlignment = Element.ALIGN_CENTER;
            tTitCert.AddCell(celTitCert);

            PdfPCell celCuentaCer = new PdfPCell(new Phrase("# Cuenta", letravalor));
            celCuentaCer.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celCuentaCer.HorizontalAlignment = Element.ALIGN_CENTER;
            tTitCert.AddCell(celCuentaCer);

            PdfPCell celTitCert1 = new PdfPCell(new Phrase("F. Apertura", letravalor));
            celTitCert1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celTitCert1.HorizontalAlignment = Element.ALIGN_CENTER;
            tTitCert.AddCell(celTitCert1);

            PdfPCell celTitCert2 = new PdfPCell(new Phrase("Estado", letravalor));
            celTitCert2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celTitCert2.HorizontalAlignment = Element.ALIGN_CENTER;
            tTitCert.AddCell(celTitCert2);

            PdfPCell celTitCert3 = new PdfPCell(new Phrase("Num. Cifras", letravalor));
            celTitCert3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celTitCert3.HorizontalAlignment = Element.ALIGN_CENTER;
            tTitCert.AddCell(celTitCert3);

            PdfPCell celTitCert4 = new PdfPCell(new Phrase("Cifras", letravalor));
            celTitCert4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celTitCert4.HorizontalAlignment = Element.ALIGN_CENTER;
            tTitCert.AddCell(celTitCert4);

            PdfPCell celTitCert5 = new PdfPCell(new Phrase("Tipo", letravalor));
            celTitCert5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celTitCert5.HorizontalAlignment = Element.ALIGN_CENTER;
            tTitCert.AddCell(celTitCert5);


            Doc.Add(tTitCert);

            if (ds.Tables[1].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                {
                    PdfPCell celDetCert = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["DESCRIPCION_PRODUCTO"].ToString(), letravalor));
                    celDetCert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCert.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetCert.AddCell(celDetCert);

                    PdfPCell celDetCertCta = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["NUMERO_CUENTA"].ToString(), letravalor));
                    celDetCertCta.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCertCta.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetCert.AddCell(celDetCertCta);

                    PdfPCell celDetCert1 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[1].Rows[i]["FECHA_APERTURA"].ToString()).ToShortDateString(), letravalor));
                    celDetCert1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCert1.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetCert.AddCell(celDetCert1);

                    PdfPCell celDetCert2 = new PdfPCell(new Phrase(ds.Tables[1].Rows[0]["ESTADO_CUENTA"].ToString(), letravalor));
                    celDetCert2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCert2.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetCert.AddCell(celDetCert2);

                    PdfPCell celDetCert3 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["NUMERO_CIFRAS"].ToString(), letravalor));
                    celDetCert3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCert3.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetCert.AddCell(celDetCert3);

                    PdfPCell celDetCert4 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["CIFRAS"].ToString().PadRight(2, ' '), letravalor));
                    celDetCert4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCert4.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetCert.AddCell(celDetCert4);

                    if (ds.Tables[1].Rows[i]["TIPO_CUENTA"].ToString() == "PR")
                    {
                        PdfPCell celDetCert5 = new PdfPCell(new Phrase("TITULAR", letravalor));
                        celDetCert5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celDetCert5.HorizontalAlignment = Element.ALIGN_CENTER;
                        tDetCert.AddCell(celDetCert5);
                    }
                    else
                    {
                        if (ds.Tables[1].Rows[i]["TIPO_CUENTA"].ToString() == "ME" || ds.Tables[1].Rows[i]["TIPO_CUENTA"].ToString() == "RP")
                        {
                            PdfPCell celDetCert5 = new PdfPCell(new Phrase("REPRESENTANTE LEGAL", letravalor));
                            celDetCert5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celDetCert5.HorizontalAlignment = Element.ALIGN_CENTER;
                            tDetCert.AddCell(celDetCert5);
                        }
                        else
                        {
                            PdfPCell celDetCert5 = new PdfPCell(new Phrase(". ", letravalor));
                            celDetCert5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celDetCert5.HorizontalAlignment = Element.ALIGN_CENTER;
                            tDetCert.AddCell(celDetCert5);
                        }
                    }
                }

                PdfPCell celda = new PdfPCell((tDetCert));
                celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celda.HorizontalAlignment = Element.ALIGN_CENTER;
                celda.BorderWidth = 1f;
                celda.Colspan = 5;
                tRecuadro.AddCell(celda);

                Doc.Add(tRecuadro);
                if (ds.Tables[2].Rows.Count > 0)
                {
                    PdfPCell celTitCertDep = new PdfPCell(new Phrase("Producto", letravalor));
                    celTitCertDep.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celTitCertDep.HorizontalAlignment = Element.ALIGN_CENTER;
                    PdfPCell celTitCertDep1 = new PdfPCell(new Phrase("F. Captacion", letravalor));
                    celTitCertDep1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celTitCertDep1.HorizontalAlignment = Element.ALIGN_CENTER;
                    PdfPCell celTitCertDep2 = new PdfPCell(new Phrase("Estado", letravalor));
                    celTitCertDep2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celTitCertDep2.HorizontalAlignment = Element.ALIGN_CENTER;
                    PdfPCell celTitCertDep3 = new PdfPCell(new Phrase("Num. Cifras", letravalor));
                    celTitCertDep3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celTitCertDep3.HorizontalAlignment = Element.ALIGN_CENTER;
                    PdfPCell celTitCertDep4 = new PdfPCell(new Phrase("Cifras", letravalor));
                    celTitCertDep4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celTitCertDep4.HorizontalAlignment = Element.ALIGN_CENTER;

                    tTitCertDep.AddCell(celTitCertDep);
                    tTitCertDep.AddCell(celTitCertDep1);
                    tTitCertDep.AddCell(celTitCertDep2);
                    tTitCertDep.AddCell(celTitCertDep3);
                    tTitCertDep.AddCell(celTitCertDep4);

                    Doc.Add(tTitCertDep);
                }

                if (ds.Tables[2].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                    {

                        PdfPCell celDetCertDep = new PdfPCell(new Phrase(ds.Tables[2].Rows[i]["DESC_PRODUCTO"].ToString(), letravalor));
                        celDetCertDep.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celDetCertDep.HorizontalAlignment = Element.ALIGN_LEFT;
                        PdfPCell celDetCertDep1 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[2].Rows[i]["FECHA_CAPTACION"].ToString()).ToShortDateString(), letravalor));
                        celDetCertDep1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celDetCertDep1.HorizontalAlignment = Element.ALIGN_CENTER;
                        PdfPCell celDetCertDep2 = new PdfPCell(new Phrase(ds.Tables[2].Rows[i]["ESTADO"].ToString(), letravalor));
                        celDetCertDep2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celDetCertDep2.HorizontalAlignment = Element.ALIGN_CENTER;
                        PdfPCell celDetCertDep3 = new PdfPCell(new Phrase(ds.Tables[2].Rows[i]["NUMERO_CIFRAS"].ToString(), letravalor));
                        celDetCertDep3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celDetCertDep3.HorizontalAlignment = Element.ALIGN_CENTER;
                        PdfPCell celDetCertDep4 = new PdfPCell(new Phrase(ds.Tables[2].Rows[i]["CIFRAS"].ToString(), letravalor));
                        celDetCertDep4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celDetCertDep4.HorizontalAlignment = Element.ALIGN_LEFT;

                        tDetCertDep.AddCell(celDetCertDep);
                        tDetCertDep.AddCell(celDetCertDep1);
                        tDetCertDep.AddCell(celDetCertDep2);
                        tDetCertDep.AddCell(celDetCertDep3);
                        tDetCertDep.AddCell(celDetCertDep4);
                    }

                    PdfPCell celda1 = new PdfPCell((tDetCertDep));
                    celda1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celda1.HorizontalAlignment = Element.ALIGN_CENTER;
                    celda1.BorderWidth = 1f;
                    celda1.Colspan = 5;
                    tRecuadro1.AddCell(celda1);

                    Doc.Add(tRecuadro1);

                }

                PdfPCell celd12 = new PdfPCell(new Phrase("\n\n\n\nEste documento es de caracter informativo, y es estrictamente confidencial. "
                + "Se le otorga a petición expresa del socio. No implica para la Cooperativa de Ahorro y Crédito "
                + objUse.SNomEmp + ", ni para sus funcionarios, ningun tipo de garantia, ni de responsabilidad.\n\n\n\n\n\n\n", letravalor));
                celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd12.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd12.Colspan = 3;

                PdfPCell celd13 = new PdfPCell(new Phrase("Atentamente\n\n"
                + "Cooperativa de Ahorro y Crédito " + objUse.SNomEmp + "\n\n\n\n\n\n\n", letravalor));
                celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd13.HorizontalAlignment = Element.ALIGN_CENTER;
                celd13.Colspan = 3;

                tpag2.AddCell(celd12);
                tpag2.AddCell(celd13);

                Doc.Add(tpag2);

                PdfPCell celd7 = new PdfPCell(new Phrase("\nRealizado por: " + objUse.SNomApe, letraFirmas));
                celd7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd7.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd8 = new PdfPCell(new Phrase("\nFecha: " + FechaVence, letraFirmas));
                celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd9 = new PdfPCell(new Phrase("\nFirma:             ", letraFirmas));
                celd9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd9.HorizontalAlignment = Element.ALIGN_LEFT;

                tpag3.AddCell(celd7);
                tpag3.AddCell(celd8);
                tpag3.AddCell(celd9);
                Doc.Add(tpag3);

                Doc.NewPage();

                #region Comprobante

                Font letraCompTit = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
                Font letraCompDat = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.NORMAL);

                string sPv_Error = "";
                DataSet dsComprobante = (new clsCaja((objGeneral)Session["servidor"])).DatosTransacciones(((objUsario)Session["usuarios"]).SCodigoEmp, "1",
                                                           "1", sNumCuenta, sNumMovimiento, sFechaImpresion,
                                                           out sPv_Error, out sError);


                PdfPTable tTComprobante = new PdfPTable(3);
                tTComprobante.WidthPercentage = 100;
                tTComprobante.HorizontalAlignment = 0;
                float[] widthstTComprobante = new float[] { .1f, .3f, .1f };
                tTComprobante.SetWidths(widthstTComprobante);



                PdfPCell celComp = new PdfPCell(new Phrase("                  NOTA DE DEBITO POR CERTIFICACIONES\n\n"
                + "Oficina: " + objUse.SNomAge, letraCompTit));
                celComp.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp.Colspan = 3;
                tTComprobante.AddCell(celComp);

                PdfPCell celComp1 = new PdfPCell(new Phrase("Cuenta: ", letraCompTit));
                celComp1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp1.HorizontalAlignment = Element.ALIGN_LEFT;
                tTComprobante.AddCell(celComp1);

                PdfPCell celComp2 = new PdfPCell(new Phrase(" 0000" + dsComprobante.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString(), letraCompDat));
                celComp2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp2.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp2.Colspan = 2;
                tTComprobante.AddCell(celComp2);

                PdfPCell celComp3 = new PdfPCell(new Phrase("Socio: ", letraCompTit));
                celComp3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp3.HorizontalAlignment = Element.ALIGN_LEFT;
                tTComprobante.AddCell(celComp3);

                PdfPCell celComp4 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString(), letraCompDat));
                celComp4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp4.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp4.Colspan = 2;
                tTComprobante.AddCell(celComp4);

                PdfPCell celComp5 = new PdfPCell(new Phrase("         Persona que Realiza la Transacción:", letraCompTit));
                celComp5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp5.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp5.Colspan = 3;
                //tTComprobante.AddCell(celComp5);

                PdfPCell celComp6 = new PdfPCell(new Phrase("Nombre: ", letraCompTit));
                celComp6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp6.HorizontalAlignment = Element.ALIGN_LEFT;
                //tTComprobante.AddCell(celComp6);

                PdfPCell celComp7 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["NOMBRE_REALIZA_TRANSA"].ToString(), letraCompDat));
                celComp7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp7.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp7.Colspan = 2;
                //tTComprobante.AddCell(celComp7);

                PdfPCell celComp8 = new PdfPCell(new Phrase("Cédula: ", letraCompTit));
                celComp8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp8.HorizontalAlignment = Element.ALIGN_LEFT;
                //tTComprobante.AddCell(celComp8);

                PdfPCell celComp9 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["CEDULA_REALIZA_TRANSA"].ToString(), letraCompDat));
                celComp9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp9.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp9.Colspan = 2;
                //tTComprobante.AddCell(celComp9);

                PdfPCell celComp10 = new PdfPCell(new Phrase("Transaccion: ", letraCompTit));
                celComp10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp10.HorizontalAlignment = Element.ALIGN_LEFT;
                tTComprobante.AddCell(celComp10);

                PdfPCell celComp11 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["CODIGO_CONCEPTO"].ToString() + "  " + dsComprobante.Tables[0].Rows[0]["DESC_CONCEPTO_TN"].ToString(), letraCompDat));
                celComp11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp11.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp11.Colspan = 2;
                tTComprobante.AddCell(celComp11);

                PdfPCell celComp12 = new PdfPCell(new Phrase("Comprobante #: ", letraCompTit));
                celComp12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp12.HorizontalAlignment = Element.ALIGN_LEFT;
                tTComprobante.AddCell(celComp12);

                PdfPCell celComp13 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_NUMERO_COMPROB"].ToString(), letraCompDat));
                celComp13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp13.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp13.Colspan = 2;
                tTComprobante.AddCell(celComp13);

                PdfPCell celComp14 = new PdfPCell(new Phrase("Codigo Movimiento: ", letraCompTit));
                celComp14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp14.HorizontalAlignment = Element.ALIGN_LEFT;
                tTComprobante.AddCell(celComp14);

                PdfPCell celComp15 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["CODIGO_MOVIMIENTO"].ToString(), letraCompDat));
                celComp15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp15.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp15.Colspan = 2;
                tTComprobante.AddCell(celComp15);

                PdfPCell celComp16 = new PdfPCell(new Phrase("Fecha/Hora: ", letraCompTit));
                celComp16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp16.HorizontalAlignment = Element.ALIGN_LEFT;
                tTComprobante.AddCell(celComp16);

                PdfPCell celComp17 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_FECHA_TRANSA"].ToString(), letraCompDat));
                celComp17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp17.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp17.Colspan = 2;
                tTComprobante.AddCell(celComp17);

                PdfPCell celComp18 = new PdfPCell(new Phrase("Efectivo: ", letraCompTit));
                celComp18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp18.HorizontalAlignment = Element.ALIGN_LEFT;
                tTComprobante.AddCell(celComp18);

                PdfPCell celComp19 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_TOTAL_EFEC"].ToString(), letraCompDat));
                celComp19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp19.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp19.Colspan = 2;
                tTComprobante.AddCell(celComp19);

                PdfPCell celComp20 = new PdfPCell(new Phrase("Cheques: ", letraCompTit));
                celComp20.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp20.HorizontalAlignment = Element.ALIGN_LEFT;
                tTComprobante.AddCell(celComp20);

                PdfPCell celComp21 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_TOTAL_CHEQ"].ToString(), letraCompDat));
                celComp21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp21.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp21.Colspan = 2;
                tTComprobante.AddCell(celComp21);

                PdfPCell celComp22 = new PdfPCell(new Phrase("Total: ", letraCompTit));
                celComp22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp22.HorizontalAlignment = Element.ALIGN_LEFT;
                tTComprobante.AddCell(celComp22);

                PdfPCell celComp23 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_TOTAL_TRANSA"].ToString(), letraCompDat));
                celComp23.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp23.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp23.Colspan = 2;
                tTComprobante.AddCell(celComp23);

                PdfPCell celComp24 = new PdfPCell(new Phrase("Observac: ", letraCompTit));
                celComp24.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp24.HorizontalAlignment = Element.ALIGN_LEFT;
                tTComprobante.AddCell(celComp24);

                PdfPCell celComp25 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_OBSERVAC"].ToString(), letraCompDat));
                celComp25.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp25.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp25.Colspan = 2;
                tTComprobante.AddCell(celComp25);

                PdfPCell celComp26 = new PdfPCell(new Phrase("Usuario: ", letraCompTit));
                celComp26.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp26.HorizontalAlignment = Element.ALIGN_LEFT;
                tTComprobante.AddCell(celComp26);

                PdfPCell celComp27 = new PdfPCell(new Phrase(objUse.SNomApe + "\n\n\n\n", letraCompDat));
                celComp27.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp27.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp27.Colspan = 2;
                tTComprobante.AddCell(celComp27);

                PdfPCell celComp28 = new PdfPCell(new Phrase("           ____________________________________\n"
                + "                " + dsComprobante.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString(), letraCompTit));
                celComp28.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celComp28.HorizontalAlignment = Element.ALIGN_LEFT;
                celComp28.Colspan = 3;
                tTComprobante.AddCell(celComp28);

                Doc.Add(tTComprobante);

                #endregion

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

                //Response.Redirect("~/CertificadoSocios.aspx");
            }
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRESION CERTIFICADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRESION CERTIFICADO REVISE " + ex.Message);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    private void ReImprimirPdfCredito(string sFechaImpresion, string sNumMovimiento, string sNumCuenta)
    {
        DataSet ds = null;
        DataSet dsCredIndMora = null;
        string sPV_Error;
        string sMensajeCredito = "";
        string sMensajeCredito1 = "";
        string sDiasMora = "";

        try
        {
            string sExisteCred, sExisteCredIndirecto, sMoroso;
            string FechaVence = Convert.ToDateTime(sFechaImpresion).ToString("dd/MM/yyyy");
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\CopiaCertSocioCredito_" + sIP + ".pdf";

            string sPatrimonio;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            /*ds = ((new clsCaja(objGen)).CertificadoCuentaCreditos(txtCodSocio.Text, out sExisteCred, out sExisteCredIndirecto, out sMoroso, out sPV_Error, out sError));
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CERTIFICADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CERTIFICADOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }*/

            string sPv_Error = "";
            DataSet dsComprobante = (new clsCaja((objGeneral)Session["servidor"])).DatosTransacciones(((objUsario)Session["usuarios"]).SCodigoEmp, "1",
                                                       "1", sNumCuenta, sNumMovimiento, sFechaImpresion,
                                                       out sPv_Error, out sError);
            try
            {
                ds = ((new clsCaja(objGen)).CertificadoCuentaCreditos(txtCodSocio.Text, out sExisteCred, out sExisteCredIndirecto, out sMoroso, out sPV_Error, out sError));
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        if (ds.Tables[0].Rows.Count == 0)
                        {
                            OKMessageBox1.ShowMessage("El Socio no tiene cuentas activas...", "CREDITO");
                            return;
                        }

                        if ((int.Parse(sExisteCred) == 0) && (int.Parse(sExisteCredIndirecto) == 0))
                        {
                            {
                                sMensajeCredito = ", quien a la fecha no mantiene obligaciones directas, ni obligaciones indirectas con nuestra institución.";
                            }

                        }

                        if ((int.Parse(sExisteCred) > 0) && (int.Parse(sExisteCredIndirecto) == 0)) // si tiene credito y no garantias
                        {
                            if (sMoroso == "S")
                            {
                                OKMessageBox1.ShowMessage("El socio tiene cuotas pendientes de pago, no se puede generar el certificado de Credito.");
                                return;
                            }
                            else
                            {
                                sMensajeCredito = ", quien a la fecha se encuentra al día en sus obligaciones directas, no mantiene obligaciones indirectas con nuestra institución.";
                            }
                        }

                        if ((int.Parse(sExisteCred) == 0) && (int.Parse(sExisteCredIndirecto) > 0))
                        {
                            if (sMoroso == "S")
                            {
                                OKMessageBox1.ShowMessage("El socio mantiene obligaciones indirectas vencidas con nuestra Institución.", "CREDITO");
                                return;
                            }
                            else
                            {
                                sMensajeCredito = ", quien a la fecha no mantiene obligaciones directas ,se encuentra al día en sus obligaciones Indirectas, con nuestra institución.";

                            }

                        }
                        if ((int.Parse(sExisteCred) > 0) && (int.Parse(sExisteCredIndirecto) > 0))
                        {
                            if (sMoroso == "S")
                            {
                                OKMessageBox1.ShowMessage("El socio tiene cuotas pendientes de pago o creditos garantizados tiene cuotas pendientes de pago, no se puede generar el certificado de Credito.");
                                return;
                            }
                            else
                            {

                                dsCredIndMora = ((new clsInformacion(objGen)).CargarDatosSql("select * "
                                                              + "from (select "
                                                                      + "(select sum(v.DIASMORACAL) from cred_garantias_fiduciarias f, cred_creditos c, cred_tabla_amortiza_variable v "
                                                                      + "where  numero_id=s.mcli_numero_id "
                                                                      + "and f.numero_credito=c.numero_credito "
                                                                      + "and f.numero_credito=v.numero_credito "
                                                                      + "and c.estado_cred in ('L') "
                                                                      + "and v.estadocal='P')"
                                                              + "from socios s where codigo_socio = " + txtCodSocio.Text + ")", out sError));


                                if (dsCredIndMora.Tables[0].Rows.Count != 0)
                                {
                                    sDiasMora = dsCredIndMora.Tables[0].Rows[0][0].ToString().Trim();
                                }

                                if (int.Parse(sDiasMora) > 0)
                                {
                                    OKMessageBox1.ShowMessage("El socio mantiene obligaciones indirectas vencidas con nuestra Institución.", "CREDITO");
                                    return;
                                }
                                else
                                {
                                    sMensajeCredito = ", quien a la fecha se encuentra al día en sus obligaciones Directas e Indirectas, con nuestra Institución.";
                                }
                            }

                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : DATOS CUENTA ACTIVA CREDITO");
                        return;
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : DATOS CUENTA ACTIVA CREDITO");
                    return;
                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : DATOS CUENTA ACTIVA CREDITO");
                return;
            }
            clsTexto t = new clsTexto();

            //--------------INICIO PDF----------------

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(45, 40, 45, 18);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();
            //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)

            // MARCAS DE AGUA pedido por Patricia Ñauta 21/11/2024
            float pageHeight = Doc.PageSize.Height;
            float pageWidth = Doc.PageSize.Width;
            string imagePath = @"C:\server\FinancieroCore\imagenes\CREA1.png";
            string pieImagePath = @"C:\server\FinancieroCore\imagenes\pie_logo.png";
            Image watermarkImage = Image.GetInstance(imagePath);
            Image pieWatermarkImage = Image.GetInstance(pieImagePath);

            float scaleWidth = pageWidth;
            float scaleHeight = (watermarkImage.Height / watermarkImage.Width) * scaleWidth;
            float pieScaleWidth = pageWidth;
            float pieScaleHeight = (pieWatermarkImage.Height / pieWatermarkImage.Width) * pieScaleWidth;

            watermarkImage.ScaleToFit(scaleWidth, scaleHeight);
            pieWatermarkImage.ScaleToFit(pieScaleWidth, pieScaleHeight);

            PdfGState gs = new PdfGState();
            gs.FillOpacity = 0.3f;
            PdfGState pieGs = new PdfGState();
            pieGs.FillOpacity = 0.3f;

            PdfContentByte contentByte = writer.DirectContentUnder;
            contentByte.SaveState();
            contentByte.SetGState(gs);
            PdfContentByte contentBytePie = writer.DirectContentUnder;
            contentBytePie.SaveState();
            contentBytePie.SetGState(pieGs);

            float xPosition = (pageWidth - watermarkImage.ScaledWidth) / 2;
            float yPosition = pageHeight - watermarkImage.ScaledHeight;
            float pieXPosition = (pageWidth - pieWatermarkImage.ScaledWidth) / 2;
            float pieYPosition = 0;

            watermarkImage.SetAbsolutePosition(xPosition, yPosition);
            contentByte.AddImage(watermarkImage);
            pieWatermarkImage.SetAbsolutePosition(pieXPosition, pieYPosition);
            contentBytePie.AddImage(pieWatermarkImage);

            contentByte.RestoreState();
            contentBytePie.RestoreState();

            //fin MARCA DE AGUA

            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD);
            Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
            Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL);
            Font letraTitulo = FontFactory.GetFont(FontFactory.HELVETICA, 12, Font.BOLD);

            PdfPTable tfinf = new PdfPTable(8);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tfinf.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tfinf.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
            tfinf.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tfinf.HorizontalAlignment = 0;
            float[] widths = new float[] { .1f, .2f, .1f, .1f, .1f, .1f, .1f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tfinf.SetWidths(widths);                            //Agregamos los anchos a nuestra tabla

            PdfPTable tcab = new PdfPTable(3);
            tcab.WidthPercentage = 100;
            tcab.TotalWidth = page.Width - 90;
            tcab.LockedWidth = true;
            tcab.HorizontalAlignment = 0;
            float[] widthsCab = new float[] { .3f, .5f, .3f };
            tcab.SetWidths(widthsCab);
            tcab.SpacingBefore = 10f;

            PdfPTable tpag1 = new PdfPTable(4);
            tpag1.WidthPercentage = 100;
            tpag1.HorizontalAlignment = 0;
            float[] widthstpag1 = new float[] { .1f, .3f, .1f, .1f };
            tpag1.SetWidths(widthstpag1);

            PdfPTable tpag2 = new PdfPTable(3);
            tpag2.WidthPercentage = 100;
            tpag2.HorizontalAlignment = 0;
            float[] widthstpag2 = new float[] { .1f, .2f, .1f };
            tpag2.SetWidths(widthstpag2);

            PdfPTable tpag3 = new PdfPTable(3);
            tpag3.WidthPercentage = 90;
            tpag3.HorizontalAlignment = 0;
            float[] widthstpag3 = new float[] { .4f, .2f, .3f };
            tpag3.SetWidths(widthstpag3);

            PdfPTable tTitCert = new PdfPTable(5);
            tTitCert.WidthPercentage = 100;
            tTitCert.TotalWidth = page.Width - 90;
            tTitCert.HorizontalAlignment = 0;
            float[] widthstTitCert = new float[] { 0.25f, .1f, 0.18f, .1f, .1f };
            tTitCert.SetWidths(widthstTitCert);

            PdfPTable tDetCert = new PdfPTable(5);
            tDetCert.WidthPercentage = 100;
            tDetCert.TotalWidth = page.Width - 90;
            tDetCert.HorizontalAlignment = 0;
            float[] widthstDetCert = new float[] { 0.25f, .1f, 0.18f, .1f, .1f };
            tDetCert.SetWidths(widthstDetCert);
            // tDetCert.SpacingAfter = 10f;

            PdfPTable tRecuadro = new PdfPTable(5);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .3f, .1f, .1f, .1f, .1f };

            PdfPCell celd = new PdfPCell(new Phrase("\n\n\n\nCOOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp, letraTabla));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;



            PdfPCell celd1 = new PdfPCell(new Phrase("\n\n\n\n C E R T I F I C O \n\n\n"
            + "\n\n\n\n", letraTitulo));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_CENTER;
            celd1.Colspan = 3;

            PdfPCell celd2 = new PdfPCell(new Phrase("Que el (la) Sr (ra). " + txtNomSocio.Text + " portador(a) de la cédula de identidad "
            + " Nro. " + lblCedula.Text + ", es socio(a) de esta Cooperativa desde "
            + Convert.ToDateTime(dsComprobante.Tables[0].Rows[0]["fecha_apertura_cuenta"].ToString()).ToString("dd")
            + " de " + Convert.ToDateTime(dsComprobante.Tables[0].Rows[0]["fecha_apertura_cuenta"].ToString()).ToString("MMMM")
            + " de " + Convert.ToDateTime(dsComprobante.Tables[0].Rows[0]["fecha_apertura_cuenta"].ToString()).ToString("yyyy") + ", manteniendo una cuenta de ahorros ACTIVA, "
            + "designada con el Nro. " + dsComprobante.Tables[0].Rows[0]["cuenta_ahorros"].ToString() + sMensajeCredito, letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2.Colspan = 3;

            PdfPCell celd3 = new PdfPCell(new Phrase("\nPD.: Cualquier alteración  en el presente, deja anulado este certificado. El (la) interesado (da) "
            + "puede hacer uso como a bien tuviere, sin responsabilidad, ni garantía de la COAC CREA LTDA., ni para ninguno de sus funcionarios.", letravalor));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd3.Colspan = 3;

            PdfPCell celd4 = new PdfPCell(new Phrase("\n\nFecha: " + Convert.ToDateTime(FechaVence).ToString("dd") + " de " + Convert.ToDateTime(FechaVence).ToString("MMMM") + " de " + Convert.ToDateTime(FechaVence).ToString("yyyy"), letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_RIGHT;
            celd4.Colspan = 3;

            tcab.AddCell(celd);
            tcab.AddCell(celd1);
            tcab.AddCell(celd2);
            tcab.AddCell(celd3);
            tcab.AddCell(celd4);

            Doc.Add(tcab);


            PdfPCell celd5 = new PdfPCell(new Phrase("\n\n\n\nAtentamente,\n\n"
            + "COOPERATIVISMO, AHORRO\n" + "PENSANDO EN EL FUTURO\n\n\n\n\n\n", letravalor));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_CENTER;
            celd5.Colspan = 3;

            PdfPCell celd6 = new PdfPCell(new Phrase("___________________________________\n\n"
            + "Cooperativa de Ahorro y Crédito " + objUse.SNomEmp + "\n\n\n\n", letravalor));
            celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd6.HorizontalAlignment = Element.ALIGN_CENTER;
            celd6.Colspan = 3;

            tpag2.AddCell(celd5);
            tpag2.AddCell(celd6);
            Doc.Add(tpag2);

            PdfPCell celd7 = new PdfPCell(new Phrase("\nRealizado por: " + objUse.SNomApe, letraFirmas));
            celd7.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd7.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd8 = new PdfPCell(new Phrase("\nFecha: " + FechaVence, letraFirmas));
            celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd8.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd9 = new PdfPCell(new Phrase("\nFirma:             ", letraFirmas));
            celd9.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd9.HorizontalAlignment = Element.ALIGN_LEFT;

            tpag3.AddCell(celd7);
            tpag3.AddCell(celd8);
            tpag3.AddCell(celd9);
            Doc.Add(tpag3);


            Doc.NewPage();

            #region Comprobante

            Font letraCompTit = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
            Font letraCompDat = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.NORMAL);


            PdfPTable tTComprobante = new PdfPTable(3);
            tTComprobante.WidthPercentage = 100;
            tTComprobante.HorizontalAlignment = 0;
            float[] widthstTComprobante = new float[] { .1f, .3f, .1f };
            tTComprobante.SetWidths(widthstTComprobante);



            PdfPCell celComp = new PdfPCell(new Phrase("                  NOTA DE DEBITO POR CERTIFICACIONES\n\n"
            + "Oficina: " + objUse.SNomAge, letraCompTit));
            celComp.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp.Colspan = 3;
            tTComprobante.AddCell(celComp);

            PdfPCell celComp1 = new PdfPCell(new Phrase("Cuenta: ", letraCompTit));
            celComp1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp1.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp1);

            PdfPCell celComp2 = new PdfPCell(new Phrase(" 0000" + dsComprobante.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString(), letraCompDat));
            celComp2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp2.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp2.Colspan = 2;
            tTComprobante.AddCell(celComp2);

            PdfPCell celComp3 = new PdfPCell(new Phrase("Socio: ", letraCompTit));
            celComp3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp3.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp3);

            PdfPCell celComp4 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString(), letraCompDat));
            celComp4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp4.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp4.Colspan = 2;
            tTComprobante.AddCell(celComp4);

            PdfPCell celComp5 = new PdfPCell(new Phrase("         Persona que Realiza la Transacción:", letraCompTit));
            celComp5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp5.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp5.Colspan = 3;
            //tTComprobante.AddCell(celComp5);

            PdfPCell celComp6 = new PdfPCell(new Phrase("Nombre: ", letraCompTit));
            celComp6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp6.HorizontalAlignment = Element.ALIGN_LEFT;
            //tTComprobante.AddCell(celComp6);

            PdfPCell celComp7 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["NOMBRE_REALIZA_TRANSA"].ToString(), letraCompDat));
            celComp7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp7.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp7.Colspan = 2;
            //tTComprobante.AddCell(celComp7);

            PdfPCell celComp8 = new PdfPCell(new Phrase("Cédula: ", letraCompTit));
            celComp8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp8.HorizontalAlignment = Element.ALIGN_LEFT;
            //tTComprobante.AddCell(celComp8);

            PdfPCell celComp9 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["CEDULA_REALIZA_TRANSA"].ToString(), letraCompDat));
            celComp9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp9.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp9.Colspan = 2;
            //tTComprobante.AddCell(celComp9);

            PdfPCell celComp10 = new PdfPCell(new Phrase("Transaccion: ", letraCompTit));
            celComp10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp10.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp10);

            PdfPCell celComp11 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["CODIGO_CONCEPTO"].ToString() + "  " + dsComprobante.Tables[0].Rows[0]["DESC_CONCEPTO_TN"].ToString(), letraCompDat));
            celComp11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp11.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp11.Colspan = 2;
            tTComprobante.AddCell(celComp11);

            PdfPCell celComp12 = new PdfPCell(new Phrase("Comprobante #: ", letraCompTit));
            celComp12.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp12.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp12);

            PdfPCell celComp13 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_NUMERO_COMPROB"].ToString(), letraCompDat));
            celComp13.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp13.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp13.Colspan = 2;
            tTComprobante.AddCell(celComp13);

            PdfPCell celComp14 = new PdfPCell(new Phrase("Codigo Movimiento: ", letraCompTit));
            celComp14.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp14.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp14);

            PdfPCell celComp15 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["CODIGO_MOVIMIENTO"].ToString(), letraCompDat));
            celComp15.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp15.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp15.Colspan = 2;
            tTComprobante.AddCell(celComp15);

            PdfPCell celComp16 = new PdfPCell(new Phrase("Fecha/Hora: ", letraCompTit));
            celComp16.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp16.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp16);

            PdfPCell celComp17 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_FECHA_TRANSA"].ToString(), letraCompDat));
            celComp17.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp17.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp17.Colspan = 2;
            tTComprobante.AddCell(celComp17);

            PdfPCell celComp18 = new PdfPCell(new Phrase("Efectivo: ", letraCompTit));
            celComp18.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp18.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp18);

            PdfPCell celComp19 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_TOTAL_EFEC"].ToString(), letraCompDat));
            celComp19.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp19.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp19.Colspan = 2;
            tTComprobante.AddCell(celComp19);

            PdfPCell celComp20 = new PdfPCell(new Phrase("Cheques: ", letraCompTit));
            celComp20.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp20.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp20);

            PdfPCell celComp21 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_TOTAL_CHEQ"].ToString(), letraCompDat));
            celComp21.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp21.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp21.Colspan = 2;
            tTComprobante.AddCell(celComp21);

            PdfPCell celComp22 = new PdfPCell(new Phrase("Total: ", letraCompTit));
            celComp22.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp22.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp22);

            PdfPCell celComp23 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_TOTAL_TRANSA"].ToString(), letraCompDat));
            celComp23.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp23.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp23.Colspan = 2;
            tTComprobante.AddCell(celComp23);

            PdfPCell celComp24 = new PdfPCell(new Phrase("Observac: ", letraCompTit));
            celComp24.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp24.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp24);

            PdfPCell celComp25 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_OBSERVAC"].ToString(), letraCompDat));
            celComp25.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp25.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp25.Colspan = 2;
            tTComprobante.AddCell(celComp25);

            PdfPCell celComp26 = new PdfPCell(new Phrase("Usuario: ", letraCompTit));
            celComp26.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp26.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp26);

            PdfPCell celComp27 = new PdfPCell(new Phrase(objUse.SNomApe + "\n\n\n\n", letraCompDat));
            celComp27.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp27.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp27.Colspan = 2;
            tTComprobante.AddCell(celComp27);

            PdfPCell celComp28 = new PdfPCell(new Phrase("           ____________________________________\n"
            + "                " + dsComprobante.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString(), letraCompTit));
            celComp28.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp28.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp28.Colspan = 3;
            tTComprobante.AddCell(celComp28);

            Doc.Add(tTComprobante);

            #endregion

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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRESION CERTIFICADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRESION CERTIFICADO REVISE " + ex.Message);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void ReImprimirPdfCuentaActiva(string sFechaImpresion, string sNumMovimiento, string sNumCuenta)
    {
        DataSet ds = null;
        DataSet dsCredIndMora = null;
        string sPV_Error;
        string sMensajeCredito = "";
        string sMensajeCredito1 = "";
        string sDiasMora = "";

        try
        {
            string sExisteCred, sExisteCredIndirecto, sMoroso;
            string FechaVence = Convert.ToDateTime(sFechaImpresion).ToString("dd/MM/yyyy");
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\CopiaCertSocioCredito_" + sIP + ".pdf";

            string sPatrimonio;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            /*ds = ((new clsCaja(objGen)).CertificadoCuentaCreditos(txtCodSocio.Text, out sExisteCred, out sExisteCredIndirecto, out sMoroso, out sPV_Error, out sError));
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CERTIFICADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CERTIFICADOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }*/

            string sPv_Error = "";
            DataSet dsComprobante = (new clsCaja((objGeneral)Session["servidor"])).DatosTransacciones(((objUsario)Session["usuarios"]).SCodigoEmp, "1",
                                                       "1", sNumCuenta, sNumMovimiento, sFechaImpresion,
                                                       out sPv_Error, out sError);
            //try
            //{
            //    ds = ((new clsCaja(objGen)).CertificadoCuentaCreditos(txtCodSocio.Text, out sExisteCred, out sExisteCredIndirecto, out sMoroso, out sPV_Error, out sError));
            //    if (sError.Length == 0)
            //    {
            //        if (sPV_Error.Length == 0)
            //        {
            //            if (ds.Tables[0].Rows.Count == 0)
            //            {
            //                OKMessageBox1.ShowMessage("El Socio no tiene cuentas activas...", "CREDITO");
            //                return;
            //            }

            //            if ((int.Parse(sExisteCred) == 0) && (int.Parse(sExisteCredIndirecto) == 0))
            //            {
            //                {
            //                    sMensajeCredito = ", quien a la fecha no mantiene obligaciones directas, ni obligaciones indirectas con nuestra institución.";
            //                }

            //            }

            //            if ((int.Parse(sExisteCred) > 0) && (int.Parse(sExisteCredIndirecto) == 0)) // si tiene credito y no garantias
            //            {
            //                if (sMoroso == "S")
            //                {
            //                    OKMessageBox1.ShowMessage("El socio tiene cuotas pendientes de pago, no se puede generar el certificado de Credito.");
            //                    return;
            //                }
            //                else
            //                {
            //                    sMensajeCredito = ", quien a la fecha se encuentra al día en sus obligaciones directas, no mantiene obligaciones indirectas con nuestra institución.";
            //                }
            //            }

            //            if ((int.Parse(sExisteCred) == 0) && (int.Parse(sExisteCredIndirecto) > 0))
            //            {
            //                if (sMoroso == "S")
            //                {
            //                    OKMessageBox1.ShowMessage("El socio mantiene obligaciones indirectas vencidas con nuestra Institución.", "CREDITO");
            //                    return;
            //                }
            //                else
            //                {
            //                    sMensajeCredito = ", quien a la fecha no mantiene obligaciones directas ,se encuentra al día en sus obligaciones Indirectas, con nuestra institución.";

            //                }

            //            }
            //            if ((int.Parse(sExisteCred) > 0) && (int.Parse(sExisteCredIndirecto) > 0))
            //            {
            //                if (sMoroso == "S")
            //                {
            //                    OKMessageBox1.ShowMessage("El socio tiene cuotas pendientes de pago o creditos garantizados tiene cuotas pendientes de pago, no se puede generar el certificado de Credito.");
            //                    return;
            //                }
            //                else
            //                {

            //                    dsCredIndMora = ((new clsInformacion(objGen)).CargarDatosSql("select * "
            //                                                  + "from (select "
            //                                                          + "(select sum(v.DIASMORACAL) from cred_garantias_fiduciarias f, cred_creditos c, cred_tabla_amortiza_variable v "
            //                                                          + "where  numero_id=s.mcli_numero_id "
            //                                                          + "and f.numero_credito=c.numero_credito "
            //                                                          + "and f.numero_credito=v.numero_credito "
            //                                                          + "and c.estado_cred in ('L') "
            //                                                          + "and v.estadocal='P')"
            //                                                  + "from socios s where codigo_socio = " + txtCodSocio.Text + ")", out sError));


            //                    if (dsCredIndMora.Tables[0].Rows.Count != 0)
            //                    {
            //                        sDiasMora = dsCredIndMora.Tables[0].Rows[0][0].ToString().Trim();
            //                    }

            //                    if (int.Parse(sDiasMora) > 0)
            //                    {
            //                        OKMessageBox1.ShowMessage("El socio mantiene obligaciones indirectas vencidas con nuestra Institución.", "CREDITO");
            //                        return;
            //                    }
            //                    else
            //                    {
            //                        sMensajeCredito = ", quien a la fecha se encuentra al día en sus obligaciones Directas e Indirectas, con nuestra Institución.";
            //                    }
            //                }

            //            }
            //        }
            //        else
            //        {
            //            OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : DATOS CUENTA ACTIVA CREDITO");
            //            return;
            //        }
            //    }
            //    else
            //    {
            //        OKMessageBox1.ShowMessage(sError, "ERROR : DATOS CUENTA ACTIVA CREDITO");
            //        return;
            //    }
            //}
            //catch (Exception ex)
            //{
            //    OKMessageBox1.ShowMessage("" + ex, "Exception : DATOS CUENTA ACTIVA CREDITO");
            //    return;
            //}
            clsTexto t = new clsTexto();

            //--------------INICIO PDF----------------

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(45, 40, 45, 18);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();
            //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)

            // MARCAS DE AGUA pedido por Patricia Ñauta 21/11/2024
            float pageHeight = Doc.PageSize.Height;
            float pageWidth = Doc.PageSize.Width;
            string imagePath = @"C:\server\FinancieroCore\imagenes\CREA1.png";
            string pieImagePath = @"C:\server\FinancieroCore\imagenes\pie_logo.png";
            Image watermarkImage = Image.GetInstance(imagePath);
            Image pieWatermarkImage = Image.GetInstance(pieImagePath);

            float scaleWidth = pageWidth;
            float scaleHeight = (watermarkImage.Height / watermarkImage.Width) * scaleWidth;
            float pieScaleWidth = pageWidth;
            float pieScaleHeight = (pieWatermarkImage.Height / pieWatermarkImage.Width) * pieScaleWidth;

            watermarkImage.ScaleToFit(scaleWidth, scaleHeight);
            pieWatermarkImage.ScaleToFit(pieScaleWidth, pieScaleHeight);

            PdfGState gs = new PdfGState();
            gs.FillOpacity = 0.3f;
            PdfGState pieGs = new PdfGState();
            pieGs.FillOpacity = 0.3f;

            PdfContentByte contentByte = writer.DirectContentUnder;
            contentByte.SaveState();
            contentByte.SetGState(gs);
            PdfContentByte contentBytePie = writer.DirectContentUnder;
            contentBytePie.SaveState();
            contentBytePie.SetGState(pieGs);

            float xPosition = (pageWidth - watermarkImage.ScaledWidth) / 2;
            float yPosition = pageHeight - watermarkImage.ScaledHeight;
            float pieXPosition = (pageWidth - pieWatermarkImage.ScaledWidth) / 2;
            float pieYPosition = 0;

            watermarkImage.SetAbsolutePosition(xPosition, yPosition);
            contentByte.AddImage(watermarkImage);
            pieWatermarkImage.SetAbsolutePosition(pieXPosition, pieYPosition);
            contentBytePie.AddImage(pieWatermarkImage);

            contentByte.RestoreState();
            contentBytePie.RestoreState();

            //fin MARCA DE AGUA

            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD);
            Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
            Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL);
            Font letraTitulo = FontFactory.GetFont(FontFactory.HELVETICA, 12, Font.BOLD);

            PdfPTable tfinf = new PdfPTable(8);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tfinf.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tfinf.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
            tfinf.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tfinf.HorizontalAlignment = 0;
            float[] widths = new float[] { .1f, .2f, .1f, .1f, .1f, .1f, .1f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tfinf.SetWidths(widths);                            //Agregamos los anchos a nuestra tabla

            PdfPTable tcab = new PdfPTable(3);
            tcab.WidthPercentage = 100;
            tcab.TotalWidth = page.Width - 90;
            tcab.LockedWidth = true;
            tcab.HorizontalAlignment = 0;
            float[] widthsCab = new float[] { .3f, .5f, .3f };
            tcab.SetWidths(widthsCab);
            tcab.SpacingBefore = 10f;

            PdfPTable tpag1 = new PdfPTable(4);
            tpag1.WidthPercentage = 100;
            tpag1.HorizontalAlignment = 0;
            float[] widthstpag1 = new float[] { .1f, .3f, .1f, .1f };
            tpag1.SetWidths(widthstpag1);

            PdfPTable tpag2 = new PdfPTable(3);
            tpag2.WidthPercentage = 100;
            tpag2.HorizontalAlignment = 0;
            float[] widthstpag2 = new float[] { .1f, .2f, .1f };
            tpag2.SetWidths(widthstpag2);

            PdfPTable tpag3 = new PdfPTable(3);
            tpag3.WidthPercentage = 90;
            tpag3.HorizontalAlignment = 0;
            float[] widthstpag3 = new float[] { .4f, .2f, .3f };
            tpag3.SetWidths(widthstpag3);

            PdfPTable tTitCert = new PdfPTable(5);
            tTitCert.WidthPercentage = 100;
            tTitCert.TotalWidth = page.Width - 90;
            tTitCert.HorizontalAlignment = 0;
            float[] widthstTitCert = new float[] { 0.25f, .1f, 0.18f, .1f, .1f };
            tTitCert.SetWidths(widthstTitCert);

            PdfPTable tDetCert = new PdfPTable(5);
            tDetCert.WidthPercentage = 100;
            tDetCert.TotalWidth = page.Width - 90;
            tDetCert.HorizontalAlignment = 0;
            float[] widthstDetCert = new float[] { 0.25f, .1f, 0.18f, .1f, .1f };
            tDetCert.SetWidths(widthstDetCert);
            // tDetCert.SpacingAfter = 10f;

            PdfPTable tRecuadro = new PdfPTable(5);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .3f, .1f, .1f, .1f, .1f };

            PdfPCell celd = new PdfPCell(new Phrase("\n\n\n\nCOOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp, letraTabla));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;



            PdfPCell celd1 = new PdfPCell(new Phrase("\n\n\n\n C E R T I F I C O \n\n\n"
            + "\n\n\n\n", letraTitulo));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_CENTER;
            celd1.Colspan = 3;

            PdfPCell celd2 = new PdfPCell(new Phrase("Que el (la) Sr (ra). " + txtNomSocio.Text + " portador(a) de la cédula de identidad "
            + " Nro. " + lblCedula.Text + ", es socio(a) de esta Cooperativa desde "
            + Convert.ToDateTime(dsComprobante.Tables[0].Rows[0]["fecha_apertura_cuenta"].ToString()).ToString("dd")
            + " de " + Convert.ToDateTime(dsComprobante.Tables[0].Rows[0]["fecha_apertura_cuenta"].ToString()).ToString("MMMM")
            + " de " + Convert.ToDateTime(dsComprobante.Tables[0].Rows[0]["fecha_apertura_cuenta"].ToString()).ToString("yyyy") + ", manteniendo una cuenta de ahorros ACTIVA, "
            + "designada con el Nro. " + dsComprobante.Tables[0].Rows[0]["cuenta_ahorros"].ToString() + sMensajeCredito, letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2.Colspan = 3;

            PdfPCell celd3 = new PdfPCell(new Phrase("\nPD.: Cualquier alteración  en el presente, deja anulado este certificado. El (la) interesado (da) "
            + "puede hacer uso como a bien tuviere, sin responsabilidad, ni garantía de la COAC CREA LTDA., ni para ninguno de sus funcionarios.", letravalor));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd3.Colspan = 3;

            PdfPCell celd4 = new PdfPCell(new Phrase("\n\nFecha: " + Convert.ToDateTime(FechaVence).ToString("dd") + " de " + Convert.ToDateTime(FechaVence).ToString("MMMM") + " de " + Convert.ToDateTime(FechaVence).ToString("yyyy"), letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_RIGHT;
            celd4.Colspan = 3;

            tcab.AddCell(celd);
            tcab.AddCell(celd1);
            tcab.AddCell(celd2);
            tcab.AddCell(celd3);
            tcab.AddCell(celd4);

            Doc.Add(tcab);


            PdfPCell celd5 = new PdfPCell(new Phrase("\n\n\n\nAtentamente,\n\n"
            + "COOPERATIVISMO, AHORRO\n" + "PENSANDO EN EL FUTURO\n\n\n\n\n\n", letravalor));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_CENTER;
            celd5.Colspan = 3;

            PdfPCell celd6 = new PdfPCell(new Phrase("___________________________________\n\n"
            + "Cooperativa de Ahorro y Crédito " + objUse.SNomEmp + "\n\n\n\n", letravalor));
            celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd6.HorizontalAlignment = Element.ALIGN_CENTER;
            celd6.Colspan = 3;

            tpag2.AddCell(celd5);
            tpag2.AddCell(celd6);
            Doc.Add(tpag2);

            PdfPCell celd7 = new PdfPCell(new Phrase("\nRealizado por: " + objUse.SNomApe, letraFirmas));
            celd7.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd7.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd8 = new PdfPCell(new Phrase("\nFecha: " + FechaVence, letraFirmas));
            celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd8.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd9 = new PdfPCell(new Phrase("\nFirma:             ", letraFirmas));
            celd9.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd9.HorizontalAlignment = Element.ALIGN_LEFT;

            tpag3.AddCell(celd7);
            tpag3.AddCell(celd8);
            tpag3.AddCell(celd9);
            Doc.Add(tpag3);


            Doc.NewPage();

            #region Comprobante

            Font letraCompTit = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
            Font letraCompDat = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.NORMAL);


            PdfPTable tTComprobante = new PdfPTable(3);
            tTComprobante.WidthPercentage = 100;
            tTComprobante.HorizontalAlignment = 0;
            float[] widthstTComprobante = new float[] { .1f, .3f, .1f };
            tTComprobante.SetWidths(widthstTComprobante);



            PdfPCell celComp = new PdfPCell(new Phrase("                  NOTA DE DEBITO POR CERTIFICACIONES\n\n"
            + "Oficina: " + objUse.SNomAge, letraCompTit));
            celComp.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp.Colspan = 3;
            tTComprobante.AddCell(celComp);

            PdfPCell celComp1 = new PdfPCell(new Phrase("Cuenta: ", letraCompTit));
            celComp1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp1.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp1);

            PdfPCell celComp2 = new PdfPCell(new Phrase(" 0000" + dsComprobante.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString(), letraCompDat));
            celComp2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp2.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp2.Colspan = 2;
            tTComprobante.AddCell(celComp2);

            PdfPCell celComp3 = new PdfPCell(new Phrase("Socio: ", letraCompTit));
            celComp3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp3.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp3);

            PdfPCell celComp4 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString(), letraCompDat));
            celComp4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp4.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp4.Colspan = 2;
            tTComprobante.AddCell(celComp4);

            PdfPCell celComp5 = new PdfPCell(new Phrase("         Persona que Realiza la Transacción:", letraCompTit));
            celComp5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp5.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp5.Colspan = 3;
            //tTComprobante.AddCell(celComp5);

            PdfPCell celComp6 = new PdfPCell(new Phrase("Nombre: ", letraCompTit));
            celComp6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp6.HorizontalAlignment = Element.ALIGN_LEFT;
            //tTComprobante.AddCell(celComp6);

            PdfPCell celComp7 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["NOMBRE_REALIZA_TRANSA"].ToString(), letraCompDat));
            celComp7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp7.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp7.Colspan = 2;
            //tTComprobante.AddCell(celComp7);

            PdfPCell celComp8 = new PdfPCell(new Phrase("Cédula: ", letraCompTit));
            celComp8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp8.HorizontalAlignment = Element.ALIGN_LEFT;
            //tTComprobante.AddCell(celComp8);

            PdfPCell celComp9 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["CEDULA_REALIZA_TRANSA"].ToString(), letraCompDat));
            celComp9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp9.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp9.Colspan = 2;
            //tTComprobante.AddCell(celComp9);

            PdfPCell celComp10 = new PdfPCell(new Phrase("Transaccion: ", letraCompTit));
            celComp10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp10.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp10);

            PdfPCell celComp11 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["CODIGO_CONCEPTO"].ToString() + "  " + dsComprobante.Tables[0].Rows[0]["DESC_CONCEPTO_TN"].ToString(), letraCompDat));
            celComp11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp11.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp11.Colspan = 2;
            tTComprobante.AddCell(celComp11);

            PdfPCell celComp12 = new PdfPCell(new Phrase("Comprobante #: ", letraCompTit));
            celComp12.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp12.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp12);

            PdfPCell celComp13 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_NUMERO_COMPROB"].ToString(), letraCompDat));
            celComp13.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp13.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp13.Colspan = 2;
            tTComprobante.AddCell(celComp13);

            PdfPCell celComp14 = new PdfPCell(new Phrase("Codigo Movimiento: ", letraCompTit));
            celComp14.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp14.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp14);

            PdfPCell celComp15 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["CODIGO_MOVIMIENTO"].ToString(), letraCompDat));
            celComp15.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp15.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp15.Colspan = 2;
            tTComprobante.AddCell(celComp15);

            PdfPCell celComp16 = new PdfPCell(new Phrase("Fecha/Hora: ", letraCompTit));
            celComp16.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp16.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp16);

            PdfPCell celComp17 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_FECHA_TRANSA"].ToString(), letraCompDat));
            celComp17.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp17.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp17.Colspan = 2;
            tTComprobante.AddCell(celComp17);

            PdfPCell celComp18 = new PdfPCell(new Phrase("Efectivo: ", letraCompTit));
            celComp18.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp18.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp18);

            PdfPCell celComp19 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_TOTAL_EFEC"].ToString(), letraCompDat));
            celComp19.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp19.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp19.Colspan = 2;
            tTComprobante.AddCell(celComp19);

            PdfPCell celComp20 = new PdfPCell(new Phrase("Cheques: ", letraCompTit));
            celComp20.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp20.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp20);

            PdfPCell celComp21 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_TOTAL_CHEQ"].ToString(), letraCompDat));
            celComp21.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp21.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp21.Colspan = 2;
            tTComprobante.AddCell(celComp21);

            PdfPCell celComp22 = new PdfPCell(new Phrase("Total: ", letraCompTit));
            celComp22.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp22.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp22);

            PdfPCell celComp23 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_TOTAL_TRANSA"].ToString(), letraCompDat));
            celComp23.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp23.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp23.Colspan = 2;
            tTComprobante.AddCell(celComp23);

            PdfPCell celComp24 = new PdfPCell(new Phrase("Observac: ", letraCompTit));
            celComp24.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp24.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp24);

            PdfPCell celComp25 = new PdfPCell(new Phrase(dsComprobante.Tables[0].Rows[0]["MOVI_OBSERVAC"].ToString(), letraCompDat));
            celComp25.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp25.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp25.Colspan = 2;
            tTComprobante.AddCell(celComp25);

            PdfPCell celComp26 = new PdfPCell(new Phrase("Usuario: ", letraCompTit));
            celComp26.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp26.HorizontalAlignment = Element.ALIGN_LEFT;
            tTComprobante.AddCell(celComp26);

            PdfPCell celComp27 = new PdfPCell(new Phrase(objUse.SNomApe + "\n\n\n\n", letraCompDat));
            celComp27.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp27.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp27.Colspan = 2;
            tTComprobante.AddCell(celComp27);

            PdfPCell celComp28 = new PdfPCell(new Phrase("           ____________________________________\n"
            + "                " + dsComprobante.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString(), letraCompTit));
            celComp28.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celComp28.HorizontalAlignment = Element.ALIGN_LEFT;
            celComp28.Colspan = 3;
            tTComprobante.AddCell(celComp28);

            Doc.Add(tTComprobante);

            #endregion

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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRESION CERTIFICADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRESION CERTIFICADO REVISE " + ex.Message);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void ValidaActualizacionFormulario(out string sActFormulario)
    {
        sActFormulario = "";
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        string Mensaje;
        DataSet dt1 = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_RECUPERA_SOCIOS(txtCodSocio.Text, objUse.SCodigoEmp, out Mensaje, out sError);
        if (sError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sError, "ERROR: DATOS SOCIOS");
            return;
        }
        try
        {
            sActFormulario = dt1.Tables[0].Rows[0]["ACTUALIZA_FORMULARIO"].ToString();
        }
        catch
        {
            sActFormulario = "0";
        }
    }

    /*private void ValidaActualizacionCampos(string sCodigoSocio, out string sDatosPers)
    {
        sDatosPers = "";
        DataSet dsActDatosPers = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT vimacoop.f_validar_actualizacion_datos(" + sCodigoSocio + ") as act_datospers FROM dual", out sError));
        sDatosPers = dsActDatosPers.Tables[0].Rows[0]["act_datospers"].ToString();
    }*/

    private void ValidaActualizacionCampos(string sCodigoSocio, out string sDatosPers)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        var codUser = objUse.SCodigoUser;
        sDatosPers = "";
        DataSet dsActDatosPers = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT vimacoop.f_validar_actualizacion_datos(" + sCodigoSocio + "," + codUser + ") as act_datospers FROM dual", out sError));
        sDatosPers = dsActDatosPers.Tables[0].Rows[0]["act_datospers"].ToString();
    }

}
