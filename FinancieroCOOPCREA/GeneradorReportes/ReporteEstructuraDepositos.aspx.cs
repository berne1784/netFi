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
using CapaMD5;
using System.Xml.Linq;
using ClosedXML.Excel;
using CapaDatosObjetos;
using CapaDatosGeneradorReportes;
using CapaDatosDAL;
using CapaDeValidacion;

public partial class EstructuraDeDatos : System.Web.UI.Page
{
    string sError, PvError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ReporteEstructuraDepositos";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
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
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteEstructuraDatos(txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR EXTRUCTURA DE DATOS", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR EXTRUCTURA DE DATOS");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR EXTRUCTURA DE DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR EXTRUCTURA DE DATOS");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXTRUCTURA DE DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR EXTRUCTURA DE DATOS");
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

            DataSet dtN1 = new DataSet();
            try
            {
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TIPOIDENTIFICACION,IDENTIFICACION,CODIDENTIFICACION,TIPOCUENTA,BANDAMADURACION,ESTADOOPERACION,NUMCUENTA,PROVINCIA,CANTON,PARROQUIA,SALDOINICIAL,VALORINGRESOS,VALOREGRESOS,SALDO,INTERESESPORPAGAR,TASAINTERES,NUMEROINGRESOS,NUMEROEGRESOS,FECHAULTTRANSACCION,FECHAEMISION,nvl(to_char(FECHAVENCIMIENTO,'DD/MM/YYYY'),NULL)FECHAVENCIMIENTO,PLAZO,CODIGOOFICINA,CODIGO_PRODUCTO,CODIGO_ACT_FINANCIERA,CUEN_NUMERO_CUENTA,CODIGO_SOCIO from temp_D01", out sError));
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
            Decimal sDecimal;
            lblNumIns.Text = RUC;

            ZipFile zip = new ZipFile();

            rutaPrin = @"C:\ReporteEstructuraDatos";
            Directory.CreateDirectory(rutaPrin);

            ruta = @"" + rutaPrin + "\\D01_" + lblNumIns.Text + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text;
            Directory.CreateDirectory(ruta);

            rutazip = ruta + "\\" + "D01_" + lblNumIns.Text + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml";
            md5 = @"" + ruta + "\\" + "D01_" + lblNumIns.Text + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + "-hash" + ".txt"; ;//Nombre de archivo txt en cual se escribe el codigo hash del archivo XML
            FileStream myFileStream = new FileStream(ruta + "\\" + "D01_" + lblNumIns.Text + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml", FileMode.Create);
            XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

            writerxml.WriteStartDocument();

            XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
            XElement cabecera = new XElement("depositos",
                                new XAttribute("estructura", "D01"),
                                new XAttribute("rucEntidad", lblNumIns.Text),
                                new XAttribute("fechaCorte", lblDia.Text + "/" + lblMes.Text + "/" + lblAnio.Text),
                                new XAttribute("numRegistro", dtN1.Tables[0].Rows.Count + 1),
                                new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                                new XAttribute(n1 + "schemaLocation", "http://www.seps.gob.ec/depositos deposito/deposito.xsd"),
                                new XAttribute(XNamespace.None + "xmlns", "http://www.seps.gob.ec/depositos"));


            lblar1.Text = null; lblr2.Text = null; lblr3.Text = null; lblr4.Text = null; lblr5.Text = null; lblr6.Text = null;

            for (int i = 0; i < dtN1.Tables[0].Rows.Count; i++)
            {
                if (dtN1.Tables[0].Rows[i]["saldoinicial"].ToString().Length == 0)
                {
                    lblar1.Text += "<br>" + dtN1.Tables[0].Rows[i]["identificacion"].ToString();
                }

                if (dtN1.Tables[0].Rows[i]["valoringresos"].ToString().Length == 0)
                {
                    lblr2.Text += "<br>" + dtN1.Tables[0].Rows[i]["identificacion"].ToString();
                }

                if (dtN1.Tables[0].Rows[i]["valoregresos"].ToString().Length == 0)
                {
                    lblr3.Text += "<br>" + dtN1.Tables[0].Rows[i]["identificacion"].ToString();
                }

                if (dtN1.Tables[0].Rows[i]["saldo"].ToString().Length == 0)
                {
                    lblr4.Text += "<br>" + dtN1.Tables[0].Rows[i]["identificacion"].ToString();
                }

                if (dtN1.Tables[0].Rows[i]["interesesporpagar"].ToString().Length == 0)
                {
                    lblr5.Text += "<br>" + dtN1.Tables[0].Rows[i]["identificacion"].ToString();
                }

                if (dtN1.Tables[0].Rows[i]["tasainteres"].ToString().Length == 0)
                {
                    lblr6.Text += "<br>" + dtN1.Tables[0].Rows[i]["identificacion"].ToString();
                }

                if (lblar1.Text.Length == 0 && lblr2.Text.Length == 0 && lblr3.Text.Length == 0 && lblr5.Text.Length == 0 && lblr6.Text.Length == 0)
                {
                    XElement elemento = new XElement("elemento",
                                        new XAttribute("tipoIdentificacion", dtN1.Tables[0].Rows[i]["tipoidentificacion"].ToString()),
                                        new XAttribute("identificacion", dtN1.Tables[0].Rows[i]["identificacion"].ToString()),
                                        new XAttribute("codIdentificacion", dtN1.Tables[0].Rows[i]["codidentificacion"].ToString()),
                                        new XAttribute("tipoCuenta", dtN1.Tables[0].Rows[i]["tipocuenta"].ToString()),
                                        new XAttribute("bandaMaduracion", dtN1.Tables[0].Rows[i]["bandamaduracion"].ToString()),
                                        new XAttribute("estadoOperacion", dtN1.Tables[0].Rows[i]["estadooperacion"].ToString()),
                                        new XAttribute("numCuenta", dtN1.Tables[0].Rows[i]["numcuenta"].ToString()),
                                        new XAttribute("provincia", dtN1.Tables[0].Rows[i]["provincia"].ToString()),
                                        new XAttribute("canton", dtN1.Tables[0].Rows[i]["canton"].ToString()),
                                        new XAttribute("parroquia", dtN1.Tables[0].Rows[i]["parroquia"].ToString()),
                                        new XAttribute("saldoInicial", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["saldoinicial"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorIngresos", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["valoringresos"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorEgresos", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["valoregresos"].ToString()).ToString("#####0.00")),
                                        new XAttribute("saldo", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["saldo"].ToString()).ToString("#####0.00")),
                                        new XAttribute("interesesPorPagar", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["interesesporpagar"].ToString()).ToString("#####0.00")),
                                        new XAttribute("tasaInteres", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["tasainteres"].ToString()).ToString("#####0.00")),
                                        new XAttribute("numeroIngresos", dtN1.Tables[0].Rows[i]["numeroingresos"].ToString()),
                                        new XAttribute("numeroEgresos", dtN1.Tables[0].Rows[i]["numeroegresos"].ToString()),
                                        new XAttribute("fechaTransaccion", dtN1.Tables[0].Rows[i]["FECHAULTTRANSACCION"].ToString()),
                                        new XAttribute("fechaEmision", dtN1.Tables[0].Rows[i]["fechaemision"].ToString()),
                                        new XAttribute("fechaVencimiento", dtN1.Tables[0].Rows[i]["fechavencimiento"].ToString()),
                                        new XAttribute("plazo", dtN1.Tables[0].Rows[i]["plazo"].ToString()),
                                        new XAttribute("codigoOficina", dtN1.Tables[0].Rows[i]["codigooficina"].ToString()));

                    /*////////////////////////////////////////////////////////////////////////////*/
                    /*//////////////PERMITE ELIMINAR TODOS LOS DATOS QUE ESTEN EN BLANCO/////////*/

                    IEnumerable<XAttribute> lista = from elimina in elemento.Attributes()
                                                    where (string)elimina == ""
                                                    select elimina;
                    lista.Remove();
                    /*/////////////////////////////////////////////////////////////////////////////*/

                    cabecera.Add(elemento);
                }
            }
            cabecera.WriteTo(writerxml);
            writerxml.Close();

            if (lblar1.Text.Length != 0 || lblr2.Text.Length != 0 || lblr3.Text.Length != 0 || lblr4.Text.Length != 0 || lblr5.Text.Length != 0 || lblr6.Text.Length != 0)
            {
                OKMessageBox1.ShowMessage("VERIFICAR LA SIGUIENTE INFORMACION <br> <br>" +
                    "<table border=" + "1px" + ">" +
                    "<tr>" +
                        "<td>" +
                            "saldoinicial <br> identificacion" +
                        "</td>" +
                        "<td>" +
                            "valoringresos <br> identificacion" +
                        "</td>" +
                        "<td>" +
                            "valoregresos <br> identificacion" +
                        "</td>" +
                        "<td>" +
                            "saldo <br> identificacion" +
                        "</td>" +
                        "<td>" +
                            "interesesporpagar <br> identificacion" +
                        "</td>" +
                        "<td>" +
                            "tasainteres <br> identificacion" +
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
                        "<td>" +
                            lblr5.Text +
                        "</td>" +
                        "<td>" +
                            lblr6.Text +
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO XML", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO XML");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    void GenerarXML_V3()
    {
        try
        {
            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);

            try
            {
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteEstructuraDatos_V3(txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR ESTRUCTURA DE DATOS", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR ESTRUCTURA DE DATOS");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR ESTRUCTURA DE DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR ESTRUCTURA DE DATOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ESTRUCTURA DE DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ESTRUCTURA DE DATOS");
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

            DataSet dtN1 = new DataSet();
            try
            {
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TIPOIDENTIFICACION,IDENTIFICACION, paisnacimiento,CODIDENTIFICACION,TIPOCUENTA,BANDAMADURACION,ESTADOOPERACION,NUMCUENTA, " +
                                                                                          "PROVINCIA, CANTON, PARROQUIA, SALDOINICIAL, VALORINGRESOS, VALOREGRESOS, SALDO, INTERESESPORPAGAR, TASAINTERES, NUMEROINGRESOS, " +
                                                                                          "NUMEROEGRESOS, FECHAULTTRANSACCION, FECHAEMISION, nvl(to_char(FECHAVENCIMIENTO, 'DD/MM/YYYY'), NULL)FECHAVENCIMIENTO, PLAZO, CODIGOOFICINA, " +
                                                                                          "tipodeposito, estadocuenta,nvl(to_char(fechacierrecuenta, 'DD/MM/YYYY'), NULL) fechacierrecuenta, causalcierre, tarjetadebito, CODIGO_PRODUCTO, CODIGO_ACT_FINANCIERA, CUEN_NUMERO_CUENTA, CODIGO_SOCIO from TEMP_D01_V_3", out sError));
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
            Decimal sDecimal;
            lblNumIns.Text = RUC;

            ZipFile zip = new ZipFile();

            rutaPrin = @"C:\ReporteEstructuraDatos";
            Directory.CreateDirectory(rutaPrin);

            ruta = @"" + rutaPrin + "\\D01_" + lblNumIns.Text + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text;
            Directory.CreateDirectory(ruta);

            rutazip = ruta + "\\" + "D01_" + lblNumIns.Text + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml";
            md5 = @"" + ruta + "\\" + "D01_" + lblNumIns.Text + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + "-hash" + ".txt"; ;//Nombre de archivo txt en cual se escribe el codigo hash del archivo XML
            FileStream myFileStream = new FileStream(ruta + "\\" + "D01_" + lblNumIns.Text + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml", FileMode.Create);
            XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

            writerxml.WriteStartDocument();

            XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
            XElement cabecera = new XElement("depositos",
                                new XAttribute("estructura", "D01"),
                                new XAttribute("rucEntidad", lblNumIns.Text),
                                new XAttribute("fechaCorte", lblDia.Text + "/" + lblMes.Text + "/" + lblAnio.Text),
                                new XAttribute("numRegistro", dtN1.Tables[0].Rows.Count + 1),
                                new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                                new XAttribute(n1 + "schemaLocation", "http://www.seps.gob.ec/depositos deposito/deposito.xsd"),
                                new XAttribute(XNamespace.None + "xmlns", "http://www.seps.gob.ec/depositos"));


            lblar1.Text = null; lblr2.Text = null; lblr3.Text = null; lblr4.Text = null; lblr5.Text = null; lblr6.Text = null;

            for (int i = 0; i < dtN1.Tables[0].Rows.Count; i++)
            {
                if (dtN1.Tables[0].Rows[i]["saldoinicial"].ToString().Length == 0)
                {
                    lblar1.Text += "<br>" + dtN1.Tables[0].Rows[i]["identificacion"].ToString();
                }

                if (dtN1.Tables[0].Rows[i]["valoringresos"].ToString().Length == 0)
                {
                    lblr2.Text += "<br>" + dtN1.Tables[0].Rows[i]["identificacion"].ToString();
                }

                if (dtN1.Tables[0].Rows[i]["valoregresos"].ToString().Length == 0)
                {
                    lblr3.Text += "<br>" + dtN1.Tables[0].Rows[i]["identificacion"].ToString();
                }

                if (dtN1.Tables[0].Rows[i]["saldo"].ToString().Length == 0)
                {
                    lblr4.Text += "<br>" + dtN1.Tables[0].Rows[i]["identificacion"].ToString();
                }

                if (dtN1.Tables[0].Rows[i]["interesesporpagar"].ToString().Length == 0)
                {
                    lblr5.Text += "<br>" + dtN1.Tables[0].Rows[i]["identificacion"].ToString();
                }

                if (dtN1.Tables[0].Rows[i]["tasainteres"].ToString().Length == 0)
                {
                    lblr6.Text += "<br>" + dtN1.Tables[0].Rows[i]["identificacion"].ToString();
                }

                if (lblar1.Text.Length == 0 && lblr2.Text.Length == 0 && lblr3.Text.Length == 0 && lblr5.Text.Length == 0 && lblr6.Text.Length == 0)
                {
                    XElement elemento = new XElement("elemento",
                                        new XAttribute("tipoIdentificacion", dtN1.Tables[0].Rows[i]["tipoidentificacion"].ToString()),
                                        new XAttribute("identificacion", dtN1.Tables[0].Rows[i]["identificacion"].ToString()),
                                        new XAttribute("paisNacimiento", dtN1.Tables[0].Rows[i]["paisnacimiento"].ToString().Length == 0 ? "" : dtN1.Tables[0].Rows[i]["paisnacimiento"].ToString()),
                                        new XAttribute("codIdentificacion", dtN1.Tables[0].Rows[i]["codidentificacion"].ToString()),
                                        new XAttribute("tipoCuenta", dtN1.Tables[0].Rows[i]["tipocuenta"].ToString()),
                                        new XAttribute("bandaMaduracion", dtN1.Tables[0].Rows[i]["bandamaduracion"].ToString().Length == 0 ? "" : dtN1.Tables[0].Rows[i]["bandamaduracion"].ToString()),
                                        new XAttribute("estadoOperacion", dtN1.Tables[0].Rows[i]["estadooperacion"].ToString()),
                                        new XAttribute("numCuenta", dtN1.Tables[0].Rows[i]["numcuenta"].ToString()),
                                        new XAttribute("provincia", dtN1.Tables[0].Rows[i]["provincia"].ToString()),
                                        new XAttribute("canton", dtN1.Tables[0].Rows[i]["canton"].ToString()),
                                        new XAttribute("parroquia", dtN1.Tables[0].Rows[i]["parroquia"].ToString()),
                                        new XAttribute("saldoInicial", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["saldoinicial"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorIngresos", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["valoringresos"].ToString()).ToString("#####0.00")),
                                        new XAttribute("valorEgresos", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["valoregresos"].ToString()).ToString("#####0.00")),
                                        new XAttribute("saldo", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["saldo"].ToString()).ToString("#####0.00")),
                                        new XAttribute("interesesPorPagar", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["interesesporpagar"].ToString()).ToString("#####0.00")),
                                        new XAttribute("tasaInteres", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["tasainteres"].ToString()).ToString("#####0.00")),
                                        new XAttribute("numeroIngresos", dtN1.Tables[0].Rows[i]["numeroingresos"].ToString()),
                                        new XAttribute("numeroEgresos", dtN1.Tables[0].Rows[i]["numeroegresos"].ToString()),
                                        new XAttribute("fechaTransaccion", dtN1.Tables[0].Rows[i]["FECHAULTTRANSACCION"].ToString()),
                                        new XAttribute("fechaEmision", dtN1.Tables[0].Rows[i]["fechaemision"].ToString()),
                                        new XAttribute("fechaVencimiento", dtN1.Tables[0].Rows[i]["fechavencimiento"].ToString().Length == 0 ? "" : dtN1.Tables[0].Rows[i]["fechavencimiento"].ToString()),
                                        new XAttribute("plazo", dtN1.Tables[0].Rows[i]["plazo"].ToString().Length == 0 ? "" : dtN1.Tables[0].Rows[i]["plazo"].ToString()),
                                        new XAttribute("codigoOficina", dtN1.Tables[0].Rows[i]["codigooficina"].ToString()),
                                        new XAttribute("tipoDeposito", dtN1.Tables[0].Rows[i]["tipodeposito"].ToString().Length == 0 ? "" : dtN1.Tables[0].Rows[i]["tipodeposito"].ToString()),
                                        new XAttribute("estadoCuenta", dtN1.Tables[0].Rows[i]["estadocuenta"].ToString()),
                                        new XAttribute("fechaCierreCuenta", dtN1.Tables[0].Rows[i]["fechacierrecuenta"].ToString().Length == 0 ? "" : dtN1.Tables[0].Rows[i]["fechacierrecuenta"].ToString()),
                                        new XAttribute("causalCierre", dtN1.Tables[0].Rows[i]["causalcierre"].ToString().Length == 0 ? "" : dtN1.Tables[0].Rows[i]["causalcierre"].ToString()),
                                        new XAttribute("tarjetaDebito", dtN1.Tables[0].Rows[i]["tarjetadebito"].ToString()));

                    /*////////////////////////////////////////////////////////////////////////////*/
                    /*//////////////PERMITE ELIMINAR TODOS LOS DATOS QUE ESTEN EN BLANCO/////////*/

                    IEnumerable<XAttribute> lista = from elimina in elemento.Attributes()
                                                    where (string)elimina == ""
                                                    select elimina;
                    lista.Remove();
                    /*/////////////////////////////////////////////////////////////////////////////*/

                    cabecera.Add(elemento);
                }
            }
            cabecera.WriteTo(writerxml);
            writerxml.Close();

            if (lblar1.Text.Length != 0 || lblr2.Text.Length != 0 || lblr3.Text.Length != 0 || lblr4.Text.Length != 0 || lblr5.Text.Length != 0 || lblr6.Text.Length != 0)
            {
                OKMessageBox1.ShowMessage("VERIFICAR LA SIGUIENTE INFORMACION <br> <br>" +
                    "<table border=" + "1px" + ">" +
                    "<tr>" +
                        "<td>" +
                            "saldoinicial <br> identificacion" +
                        "</td>" +
                        "<td>" +
                            "valoringresos <br> identificacion" +
                        "</td>" +
                        "<td>" +
                            "valoregresos <br> identificacion" +
                        "</td>" +
                        "<td>" +
                            "saldo <br> identificacion" +
                        "</td>" +
                        "<td>" +
                            "interesesporpagar <br> identificacion" +
                        "</td>" +
                        "<td>" +
                            "tasainteres <br> identificacion" +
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
                        "<td>" +
                            lblr5.Text +
                        "</td>" +
                        "<td>" +
                            lblr6.Text +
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO XML", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO XML");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    void Excel()
    {
        try
        {

            try
            {
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteEstructuraDatos(txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR ESTRUCTURA DE DATOS", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR ESTRUCTURA DE DATOS");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR ESTRUCTURA DE DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR ESTRUCTURA DE DATOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ESTRUCTURA DE DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ESTRUCTURA DE DATOS");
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
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from temp_D01", out sError));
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
            rutaPrin = @"C:\ReporteEstructuraDatos";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivosExcel";
            Directory.CreateDirectory(subruta);

            var wbCabecera = new XLWorkbook();
            wbCabecera.Worksheets.Add(dtN1.Tables[0]);
            archivo = subruta + "\\EstructuraDatos.xlsx";
            wbCabecera.SaveAs(subruta + "\\EstructuraDatos.xlsx");

            Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\EstructuraDatos.xlsx");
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

    void Excel_v3()
    {
        try
        {

            try
            {
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteEstructuraDatos_V3(txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR ESTRUCTURA DE DATOS", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR ESTRUCTURA DE DATOS");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR ESTRUCTURA DE DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR ESTRUCTURA DE DATOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ESTRUCTURA DE DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ESTRUCTURA DE DATOS");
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
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from TEMP_D01_V_3", out sError));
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
            rutaPrin = @"C:\ReporteEstructuraDatos";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivosExcel";
            Directory.CreateDirectory(subruta);

            var wbCabecera = new XLWorkbook();
            wbCabecera.Worksheets.Add(dtN1.Tables[0]);
            archivo = subruta + "\\EstructuraDatos.xlsx";
            wbCabecera.SaveAs(subruta + "\\EstructuraDatos.xlsx");

            Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\EstructuraDatos.xlsx");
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

    void CierreEstructuras()
    {
        try
        {
            string sPvError;
            if ((new clsReportes((objGeneral)Session["servidor"])).CierreEstructuraDepositos(txtFechaFinal.Text, out sPvError, out sError))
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

    protected void btnGenerarZIP_Click(object sender, EventArgs e)
    {
        DateTime date;
        if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
        {
            if (DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
            System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
            System.Globalization.DateTimeStyles.None, out date))
            {
                if (radbutopciones.SelectedValue == "V1")
                {
                    GenerarXML();
                }
                if (radbutopciones.SelectedValue == "V3")
                {
                    GenerarXML_V3();
                }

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
                if (radbutopciones.SelectedValue == "V1")
                {
                    Excel();
                }
                if (radbutopciones.SelectedValue == "V3")
                {
                    Excel_v3();
                }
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
    protected void btnCerrarStruc_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta seguro de realizar el Cierre de Estrctura?");
    }
}