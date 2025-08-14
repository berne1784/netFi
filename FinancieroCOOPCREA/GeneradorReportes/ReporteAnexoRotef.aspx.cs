using System;
using System.Collections.Generic;
using System.Data;
using CapaDatosObjetos;
using CapaDatosGeneradorReportes;
using Ionic.Zip;
using System.IO;
using System.Xml;
using System.Text;
using System.Xml.Linq;
using CapaDeValidacion;
using System.Xml.Serialization;
using System.Windows.Forms;
using System.Drawing;
using CapaDeDatosCredito;
using ClosedXML.Excel;

public partial class ReporteAnexoRotef : System.Web.UI.Page
{
    string sError, PvError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ReporteAnexoRotef";
    protected void Page_Load(object sender, EventArgs e)
    {

    }


    void GenerarXmlR()
    {
        try
        {
            //Codificacion para llamar a procedimiento para llenado de tablas de rotef 

            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).AnexoRotef(txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);
            if (sError.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error al realizar reporte anexo rotef");
                return;
            }


            DataSet dataCabeceraRotef = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM TEMP_ROTEF_CABECERA_V2", out sError));
            if (sError.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error al obtener informacion rotef");
                return;
            }

            DataSet dataCuentasRotef = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM TEMP_ROTEF_CUENTAS_V2", out sError));
            if (sError.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error al obtener informacion rotef");
                return;
            }


            DataSet dataInversionesRotef = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM TEMP_ROTEF_INVERSIONES_V2", out sError));
            if (sError.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error al obtener informacion rotef");
                return;
            }

            DataSet dataPrestamosRotef = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM TEMP_ROTEF_PRESTAMOS_V2", out sError));
            if (sError.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error al obtener informacion rotef");
                return;
            }

            DataSet dataTarjetasCreditoRotef = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM TEMP_ROTEF_TARJETASCREDITO_V2", out sError));
            if (sError.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error al obtener informacion rotef");
                return;
            }



            ZipFile zip = new ZipFile();

            string rutaPrincipal = @"C:\AnexoRotef";

            if (!Directory.Exists(@"C:\AnexoRotef"))
            {
                Directory.CreateDirectory(rutaPrincipal);
            }




            FileStream myFileStream = new FileStream(rutaPrincipal + "\\" + "RTF" + ".xml", FileMode.Create);
            XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);
            writerxml.WriteStartDocument();

            XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
            XElement cabecera = new XElement("rotef",
                                new XElement("CodigoFinanciera", dataCabeceraRotef.Tables[0].Rows[0]["CodigoFinanciera"].ToString()),
                                new XElement("IdInformante", dataCabeceraRotef.Tables[0].Rows[0]["IdInformante"].ToString()),
                                new XElement("Anio", dataCabeceraRotef.Tables[0].Rows[0]["Anio"].ToString()),
                                new XElement("Mes", dataCabeceraRotef.Tables[0].Rows[0]["Mes"].ToString()),
                                new XElement("codigoOperativo", dataCabeceraRotef.Tables[0].Rows[0]["CodigoOperativo"].ToString()));

