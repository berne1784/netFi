using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaSPI;
using Ionic.Zip;
using CapaMD5;
using System.IO;
using Neodynamic.SDK.Web;
using CapaDeDatosCaja;
using System.Diagnostics;
using CapaDeValidacion;

public partial class SPI_SPI2 : System.Web.UI.Page
{
    string sPVError, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "BC4_CAR_ACRE_SPI2";
    protected void Page_Load(object sender, EventArgs e)
    {
        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb2_OkButtonPressed);
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            ListarCabecera();
            ListaCuenta();
            btnDescargarZip.Enabled = false;

            chkHabilitaDescarga_CheckedChanged(null, null);
        }
    }

    r2d2 r = new r2d2();

    private void agregarTexto(List<string> L)
    {
        string sIP = Request.UserHostAddress;
        string fecha = System.DateTime.Now.ToString("dd_MM_yyyy");
        string fic = r.pathTemp + @"temp\SPI3.txt";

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
                    for (int col = 0; col < cols.Length; col++)
                        dtCab.Columns.Add(new DataColumn("Column" + (col + 1).ToString()));

                    DataRow drCab = dtCab.NewRow();
                    for (int cIndex = 0; cIndex < cols.Length; cIndex++)
                    {
                        drCab[cIndex] = cols[cIndex];
                    }

                    dtCab.Rows.Add(drCab);
                }
                else
                {
                    if (cont == 2)
                    {
                        for (int col = 0; col < cols.Length; col++)
                            dtDet.Columns.Add(new DataColumn("Column" + (col + 1).ToString()));
                    }
                    DataRow drDet = dtDet.NewRow();
                    for (int cIndex = 0; cIndex < cols.Length; cIndex++)
                    {
                        drDet[cIndex] = cols[cIndex];
                    }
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

    public void GuardarSPI2(DataSet ds)
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            string Secuencia;
            if ((new clsSPI(objGen)).GuardarCabDetSPI2(ds, ((objUsario)Session["usuarios"]).SCodigoUser, out Secuencia, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Los Datos de Guardaron Satisfactoriamente...");
                    ListarCabecera();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DATOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR DATOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: GUARDAR DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    void ListarCabecera()
    {
        try
        {
            lblMensajeIni.Text = null;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = (new clsSPI(objGen)).CargarDatosSql("select * from CAPTA_CABECERA_SPI WHERE ENTREGADO='N' ORDER BY SECUENCIA", out sError);
            if (sError.Length == 0)
            {
                grdCabecera.DataSource = ds.Tables[0];
                grdCabecera.DataBind();
            }
            else
            {
                lblMensajeIni.Text = "1";
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: LISTAR DATOS CABECERA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR DATOS CABECERA");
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
            lblMensajeIni.Text = "1";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR DATOS CABECERA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR DATOS CABECERA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListaCuenta()
    {
        try
        {
            lblMensajeIni.Text = null;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = (new clsSPI(objGen)).CargarDatosSql("SELECT CUENTA FROM CAPTA_SPI_CUENTAS_COOPERATIVAS", out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    lblCuenta.Text = ds.Tables[0].Rows[0]["CUENTA"].ToString();
                }
                else
                {
                    lblMensajeIni.Text = "1";
                    OKMessageBox1.ShowMessage("No Existe Configurado la cuenta en la Tabla CAPTA_SPI_CUENTAS_COOPERATIVAS");
                    return;
                }
            }
            else
            {
                lblMensajeIni.Text = "1";
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: LISTA CUENTAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA CUENTAS");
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
            lblMensajeIni.Text = "1";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA CUENTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA CUENTAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListarDetalle()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = (new clsSPI(objGen)).RecuperaDetalleSPI2(lblNumSecuencia.Text, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdDetalle.DataSource = ds.Tables[0];
                    grdDetalle.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR DATOS DETALLE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR DATOS DETALLE");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: LISTAR DATOS DETALLE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR DATOS DETALLE");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR DATOS DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR DATOS DETALLE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb2_OkButtonPressed(object sender, EventArgs args)
    {
        try
        {
            string sOUTBloqueo, aux = "", sMensajeError, sEtiqueta;

            for (int i = 0; i < grdDetalle.Rows.Count; i++)
            {
                if (((Label)grdDetalle.Rows[i].FindControl("lblAcreditaGRDDET")).Text.Trim() == "S")
                {
                    PagosCreditos(((Label)grdDetalle.Rows[i].FindControl("lblNumCuenLocalidadGRDDET")).Text, out sOUTBloqueo, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length == 0)
                    {
                        aux = aux + " " + sOUTBloqueo;
                    }
                    else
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
            }

            if (aux.Length != 0)
            {
                OKMessageBox1.ShowMessage("Se ha realizado el bloqueo o pagos de crédito.");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR PAGOS CRÉDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR PAGOS CRÉDITO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void PagosCreditos(string sCuenta,out string sOUTBloqueo, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        sOUTBloqueo = "";
        string sBloqueo = "", sPV_Error = "";

        try
        {
            if ((new clsCaja((objGeneral)Session["servidor"])).PagarCreditoTransacciones(((objUsario)Session["usuarios"]).SCodigoEmp, "1",
                                                               "1", "3", sCuenta, ((objUsario)Session["usuarios"]).SCodSuc,
                                                               ((objUsario)Session["usuarios"]).SCodigoUser, out sBloqueo, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    sOUTBloqueo = sBloqueo;
                }
                else
                {
                    sMensajeError = sPV_Error;
                    sEtiqueta = "MENSAJE_BD : PAGOS CRÉDITO TRANSACCIONES";
                }
            }
            else
            {
                sEtiqueta = "ERROR : PAGOS CRÉDITO TRANSACCIONES";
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

            sEtiqueta = "Exception : PAGOS CRÉDITO TRANSACCIONES";
            sMensajeError = "Ha ocurrido un error al momento de guardar los pagos de crédito..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    void GuadarCabDetArchivo()
    {
        try
        {

            if (lblNumSecuencia.Text.Length != 0)
            {
                DataSet dtA = new DataSet();

                DataTable dt = new DataTable("DETALLE");

                dt.Columns.Add("Pn_numero_referencia");
                dt.Columns.Add("Pn_det_numero_secuencial");

                for (int i = 0; i < grdDetalle.Rows.Count; i++)
                {
                    DataRow dw = dt.NewRow();

                    dw["Pn_numero_referencia"] = ((Label)grdDetalle.Rows[i].FindControl("lblNumReferenciaGRDDET")).Text;
                    dw["Pn_det_numero_secuencial"] = ((Label)grdDetalle.Rows[i].FindControl("lblNumSecuencialGRDDET")).Text;

                    dt.Rows.Add(dw);
                }

                dtA.Tables.Add(dt);

                objGeneral objGen = (objGeneral)Session["servidor"];
                if ((new clsSPI(objGen)).SaveCabDetSPI2(lblNumSecuencia.Text, dtA, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, out sPVError, out sError))
                {
                    if (sPVError.Length == 0)
                    {
                        OKMessageBox2.ShowMessage("Los Datos se Guardaron Exitosamente...");
                        btnDescargarZip.Enabled = true;

                        btnGuardar.Enabled = false;
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DATOS DETALLE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR DATOS DETALLE");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: GUARDAR CABECERA DETALLE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR CABECERA DETALLE");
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
                OKMessageBox1.ShowMessage("Tiene que seleccionar un registro de la Cabecera...");
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR CABECERA DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR CABECERA DETALLE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void ArchivoCabDetalle(string sSecuencia)
    {
        string ruta, rutaPrin, rutazip;
        string Fecha, lvCodError;
        try
        {
            Fecha = System.DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss");
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = (new clsSPI(objGen)).RecuperaCabDet(sSecuencia, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ARCHIVO CABECERA DETALLE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ARCHIVO CABECERA DETALLE");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: ARCHIVO CABECERA DETALLE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ARCHIVO CABECERA DETALLE");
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

            s = ("" + ds.Tables[0].Rows[0]["FECHA_COMPENSA"] + "," +
                      ds.Tables[0].Rows[0]["NUM_OPI_ACREDITAR"] + "," +
                      ds.Tables[0].Rows[0]["NUMERO_CORTE"] + "," +
                      lblCuenta.Text);
            L.Add(s);


            for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
            {
                if (ds.Tables[1].Rows[i]["ACREDITA"].ToString() == "S")
                {
                    s = ("" + ds.Tables[1].Rows[i]["NUMERO_REFERENCIA"] + "," +
                                  ds.Tables[1].Rows[i]["NUMERO_SECUENCIAL"] + "," +
                                  ds.Tables[1].Rows[i]["NUMERO_COMPROBANTE"] + "," +
                                  Fecha + "," +
                                  "1" + "," +
                                  ds.Tables[1].Rows[i]["CUENTA_CORRIENTE_ORDENANTE"]);
                    L.Add(s);
                }
                else
                {
                    DataSet sDetalle = (new clsSPI(objGen)).VerificaAcreditacion(sSecuencia, ds.Tables[1].Rows[i]["NUMERO_REFERENCIA"].ToString(), ds.Tables[1].Rows[i]["NUMERO_SECUENCIAL"].ToString(), out sPVError, out lvCodError, out sError);
                    if (sError.Length == 0)
                    {
                        if (lvCodError.Length == 0)
                        {
                            s = ("" + ds.Tables[1].Rows[i]["NUMERO_REFERENCIA"] + "," +
                                      ds.Tables[1].Rows[i]["NUMERO_SECUENCIAL"] + "," +
                                      ds.Tables[1].Rows[i]["NUMERO_COMPROBANTE"] + "," +
                                      Fecha + "," +
                                      sPVError + "," +
                                      ds.Tables[1].Rows[i]["CUENTA_CORRIENTE_ORDENANTE"]);
                            L.Add(s);
                        }
                        else
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR ARCHIVO DETALLE", lvCodError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR ARCHIVO DETALLE");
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
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: GENERAR ARCHIVO DETALLE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR ARCHIVO DETALLE");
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

            t.cierra();

            agregarTexto(L);

            rutazip = r.pathTemp + @"temp\SPI3.txt";
            string md5 = r.pathTemp + @"temp\SPI3.md5";
            ruta = r.pathTemp + @"temp\SPI3";

            clsMD5 Codigo = new clsMD5();
            string cod_hash = Codigo.CalculateFileHash(rutazip, clsMD5.Algorithm.MD5);

            DateTime fechaEspecifica = new DateTime(2025, 5, 1);

            DateTime hoy = DateTime.Today;

            if (Convert.ToDateTime(hoy.ToString("dd/MM/yyyy")) >= Convert.ToDateTime(fechaEspecifica.ToString("dd/MM/yyyy")))
            {
                cod_hash = Codigo.CalculateFileHash(rutazip, clsMD5.Algorithm.SHA256);
                md5 = r.pathTemp + @"temp\SPI3.sha256";
            }

            FileStream outstream = new FileStream(md5, FileMode.OpenOrCreate, FileAccess.Write);
            StreamWriter writer1 = new StreamWriter(outstream);
            writer1.WriteLine(cod_hash.ToLower() + "  " + @"c:\SPI3\SPI3.txt");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ARCHIVO CABECERA DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ARCHIVO CABECERA DETALLE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void DatosArchivoSPI4(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = (new clsSPI(objGen)).GenreraArchivoPSI4(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdSecuencia.DataSource = ds.Tables[0];
                    grdSecuencia.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DATOS SPI4";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS SPI4";
                sMensajeError = sError;
            }
        }
        catch(Exception ex)
        {
            sEtiqueta = "Exception : DATOS SPI4";
            sMensajeError = "" + ex;
        }
    }


    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        GuadarCabDetArchivo();
    }

    protected void grdCabecera_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblNumSecuencia.Text = ((Label)grdCabecera.SelectedRow.FindControl("lblSecuenciaGRDCAB")).Text;

            ListarDetalle();

            btnGuardar.Enabled = true;
            btnDescargarZip.Enabled = false;
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR DATOS CABECERA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR DATOS CABECERA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkHabilitaDescarga_CheckedChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        grdSecuencia.Visible = false;

        grdSecuencia.DataSource = null;
        grdSecuencia.DataBind();

        DatosArchivoSPI4(out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
        }

        if (chkHabilitaDescarga.Checked == true)
            grdSecuencia.Visible = true;
    }

    protected void grdSecuencia_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string sSecuencia = ((Label)grdSecuencia.SelectedRow.FindControl("lblSecuenciaGRDSEC")).Text;

            if (sSecuencia.Length != 0)
                ArchivoCabDetalle(sSecuencia);
            else
                OKMessageBox1.ShowMessage("No existe la Secuencia para descargar el archivo...");
        }
        catch(Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DECARGAR .ZIP GRD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DECARGAR .ZIP GRD");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnSubirArchivo_Click(object sender, EventArgs e)
    {
        if (fuplArchivo.HasFile)
        {
            string SavePath = @"C:\tmpo\";
            DataSet ds;
            string ErrorDS;

            string ruta;
            ruta = fuplArchivo.FileName;
            SavePath += ruta;
            fuplArchivo.SaveAs(SavePath);

            ds = ConvertToDataTable1(SavePath, out ErrorDS);
            if (ErrorDS.Length == 0)
            {
                GuardarSPI2(ds);
            }
            else
            {
                OKMessageBox1.ShowMessage(ErrorDS);
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Seleccionar un Archivo...");
        }
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta seguro de Guardar la Información?");
    }

    protected void btnDescargarZip_Click(object sender, EventArgs e)
    {
        ArchivoCabDetalle(lblNumSecuencia.Text);
    }
}