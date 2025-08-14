using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaMD5;
using CapaDatosObjetos;
using System.Data;
using CapaDatosGeneradorReportes;
using Ionic.Zip;
using System.IO;
using System.Xml;
using System.Text;
using System.Xml.Linq;
using ClosedXML.Excel;
using CapaDeValidacion;

public partial class ReporteBalLiquidez : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ReporteBalLiquidez";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            txtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            ddlCodEstructura_SelectedIndexChanged(null, null);
        }
    }

    void GenXML()
    {
        string sPv_Error, sError;
        string anio;
        try
        {
            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);

            // anio = System.DateTime.Now.ToString("yyyy");
            anio = txtFechaFinal.Text.Substring(6);

            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dt = (new clsReportes((objGeneral)Session["servidor"])).ReporteLiquidez("1", "999999", txtFechaInicial.Text, txtFechaFinal.Text, "10",
                                                                             anio, objUse.SCodigoEmp, "", objUse.SCodigoUser,
                                                                             objUse.SNombreMaquina, out sPv_Error, out sError);
            if (sPv_Error.Length == 0)
            {
                if (sError.Length == 0)
                {
                    string RUC;
                    try
                    {
                        DataSet dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM temp_codigo_institucion_seps ", out sError));
                        if (sError.Length == 0)
                        {
                            RUC = dt1.Tables[0].Rows[0][0].ToString();
                        }
                        else
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RUC INSTITUCIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RUC INSTITUCIÓN");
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

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RUC INSTITUCIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RUC INSTITUCIÓN");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }




                    DataSet dt2 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from TEMP_REP_BALANCE_LIQUIDEZ ORDER BY CUE_CODIGO", out sError));

                    if (sError.Length == 0)
                    {
                        string ruta, rutaPrin, rutazip, md5;

                        ZipFile zip = new ZipFile();

                        rutaPrin = @"C:\ReportesLiquidez";
                        Directory.CreateDirectory(rutaPrin);

                        ruta = @"" + rutaPrin + "\\" + ddlCodEstructura.SelectedValue + "_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text;
                        Directory.CreateDirectory(ruta);

                        rutazip = ruta + "\\" + ddlCodEstructura.SelectedValue + "_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml";
                        md5 = @"" + ruta + "\\" + ddlCodEstructura.SelectedValue + "_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + "-hash" + ".txt"; ;//Nombre de archivo txt en cual se escribe el codigo hash del archivo XML
                        FileStream myFileStream = new FileStream(ruta + "\\" + ddlCodEstructura.SelectedValue + "_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml", FileMode.Create);
                        XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

                        writerxml.WriteStartDocument();

                        XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
                        XElement cabecera = new XElement("fondo",
                                            new XAttribute("estructura", ddlCodEstructura.SelectedValue),
                                            new XAttribute("rucEntidad", RUC),
                                            new XAttribute("fechaCorte", lblDia.Text + "/" + lblMes.Text + "/" + lblAnio.Text),
                                            new XAttribute("numRegistro", dt2.Tables[0].Rows.Count + 1),
                                            new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                                            new XAttribute(n1 + "schemaLocation", "http://www.seps.gob.ec/fondos fondo/fondo.xsd"),
                                            new XAttribute(XNamespace.None + "xmlns", "http://www.seps.gob.ec/fondos"));

                        for (int i = 0; i < dt2.Tables[0].Rows.Count; i++)
                        {
                            XElement elemento = new XElement("elemento",
                                                new XAttribute("codigoContable", dt2.Tables[0].Rows[i]["CUE_CODIGO"].ToString()),
                                                new XAttribute("saldoCuenta", Convert.ToDecimal(dt2.Tables[0].Rows[i]["SALDO"].ToString()).ToString("#####0.00")));
                            cabecera.Add(elemento);
                        }

                        cabecera.WriteTo(writerxml);
                        writerxml.Close();

                        clsMD5 Codigo = new clsMD5();
                        string cod_hash = Codigo.CalculateFileHash(rutazip, clsMD5.Algorithm.MD5);

                        FileStream outstream = new FileStream(md5, FileMode.OpenOrCreate, FileAccess.Write);
                        StreamWriter writer1 = new StreamWriter(outstream);
                        writer1.WriteLine(cod_hash);
                        writer1.Close();

                        zip.AddFile(rutazip, "");
                        zip.AddFile(md5, "");
                        zip.Save(ruta + ".zip");

                        if (Directory.Exists(ruta))
                        {
                            Directory.Delete(ruta, true);
                        }
                        Response.Redirect("~/printxls.aspx?archivo=" + ruta + ".zip");
                    }
                    else
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS LIQUIDEZ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS LIQUIDEZ");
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

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : REPORTE LIQUIDEZ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : REPORTE LIQUIDEZ");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : REPORTE LIQUIDEZ", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : REPORTE LIQUIDEZ");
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

    void GenReporteExcel()
    {
        string sPv_Error, sError;
        string a1;
        try
        {
            string anio;
            objUsario objUse = (objUsario)Session["usuarios"];

            anio = txtFechaFinal.Text.Substring(6);
            DataSet dt = (new clsReportes((objGeneral)Session["servidor"])).ReporteLiquidez("1", "999999", txtFechaInicial.Text, txtFechaFinal.Text, "10",
                                                                             anio, objUse.SCodigoEmp, "", objUse.SCodigoUser,
                                                                             objUse.SNombreMaquina, out sPv_Error, out sError);
            if (sPv_Error.Length == 0)
            {
                if (sError.Length == 0)
                {

                    DataSet dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from TEMP_REP_BALANCE_LIQUIDEZ ORDER BY CUE_CODIGO", out sError));

                    if (sError.Length == 0)
                    {
                        string rutaPrin = @"C:\ReportesLiquidez";
                        Directory.CreateDirectory(rutaPrin);

                        string subruta = @"" + rutaPrin + "\\ArchivosExcel";
                        Directory.CreateDirectory(subruta);

                        var wbCli = new XLWorkbook();
                        wbCli.Worksheets.Add(dt1.Tables[0]);
                        a1 = subruta + "\\ReporteLiquidez.xlsx";
                        wbCli.SaveAs(subruta + "\\ReporteLiquidez.xlsx");

                        Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\" + "ReporteLiquidez.xlsx");
                    }
                    else
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR REPORTE LIQUIDEZ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR REPORTE LIQUIDEZ");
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

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : REPORTE LIQUIDEZ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : REPORTE LIQUIDEZ");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : REPORTE LIQUIDEZ", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : REPORTE LIQUIDEZ");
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

    protected void ddlCodEstructura_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txtCodEstructura.Text = ddlCodEstructura.SelectedValue;

            txtFechaInicial.Text = "01/01/" + System.DateTime.Now.Year;


            if (ddlCodEstructura.SelectedValue == "F11")//REPORTE MENSUAL
            {
                string DF;
                DF = System.DateTime.DaysInMonth(System.DateTime.Now.Year, System.DateTime.Now.Month).ToString();

                //txtFechaInicial.Text = "01/" + System.DateTime.Now.ToString("MM") + "/" + System.DateTime.Now.Year;
                txtFechaFinal.Text = DF + "/" + System.DateTime.Now.ToString("MM") + "/" + System.DateTime.Now.Year;
            }

            if (ddlCodEstructura.SelectedValue == "F12")//REPORTE QUINCENAL
            {
                if (int.Parse(System.DateTime.Now.ToString("dd")) <= 15)
                {
                    // txtFechaInicial.Text = "01/" + System.DateTime.Now.ToString("MM") + "/" + System.DateTime.Now.Year;
                    txtFechaFinal.Text = "15" + "/" + System.DateTime.Now.ToString("MM") + "/" + System.DateTime.Now.Year;
                }
                else
                {
                    string DF;
                    DF = System.DateTime.DaysInMonth(System.DateTime.Now.Year, System.DateTime.Now.Month).ToString();

                    //txtFechaInicial.Text = "16/" + System.DateTime.Now.ToString("MM") + "/" + System.DateTime.Now.Year;
                    txtFechaFinal.Text = DF + "/" + System.DateTime.Now.ToString("MM") + "/" + System.DateTime.Now.Year;
                }
            }

            if (ddlCodEstructura.SelectedValue == "F13")//REPORTE DIARIO
            {
                //txtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
                txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            }

            if (ddlCodEstructura.SelectedValue == "F14")//REPORTE SEMANAL
            {
                /*int d = 7;
                DateTime fecha2 = Convert.ToDateTime(txtFechaFinal.Text);
                string fecha = fecha2.AddDays(-d).ToString("dd/MM/yyyy");
                txtFechaInicial.Text = fecha;*/

                txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            }

        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR ESTRUCTURA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR ESTRUCTURA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void btnExcel_Click(object sender, EventArgs e)
    {
        DateTime date;

        if (txtCodEstructura.Text.Length != 0)
        {
            if (txtFechaFinal.Text.Length != 0 && txtFechaInicial.Text.Length != 0)
            {
                if (DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                    System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                    System.Globalization.DateTimeStyles.None, out date))
                {
                    GenReporteExcel();
                }
                else
                {
                    OKMessageBox1.ShowMessage("Una de las Fechas no tiene el Formato Correcto...(dd/MM/yyyy)");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y la Fecha Final...");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar el Codigo de la Estructura...");
        }

    }
    protected void btnGenerarZip_Click(object sender, EventArgs e)
    {
        DateTime date;

        if (txtCodEstructura.Text.Length != 0)
        {
            if (txtFechaFinal.Text.Length != 0 && txtFechaInicial.Text.Length != 0)
            {
                if (DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                    System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                    System.Globalization.DateTimeStyles.None, out date))
                {
                    GenXML();
                }
                else
                {
                    OKMessageBox1.ShowMessage("Una de las Fechas no tiene el Formato Correcto...(dd/MM/yyyy)");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y la Fecha Final...");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar el Codigo de la Estructura...");
        }
    }
}