using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDatosGeneradorReportes;
using Ionic.Zip;
using System.IO;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using ClosedXML.Excel;
using CapaDeValidacion;

public partial class GeneradorReportes_ReporteBCEProductosFinancieros : System.Web.UI.Page
{
    string sPvError, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ReporteBCEProductosFinancieros";
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public class Checksum
    {
        public string CalculateFileHash(string filename, Algorithm alg)
        {
            HashAlgorithm hash = GetHashProvider(alg);
            FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);

            string resul = ArrayToString(hash.ComputeHash(fs));
            fs.Close();

            return resul;
        }

        private string ArrayToString(byte[] byteArray)
        {
            StringBuilder sb = new StringBuilder(byteArray.Length);

            for (int i = 0; i < byteArray.Length; i++)
            {
                sb.Append(byteArray[i].ToString("X2"));
            }
            return sb.ToString();
        }

        private HashAlgorithm GetHashProvider(Algorithm alg)
        {
            switch (alg)
            {
                case Algorithm.MD5:
                    return new MD5CryptoServiceProvider();
                case Algorithm.SHA1:
                    return new SHA1CryptoServiceProvider();
                case Algorithm.SHA256:
                    return new SHA256Managed();
                case Algorithm.SHA384:
                    return new SHA384Managed();
                case Algorithm.SHA512:
                    return new SHA512Managed();
                default:
                    throw new Exception("No es Valido...");
            }
        }
    }

    public enum Algorithm
    {
        MD5,
        SHA1,
        SHA256,
        SHA384,
        SHA512
    }

    private void Texto()
    {
        string ruta, rutaPrin, rutazipBCE01, rutazipBCE02;

        try
        {
            string Fecha, Codigo, NumReg, FechaInicial, FechaFinal;

            FechaInicial = Convert.ToDateTime(txtFechaInicial.Text.ToString()).ToShortDateString();
            FechaFinal = Convert.ToDateTime(txtFechaFinal.Text.ToString()).ToShortDateString();

            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);


            ZipFile zip = new ZipFile();

            rutaPrin = @"C:\tempReporteBCE";
            Directory.CreateDirectory(rutaPrin);



            DataSet dsBCE1 = (new clsReportes((objGeneral)Session["servidor"])).ReporteEstructuraBCE01(FechaInicial, FechaFinal, out sPvError, out sError);
            if (sPvError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: BCE01", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: BCE01");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            if (sError.Length != 0)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: BCE01", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: BCE01");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataSet dsBCE2 = (new clsReportes((objGeneral)Session["servidor"])).ReporteEstructuraBCE02(FechaInicial, FechaFinal, out sPvError, out sError);
            if (sPvError.Length != 0)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: BCE02", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: BCE02");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: BCE02", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: BCE02");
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

                DataSet dt1 = new DataSet();
                DataSet dt2 = new DataSet();
                DataSet dt3 = new DataSet();
                DataSet dt4 = new DataSet();
                DataSet dt5 = new DataSet();

                DataTable dt = new DataTable();

                dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select   to_char(fecha_reporte,'DD/MM/YYYY')fecha_reporte,tipoidentificacion, identificacion , " +
                                                                                         " fechanacimiento, sexo, numcuenta, tipocuenta, " +
                                                                                         " clasecuenta, estadocuenta, fechaapertura, fechacierrecuenta, " +
                                                                                         " tarjetadebito, causalcierre, provincia, canton, " +
                                                                                         " parroquia, fechaulttransaccion, fechavencimiento, bandamaduracion, " +
                                                                                         " plazo, saldo, " +
                                                                                         " estadocliente" +
                                                                                         " from TEMP_BCE_01", out sError));

                dt2 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select to_char(fecha_reporte,'DD/MM/YYYY')fecha_reporte,  tipoidentificacion ,  numeroidentificacion,  genero , " +
                                                                                         " fechanacimiento, numero_operacion, " +
                                                                                         " fechaconsesion, fechavencimiento, " +
                                                                                         " tipocredito, estadooperacion, marcatarjeta, " +
                                                                                         " provincia, canton, " +
                                                                                         " parroquia, saldo, " +
                                                                                         " codigocuenta, " +
                                                                                         " estadocliente " +
                                                                                         " from TEMP_BCE_02", out sError));

                dt3 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TO_CHAR(FECHA,'DD/MM/YYYY')FECHA , codigo, total from temp_bce_cab_01", out sError));

                dt4 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TO_CHAR(FECHA,'DD/MM/YYYY')FECHA , codigo, total from temp_bce_cab_02", out sError));

                dt5 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from sifv_empresas", out sError));

                Fecha = dt3.Tables[0].Rows[0]["FECHA"].ToString();
                Codigo = dt3.Tables[0].Rows[0]["CODIGO"].ToString();
                NumReg = dt3.Tables[0].Rows[0]["TOTAL"].ToString();

                ruta = @"" + rutaPrin + "\\INCF" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text;
                Directory.CreateDirectory(ruta);


                if (sError.Length == 0)
                {
                    //---INICIO BCE01
                    dt = dt1.Tables[0];

                    rutazipBCE01 = @"" + ruta + "\\" + "BCE01" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text + ".txt";
                    string md5 = @"" + ruta + "\\" + "BCE01" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text + ".MD5";

                    StreamWriter objWrite = new StreamWriter(@"" + ruta + "\\" + "BCE01" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text + ".txt");
                    objWrite.WriteLine(Fecha + "\t" + Codigo + "\t" + dt5.Tables[0].Rows[0]["RUC"].ToString() + "\t" + NumReg);

                    int i = 0;
                    foreach (DataRow dr in dt.Rows)
                    {
                        i++;
                        string sLinea = "", linea = "";
                        foreach (DataColumn dc in dt.Columns)
                        {
                            sLinea += dr[dc].ToString().Trim() + "\t";// + 
                        }

                        if (i != int.Parse(NumReg))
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
                    //---FIN BCE01


                    //---INICIO BCE02

                    Fecha = dt4.Tables[0].Rows[0]["FECHA"].ToString();
                    Codigo = dt4.Tables[0].Rows[0]["CODIGO"].ToString();
                    NumReg = dt4.Tables[0].Rows[0]["TOTAL"].ToString();

                    dt = dt2.Tables[0];

                    rutazipBCE02 = @"" + ruta + "\\" + "BCE02" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text + ".txt";
                    //string md5 = @"" + ruta + "\\" + "BCE01" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text + ".MD5";

                    StreamWriter objWriteBCE2 = new StreamWriter(@"" + ruta + "\\" + "BCE02" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text + ".txt");
                    objWriteBCE2.WriteLine(Fecha + "\t" + Codigo + "\t" + dt5.Tables[0].Rows[0]["RUC"].ToString() + "\t" + NumReg);

                    int j = 0;
                    foreach (DataRow dr in dt.Rows)
                    {
                        j++;
                        string sLinea = "", linea = "";
                        foreach (DataColumn dc in dt.Columns)
                        {
                            sLinea += dr[dc].ToString().Trim() + "\t";// + 
                        }

                        if (j != int.Parse(NumReg))
                        {
                            linea = sLinea.Substring(0, sLinea.Length - 1);
                            objWriteBCE2.WriteLine(linea);
                        }
                        else
                        {
                            linea = sLinea.Substring(0, sLinea.Length - 1);
                            objWriteBCE2.Write(linea);
                        }
                    }
                    objWriteBCE2.Close();


                    /*Checksum chk = new Checksum();
                    string cod_hash = chk.CalculateFileHash(rutazip, Algorithm.MD5);


                    FileStream outstream = new FileStream(md5, FileMode.OpenOrCreate, FileAccess.Write);
                    StreamWriter writer1 = new StreamWriter(outstream);
                    writer1.WriteLine(cod_hash);
                    writer1.Close();*/

                    zip.AddFile(rutazipBCE01, "");
                    zip.AddFile(rutazipBCE02, "");

                    zip.Save(ruta + ".zip");

                    if (Directory.Exists(ruta))
                    {
                        Directory.Delete(ruta, true);
                    }
                    Response.Redirect("~/printxls.aspx?archivo=" + ruta + ".zip");
                    // OKMessageBox1.ShowMessage("Archivo Generado en..." + ruta);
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : REPORTE ESTRUCTURA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : REPORTE ESTRUCTURA");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REPORTE ESTRUCTURA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REPORTE ESTRUCTURA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GenerarEXCEL()
    {
        btnExcel.Enabled = false;
        string FechaInicial, FechaFinal;
        ZipFile zipArchivos = new ZipFile();
        string a1, a2;

        FechaInicial = Convert.ToDateTime(txtFechaInicial.Text.ToString()).ToShortDateString();
        FechaFinal = Convert.ToDateTime(txtFechaFinal.Text.ToString()).ToShortDateString();

        DataSet dsBCE1 = (new clsReportes((objGeneral)Session["servidor"])).ReporteEstructuraBCE01(FechaInicial, FechaFinal, out sPvError, out sError);
        if (sPvError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: BCE01", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: BCE01");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
        if (sError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: BCE01", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: BCE01");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        DataSet dsBCE2 = (new clsReportes((objGeneral)Session["servidor"])).ReporteEstructuraBCE02(FechaInicial, FechaFinal, out sPvError, out sError);
        if (sPvError.Length != 0)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: BCE02", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: BCE02");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
        if (sError.Length != 0)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: BCE02", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: BCE02");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        try
        {
            DataSet dt1 = new DataSet();
            DataSet dt2 = new DataSet();

            dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from TEMP_BCE_01", out sError));

            dt2 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from TEMP_BCE_02", out sError));


            string rutaPrin = @"C:\tempReporteBCE";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivosExcel";
            Directory.CreateDirectory(subruta);

            var wbCli = new XLWorkbook();
            wbCli.Worksheets.Add(dt1.Tables[0]);
            a1 = subruta + "\\TEMP_BCE_01.xlsx";
            wbCli.SaveAs(subruta + "\\TEMP_BCE_01.xlsx");


            var wbPro = new XLWorkbook();
            wbPro.Worksheets.Add(dt2.Tables[0]);
            a2 = subruta + "\\TEMP_BCE_02.xlsx";
            wbPro.SaveAs(subruta + "\\TEMP_BCE_02.xlsx");


            zipArchivos.AddFile(a1, "");
            zipArchivos.AddFile(a2, "");

            zipArchivos.Save(subruta + ".zip");


            if (Directory.Exists(subruta))
            {
                Directory.Delete(subruta, true);
            }
            Response.Redirect("~/printxls.aspx?archivo=" + subruta + ".zip");


            //OKMessageBox1.ShowMessage("Reportes Generados en..." + subruta,"ATENCION");
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS SQL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS SQL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnGenerarZip_Click(object sender, EventArgs e)
    {
        Texto();
    }

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        GenerarEXCEL();
    }
}