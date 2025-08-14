using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDatosGeneradorReportes;
using Ionic.Zip;
using System.IO;
using ClosedXML.Excel;
using CapaDeValidacion;

public partial class ReporteProductosFinancieros : System.Web.UI.Page
{
    /********************************/
    /*****Autor: Walter Acevedo*****/
    /******************************/
    string sError, sPvError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ReporteProductosFinancieros";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        if (!IsPostBack)
        {
            //txtFechaInicial.Text = "01/01/1900";
        }
    }

    void GenerarZip(string sestado)
    {
        string sCodMes, sMes = "", sFecha = "", sCodigo = "", sNumReg, sTrimestre = "", sNumTri = "";
        try
        {

            sCodMes = System.DateTime.Now.ToString("MM");

            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);

            try
            {



                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteProductosFinancieros(txtFechaInicial.Text, txtFechaFinal.Text, sestado, out sPvError, out sError);
                if ((sError.Length != 0) && (sPvError.Length != 0))
                {
                    //OKMessageBox1.ShowMessage(sError, "ERROR : GENERAR DATOS" +sPvError);
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR DATOS" + sPvError, sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR DATOS" + sPvError);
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR DATOS");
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


                //2 ACTIALIZACION 
                // DataSet ds = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TO_CHAR(FECHA,'DD/MM/YYYY')FECHA, CODIGO , TOTAL , TRIMESTRE from TEMP_CAB_BC_PROD_FINAN", out sError));

                //3 ACTUALIZACION ENERO 2017 VERSION 1
                DataSet ds = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TO_CHAR(FECHA,'DD/MM/YYYY')FECHA, CODIGO , TOTAL , TRIMESTRE from TEMP_CAB_BC_PROD_FINAN", out sError));
                if (sError.Length == 0)
                {
                    sFecha = ds.Tables[0].Rows[0]["FECHA"].ToString();
                    sCodigo = ds.Tables[0].Rows[0]["CODIGO"].ToString();
                    sNumReg = ds.Tables[0].Rows[0]["TOTAL"].ToString();
                    sTrimestre = ds.Tables[0].Rows[0]["TRIMESTRE"].ToString();

                    // SE COMENTA CAMBIO RESOLUCION MARZO 2019
                    if (sTrimestre == "01")
                    {
                        sNumTri = "T";
                    }
                    if (sTrimestre == "02")
                    {
                        sNumTri = "TT";
                    }
                    if (sTrimestre == "03")
                    {
                        sNumTri = "TTT";
                    }
                    if (sTrimestre == "04")
                    {
                        sNumTri = "TTTT";
                    }
                    if (sTrimestre == "05")
                    {
                        sNumTri = "";
                    }

                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS CABECERA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS CABECERA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS CABECERA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS CABECERA");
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
                string ruta, rutaPrin, rutazip1, rutazip2, NumReg, rutazip3;
                ZipFile zip = new ZipFile();

                rutaPrin = @"C:\ReportePodFinancieros(BC)";
                Directory.CreateDirectory(rutaPrin);

                DataSet dt0 = new DataSet();
                DataSet dt1 = new DataSet();

                DataTable dt = new DataTable();

                ruta = @"" + rutaPrin + "\\TINS" + sCodigo + sTrimestre + lblAnio.Text;
                Directory.CreateDirectory(ruta);

                rutazip1 = @"" + ruta + "\\" + "PDAA" + sCodigo + lblAnio.Text + ".txt";//CANALES DE ATENCION

                rutazip2 = @"" + ruta + "\\" + "PFS" + sNumTri + sCodigo + lblAnio.Text + ".txt";// PRODUCTOS FINANCIEROS TRIMESTRAL


                rutazip3 = @"" + ruta + "\\" + "PFA" + sNumTri + sCodigo + lblAnio.Text + ".txt";//PRODUCTOS FINANCIEROS ANUAL

                #region canales de atencion
                try
                {
                    if (sTrimestre == "04")
                    {
                        //select PROVINCIA, CANTON, MATRIZ, SUCURSAL, AGENCIA, VENTANILLA, CAJEROS, CORRESPONSALES , OTROS ,TOTAL from temp_rep_bc_prod_fin_pda
                        //canales de atension
                        dt0 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT PROVINCIA,CANTON,MATRIZ,SUCURSAL,AGENCIA,VENTANILLA,CAJEROS_AUTO_PROPIOS,CAJEROS_AUTO_OTR_ENTIDADES,CORRESPONSALE,OTROS,TOTAL FROM  temp_rep_bc_prod_fin_pda", out sError));
                        if (sError.Length == 0)
                        {
                            if (dt0.Tables[0].Rows.Count != 0)
                            {
                                dt = dt0.Tables[0];
                                NumReg = dt.Rows.Count.ToString();

                                StreamWriter objWrite = new StreamWriter(@"" + ruta + "\\" + "PDAA" + sCodigo + lblAnio.Text + ".txt");
                                objWrite.WriteLine(sFecha + "\t" + sCodigo + "\t" + NumReg);

                                int i = 0;
                                foreach (DataRow dr in dt.Rows)
                                {
                                    i++;
                                    string sLinea = "", linea = "";
                                    foreach (DataColumn dc in dt.Columns)
                                    {
                                        sLinea += dr[dc].ToString().Trim() + "\t";// + 
                                    }

                                    if (i != int.Parse(NumReg))
                                    {
                                        linea = sLinea.Substring(0, sLinea.Length - 1);
                                        objWrite.WriteLine(linea);
                                    }
                                    else
                                    {
                                        linea = sLinea.Substring(0, sLinea.Length - 1);
                                        objWrite.Write(linea);
                                    }
                                }
                                objWrite.Close();
                                zip.AddFile(rutazip1, "");
                            }
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR DATOS (CANALES DE ATENCION)");
                            return;
                        }
                    }
                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage("" + ex, "Exception : CARGAR DATOS (CANALES DE ATENCION)");
                    return;
                }
                #endregion

                try
                {
                    if (sestado == "TRIMESTRAL")
                    {
                        //SELECT FECHA, PROVINCIA, CANTON,  CEDULA, TIPO_CLIENTE, EDAD, TOT_CUENTAS, TOT_CUENTAS_NUEVAS, TOT_CUEN_INACTIVAS, CUEN_NUE_DEP_AHORRO, CUEN_INAC_DEP_AHORRO, CUEN_NUE_CUEN_CORRIENTE, CUEN_INAC_CUEN_CORRIENTE, CUEN_NUE_DEP_PLAZO, TARJ_DEBITO1, TARJ_DEBITO2, TARJ_CREDITO FROM TEMP_REP_BC_PROD_FIN
                        //dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql(" SELECT TO_CHAR(FECHA,'dd/MM/yyyy') FECHA ,PROVINCIA,CANTON,CEDULA,TIPO_CLIENTE,EDAD,GENERO,TOT_CUENTAS,CUEN_ACTIVAS,CUEN_INACTIVAS,CUEN_ACT_DEP,CUEN_INAC_DEP,CUENTA_PLAZO_ACT,CUEN_ACT_CORRTE,CUEN_INAC_CORRTE,TARJ_DEBITO1, TARJ_DEBITO2,TARJ_CREDITO FROM TEMP_REP_BC_PROD_FIN", out sError));
                        //PRODUCTOS FINANCIEROS JUNIO 2017
                        dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT TO_CHAR(FECHA,'dd/MM/yyyy') FECHA ,PROVINCIA,CANTON,CEDULA,TIPO_CLIENTE,EDAD,GENERO,TOT_CUENTAS,CUEN_ACTIVAS, CUEN_INACTIVAS, CUEN_ACT_DEP, CUEN_INAC_DEP, CUEN_ACT_CTAS_CORR, CUEN_ACT_CTAS_INACORR, CUENTA_PLAZO_ACT, CUEN_BASICAS, NRO_CREDITOS , TARJ_DEBITO1, TARJ_CREDITO FROM TEMP_REP_BC_PROD_FIN", out sError));
                        if (sError.Length == 0)
                        {
                            if (dt1.Tables[0].Rows.Count != 0)
                            {
                                dt = dt1.Tables[0];
                                NumReg = null;
                                NumReg = dt.Rows.Count.ToString();


                                StreamWriter objWrite = new StreamWriter(@"" + ruta + "\\" + "PFS" + sNumTri + sCodigo + lblAnio.Text + ".txt");

                                objWrite.WriteLine(sFecha + "\t" + sCodigo + "\t" + NumReg);

                                int i = 0;
                                foreach (DataRow dr in dt.Rows)
                                {
                                    i++;
                                    string sLinea = "", linea = "";
                                    foreach (DataColumn dc in dt.Columns)
                                    {
                                        sLinea += dr[dc].ToString().Trim() + "\t";// + 
                                    }

                                    if (i != int.Parse(NumReg))
                                    {
                                        linea = sLinea.Substring(0, sLinea.Length - 1);
                                        objWrite.WriteLine(linea);
                                    }
                                    else
                                    {
                                        linea = sLinea.Substring(0, sLinea.Length - 1);
                                        objWrite.Write(linea);
                                    }
                                }
                                objWrite.Close();
                                zip.AddFile(rutazip2, "");
                            }
                        }
                        else
                        {

                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS (PRODUCTOS FINANCIEROS)", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS (PRODUCTOS FINANCIEROS)");
                                return;
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                return;
                            }
                        }
                    }
                    if (sestado == "ANUAL")
                    {

                        dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT TO_CHAR(FECHA,'dd/MM/yyyy') FECHA ,PROVINCIA,CANTON,CEDULA,TIPO_CLIENTE,EDAD,GENERO,TOT_CUENTAS,CUEN_ACTIVAS, CUEN_INACTIVAS, CUEN_ACT_DEP, CUEN_INAC_DEP, CUEN_ACT_CTAS_CORR, CUEN_ACT_CTAS_INACORR, CUENTA_PLAZO_ACT, CUEN_BASICAS, NRO_CREDITOS , TARJ_DEBITO1, TARJ_CREDITO FROM TEMP_REP_BC_PROD_FIN", out sError));


                        if (sError.Length == 0)
                        {
                            if (dt1.Tables[0].Rows.Count != 0)
                            {
                                dt = dt1.Tables[0];
                                NumReg = null;
                                NumReg = dt.Rows.Count.ToString();

                                StreamWriter objWrite = new StreamWriter(@"" + ruta + "\\" + "PFA" + sNumTri + sCodigo + lblAnio.Text + ".txt");
                                objWrite.WriteLine(sFecha + "\t" + sCodigo + "\t" + NumReg);

                                int i = 0;
                                foreach (DataRow dr in dt.Rows)
                                {
                                    i++;
                                    string sLinea = "", linea = "";
                                    foreach (DataColumn dc in dt.Columns)
                                    {
                                        sLinea += dr[dc].ToString().Trim() + "\t";// + 
                                    }

                                    if (i != int.Parse(NumReg))
                                    {
                                        linea = sLinea.Substring(0, sLinea.Length - 1);
                                        objWrite.WriteLine(linea);
                                    }
                                    else
                                    {
                                        linea = sLinea.Substring(0, sLinea.Length - 1);
                                        objWrite.Write(linea);
                                    }
                                }
                                objWrite.Close();

                                zip.AddFile(rutazip3, "");
                            }
                        }
                        else
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS (PRODUCTOS FINANCIEROS) ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS (PRODUCTOS FINANCIEROS) ");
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
                catch (Exception ex)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS (PRODUCTOS FINANCIEROS) ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS (PRODUCTOS FINANCIEROS) ");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                zip.Save(ruta + ".zip");

                if (Directory.Exists(ruta))
                {
                    Directory.Delete(ruta, true);
                }
                Response.Redirect("~/printxls.aspx?archivo=" + ruta + ".zip");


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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO ZIP", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO ZIP");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GenerarZip2(string sestado)
    {
        string sCodMes, sMes = "", sFecha = "", sCodigo = "", sNumReg, sTrimestre = "", sNumTri = "";
        try
        {

            sCodMes = System.DateTime.Now.ToString("MM");

            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);

            try
            {



                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteProductosFinancierosv2(txtFechaInicial.Text, txtFechaFinal.Text, sestado, out sPvError, out sError);
                if ((sError.Length != 0) && (sPvError.Length != 0))
                {
                    // OKMessageBox1.ShowMessage(sError, "ERROR : GENERAR DATOS" + sPvError);
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR DATOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR DATOS");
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


                //2 ACTIALIZACION 
                // DataSet ds = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TO_CHAR(FECHA,'DD/MM/YYYY')FECHA, CODIGO , TOTAL , TRIMESTRE from TEMP_CAB_BC_PROD_FINAN", out sError));

                //3 ACTUALIZACION ENERO 2017 VERSION 1
                DataSet ds = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TO_CHAR(FECHA,'DD/MM/YYYY')FECHA, CODIGO , TOTAL , TRIMESTRE from TEMP_CAB_BC_PROD_FINAN", out sError));
                if (sError.Length == 0)
                {
                    sFecha = ds.Tables[0].Rows[0]["FECHA"].ToString();
                    sCodigo = ds.Tables[0].Rows[0]["CODIGO"].ToString();
                    sNumReg = ds.Tables[0].Rows[0]["TOTAL"].ToString();
                    sTrimestre = ds.Tables[0].Rows[0]["TRIMESTRE"].ToString();
                    //if (sTrimestre == "01")
                    //{
                    //    sNumTri = "T";
                    //}
                    //if (sTrimestre == "02")
                    //{
                    //    sNumTri = "TT";
                    //}
                    //if (sTrimestre == "03")
                    //{
                    //    sNumTri = "TTT";
                    //}
                    //if (sTrimestre == "04")
                    //{
                    //    sNumTri = "TTTT";
                    //}
                    //if (sTrimestre == "05")
                    //{
                    //    sNumTri = "";
                    //}
                    // SE COMENTA CAMBIO RESOLUCION MARZO 2019
                    if (sTrimestre == "01")
                    {
                        sNumTri = "01";
                    }
                    if (sTrimestre == "02")
                    {
                        sNumTri = "02";
                    }
                    if (sTrimestre == "03")
                    {
                        sNumTri = "03";
                    }
                    if (sTrimestre == "04")
                    {
                        sNumTri = "04";
                    }
                    if (sTrimestre == "05")
                    {
                        sNumTri = "";
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS CABECERA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS CABECERA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS CABECERA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS CABECERA");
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
                string ruta, rutaPrin, rutazip1, rutazip2, NumReg, rutazip3;
                ZipFile zip = new ZipFile();

                rutaPrin = @"C:\ReportePodFinancieros(BC)";
                Directory.CreateDirectory(rutaPrin);

                DataSet dt0 = new DataSet();
                DataSet dt1 = new DataSet();

                DataTable dt = new DataTable();

                ruta = @"" + rutaPrin + "\\TINS" + sCodigo + sTrimestre + lblAnio.Text;
                Directory.CreateDirectory(ruta);

                rutazip1 = @"" + ruta + "\\" + "PDAA" + sCodigo + lblAnio.Text + ".txt";//CANALES DE ATENCION
                                                                                        //rutazip2 = @"" + ruta + "\\" + "PFT" + sNumTri + sCodigo + lblAnio.Text + ".txt";// PRODUCTOS FINANCIEROS TRIMESTRAL
                                                                                        //CAMBIO MANUAL MARZO 2019
                rutazip2 = @"" + ruta + "\\" + "PFT" + sCodigo + sNumTri + lblAnio.Text + ".txt";// PRODUCTOS FINANCIEROS TRIMESTRAL

                rutazip3 = @"" + ruta + "\\" + "PFA" + sNumTri + sCodigo + lblAnio.Text + ".txt";//PRODUCTOS FINANCIEROS ANUAL

                #region canales de atencion
                try
                {
                    if (sTrimestre == "04")
                    {
                        //select PROVINCIA, CANTON, MATRIZ, SUCURSAL, AGENCIA, VENTANILLA, CAJEROS, CORRESPONSALES , OTROS ,TOTAL from temp_rep_bc_prod_fin_pda
                        //canales de atension
                        dt0 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT PROVINCIA,CANTON,MATRIZ,SUCURSAL,AGENCIA,VENTANILLA,CAJEROS_AUTO_PROPIOS,CAJEROS_AUTO_OTR_ENTIDADES,CORRESPONSALE,OTROS,TOTAL FROM  temp_rep_bc_prod_fin_pda", out sError));
                        if (sError.Length == 0)
                        {
                            if (dt0.Tables[0].Rows.Count != 0)
                            {
                                dt = dt0.Tables[0];
                                NumReg = dt.Rows.Count.ToString();

                                StreamWriter objWrite = new StreamWriter(@"" + ruta + "\\" + "PDAA" + sCodigo + lblAnio.Text + ".txt");
                                objWrite.WriteLine(sFecha + "\t" + sCodigo + "\t" + NumReg);

                                int i = 0;
                                foreach (DataRow dr in dt.Rows)
                                {
                                    i++;
                                    string sLinea = "", linea = "";
                                    foreach (DataColumn dc in dt.Columns)
                                    {
                                        sLinea += dr[dc].ToString().Trim() + "\t";// + 
                                    }

                                    if (i != int.Parse(NumReg))
                                    {
                                        linea = sLinea.Substring(0, sLinea.Length - 1);
                                        objWrite.WriteLine(linea);
                                    }
                                    else
                                    {
                                        linea = sLinea.Substring(0, sLinea.Length - 1);
                                        objWrite.Write(linea);
                                    }
                                }
                                objWrite.Close();
                                zip.AddFile(rutazip1, "");
                            }
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR DATOS (CANALES DE ATENCION)");
                            return;
                        }
                    }
                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage("" + ex, "Exception : CARGAR DATOS (CANALES DE ATENCION)");
                    return;
                }
                #endregion

                try
                {
                    if (sestado == "TRIMESTRAL")
                    {
                        //SELECT FECHA, PROVINCIA, CANTON,  CEDULA, TIPO_CLIENTE, EDAD, TOT_CUENTAS, TOT_CUENTAS_NUEVAS, TOT_CUEN_INACTIVAS, CUEN_NUE_DEP_AHORRO, CUEN_INAC_DEP_AHORRO, CUEN_NUE_CUEN_CORRIENTE, CUEN_INAC_CUEN_CORRIENTE, CUEN_NUE_DEP_PLAZO, TARJ_DEBITO1, TARJ_DEBITO2, TARJ_CREDITO FROM TEMP_REP_BC_PROD_FIN
                        //dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql(" SELECT TO_CHAR(FECHA,'dd/MM/yyyy') FECHA ,PROVINCIA,CANTON,CEDULA,TIPO_CLIENTE,EDAD,GENERO,TOT_CUENTAS,CUEN_ACTIVAS,CUEN_INACTIVAS,CUEN_ACT_DEP,CUEN_INAC_DEP,CUENTA_PLAZO_ACT,CUEN_ACT_CORRTE,CUEN_INAC_CORRTE,TARJ_DEBITO1, TARJ_DEBITO2,TARJ_CREDITO FROM TEMP_REP_BC_PROD_FIN", out sError));
                        //PRODUCTOS FINANCIEROS JUNIO 2017
                        //dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT TO_CHAR(FECHA,'dd/MM/yyyy') FECHA ,PROVINCIA,CANTON,CEDULA,TIPO_CLIENTE,EDAD,GENERO,TOT_CUENTAS,CUEN_ACTIVAS, CUEN_INACTIVAS, CUEN_ACT_DEP, CUEN_INAC_DEP, CUEN_ACT_CTAS_CORR, CUEN_ACT_CTAS_INACORR, CUENTA_PLAZO_ACT, CUEN_BASICAS, NRO_CREDITOS , TARJ_DEBITO1, TARJ_CREDITO FROM TEMP_REP_BC_PROD_FIN", out sError));
                        //PRODUCTO FINANCIEROS MARZO 2019
                        dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT TO_CHAR(FECHA,'dd/MM/yyyy') FECHA ,PROVINCIA,CANTON,CEDULA,TIPO_CLIENTE,EDAD,GENERO,TOT_CUENTAS,CUEN_ACTIVAS, CUEN_INACTIVAS, CUEN_ACT_DEP, CUEN_INAC_DEP, CUEN_ACT_CTAS_CORR, CUEN_ACT_CTAS_INACORR, CUENTA_PLAZO_ACT, CUEN_BASICAS,CUEN_BASICAS_INACTIVA, NRO_CREDITOS , TARJ_DEBITO1, TARJ_CREDITO, TARJ_CREDITO_ADIC FROM TEMP_REP_BC_PROD_FIN", out sError));
                        if (sError.Length == 0)
                        {
                            if (dt1.Tables[0].Rows.Count != 0)
                            {
                                dt = dt1.Tables[0];
                                NumReg = null;
                                NumReg = dt.Rows.Count.ToString();

                                //StreamWriter objWrite = new StreamWriter(@"" + ruta + "\\" + "PFS" + sNumTri + sCodigo + lblAnio.Text + ".txt");
                                //CAMBIO MANUAL MARZO 2019
                                StreamWriter objWrite = new StreamWriter(@"" + ruta + "\\" + "PFT" + sCodigo + sNumTri + lblAnio.Text + ".txt");
                                objWrite.WriteLine(sFecha + "\t" + sCodigo + "\t" + NumReg);

                                int i = 0;
                                foreach (DataRow dr in dt.Rows)
                                {
                                    i++;
                                    string sLinea = "", linea = "";
                                    foreach (DataColumn dc in dt.Columns)
                                    {
                                        sLinea += dr[dc].ToString().Trim() + "\t";// + 
                                    }

                                    if (i != int.Parse(NumReg))
                                    {
                                        linea = sLinea.Substring(0, sLinea.Length - 1);
                                        objWrite.WriteLine(linea);
                                    }
                                    else
                                    {
                                        linea = sLinea.Substring(0, sLinea.Length - 1);
                                        objWrite.Write(linea);
                                    }
                                }
                                objWrite.Close();
                                zip.AddFile(rutazip2, "");
                            }
                        }
                        else
                        {

                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS (PRODUCTOS FINANCIEROS)", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS (PRODUCTOS FINANCIEROS)");
                                return;
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                return;
                            }
                        }
                    }
                    if (sestado == "ANUAL")
                    {

                        //dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT TO_CHAR(FECHA,'dd/MM/yyyy') FECHA ,PROVINCIA,CANTON,CEDULA,TIPO_CLIENTE,EDAD,GENERO,TOT_CUENTAS,CUEN_ACTIVAS, CUEN_INACTIVAS, CUEN_ACT_DEP, CUEN_INAC_DEP, CUEN_ACT_CTAS_CORR, CUEN_ACT_CTAS_INACORR, CUENTA_PLAZO_ACT, CUEN_BASICAS, NRO_CREDITOS , TARJ_DEBITO1, TARJ_CREDITO FROM TEMP_REP_BC_PROD_FIN", out sError));
                        //PRODUCTO FINANCIEROS MARZO 2019
                        dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT TO_CHAR(FECHA,'dd/MM/yyyy') FECHA ,PROVINCIA,CANTON,CEDULA,TIPO_CLIENTE,EDAD,GENERO,TOT_CUENTAS,CUEN_ACTIVAS, CUEN_INACTIVAS, CUEN_ACT_DEP, CUEN_INAC_DEP, CUEN_ACT_CTAS_CORR, CUEN_ACT_CTAS_INACORR, CUENTA_PLAZO_ACT, CUEN_BASICAS,CUEN_BASICAS_INACTIVA, NRO_CREDITOS , TARJ_DEBITO1, TARJ_CREDITO, TARJ_CREDITO_ADIC FROM TEMP_REP_BC_PROD_FIN", out sError));


                        if (sError.Length == 0)
                        {
                            if (dt1.Tables[0].Rows.Count != 0)
                            {
                                dt = dt1.Tables[0];
                                NumReg = null;
                                NumReg = dt.Rows.Count.ToString();

                                StreamWriter objWrite = new StreamWriter(@"" + ruta + "\\" + "PFA" + sNumTri + sCodigo + lblAnio.Text + ".txt");
                                objWrite.WriteLine(sFecha + "\t" + sCodigo + "\t" + NumReg);

                                int i = 0;
                                foreach (DataRow dr in dt.Rows)
                                {
                                    i++;
                                    string sLinea = "", linea = "";
                                    foreach (DataColumn dc in dt.Columns)
                                    {
                                        sLinea += dr[dc].ToString().Trim() + "\t";// + 
                                    }

                                    if (i != int.Parse(NumReg))
                                    {
                                        linea = sLinea.Substring(0, sLinea.Length - 1);
                                        objWrite.WriteLine(linea);
                                    }
                                    else
                                    {
                                        linea = sLinea.Substring(0, sLinea.Length - 1);
                                        objWrite.Write(linea);
                                    }
                                }
                                objWrite.Close();

                                zip.AddFile(rutazip3, "");
                            }
                        }
                        else
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS (PRODUCTOS FINANCIEROS)", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS (PRODUCTOS FINANCIEROS) ");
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
                catch (Exception ex)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS (PRODUCTOS FINANCIEROS)", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS (PRODUCTOS FINANCIEROS) ");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                zip.Save(ruta + ".zip");

                if (Directory.Exists(ruta))
                {
                    Directory.Delete(ruta, true);
                }
                Response.Redirect("~/printxls.aspx?archivo=" + ruta + ".zip");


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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO ZIP", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO ZIP");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }
    void GenExcel(string ESTADO)
    {

        try
        {
            //DateTime dtimefecini;
            //dtimefecini = txtFechaInicial.Text.ToString();
            //if(txtFechaFinal.Text. < txtFechaInicial.Text)
            //{ }

            string sCodMes, sMes = "", sFecha, sCodigo, sNumReg, sTrimestre, a1, sNumTri = "";

            sCodMes = System.DateTime.Now.ToString("MM");

            try
            {
                // DataSet ds = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TO_CHAR(FECHA,'DD/MM/YYYY')FECHA, CODIGO , TOTAL , TRIMESTRE from TEMP_CAB_BC_PROD_FINAN", out sError));

                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteProductosFinancieros(txtFechaInicial.Text, txtFechaFinal.Text, ESTADO, out sPvError, out sError);
                DataSet ds11 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TO_CHAR(FECHA,'DD/MM/YYYY')FECHA, CODIGO , TOTAL , TRIMESTRE from TEMP_CAB_BC_PROD_FINAN", out sError));
                if (sError.Length != 0 || sPvError.Length != 0)
                {
                    //OKMessageBox1.ShowMessage(sError, "ERROR : GENERAR DATOS ARCHIVO EXCEL" + sPvError);
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR DATOS ARCHIVO EXCEL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR DATOS ARCHIVO EXCEL");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }


                if (sError.Length == 0 || sPvError.Length == 0)
                {
                    sFecha = ds11.Tables[0].Rows[0]["FECHA"].ToString();
                    sCodigo = ds11.Tables[0].Rows[0]["CODIGO"].ToString();
                    sNumReg = ds11.Tables[0].Rows[0]["TOTAL"].ToString();
                    sTrimestre = ds11.Tables[0].Rows[0]["TRIMESTRE"].ToString();
                    if (sTrimestre == "01")
                    {
                        sNumTri = "T";
                    }
                    if (sTrimestre == "02")
                    {
                        sNumTri = "TT";
                    }
                    if (sTrimestre == "03")
                    {
                        sNumTri = "TTT";
                    }
                    if (sTrimestre == "04")
                    {
                        sNumTri = "TTTT";
                    }
                    if (sTrimestre == "05")
                    {
                        sNumTri = "ANUAL";
                    }
                    if (sNumTri == "")
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : FECHAS INCORECTAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : FECHAS INCORECTAS");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }
                }
                //DataSet ds = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM TEMP_CAB_BC_PROD_FINAN", out sError));
                //if (sError.Length == 0)
                //{
                //    sCodigo = ds.Tables[0].Rows[0]["CODIGO"].ToString();
                //    sTrimestre = ds.Tables[0].Rows[0]["TRIMESTRE"].ToString();
                //}
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS CABECERA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS CABECERA");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS CABECERA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS CABECERA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            lblDia.Text = txtFechaInicial.Text.Substring(0, 2);
            lblMes.Text = txtFechaInicial.Text.Substring(3, 2);
            lblAnio.Text = txtFechaInicial.Text.Substring(6);

            string rutaPrin = @"C:\ReportePodFinancieros(BC)";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivoExcel";
            Directory.CreateDirectory(subruta);

            ZipFile zip = new ZipFile();

            string rutazip1, rutazip2;

            rutazip1 = @"" + subruta + "\\" + "CANALES_DE_ATENCION.xlsx";
            rutazip2 = @"" + subruta + "\\" + "PRODUCTOS_FINANCIEROS.xlsx";



            DataSet ds0 = new DataSet();
            DataSet ds1 = new DataSet();


            try
            {
                if (sTrimestre == "04")
                {
                    ds0 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from temp_rep_bc_prod_fin_pda", out sError));
                    if (sError.Length == 0)
                    {
                        if (ds0.Tables[0].Rows.Count != 0)
                        {
                            var wbCli = new XLWorkbook();
                            wbCli.Worksheets.Add(ds0.Tables[0]);
                            a1 = subruta + "\\" + "CANALES_DE_ATENCION.xlsx";
                            wbCli.SaveAs(subruta + "\\" + "CANALES_DE_ATENCION.xlsx");

                            zip.AddFile(rutazip1, "");
                        }

                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS ARCHIVO EXCEL (CANALES DE ATENCION)", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS ARCHIVO EXCEL (CANALES DE ATENCION)");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }
                }
                // else
                { }
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS ARCHIVO EXCEL (CANALES DE ATENCION)", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS ARCHIVO EXCEL (CANALES DE ATENCION)");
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
                ds1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from temp_rep_bc_prod_fin", out sError));
                if (sError.Length == 0)
                {
                    if (ds1.Tables[0].Rows.Count != 0)
                    {
                        var wbCli = new XLWorkbook();
                        wbCli.Worksheets.Add(ds1.Tables[0]);
                        a1 = subruta + "\\" + "PRODUCTOS_FINANCIEROS.xlsx";
                        wbCli.SaveAs(subruta + "\\" + "PRODUCTOS_FINANCIEROS.xlsx");

                        zip.AddFile(rutazip2, "");
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS ARCHIVO EXCEL (PRODUCTOS FINANCIEROS)", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS ARCHIVO EXCEL (PRODUCTOS FINANCIEROS)");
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


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS ARCHIVO EXCEL (PRODUCTOS FINANCIEROS)", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS ARCHIVO EXCEL (PRODUCTOS FINANCIEROS)");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            zip.Save(subruta + ".zip");

            if (Directory.Exists(subruta))
            {
                Directory.Delete(subruta, true);
            }

            Response.Redirect("~/printxls.aspx?archivo=" + subruta + ".zip");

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
    void GenExcel2(string ESTADO)
    {

        try
        {
            //DateTime dtimefecini;
            //dtimefecini = txtFechaInicial.Text.ToString();
            //if(txtFechaFinal.Text. < txtFechaInicial.Text)
            //{ }

            string sCodMes, sMes = "", sFecha, sCodigo, sNumReg, sTrimestre, a1, sNumTri = "";

            sCodMes = System.DateTime.Now.ToString("MM");

            try
            {
                // DataSet ds = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TO_CHAR(FECHA,'DD/MM/YYYY')FECHA, CODIGO , TOTAL , TRIMESTRE from TEMP_CAB_BC_PROD_FINAN", out sError));

                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteProductosFinancierosv2(txtFechaInicial.Text, txtFechaFinal.Text, ESTADO, out sPvError, out sError);
                DataSet ds11 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TO_CHAR(FECHA,'DD/MM/YYYY')FECHA, CODIGO , TOTAL , TRIMESTRE from TEMP_CAB_BC_PROD_FINAN", out sError));
                if (sError.Length != 0 || sPvError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : GENERAR DATOS ARCHIVO EXCEL" + sPvError);
                    return;
                }


                if (sError.Length == 0 || sPvError.Length == 0)
                {
                    sFecha = ds11.Tables[0].Rows[0]["FECHA"].ToString();
                    sCodigo = ds11.Tables[0].Rows[0]["CODIGO"].ToString();
                    sNumReg = ds11.Tables[0].Rows[0]["TOTAL"].ToString();
                    sTrimestre = ds11.Tables[0].Rows[0]["TRIMESTRE"].ToString();
                    if (sTrimestre == "01")
                    {
                        sNumTri = "T";
                    }
                    if (sTrimestre == "02")
                    {
                        sNumTri = "TT";
                    }
                    if (sTrimestre == "03")
                    {
                        sNumTri = "TTT";
                    }
                    if (sTrimestre == "04")
                    {
                        sNumTri = "TTTT";
                    }
                    if (sTrimestre == "05")
                    {
                        sNumTri = "ANUAL";
                    }
                    if (sNumTri == "")
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: FECHAS INCORRECTAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: FECHAS INCORRECTAS");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }
                }
                //DataSet ds = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM TEMP_CAB_BC_PROD_FINAN", out sError));
                //if (sError.Length == 0)
                //{
                //    sCodigo = ds.Tables[0].Rows[0]["CODIGO"].ToString();
                //    sTrimestre = ds.Tables[0].Rows[0]["TRIMESTRE"].ToString();
                //}
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: CARGAR DATOS CABECERA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: CARGAR DATOS CABECERA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS CABECERA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: CARGAR DATOS CABECERA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            lblDia.Text = txtFechaInicial.Text.Substring(0, 2);
            lblMes.Text = txtFechaInicial.Text.Substring(3, 2);
            lblAnio.Text = txtFechaInicial.Text.Substring(6);

            string rutaPrin = @"C:\ReportePodFinancieros(BC)";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivoExcel";
            Directory.CreateDirectory(subruta);

            ZipFile zip = new ZipFile();

            string rutazip1, rutazip2;

            rutazip1 = @"" + subruta + "\\" + "CANALES_DE_ATENCION.xlsx";
            rutazip2 = @"" + subruta + "\\" + "PRODUCTOS_FINANCIEROS.xlsx";



            DataSet ds0 = new DataSet();
            DataSet ds1 = new DataSet();


            try
            {
                if (sTrimestre == "04")
                {
                    ds0 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from temp_rep_bc_prod_fin_pda", out sError));
                    if (sError.Length == 0)
                    {
                        if (ds0.Tables[0].Rows.Count != 0)
                        {
                            var wbCli = new XLWorkbook();
                            wbCli.Worksheets.Add(ds0.Tables[0]);
                            a1 = subruta + "\\" + "CANALES_DE_ATENCION.xlsx";
                            wbCli.SaveAs(subruta + "\\" + "CANALES_DE_ATENCION.xlsx");

                            zip.AddFile(rutazip1, "");
                        }

                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS ARCHIVO EXCEL (CANALES DE ATENCION)", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS ARCHIVO EXCEL (CANALES DE ATENCION)");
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
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS ARCHIVO EXCEL (CANALES DE ATENCION)", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS ARCHIVO EXCEL (CANALES DE ATENCION)");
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
                //ds1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from temp_rep_bc_prod_fin", out sError));
                ds1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT TO_CHAR(FECHA,'dd/MM/yyyy') FECHA ,PROVINCIA,CANTON,CEDULA,TIPO_CLIENTE,EDAD,GENERO,TOT_CUENTAS,CUEN_ACTIVAS, CUEN_INACTIVAS, CUEN_ACT_DEP, CUEN_INAC_DEP, CUEN_ACT_CTAS_CORR, CUEN_ACT_CTAS_INACORR, CUENTA_PLAZO_ACT, CUEN_BASICAS,CUEN_BASICAS_INACTIVA, NRO_CREDITOS , TARJ_DEBITO1, TARJ_CREDITO, TARJ_CREDITO_ADIC, CODIGO_SOCIO FROM TEMP_REP_BC_PROD_FIN", out sError));
                if (sError.Length == 0)
                {
                    if (ds1.Tables[0].Rows.Count != 0)
                    {
                        var wbCli = new XLWorkbook();
                        wbCli.Worksheets.Add(ds1.Tables[0]);
                        a1 = subruta + "\\" + "PRODUCTOS_FINANCIEROS.xlsx";
                        wbCli.SaveAs(subruta + "\\" + "PRODUCTOS_FINANCIEROS.xlsx");

                        zip.AddFile(rutazip2, "");
                    }
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS ARCHIVO EXCEL (PRODUCTOS FINANCIEROS)", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS ARCHIVO EXCEL (PRODUCTOS FINANCIEROS)");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS ARCHIVO EXCEL (PRODUCTOS FINANCIEROS)", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS ARCHIVO EXCEL (PRODUCTOS FINANCIEROS)");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            zip.Save(subruta + ".zip");

            if (Directory.Exists(subruta))
            {
                Directory.Delete(subruta, true);
            }

            Response.Redirect("~/printxls.aspx?archivo=" + subruta + ".zip");

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : GENERAR ARCHIVO EXCEL");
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
    void CierreEstructuras()
    {
        try
        {
            string sPvError;
            if ((new clsReportes((objGeneral)Session["servidor"])).CierreEstructuraProdFinan(txtFechaFinal.Text, out sPvError, out sError))
            {

                if (sPvError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("El Cierre de la Estructura se Realizo Exitosamente...");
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
        string stipotiempo = "";
        if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
        {

            if ((chboxtrimestral.Checked == true) && (chboxanual.Checked == true))
            {
                OKMessageBox1.ShowMessage("Debe seleccionar sola opcion para la Generacion del Reporte");
                return;
            }
            if ((chboxtrimestral.Checked == false) && (chboxanual.Checked == false))
            {
                OKMessageBox1.ShowMessage("Debe seleccionar una opcion para la Generacion del Reporte");
                return;
            }
            if ((chboxtrimestral.Checked == true) && (chboxanual.Checked == false))
            {

                stipotiempo = "TRIMESTRAL";
            }
            if ((chboxtrimestral.Checked == false) && (chboxanual.Checked == true))
            {

                stipotiempo = "ANUAL";
            }


            if (DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
            System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
            System.Globalization.DateTimeStyles.None, out date))
            {
                if (radbutopciones.SelectedValue == "V1")
                {
                    GenerarZip(stipotiempo);
                }
                if (radbutopciones.SelectedValue == "V2")
                {
                    GenerarZip2(stipotiempo);
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Una de las Fechas no Tiene el Formato Correcto...(dd/MM/yyyy)");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y la Fecha Final...", "PRODUCTOS FINANCIEROS");
        }
    }
    protected void btnExcel_Click(object sender, EventArgs e)
    {
        DateTime date;
        string sestado = "";
        if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
        {
            if ((chboxtrimestral.Checked == true) && (chboxanual.Checked == false))
            {

                sestado = "TRIMESTRAL";
            }
            if ((chboxtrimestral.Checked == false) && (chboxanual.Checked == true))
            {

                sestado = "ANUAL";
            }
            if ((chboxtrimestral.Checked == true) && (chboxanual.Checked == true))
            {
                OKMessageBox1.ShowMessage("Debe seleccionar sola opcion para la Generacion del Reporte");
                return;
            }
            if ((chboxtrimestral.Checked == false) && (chboxanual.Checked == false))
            {
                OKMessageBox1.ShowMessage("Debe seleccionar una opcion para la Generacion del Reporte");
                return;
            }

            if (DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
            System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
            System.Globalization.DateTimeStyles.None, out date))
            {
                if (radbutopciones.SelectedValue == "V1")
                {
                    GenExcel(sestado);
                }
                if (radbutopciones.SelectedValue == "V2")
                {
                    GenExcel2(sestado);
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Una de las Fechas no Tiene el Formato Correcto...(dd/MM/yyyy)");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y Final...", "ATENCION");
        }
    }

    protected void btnCierreEstructura_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta Seguro de Realizar el Cierre de Estructura?");
    }
    protected void btnCierreStruc_Click(object sender, EventArgs e)
    {

    }
    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/ReportesUAF.aspx");
    }
}