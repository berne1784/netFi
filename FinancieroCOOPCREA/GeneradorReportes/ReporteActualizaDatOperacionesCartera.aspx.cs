using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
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

public partial class GeneradorReportes_ReporteActualizaDatOperacionesCartera : System.Web.UI.Page
{
    string sPVError, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ReporteActualizaDatOperacionesCartera";

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public void DatosEstructura(string sNumeroTramite, string sFechaInicial, string sFechaFinal, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).EstructuraC01A(((objUsario)Session["usuarios"]).SCodigoEmp, sFechaInicial, sFechaFinal, sNumeroTramite, out sPVError, out sError);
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
             ds = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from temp_c01_a", out sError));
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

            rutaPrin = @"C:\ReporteSEPS(C01A)";
            Directory.CreateDirectory(rutaPrin);

            string RUC;

            DatosEstructura(txtNumeroTramite.Text,txtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError, out sEtiqueta);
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


            ruta = @"" + rutaPrin + "\\C01A_" + RUC + "_" + sDia + "-" + sMes + "-" + sAnio;
            Directory.CreateDirectory(ruta);

            rutazip = ruta + "\\" + "C01A_" + RUC + "_" + sDia + "-" + sMes + "-" + sAnio + ".xml";
            md5 = @"" + ruta + "\\" + "C01A_" + RUC + "_" + sDia + "-" + sMes + "-" + sAnio + "-hash" + ".txt"; ;//Nombre de archivo txt en cual se escribe el codigo hash del archivo XML

            /******INICIO DEL ARCHIVO XML**************/
            FileStream myFileStream = new FileStream(ruta + "\\" + "C01A_" + RUC + "_" + sDia + "-" + sMes + "-" + sAnio + ".xml", FileMode.Create);
            XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

            writerxml.WriteStartDocument();


            /**************ENCABEZADO ARCHIVO XML*********************/
            //XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
            //XElement cabecera = new XElement("actualizarOperacion",
            //                    new XAttribute("estructura", "C01A"),
            //                    new XAttribute("rucEntidad", RUC),
            //                    new XAttribute("fechaCorte", sDia + "/" + sMes + "/" + sAnio),
            //                    new XAttribute("numRegistro", ds.Tables[0].Rows.Count + 1),
            //                    new XAttribute("numTramite", txtNumeroTramite.Text),
            //                    new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
            //                    new XAttribute(n1 + "schemaLocation", "http://www.seps.gob.ec/actualizarOperaciones"),
            //                    new XAttribute(XNamespace.None + "xmlns", "http://www.seps.gob.ec/actualizarOperaciones"));
            /**************FIN ENCABEZADO ARCHIVO XML*********************/


            /**************ENCABEZADO ARCHIVO XML*********************/
            XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
            XElement cabecera = new XElement("actualizarOperacion",
                                new XAttribute(XNamespace.None + "xmlns", "http://www.seps.gob.ec/actualizarOperaciones"),
                                new XAttribute("estructura", "C01A"),
                                new XAttribute("rucEntidad", RUC),
                                new XAttribute("fechaCorte", sDia + "/" + sMes + "/" + sAnio),
                                new XAttribute("numRegistro", ds.Tables[0].Rows.Count + 1),
                                new XAttribute("numTramite", txtNumeroTramite.Text)

                                //new XAttribute(n1 + "schemaLocation", "http://www.seps.gob.ec/actualizarOperaciones"),
                                //new XAttribute(XNamespace.None + "xmlns", "http://www.seps.gob.ec/actualizarOperaciones")
                                );
            /**************FIN ENCABEZADO ARCHIVO XML*********************/


