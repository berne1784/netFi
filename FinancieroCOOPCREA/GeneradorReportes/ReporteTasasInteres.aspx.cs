using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosGeneradorReportes;
using CapaDatosObjetos;
using ClosedXML;
using Ionic.Zip;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using ClosedXML.Excel;
using CapaDeValidacion;

public partial class ReporteTasasInteres : System.Web.UI.Page
{
    string sError, sPvError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ReporteTasasInteres";
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    string ruta, rutaPrin, rutazip;
    void Texto()
    {
        try
        {
            string Fecha, Codigo, NumReg, FechaInicial, FechaFinal;

            FechaInicial = Convert.ToDateTime(txtFechaInicial.Text.ToString()).ToShortDateString();
            FechaFinal = Convert.ToDateTime(txtFechaFinal.Text.ToString()).ToShortDateString();

            lblDia.Text = txtFechaInicial.Text.Substring(0, 2);
            lblMes.Text = txtFechaInicial.Text.Substring(3, 2);
            lblAnio.Text = txtFechaInicial.Text.Substring(6);


            ZipFile zip = new ZipFile();

            rutaPrin = @"C:\ReporteTasasDeInteres";
            Directory.CreateDirectory(rutaPrin);



            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_TASAINTERES(FechaInicial, FechaFinal, out sPvError, out sError);

            if (sPvError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS TASA INTERES", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD :  CARGAR DATOS TASA INTERES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS TASA INTERES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  CARGAR DATOS TASA INTERES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            if (sError.Length == 0 && sPvError.Length == 0)
            {

                DataSet dt1 = new DataSet();
                DataSet dt2 = new DataSet();

                DataTable dt = new DataTable();

                dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select COD_SEGMENTO, CUENTA_CONTABLE, CODIGO_OPERACION, TO_CHAR(FECHA_CREDITO,'DD/MM/YYYY') FECHA_CREDITO, COD_MONEDA, NUM_PLAZO,TIR, TEA, NUM_OPERACIONES,NUM_FREC_PAGO, NUM_REAJUSTE, VALOR_PRINCIPAL, VENTAS_PRESTATARIO, SALDO_ACUMULADO, COD_CICN, DEST_FINAN,DEST_CRED_HIPOT, TIPO_CONSUMO, TIPO_GARANTIAS,VALOR_VIVIENDA, VAL_CUAD_VIVIEN, INSTR_ATRAV, IDENTIFIC, TIPO_IDENTIF, CLASE_PRESTA,TASA_REFERENCIAL, CUPO_TARJ, PROVINCIA, CANTON, ANO_ANTIGUEDAD, ENCAJE  from TEMP_BC_TASA_INTERES", out sError));

                dt2 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TO_CHAR(FECHA,'DD/MM/YYYY')FECHA, CODIGO, TOTAL FROM temp_bc_cab_tasa_interes", out sError));

                Fecha = dt2.Tables[0].Rows[0]["FECHA"].ToString();
                Codigo = dt2.Tables[0].Rows[0]["CODIGO"].ToString();
                NumReg = dt2.Tables[0].Rows[0]["TOTAL"].ToString();

                ruta = @"" + rutaPrin + "\\TINS" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text;
                Directory.CreateDirectory(ruta);


                if (sError.Length == 0)
                {
                    dt = dt1.Tables[0];


                    rutazip = @"" + ruta + "\\" + "TINS" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text + ".txt";
                    string md5 = @"" + ruta + "\\" + "TINS" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text + ".MD5";

                    StreamWriter objWrite = new StreamWriter(@"" + ruta + "\\" + "TINS" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text + ".txt");
                    objWrite.WriteLine(Fecha + "\t" + Codigo + "\t" + NumReg);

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

                    Checksum chk = new Checksum();
                    string cod_hash = chk.CalculateFileHash(rutazip, Algorithm.MD5);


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
                    // OKMessageBox1.ShowMessage("Archivo Generado en..." + ruta);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS SQL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  CARGAR DATOS SQL");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS TASA INTERES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  CARGAR DATOS TASA INTERES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS TASA INTERES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  CARGAR DATOS TASA INTERES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    void TextoV2()
    {
        try
        {
            string Fecha, Codigo, NumReg, FechaInicial, FechaFinal;

            FechaInicial = Convert.ToDateTime(txtFechaInicial.Text.ToString()).ToShortDateString();
            FechaFinal = Convert.ToDateTime(txtFechaFinal.Text.ToString()).ToShortDateString();

            lblDia.Text = txtFechaInicial.Text.Substring(0, 2);
            lblMes.Text = txtFechaInicial.Text.Substring(3, 2);
            lblAnio.Text = txtFechaInicial.Text.Substring(6);


            ZipFile zip = new ZipFile();

            rutaPrin = @"C:\ReporteTasasDeInteres";
            Directory.CreateDirectory(rutaPrin);



            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_TASAINTERESV2(FechaInicial, FechaFinal, out sPvError, out sError);

            if (sPvError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS TASA INTERES", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD :  CARGAR DATOS TASA INTERES");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS TASA INTERES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  CARGAR DATOS TASA INTERES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            if (sError.Length == 0 && sPvError.Length == 0)
            {

                DataSet dt1 = new DataSet();
                DataSet dt2 = new DataSet();

                DataTable dt = new DataTable();


                //dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select cod_segmento, cuenta_contable, codigo_operacion, TO_CHAR(fecha_credito,'DD/MM/YYYY') fecha_credito, cod_moneda, num_plazo, tir, tea, num_operaciones, num_frec_pago, num_reajuste, valor_principal, ventas_prestatario, num_cre_vigentes, saldo_acumulado, " +
                //                                                                       "cod_cicn, dest_finan, dest_cred_hipot, tipo_consumo, tipo_garantias, valor_vivienda, val_cuad_vivien, instr_atrav, identific, tipo_identif, clase_presta, tasa_referencial, cupo_tarj, provincia, canton, ano_antiguedad, encaje, genero, edad " +
                //                                                                       "from temp_bc_tasa_interes", out sError));

                //CAMBIO TASA DE INTERES 27/08/2019 -- valor asocioado, valor_adicional
                dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select cod_segmento, cuenta_contable, codigo_operacion, TO_CHAR(fecha_credito,'DD/MM/YYYY') fecha_credito, cod_moneda, num_plazo, tir, tea, num_operaciones, num_frec_pago, num_reajuste, valor_principal, ventas_prestatario, num_cre_vigentes, saldo_acumulado, " +
                                                                                       " cod_cicn, dest_finan, dest_cred_hipot, tipo_consumo, tipo_garantias, valor_vivienda, val_cuad_vivien, instr_atrav, identific, tipo_identif, clase_presta, tasa_referencial, cupo_tarj, provincia, canton, ano_antiguedad, encaje, genero, edad , valor_asociado, valor_adicional " +
                                                                                       " from temp_bc_tasa_interes", out sError));

                dt2 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TO_CHAR(FECHA,'DD/MM/YYYY')FECHA, CODIGO, TOTAL FROM temp_bc_cab_tasa_interes", out sError));

                Fecha = dt2.Tables[0].Rows[0]["FECHA"].ToString();
                Codigo = dt2.Tables[0].Rows[0]["CODIGO"].ToString();
                NumReg = dt2.Tables[0].Rows[0]["TOTAL"].ToString();

                ruta = @"" + rutaPrin + "\\TINS" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text;
                Directory.CreateDirectory(ruta);


                if (sError.Length == 0)
                {
                    dt = dt1.Tables[0];


                    rutazip = @"" + ruta + "\\" + "TINS" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text + ".txt";
                    string md5 = @"" + ruta + "\\" + "TINS" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text + ".MD5";

                    StreamWriter objWrite = new StreamWriter(@"" + ruta + "\\" + "TINS" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text + ".txt");
                    objWrite.WriteLine(Fecha + "\t" + Codigo + "\t" + NumReg);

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

                    Checksum chk = new Checksum();
                    string cod_hash = chk.CalculateFileHash(rutazip, Algorithm.MD5);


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
                    // OKMessageBox1.ShowMessage("Archivo Generado en..." + ruta);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS SQL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  CARGAR DATOS SQL");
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
                //OKMessageBox1.ShowMessage(sError);
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS TASA INTERES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  CARGAR DATOS TASA INTERES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS TASA INTERES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CARGAR DATOS TASA INTERES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    void TextoV3()
    {
        try
        {
            string Fecha, Codigo, NumReg, FechaInicial, FechaFinal;

            FechaInicial = Convert.ToDateTime(txtFechaInicial.Text.ToString()).ToShortDateString();
            FechaFinal = Convert.ToDateTime(txtFechaFinal.Text.ToString()).ToShortDateString();

            lblDia.Text = txtFechaInicial.Text.Substring(0, 2);
            lblMes.Text = txtFechaInicial.Text.Substring(3, 2);
            lblAnio.Text = txtFechaInicial.Text.Substring(6);


            ZipFile zip = new ZipFile();

            rutaPrin = @"C:\ReporteTasasDeInteres";
            Directory.CreateDirectory(rutaPrin);



            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_TASAINTERESV3(FechaInicial, FechaFinal, out sPvError, out sError);

            if (sPvError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS TASA INTERES", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD :  CARGAR DATOS TASA INTERES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS TASA INTERES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  CARGAR DATOS TASA INTERES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            if (sError.Length == 0 && sPvError.Length == 0)
            {

                DataSet dt1 = new DataSet();
                DataSet dt2 = new DataSet();

                DataTable dt = new DataTable();


                dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql(" select t.cod_segmento, t.cuenta_contable, t.codigo_operacion, t.fecha_credito, t.cod_moneda, t.num_plazo, t.fecha_vencimiento, " +
                                                                                                           "t.tir, t.tea, t.num_operaciones, t.num_frec_pago, t.num_reajuste, t.valor_principal, t.total_ingresos, t.estado_operacion," +
                                                                                                           "t.nivel_estudios, t.cod_cicn, t.dest_finan, t.dest_cred_hipot, t.tipo_consumo, t.tipo_garantias, t.valor_vivienda, t.val_cuad_vivien," +
                                                                                                           "t.instr_atrav, t.identific, t.tipo_identif, t.clase_presta, t.tasa_referencial, t.cupo_tarj, t.parroquia, t.oficina_concesion, " +
                                                                                                           "t.destino_geografico, t.encaje, t.genero, t.fecha_nacimiento, t.valor_asociado, t.valor_adicional from TEMP_BC_TASA_INTERES_V_3 t", out sError));

                dt2 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select FECHA, CODIGO, TOTAL FROM temp_bc_cab_tasa_interes_V_3", out sError));


                Fecha = dt2.Tables[0].Rows[0]["FECHA"].ToString();
                Codigo = dt2.Tables[0].Rows[0]["CODIGO"].ToString();
                NumReg = dt2.Tables[0].Rows[0]["TOTAL"].ToString();


                ruta = @"" + rutaPrin + "\\TINS" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text;
                Directory.CreateDirectory(ruta);


                if (sError.Length == 0)
                {
                    dt = dt1.Tables[0];


                    rutazip = @"" + ruta + "\\" + "TINS" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text + ".txt";
                    string md5 = @"" + ruta + "\\" + "TINS" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text + ".MD5";

                    StreamWriter objWrite = new StreamWriter(@"" + ruta + "\\" + "TINS" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text + ".txt");
                    objWrite.WriteLine(Fecha + "\t" + Codigo + "\t" + NumReg);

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

                    Checksum chk = new Checksum();
                    string cod_hash = chk.CalculateFileHash(rutazip, Algorithm.MD5);


                    FileStream outstream = new FileStream(md5, FileMode.OpenOrCreate, FileAccess.Write);
                    StreamWriter writer1 = new StreamWriter(outstream);
                    //writer1.WriteLine(cod_hash);
                    writer1.Write(cod_hash);
                    writer1.Close();

                    zip.AddFile(rutazip, "");
                    zip.AddFile(md5, "");

                    zip.Save(ruta + ".zip");

                    if (Directory.Exists(ruta))
                    {
                        Directory.Delete(ruta, true);
                    }
                    Response.Redirect("~/printxls.aspx?archivo=" + ruta + ".zip");
                    // OKMessageBox1.ShowMessage("Archivo Generado en..." + ruta);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS SQL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  CARGAR DATOS SQL");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS TASA INTERES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  CARGAR DATOS TASA INTERES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS TASA INTERES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CARGAR DATOS TASA INTERES");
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
            string Fecha, Codigo, NumReg, FechaInicial, FechaFinal;

            //ZipFile zipArchivos = new ZipFile();
            string a1;

            FechaInicial = Convert.ToDateTime(txtFechaInicial.Text.ToString()).ToShortDateString();
            FechaFinal = Convert.ToDateTime(txtFechaFinal.Text.ToString()).ToShortDateString();


            lblDia.Text = txtFechaInicial.Text.Substring(0, 2);
            lblMes.Text = txtFechaInicial.Text.Substring(3, 2);
            lblAnio.Text = txtFechaInicial.Text.Substring(6);

            string rutaPrin = @"C:\ReporteTasasDeInteres";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivoExcel";
            Directory.CreateDirectory(subruta);

            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_TASAINTERES(FechaInicial, FechaFinal, out sPvError, out sError);
            if (sError.Length == 0)
            {
                DataSet dt1 = new DataSet();
                DataSet dt2 = new DataSet();

                DataTable dt = new DataTable();
                dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select COD_SEGMENTO, CUENTA_CONTABLE, CODIGO_OPERACION, TO_CHAR(FECHA_CREDITO,'DD/MM/YYYY') FECHA_CREDITO, COD_MONEDA, NUM_PLAZO,TIR, TEA, NUM_OPERACIONES,NUM_FREC_PAGO, NUM_REAJUSTE, VALOR_PRINCIPAL, VENTAS_PRESTATARIO, SALDO_ACUMULADO, COD_CICN, DEST_FINAN,DEST_CRED_HIPOT, TIPO_CONSUMO, TIPO_GARANTIAS,VALOR_VIVIENDA, VAL_CUAD_VIVIEN, INSTR_ATRAV, IDENTIFIC, TIPO_IDENTIF, CLASE_PRESTA,TASA_REFERENCIAL, CUPO_TARJ, PROVINCIA, CANTON, ANO_ANTIGUEDAD, ENCAJE  from TEMP_BC_TASA_INTERES", out sError));

                dt2 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TO_CHAR(FECHA,'DD/MM/YYYY')FECHA, CODIGO, TOTAL FROM temp_bc_cab_tasa_interes", out sError));

                Fecha = dt2.Tables[0].Rows[0]["FECHA"].ToString();
                Codigo = dt2.Tables[0].Rows[0]["CODIGO"].ToString();
                NumReg = dt2.Tables[0].Rows[0]["TOTAL"].ToString();

                if (sError.Length == 0)
                {
                    dt = dt1.Tables[0];
                    var wbCli = new XLWorkbook();
                    wbCli.Worksheets.Add(dt1.Tables[0]);
                    a1 = subruta + "\\" + "TINS" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text + ".xlsx";
                    wbCli.SaveAs(subruta + "\\" + "TINS" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text + ".xlsx");

                    //zipArchivos.AddFile(a1, "");

                    //zipArchivos.Save(subruta + ".zip");


                    //if (Directory.Exists(subruta))
                    //{
                    //    Directory.Delete(subruta, true);
                    //}
                    Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\" + "TINS" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text + ".xlsx");

                    //OKMessageBox1.ShowMessage("Archivo Generado en..." + subruta,"ATENCION");
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS SQL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CARGAR DATOS SQL");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS TASA INTERES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  CARGAR DATOS TASA INTERES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS TASA INTERES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CARGAR DATOS TASA INTERES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    void ExcelV2()
    {
        try
        {
            string Fecha, Codigo, NumReg, FechaInicial, FechaFinal;

            //ZipFile zipArchivos = new ZipFile();
            string a1;

            FechaInicial = Convert.ToDateTime(txtFechaInicial.Text.ToString()).ToShortDateString();
            FechaFinal = Convert.ToDateTime(txtFechaFinal.Text.ToString()).ToShortDateString();


            lblDia.Text = txtFechaInicial.Text.Substring(0, 2);
            lblMes.Text = txtFechaInicial.Text.Substring(3, 2);
            lblAnio.Text = txtFechaInicial.Text.Substring(6);

            string rutaPrin = @"C:\ReporteTasasDeInteres";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivoExcel";
            Directory.CreateDirectory(subruta);

            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_TASAINTERESV2(FechaInicial, FechaFinal, out sPvError, out sError);
            if (sError.Length == 0)
            {
                DataSet dt1 = new DataSet();
                DataSet dt2 = new DataSet();

                DataTable dt = new DataTable();
                ///dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select cod_segmento, cuenta_contable, codigo_operacion,TO_CHAR(fecha_credito,'DD/MM/YYYY') fecha_credito, cod_moneda, num_plazo, tir, tea, num_operaciones, num_frec_pago, num_reajuste, valor_principal, ventas_prestatario, num_cre_vigentes, saldo_acumulado, " +
                //                                                                         "cod_cicn, dest_finan, dest_cred_hipot, tipo_consumo, tipo_garantias, valor_vivienda, val_cuad_vivien, instr_atrav, identific, tipo_identif, clase_presta, tasa_referencial, cupo_tarj, provincia, canton, ano_antiguedad, encaje, genero,edad " +
                //                                                                         "from temp_bc_tasa_interes", out sError));

                // cabmio 27-08-2019 agregar campo  //valor asociado, valor_adicional campo auxiliar nro_oper_cta
                dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select cod_segmento, cuenta_contable, codigo_operacion, TO_CHAR(fecha_credito,'DD/MM/YYYY') fecha_credito, cod_moneda, num_plazo, tir, tea, num_operaciones, num_frec_pago, num_reajuste, valor_principal, ventas_prestatario, num_cre_vigentes, saldo_acumulado, " +
                                                                                          "cod_cicn, dest_finan, dest_cred_hipot, tipo_consumo, tipo_garantias, valor_vivienda, val_cuad_vivien, instr_atrav, identific, tipo_identif, clase_presta, tasa_referencial, cupo_tarj, provincia, canton, ano_antiguedad, encaje, genero, edad   , valor_asociado, valor_adicional, nro_oper_cta " +
                                                                                      " from temp_bc_tasa_interes", out sError));

                dt2 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select TO_CHAR(FECHA,'DD/MM/YYYY')FECHA, CODIGO, TOTAL FROM temp_bc_cab_tasa_interes", out sError));

                Fecha = dt2.Tables[0].Rows[0]["FECHA"].ToString();
                Codigo = dt2.Tables[0].Rows[0]["CODIGO"].ToString();
                NumReg = dt2.Tables[0].Rows[0]["TOTAL"].ToString();

                if (sError.Length == 0)
                {
                    dt = dt1.Tables[0];
                    var wbCli = new XLWorkbook();
                    wbCli.Worksheets.Add(dt1.Tables[0]);
                    a1 = subruta + "\\" + "TINS" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text + ".xlsx";
                    wbCli.SaveAs(subruta + "\\" + "TINS" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text + ".xlsx");

                    //zipArchivos.AddFile(a1, "");

                    //zipArchivos.Save(subruta + ".zip");


                    //if (Directory.Exists(subruta))
                    //{
                    //    Directory.Delete(subruta, true);
                    //}
                    Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\" + "TINS" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text + ".xlsx");

                    //OKMessageBox1.ShowMessage("Archivo Generado en..." + subruta,"ATENCION");
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError);
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }

    void ExcelV3()
    {
        try
        {
            string Fecha, Codigo, NumReg, FechaInicial, FechaFinal;

            string a1;

            FechaInicial = Convert.ToDateTime(txtFechaInicial.Text.ToString()).ToShortDateString();
            FechaFinal = Convert.ToDateTime(txtFechaFinal.Text.ToString()).ToShortDateString();


            lblDia.Text = txtFechaInicial.Text.Substring(0, 2);
            lblMes.Text = txtFechaInicial.Text.Substring(3, 2);
            lblAnio.Text = txtFechaInicial.Text.Substring(6);

            string rutaPrin = @"C:\ReporteTasasDeInteres";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivoExcel";
            Directory.CreateDirectory(subruta);

            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_TASAINTERESV3(FechaInicial, FechaFinal, out sPvError, out sError);
            if (sError.Length == 0)
            {
                DataSet dt1 = new DataSet();
                DataSet dt2 = new DataSet();

                DataTable dt = new DataTable();
                dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select t.* from TEMP_BC_TASA_INTERES_V_3 t", out sError));

                dt2 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select FECHA, CODIGO, TOTAL FROM temp_bc_cab_tasa_interes_V_3", out sError));


                Codigo = dt2.Tables[0].Rows[0]["CODIGO"].ToString();


                if (sError.Length == 0)
                {
                    dt = dt1.Tables[0];
                    var wbCli = new XLWorkbook();
                    wbCli.Worksheets.Add(dt1.Tables[0]);
                    a1 = subruta + "\\" + "TINS" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text + ".xlsx";
                    wbCli.SaveAs(subruta + "\\" + "TINS" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text + ".xlsx");


                    Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\" + "TINS" + Codigo + lblDia.Text + lblMes.Text + lblAnio.Text + ".xlsx");

                    //OKMessageBox1.ShowMessage("Archivo Generado en..." + subruta,"ATENCION");
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS SQL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  CARGAR DATOS SQL");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS TASA INTERES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  CARGAR DATOS TASA INTERES");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS TASA INTERES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CARGAR DATOS TASA INTERES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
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


    protected void btnGenerarZip_Click(object sender, EventArgs e)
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
                    Texto();
                }
                if (radbutopciones.SelectedValue == "V2")
                {
                    TextoV2();
                }
                if (radbutopciones.SelectedValue == "V3")
                {
                    TextoV3();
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
                if (radbutopciones.SelectedValue == "V2")
                {
                    ExcelV2();
                }
                if (radbutopciones.SelectedValue == "V3")//a partir del 01-mayo-2021
                {
                    ExcelV3();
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
}