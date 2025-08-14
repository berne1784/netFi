using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosDAL;
using System.Data;
using Ionic.Zip;
using System.IO;
using ClosedXML.Excel;
using System.Security.Cryptography;
using System.Text;
using CapaDatosGeneradorReportes;
using CapaDatosObjetos;
using CapaDeValidacion;

public partial class Reporterecaudacionpubbc : System.Web.UI.Page
{
    string sError, sPvError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ReporteRecaudacionPubbc";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        if (!IsPostBack)
        {
            //txtFechaInicial.Text = "01/01/1900";
        }
    }

    void GenerarReporte()
    {
        try
        {
            string Fecha, FechaInicial, FechaFinal;
            string sCodMes, sMes = "", sFecha, sRucEntPublicat, sTipoServicio, sCanal, sProvincia, sCanton, sParroquia, sNroTransaccion, sMontoTransa, sCodigoIdentificador, sFechacorte, sCuentaBancoCentral, snumcuentabanco;
            string sRucCoopertiva, sNumRegistros, sNombreCoac;

            FechaInicial = Convert.ToDateTime(txtFechaInicial.Text.ToString()).ToShortDateString();
            FechaFinal = Convert.ToDateTime(txtFechaFinal.Text.ToString()).ToShortDateString();

            lblDia.Text = txtFechaInicial.Text.Substring(0, 2);
            lblMes.Text = txtFechaInicial.Text.Substring(3, 2);
            lblAnio.Text = txtFechaInicial.Text.Substring(6);


            ZipFile zip = new ZipFile();

            rutaPrin = @"C:\ReporteInfRecaudacionPublica(BC)";
            Directory.CreateDirectory(rutaPrin);

            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteInformacionRecaudacionPublica(txtFechaInicial.Text, txtFechaFinal.Text, out sError);

            if (sError.Length != 0)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : REPORTE RECAUDACION PUBLICA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : REPORTE RECAUDACION PUBLICA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            if (sError.Length == 0)
            {

                DataSet dt1 = new DataSet();
                DataSet dt2 = new DataSet();
                DataSet dt3 = new DataSet();

                DataTable dt = new DataTable();

                dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select codigo_identificador, to_char(fecha_corte,'DD/MM/YYYY')fecha_corte, nombre_cooperativa,  ruc_cooperativa, reg_detalle from TEMP_BC_CAB_IRP ", out sError));
                if (sError.Length > 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : OBTENER DATOS CABECERA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : OBTENER DATOS CABECERA");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                sNombreCoac = dt1.Tables[0].Rows[0]["nombre_cooperativa"].ToString();
                sRucCoopertiva = dt1.Tables[0].Rows[0]["ruc_cooperativa"].ToString();
                sNumRegistros = dt1.Tables[0].Rows[0]["reg_detalle"].ToString();

                dt2 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select ruc_ent_publica ,tipo_servicio ,canal ,provincia ,canton ,parroquia ,nro_transa ,trim(to_char(monto_transa,'999999999.99'))monto_transa from temp_bc_detalle_irp ", out sError));
                if (sError.Length > 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : OBTENER DATOS DETALLE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : OBTENER DATOS DETALLE");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                dt3 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT cuen_numero_cuenta, CTA_cTE_IFI FROM CAPTA_SRP_CUENTAS WHERE ROWNUM=1 ", out sError));
                if (sError.Length > 0)
                {
                    // OKMessageBox1.ShowMessage("Error al Obtener datos de la Cuenta del Banco Central " + sError);
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : OBTENER DATOS CUENTA(BANCO CENTRAL)", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : OBTENER DATOS CUENTA(BANCO CENTRAL)");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }


                sRucEntPublicat = dt2.Tables[0].Rows[0]["ruc_ent_publica"].ToString();
                sTipoServicio = dt2.Tables[0].Rows[0]["tipo_servicio"].ToString();
                sCanal = dt2.Tables[0].Rows[0]["canal"].ToString();
                sProvincia = dt2.Tables[0].Rows[0]["provincia"].ToString();
                sCanton = dt2.Tables[0].Rows[0]["canton"].ToString();
                sParroquia = dt2.Tables[0].Rows[0]["parroquia"].ToString();
                sNroTransaccion = dt2.Tables[0].Rows[0]["nro_transa"].ToString();
                sMontoTransa = dt2.Tables[0].Rows[0]["monto_transa"].ToString();
                sCodigoIdentificador = dt1.Tables[0].Rows[0]["codigo_identificador"].ToString();
                sCuentaBancoCentral = dt3.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString();
                snumcuentabanco = dt3.Tables[0].Rows[0]["CTA_cTE_IFI"].ToString();
                sFechacorte = dt1.Tables[0].Rows[0]["fecha_corte"].ToString();



                StreamWriter objWrite = null;
                if (sError.Length == 0)
                {
                    dt = dt2.Tables[0];
                    if (ddlCodEstructura.SelectedItem.Value == "V1")
                    {
                        ////rutazip = @"" + ruta + "\\IRP" + "" + sCuentaBancoCentral + lblDia.Text + lblMes.Text + lblAnio.Text + ".txt";
                        //ruta = @"" + rutaPrin+"\\IRP_" + lblMes.Text + lblAnio.Text+"_" + snumcuentabanco;

                        ////StreamWriter objWrite = new StreamWriter(@"" + ruta + "\\IRP" + "" + sCuentaBancoCentral + lblDia.Text + lblMes.Text + lblAnio.Text + ".txt");
                        //StreamWriter objWrite = new StreamWriter(@"" + rutaPrin + "\\IRP_" + lblMes.Text + lblAnio.Text + "_" + snumcuentabanco + ".txt");
                        //objWrite.WriteLine( sCodigoIdentificador + "," + sFechacorte);

                        ///CAMBIO 09-ABRIL 2019 DEBE SALIR 3700136_032019_COAC.GAÑANSOL_IRP1
                        rutazip = @"" + ruta + "\\IRP" + "" + sCuentaBancoCentral + lblDia.Text + lblMes.Text + lblAnio.Text + ".txt";
                        ruta = @"" + rutaPrin + "\\" + snumcuentabanco + "_" + lblMes.Text + lblAnio.Text + "_" + sNombreCoac + "_IRP";
                        objWrite = new StreamWriter(@"" + rutaPrin + "\\" + snumcuentabanco + "_" + lblMes.Text + lblAnio.Text + "_" + sNombreCoac + "_IRP" + ".txt");
                        objWrite.WriteLine(sCodigoIdentificador + "," + sFechacorte);

                    }

                    if (ddlCodEstructura.SelectedItem.Value == "V2")
                    {
                        //oficio -28-sep-2021  nombre del archivo, cabecera y tipo de archivo

                        string sPeriodicidad = "M";
                        ruta = @"" + rutaPrin + "\\" + "IRPC1" + sPeriodicidad + sRucCoopertiva + lblDia.Text + lblMes.Text + lblAnio.Text + sNumRegistros;
                        objWrite = new StreamWriter(@"" + ruta + ".csv");

                        objWrite.WriteLine("IRPC1" + sPeriodicidad + sRucCoopertiva + lblDia.Text + lblMes.Text + lblAnio.Text + sNumRegistros);

                    }

                    int i = 0;
                    foreach (DataRow dr in dt.Rows)
                    {
                        i++;
                        string sLinea = "", linea = "";
                        foreach (DataColumn dc in dt.Columns)
                        {
                            sLinea += dr[dc].ToString().Trim() + ",";// + 
                        }

                        if (i != int.Parse(sNumRegistros))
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

                    if (ddlCodEstructura.SelectedItem.Value == "V1")
                    {
                        Response.Redirect("~/printxls.aspx?archivo=" + ruta + ".txt");
                    }
                    if (ddlCodEstructura.SelectedItem.Value == "V2")
                    {
                        Response.Redirect("~/printxls.aspx?archivo=" + ruta + ".csv");
                    }
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CONSULTA DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CONSULTA DATOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERA REPORTE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERA REPORTE");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERA REPORTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERA REPORTE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    string ruta, rutaPrin, rutazip;
    void GenExcel()
    {
        try
        {
            string Fecha, FechaInicial, FechaFinal;
            string sCodMes, sMes = "", sFecha, sRucEntPublicat, sTipoServicio, sCanal, sProvincia, sCanton, sParroquia, sNroTransaccion, sMontoTransa, sCodigoIdentificador, sFechacorte;

            //ZipFile zipArchivos = new ZipFile();
            string a1;

            FechaInicial = Convert.ToDateTime(txtFechaInicial.Text.ToString()).ToShortDateString();
            FechaFinal = Convert.ToDateTime(txtFechaFinal.Text.ToString()).ToShortDateString();


            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);

            rutaPrin = @"C:\ReporteInfRecaudacionPub(BC)";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ReporteInfRecaudacionPub(BC)";
            Directory.CreateDirectory(subruta);

            ZipFile zip = new ZipFile();

            string rutazip1, rutazip2;

            rutazip1 = @"" + subruta + "\\" + "IRPCab.xlsx";
            rutazip2 = @"" + subruta + "\\" + "IRPDet.xlsx";


            Directory.CreateDirectory(rutaPrin);

            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteInformacionRecaudacionPublica(FechaInicial, FechaFinal, out sError);
            DataSet ds0 = new DataSet();
            DataSet ds1 = new DataSet();
            try
            {
                ds0 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select codigo_identificador, to_char(fecha_corte,'DD/MM/YYYY')fecha_corte from TEMP_BC_CAB_IRP ", out sError));
                if (sError.Length > 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : OBTENER DATOS CABECERA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : OBTENER DATOS CABECERA");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                if (sError.Length == 0)
                {
                    if (ds0.Tables[0].Rows.Count != 0)
                    {
                        var wbCli = new XLWorkbook();
                        wbCli.Worksheets.Add(ds0.Tables[0]);
                        a1 = subruta + "\\" + "IRPCab.xlsx";
                        wbCli.SaveAs(subruta + "\\" + "IRPCab.xlsx");

                        zip.AddFile(rutazip1, "");
                    }

                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS ARCHIVO EXCEL (RecaudacionPubCab)", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS ARCHIVO EXCEL (RecaudacionPubCab)");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS ARCHIVO EXCEL (RecaudacionPubCab)", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS ARCHIVO EXCEL (RecaudacionPubCab)");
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
                ds1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select ruc_ent_publica ,tipo_servicio ,canal ,provincia ,canton ,parroquia ,nro_transa ,monto_transa from temp_bc_detalle_irp ", out sError));
                if (sError.Length > 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : OBTENER DATOS DETALLE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : OBTENER DATOS DETALLE");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                if (sError.Length > 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : OBTENER DATOS DETALLE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : OBTENER DATOS DETALLE");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                if (sError.Length == 0)
                {
                    if (ds0.Tables[0].Rows.Count != 0)
                    {
                        var wbCli = new XLWorkbook();
                        wbCli.Worksheets.Add(ds1.Tables[0]);
                        a1 = subruta + "\\" + "IRPDet.xlsx";
                        wbCli.SaveAs(subruta + "\\" + "IRPDet.xlsx");

                        zip.AddFile(rutazip2, "");
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS ARCHIVO EXCEL (RecaudacionPubDet)", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS ARCHIVO EXCEL (RecaudacionPubDet)");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS ARCHIVO EXCEL (RecaudacionPubDet)", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS ARCHIVO EXCEL (RecaudacionPubDet)");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            zip.Save(subruta + ".zip");

            if (Directory.Exists(subruta))
            {
                Directory.Delete(subruta, true);
            }

            Response.Redirect("~/printxls.aspx?archivo=" + subruta + ".zip");
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }

    protected void btnCierreEstructura_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta Seguro de Realizar el Cierre de Estructura?");
    }
    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        DateTime date;
        if (txtFechaFinal.Text.Length != 0)
        {
            if (DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date))
            {
                //  CierreEstructuras();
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

    protected void btnGenerarZip_Click(object sender, EventArgs e)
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

    protected void btnGenerarExcel_Click(object sender, EventArgs e)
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
}