            /**************CUERPO ARCHIVO XML*********************/
            if (ds.Tables[0].Rows.Count != 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    XElement elemento = new XElement("elemento",
                                        new XAttribute("tipoRegistro", ds.Tables[0].Rows[i]["TIPO_REGISTRO"].ToString()),
                                        new XAttribute("tipoIdentificacionSujeto", ds.Tables[0].Rows[i]["TIPO_IDENTIFICACION"].ToString()),
                                        new XAttribute("identificacionSujeto", ds.Tables[0].Rows[i]["IDENTIFICACION"].ToString()),
                                        new XAttribute("numeroOperacion", ds.Tables[0].Rows[i]["NUMERO_OPERACION"].ToString()),
                                        new XAttribute("valorOperacion", ds.Tables[0].Rows[i]["valorOperacion"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["valorOperacion"].ToString()).ToString("#####0.00")),
                                        //new XAttribute("valorOperacion", Convert.ToDecimal(ds.Tables[0].Rows[i]"valorOperacion"].ToString()).ToString("#####0.00")),

                                        new XAttribute("tasaInteresNominal", ds.Tables[0].Rows[i]["tasaInteresNominal"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["tasaInteresNominal"].ToString()).ToString("#####0.00")),
                                        new XAttribute("tasaEfectivaAnual", ds.Tables[0].Rows[i]["tasaEfectivaAnual"].ToString().Length == 0 ? "" : Convert.ToDecimal(ds.Tables[0].Rows[i]["tasaEfectivaAnual"].ToString()).ToString("#####0.00")),
                                        new XAttribute("fechaConcesion", ds.Tables[0].Rows[i]["fechaConcesion"].ToString().Length == 0 ? "" : Convert.ToDateTime(ds.Tables[0].Rows[i]["fechaConcesion"].ToString()).ToString("dd/MM/yyyy")),
                                        new XAttribute("fechaVencimiento", ds.Tables[0].Rows[i]["fechaVencimiento"].ToString().Length == 0 ? "" : Convert.ToDateTime(ds.Tables[0].Rows[i]["fechaVencimiento"].ToString()).ToString("dd/MM/yyyy")),
                                        new XAttribute("oficinaConcesion", ds.Tables[0].Rows[i]["oficinaConcesion"].ToString().Length == 0 ? "" : ds.Tables[0].Rows[i]["oficinaConcesion"].ToString()),
                                        new XAttribute("garante", ds.Tables[0].Rows[i]["GARANTES_GARANTIAS"].ToString().Length == 0 ? "" : ds.Tables[0].Rows[i]["GARANTES_GARANTIAS"].ToString()),
                                        new XAttribute("tipoCredito", ds.Tables[0].Rows[i]["TIPO_CREDITO"].ToString().Length == 0 ? "" : ds.Tables[0].Rows[i]["TIPO_CREDITO"].ToString()),
                                        new XAttribute("estadoOperacion", ds.Tables[0].Rows[i]["estadoOperacion"].ToString().Length == 0 ? "" : ds.Tables[0].Rows[i]["estadoOperacion"].ToString()),
                                        new XAttribute("estadoRegistro", ds.Tables[0].Rows[i]["estadoRegistro"].ToString().Length == 0 ? "" : ds.Tables[0].Rows[i]["estadoRegistro"].ToString()),
                                        new XAttribute("origenOperacion", ds.Tables[0].Rows[i]["origenOperacion"].ToString().Length == 0 ? "" : ds.Tables[0].Rows[i]["origenOperacion"].ToString()),
                                        new XAttribute("tipoOperacion", ds.Tables[0].Rows[i]["tipoOperacion"].ToString().Length == 0 ? "" : ds.Tables[0].Rows[i]["tipoOperacion"].ToString()),
                                        new XAttribute("causalVinculacion", ds.Tables[0].Rows[i]["CAUSALVINCULACION"].ToString().Length == 0 ? "" : ds.Tables[0].Rows[i]["CAUSALVINCULACION"].ToString()));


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
                OKMessageBox1.ShowMessage("Mo existen registros...");
                return;
            }

            string rutaPrin, archivo;
            rutaPrin = @"C:\ReporteSEPS(C01A)";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivosExcel";
            Directory.CreateDirectory(subruta);

            var wbArchivo = new XLWorkbook();
            wbArchivo.Worksheets.Add(ds.Tables[0]);
            archivo = subruta + "\\C01A_Operaciones_Cartera_Credito.xlsx";
            wbArchivo.SaveAs(subruta + "\\C01A_Operaciones_Cartera_Credito.xlsx");

            Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\C01A_Operaciones_Cartera_Credito.xlsx");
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXCEL", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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