            if (dataCuentasRotef.Tables[0].Rows.Count > 0)
            {
                XElement cuentas = new XElement("cuentas");
                for (int i = 0; i < dataCuentasRotef.Tables[0].Rows.Count; i++)
                {
                    XElement detalleCuenta = new XElement("cuenta",
                                              new XElement("TipoIDCliente", dataCuentasRotef.Tables[0].Rows[i]["TipoIDCliente"].ToString()),
                                              new XElement("IDCliente", dataCuentasRotef.Tables[0].Rows[i]["IDCliente"].ToString()),
                                              new XElement("RazonSocial", dataCuentasRotef.Tables[0].Rows[i]["RazonSocial"].ToString()),
                                              new XElement("PaisNacionalidad", dataCuentasRotef.Tables[0].Rows[i]["PaisNacionalidad"].ToString()),
                                              new XElement("DirProv", dataCuentasRotef.Tables[0].Rows[i]["DirProv"].ToString()),
                                              new XElement("DirCanton", dataCuentasRotef.Tables[0].Rows[i]["DirCanton"].ToString()),
                                              new XElement("TipoProducto", dataCuentasRotef.Tables[0].Rows[i]["TipoProducto"].ToString()),
                                              new XElement("NumProducto", dataCuentasRotef.Tables[0].Rows[i]["NumProducto"].ToString()),
                                              new XElement("SaldoInic", Convert.ToDecimal(dataCuentasRotef.Tables[0].Rows[i]["SaldoInic"].ToString()).ToString("#####0.00")),
                                              new XElement("ValCredito", Convert.ToDecimal(dataCuentasRotef.Tables[0].Rows[i]["ValCredito"].ToString()).ToString("#####0.00")),
                                              new XElement("NumOperCred", dataCuentasRotef.Tables[0].Rows[i]["NumOperCred"].ToString()),
                                              new XElement("ValDebito", Convert.ToDecimal(dataCuentasRotef.Tables[0].Rows[i]["ValDebito"].ToString()).ToString("#####0.00")),
                                              new XElement("NumOperDeb", dataCuentasRotef.Tables[0].Rows[i]["NumOperDeb"].ToString()),
                                              new XElement("SaldoFinal", Convert.ToDecimal(dataCuentasRotef.Tables[0].Rows[i]["SaldoFinal"].ToString()).ToString("#####0.00")),
                                              new XElement("ValCreditoCNB", Convert.ToDecimal(dataCuentasRotef.Tables[0].Rows[i]["ValCreditoCNB"].ToString()).ToString("#####0.00")),
                                              new XElement("ValDebitoCNB", Convert.ToDecimal(dataCuentasRotef.Tables[0].Rows[i]["ValDebitoCNB"].ToString()).ToString("#####0.00")),
                                              new XElement("CodMoneda", dataCuentasRotef.Tables[0].Rows[i]["CodMoneda"].ToString()));


                    cuentas.Add(detalleCuenta);
                }
                cabecera.Add(cuentas);
            }

            if (dataInversionesRotef.Tables[0].Rows.Count > 0)
            {
                XElement inversiones = new XElement("inversiones");
                for (int i = 0; i < dataInversionesRotef.Tables[0].Rows.Count; i++)
                {
                    XElement detalleinversion = new XElement("inversion",
                                                  new XElement("TipoIDCliente", dataInversionesRotef.Tables[0].Rows[i]["TipoIDCliente"].ToString()),
                                                  new XElement("IDCliente", dataInversionesRotef.Tables[0].Rows[i]["IDCliente"].ToString()),
                                                  new XElement("RazonSocial", dataInversionesRotef.Tables[0].Rows[i]["RazonSocial"].ToString()),
                                                  new XElement("PaisNacionalidad", dataInversionesRotef.Tables[0].Rows[i]["PaisNacionalidad"].ToString()),
                                                  new XElement("DirProv", dataInversionesRotef.Tables[0].Rows[i]["DirProv"].ToString()),
                                                  new XElement("DirCanton", dataInversionesRotef.Tables[0].Rows[i]["DirCanton"].ToString()),
                                                  new XElement("CapitalInvers", Convert.ToDecimal(dataInversionesRotef.Tables[0].Rows[i]["CapitalInvers"].ToString()).ToString("#####0.00")),
                                                  new XElement("CodMoneda", dataInversionesRotef.Tables[0].Rows[i]["CodMoneda"].ToString()));


                    inversiones.Add(detalleinversion);
                }
                cabecera.Add(inversiones);
            }

