using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosCredito;
using System.Net;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.IO;
using CapaDeValidacion;
using Image = iTextSharp.text.Image;
using Document = iTextSharp.text.Document;
using System.Runtime.Remoting;
//using System.Runtime.Remoting;
//using System.Data.SqlClient;
//using CapaDatosExtremeMediator.Modelos.MunicipioGualaceo;

public partial class Credito_CredAplazamientoCuotas : System.Web.UI.Page
{
    string sError, sPVError, sPV_Error, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CRED_ALIVIO_FINANCIERO";

    int aux = 0;
    r2d2 r = new r2d2();
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        OKMessageBoxGeneradoExitoso.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb2_OkButtonPressed);
        OKMessageBoxGuardadoExitoso.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb3_OkButtonPressed);
        if (!IsPostBack)
        {
            TabContainer1.ActiveTabIndex = 0;
        }
    }

    private void DevuelveDatosCreditos(string sNumeroCredito, out string sMensajeError, out string sEtiqueta)
    {
        string sError;

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        string pCuotaPend, pCuotaPendTotal, pFecCuotaPend, pCapitalPend, pTotalPendiente;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsInformacion(objGen)).devuelvePagosCuotasCreditos(objUse.SCodigoEmp, "1", txtNumeroCuenta.Text, sNumeroCredito,
                                                      out pCuotaPend, out pCuotaPendTotal, out pFecCuotaPend, out pCapitalPend, out pTotalPendiente, out sError);
            if (sError.Length == 0)
            {
                grdOriginal.DataSource = ds.Tables[0];
                grdOriginal.DataBind();

                grdAmortaC.DataSource = ds.Tables[1];
                grdAmortaC.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : DATOS ADICIONALES CREDITOS";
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

            sEtiqueta = "Exception : DATOS ADICIONALES CREDITOS";
            sMensajeError = "Ha ocurrido un error al momento de cargar los datos del crédito..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Nmero Linea: " + linea;
        }
    }

    private void sNumeroCuotasAplazamiento(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        int aux = 0;

        if (int.Parse(txtCutasDistr.Text) > int.Parse(lblNumeroCuotasPendiente.Text))
        {
            sMensajeError = "El número de cuotas ingresado es superior a las cuotas pendientes." + "<br>" +
                            "Cuotas Pendientes: " + lblNumeroCuotasPendiente.Text;
            return;
        }

        int[] regGRD = new int[int.Parse(lblNumeroCuotasPendiente.Text)];
        try
        {
            for (int i = 0; i < grdAmortaC.Rows.Count; i++)
            {
                if (((Label)grdAmortaC.Rows[i].FindControl("lblEstadoGRDTABCAL")).Text == "P")
                {
                    aux = i;
                    break;
                }
            }

            for (int i = 0; i < int.Parse(txtCutasDistr.Text); i++)
            {
                grdAmortaC.Rows[aux].BackColor = System.Drawing.Color.Yellow;

                aux++;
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

            sEtiqueta = "Exception : CUOTAS APLAZAMIENTO";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Nmero Linea: " + linea;
        }
    }

    protected void txtNumeroCuenta_TextChanged(object sender, EventArgs e)
    {
        string sPV_Error, sError;

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        string sMensajeriaCreditos;
        try
        {
            if (txtNumeroCuenta.Text.Trim().Length == 0)
            {
                txtNumeroCuenta.Text = "";
                txtCliente.Text = "Cuenta inválida";
                return;
            }

            string sNoCuenta = txtNumeroCuenta.Text;

            DataSet dt1 = ((new clsInformacion(objGen)).CargarDatosSql(@"select pe.numero_identificacion as MCLI_NUMERO_ID, 
                                                                                pe.codigo_persona as CODIGO_SOCIO,
                                                                                case when pe.codigo_tipo_persona = 1 then 
                                                                                 psn.apellido_paterno ||' '|| psn.apellido_materno ||' '|| psn.nombres 
                                                                                else 
                                                                                 opn.razon_social
                                                                                end nombre_socios
                                                                        FROM VIMACOOP.pers_personas pe
                                                                        left  join VIMACOOP.pers_personas_naturales psn on psn.codigo_persona=pe.codigo_persona
                                                                        left  join VIMACOOP.pers_personas_no_naturales opn on opn.codigo_persona=pe.codigo_persona
                                                                        where pe.codigo_persona =" + sNoCuenta, out sError));

            if (sError.Length == 0)
            {
                if (dt1.Tables[0].Rows.Count != 0)
                {
                    txtCliente.Text = dt1.Tables[0].Rows[0]["nombre_socios"].ToString().Trim();
                    txtId.Text = dt1.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
                }
                else
                {
                    OKMessageBox1.ShowMessage("El socio no existe.");
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : DATOS DEL SOCIO");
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de cargar los datos del socio..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Nmero Linea: " + linea, "Exception : DATOS DEL SOCIO");
            return;
        }

        try
        {
            DataSet dt2 = (new clsInformacion(objGen)).devuelveCreditos(objUse.SCodigoEmp, "1", txtNumeroCuenta.Text, "N",
                                                                        out sMensajeriaCreditos, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (sMensajeriaCreditos.Trim().Length > 0 && sMensajeriaCreditos.Trim() != "null")
                        OKMessageBox1.ShowMessage(sMensajeriaCreditos);

                    grdCreditos.DataSource = dt2.Tables[0];
                    grdCreditos.DataBind();

                    lblNumeroCredito.Text = null;

                    grdAmortaC.DataSource = "";
                    grdAmortaC.DataBind();

                    grdOriginal.DataSource = "";
                    grdOriginal.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : CRÉDITOS DEL SOCIO");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : CRÉDITOS DEL SOCIO");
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de cargar los créditos del socio..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Nmero Linea: " + linea, "Exception : CRÉDITOS DEL SOCIO");
        }
    }

    protected void grdCreditos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "selecc")
        {
            try
            {
                btnGuardar.Visible = false;
                string sMensajeError, sEtiqueta, sOUTNumeroCuotas, sOUTCuotDistr, sOUTIniFin, sPV_Error, sError;

                for (int i = 0; i < grdCreditos.Rows.Count; i++)
                    grdCreditos.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdCreditos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumeroCredito.Text = ((Label)grdCreditos.Rows[rowNum].FindControl("lblNumeroCreditoGRDCRED")).Text;
                lblNumeroCuotasPendiente.Text = "";

                #region VALIDA SI YA REALIZO ALIVIO
                string impresion = "";

                //objUsario objUse = (objUsario)Session["usuarios"];
                //objGeneral objGen = (objGeneral)Session["servidor"];

                //DataSet dtDatos = ((new clsInformacion(objGen)).CargarDatosSql("select * from cred_creditos_alivio cv where cv.numero_credito="+ lblNumeroCredito.Text + " and trunc(cv.fecha_reprograma)+90 > trunc(sysdate) " + txtNumeroCuenta.Text, out sError));
                //if (dtDatos.Tables[0].Rows.Count != 0)
                //{
                //    OKMessageBox1.ShowMessage("Esta operción ya tiene un Alivio Financiero igente." + "<br>", "Información ");
                //    return;
                //}

                #endregion
                txtNumCuotasAplazamiento.Text = "3";

                DevuelveDatosCreditos(((Label)grdCreditos.Rows[rowNum].FindControl("lblNumeroCreditoGRDCRED")).Text, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                }

                grdTablaReprogramada.DataSource = null;
                grdTablaReprogramada.DataBind();

                DataSet ds = (new clsSolicitudCredito((objGeneral)Session["servidor"])).sConsultaTablasCuotas(lblNumeroCredito.Text, txtNumCuotasAplazamiento.Text.Length == 0 ? "0" : txtNumCuotasAplazamiento.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, "I", "0", ddlIntCuotas.Text, out sOUTNumeroCuotas, out sOUTCuotDistr, out sOUTIniFin, out sPV_Error, out sError); ;
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        if (ds.Tables[0].Rows.Count != 0)
                        {
                            if (sOUTNumeroCuotas != "0")
                            {
                                txtCutasDistr.Text = sOUTNumeroCuotas;
                                /*txtNumCuotasAplazamiento.Enabled = false;
                                btnGuardar.Enabled = false;
                                btnGenerar.Enabled = false;*/

                                grdTablaReprogramada.DataSource = ds.Tables[0];
                                grdTablaReprogramada.DataBind();
                            }
                            else
                            {
                                txtCutasDistr.Text = "";
                                txtCutasDistr.Enabled = true;
                                btnGuardar.Enabled = true;
                                btnGenerar.Enabled = true;
                            }
                        }
                        else
                        {
                            txtCutasDistr.Text = "";
                            txtCutasDistr.Enabled = true;
                            btnGuardar.Enabled = true;
                            btnGenerar.Enabled = true;
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : GENERAR");
                        return;
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : GENERAR");
                    return;
                }

                btnImprimir.Visible = true;
                btnImprimir.Text = "Imprimir Tabla Generada";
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de seleccionar el crédito." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : SELECCIONAR CRÉDITOS");
            }
        }
    }

    protected void btnAplazamiento_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        sNumeroCuotasAplazamiento(out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
        }
    }

    protected void grdAmortaC_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (((Label)e.Row.FindControl("lblEstadoGRDTABCAL")).Text == "P")
            {
                aux++;

                lblNumeroCuotasPendiente.Text = aux.ToString();

            }
        }
    }

    protected void btnGenerar_Click(object sender, EventArgs e)
    {
        if (txtCutasDistr.Text.Trim().Length == 0)
        {
            OKMessageBox1.ShowMessage("Debe de ingresar el numero de cuotas de aplazamiento", "Atención");
            return;
        }

        if (lblNumeroCredito.Text.Trim().Length == 0)
        {
            OKMessageBox1.ShowMessage("Debe de seleccionar el credito", "Atención");
            return;
        }

        if (txtNumCuotasAplazamiento.Text.Trim().Length == 0)
        {
            OKMessageBox1.ShowMessage("Debe seleccionar el periodo de gracia", "Atención");
            return;
        }



        string sOUTNumeroCuotas, sOUTCuotDistr, sOUTIniFin, sPV_Error, sError;

        try
        {
            DataSet ds = (new clsSolicitudCredito((objGeneral)Session["servidor"])).sConsultaTablasCuotas(lblNumeroCredito.Text, txtNumCuotasAplazamiento.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, "C", txtCutasDistr.Text, ddlIntCuotas.Text, out sOUTNumeroCuotas, out sOUTCuotDistr, out sOUTIniFin, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdTablaReprogramada.DataSource = ds.Tables[0];
                    grdTablaReprogramada.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : GENERAR");
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : GENERAR");
                return;
            }

            OKMessageBoxGeneradoExitoso.ShowMessage("Se ha generado la informacion correctamente", "Guardar");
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de generar la información." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Nmero Linea: " + linea, "Exception : GENERAR LA INFORMACIÓN");
        }

    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {

        if (txtCutasDistr.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que ingresar el número de cuotas.", "Atención");
            return;
        }

        if (lblNumeroCredito.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que seleccionar un crédito.", "Atención");
            return;
        }

        int numeroCuotas;
        if (int.TryParse(txtNumCuotasAplazamiento.Text, out numeroCuotas))
        {
            if (numeroCuotas < 1 || numeroCuotas > 6)
            {
                OKMessageBox1.ShowMessage("El número de periodos de gracia deben ser entre 1 y 6.", "Atención");
                return;
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Ingrese un número válido.", "Error");
        }

        SINOMessageBox1.ShowMessage("¿Está seguro de querer guardar la nueva tabla?", "Atención");
    }

    protected void txtCutasDistr_SelectedIndexChanged(object sender, EventArgs e)
    {
        // Obtener el valor seleccionado del DropDownList
        string numCuotas = txtNumCuotasAplazamiento.Text;

        // Variable para almacenar el valor a mostrar
        string displayValue = "";

        // Usar un switch para asignar el valor correspondiente
        switch (numCuotas)
        {
            case "1":
                displayValue = "30";
                break;
            case "2":
                displayValue = "60";
                break;
            case "3":
                displayValue = "90";
                break;
            case "4":
                displayValue = "120";
                break;
            case "5":
                displayValue = "150";
                break;
            case "6":
                displayValue = "180";
                break;
            default:
                displayValue = "Valor no válido";
                break;
        }

        // Actualizar la etiqueta con el valor correspondiente
        lblSelectedValue.Text = displayValue + " Días";
    }

    public class PDFFooter : PdfPageEventHelper
    {

        private readonly Image _headerImage;

        public PDFFooter(Image headerImage)
        {
            _headerImage = headerImage;
        }

        // This is the contentbyte object of the writer
        PdfContentByte cb, img;
        // we will put the final number of pages in a template
        PdfTemplate template, footerTemplate;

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
            //base.OnOpenDocument(writer, document);
            /*PdfPTable tabFot = new PdfPTable(new float[] { 1F });
            tabFot.SpacingAfter = 10F;
            PdfPCell cell;
            tabFot.TotalWidth = 300F;
            cell = new PdfPCell(new Phrase("Header"));
            tabFot.AddCell(cell);
            tabFot.WriteSelectedRows(0, -1, 150, document.Top, writer.DirectContent);*/

            try
            {
                PrintTime = DateTime.Now;
                bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                cb = writer.DirectContent;
                template = cb.CreateTemplate(30, 30);
                footerTemplate = cb.CreateTemplate(30, 30);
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
                HeaderTable.SetWidthPercentage(new float[] { 15, 15 }, pageSize);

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
                HeaderTable.WriteSelectedRows(0, -1, pageSize.GetLeft(20), pageSize.GetTop(10), cb);
            }


        }

        // write on end of each page
        int cont, suma;


        public override void OnEndPage(PdfWriter writer, Document Doc)
        {

            iTextSharp.text.Font baseFontNormal = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12f, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);
            iTextSharp.text.Font baseFontBig = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12f, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.BLACK);
            Phrase p1Header = new Phrase("Sample Header Here", baseFontNormal);

            r2d2 r = new r2d2();

            //******************NUMERACION  DE PAGINAS*************************
            base.OnEndPage(writer, Doc);
            int pageN = writer.PageNumber;
            String text = "Pagina " + pageN + " de ";
            float len = bf.GetWidthPoint(text, 8);
            Rectangle pageSize = Doc.PageSize;
            cb.SetRGBColorFill(100, 100, 100);
            cb.BeginText();
            cb.SetFontAndSize(bf, 8);
            cb.SetTextMatrix(pageSize.GetRight(100), pageSize.GetBottom(10));
            cb.ShowText(text);
            cb.EndText();
            cb.AddTemplate(template, pageSize.GetRight(100) + len, pageSize.GetBottom(10));

            // Obtiene el ancho de la página
            float pageWidth = Doc.PageSize.Width;

            // Calcula las coordenadas para centrar la imagen en el encabezado
            float imageWidth = _headerImage.Width - 230;
            float xPosition = (pageWidth - imageWidth) / 2;
            float yPosition = Doc.PageSize.Height - Doc.TopMargin + 10; // Posición en el encabezado

            // Coloca la imagen en la posición calculada
            _headerImage.SetAbsolutePosition(xPosition, yPosition);

            // Añade la imagen al contenido de la página
            cb.AddImage(_headerImage);


            //********************FIN NUMERACION DE PAGINA************************************

            //********************DATOS CABECERA**********************************************

            ///   PARA IMAGEN EN CABECERA
            //Rectangle page = Doc.PageSize;
            // Step 2 - create two column table;
            //PdfPTable head = new PdfPTable(1);
            //head.TotalWidth = page.Width / 8;




            // add header image; PdfPCell() overload sizes image to fit cell

            //*****PRODUCCION
            //PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\fond_logo.png"), true);

            //PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(@"C:\vimasistem\COOP_CREA_NET\financiero\imagenes\CreaLogo.png"), true); 
            //imghead.HorizontalAlignment = Element.ALIGN_RIGHT;

            //imghead.Border = Rectangle.NO_BORDER;
            //head.AddCell(imghead);

            // write (write) table to PDF document;
            // WriteSelectedRows() requires you to specify absolute position!
            //head.WriteSelectedRows(5, -1, page.Width / 8, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
            //head.WriteSelectedRows(0, -1,page.Width / 2 + 200, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);

            //*************************FIN DATOS CABECERA*********************************************

            //**** 
            //Add paging to footer 
            {
                cb.BeginText();
                cb.SetFontAndSize(bf, 10);
                cb.SetTextMatrix(Doc.PageSize.GetRight(320), Doc.PageSize.GetBottom(10));
                cb.EndText();
                // float lenfooter = bf.GetWidthPoint(text, 12);
                cb.AddTemplate(footerTemplate, Doc.PageSize.GetRight(320) + len, Doc.PageSize.GetBottom(10));

            }

            //Move the pointer and draw line to separate footer section from rest of page 
            cb.MoveTo(20, Doc.PageSize.GetBottom(20));
            cb.LineTo(Doc.PageSize.Width - 20, Doc.PageSize.GetBottom(20));
            cb.Stroke();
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

            //footerTemplate.BeginText();
            //footerTemplate.SetFontAndSize(bf, 12);
            //footerTemplate.SetTextMatrix(0, 0);
            //footerTemplate.ShowText((writer.PageNumber - 1).ToString());
            //footerTemplate.EndText();

        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {

        string sOUTNumeroCuotas, sOUTCuotDistr, sOUTIniFin, sPV_Error, sError;

        try
        {
            DataSet ds = (new clsSolicitudCredito((objGeneral)Session["servidor"])).sConsultaTablasCuotas(lblNumeroCredito.Text, txtNumCuotasAplazamiento.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, "G", txtCutasDistr.Text, ddlIntCuotas.Text, out sOUTNumeroCuotas, out sOUTCuotDistr, out sOUTIniFin, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdTablaReprogramada.DataSource = ds.Tables[0];
                    grdTablaReprogramada.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : GENERAR");
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : GENERAR");
                return;
            }


            OKMessageBoxGuardadoExitoso.ShowMessage("Se ha guardado exitosamente", "Atención");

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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de guardar la información." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Nmero Linea: " + linea, "Exception : GUARDAR");
        }
    }

    protected void btnImprimir_Click(object sender, EventArgs e)
    {
        string sOUTNumeroCuotas, sOUTCuotDistr, sOUTIniFin, sPV_Error, sError;
        string impresion = "";

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        DataSet dtDatos = ((new clsInformacion(objGen)).CargarDatosSql("select * from v_datos_socios  WHERE CODIGO_SOCIO=" + txtNumeroCuenta.Text, out sError));

        DataSet dti = (new clsSolicitudCredito(objGen)).DatosSocioImpPag(txtNumeroCuenta.Text, lblNumeroCredito.Text, objUse.SCodigoEmp, out sPVError, out sError);

        //----DATOS DEL CRÉDITO CODEUDOR
        DataSet dCod = ((new clsGarantias(objGen)).ComprobarCodeudor(lblNumeroCredito.Text, out sPVError, out sError));

        DataSet dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, usu_cargo cargo " +
                                                                            "from sifv_usuarios_sistema where  (codigo_sucursal  in (select v.codigo_sucursal from sifv_ventanillas_sucursales v " +
                                                                            "where v.codigo_ventanilla = " + objUse.SCodSuc + " union " +
                                                                            "select  " + objUse.SCodSuc + " codigo_ventanilla from dual ))   and trim(upper(usu_cargo))like  case when(select count(v.codigo_sucursal) " +
                                                                            "from sifv_ventanillas_sucursales v where v.codigo_ventanilla = " + objUse.SCodSuc + " ) > 0 then  '%JEFE DE VENTANILLA%'  else '%JEFE DE AGENCIA%'" +
                                                                            "end and estado = 'A'", out sError));
        if (sError.Length == 0)
        {
            if (dtJefeAge.Tables[0].Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No existe los datos del Jefe de Agencia o Jefe de Ventanilla.<br>" +
                                          "Sucursal: " + objUse.SCodSuc);
                return;
            }
        }
        else
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS JEFE DE AGENCIA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS JEFE DE AGENCIA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }


        if (btnImprimir.Text == "Imprimir Tabla Generada")
        {
            impresion = "I";
        }
        else
        {
            impresion = "C";
        }



        DataSet ds;
        try
        {
            ds = (new clsSolicitudCredito((objGeneral)Session["servidor"])).sConsultaTablasCuotas(lblNumeroCredito.Text, txtNumCuotasAplazamiento.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, impresion, txtCutasDistr.Text, ddlIntCuotas.Text, out sOUTNumeroCuotas, out sOUTCuotDistr, out sOUTIniFin, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : INFORMACIÓN");
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : INFORMACIÓN");
                return;
            }

            if (ds.Tables[0].Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No se ha encotrado ningun registro.");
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Nmero Linea: " + linea, "Exception : INFORMACIÓN");
            return;
        }

        try
        {
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string[] directories = Directory.GetDirectories(r.pathTemp + @"temp");

            // Contar el número de directorios
            int directoryCount = directories.Length + 1;


            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\Reprogramacion_" + directoryCount.ToString() + ".pdf";

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.SetMargins(50, 50, 100f, 50);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            //Doc.SetMargins(10.0f, 10.0f, 10.0f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));

            //Image footerImage = Image.GetInstance(r.pathTemp + @"\imagenes\fond_logo.png");
            //footerImage.ScaleToFit(500, 100); // Ajusta el tamaño de la imagen si es necesario

            // Añade el evento del pie de página
            //writer.PageEvent = new PDFFooter(footerImage);
            Doc.Open();

            Chunk Titulo = new Chunk("TABLA REPROGRAMADA", FontFactory.GetFont("Verdana", 12, Font.BOLD));
            Paragraph pTitulo3 = new Paragraph();
            pTitulo3.Alignment = Element.ALIGN_CENTER;
            pTitulo3.Add(Titulo);
            Doc.Add(pTitulo3);

            #region DATOS CABECERA
            try
            {
                Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);
                Font LetraSubt = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);

                PdfPTable DatosCab = new PdfPTable(4);
                DatosCab.WidthPercentage = 100;
                DatosCab.TotalWidth = page.Width - 90;
                DatosCab.LockedWidth = true;
                DatosCab.HorizontalAlignment = 0;
                float[] widthstDatCred = new float[] { .1f, .1f, .1f, .1f };
                DatosCab.SetWidths(widthstDatCred);
                DatosCab.SpacingBefore = 10f;

                //----
                PdfPCell celdC1 = new PdfPCell(new Phrase(("Socio:"), LetraSubt));
                celdC1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC1.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosCab.AddCell(celdC1);

                PdfPCell celdC2 = new PdfPCell(new Phrase((txtNumeroCuenta.Text + " " + txtCliente.Text), letravalor));
                celdC2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC2.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC2.Colspan = 3;
                DatosCab.AddCell(celdC2);
                //----

                //----
                PdfPCell celdC3 = new PdfPCell(new Phrase(("Número Crédito:"), LetraSubt));
                celdC3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC3.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosCab.AddCell(celdC3);

                PdfPCell celdC4 = new PdfPCell(new Phrase((lblNumeroCredito.Text), letravalor));
                celdC4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC4.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosCab.AddCell(celdC4);

                PdfPCell celdC5 = new PdfPCell(new Phrase(("Periodos aplazamiento:"), LetraSubt));
                celdC5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC5.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosCab.AddCell(celdC5);

                string periodosAplazamiento = impresion == "I" ? ds.Tables[0].Rows[0]["CUOTAS_DIFIERE"].ToString() : sOUTNumeroCuotas;


                PdfPCell celdC6 = new PdfPCell(new Phrase((periodosAplazamiento), letravalor));
                celdC6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC6.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosCab.AddCell(celdC6);
                //----


                //----
                PdfPCell celdC15 = new PdfPCell(new Phrase(("Fecha Reprograma:"), LetraSubt));
                celdC15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC15.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosCab.AddCell(celdC15);

                PdfPCell celdC16 = new PdfPCell(new Phrase((ds.Tables[0].Rows[0]["FECHA_REPROGRAMA"].ToString()), letravalor));
                celdC16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC16.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC16.Colspan = 3;
                DatosCab.AddCell(celdC16);

                Doc.Add(DatosCab);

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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Nmero Linea: " + linea, "Exception : DATOS CABECERA");
                return;
            }
            #endregion

            #region TABLA REPROGRAMADA
            try
            {
                Font letravalorTab = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
                Font LetraSubtTab = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);




                PdfPTable DatosTab = new PdfPTable(10);
                DatosTab.WidthPercentage = 100;
                DatosTab.TotalWidth = page.Width - 90;
                DatosTab.LockedWidth = true;
                DatosTab.HorizontalAlignment = 0;
                float[] widthstDatTab = new float[] { .06f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                DatosTab.SetWidths(widthstDatTab);
                DatosTab.SpacingBefore = 10f;
                //---

                //---
                PdfPCell celdCTC1 = new PdfPCell(new Phrase(("N°"), LetraSubtTab));
                celdCTC1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdCTC1.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTab.AddCell(celdCTC1);

                PdfPCell celdCT1 = new PdfPCell(new Phrase(("Fec.Ini"), LetraSubtTab));
                celdCT1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdCT1.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTab.AddCell(celdCT1);

                PdfPCell celdCTF1 = new PdfPCell(new Phrase(("Fec.Fin"), LetraSubtTab));
                celdCTF1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdCTF1.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTab.AddCell(celdCTF1);

                PdfPCell celdCT2 = new PdfPCell(new Phrase(("Saldo"), LetraSubtTab));
                celdCT2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdCT2.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTab.AddCell(celdCT2);

                PdfPCell celdCT3 = new PdfPCell(new Phrase(("Capital"), LetraSubtTab));
                celdCT3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdCT3.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTab.AddCell(celdCT3);

                PdfPCell celdCTS1 = new PdfPCell(new Phrase(("Días"), LetraSubtTab));
                celdCTS1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdCTS1.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTab.AddCell(celdCTS1);

                PdfPCell celdCTN1 = new PdfPCell(new Phrase(("Interés"), LetraSubtTab));
                celdCTN1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdCTN1.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTab.AddCell(celdCTN1);

                PdfPCell celdCT4 = new PdfPCell(new Phrase(("Int.Distrib."), LetraSubtTab));
                celdCT4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdCT4.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTab.AddCell(celdCT4);

                /*PdfPCell celdCTI4 = new PdfPCell(new Phrase(("Días Mora"), LetraSubtTab));
                celdCTI4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdCTI4.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTab.AddCell(celdCTI4);*/

                /*PdfPCell celdCTM4 = new PdfPCell(new Phrase(("Mora"), LetraSubtTab));
                celdCTM4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdCTM4.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTab.AddCell(celdCTM4);*/

                PdfPCell celdCTG4 = new PdfPCell(new Phrase(("Rubros"), LetraSubtTab));
                celdCTG4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdCTG4.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTab.AddCell(celdCTG4);

                PdfPCell celdCTR4 = new PdfPCell(new Phrase(("TOTAL"), LetraSubtTab));
                celdCTR4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdCTR4.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTab.AddCell(celdCTR4);

                Doc.Add(DatosTab);
                //---

                //---
                PdfPTable DatosTabDet = new PdfPTable(10);
                DatosTabDet.WidthPercentage = 100;
                DatosTabDet.TotalWidth = page.Width - 90;
                DatosTabDet.LockedWidth = true;
                DatosTabDet.HorizontalAlignment = 0;
                float[] widthstDatTabdet = new float[] { .06f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                DatosTabDet.SetWidths(widthstDatTabdet);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    PdfPCell celdCU1 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["ORDENCAL"].ToString()), letravalorTab));
                    celdCU1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdCU1.HorizontalAlignment = Element.ALIGN_LEFT;
                    DatosTabDet.AddCell(celdCU1);

                    PdfPCell celdCD1 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["fecinical"].ToString().Length == 0 ? "" : Convert.ToDateTime(ds.Tables[0].Rows[i]["fecinical"].ToString()).ToString("dd/MM/yyyy")), letravalorTab));
                    celdCD1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdCD1.HorizontalAlignment = Element.ALIGN_LEFT;
                    DatosTabDet.AddCell(celdCD1);

                    PdfPCell celdCDF1 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["fecfincal"].ToString().Length == 0 ? "" : Convert.ToDateTime(ds.Tables[0].Rows[i]["fecfincal"].ToString()).ToString("dd/MM/yyyy")), letravalorTab));
                    celdCDF1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdCDF1.HorizontalAlignment = Element.ALIGN_LEFT;
                    DatosTabDet.AddCell(celdCDF1);

                    PdfPCell celdCD2 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["SALDOCAL"].ToString()), letravalorTab));
                    celdCD2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdCD2.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DatosTabDet.AddCell(celdCD2);

                    PdfPCell celdCD3 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["CAPITALCAL"].ToString()), letravalorTab));
                    celdCD3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdCD3.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DatosTabDet.AddCell(celdCD3);

                    PdfPCell celdCD4 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["DIASINTCAL"].ToString()), letravalorTab));
                    celdCD4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdCD4.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DatosTabDet.AddCell(celdCD4);

                    PdfPCell celdCD5 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["INTERESCAL"].ToString()), letravalorTab));
                    celdCD5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdCD5.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DatosTabDet.AddCell(celdCD5);

                    PdfPCell celdCD6 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["INTERES_1"].ToString()), letravalorTab));
                    celdCD6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdCD6.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DatosTabDet.AddCell(celdCD6);

                    PdfPCell celdCD7 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["RUBROSCAL"].ToString()), letravalorTab));
                    celdCD7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdCD7.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DatosTabDet.AddCell(celdCD7);

                    PdfPCell celdCDG7 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["totalcal"].ToString()), letravalorTab));
                    celdCDG7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdCDG7.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DatosTabDet.AddCell(celdCDG7);
                }

                PdfPTable TabContainer = new PdfPTable(1);
                TabContainer.WidthPercentage = 100;
                TabContainer.TotalWidth = page.Width - 90;
                TabContainer.LockedWidth = true;
                TabContainer.HorizontalAlignment = 0;
                float[] widthstTabContainer = new float[] { .1f };
                TabContainer.SetWidths(widthstTabContainer);

                PdfPCell celdTC1 = new PdfPCell(DatosTabDet);
                celdTC1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdTC1.HorizontalAlignment = Element.ALIGN_CENTER;
                celdTC1.Padding = 1;
                TabContainer.AddCell(celdTC1);

                Doc.Add(TabContainer);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Nmero Linea: " + linea, "Exception : DATOS TABLA");
                return;
            }
            #endregion

            #region FIRMAS

            Font letravalorNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
            Font LetrafirmasNeg = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);

            string s = "";
            string sSocio = "";
            string sCedSocio = "";
            string nomConyug = "";
            string cedCon = "";
            string nomCodeud = "";
            string cedCodeud = "";

            if (dti.Tables[0].Rows.Count != 0)
            {
                s = dti.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Trim();
            }
            sSocio = "";
            sCedSocio = "";

            if (dtDatos.Tables[0].Rows.Count != 0)
            {
                sSocio = dtDatos.Tables[0].Rows[0]["APELLIDOS"].ToString().Trim() + " " +
                         dtDatos.Tables[0].Rows[0]["NOMBRES"].ToString().Trim();//
                sCedSocio = dtDatos.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString().Trim();
            }

            if (dti.Tables[0].Rows.Count != 0)
            {
                nomConyug = dti.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_CONYUGE"].ToString().Trim() + " " +
                            dti.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_CONYUGE"].ToString().Trim() + " " +
                            dti.Tables[0].Rows[0]["SING_NOMBRES_CONYUGE"].ToString().Trim();
                cedCon = dti.Tables[0].Rows[0]["SING_CEDULA_CONYUGE"].ToString().Trim();
            }

            bool tieneConyuge = false;
            bool sFirmaConyuge = false;
            bool tieneCodeudor = false;
            bool sFirmaCodeudor = false;

            if (s.Equals("1") || s.Equals("5"))
                tieneConyuge = true;

            if (dti.Tables[0].Rows.Count != 0)
            {
                if (dti.Tables[0].Rows[0]["FIRMA_CONYUGE_SOCIO"].ToString() == "S")//***VERIFICAMOS SI FIRMA EL CONYUGE DEL SOCIO
                    sFirmaConyuge = true;
            }

            if (dCod.Tables[0].Rows.Count != 0)
            {
                tieneCodeudor = true;
                sFirmaCodeudor = true;
                nomCodeud = dCod.Tables[0].Rows[0]["NOMBRE"].ToString();
                cedCodeud = dCod.Tables[0].Rows[0]["NUMERO_IDENTIFICACION"].ToString();
            }

            #region texto representante Legal

            PdfPTable tFirmasTextoj = new PdfPTable(2);
            tFirmasTextoj.WidthPercentage = 100;
            tFirmasTextoj.TotalWidth = page.Width - 90;
            tFirmasTextoj.HorizontalAlignment = 0;
            //float[] widthstChec1 = new float[] { .02f, .3f, .02f, .3f };
            float[] widthstFirmasTextoj = new float[] { .4f, .4f };
            tFirmasTextoj.SetWidths(widthstFirmasTextoj);
            tFirmasTextoj.SpacingAfter = 30f;
            tFirmasTextoj.SpacingBefore = 50f;

            PdfPCell celdT0x1 = new PdfPCell(new Phrase("SOLICITUD DE DIFERIMIENTO TEMPORAL Y EXTRAORDINARIO.\n\n\n", letravalorNormal));
            celdT0x1.HorizontalAlignment = Element.ALIGN_CENTER;
            celdT0x1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdT0x1.Colspan = 3;
            tFirmasTextoj.AddCell(celdT0x1);

            PdfPCell celdTx1 = new PdfPCell(new Phrase("Yo " + dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES1"].ToString() + " " + dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_REPRES1"].ToString() +
            " con cédula de identidad Nro. " + dtDatos.Tables[0].Rows[0]["REP1CED"].ToString() + " en calidad de (Gerente o Presidente) y representante legal de la empresa " +
            txtCliente.Text + " con Ruc Nro. " + txtId.Text + " socio activo de esta institución mantiene vigente la operación de crédito Nro. " + lblNumeroCredito.Text + ", en tal virtud y encontrándome dentro de " +
            "los lineamientos establecidos en la normativa legal vigente solicito conforme lo establecido en el decreto ejecutivo Nro. 444 de fecha 12 de noviembre de 2024 por el Presidente " +
            "de la República del Ecuador Daniel Noboa Azín, y en concordancia con el artículo 29 de la SECCIÓN VII.- MECANISMO EXTRAORDINARIO Y TEMPORAL DE ALIVIO FINANCIERO APLICABLE A LOS " +
            "SECTORES FINANCIEROS PÚBLICO Y PRIVADO de la CODIFICACIÓNES JUNTA POLÍTICA MONETARIA LIBRO PRIMERO TOMO VI acogerme al diferimiento temporal extraordinario de 90 días del crédito " +
            "referido.\n", letravalorNormal));
            celdTx1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdTx1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdTx1.Colspan = 2;
            tFirmasTextoj.AddCell(celdTx1);

            PdfPCell celdTx2 = new PdfPCell(new Phrase("Dejando expresa constancia de mi aceptación y sujeción a los términos y condiciones establecidos por parte de la Cooperativa CREA para " +
            "la ejecución de mi requerimiento, mismos que fueron debidamente socializados y sobre los cuales doy fe comprender en su totalidad.\n\n\n", letravalorNormal));
            celdTx2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdTx2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdTx2.Colspan = 2;
            tFirmasTextoj.AddCell(celdTx2);

            #endregion

            #region texto Apoderado

            PdfPTable tFirmasTextoAp = new PdfPTable(2);
            tFirmasTextoAp.WidthPercentage = 100;
            tFirmasTextoAp.TotalWidth = page.Width - 90;
            tFirmasTextoAp.HorizontalAlignment = 0;
            //float[] widthstChec1 = new float[] { .02f, .3f, .02f, .3f };
            float[] widthstFirmasTextoAp = new float[] { .4f, .4f };
            tFirmasTextoAp.SpacingAfter = 30f;
            tFirmasTextoAp.SpacingBefore = 50f;

            tFirmasTextoAp.SetWidths(widthstFirmasTextoAp);
            PdfPCell celdTx0Ap = new PdfPCell(new Phrase("SOLICITUD DE DIFERIMIENTO TEMPORAL Y EXTRAORDINARIO.\n\n\n", letravalorNormal));
            celdTx0Ap.HorizontalAlignment = Element.ALIGN_CENTER;
            celdTx0Ap.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdTx0Ap.Colspan = 3;
            tFirmasTextoAp.AddCell(celdTx0Ap);

            PdfPCell celdTx1Ap = new PdfPCell(new Phrase("Yo " + dtDatos.Tables[0].Rows[0]["APONOM"].ToString().ToUpper() + " con cédula de identidad Nro. " + dtDatos.Tables[0].Rows[0]["APONUMID"].ToString() +
            " en calidad de apoderado según poder que adjunto como habilitante del Sr (a) " + sSocio + " con cedula de identidad N° " + sCedSocio + " socio activo de esta institución mantengo " +
            "vigente la operación de crédito Nro. " + lblNumeroCredito.Text + ", en tal virtud y encontrándome dentro de los lineamientos establecidos en la " +
            "normativa legal vigente solicito conforme lo establecido en el decreto ejecutivo Nro. 444 de fecha 12 de noviembre de 2024 por el Presidente " +
            "de la República del Ecuador Daniel Noboa Azín, y en concordancia con el artículo 29 de la SECCIÓN VII.- MECANISMO EXTRAORDINARIO Y TEMPORAL DE ALIVIO FINANCIERO APLICABLE A LOS SECTORES " +
            "FINANCIEROS PÚBLICO Y PRIVADO de la CODIFICACIÓNES JUNTA POLÍTICA MONETARIA LIBRO PRIMERO TOMO VI acogerme al diferimiento temporal extraordinario de 90 días del crédito referido."
            , letravalorNormal));
            celdTx1Ap.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdTx1Ap.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdTx1Ap.Colspan = 2;
            tFirmasTextoAp.AddCell(celdTx1Ap);

            PdfPCell celdTx2Ap = new PdfPCell(new Phrase("Dejando expresa constancia de mi aceptación y sujeción a los términos y condiciones establecidos por parte de la Cooperativa CREA para la " +
            "ejecución de mi requerimiento, mismos que fueron debidamente socializados y sobre los cuales doy fe comprender en su totalidad.\n\n\n", letravalorNormal));
            celdTx2Ap.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdTx2Ap.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdTx2Ap.Colspan = 2;
            tFirmasTextoAp.AddCell(celdTx2);

            #endregion

            #region texto Sin Apoderado

            PdfPTable tFirmasTextoNr = new PdfPTable(2);
            tFirmasTextoNr.WidthPercentage = 100;
            tFirmasTextoNr.TotalWidth = page.Width - 90;
            tFirmasTextoNr.HorizontalAlignment = 0;
            //float[] widthstChec1 = new float[] { .02f, .3f, .02f, .3f };
            float[] widthstFirmasTextoNr = new float[] { .4f, .4f };
            tFirmasTextoNr.SetWidths(widthstFirmasTextoNr);
            tFirmasTextoNr.SpacingAfter = 30f;
            tFirmasTextoNr.SpacingBefore = 50f;

            PdfPCell celdTxNr0 = new PdfPCell(new Phrase("SOLICITUD DE DIFERIMIENTO TEMPORAL Y EXTRAORDINARIO.\n\n\n", letravalorNormal));
            celdTxNr0.HorizontalAlignment = Element.ALIGN_CENTER;
            celdTxNr0.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdTxNr0.Colspan = 3;
            tFirmasTextoNr.AddCell(celdTxNr0);

            PdfPCell celdTx1Nr = new PdfPCell(new Phrase("Yo " + sSocio.ToUpper() + " con cédula de identidad Nro. " + sCedSocio + " socio activo de esta institución mantengo vigente la operación de " +
            "crédito Nro. " + lblNumeroCredito.Text + ", en tal virtud y encontrándome dentro de los lineamientos establecidos en la normativa legal vigente solicito conforme lo establecido en el decreto ejecutivo Nro. 444 " +
            "de fecha 12 de noviembre de 2024 por el Presidente de la República del Ecuador Daniel Noboa Azín, y en concordancia con el artículo 29 de la SECCIÓN VII.- MECANISMO EXTRAORDINARIO Y " +
            "TEMPORAL DE ALIVIO FINANCIERO APLICABLE A LOS SECTORES FINANCIEROS PÚBLICO Y PRIVADO de la CODIFICACIÓNES JUNTA POLÍTICA MONETARIA LIBRO PRIMERO TOMO VI acogerme al diferimiento temporal " +
            "extraordinario de 90 días del crédito referido.\n"
            , letravalorNormal));
            celdTx1Nr.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdTx1Nr.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdTx1Nr.Colspan = 2;
            tFirmasTextoNr.AddCell(celdTx1Nr);

            PdfPCell celdTx2Nr = new PdfPCell(new Phrase("Dejando expresa constancia de mi aceptación y sujeción a los términos y condiciones establecidos por parte de la Cooperativa CREA para la ejecución " +
            "de mi requerimiento, mismos que fueron debidamente socializados y sobre los cuales doy fe comprender en su totalidad.\n\n\n", letravalorNormal));
            celdTx2Nr.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdTx2Nr.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdTx2Nr.Colspan = 2;
            tFirmasTextoNr.AddCell(celdTx2Nr);

            #endregion


            PdfPTable tFirmasP = new PdfPTable(2);
            tFirmasP.WidthPercentage = 100;
            tFirmasP.TotalWidth = page.Width - 90;
            tFirmasP.HorizontalAlignment = 0;
            //float[] widthstChec1 = new float[] { .02f, .3f, .02f, .3f };
            float[] widthstFirmasP = new float[] { .4f, .4f };
            tFirmasP.SetWidths(widthstFirmasP);

            PdfPTable tfrmasUsr = new PdfPTable(2);
            tfrmasUsr.WidthPercentage = 100;
            tfrmasUsr.TotalWidth = page.Width - 90;
            tfrmasUsr.HorizontalAlignment = 0;
            //float[] widthstChec1 = new float[] { .02f, .3f, .02f, .3f };
            float[] widthstfrmasUsr = new float[] { .4f, .4f };
            tfrmasUsr.SetWidths(widthstfrmasUsr);

            if (dtDatos.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString() == "1")
            {
                if (tieneConyuge && sFirmaConyuge)//****VALIDA SI TIENE Y FIRMA EL CONYUGE
                {
                    if (dtDatos.Tables[0].Rows[0]["APODERADO"].ToString() == "3")//--Si tiene apoderado
                    {
                        /*PdfPCell celd = new PdfPCell(new Phrase("       f.) __________________________________________\n"
                        + "APODERADO Y/O MANDATARIO: " + dtDatos.Tables[0].Rows[0]["APONOM"].ToString() + "\n"
                        + "CI:       " + dtDatos.Tables[0].Rows[0]["APONUMID"].ToString() + "\n"
                        + "Deudor: " + sSocio+ "\n"
                        + "CI:             " + sCedSocio, letravalorNormal));
                        celd.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celd.Colspan = 2;
                        tFirmasP.AddCell(celd);*/
                        PdfPCell celd = new PdfPCell(new Phrase("f.) __________________________________________\n"
                        + " " + dtDatos.Tables[0].Rows[0]["APONOM"].ToString() + "\n"
                        + "CI:       " + dtDatos.Tables[0].Rows[0]["APONUMID"].ToString() + "\n"
                        + " En calidad de apoderado de: " + "\n"
                        + " " + sSocio + "\n"
                        + "CI:       " + sCedSocio, letravalorNormal));
                        celd.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd.Colspan = 2;
                        tFirmasP.AddCell(celd);

                        /*  PdfPCell celd1 = new PdfPCell(new Phrase("            f.) __________________________________________\n\n"
                          + "Codeudor: " + nomConyug + "\n"
                          + "CI:            " + cedCon, letravalorNormal));
                          celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                          celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                          tFirmasP.AddCell(celd1);*/

                        Doc.Add(tFirmasTextoAp);
                        Doc.Add(tFirmasP);
                    }
                    else
                    {
                        /* PdfPCell celd = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                         + "Deudor: " + sSocio + "\n"
                         + "CI:      " + sCedSocio, letravalorNormal));
                         celd.HorizontalAlignment = Element.ALIGN_LEFT;
                         celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                         tFirmasP.AddCell(celd);

                         PdfPCell celd1 = new PdfPCell(new Phrase("            f.) __________________________________________\n\n"
                         + "Codeudor: " + nomConyug + "\n"
                         + "CI:            " + cedCon, letravalorNormal));
                         celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                         celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                         tFirmasP.AddCell(celd1);

                         Doc.Add(tFirmasTextoNr);
                         Doc.Add(tFirmasP);*/

                        PdfPCell celd = new PdfPCell(new Phrase("f.) __________________________________________\n\n"
                            + "Deudor: " + sSocio + "\n"
                            + "CI:       " + sCedSocio + "\n\n", letravalorNormal));
                        celd.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd.Colspan = 2;
                        tFirmasP.AddCell(celd);

                        Doc.Add(tFirmasTextoNr);
                        Doc.Add(tFirmasP);
                    }
                }
                else
                {

                    if (dtDatos.Tables[0].Rows[0]["APODERADO"].ToString() == "3")//--Si tiene apoderado
                    {
                        if (tieneCodeudor && sFirmaCodeudor)//--Si tiene codeudor
                        {
                            /*PdfPCell celd = new PdfPCell(new Phrase("f.) __________________________________________\n\n"
                            + "APODERADO Y/O MANDATARIO: " + dtDatos.Tables[0].Rows[0]["APONOM"].ToString() + "\n"
                            + "CI:       " + dtDatos.Tables[0].Rows[0]["APONUMID"].ToString() + "\n"
                            + "Deudor: " + sSocio  + "\n"
                            + "CI:       " + sCedSocio, letravalorNormal));
                            celd.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            tFirmasP.AddCell(celd);*/
                            PdfPCell celd = new PdfPCell(new Phrase("f.) __________________________________________\n\n"
                            + " " + dtDatos.Tables[0].Rows[0]["APONOM"].ToString() + "\n"
                            + "CI:       " + dtDatos.Tables[0].Rows[0]["APONUMID"].ToString() + "\n"
                            + " En calidad de apoderado de: " + "\n"
                            + " " + sSocio + "\n"
                            + "CI:       " + sCedSocio, letravalorNormal));
                            celd.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            tFirmasP.AddCell(celd);
                            //---

                            //---
                            /*  PdfPCell celd1 = new PdfPCell(new Phrase("f.) __________________________________________\n\n"
                              + "Codeudor: " + nomCodeud + "\n"
                              + "CI:            " + cedCodeud, letravalorNormal));
                              celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                              celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                              tFirmasP.AddCell(celd1);*/

                            Doc.Add(tFirmasTextoAp);
                            Doc.Add(tFirmasP);
                        }
                        else
                        {
                            /*PdfPCell celd = new PdfPCell(new Phrase("f.) __________________________________________\n\n"
                                + "APODERADO Y/O MANDATARIO: " + dtDatos.Tables[0].Rows[0]["APONOM"].ToString() + "\n"
                                + "CI:       " + dtDatos.Tables[0].Rows[0]["APONUMID"].ToString() + "\n"
                                + "Deudor: " + sSocio + "\n"
                                + "CI:       " + sCedSocio, letravalorNormal));*/
                            PdfPCell celd = new PdfPCell(new Phrase("f.) __________________________________________\n\n"
                            + " " + dtDatos.Tables[0].Rows[0]["APONOM"].ToString() + "\n"
                            + "CI:       " + dtDatos.Tables[0].Rows[0]["APONUMID"].ToString() + "\n"
                            + " En calidad de apoderado de: " + "\n"
                            + " " + sSocio + "\n"
                            + "CI:       " + sCedSocio, letravalorNormal));
                            celd.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd.Colspan = 2;
                            tFirmasP.AddCell(celd);

                            Doc.Add(tFirmasTextoAp);
                            Doc.Add(tFirmasP);
                        }
                    }
                    else
                    {
                        if (tieneCodeudor && sFirmaCodeudor)
                        {
                            PdfPCell celd = new PdfPCell(new Phrase("f.) __________________________________________\n\n"
                            + "Deudor: " + sSocio + "\n"
                            + "CI:       " + sCedSocio + "\n\n", letravalorNormal));
                            celd.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            tFirmasP.AddCell(celd);
                            //---

                            //---
                            /*PdfPCell celd1 = new PdfPCell(new Phrase("f.) __________________________________________\n\n"
                            + "Codeudor: " + nomCodeud + "\n"
                            + "CI:            " + cedCodeud, letravalorNormal));
                            celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            tFirmasP.AddCell(celd1);*/

                            Doc.Add(tFirmasTextoNr);
                            Doc.Add(tFirmasP);
                        }
                        else
                        {
                            PdfPCell celd = new PdfPCell(new Phrase("f.) __________________________________________\n\n"
                            + "Deudor: " + sSocio + "\n"
                            + "CI:       " + sCedSocio + "\n\n", letravalorNormal));
                            celd.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd.Colspan = 2;
                            tFirmasP.AddCell(celd);

                            Doc.Add(tFirmasTextoNr);
                            Doc.Add(tFirmasP);
                        }
                    }
                }
            }
            else
            {
                try
                {
                    PdfPCell celFirmSocRep1 = new PdfPCell(new Phrase("f.) __________________________________\n\n"
                    + "Deudor:    " + dtDatos.Tables[0].Rows[0]["MCLI_RAZON_SOCIAL"].ToString() + "\n"
                    , letravalorNormal));
                    celFirmSocRep1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celFirmSocRep1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celFirmSocRep1.Colspan = 2;
                    tFirmasP.AddCell(celFirmSocRep1);


                    if (dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES1"].ToString().Length <= 3)
                    {

                        OKMessageBox1.ShowMessage("Error nombre Representante Legal");
                        return;
                    }

                    if (dtDatos.Tables[0].Rows[0]["REP1CED"].ToString().Length <= 5)
                    {

                        OKMessageBox1.ShowMessage("Error Identificacion Representante Legal");
                        return;
                    }

                    PdfPCell celFirmSocRep2 = new PdfPCell(new Phrase("Representante Legal:    " + dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES1"].ToString() + " " + dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_REPRES1"].ToString() + "\n"
                    + "C.I.:    " + dtDatos.Tables[0].Rows[0]["REP1CED"].ToString() + "\n", letravalorNormal));
                    celFirmSocRep2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celFirmSocRep2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celFirmSocRep2.Colspan = 2;
                    tFirmasP.AddCell(celFirmSocRep2);

                    if (dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES2"].ToString().Length >= 5)
                    {
                        PdfPCell celFirmSocRep3 = new PdfPCell(new Phrase("Representante Legal 2:    " + dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES2"].ToString() + " " + dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_REPRES2"].ToString() + "\n"
                        + "C.I.:    " + dtDatos.Tables[0].Rows[0]["REP2CED"].ToString() + "\n", letravalorNormal));
                        celFirmSocRep3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celFirmSocRep3.HorizontalAlignment = Element.ALIGN_LEFT;
                        celFirmSocRep3.Colspan = 2;
                        tFirmasP.AddCell(celFirmSocRep3);
                    }

                    //tFirmasP.AddCell(celFirmSocRep1);
                    //tFirmasP.AddCell(celFirmSocRep2);

                    if (dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES2"].ToString().Length >= 5)
                    {
                        PdfPCell celFirmSocRep3 = new PdfPCell(new Phrase("Representante Legal 2:    " + dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES2"].ToString() + " " + dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_REPRES2"].ToString() + "\n"
                        + "C.I.:    " + dtDatos.Tables[0].Rows[0]["REP2CED"].ToString() + "\n", letravalorNormal));
                        celFirmSocRep3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celFirmSocRep3.HorizontalAlignment = Element.ALIGN_LEFT;
                        celFirmSocRep3.Colspan = 2;
                        tFirmasP.AddCell(celFirmSocRep3);
                    }

                    Doc.Add(tFirmasTextoj);
                    Doc.Add(tFirmasP);
                }
                catch (Exception ex)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACION REPRESENTANTE LEGAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACION REPRESENTANTE LEGAL");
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

            PdfPCell celdFirUsr1 = new PdfPCell(new Phrase("\n\n\n\n\n" + dtJefeAge.Tables[0].Rows[0]["nombre"].ToString() + "\n"
            + dtJefeAge.Tables[0].Rows[0]["cargo"].ToString() + "\nCooperativa CREA Ltda.", letravalorNormal));
            celdFirUsr1.HorizontalAlignment = Element.ALIGN_LEFT;
            celdFirUsr1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdFirUsr1.Colspan = 2;
            tfrmasUsr.AddCell(celdFirUsr1);
            Doc.Add(tfrmasUsr);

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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la tabla..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Nmero Linea: " + linea, "Exception : IMPRIMIR TABLA");
        }
    }

    void omb2_OkButtonPressed(object sender, EventArgs args)
    {
        btnGuardar.Visible = true;
        btnImprimir.Text = "Imprimir";
        btnImprimir.Visible = true;
    }

    void omb3_OkButtonPressed(object sender, EventArgs args)
    {
        btnImprimir.Visible = true;
        btnImprimir.Text = "Imprimir Tabla Generada";
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("CredAplazamientoCuotas.aspx");
    }

}