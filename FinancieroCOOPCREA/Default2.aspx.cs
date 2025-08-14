using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using Neodynamic.SDK.Web;
using System.Globalization;
using System.Threading;
using CapaDeDatosSuministros;
using CapaDeValidacion;
using CapaDeDatosSeguridades;
using System.Data;
using System.Threading.Tasks;
using CapaDeDatosMantenimiento;
using System.Diagnostics;
using AjaxControlToolkit;

public partial class Default2 : System.Web.UI.Page
{
    const string CODIGO_OPCION = "Default2";
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    protected void Page_Load(object sender, EventArgs e)
    {
        string sMensajeErro, sEtiqueta;
        DataSet ds;
        //para configurar de forma personalizada la configuracion regional
        Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-US", false);
        CultureInfo forceDotCulture = new CultureInfo("en-US", true);
        forceDotCulture.NumberFormat.DigitSubstitution = DigitShapes.NativeNational;
        forceDotCulture.NumberFormat.NumberDecimalSeparator = ".";

        Thread.CurrentThread.CurrentCulture = forceDotCulture;

        preparaImpresionNeo();

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        objUsario objUser = (objUsario)Session["usuarios"];

        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb2_OkButtonPressed);

        if (!IsPostBack)
        {
            int aux = 0;
            verificaActivos();

            if (Session["ipUsuario"] != null)
            {
                txtMiIp.Text = Session["ipUsuario"].ToString();
                verificaSesion();
                aux = 1;
                Session["ipUsuario"] = null;
            }

            if (aux == 0)
            {
                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "DIREECION_IP", "ip('" + txtMiIp.Text + "');", true);
                Session["ipUsuario"] = Request.Form["param1"];
                string param2 = Request.Form["param1"];
            }

            MensajesUsuario(((objUsario)Session["usuarios"]).SCodigoUser, out ds, out sMensajeErro, out sEtiqueta);

            if (sMensajeErro.Length > 0)
            {
                OKMessageBox1.ShowMessage(sMensajeErro, sEtiqueta);
            }