            if (dataPrestamosRotef.Tables[0].Rows.Count > 0)
            {
                XElement prestamos = new XElement("prestamos");
                for (int i = 0; i < dataPrestamosRotef.Tables[0].Rows.Count; i++)
                {
                    XElement detallePrestamo = new XElement("prestamo",
                                                  new XElement("TipoIDCliente", dataPrestamosRotef.Tables[0].Rows[i]["TipoIDCliente"].ToString()),
                                                  new XElement("IDCliente", dataPrestamosRotef.Tables[0].Rows[i]["IDCliente"].ToString()),
                                                  new XElement("RazonSocial", dataPrestamosRotef.Tables[0].Rows[i]["RazonSocial"].ToString()),
                                                  new XElement("PaisNacionalidad", dataPrestamosRotef.Tables[0].Rows[i]["PaisNacionalidad"].ToString()),
                                                  new XElement("DirProv", dataPrestamosRotef.Tables[0].Rows[i]["DirProv"].ToString()),
                                                  new XElement("DirCanton", dataPrestamosRotef.Tables[0].Rows[i]["DirCanton"].ToString()),
                                                  new XElement("DiasMorosidad", dataPrestamosRotef.Tables[0].Rows[i]["DiasMorosidad"].ToString()),
                                                  new XElement("TipoCredito", dataPrestamosRotef.Tables[0].Rows[i]["TipoCredito"].ToString()),
                                                  new XElement("EstadoOperacion", dataPrestamosRotef.Tables[0].Rows[i]["EstadoOperacion"].ToString()),
                                                  new XElement("TotalValorVencer", Convert.ToDecimal(dataPrestamosRotef.Tables[0].Rows[i]["TotalValorVencer"].ToString()).ToString("#####0.00")),
                                                  new XElement("TotalValorVencerNoInteres", Convert.ToDecimal(dataPrestamosRotef.Tables[0].Rows[i]["TotalValorVencerNoInteres"].ToString()).ToString("#####0.00")),
                                                  new XElement("TotvalorVencido", Convert.ToDecimal(dataPrestamosRotef.Tables[0].Rows[i]["TotvalorVencido"].ToString()).ToString("#####0.00")),
                                                  new XElement("GastosCarteraVencida", Convert.ToDecimal(dataPrestamosRotef.Tables[0].Rows[i]["GastosCarteraVencida"].ToString()).ToString("#####0.00")),
                                                  new XElement("InteresOrdinario", Convert.ToDecimal(dataPrestamosRotef.Tables[0].Rows[i]["InteresOrdinario"].ToString()).ToString("#####0.00")),
                                                  new XElement("InteresMora", Convert.ToDecimal(dataPrestamosRotef.Tables[0].Rows[i]["InteresMora"].ToString()).ToString("#####0.00")),
                                                  new XElement("DemandaJudicial", Convert.ToDecimal(dataPrestamosRotef.Tables[0].Rows[i]["DemandaJudicial"].ToString()).ToString("#####0.00")),
                                                  new XElement("CarteraCastigada", Convert.ToDecimal(dataPrestamosRotef.Tables[0].Rows[i]["CarteraCastigada"].ToString()).ToString("#####0.00")),
                                                  new XElement("CodMoneda", dataPrestamosRotef.Tables[0].Rows[i]["CodMoneda"].ToString()));


                    prestamos.Add(detallePrestamo);
                }
                cabecera.Add(prestamos);

            }

            if (dataTarjetasCreditoRotef.Tables[0].Rows.Count > 0)
            {
                XElement tarjetasCredito = new XElement("tarjetas");
                foreach (DataRow row in dataTarjetasCreditoRotef.Tables[0].Rows)
                {
                    XElement tarjetaCredito = new XElement("tarjeta",
                                                new XElement("TipoIDCliente", row["TipoIDCliente"].ToString()),
                                                new XElement("IDCliente", row["IDCliente"].ToString()),
                                                new XElement("RazonSocial", row["RazonSocial"].ToString()),
                                                new XElement("PaisNacionalidad", row["PaisNacionalidad"].ToString()),
                                                new XElement("DirProv", row["DirProv"].ToString()),
                                                new XElement("DirCanton", row["DirCanton"].ToString()),
                                                new XElement("CodigoHomologadoTc", row["CodigoHomologadoTc"].ToString()),
                                                new XElement("CupoTc", Convert.ToDecimal(row["CupoTc"].ToString()).ToString("#####0.00")),
                                                new XElement("ConsumoTc", Convert.ToDecimal(row["ConsumoTc"].ToString()).ToString("#####0.00")),
                                                new XElement("EstadoOperacion", row["EstadoOperacion"].ToString()),
                                                new XElement("FormaPago", row["FormaPago"].ToString()),
                                                new XElement("TotCapitalVencer", Convert.ToDecimal(row["TotCapitalVencer"].ToString()).ToString("#####0.00")),
                                                new XElement("TotAnoInteres", Convert.ToDecimal(row["TotAnoInteres"].ToString()).ToString("#####0.00")),
                                                new XElement("TotCapVencido", Convert.ToDecimal(row["TotCapVencido"].ToString()).ToString("#####0.00")),
                                                new XElement("TotIntVencido", Convert.ToDecimal(row["TotIntVencido"].ToString()).ToString("#####0.00")),
                                                new XElement("TotCostOVencido", Convert.ToDecimal(row["TotCostOVencido"].ToString()).ToString("#####0.00")),
                                                new XElement("InteresMora", Convert.ToDecimal(row["InteresMora"].ToString()).ToString("#####0.00")),
                                                new XElement("DemandaJud", Convert.ToDecimal(row["DemandaJud"].ToString()).ToString("#####0.00")),
                                                new XElement("CarteraCastig", Convert.ToDecimal(row["CarteraCastig"].ToString()).ToString("#####0.00")),
                                                new XElement("ContribucionSolca", Convert.ToDecimal(row["ContribucionSolca"].ToString()).ToString("#####0.00")),
                                                new XElement("CodMoneda", row["CodMoneda"].ToString()));
                    tarjetasCredito.Add(tarjetaCredito);
                }
                cabecera.Add(tarjetasCredito);
            }

