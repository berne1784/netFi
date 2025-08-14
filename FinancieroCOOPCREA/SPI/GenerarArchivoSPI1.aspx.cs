using Ionic.Zip;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaSPI;
using CapaDeValidacion;

public partial class SPI_GenerarArchivoSPI1 : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "BC2_GEN_ARCHI_SPI1";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {            
            cargarDetSPI1();
            calcularNumeroItems();

            txtFechaInicial.Text = DateTime.Today.ToString();
            txtFechaFinal.Text = DateTime.Today.ToString();
            btnConsultar_Click(null, null);
        }
    }

    void cargarDetSPI1()
    {
        string PV_Error, sError;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];


        try
        {
            DataSet dt1 = (new clsSPI(objGen)).CargarDetalleSPI1(objUse.SCodigoEmp, out PV_Error, out sError);
            if (sError.Trim().Length == 0)
            {
                if (PV_Error.Trim().Length == 0)
                {
                    grdDetalleSPI.DataSource = dt1.Tables[0];
                    grdDetalleSPI.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: DETALLE SPI1", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DETALLE SPI1");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: DETALLE SPI1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DETALLE SPI1");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE SPI1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE SPI1");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    void cargarGRIDS()
    {
        string PV_Error, sError;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];


        try
        {
            DataSet dt1 = (new clsSPI(objGen)).ImprimirSPI1(objUse.SCodigoEmp, txtNumSecReferencia.Text, out PV_Error, out sError);
            if (sError.Trim().Length == 0)
            {
                if (PV_Error.Trim().Length == 0)
                {
                    grdCabeceraSPI.DataSource = dt1.Tables[0];
                    grdCabeceraSPI.DataBind();

                    grdDetalle.DataSource = dt1.Tables[1];
                    grdDetalle.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(PV_Error);
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: IMPRIMIR SPI1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : IMPRIMIR SPI1");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR SPI1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR SPI1");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    void grabarSPI1()
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];        
        bool isChecked = false;

        DataSet dtA = new DataSet();

        DataTable dt = new DataTable("DETALLE");
        dt.Columns.Add("CodMovimiento");
        dt.Columns.Add("NumSecReferencia");

        string sPVError = "";
        string sError = "";

        try
        {            
            for (int i = 0; i < grdDetalleSPI.Rows.Count; i++)
            {
                isChecked = ((CheckBox)grdDetalleSPI.Rows[i].FindControl("chkMarcarDet")).Checked;
                if (isChecked)
                {
                    DataRow dw = dt.NewRow();

                    dw["CodMovimiento"] = ((Label)grdDetalleSPI.Rows[i].FindControl("lblCodMovDet")).Text;
                    dw["NumSecReferencia"] = ((Label)grdDetalleSPI.Rows[i].FindControl("lblNumSecRefDet")).Text;

                    dt.Rows.Add(dw);
                }
            }

            dtA.Tables.Add(dt);

            bool r = (new clsSPI(objGen)).grabarDatosSeleccionadosSPI1(objUse.SCodigoEmp, objUse.SCodigoUser, dtA, out sPVError, out sError);
            if(r && sError.Trim().Length == 0)
            {
                if(sPVError.Trim().Length == 0)
                {
                    txtNumSecReferencia.Text = dtA.Tables["DETALLE"].Rows[0]["NumSecReferencia"].ToString();
                    OKMessageBox1.ShowMessage("Datos Guardados Exitosamente");
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: DATOS SELECCIONADOS SPI1", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS SELECCIONADOS SPI1");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: DATOS SELECCIONADOS SPI1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SELECCIONADOS SPI1");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS SELECCIONADOS SPI1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS SELECCIONADOS SPI1");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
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

    r2d2 r = new r2d2();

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
    string ruta, rutaPrin, rutazip;
    void ImpArchivo()
    {
        try
        {

            //chkWord.Checked = false;//manda direccto a matricial

            ZipFile zip = new ZipFile();

            clsTexto t = new clsTexto();

            string s;
            List<string> L = new List<string>();

            s = ("" + ((Label)grdCabeceraSPI.Rows[0].FindControl("lblFechaCab")).Text + "," +
                      ((Label)grdCabeceraSPI.Rows[0].FindControl("lblNumSecRefCab")).Text + "," +
                      ((Label)grdCabeceraSPI.Rows[0].FindControl("lblNumTotRegCab")).Text + "," +
                      ((Label)grdCabeceraSPI.Rows[0].FindControl("lblTotValCab")).Text + "," +
                      ((Label)grdCabeceraSPI.Rows[0].FindControl("lblSumaCodContrplCab")).Text + "," +
                      ((Label)grdCabeceraSPI.Rows[0].FindControl("lblCtaCoopCab")).Text);
            L.Add(s);


            for (int i = 0; i < grdDetalle.Rows.Count; i++)
            {
                s = ("" + ((Label)grdDetalle.Rows[i].FindControl("lblFechaDetSPI")).Text + "," +
                      ((Label)grdDetalle.Rows[i].FindControl("lblNumSecRefDetSPI")).Text + "," +
                      ((Label)grdDetalle.Rows[i].FindControl("lblOrigenOrdenPagoDetSPI")).Text + "," +
                      ((Label)grdDetalle.Rows[i].FindControl("lblCodigo1DetSPI")).Text + "," +
                      ((Label)grdDetalle.Rows[i].FindControl("lblValorDetSPI")).Text + "," +
                      ((Label)grdDetalle.Rows[i].FindControl("lblConceptoOrdenPagoDetSPI")).Text + "," +
                      ((Label)grdDetalle.Rows[i].FindControl("lblCuentaDepDetSPI")).Text + "," +
                      ((Label)grdDetalle.Rows[i].FindControl("lblNumCuentaDetSPI")).Text + "," +
                      ((Label)grdDetalle.Rows[i].FindControl("lblCodigo2DetSPI")).Text + "," +
                      ((Label)grdDetalle.Rows[i].FindControl("lblNomSocioDetSPI")).Text + "," +
                      ((Label)grdDetalle.Rows[i].FindControl("lblSucursalDetSPI")).Text + "," +
                      ((Label)grdDetalle.Rows[i].FindControl("lblCtaDestinoDetSPI")).Text + "," +
                      ((Label)grdDetalle.Rows[i].FindControl("lblTipCueDepDetSPI")).Text + "," +
                      ((Label)grdDetalle.Rows[i].FindControl("lblDuenioDepDetSPI")).Text + "," +
                      ((Label)grdDetalle.Rows[i].FindControl("lblObsDetSPI")).Text + "," +
                      ((Label)grdDetalle.Rows[i].FindControl("lblCedulaDestinoDetSPI")).Text);
                L.Add(s);
            }


            t.cierra();


            agregarTexto(L);

            rutazip = r.pathTemp + @"temp\SPI1.txt";
            string md5 = r.pathTemp + @"temp\SPI1.md5";
            ruta = r.pathTemp + @"temp\SPI1";

            Checksum chk = new Checksum();
            string cod_hash = chk.CalculateFileHash(rutazip, Algorithm.MD5);

            DateTime fechaEspecifica = new DateTime(2025, 5, 1);

            DateTime hoy = DateTime.Today;

            if (Convert.ToDateTime(hoy.ToString("dd/MM/yyyy")) >= Convert.ToDateTime(fechaEspecifica.ToString("dd/MM/yyyy")))
            {
                cod_hash = chk.CalculateFileHash(rutazip, Algorithm.SHA256);
                md5 = r.pathTemp + @"temp\SPI1.sha256";
            }

            FileStream outstream = new FileStream(md5, FileMode.OpenOrCreate, FileAccess.Write);
            StreamWriter writer1 = new StreamWriter(outstream);
            writer1.WriteLine(cod_hash.ToLower() + "  " + @"c:\SPI1\spi1.txt");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR DOCUMENTO SPI1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR DOCUMENTO SPI1");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnGeneraSPI1_Click(object sender, EventArgs e)
    {
        ImpArchivo();
    }

    protected void btnActualizarSPI1_Click(object sender, EventArgs e)
    {
        if(txtNumSecReferencia.Text.Length == 0 || txtNumSecReferencia.Text == "0")
        {
            grabarSPI1();
        }
        else
        {
            OKMessageBox1.ShowMessage("No se puede volver a grabar el SPI.");
        }
        
        //actualizarSPI1();
    }

    void actualizarSPI1()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        string sPVError = "", sError;

        try
        {
            bool r = (new clsSPI(objGen)).ActualizarSPI1(objUse.SCodigoEmp, ((Label)grdCabeceraSPI.Rows[0].FindControl("lblNumSecRefCab")).Text, out sPVError, out sError);
            if (r && sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    cargarGRIDS();
                    OKMessageBox1.ShowMessage("SPI 1 Cerrado satisfactoriamente!");
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: ACTUALIZAR SPI1", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ACTUALIZAR SPI1");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: ACTUALIZAR SPI1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ACTUALIZAR SPI1");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ACTUALIZAR SPI1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ACTUALIZAR SPI1");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkMarcarDet_CheckedChanged(object sender, EventArgs e)
    {
        calcularNumeroItems();
    }

    void calcularNumeroItems()
    {
        int totalItems = 0;
        decimal totalValor = 0;
        bool isChecked = false;

        for (int i = 0; i < grdDetalleSPI.Rows.Count; i++)
        {
            isChecked = ((CheckBox)grdDetalleSPI.Rows[i].FindControl("chkMarcarDet")).Checked;
            if (isChecked)
            {
                totalItems++;
                totalValor += Convert.ToDecimal(((Label)grdDetalleSPI.Rows[i].FindControl("lblValorDet")).Text);
            }
        }

        lblTotalItems.Text = Convert.ToString(totalItems);
        lblTotalValor.Text = Convert.ToString(totalValor);
    }

    protected void btnRevisarSPI1_Click(object sender, EventArgs e)
    {
        if(txtNumSecReferencia.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Debe ingresar el numero de secuencia de referencia para revisar SPI.");
        }else
        {
            btnGeneraSPI1.Visible = true;
            capa_cabecera.Visible = true;
            capa_detalle.Visible = true;
            capa_detalle_pend.Visible = false;
            cargarGRIDS();
        }
    }

    protected void txtNumSecReferencia_TextChanged(object sender, EventArgs e)
    {
        if(txtNumSecReferencia.Text.Length == 0 || txtNumSecReferencia.Text == "0")
        {
            btnGeneraSPI1.Visible = false;
        }
        else
        {
            btnRevisarSPI1_Click(null, null);
            btnGeneraSPI1.Visible = true;
        }
    }

    protected void btnTransPendientes_Click(object sender, EventArgs e)
    {
        capa_cabecera.Visible = false;
        capa_detalle.Visible = false;
        capa_detalle_pend.Visible = true;
        btnGeneraSPI1.Visible = false;        

        txtNumSecReferencia.Text = "0";

        cargarDetSPI1();
        if(grdDetalleSPI.Rows.Count > 0)
        {
            calcularNumeroItems();
        }
        else
        {
            lblTotalItems.Text = "0";
            lblTotalValor.Text = "0.00";
        }
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        string sPVError, sError;

        try
        {
            DataSet ds = (new clsSPI(objGen)).ConsultaSPI1(objUse.SCodigoEmp, txtFechaInicial.Text, txtFechaFinal.Text, out sPVError, out sError);
            if(sError.Length == 0)
            {
                if(sPVError.Length == 0)
                {
                    grdConsultaSPI.DataSource = ds.Tables[0];
                    grdConsultaSPI.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: CONSULTA SPI1", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CONSULTA SPI1");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: CONSULTA SPI1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CONSULTA SPI1");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA SPI1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTA SPI1");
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