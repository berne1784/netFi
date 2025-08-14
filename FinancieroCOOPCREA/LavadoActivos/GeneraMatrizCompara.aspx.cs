using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDeDatosLavadoActivos;
using CapaDatosObjetos;
using CapaDeDatos;
using System.IO;
using Ionic.Zip;
using ClosedXML.Excel;
using CapaDeValidacion;

public partial class LavadoActivos_GeneraMatrizCompara : System.Web.UI.Page
{
    string sPVerror, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "LA_MATRIZ_CAMBIO";
    protected void Page_Load(object sender, EventArgs e)
    {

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

    private void DatosMatriz(out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        ds = null;

        try
        {
            ds = (new clsLavadoActivos((objGeneral)Session["servidor"])).GeneraMatrizCompara(out sError);
            if (sError.Length != 0)
            {
                sEtiqueta = "ERROR : DATOS MATRIZ COMPARA";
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
            sEtiqueta = "Exception : DATOS MATRIZ COMPARA";
            sMensajeError = "Ha ocurrido un error al momento de obtener los datos de la Matriz." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void GenerarExcel()
    {
        try
        {
            //-----------OBTENER LOS DATOS DE LA MATRIZ---
            string sMensajeError, sEtiqueta;
            DataSet ds;

            DatosMatriz(out ds, out sMensajeError, out sEtiqueta);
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


            //-----------INICION EXCEL-----

            string ruta = @"C:\temGeneraMatriz";
            Directory.CreateDirectory(ruta);

            var workbook = new XLWorkbook(XLEventTracking.Disabled);
            var worksheet = workbook.Worksheets.Add("MATRIZ COMPARA");

            int aux1 = 1;

            worksheet.Cell("A" + aux1).SetValue("REPORTE DE COMPARACIÓN DE LOS SOCIOS QUE SUBIERON DE NIVEL DE RIESGO").Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
            worksheet.Range("A" + aux1, "O" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            aux1++;

            //*******************INSERTA EL ENCABEZADO***********************************
            string ColumnWidth;
            int CW = 0;
            int cab = 0;
            int Columnas1 = ds.Tables[0].Columns.Count;
            for (int k = 0; k < ds.Tables[0].Columns.Count; k++)
            {
                CW = k + 1;
                ColumnWidth = RetornaColumnName(CW);
                var Columnas = worksheet.Column(ColumnWidth).Width = ds.Tables[0].Columns[k].ToString().Length + 5;

                worksheet.Cell(aux1, 1 + k).SetValue(ds.Tables[0].Columns[k]).Style.Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                Border.SetOutsideBorder(XLBorderStyleValues.Thin).Fill.SetBackgroundColor(XLColor.Yellow).Font.FontName = "Cambria"; //FromHtml("#FFFF99")
                cab++;
            }

            worksheet.Cell("A" + (aux1 + 1)).Value = ds.Tables[0].AsEnumerable();

            workbook.SaveAs(@"" + ruta + "\\MatrizCompara.xlsx");
            string sFile = @"" + ruta + "\\MatrizCompara.xlsx";

            Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\MatrizCompara.xlsx", false);
        }
        catch (System.OutOfMemoryException ex)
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

    protected void btnGenerarExcel_Click(object sender, EventArgs e)
    {
        GenerarExcel();
    }

    protected void btnGeneraMatriz_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds;

        DatosMatriz(out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            grdMatrizCompara.DataSource = ds.Tables[0];
            grdMatrizCompara.DataBind();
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