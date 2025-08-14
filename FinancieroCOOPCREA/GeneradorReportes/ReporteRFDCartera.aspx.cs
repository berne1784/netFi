using Ionic.Zip;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosGeneradorReportes;
using CapaDatosObjetos;
using System.Data;
using ClosedXML.Excel;
using CapaDeValidacion;

public partial class GeneradorReportes_ReporteRFDCartera : System.Web.UI.Page
{
    string sError, sPvError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ReporteRFDCartera";
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        DateTime date;
        if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
        {

            if (DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                   System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                   System.Globalization.DateTimeStyles.None, out date))
            {
                Excel();

            }
            else
            {
                OKMessageBox1.ShowMessage("Una de las Fechas no Tiene el Formato Correcto...(dd/MM/yyyy)");
            }

        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y Final...", "ATENCION");
        }
    }

    protected void btnGenerarZip_Click(object sender, EventArgs e)
    {
        DateTime date;
        if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
        {
            if (DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                   System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                   System.Globalization.DateTimeStyles.None, out date))
            {
                Texto();
            }
            else
            {
                OKMessageBox1.ShowMessage("Una de las Fechas no Tiene el Formato Correcto...(dd/MM/yyyy)");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y Final...", "ATENCION");
        }
    }
    string ruta, rutaPrin, rutazip;
    void Texto()
    {
        try
        {
            string Fecha, Codigo, NumReg, FechaInicial, FechaFinal;

            FechaInicial = Convert.ToDateTime(txtFechaInicial.Text.ToString()).ToShortDateString();
            FechaFinal = Convert.ToDateTime(txtFechaFinal.Text.ToString()).ToShortDateString();

            lblDia.Text = txtFechaInicial.Text.Substring(0, 2);
            lblMes.Text = txtFechaInicial.Text.Substring(3, 2);
            lblAnio.Text = txtFechaInicial.Text.Substring(6);




            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_RFD(FechaInicial, FechaFinal, out sPvError, out sError);



            if (sError.Length != 0 || sPvError.Length != 0)
            {
                // OKMessageBox1.ShowMessage("Error al generar reporte RFD" + sError + " BD:" + sPvError);

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR REPORTE RDF", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR REPORTE RFD");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            if (sError.Length == 0 && sPvError.Length == 0)
            {

                DataSet dts_cabecera = new DataSet();
                DataSet dts_cliente = new DataSet();
                DataSet dts_pasivo = new DataSet();
                DataSet dts_activo = new DataSet();

                DataTable dt_cliente = new DataTable();
                DataTable dt_pasivo = new DataTable();
                DataTable dt_activo = new DataTable();



                dts_cabecera = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select usu_rfd AS CODIGO FROM SIFV_USU_BC", out sError));

                if (dts_cabecera.Tables[0].Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("Error no existe código de la Institución en el SIAG (RFD)");
                    return;
                }


                Codigo = dts_cabecera.Tables[0].Rows[0]["CODIGO"].ToString();

                ZipFile zip = new ZipFile();

                rutaPrin = @"C:\ReporteRFD";
                Directory.CreateDirectory(rutaPrin);
                ruta = @"" + rutaPrin + "\\" + "" + Codigo;
                Directory.CreateDirectory(ruta);

                #region DATOS DEL CLIENTE PARA ESTRUCTURA 1

                //dts_cliente = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select cod_cli_act, cod_cli_ant, identificaccion, tipo_id, genero, est_civil, instruccion, oficina, provincia, canton, parroquia, area_vivienda, actividad_sujeto  from temp_red_finan_desa_cli ", out sError));
                dts_cliente = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select cod_cli_act, cod_cli_ant, identificaccion, tipo_id, genero, est_civil, fecha_naci, instruccion, oficina, provincia, canton, parroquia, area_vivienda, actividad_sujeto  from temp_red_finan_desa_cli ", out sError));
                string rutazip_cliente = "";
                if (sError.Length == 0)
                {
                    dt_cliente = dts_cliente.Tables[0];


                    rutazip_cliente = @"" + ruta + "\\IS1E" + Codigo + ".txt";


                    StreamWriter objWrite_cliente = new StreamWriter(@"" + rutazip_cliente);

                    if (dts_cliente.Tables[0].Rows.Count > 0)
                    {
                        NumReg = dts_cliente.Tables[0].Rows.Count.ToString();
                        int i = 0;
                        foreach (DataRow dr in dt_cliente.Rows)
                        {
                            i++;
                            string sLinea = "", linea = "";
                            foreach (DataColumn dc in dt_cliente.Columns)
                            {
                                sLinea += dr[dc].ToString().Trim() + "\t";// + 
                            }

                            if (i != int.Parse(NumReg))
                            {
                                linea = sLinea.Substring(0, sLinea.Length - 1);
                                objWrite_cliente.WriteLine(linea);
                            }
                            else
                            {
                                linea = sLinea.Substring(0, sLinea.Length - 1);
                                objWrite_cliente.Write(linea);
                            }
                        }
                    }
                    objWrite_cliente.Close();
                    #endregion
                    #region INFORMACIÓN DE PASIVOS ESTRUCTURA 2
                    string rutazip_pasivo = "";
                    //dts_pasivo = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select cod_cli_act, cod_cli_ant, mcli_numero_id, num_ctas_ahorros, totalahorros, num_ctas_certificados, totalcertificados, num_ctas_dpf, total_dpf, remesas  from temp_red_finan_desa_capta ", out sError));
                    dts_pasivo = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select cod_cli_act, cod_cli_ant, mcli_numero_id, num_ctas_ahorros, totalahorros, num_ctas_certificados, totalcertificados, num_ctas_dpf, total_dpf, remesas  from temp_red_finan_desa_capta ", out sError));

                    if (sError.Length == 0)
                    {
                        dt_pasivo = dts_pasivo.Tables[0];


                        rutazip_pasivo = @"" + ruta + "\\IS2E" + Codigo + ".txt";


                        StreamWriter objWrite_pasivo = new StreamWriter(@"" + rutazip_pasivo);

                        if (dts_pasivo.Tables[0].Rows.Count > 0)
                        {
                            NumReg = dts_pasivo.Tables[0].Rows.Count.ToString();
                            int i = 0;
                            foreach (DataRow dr in dt_pasivo.Rows)
                            {
                                i++;
                                string sLinea = "", linea = "";
                                foreach (DataColumn dc in dt_pasivo.Columns)
                                {
                                    sLinea += dr[dc].ToString().Trim() + "\t";// + 
                                }

                                if (i != int.Parse(NumReg))
                                {
                                    linea = sLinea.Substring(0, sLinea.Length - 1);
                                    objWrite_pasivo.WriteLine(linea);
                                }
                                else
                                {
                                    linea = sLinea.Substring(0, sLinea.Length - 1);
                                    objWrite_pasivo.Write(linea);
                                }
                            }
                        }
                        objWrite_pasivo.Close();
                    }
                    #endregion


                    #region INFORMACIÓN DE ACTIVOS ESTRUCTURA 3
                    string rutazip_activo = "";
                    //dts_activo = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql(" select cod_cli_act, cod_cli_ant, identificaccion, cod_operacion, tipo_credito, TO_CHAR(fecha_concesion,'DD/MM/YYYY')fecha_concesion, TO_CHAR(fecha_vencimiento,'DD/MM/YYYY')fecha_vencimiento, tasa, periodicidad, calificacion_propia, voperacion, total_x_vencer, valor_vencido_0_30, valor_vencido_31_60, valor_vencido_61_90, valor_vencido_91_120, valor_vencido_121_270, valor_vencido_271_360, valor_vencido_361_720, valor_vencido_mas_1080, no_devenga, demanda, castigo, metodologia, tipogara, ingresos, patrimonio_sujeto, tipo_vivienda  from temp_red_finan_desa_colo ", out sError));
                    dts_activo = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql(" select cod_cli_act, cod_cli_ant, identificaccion, cod_operacion, tipo_credito, fecha_concesion, fecha_vencimiento, tasa, periodicidad, calificacion_propia, voperacion, total_x_vencer, valor_vencido_0_30, valor_vencido_31_60, valor_vencido_61_90, valor_vencido_91_120, valor_vencido_121_270, valor_vencido_271_360, valor_vencido_361_720, valor_vencido_721_1080, valor_vencido_mas_1080, no_devenga, demanda, castigo, metodologia, tipogara, ingresos, patrimonio_sujeto, destino_credito, tipo_vivienda  from temp_red_finan_desa_colo ", out sError));

                    if (sError.Length == 0)
                    {
                        dt_activo = dts_activo.Tables[0];

                        rutazip_activo = @"" + ruta + "\\IS3E" + Codigo + ".txt";

                        StreamWriter objWrite_activo = new StreamWriter(@"" + rutazip_activo);

                        if (dts_activo.Tables[0].Rows.Count > 0)
                        {
                            NumReg = dts_activo.Tables[0].Rows.Count.ToString();
                            int i = 0;
                            foreach (DataRow dr in dt_activo.Rows)
                            {
                                i++;
                                string sLinea = "", linea = "";
                                foreach (DataColumn dc in dt_activo.Columns)
                                {
                                    sLinea += dr[dc].ToString().Trim() + "\t";// + 
                                }

                                if (i != int.Parse(NumReg))
                                {
                                    linea = sLinea.Substring(0, sLinea.Length - 1);
                                    objWrite_activo.WriteLine(linea);
                                }
                                else
                                {
                                    linea = sLinea.Substring(0, sLinea.Length - 1);
                                    objWrite_activo.Write(linea);
                                }
                            }
                        }
                        objWrite_activo.Close();
                    }
                    #endregion


                    zip.AddFile(rutazip_cliente, "");
                    zip.AddFile(rutazip_pasivo, "");
                    zip.AddFile(rutazip_activo, "");


                    zip.Save(ruta + ".zip");

                    if (Directory.Exists(ruta))
                    {
                        Directory.Delete(ruta, true);
                    }
                    Response.Redirect("~/printxls.aspx?archivo=" + ruta + ".zip");
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS SQL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS SQL");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void Excel()
    {
        try
        {
            string Fecha, Codigo, NumReg, FechaInicial, FechaFinal;

            //ZipFile zipArchivos = new ZipFile();
            string a1;

            DataSet dts_cabecera = new DataSet();
            DataSet dts_cliente = new DataSet();
            DataSet dts_pasivo = new DataSet();
            DataSet dts_activo = new DataSet();

            DataTable dt_cliente = new DataTable();
            DataTable dt_pasivo = new DataTable();
            DataTable dt_activo = new DataTable();

            FechaInicial = Convert.ToDateTime(txtFechaInicial.Text.ToString()).ToShortDateString();
            FechaFinal = Convert.ToDateTime(txtFechaFinal.Text.ToString()).ToShortDateString();


            lblDia.Text = txtFechaInicial.Text.Substring(0, 2);
            lblMes.Text = txtFechaInicial.Text.Substring(3, 2);
            lblAnio.Text = txtFechaInicial.Text.Substring(6);

            string rutaPrin = @"C:\ReporteRFD";

            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivoExcel";
            Directory.CreateDirectory(subruta);

            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_RFD(FechaInicial, FechaFinal, out sPvError, out sError);

            if (sError.Length != 0 || sPvError.Length != 0)
            {
                OKMessageBox1.ShowMessage("Error al generar reporte RFD" + sError + " BD:" + sPvError);
                return;
            }

            dts_cabecera = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select usu_rfd AS CODIGO FROM SIFV_USU_BC", out sError));

            if (dts_cabecera.Tables[0].Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("Error no existe código de la Institución en el SIAG (RFD)");
                return;
            }


            Codigo = dts_cabecera.Tables[0].Rows[0]["CODIGO"].ToString();

            if (sError.Length == 0)
            {
                DataSet dt1 = new DataSet();
                DataSet dt2 = new DataSet();

                DataTable dt = new DataTable();

                dts_cliente = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select *  from temp_red_finan_desa_cli ", out sError));
                dts_pasivo = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select *  from temp_red_finan_desa_capta ", out sError));
                dts_activo = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql(" select *  from temp_red_finan_desa_colo ", out sError));

                if (sError.Length == 0)
                {
                    //dt = dt1.Tables[0];
                    //var wbCli = new XLWorkbook();
                    //wbCli.Worksheets.Add(dt1.Tables[0]);
                    ////
                    var workbook = new XLWorkbook();
                    //int NumTab = dt.Tables.Count - dt.Tables.Count;

                    var ws = workbook.Worksheets.Add("" + "1");//Titulo para las hoja de Excel
                    ws.Cell("A1").SetValue("CLIENTE").Style.Font.SetFontSize(12).Font.SetBold(true).Font.FontName = "Arial";//Titulo del reporte se coloca en la primera fila de la hoja de Excel
                                                                                                                            //ws.Range("A1", "K1").Merge();
                    ws.Cell("A2").InsertTable(dts_cliente.Tables[0].AsEnumerable());//Para insertar los datos de las tablas en las hojas de excel Corespondientes
                    ws.Columns().AdjustToContents();

                    ws = workbook.Worksheets.Add("" + "2");//Titulo para las hoja de Excel
                    ws.Cell("A1").SetValue("PASIVOS").Style.Font.SetFontSize(12).Font.SetBold(true).Font.FontName = "Arial";//Titulo del reporte se coloca en la primera fila de la hoja de Excel
                    ws.Cell("A2").InsertTable(dts_pasivo.Tables[0].AsEnumerable());//Para insertar los datos de las tablas en las hojas de excel Corespondientes
                    ws.Columns().AdjustToContents();


                    ws = workbook.Worksheets.Add("" + "3");//Titulo para las hoja de Excel
                    ws.Cell("A1").SetValue("ACTIVOS").Style.Font.SetFontSize(12).Font.SetBold(true).Font.FontName = "Arial";//Titulo del reporte se coloca en la primera fila de la hoja de Excel
                    ws.Cell("A2").InsertTable(dts_activo.Tables[0].AsEnumerable());//Para insertar los datos de las tablas en las hojas de excel Corespondientes
                    ws.Columns().AdjustToContents();

                    ////


                    workbook.SaveAs(@"" + rutaPrin + "\\ReporteRDF.xlsx");
                    Response.Redirect("~/printxls.aspx?archivo=" + rutaPrin + "\\ReporteRDF.xlsx", true);

                    //Response.Redirect("~/printxls.aspx?archivo=" + subruta + ".zip");


                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS SQL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS SQL");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS");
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