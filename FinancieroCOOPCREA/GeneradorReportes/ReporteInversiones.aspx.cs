using CapaDatosGeneradorReportes;
using CapaDatosObjetos;
using CapaDeValidacion;
using CapaMD5;
using ClosedXML.Excel;
using Ionic.Zip;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;

/****Autor: Walter Acevedo***/
/**Fecha: 07/02/2017***/
public partial class ReporteInversiones : System.Web.UI.Page
{
    string PvError, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ReporteInversiones";
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    void GenerarXMLI01()
    {
        try
        {
            lblDia.Text = Convert.ToDateTime(txtFechaFinal.Text).ToString("dd");
            lblMes.Text = Convert.ToDateTime(txtFechaFinal.Text).ToString("MM");
            lblAnio.Text = Convert.ToDateTime(txtFechaFinal.Text).ToString("yyyy");

            DataSet ds = new DataSet();
            try
            {
                ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteInversionesI01(txtFechaInicial.Text, txtFechaFinal.Text, lblAnio.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR EXTRUCTURA I01", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR EXTRUCTURA I01");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR EXTRUCTURA I01", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR EXTRUCTURA I01");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXTRUCTURA I01", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR EXTRUCTURA I01");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            string ruta, rutaPrin, rutazip, md5;

            ZipFile zip = new ZipFile();

            rutaPrin = @"C:\ReportesInversiones";
            Directory.CreateDirectory(rutaPrin);

            ruta = @"" + rutaPrin + "\\I01_" + ds.Tables[0].Rows[0]["NUMERO_RUC"].ToString().Trim() + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text;
            Directory.CreateDirectory(ruta);

            rutazip = ruta + "\\" + "I01_" + ds.Tables[0].Rows[0]["NUMERO_RUC"].ToString().Trim() + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml";
            md5 = @"" + ruta + "\\" + "I01_" + ds.Tables[0].Rows[0]["NUMERO_RUC"].ToString().Trim() + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + "-hash" + ".txt"; ;//Nombre de archivo txt en cual se escribe el codigo hash del archivo XML
            FileStream myFileStream = new FileStream(ruta + "\\" + "I01_" + ds.Tables[0].Rows[0]["NUMERO_RUC"].ToString().Trim() + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml", FileMode.Create);
            XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

            writerxml.WriteStartDocument();

            XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
            XElement cabecera = new XElement("portafolio",
                                new XAttribute("estructura", ds.Tables[0].Rows[0]["CODIGO_ESTRUCTURA"].ToString().Trim()),
                                new XAttribute("rucEntidad", ds.Tables[0].Rows[0]["NUMERO_RUC"].ToString().Trim()),
                                new XAttribute("fechaCorte", Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_CORTE"].ToString().Trim()).ToString("dd/MM/yyyy")),
                                new XAttribute("numRegistro", ds.Tables[0].Rows[0]["NUMERO_REGISTROS"].ToString().Trim()),
                                new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                                //new XAttribute(n1 + "schemaLocation", "http://www.seps.gob.ec/socios socios/socios.xsd"),
                                new XAttribute(XNamespace.None + "xmlns", "http://www.seps.gob.ec/portafolios"));


            for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
            {
                XElement elemento = new XElement("elemento",
                                       new XAttribute("numeroIdentificacionDeposito", ds.Tables[1].Rows[i]["NUMERO_TITULO"].ToString()),
                                       new XAttribute("tipoIdentificacionEmisorDepositario", ds.Tables[1].Rows[i]["TIPO_IDENTIFICACION_EMISOR"].ToString()),
                                       new XAttribute("identificacionEmisorDepositario", ds.Tables[1].Rows[i]["IDENTIFICACION_EMISOR"].ToString()),
                                       new XAttribute("fechaEmision", Convert.ToDateTime(ds.Tables[1].Rows[i]["FECHA_EMISION"].ToString()).ToString("dd/MM/yyyy")),
                                       new XAttribute("fechaCompra", Convert.ToDateTime(ds.Tables[1].Rows[i]["FECHA_COMPRA"].ToString()).ToString("dd/MM/yyyy")),
                                       new XAttribute("tipoInstrumento", ds.Tables[1].Rows[i]["TIPO_INSTRUMENTO"].ToString()),
                                       new XAttribute("paisEmisionDepositario", ds.Tables[1].Rows[i]["PAIS_EMISION"].ToString()),
                                       new XAttribute("valorNominal", ds.Tables[1].Rows[i]["VALOR_NOMINAL"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[1].Rows[i]["VALOR_NOMINAL"].ToString()).ToString("#####0.00")),
                                       new XAttribute("valorCompra", ds.Tables[1].Rows[i]["VALOR_COMPRA"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[1].Rows[i]["VALOR_COMPRA"].ToString()).ToString("#####0.00")),
                                       new XAttribute("periodicidadPagoCupon", ds.Tables[1].Rows[i]["PERIOCIDAD_PAGO_CUPON"].ToString().Length == 0 ? "" : ds.Tables[1].Rows[i]["PERIOCIDAD_PAGO_CUPON"].ToString()),
                                       new XAttribute("clasificacionEmisorDepositario", ds.Tables[1].Rows[i]["CLASIFICACION_EMISOR"].ToString()),
                                       new XAttribute("tipoEmisorDepositario", ds.Tables[1].Rows[i]["TIPO_EMISOR"].ToString()));

                /*////////////////////////////////////////////////////////////////////////////*/
                /*//////////////PERMITE ELIMINAR TODOS LOS DATOS QUE ESTEN EN BLANCO/////////*/

                IEnumerable<XAttribute> lista = from elimina in elemento.Attributes()
                                                where (string)elimina == ""
                                                select elimina;
                lista.Remove();
                /*/////////////////////////////////////////////////////////////////////////////*/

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
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXTRUCTURA I01", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR EXTRUCTURA I01");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GenerarXMLI02()
    {
        try
        {
            lblDia.Text = Convert.ToDateTime(txtFechaFinal.Text).ToString("dd");
            lblMes.Text = Convert.ToDateTime(txtFechaFinal.Text).ToString("MM");
            lblAnio.Text = Convert.ToDateTime(txtFechaFinal.Text).ToString("yyyy");

            DataSet ds = new DataSet();
            try
            {
                ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteInversionesI02(txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(PvError, "MENSAJE BD : GENERAR EXTRUCTURA I02");
                    return;
                }
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR EXTRUCTURA I02", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR EXTRUCTURA I02");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXTRUCTURA I02", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR EXTRUCTURA I02");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            string ruta, rutaPrin, rutazip, md5;
            ZipFile zip = new ZipFile();

            rutaPrin = @"C:\ReportesInversiones";
            Directory.CreateDirectory(rutaPrin);

            ruta = @"" + rutaPrin + "\\I02_" + ds.Tables[0].Rows[0]["NUMERO_RUC"].ToString().Trim() + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text;
            Directory.CreateDirectory(ruta);

            rutazip = ruta + "\\" + "I02_" + ds.Tables[0].Rows[0]["NUMERO_RUC"].ToString().Trim() + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml";
            md5 = @"" + ruta + "\\" + "I02_" + ds.Tables[0].Rows[0]["NUMERO_RUC"].ToString().Trim() + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + "-hash" + ".txt"; ;//Nombre de archivo txt en cual se escribe el codigo hash del archivo XML
            FileStream myFileStream = new FileStream(ruta + "\\" + "I02_" + ds.Tables[0].Rows[0]["NUMERO_RUC"].ToString().Trim() + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml", FileMode.Create);
            XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

            writerxml.WriteStartDocument();

            XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
            XElement cabecera = new XElement("saldos",
                                new XAttribute("estructura", ds.Tables[0].Rows[0]["CODIGO_ESTRUCTURA"].ToString().Trim()),
                                new XAttribute("rucEntidad", ds.Tables[0].Rows[0]["NUMERO_RUC"].ToString().Trim()),
                                new XAttribute("fechaCorte", Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_CORTE"].ToString().Trim()).ToString("dd/MM/yyyy")),
                                new XAttribute("numRegistro", ds.Tables[0].Rows[0]["NUMERO_REGISTROS"].ToString().Trim()),
                                new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                                //new XAttribute(n1 + "schemaLocation", "http://www.seps.gob.ec/socios socios/socios.xsd"),
                                new XAttribute(XNamespace.None + "xmlns", "http://www.seps.gob.ec/saldos"));

            for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
            {
                XElement elemento = new XElement("elemento",
                                       new XAttribute("numeroIdentificacionDeposito", ds.Tables[1].Rows[i]["NUMERO_TITULO"].ToString()),
                                       new XAttribute("tipoIdentificacionEmisorDepositario", ds.Tables[1].Rows[i]["TIPO_IDENTIFICACION_EMISOR"].ToString()),
                                       new XAttribute("identificacionEmisorDepositario", ds.Tables[1].Rows[i]["IDENTIFICACION_EMISOR"].ToString()),
                                       new XAttribute("fechaEmision", ds.Tables[1].Rows[i]["FECHA_EMISION"].ToString()),
                                       new XAttribute("fechaCompra", ds.Tables[1].Rows[i]["FECHA_COMPRA"].ToString()),
                                       new XAttribute("fechaVencimiento", ds.Tables[1].Rows[i]["FECHA_VENCIMIENTO"].ToString()),
                                       new XAttribute("calificacionRiesgo", ds.Tables[1].Rows[i]["CALIFICACION_RIESGO"].ToString()),
                                       new XAttribute("calificadoraRiesgo", ds.Tables[1].Rows[i]["CALIFICADORA_RIESGO"].ToString()),
                                       new XAttribute("fechaUltimaCalificacion", ds.Tables[1].Rows[i]["FECHA_ULTIMA_CALIFICACION"].ToString()),
                                       new XAttribute("cuentaContable", ds.Tables[1].Rows[i]["CUENTA_CONTABLE"].ToString()),
                                       new XAttribute("valorLibros", Convert.ToDecimal(ds.Tables[1].Rows[i]["VALOR_LIBROS"].ToString()).ToString("#####0.00")),
                                       new XAttribute("estadoTitulo", ds.Tables[1].Rows[i]["ESTADO_TITULO"].ToString()),
                                       new XAttribute("tasaInteresNominal", Convert.ToDecimal(ds.Tables[1].Rows[i]["TASA_INTERES_NOMINAL"].ToString()).ToString("#####0.00")),
                                       new XAttribute("montoInteresGenerado", Convert.ToDecimal(ds.Tables[1].Rows[i]["MONTO_INTERES_GENERADO"].ToString()).ToString("#####0.00")),
                                       new XAttribute("calificacionRiesgoNormativa", ds.Tables[1].Rows[i]["CALIFICACION_RIESGO_NORMATIVA"].ToString()),
                                       new XAttribute("provisionConstituida", Convert.ToDecimal(ds.Tables[1].Rows[i]["PROVISION_CONSTITUIDA"].ToString()).ToString("#####0.00")));

                /*////////////////////////////////////////////////////////////////////////////*/
                /*//////////////PERMITE ELIMINAR TODOS LOS DATOS QUE ESTEN EN BLANCO/////////*/

                IEnumerable<XAttribute> lista = from elimina in elemento.Attributes()
                                                where (string)elimina == ""
                                                select elimina;
                lista.Remove();
                /*/////////////////////////////////////////////////////////////////////////////*/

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
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR XML I02", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR XML I02");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GenerarExcelI01()
    {
        try
        {
            lblDia.Text = Convert.ToDateTime(txtFechaFinal.Text).ToString("dd");
            lblMes.Text = Convert.ToDateTime(txtFechaFinal.Text).ToString("MM");
            lblAnio.Text = Convert.ToDateTime(txtFechaFinal.Text).ToString("yyyy");

            DataSet ds = new DataSet();
            try
            {
                ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteInversionesI01(txtFechaInicial.Text, txtFechaFinal.Text, lblAnio.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR EXTRUCTURA EXCEL I02", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR EXTRUCTURA EXCEL I02");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR EXTRUCTURA EXCEL I02", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR EXTRUCTURA EXCEL I02");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXTRUCTURA EXCEL I01", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR EXTRUCTURA EXCEL I01");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            string rutaPrin, archivo, a1, a2;
            ZipFile zipArchivos = new ZipFile();

            rutaPrin = @"C:\ReportesInversiones";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivosExcel";
            Directory.CreateDirectory(subruta);

            var wbCabecera = new XLWorkbook();
            wbCabecera.Worksheets.Add(ds.Tables[0]);
            a1 = subruta + "\\I01_Cabecera.xlsx";
            wbCabecera.SaveAs(subruta + "\\I01_Cabecera.xlsx");

            var wbDetalle = new XLWorkbook();
            wbDetalle.Worksheets.Add(ds.Tables[1]);
            a2 = subruta + "\\I01_Detalle.xlsx";
            wbDetalle.SaveAs(subruta + "\\I01_Detalle.xlsx");

            zipArchivos.AddFile(a1, "");
            zipArchivos.AddFile(a2, "");

            zipArchivos.Save(subruta + ".zip");


            if (Directory.Exists(subruta))
            {
                Directory.Delete(subruta, true);
            }
            Response.Redirect("~/printxls.aspx?archivo=" + subruta + ".zip");

        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REPORTE INVERSIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REPORTE INVERSIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GenerarExcelI02()
    {
        try
        {
            lblDia.Text = Convert.ToDateTime(txtFechaFinal.Text).ToString("dd");
            lblMes.Text = Convert.ToDateTime(txtFechaFinal.Text).ToString("MM");
            lblAnio.Text = Convert.ToDateTime(txtFechaFinal.Text).ToString("yyyy");

            DataSet ds = new DataSet();
            try
            {
                ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteInversionesI02(txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR EXTRUCTURA EXCEL I02", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR EXTRUCTURA EXCEL I02");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR EXTRUCTURA EXCEL I02", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR EXTRUCTURA EXCEL I02");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXTRUCTURA EXCEL I02", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR EXTRUCTURA EXCEL I02");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            string rutaPrin, archivo, a1, a2;
            ZipFile zipArchivos = new ZipFile();

            rutaPrin = @"C:\ReportesInversiones";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivosExcel";
            Directory.CreateDirectory(subruta);

            var wbCabecera = new XLWorkbook();
            wbCabecera.Worksheets.Add(ds.Tables[0]);
            a1 = subruta + "\\I02_Cabecera.xlsx";
            wbCabecera.SaveAs(subruta + "\\I02_Cabecera.xlsx");

            var wbDetalle = new XLWorkbook();
            wbDetalle.Worksheets.Add(ds.Tables[1]);
            a2 = subruta + "\\I02_Detalle.xlsx";
            wbDetalle.SaveAs(subruta + "\\I02_Detalle.xlsx");

            zipArchivos.AddFile(a1, "");
            zipArchivos.AddFile(a2, "");

            zipArchivos.Save(subruta + ".zip");


            if (Directory.Exists(subruta))
            {
                Directory.Delete(subruta, true);
            }
            Response.Redirect("~/printxls.aspx?archivo=" + subruta + ".zip");

        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REPORTE INVERSIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REPORTE INVERSIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void chkI01_CheckedChanged(object sender, EventArgs e)
    {
        chkI02.Checked = false;
    }

    protected void chkI02_CheckedChanged(object sender, EventArgs e)
    {
        chkI01.Checked = false;
    }

    protected void btnGenerarZip_Click(object sender, EventArgs e)
    {
        if (!chkI01.Checked && !chkI02.Checked)
        {
            OKMessageBox1.ShowMessage("Tiene que seleccionar un Reporte para generar el Archivo Zip...");
            return;
        }

        if (chkI01.Checked)
        {
            DateTime date;
            if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
            {
                if (DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date))
                {
                    GenerarXMLI01();
                }
                else
                {
                    OKMessageBox1.ShowMessage("Una de las Fechas no Tiene el Formato Correcto...(dd/MM/yyyy)");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y la Fecha Final...");
            }
        }

        if (chkI02.Checked)
        {
            DateTime date;
            if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
            {
                if (DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date))
                {
                    GenerarXMLI02();
                }
                else
                {
                    OKMessageBox1.ShowMessage("Una de las Fechas no Tiene el Formato Correcto...(dd/MM/yyyy)");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y la Fecha Final...");
            }
        }
    }

    protected void btnGenerarExcel_Click(object sender, EventArgs e)
    {
        if (!chkI01.Checked && !chkI02.Checked)
        {
            OKMessageBox1.ShowMessage("Tiene que seleccionar un Reporte para generar el Archivo Excel...");
            return;
        }
        if (chkI01.Checked)
        {
            DateTime date;
            if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
            {
                if (DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date))
                {
                    GenerarExcelI01();
                }
                else
                {
                    OKMessageBox1.ShowMessage("Una de las Fechas no Tiene el Formato Correcto...(dd/MM/yyyy)");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y la Fecha Final...");
            }
        }

        if (chkI02.Checked)
        {
            DateTime date;
            if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
            {
                if (DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date))
                {
                    GenerarExcelI02();
                }
                else
                {
                    OKMessageBox1.ShowMessage("Una de las Fechas no Tiene el Formato Correcto...(dd/MM/yyyy)");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y la Fecha Final...");
            }
        }
    }
}