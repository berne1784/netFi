using Ionic.Zip;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;
using CapaMD5;
using CapaDatosGeneradorReportes;
using System.Data;
using SmartXLS;
using ClosedXML.Excel;
using CapaDatosObjetos;
using CapaDeValidacion;

public partial class ReportesSEPS_C_ : System.Web.UI.Page
{
    /****Autor: Walter Acevedo***/
    /**Fecha: 18/03/2016***/
    string sError, PvError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ReportesSEPS_C_";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        if (!IsPostBack)
        {
            pnlValores.Visible = false;
        }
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
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteSepsC01(txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR EXTRUCTURA C01", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR EXTRUCTURA C01");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR EXTRUCTURA C01", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR EXTRUCTURA C01");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXTRUCTURA C01", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR EXTRUCTURA C01");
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
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT TIPO_IDENTIFICACION,IDENTIFICACION,NUMERO_OPERACION,VALOR_OPERACION,TASA_INTERES,TEA, nvl(to_char(FECHA_CONCESION,'DD/MM/YYYY'),null)FECHA_CONCESION,nvl(to_char(FECHA_VENCIMIENTO,'DD/MM/YYYY'),null)FECHA_VENCIMIENTO,LINEA_CREDITO,PERIODICIDAD_PAGO,FRECUENCIA_REVISION,OFICINA_CONCESION,GARANTES_GARANTIAS,TIPO_CREDITO,CLASE_CREDITO,ESTADO_OPERACION,NUMERO_OPERACION_ANT,ORIGEN_OPERACION,TIPO_OPERACION,CAUSAL_VINCULACION,DESTINO_FINANCIERO,ACTIVIDAD_ECONOMICA,DESTINO_GEO_PROVINCIA,DESTINO_GEO_CANTON,DESTINO_GEO_PARROQUIA,TOTAL_INGRESOS,TOTAL_EGRESOS,PATRIMONIO_SUJETO,ACTIVIDAD_SUJETO,NIVEL_ESTUDIOS,TIPO_VIVIENDA,NIVEL_ESTUDIOS_ESPERADO,NUMERO_PARTICIPA_CRED_SOL,CODIGO_SOCIO,CODIGO_SUCURSAL,aplicaResolucion,aplicaPeriodoGracia,numPeriodoGracia,valCondonacionInteresNormal,valCondonacionInteresMora,valCondonacionGastoLegal,valCondonacionDemandaJudicial,porcentajeretencion,valorretenido,montodesembolsado FROM TEMP_C01", out sError));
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

            rutaPrin = @"C:\ReporteSEPS(CREDITOS)";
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
                                new XAttribute("estructura", "C01"),
                                new XAttribute("rucEntidad", RUC),
                                new XAttribute("fechaCorte", lblDia.Text + "/" + lblMes.Text + "/" + lblAnio.Text),
                                new XAttribute("numRegistro", dtN1.Tables[0].Rows.Count + 1),
                                new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                                new XAttribute(n1 + "schemaLocation", "http://www.seps.gob.ec/operaciones operaciones/operacionesconcedidas.xsd"),
                                new XAttribute(XNamespace.None + "xmlns", "http://www.seps.gob.ec/operaciones"));
            /**************FIN ENCABEZADO ARCHIVO XML*********************/


            /**************CUERPO ARCHIVO XML*********************/
            XElement elemento = null;
            if (dtN1.Tables[0].Rows.Count != 0)
            {
                for (int i = 0; i < dtN1.Tables[0].Rows.Count; i++)
                {
                    if (dtN1.Tables[0].Rows[i]["aplicaResolucion"].ToString() == "I")
                    {
                        elemento = new XElement("elemento",
                                        new XAttribute("tipoIdentificacionSujeto", dtN1.Tables[0].Rows[i]["TIPO_IDENTIFICACION"].ToString()),
                                        new XAttribute("identificacionSujeto", dtN1.Tables[0].Rows[i]["IDENTIFICACION"].ToString()),
                                        new XAttribute("numeroOperacion", dtN1.Tables[0].Rows[i]["NUMERO_OPERACION"].ToString()),
                                        new XAttribute("valorOperacion", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_OPERACION"].ToString()).ToString("#####0.00")),
                                        new XAttribute("tasaInteresNominal", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["TASA_INTERES"].ToString()).ToString("#####0.00")),
                                        new XAttribute("tasaEfectivaAnual", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["TEA"].ToString()).ToString("#####0.00")),
                                        new XAttribute("fechaConcesion", dtN1.Tables[0].Rows[i]["FECHA_CONCESION"].ToString()),
                                        new XAttribute("fechaVencimiento", dtN1.Tables[0].Rows[i]["FECHA_VENCIMIENTO"].ToString()),
                                        new XAttribute("lineaCredito", dtN1.Tables[0].Rows[i]["LINEA_CREDITO"].ToString()),
                                        new XAttribute("periodicidadPago", dtN1.Tables[0].Rows[i]["PERIODICIDAD_PAGO"].ToString()),
                                        new XAttribute("frecuenciaRevision", dtN1.Tables[0].Rows[i]["FRECUENCIA_REVISION"].ToString()),
                                        new XAttribute("oficinaConcesion", dtN1.Tables[0].Rows[i]["OFICINA_CONCESION"].ToString()),
                                        new XAttribute("garante", dtN1.Tables[0].Rows[i]["GARANTES_GARANTIAS"].ToString()),
                                        new XAttribute("tipoCredito", dtN1.Tables[0].Rows[i]["TIPO_CREDITO"].ToString()),
                                        new XAttribute("claseCredito", dtN1.Tables[0].Rows[i]["CLASE_CREDITO"].ToString()),
                                        new XAttribute("estadoOperacion", dtN1.Tables[0].Rows[i]["ESTADO_OPERACION"].ToString()),
                                        new XAttribute("numeroOperacionAnterior", dtN1.Tables[0].Rows[i]["NUMERO_OPERACION_ANT"].ToString()),
                                        new XAttribute("origenOperacion", dtN1.Tables[0].Rows[i]["ORIGEN_OPERACION"].ToString()),
                                        new XAttribute("tipoOperacion", dtN1.Tables[0].Rows[i]["TIPO_OPERACION"].ToString()),
                                        new XAttribute("causalVinculacion", dtN1.Tables[0].Rows[i]["CAUSAL_VINCULACION"].ToString()),
                                        new XAttribute("destinoFinanciero", dtN1.Tables[0].Rows[i]["DESTINO_FINANCIERO"].ToString()),
                                        new XAttribute("actividadEconomica", dtN1.Tables[0].Rows[i]["ACTIVIDAD_ECONOMICA"].ToString()),
                                        new XAttribute("geograficoProvincia", dtN1.Tables[0].Rows[i]["DESTINO_GEO_PROVINCIA"].ToString()),
                                        new XAttribute("geograficoCanton", dtN1.Tables[0].Rows[i]["DESTINO_GEO_CANTON"].ToString()),
                                        new XAttribute("geograficoParroquia", dtN1.Tables[0].Rows[i]["DESTINO_GEO_PARROQUIA"].ToString()),
                                        new XAttribute("totalIngresosSujeto", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["TOTAL_INGRESOS"].ToString()).ToString("#####0.00")),
                                        new XAttribute("totalEgresosSujeto", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["TOTAL_EGRESOS"].ToString()).ToString("#####0.00")),
                                        new XAttribute("patrimonioSujeto", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["PATRIMONIO_SUJETO"].ToString()).ToString("#####0.00")),
                                        new XAttribute("actividadSujeto", dtN1.Tables[0].Rows[i]["ACTIVIDAD_SUJETO"].ToString()),
                                        new XAttribute("nivelEstudios", dtN1.Tables[0].Rows[i]["NIVEL_ESTUDIOS"].ToString()),
                                        new XAttribute("tipoVivienda", dtN1.Tables[0].Rows[i]["TIPO_VIVIENDA"].ToString()),
                                        new XAttribute("nivelEstudioEsperado", dtN1.Tables[0].Rows[i]["NIVEL_ESTUDIOS_ESPERADO"].ToString()),
                                        new XAttribute("numParticipantesCredito", dtN1.Tables[0].Rows[i]["NUMERO_PARTICIPA_CRED_SOL"].ToString()),
                                        new XAttribute("aplicaResolucion", dtN1.Tables[0].Rows[i]["aplicaResolucion"].ToString()),

                                        new XAttribute("aplicaPeriodoGracia", dtN1.Tables[0].Rows[i]["aplicaPeriodoGracia"].ToString()),
                                        new XAttribute("numPeriodoGracia", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["numPeriodoGracia"].ToString()).ToString("#####0")),
                                        new XAttribute("valCondonacionInteresNormal", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["valCondonacionInteresNormal"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valCondonacionInteresMora", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["valCondonacionInteresMora"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valCondonacionGastoLegal", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["valCondonacionGastoLegal"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valCondonacionDemandaJudicial", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["valCondonacionDemandaJudicial"].ToString()).ToString("#####0.00")),
                                        dtN1.Tables[0].Rows[i]["porcentajeretencion"].ToString().Length > 0 ?
                                            new XAttribute("porcentajeRetencion", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["porcentajeretencion"]).ToString("#####0.00")) :
                                            null,
                                        dtN1.Tables[0].Rows[i]["valorretenido"].ToString().Length > 0 ?
                                            new XAttribute("valorRetenido", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["valorretenido"]).ToString("#####0.00")) :
                                            null,
                                        dtN1.Tables[0].Rows[i]["montodesembolsado"].ToString().Length > 0 ?
                                            new XAttribute("montoDesembolsado", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["montodesembolsado"]).ToString("#####0.00")) :
                                            null
                                    );
                    }

                    if (dtN1.Tables[0].Rows[i]["aplicaResolucion"].ToString() == "O")

                    {
                        elemento = new XElement("elemento",
                                        new XAttribute("tipoIdentificacionSujeto", dtN1.Tables[0].Rows[i]["TIPO_IDENTIFICACION"].ToString()),
                                        new XAttribute("identificacionSujeto", dtN1.Tables[0].Rows[i]["IDENTIFICACION"].ToString()),
                                        new XAttribute("numeroOperacion", dtN1.Tables[0].Rows[i]["NUMERO_OPERACION"].ToString()),
                                        new XAttribute("valorOperacion", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_OPERACION"].ToString()).ToString("#####0.00")),
                                        new XAttribute("tasaInteresNominal", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["TASA_INTERES"].ToString()).ToString("#####0.00")),
                                        new XAttribute("tasaEfectivaAnual", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["TEA"].ToString()).ToString("#####0.00")),
                                        new XAttribute("fechaConcesion", dtN1.Tables[0].Rows[i]["FECHA_CONCESION"].ToString()),
                                        new XAttribute("fechaVencimiento", dtN1.Tables[0].Rows[i]["FECHA_VENCIMIENTO"].ToString()),
                                        new XAttribute("lineaCredito", dtN1.Tables[0].Rows[i]["LINEA_CREDITO"].ToString()),
                                        new XAttribute("periodicidadPago", dtN1.Tables[0].Rows[i]["PERIODICIDAD_PAGO"].ToString()),
                                        new XAttribute("frecuenciaRevision", dtN1.Tables[0].Rows[i]["FRECUENCIA_REVISION"].ToString()),
                                        new XAttribute("oficinaConcesion", dtN1.Tables[0].Rows[i]["OFICINA_CONCESION"].ToString()),
                                        new XAttribute("garante", dtN1.Tables[0].Rows[i]["GARANTES_GARANTIAS"].ToString()),
                                        new XAttribute("tipoCredito", dtN1.Tables[0].Rows[i]["TIPO_CREDITO"].ToString()),
                                        new XAttribute("claseCredito", dtN1.Tables[0].Rows[i]["CLASE_CREDITO"].ToString()),
                                        new XAttribute("estadoOperacion", dtN1.Tables[0].Rows[i]["ESTADO_OPERACION"].ToString()),
                                        new XAttribute("numeroOperacionAnterior", dtN1.Tables[0].Rows[i]["NUMERO_OPERACION_ANT"].ToString()),
                                        new XAttribute("origenOperacion", dtN1.Tables[0].Rows[i]["ORIGEN_OPERACION"].ToString()),
                                        new XAttribute("tipoOperacion", dtN1.Tables[0].Rows[i]["TIPO_OPERACION"].ToString()),
                                        new XAttribute("causalVinculacion", dtN1.Tables[0].Rows[i]["CAUSAL_VINCULACION"].ToString()),
                                        new XAttribute("destinoFinanciero", dtN1.Tables[0].Rows[i]["DESTINO_FINANCIERO"].ToString()),
                                        new XAttribute("actividadEconomica", dtN1.Tables[0].Rows[i]["ACTIVIDAD_ECONOMICA"].ToString()),
                                        new XAttribute("geograficoProvincia", dtN1.Tables[0].Rows[i]["DESTINO_GEO_PROVINCIA"].ToString()),
                                        new XAttribute("geograficoCanton", dtN1.Tables[0].Rows[i]["DESTINO_GEO_CANTON"].ToString()),
                                        new XAttribute("geograficoParroquia", dtN1.Tables[0].Rows[i]["DESTINO_GEO_PARROQUIA"].ToString()),
                                        new XAttribute("totalIngresosSujeto", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["TOTAL_INGRESOS"].ToString()).ToString("#####0.00")),
                                        new XAttribute("totalEgresosSujeto", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["TOTAL_EGRESOS"].ToString()).ToString("#####0.00")),
                                        new XAttribute("patrimonioSujeto", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["PATRIMONIO_SUJETO"].ToString()).ToString("#####0.00")),
                                        new XAttribute("actividadSujeto", dtN1.Tables[0].Rows[i]["ACTIVIDAD_SUJETO"].ToString()),
                                        new XAttribute("nivelEstudios", dtN1.Tables[0].Rows[i]["NIVEL_ESTUDIOS"].ToString()),
                                        new XAttribute("tipoVivienda", dtN1.Tables[0].Rows[i]["TIPO_VIVIENDA"].ToString()),
                                        new XAttribute("nivelEstudioEsperado", dtN1.Tables[0].Rows[i]["NIVEL_ESTUDIOS_ESPERADO"].ToString()),
                                        new XAttribute("numParticipantesCredito", dtN1.Tables[0].Rows[i]["NUMERO_PARTICIPA_CRED_SOL"].ToString()),
                                        new XAttribute("aplicaResolucion", dtN1.Tables[0].Rows[i]["aplicaResolucion"].ToString()),
                                        dtN1.Tables[0].Rows[i]["porcentajeretencion"].ToString().Length > 0 ?
                                            new XAttribute("porcentajeRetencion", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["porcentajeretencion"]).ToString("#####0.00")) :
                                            null,
                                        dtN1.Tables[0].Rows[i]["valorretenido"].ToString().Length > 0 ?
                                            new XAttribute("valorRetenido", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["valorretenido"]).ToString("#####0.00")) :
                                            null,
                                        dtN1.Tables[0].Rows[i]["montodesembolsado"].ToString().Length > 0 ?
                                            new XAttribute("montoDesembolsado", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["montodesembolsado"]).ToString("#####0.00")) :
                                            null
                                    );
                    }

                    if (dtN1.Tables[0].Rows[i]["aplicaResolucion"].ToString().Length == 0)

                    {

                        elemento = new XElement("elemento",
                                        new XAttribute("tipoIdentificacionSujeto", dtN1.Tables[0].Rows[i]["TIPO_IDENTIFICACION"].ToString()),
                                        new XAttribute("identificacionSujeto", dtN1.Tables[0].Rows[i]["IDENTIFICACION"].ToString()),
                                        new XAttribute("numeroOperacion", dtN1.Tables[0].Rows[i]["NUMERO_OPERACION"].ToString()),
                                        new XAttribute("valorOperacion", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_OPERACION"].ToString()).ToString("#####0.00")),
                                        new XAttribute("tasaInteresNominal", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["TASA_INTERES"].ToString()).ToString("#####0.00")),
                                        new XAttribute("tasaEfectivaAnual", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["TEA"].ToString()).ToString("#####0.00")),
                                        new XAttribute("fechaConcesion", dtN1.Tables[0].Rows[i]["FECHA_CONCESION"].ToString()),
                                        new XAttribute("fechaVencimiento", dtN1.Tables[0].Rows[i]["FECHA_VENCIMIENTO"].ToString()),
                                        new XAttribute("lineaCredito", dtN1.Tables[0].Rows[i]["LINEA_CREDITO"].ToString()),
                                        new XAttribute("periodicidadPago", dtN1.Tables[0].Rows[i]["PERIODICIDAD_PAGO"].ToString()),
                                        new XAttribute("frecuenciaRevision", dtN1.Tables[0].Rows[i]["FRECUENCIA_REVISION"].ToString()),
                                        new XAttribute("oficinaConcesion", dtN1.Tables[0].Rows[i]["OFICINA_CONCESION"].ToString()),
                                        new XAttribute("garante", dtN1.Tables[0].Rows[i]["GARANTES_GARANTIAS"].ToString()),
                                        new XAttribute("tipoCredito", dtN1.Tables[0].Rows[i]["TIPO_CREDITO"].ToString()),
                                        new XAttribute("claseCredito", dtN1.Tables[0].Rows[i]["CLASE_CREDITO"].ToString()),
                                        new XAttribute("estadoOperacion", dtN1.Tables[0].Rows[i]["ESTADO_OPERACION"].ToString()),
                                        new XAttribute("numeroOperacionAnterior", dtN1.Tables[0].Rows[i]["NUMERO_OPERACION_ANT"].ToString()),
                                        new XAttribute("origenOperacion", dtN1.Tables[0].Rows[i]["ORIGEN_OPERACION"].ToString()),
                                        new XAttribute("tipoOperacion", dtN1.Tables[0].Rows[i]["TIPO_OPERACION"].ToString()),
                                        new XAttribute("causalVinculacion", dtN1.Tables[0].Rows[i]["CAUSAL_VINCULACION"].ToString()),
                                        new XAttribute("destinoFinanciero", dtN1.Tables[0].Rows[i]["DESTINO_FINANCIERO"].ToString()),
                                        new XAttribute("actividadEconomica", dtN1.Tables[0].Rows[i]["ACTIVIDAD_ECONOMICA"].ToString()),
                                        new XAttribute("geograficoProvincia", dtN1.Tables[0].Rows[i]["DESTINO_GEO_PROVINCIA"].ToString()),
                                        new XAttribute("geograficoCanton", dtN1.Tables[0].Rows[i]["DESTINO_GEO_CANTON"].ToString()),
                                        new XAttribute("geograficoParroquia", dtN1.Tables[0].Rows[i]["DESTINO_GEO_PARROQUIA"].ToString()),
                                        new XAttribute("totalIngresosSujeto", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["TOTAL_INGRESOS"].ToString()).ToString("#####0.00")),
                                        new XAttribute("totalEgresosSujeto", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["TOTAL_EGRESOS"].ToString()).ToString("#####0.00")),
                                        new XAttribute("patrimonioSujeto", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["PATRIMONIO_SUJETO"].ToString()).ToString("#####0.00")),
                                        new XAttribute("actividadSujeto", dtN1.Tables[0].Rows[i]["ACTIVIDAD_SUJETO"].ToString()),
                                        new XAttribute("nivelEstudios", dtN1.Tables[0].Rows[i]["NIVEL_ESTUDIOS"].ToString()),
                                        new XAttribute("tipoVivienda", dtN1.Tables[0].Rows[i]["TIPO_VIVIENDA"].ToString()),
                                        new XAttribute("nivelEstudioEsperado", dtN1.Tables[0].Rows[i]["NIVEL_ESTUDIOS_ESPERADO"].ToString()),
                                        new XAttribute("numParticipantesCredito", dtN1.Tables[0].Rows[i]["NUMERO_PARTICIPA_CRED_SOL"].ToString()),
                                        dtN1.Tables[0].Rows[i]["porcentajeretencion"].ToString().Length > 0 ?
                                            new XAttribute("porcentajeRetencion", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["porcentajeretencion"]).ToString("#####0.00")) :
                                            null,
                                        dtN1.Tables[0].Rows[i]["valorretenido"].ToString().Length > 0 ?
                                            new XAttribute("valorRetenido", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["valorretenido"]).ToString("#####0.00")) :
                                            null,
                                        dtN1.Tables[0].Rows[i]["montodesembolsado"].ToString().Length > 0 ?
                                            new XAttribute("montoDesembolsado", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["montodesembolsado"]).ToString("#####0.00")) :
                                            null
                                    );
                    }




                    /*////////////////////////////////////////////////////////////////////////////*/
                    /*//////////////PERMITE ELIMINAR TODOS LOS DATOS QUE ESTEN EN BLANCO/////////*/

                    IEnumerable <XAttribute> lista = from elimina in elemento.Attributes()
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
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteSepsC02("1", txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR EXTRUCTURA C02", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR EXTRUCTURA C02");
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

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR EXTRUCTURA C02", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR EXTRUCTURA C02");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXTRUCTURA C02", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR EXTRUCTURA C02");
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
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TIPO_IDENTIFICACION,IDENTIFICACION,NUMERO_OPERACION,DIAS_MOROCIDAD,CALIFICACION_PROPIA,CALIFICACION_HOMOLOGADA,TASA_INTERES,TIPO_AMORTIZACION,VALOR_POR_VENCER_1_30,VALOR_POR_VENCER_31_90,VALOR_POR_VENCER_91_180,VALOR_POR_VENCER_181_360,VALOR_POR_VENCER_MAS_360,VALOR_NO_DEVENGA_1_30,VALOR_NO_DEVENGA_31_90,VALOR_NO_DEVENGA_91_180,VALOR_NO_DEVENGA_181_360,VALOR_NO_DEVENGA_MAS_360,VALOR_VENCIDO_1_30,VALOR_VENCIDO_31_90,VALOR_VENCIDO_91_180,VALOR_VENCIDO_181_360,VALOR_VENCIDO_MAS_360,VALOR_VENCIDO_181_270,VALOR_VENCIDO_MAS_270,VALOR_VENCIDO_91_270,VALOR_VENCIDO_271_360,VALOR_VENCIDO_361_720,VALOR_VENCIDO_MAS_720,SALDO_TOTAL,FORMA_CANCELACION,VALOR_GTOS_RECUP_CART_EXTJUD, VALOR_GTOS_RECUP_CART_JUD,INTERES_ORDINARIO,INTERES_SOBRE_MORA,VALOR_DEMANDA_JUDICIAL,VALOR_CARTERA_CASTIGADA,nvl(to_char(FECHA_CASTIGO,'DD/MM/YYYY'),null)FECHA_CASTIGO,PROVISION_ESPECIFICA,PROVISION_REQUERIDA_REDUCIDA,PROVISION_CONSTITUIDA,TIPO_OPERACION,OBJETO_FIDEICOMISO,PRIMA_DESCUENTO,CUOTA_CREDITO,nvl(to_char(FECHA_ULT_CUOTA_COMPLETA,'DD/MM/YYYY'),null)FECHA_ULT_CUOTA_COMPLETA,  CODSUC,CODCL from TEMP_C02", out sError));
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR DATOS C02");
                    return;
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

            rutaPrin = @"C:\ReporteSEPS(CREDITOS)";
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
                                new XAttribute("estructura", "C02"),
                                new XAttribute("rucEntidad", RUC),
                                new XAttribute("fechaCorte", lblDia.Text + "/" + lblMes.Text + "/" + lblAnio.Text),
                                new XAttribute("numRegistro", dtN1.Tables[0].Rows.Count + 1),
                                new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                                new XAttribute(n1 + "schemaLocation", "http://www.seps.gob.ec/saldosoperacionales saldosoperacionales/saldosoperacionales.xsd"),
                                new XAttribute(XNamespace.None + "xmlns", "http://www.seps.gob.ec/saldosoperacionales"));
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
                                        new XAttribute("calificacionHomologada", dtN1.Tables[0].Rows[i]["CALIFICACION_HOMOLOGADA"].ToString()),
                                        new XAttribute("tasaInteresEfectiva", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["TASA_INTERES"].ToString()).ToString("#####0.00")),
                                        new XAttribute("tipoAmortizacion", dtN1.Tables[0].Rows[i]["TIPO_AMORTIZACION"].ToString()),
                                        new XAttribute("valorVencer1_30", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_POR_VENCER_1_30"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencer31_90", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_POR_VENCER_31_90"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencer91_180", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_POR_VENCER_91_180"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencer181_360", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_POR_VENCER_181_360"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencerMas360", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_POR_VENCER_MAS_360"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorNoDevInteres1_30", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_NO_DEVENGA_1_30"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorNoDevInteres31_90", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_NO_DEVENGA_31_90"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorNoDevInteres91_180", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_NO_DEVENGA_91_180"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorNoDevInteres181_360", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_NO_DEVENGA_181_360"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorNoDevInteresMas360", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_NO_DEVENGA_MAS_360"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencido1_30", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_VENCIDO_1_30"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencido31_90", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_VENCIDO_31_90"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencido91_180", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_VENCIDO_91_180"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencido181_360", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_VENCIDO_181_360"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencidoMas360", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_VENCIDO_MAS_360"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencido181_270", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_VENCIDO_181_270"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencidoMas270", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_VENCIDO_MAS_270"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencido91_270", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_VENCIDO_91_270"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencido271_360", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_VENCIDO_271_360"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencido361_720", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_VENCIDO_361_720"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencidoMas720", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_VENCIDO_MAS_720"].ToString()).ToString("#####0.00")),
                                        new XAttribute("saldoTotal", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["SALDO_TOTAL"].ToString()).ToString("#####0.00")),
                                        new XAttribute("formaCancelacion", dtN1.Tables[0].Rows[i]["FORMA_CANCELACION"].ToString()),
                                        new XAttribute("gestionRecuperCarteraVencida", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_GTOS_RECUP_CART_EXTJUD"].ToString()).ToString("#####0.00")),
                                        new XAttribute("gastosJudicRecuperCarteraVencida", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_GTOS_RECUP_CART_JUD"].ToString()).ToString("#####0.00")),
                                        new XAttribute("interesOrdinario", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["INTERES_ORDINARIO"].ToString()).ToString("#####0.00")),
                                        new XAttribute("interesMora", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["INTERES_SOBRE_MORA"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorDemandaJudicial", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_DEMANDA_JUDICIAL"].ToString()).ToString("#####0.00")),
                                        new XAttribute("carteraCastidada", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_CARTERA_CASTIGADA"].ToString()).ToString("#####0.00")),
                                        new XAttribute("fechaCastigo", dtN1.Tables[0].Rows[i]["FECHA_CASTIGO"].ToString()),
                                        new XAttribute("provisionEspecifica", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["PROVISION_ESPECIFICA"].ToString()).ToString("#####0.00")),
                                        new XAttribute("provisionRequeridaReducida", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["PROVISION_REQUERIDA_REDUCIDA"].ToString()).ToString("#####0.00")),
                                        new XAttribute("provisionConstituida", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["PROVISION_CONSTITUIDA"].ToString()).ToString("#####0.00")),
                                        new XAttribute("tipoOperacion", dtN1.Tables[0].Rows[i]["TIPO_OPERACION"].ToString()),
                                        new XAttribute("objetoFideicomiso", dtN1.Tables[0].Rows[i]["OBJETO_FIDEICOMISO"].ToString()),
                                        new XAttribute("prima", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["PRIMA_DESCUENTO"].ToString()).ToString("#####0.00")),
                                        new XAttribute("cuotaCredito", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["CUOTA_CREDITO"].ToString()).ToString("#####0.00")),
                                        new XAttribute("fechaUltimaCuotaCompPagada", dtN1.Tables[0].Rows[i]["FECHA_ULT_CUOTA_COMPLETA"].ToString()));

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

    void C03XML()
    {
        try
        {

            /*****************************************************************************/
            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);

            try
            {
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteSepsC03("1", txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR EXTRUCTURA C03", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR EXTRUCTURA C03");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR EXTRUCTURA C03", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR EXTRUCTURA C03");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXTRUCTURA C03", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR EXTRUCTURA C03");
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
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TIPO_IDENTIFICACION,IDENTIFICACION,NUMERO_OPERACION,TIPO_GARANTE,TIPO_IDENTIFICACION_GARANTE,IDENTIFICACION_GARANTE,CAUSA_ELIMINACION,nvl(to_char(FECHA_ELIMINACION,'DD/MM/YYYY'),null)FECHA_ELIMINACION,NUMERO_GARANTIA,TIPO_GARANTIA,PROVINCIA,CANTON,PARROQUIA,VALOR_AVALUO_TITULO,VALOR_AVALUO_COMERCIAL,VALOR_AVALUO_CATASTRAL,nvl(to_char(FECHA_AVALUO,'DD/MM/YYYY'),null)FECHA_AVALUO,NUM_REG_GARANTIA,nvl(to_char(FEC_CONTAB_GARANTIA,'DD/MM/YYYY'),null)FEC_CONTAB_GARANTIA,PORC_CUBRE_GARANTIA,ESTADO_REGISTRO,CODIGO_SOCIO,EDAD from TEMP_C03", out sError));
                if (sError.Length != 0)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS C03", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS C03");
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
                    OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo XML...", "CARGAR DATOS C03");
                    //return;
                }
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS C03", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS C03");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RUC INSTITUCIÓN XML C03", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RUC INSTITUCIÓN XML C03");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RUC INSTITUCIÓN XML C03", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RUC INSTITUCIÓN XML C03");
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

            rutaPrin = @"C:\ReporteSEPS(CREDITOS)";
            Directory.CreateDirectory(rutaPrin);

            ruta = @"" + rutaPrin + "\\C03_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text;
            Directory.CreateDirectory(ruta);

            rutazip = ruta + "\\" + "C03_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml";
            md5 = @"" + ruta + "\\" + "C03_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + "-hash" + ".txt"; ;//Nombre de archivo txt en cual se escribe el codigo hash del archivo XML

            /******INICIO DEL ARCHIVO XML**************/
            FileStream myFileStream = new FileStream(ruta + "\\" + "C03_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml", FileMode.Create);
            XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

            writerxml.WriteStartDocument();

            /**************ENCABEZADO ARCHIVO XML*********************/
            XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
            XElement cabecera = new XElement("garantia",
                                new XAttribute("estructura", "C03"),
                                new XAttribute("rucEntidad", RUC),
                                new XAttribute("fechaCorte", lblDia.Text + "/" + lblMes.Text + "/" + lblAnio.Text),
                                new XAttribute("numRegistro", dtN1.Tables[0].Rows.Count + 1),
                                new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                                new XAttribute(n1 + "schemaLocation", "http://www.seps.gob.ec/garantiasreales garantiasreales/garantiasreales.xsd"),
                                new XAttribute(XNamespace.None + "xmlns", "http://www.seps.gob.ec/garantiasreales"));
            /**************FIN ENCABEZADO ARCHIVO XML*********************/


            /**************CUERPO ARCHIVO XML*********************/
            lblar1.Text = null;
            lblr2.Text = null;
            lblr3.Text = null;
            lblr4.Text = null;

            if (dtN1.Tables[0].Rows.Count != 0)
            {
                for (int i = 0; i < dtN1.Tables[0].Rows.Count; i++)
                {
                    if (dtN1.Tables[0].Rows[i]["VALOR_AVALUO_TITULO"].ToString().Length == 0)
                    {
                        lblar1.Text += "<br>" + dtN1.Tables[0].Rows[i]["NUMERO_OPERACION"].ToString();
                    }
                    if (dtN1.Tables[0].Rows[i]["VALOR_AVALUO_COMERCIAL"].ToString().Length == 0)
                    {
                        lblr2.Text += "<br>" + dtN1.Tables[0].Rows[i]["NUMERO_OPERACION"].ToString();
                    }
                    if (dtN1.Tables[0].Rows[i]["VALOR_AVALUO_CATASTRAL"].ToString().Length == 0)
                    {
                        lblr3.Text += "<br>" + dtN1.Tables[0].Rows[i]["NUMERO_OPERACION"].ToString();
                    }
                    if (dtN1.Tables[0].Rows[i]["PORC_CUBRE_GARANTIA"].ToString().Length == 0)
                    {
                        lblr4.Text += "<br>" + dtN1.Tables[0].Rows[i]["NUMERO_OPERACION"].ToString();
                    }
                    if (lblar1.Text.Length == 0 && lblr2.Text.Length == 0 && lblr3.Text.Length == 0 && lblr4.Text.Length == 0)
                    {
                        XElement elemento = new XElement("elemento",
                                            new XAttribute("tipoIdentificacionSujeto", dtN1.Tables[0].Rows[i]["TIPO_IDENTIFICACION"].ToString()),
                                            new XAttribute("identificacionSujeto", dtN1.Tables[0].Rows[i]["IDENTIFICACION"].ToString()),
                                            new XAttribute("numeroOperacion", dtN1.Tables[0].Rows[i]["NUMERO_OPERACION"].ToString()),
                                            new XAttribute("tipoGaranteCodeudor", dtN1.Tables[0].Rows[i]["TIPO_GARANTE"].ToString()),
                                            new XAttribute("tipoIdentGaranteCodeudor", dtN1.Tables[0].Rows[i]["TIPO_IDENTIFICACION_GARANTE"].ToString()),
                                            new XAttribute("identGaranteCodeudor", dtN1.Tables[0].Rows[i]["IDENTIFICACION_GARANTE"].ToString()),
                                            new XAttribute("causaElimGaranteCodeudor", dtN1.Tables[0].Rows[i]["CAUSA_ELIMINACION"].ToString()),
                                            new XAttribute("fechElimGaranteCodeudor", dtN1.Tables[0].Rows[i]["FECHA_ELIMINACION"].ToString()),
                                            new XAttribute("numeroGarantia", dtN1.Tables[0].Rows[i]["NUMERO_GARANTIA"].ToString()),
                                            new XAttribute("tipoGarantia", dtN1.Tables[0].Rows[i]["TIPO_GARANTIA"].ToString()),
                                            new XAttribute("ubicacionGarantiaProvincia", dtN1.Tables[0].Rows[i]["PROVINCIA"].ToString()),
                                            new XAttribute("ubicacionGarantiaCanton", dtN1.Tables[0].Rows[i]["CANTON"].ToString()),
                                            new XAttribute("ubicacionGarantiaParroquia", dtN1.Tables[0].Rows[i]["PARROQUIA"].ToString()),
                                            new XAttribute("valorAvaluo", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_AVALUO_TITULO"].ToString()).ToString("#####0.00")),
                                            new XAttribute("valorAvaluoComercial", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_AVALUO_COMERCIAL"].ToString()).ToString("#####0.00")),
                                            new XAttribute("valorAvaluoCatastral", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_AVALUO_CATASTRAL"].ToString()).ToString("#####0.00")),
                                            new XAttribute("fechaAvaluo", dtN1.Tables[0].Rows[i]["FECHA_AVALUO"].ToString()),
                                            new XAttribute("numeroRegistroGarantia", dtN1.Tables[0].Rows[i]["NUM_REG_GARANTIA"].ToString()),
                                            new XAttribute("fechaContabGarantia", dtN1.Tables[0].Rows[i]["FEC_CONTAB_GARANTIA"].ToString()),
                                            new XAttribute("porcentajeCubreGarantia", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["PORC_CUBRE_GARANTIA"].ToString()).ToString("#####0.00")),
                                            new XAttribute("estadoRegistro", dtN1.Tables[0].Rows[i]["ESTADO_REGISTRO"].ToString()));

                        /*////////////////////////////////////////////////////////////////////////////*/
                        /*//////////////PERMITE ELIMINAR TODOS LOS DATOS QUE ESTEN EN BLANCO/////////*/

                        IEnumerable<XAttribute> lista = from elimina in elemento.Attributes()
                                                        where (string)elimina == ""
                                                        select elimina;
                        lista.Remove();


                        XAttribute dato0 = elemento.Attribute("numeroGarantia");
                        XAttribute dato1 = elemento.Attribute("valorAvaluo");
                        XAttribute dato2 = elemento.Attribute("valorAvaluoComercial");
                        XAttribute dato3 = elemento.Attribute("valorAvaluoCatastral");
                        XAttribute dato4 = elemento.Attribute("numeroRegistroGarantia");
                        XAttribute dato5 = elemento.Attribute("porcentajeCubreGarantia");



                        if (dtN1.Tables[0].Rows[i]["NUMERO_GARANTIA"].ToString() == "9999999999")
                        {
                            dato0.Remove();
                        }

                        if (dtN1.Tables[0].Rows[i]["VALOR_AVALUO_TITULO"].ToString() == "9999999999")
                        {
                            dato1.Remove();
                        }

                        if (dtN1.Tables[0].Rows[i]["VALOR_AVALUO_COMERCIAL"].ToString() == "9999999999")
                        {
                            dato2.Remove();
                        }

                        if (dtN1.Tables[0].Rows[i]["VALOR_AVALUO_CATASTRAL"].ToString() == "9999999999")
                        {
                            dato3.Remove();
                        }


                        if (dtN1.Tables[0].Rows[i]["NUM_REG_GARANTIA"].ToString() == "9999999999")
                        {
                            dato4.Remove();
                        }

                        if (dtN1.Tables[0].Rows[i]["PORC_CUBRE_GARANTIA"].ToString() == "9999999999")
                        {
                            dato5.Remove();
                        }
                        /*/////////////////////////////////////////////////////////////////////////////*/

                        cabecera.Add(elemento);
                    }
                }
            }
            cabecera.WriteTo(writerxml);
            writerxml.Close();

            if (lblar1.Text.Length != 0 || lblr2.Text.Length != 0 || lblr3.Text.Length != 0 || lblr4.Text.Length != 0)
            {
                OKMessageBox1.ShowMessage("VERIFICAR LA SIGUIENTE INFORMACION <br> <br>" +
                    "<table border=" + "1px" + ">" +
                    "<tr>" +
                        "<td>" +
                            "VALOR_AVALUO_TITULO <br> NUMERO_OPERACION" +
                        "</td>" +
                        "<td>" +
                            "VALOR_AVALUO_COMERCIAL <br> NUMERO_OPERACION" +
                        "</td>" +
                        "<td>" +
                            "VALOR_AVALUO_CATASTRAL <br> NUMERO_OPERACION" +
                        "</td>" +
                        "<td>" +
                            "PORC_CUBRE_GARANTIA <br> NUMERO_OPERACION" +
                        "</td>" +
                    "</tr>" +

                    "<tr>" +
                        "<td>" +
                            lblar1.Text +
                        "</td>" +
                        "<td>" +
                            lblr2.Text +
                        "</td>" +
                        "<td>" +
                            lblr3.Text +
                        "</td>" +
                        "<td>" +
                            lblr4.Text +
                        "</td>" +
                    "</tr>" +
                    "</table>");
                return;
            }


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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO XML C03", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO XML C03");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void C04XML()
    {
        try
        {
            string aux = "";
            /*****************************************************************************/
            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);

            try
            {
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteSepsC04("1", txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR EXTRUCTURA C04", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR EXTRUCTURA C04");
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

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR EXTRUCTURA C04", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR EXTRUCTURA C04");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                    //return;
                }
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXTRUCTURA C04", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR EXTRUCTURA C04");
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
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT TIPO_IDENTIFICACION,IDENTIFICACION,NUMERO_OPERACION,CODIGO_BIEN,CODIGO_TIPO_BIEN,EMISOR,nvl(to_char(FECHA_EMISION,'DD/MM/YYYY'),null)FECHA_EMISION,nvl(to_char(FECHA_VENCIMIENTO,'DD/MM/YYYY'),null)FECHA_VENCIMIENTO,VALOR_NOMINAL,nvl(to_char(FECHA_CONTABILIZACION,'DD/MM/YYYY'),null)FECHA_CONTABILIZACION,VALORLIBROS_FECHA_REGISTRO,VALOR_ULTIMO_AVALUO,CODIGO_PROVINCIA,CODIGO_CANTON,VALOR_PROVISION,nvl(to_char(FECHA_REALIZACION_BIEN,'DD/MM/YYYY'),null)FECHA_REALIZACION_BIEN, VALOR_REALIZACION_BIEN,ESTADO_REGISTRO from temp_c04", out sError));
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS C04", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS C04");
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
                    aux = "1";
                    OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo XML...", "CARGAR DATOS C04");
                    //return;
                }
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS C04", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS C04");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RUC INSTITUCIÓN XML C04", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RUC INSTITUCIÓN XML C04");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RUC INSTITUCIÓN XML C04", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RUC INSTITUCIÓN XML C04");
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

            rutaPrin = @"C:\ReporteSEPS(CREDITOS)";
            Directory.CreateDirectory(rutaPrin);

            ruta = @"" + rutaPrin + "\\C04_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text;
            Directory.CreateDirectory(ruta);

            rutazip = ruta + "\\" + "C04_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml";
            md5 = @"" + ruta + "\\" + "C04_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + "-hash" + ".txt"; ;//Nombre de archivo txt en cual se escribe el codigo hash del archivo XML

            /******INICIO DEL ARCHIVO XML**************/
            FileStream myFileStream = new FileStream(ruta + "\\" + "C04_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml", FileMode.Create);
            XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

            writerxml.WriteStartDocument();

            /**************ENCABEZADO ARCHIVO XML*********************/
            XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
            XElement cabecera = new XElement("bien",
                                new XAttribute("estructura", "C04"),
                                new XAttribute("rucEntidad", RUC),
                                new XAttribute("fechaCorte", lblDia.Text + "/" + lblMes.Text + "/" + lblAnio.Text),
                                new XAttribute("numRegistro", dtN1.Tables[0].Rows.Count + 1),//Num. Registros Includo la cabecera
                                new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                                new XAttribute(n1 + "schemaLocation", "http://www.seps.gob.ec/bienes bienes/bienes.xsd"),
                                new XAttribute(XNamespace.None + "xmlns", "http://www.seps.gob.ec/bienes"));
            /**************FIN ENCABEZADO ARCHIVO XML*********************/

            /**************CUERPO ARCHIVO XML*********************/
            if (aux != "1")
            {
                for (int i = 0; i < dtN1.Tables[0].Rows.Count; i++)
                {
                  
                        XElement elemento = new XElement("elemento",
                                       new XAttribute("tipoIdentificacionSujeto", dtN1.Tables[0].Rows[i]["TIPO_IDENTIFICACION"].ToString()),
                                       new XAttribute("identificacionSujeto", dtN1.Tables[0].Rows[i]["IDENTIFICACION"].ToString()),
                                       new XAttribute("numeroOperacion", dtN1.Tables[0].Rows[i]["NUMERO_OPERACION"].ToString()),
                                       new XAttribute("codigoBien", dtN1.Tables[0].Rows[i]["CODIGO_BIEN"].ToString()),
                                       new XAttribute("tipoBien", dtN1.Tables[0].Rows[i]["CODIGO_TIPO_BIEN"].ToString()),
                                       new XAttribute("nombreEmisor", dtN1.Tables[0].Rows[i]["EMISOR"].ToString()),
                                       new XAttribute("fechaEmision", dtN1.Tables[0].Rows[i]["FECHA_EMISION"].ToString()),
                                       new XAttribute("fechaVencimiento", dtN1.Tables[0].Rows[i]["FECHA_VENCIMIENTO"].ToString()),
                                       new XAttribute("valorNominal", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_NOMINAL"].ToString()).ToString("#####0.00")),
                                       new XAttribute("fechaContabilizacion", dtN1.Tables[0].Rows[i]["FECHA_CONTABILIZACION"].ToString()),
                                       new XAttribute("valorEnLibros", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALORLIBROS_FECHA_REGISTRO"].ToString()).ToString("#####0.00")),
                                       new XAttribute("valorUltimoAvaluo", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_ULTIMO_AVALUO"].ToString()).ToString("#####0.00")),
                                       new XAttribute("valorProvisionConst", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_PROVISION"].ToString()).ToString("#####0.00")),
                                       new XAttribute("fechaRealizacion", dtN1.Tables[0].Rows[i]["FECHA_REALIZACION_BIEN"].ToString()),
                                       new XAttribute("valorRealizacion", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_REALIZACION_BIEN"].ToString()).ToString("#####0.00")),
                                       new XAttribute("estadoRegistro", dtN1.Tables[0].Rows[i]["ESTADO_REGISTRO"].ToString()));
                   
                  

                    XAttribute dato0 = elemento.Attribute("valorNominal");
                    XAttribute dato1 = elemento.Attribute("valorRealizacion");


                    IEnumerable<XAttribute> lista = from elimina in elemento.Attributes()
                                                    where (string)elimina == ""
                                                    select elimina;
                    lista.Remove();

                    if ((dtN1.Tables[0].Rows[i]["codigo_tipo_bien"].ToString() == "110") || (dtN1.Tables[0].Rows[i]["codigo_tipo_bien"].ToString() == "120") || (dtN1.Tables[0].Rows[i]["codigo_tipo_bien"].ToString() == "240") || (dtN1.Tables[0].Rows[i]["codigo_tipo_bien"].ToString() == "230") || (dtN1.Tables[0].Rows[i]["codigo_tipo_bien"].ToString() == "250"))
                    {                        
                            dato0.Remove();                        
                    }

                    if (dtN1.Tables[0].Rows[i]["VALOR_REALIZACION_BIEN"].ToString() == "9999999999")
                    {
                        dato1.Remove();
                    }



                    cabecera.Add(elemento);
                }
            }
            /**************FIN CUERPO ARCHIVO XML*********************/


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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO XML C04", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO XML C04");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void C05XML()
    {
        try
        {
          
            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);
            try
            {
                /**********AQUI VA EL PAQUETE PARA GENERAR LOS DATOS PARA LA ESTRUCTURA******************/

                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteSepsC05("1",txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);
            if (PvError.Length != 0)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR EXTRUCTURA C05", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR EXTRUCTURA C05");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR EXTRUCTURA C05", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR EXTRUCTURA C05");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXTRUCTURA C05", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR EXTRUCTURA C05");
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
            dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select c5.tipoidentificacionsujeto, c5.identificacionsujeto,c5.numerotarjeta, c5.marcatarjeta, "+
                                                                                       "c5.clasetarjeta, nvl(to_char(c5.fechaemision,'DD/MM/YYYY'),null)fechaemision, nvl(to_char(c5.fechavencimiento,'DD/MM/YYYY'),null)fechavencimiento, c5.numtarjetasadicionales," +
                                                                                       "c5.oficinaconcesion, c5.tipocredito, c5.estadoregistro, c5.totalingresossujeto, c5.totalegresossujeto, aplicaResolucion,aplicaPeriodoGracia,numPeriodoGracia,valCondonacionInteresNormal,valCondonacionInteresMora,valCondonacionGastoLegal,valCondonacionDemandaJudicial from temp_c05 c5", out sError));
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS C05", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS C05");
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
                OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo XML...", "CARGAR DATOS C05");
                //return;
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS C05", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS C05");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
        /***************************************/


        /**********AQUI VA EL SELEC PARA EXTRAER LOS DATOS PARA EL ARCHIVO XML******************/


        /***************************************/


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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RUC INSTITUCIÓN XML C05", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RUC INSTITUCIÓN XML C05");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RUC INSTITUCIÓN XML C05", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RUC INSTITUCIÓN XML C05");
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

            rutaPrin = @"C:\ReporteSEPS(CREDITOS)";
            Directory.CreateDirectory(rutaPrin);

            ruta = @"" + rutaPrin + "\\C05_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text;
            Directory.CreateDirectory(ruta);

            rutazip = ruta + "\\" + "C05_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml";
            md5 = @"" + ruta + "\\" + "C05_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + "-hash" + ".txt"; ;//Nombre de archivo txt en cual se escribe el codigo hash del archivo XML

            /******INICIO DEL ARCHIVO XML**************/
            FileStream myFileStream = new FileStream(ruta + "\\" + "C05_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml", FileMode.Create);
            XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

            writerxml.WriteStartDocument();

            /**************ENCABEZADO ARCHIVO XML*********************/
            XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
            XElement cabecera = new XElement("aperturastarjetas",
                                new XAttribute("estructura", "C05"),
                                new XAttribute("rucEntidad", RUC),
                                new XAttribute("fechaCorte", lblDia.Text + "/" + lblMes.Text + "/" + lblAnio.Text),
                                new XAttribute("numRegistro", dtN1.Tables[0].Rows.Count + 1),//Num. Registros Incluido la Cabecera
                                //new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                                //new XAttribute(n1 + "schemaLocation", "http://www.seps.gob.ec/aperturastarjetas aperturastarjetas/aperturastarjetas.xsd"),
                                new XAttribute(XNamespace.None + "xmlns", "http://www.seps.gob.ec/aperturastarjetas"));
            /**************FIN ENCABEZADO ARCHIVO XML*********************/


            /**************CUERPO ARCHIVO XML*********************/
            XElement elemento = null;
            if (dtN1.Tables[0].Rows.Count != 0)
        {
            for (int i = 0; i < dtN1.Tables[0].Rows.Count; i++)
            {
                    if (dtN1.Tables[0].Rows[i]["aplicaResolucion"].ToString() == "I")
                    {
                        elemento = new XElement("elemento",
                                    new XAttribute("tipoIdentificacionSujeto", dtN1.Tables[0].Rows[i]["tipoidentificacionsujeto"].ToString()),
                                    new XAttribute("identificacionSujeto", dtN1.Tables[0].Rows[i]["identificacionsujeto"].ToString()),
                                    new XAttribute("numeroTarjeta", dtN1.Tables[0].Rows[i]["numerotarjeta"].ToString()),
                                    new XAttribute("marcaTarjeta", dtN1.Tables[0].Rows[i]["marcatarjeta"].ToString()),
                                    new XAttribute("claseTarjeta", dtN1.Tables[0].Rows[i]["clasetarjeta"].ToString()),
                                    new XAttribute("fechaEmision", dtN1.Tables[0].Rows[i]["fechaemision"].ToString()),
                                    new XAttribute("fechaVencimiento", dtN1.Tables[0].Rows[i]["fechavencimiento"].ToString()),
                                    new XAttribute("numTarjetasAdicionales", dtN1.Tables[0].Rows[i]["numtarjetasadicionales"].ToString()),
                                    new XAttribute("oficinaConcesion", dtN1.Tables[0].Rows[i]["oficinaconcesion"].ToString()),
                                    new XAttribute("tipoCredito", dtN1.Tables[0].Rows[i]["tipocredito"].ToString()),
                                    new XAttribute("estadoRegistro", dtN1.Tables[0].Rows[i]["estadoregistro"].ToString()),
                                    new XAttribute("totalIngresosSujeto", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["totalingresossujeto"].ToString()).ToString("#####0.00")),
                                    new XAttribute("totalEgresosSujeto", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["totalegresossujeto"].ToString()).ToString("#####0.00")),
                                    new XAttribute("aplicaResolucion", dtN1.Tables[0].Rows[i]["aplicaResolucion"].ToString()),

                                    new XAttribute("aplicaPeriodoGracia", dtN1.Tables[0].Rows[i]["aplicaPeriodoGracia"].ToString()),
                                    new XAttribute("numPeriodoGracia", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["numPeriodoGracia"].ToString()).ToString("#####0")),
                                    new XAttribute("valCondonacionInteresNormal", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["valCondonacionInteresNormal"].ToString()).ToString("#####0.00")),
                                    new XAttribute("valCondonacionInteresMora", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["valCondonacionInteresMora"].ToString()).ToString("#####0.00")),
                                    new XAttribute("valCondonacionGastoLegal", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["valCondonacionGastoLegal"].ToString()).ToString("#####0.00")),
                                    new XAttribute("valCondonacionDemandaJudicial", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["valCondonacionDemandaJudicial"].ToString()).ToString("#####0.00")));
                    }

                    if (dtN1.Tables[0].Rows[i]["aplicaResolucion"].ToString() == "O")

                    {

                        elemento = new XElement("elemento",
                                    new XAttribute("tipoIdentificacionSujeto", dtN1.Tables[0].Rows[i]["tipoidentificacionsujeto"].ToString()),
                                    new XAttribute("identificacionSujeto", dtN1.Tables[0].Rows[i]["identificacionsujeto"].ToString()),
                                    new XAttribute("numeroTarjeta", dtN1.Tables[0].Rows[i]["numerotarjeta"].ToString()),
                                    new XAttribute("marcaTarjeta", dtN1.Tables[0].Rows[i]["marcatarjeta"].ToString()),
                                    new XAttribute("claseTarjeta", dtN1.Tables[0].Rows[i]["clasetarjeta"].ToString()),
                                    new XAttribute("fechaEmision", dtN1.Tables[0].Rows[i]["fechaemision"].ToString()),
                                    new XAttribute("fechaVencimiento", dtN1.Tables[0].Rows[i]["fechavencimiento"].ToString()),
                                    new XAttribute("numTarjetasAdicionales", dtN1.Tables[0].Rows[i]["numtarjetasadicionales"].ToString()),
                                    new XAttribute("oficinaConcesion", dtN1.Tables[0].Rows[i]["oficinaconcesion"].ToString()),
                                    new XAttribute("tipoCredito", dtN1.Tables[0].Rows[i]["tipocredito"].ToString()),
                                    new XAttribute("estadoRegistro", dtN1.Tables[0].Rows[i]["estadoregistro"].ToString()),
                                    new XAttribute("totalIngresosSujeto", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["totalingresossujeto"].ToString()).ToString("#####0.00")),
                                    new XAttribute("totalEgresosSujeto", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["totalegresossujeto"].ToString()).ToString("#####0.00")),
                                    new XAttribute("aplicaResolucion", dtN1.Tables[0].Rows[i]["aplicaResolucion"].ToString()));

                    }

                    if (dtN1.Tables[0].Rows[i]["aplicaResolucion"].ToString().Length == 0)

                    {

                        elemento = new XElement("elemento",
                                    new XAttribute("tipoIdentificacionSujeto", dtN1.Tables[0].Rows[i]["tipoidentificacionsujeto"].ToString()),
                                    new XAttribute("identificacionSujeto", dtN1.Tables[0].Rows[i]["identificacionsujeto"].ToString()),
                                    new XAttribute("numeroTarjeta", dtN1.Tables[0].Rows[i]["numerotarjeta"].ToString()),
                                    new XAttribute("marcaTarjeta", dtN1.Tables[0].Rows[i]["marcatarjeta"].ToString()),
                                    new XAttribute("claseTarjeta", dtN1.Tables[0].Rows[i]["clasetarjeta"].ToString()),
                                    new XAttribute("fechaEmision", dtN1.Tables[0].Rows[i]["fechaemision"].ToString()),
                                    new XAttribute("fechaVencimiento", dtN1.Tables[0].Rows[i]["fechavencimiento"].ToString()),
                                    new XAttribute("numTarjetasAdicionales", dtN1.Tables[0].Rows[i]["numtarjetasadicionales"].ToString()),
                                    new XAttribute("oficinaConcesion", dtN1.Tables[0].Rows[i]["oficinaconcesion"].ToString()),
                                    new XAttribute("tipoCredito", dtN1.Tables[0].Rows[i]["tipocredito"].ToString()),
                                    new XAttribute("estadoRegistro", dtN1.Tables[0].Rows[i]["estadoregistro"].ToString()),
                                    new XAttribute("totalIngresosSujeto", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["totalingresossujeto"].ToString()).ToString("#####0.00")),
                                    new XAttribute("totalEgresosSujeto", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["totalegresossujeto"].ToString()).ToString("#####0.00")));

                    }

                        IEnumerable <XAttribute> lista = from elimina in elemento.Attributes()
                                                where (string)elimina == ""
                                                select elimina;
                lista.Remove();


                cabecera.Add(elemento);
            }
        }
            /**************FIN CUERPO ARCHIVO XML*********************/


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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO XML C05", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO XML C05");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void C06XML()
    {
        try
        {
            string aux = "";
            /*****************************************************************************/
            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);

            try
            {
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteSepsC06("1", txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR EXTRUCTURA C06", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR EXTRUCTURA C06");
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

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR EXTRUCTURA C06", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR EXTRUCTURA C06");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                    //return;
                }
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXTRUCTURA C06", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR EXTRUCTURA C06");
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
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT TIPOIDENTIFICACIONSUJETO,IDENTIFICACIONSUJETO,NUMEROTARJETA,CUPOTARJETA,CAPITALCONSUMO,TASAEFECTIVAANUAL,ESTADOOPERACION,FORMAPAGO,CAPITALVENCER1_30,CAPITALVENCER31_90,CAPITALVENCER91_180,CAPITALVENCER181_360,CAPITALVENCERMAS360,COSTOOPERATIVOVENCER,VALORNODEVINTERESES1_30,VALORNODEVINTERESES31_90, VALORNODEVINTERESES91_180,VALORNODEVINTERESES181_360,VALORNODEVINTERESESMAS360,CAPITALVENCIDO1_30,CAPITALVENCIDO31_90,CAPITALVENCIDO91_180,CAPITALVENCIDO181_360,CAPITALVENCIDOMAS360,CAPITALVENCIDO181_270,CAPITALVENCIDOMAS270,SALDOTOTAL,FORMACANCELACION,INTERESVENCIDO1_30,INTERESVENCIDO31_60,INTERESVENCIDO61_90,INTERESVENCIDO91_180,INTERESVENCIDO181_270,INTERESVENCIDOMAS270,TOTALCOSTOOPERVENCIDOS,INTERESSOBREMORA,VALORDEMANDAJUDICIAL,CARTERACASTIGADA,OBJETOFIDEICOMISO,ORIGENOPERACION,TIPOOPERACION from temp_c06", out sError));
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS C04", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS C06");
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
                    aux = "1";
                    OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo XML...", "CARGAR DATOS C06");
                    //return;
                }
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS C04", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS C06");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RUC INSTITUCIÓN XML C04", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RUC INSTITUCIÓN XML C06");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RUC INSTITUCIÓN XML C04", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RUC INSTITUCIÓN XML C06");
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

            rutaPrin = @"C:\ReporteSEPS(CREDITOS)";
            Directory.CreateDirectory(rutaPrin);

            ruta = @"" + rutaPrin + "\\C06_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text;
            Directory.CreateDirectory(ruta);

            rutazip = ruta + "\\" + "C06_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml";
            md5 = @"" + ruta + "\\" + "C06_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + "-hash" + ".txt"; ;//Nombre de archivo txt en cual se escribe el codigo hash del archivo XML

            /******INICIO DEL ARCHIVO XML**************/
            FileStream myFileStream = new FileStream(ruta + "\\" + "C06_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml", FileMode.Create);
            XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

            writerxml.WriteStartDocument();

            /**************ENCABEZADO ARCHIVO XML*********************/
            XNamespace n1 = "http://www.seps.gob.ec/consumostarjetas";
            XElement cabecera = new XElement("consumostarjetas",
                                new XAttribute("estructura", "C06"),
                                new XAttribute("rucEntidad", RUC),
                                new XAttribute("fechaCorte", lblDia.Text + "/" + lblMes.Text + "/" + lblAnio.Text),
                                new XAttribute("numRegistro", dtN1.Tables[0].Rows.Count + 1),//,//Num. Registros Includo la cabecera
                                                                                            //new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                                                                                            //new XAttribute(n1 + "schemaLocation", ""http://www.seps.gob.ec/consumostarjetas" bienes/bienes.xsd"),
                                new XAttribute(XNamespace.None + "xmlns", "http://www.seps.gob.ec/consumostarjetas")

                );
            /**************FIN ENCABEZADO ARCHIVO XML*********************/

            /**************CUERPO ARCHIVO XML*********************/
            if (aux != "1")
            {
                for (int i = 0; i < dtN1.Tables[0].Rows.Count; i++)
                {
                    // Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_NOMINAL"].ToString()).ToString("#####0.00"))
                    XElement elemento = new XElement("elemento",
                                       new XAttribute("tipoIdentificacionSujeto", dtN1.Tables[0].Rows[i]["TIPOIDENTIFICACIONSUJETO"].ToString()),
                                       new XAttribute("identificacionSujeto", dtN1.Tables[0].Rows[i]["IDENTIFICACIONSUJETO"].ToString()),
                                       new XAttribute("numeroTarjeta", dtN1.Tables[0].Rows[i]["NUMEROTARJETA"].ToString()),
                                       new XAttribute("cupoTarjeta", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["CUPOTARJETA"].ToString()).ToString("#####0.00")),
                                       new XAttribute("capitalConsumo", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["CAPITALCONSUMO"].ToString()).ToString("#####0.00")),
                                       new XAttribute("tasaEfectivaAnual", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["TASAEFECTIVAANUAL"].ToString()).ToString("#####0.00")),
                                       new XAttribute("estadoOperacion", dtN1.Tables[0].Rows[i]["ESTADOOPERACION"].ToString()),
                                       new XAttribute("formaPago", dtN1.Tables[0].Rows[i]["FORMAPAGO"].ToString()),
                                       new XAttribute("capitalVencer1_30", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["CAPITALVENCER1_30"].ToString()).ToString("#####0.00")),
                                       new XAttribute("capitalVencer31_90", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["CAPITALVENCER31_90"].ToString()).ToString("#####0.00")),
                                       new XAttribute("capitalVencer91_180", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["CAPITALVENCER91_180"].ToString()).ToString("#####0.00")),
                                       new XAttribute("capitalVencer181_360", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["CAPITALVENCER181_360"].ToString()).ToString("#####0.00")),
                                       new XAttribute("capitalVencerMas360", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["CAPITALVENCERMAS360"].ToString()).ToString("#####0.00")),
                                       new XAttribute("costoOperativoVencer", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["COSTOOPERATIVOVENCER"].ToString()).ToString("#####0.00")),
                                       new XAttribute("valorNoDevIntereses1_30", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALORNODEVINTERESES1_30"].ToString()).ToString("#####0.00")),
                                       new XAttribute("valorNoDevIntereses31_90", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALORNODEVINTERESES31_90"].ToString()).ToString("#####0.00")),
                                       new XAttribute("valorNoDevIntereses91_180", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALORNODEVINTERESES91_180"].ToString()).ToString("#####0.00")),
                                       new XAttribute("valorNoDevIntereses181_360", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALORNODEVINTERESES181_360"].ToString()).ToString("#####0.00")),
                                       new XAttribute("valorNoDevInteresesMas360", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALORNODEVINTERESESMAS360"].ToString()).ToString("#####0.00")),
                                       new XAttribute("capitalVencido1_30", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["CAPITALVENCIDO1_30"].ToString()).ToString("#####0.00")),
                                       new XAttribute("capitalVencido31_90", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["CAPITALVENCIDO31_90"].ToString()).ToString("#####0.00")),
                                       new XAttribute("capitalVencido91_180", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["CAPITALVENCIDO91_180"].ToString()).ToString("#####0.00")),
                                       new XAttribute("capitalVencido181_360", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["CAPITALVENCIDO181_360"].ToString()).ToString("#####0.00")),
                                       new XAttribute("capitalVencidoMas360", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["CAPITALVENCIDOMAS360"].ToString()).ToString("#####0.00")),
                                       new XAttribute("capitalVencido181_270", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["CAPITALVENCIDO181_270"].ToString()).ToString("#####00.00")),
                                       new XAttribute("capitalVencidoMas270", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["CAPITALVENCIDOMAS270"].ToString()).ToString("#####0.00")),
                                       new XAttribute("saldoTotal", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["SALDOTOTAL"].ToString()).ToString("#####0.00")),
                                       new XAttribute("formaCancelacion", dtN1.Tables[0].Rows[i]["FORMACANCELACION"].ToString()),
                                       new XAttribute("interesVencido1_30", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["INTERESVENCIDO1_30"].ToString()).ToString("#####0.00")),
                                       new XAttribute("interesVencido31_60", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["INTERESVENCIDO31_60"].ToString()).ToString("#####0.00")),
                                       new XAttribute("interesVencido61_90", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["INTERESVENCIDO61_90"].ToString()).ToString("#####0.00")),
                                       new XAttribute("interesVencido91_180", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["INTERESVENCIDO91_180"].ToString()).ToString("#####0.00")),
                                       new XAttribute("interesVencido181_270", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["INTERESVENCIDO181_270"].ToString()).ToString("#####0.00")),
                                       new XAttribute("interesVencidoMas270", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["INTERESVENCIDOMAS270"].ToString()).ToString("#####0.00")),
                                       new XAttribute("totalCostoOperVencidos", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["TOTALCOSTOOPERVENCIDOS"].ToString()).ToString("#####0.00")),
                                       new XAttribute("interesSobreMora", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["INTERESSOBREMORA"].ToString()).ToString("#####0.00")),
                                       new XAttribute("valorDemandaJudicial", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALORDEMANDAJUDICIAL"].ToString()).ToString("#####0.00")),
                                       new XAttribute("carteraCastigada", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["CARTERACASTIGADA"].ToString()).ToString("#####0.00")),
                                       new XAttribute("objetoFideicomiso", dtN1.Tables[0].Rows[i]["OBJETOFIDEICOMISO"].ToString()),
                                       new XAttribute("origenOperacion", dtN1.Tables[0].Rows[i]["ORIGENOPERACION"].ToString()),
                                       new XAttribute("tipoOperacion", dtN1.Tables[0].Rows[i]["TIPOOPERACION"].ToString()));

                    IEnumerable<XAttribute> lista = from elimina in elemento.Attributes()
                                                    where (string)elimina == ""
                                                    select elimina;
                    lista.Remove();
                  
                    cabecera.Add(elemento);
                }
            }
            /**************FIN CUERPO ARCHIVO XML*********************/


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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO XML C06", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO XML C06");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void C07XML()
    {
        try
        {
            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);

            /**********AQUI VA EL PAQUETE PARA GENERAR LOS DATOS PARA LA ESTRUCTURA******************/
            try
            {
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteSepsC07("1",txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR EXTRUCTURA C07", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR EXTRUCTURA C07");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR EXTRUCTURA C07", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR EXTRUCTURA C07");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXTRUCTURA C07", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR EXTRUCTURA C07");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            /***************************************/


            /**********AQUI VA EL SELEC PARA EXTRAER LOS DATOS PARA EL ARCHIVO XML******************/
            DataSet dtN1 = new DataSet();
            try
            {
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select c7.tipoidentificacionsujeto, c7.identificacionsujeto, c7.numerotarjeta, c7.diasmorosidad, c7.calificacion, "+
                                                                                          "c7.calificacionhomologada, c7.provisionespecifica, c7.provisionconstituida, c7.valorminimopagar, c7.valorpagado from temp_c07 c7 ", out sError));
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS C07", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS C07");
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
                    OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo XML...", "CARGAR DATOS C07");
                    //return;
                }
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS C07", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS C07");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            /***************************************/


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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RUC INSTITUCIÓN XML C07", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RUC INSTITUCIÓN XML C07");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RUC INSTITUCIÓN XML C07", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RUC INSTITUCIÓN XML C07");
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

            rutaPrin = @"C:\ReporteSEPS(CREDITOS)";
            Directory.CreateDirectory(rutaPrin);

            ruta = @"" + rutaPrin + "\\C07_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text;
            Directory.CreateDirectory(ruta);

            rutazip = ruta + "\\" + "C07_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml";
            md5 = @"" + ruta + "\\" + "C07_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + "-hash" + ".txt"; ;//Nombre de archivo txt en cual se escribe el codigo hash del archivo XML

            /******INICIO DEL ARCHIVO XML**************/
            FileStream myFileStream = new FileStream(ruta + "\\" + "C07_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml", FileMode.Create);
            XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

            writerxml.WriteStartDocument();

            /**************ENCABEZADO ARCHIVO XML*********************/
            XNamespace n1 = "http://www.seps.gob.ec/provisionestarjetas";
            XElement cabecera = new XElement("provisionestarjetas",
                                new XAttribute("estructura", "C07"),
                                new XAttribute("rucEntidad", RUC),
                                new XAttribute("fechaCorte", lblDia.Text + "/" + lblMes.Text + "/" + lblAnio.Text),
                                new XAttribute("numRegistro", dtN1.Tables[0].Rows.Count + 1),//Num. Registros Incluido la Cabecera
                                //new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                                //new XAttribute(n1 + "schemaLocation", "http://www.seps.gob.ec/provisionestarjetas provisionestarjetas/provisionestarjetas.xsd"),
                                new XAttribute(XNamespace.None + "xmlns", "http://www.seps.gob.ec/provisionestarjetas"));

            /**************FIN ENCABEZADO ARCHIVO XML*********************/


            /**************CUERPO ARCHIVO XML*********************/
            if (dtN1.Tables[0].Rows.Count != 0)
            {
                for (int i = 0; i < dtN1.Tables[0].Rows.Count; i++)
                {
                    XElement elemento = new XElement("elemento",
                                new XAttribute("tipoIdentificacionSujeto", dtN1.Tables[0].Rows[i]["tipoidentificacionsujeto"].ToString()),
                                new XAttribute("identificacionSujeto", dtN1.Tables[0].Rows[i]["identificacionsujeto"].ToString()),
                                new XAttribute("numeroTarjeta", dtN1.Tables[0].Rows[i]["numerotarjeta"].ToString()),
                                new XAttribute("diasMorosidad", dtN1.Tables[0].Rows[i]["diasmorosidad"].ToString()),
                                new XAttribute("calificacion", dtN1.Tables[0].Rows[i]["calificacion"].ToString()),
                                new XAttribute("calificacionHomologada", dtN1.Tables[0].Rows[i]["calificacionhomologada"].ToString()),
                                new XAttribute("provisionEspecifica", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["provisionespecifica"].ToString()).ToString("#####0.00")),
                                new XAttribute("provisionConstituida", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["provisionconstituida"].ToString()).ToString("#####0.00")),
                                new XAttribute("valorMinimoPagar", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["valorminimopagar"].ToString()).ToString("#####0.00")),
                                new XAttribute("valorPagado", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["valorpagado"].ToString()).ToString("#####0.00")));



                    IEnumerable<XAttribute> lista = from elimina in elemento.Attributes()
                                                    where (string)elimina == ""
                                                    select elimina;
                    lista.Remove();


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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO XML C07", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO XML C07");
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
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteSepsC01(txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE BD : GENERAR EXTRUCTURA EXCEL C01", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE BD : GENERAR EXTRUCTURA EXCEL C01");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                    //return;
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
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM TEMP_C01", out sError));
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR DATOS EXCEL C01");
                    return;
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
            rutaPrin = @"C:\ReporteSEPS(CREDITOS)";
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO EXCEL C01", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO EXCEL C01");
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
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteSepsC02("1", txtFechaFinal.Text, out PvError, out sError);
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
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from TEMP_C02", out sError));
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
                    //return;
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
            rutaPrin = @"C:\ReporteSEPS(CREDITOS)";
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

    void GenerarExcelC03()
    {
        try
        {
            /*****************************************************************************/

            try
            {
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteSepsC03("1", txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR ESTRUCTURA EXCEL C03", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR ESTRUCTURA EXCEL C03");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR ESTRUCTURA EXCEL C03", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR ESTRUCTURA EXCEL C03");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ESTRUCTURA EXCEL C03", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ESTRUCTURA EXCEL C03");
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
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from TEMP_C03", out sError));
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR DATOS EXCEL C03", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS EXCEL C03");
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
                    OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo Excel...", "CARGAR DATOS EXCEL C03");
                    return;
                }
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS EXCEL C03", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS EXCEL C03");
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
            rutaPrin = @"C:\ReporteSEPS(CREDITOS)";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivosExcel";
            Directory.CreateDirectory(subruta);

            var wbArchivo = new XLWorkbook();
            wbArchivo.Worksheets.Add(dtN1.Tables[0]);
            archivo = subruta + "\\C03_Garantes_Codeudores_y_Garantias.xlsx";
            wbArchivo.SaveAs(subruta + "\\C03_Garantes_Codeudores_y_Garantias.xlsx");

            Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\C03_Garantes_Codeudores_y_Garantias.xlsx");

        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO EXCEL C03", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO EXCEL C03");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GenerarExcelC04()
    {
        try
        {
            /*****************************************************************************/

            try
            {
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteSepsC04("1", txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR ESTRUCTURA EXCEL C04", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR ESTRUCTURA EXCEL C04");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR ESTRUCTURA EXCEL C04", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR ESTRUCTURA EXCEL C04");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ESTRUCTURA EXCEL C04", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ESTRUCTURA EXCEL C04");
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
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from TEMP_C04", out sError));
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS EXCEL C04", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS EXCEL C04");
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
                    OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo Excel...", "CARGAR DATOS EXCEL C04");
                    return;
                }
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS EXCEL C04", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS EXCEL C04");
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
            rutaPrin = @"C:\ReporteSEPS(CREDITOS)";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivosExcel";
            Directory.CreateDirectory(subruta);
            //4 Manual Tecnológico Bienes o títulos valores adjudicados o recibidos en dación en pago C04
            var wbArchivo = new XLWorkbook();
            wbArchivo.Worksheets.Add(dtN1.Tables[0]);
            archivo = subruta + "\\C04_Bienes_títulos_valores_adjudicados_recibidos.xlsx";
            wbArchivo.SaveAs(subruta + "\\C04_Bienes_títulos_valores_adjudicados_recibidos.xlsx");

            Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\C04_Bienes_títulos_valores_adjudicados_recibidos.xlsx");

        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO EXCEL C04", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO EXCEL C04");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GenerarExcelC05()
    {
        try
        {
            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);

            try
            {
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteSepsC05("1",txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE BD : GENERAR EXTRUCTURA EXCEL C05", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE BD : GENERAR EXTRUCTURA EXCEL C05");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                    //return;
                }
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR ESTRUCTURA EXCEL C05", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR ESTRUCTURA EXCEL C05");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ESTRUCTURA EXCEL C05", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ESTRUCTURA EXCEL C05");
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
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM temp_c05", out sError));
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR DATOS EXCEL C05");
                    return;
                }
                if (dtN1.Tables[0].Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo Excel...", "CARGAR DATOS EXCEL C05");
                    return;
                }
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS EXCEL C05", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS EXCEL C05");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string rutaPrin, archivo;
            rutaPrin = @"C:\ReporteSEPS(CREDITOS)";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivosExcel";
            Directory.CreateDirectory(subruta);

            var wbCabecera = new XLWorkbook();
            wbCabecera.Worksheets.Add(dtN1.Tables[0]);
            archivo = subruta + "\\C05_Operaciones_Concedidas.xlsx";
            wbCabecera.SaveAs(subruta + "\\C05_Operaciones_Concedidas.xlsx");

            Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\C05_Operaciones_Concedidas.xlsx");

        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO EXCEL C05", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO EXCEL C05");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GenerarExcelC06()
    {
        try
        {
            /*****************************************************************************/

            try
            {
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteSepsC06("1", txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR ESTRUCTURA EXCEL C06", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR ESTRUCTURA EXCEL C06");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR ESTRUCTURA EXCEL C06", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR ESTRUCTURA EXCEL C06");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ESTRUCTURA EXCEL C06", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ESTRUCTURA EXCEL C06");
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
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from TEMP_C06", out sError));
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS EXCEL C06", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS EXCEL C06");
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
                    OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo Excel...", "CARGAR DATOS EXCEL C06");
                    return;
                }
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS EXCEL C06", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS EXCEL C06");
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
            rutaPrin = @"C:\ReporteSEPS(CREDITOS)";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivosExcel";
            Directory.CreateDirectory(subruta);
            //4 Manual Tecnológico Bienes o títulos valores adjudicados o recibidos en dación en pago C04
            var wbArchivo = new XLWorkbook();
            wbArchivo.Worksheets.Add(dtN1.Tables[0]);
            archivo = subruta + "\\C06_Operaciones_Concedidas.xlsx";
            wbArchivo.SaveAs(subruta + "\\C06_Operaciones_Concedidas.xlsx");

            Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\C06_Operaciones_Concedidas.xlsx");

        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO EXCEL C06", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO EXCEL C06");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GenerarExcelC07()
    {
        try
        {
            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);

            try
            {
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteSepsC07("1", txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE BD : GENERAR EXTRUCTURA EXCEL C07", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE BD : GENERAR EXTRUCTURA EXCEL C07");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                    //return;
                }
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR ESTRUCTURA EXCEL C07", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR ESTRUCTURA EXCEL C07");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ESTRUCTURA EXCEL C07", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ESTRUCTURA EXCEL C07");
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
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM temp_c07", out sError));
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR DATOS EXCEL C07");
                    return;
                }
                if (dtN1.Tables[0].Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo Excel...", "CARGAR DATOS EXCEL C07");
                    return;
                }
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS EXCEL C07", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS EXCEL C07");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string rutaPrin, archivo;
            rutaPrin = @"C:\ReporteSEPS(CREDITOS)";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivosExcel";
            Directory.CreateDirectory(subruta);

            var wbCabecera = new XLWorkbook();
            wbCabecera.Worksheets.Add(dtN1.Tables[0]);
            archivo = subruta + "\\C07_Operaciones_Concedidas.xlsx";
            wbCabecera.SaveAs(subruta + "\\C07_Operaciones_Concedidas.xlsx");

            Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\C07_Operaciones_Concedidas.xlsx");

        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO EXCEL C07", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO EXCEL C07");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    void CierreEstructuras()
    {
        try
        {
            string sPvError;
            if ((new clsReportes((objGeneral)Session["servidor"])).CierreEstructuraCreditos(txtFechaFinal.Text, out sPvError, out sError))
            {

                if (sPvError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Se Genero Correctamente...");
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

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        DateTime date;
        if (txtFechaFinal.Text.Length != 0)
        {
            if (DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date))
            {
                CierreEstructuras();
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
    protected void ChkC01_CheckedChanged(object sender, EventArgs e)
    {
        ChkC02.Checked = false;
        ChkC03.Checked = false;
        ChkC04.Checked = false;
        ChkC05.Checked = false;
        ChkC06.Checked = false;
        ChkC07.Checked = false;

        pnlValores.Visible = false;

    }
    protected void ChkC02_CheckedChanged(object sender, EventArgs e)
    {
        ChkC01.Checked = false;
        ChkC03.Checked = false;
        ChkC04.Checked = false;
        ChkC05.Checked = false;
        ChkC06.Checked = false;
        ChkC07.Checked = false;

        //pnlValores.Visible = true;
    }
    protected void ChkC03_CheckedChanged(object sender, EventArgs e)
    {
        ChkC01.Checked = false;
        ChkC02.Checked = false;
        ChkC04.Checked = false;
        ChkC05.Checked = false;
        ChkC06.Checked = false;
        ChkC07.Checked = false;

        pnlValores.Visible = false;
    }
    protected void ChkC04_CheckedChanged(object sender, EventArgs e)
    {
        ChkC01.Checked = false;
        ChkC02.Checked = false;
        ChkC03.Checked = false;
        ChkC05.Checked = false;
        ChkC06.Checked = false;
        ChkC07.Checked = false;

        pnlValores.Visible = false;
    }
    protected void ChkC05_CheckedChanged(object sender, EventArgs e)
    {
        ChkC01.Checked = false;
        ChkC02.Checked = false;
        ChkC03.Checked = false;
        ChkC04.Checked = false;
        ChkC06.Checked = false;
        ChkC07.Checked = false;

        pnlValores.Visible = false;
    }
    protected void ChkC06_CheckedChanged(object sender, EventArgs e)
    {
        ChkC01.Checked = false;
        ChkC02.Checked = false;
        ChkC03.Checked = false;
        ChkC04.Checked = false;
        ChkC05.Checked = false;
        ChkC07.Checked = false;

        pnlValores.Visible = false;
    }
    protected void ChkC07_CheckedChanged(object sender, EventArgs e)
    {
        ChkC01.Checked = false;
        ChkC02.Checked = false;
        ChkC03.Checked = false;
        ChkC04.Checked = false;
        ChkC05.Checked = false;
        ChkC06.Checked = false;

        pnlValores.Visible = false;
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
                    if (ChkC03.Checked == true)
                    {
                        C03XML();
                    }
                    if (ChkC04.Checked == true)
                    {
                        C04XML();
                    }

                    if (ChkC05.Checked == true)
                    {
                        C05XML();
                    }
                    if (ChkC06.Checked == true)
                    {
                        C06XML();
                    }
                    if (ChkC07.Checked == true)
                    {
                        C07XML();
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
                    if (ChkC03.Checked == true)
                    {
                        GenerarExcelC03();
                    }
                    if (ChkC04.Checked == true)
                    {
                        GenerarExcelC04();
                    }

                    if (ChkC05.Checked == true)
                    {
                        GenerarExcelC05();
                    }
                    if (ChkC06.Checked == true)
                    {
                        GenerarExcelC06();
                    }
                    if (ChkC07.Checked == true)
                    {
                        GenerarExcelC07();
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
    protected void btnGenerarHistorico_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta seguro de realizar el Cierre de Estructura?");
    }

    protected void btnprovision_Click(object sender, EventArgs e)
    {
        // IframeDG.Attributes.Add("src", "CargarProvision.aspx?fechafin=" + txtFechaFinal.Text);

        // Iframe1.Attributes.Add("src", "Inversioncalificacionpopup.aspx?codigo=hidCodL&nombre=hidNomL");
        Iframe1.Attributes.Add("scr", "CargarProvision.aspx?fechafin =" + txtFechaFinal.Text);
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('GAR')";
        ModalPopupExtender1.Show();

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
        /////////////////////////////



    }
}