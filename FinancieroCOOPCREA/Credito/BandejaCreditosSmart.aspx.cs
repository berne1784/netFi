using CapaDatosObjetos;
using CapaDeDatosCredito;
using CapaDeValidacion;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Credito_BandejaCreditosSmart : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "BANDEJA_CREDITOS";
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
            if (((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "DIR_SER_EL" &&
                ((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "COOR_SE" &&
                ((objUsario)Session["usuarios"]).SCodigoUser != "870")
            {
                TabPanel7.Visible = false;
                OKMessageBox1.ShowMessage("Estimado usuario no tiene permisos para esta opción." + ((objUsario)Session["usuarios"]).SCodigoRol);
                return;
            }

            TabContainer2.ActiveTabIndex = 1;

            string sMensajeError, sEtiqueta;
            DataSet ds = null;
            
            txtfechaIniPreca.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtfechaFinPreca.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        }
    }

    private string RetornaColumnName(int columnNumber)
    {
        int dividend = columnNumber;
        string columnName = String.Empty;
        int modulo;
        while (dividend > 0)
        {
            modulo = (dividend - 1) % 26;
            columnName = Convert.ToChar(65 + modulo).ToString() + columnName;
            dividend = (int)((dividend - modulo) / 26);
        }
        return columnName;

    }

    public void ListaPrecalificacion(out DataSet dsOUT, out string sMensajeError, out string sEtiqueta)
    {
        string sMensajeErrorFechas, spvError;
        sEtiqueta = "";
        sMensajeError = "";
        dsOUT = null;


        if (txtfechaIniPreca.Text.Length != 0 && txtfechaFinPreca.Text.Length != 0)
        {
            string sValidaFechas = (new clsValidacion()).ValidaFecha("2", txtfechaIniPreca.Text, txtfechaFinPreca.Text, out sMensajeErrorFechas);
            if (sMensajeErrorFechas.Length != 0)
            {
                sEtiqueta = "VALIDA FECHAS";
                sMensajeError = sMensajeErrorFechas;
                return;
            }
        }
        else
        {
            sMensajeError = "Tiene que Ingresar la Fecha Incial y la Fecha Final...";
            return;
        }


        try
        {
            DataSet ds = (new clsSolicitudCredito((objGeneral)Session["servidor"])).ListaPrecalificacionCredito(txtfechaIniPreca.Text, txtfechaFinPreca.Text, out spvError, out sError);
            if (sError.Length == 0)
            {
                dsOUT = ds;
            }
            else
            {
                sEtiqueta = "ERROR : LISTA BANDEJAS DE CREDITO";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTA BANDEJAS DE CREDITO";
            sMensajeError = "" + ex;
        }
    }

    private void GenerarExcel(string sFechaIncial, string sFechaFinal,string sTitulo, string sNombreHoja, string sNombreArchivoExcel, DataTable dt, out string sMensajeErrorExcel, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeErrorExcel = "";

        try
        {
            string ruta = @"C:\REPORTES_BANDEJA";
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
                ColumnWidth = RetornaColumnName(CW);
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void btnPrecaCredito_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds = null;
        ListaPrecalificacion(out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            grdPrecaCredito.DataSource = ds.Tables[0];
            grdPrecaCredito.DataBind();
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


    protected void btnExcelPrecaCredito_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        DataSet ds = null;
        DataTable dt = null;
        ListaPrecalificacion(out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            dt = ds.Tables[0];
            GenerarExcel(txtfechaIniPreca.Text, txtfechaFinPreca.Text, "LISTA DE CRÉDITOS NO PRECALIFICADOS", "CRÉDITOS NO PRECALIFICADOS", "Creditos_No_Precalificados", dt, out sMensajeError, out sEtiqueta);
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
}