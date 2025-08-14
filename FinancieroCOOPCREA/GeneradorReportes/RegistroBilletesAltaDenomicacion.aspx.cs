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

public partial class RegistroBilletesAltaDenomicacion : System.Web.UI.Page
{
    string sError, sPvError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "RegistroBilletesAltaDenomicacion";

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
            string sCodMes, sMes = "", sFecha, sCodigo, sRucCooperativa, sFechacorte, sMontototal, scodigo_ciudad, sNumeroRegistros, sTotalDeposito;

            FechaInicial = Convert.ToDateTime(txtFechaInicial.Text.ToString()).ToShortDateString();
            FechaFinal = Convert.ToDateTime(txtFechaFinal.Text.ToString()).ToShortDateString();

            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);


            ZipFile zip = new ZipFile();

            rutaPrin = @"C:\Deposito_Alta";
            Directory.CreateDirectory(rutaPrin);

            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteAltaDenominacion(txtFechaInicial.Text, txtFechaFinal.Text,out sPvError, out sError);

            if (sError.Length != 0)
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : REPORTE ALTA DENOMINACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : REPORTE ALTA DENOMINACION");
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

                dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select codigo, fecha_corte, nro_reg, total_deposito, codigo_ciudad, ruc_cooperativa from temp_bce_cab_alta_denom  where rownum=1", out sError));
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
                else
                {
                    if (dt1.Tables[0].Rows.Count == 0)
                    {
                        OKMessageBox1.ShowMessage("No Existen datos para generar la cabecera " + sError);
                        return;
                    }
                }

                dt2 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select to_char(fecha_transa,'DD/MM/YYYY') fecha_Transaccion, codigooficina codigo_agencia, parroquia, tipo_identificacion  tipo_identificacion_cliente, nro_identificacion Numero_Identificacion_cliente, nombres Nombre_Cliente, denominacion,monto_total from TEMP_BCE_ALTA_DENOM ", out sError));
                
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
                else
                {
                    if (dt2.Tables[0].Rows.Count == 0)
                    {
                        OKMessageBox1.ShowMessage("No Existen datos para generar el Detalle " + sError);
                        return;
                    }
                }



                sCodigo = dt1.Tables[0].Rows[0]["codigo"].ToString();
                scodigo_ciudad = dt1.Tables[0].Rows[0]["codigo_ciudad"].ToString();
                sNumeroRegistros = dt1.Tables[0].Rows[0]["nro_reg"].ToString();
                sTotalDeposito = dt1.Tables[0].Rows[0]["total_deposito"].ToString();
                sFechacorte = dt1.Tables[0].Rows[0]["fecha_corte"].ToString();
                sRucCooperativa = dt1.Tables[0].Rows[0]["ruc_cooperativa"].ToString();

                sMontototal = dt2.Tables[0].Rows[0]["monto_total"].ToString();
                 
                //sCuentaBancoCentral = dt3.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString();
                

                //ruta = @"" + rutaPrin + "\\Deposito_Alta" + sCuentaBancoCentral + lblDia.Text + lblMes.Text + lblAnio.Text;
                //Directory.CreateDirectory(ruta);


                if (sError.Length == 0)
                {
                    dt = dt2.Tables[0];


                    //ruta = @"" + rutaPrin + "\\" + "" + ""+scodigo_ciudad+sCodigo+ lblAnio.Text+ lblMes.Text +lblDia.Text  ;
                    ruta = @"" + rutaPrin + "\\" + "" + "" + sCodigo + lblAnio.Text + lblMes.Text;


                    StreamWriter objWrite = new StreamWriter(@"" + rutaPrin + "\\" + "" + "" + sCodigo + lblAnio.Text + lblMes.Text + ".txt");
                    //objWrite.WriteLine(sCodigo+","  + sFechacorte + "," + sNumeroRegistros + "," + sTotalDeposito);
                    objWrite.WriteLine(sCodigo + ","+sRucCooperativa + ","  + sFechacorte );

                    int i = 0;
                    foreach (DataRow dr in dt.Rows)
                    {
                        i++;
                        string sLinea = "", linea = "";
                        foreach (DataColumn dc in dt.Columns)
                        {
                            sLinea += dr[dc].ToString().Trim() + ",";// + 
                        }

                        if (i != int.Parse(sMontototal))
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

                    Response.Redirect("~/printxls.aspx?archivo=" + ruta + ".txt");
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CABECERA ALTA DENOMINACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CABECERA ALTA DENOMINACION");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CABECERA ALTA DENOMINACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CABECERA ALTA DENOMINACION");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REPORTE ALTA DENOMINACION", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REPORTE ALTA DENOMINACION");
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
           
            string a1, a2;

            FechaInicial = Convert.ToDateTime(txtFechaInicial.Text.ToString()).ToShortDateString();
            FechaFinal = Convert.ToDateTime(txtFechaFinal.Text.ToString()).ToShortDateString();


            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);

            rutaPrin = @"C:\Deposito_Alta(BC)";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\Deposito_Alta(BC)";
            Directory.CreateDirectory(subruta);

            ZipFile zip = new ZipFile();    

            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteAltaDenominacion(FechaInicial, FechaFinal, out sPvError, out sError);
            DataSet ds0 = new DataSet();
            DataSet ds1 = new DataSet();
            try
            {
                ds0 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select codigo,fecha_corte, nro_reg, total_deposito , ruc_cooperativa from temp_bce_cab_alta_denom ", out sError));
                if (sError.Length > 0 || sPvError.Length > 0)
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
                //else
                //{
                //    if (ds0.Tables[0].Rows.Count == 0)
                //    {

                //        OKMessageBox1.ShowMessage("No Existen datos para generar la cabecera " + sError);
                //        return;
                //    }
                //}
          

                ds1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql(" select fecha_transa fecha_Transaccion, codigooficina codigo_agencia, parroquia, tipo_identificacion  tipo_identificacion_cliente, nro_identificacion Numero_Identificacion_cliente, nombres Nombre_Cliente, denominacion, monto_total from TEMP_BCE_ALTA_DENOM ", out sError));
                if (sError.Length > 0 || sPvError.Length > 0)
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
                //else
                //{
                //    if (ds1.Tables[0].Rows.Count == 0)
                //    {

                //        OKMessageBox1.ShowMessage("No Existen datos para generar el Detalle " + sError);
                //        return;
                //    }
                //}
                if (sError.Length == 0)
                {
                    if (ds0.Tables[0].Rows.Count != 0)
                    {
                       
                        var wbCabecera = new XLWorkbook();
                        wbCabecera.Worksheets.Add(ds0.Tables[0]);
                        a1 = subruta + "\\Cabecera.xlsx";
                        wbCabecera.SaveAs(subruta + "\\Cabecera.xlsx");

                        var wbDetalle = new XLWorkbook();
                        wbDetalle.Worksheets.Add(ds1.Tables[0]);
                        a2 = subruta + "\\Detalle.xlsx";
                        wbDetalle.SaveAs(subruta + "\\Detalle.xlsx");

                        zip.AddFile(a1, "");
                        zip.AddFile(a2, "");

                        zip.Save(subruta + ".zip");
                    }

                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS ARCHIVO EXCEL (Deposito_AltaCab)", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS ARCHIVO EXCEL (Deposito_AltaCab)");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS ARCHIVO EXCEL (Deposito_AltaCab)", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS ARCHIVO EXCEL (Deposito_AltaCab)");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
          
            if (Directory.Exists(subruta))
            {
                Directory.Delete(subruta, true);
            }

            Response.Redirect("~/printxls.aspx?archivo=" + subruta + ".zip");
        }
        catch (Exception ex)
        {
          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REPORTE ALTA DENOMINACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REPORTE ALTA DENOMINACION");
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