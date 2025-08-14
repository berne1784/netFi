using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosGeneradorReportes;
using CapaDatosObjetos;
using Ionic.Zip;
using System.IO;
using System.Xml;
using System.Text;
using System.Xml.Linq;
using System.Security.Cryptography;
using ClosedXML.Excel;


public partial class EstructuraBalances : System.Web.UI.Page
{
    string sError, sPvError, sPvMensaje;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            txtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            ddlCodEstructura_SelectedIndexChanged(null, null);
        }
    }

    public class Checksum
    {
        public string CalculateFileHash(string filename, Algorithm alg)
        {
            HashAlgorithm hash = GetHashProvider(alg);
            FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);

            string resul = ArrayToString(hash.ComputeHash(fs));
            fs.Close();

            return resul;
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

    public enum Algorithm
    {
        MD5,
        SHA1,
        SHA256,
        SHA384,
        SHA512
    }



    void GenerarArchivoXML()
    {
        lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
        lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
        lblAnio.Text = txtFechaFinal.Text.Substring(6);

        try
        {
            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_Balances("1", "999999999", txtFechaInicial.Text, txtFechaFinal.Text, "8", lblAnio.Text, "1", "", "3", "SERVER", out sPvMensaje, out sPvError, out sError);//txtFechaInicial.Text, txtFechaFinal.Text
            if(sPvMensaje.Length!=0)
            {
                OKMessageBox1.ShowMessage(sPvMensaje, "INFORMACION");
            }

            if (sPvError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sPvError, "ATENCIÓN");
                return;
            }
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage("Error..." + sError, "ATENCIÓN");
                return;
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
            return;
        }


        string ruta, rutaPrin, rutazip, md5;
        try
        {
            string CodElemento, CodGrupo, CodCuenta, sReportaTotal;

            ZipFile zip = new ZipFile();

            rutaPrin = @"C:\ReportesEstructuraBalances";
            Directory.CreateDirectory(rutaPrin);

            DataSet dt1 = new DataSet();

            DataSet dtN1 = new DataSet();
            DataSet dtN2 = new DataSet();
            DataSet dtN3 = new DataSet();
            DataSet dtN4 = new DataSet();
            //
            //dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from temp_cab_b11", out sError));            
            dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select CODIGO_ESTRUC, RUC, FECHA_CORTE, TOTAL_REG, TO_CHAR(VALOR,'099999999999999.99') VALOR from temp_cab_b11", out sError));
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage("ERROR CABECERA..." + sError);
                return;
            }

            ruta = @"" + rutaPrin + "\\" + dt1.Tables[0].Rows[0]["CODIGO_ESTRUC"] + "_" + dt1.Tables[0].Rows[0]["RUC"].ToString() + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text;//NOMBRE DE LA CARPETA

            //md5 = @"" + rutaPrin + "\\" + dt1.Tables[0].Rows[0]["CODIGO_ESTRUC"] + "_" + dt1.Tables[0].Rows[0]["RUC"].ToString() + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + "-" + "hash" + ".txt";//NOMBRE DEL ARCHIVO TXT

            md5 = @"" + ruta + "\\" + dt1.Tables[0].Rows[0]["CODIGO_ESTRUC"] + "_" + dt1.Tables[0].Rows[0]["RUC"].ToString() + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + "-" + "hash" + ".txt";//Nombre de archivo txt en cual se escribe el codigo hash del archivo XML

            Directory.CreateDirectory(ruta);//creamos el directorio el cual contendra el archivo XML y el archivo txt con el codigo HASH

            /*INICIO DEL ACHIVO  XML*/
            rutazip = ruta + "\\" + dt1.Tables[0].Rows[0]["CODIGO_ESTRUC"].ToString() + "_" + dt1.Tables[0].Rows[0]["RUC"].ToString() + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml";//RUTA PARA AGREGAR AL ARCHIVO ZIP es la misma del archi XML
            FileStream myFileStream = new FileStream(ruta + "\\" + dt1.Tables[0].Rows[0]["CODIGO_ESTRUC"].ToString() + "_" + dt1.Tables[0].Rows[0]["RUC"].ToString() + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml", FileMode.Create);

            XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

            writerxml.WriteStartDocument();
            //CABECERA DEL ARCHIVO XML
            XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
            XElement cabecera = new XElement("balance",
                                new XAttribute("estructura", dt1.Tables[0].Rows[0]["CODIGO_ESTRUC"].ToString()),
                                new XAttribute("rucEntidad", dt1.Tables[0].Rows[0]["RUC"].ToString()),
                                //new XAttribute("fechaCorte", lblAnio.Text + "-" + lblMes.Text + "-" + lblDia.Text ),
                                new XAttribute("fechaCorte", Convert.ToDateTime(dt1.Tables[0].Rows[0]["FECHA_CORTE"].ToString()).ToString("dd/MM/yyyy")),
                                new XAttribute("numRegistro", dt1.Tables[0].Rows[0]["TOTAL_REG"].ToString()),
                                new XAttribute("valorCuadre", dt1.Tables[0].Rows[0]["VALOR"].ToString()),
                                new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                                new XAttribute(n1 + "schemaLocation", "http://www.seps.gob.ec/balances src/balance.xsd"),
                                new XAttribute(XNamespace.None + "xmlns", "http://www.seps.gob.ec/balances"));
            //
            //dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from TEMP_B11  where nivel=1 ORDER BY NIVEL,CODIGOM", out sError));
            dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select NIVEL,CODIGOM,NOMBRE,TRIM(TO_CHAR(SALDO,'099999999999999.99')) SALDO from TEMP_B11  where nivel=1 ORDER BY NIVEL,CODIGOM", out sError));
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage("NIVEL 1 : " + sError);
                return;
            }

            //AGREGAMOS EL PRIMER NIVEL A LA CABECERA---elemento
            for (int i = 0; i < dtN1.Tables[0].Rows.Count; i++)
            {
                CodElemento = dtN1.Tables[0].Rows[i]["CODIGOM"].ToString();

                if (CodElemento.Length != 0)
                {
                    XElement elemento = new XElement("elemento",
                                        new XAttribute("codigo", dtN1.Tables[0].Rows[i]["CODIGOM"].ToString()),
                                        new XAttribute("nombre", dtN1.Tables[0].Rows[i]["NOMBRE"].ToString()),
                                        new XAttribute("total", dtN1.Tables[0].Rows[i]["SALDO"].ToString()));

                    //dtN2 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from TEMP_B11 where nivel = 2 and substr(codigom,1,1)= '"+CodElemento+"'", out sError));
                    dtN2 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select NIVEL,CODIGOM,NOMBRE, TRIM(TO_CHAR(SALDO,'099999999999999.99')) SALDO , REPORTA from TEMP_B11 where nivel = 2 and substr(codigom,1,1)= '" + CodElemento + "' ORDER BY NIVEL,CODIGOM", out sError));
                    if (sError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage("NIVEL 2 : " + sError);
                        return;
                    }

                    for (int j = 0; j < dtN2.Tables[0].Rows.Count; j++)
                    {
                        CodGrupo = dtN2.Tables[0].Rows[j]["CODIGOM"].ToString();
                        if (CodGrupo.Length != 0)
                        {
                            XElement grupo = new XElement("grupo",
                                             new XAttribute("codigo", dtN2.Tables[0].Rows[j]["CODIGOM"].ToString()),
                                             new XAttribute("nombre", dtN2.Tables[0].Rows[j]["NOMBRE"].ToString()),
                                             new XAttribute("total", dtN2.Tables[0].Rows[j]["SALDO"].ToString()));


                            //dtN3 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from TEMP_B11 where nivel = 3 and substr(codigom,1,2)= '" + CodGrupo + "'", out sError));
                            dtN3 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select NIVEL,CODIGOM,NOMBRE, TRIM(TO_CHAR(SALDO,'099999999999999.99')) SALDO , REPORTA from TEMP_B11 where nivel = 3 and substr(codigom,1,2)= '" + CodGrupo + "' ORDER BY NIVEL,CODIGOM", out sError));
                            if (sError.Length != 0)
                            {
                                OKMessageBox1.ShowMessage("NIVEL 3 : " + sError);
                                return;
                            }

                            XElement cuenta = null;
                            for (int k = 0; k < dtN3.Tables[0].Rows.Count; k++)
                            {
                                CodCuenta = dtN3.Tables[0].Rows[k]["CODIGOM"].ToString();
                                if (CodCuenta.Length != 0)
                                {
                                    sReportaTotal = dtN3.Tables[0].Rows[k]["REPORTA"].ToString();
                                    if (sReportaTotal == "S")
                                    {
                                        cuenta = new XElement("cuenta",
                                                  new XAttribute("codigo", dtN3.Tables[0].Rows[k]["CODIGOM"].ToString()),
                                                  new XAttribute("nombre", dtN3.Tables[0].Rows[k]["NOMBRE"].ToString()),
                                                  new XAttribute("total", dtN3.Tables[0].Rows[k]["SALDO"].ToString()));
                                    }
                                    else
                                    {
                                        cuenta = new XElement("cuenta",
                                                        new XAttribute("codigo", dtN3.Tables[0].Rows[k]["CODIGOM"].ToString()),
                                                        new XAttribute("nombre", dtN3.Tables[0].Rows[k]["NOMBRE"].ToString()));
                                    }

                                    //dtN4 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from TEMP_B11 where nivel = 4 and substr(codigom,1,4)= '" + CodCuenta + "'", out sError));
                                    dtN4 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select NIVEL,CODIGOM,NOMBRE,TRIM(TO_CHAR(SALDO,'099999999999999.99')) SALDO , REPORTA from TEMP_B11 where nivel = 4 and substr(codigom,1,4)= '" + CodCuenta + "' ORDER BY NIVEL,CODIGOM", out sError));
                                    if (sError.Length != 0)
                                    {
                                        OKMessageBox1.ShowMessage("NIVEL 4 : " + sError);
                                        return;
                                    }

                                    XElement subcuenta = null;
                                    for (int l = 0; l < dtN4.Tables[0].Rows.Count; l++)
                                    {
                                        sReportaTotal = dtN4.Tables[0].Rows[l]["REPORTA"].ToString();
                                        if (sReportaTotal == "S")
                                        {
                                            subcuenta = new XElement("subcuenta",
                                                         new XAttribute("codigo", dtN4.Tables[0].Rows[l]["CODIGOM"].ToString()),
                                                         new XAttribute("nombre", dtN4.Tables[0].Rows[l]["NOMBRE"].ToString()),
                                                         new XAttribute("total", dtN4.Tables[0].Rows[l]["SALDO"].ToString()));
                                        }
                                        else
                                        {
                                            subcuenta = new XElement("subcuenta",
                                                            new XAttribute("codigo", dtN4.Tables[0].Rows[l]["CODIGOM"].ToString()),
                                                            new XAttribute("nombre", dtN4.Tables[0].Rows[l]["NOMBRE"].ToString()));
                                        }
                                        cuenta.Add(subcuenta);//agregamos la subcuenta a la cueta                                     
                                    }
                                    grupo.Add(cuenta);//agregamos la cuenta al grupo
                                }
                            }
                            elemento.Add(grupo);//agregamos el grupo al alemento
                        }
                    }
                    cabecera.Add(elemento);//agregamos el elemento a la cabecera
                }
            }

            cabecera.WriteTo(writerxml);//aqui se escribe el archi XML
            writerxml.Close();

            //clase para sacar el codigo hash del archi XML
            Checksum chk = new Checksum();
            string cod_hash = chk.CalculateFileHash(rutazip, Algorithm.MD5);

            FileStream outstream = new FileStream(md5, FileMode.OpenOrCreate, FileAccess.Write);
            StreamWriter writer1 = new StreamWriter(outstream);
            writer1.WriteLine(cod_hash);
            writer1.Close();

            //string cod_hash = (new clsMD5()).CalculateFileHash(rutazip, clsMD5.Algorithm.MD5);
            //FileStream outstream = new FileStream(md5, FileMode.OpenOrCreate, FileAccess.Write);
            //StreamWriter writer1 = new StreamWriter(outstream);
            //writer1.WriteLine(cod_hash);
            //writer1.Close();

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
            OKMessageBox1.ShowMessage("XML : " + ex);
        }
    }

    void GenerarArchivoXML_B13()
    {
        lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
        lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
        lblAnio.Text = txtFechaFinal.Text.Substring(6);

        try
        {
            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_Balances_b13("1", "999999999", txtFechaInicial.Text, txtFechaFinal.Text, "8", lblAnio.Text, "1", "", "3", "SERVER", out sPvError, out sError);//txtFechaInicial.Text, txtFechaFinal.Text
            if (sPvError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sPvError, "ATENCIÓN");
                return;
            }
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage("Error..." + sError, "ATENCIÓN");
                return;
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
            return;
        }


        string ruta, rutaPrin, rutazip, md5;
        try
        {
            string CodElemento, CodGrupo, CodCuenta ,sReportaTotal;

            ZipFile zip = new ZipFile();

            rutaPrin = @"C:\ReportesEstructuraBalances";
            Directory.CreateDirectory(rutaPrin);

            DataSet dt1 = new DataSet();

            DataSet dtN1 = new DataSet();
            DataSet dtN2 = new DataSet();
            DataSet dtN3 = new DataSet();
            DataSet dtN4 = new DataSet();
            //
            //dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from temp_cab_b11", out sError));            
            dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select CODIGO_ESTRUC, RUC, FECHA_CORTE, TOTAL_REG, TO_CHAR(VALOR,'099999999999999.99') VALOR from TEMP_CAB_B13", out sError));
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage("ERROR CABECERA..." + sError);
                return;
            }

            ruta = @"" + rutaPrin + "\\" + dt1.Tables[0].Rows[0]["CODIGO_ESTRUC"] + "_" + dt1.Tables[0].Rows[0]["RUC"].ToString() + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text;//NOMBRE DE LA CARPETA

            //md5 = @"" + rutaPrin + "\\" + dt1.Tables[0].Rows[0]["CODIGO_ESTRUC"] + "_" + dt1.Tables[0].Rows[0]["RUC"].ToString() + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + "-" + "hash" + ".txt";//NOMBRE DEL ARCHIVO TXT

            md5 = @"" + ruta + "\\" + dt1.Tables[0].Rows[0]["CODIGO_ESTRUC"] + "_" + dt1.Tables[0].Rows[0]["RUC"].ToString() + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + "-" + "hash" + ".txt";//Nombre de archivo txt en cual se escribe el codigo hash del archivo XML

            Directory.CreateDirectory(ruta);//creamos el directorio el cual contendra el archivo XML y el archivo txt con el codigo HASH

            /*INICIO DEL ACHIVO  XML*/
            rutazip = ruta + "\\" + dt1.Tables[0].Rows[0]["CODIGO_ESTRUC"].ToString() + "_" + dt1.Tables[0].Rows[0]["RUC"].ToString() + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml";//RUTA PARA AGREGAR AL ARCHIVO ZIP es la misma del archi XML
            FileStream myFileStream = new FileStream(ruta + "\\" + dt1.Tables[0].Rows[0]["CODIGO_ESTRUC"].ToString() + "_" + dt1.Tables[0].Rows[0]["RUC"].ToString() + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml", FileMode.Create);

            XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

            writerxml.WriteStartDocument();
            //CABECERA DEL ARCHIVO XML
            XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
            XElement cabecera = new XElement("balance",
                                new XAttribute("estructura", dt1.Tables[0].Rows[0]["CODIGO_ESTRUC"].ToString()),
                                new XAttribute("rucEntidad", dt1.Tables[0].Rows[0]["RUC"].ToString()),
                                //new XAttribute("fechaCorte", lblAnio.Text + "-" + lblMes.Text + "-" + lblDia.Text ),
                                new XAttribute("fechaCorte", Convert.ToDateTime(dt1.Tables[0].Rows[0]["FECHA_CORTE"].ToString()).ToString("dd/MM/yyyy")),
                                new XAttribute("numRegistro", dt1.Tables[0].Rows[0]["TOTAL_REG"].ToString()),
                                new XAttribute("valorCuadre", dt1.Tables[0].Rows[0]["VALOR"].ToString()),
                                new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                                new XAttribute(n1 + "schemaLocation", "http://www.seps.gob.ec/balances src/balance.xsd"),
                                new XAttribute(XNamespace.None + "xmlns", "http://www.seps.gob.ec/balances"));
            //
            //dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from TEMP_B11  where nivel=1 ORDER BY NIVEL,CODIGOM", out sError));
            dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select NIVEL,CODIGOM,NOMBRE,TRIM(TO_CHAR(SALDO,'099999999999999.99')) SALDO from TEMP_B13  where nivel=1 ORDER BY NIVEL,CODIGOM", out sError));
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage("NIVEL 1 : " + sError);
                return;
            }

            //AGREGAMOS EL PRIMER NIVEL A LA CABECERA---elemento
            for (int i = 0; i < dtN1.Tables[0].Rows.Count; i++)
            {
                CodElemento = dtN1.Tables[0].Rows[i]["CODIGOM"].ToString();

                if (CodElemento.Length != 0)
                {
                    XElement elemento = new XElement("elemento",
                                        new XAttribute("codigo", dtN1.Tables[0].Rows[i]["CODIGOM"].ToString()),
                                        new XAttribute("nombre", dtN1.Tables[0].Rows[i]["NOMBRE"].ToString()),
                                        new XAttribute("total", dtN1.Tables[0].Rows[i]["SALDO"].ToString()));

                    //dtN2 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from TEMP_B11 where nivel = 2 and substr(codigom,1,1)= '"+CodElemento+"'", out sError));
                    dtN2 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select NIVEL,CODIGOM,NOMBRE, TRIM(TO_CHAR(SALDO,'099999999999999.99')) SALDO , REPORTA from TEMP_B13 where nivel = 2 and substr(codigom,1,1)= '" + CodElemento + "' ORDER BY NIVEL,CODIGOM", out sError));
                    if (sError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage("NIVEL 2 : " + sError);
                        return;
                    }

                    for (int j = 0; j < dtN2.Tables[0].Rows.Count; j++)
                    {
                        CodGrupo = dtN2.Tables[0].Rows[j]["CODIGOM"].ToString();
                        if (CodGrupo.Length != 0)
                        {
                            XElement grupo = new XElement("grupo",
                                             new XAttribute("codigo", dtN2.Tables[0].Rows[j]["CODIGOM"].ToString()),
                                             new XAttribute("nombre", dtN2.Tables[0].Rows[j]["NOMBRE"].ToString()),
                                             new XAttribute("total", dtN2.Tables[0].Rows[j]["SALDO"].ToString()));


                            //dtN3 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from TEMP_B11 where nivel = 3 and substr(codigom,1,2)= '" + CodGrupo + "'", out sError));
                            dtN3 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select NIVEL,CODIGOM,NOMBRE, TRIM(TO_CHAR(SALDO,'099999999999999.99')) SALDO , REPORTA from TEMP_B13 where nivel = 3 and substr(codigom,1,2)= '" + CodGrupo + "' ORDER BY NIVEL,CODIGOM", out sError));
                            if (sError.Length != 0)
                            {
                                OKMessageBox1.ShowMessage("NIVEL 3 : " + sError);
                                return;
                            }

                            XElement cuenta = null;
                            for (int k = 0; k < dtN3.Tables[0].Rows.Count; k++)
                            {
                                CodCuenta = dtN3.Tables[0].Rows[k]["CODIGOM"].ToString();
                                if (CodCuenta.Length != 0)
                                {
                                    sReportaTotal = dtN3.Tables[0].Rows[k]["REPORTA"].ToString();
                                    if (sReportaTotal == "S")
                                    {
                                         cuenta = new XElement("cuenta",
                                                          new XAttribute("codigo", dtN3.Tables[0].Rows[k]["CODIGOM"].ToString()),
                                                          new XAttribute("nombre", dtN3.Tables[0].Rows[k]["NOMBRE"].ToString()),
                                                          new XAttribute("total", dtN3.Tables[0].Rows[k]["SALDO"].ToString()));
                                    }else
                                    {
                                         cuenta = new XElement("cuenta",
                                                         new XAttribute("codigo", dtN3.Tables[0].Rows[k]["CODIGOM"].ToString()),
                                                         new XAttribute("nombre", dtN3.Tables[0].Rows[k]["NOMBRE"].ToString()));
                                    }

                                    //dtN4 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from TEMP_B11 where nivel = 4 and substr(codigom,1,4)= '" + CodCuenta + "'", out sError));
                                    dtN4 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select NIVEL,CODIGOM,NOMBRE,TRIM(TO_CHAR(SALDO,'099999999999999.99')) SALDO , REPORTA from TEMP_B13 where nivel = 4 and substr(codigom,1,4)= '" + CodCuenta + "' ORDER BY NIVEL,CODIGOM", out sError));
                                    if (sError.Length != 0)
                                    {
                                        OKMessageBox1.ShowMessage("NIVEL 4 : " + sError);
                                        return;
                                    }

                                    XElement subcuenta=null;
                                    for (int l = 0; l < dtN4.Tables[0].Rows.Count; l++)
                                    {
                                        sReportaTotal = dtN4.Tables[0].Rows[l]["REPORTA"].ToString();
                                        if (sReportaTotal == "S")
                                        { 
                                             subcuenta = new XElement("subcuenta",
                                                             new XAttribute("codigo", dtN4.Tables[0].Rows[l]["CODIGOM"].ToString()),
                                                             new XAttribute("nombre", dtN4.Tables[0].Rows[l]["NOMBRE"].ToString()),
                                                             new XAttribute("total", dtN4.Tables[0].Rows[l]["SALDO"].ToString()));
                                        }else
                                        {
                                             subcuenta = new XElement("subcuenta",
                                                             new XAttribute("codigo", dtN4.Tables[0].Rows[l]["CODIGOM"].ToString()),
                                                             new XAttribute("nombre", dtN4.Tables[0].Rows[l]["NOMBRE"].ToString()));
                                        }
                                        cuenta.Add(subcuenta);//agregamos la subcuenta a la cueta                                     
                                    }
                                    grupo.Add(cuenta);//agregamos la cuenta al grupo
                                }
                            }
                            elemento.Add(grupo);//agregamos el grupo al alemento
                        }
                    }
                    cabecera.Add(elemento);//agregamos el elemento a la cabecera
                }
            }

            cabecera.WriteTo(writerxml);//aqui se escribe el archi XML
            writerxml.Close();

            //clase para sacar el codigo hash del archi XML
            Checksum chk = new Checksum();
            string cod_hash = chk.CalculateFileHash(rutazip, Algorithm.MD5);

            FileStream outstream = new FileStream(md5, FileMode.OpenOrCreate, FileAccess.Write);
            StreamWriter writer1 = new StreamWriter(outstream);
            writer1.WriteLine(cod_hash);
            writer1.Close();

            //string cod_hash = (new clsMD5()).CalculateFileHash(rutazip, clsMD5.Algorithm.MD5);
            //FileStream outstream = new FileStream(md5, FileMode.OpenOrCreate, FileAccess.Write);
            //StreamWriter writer1 = new StreamWriter(outstream);
            //writer1.WriteLine(cod_hash);
            //writer1.Close();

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
            OKMessageBox1.ShowMessage("XML : " + ex);
        }
    }

    void GenerarExcel()
    {
        string FechaInicial, FechaFinal;

        //FechaInicial = Convert.ToDateTime(txtFechaInicial.Text.ToString()).ToShortDateString();
        //FechaFinal = Convert.ToDateTime(txtFechaFinal.Text.ToString()).ToShortDateString();

        lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
        lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
        lblAnio.Text = txtFechaFinal.Text.Substring(6);

        try
        {
            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_Balances("1", "999999999", txtFechaInicial.Text, txtFechaFinal.Text, "8", lblAnio.Text, "1", "", "3", "SERVER", out sPvMensaje, out sPvError, out sError);//txtFechaInicial.Text, txtFechaFinal.Text
            
            if (sPvMensaje.Length != 0)
            {
                OKMessageBox1.ShowMessage(sPvMensaje, "INFORMACION");
            }

            if (sPvError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sPvError, "ATENCIÓN");
                return;
            }
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage("Error..." + sError, "ATENCIÓN");
                return;
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
            return;
        }


        string rutaPrin;
        try
        {
          
            string a1, a2, a3, a4;
            ZipFile zipArchivos = new ZipFile();

            DataSet dt1 = new DataSet();

            DataSet dt2 = new DataSet();

            dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from temp_cab_b11", out sError));
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage("ERROR CABECERA..." + sError);
                return;
            }

            dt2 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM TEMP_B11 ORDER BY 2,1", out sError));
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage("ERROR DETALLE..." + sError);
                return;
            }


            rutaPrin = @"C:\ReportesEstructuraBalances";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivosExcel";
            Directory.CreateDirectory(subruta);

            var wbCabecera = new XLWorkbook();
            wbCabecera.Worksheets.Add(dt1.Tables[0]);
            a1 = subruta + "\\Cabecera.xlsx";
            wbCabecera.SaveAs(subruta + "\\Cabecera.xlsx");

            var wbDetalle = new XLWorkbook();
            wbDetalle.Worksheets.Add(dt2.Tables[0]);
            a2 = subruta + "\\Detalle.xlsx";
            wbDetalle.SaveAs(subruta + "\\Detalle.xlsx");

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
            OKMessageBox1.ShowMessage("" + ex);
        }
    }
    void GenerarExcel_B13()
    {
        string FechaInicial, FechaFinal;

       

        lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
        lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
        lblAnio.Text = txtFechaFinal.Text.Substring(6);

        try
        {
            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_Balances_b13("1", "999999999", txtFechaInicial.Text, txtFechaFinal.Text, "8", lblAnio.Text, "1", "", "3", "SERVER", out sPvError, out sError);//txtFechaInicial.Text, txtFechaFinal.Text
            if (sPvError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sPvError, "ATENCIÓN");
                return;
            }
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage("Error..." + sError, "ATENCIÓN");
                return;
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
            return;
        }


        string rutaPrin;
        try
        {

            string a1, a2, a3, a4;
            ZipFile zipArchivos = new ZipFile();

            DataSet dt1 = new DataSet();

            DataSet dt2 = new DataSet();

            dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from TEMP_CAB_B13", out sError));
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage("ERROR CABECERA..." + sError);
                return;
            }

            dt2 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM TEMP_B13 ORDER BY 2,1", out sError));
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage("ERROR DETALLE..." + sError);
                return;
            }


            rutaPrin = @"C:\ReportesEstructuraBalances";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivosExcel";
            Directory.CreateDirectory(subruta);

            var wbCabecera = new XLWorkbook();
            wbCabecera.Worksheets.Add(dt1.Tables[0]);
            a1 = subruta + "\\Cabecera.xlsx";
            wbCabecera.SaveAs(subruta + "\\Cabecera.xlsx");

            var wbDetalle = new XLWorkbook();
            wbDetalle.Worksheets.Add(dt2.Tables[0]);
            a2 = subruta + "\\Detalle.xlsx";
            wbDetalle.SaveAs(subruta + "\\Detalle.xlsx");

            zipArchivos.AddFile(a1, "");
            zipArchivos.AddFile(a2, "");

            zipArchivos.Save(subruta + "_B13.zip");


            if (Directory.Exists(subruta))
            {
                Directory.Delete(subruta, true);
            }
            Response.Redirect("~/printxls.aspx?archivo=" + subruta + "_B13.zip");
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }
    protected void btnGenerarZip_Click(object sender, EventArgs e)
    {
        if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
        {
            if(ddlCodEstructura.SelectedValue=="B11")
            { 
            GenerarArchivoXML();
            }
            if (ddlCodEstructura.SelectedValue == "B13")
            {
                GenerarArchivoXML_B13();
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y Fecha Final...");
        }
    }
    protected void btnExcel_Click(object sender, EventArgs e)
    {
        if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
        {
            if (ddlCodEstructura.SelectedValue == "B11")
            {
                GenerarExcel();
            }
            if (ddlCodEstructura.SelectedValue == "B13")
            {
                GenerarExcel_B13();
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y Fecha Final...");
            }
        }
    }



    protected void ddlCodEstructura_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodEstructura.Text = ddlCodEstructura.SelectedValue;

        txtFechaInicial.Text = "01/01/" + System.DateTime.Now.Year;

        if (ddlCodEstructura.SelectedValue == "B11")//REPORTE MENSUAL
        {
            string DF;
            DF = System.DateTime.DaysInMonth(System.DateTime.Now.Year, System.DateTime.Now.Month).ToString();

            txtFechaInicial.Text = "01/" + System.DateTime.Now.ToString("MM") + "/" + System.DateTime.Now.Year;
         }

        if (ddlCodEstructura.SelectedValue == "B13")//REPORTE DIARIO
        {
            txtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");            
        }
    }
}