            cabecera.WriteTo(writerxml);
            writerxml.Close();
            Response.Redirect("~/printxls.aspx?archivo=" + rutaPrincipal + "\\RTF.xml");

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.ToString(), "Error al obtener informacion rotef");
            return;
        }
    }


    void ArchivoExcelR()
    {
        try
        {
            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).AnexoRotef(txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);
            if (sError.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error al realizar reporte anexo rotef");
                return;
            }

            DataSet dataCabeceraRotef = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM TEMP_ROTEF_CABECERA_V2", out sError));
            if (sError.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error al obtener informacion rotef");
                return;
            }

            DataSet dataCuentasRotef = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM TEMP_ROTEF_CUENTAS_V2", out sError));
            if (sError.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error al obtener informacion rotef");
                return;
            }


            DataSet dataInversionesRotef = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM TEMP_ROTEF_INVERSIONES_V2", out sError));
            if (sError.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error al obtener informacion rotef");
                return;
            }

            DataSet dataPrestamosRotef = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM TEMP_ROTEF_PRESTAMOS_V2", out sError));
            if (sError.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error al obtener informacion rotef");
                return;
            }

            DataSet dataTarjetasCreditoRotef = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM TEMP_ROTEF_TARJETASCREDITO_V2", out sError));
            if (sError.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error al obtener informacion rotef");
                return;
            }




            string rutaPrincipal = @"C:\AnexoRotef";

            if (!Directory.Exists(@"C:\AnexoRotef"))
            {
                Directory.CreateDirectory(rutaPrincipal);
            }



            var wbCli = new XLWorkbook();
            wbCli.Worksheets.Add(dataCabeceraRotef.Tables[0],"CABECERA");
            wbCli.Worksheets.Add(dataCuentasRotef.Tables[0],"CUENTAS");
            wbCli.Worksheets.Add(dataInversionesRotef.Tables[0],"INVERSIONES");
            wbCli.Worksheets.Add(dataPrestamosRotef.Tables[0],"PRESTAMOS");
            wbCli.Worksheets.Add(dataTarjetasCreditoRotef.Tables[0],"TARJETAS");
            string rutaGuardadoZip = rutaPrincipal + "\\RTF.xlsx";
            wbCli.SaveAs(rutaPrincipal + "\\RTF.xlsx");


            Response.Redirect("~/printxls.aspx?archivo=" + rutaPrincipal + "\\RTF.xlsx");

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.ToString(), "Error al imprimir");
        }

    }
   

    protected void btnGenerarZIP_Click(object sender, EventArgs e)
    {
        DateTime date;
        if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
        {
            if (DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
            System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
            System.Globalization.DateTimeStyles.None, out date))
            {
                if (Convert.ToDateTime(txtFechaInicial.Text) > Convert.ToDateTime(txtFechaFinal.Text))
                {
                    OKMessageBox1.ShowMessage("La fecha inicial no puede ser mayor a la fecha final");
                    return;
                }

                GenerarXmlR();
            }
            else
            {
                OKMessageBox1.ShowMessage("Una de las Fechas no Tiene el Formato Correcto...(dd/MM/yyyy)");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y la Fecha Final...", "Estructura de Datos");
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

                if (Convert.ToDateTime(txtFechaInicial.Text) > Convert.ToDateTime(txtFechaFinal.Text))
                {
                    OKMessageBox1.ShowMessage("La fecha inicial no puede ser mayor a la fecha final");
                    return;
                }

                ArchivoExcelR();
            }
            else
            {
                OKMessageBox1.ShowMessage("Una de las Fechas no Tiene el Formato Correcto...(dd/MM/yyyy)");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y la Fecha Final...", "Estructura de Datos");
        }
    }
}