            if (ds.Tables[0].Rows.Count != 0)
            {
                grdMensaje.DataSource = ds.Tables[0];
                grdMensaje.DataBind();
                ModalPopupExtender9.Show();
            }

        }
    }

    private void verificaActivos()
    {
        string mensaje, sPV_Error, sError;

        try
        {
            DataSet ds = (new clsSuministros((objGeneral)Session["servidor"])).verificaActBienesControlUsu(((objUsario)Session["usuarios"]).SCodigoUser,out mensaje,out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (mensaje.Length != 0)
                        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "MENSAJE", "mensajeInformativo('" + mensaje + "');", true);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : VERIFICA ACTIVOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                       
                    }
                    else
                    {
                        
                    }
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VERIFICA ACTIVOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    
                }
                else
                {
                    
                }
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VERIFICA ACTIVOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {

            }
            else
            {

            }
        }
    }

    private void verificaSesion()
    {
        string codigoMensaje, sPV_Error, sError;

        try
        {
            DataSet ds = (new clsSeguridad((objGeneral)Session["servidor"])).verificaSesion(((objUsario)Session["usuarios"]).SNombreMaquina, ((objUsario)Session["usuarios"]).SCodigoUser, "FINANCIERO",
                                                                            ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                            ((objUsario)Session["usuarios"]).SCodAge, txtMiIp.Text, "", "", "",
                                                                            "-1", out codigoMensaje, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : INGRESO SISTEMA", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox2.ShowMessage(sMensajeAUDI, "MENSAJE_BD : INGRESO SISTEMA");
                        return;
                    }
                    else
                    {
                        OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : INGRESO SISTEMA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox2.ShowMessage(sMensajeAUDI, "ERROR : INGRESO SISTEMA");
                    return;
                }
                else
                {
                    OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INGRESO SISTEMA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox2.ShowMessage(sMensajeAUDI, "Exception : INGRESO SISTEMA");
                return;
            }
            else
            {
                OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb2_OkButtonPressed(object sender, EventArgs args)
    {
        Session["servidor"] = null;
        Session["usuarios"] = null;
        Response.Redirect("~/default.aspx");
    }
    private void preparaImpresionNeo()
    {

        if (WebClientPrint.ProcessPrintJob(Request))
        {

            //agregarTexto();

            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);

            //full path of the txt file to be printed



            string sIP = Request.UserHostAddress;
            string txtFilePath = @"c:\tmpo\trn_" + sIP + ".txt";

            //create a temp file name for our txt file...
            string fileName = Guid.NewGuid().ToString("N") + System.IO.Path.GetExtension(txtFilePath);



            //Create a PrintFile object with the txt file
            PrintFile file = new PrintFile(txtFilePath, fileName);
            //Create a ClientPrintJob and send it back to the client!  


            ClientPrintJob cpj = new ClientPrintJob();
            //set file to print...

            cpj.BinaryPrinterCommands = System.IO.File.ReadAllBytes(txtFilePath);

            //cpj.PrintFile = file;

            //set client printer...
            if (useDefaultPrinter || printerName == "null")
                cpj.ClientPrinter = new DefaultPrinter();
            else
                cpj.ClientPrinter = new InstalledPrinter(printerName);
            //send it...
            cpj.SendToClient(Response);

        }
    }

    private void agregarTexto(List<string> L)
    {
        string sIP = Request.UserHostAddress;
        string fic = @"c:\tmpo\trn_" + sIP + ".txt";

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

    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
    }

    protected void cmdPrueba_Click(object sender, EventArgs e)
    {
        string s;

        List<string> L = new List<string>();

        s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);//elije recibo en TMU
        L.Add(s);



        s = " VIMASISTEM.";
        L.Add(s);

        s = " Modulo de impresion";
        L.Add(s);

        s = "==========================";
        L.Add(s);

        s = "Si puede leer esto, ha instalado correctamente";
        L.Add(s);
        s = "el cliente de impresion directa.";
        L.Add(s);
        s = "";
        L.Add(s);

        s = "Gracias";
        L.Add(s);

        s = "********************************";
        L.Add(s);

        s = @"" + chr(27) + @"" + chr(105);//corta en TMU
        L.Add(s);
        s = @"" + chr(27) + @"" + chr(64);
        L.Add(s);
        s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
        L.Add(s);

        agregarTexto(L);
    }

    protected void lnkbaja_Click(object sender, EventArgs e)
    {
        Response.Redirect("wcpp-2.0.0.8-installer.exe");
    }

    protected void chkCargarImpresoras_CheckedChanged(object sender, EventArgs e)
    {
        if (chkCargarImpresoras.Checked == true)
        {
            divImpresora.Visible = true;
        }
        else
        {
            divImpresora.Visible = false;
        }
    }

    public void MensajesUsuario(string sCodigoUsuario, out DataSet ds, out string sMensaje, out string sEtiqueta)
    {
        string sPv_Error = "";
        string sError = "";
        sMensaje = "";
        sEtiqueta = "";

        ds = null;

        try
        {
            ds = (new clsMantenimiento((objGeneral)Session["servidor"])).MensajesUsuarios(sCodigoUsuario, out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : MENSAJES USUARIO";
                    sMensaje = sPv_Error;
                }
                ProcesarMensajesDesdeDataSet(ds);
            }
            else
            {
                sEtiqueta = "ERROR : MENSAJES USUARIO";
                sMensaje = sError;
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

            sEtiqueta = "Exception : MENSAJES USUARIO";
            sMensaje = "Ha ocurrido un error al momento de recuperar los mensajes del usuario..." + ex + " " + sPv_Error + " error: " + sError;

            log.Error("MensajesUsuario: Exception : MENSAJES USUARIO >>>" + "Linea: " + linea + ">>> Mensaje" + ex.ToString());
        }
    }

    private void ProcesarMensajesDesdeDataSet(DataSet ds)
    {
        string sMensajeError = "", sEtiqueta = "";

        if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
        {
            return;
        }

        // Crear nuevo DataTable filtrado
        DataTable dtFiltrado = new DataTable();
        dtFiltrado.Columns.Add("Pn_codigo_mensaje");
        dtFiltrado.Columns.Add("pv_estado");

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            string mensajeTexto = row["MENSAJE"].ToString();

            if (!mensajeTexto.Contains("Favor autorizar el Pago de Factura Nro"))
            {
                DataRow nuevoRow = dtFiltrado.NewRow();
                nuevoRow["Pn_codigo_mensaje"] = row["CODIGO_MENSAJE"].ToString();
                nuevoRow["pv_estado"] = "R";
                dtFiltrado.Rows.Add(nuevoRow);
            }
        }

        if (dtFiltrado.Rows.Count > 0)
        {
            GuardarEstadoMensaje(((objUsario)Session["usuarios"]).SCodigoUser, dtFiltrado, out sMensajeError, out sEtiqueta);

            if (sMensajeError.Length == 0)
            {
                ModalPopupExtender9.Hide();
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            }
        }
        else
        {
            ModalPopupExtender9.Hide();
        }
    }

    private void GuardarEstadoMensaje(string sCodigoUsuario, DataTable dt, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sError = "";

        string sPV_Error;
        try
        {
            if ((new clsMantenimiento((objGeneral)Session["servidor"])).GuardarEstadosMensajes(sCodigoUsuario, dt, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR MENSAJE";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR MENSAJE";
                sMensajeError = sPV_Error;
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

            sEtiqueta = "Exception : MENSAJES USUARIO";
            sMensajeError = "Ha ocurrido un error al momento de recuperar los mensajes del usuario...";

            log.Error("GuardarEstadoMensaje: Exception : MENSAJES USUARIO >>>" + "Linea: " + linea + ">>> Mensaje" + ex.ToString());
        }
    }
}