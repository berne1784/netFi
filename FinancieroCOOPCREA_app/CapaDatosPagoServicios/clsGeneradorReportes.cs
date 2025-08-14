using ClosedXML.Excel;
using System;
using System.Configuration;
using System.IO;
//using Microsoft.Office.Interop.Excel;
//using objExcel = Microsoft.Office.Interop.Excel;

namespace CapaDatosPagoServicios
{
    public class clsGeneradorReportes
    {
        public void conciliacionTranvia(string fechaArchivo, System.Data.DataTable DataSetCabecera, System.Data.DataTable DataSetDetalle, out string sMensajeError, out string srutaCreada)
        {
            sMensajeError = ""; srutaCreada = "";
            try
            {
                /*    string ruta = ConfigurationManager.AppSettings["rutaArchivoTranvia"];

                    objExcel.Application objAplicacion = new objExcel.Application();
                    Workbook objLibro = objAplicacion.Workbooks.Add(XlSheetType.xlWorksheet);
                    Worksheet objHoja = (Worksheet)objAplicacion.ActiveSheet;

                    objAplicacion.Visible = false;

                    objHoja.Range[worksheet.Cell(1, 1], worksheet.Cell(1, 22]].Merge();
                    worksheet.Cell(1, 1).SetValue( "CUADRO REPORTE CREA ";
                    worksheet.Cell(1, 1].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                    objHoja.Range[worksheet.Cell(2, 13], worksheet.Cell(2, 15]].Merge();
                    worksheet.Cell(2, 13).SetValue( "NORMAL";
                    worksheet.Cell(2, 13].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                    objHoja.Range[worksheet.Cell(2, 16], worksheet.Cell(2, 18]].Merge();
                    worksheet.Cell(2, 16).SetValue( "ESTUDIANTE";
                    worksheet.Cell(2, 16].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                    objHoja.Range[worksheet.Cell(2, 19], worksheet.Cell(2, 21]].Merge();
                    worksheet.Cell(2, 19).SetValue( "DIFERENCIAL";
                    worksheet.Cell(2, 19].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                    worksheet.Cell(3, 1).SetValue( "NUMERO TRANSACCION";
                    worksheet.Cell(3, 2).SetValue( "FECHA";
                    worksheet.Cell(3, 3).SetValue( "HORA";
                    worksheet.Cell(3, 4).SetValue( "NOMBRE";
                    worksheet.Cell(3, 5).SetValue( "APELLIDO";
                    worksheet.Cell(3, 6).SetValue( "CEDULA";
                    worksheet.Cell(3, 7).SetValue( "CORREO";
                    worksheet.Cell(3, 8).SetValue( "TELEFONO";
                    worksheet.Cell(3, 9).SetValue( "DIRECCION";
                    worksheet.Cell(3, 10).SetValue( "ESTADO";
                    worksheet.Cell(3, 11).SetValue( "CUENTA_SOCIO";
                    worksheet.Cell(3, 12).SetValue( "SOCIO";
                    worksheet.Cell(3, 13).SetValue( "CANTIDAD";
                    worksheet.Cell(3, 14).SetValue( "V. UNITARIO";
                    worksheet.Cell(3, 15).SetValue( "V. TOTAL";
                    worksheet.Cell(3, 16).SetValue( "CANTIDAD";
                    worksheet.Cell(3, 17).SetValue( "V. UNITARIO";
                    worksheet.Cell(3, 18).SetValue( "V. TOTAL";
                    worksheet.Cell(3, 19).SetValue( "CANTIDAD";
                    worksheet.Cell(3, 20).SetValue( "V. UNITARIO";
                    worksheet.Cell(3, 21).SetValue( "V. TOTAL";
                    worksheet.Cell(3, 22).SetValue( "TOTAL_RECAUDADO";

                    int countCeldas = 4;
                    for (int i = 0; i < DataSetCabecera.Rows.Count; i++)
                    {
                        string[] words = DataSetCabecera.Rows[i]["FECHA_REGISTRO"].ToString().Split(' ');

                        worksheet.Cell(countCeldas, 1).SetValue( DataSetCabecera.Rows[i]["CODIGO_TRANVIA_MUNICIPIO"].ToString();
                        worksheet.Cell(countCeldas, 2).SetValue( words[0];
                        worksheet.Cell(countCeldas, 3).SetValue( words[1];
                        worksheet.Cell(countCeldas, 4).SetValue( DataSetCabecera.Rows[i]["MCLI_NOMBRES"].ToString();
                        worksheet.Cell(countCeldas, 5).SetValue( DataSetCabecera.Rows[i]["APELLIDO"].ToString();
                        worksheet.Cell(countCeldas, 6).SetValue( DataSetCabecera.Rows[i]["MCLI_NUMERO_ID"].ToString();
                        worksheet.Cell(countCeldas, 7).SetValue( DataSetCabecera.Rows[i]["EMAIL"].ToString();
                        worksheet.Cell(countCeldas, 8).SetValue( DataSetCabecera.Rows[i]["CELULAR"].ToString();
                        worksheet.Cell(countCeldas, 9).SetValue( DataSetCabecera.Rows[i]["DIRECCION"].ToString();
                        worksheet.Cell(countCeldas, 10).SetValue( DataSetCabecera.Rows[i]["ESTADO"].ToString();
                        worksheet.Cell(countCeldas, 11).SetValue( DataSetCabecera.Rows[i]["CUENTA_DEBITO"].ToString();
                        worksheet.Cell(countCeldas, 12).SetValue( DataSetCabecera.Rows[i]["CUEN_NOMBRE"].ToString();                   
                        worksheet.Cell(countCeldas, 22).SetValue( DataSetCabecera.Rows[i]["TOTAL_PAGAR"].ToString();                   

                        for (int j = 0; j < DataSetDetalle.Rows.Count; j++)
                        {
                            if (DataSetCabecera.Rows[i]["CODIGO_TRANVIA_MUNICIPIO"].ToString().Equals((DataSetDetalle.Rows[j]["CODIGO_TRANVIA_MUNICIPIO"].ToString())))
                            {
                                if (DataSetDetalle.Rows[j]["ID_TARIFA"].ToString().Equals("1"))
                                {
                                    worksheet.Cell(countCeldas, 13).SetValue( DataSetDetalle.Rows[j]["CANTIDAD"].ToString();
                                    worksheet.Cell(countCeldas, 14).SetValue( DataSetDetalle.Rows[j]["VALOR_UNITARIO"].ToString();
                                    worksheet.Cell(countCeldas, 15).SetValue( DataSetDetalle.Rows[j]["VALOR_TOTAL"].ToString();
                                }
                                if (DataSetDetalle.Rows[j]["ID_TARIFA"].ToString().Equals("2"))
                                {
                                    worksheet.Cell(countCeldas, 16).SetValue( DataSetDetalle.Rows[j]["CANTIDAD"].ToString();
                                    worksheet.Cell(countCeldas, 17).SetValue( DataSetDetalle.Rows[j]["VALOR_UNITARIO"].ToString();
                                    worksheet.Cell(countCeldas, 18).SetValue( DataSetDetalle.Rows[j]["VALOR_TOTAL"].ToString();
                                }
                                if (DataSetDetalle.Rows[j]["ID_TARIFA"].ToString().Equals("3"))
                                {
                                    worksheet.Cell(countCeldas, 19).SetValue( DataSetDetalle.Rows[j]["CANTIDAD"].ToString();
                                    worksheet.Cell(countCeldas, 20).SetValue( DataSetDetalle.Rows[j]["VALOR_UNITARIO"].ToString();
                                    worksheet.Cell(countCeldas, 21).SetValue( DataSetDetalle.Rows[j]["VALOR_TOTAL"].ToString();
                                }
                            }
                        }                  
                        countCeldas++;
                        if (DataSetCabecera.Rows[i]["ESTADO"].ToString().Equals("R"))
                        {
                            worksheet.Cell(countCeldas, 1).SetValue( DataSetCabecera.Rows[i]["CODIGO_TRANVIA_MUNICIPIO"].ToString();
                            worksheet.Cell(countCeldas, 2).SetValue( words[0];
                            worksheet.Cell(countCeldas, 3).SetValue( words[1];
                            worksheet.Cell(countCeldas, 4).SetValue( DataSetCabecera.Rows[i]["MCLI_NOMBRES"].ToString();
                            worksheet.Cell(countCeldas, 5).SetValue( DataSetCabecera.Rows[i]["APELLIDO"].ToString();
                            worksheet.Cell(countCeldas, 6).SetValue( DataSetCabecera.Rows[i]["MCLI_NUMERO_ID"].ToString();
                            worksheet.Cell(countCeldas, 7).SetValue( DataSetCabecera.Rows[i]["EMAIL"].ToString();
                            worksheet.Cell(countCeldas, 8).SetValue( DataSetCabecera.Rows[i]["CELULAR"].ToString();
                            worksheet.Cell(countCeldas, 9).SetValue( DataSetCabecera.Rows[i]["DIRECCION"].ToString();
                            worksheet.Cell(countCeldas, 10).SetValue( "PR";
                            worksheet.Cell(countCeldas, 11).SetValue( DataSetCabecera.Rows[i]["CUENTA_DEBITO"].ToString();
                            worksheet.Cell(countCeldas, 12).SetValue( DataSetCabecera.Rows[i]["CUEN_NOMBRE"].ToString();
                            worksheet.Cell(countCeldas, 22).SetValue( DataSetCabecera.Rows[i]["TOTAL_PAGAR"].ToString();
                            countCeldas++;
                        }
                    }
                    fechaArchivo = fechaArchivo.Replace('/', '_');
                    string nombreArchivo = "\\" + fechaArchivo + "Conciliacion.xlsx";
                    srutaCreada = ruta + nombreArchivo;

                    //string nombreArchivo = "\\Conciliacion.xlsx";

                    if (File.Exists(srutaCreada))
                    {
                        try
                        {
                            File.Delete(srutaCreada);
                        }
                        catch (Exception e)
                        {
                            sMensajeError = "Ocurrio un error al eliminar archivo ya creado: "+ e;
                        }
                    }
                    objLibro.SaveAs(ruta + nombreArchivo);
                    objLibro.Close();
                    objAplicacion.Quit();
                    */

                string ruta = ConfigurationManager.AppSettings["rutaArchivoTranvia"];
                Directory.CreateDirectory(ruta);

                var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("DATOS");

                worksheet.Range("A" + 1, "V" + 1).Merge();
                worksheet.Cell("A" + 1).SetValue("CUADRO REPORTE CREA").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                worksheet.Range("A" + 2, "L" + 2).Merge();
                worksheet.Cell("A" + 2).SetValue("INFORMACIÓN").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                worksheet.Range("M" + 2, "O" + 2).Merge();
                worksheet.Cell("M" + 2).SetValue("NORMAL").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                worksheet.Range("P" + 2, "R" + 2).Merge();
                worksheet.Cell("P" + 2).SetValue("ESTUDIANTE").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                worksheet.Range("S" + 2, "U" + 2).Merge();
                worksheet.Cell("S" + 2).SetValue("DIFERENCIAL").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);



                worksheet.Cell(3, 1).SetValue("NUMERO TRANSACCION");
                worksheet.Cell(3, 2).SetValue("FECHA");
                worksheet.Cell(3, 3).SetValue("HORA");
                worksheet.Cell(3, 4).SetValue("NOMBRE");
                worksheet.Cell(3, 5).SetValue("APELLIDO");
                worksheet.Cell(3, 6).SetValue("CEDULA");
                worksheet.Cell(3, 7).SetValue("CORREO");
                worksheet.Cell(3, 8).SetValue("TELEFONO");
                worksheet.Cell(3, 9).SetValue("DIRECCION");
                worksheet.Cell(3, 10).SetValue("ESTADO");
                worksheet.Cell(3, 11).SetValue("CUENTA_SOCIO");
                worksheet.Cell(3, 12).SetValue("SOCIO");
                worksheet.Cell(3, 13).SetValue("CANTIDAD");
                worksheet.Cell(3, 14).SetValue("V. UNITARIO");
                worksheet.Cell(3, 15).SetValue("V. TOTAL");
                worksheet.Cell(3, 16).SetValue("CANTIDAD");
                worksheet.Cell(3, 17).SetValue("V. UNITARIO");
                worksheet.Cell(3, 18).SetValue("V. TOTAL");
                worksheet.Cell(3, 19).SetValue("CANTIDAD");
                worksheet.Cell(3, 20).SetValue("V. UNITARIO");
                worksheet.Cell(3, 21).SetValue("V. TOTAL");
                worksheet.Cell(3, 22).SetValue("TOTAL_RECAUDADO");



                int countCeldas = 4;
                for (int i = 0; i < DataSetCabecera.Rows.Count; i++)
                {
                    string[] words = DataSetCabecera.Rows[i]["FECHA_REGISTRO"].ToString().Split(' ');

                    worksheet.Cell(countCeldas, 1).SetValue( DataSetCabecera.Rows[i]["CODIGO_TRANVIA_MUNICIPIO"].ToString());
                    worksheet.Cell(countCeldas, 2).SetValue( words[0]);
                    worksheet.Cell(countCeldas, 3).SetValue( words[1]);
                    worksheet.Cell(countCeldas, 4).SetValue( DataSetCabecera.Rows[i]["MCLI_NOMBRES"].ToString());
                    worksheet.Cell(countCeldas, 5).SetValue( DataSetCabecera.Rows[i]["APELLIDO"].ToString());
                    worksheet.Cell(countCeldas, 6).SetValue( DataSetCabecera.Rows[i]["MCLI_NUMERO_ID"].ToString());
                    worksheet.Cell(countCeldas, 7).SetValue( DataSetCabecera.Rows[i]["EMAIL"].ToString());
                    worksheet.Cell(countCeldas, 8).SetValue( DataSetCabecera.Rows[i]["CELULAR"].ToString());
                    worksheet.Cell(countCeldas, 9).SetValue( DataSetCabecera.Rows[i]["DIRECCION"].ToString());
                    worksheet.Cell(countCeldas, 10).SetValue( DataSetCabecera.Rows[i]["ESTADO"].ToString());
                    worksheet.Cell(countCeldas, 11).SetValue( DataSetCabecera.Rows[i]["CUENTA_DEBITO"].ToString());
                    worksheet.Cell(countCeldas, 12).SetValue( DataSetCabecera.Rows[i]["CUEN_NOMBRE"].ToString());
                    worksheet.Cell(countCeldas, 22).SetValue( DataSetCabecera.Rows[i]["TOTAL_PAGAR"].ToString());

                    for (int j = 0; j < DataSetDetalle.Rows.Count; j++)
                    {
                        if (DataSetCabecera.Rows[i]["CODIGO_TRANVIA_MUNICIPIO"].ToString().Equals((DataSetDetalle.Rows[j]["CODIGO_TRANVIA_MUNICIPIO"].ToString())))
                        {
                            if (DataSetDetalle.Rows[j]["ID_TARIFA"].ToString().Equals("1"))
                            {
                                worksheet.Cell(countCeldas, 13).SetValue( DataSetDetalle.Rows[j]["CANTIDAD"].ToString());
                                worksheet.Cell(countCeldas, 14).SetValue( DataSetDetalle.Rows[j]["VALOR_UNITARIO"].ToString());
                                worksheet.Cell(countCeldas, 15).SetValue( DataSetDetalle.Rows[j]["VALOR_TOTAL"].ToString());
                            }
                            if (DataSetDetalle.Rows[j]["ID_TARIFA"].ToString().Equals("2"))
                            {
                                worksheet.Cell(countCeldas, 16).SetValue( DataSetDetalle.Rows[j]["CANTIDAD"].ToString());
                                worksheet.Cell(countCeldas, 17).SetValue( DataSetDetalle.Rows[j]["VALOR_UNITARIO"].ToString());
                                worksheet.Cell(countCeldas, 18).SetValue( DataSetDetalle.Rows[j]["VALOR_TOTAL"].ToString());
                            }
                            if (DataSetDetalle.Rows[j]["ID_TARIFA"].ToString().Equals("3"))
                            {
                                worksheet.Cell(countCeldas, 19).SetValue( DataSetDetalle.Rows[j]["CANTIDAD"].ToString());
                                worksheet.Cell(countCeldas, 20).SetValue( DataSetDetalle.Rows[j]["VALOR_UNITARIO"].ToString());
                                worksheet.Cell(countCeldas, 21).SetValue( DataSetDetalle.Rows[j]["VALOR_TOTAL"].ToString());
                            }
                        }
                    }
                    countCeldas++;
                    if (DataSetCabecera.Rows[i]["ESTADO"].ToString().Equals("R"))
                    {
                        worksheet.Cell(countCeldas, 1).SetValue( DataSetCabecera.Rows[i]["CODIGO_TRANVIA_MUNICIPIO"].ToString());
                        worksheet.Cell(countCeldas, 2).SetValue( words[0]);
                        worksheet.Cell(countCeldas, 3).SetValue( words[1]);
                        worksheet.Cell(countCeldas, 4).SetValue( DataSetCabecera.Rows[i]["MCLI_NOMBRES"].ToString());
                        worksheet.Cell(countCeldas, 5).SetValue( DataSetCabecera.Rows[i]["APELLIDO"].ToString());
                        worksheet.Cell(countCeldas, 6).SetValue( DataSetCabecera.Rows[i]["MCLI_NUMERO_ID"].ToString());
                        worksheet.Cell(countCeldas, 7).SetValue( DataSetCabecera.Rows[i]["EMAIL"].ToString());
                        worksheet.Cell(countCeldas, 8).SetValue( DataSetCabecera.Rows[i]["CELULAR"].ToString());
                        worksheet.Cell(countCeldas, 9).SetValue( DataSetCabecera.Rows[i]["DIRECCION"].ToString());
                        worksheet.Cell(countCeldas, 10).SetValue( "PR");
                        worksheet.Cell(countCeldas, 11).SetValue( DataSetCabecera.Rows[i]["CUENTA_DEBITO"].ToString());
                        worksheet.Cell(countCeldas, 12).SetValue( DataSetCabecera.Rows[i]["CUEN_NOMBRE"].ToString());
                        worksheet.Cell(countCeldas, 22).SetValue( DataSetCabecera.Rows[i]["TOTAL_PAGAR"].ToString());
                        countCeldas++;
                    }
                }
                fechaArchivo = fechaArchivo.Replace('/', '_');

                worksheet.Columns().AdjustToContents();
                workbook.SaveAs(@"" + ruta + "\\" + fechaArchivo + "Reporte.xlsx");
                srutaCreada = @"" + ruta + "\\" + fechaArchivo + "Reporte.xlsx";
            }
            catch (Exception ex)
            {
                sMensajeError = "Ocurrio un error al generar el arhivo de conciliacion de Tranvia clsGeneradorReportes" + ex;              
            }
        }
    }
}
