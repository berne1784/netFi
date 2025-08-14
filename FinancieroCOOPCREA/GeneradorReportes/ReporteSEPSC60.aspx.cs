using System;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using System.Data;
using CapaDatosObjetos;
using CapaDatosGeneradorReportes;
using Ionic.Zip;
using System.IO;
using System.Xml;
using System.Text;
using System.Xml.Linq;
using CapaMD5;
using ClosedXML.Excel;
using CapaDeValidacion;


public partial class GeneradorReportes_ReporteSEPSC60 : System.Web.UI.Page
{
    string sPVError, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ReporteSEPSC60";

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public void DatosEstructura(string sNumeroTramite, string sFechaInicial, string sFechaFinal, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).EstructuraC60(((objUsario)Session["usuarios"]).SCodigoEmp, sFechaInicial, sFechaFinal, sNumeroTramite, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GENERAR DATOS";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GENERAR DATOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : GENERAR DATOS";
            sMensajeError = "Ha ocurrido un error al momento de generar la información..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    public void Informacion(out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        ds = null;

        try
        {
            ds = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from temp_c60_tarjetas_credito", out sError));
            if (sError.Length != 0)
            {
                sEtiqueta = "ERROR : INFORMACIÓN";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : INFORMACIÓN";
            sMensajeError = "Ha ocurrido un error al momento de obtener la información..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    public void GenerarXML(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        DataSet ds = null;

        try
        {
            string ruta, rutaPrin, rutazip, md5, sDia, sMes, sAnio;

            ZipFile zip = new ZipFile();

            rutaPrin = @"C:\ReporteSEPS(C60)";
            Directory.CreateDirectory(rutaPrin);

            string RUC;

            DatosEstructura(txtNumeroTramite.Text, txtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                return;
            }

            Informacion(out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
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
                DataSet dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM temp_codigo_institucion_seps ", out sError));
                if (sError.Length == 0)
                {
                    RUC = dt1.Tables[0].Rows[0][0].ToString();
                }
                else
                {
                    sEtiqueta = "ERROR : RUC INSTITUCIÓN";
                    sMensajeError = sError;
                    return;
                }
            }
            catch (Exception ex)
            {

                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sEtiqueta = "Exception : RUC INSTITUCIÓN";
                sMensajeError = "Ha ocurrido un error al momento de obtener el ruc de la institución..." + "<br>" +
                                "Mensaje de Error: " + ex.Message + "<br>" +
                                "Número Línea: " + linea;
                return;
            }

            sDia = txtFechaFinal.Text.Substring(0, 2);
            sMes = txtFechaFinal.Text.Substring(3, 2);
            sAnio = txtFechaFinal.Text.Substring(6);


            ruta = @"" + rutaPrin + "\\C60_" + RUC + "_" + sDia + "-" + sMes + "-" + sAnio;
            Directory.CreateDirectory(ruta);

            rutazip = ruta + "\\" + "C60_" + RUC + "_" + sDia + "-" + sMes + "-" + sAnio + ".xml";
            md5 = @"" + ruta + "\\" + "C60_" + RUC + "_" + sDia + "-" + sMes + "-" + sAnio + "-hash" + ".txt"; ;//Nombre de archivo txt en cual se escribe el codigo hash del archivo XML

            /******INICIO DEL ARCHIVO XML**************/
            FileStream myFileStream = new FileStream(ruta + "\\" + "C60_" + RUC + "_" + sDia + "-" + sMes + "-" + sAnio + ".xml", FileMode.Create);
            XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

            writerxml.WriteStartDocument();

            /**************ENCABEZADO ARCHIVO XML*********************/
            XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
            XElement cabecera = new XElement("actRepCrediticio",
                                new XAttribute(XNamespace.None + "xmlns", "http://www.seps.gob.ec/actRepCrediticios"),
                                new XAttribute("estructura", "C60"),
                                new XAttribute("rucEntidad", RUC),
                                new XAttribute("fechaCorte", sDia + "/" + sMes + "/" + sAnio),
                                new XAttribute("numRegistro", ds.Tables[0].Rows.Count + 1),
                                new XAttribute("numTramite", txtNumeroTramite.Text)
                                );
            /**************FIN ENCABEZADO ARCHIVO XML*********************/


            /**************CUERPO ARCHIVO XML*********************/
            if (ds.Tables[0].Rows.Count != 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    XElement elemento = new XElement("elemento",
                                        new XAttribute("tipoRegistro", ds.Tables[0].Rows[i]["tipoRegistro"].ToString()),
                                        new XAttribute("tipoIdentificacionSujeto", ds.Tables[0].Rows[i]["tipoidentificacionsujeto"].ToString()),
                                        new XAttribute("identificacionSujeto", ds.Tables[0].Rows[i]["identificacionsujeto"].ToString()),
                                        new XAttribute("numeroOperacion", ds.Tables[0].Rows[i]["numerooperacion"].ToString()),
                                        new XAttribute("accion", ds.Tables[0].Rows[i]["accion"].ToString()),
                                        new XAttribute("tipoIdentificacionTitular", ds.Tables[0].Rows[i]["tipoidentificaciontitular"].ToString()),
                                        new XAttribute("identificacionTitular", ds.Tables[0].Rows[i]["identificaciontitular"].ToString()),
                                        new XAttribute("fechaCorteInicioActualizacion", ds.Tables[0].Rows[i]["fechacorteinicioactualizacion"].ToString()),
                                        new XAttribute("fechaCorteFinActualizacion", ds.Tables[0].Rows[i]["fechacortefinactualizacion"].ToString()),
                                        new XAttribute("tipoCredito", ds.Tables[0].Rows[i]["tipocredito"].ToString()),
                                        new XAttribute("diasMorosidad", ds.Tables[0].Rows[i]["diasmorosidad"].ToString()),
                                        new XAttribute("valorPorVencer1_30", ds.Tables[0].Rows[i]["valorporvencer1_30"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["valorporvencer1_30"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorPorVencer31_90", ds.Tables[0].Rows[i]["valorporvencer31_90"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["valorporvencer31_90"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorPorVencer91_180", ds.Tables[0].Rows[i]["valorporvencer91_180"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["valorporvencer91_180"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorPorVencer181_360", ds.Tables[0].Rows[i]["valorporvencer181_360"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["valorporvencer181_360"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorPorrVencerMas_360", ds.Tables[0].Rows[i]["valorporrvencermas_360"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["valorporrvencermas_360"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorNoDevengaInt1_30", ds.Tables[0].Rows[i]["valornodevengaint1_30"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["valornodevengaint1_30"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorNoDevengaInt31_90", ds.Tables[0].Rows[i]["valornodevengaint31_90"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["valornodevengaint31_90"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorNoDevengaInt91_180", ds.Tables[0].Rows[i]["valornodevengaint91_180"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["valornodevengaint91_180"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorNoDevengaInt181_360", ds.Tables[0].Rows[i]["valornodevengaint181_360"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["valornodevengaint181_360"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorNoDevengaIntMas_360", ds.Tables[0].Rows[i]["valornodevengaintmas_360"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["valornodevengaintmas_360"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencido1_30", ds.Tables[0].Rows[i]["valorvencido1_30"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["valorvencido1_30"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencido31_90", ds.Tables[0].Rows[i]["valorvencido31_90"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["valorvencido31_90"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencido91_180", ds.Tables[0].Rows[i]["valorvencido91_180"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["valorvencido91_180"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencido181_360", ds.Tables[0].Rows[i]["valorvencido181_360"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["valorvencido181_360"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencidoMasDe360", ds.Tables[0].Rows[i]["valorvencidomasde360"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["valorvencidomasde360"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencido181_270", ds.Tables[0].Rows[i]["valorvencido181_270"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["valorvencido181_270"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencidoMas_270", ds.Tables[0].Rows[i]["valorvencidomas_270"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["valorvencidomas_270"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencido91_270", ds.Tables[0].Rows[i]["valorvencido91_270"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["valorvencido91_270"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencido271_360", ds.Tables[0].Rows[i]["valorvencido271_360"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["valorvencido271_360"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencido361_720", ds.Tables[0].Rows[i]["valorvencido361_720"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["valorvencido361_720"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorVencidoMas_720", ds.Tables[0].Rows[i]["valorvencidomas_720"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["valorvencidomas_720"].ToString()).ToString("#####0.00")),
                                        new XAttribute("saldoTotal", ds.Tables[0].Rows[i]["saldototal"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["saldototal"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorDemandaJudicial", ds.Tables[0].Rows[i]["valordemandajudicial"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["valordemandajudicial"].ToString()).ToString("#####0.00")),
                                        new XAttribute("carteraCastigada", ds.Tables[0].Rows[i]["carteracastigada"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["carteracastigada"].ToString()).ToString("#####0.00")),
                                        new XAttribute("tipoOperacion", ds.Tables[0].Rows[i]["tipooperacion"].ToString()));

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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : GENERAR ESTRUCTURA XML";
            sMensajeError = "Ha ocurrido un error al momento de generar la estructura XML..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }
    protected void btnGenerarZip_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        GenerarXML(out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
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
        string sMensajeError, sEtiqueta;
        DataSet ds = null;

        try
        {
            DatosEstructura(txtNumeroTramite.Text, txtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            Informacion(out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            if (ds.Tables[0].Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No existen registros...");
                return;
            }

            string rutaPrin, archivo;
            rutaPrin = @"C:\ReporteSEPS(C60)";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivosExcel";
            Directory.CreateDirectory(subruta);

            var wbArchivo = new XLWorkbook();
            wbArchivo.Worksheets.Add(ds.Tables[0]);
            archivo = subruta + "\\C60_REPORTE_CREDITICIO.xlsx";
            wbArchivo.SaveAs(subruta + "\\C60_REPORTE_CREDITICIO.xlsx");

            Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\C60_REPORTE_CREDITICIO.xlsx");
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXCEL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR EXCEL");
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