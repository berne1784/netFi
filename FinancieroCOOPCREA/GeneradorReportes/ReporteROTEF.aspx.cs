using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDatosGeneradorReportes;
using Ionic.Zip;
using System.IO;
using System.Xml;
using System.Text;
using System.Xml.Linq;
using ClosedXML.Excel;
using CapaDeValidacion;

public partial class ReporteROTEF : System.Web.UI.Page
{
    string sError, PvError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ReporteROTEF";
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    void GenerarXML()
    {
        try
        {
            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);

            try
            {
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).Rotef(txtFechaInicial.Text, txtFechaFinal.Text, out sError);

                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR EXTRUCTURA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR EXTRUCTURA");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXTRUCTURA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR EXTRUCTURA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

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


            string CodInstitucion, TipIDInformante, CodOperativo;
            try
            {
                DataSet dtCabRotef = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM TEMP_CAB_ROTEF", out sError));
                if (sError.Length == 0)
                {
                    if (dtCabRotef.Tables[0].Rows[0]["COD_INSTITUCION"].ToString().Length != 0 && dtCabRotef.Tables[0].Rows[0]["TIPO_ID_INFORMANTE"].ToString().Length != 0 && dtCabRotef.Tables[0].Rows[0]["CODIGO_OPERATIVO"].ToString().Length != 0)
                    {
                        CodInstitucion = dtCabRotef.Tables[0].Rows[0]["COD_INSTITUCION"].ToString();
                        TipIDInformante = dtCabRotef.Tables[0].Rows[0]["TIPO_ID_INFORMANTE"].ToString();
                        CodOperativo = dtCabRotef.Tables[0].Rows[0]["CODIGO_OPERATIVO"].ToString();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Tiene que Ingresar: <BR>" +
                            "**CÓDIGO DE INSTITUCIÓN" + "<br>" +
                            "**TIPO ID INFORMANTE" + "<br>" +
                            "**CÓDIGO OPERATIVO" + "<br>" +
                            "en la tabla TEMP_CAB_ROTEF...");
                        return;
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS CABECERA ROTEF", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS CABECERA ROTEF");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS CABECERA ROTEF", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS CABECERA ROTEF");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataSet dtN1 = new DataSet();
            try
            {
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TIPOIDCLIENTE, IDCLIENTE,RAZONSOCIAL, PAISNACIONALIDAD,DIR,DIRPROV,DIRCANTON,TIPOPRODUCTO,NUMPRODUCTO,VALDEBITO,VALCREDITO,VALEFECTIVO,VALCHEQUE,VALTOTAL,TIPOOPERACION,CODMONEDA,PAISTRX,RAZONSOCIALTRX,IFITRX,NUMPRODUCTOTRX,NUMOPERACIONES FROM TEMP_ROTEF", out sError));
                if (sError.Length != 0)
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
                if (dtN1.Tables[0].Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo XML...", "CARGAR DATOS");
                    return;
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


            string ruta, rutaPrin, rutazip, md5;
            lblNumIns.Text = RUC;

            ZipFile zip = new ZipFile();

            rutaPrin = @"C:\ROTEF";
            Directory.CreateDirectory(rutaPrin);

            //ruta = @"" + rutaPrin + "\\D01_" + lblNumIns.Text + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text;
            ruta = @"" + rutaPrin + "\\RTF";
            Directory.CreateDirectory(ruta);

            //rutazip = ruta + "\\" + "D01_" + lblNumIns.Text + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml";
            //md5 = @"" + ruta + "\\" + "D01_" + lblNumIns.Text + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + "-hash" + ".txt"; ;//Nombre de archivo txt en cual se escribe el codigo hash del archivo XML
            FileStream myFileStream = new FileStream(ruta + "\\" + "RTF" + ".xml", FileMode.Create);
            XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

            writerxml.WriteStartDocument();

            XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
            XElement cabecera = new XElement("rotef",
                                new XElement("CodInstitucion", CodInstitucion),
                                new XElement("TipoIDInformante", TipIDInformante),
                                new XElement("IdInformante", RUC),
                                new XElement("Anio", lblAnio.Text),
                                new XElement("Mes", lblMes.Text),
                                new XElement("codigoOperativo", CodOperativo));


            XElement transacciones = new XElement("transacciones");
            for (int i = 0; i < dtN1.Tables[0].Rows.Count; i++)
            {
                XElement detalleTransaccion = new XElement("detalleTransaccion",
                                              new XElement("TipoIDCliente", dtN1.Tables[0].Rows[i]["TIPOIDCLIENTE"].ToString()),
                                              new XElement("IDCliente", dtN1.Tables[0].Rows[i]["IDCLIENTE"].ToString()),
                                              new XElement("RazonSocial", dtN1.Tables[0].Rows[i]["RAZONSOCIAL"].ToString()),
                                              new XElement("PaisNacionalidad", dtN1.Tables[0].Rows[i]["PAISNACIONALIDAD"].ToString()),
                                              new XElement("Dir", dtN1.Tables[0].Rows[i]["DIR"].ToString()),
                                              new XElement("DirProv", dtN1.Tables[0].Rows[i]["DIRPROV"].ToString()),
                                              new XElement("DirCanton", dtN1.Tables[0].Rows[i]["DIRCANTON"].ToString()),
                                              new XElement("TipoProducto", dtN1.Tables[0].Rows[i]["TIPOPRODUCTO"].ToString()),
                                              new XElement("NumProducto", dtN1.Tables[0].Rows[i]["NUMPRODUCTO"].ToString()),
                                              new XElement("ValDebito", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALDEBITO"].ToString()).ToString("#####0.00")),
                                              new XElement("ValCredito", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALCREDITO"].ToString()).ToString("#####0.00")),
                                              new XElement("ValEfectivo", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALEFECTIVO"].ToString()).ToString("#####0.00")),
                                              new XElement("ValCheque", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALCHEQUE"].ToString()).ToString("#####0.00")),
                                              new XElement("ValTotal", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALTOTAL"].ToString()).ToString("#####0.00")),
                                              new XElement("TipoOperacion", dtN1.Tables[0].Rows[i]["TIPOOPERACION"].ToString()),
                                              new XElement("CodMoneda", dtN1.Tables[0].Rows[i]["CODMONEDA"].ToString()),
                                              new XElement("PaisTrx", dtN1.Tables[0].Rows[i]["PAISTRX"].ToString()),
                                              new XElement("RazonSocialTrx", dtN1.Tables[0].Rows[i]["RAZONSOCIALTRX"].ToString()),
                                              new XElement("IfiTrx", dtN1.Tables[0].Rows[i]["IFITRX"].ToString()),
                                              new XElement("NumProductoTrx", dtN1.Tables[0].Rows[i]["NUMPRODUCTOTRX"].ToString()),
                                              new XElement("NumOperaciones", dtN1.Tables[0].Rows[i]["NUMOPERACIONES"].ToString()));

                transacciones.Add(detalleTransaccion);
            }
            cabecera.Add(transacciones);

            cabecera.WriteTo(writerxml);
            writerxml.Close();

            //zip.AddFile(rutazip, "");
            //zip.AddFile(md5, "");
            //zip.Save(ruta + ".zip");

            /*if (Directory.Exists(ruta))
            {
                Directory.Delete(ruta, true);
            }*/
            Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\" + "RTF.xml");
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR XML", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR XML");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ArchivoExcel()
    {
        try
        {

            try
            {
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).Rotef(txtFechaInicial.Text, txtFechaFinal.Text, out sError);

                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR ESTRUCTURA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR ESTRUCTURA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ESTRUCTURA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ESTRUCTURA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            DataSet dtN1 = new DataSet();
            try
            {
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM TEMP_ROTEF", out sError));
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS EXCEL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS EXCEL");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                if (dtN1.Tables[0].Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo Excel...", "CARGAR DATOS EXCEL");
                    return;
                }
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS EXCEL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS EXCEL");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string rutaPrin, archivo;
            rutaPrin = @"C:\ROTEF";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivoExcel";
            Directory.CreateDirectory(subruta);

            var wbCabecera = new XLWorkbook();
            wbCabecera.Worksheets.Add(dtN1.Tables[0]);
            archivo = subruta + "\\RTF.xlsx";
            wbCabecera.SaveAs(subruta + "\\RTF.xlsx");

            Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\RTF.xlsx");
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

    protected void btnGenerarZIP_Click(object sender, EventArgs e)
    {
        DateTime date;
        if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
        {
            if (DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
            System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
            System.Globalization.DateTimeStyles.None, out date))
            {
                GenerarXML();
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
                ArchivoExcel();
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