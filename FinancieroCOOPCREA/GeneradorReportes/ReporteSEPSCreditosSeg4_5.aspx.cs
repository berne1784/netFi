using CapaDatosDAL;
using CapaDatosGeneradorReportes;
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
using SmartXLS;
using ClosedXML.Excel;
using CapaDatosObjetos;
using CapaDeValidacion;

public partial class ReporteSEPSCreditosSeg4_5 : System.Web.UI.Page
{
    /****Autor: Walter Acevedo***/
    /**Fecha: 23/02/2016***/
    string sError, PvError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ReporteSEPSCreditosSeg4_5";
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    void C01XML()
    {
        try
        {
            /********************************************************************************/
            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);

            try
            {
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteSepsC01Seg4_5(txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR ESTRUCTURA C01", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR ESTRUCTURA C01");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR ESTRUCTURA C01", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR ESTRUCTURA C01");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ESTRUCTURA C01", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ESTRUCTURA C01");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            /********************************************************************************/



            /********************************************************************************/
            DataSet dtN1 = new DataSet();
            try
            {
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select tipo_identificacion, identificacion, numero_operacion, valor_operacion, tasa_interes, nvl(to_char(fecha_concesion,'DD/MM/YYYY'),null)fecha_concesion, nvl(to_char(fecha_vencimiento,'DD/MM/YYYY'),null) fecha_vencimiento, periodicidad_pago, oficina_concesion, garantes_garantias, tipo_credito, estado_operacion, tipo_operacion, numero_operacion_ant, causal_vinculacion, actividad_economica, codigo_socio, codigo_sucursal, num_registro, tipo_garantia from temp_c01_seg_4_5", out sError));
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS C01", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS C01");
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
                    OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo XML...", "CARGAR DATOS C01");
                    //return;
                }
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS C01", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS C01");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            /********************************************************************************/


            /********************************************************************************/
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
            /********************************************************************************/


            /********************************************************************************/
            string ruta, rutaPrin, rutazip, md5;

            ZipFile zip = new ZipFile();

            rutaPrin = @"C:\ReporteSEPS(CREDITOS_SEG_4_5)";
            Directory.CreateDirectory(rutaPrin);

            ruta = @"" + rutaPrin + "\\C01_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text;
            Directory.CreateDirectory(ruta);

            rutazip = ruta + "\\" + "C01_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml";
            md5 = @"" + ruta + "\\" + "C01_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + "-hash" + ".txt"; ;//Nombre de archivo txt en cual se escribe el codigo hash del archivo XML

            /******INICIO DEL ARCHIVO XML**************/
            FileStream myFileStream = new FileStream(ruta + "\\" + "C01_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml", FileMode.Create);
            XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

            writerxml.WriteStartDocument();

            /**************ENCABEZADO ARCHIVO XML*********************/
            XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
            XElement cabecera = new XElement("operacion",
                                new XAttribute(XNamespace.None + "xmlns", "http://www.seps.gob.ec/c01"),
                                new XAttribute("estructura", "C01"),
                                new XAttribute("rucEntidad", RUC),
                                new XAttribute("fechaCorte", lblDia.Text + "/" + lblMes.Text + "/" + lblAnio.Text),
                                new XAttribute("numRegistro", dtN1.Tables[0].Rows.Count + 1));
            /**************FIN ENCABEZADO ARCHIVO XML*********************/


            /**************CUERPO ARCHIVO XML*********************/
            if (dtN1.Tables[0].Rows.Count != 0)
            {
                for (int i = 0; i < dtN1.Tables[0].Rows.Count; i++)
                {
                    XElement elemento = new XElement("elemento",
                                        new XAttribute("tipoIdentificacionSujeto", dtN1.Tables[0].Rows[i]["TIPO_IDENTIFICACION"].ToString()),
                                        new XAttribute("identificacionSujeto", dtN1.Tables[0].Rows[i]["IDENTIFICACION"].ToString()),
                                        new XAttribute("numeroOperacion", dtN1.Tables[0].Rows[i]["NUMERO_OPERACION"].ToString()),
                                        new XAttribute("valorOperacion", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_OPERACION"].ToString()).ToString("#####0.00")),
                                        new XAttribute("tasaInteresNominal", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["TASA_INTERES"].ToString()).ToString("#####0.00")),
                                        new XAttribute("fechaConcesion", dtN1.Tables[0].Rows[i]["FECHA_CONCESION"].ToString()),
                                        new XAttribute("fechaVencimiento", dtN1.Tables[0].Rows[i]["FECHA_VENCIMIENTO"].ToString()),
                                        new XAttribute("periodicidadPago", dtN1.Tables[0].Rows[i]["PERIODICIDAD_PAGO"].ToString()),
                                        new XAttribute("oficinaConcesion", dtN1.Tables[0].Rows[i]["OFICINA_CONCESION"].ToString()),
                                        new XAttribute("garanteCodeudorGarantia", dtN1.Tables[0].Rows[i]["GARANTES_GARANTIAS"].ToString()),
                                        new XAttribute("tipoCredito", dtN1.Tables[0].Rows[i]["TIPO_CREDITO"].ToString()),
                                        new XAttribute("estadoOperacion", dtN1.Tables[0].Rows[i]["ESTADO_OPERACION"].ToString()),
                                        new XAttribute("tipoOperacion", dtN1.Tables[0].Rows[i]["TIPO_OPERACION"].ToString()),
                                        new XAttribute("numeroOperacionAnterior", dtN1.Tables[0].Rows[i]["NUMERO_OPERACION_ANT"].ToString()),
                                        new XAttribute("causalVinculacion", dtN1.Tables[0].Rows[i]["CAUSAL_VINCULACION"].ToString()),
                                        new XAttribute("actividadEconomicaReceptoraOperacion", dtN1.Tables[0].Rows[i]["ACTIVIDAD_ECONOMICA"].ToString()));

                    /*////////////////////////////////////////////////////////////////////////////*/
                    /*//////////////PERMITE ELIMINAR TODOS LOS DATOS QUE ESTEN EN BLANCO/////////*/

                    IEnumerable<XAttribute> lista = from elimina in elemento.Attributes()
                                                    where (string)elimina == ""
                                                    select elimina;
                    lista.Remove();
                    /*/////////////////////////////////////////////////////////////////////////////*/

                    cabecera.Add(elemento);
                    /**************FIN CUERPO ARCHIVO XML*********************/
                }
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO XML C01", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO XML C01");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void C02XML()
    {
        try
        {
            /*****************************************************************************/
            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);

            try
            {
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteSepsC02Seg4_5("1", txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR ESTRUCTURA C02", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR ESTRUCTURA C02");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR ESTRUCTURA C02", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR ESTRUCTURA C02");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ESTRUCTURA C02", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ESTRUCTURA C02");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            /*****************************************************************************/



            /*****************************************************************************/
            DataSet dtN1 = new DataSet();
            try
            {
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select tipo_identificacion, identificacion, numero_operacion, dias_morocidad, calificacion_propia, valor_por_vencer, valor_no_devenga, valor_vencido, saldo_total, forma_cancelacion, valor_demanda_judicial, valor_cartera_castigada, nvl(to_char(fecha_castigo,'DD/MM/YYYY'),null) fecha_castigo, provision_constituida, cuota_credito, numero_garantia, tipo_garantia, valor_garantia, codsuc, codcl, codigo_grupo from temp_c02_seg_4_5", out sError));
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS C02", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS C02");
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
                    OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo XML...", "CARGAR DATOS C02");
                    //return;
                }
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS C02", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS C02");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            /********************************************************************************/



            /********************************************************************************/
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RUC INSTITUCIÓN XML C02", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RUC INSTITUCIÓN XML C02");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RUC INSTITUCIÓN XML C02", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RUC INSTITUCIÓN XML C02");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            /********************************************************************************/


            /********************************************************************************/
            string ruta, rutaPrin, rutazip, md5;

            ZipFile zip = new ZipFile();

            rutaPrin = @"C:\ReporteSEPS(CREDITOS_SEG_4_5)";
            Directory.CreateDirectory(rutaPrin);

            ruta = @"" + rutaPrin + "\\C02_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text;
            Directory.CreateDirectory(ruta);

            rutazip = ruta + "\\" + "C02_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml";
            md5 = @"" + ruta + "\\" + "C02_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + "-hash" + ".txt"; ;//Nombre de archivo txt en cual se escribe el codigo hash del archivo XML

            /******INICIO DEL ARCHIVO XML**************/
            FileStream myFileStream = new FileStream(ruta + "\\" + "C02_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml", FileMode.Create);
            XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

            writerxml.WriteStartDocument();

            /**************ENCABEZADO ARCHIVO XML*********************/
            XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
            XElement cabecera = new XElement("saldo",
                                new XAttribute(XNamespace.None + "xmlns", "http://www.seps.gob.ec/c02"),
                                new XAttribute("estructura", "C02"),
                                new XAttribute("rucEntidad", RUC),
                                new XAttribute("fechaCorte", lblDia.Text + "/" + lblMes.Text + "/" + lblAnio.Text),
                                new XAttribute("numRegistro", dtN1.Tables[0].Rows.Count + 1));
            /**************FIN ENCABEZADO ARCHIVO XML*********************/


            /**************CUERPO ARCHIVO XML*********************/
            if (dtN1.Tables[0].Rows.Count != 0)
            {
                for (int i = 0; i < dtN1.Tables[0].Rows.Count; i++)
                {
                    XElement elemento = new XElement("elemento",
                                        new XAttribute("tipoIdentificacionSujeto", dtN1.Tables[0].Rows[i]["TIPO_IDENTIFICACION"].ToString()),
                                        new XAttribute("identificacionSujeto", dtN1.Tables[0].Rows[i]["IDENTIFICACION"].ToString()),
                                        new XAttribute("numeroOperacion", dtN1.Tables[0].Rows[i]["NUMERO_OPERACION"].ToString()),
                                        new XAttribute("diasMorosidad", dtN1.Tables[0].Rows[i]["DIAS_MOROCIDAD"].ToString()),
                                        new XAttribute("calificacion", dtN1.Tables[0].Rows[i]["CALIFICACION_PROPIA"].ToString()),
                                        new XAttribute("valorVencer", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_POR_VENCER"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorNoDevengaInteres", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_NO_DEVENGA"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencido", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_VENCIDO"].ToString()).ToString("#####0.00")),
                                        new XAttribute("saldoTotal", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["SALDO_TOTAL"].ToString()).ToString("#####0.00")),
                                        new XAttribute("formaCancelacion", dtN1.Tables[0].Rows[i]["FORMA_CANCELACION"].ToString()),
                                        new XAttribute("valorDemandaJudicial", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_DEMANDA_JUDICIAL"].ToString()).ToString("#####0.00")),
                                        new XAttribute("carteraCastigada", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_CARTERA_CASTIGADA"].ToString()).ToString("#####0.00")),



                                        new XAttribute("fechaCastigo", dtN1.Tables[0].Rows[i]["FECHA_CASTIGO"].ToString()),
                                        new XAttribute("provisionConstituida", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["PROVISION_CONSTITUIDA"].ToString()).ToString("#####0.00")),
                                        new XAttribute("cuotaCredito", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["CUOTA_CREDITO"].ToString()).ToString("#####0.00")),
                                        new XAttribute("numeroGarantia", dtN1.Tables[0].Rows[i]["NUMERO_GARANTIA"].ToString()),
                                        new XAttribute("tipoGarantia", dtN1.Tables[0].Rows[i]["TIPO_GARANTIA"].ToString()),
                                        new XAttribute("valorGarantia", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_GARANTIA"].ToString()).ToString("#####0.00")));

                    /*////////////////////////////////////////////////////////////////////////////*/
                    /*//////////////PERMITE ELIMINAR TODOS LOS DATOS QUE ESTEN EN BLANCO/////////*/

                    IEnumerable<XAttribute> lista = from elimina in elemento.Attributes()
                                                    where (string)elimina == ""
                                                    select elimina;
                    lista.Remove();
                    /*/////////////////////////////////////////////////////////////////////////////*/
                    XAttribute dato0 = elemento.Attribute("valorGarantia");

                    if (dtN1.Tables[0].Rows[i]["VALOR_GARANTIA"].ToString() == "9999999999")
                    {
                        dato0.Remove();
                    }


                    cabecera.Add(elemento);
                    /**************FIN CUERPO ARCHIVO XML*********************/

                }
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO XML C02", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO XML C02");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GenerarExcelC01()
    {
        try
        {
            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);

            try
            {
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteSepsC01Seg4_5(txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR ESTRUCTURA EXCEL C01", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR ESTRUCTURA EXCEL C01");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR ESTRUCTURA EXCEL C01", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR ESTRUCTURA EXCEL C01");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ESTRUCTURA EXCEL C01", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ESTRUCTURA EXCEL C01");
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
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from temp_c01_seg_4_5", out sError));
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS EXCEL C01", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS EXCEL C01");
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
                    OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo Excel...", "CARGAR DATOS EXCEL C01");
                    return;
                }
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS EXCEL C01", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS EXCEL C01");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string rutaPrin, archivo;
            rutaPrin = @"C:\ReporteSEPS(CREDITOS_SEG_4_5)";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivosExcel";
            Directory.CreateDirectory(subruta);

            var wbCabecera = new XLWorkbook();
            wbCabecera.Worksheets.Add(dtN1.Tables[0]);
            archivo = subruta + "\\C01_Operaciones_Concedidas.xlsx";
            wbCabecera.SaveAs(subruta + "\\C01_Operaciones_Concedidas.xlsx");

            Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\C01_Operaciones_Concedidas.xlsx");

        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXCEL C01", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR  EXCEL C01");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GenerarExcelC02()
    {
        try
        {
            /*****************************************************************************/
            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);

            try
            {
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteSepsC02Seg4_5("1", txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR ESTRUCTURA EXCEL C02", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR ESTRUCTURA EXCEL C02");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR ESTRUCTURA EXCEL C02", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR ESTRUCTURA EXCEL C02");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ESTRUCTURA EXCEL C02", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ESTRUCTURA EXCEL C02");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            /*****************************************************************************/



            /*****************************************************************************/
            DataSet dtN1 = new DataSet();
            try
            {
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from temp_c02_seg_4_5", out sError));
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS EXCEL C02", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS EXCEL C02");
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
                    OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo Excel...", "CARGAR DATOS EXCEL C02");
                    return;
                }
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS EXCEL C02", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS EXCEL C02");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            /********************************************************************************/



            /********************************************************************************/

            string rutaPrin, archivo;
            rutaPrin = @"C:\ReporteSEPS(CREDITOS_SEG_4_5)";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivosExcel";
            Directory.CreateDirectory(subruta);

            var wbArchivo = new XLWorkbook();
            wbArchivo.Worksheets.Add(dtN1.Tables[0]);
            archivo = subruta + "\\C02_Saldos_de_Operaciones.xlsx";
            wbArchivo.SaveAs(subruta + "\\C02_Saldos_de_Operaciones.xlsx");

            Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\C02_Saldos_de_Operaciones.xlsx");
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO EXCEL C02", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO EXCEL C02");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GenerarCierreHistorico()
    {
        try
        {
            string sPvError = "", sError;
            clsReporteSeps obj = new clsReporteSeps("", "", "", "");
            DataSet dt = new DataSet();


            if ((new clsReportes((objGeneral)Session["servidor"])).CierreEstructuraSeg4_5(txtFechaFinal.Text, out sPvError, out sError))
            {
                if (sError.Length == 0)
                {
                    if (sPvError.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Cierre Realizado con Exito...");
                    }
                    else
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CIERRE ESTRUCTURAS", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CIERRE ESTRUCTURAS");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CIERRE ESTRUCTURAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CIERRE ESTRUCTURAS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CIERRE ESTRUCTURAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CIERRE ESTRUCTURAS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CIERRE ESTRUCTURAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CIERRE ESTRUCTURAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    public void validar(out string sMensaje)
    {
        sMensaje = "";
        foreach (Control c in PnlChk.Controls)
        {
            if (c is CheckBox && ((CheckBox)c).Checked == true)
            {
                sMensaje = "1";
                return;
            }
        }

    }
    protected void btnGenZip_Click(object sender, EventArgs e)
    {
        string SMS;
        DateTime date;
        validar(out SMS);
        if (SMS == "1")
        {
            if (txtFechaFinal.Text.Length != 0 && txtFechaInicial.Text.Length != 0)
            {
                if (DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date))
                {
                    if (ChkC01.Checked == true)
                    {
                        C01XML();
                    }
                    if (ChkC02.Checked == true)
                    {
                        C02XML();
                    }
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
            OKMessageBox1.ShowMessage("Tiene que Seleccionar un Reporte...");
        }
    }

    protected void btnGenExcel_Click(object sender, EventArgs e)
    {
        string SMS;
        DateTime date;
        validar(out SMS);
        if (SMS == "1")
        {
            if (txtFechaFinal.Text.Length != 0 && txtFechaInicial.Text.Length != 0)
            {
                if (DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date))
                {
                    if (ChkC01.Checked == true)
                    {
                        GenerarExcelC01();
                    }
                    if (ChkC02.Checked == true)
                    {
                        GenerarExcelC02();
                    }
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
            OKMessageBox1.ShowMessage("Tiene que Seleccionar un Reporte...");
        }
    }

    protected void ChkC01_CheckedChanged(object sender, EventArgs e)
    {
        ChkC02.Checked = false;
    }

    protected void ChkC02_CheckedChanged(object sender, EventArgs e)
    {
        ChkC01.Checked = false;
    }

    protected void btnGenerarHistorico_Click(object sender, EventArgs e)
    {
        DateTime date;
        if (txtFechaFinal.Text.Length != 0)
        {
            if (DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date))
            {
                GenerarCierreHistorico();
            }
            else
            {
                OKMessageBox1.ShowMessage("La Fecha Final no tiene el formato Correcto...(dd/MM/yyyy)");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Final...");
        }
    }
    protected void Buttoni_Click(object sender, EventArgs e)
    {

    }
    protected void cmdCargarArchivo_Click(object sender, EventArgs e)
    {
        try
        {
            if (flieUpArchivos.HasFile)
            {
                // Se verifica que la extensión sea de un formato válido
                string ext = flieUpArchivos.PostedFile.FileName;
                ext = ext.Substring(ext.LastIndexOf(".") + 1).ToLower();
                string[] formatos =
                  new string[] { "xlsx" };
                if (Array.IndexOf(formatos, ext) < 0)
                    lblMensajeError.Text = "Formato de imagen inválido.";
                else
                    GuardarArchivo(flieUpArchivos.PostedFile);
                //else
                //    GuardarBD(fileUploader1.PostedFile);
            }
            else
                lblMensajeError.Text = "Seleccione un archivo del disco duro.";
        }
        catch (Exception ex)
        {
            lblMensajeError.Text = ex.Message;
        }


    }
    private void GuardarArchivo(HttpPostedFile file)
    {
        // Se carga la ruta física de la carpeta temp del sitio
        string ruta = Server.MapPath("~/xlsx");

        // Si el directorio no existe, crearlo
        if (!Directory.Exists(ruta))
            Directory.CreateDirectory(ruta);

        string archivo = String.Format("{0}\\{1}", ruta, file.FileName);

        //// Verificar que el archivo no exista
        //if (File.Exists(archivo))
        //{

        //    lblMensajeError.Text = (String.Format(
        //      "Ya existe una imagen con nombre\"{0}\".", file.FileName));
        //}
        //else
        //{
        file.SaveAs(archivo);

        grabarBaseDatos(archivo);
        //}
    }

    DataTable DevolverDatos(string sFile)
    {
        SmartXLS.WorkBook m_book = new SmartXLS.WorkBook();
        m_book.readXLSX(sFile);

        //Read data from spreadsheet.
        DataTable customersTable = m_book.ExportDataTable();
        return customersTable;
    }

    void grabarBaseDatos(string sFile)
    {
        try
        {
            DataTable dt = DevolverDatos(sFile);
            dt.Rows.RemoveAt(0);
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                dt.Columns[i].ColumnName = "N" + (i + 1).ToString();
            }
            if ((new clsReportes((objGeneral)Session["servidor"])).CargarDeProvision(dt, out PvError, out sError))
            {
                if (PvError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("GUARDADO SATISFACTORIAMENTE");
                    //return;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR PROVISION", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR PROVISION");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR PROVISION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR PROVISION");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR PROVISION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR PROVISION");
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