using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatosNomina;
using CapaDeValidacion;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using CapaDeDatos;
using System.Net;

public partial class Nomina_NomProcesoEncargoFunciones : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    r2d2 r = new r2d2();
    const string CODIGO_OPCION = "NOM_ENCARGO_FUNCIONES";

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }


        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            txtCodigoEmpOrigen.Enabled = false;
            txtCodigoEmpleadoEncargado.Enabled = false;

            TxtFechaInicial.Text = System.DateTime.Now.ToShortDateString();
            txtFechaFinal.Text = System.DateTime.Now.ToShortDateString();

            ListaEmpleados(out sMensajeError, out sEtiqueta);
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

            lblNumRegistroGRD.Text = "0";

            btnImprimir.Enabled = false;
        }
    }

    public void ListaEmpleados(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListaEmpleados(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlEmpleadoOrigen.DataValueField = "codigo_empleado";
                ddlEmpleadoOrigen.DataTextField = "nombres";
                ddlEmpleadoOrigen.DataSource = ds.Tables[0];
                ddlEmpleadoOrigen.DataBind();

                ddlEmpleadoOrigen_SelectedIndexChanged(null, null);

                ddlEmpleadoEncargado.DataValueField = "codigo_empleado";
                ddlEmpleadoEncargado.DataTextField = "nombres";
                ddlEmpleadoEncargado.DataSource = ds.Tables[0];
                ddlEmpleadoEncargado.DataBind();

                ddlEmpleadoEncargado_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTA EMPLEADOS";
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

            sEtiqueta = "Exception : LISTA EMPLEADOS";
            sMensajeError = "Ha ocurrido un error al momento de listar los empleados." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        String sNumeroSolicitudOUT;
        try
        {
            if (lblNumeroSolicitud.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede eliminar la información debido a que no existe número de solicitud ");
                return;
            }


            if ((new clsNomina((objGeneral)Session["servidor"])).GuardarEncargoFunciones(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                ((objUsario)Session["usuarios"]).SCodigoUser, lblNumeroSolicitud.Text, txtCodigoEmpOrigen.Text,
                                                                txtCodigoEmpleadoEncargado.Text, "01/01/1900", "01/01/1900", txtMotivo.Text, "ELIMINAR",
                                                                out sNumeroSolicitudOUT, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    lblNumeroSolicitud.Text = sNumeroSolicitudOUT;
                    OKMessageBox1.ShowMessage("La Información se elimino exitosamente...");
                }
                else
                {
                  
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELMINAR IMFORMACIÓN", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELMINAR IMFORMACIÓN");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELMINAR IMFORMACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELMINAR IMFORMACIÓN");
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELMINAR IMFORMACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELMINAR IMFORMACIÓN");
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
        Response.Redirect("NomProcesoEncargoFunciones.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sNumeroSolicitudOUT;

        try
        {
            if (ddlEmpleadoOrigen.SelectedValue.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del empleado origen...");
                return;
            }

            if (ddlEmpleadoEncargado.SelectedValue.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe del código del encargado...");
                return;
            }

            if (ddlEmpleadoOrigen.SelectedValue == ddlEmpleadoEncargado.SelectedValue)
            {
                OKMessageBox1.ShowMessage("EL encargado no puede ser el mismo empleado origen...");
                return;
            }

            string sValidaFecha = (new clsValidacion().ValidaFecha("2", TxtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError));
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, "VALIDA FECHAS");
                return;
            }

            if (txtMotivo.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el motivo...");
                return;
            }

            if ((new clsNomina((objGeneral)Session["servidor"])).GuardarEncargoFunciones(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                ((objUsario)Session["usuarios"]).SCodigoUser, lblNumeroSolicitud.Text, ddlEmpleadoOrigen.SelectedValue,
                                                                ddlEmpleadoEncargado.SelectedValue, TxtFechaInicial.Text, txtFechaFinal.Text, txtMotivo.Text, "GRABAR",
                                                                out sNumeroSolicitudOUT, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    lblNumeroSolicitud.Text = sNumeroSolicitudOUT;
                    OKMessageBox1.ShowMessage("La Información se guardo exitosamente...");
                    lblNumRegistroGRD.Text = "0";
                    btnImprimir.Enabled = true;
                }
                else
                {
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR IMFORMACIÓN", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR IMFORMACIÓN");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR IMFORMACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR IMFORMACIÓN");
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

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta seguro de eliminar la información?");
    }

    protected void ddlEmpleadoOrigen_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoEmpOrigen.Text = ddlEmpleadoOrigen.SelectedValue;
    }

    protected void ddlEmpleadoEncargado_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoEmpleadoEncargado.Text = ddlEmpleadoEncargado.SelectedValue;
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError = "";

        lblNumRegistroGRD.Text = "0";

        try
        {
            string sValidaFecha = (new clsValidacion().ValidaFecha("2", txtFechaInicialBusca.Text, txtFechaFinalBusca.Text, out sMensajeError));
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, "VALIDA FECHAS");
                return;
            }

            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListaEncargoFunciones(((objUsario)Session["usuarios"]).SCodigoEmp,TxtFechaInicial.Text,txtFechaFinal.Text, out sError);
            if (sError.Length == 0)
            {
                grdEncargoFunciones.DataSource = ds.Tables[0];
                grdEncargoFunciones.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdEncargoFunciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                grdEncargoFunciones.Rows[int.Parse(lblNumRegistroGRD.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                lblNumRegistroGRD.Text = rowNum.ToString();

                grdEncargoFunciones.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumeroSolicitud.Text = ((Label)grdEncargoFunciones.Rows[rowNum].FindControl("lblNumeroSolicitudGRDENCFUN")).Text;
                ddlEmpleadoOrigen.SelectedValue = ((Label)grdEncargoFunciones.Rows[rowNum].FindControl("lblCodigoEmpleadoGRDENCFUN")).Text;
                ddlEmpleadoOrigen_SelectedIndexChanged(null, null);
                ddlEmpleadoEncargado.SelectedValue = ((Label)grdEncargoFunciones.Rows[rowNum].FindControl("lblCodigoEmpleadoEncargoGRDENCFUN")).Text;
                ddlEmpleadoEncargado_SelectedIndexChanged(null, null);
                TxtFechaInicial.Text = ((Label)grdEncargoFunciones.Rows[rowNum].FindControl("lblFechaIncialGRDENCFUN")).Text;
                txtFechaFinal.Text = ((Label)grdEncargoFunciones.Rows[rowNum].FindControl("lblNumeroAutorizacionGRDFACTPENDLST")).Text;
                txtMotivo.Text = ((Label)grdEncargoFunciones.Rows[rowNum].FindControl("lblObservacionesGRDENCFUN")).Text;

                btnImprimir.Enabled = true;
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

           
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR INFORMACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR INFORMACIÓN");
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

            // write (write) table to PDF document;
            // WriteSelectedRows() requires you to specify absolute position!

            //--Centro
            //head.WriteSelectedRows(0, -1, page.Width - 330, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
            //---Derecha
            head.WriteSelectedRows(0, -1,page.Width / 2 + 200, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);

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
        try
        {
            if (lblNumeroSolicitud.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede imprimir debido a que no existe el número de solicitud...");
                return;
            }

            DataSet dsOrigen = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select * from sifv_usuarios_sistema where codigo_usuario=" + ddlEmpleadoOrigen.SelectedValue, out sError));
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : OBTENER DATOS USUARIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : OBTENER DATOS USUARIO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataSet dsDestino = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select * from sifv_usuarios_sistema where codigo_usuario=" + ddlEmpleadoEncargado.SelectedValue, out sError));
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : OBTENER DATOS USUARIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : OBTENER DATOS USUARIO");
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

            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\AccionDePersonal_" + sIP + ".pdf";

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            //Doc.SetMargins(10.0f, 10.0f, 10.0f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();
            Doc.Open();

            Chunk Titulo = new Chunk("ACCION DE PERSONAL N° 0"+ lblNumeroSolicitud.Text + " – "+System.DateTime.Now.ToString("yyyy")+" \n ENCARGO DE FUNCIONES", FontFactory.GetFont("Verdana", 12, Font.BOLD));
            Paragraph pTitulo3 = new Paragraph();
            pTitulo3.Alignment = Element.ALIGN_CENTER;
            pTitulo3.Add(Titulo);
            Doc.Add(pTitulo3);

            Chunk Lugar = new Chunk("Cuenca, " + System.DateTime.Now.ToString("dd") + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.ToString("yyyy") + "", FontFactory.GetFont("Verdana", 12, Font.NORMAL));
            Paragraph pLugar = new Paragraph();
            pLugar.Alignment = Element.ALIGN_RIGHT;
            pLugar.Add(Lugar);
            Doc.Add(pLugar);

            Chunk Encargado = new Chunk(ddlEmpleadoEncargado.SelectedItem.ToString().ToUpper() + "\n" + dsDestino.Tables[0].Rows[0]["USU_CARGO"].ToString().ToUpper() + "\n\n", FontFactory.GetFont("Verdana", 12, Font.BOLD));
            Paragraph pEncargado = new Paragraph();
            pEncargado.Alignment = Element.ALIGN_LEFT;
            pEncargado.Add(Encargado);
            Doc.Add(pEncargado);

            Chunk Contenido = new Chunk("Presente.-" + "\n\n" +
                                        "De mi consideración:" + "\n\n" +
                                        "Reciba un atento saludo y deseos de éxito en sus labores cotidianas.Además, me complace en comunicarle " +
                                        "que el día "+System.DateTime.Now.ToString("dd")+" de "+System.DateTime.Now.ToString("MMMM")+" de "+System.DateTime.Now.ToString("yyyy")+", ha sido designado en calidad de encargado " +
                                        "para la función de "+ dsOrigen.Tables[0].Rows[0]["USU_CARGO"].ToString().ToUpper() + ", en vista de su positiva trayectoria y valía profesional, " +
                                        "así como por su excelente preparación académica, desempeñado las funciones inherentes al cargo con eficiencia y responsabilidad." + "\n\n" +
                                        "El presente encargo se realiza de manera temporal."+ "\n\n" +
                                        "Éxitos en sus nuevas funciones."+"\n\n"+
                                        "Atentamente;" +"\n\n\n\n\n", FontFactory.GetFont("Verdana", 12, Font.NORMAL));
            Paragraph pContenido = new Paragraph();
            pContenido.Alignment = Element.ALIGN_JUSTIFIED;
            pContenido.Add(Contenido);
            Doc.Add(pContenido);

            Chunk Gerente = new Chunk("Eco. Patricia Pillacela C.", FontFactory.GetFont("Verdana", 12, Font.NORMAL));
            Paragraph pGerente = new Paragraph();
            pGerente.Alignment = Element.ALIGN_LEFT;
            pGerente.Add(Gerente);
            Doc.Add(pGerente);

            Chunk Gerente1 = new Chunk("GERENTE GENERAL CREA LTDA." +"\n\n", FontFactory.GetFont("Verdana", 12, Font.BOLD));
            Paragraph pGerente1 = new Paragraph();
            pGerente1.Alignment = Element.ALIGN_LEFT;
            pGerente1.Add(Gerente1);
            Doc.Add(pGerente1);

            Chunk Contenido2 = new Chunk("Yo, "+ ddlEmpleadoEncargado.SelectedItem.ToString().ToUpper() + " expreso mi más sentida gratitud hacia la Gerencia, " +
                                         "por haberme confiado en calidad de encargado, la función de "+ dsOrigen.Tables[0].Rows[0]["USU_CARGO"].ToString().ToUpper() + ",." +
                                         "Considero que la oportunidad brindada incentiva mi desarrollo profesional e incrementa mi capacidad para asumir nuevos retos, " +
                                         "al tiempo que acepto prestar mis servicios dentro de esta función con eficacia, eficiencia y efectividad. " +"\n\n" +
                                         "Atentamente;" + "\n\n\n\n\n", FontFactory.GetFont("Verdana", 12, Font.NORMAL));
            Paragraph pContenido2 = new Paragraph();
            pContenido2.Alignment = Element.ALIGN_JUSTIFIED;
            pContenido2.Add(Contenido2);
            Doc.Add(pContenido2);

            Chunk Firma1 = new Chunk(ddlEmpleadoEncargado.SelectedItem.ToString().ToUpper(), FontFactory.GetFont("Verdana", 12, Font.NORMAL));
            Paragraph pFirma1 = new Paragraph();
            pFirma1.Alignment = Element.ALIGN_LEFT;
            pFirma1.Add(Firma1);
            Doc.Add(pFirma1);

            Chunk Firma2 = new Chunk(dsDestino.Tables[0].Rows[0]["USU_CARGO"].ToString().ToUpper(), FontFactory.GetFont("Verdana", 12, Font.BOLD));
            Paragraph pFirma2 = new Paragraph();
            pFirma2.Alignment = Element.ALIGN_LEFT;
            pFirma2.Add(Firma2);
            Doc.Add(pFirma2);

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
}