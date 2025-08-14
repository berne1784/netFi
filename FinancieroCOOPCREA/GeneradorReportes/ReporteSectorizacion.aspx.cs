using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosGeneradorReportes;
using CapaDatosObjetos;
using Ionic.Zip;
using System.IO;
using ClosedXML.Excel;
using System.Security.Cryptography;
using System.Text;
using CapaDeValidacion;

public partial class ReporteSectorizacion : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ReporteSectorizacion";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        if (!IsPostBack)
        {
            //txtFechaInicial.Text = "01/01/1900";
        }
    }

    protected void btnGenerar_Click(object sender, EventArgs e)
    {
        DateTime date;
        if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
        {
            if (DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
            System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
            System.Globalization.DateTimeStyles.None, out date))
            {
                GenerarReporte();
            }
            else
            {
                OKMessageBox1.ShowMessage("Una de las Fechas no Tiene el Formato Correcto...(dd/MM/yyyy)");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y la Fecha Final...", "SECTORIZACION");
        }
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
                GenExcel();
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

    protected void btnCierreEstructura_Click(object sender, EventArgs e)
    {

    }
    string ruta, rutaPrin, rutazip;
    void GenerarReporte()
    {
        try
        {
            string Fecha, FechaInicial, FechaFinal;
            string sCodMes, sMes = "", sFecha, sCodigoEst, sCodigoEntidad, sNRregistros, sValor;

            FechaInicial = Convert.ToDateTime(txtFechaInicial.Text.ToString()).ToShortDateString();
            FechaFinal = Convert.ToDateTime(txtFechaFinal.Text.ToString()).ToShortDateString();

            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);


            ZipFile zip = new ZipFile();

            rutaPrin = @"C:\ReporteSectorizacion(BC)";
            Directory.CreateDirectory(rutaPrin);



            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteSectorizacion(FechaInicial, FechaFinal, out sError);

            if (sError.Length == 0)
            {

                DataSet dt1 = new DataSet();
                DataSet dt2 = new DataSet();

                DataTable dt = new DataTable();

                //dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select CUE_CODIGO, SECTOR, SCAPITAL_B11 from temp_bc_sectorizacion", out sError));
                dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select CUE_CODIGO, SECTOR,to_char(SCAPITAL_B11,'999999990.00')scaptal_b11 from temp_bc_sectorizacion", out sError));

                dt2 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select CODIGO_ESTRUCTURA, CODIGO_ENTIDAD, TO_CHAR(FECHA_DATOS,'DD/MM/YYYY')FECHA_DATOS, NRO_REGISTROS, VALOR from temp_bc_cab_sectorizacion", out sError));


                sCodigoEst = dt2.Tables[0].Rows[0]["CODIGO_ESTRUCTURA"].ToString();
                sCodigoEntidad = dt2.Tables[0].Rows[0]["CODIGO_ENTIDAD"].ToString();
                sFecha = dt2.Tables[0].Rows[0]["FECHA_DATOS"].ToString();
                sNRregistros = dt2.Tables[0].Rows[0]["NRO_REGISTROS"].ToString();
                sValor = dt2.Tables[0].Rows[0]["VALOR"].ToString();

                //ruta = @"" + rutaPrin + "\\TINS" + sCodigoEst + "M" + sCodigoEntidad + lblDia.Text + lblMes.Text + lblAnio.Text + ".txt";
                //Directory.CreateDirectory(ruta);


                if (sError.Length == 0)
                {
                    dt = dt1.Tables[0];


                    //ruta = @"" + rutaPrin + "\\TINS" + sCodigoEst + "M" + sCodigoEntidad + lblDia.Text + lblMes.Text + lblAnio.Text;
                    string fechareporte = "";
                    fechareporte = lblDia.Text + "/" + lblMes.Text + "/" + lblAnio.Text;
                    ruta = @"" + rutaPrin + "\\" + sCodigoEst + "D" + sCodigoEntidad + lblDia.Text + lblMes.Text + lblAnio.Text;
                    //string md5 = @"" + ruta + "\\" + "TINS" + sCodigoEntidad + lblDia.Text + lblMes.Text + lblAnio.Text + ".MD5";

                    // StreamWriter objWrite = new StreamWriter(@"" + rutaPrin + "\\"  + sCodigoEst+sCodigoEntidad + fechareporte +sNRregistros+sValor+".txt");
                    StreamWriter objWrite = new StreamWriter(@"" + rutaPrin + "\\" + sCodigoEst + "D" + sCodigoEntidad + lblDia.Text + lblMes.Text + lblAnio.Text + ".txt");
                    objWrite.WriteLine(sCodigoEst + "\t" + sCodigoEntidad + "\t" + fechareporte + "\t" + sNRregistros + "\t" + sValor);

                    int i = 0;
                    foreach (DataRow dr in dt.Rows)
                    {
                        i++;
                        string sLinea = "", linea = "";
                        foreach (DataColumn dc in dt.Columns)
                        {
                            sLinea += dr[dc].ToString().Trim() + "\t";// + 
                        }

                        if (i != int.Parse(sNRregistros))
                        {
                            linea = sLinea.Substring(0, sLinea.Length - 1);
                            objWrite.WriteLine(linea);
                        }
                        else
                        {
                            linea = sLinea.Substring(0, sLinea.Length - 1);
                            objWrite.Write(linea);
                        }
                    }
                    objWrite.Close();

                    //Checksum chk = new Checksum();
                    //string cod_hash = chk.CalculateFileHash(rutazip, Algorithm.MD5);


                    //FileStream outstream = new FileStream(md5, FileMode.OpenOrCreate, FileAccess.Write);
                    //StreamWriter writer1 = new StreamWriter(outstream);
                    //writer1.WriteLine(cod_hash);
                    //writer1.Close();

                    //zip.AddFile(rutazip, "");
                    //zip.AddFile(md5, "");

                    //zip.Save(ruta + ".zip");

                    //if (Directory.Exists(ruta))
                    //{
                    //    Directory.Delete(ruta, true);
                    //}
                    Response.Redirect("~/printxls.aspx?archivo=" + ruta + ".txt");
                    // OKMessageBox1.ShowMessage("Archivo Generado en..." + ruta);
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
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : REPORTE SECTORIZACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : REPORTE SECTORIZACION");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REPORTE SECTORIZACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REPORTE SECTORIZACION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GenExcel()
    {
        try
        {
            string Fecha, FechaInicial, FechaFinal;
            string sCodMes, sMes = "", sFecha, sCodigoEst, sCodigoEntidad, sNRregistros, sValor;

            //ZipFile zipArchivos = new ZipFile();
            string a1;

            FechaInicial = Convert.ToDateTime(txtFechaInicial.Text.ToString()).ToShortDateString();
            FechaFinal = Convert.ToDateTime(txtFechaFinal.Text.ToString()).ToShortDateString();


            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);

            rutaPrin = @"C:\ReporteSectorizacion(BC)";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivoExcel";
            Directory.CreateDirectory(subruta);

            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteSectorizacion(FechaInicial, FechaFinal, out sError);

            if (sError.Length == 0)
            {

                DataSet dt1 = new DataSet();
                DataSet dt2 = new DataSet();

                DataTable dt = new DataTable();

                dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select CUE_CODIGO, SECTOR, SCAPITAL_B11 from temp_bc_sectorizacion", out sError));

                dt2 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select CODIGO_ESTRUCTURA, CODIGO_ENTIDAD, TO_CHAR(FECHA_DATOS,'DD/MM/YYYY')FECHA_DATOS, NRO_REGISTROS, VALOR from temp_bc_cab_sectorizacion", out sError));


                sCodigoEst = dt2.Tables[0].Rows[0]["CODIGO_ESTRUCTURA"].ToString();
                sCodigoEntidad = dt2.Tables[0].Rows[0]["CODIGO_ENTIDAD"].ToString();
                sFecha = dt2.Tables[0].Rows[0]["FECHA_DATOS"].ToString();
                sNRregistros = dt2.Tables[0].Rows[0]["NRO_REGISTROS"].ToString();
                sValor = dt2.Tables[0].Rows[0]["VALOR"].ToString();

                if (sError.Length == 0)
                {
                    string fechareporte = "";
                    fechareporte = lblDia.Text + "/" + lblMes.Text + "/" + lblAnio.Text;
                    dt = dt1.Tables[0];
                    var wbCli = new XLWorkbook();
                    wbCli.Worksheets.Add(dt1.Tables[0]);
                    a1 = rutaPrin + "\\" + sCodigoEst + "M" + lblDia.Text + lblMes.Text + lblAnio.Text + ".xlsx";
                    wbCli.SaveAs(subruta + "\\" + sCodigoEst + "M" + lblDia.Text + lblMes.Text + lblAnio.Text + ".xlsx");



                    Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\" + sCodigoEst + "M" + lblDia.Text + lblMes.Text + lblAnio.Text + ".xlsx");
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
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : REPORTE SECTORIZACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : REPORTE SECTORIZACION");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REPORTE SECTORIZACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REPORTE SECTORIZACION");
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
        DateTime date;
        if (txtFechaFinal.Text.Length != 0)
        {
            if (DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date))
            {
                // CierreEstructuras();
            }
            else
            {
                OKMessageBox1.ShowMessage("La Fecha no tiene el Formato Correcto...(dd/MM/yyyy)");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Final...");
        }
    }
}