using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosLavadoActivos;
using CapaDatosObjetos;
using System.Diagnostics;
using System.IO;
using ClosedXML.Excel;
using CapaDeValidacion;
using CapaDeDatos;
using Ionic.Zip;

public partial class LavadoActivos_GeneracionMatriz : System.Web.UI.Page
{
    string sPVerror, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "LA_MATRIZ_LAVADO";

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (!IsPostBack)
        {
            TabContainer1.ActiveTabIndex = 0;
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

    private void GenerarMatriz()
    {
        DataSet ds = null;
        string sMensajeError = "";
        try
        {
            string sValidaFechas = (new clsValidacion()).ValidaFecha("2", txtFechaIncial.Text, txtFechaFinal.Text, out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA FECHAS", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA FECHAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            ds = (new clsLavadoActivos((objGeneral)Session["servidor"])).GenrarMatriz(((objUsario)Session["usuarios"]).SCodigoEmp, txtFechaIncial.Text, txtFechaFinal.Text, out sPVerror, out sError);
            if (sError.Length == 0)
            {
                if (sPVerror.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La Matriz se ha generado exitosamente...");
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR MATRIZ", sPVerror, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR MATRIZ");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR MATRIZ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR MATRIZ");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR MATRIZ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR MATRIZ");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void DatosMatriz(out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        ds = null;

        try
        {
            ds = (new clsLavadoActivos((objGeneral)Session["servidor"])).DatosMatriz(out sPVerror, out sError);
            if (sError.Length == 0)
            {
                if (sPVerror.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : DATOS MATRIZ";
                    sMensajeError = sPVerror;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS MATRIZ";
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
            sEtiqueta = "Exception : DATOS MATRIZ";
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
            string subruta = @"" + ruta + "\\Matriz";
            Directory.CreateDirectory(subruta);

            string a1 = subruta + "\\Matriz.xlsx";
            ZipFile zipArchivos = new ZipFile();
            string sFile = "";

            Directory.CreateDirectory(ruta);

            var workbook = new XLWorkbook(XLEventTracking.Disabled);
            var worksheet = workbook.Worksheets.Add("MATRIZ");

            int aux1 = 1;

            worksheet.Cell("A" + aux1).SetValue("MATRIZ DE RIESGO DE PREVENCIÓN DE LAVADO").Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
            worksheet.Range("A" + aux1, "AH" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            aux1++;

            worksheet.Cell("A" + aux1).SetValue("Diagramación de la matriz de prevención de lavado de activos y financiamiento de delitos").Style.Font.SetFontSize(14).Font.SetItalic(true).Font.FontName = "Arial";
            worksheet.Range("A" + aux1, "AH" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            aux1++;

            var Columnas = worksheet.Column(1).Width = 50;//*********ASIGNAMOS EL TAMANO DE LA PRIMEA COLUMNA

            aux1++;
            worksheet.Cell("A" + aux1).SetValue("SOCIO").Style.Font.SetFontSize(10).
                                                        Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Font.FontName = "Arial";//--.Fill.BackgroundColor = XLColor.YellowProcess;
            worksheet.Range("A" + aux1, "A6").Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).
                                                        Border.SetInsideBorder(XLBorderStyleValues.Medium).Fill.BackgroundColor = XLColor.FromArgb(0xDEB887);

            DataSet dsCab = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT cb.*, (SELECT count(*) FROM RI_MATRIZ_SUBTI_PORC where codigo_fact_cab = cb.codigo_fact_cab and estado='A') numero_columa FROM RI_MATRIZ_CAB_FACTOR cb where ESTADO='A'", out sError));
            DataSet dsSub = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT sf.* ,(SELECT count(*) from RI_MATRIZ_SUBTI_PORC where codigo_fact_cab = sf.codigo_fact_cab and codigo_subtitulo = sf.codigo_subtitulo and descripcion <> ' ' and estado='A') numero_items FROM RI_MATRIZ_SUBTI_FACTOR sf WHERE ESTADO='A' order by codigo_fact_cab, orden", out sError));
            DataSet dsPorce = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECt * from RI_MATRIZ_SUBTI_PORC WHERE ESTADO='A' ORDER BY ORDEN, CODIGO_FACT_CAB,CODIGO_SUBTITULO, CODIGO_PORCENTAJE", out sError));
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : BUSCAR CABECERA");
                return;
            }

            string sColumnaletraIni, sColumnaFinal;
            int sSumaColumna = 1, sNumeroColumnaIni = 2, sNumeroColumnaFinal = 0, sValoIncial = 0;

            for (int i = 0; i < dsCab.Tables[0].Rows.Count; i++)
            {
                sValoIncial += int.Parse(dsCab.Tables[0].Rows[i]["numero_columa"].ToString()) + sSumaColumna;

                sNumeroColumnaFinal = sValoIncial;

                sColumnaletraIni = RetornaColumnName(sNumeroColumnaIni);

                sColumnaFinal = RetornaColumnName(sNumeroColumnaFinal);

                worksheet.Cell(sColumnaletraIni + aux1).SetValue(dsCab.Tables[0].Rows[i]["Descripcion"].ToString()).Style.Font.SetFontSize(10).
                                                        Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center);//--.Fill.BackgroundColor = XLColor.YellowProcess;
                worksheet.Range(sColumnaletraIni + aux1, sColumnaFinal + aux1).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).
                                                            Border.SetInsideBorder(XLBorderStyleValues.Medium).Fill.BackgroundColor = XLColor.FromHtml(dsCab.Tables[0].Rows[i]["COLOR"].ToString());

                sNumeroColumnaIni = sNumeroColumnaFinal + 1;
                sSumaColumna = 0;
            }


            aux1++;

            string sColumnaSubtIni, sColumnaSubtFinal;
            int sNumColumSubIni = 2, sNumColumSubtFinal = 0, sColumnaSuma = 3, aux2 = 0;

            for (int j = 0; j < dsSub.Tables[0].Rows.Count; j++)
            {
                if (j != 0)
                {
                    if (Convert.ToDecimal(dsSub.Tables[0].Rows[j]["numero_items"].ToString()) != 0)
                        sColumnaSuma = 2;
                    else
                        sColumnaSuma = 1;
                }

                sNumColumSubtFinal += sColumnaSuma;

                sColumnaSubtIni = RetornaColumnName(sNumColumSubIni);

                sColumnaSubtFinal = RetornaColumnName(sNumColumSubtFinal);

                worksheet.Cell(sColumnaSubtIni + aux1).SetValue(dsSub.Tables[0].Rows[j]["descripcion"].ToString()).Style.Font.SetFontSize(10).
                                                                Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                                                                Fill.BackgroundColor = XLColor.FromHtml(dsSub.Tables[0].Rows[j]["COLOR"].ToString());


                if (Convert.ToDecimal(dsSub.Tables[0].Rows[j]["numero_items"].ToString()) == 0)
                    aux2 = aux1 + 1;
                else
                    aux2 = aux1;

                worksheet.Range(sColumnaSubtIni + aux1, sColumnaSubtFinal + aux2).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).
                                                            Border.SetInsideBorder(XLBorderStyleValues.Medium);

                if (Convert.ToDecimal(dsSub.Tables[0].Rows[j]["numero_items"].ToString()) == 0)
                    aux2 = aux1;


                sNumColumSubIni = sNumColumSubtFinal + 1;
            }


            aux1++;
            /*string sColumnaPorceIni;
            int sNumColumPorceIni = 2;
            for (int k = 0; k < dsPorce.Tables[0].Rows.Count; k++)
            {
                if (dsPorce.Tables[0].Rows[k]["codigo_porcentaje"].ToString() != "99")
                {

                    sColumnaPorceIni = RetornaColumnName(sNumColumPorceIni);

                    worksheet.Cell(sColumnaPorceIni + aux1).SetValue(dsPorce.Tables[0].Rows[k]["descripcion"].ToString()).Style.Font.SetFontSize(10).Border.SetOutsideBorder(XLBorderStyleValues.Dotted).
                                                                Font.SetBold(false).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center);
                    sNumColumPorceIni += 1;
                }
                else
                    sNumColumPorceIni += 1;
            }*/



            //---------------------------RIESGO TOTAL------------------------------

            int sNumColumSubContIni = 0;

            aux1 = aux1 - 2;
            sNumColumSubContIni = sNumColumSubtFinal;

            sColumnaSubtIni = RetornaColumnName(sNumColumSubIni);

            worksheet.Cell(sColumnaSubtIni + aux1).SetValue("RIESGO TOTAL").Style.Font.SetFontSize(10).
                                                        Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center);//--.Fill.BackgroundColor = XLColor.YellowProcess;
            worksheet.Range(sColumnaSubtIni + aux1, sColumnaSubtIni + (aux1 + 2)).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).
                                                        Border.SetInsideBorder(XLBorderStyleValues.Medium).Fill.BackgroundColor = XLColor.FromHtml("#B43104");

            //-----
            /*worksheet.Cell("AH6").SetValue("100.0%").Style.Font.SetFontSize(10).Border.SetOutsideBorder(XLBorderStyleValues.Dotted).
                                                        Font.SetBold(false).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center);
            

            */

            string ColumnWidth;
            int CW = 0;

            var sRow1 = worksheet.Row(4).Height = 30;
            var sRow2 = worksheet.Row(5).Height = 50;


            int Columnas1 = ds.Tables[0].Columns.Count;
            for (int k = 0; k < ds.Tables[0].Columns.Count; k++)
            {
                CW = k + 1;
                ColumnWidth = RetornaColumnName(CW);
                var sColumnas = worksheet.Column(ColumnWidth).Width = 8;
            }
            int sUltColumna = ds.Tables[0].Columns.Count;
            string sColor = "";

            //worksheet.Columns().AdjustToContents();
            /*aux1 = aux1 + 3;
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                for (int j = 0; j < ds.Tables[0].Columns.Count; j++)
                {
                    if (j == sUltColumna - 3)
                    {
                        if (ds.Tables[0].Rows[i][sUltColumna - 1].ToString() == "1")
                            sColor = "#2EFE2E";

                        if (ds.Tables[0].Rows[i][sUltColumna - 1].ToString() == "2")
                            sColor = "#FFFF00";

                        if (ds.Tables[0].Rows[i][sUltColumna - 1].ToString() == "3")
                            sColor = "#FACC2E";

                        if (ds.Tables[0].Rows[i][sUltColumna - 1].ToString() == "4")
                            sColor = "#DF3A01";
                    }
                    else
                    {
                        sColor = "#FFFFFF";
                    }


                    CW = j + 1;
                    ColumnWidth = RetornaColumnName(CW);
                    worksheet.Cell(ColumnWidth + aux1).SetValue(ds.Tables[0].Rows[i][j].ToString()).Style.Font.SetFontSize(10).Border.SetOutsideBorder(XLBorderStyleValues.Dotted).
                                                                Font.SetBold(false).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                                                                Border.SetInsideBorder(XLBorderStyleValues.Medium).NumberFormat.SetNumberFormatId(2).Fill.BackgroundColor = XLColor.FromHtml(sColor);
                }

                aux1++;
            }*/

            worksheet.Cell("A" + (aux1 + 3)).Value = ds.Tables[0].AsEnumerable();

            zipArchivos.AddFile(a1, "");
            workbook.SaveAs(subruta + "\\Matriz.xlsx");

            zipArchivos.Save(subruta + ".zip");

            if (Directory.Exists(subruta))
            {
                Directory.Delete(subruta, true);
            }
            //sFile = @"" + ruta + "\\Matriz.xlsx";

            Response.Redirect("~/printxls.aspx?archivo=" + subruta + ".zip", false);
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

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        GenerarMatriz();
    }

    protected void btnGenerar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta seguro de Generar la Matriz?");
    }

    protected void btnImprimir_Click(object sender, EventArgs e)
    {
        GenerarExcel();
    }
}