using CapaDatosObjetos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaSCI;
using Ionic.Zip;
using CapaMD5;
using System.IO;
using CapaDeValidacion;

public partial class SCI_SCI : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "BC5_SCI";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }
    }

    r2d2 r = new r2d2();
    private void agregarTexto(List<string> L)
    {
        string sIP = Request.UserHostAddress;
        string fecha = System.DateTime.Now.ToString("dd_MM_yyyy");
        string fic = r.pathTemp + @"temp\SCI3.txt";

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

    protected void btnImportarSCI2_Click(object sender, EventArgs e)
    {
        if (fullArchivo.HasFile)
        {
            string SavePath = @"C:\tmpo\";
            DataSet ds;
            string ErrorDS;

            string ruta;
            ruta = fullArchivo.FileName;
            SavePath += ruta;
            fullArchivo.SaveAs(SavePath);

            ds = ConvertToDataTable1(SavePath, out ErrorDS);
            if (ErrorDS.Length == 0)
            {
                GuardarSCI(ds);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DATOS SCI", ErrorDS, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR DATOS SCI");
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
            OKMessageBox1.ShowMessage("Tiene que Seleccionar un Archivo...");
        }
    }

    public DataSet ConvertToDataTable1(string filePath, out string Error)
    {
        Error = "";
        DataSet ds = new DataSet();
        try
        {
            DataTable dtCab = new DataTable("CABECERA");

            DataTable dtDet = new DataTable("DETALLE");

            string[] lines1 = System.IO.File.ReadAllLines(filePath);
            int cont = 0;

            foreach (string line1 in lines1)
            {
                cont = cont + 1;
                var cols = line1.Split(',');

                if (cont == 1)
                {
                    for (int col = 0; col < 16; col++)
                        dtCab.Columns.Add(new DataColumn("Column" + (col + 1).ToString()));

                    DataRow drCab = dtCab.NewRow();
                    for (int cIndex = 0; cIndex < 4; cIndex++)
                    {
                        drCab[cIndex] = cols[cIndex];
                    }


                    dtCab.Rows.Add(drCab);
                }
                else
                {
                    if (cont == 2)
                    {
                        for (int col = 0; col < 16; col++)
                            dtDet.Columns.Add(new DataColumn("Column" + (col + 1).ToString()));
                    }
                    DataRow drDet = dtDet.NewRow();
                    drDet[0] = cols[0];
                    drDet[1] = cols[1];
                    drDet[2] = cols[4];
                    drDet[3] = cols[6];
                    drDet[4] = cols[7];
                    drDet[5] = cols[11];
                    drDet[6] = cols[12];
                    drDet[7] = cols[14];
                    drDet[8] = cols[15];
                    drDet[9] = cols[16];
                    drDet[10] = cols[17];
                    drDet[11] = cols[18];
                    drDet[12] = cols[21];
                    drDet[13] = cols[22];
                    drDet[14] = cols[23];
                    drDet[15] = cols[25];

                    dtDet.Rows.Add(drDet);
                }

            }
            ds.Tables.Add(dtCab);
            ds.Tables.Add(dtDet);
        }
        catch (Exception ex)
        {
            Error = "Exception : EXTRAER LOS DATOS A UN DATA SET <br>" + ex;
        }
        return ds;
    }

    public void GuardarSCI(DataSet ds)
    {
        string sPVsecuencia, sPVerror = "", sError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUser = (objUsario)Session["usuarios"];

            bool r = (new clsSCI(objGen)).GuardarDatosArchivoSCI(ds, objUser.SCodigoUser, out sPVsecuencia, out sPVerror, out sError);
            if (r && sError.Trim().Length == 0)
            {
                if (sPVerror.Trim().Length == 0)
                {
                    // TODO
                    cargarDatosGrid(sPVsecuencia);
                    lblSecuencia.Text = sPVsecuencia;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: GUARDAR DATOS", sPVerror, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: GUARDAR DATOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR DATOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR DATOS", "" + ex + " MENSAJE BD : " + sPVerror + "<br> ERROR:" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void cargarDatosGrid(string secuencia)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        string sPVerror, sError;
        try
        {
            DataSet dt = (new clsSCI(objGen)).cargarDatosArchivoSCI("1", secuencia, out sPVerror, out sError);
            if (sError.Trim().Length == 0)
            {
                if (sPVerror.Trim().Length == 0)
                {
                    grdDatosImportSCI2.DataSource = dt.Tables[0];
                    grdDatosImportSCI2.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: CARGAR DATOS", sPVerror, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: GUARDAR DATOS");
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
        catch (Exception exc)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS", "" + exc , out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    void BuscarSCI(string secuencia)
    {
        string mensaje, sError;
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            DataSet ds = (new clsSCI(objGen)).BuscarSCI(secuencia, out mensaje, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    grdDatosImportSCI2.DataSource = ds.Tables[0];
                    grdDatosImportSCI2.DataBind();
                    lblMensaje.Text = mensaje;
                }
                else
                {
                    OKMessageBox1.ShowMessage("No hay datos.");
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Buscar SCI", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Buscar SCI");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR SCI", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR SCI");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscarSec_Click(object sender, EventArgs e)
    {
        lblSecuencia.Text = txtSecuencia.Text;

        if (txtSecuencia.Text != "")
        {
            BuscarSCI(txtSecuencia.Text);
        }
        else
        {
            OKMessageBox1.ShowMessage("El campo de busqueda no puede estar vacio!");
        }
    }

    private void generarSCI3(string secuencia)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUser = (objUsario)Session["usuarios"];

        string sPVError = "", sError = "";
        string ruta, rutazip;

        try
        {
            if (secuencia.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el número de secuencia.");
                return;
            }

            DataSet ds = (new clsSCI(objGen)).cargarTransaccionesSCI2(objUser.SCodigoEmp, objUser.SCodSuc, secuencia, objUser.SCodigoUser,
                                                                      objUser.SNombreMaquina, out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: Cargar Archivo SCI 3", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: Cargar Archivo SCI 3");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Cargar Archivo SCI 3", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Cargar Archivo SCI 3");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            ZipFile zip = new ZipFile();

            clsTexto t = new clsTexto();

            string s;
            List<string> L = new List<string>();

            s = ("" + ds.Tables[0].Rows[0]["fecha"] + "," +
                      ds.Tables[0].Rows[0]["NumTotRegOCI"] + "," +
                      ds.Tables[0].Rows[0]["sec_Orig_Arch"] + "," +
                      ds.Tables[0].Rows[0]["CtaCoop"]);
            L.Add(s);

            for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
            {
                s = ("" + ds.Tables[1].Rows[i]["numero_referencia_bce"] + "," +
                          ds.Tables[1].Rows[i]["numero_secuencial_bce"] + "," +
                          ds.Tables[1].Rows[i]["num_ref_ifi_cobradora"] + "," +
                          ds.Tables[1].Rows[i]["fecha"] + "," +
                          ds.Tables[1].Rows[i]["estado"] + "," +
                          ds.Tables[1].Rows[i]["cta_ifi_cobradora_bce_2"] + "," +
                          ds.Tables[1].Rows[i]["tipo_cta_cli_cobrador"]);
                L.Add(s);
            }

            t.cierra();

            agregarTexto(L);

            rutazip = r.pathTemp + @"temp\SCI3.txt";
            string md5 = r.pathTemp + @"temp\SCI3.md5";
            ruta = r.pathTemp + @"temp\SCI3";

            clsMD5 Codigo = new clsMD5();
            string cod_hash = Codigo.CalculateFileHash(rutazip, clsMD5.Algorithm.MD5);

            DateTime fechaEspecifica = new DateTime(2025, 5, 1);

            DateTime hoy = DateTime.Today;

            if (Convert.ToDateTime(hoy.ToString("dd/MM/yyyy")) >= Convert.ToDateTime(fechaEspecifica.ToString("dd/MM/yyyy")))
            {
                cod_hash = Codigo.CalculateFileHash(rutazip, clsMD5.Algorithm.SHA256);
                md5 = r.pathTemp + @"temp\SCI3.sha256";
            }

            FileStream outstream = new FileStream(md5, FileMode.OpenOrCreate, FileAccess.Write);
            StreamWriter writer1 = new StreamWriter(outstream);
            writer1.WriteLine(cod_hash.ToLower() + "  " + @"c:\SCI3\SCI3.txt");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR SCI3", ex + "" + "MENSAJE BD : " + sPVError + " ERROR: " + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR SCI3");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnGenerarSCI3_Click(object sender, EventArgs e)
    {
        generarSCI3(lblSecuencia.Text);
        lblSecuencia.Text = null;
    }
}