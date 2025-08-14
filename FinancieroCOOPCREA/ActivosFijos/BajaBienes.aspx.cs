using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosActivosFijos;
using iTextSharp.text;
using System.Net;
using iTextSharp.text.pdf;
using System.IO;
using System.Diagnostics;
using CapaDeValidacion;
using System.ServiceModel.Security;

public partial class ActivosFijos_BajaBienes : System.Web.UI.Page
{
    string sError, sPVError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ACTFIJO_BAJA_BIENES";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            txtFecha.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            ListaBodegueros(out sMensajeError, out sEtiqueta);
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

            ListarSucursales();
            rblActivosBienesControl_SelectedIndexChanged(null, null);
        }
    }

    void ListaBodegueros(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaBodegueros(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlUsuarios.DataValueField = "CODIGO_USUARIO";
                    ddlUsuarios.DataTextField = "USU_NOMBRES";

                    ddlUsuarios.DataSource = ds.Tables[0];
                    ddlUsuarios.DataBind();

                    ddlUsuarios_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : BODEGUEROS";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : BODEGUEROS";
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

           

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BODEGUEROS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BODEGUEROS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListarSucursales()
    {
        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaSucursales(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlSucursales.DataValueField = "CODIGO_SUCURSAL";
                ddlSucursales.DataTextField = "DESCRIPCION";

                ddlSucursales.DataSource = ds.Tables[0];
                ddlSucursales.DataBind();

                ddlSucursales_SelectedIndexChanged(null, null);
            }
            else
            {
                

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR SUCURSALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR SUCURSALES");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR SUCURSALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR SUCURSALES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListaBienes()
    {
        string sPV_Error;

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).listaActivosBienesBaja(((objUsario)Session["usuarios"]).SCodigoEmp,rblActivosBienesControl.SelectedValue,out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdBajaBienes.DataSource = ds.Tables[0];
                    grdBajaBienes.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR BAJA DE BIENES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR BAJA DE BIENES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR BAJA DE BIENES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR BAJA DE BIENES");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR BAJA DE BIENES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR BAJA DE BIENES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargaBienesBaja()
    {
        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).CargaListaBienesBajas(((objUsario)Session["usuarios"]).SCodigoEmp, lblNumDocumento.Text, out sError, out sPVError);
            if (sError.Length == 0)
            {
                grdBienes.DataSource = ds.Tables[1];
                grdBienes.DataBind();
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR BIENES BAJA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR BIENES BAJA");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR BIENES BAJA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR BIENES BAJA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }
    public void ValidaOpcionesSeleccionados(out string val, out string error)
    {
        val = "";
        error = "";
        try
        {
            for (int i = 0; i < grdBajaBienes.Rows.Count; i++)
            {
                if (((CheckBox)grdBajaBienes.Rows[i].FindControl("chkSelecciona")).Checked)
                {
                    val = "1";
                }
            }
            return;
        }
        catch (Exception ex)
        {
            

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALIDAR OPCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALIDAR OPCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void Guardar()
    {
        string Error1, val;
        if (txtFecha.Text.Length != 0 && txtCodUsuario.Text.Length != 0 && txtObservaciones.Text.Length != 0)
        {
            ValidaOpcionesSeleccionados(out val, out Error1);

            if (val == "1")
            {
                if (Error1.Length == 0)
                {
                    try
                    {
                        DataSet dtA = new DataSet();

                        DataTable dt = new DataTable("Bienes");

                        dt.Columns.Add("Pv_Bie_Codigo");
                        dt.Columns.Add("Pv_bb_Motivo");
                        dt.Columns.Add("Pn_Valor");
                        dt.Columns.Add("pn_codigo_motivo_baja");

                        for (int i = 0; i < grdBajaBienes.Rows.Count; i++)
                        {
                            if (((CheckBox)grdBajaBienes.Rows[i].FindControl("chkSelecciona")).Checked)
                            {
                                if (((DropDownList)grdBajaBienes.Rows[i].FindControl("ddlMotivoGRD")).SelectedValue.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage("No existe el código del motivo, verifique la información.");
                                    return;
                                }

                                if (((DropDownList)grdBajaBienes.Rows[i].FindControl("ddlMotivoGRD")).SelectedValue == "-1")
                                {
                                    OKMessageBox1.ShowMessage("Tiene que seleccionar el motivo.<br>" +
                                                              "Código Activo: " + ((Label)grdBajaBienes.Rows[i].FindControl("lblBienCodigoGRD")).Text);
                                    return;
                                }

                                DataRow dw = dt.NewRow();

                                dw["Pv_Bie_Codigo"] = ((Label)grdBajaBienes.Rows[i].FindControl("lblBienCodigoGRD")).Text;
                                dw["Pv_bb_Motivo"] = ((DropDownList)grdBajaBienes.Rows[i].FindControl("ddlMotivoGRD")).SelectedItem;
                                dw["Pn_Valor"] = ((Label)grdBajaBienes.Rows[i].FindControl("lblBienValorGRD")).Text.Trim().Length == 0 ? "0" : ((Label)grdBajaBienes.Rows[i].FindControl("lblBienValorGRD")).Text.Trim();
                                dw["pn_codigo_motivo_baja"] = ((DropDownList)grdBajaBienes.Rows[i].FindControl("ddlMotivoGRD")).SelectedValue;
                                dt.Rows.Add(dw);
                            }
                        }

                        dtA.Tables.Add(dt);

                        objGeneral objGen = (objGeneral)Session["servidor"];
                        string CodigoSec;
                        if ((new clsActivosFijos(objGen)).GrabarCabDetBajaBienes(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, out CodigoSec, txtFecha.Text, txtCodUsuario.Text,
                                                                                 ((objUsario)Session["usuarios"]).SCodSuc, txtObservaciones.Text,rblActivosBienesControl.SelectedValue, dtA, out sPVError, out sError))
                        {
                            if (sPVError.Length == 0)
                            {
                                lblNumDocumento.Text = CodigoSec;
                                OKMessageBox1.ShowMessage("La Información se Guardo Existosamente...");
                                ListaBienes();
                                CargaBienesBaja();
                            }
                            else
                            {

                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR INFORMACIÓN", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR INFORMACIÓN");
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

                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR INFORMACIÓN", "" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR INFORMACIÓN");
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

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR INFORMACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR INFORMACIÓN");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Error1 : GUARDAR INFORMACIÓN", Error1, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Error1 : GUARDAR INFORMACIÓN");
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
                OKMessageBox1.ShowMessage("No se ha Seleccionado Ningun Bien para el procesos de Baja de Bienes....");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Completar los Datos...");
        }
    }

    protected void chkSelecciona_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            for (int i = 0; i < grdBajaBienes.Rows.Count; i++)
            {
                if (((CheckBox)grdBajaBienes.Rows[i].FindControl("chkSelecciona")).Checked)
                {
                    grdBajaBienes.Rows[i].BackColor = System.Drawing.Color.Yellow;
                    ((DropDownList)grdBajaBienes.Rows[i].FindControl("ddlMotivoGRD")).Enabled = true;
                }
                else
                {
                    grdBajaBienes.Rows[i].BackColor = System.Drawing.Color.White;
                    ((DropDownList)grdBajaBienes.Rows[i].FindControl("ddlMotivoGRD")).Enabled = false;
                }
            }
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR BIENES", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR BIENES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void ddlSucursales_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodSucursal.Text = ddlSucursales.SelectedValue;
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
            //---Cuando se coloca toda la cabecera
            //head.TotalWidth = page.Width;
            //--cuando se quiere colocar la imagen a la izquierda centro o derecha
            head.TotalWidth = page.Width / 2;


            // add header image; PdfPCell() overload sizes image to fit cell

            //*****PRODUCCION

            PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(rRuta.pathTemp + @"\imagenes\LogoAct.jpg"), true);
            imghead.HorizontalAlignment = Element.ALIGN_RIGHT;

            imghead.Border = Rectangle.NO_BORDER;
            head.AddCell(imghead);

            // write (write) table to PDF document;
            // WriteSelectedRows() requires you to specify absolute position!
            //----toda la cabecera--
            //head.WriteSelectedRows(0, -1, 0, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
            //--Centro
            //head.WriteSelectedRows(0, -1, page.Width - 330, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
            //---Derecha
            head.WriteSelectedRows(0, -1, page.Width / 8 + 230, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);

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

    r2d2 r = new r2d2();
    void Imprimir()
    {

        if (lblNumDocumento.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el número de documento, por favor verifique la información.");
            return;
        }

        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\AsigBienes_" + sIP + ".pdf";

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Juan Barrera ");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

            Doc.SetMargins(35.0f, 35.0f, 95.0f, 40f);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();
            Doc.Open();

            /*PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));

            Doc.Open();*/

            Chunk Titulo = new Chunk("COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + "\n"
            + "BAJA DE BIENES Nro. " + lblNumDocumento.Text, FontFactory.GetFont("Verdana", 11, Font.BOLD));
            Paragraph pTitulo3 = new Paragraph();
            pTitulo3.Alignment = Element.ALIGN_CENTER;
            pTitulo3.Add(Titulo);
            Doc.Add(pTitulo3);

            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);
            Font LetFirmas = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font LetTitulos = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font LetTotal = FontFactory.GetFont(FontFactory.TIMES, 14, Font.BOLD);



            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).CargarDatosSql("SELECT "
                                                                                               + "(SELECT USU_NOMBRE FROM ACT_USUARIOS WHERE USU_CODIGO=C.USU_CODIGO) USUARIO, "
                                                                                               + "(SELECT USU_NOMBRE FROM ACT_USUARIOS WHERE USU_CODIGO=C.USU_CODIGO2) BODEGUERO "
                                                                                               + "FROM ACT_CABECERAASIGNACION C,CA_SUCURSALES S "
                                                                                               + "WHERE C.CODIGO_SUCURSAL=S.CODIGO_SUCURSAL "
                                                                                               + "AND C.AB_DOCUMENTO=" + "'" + lblNumDocumento.Text + "'"
                                                                                               + " AND C.CODIGO_EMPRESA=1", out sError);

            DataSet ds1 = (new clsActivosFijos((objGeneral)Session["servidor"])).CargaListaBienesBajas(((objUsario)Session["usuarios"]).SCodigoEmp, lblNumDocumento.Text, out sError, out sPVError);

            try
            {
                //**************DATOS CABECERA************************
                PdfPTable DatCab = new PdfPTable(3);
                DatCab.WidthPercentage = 100;
                DatCab.TotalWidth = page.Width - 90;
                DatCab.LockedWidth = true;
                DatCab.HorizontalAlignment = 0;
                float[] widthstDatCred = new float[] { .1f, .1f, .1f };
                DatCab.SetWidths(widthstDatCred);
                DatCab.SpacingBefore = 10f;

                PdfPCell celd01 = new PdfPCell(new Phrase("Bodeguero:          " + ds1.Tables[0].Rows[0]["USU_CODIGO"].ToString() + " - " + ds1.Tables[0].Rows[0]["BODEGUERO"].ToString(), LetTitulos));
                celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd01.HorizontalAlignment = Element.ALIGN_LEFT;
                celd01.Colspan = 2;
                DatCab.AddCell(celd01);


                PdfPCell celd02 = new PdfPCell(new Phrase(("FECHA:    " + System.DateTime.Now.ToString("dd/MM/yyyy")), letravalor));
                celd02.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd02.HorizontalAlignment = Element.ALIGN_LEFT;
                celd02.Colspan = 1;
                DatCab.AddCell(celd02);

                //PdfPCell celd03 = new PdfPCell(new Phrase("", letravalor));
                //celd03.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celd03.HorizontalAlignment = Element.ALIGN_LEFT;
                //DatCab.AddCell(celd03);

                //*******************

                /*PdfPCell celd04 = new PdfPCell(new Phrase(("Administración:          " + ds1.Tables[0].Rows[0]["USU_CODIGO2"].ToString() + " - " + ds1.Tables[0].Rows[0]["ADMINISTRACION"].ToString()), LetTitulos));
                celd04.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd04.HorizontalAlignment = Element.ALIGN_LEFT;
                celd04.Colspan = 2;
                DatCab.AddCell(celd04);*/

                /*PdfPCell celd05 = new PdfPCell(new Phrase(("Sucursal:   " +txtCodSucursal.Text+" - " +ddlSucursales.SelectedItem.ToString()), letravalor));
                celd05.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd05.HorizontalAlignment = Element.ALIGN_LEFT;
                celd05.Colspan = 1;
                DatCab.AddCell(celd05);*/

                //PdfPCell celd06 = new PdfPCell(new Phrase("", letravalor));
                //celd06.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celd06.HorizontalAlignment = Element.ALIGN_LEFT;
                //DatCab.AddCell(celd06);

                //****************************

                /*PdfPCell celd07 = new PdfPCell(new Phrase(("Contabilidad:          " + ds1.Tables[0].Rows[0]["USU_CODIGO3"].ToString() + " - " + ds1.Tables[0].Rows[0]["CONTABILIDAD"].ToString()), LetTitulos));
                celd07.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd07.HorizontalAlignment = Element.ALIGN_LEFT;
                celd07.Colspan = 3;
                DatCab.AddCell(celd07);*/

                //PdfPCell celd08 = new PdfPCell(new Phrase((""), letravalor));
                //celd08.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celd08.HorizontalAlignment = Element.ALIGN_LEFT;
                //DatCab.AddCell(celd08);

                //PdfPCell celd09 = new PdfPCell(new Phrase("Fecha: " + System.DateTime.Now.ToString("dd/MM/yyyy"), LetTitulos));
                //celd09.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celd09.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd09.Colspan = 1;
                //DatCab.AddCell(celd09);

                Doc.Add(DatCab);

                //**************FIN DATOS CABECERA************************
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CABECERA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CABECERA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            Chunk Espacio = new Chunk("\n", FontFactory.GetFont("Verdana", 9, Font.BOLD));
            Paragraph pEspacio = new Paragraph();
            pEspacio.Alignment = Element.ALIGN_JUSTIFIED;
            pEspacio.Add(Espacio);
            Doc.Add(pEspacio);


            try
            {
                Decimal sum = 0;
                PdfPTable DatDet = new PdfPTable(4);
                DatDet.WidthPercentage = 100;
                DatDet.TotalWidth = page.Width - 90;
                DatDet.LockedWidth = true;
                DatDet.HorizontalAlignment = 0;
                float[] widthstDatCred = new float[] { .1f, .1f, .1f, .1f };
                DatDet.SetWidths(widthstDatCred);
                DatDet.SpacingBefore = 10f;

                PdfPCell celd10 = new PdfPCell(new Phrase(("CÓDIGO"), LetTitulos));
                celd10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd10.HorizontalAlignment = Element.ALIGN_CENTER;
                DatDet.AddCell(celd10);

                PdfPCell celd11 = new PdfPCell(new Phrase(("DESCRIPCIÓN"), LetTitulos));
                celd11.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd11.HorizontalAlignment = Element.ALIGN_CENTER;
                DatDet.AddCell(celd11);

                PdfPCell celd12 = new PdfPCell(new Phrase(("SERIE"), LetTitulos));
                celd12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd12.HorizontalAlignment = Element.ALIGN_CENTER;
                DatDet.AddCell(celd12);

                PdfPCell celd13 = new PdfPCell(new Phrase(("VALOR"), LetTitulos));
                celd13.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd13.HorizontalAlignment = Element.ALIGN_CENTER;
                DatDet.AddCell(celd13);

                //*******************************************

                for (int i = 0; i < grdBienes.Rows.Count; i++)
                {
                    PdfPCell celd14 = new PdfPCell(new Phrase((((Label)grdBienes.Rows[i].FindControl("lblNumDocGRDBIEN")).Text), letravalor));
                    celd14.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd14.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDet.AddCell(celd14);//

                    PdfPCell celd15 = new PdfPCell(new Phrase((((Label)grdBienes.Rows[i].FindControl("lblDescripGRDBIEN")).Text), letravalor));
                    celd15.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd15.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDet.AddCell(celd15);

                    PdfPCell celd16 = new PdfPCell(new Phrase((((Label)grdBienes.Rows[i].FindControl("lblSerieGRDUSBIEN")).Text), letravalor));
                    celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd16.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDet.AddCell(celd16);


                    PdfPCell celd17 = new PdfPCell(new Phrase((Convert.ToDecimal(((Label)grdBienes.Rows[i].FindControl("lblValorGRDBIEN")).Text).ToString("###,##0.00")), letravalor));
                    celd17.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd17.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDet.AddCell(celd17);

                    sum = sum + Convert.ToDecimal(Convert.ToDecimal(((Label)grdBienes.Rows[i].FindControl("lblValorGRDBIEN")).Text).ToString("###,##0.00"));

                }
                clsTexto t = new clsTexto();
                PdfPCell celTot = new PdfPCell(new Paragraph((t.igualaIzq("TOTAL", 90) + t.igualaIzq(Convert.ToDecimal(sum).ToString("###,##0.00"), 32)), LetTotal));
                celTot.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celTot.Colspan = 4;
                celTot.HorizontalAlignment = Element.ALIGN_LEFT;
                DatDet.AddCell(celTot);

                Doc.Add(DatDet);
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            Chunk OBS = new Chunk("\n" + "OBSERVACIONES" + "\n", FontFactory.GetFont("Verdana", 9, Font.BOLD));
            Paragraph pOBS = new Paragraph();
            pOBS.Alignment = Element.ALIGN_JUSTIFIED;
            pOBS.Add(OBS);
            Doc.Add(pOBS);

            Chunk OBS_DES = new Chunk(txtObservaciones.Text + "\n\n\n\n", FontFactory.GetFont("Verdana", 9, Font.NORMAL));
            Paragraph pOBS_DES = new Paragraph();
            pOBS_DES.Alignment = Element.ALIGN_JUSTIFIED;
            pOBS_DES.Add(OBS_DES);
            Doc.Add(pOBS_DES);

            try
            {
                PdfPTable Firmas = new PdfPTable(3);
                Firmas.WidthPercentage = 100;
                Firmas.TotalWidth = page.Width - 90;
                Firmas.LockedWidth = true;
                Firmas.HorizontalAlignment = 0;
                float[] widthstDatCred = new float[] { .1f, .1f, .1f };
                Firmas.SetWidths(widthstDatCred);
                Firmas.SpacingBefore = 10f;

                PdfPCell celdF1 = new PdfPCell(new Phrase(("________________________________"), letravalor));
                celdF1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdF1.HorizontalAlignment = Element.ALIGN_CENTER;
                Firmas.AddCell(celdF1);

                PdfPCell celdF2 = new PdfPCell(new Phrase(("________________________________"), letravalor));
                celdF2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdF2.HorizontalAlignment = Element.ALIGN_CENTER;
                Firmas.AddCell(celdF2);

                PdfPCell celdF3 = new PdfPCell(new Phrase(("________________________________"), letravalor));
                celdF3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdF3.HorizontalAlignment = Element.ALIGN_CENTER;
                Firmas.AddCell(celdF3);

                //*****************************

                PdfPCell celdF4 = new PdfPCell(new Phrase(("Bodeguero\n"), LetFirmas));
                celdF4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdF4.HorizontalAlignment = Element.ALIGN_CENTER;
                Firmas.AddCell(celdF4);

                PdfPCell celdF5 = new PdfPCell(new Phrase(("Administración\n"), LetFirmas));
                celdF5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdF5.HorizontalAlignment = Element.ALIGN_CENTER;
                Firmas.AddCell(celdF5);

                PdfPCell celdF6 = new PdfPCell(new Phrase(("Contabilidad\n"), LetFirmas));
                celdF6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdF6.HorizontalAlignment = Element.ALIGN_CENTER;
                Firmas.AddCell(celdF6);

                /*PdfPCell celdF4 = new PdfPCell(new Phrase(("Bodeguero\n"
                    + ds1.Tables[0].Rows[0]["BODEGUERO"].ToString()), LetFirmas));
                    celdF4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdF4.HorizontalAlignment = Element.ALIGN_CENTER;
                    Firmas.AddCell(celdF4);

                    PdfPCell celdF5 = new PdfPCell(new Phrase(("Administración\n"
                    + ds1.Tables[0].Rows[0]["ADMINISTRACION"].ToString()), LetFirmas));
                    celdF5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdF5.HorizontalAlignment = Element.ALIGN_CENTER;
                    Firmas.AddCell(celdF5);

                    PdfPCell celdF6 = new PdfPCell(new Phrase(("Contabilidad\n"
                    + ds1.Tables[0].Rows[0]["CONTABILIDAD"].ToString()), LetFirmas));
                    celdF6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdF6.HorizontalAlignment = Element.ALIGN_CENTER;
                    Firmas.AddCell(celdF6);*/

                Doc.Add(Firmas);
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : FIRMAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : FIRMAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DESCARGAR ARCHIVO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DESCARGAR ARCHIVO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }
    
    protected void ddlUsuarios_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataSet ds;
        string sMensajeError, sEtiqueta;

        txtCodUsuario.Text = ddlUsuarios.SelectedValue;

        if (txtCodUsuario.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el código del bodeguero...");
            return;
        }

        ListaBienes();
        /*CargoDepUsuario(txtCodUsuario.Text, out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            if (ds.Tables[0].Rows[0]["DEP_CODIGO"].ToString().Length != 0)
            {
                ddlDepartamento.SelectedValue = ds.Tables[0].Rows[0]["DEP_CODIGO"].ToString();
                ddlDepartamentoBodeguero_SelectedIndexChanged(null, null);
            }
            else
            {
                SINOMessageBox1.ShowMessage("El Usuario Seleccionado no esta Asignado a Ningun Departamento. ¿Desea ir a la Definición de Usuario?");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
        }*/
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/ActivosFijos/BajaBienes.aspx");
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {

    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        Guardar();
    }

    protected void btnImprimirPDF_Click(object sender, EventArgs e)
    {
        Imprimir();
    }

    protected void grdBajaBienes_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaPrioridades("31", out sError);
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlMotivoGRD");
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "DESCRIPCION_CAMPO";
                        DropDownList1.DataValueField = "CODIGO_CAMPO";
                        DropDownList1.DataBind();

                        DropDownList1.Enabled = false;
                    }
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR ESTADOS GRID", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR ESTADOS GRID");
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


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : MOTIVOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR MOTIVOS");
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

    protected void rblActivosBienesControl_SelectedIndexChanged(object sender, EventArgs e)
    {
        ListaBienes();
    }
}