using CapaDatosGeneradorReportes;
using CapaDatosObjetos;
using CapaDeValidacion;
using ClosedXML.Excel;
using Ionic.Zip;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;

public partial class ReportesUAF : System.Web.UI.Page
{
    string sError, spverror, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ReportesUAF";
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    void GeneraraCabeceraXMlV1()
    {
        string ruta, rutaPrin, rutazipCab, rutazipDet;

        try
        {
            ZipFile zip = new ZipFile();

            rutaPrin = @"C:\ReportesUAF";
            Directory.CreateDirectory(rutaPrin);

            DataSet dt4 = new DataSet();
            dt4 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from temp_uif_cabecera", out sError));

            ruta = @"" + rutaPrin + "\\RESU" + lblNumIns.Text + lblAnio.Text + lblMes.Text + lblDia.Text;
            Directory.CreateDirectory(ruta);
            try
            {
                //------CABECERA--------------------
                rutazipCab = ruta + "\\" + "CABECERA" + lblNumIns.Text + lblAnio.Text + lblMes.Text + lblDia.Text + ".xml";

                FileStream FileStr = new FileStream(ruta + "\\" + "CABECERA" + lblNumIns.Text + lblAnio.Text + lblMes.Text + lblDia.Text + ".xml", FileMode.Create);
                XmlTextWriter xmlwriter = new XmlTextWriter(FileStr, Encoding.UTF8); // se crea el objeto escritor-xml

                xmlwriter.WriteStartDocument();

                XNamespace n = "http://www.w3.org/2001/XMLSchema-instance";
                XElement cabecera = new XElement("SEGURIDAD",
                                     new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                                     new XAttribute(n + "noNamespaceSchemaLocation", "Esquema Cabecera.xsd"),
                                     new XElement("CLAVE", txtClave.Text));//lblClaveEncrip.Text

                DataTable TabCab = new DataTable();
                TabCab = dt4.Tables[0];
                XElement ElementosCab = new XElement("CABECERA",
                                            new XElement("CDR", TabCab.Rows[0]["CDR"].ToString()),
                                            new XElement("PDR", TabCab.Rows[0]["PDR"].ToString()),
                                            new XElement("FRE", TabCab.Rows[0]["FRE"].ToString()),
                                            new XElement("USR", TabCab.Rows[0]["USR"].ToString()),
                                            new XElement("CLI", TabCab.Rows[0]["CLI"].ToString()),
                                            new XElement("PRO", TabCab.Rows[0]["PRO"].ToString()),
                                            new XElement("TRA", TabCab.Rows[0]["TRA"].ToString()),
                                            new XElement("TDE", TabCab.Rows[0]["TDE"].ToString()),
                                            new XElement("TCR", TabCab.Rows[0]["TCR"].ToString()),
                                            new XElement("TEF", TabCab.Rows[0]["TEF"].ToString()),
                                            new XElement("TCH", TabCab.Rows[0]["TCH"].ToString()),
                                            new XElement("TVT", TabCab.Rows[0]["TVT"].ToString()));

                cabecera.Add(ElementosCab);

                cabecera.WriteTo(xmlwriter);

                xmlwriter.Close();

                zip.AddFile(rutazipCab, "");

                zip.AddFile(lblRutaDetalle.Text, "");

                zip.Save(ruta + ".uaf");

                if (Directory.Exists(ruta))
                {
                    Directory.Delete(ruta, true);
                }
                Response.Redirect("~/printxls.aspx?archivo=" + ruta + ".uaf");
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

    }

    void GeneraraCabeceraXMlV2()
    {
        string ruta, rutaPrin, rutazipCab, rutazipDet;

        try
        {
            ZipFile zip = new ZipFile();

            rutaPrin = @"C:\ReportesUAF";
            Directory.CreateDirectory(rutaPrin);

            DataSet dt4 = new DataSet();
            dt4 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from temp_uafe_cabecera_v_2", out sError));

            ruta = @"" + rutaPrin + "\\RESU" + lblNumIns.Text + lblAnio.Text + lblMes.Text + lblDia.Text;
            Directory.CreateDirectory(ruta);
            try
            {
                //------CABECERA--------------------
                rutazipCab = ruta + "\\" + "CABECERA" + lblNumIns.Text + lblAnio.Text + lblMes.Text + lblDia.Text + ".xml";

                FileStream FileStr = new FileStream(ruta + "\\" + "CABECERA" + lblNumIns.Text + lblAnio.Text + lblMes.Text + lblDia.Text + ".xml", FileMode.Create);
                XmlTextWriter xmlwriter = new XmlTextWriter(FileStr, Encoding.UTF8); // se crea el objeto escritor-xml

                xmlwriter.WriteStartDocument();

                XNamespace n = "http://www.w3.org/2001/XMLSchema-instance";
                XElement cabecera = new XElement("SEGURIDAD",
                                     new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                                     new XAttribute(n + "noNamespaceSchemaLocation", "Esquema Cabecera.xsd"),
                                     new XElement("CLAVE", txtClave.Text));//lblClaveEncrip.Text

                DataTable TabCab = new DataTable();
                TabCab = dt4.Tables[0];
                XElement ElementosCab = new XElement("CABECERA",
                                            new XElement("CDR", TabCab.Rows[0]["CDR"].ToString()),
                                            new XElement("PDR", TabCab.Rows[0]["PDR"].ToString()),
                                            new XElement("FRE", TabCab.Rows[0]["FRE"].ToString()),
                                            new XElement("USR", TabCab.Rows[0]["USR"].ToString()),
                                            new XElement("CLI", TabCab.Rows[0]["CLI"].ToString()),
                                            new XElement("PRO", TabCab.Rows[0]["PRO"].ToString()),
                                            new XElement("TRA", TabCab.Rows[0]["TRA"].ToString()),
                                            new XElement("TRB", TabCab.Rows[0]["TRB"].ToString()),
                                            new XElement("TDE", TabCab.Rows[0]["TDE"].ToString()),
                                            new XElement("TCR", TabCab.Rows[0]["TCR"].ToString()),
                                            new XElement("TEF", TabCab.Rows[0]["TEF"].ToString()),
                                            new XElement("TCH", TabCab.Rows[0]["TCH"].ToString()),
                                            new XElement("TVT", TabCab.Rows[0]["TVT"].ToString()));

                cabecera.Add(ElementosCab);

                cabecera.WriteTo(xmlwriter);

                xmlwriter.Close();

                zip.AddFile(rutazipCab, "");

                zip.AddFile(lblRutaDetalle.Text, "");

                zip.Save(ruta + ".uaf");

                if (Directory.Exists(ruta))
                {
                    Directory.Delete(ruta, true);
                }
                Response.Redirect("~/printxls.aspx?archivo=" + ruta + ".uaf");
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

    }
    void GenerarArchivoDetalleXMLV1()
    {
        lblNumIns.Text = null;
        string FechaInicial, FechaFinal;

        //FechaInicial = Convert.ToDateTime(txtFechaInicial.Text.ToString()).ToShortDateString();
        //FechaFinal = Convert.ToDateTime(txtFechaFinal.Text.ToString()).ToShortDateString();

        lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
        lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
        lblAnio.Text = txtFechaFinal.Text.Substring(6);

        try
        {
            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_WAP(txtFechaInicial.Text, txtFechaFinal.Text, out sError);//txtFechaInicial.Text, txtFechaFinal.Text
            if (sError.Length != 0)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS " + sError, sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS " + sError);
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
        string ruta, rutaPrin, rutazipCab, rutazipDet;
        try
        {
            ZipFile zip = new ZipFile();

            rutaPrin = @"C:\ReportesUAF";
            Directory.CreateDirectory(rutaPrin);
            lblError.Text = "Carpeta Creada...";
            //OKMessageBox1.ShowMessage("Carpeta creada...");

            DataSet dt1 = new DataSet();
            DataSet dt2 = new DataSet();
            DataSet dt3 = new DataSet();
            // DataSet dt4 = new DataSet();

            dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TIPO_ID,IDENTIFICACION, NOMBRES, NACIONALIDAD, DIRECCION, CANTON, ACTIVIDAD_ECON, INGRESO_MENSUAL, COD_INSTITUCION, FECHA_CORTE from TEMP_UIF_CLIENTE order by identificacion", out sError));

            dt2 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TIPO_ID, IDENTIFICACION, TIPO_CUENTA, NUM_CUENTA, COD_AGENCIA, FEC_APERTURA, COD_INSTITUCION, FECHA_CORTE from TEMP_UIF_PRODUCTOS order by identificacion", out sError));

            dt3 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TIPO_ID, IDENTIFICACION, FECHA_TRANSA, NUM_TRANSACC, NUM_CUENTA, VAL_DEBITO, VAL_CREDITO, VAL_EFECTIVO, VAL_CHEQUE, VAL_TOTAL, MONEDA, TIPO_TRANSAC, NOM_GARAN, PAIS_DESTINO, INST_ORIG_DEST, NUM_CTA_ODENBENE, COD_AGENCIA, CANTON, COD_INSTITUCION, FECHA_CORTE FROM TEMP_UIF_TRANSACCION order by NUM_CUENTA", out sError));

            //dt4 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select CDR, PDR, FRE, USR, CLI, PRO, TRA, TDE, TCR, TEF, TCH, TVT from temp_uif_cabecera", out sError));

            lblNumIns.Text = dt1.Tables[0].Rows[0]["COD_INSTITUCION"].ToString();

            /*
            string NumIns;
            NumIns = dt1.Tables[0].Rows[0]["COD_INSTITUCION"].ToString();

          

            ruta = @"" + rutaPrin + "\\RESU" + NumIns + lblAnio.Text + lblMes.Text + lblDia.Text;
            Directory.CreateDirectory(ruta);
            try
            {
                //------CABECERA--------------------
                rutazipCab = ruta + "\\" + "CABECERA" + NumIns + lblAnio.Text + lblMes.Text + lblDia.Text + ".xml";

                FileStream FileStr = new FileStream(ruta + "\\" + "CABECERA" + NumIns + lblAnio.Text + lblMes.Text + lblDia.Text + ".xml", FileMode.Create);
                XmlTextWriter xmlwriter = new XmlTextWriter(FileStr, Encoding.UTF8); // se crea el objeto escritor-xml

                xmlwriter.WriteStartDocument();

                XNamespace n = "http//www.w3.org/2001/XMLSchema-instance";
                XElement cabecera = new XElement("SEGURIDAD",
                                     new XAttribute(XNamespace.Xmlns + "xsi", "http//www.w3.org/2001/XMLSchema-instance"),
                                     new XAttribute(n + "noNamespaceSchemaLocation", "Esquema Cabecera.xsd"),
                                     new XElement("CLAVE", txtClave.Text));//lblClaveEncrip.Text

                DataTable TabCab = new DataTable();
                TabCab = dt4.Tables[0];
                XElement ElementosCab = new XElement("CABECERA",
                                            new XElement("CDR", TabCab.Rows[0]["CDR"].ToString()),
                                            new XElement("PDR", TabCab.Rows[0]["PDR"].ToString()),
                                            new XElement("FRE", TabCab.Rows[0]["FRE"].ToString()),
                                            new XElement("USR", TabCab.Rows[0]["USR"].ToString()),
                                            new XElement("CLI", TabCab.Rows[0]["CLI"].ToString()),
                                            new XElement("PRO", TabCab.Rows[0]["PRO"].ToString()),
                                            new XElement("TRA", TabCab.Rows[0]["TRA"].ToString()),
                                            new XElement("TDE", TabCab.Rows[0]["TDE"].ToString()),
                                            new XElement("TCR", TabCab.Rows[0]["TCR"].ToString()),
                                            new XElement("TEF", TabCab.Rows[0]["TEF"].ToString()),
                                            new XElement("TCH", TabCab.Rows[0]["TCH"].ToString()),
                                            new XElement("TVT", TabCab.Rows[0]["TVT"].ToString()));

                cabecera.Add(ElementosCab);

                cabecera.WriteTo(xmlwriter);

                xmlwriter.Close();

                zip.AddFile(rutazipCab, "");
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("Error..." + ex,"ATENCION");
            }
            */

            //-----------DETALLE--------------------

            ruta = @"" + rutaPrin + "\\RESU" + lblNumIns.Text + lblAnio.Text + lblMes.Text + lblDia.Text;
            Directory.CreateDirectory(ruta);
            //rutazipDet = ruta + "\\" + "DETALLE" + lblNumIns.Text + lblAnio.Text + lblMes.Text + lblDia.Text + ".xml";
            lblRutaDetalle.Text = ruta + "\\" + "DETALLE" + lblNumIns.Text + lblAnio.Text + lblMes.Text + lblDia.Text + ".xml";

            lblFecha.Text = DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss");

            FileStream myFileStream = new FileStream(ruta + "\\" + "DETALLE" + lblNumIns.Text + lblAnio.Text + lblMes.Text + lblDia.Text + ".xml", FileMode.Create);
            XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

            writerxml.WriteStartDocument();

            XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
            XElement cabecera1 = new XElement("ESTRUCTURA",
                                 new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                                 new XAttribute(n1 + "noNamespaceSchemaLocation", "Esquema Detalle.xsd"));

            DataTable tab1 = new DataTable();
            DataTable tab2 = new DataTable();
            DataTable tab3 = new DataTable();

            tab1 = dt1.Tables[0];
            tab2 = dt2.Tables[0];
            tab3 = dt3.Tables[0];

            lblId.Text = tab1.Rows[0]["IDENTIFICACION"].ToString();

            int aux1 = 0;
            int j, k;

            for (int i = 0; i < tab1.Rows.Count; i++)
            {
                lblId.Text = tab1.Rows[i]["IDENTIFICACION"].ToString();

                XElement cliente = new XElement("CLIENTE",
                                     new XElement("TID", tab1.Rows[i]["TIPO_ID"].ToString()),
                                     new XElement("IDE", tab1.Rows[i]["IDENTIFICACION"].ToString()),
                                     new XElement("NRS", tab1.Rows[i]["NOMBRES"].ToString()),
                                     new XElement("NAC", tab1.Rows[i]["NACIONALIDAD"].ToString()),
                                     new XElement("DIR", tab1.Rows[i]["DIRECCION"].ToString()),
                                     new XElement("CCC", tab1.Rows[i]["CANTON"].ToString()),
                                     new XElement("AEC", tab1.Rows[i]["ACTIVIDAD_ECON"].ToString()),
                                     new XElement("IMT", tab1.Rows[i]["INGRESO_MENSUAL"].ToString()),
                                     new XElement("CDR", tab1.Rows[i]["COD_INSTITUCION"].ToString()),
                                     new XElement("FCT", tab1.Rows[i]["FECHA_CORTE"].ToString()));

                for (j = aux1; j < tab2.Rows.Count; j++)
                {
                    if (tab2.Rows[j]["IDENTIFICACION"].ToString() == lblId.Text)
                    {
                        lblNumCuenta.Text = tab2.Rows[j]["NUM_CUENTA"].ToString();
                        lblIdPro.Text = tab2.Rows[j]["IDENTIFICACION"].ToString();
                        XElement producto = new XElement("PRODUCTO",
                                            new XElement("TCO", tab2.Rows[j]["TIPO_CUENTA"].ToString()),
                                            new XElement("NCO", tab2.Rows[j]["NUM_CUENTA"].ToString()),
                                            new XElement("CAP", tab2.Rows[j]["COD_AGENCIA"].ToString()),
                                            new XElement("FAC", tab2.Rows[j]["FEC_APERTURA"].ToString()));



                        for (k = 0; k < tab3.Rows.Count; k++)
                        {
                            if (tab3.Rows[k]["NUM_CUENTA"].ToString() == lblNumCuenta.Text && tab3.Rows[k]["IDENTIFICACION"].ToString() == lblIdPro.Text)
                            {
                                XElement transaccion = new XElement("TRANSACCION",
                                                       new XElement("FTR", tab3.Rows[k]["FECHA_TRANSA"].ToString()),
                                                       new XElement("NTR", tab3.Rows[k]["NUM_TRANSACC"].ToString()),
                                                       new XElement("VDE", tab3.Rows[k]["VAL_DEBITO"].ToString()),
                                                       new XElement("VCR", tab3.Rows[k]["VAL_CREDITO"].ToString()),
                                                       new XElement("VEF", tab3.Rows[k]["VAL_EFECTIVO"].ToString()),
                                                       new XElement("VCH", tab3.Rows[k]["VAL_CHEQUE"].ToString()),
                                                       new XElement("VVT", tab3.Rows[k]["VAL_TOTAL"].ToString()),
                                                       new XElement("MND", tab3.Rows[k]["MONEDA"].ToString()),
                                                       new XElement("TTR", tab3.Rows[k]["TIPO_TRANSAC"].ToString()),
                                                       new XElement("NOB", tab3.Rows[k]["NOM_GARAN"].ToString()),
                                                       new XElement("PDO", tab3.Rows[k]["PAIS_DESTINO"].ToString()),
                                                       new XElement("IDO", tab3.Rows[k]["INST_ORIG_DEST"].ToString()),
                                                       new XElement("COB", tab3.Rows[k]["NUM_CTA_ODENBENE"].ToString()),
                                                       new XElement("CAT", tab3.Rows[k]["COD_AGENCIA"].ToString()),
                                                       new XElement("CCT", tab3.Rows[k]["CANTON"].ToString()));

                                producto.Add(transaccion);
                            }

                        }

                        cliente.Add(producto);
                        aux1++;
                    }
                    else
                    {
                        j = tab2.Rows.Count;
                    }

                }
                j = aux1;
                cabecera1.Add(cliente);
            }
            cabecera1.WriteTo(writerxml);
            writerxml.Close();

            OKMessageBox1.ShowMessage("El Archivo **DETALLE** se creo Correctamente...");
            /*zip.AddFile(rutazipDet, "");

            zip.Save(ruta + ".uaf");

            if (Directory.Exists(ruta))
            {
                Directory.Delete(ruta, true);
            }
            Response.Redirect("~/printxls.aspx?archivo=" + ruta + ".uaf"); */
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
    }
    void GenerarArchivoDetalleXMLV2()
    {
        lblNumIns.Text = null;
        string FechaInicial, FechaFinal;

        //FechaInicial = Convert.ToDateTime(txtFechaInicial.Text.ToString()).ToShortDateString();
        //FechaFinal = Convert.ToDateTime(txtFechaFinal.Text.ToString()).ToShortDateString();

        lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
        lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
        lblAnio.Text = txtFechaFinal.Text.Substring(6);

        try
        {
            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_WAPV2(txtFechaInicial.Text, txtFechaFinal.Text, out spverror, out sError);//txtFechaInicial.Text, txtFechaFinal.Text
            if (sError.Length != 0)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS " + sError, sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS " + sError);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            if (spverror.Length != 0)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS " + spverror, spverror, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS " + spverror);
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
        string ruta, rutaPrin, rutazipCab, rutazipDet;
        try
        {
            ZipFile zip = new ZipFile();

            rutaPrin = @"C:\ReportesUAF";
            Directory.CreateDirectory(rutaPrin);
            lblError.Text = "Carpeta Creada...";
            //OKMessageBox1.ShowMessage("Carpeta creada...");

            DataSet dt1 = new DataSet();
            DataSet dt2 = new DataSet();
            DataSet dt3 = new DataSet();
            DataSet dt4 = new DataSet();

            dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TIPO_ID,IDENTIFICACION, NOMBRES, NACIONALIDAD, DIRECCION, CANTON, ACTIVIDAD_ECON, INGRESO_MENSUAL, COD_INSTITUCION, FECHA_CORTE from TEMP_UAFE_CLIENTE_V_2 order by identificacion", out sError));

            dt2 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TIPO_ID,  IDENTIFICACION,  TIPO_CUENTA  ,  NUM_CUENTA,  COD_AGENCIA,  FEC_APERTURA from TEMP_UAFE_PRODUCTOS_V_2 order by identificacion", out sError));

            dt3 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select  TIPO_ID,  IDENTIFICACION, FECHA_TRANSA,NUM_CUENTA,NUM_TRANSACC,VAL_DEBITO,VAL_CREDITO,VAL_EFECTIVO,VAL_CHEQUE,VAL_TOTAL,MONEDA,TIPO_TRANSAC,NOM_GARAN,COD_SWIFT,IMPUESTO_DIVISAS from TEMP_UAFE_TRANSACCION_V_2 order by NUM_CUENTA", out sError));

            dt4 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select tipo_id, identificacion,NUM_CUENTA, num_transacc, NOMB_INST_FINAN, NRO_CTA_ORDENANTE, PAIS_DESTINO,CODIGO_AGENCIA,CODIGO_CANTON FROM  TEMP_UAFE_BANCOS_V_2 order by NUM_CUENTA", out sError));

            lblNumIns.Text = dt1.Tables[0].Rows[0]["COD_INSTITUCION"].ToString();

            //-----------DETALLE--------------------

            ruta = @"" + rutaPrin + "\\RESU" + lblNumIns.Text + lblAnio.Text + lblMes.Text + lblDia.Text;
            Directory.CreateDirectory(ruta);
            //rutazipDet = ruta + "\\" + "DETALLE" + lblNumIns.Text + lblAnio.Text + lblMes.Text + lblDia.Text + ".xml";
            lblRutaDetalle.Text = ruta + "\\" + "DETALLE" + lblNumIns.Text + lblAnio.Text + lblMes.Text + lblDia.Text + ".xml";

            FileStream myFileStream = new FileStream(ruta + "\\" + "DETALLE" + lblNumIns.Text + lblAnio.Text + lblMes.Text + lblDia.Text + ".xml", FileMode.Create);
            XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

            writerxml.WriteStartDocument();

            XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
            XElement cabecera1 = new XElement("ESTRUCTURA",
                                 new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                                 new XAttribute(n1 + "noNamespaceSchemaLocation", "Esquema Detalle.xsd"));

            DataTable tab1 = new DataTable();
            DataTable tab2 = new DataTable();
            DataTable tab3 = new DataTable();
            DataTable tab4 = new DataTable();

            tab1 = dt1.Tables[0];
            tab2 = dt2.Tables[0];
            tab3 = dt3.Tables[0];
            tab4 = dt4.Tables[0];

            lblId.Text = tab1.Rows[0]["IDENTIFICACION"].ToString();

            int aux1 = 0;
            int j, k, l;

            for (int i = 0; i < tab1.Rows.Count; i++)
            {
                lblId.Text = tab1.Rows[i]["IDENTIFICACION"].ToString();

                XElement cliente = new XElement("CLIENTE",
                                     new XElement("TID", tab1.Rows[i]["TIPO_ID"].ToString()),
                                     new XElement("IDE", tab1.Rows[i]["IDENTIFICACION"].ToString()),
                                     new XElement("NRS", tab1.Rows[i]["NOMBRES"].ToString()),
                                     new XElement("NAC", tab1.Rows[i]["NACIONALIDAD"].ToString()),
                                     new XElement("DIR", tab1.Rows[i]["DIRECCION"].ToString()),
                                     new XElement("CCC", tab1.Rows[i]["CANTON"].ToString()),
                                     new XElement("AEC", tab1.Rows[i]["ACTIVIDAD_ECON"].ToString()),
                                     new XElement("IMT", tab1.Rows[i]["INGRESO_MENSUAL"].ToString()),
                                     new XElement("CDR", tab1.Rows[i]["COD_INSTITUCION"].ToString()),
                                     new XElement("FCT", tab1.Rows[i]["FECHA_CORTE"].ToString()));

                for (j = aux1; j < tab2.Rows.Count; j++)
                {
                    if (tab2.Rows[j]["IDENTIFICACION"].ToString() == lblId.Text)
                    {
                        lblNumCuenta.Text = tab2.Rows[j]["NUM_CUENTA"].ToString();
                        lblIdPro.Text = tab2.Rows[j]["IDENTIFICACION"].ToString();
                        XElement producto = new XElement("PRODUCTO",
                                            new XElement("TCO", tab2.Rows[j]["TIPO_CUENTA"].ToString()),
                                            new XElement("NCO", tab2.Rows[j]["NUM_CUENTA"].ToString()),
                                            new XElement("CAP", tab2.Rows[j]["COD_AGENCIA"].ToString()),
                                            new XElement("FAC", tab2.Rows[j]["FEC_APERTURA"].ToString()));



                        for (k = 0; k < tab3.Rows.Count; k++)
                        {
                            lblIdTran.Text = tab3.Rows[k]["num_transacc"].ToString();
                            if (tab3.Rows[k]["NUM_CUENTA"].ToString() == lblNumCuenta.Text && tab3.Rows[k]["IDENTIFICACION"].ToString() == lblIdPro.Text)
                            {
                                XElement transaccion = new XElement("TRANSACCION",
                                                       new XElement("FTR", tab3.Rows[k]["FECHA_TRANSA"].ToString()),
                                                       new XElement("NTR", tab3.Rows[k]["NUM_TRANSACC"].ToString()),
                                                       new XElement("VDE", tab3.Rows[k]["VAL_DEBITO"].ToString()),
                                                       new XElement("VCR", tab3.Rows[k]["VAL_CREDITO"].ToString()),
                                                       new XElement("VEF", tab3.Rows[k]["VAL_EFECTIVO"].ToString()),
                                                       new XElement("VCH", tab3.Rows[k]["VAL_CHEQUE"].ToString()),
                                                       new XElement("VVT", tab3.Rows[k]["VAL_TOTAL"].ToString()),
                                                       new XElement("MND", tab3.Rows[k]["MONEDA"].ToString()),
                                                       new XElement("TTR", tab3.Rows[k]["TIPO_TRANSAC"].ToString()),
                                                       new XElement("NOB", tab3.Rows[k]["NOM_GARAN"].ToString()),
                                                       new XElement("CSW", tab3.Rows[k]["COD_SWIFT"].ToString()),
                                                       new XElement("ISD", tab3.Rows[k]["IMPUESTO_DIVISAS"].ToString()));


                                //BANCOS      
                                for (l = 0; l < tab4.Rows.Count; l++)
                                {
                                    if (tab4.Rows[l]["NUM_CUENTA"].ToString() == lblNumCuenta.Text && tab4.Rows[l]["IDENTIFICACION"].ToString() == lblIdPro.Text && tab4.Rows[l]["num_transacc"].ToString() == lblIdTran.Text)
                                    {
                                        XElement bancos = new XElement("BANCO",
                                                               new XElement("IDO", tab4.Rows[l]["NOMB_INST_FINAN"].ToString()),
                                                               new XElement("COB", tab4.Rows[l]["NRO_CTA_ORDENANTE"].ToString()),
                                                               new XElement("PDO", tab4.Rows[l]["PAIS_DESTINO"].ToString()),
                                                               new XElement("CAT", tab4.Rows[l]["CODIGO_AGENCIA"].ToString()),
                                                               new XElement("CCT", tab4.Rows[l]["CODIGO_CANTON"].ToString()));
                                        transaccion.Add(bancos);

                                    }
                                }
                                producto.Add(transaccion);
                            }

                        }

                        cliente.Add(producto);
                        aux1++;
                    }
                    else
                    {
                        j = tab2.Rows.Count;
                    }

                }
                j = aux1;
                cabecera1.Add(cliente);
            }
            cabecera1.WriteTo(writerxml);
            writerxml.Close();

            lblFecha.Text = DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss");

            OKMessageBox1.ShowMessage("El Archivo **DETALLE** se creo Correctamente...");

            /*zip.AddFile(rutazipDet, "");

            zip.Save(ruta + ".uaf");

            if (Directory.Exists(ruta))
            {
                Directory.Delete(ruta, true);
            }
            Response.Redirect("~/printxls.aspx?archivo=" + ruta + ".uaf"); */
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
    }


    void GenerarEXCELV1()
    {
        lblNumIns.Text = null;
        btnExcel.Enabled = false;
        string FechaInicial, FechaFinal;
        ZipFile zipArchivos = new ZipFile();
        string a1, a2, a3, a4;

        //FechaInicial = Convert.ToDateTime(txtFechaInicial.Text.ToString()).ToShortDateString();
        //FechaFinal = Convert.ToDateTime(txtFechaFinal.Text.ToString()).ToShortDateString();
        try
        {
            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_WAP(txtFechaInicial.Text, txtFechaFinal.Text, out sError);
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
        try
        {
            DataSet dt1 = new DataSet();
            DataSet dt2 = new DataSet();
            DataSet dt3 = new DataSet();
            DataSet dt4 = new DataSet();

            dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TIPO_ID,IDENTIFICACION, NOMBRES, NACIONALIDAD, DIRECCION, CANTON, ACTIVIDAD_ECON, INGRESO_MENSUAL, COD_INSTITUCION, FECHA_CORTE from TEMP_UIF_CLIENTE order by identificacion", out sError));

            dt2 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TIPO_ID, IDENTIFICACION, TIPO_CUENTA, NUM_CUENTA, COD_AGENCIA, FEC_APERTURA, COD_INSTITUCION, FECHA_CORTE from TEMP_UIF_PRODUCTOS order by identificacion", out sError));

            dt3 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TIPO_ID, IDENTIFICACION, FECHA_TRANSA, NUM_TRANSACC, NUM_CUENTA, VAL_DEBITO, VAL_CREDITO, VAL_EFECTIVO, VAL_CHEQUE, VAL_TOTAL, MONEDA, TIPO_TRANSAC, NOM_GARAN, PAIS_DESTINO, INST_ORIG_DEST, NUM_CTA_ODENBENE, COD_AGENCIA, CANTON, COD_INSTITUCION FECHA_CORTE FROM TEMP_UIF_TRANSACCION order by NUM_CUENTA", out sError));

            dt4 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from temp_uif_cabecera", out sError));


            string rutaPrin = @"C:\ReportesUAF";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivosExcel";
            Directory.CreateDirectory(subruta);

            var wbCli = new XLWorkbook();
            wbCli.Worksheets.Add(dt1.Tables[0]);
            a1 = subruta + "\\Clientes.xlsx";
            wbCli.SaveAs(subruta + "\\Clientes.xlsx");


            var wbPro = new XLWorkbook();
            wbPro.Worksheets.Add(dt2.Tables[0]);
            a2 = subruta + "\\Productos.xlsx";
            wbPro.SaveAs(subruta + "\\Productos.xlsx");


            var wbTran = new XLWorkbook();
            wbTran.Worksheets.Add(dt3.Tables[0]);
            a3 = subruta + "\\Transacciones.xlsx";
            wbTran.SaveAs(subruta + "\\Transacciones.xlsx");

            var wbCab = new XLWorkbook();
            wbCab.Worksheets.Add(dt4.Tables[0]);
            a4 = subruta + "\\DatosCabecera.xlsx";
            wbCab.SaveAs(subruta + "\\DatosCabecera.xlsx");


            zipArchivos.AddFile(a1, "");
            zipArchivos.AddFile(a2, "");
            zipArchivos.AddFile(a3, "");
            zipArchivos.AddFile(a4, "");

            zipArchivos.Save(subruta + ".zip");


            if (Directory.Exists(subruta))
            {
                Directory.Delete(subruta, true);
            }
            Response.Redirect("~/printxls.aspx?archivo=" + subruta + ".zip");


            //OKMessageBox1.ShowMessage("Reportes Generados en..." + subruta,"ATENCION");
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
    }
    void GenerarEXCELV2()
    {
        lblNumIns.Text = null;
        btnExcel.Enabled = false;
        string FechaInicial, FechaFinal;
        ZipFile zipArchivos = new ZipFile();
        string a1, a2, a3, a4, a5;

        //FechaInicial = Convert.ToDateTime(txtFechaInicial.Text.ToString()).ToShortDateString();
        //FechaFinal = Convert.ToDateTime(txtFechaFinal.Text.ToString()).ToShortDateString();
        try
        {
            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_WAPV2(txtFechaInicial.Text, txtFechaFinal.Text, out spverror, out sError);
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
        try
        {
            DataSet dt1 = new DataSet();
            DataSet dt2 = new DataSet();
            DataSet dt3 = new DataSet();
            DataSet dt4 = new DataSet();
            DataSet dt5 = new DataSet();

            dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from TEMP_UAFE_CLIENTE_V_2 order by identificacion", out sError));

            dt2 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from TEMP_UAFE_PRODUCTOS_V_2 order by identificacion", out sError));

            dt3 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * FROM TEMP_UAFE_TRANSACCION_V_2 order by NUM_CUENTA", out sError));

            dt5 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * FROM TEMP_UAFE_BANCOS_V_2 order by NUM_CUENTA", out sError));

            dt4 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from temp_uafe_cabecera_v_2", out sError));


            string rutaPrin = @"C:\ReportesUAF";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivosExcel";
            Directory.CreateDirectory(subruta);

            var wbCli = new XLWorkbook();
            wbCli.Worksheets.Add(dt1.Tables[0]);
            a1 = subruta + "\\Clientes.xlsx";
            wbCli.SaveAs(subruta + "\\Clientes.xlsx");


            var wbPro = new XLWorkbook();
            wbPro.Worksheets.Add(dt2.Tables[0]);
            a2 = subruta + "\\Productos.xlsx";
            wbPro.SaveAs(subruta + "\\Productos.xlsx");


            var wbTran = new XLWorkbook();
            wbTran.Worksheets.Add(dt3.Tables[0]);
            a3 = subruta + "\\Transacciones.xlsx";
            wbTran.SaveAs(subruta + "\\Transacciones.xlsx");

            var wbBanco = new XLWorkbook();
            wbBanco.Worksheets.Add(dt5.Tables[0]);
            a5 = subruta + "\\Bancos.xlsx";
            wbBanco.SaveAs(subruta + "\\Bancos.xlsx");

            var wbCab = new XLWorkbook();
            wbCab.Worksheets.Add(dt4.Tables[0]);
            a4 = subruta + "\\DatosCabecera.xlsx";
            wbCab.SaveAs(subruta + "\\DatosCabecera.xlsx");


            zipArchivos.AddFile(a1, "");
            zipArchivos.AddFile(a2, "");
            zipArchivos.AddFile(a3, "");
            zipArchivos.AddFile(a5, "");
            zipArchivos.AddFile(a4, "");

            zipArchivos.Save(subruta + ".zip");


            if (Directory.Exists(subruta))
            {
                Directory.Delete(subruta, true);
            }
            Response.Redirect("~/printxls.aspx?archivo=" + subruta + ".zip");


            //OKMessageBox1.ShowMessage("Reportes Generados en..." + subruta,"ATENCION");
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
    }

    public static string Encrypt(string toEncrypt, bool useHashing)
    {
        byte[] keyArray;
        byte[] toEncryptArray = UTF8Encoding.UTF8.GetBytes(toEncrypt);

        System.Configuration.AppSettingsReader settingsReader = new AppSettingsReader();
        // Get the key from config file
        string key = (string)settingsReader.GetValue("SecurityKey", typeof(String));// 
        //System.Windows.Forms.MessageBox.Show(key);
        if (useHashing)
        {
            MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();
            keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
            hashmd5.Clear();
        }
        else
            keyArray = UTF8Encoding.UTF8.GetBytes(key);

        TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();
        tdes.Key = keyArray;
        tdes.Mode = CipherMode.ECB;
        tdes.Padding = PaddingMode.PKCS7;

        ICryptoTransform cTransform = tdes.CreateEncryptor();
        byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
        tdes.Clear();
        return Convert.ToBase64String(resultArray, 0, resultArray.Length);
    }

    protected void btnGenerarZIP_Click(object sender, EventArgs e)
    {
        if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
        {
            //lblFecha.Text = DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss");

            //lblClaveEncrip.Text = Encrypt(lblFecha.Text, true);

            if (radbutopciones.SelectedValue == "V1")
            {
                if (lblFecha.Text.Length == 0)
                {
                    GenerarArchivoDetalleXMLV1();


                    btnGenerarZIP.Text = "GENERAR .UAF";

                    btnNuevo.Visible = true;

                    lblFecha.Visible = true;
                    lblEtiFecArcDet.Visible = true;

                    lblEtiClaEncr.Visible = true;
                    txtClave.Visible = true;
                }
                else
                {
                    if (txtClave.Text.Length != 0)
                    {
                        GeneraraCabeceraXMlV1();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Tiene que Ingresar la Clave de Encriptación...", "ATENCIÓN");
                    }
                }
            }
            if (radbutopciones.SelectedValue == "V2")
            {
                if (lblFecha.Text.Length == 0)
                {
                    GenerarArchivoDetalleXMLV2();


                    btnGenerarZIP.Text = "GENERAR .UAF";

                    btnNuevo.Visible = true;

                    lblFecha.Visible = true;
                    lblEtiFecArcDet.Visible = true;

                    lblEtiClaEncr.Visible = true;
                    txtClave.Visible = true;
                }

                else
                {
                    if (txtClave.Text.Length != 0)
                    {
                        GeneraraCabeceraXMlV2();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Tiene que Ingresar la Clave de Encriptación...", "ATENCIÓN");
                    }
                }
            }

        }

        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y Final...", "ATENCIÓN");
        }
    }
    protected void btnExcel_Click(object sender, EventArgs e)
    {
        if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
        {
            if (radbutopciones.SelectedValue == "V1")
            {
                GenerarEXCELV1();
            }
            if (radbutopciones.SelectedValue == "V2")
            {
                GenerarEXCELV2();
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y Final...", "ATENCION");
        }

    }
    protected void txtFechaInicial_TextChanged(object sender, EventArgs e)
    {
        if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
        {
            lblMensaje.Text = "El Reporte se Generara desde la Fecha : " + txtFechaInicial.Text + " Hasta la Fecha : " + txtFechaFinal.Text;
        }
    }
    protected void txtFechaFinal_TextChanged(object sender, EventArgs e)
    {
        if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
        {
            lblMensaje.Text = "El Reporte se Generara desde la Fecha : " + txtFechaInicial.Text + " Hasta la Fecha : " + txtFechaFinal.Text;
        }
    }
    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/ReportesUAF.aspx");
    }
}