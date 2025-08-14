using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosIncentivos;
using Neodynamic.SDK.Web;
using CapaDeValidacion;

public partial class Incentivos_MantenimientoTransacciones : System.Web.UI.Page
{
    string sError, sPVError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;

    const string PRINTER_COMMANDS = "-PrinterCommands";
    const string CODIGO_OPCION = "I3_MAN_TRANSA_INCENTIVOS";

    protected void Page_Load(object sender, EventArgs e)
    {
        preparaImpresionComandos();

        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);

        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OkButtonPressed);

        if (!IsPostBack)
        {
            txtTotTransa.Text = "0.00";
            txtSaldosIncentivos.Text = "0.00";
            txtFechaTransa.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            ddlIngresoEgreso_SelectedIndexChanged(null, null);
            ListarConcepIncentivos();
            ListObsequios();
        }
    }

    private void preparaImpresionComandos()
    {
        if (WebClientPrint.ProcessPrintJob(Request))
        {
            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);

            //Create a ClientPrintJob and send it back to the client!
            ClientPrintJob cpj = new ClientPrintJob();
            //set ESC/POS commands to print...
            HttpApplicationState app = HttpContext.Current.Application;
            object printerCommands = app[PRINTER_COMMANDS];
            cpj.PrinterCommands = printerCommands.ToString();
            cpj.FormatHexValues = true;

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
        string texto = "";
        string NewLine = "0x0A"; //LF byte in hex notation

        for (int i = 0; i < L.Count; i++)
            texto += L[i] + NewLine;
        HttpApplicationState app = HttpContext.Current.Application;
        app[PRINTER_COMMANDS] = texto;
        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);

    }

    r2d2 r = new r2d2();
    /*private void agregarTexto(List<string> L)
    {
        string sIP = Request.UserHostAddress;

        string fic = r.pathTemp + @"temp\ImpComTransaIncen_" + sIP + ".txt";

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

    }*/

    void CargarDatos()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            r2d2 rd = new r2d2();
            List<string> L = rd.sith(txtCodigoSocio.Text);
            txtCodigoSocio.Text = L[0].ToString();

            DataSet ds = ((new clsIncentivos(objGen)).CargarDatosSocio(txtCodigoSocio.Text, out sError, out sPVError));
            if (sError.Length == 0)
            {
                txtNombresSocio.Text = ds.Tables[0].Rows[0]["NOMBRES"].ToString();
                txtSaldosIncentivos.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["SALDO_INCENTIVOS"].ToString()).ToString("###,##0.00");

                if (lblAccion.Text.Length == 0)
                {
                    txtCodMovi.Text = null;
                    ddlIncentivos.SelectedIndex = 0;
                    ddlIncentivos_SelectedIndexChanged(null, null);
                    txtFechaTransa.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
                    ddlIngresoEgreso.SelectedIndex = 0;
                    txtCodIE.Text = "I";
                    lblEtiObsequio.Visible = false;
                    ddlObsequio.Visible = false;
                    txtObservaciones.Text = null;
                    txtSaldoTransa.Text = "0.00";
                    txtNumComprobante.Text = null;
                    lblCodEmpresa.Text = null;
                    lblCodSucursal.Text = null;
                    txtTotTransa.Enabled = true;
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
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    void ListarTransacciones()
    {
        try
        {
            DataSet dt = (new clsIncentivos((objGeneral)Session["servidor"])).CargarLSTTransacciones(txtCodigoSocio.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, txtFechaIni.Text, txtFechaFin.Text, "N", out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdTransacciones.DataSource = dt.Tables[0];
                    grdTransacciones.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR TRANSACCIONES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR TRANSACCIONES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR TRANSACCIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR TRANSACCIONES");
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
         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR TRANSACCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR TRANSACCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListarConcepIncentivos()
    {
        try
        {
            DataSet dt = (new clsIncentivos((objGeneral)Session["servidor"])).CargarLSTConceptoIncentivo(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlIncentivos.DataValueField = "CODIGO";
                    ddlIncentivos.DataTextField = "DESCRIPCION";

                    ddlIncentivos.DataSource = dt.Tables[0];
                    ddlIncentivos.DataBind();

                    ddlIncentivos_SelectedIndexChanged(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR CONCEPTOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR CONCEPTOS");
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
             
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR CONCEPTOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR CONCEPTOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR CONCEPTOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR CONCEPTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    void GrabarTransa()
    {
        try
        {
            string CodigoMovi = "", CodMoviSalida = "";
            if (lblAccion.Text == "GRABAR")
            {
                lblCodEmpresa.Text = ((objUsario)Session["usuarios"]).SCodigoEmp;
                lblCodSucursal.Text = ((objUsario)Session["usuarios"]).SCodSuc;
                lblCodUsuElimina.Text = "0";
                lblEstado.Text = "N";
                CodigoMovi = "0";
            }
            else
            {
                lblCodUsuElimina.Text = ((objUsario)Session["usuarios"]).SCodigoUser;
                lblEstado.Text = "E";
                CodigoMovi = txtCodMovi.Text;
            }

            if (ddlIngresoEgreso.SelectedValue == "I")
            {
                lblCodObsequio.Text = "0";
            }
            else
            {
                lblCodObsequio.Text = ddlObsequio.SelectedValue;
                if (Convert.ToDecimal(txtTotTransa.Text) > Convert.ToDecimal(txtSaldosIncentivos.Text))
                {
                    OKMessageBox1.ShowMessage("El Valor de la Transacción no puede ser Mayor al Saldo Total...");
                    return;
                }
            }

            string Mensaje;
            if ((new clsIncentivos((objGeneral)Session["servidor"])).GrabarTransacciones(lblAccion.Text, txtCodigoSocio.Text, txtCodIncentivo.Text,
                                                                                          txtNumComprobante.Text, txtFechaTransa.Text,
                                                                                          txtCodIE.Text, txtTotTransa.Text, txtObservaciones.Text,
                                                                                          lblCodEmpresa.Text, lblCodSucursal.Text,
                                                                                          ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                          txtSaldoTransa.Text, lblCodUsuElimina.Text, txtFechaTransa.Text, lblEstado.Text, CodigoMovi,lblCodObsequio.Text, out CodMoviSalida, out Mensaje, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    txtCodMovi.Text = CodMoviSalida;
                    if (lblAccion.Text == "GRABAR")
                    {
                        OKMessageBox2.ShowMessage(Mensaje);
                        CargarDatos();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(Mensaje);
                        CargarDatos();
                    } 
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR TRANSACCIONES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR TRANSACCIONES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR TRANSACCIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR TRANSACCIONES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR TRANSACCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR TRANSACCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void IngresoEgreso()
    {
        try
        {
            if (ddlIngresoEgreso.SelectedValue == "I")
            {
                txtSaldoTransa.Text = Convert.ToDecimal(Convert.ToDecimal(txtSaldosIncentivos.Text) + Convert.ToDecimal(txtTotTransa.Text)).ToString("###,##0.00");
            }
            else
            {
                txtSaldoTransa.Text = Convert.ToDecimal(Convert.ToDecimal(txtSaldosIncentivos.Text) - Convert.ToDecimal(txtTotTransa.Text)).ToString("###,##0.00");
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INGRESOS/EGRESOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INGRESOS/EGRESOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListObsequios()
    {
        try
        {
            DataSet ds = (new clsIncentivos((objGeneral)Session["servidor"])).ListaObsequiosTransa(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlObsequio.DataValueField = "CODIGO_OBSEQUIO";
                    ddlObsequio.DataTextField = "DESCRIPCION";

                    ddlObsequio.DataSource = ds.Tables[0];
                    ddlObsequio.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTA OBSEQUIOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTA OBSEQUIOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA OBSEQUIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA OBSEQUIOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA OBSEQUIOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA OBSEQUIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    void ValorObsequios()
    {
        try
        {
            DataSet ds = (new clsIncentivos((objGeneral)Session["servidor"])).ListaObsequiosTransa(ddlObsequio.SelectedValue, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    txtTotTransa.Text = ds.Tables[0].Rows[0]["VALOR_EQUIVALENCIA"].ToString();
                    txtTotTransa_TextChanged(null, null);
                }
                else
                {
             
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : VALOR OBSEQUIOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : VALOR OBSEQUIOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALOR OBSEQUIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALOR OBSEQUIOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALOR OBSEQUIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALOR OBSEQUIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ImprimirComprobante()
    {
        //objUsario obj = (objUsario)Session["usuarios"];

        try
        {
            objUsario obj = (objUsario)Session["usuarios"];

            string s;
            List<string> L = new List<string>();

            //s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);//elije recibo en TMU
            //L.Add(s);
            string ESC = "0x1B"; //ESC byte in hex notation

            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);

            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);

            s = ("    " + obj.SNomEmp);
            L.Add(s);

            s = ("    Código del Socio: " + txtCodigoSocio.Text);
            L.Add(s);

            s = ("    Nombre del Socio: " + txtNombresSocio.Text);
            L.Add(s);

            s = ("    Cod. Movimiento: " + txtCodMovi.Text);
            L.Add(s);

            s = ("    # Comprobante: " + txtNumComprobante.Text);
            L.Add(s);

            s = ("    I/E: " + ddlIngresoEgreso.SelectedItem);
            L.Add(s);

            if (ddlIngresoEgreso.SelectedValue == "E")
            {
                s = ("    Obsequio: " + ddlObsequio.SelectedItem);
                L.Add(s);
            }

            s = ("    Total Transacción: " + txtTotTransa.Text);
            L.Add(s);

            s = ("    Fecha de Impresion: " + System.DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
            L.Add(s);

            s = "";
            L.Add(s);

            s = "";
            L.Add(s);

            s = ("__________________________");
            L.Add(s);
            s = ("  Responsable Cooperativa");
            L.Add(s);

            s = (" " + obj.SNomApe);
            L.Add(s);

            s = ("");
            L.Add(s);

            s = ("");
            L.Add(s);

            s = ("__________________________");
            L.Add(s);
            s = ("      Recibi Conforme");
            L.Add(s);

            s = " " + txtNombresSocio.Text;
            L.Add(s);

            s = "";
            L.Add(s);

            /*s = ("    ~~~~~GRACIAS POR SU PAGO~~~~~");
            L.Add(s);*/

            //s = @"" + chr(27) + @"" + chr(105);//corta en TMU
            //L.Add(s);
            //s = @"" + chr(27) + @"" + chr(64);
            //L.Add(s);
            //s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
            //L.Add(s);

            agregarTexto(L);
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR COMPROBANTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR COMPROBANTE");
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
        lblAccion.Text = null;
        lblAccion.Text = "ELIMINAR";
        GrabarTransa();
        ListarTransacciones();

        omb_NO1ButtonPressed(null, null);
    }

    void omb_OkButtonPressed(object sender, EventArgs args)
    {
        SINOMessageBox2.ShowMessage("¿Desea Imprimir el Comprobante?");
    }

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        ImprimirComprobante();
    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        txtCodMovi.Text = null;
        txtCodigoSocio.Text = null;
        txtNombresSocio.Text = null;
        ddlIncentivos.SelectedIndex = 0;
        ddlIncentivos_SelectedIndexChanged(null, null);
        txtFechaTransa.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        ddlIngresoEgreso.SelectedIndex = 0;
        ddlIngresoEgreso_SelectedIndexChanged(null, null);
        txtTotTransa.Text = "0.00";
        txtObservaciones.Text = null;
        txtSaldoTransa.Text = null;
        txtNumComprobante.Text = null;
        lblCodEmpresa.Text = null;
        lblCodSucursal.Text = null;
        txtSaldosIncentivos.Text = "0.00";
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        CargarDatos();
    }

    protected void ibNuevo_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("~/Incentivos/MantenimientoTransacciones.aspx");
    }
    protected void ibGuarda_Click(object sender, ImageClickEventArgs e)
    {
        DateTime date;
        if (txtCodigoSocio.Text.Length != 0)
        {
            if (txtCodIncentivo.Text.Length != 0 && txtNumComprobante.Text.Length != 0 && txtFechaTransa.Text.Length != 0 && txtCodIE.Text.Length != 0 &&
                txtTotTransa.Text.Length != 0 && txtObservaciones.Text.Length != 0 && txtSaldoTransa.Text.Length != 0)
            {
                if (DateTime.TryParseExact(txtFechaTransa.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                        System.Globalization.DateTimeStyles.None, out date))
                {
                    lblAccion.Text = "GRABAR";
                    GrabarTransa();
                }
                else
                {
                    OKMessageBox1.ShowMessage("La Fecha de Transaccion no tiene el Formato Correcto...(dd/MM/yyyy)");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Completar los Datos....");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar el Códio del Socio");
        }
    }
    protected void txtCodigoSocio_TextChanged(object sender, EventArgs e)
    {
        CargarDatos();
    }
    protected void ddlIncentivos_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodIncentivo.Text = ddlIncentivos.SelectedValue;
    }
    protected void ddlIngresoEgreso_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodIE.Text = ddlIngresoEgreso.SelectedValue;
        IngresoEgreso();
        if (ddlIngresoEgreso.SelectedValue == "E")
        {
            lblEtiObsequio.Visible = true;
            ddlObsequio.Visible = true;
            txtTotTransa.Enabled = false;
        }
        else
        {
            txtTotTransa.Enabled = true;
            lblEtiObsequio.Visible = false;
            ddlObsequio.Visible = false;
        }
    }
    protected void btnBuscarTransa_Click(object sender, EventArgs e)
    {
        DateTime date;
        if (txtCodigoSocio.Text.Length != 0)
        {
            if (txtFechaIni.Text.Length != 0 && txtFechaFin.Text.Length != 0)
            {
                if (DateTime.TryParseExact(txtFechaIni.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                     System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFin.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                     System.Globalization.DateTimeStyles.None, out date))
                {
                    ListarTransacciones();
                }
                else
                {
                    OKMessageBox1.ShowMessage("Una de las Fecha no tiene el Formato Correcto...(dd/MM/yyyy)");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Incial y la Fecha Final...");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar el Codigo del Socio para la Busqueda...");
        }
    }
    protected void grdTransacciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            try
            {
                for (int i = 0; i < grdTransacciones.Rows.Count; i++)
                    grdTransacciones.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdTransacciones.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                txtCodMovi.Text = ((Label)grdTransacciones.Rows[rowNum].FindControl("lblCodMoviGRD")).Text;
                txtCodigoSocio.Text = ((Label)grdTransacciones.Rows[rowNum].FindControl("lblCodSocioGRD")).Text;
                txtNumComprobante.Text = ((Label)grdTransacciones.Rows[rowNum].FindControl("lblNumComprobGRD")).Text;
                lblCodEmpresa.Text = ((Label)grdTransacciones.Rows[rowNum].FindControl("lblCodEmpresaGRD")).Text;
                lblCodSucursal.Text = ((Label)grdTransacciones.Rows[rowNum].FindControl("lblCodSucursalGRD")).Text;

                SINOMessageBox1.ShowMessage("Esta Seguro de Eliminar la Transacción? <br> <br>" +
                        "<table border=" + "1px" + ">" +
                        "<tr>" +
                            "<td>" +
                                "Codigo Movi." +
                            "</td>" +
                            "<td>" +
                                "Cod. Socio" +
                            "</td>" +
                            "<td>" +
                                "# Comprobante" +
                            "</td>" +
                        "</tr>" +

                        "<tr>" +
                            "<td>" +
                                txtCodMovi.Text +
                            "</td>" +
                            "<td>" +
                                txtCodigoSocio.Text +
                            "</td>" +
                             "<td>" +
                                txtNumComprobante.Text +
                            "</td>" +
                        "</tr>" +
                        "</table>");
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELMINAR TRANSACCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELMINAR TRANSACCIONES");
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
    protected void txtTotTransa_TextChanged(object sender, EventArgs e)
    {
        IngresoEgreso();
    }
    protected void ddlObsequio_SelectedIndexChanged(object sender, EventArgs e)
    {
        ValorObsequios();
    }
}