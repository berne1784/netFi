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
/**Fecha: 09/03/2017***/


public partial class ReporteSociosVersiones : System.Web.UI.Page
{
    string sError, PvError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ReporteSocios";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
    }


    void GenerarXMLS01V1()
    {
        try
        {
            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);

            try
            {
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteEstructuraSocios(txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR EXTRUCTURA S01 V1", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR EXTRUCTURA S01 V1");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR EXTRUCTURA S01 V1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR EXTRUCTURA S01 V1");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXTRUCTURA S01 V1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR EXTRUCTURA S01 V1");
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
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select tipoidentificacion, numeroidentificacion, clasificacionsujeto, paisnacimiento, tipopersona, primernombre, segundonombre, primerapellido, segundoapellido,nvl(to_char(fechanacimiento,'DD/MM/YYYY'),null)fechanacimiento , genero, numcuentacertifaportacion, estadosocio, motivoingsal, valorcertifaportperiodoant, valorcertifaportperiodoact, nvl(to_char(fechaingresosalida,'DD/MM/YYYY'),null)fechaingresosalida, nvl(to_char(fechaaprobacionconsejo,'DD/MM/YYYY'),null)fechaaprobacionconsejo, nvl(to_char(fecharegistro,'DD/MM/YYYY'),null)fecharegistro, representanteasamblea, validar, sucursal, codigo_socio, edad from temp_s01", out sError));
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS S01 V1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS S01 V1");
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
                    OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo XML...", "CARGAR DATOS S01 V1");
                    return;
                }
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS S01 V1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS S01 V1");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RUC INSTITUCIÓN S01 V1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RUC INSTITUCIÓN S01 V1");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RUC INSTITUCIÓN S01 V1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RUC INSTITUCIÓN S01 V1");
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

            rutaPrin = @"C:\ReporteSociosClientes";
            Directory.CreateDirectory(rutaPrin);

            ruta = @"" + rutaPrin + "\\S01_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text;
            Directory.CreateDirectory(ruta);

            rutazip = ruta + "\\" + "S01_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml";
            md5 = @"" + ruta + "\\" + "S01_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + "-hash" + ".txt"; ;//Nombre de archivo txt en cual se escribe el codigo hash del archivo XML
            FileStream myFileStream = new FileStream(ruta + "\\" + "S01_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml", FileMode.Create);
            XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

            writerxml.WriteStartDocument();

            XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
            XElement cabecera = new XElement("socio",
                                new XAttribute("estructura", "S01"),
                                new XAttribute("rucEntidad", RUC),
                                new XAttribute("fechaCorte", lblDia.Text + "/" + lblMes.Text + "/" + lblAnio.Text),
                                new XAttribute("numRegistro", dtN1.Tables[0].Rows.Count + 1),
                                new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                                new XAttribute(n1 + "schemaLocation", "http://www.seps.gob.ec/socios socios/socios.xsd"),
                                new XAttribute(XNamespace.None + "xmlns", "http://www.seps.gob.ec/socios"));

            for (int i = 0; i < dtN1.Tables[0].Rows.Count; i++)
            {
                XElement elemento = new XElement("elemento",
                                       new XAttribute("tipoIdentificacion", dtN1.Tables[0].Rows[i]["TIPOIDENTIFICACION"].ToString()),
                                       new XAttribute("numeroIdentificacion", dtN1.Tables[0].Rows[i]["NUMEROIDENTIFICACION"].ToString()),
                                       new XAttribute("clasificacionSujeto", dtN1.Tables[0].Rows[i]["CLASIFICACIONSUJETO"].ToString()),
                                       new XAttribute("paisNacimiento", dtN1.Tables[0].Rows[i]["PAISNACIMIENTO"].ToString()),
                                       new XAttribute("tipoPersona", dtN1.Tables[0].Rows[i]["TIPOPERSONA"].ToString()),
                                       new XAttribute("primerNombre", dtN1.Tables[0].Rows[i]["PRIMERNOMBRE"].ToString()),
                                       new XAttribute("segundoNombre", dtN1.Tables[0].Rows[i]["SEGUNDONOMBRE"].ToString()),
                                       new XAttribute("primerApellido", dtN1.Tables[0].Rows[i]["PRIMERAPELLIDO"].ToString()),
                                       new XAttribute("segundoApellido", dtN1.Tables[0].Rows[i]["SEGUNDOAPELLIDO"].ToString()),
                                       new XAttribute("fechaNacimiento", dtN1.Tables[0].Rows[i]["FECHANACIMIENTO"].ToString()),
                                       new XAttribute("genero", dtN1.Tables[0].Rows[i]["GENERO"].ToString()),
                                       new XAttribute("numCuentaCertifAportacion", dtN1.Tables[0].Rows[i]["NUMCUENTACERTIFAPORTACION"].ToString()),
                                       new XAttribute("estadoSocio", dtN1.Tables[0].Rows[i]["ESTADOSOCIO"].ToString()),
                                       new XAttribute("motivoIngSal", dtN1.Tables[0].Rows[i]["MOTIVOINGSAL"].ToString()),
                                       new XAttribute("valorCertifAportPeriodoAnt", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALORCERTIFAPORTPERIODOANT"].ToString()).ToString("#####0.00")),
                                       new XAttribute("valorCertifAportPeriodoAct", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALORCERTIFAPORTPERIODOACT"].ToString()).ToString("#####0.00")),
                                       new XAttribute("fechaIngresoSalida", dtN1.Tables[0].Rows[i]["FECHAINGRESOSALIDA"].ToString()),
                                       new XAttribute("fechaAprobacionConsejo", dtN1.Tables[0].Rows[i]["FECHAAPROBACIONCONSEJO"]),
                                       new XAttribute("fechaRegistro", dtN1.Tables[0].Rows[i]["FECHAREGISTRO"].ToString()),
                                       new XAttribute("representanteAsamblea", dtN1.Tables[0].Rows[i]["REPRESENTANTEASAMBLEA"].ToString()));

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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO XML S01 V1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO XML S01 V1");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GenerarXMLS01V2()
    {
        try
        {
            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);

            try
            {
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteSociosV2(txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR EXTRUCTURA S01 V2", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR EXTRUCTURA S01 V2");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR EXTRUCTURA S01 V2", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR EXTRUCTURA S01 V2");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXTRUCTURA S01 V2", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR EXTRUCTURA S01 V2");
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
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select tipoidentificacion, numeroidentificacion, apellidosnombres, genero, valorcertifaportperiodo, nvl(to_char(fechaingreso,'DD/MM/YYYY'),null) fechaingreso, paisnacimiento, nvl(to_char(fechanacimiento,'DD/MM/YYYY'),null) fechanacimiento, asambleageneral,nvl(to_char(fecharepresentanteasamblea,'DD/MM/YYYY'),null) fecharepresentanteasamblea, directivo, nvl(to_char(fechadirectivo,'DD/MM/YYYY'),null) fechadirectivo  from temp_s01_v_2", out sError));

                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS S01 V2", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS S01 V2");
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
                    OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo XML...", "CARGAR DATOS S01 V2");
                    return;
                }
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS S01 V2", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS S01 V2");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RUC INSTITUCIÓN S01 V2", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RUC INSTITUCIÓN S01 V2");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RUC INSTITUCIÓN S01 V2", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RUC INSTITUCIÓN S01 V2");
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

            rutaPrin = @"C:\ReporteSociosClientes";
            Directory.CreateDirectory(rutaPrin);

            ruta = @"" + rutaPrin + "\\S01_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text;
            Directory.CreateDirectory(ruta);

            rutazip = ruta + "\\" + "S01_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml";
            md5 = @"" + ruta + "\\" + "S01_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + "-hash" + ".txt"; ;//Nombre de archivo txt en cual se escribe el codigo hash del archivo XML
            FileStream myFileStream = new FileStream(ruta + "\\" + "S01_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml", FileMode.Create);
            XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

            writerxml.WriteStartDocument();

            XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
            XElement cabecera = new XElement("socio",
                                new XAttribute("estructura", "S01"),
                                new XAttribute("rucEntidad", RUC),
                                new XAttribute("fechaCorte", lblDia.Text + "/" + lblMes.Text + "/" + lblAnio.Text),
                                new XAttribute("numRegistro", dtN1.Tables[0].Rows.Count + 1),
                                new XAttribute(XNamespace.None + "xmlns", "http://www.seps.gob.ec/socios"),
                                new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                                new XAttribute(n1 + "schemaLocation", "http://www.seps.gob.ec/socios socios/socios.xsd"));

            for (int i = 0; i < dtN1.Tables[0].Rows.Count; i++)
            {
                XElement elemento = new XElement("elemento");

                elemento.Add(new XAttribute("tipoIdentificacion", dtN1.Tables[0].Rows[i]["tipoidentificacion"].ToString()));
                elemento.Add(new XAttribute("numeroIdentificacion", dtN1.Tables[0].Rows[i]["numeroidentificacion"].ToString()));
                elemento.Add(new XAttribute("paisNacimiento", dtN1.Tables[0].Rows[i]["paisnacimiento"].ToString()));
                elemento.Add(new XAttribute("apellidosNombres", dtN1.Tables[0].Rows[i]["apellidosnombres"].ToString()));
                elemento.Add(new XAttribute("fechaNacimiento", dtN1.Tables[0].Rows[i]["fechanacimiento"].ToString()));
                elemento.Add(new XAttribute("genero", dtN1.Tables[0].Rows[i]["genero"].ToString()));
                elemento.Add(new XAttribute("valorCertifAportacion", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["valorcertifaportperiodo"].ToString()).ToString("#####0.00")));
                elemento.Add(new XAttribute("fechaIngreso", dtN1.Tables[0].Rows[i]["fechaingreso"].ToString()));
                elemento.Add(new XAttribute("asambleaGeneral", dtN1.Tables[0].Rows[i]["asambleageneral"].ToString()));

                if (dtN1.Tables[0].Rows[i]["fecharepresentanteasamblea"].ToString() != "")
                {
                    elemento.Add(new XAttribute("fechaRepresentanteAsamblea", dtN1.Tables[0].Rows[i]["fecharepresentanteasamblea"].ToString()));
                }

                elemento.Add(new XAttribute("directivo", dtN1.Tables[0].Rows[i]["directivo"].ToString()));

                if (dtN1.Tables[0].Rows[i]["directivo"].ToString() == "SI")
                {
                    elemento.Add(new XAttribute("fechaDirectivo", dtN1.Tables[0].Rows[i]["fechadirectivo"].ToString()));
                }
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO XML S01 V2", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO XML S01 V2");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GenerarExcelS01V1()
    {
        try
        {
            try
            {
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteEstructuraSocios(txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR EXTRUCTURA EXCEL S01 V1", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR EXTRUCTURA EXCEL S01 V1");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR EXTRUCTURA EXCEL S01 V1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR EXTRUCTURA EXCEL S01 V1");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXTRUCTURA EXCEL S01 V1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR EXTRUCTURA EXCEL S01 V1");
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
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from temp_s01", out sError));
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS EXCEL S01 V1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS EXCEL S01 V1");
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
                    OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo Excel...", "CARGAR DATOS EXCEL S01 V1");
                    return;
                }
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS EXCEL S01 V1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS EXCEL S01 V1");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string rutaPrin, archivo;
            rutaPrin = @"C:\ReporteSociosClientes";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivosExcel";
            Directory.CreateDirectory(subruta);

            var workbook = new XLWorkbook();
            var currentRow = 1;
            var worksheet = workbook.Worksheets.Add("SociosClientesV1");

            //var wbCabecera = new XLWorkbook();
            //wbCabecera.Worksheets.Add(dtN1.Tables[0]);

            for (var i = 0; i < dtN1.Tables[0].Columns.Count; i++)
            {
                worksheet.Cell(currentRow, i + 1).SetValue(dtN1.Tables[0].Columns[i].ColumnName);
                worksheet.Cell(currentRow, i + 1).Style
                                                    .Font.SetFontSize(12)
                                                    .Font.SetBold(true)
                                                    .Font.SetFontColor(XLColor.White)
                                                    .Fill.SetBackgroundColor(XLColor.FromArgb(1, 0, 100, 191))
                                                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center);
            }

            // Generacion de cuerpo/contenido
            for (int i = 0; i < dtN1.Tables[0].Rows.Count; i++)
            {
                currentRow++;
                for (var j = 0; j < dtN1.Tables[0].Columns.Count; j++)
                {
                    double n;
                    var isNumeric = double.TryParse(dtN1.Tables[0].Rows[i][j].ToString(), out n);
                    worksheet.Cell(currentRow, j + 1).SetValue(dtN1.Tables[0].Rows[i][j]);

                    if (isNumeric)
                    {
                        if (j == 1 || j == 11 || j == 22 || j == 23 || j == 25 || j == 27 || j == 28 || j == 29)
                        {
                            if (j == 1)
                            {
                                worksheet.Cell(currentRow, j + 1).Style.ToString();
                                worksheet.Cell(currentRow, j + 1).DataType = XLCellValues.Text;
                            }
                            else
                            {
                                worksheet.Cell(currentRow, j + 1).Style.NumberFormat.Format = "0";
                                worksheet.Cell(currentRow, j + 1).DataType = XLCellValues.Number;
                            }
                        }
                        else
                        {
                            worksheet.Cell(currentRow, j + 1).Style
                                        .NumberFormat.Format = "0.00";
                            worksheet.Cell(currentRow, j + 1).DataType = XLCellValues.Number;
                        }
                    }

                }
            }

            // Ajustamos ancho de columnas al contenido
            worksheet.Columns().AdjustToContents();

            archivo = subruta + "\\SociosClientesV1.xlsx";
            workbook.SaveAs(subruta + "\\SociosClientesV1.xlsx");
            Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\SociosClientesV1.xlsx");

        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO EXCEL S01 V1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO EXCEL S01 V1");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GenerarExcelS01V2()
    {
        try
        {
            try
            {
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteSociosV2(txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR ESTRUCTURA EXCEL S01 V2", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR ESTRUCTURA EXCEL S01 V2");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR ESTRUCTURA EXCEL S01 V2", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR ESTRUCTURA EXCEL S01 V2");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ESTRUCTURA EXCEL S01 V2", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ESTRUCTURA EXCEL S01 V2");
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
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from temp_s01_v_2", out sError));
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS EXCEL S01 V2", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS EXCEL S01 V2");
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
                    OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo Excel...", "CARGAR DATOS EXCEL S01 V2");
                    return;
                }
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS EXCEL S01 V2", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS EXCEL S01 V2");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string rutaPrin, archivo;
            rutaPrin = @"C:\ReporteSociosClientes";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivosExcel";
            Directory.CreateDirectory(subruta);

            var workbook = new XLWorkbook();
            var currentRow = 1;
            var worksheet = workbook.Worksheets.Add("SociosClientesV2");

            //var wbCabecera = new XLWorkbook();
            //wbCabecera.Worksheets.Add(dtN1.Tables[0]);

            for (var i = 0; i < dtN1.Tables[0].Columns.Count; i++)
            {
                worksheet.Cell(currentRow, i + 1).SetValue(dtN1.Tables[0].Columns[i].ColumnName);
                worksheet.Cell(currentRow, i + 1).Style
                                                    .Font.SetFontSize(12)
                                                    .Font.SetBold(true)
                                                    .Font.SetFontColor(XLColor.White)
                                                    .Fill.SetBackgroundColor(XLColor.FromArgb(1, 0, 100, 191))
                                                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center);
            }

            // Generacion de cuerpo/contenido
            for (int i = 0; i < dtN1.Tables[0].Rows.Count; i++)
            {
                currentRow++;
                for (var j = 0; j < dtN1.Tables[0].Columns.Count; j++)
                {
                    double n;
                    var isNumeric = double.TryParse(dtN1.Tables[0].Rows[i][j].ToString(), out n);
                    worksheet.Cell(currentRow, j + 1).SetValue(dtN1.Tables[0].Rows[i][j]);

                    if (isNumeric)
                    {
                        if (j == 1 || j == 6 || j == 10 || j == 11 || j == 15 || j == 16 || j == 17 || j == 18)
                        {
                            if (j == 1)
                            {
                                worksheet.Cell(currentRow, j + 1).Style.ToString();
                                worksheet.Cell(currentRow, j + 1).DataType = XLCellValues.Text;
                            }
                            else
                            {
                                worksheet.Cell(currentRow, j + 1).Style.NumberFormat.Format = "0";
                                worksheet.Cell(currentRow, j + 1).DataType = XLCellValues.Number;
                            }
                        }
                        else
                        {
                            worksheet.Cell(currentRow, j + 1).Style
                                        .NumberFormat.Format = "0.00";
                            worksheet.Cell(currentRow, j + 1).DataType = XLCellValues.Number;
                        }
                    }

                }
            }

            // Ajustamos ancho de columnas al contenido
            worksheet.Columns().AdjustToContents();


            archivo = subruta + "\\SociosClientesV2.xlsx";
            workbook.SaveAs(subruta + "\\SociosClientesV2.xlsx");

            Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\SociosClientesV2.xlsx");
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO EXCEL S01 V2", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO EXCEL S01 V2");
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
            if ((new clsReportes((objGeneral)Session["servidor"])).CierreEstructuraSocios(txtFechaFinal.Text, out sPvError, out sError))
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
                    if (ChkS01V1.Checked == true)
                    {
                        GenerarXMLS01V1();
                    }
                    if (ChkS01V2.Checked == true)
                    {
                        GenerarXMLS01V2();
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
                    if (ChkS01V1.Checked == true)
                    {
                        GenerarExcelS01V1();
                    }
                    if (ChkS01V2.Checked == true)
                    {
                        GenerarExcelS01V2();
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

    protected void ChkS01V1_CheckedChanged(object sender, EventArgs e)
    {
        ChkS01V2.Checked = false;
    }

    protected void ChkS01V2_CheckedChanged(object sender, EventArgs e)
    {
        ChkS01V1.Checked = false;
    }
    protected void btnCierreStruc_Click(object sender, EventArgs e)
    {

    }
    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/ReportesUAF.aspx");
    }
}