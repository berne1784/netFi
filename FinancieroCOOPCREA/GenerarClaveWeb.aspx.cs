using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatos;
using CapaDatosObjetos;
using System.Data;
using System.Collections.Specialized;
using System.IO;
using Neodynamic.SDK.Web;
using CapaDeValidacion;

public partial class GernerarClaveWeb : System.Web.UI.Page
{
    string Pverror;
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string sMensaje;
    const string PRINTER_COMMANDS = "-PrinterCommands";
    const string CODIGO_OPCION = "C16_F_GENERA_CLAVE";
    protected void Page_Load(object sender, EventArgs e)
    {
        preparaImpresionNeo();
        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb2_OkButtonPressed);
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        if (!IsPostBack)
        {
            txtNomSocio .Attributes.Add("readonly", "readonly");
            txtCodSocio.Focus();
        }


         lblCU.Text = Request.QueryString["valor1"];
         if (Page.Request.QueryString["valor1"] != null && !IsPostBack)
         {
             txtCodSocio.Text = Request.QueryString["valor2"];
             btnRegresar.Visible = true;
             CargarDatos();
         }

    }
    void omb2_OkButtonPressed(object sender, EventArgs args)
    {
        Imprimir();
    }
    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        Imprimir();
    }
    r2d2 r = new r2d2();
    private void preparaImpresionNeo()
    {

        if (WebClientPrint.ProcessPrintJob(Request))
        {

            //agregarTexto();

            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);

            //full path of the txt file to be printed



            string sIP = Request.UserHostAddress;
           // string txtFilePath = @"~\tmpo\gecla_" + sIP + ".txt";
            //string txtFilePath = r.pathTemp + @"temp\gdb_" + sIP + ".txt";
            string txtFilePath = r.pathTemp + @"temp\GenClave_" + sIP + ".txt";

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
    protected void CargarDatos()
    {
        try
        {
            if (txtCodSocio.Text.Length != 0)
            {

                grdDatosSocio.Visible = true;
                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];


                r2d2 rd = new r2d2();
                List<string> L = rd.sith(txtCodSocio.Text);
                txtCodSocio.Text = L[0].ToString();


                //DataSet dt1 = ((new clsInformacion(objGen)).CargarDatosSql("select socios.codigo_socio, MCLI_NUMERO_ID ,MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT ||' '|| MCLI_NOMBRES NOMBRES, EMAIL, SOCIOS_SOLISOC_DATOS_GENERALES.SING_TELEFONO_CELULAR Telefono from socios,SOCIOS_SOLISOC_DATOS_GENERALES where socios.codigo_socio=" + txtCodSocio.Text + " and SOCIOS_SOLISOC_DATOS_GENERALES.codigo_socio=" + txtCodSocio.Text + "", out sError));
                DataSet dt1 = ((new clsInformacion(objGen)).CargarDatosSql("SELECT codigo_socio, mcli_numero_id, nombres_socio as nombres, email, numero_celular_socio as telefono FROM v_datos_socios WHERE codigo_socio = " + txtCodSocio.Text, out sError));
                if (sError.Length == 0)
                {
                    txtNomSocio.Text = dt1.Tables[0].Rows[0]["NOMBRES"].ToString();
                    lblCedula.Text = dt1.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
                    lblTelef.Text = dt1.Tables[0].Rows[0]["Telefono"].ToString();
                    lblEmail.Text = dt1.Tables[0].Rows[0]["EMAIL"].ToString();

                    grdDatosSocio.DataSource = dt1.Tables[0];
                    grdDatosSocio.DataBind();

                    if (grdDatosSocio.Rows.Count != 0)
                    {
                        btnGenerar.Enabled = true;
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
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar el Codigo del Socio...");
                txtNomSocio.Text = null;
                grdDatosSocio.Visible = false;
                btnGenerar.Enabled = false;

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
    /*private void agregarTexto(List<string> L, bool q)
    {
        r2d2 r = new r2d2();

        string sIP = Request.UserHostAddress;
        string fic = r.pathTemp + @"temp\gdb_" + sIP + ".txt";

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

        if (q)
        {
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);
            //ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);
        }
        else
        {
            try
            {
                Response.ContentType = "text/plain";
                //fic = "temp/" + "rtrn_" + sIP + ".txt";
                //Response.Redirect(fic);
                FileInfo file = new FileInfo(fic); // full file path on disk
                Response.ClearContent(); // neded to clear previous (if any) written content
                Response.AddHeader("Content-Disposition",
                    "attachment; filename=" + file.Name);
                Response.AddHeader("Content-Length", file.Length.ToString());

                Response.TransmitFile(file.FullName);
                Response.End();

            }
            catch { }
        }
    }*/


   /* private void agregarTexto(List<string> L)
    {

        string texto = "";
        string NewLine = "0x0A"; //LF byte in hex notation

        for (int i = 0; i < L.Count; i++)
            texto += L[i] + NewLine;
        HttpApplicationState app = HttpContext.Current.Application;
        app[PRINTER_COMMANDS] = texto;
        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);
        //ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);                                                                                            
    }*/

    private void agregarTexto(List<string> L)
    {
        string sIP = Request.UserHostAddress;
        //string fic = @"tmpo\gecla_" + sIP + ".txt";
        string fic = r.pathTemp + @"temp\GenClave_" + sIP + ".txt";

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
    void Imprimir()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            string Agencia = objUse.SNomAge.ToString();
            string NomUsuario = objUse.SNomApe.ToString();

            string s;
            List<string> L = new List<string>();
            s = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5);// +"         " + obj.SNomEmp;
            L.Add(s);
            s = (" ");
            L.Add(s);
            s = ("                  " + txtNomSocio.Text);
            L.Add(s);
            s = (" ");
            L.Add(s);

            s = ("                  " + lblTelef.Text);
            L.Add(s);
            //s = (" ");
            //s = "\n";
            //L.Add(s);

            s = ("                  " + lblEmail.Text);
            L.Add(s);
            //s = (" ");
            //L.Add(s);

            s = ("                  " + Agencia);
            L.Add(s);
            //s = (" ");
            //L.Add(s);

            s = ("                  " + NomUsuario);
            L.Add(s);
            s = (" ");
            L.Add(s);

            s = ("                  " + System.DateTime.Now.ToString("dd/MM/yy hh:mm")); //espacios 18
            L.Add(s);
            s = (" ");
            L.Add(s);
            s = (" ");
            L.Add(s);

            s = ("                                                               " + lblCodRamdom.Text);//espacios 63
            L.Add(s);
            //s = (" ");
            //L.Add(s);

            s = chr(27) + chr(64) + chr(27) + chr(33) + chr(0);
            L.Add(s);
            agregarTexto(L);
            //agregarTexto(L, chkImpD.Checked);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
            //ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + ex.Message + "');", true);
        }
 
    }
    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        CargarDatos();
    }
    protected void txtCodSocio_TextChanged(object sender, EventArgs e)
    {
        CargarDatos();
    }
    protected void btnGenerar_Click(object sender, EventArgs e)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            //DataSet dt1 = ((new clsInformacion(objGen)).CargarDatosSql("select codigo_socio,f_genera_clave_ramdom clave from socios where codigo_socio="+txtCodSocio.Text, out sError));
            DataSet dt1 = ((new clsInformacion(objGen)).CargarDatosSql("select codigo_socio, f_genera_clave_ramdom as clave from v_datos_socios where codigo_socio=" + txtCodSocio.Text, out sError));
            lblCodRamdom.Text = dt1.Tables[0].Rows[0]["clave"].ToString();

            if ((new clsInformacion(objGen)).Genera_Clave(txtCodSocio.Text, lblCedula.Text, lblCodRamdom.Text,out sMensaje, out sError))
            {
                if (sError.Length == 0)
                {
                    if (sMensaje == "6")
                    {
                        OKMessageBox1.ShowMessage("La Clave que se pretende Ingresar es igual a una clave Generada Anteriormente...", "CLAVE");
                        return;
                    }
                    else
                    {
                        OKMessageBox2.ShowMessage("Clave Generada Correctamente...", "CLAVE");
                    }
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR CLAVE WEB", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  GENERAR CLAVE WEB");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR CLAVE WEB", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  GENERAR CLAVE WEB");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR CLAVE WEB", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  GENERAR CLAVE WEB");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void btnRegresar_Click(object sender, EventArgs e)
    {
        Response.Redirect("informaciosocio.aspx?valor10=" + lblCU.Text + "&valor11=" + txtCodSocio.Text);
    }
}