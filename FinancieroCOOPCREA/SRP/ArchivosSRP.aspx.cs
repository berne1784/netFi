using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using System.Data;
using CapaDeDatosSRP;
using Ionic.Zip;
using System.IO;
using System.Xml;
using System.Text;
using System.Xml.Linq;
using CapaDatosDAL;
using CapaMD5;
using System.Security.Cryptography;
using CapaDeValidacion;

public partial class SRP_ArchivosSRP : System.Web.UI.Page

{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "SRP1_GENSRP";
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public enum Algorithm
    {
        MD5,
        SHA1,
        SHA256,
        SHA384,
        SHA512
    }
    r2d2 r = new r2d2();
    void generaSRP1()
    {
        try
        {
            string sError;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            string fechaStrg = TxtFechaRecaudacion.Text;
            DateTime fechainicial = Convert.ToDateTime(fechaStrg);
            DateTime fechaFinal = Convert.ToDateTime(txtFechaFinal.Text);
            DataSet dtsrp1 = (new clsSRP(objGen)).generarSRP1(objUse.SCodigoEmp, fechainicial, fechaFinal, out sError);
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR SRP1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR SRP1");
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
                if (dtsrp1.Tables.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No existen datos para cargar SRP1");
                }
                else
                {

                    if (dtsrp1.Tables[0].Rows.Count > 0)
                    {
                        string fechaRecaudacion = "", fechaEnvio = "", fecha2 = "", ctaCteInstitucion = "", numEnvio = "", tipoEnvio = "", totalRegistros = "", montoTotal = "";
                        //DateTime fecha3;
                        foreach (DataRow dw in dtsrp1.Tables[0].Rows)
                        {
                            fechaRecaudacion = dw["FECHA_RECAUDACION"].ToString();
                            //fecha3 = Convert.ToDateTime(fechaRecaudacion);
                            fechaEnvio = dw["FECHA_ENVIO"].ToString();
                            ctaCteInstitucion = dw["CTA_CTE_IFI"].ToString();
                            numEnvio = dw["NUMERO_ENVIO"].ToString();
                            tipoEnvio = dw["TIPO_ENVIO"].ToString();
                            totalRegistros = dw["TOTAL_REGISTROS"].ToString();
                            if (dw["MONTO_TOTAL"].ToString() != "")
                            {
                                montoTotal = Convert.ToDecimal(dw["MONTO_TOTAL"].ToString()).ToString("#####0.00");
                            }
                            else
                            {
                                montoTotal = "0.00";
                            }
                            DateTime fech = Convert.ToDateTime(dw["FECHA_RECAUDACION"].ToString());
                            fecha2 = fech.ToString("yyyyMMdd");
                        }
                        string ruta, rutazip, md5;

                        ZipFile zip = new ZipFile();

                        ruta = r.pathTemp + @"temp\" + "SRP1_" + fecha2 + "_" + ctaCteInstitucion + "_" + numEnvio + "_" + tipoEnvio;

                        rutazip = r.pathTemp + @"temp\" + fecha2 + "_" + ctaCteInstitucion + "_" + numEnvio + "_" + tipoEnvio + ".xml";

                        md5 = r.pathTemp + @"temp\" + fecha2 + "_" + ctaCteInstitucion + "_" + numEnvio + "_" + tipoEnvio + ".md5";//Nombre de archivo md5

                        FileStream myFileStream = new FileStream(r.pathTemp + @"temp\" + fecha2 + "_" + ctaCteInstitucion + "_" + numEnvio + "_" + tipoEnvio + ".xml", FileMode.Create);
                        System.Xml.XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

                        /////Crea XML
                        XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
                        XElement cabeceraSRP1 = new XElement("srp1",
                                                new XElement("cabecera",
                                                new XElement("fechaRecaudacion", fechaRecaudacion),
                                                new XElement("fechaEnvio", fechaEnvio),
                                                new XElement("ctaCteInstitucion", ctaCteInstitucion),
                                                new XElement("numEnvio", numEnvio),
                                                new XElement("tipoEnvio", tipoEnvio),
                                                new XElement("totalRegistros", totalRegistros),
                                                new XElement("montoTotal", montoTotal)));

                        if (dtsrp1.Tables[1].Rows.Count > 0)
                        {
                            XElement transacciones = new XElement("detalles");
                            foreach (DataRow dw1 in dtsrp1.Tables[1].Rows)
                            {
                                string montoTotal1;
                                if (dw1["MONTO_RECAUDADO"].ToString() != "")
                                {
                                    montoTotal1 = Convert.ToDecimal(dw1["MONTO_RECAUDADO"].ToString()).ToString("#####0.00");
                                }
                                else
                                {
                                    montoTotal1 = "0.00";
                                }

                                XElement detalleSRP1 = new XElement("detalle",
                                                       new XElement("ctaCteIFI", dw1["CTA_CTE_IFI"].ToString()),
                                                       new XElement("ctaCteIP", dw1["CTA_CTE_IP"].ToString()),
                                                       new XElement("monto", montoTotal1));
                                transacciones.Add(detalleSRP1);
                            }
                            IEnumerable<XAttribute> lista = from elimina in transacciones.Attributes()
                                                            where (string)elimina == ""
                                                            select elimina;
                            lista.Remove();
                            cabeceraSRP1.Add(transacciones);

                            cabeceraSRP1.WriteTo(writerxml);
                            writerxml.Close();

                            //EMPIEZA MD5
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
                        else
                        {
                            OKMessageBox1.ShowMessage("No hay Datos SRP1 Detalle");
                            return;
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("No hay Datos SRP1 Cabecera");
                        return;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR SRP1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR SRP1");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void generaSRP2()
    {
        try
        {
            string sError;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            string fechaStrg = TxtFechaRecaudacion.Text;
            DateTime fecha = Convert.ToDateTime(fechaStrg);
            DateTime fechaFinal = Convert.ToDateTime(txtFechaFinal.Text);
            decimal numRefBCE = Convert.ToDecimal(TxtNumRefBCE.Text);
            DataSet dtsrp2 = (new clsSRP(objGen)).generarSRP2(objUse.SCodigoEmp, fecha, fechaFinal, numRefBCE, out sError);
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR SRP2", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR SRP2");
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
                if (dtsrp2.Tables.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No existen datos para cargar SRP2");
                }
                else
                {
                    if (dtsrp2.Tables[0].Rows.Count > 0)
                    {
                        string fechaRecaudacion = "", fechaEnvio = "", fecha2 = "", ctaCteIfi = "", secEnvio = "", tipoEnvio = "", totalRegistros = "", montoTotal = "", numRef = "";
                        foreach (DataRow dw in dtsrp2.Tables[0].Rows)
                        {
                            fechaRecaudacion = dw["FECHA_RECAUDACION"].ToString();
                            fechaEnvio = dw["FECHA_ENVIO"].ToString();
                            ctaCteIfi = dw["CTA_CTE_IFI"].ToString();
                            secEnvio = dw["SECUENCIA_ENVIO"].ToString();
                            tipoEnvio = dw["TIPO_ENVIO"].ToString();
                            totalRegistros = dw["TOTAL_REGISTROS"].ToString();
                            if (dw["MONTO_TOTAL"].ToString() != "")
                            {
                                montoTotal = Convert.ToDecimal(dw["MONTO_TOTAL"].ToString()).ToString("#####0.00");
                            }
                            else
                            {
                                montoTotal = "0.00";
                            }
                            numRef = dw["NUMERO_REFERENCIA_BCE"].ToString();
                            DateTime fech = Convert.ToDateTime(dw["FECHA_RECAUDACION"].ToString());
                            fecha2 = fech.ToString("yyyyMMdd");
                        }
                        string ruta, rutazip, md5;

                        ZipFile zip = new ZipFile();

                        ruta = r.pathTemp + @"temp\" + "SRP2_" + fecha2 + "_" + ctaCteIfi + "_" + secEnvio + "_" + tipoEnvio;

                        rutazip = r.pathTemp + @"temp\" + fecha2 + "_" + ctaCteIfi + "_" + secEnvio + "_" + tipoEnvio + ".xml";
                        md5 = r.pathTemp + @"temp\" + fecha2 + "_" + ctaCteIfi + "_" + secEnvio + "_" + tipoEnvio + ".md5";//Nombre de archivo md5

                        FileStream myFileStream = new FileStream(r.pathTemp + @"temp\" + fecha2 + "_" + ctaCteIfi + "_" + secEnvio + "_" + tipoEnvio + ".xml", FileMode.Create);
                        System.Xml.XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

                        /////Crea XML
                        XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
                        XElement cabeceraSRP2 = new XElement("srp2",
                                                new XElement("cabecera",
                                                new XElement("fechaRecaudacion", fechaRecaudacion),
                                                new XElement("fechaEnvio", fechaEnvio),
                                                new XElement("ctaCteInstitucion", ctaCteIfi),
                                                new XElement("numEnvio", secEnvio),
                                                new XElement("tipoEnvio", tipoEnvio),
                                                new XElement("totalRegistros", totalRegistros),
                                                new XElement("montoTotal", montoTotal),
                                                new XElement("numRefBce", numRef)));
                        if (dtsrp2.Tables[1].Rows.Count > 0)
                        {
                            XElement transacciones = new XElement("detalles");
                            foreach (DataRow dw1 in dtsrp2.Tables[1].Rows)
                            {
                                string montoTotal1;
                                if (dw1["MONTO_RECAUDADO"].ToString() != "")
                                {
                                    montoTotal1 = Convert.ToDecimal(dw1["MONTO_RECAUDADO"].ToString()).ToString("#####0.00");
                                }
                                else
                                {
                                    montoTotal1 = "0.00";
                                }

                                XElement detalleSRP2 = new XElement("detalle",
                                                       new XElement("ctaCteIFI", dw1["CTA_CTE_IFI"].ToString()),
                                                       new XElement("ctaCteIP", dw1["CTA_CTE_IP"].ToString()),
                                                       new XElement("monto", montoTotal1));
                                transacciones.Add(detalleSRP2);
                            }
                            IEnumerable<XAttribute> lista = from elimina in transacciones.Attributes()
                                                            where (string)elimina == ""
                                                            select elimina;
                            lista.Remove();
                            cabeceraSRP2.Add(transacciones);

                            cabeceraSRP2.WriteTo(writerxml);
                            writerxml.Close();

                            //EMPIEZA MD5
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
                        else
                        {
                            OKMessageBox1.ShowMessage("No hay Datos SRP2 Detalle");
                            return;
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("No hay Datos SRP2 Cabecera");
                        return;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR SRP2", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR SRP2");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void generaSRP3()
    {
        try
        {
            string sError;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            string fechaStrg = TxtFechaRecaudacion.Text;
            DateTime fecha = Convert.ToDateTime(fechaStrg);
            DateTime fechaFinal = Convert.ToDateTime(txtFechaFinal.Text);
            decimal numRefBCE = Convert.ToDecimal(TxtNumRefBCE.Text);
            DataSet dtsrp3 = (new clsSRP(objGen)).generarSRP3(objUse.SCodigoEmp, fecha, fechaFinal, numRefBCE, out sError);
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR SRP3", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR SRP3");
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
                if (dtsrp3.Tables.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No existen datos para cargar SRP3");
                }
                else
                {
                    if (dtsrp3.Tables[0].Rows.Count > 0)
                    {
                        string fechaRecaudacion = "", fechaEnvio = "", fecha2 = "", ctaCteIfi = "", secEnvio = "", tipoEnvio = "", totalRegistros = "", montoTotal = "", numRef = "";
                        foreach (DataRow dw in dtsrp3.Tables[0].Rows)
                        {
                            fechaRecaudacion = dw["FECHA_RECAUDACION"].ToString();
                            fechaEnvio = dw["FECHA_ENVIO"].ToString();
                            ctaCteIfi = dw["CTA_CTE_IFI"].ToString();
                            secEnvio = dw["NUMERO_ENVIO"].ToString();
                            tipoEnvio = dw["TIPO_ENVIO"].ToString();
                            totalRegistros = dw["TOTAL_REGISTROS"].ToString();
                            if (dw["MONTO_TOTAL"].ToString() != "")
                            {
                                montoTotal = Convert.ToDecimal(dw["MONTO_TOTAL"].ToString()).ToString("#####0.00");
                            }
                            else
                            {
                                montoTotal = "0.00";
                            }
                            numRef = dw["NUMERO_REFERENCIA_BCE"].ToString();
                            DateTime fech = Convert.ToDateTime(dw["FECHA_RECAUDACION"].ToString());
                            fecha2 = fech.ToString("yyyyMMdd");
                        }
                        string ruta, rutazip, md5;

                        ZipFile zip = new ZipFile();

                        ruta = r.pathTemp + @"temp\" + "SRP3_" + fecha2 + "_" + ctaCteIfi + "_" + secEnvio + "_" + tipoEnvio;

                        rutazip = r.pathTemp + @"temp\" + fecha2 + "_" + ctaCteIfi + "_" + secEnvio + "_" + tipoEnvio + ".xml";
                        md5 = r.pathTemp + @"temp\" + fecha2 + "_" + ctaCteIfi + "_" + secEnvio + "_" + tipoEnvio + ".md5";//Nombre de archivo md5

                        FileStream myFileStream = new FileStream(r.pathTemp + @"temp\" + fecha2 + "_" + ctaCteIfi + "_" + secEnvio + "_" + tipoEnvio + ".xml", FileMode.Create);
                        System.Xml.XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

                        /////Crea XML
                        XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
                        XElement cabeceraSRP3 = new XElement("srp3",
                                                new XElement("cabecera",
                                                new XElement("fechaRecaudacion", fechaRecaudacion),
                                                new XElement("fechaEnvio", fechaEnvio),
                                                new XElement("ctaCteInstitucion", ctaCteIfi),
                                                new XElement("numEnvio", secEnvio),
                                                new XElement("tipoEnvio", tipoEnvio),
                                                new XElement("totalRegistros", totalRegistros),
                                                new XElement("montoTotal", montoTotal),
                                                new XElement("numRefBce", numRef)));
                        if (dtsrp3.Tables[1].Rows.Count > 0)
                        {
                            XElement transacciones = new XElement("detalles");
                            foreach (DataRow dw1 in dtsrp3.Tables[1].Rows)
                            {
                                string montoTotal1;
                                if (dw1["MONTO_RECAUDADO_CONCEPTO"].ToString() != "")
                                {
                                    montoTotal1 = Convert.ToDecimal(dw1["MONTO_RECAUDADO_CONCEPTO"].ToString()).ToString("#####0.00");
                                }
                                else
                                {
                                    montoTotal1 = "0.00";
                                }

                                XElement detalleSRP3 = new XElement("detalle",
                                                       new XElement("ctaCteIFI", dw1["CTA_CTE_IFI"].ToString()),
                                                       new XElement("ctaCteIP", dw1["CTA_CTE_IP"].ToString()),
                                                       new XElement("ctaCteIPB", dw1["CTA_CTE_IPB"].ToString()),
                                                       new XElement("ctaIP", dw1["CTA_IP"].ToString()),
                                                       new XElement("secuencial", dw1["SECUENCIAL"].ToString()),
                                                       new XElement("concepto", dw1["CODIGO_CONCEPTO_INGRESO"].ToString()),
                                                       new XElement("numReferencia", dw1["REFERENCIA_NUM_REG"].ToString()),
                                                       new XElement("txtReferencia", dw1["REFERENCIA_MOTIVO_REC"].ToString()),
                                                       new XElement("monto", montoTotal1),
                                                       new XElement("observacion", dw1["OBSERVACIONES"].ToString()));
                                transacciones.Add(detalleSRP3);
                            }
                            IEnumerable<XAttribute> lista = from elimina in transacciones.Attributes()
                                                            where (string)elimina == ""
                                                            select elimina;
                            lista.Remove();
                            cabeceraSRP3.Add(transacciones);

                            cabeceraSRP3.WriteTo(writerxml);
                            writerxml.Close();

                            //EMPIEZA MD5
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
                        else
                        {
                            OKMessageBox1.ShowMessage("No hay Datos SRP3 Detalle");
                            return;
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("No hay Datos SRP3 Cabecera");
                        return;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR SRP3", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR SRP3");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void generaSRP4()
    {
        try
        {
            string sError;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            string fechaStrg = TxtFechaRecaudacion.Text;
            DateTime fecha = Convert.ToDateTime(fechaStrg);
            DateTime fechaFinal = Convert.ToDateTime(txtFechaFinal.Text);
            decimal numRefBCE = Convert.ToDecimal(TxtNumRefBCE.Text);

            DataSet dtsrp4 = (new clsSRP(objGen)).generarSRP4(objUse.SCodigoEmp, fecha, fechaFinal, numRefBCE, out sError);
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR SRP4", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR SRP4");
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
                if (dtsrp4.Tables.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No existen datos para cargar SRP4");
                }
                else
                {
                    if (dtsrp4.Tables[0].Rows.Count > 0)
                    {
                        string ruta, rutazip, md5, fechaRecaudacion="";
                        string fecha2 = "", ctaCteIfi = "", secEnvio = "", tipoEnvio = "", totalRegistros = "", montoTotal = "", numRef = "", cta_archivo_ifi = "", cta_archivo_carga = "";

                        ZipFile zip = new ZipFile();

                        clsTexto t = new clsTexto();

                        string s;
                        List<string> L = new List<string>();

                        foreach (DataRow dw in dtsrp4.Tables[0].Rows)
                        {
                            if (dw["MONTO_TOTAL"].ToString() != "")
                            {
                                montoTotal = Convert.ToDecimal(dw["MONTO_TOTAL"].ToString()).ToString("#####0.00");
                            }
                            else
                            {
                                montoTotal = "0.00";
                            }
                            fechaRecaudacion = dw["FECHA_RECAUDACION"].ToString();

                            s = ("" + dw["FECHA_RECAUDACION"].ToString() + "," +
                                    dw["FECHA_ENVIO"].ToString() + "," +
                                    dw["CTA_CTE_IFI"].ToString() + "," +
                                    dw["NUMERO_ENVIO"].ToString() + "," +
                                    dw["TIPO_ENVIO"].ToString() + "," +
                                    dw["TOTAL_REGISTROS"].ToString() + "," +
                                    montoTotal + "," +
                                    dw["NUMERO_REFERENCIA_BCE"].ToString() + "," +
                                    dw["NUMERO_ARCHIVO_IFI"].ToString() + "," +
                                    dw["NUMERO_ARCHIVO_CARGA"].ToString());
                            L.Add(s);
                            DateTime fech = Convert.ToDateTime(dw["FECHA_RECAUDACION"].ToString());
                            ctaCteIfi = dw["CTA_CTE_IFI"].ToString();
                            secEnvio = dw["NUMERO_ENVIO"].ToString();
                            tipoEnvio = dw["TIPO_ENVIO"].ToString();
                            fecha2 = fech.ToString("yyyyMMdd");
                        }

                        if (dtsrp4.Tables[1].Rows.Count > 0)
                        {
                            foreach (DataRow dw1 in dtsrp4.Tables[1].Rows)
                            {
                                string montoTotal1;
                                if (dw1["MONTO_RECAUDADO"].ToString() != "")
                                {
                                    montoTotal1 = Convert.ToDecimal(dw1["MONTO_RECAUDADO"].ToString()).ToString("#####0.00");
                                }
                                else
                                {
                                    montoTotal1 = "0.00";
                                }
                                s = ("" + dw1["CTA_CTE_IFI"].ToString() + "," +
                                        dw1["CTA_CTE_IP"].ToString() + "," +
                                        dw1["CTA_CTE_IPB"].ToString() + "," +
                                        dw1["SECUENCIAL"].ToString() + "," +
                                        dw1["CODIGO_CONCEPTO_INGRESO"].ToString() + "," +
                                        montoTotal1 + "," +
                                        dw1["CEDULA"].ToString() + "," +
                                        dw1["NOMBRE"].ToString());
                                L.Add(s);
                            }

                            t.cierra();

                            string texto;
                            string fic = r.pathTemp + @"temp\" + fecha2 + "_" + ctaCteIfi + "_" + secEnvio + "_" + tipoEnvio + ".txt";

                            try
                            {
                                System.IO.File.Delete(fic);
                            }
                            catch { }

                            System.IO.StreamWriter sw = new System.IO.StreamWriter(fic, true);
                            for (int i = 0; i < L.Count; i++)
                            {
                                texto = L[i];
                                sw.WriteLine(texto);
                            }
                            sw.Close();

                            ruta = r.pathTemp + @"temp\"+ "SRP4_" + fecha2 + "_" + ctaCteIfi + "_" + secEnvio + "_" + tipoEnvio;
                            rutazip = r.pathTemp + @"temp\" + fecha2 + "_" + ctaCteIfi + "_" + secEnvio + "_" + tipoEnvio + ".txt";
                            md5 = r.pathTemp + @"temp\" + fecha2 + "_" + ctaCteIfi + "_" + secEnvio + "_" + tipoEnvio + ".md5";//Nombre de archivo md5

                            //try
                            //{
                            //    System.IO.File.Delete(md5);
                            //}
                            //catch { }


                            Checksum chk = new Checksum();
                            string cod_hash = chk.CalculateFileHash(rutazip, Algorithm.MD5);

                          

                            FileStream outstream = new FileStream(md5, FileMode.OpenOrCreate, FileAccess.Write);
                            StreamWriter writer1 = new StreamWriter(outstream);

                            writer1.WriteLine(cod_hash.ToLower());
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
                        else
                        {
                            OKMessageBox1.ShowMessage("No hay Datos SRP4 Detalle");
                            return;
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("No hay Datos SRP4 Cabecera");
                        return;
                    }
                }
            }
        }
        catch (Exception ex)
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR SRP4", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR SRP4");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void agregarTexto(List<string> L)
    {
        string sIP = Request.UserHostAddress;
        //string fic = @"tmpo\gecla_" + sIP + ".txt";
        string fic = r.pathTemp + @"temp\SPI1.txt";

        try
        {
            System.IO.File.Delete(fic);
        }
        catch { }

        string texto = "";

        System.IO.StreamWriter sw = new System.IO.StreamWriter(fic, true);
        for (int i = 0; i < L.Count; i++)
        {
            texto = L[i];
            sw.WriteLine(texto);
        }
        sw.Close();

        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);

    }

    public class Checksum
    {
        public string CalculateFileHash(string filename, Algorithm alg)
        {
            HashAlgorithm hash = GetHashProvider(alg);
            FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);

            string resul = ArrayToString(hash.ComputeHash(fs));
            fs.Close();

            return resul.ToLower();
        }

        private string ArrayToString(byte[] byteArray)
        {
            StringBuilder sb = new StringBuilder(byteArray.Length);

            for (int i = 0; i < byteArray.Length; i++)
            {
                sb.Append(byteArray[i].ToString("X2"));
            }
            return sb.ToString();
        }

        private HashAlgorithm GetHashProvider(Algorithm alg)
        {
            switch (alg)
            {
                case Algorithm.MD5:
                    return new MD5CryptoServiceProvider();
                case Algorithm.SHA1:
                    return new SHA1CryptoServiceProvider();
                case Algorithm.SHA256:
                    return new SHA256Managed();
                case Algorithm.SHA384:
                    return new SHA384Managed();
                case Algorithm.SHA512:
                    return new SHA512Managed();
                default:
                    throw new Exception("No es Valido...");
            }
        }
    }

    protected void btnGeneraSRP1_Click(object sender, EventArgs e)
    {
        if (TxtFechaRecaudacion.Text == "")
        {
            OKMessageBox1.ShowMessage("Fecha de Recaudacion es obligatorio para SRP1");
        }
        else
        {
            generaSRP1();
        }
    }

    protected void btnGeneraSRP2_Click(object sender, EventArgs e)
    {
        if (TxtNumRefBCE.Text == "")
        {
            OKMessageBox1.ShowMessage("Numero de Referencia BCE es obligatorio para SRP2");
        }
        else
        {
            if (TxtFechaRecaudacion.Text == "")
            {
                OKMessageBox1.ShowMessage("Fecha de Recaudacion es obligatorio para SRP2");
            }
            else
            {
                generaSRP2();
            }
        }
    }

    protected void btnGeneraSRP3_Click(object sender, EventArgs e)
    {
        if (TxtFechaRecaudacion.Text == "")
        {
            OKMessageBox1.ShowMessage("Fecha de Recaudacion es obligatorio para SRP3");
        }
        else
        {
            if (TxtNumRefBCE.Text == "")
            {
                OKMessageBox1.ShowMessage("Numero de Referencia BCE es obligatorio para SRP3");
            }
            else
            {
                generaSRP3();
            }
        }
    }

    protected void btnGeneraSRP4_Click(object sender, EventArgs e)
    {
        if (TxtNumRefBCE.Text == "")
        {
            OKMessageBox1.ShowMessage("Numero de Referencia BCE es obligatorio para SRP4");
        }
        else
        {
            if (TxtFechaRecaudacion.Text == "")
            {
                OKMessageBox1.ShowMessage("Fecha de Recaudacion es obligatorio para SRP4");
            }
            else
            {
                generaSRP4();
            }
        }
    }
}