using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatosCaja;
using System.IO;
using ClosedXML.Excel;
using CapaDeValidacion;
using CapaDeDatosSeguridades;

public partial class Caja_BandejaPolizas : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string sCodigoOpcion = "C5_F_CAJ04_CD";
    const string CODIGO_OPCION = "BANDEJA_PLAZO_FIJO";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            txtFechaIniNuevo.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinalNuevo.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            txtFechaIniReno.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinReno.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            txtFechaIniIncremento.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinIncremento.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            txtFechaIniDecremento.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinDecremento.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            TabContainer1.ActiveTabIndex = 0;

            lblNumRowPN.Text = "0";
            lblNumRowPR.Text = "0";
            lblNumRowPI.Text = "0";
            lblNumRowPD.Text = "0";

            ConsultaPermisosUsuarios(out sMensajeError, out sEtiqueta);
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

    public void ConsultaPermisosUsuarios(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";
        string PV_Error;
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ConsultaUsuariosPermisos(((objUsario)Session["usuarios"]).SCodigoUser, sCodigoOpcion, out sError, out PV_Error);
            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {
                    if (dt.Tables[0].Rows.Count != 0)
                        lblTodasSucursales.Text = dt.Tables[0].Rows[0]["habilitar"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : USUARIOS PERMISOS";
                    sMensaje = PV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : USUARIOS PERMISOS";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception: USUARIOS PERMISOS";
            sMensaje = "" + ex + "<br>ERROR : <br>" + sError;
        }
    }

    private void ListaPolizas(string sFechaIncial, string sFechaFinal, out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sMensajeError = "";
        sEtiqueta = "";
        ds = null;
        string sCodigoSucursal;
        try
        {
            if (lblTodasSucursales.Text.Length != 0)
            {
                if (lblTodasSucursales.Text == "S")
                    sCodigoSucursal = "0";
                else
                    sCodigoSucursal = ((objUsario)Session["usuarios"]).SCodSuc;
            }
            else
            {
                sCodigoSucursal = ((objUsario)Session["usuarios"]).SCodSuc;
            }

            ds = (new clsCaja((objGeneral)Session["servidor"])).ListaPolizas(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoSucursal, sFechaIncial, sFechaFinal, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "ERROR : MENSAJE BD : PÓLIZA";
                    sMensajeError = sError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA PÓLIZA";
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

            sEtiqueta = "Exception : LISTA PÓLIZA";
            sMensajeError = "Ha ocurrido un error al momento de cargar el listado de las Pólizas..." + "<br>" +
                            "Mensaje de Error: " + ex + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void GenerarExcel(string sFechaIncial, string sFechaFinal, string sTitulo, string sNombreHoja, string sNombreArchivoExcel, DataTable dt, out string sMensajeErrorExcel, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeErrorExcel = "";

        try
        {
            string ruta = @"C:\REPORTES_POLIZAS";
            string sFile = "";

            Directory.CreateDirectory(ruta);

            var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add(sNombreHoja);

            int aux1 = 1;

            if (sTitulo.Length != 0)
            {
                worksheet.Cell("D" + aux1).SetValue(sTitulo).Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
                worksheet.Range("D" + aux1, "Q" + aux1).Merge();
                aux1++;
            }

            if (sFechaIncial.Length != 0)
            {
                worksheet.Cell("D" + aux1).SetValue("Fecha inicial : " + sFechaIncial).Style.Font.SetFontSize(12).Font.SetBold(true).Font.FontName = "Arial";
                worksheet.Range("D" + aux1, "Q" + aux1).Merge();
                aux1++;
            }

            if (sFechaFinal.Length != 0)
            {
                worksheet.Cell("D" + aux1).SetValue("Fecha final : " + sFechaFinal).Style.Font.SetFontSize(12).Font.SetBold(true).Font.FontName = "Arial";
                worksheet.Range("D" + aux1, "Q" + aux1).Merge();
                aux1++;
            }

            //*******************INSERTA EL ENCABEZADO***********************************
            string ColumnWidth;
            int CW = 0;
            int cab = 0;
            int Columnas1 = dt.Columns.Count;
            for (int k = 0; k < dt.Columns.Count; k++)
            {
                CW = k + 1;
                ColumnWidth = (new clsValidacion()).RetornaColumnNameExcel(CW);
                var Columnas = worksheet.Column(ColumnWidth).Width = dt.Columns[k].ToString().Length + 5;

                worksheet.Cell(aux1, 1 + k).SetValue(dt.Columns[k]).Style.Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                Border.SetOutsideBorder(XLBorderStyleValues.Thin).Fill.SetBackgroundColor(XLColor.Yellow).Font.FontName = "Cambria"; //FromHtml("#FFFF99")
                cab++;
            }

            worksheet.Cell("A" + (aux1 + 1)).Value = dt.AsEnumerable();

            workbook.SaveAs(@"" + ruta + "\\" + sNombreArchivoExcel + ".xlsx");
            sFile = @"" + ruta + "\\" + sNombreArchivoExcel + ".xlsx";

            Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\" + sNombreArchivoExcel + ".xlsx", false);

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

            sEtiqueta = "Exception : GENERAR ARCHIVO EXCEL";
            sMensajeErrorExcel = "Ha ocurrido un error al momento generar el archivo excel..." + "<br>" +
                                 "Mensaje de Error: " + ex.Message + "<br>" +
                                 "Numero Linea: " + linea + "<br>" +
                                 "Nombre del Archivo: " + fileName;
        }
    }

    protected void grdPolizasNuevas_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                if (((Label)e.Row.FindControl("lblExceptionGRDPFNUEVO")).Text != "0")
                    e.Row.Cells[9].Enabled = true;
                else
                {
                    e.Row.Cells[9].Enabled = false;
                    e.Row.Cells[9].ControlStyle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#b4b1b1");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : PÓLIZAS NUEVAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : PÓLIZAS NUEVAS");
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

    protected void grdRenovadas_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                if (((Label)e.Row.FindControl("lblExceptionGRDPFRENO")).Text != "0")
                    e.Row.Cells[11].Enabled = true;
                else
                {
                    e.Row.Cells[11].Enabled = false;
                    e.Row.Cells[11].ControlStyle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#b4b1b1");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : PÓLIZAS RENOVADAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : PÓLIZAS RENOVADAS");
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

    protected void grdIncremento_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                if (((Label)e.Row.FindControl("lblExceptionGRDPFINCRE")).Text != "0")
                    e.Row.Cells[12].Enabled = true;
                else
                {
                    e.Row.Cells[12].Enabled = false;
                    e.Row.Cells[12].ControlStyle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#b4b1b1");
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

              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : PÓLIZAS INCREMENTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : PÓLIZAS INCREMENTO");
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

    protected void grdDecremento_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                if (((Label)e.Row.FindControl("lblExceptionGRDPFDECRE")).Text != "0")
                    e.Row.Cells[12].Enabled = true;
                else
                {
                    e.Row.Cells[12].Enabled = false;
                    e.Row.Cells[12].ControlStyle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#b4b1b1");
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

              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : PÓLIZAS DECREMENTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : PÓLIZAS DECREMENTO");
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

    protected void grdPolizasNuevas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ver_exception")
        {
            try
            {
                grdPolizasNuevas.Rows[int.Parse(lblNumRowPN.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());
                lblNumRowPN.Text = rowNum.ToString();

                grdPolizasNuevas.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                string sCodigoSucursal = ((Label)grdPolizasNuevas.Rows[rowNum].FindControl("lblCodigoSucursalGRDPFNUEVO")).Text;
                string sCodigoPlazo = ((Label)grdPolizasNuevas.Rows[rowNum].FindControl("lblNroPlazoGRDPFNUEVO")).Text;

                IframeEx.Attributes["src"] = "PopupExcepcionesPolizas.aspx?sCodigoSucursal=" + sCodigoSucursal + "&sCodigoPlazo=" + sCodigoPlazo;
                ModalPopupExtenderEx.Show();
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

              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA EXCEPCIONES PÓLIZAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA EXCEPCIONES PÓLIZAS");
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

    protected void grdRenovadas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ver_exception")
        {
            try
            {
                grdRenovadas.Rows[int.Parse(lblNumRowPR.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());
                lblNumRowPR.Text = rowNum.ToString();

                grdRenovadas.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                string sCodigoSucursal = ((Label)grdRenovadas.Rows[rowNum].FindControl("lblCodigoSucursalGRDPFRENO")).Text;
                string sCodigoPlazo = ((Label)grdRenovadas.Rows[rowNum].FindControl("lblNroPlazoGRDPFRENO")).Text;

                IframeEx.Attributes["src"] = "PopupExcepcionesPolizas.aspx?sCodigoSucursal=" + sCodigoSucursal + "&sCodigoPlazo=" + sCodigoPlazo;
                ModalPopupExtenderEx.Show();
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA EXCEPCIONES PÓLIZAS RENOVADAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA EXCEPCIONES PÓLIZAS RENOVADAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "ver_polizas_renovadas")
        {
            try
            {
                grdRenovadas.Rows[int.Parse(lblNumRowPR.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());
                lblNumRowPR.Text = rowNum.ToString();

                grdRenovadas.Rows[rowNum].BackColor = System.Drawing.ColorTranslator.FromHtml("#2EFE2E");

                string sCodigoPlazo = ((Label)grdRenovadas.Rows[rowNum].FindControl("lblNroPlazoGRDPFRENO")).Text;
                string sCodigoSocio = ((Label)grdRenovadas.Rows[rowNum].FindControl("lblCodigoSocioGRDPFRENO")).Text;
                string sNombreSocio = ((Label)grdRenovadas.Rows[rowNum].FindControl("lblSocioGRDPFRENO")).Text;

                IframeEx.Attributes["src"] = "PopupPolizasRenovadas.aspx?sCodigoPlazo=" + sCodigoPlazo + "&sCodioSocio=" + sCodigoSocio + "&sNombreSocio=" + sNombreSocio;
                ModalPopupExtenderEx.Show();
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

         
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VER PÓLIZAS RENOVADAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VER PÓLIZAS RENOVADAS");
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

    protected void grdIncremento_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ver_exception")
        {
            try
            {
                grdIncremento.Rows[int.Parse(lblNumRowPI.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());
                lblNumRowPI.Text = rowNum.ToString();

                grdIncremento.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                string sCodigoSucursal = ((Label)grdIncremento.Rows[rowNum].FindControl("lblCodigoSucursalGRDPFINCRE")).Text;
                string sCodigoPlazo = ((Label)grdIncremento.Rows[rowNum].FindControl("lblNroPlazoGRDPFINCRE")).Text;

                IframeEx.Attributes["src"] = "PopupExcepcionesPolizas.aspx?sCodigoSucursal=" + sCodigoSucursal + "&sCodigoPlazo=" + sCodigoPlazo;
                ModalPopupExtenderEx.Show();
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

           
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA EXCEPCIONES PÓLIZAS INCREMENTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA EXCEPCIONES PÓLIZAS INCREMENTO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }

            }
        }

        if (e.CommandName == "ver_polizas_renovadas")
        {
            try
            {
                grdIncremento.Rows[int.Parse(lblNumRowPI.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());
                lblNumRowPI.Text = rowNum.ToString();

                grdIncremento.Rows[rowNum].BackColor = System.Drawing.ColorTranslator.FromHtml("#2EFE2E");

                string sCodigoPlazo = ((Label)grdIncremento.Rows[rowNum].FindControl("lblNroPlazoGRDPFINCRE")).Text;
                string sCodigoSocio = ((Label)grdIncremento.Rows[rowNum].FindControl("lblCodigoSocioGRDPFINCRE")).Text;
                string sNombreSocio = ((Label)grdIncremento.Rows[rowNum].FindControl("lblSocioGRDPFINCRE")).Text;

                IframeEx.Attributes["src"] = "PopupPolizasRenovadas.aspx?sCodigoPlazo=" + sCodigoPlazo + "&sCodioSocio=" + sCodigoSocio + "&sNombreSocio=" + sNombreSocio;
                ModalPopupExtenderEx.Show();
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VER PÓLIZAS RENOVADAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VER PÓLIZAS RENOVADAS");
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

    protected void grdDecremento_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ver_exception")
        {
            try
            {
                grdDecremento.Rows[int.Parse(lblNumRowPD.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());
                lblNumRowPD.Text = rowNum.ToString();

                grdDecremento.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                string sCodigoSucursal = ((Label)grdDecremento.Rows[rowNum].FindControl("lblCodigoSucursalGRDPFDECRE")).Text;
                string sCodigoPlazo = ((Label)grdDecremento.Rows[rowNum].FindControl("lblNroPlazoGRDPFDECRE")).Text;

                IframeEx.Attributes["src"] = "PopupExcepcionesPolizas.aspx?sCodigoSucursal=" + sCodigoSucursal + "&sCodigoPlazo=" + sCodigoPlazo;
                ModalPopupExtenderEx.Show();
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

            
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA EXCEPCIONES PÓLIZAS DECREMENTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA EXCEPCIONES PÓLIZAS DECREMENTO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "ver_polizas_renovadas")
        {
            try
            {
                grdDecremento.Rows[int.Parse(lblNumRowPD.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());
                lblNumRowPD.Text = rowNum.ToString();

                grdDecremento.Rows[rowNum].BackColor = System.Drawing.ColorTranslator.FromHtml("#2EFE2E");

                string sCodigoPlazo = ((Label)grdDecremento.Rows[rowNum].FindControl("lblNroPlazoGRDPFDECRE")).Text;
                string sCodigoSocio = ((Label)grdDecremento.Rows[rowNum].FindControl("lblCodigoSocioGRDPFDECRE")).Text;
                string sNombreSocio = ((Label)grdDecremento.Rows[rowNum].FindControl("lblSocioGRDPFDECRE")).Text;

                IframeEx.Attributes["src"] = "PopupPolizasRenovadas.aspx?sCodigoPlazo=" + sCodigoPlazo + "&sCodioSocio=" + sCodigoSocio + "&sNombreSocio=" + sNombreSocio;
                ModalPopupExtenderEx.Show();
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VER PÓLIZAS RENOVADAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VER PÓLIZAS RENOVADAS");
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

    protected void btnBuscarNuevo_Click(object sender, EventArgs e)
    {
        DataSet ds = null;
        String sMensajeError, sEtiqueta;
        try
        {
            lblNumRowPN.Text = "0";
            ListaPolizas(txtFechaIniNuevo.Text, txtFechaFinalNuevo.Text, out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                grdPolizasNuevas.DataSource = ds.Tables[0];
                grdPolizasNuevas.DataBind();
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA PÓLIZAS NUEVAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA PÓLIZAS NUEVAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnRenovadas_Click(object sender, EventArgs e)
    {
        DataSet ds = null;
        String sMensajeError, sEtiqueta;
        try
        {
            lblNumRowPR.Text = "0";
            ListaPolizas(txtFechaIniReno.Text, txtFechaFinReno.Text, out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                grdRenovadas.DataSource = ds.Tables[1];
                grdRenovadas.DataBind();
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA PÓLIZAS RENOVADAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA PÓLIZAS RENOVADAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnIncremento_Click(object sender, EventArgs e)
    {
        DataSet ds = null;
        String sMensajeError, sEtiqueta;
        try
        {
            lblNumRowPI.Text = "0";
            ListaPolizas(txtFechaIniIncremento.Text, txtFechaFinIncremento.Text, out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                grdIncremento.DataSource = ds.Tables[2];
                grdIncremento.DataBind();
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : EXCEL PÓLIZAS INCREMENTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : EXCEL PÓLIZAS INCREMENTO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnDecremento_Click(object sender, EventArgs e)
    {
        DataSet ds = null;
        String sMensajeError, sEtiqueta;
        try
        {
            lblNumRowPD.Text = "0";
            ListaPolizas(txtFechaIniDecremento.Text, txtFechaFinDecremento.Text, out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                grdDecremento.DataSource = ds.Tables[3];
                grdDecremento.DataBind();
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : EXCEL PÓLIZAS DECREMENTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : EXCEL PÓLIZAS DECREMENTO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnExportarExcelNuevo_Click(object sender, EventArgs e)
    {
        DataSet ds = null;
        String sMensajeError, sEtiqueta;

        try
        {
            lblNumRowPN.Text = "0";
            ListaPolizas(txtFechaIniNuevo.Text, txtFechaFinalNuevo.Text, out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                grdPolizasNuevas.DataSource = ds.Tables[0];
                grdPolizasNuevas.DataBind();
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

            GenerarExcel(txtFechaIniNuevo.Text, txtFechaFinalNuevo.Text, "LISTADO DE PÓLIZAS NUEVAS", "PÓLIZAS NUEVAS", "Polizas_Nuevas", ds.Tables[0], out sMensajeError, out sEtiqueta);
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : EXCEL PÓLIZAS NUEVAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : EXCEL PÓLIZAS NUEVAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    protected void btnExportarExcelRenovadas_Click(object sender, EventArgs e)
    {
        DataSet ds = null;
        String sMensajeError, sEtiqueta;

        try
        {
            lblNumRowPR.Text = "0";
            ListaPolizas(txtFechaIniReno.Text, txtFechaFinReno.Text, out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                grdRenovadas.DataSource = ds.Tables[1];
                grdRenovadas.DataBind();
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

            GenerarExcel(txtFechaIniReno.Text, txtFechaFinReno.Text, "LISTADO DE PÓLIZAS RENOVADAS", "PÓLIZAS RENOVADAS", "Polizas_Renovadas", ds.Tables[1], out sMensajeError, out sEtiqueta);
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

        
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : EXCEL PÓLIZAS RENOVADAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : EXCEL PÓLIZAS RENOVADAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnExportarExcelIncremento_Click(object sender, EventArgs e)
    {
        DataSet ds = null;
        String sMensajeError, sEtiqueta;

        try
        {
            lblNumRowPI.Text = "0";
            ListaPolizas(txtFechaIniIncremento.Text, txtFechaFinIncremento.Text, out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                grdIncremento.DataSource = ds.Tables[2];
                grdIncremento.DataBind();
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

            GenerarExcel(txtFechaIniIncremento.Text, txtFechaFinIncremento.Text, "LISTADO DE PÓLIZAS INCREMENTO", "PÓLIZAS INCREMENTO", "Polizas_Incremento", ds.Tables[2], out sMensajeError, out sEtiqueta);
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : EXCEL PÓLIZAS INCREMENTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : EXCEL PÓLIZAS INCREMENTO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnExportarDecremento_Click(object sender, EventArgs e)
    {
        DataSet ds = null;
        String sMensajeError, sEtiqueta;

        try
        {
            lblNumRowPD.Text = "0";
            ListaPolizas(txtFechaIniDecremento.Text, txtFechaFinDecremento.Text, out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                grdDecremento.DataSource = ds.Tables[3];
                grdDecremento.DataBind();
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

            GenerarExcel(txtFechaIniIncremento.Text, txtFechaFinIncremento.Text, "LISTADO DE PÓLIZAS DECREMENTO", "PÓLIZAS DECREMENTO", "Polizas_Decremento", ds.Tables[3], out sMensajeError, out sEtiqueta);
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

         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : EXCEL PÓLIZAS DECREMENTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : EXCEL PÓLIZAS DECREMENTO");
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