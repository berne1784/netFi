using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using CapaDeDatosTarjetasCredito;
using CapaDatosObjetos;
using System.Diagnostics;
using Neodynamic.SDK.Web;
using CapaDeValidacion;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Net;
using System.Globalization;
using CapaDeDatos;
using System.Data.SqlClient;

public partial class TarjetasCredito_TCConsultasTarjeta : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "TAR_CRED_CONSULTA_SALDOS";

    clsDeserializacionConsultaTarjetas _DeserializacionConsultaTarjetas = new clsDeserializacionConsultaTarjetas();

    r2d2 r = new r2d2();

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    protected void Page_Load(object sender, EventArgs e)
    {
        preparaImpresionNeo();


        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OkButtonPressed);

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            if (((objUsario)Session["usuarios"]).SCodSuc == "0")
            {
                OKMessageBox2.ShowMessage("No se puede ingresar con la sucursal 0 Administración General.");
                return;
            }

            log.Info("|REGISTRO DE PAGO TARJETAS: DATOS OK USUARIO: " + ((objUsario)Session["usuarios"]).SCodigoUser + " | SUCURSAL: " + ((objUsario)Session["usuarios"]).SCodSuc + " | MAQUINA: " + ((objUsario)Session["usuarios"]).SNombreMaquina + " | FECHA: " + System.DateTime.Now);

            string sMensajeError, sEtiqueta;

            if (Session["TabPanelActivo"] != null)
            {
                TabContainer1.ActiveTabIndex = (int)Session["TabPanelActivo"];
            }
            else
                TabContainer1.ActiveTabIndex = 0;

            CargarCredenciales(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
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

            CargarBilletes(out sMensajeError, out sEtiqueta); //carga billetes
            if (sMensajeError.Length != 0)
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

            rblTipoBusqueda_SelectedIndexChanged(null, null);

            dsTransacciones.dtSeriesBilletesDataTable dtSerie = new dsTransacciones.dtSeriesBilletesDataTable();
            ViewState.Add("serie", dtSerie);
            grdSeries.DataSource = dtSerie;
            grdSeries.DataBind();

            lblValorDesgloseSeries.Text = "NEW";

            dsTransacciones.dtSeriesBilletesDataTable dtSerie50 = new dsTransacciones.dtSeriesBilletesDataTable();
            ViewState.Add("serie50", dtSerie50);
            grdSeries50.DataSource = dtSerie50;
            grdSeries50.DataBind();

            lblValorDesgloseSeries50.Text = "NEW";

            #region FLUJO TARJETAS
            chkHistorialTarjetas.Visible = false;
            #endregion

        }
        OKMessageBox3.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb3_OkButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);

        //SINOMessageBox3.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI3ButtonPressed);
        //SINOMessageBox3.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO3ButtonPressed);
    }

    void omb_OkButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Default2.aspx");
    }
    //private void omb_NO3ButtonPressed(object sender, EventArgs args)
    //{
    //    btnTerConsulTarjeta_Click(null, null);
    //}

    private void omb_SI3ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;
        try
        {
            objUsario obj = (objUsario)Session["usuarios"];
            string s;
            List<string> L = new List<string>();

            s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);//elije recibo en TMU
            L.Add(s);

            s = ("     " + obj.SNomEmp);
            L.Add(s);
            s = ("Comprobante de Pago Tarjeta de Credito MASTERCARD");
            L.Add(s);

            s = ("Numero ID de la tarjeta:  " + lblIDTarjPago.Text);
            L.Add(s);
            s = ("Socio : " + lblNombTarjPago.Text);
            L.Add(s);
            //s = ("Numero de ID : " + "XXXX");
            //L.Add(s);

            s = ("");
            L.Add(s);

            s = ("");
            L.Add(s);

            s = ("    Fecha de impresion: " + System.DateTime.Now.ToShortDateString());
            L.Add(s);

            s = ("    Valor Pagado    :  " + Convert.ToDecimal(lblValorTarjPago.Text).ToString("##,##0.00"));
            L.Add(s);
            s = ("    ");
            L.Add(s);

            s = "";
            L.Add(s);
            s = "";
            L.Add(s);

            s = ("       __________________________");
            L.Add(s);
            s = ("               Cajero(a) ---");
            L.Add(s);
            s = ("            " + obj.SNomApe);
            L.Add(s);

            s = " ";
            L.Add(s);

            s = ("    ~~~~~GRACIAS POR SU PAGO~~~~~");
            L.Add(s);

            if (((objUsario)Session["usuarios"]).STipoImpresora == "TMU950")
            {
                for (int i = 0; i <= 10; i++)
                {
                    s = (" ");
                    L.Add(s);

                }
            }
            else
            {
                for (int i = 0; i <= 4; i++)
                {
                    s = (" ");
                    L.Add(s);

                }
            }

            s = @"" + chr(27) + @"" + chr(105);//corta en TMU
            L.Add(s);
            s = @"" + chr(27) + @"" + chr(64);
            L.Add(s);
            s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
            L.Add(s);

            agregarTexto(L);

            //  btnTerConsulTarjeta_Click(null, null);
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR COMPROBANTE TARJETA CREDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR COMPROBANTE TARJETA CREDITO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void omb_NO2ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;

        _ConsultarSaldosTarjetas(lblIDTarjeta.Text, out sMensajeError, out sEtiqueta);

        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            return;
        }
    }

    private void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta, sError;
        try
        {
            try
            {
                objUsario obj = (objUsario)Session["usuarios"];
                string s;
                List<string> L = new List<string>();

                DateTime fechaActual = DateTime.Now;
                string formatoFecha = "dd/MM/yyyy HH:mm";
                string fechaFormateada = fechaActual.ToString(formatoFecha);


                s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);//elije recibo en TMU
                L.Add(s);

                s = ("      " + obj.SNomEmp);
                L.Add(s);
                s = ("     Comprobante de Pago Tarjeta de Credito MASTERCARD");
                L.Add(s);
                s = " ";
                L.Add(s);
                s = " ";
                L.Add(s);

                s = ("Nro. Comprobante:  " + lblNumeroComprobante.Text);
                L.Add(s);
                s = ("Fecha : " + fechaFormateada);
                L.Add(s);
                s = ("Agencia:  " + obj.SNomAge);
                L.Add(s);
                s = ("Cajero : " + obj.SNomApe);
                L.Add(s);
                s = ("Tipo de Pago:  " + lblTipoPago.Text);
                L.Add(s);


                if (!lblTipoPago.Text.Equals("EFECTIVO"))
                {
                    objGeneral objGen = (objGeneral)Session["servidor"];

                    DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql("select ta.CUEN_NUMERO_CUENTA, ccs.CUEN_NOMBRE from COOPCREA.tc_tarjetas_activas ta, " +
                        "COOPCREA.CAPTA_CUENTAS_SOCIOS ccs WHERE id_numero_tarjeta =" + lblIDTarjeta.Text + "  AND ta.CUEN_NUMERO_CUENTA = ccs.CUEN_NUMERO_CUENTA AND ccs.CODIGO_PRODUCTO = 1", out sError));

                    string nombreCuenta = Convert.ToString(ds.Tables[0].Rows[0][1]);
                    string numeroCuenta = Convert.ToString(ds.Tables[0].Rows[0][0]);

                    s = ("Nro. Cuenta : " + numeroCuenta);
                    L.Add(s);

                    s = ("Titular de la cuenta: " + nombreCuenta);
                    L.Add(s);
                }

                s = ("Nro. Tarjeta:  " + lblIDTarjPago.Text);
                L.Add(s);
                s = ("Titular de la Tarjeta : " + lblNombTarjPago.Text);
                L.Add(s);
                s = ("Motivo Deposito : Pago Tarjeta");
                L.Add(s);
                s = ("Tipo Tarjeta : MASTERCARD ESTANDAR");
                L.Add(s);

                //s = ("Valor Cancelado : " + Convert.ToDecimal(lblValorTarjPago.Text).ToString("##,##0.00"));
                //L.Add(s);

                s = ("Valor Cancelado : " + Convert.ToDecimal(lblValorTarjPago.Text).ToString("##,##0.00"));
                L.Add(s);

                s = ("");
                L.Add(s);

                s = ("");
                L.Add(s);

                s = ("    ");
                L.Add(s);

                s = "";
                L.Add(s);
                s = "";
                L.Add(s);

                s = ("                  __________________________      ");
                L.Add(s);
                s = ("               FIRMA PERSONA QUE REALIZA EL PAGO");
                L.Add(s);


                s = " ";
                L.Add(s);
                s = " ";
                L.Add(s);

                s = ("                  PAGOTC");
                L.Add(s);

                if (((objUsario)Session["usuarios"]).STipoImpresora == "TMU950")
                {
                    for (int i = 0; i <= 10; i++)
                    {
                        s = (" ");
                        L.Add(s);

                    }
                }
                else
                {
                    for (int i = 0; i <= 5; i++)
                    {
                        s = (" ");
                        L.Add(s);

                    }
                }

                s = @"" + chr(27) + @"" + chr(105);//corta en TMU
                L.Add(s);
                s = @"" + chr(27) + @"" + chr(64);
                L.Add(s);
                s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
                L.Add(s);

                agregarTexto(L);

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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR COMPROBANTE TARJETA CREDITO MASTERCARD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR COMPROBANTE TARJETA CREDITO MASTERCARD");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR COMPROBANTE TARJETA CREDITO MASTERCARD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR COMPROBANTE TARJETA CREDITO MASTERCARD");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    private void preparaImpresionNeo()
    {

        if (WebClientPrint.ProcessPrintJob(Request))
        {

            //agregarTexto();

            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);

            //full path of the txt file to be printed

            string sIP = Request["id"]; //  Request.UserHostAddress;
            string txtFilePath = @"c:\tmpo\PagTarjCred_" + sIP + ".txt";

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
        string sIP = Guid.NewGuid().ToString();// Request.UserHostAddress;
        string fic = @"c:\tmpo\PagTarjCred_" + sIP + ".txt";

        try
        {
            System.IO.File.Delete(fic);
        }
        catch { }

        string texto = "";



        System.IO.StreamWriter sw = new System.IO.StreamWriter(fic, true);
        for (int j = 0; j < 2; j++)
        {
            for (int i = 0; i < L.Count; i++)
            {
                //texto = L[i];
                if (L[i].ToString().Trim() == "PAGOTC")
                    texto = L[i].Replace("PAGOTC", j == 0 ? " " : "RESPALDO DE TRANSACCION");
                else
                    texto = L[i];
                sw.WriteLine(texto);
            }
        }
        sw.Close();

        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val() + '&id=" + sIP + "');</script>", false);

    }

    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
    }

    void omb3_OkButtonPressed(object sender, EventArgs args)
    {

    }
    private void CargarCredenciales(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sError, sPVError;

        try
        {
            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarCredenciales("1", out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    lblURL.Text = ds.Tables[0].Rows[0]["URL"].ToString();
                    lblUsuario.Text = ds.Tables[0].Rows[0]["USUARIO"].ToString();
                    lblContrasena.Text = ds.Tables[0].Rows[0]["CONTRASENA"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : CREDENCIALES";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : CREDENCIALES";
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

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }
    protected void btnAceptar_Click(object sender, EventArgs e)
    {
        try
        {
            lblCantidadBilletes.Text = ((TextBox)grdBilletes.Rows[0].FindControl("txtCantidad")).Text;
            lblCantidadBilletes50.Text = ((TextBox)grdBilletes.Rows[1].FindControl("txtCantidad")).Text;

            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "CALCULA", "botonok();", true);
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            // lblMensajeDesgloseEfec.Text = "Exception : SALIR DESGLOSE <br>" + ex;

            log.Error("Ha ocurrido un error al momento en el desglose: " + ex.Message + "Número Línea: " + linea + " Proyecto: CITYCOM");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SALIR DESGLOSE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesgloseEfec.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : SALIR DESGLOSE " + ex;

                return;
            }
            else
            {

                lblMensajeDesgloseEfec.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }

    protected void btnConsultas_Click(object sender, EventArgs e)
    {
        string Respuestas, sMensajeError, sEtiqueta;

        string sPVError, sError;

        string tipoBusqueda = "PAGOS";
        string cedula = "";
        try
        {
            limpiar();

            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).BuscarSocioPagos(tipoBusqueda, "", txtCodigoSocio.Text, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        cedula = ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
                        lblNombreSocio.Text = ds.Tables[0].Rows[0]["mcli_apellido_pat"].ToString() + " " +
                                              ds.Tables[0].Rows[0]["mcli_apellido_mat"].ToString() + " " +
                                              ds.Tables[0].Rows[0]["mcli_nombres"].ToString();

                        #region FLUJO TARJETAS
                        chkHistorialTarjetas.Visible = true;
                        #endregion
                    }
                    else
                    {
                        sEtiqueta = "ERROR: BUSCAR SOCIO";
                        sMensajeError = "No se pudo encontrar";
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                        return;
                    }

                    btnBuscar_Click(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSCAR SOCIO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSCAR SOCIO");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR SOCIO");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR SOCIO");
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
            (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_pago_tarjeta.php?wsdl", lblUsuario.Text, lblContrasena.Text, "ConsultaTarjetas", "cedula", cedula, out Respuestas, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                int iposY = 0;
                int iposX = 0;

                iposX = Respuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = Respuestas.IndexOf("</return>");

                try
                {
                    Respuestas = Respuestas.Substring(iposX, iposY - iposX);
                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage(Respuestas);
                    return;
                }

                char[] delimiterChars = { '/' };
                string[] words = Respuestas.Split(delimiterChars);

                char[] sChars = { '|' };
                string[] sCharsVerificar = words[0].Split(sChars);

                if (sCharsVerificar.Length != 1)
                {
                    DataTable dataSDTDATOS = new DataTable();

                    dataSDTDATOS.Columns.Add(new DataColumn("ID_TARJETA"));
                    dataSDTDATOS.Columns.Add(new DataColumn("NUM_TARJETA_REAL_ENMASCARADA"));
                    dataSDTDATOS.Columns.Add(new DataColumn("ESTADO_CUENTA"));
                    dataSDTDATOS.Columns.Add(new DataColumn("ESTADO_PLASTICO"));
                    dataSDTDATOS.Columns.Add(new DataColumn("CUEN_NUMERO_CUENTA"));
                    dataSDTDATOS.Columns.Add(new DataColumn("CUEN_SALDO_DISP"));


                    for (int i = 0; i < words.Length; i++)
                    {
                        string[] wordsChars = words[i].Split(sChars);

                        DataRow dw = dataSDTDATOS.NewRow();

                        DataSet ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarDatosSql("select cuen_numero_cuenta from tc_tarjetas_activas where id_numero_tarjeta = " + wordsChars[0], out sError));
                        if (ds.Tables[0].Rows.Count != 0)
                        {
                            DataSet dsSal = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarDatosSql("select cuen_saldo_disp from capta_cuentas_socios where codigo_socio = " + txtCodigoSocio.Text + " and cuen_numero_cuenta = " + ds.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString() + " and codigo_producto = 1", out sError));
                            if (sError.Length == 0)
                            {
                                dw["ID_TARJETA"] = wordsChars[0];
                                dw["NUM_TARJETA_REAL_ENMASCARADA"] = wordsChars[1];
                                dw["ESTADO_CUENTA"] = wordsChars[2];
                                dw["ESTADO_PLASTICO"] = wordsChars[3];
                                dw["CUEN_NUMERO_CUENTA"] = ds.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString();
                                dw["CUEN_SALDO_DISP"] = dsSal.Tables[0].Rows[0]["cuen_saldo_disp"].ToString();

                                dataSDTDATOS.Rows.Add(dw);
                            }
                            else
                            {
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: SALDO SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SALDO SOCIO");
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
                            OKMessageBox1.ShowMessage("La tarjeta: " + wordsChars[0] + " no se encuentra registrado, por favor verifique la información.");
                        }
                    }


                    grdListaTarjetas.DataSource = dataSDTDATOS;
                    grdListaTarjetas.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(Respuestas);
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTAR TARJETAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTAR TARJETAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }



    protected void btnConsultasE_Click(object sender, EventArgs e)
    {
        string Respuestas, sMensajeError, sEtiqueta;

        string sPVError, sError;

        string tipoBusqueda = "PAGOS";
        string cedula = "";
        try
        {
            limpiarE();

            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).BuscarSocioPagos(tipoBusqueda, "", txtCodigoSocioE.Text, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        cedula = ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
                        lblCedulaE.Text = ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
                        lblNombreSocioE.Text = ds.Tables[0].Rows[0]["mcli_apellido_pat"].ToString() + " " +
                                              ds.Tables[0].Rows[0]["mcli_apellido_mat"].ToString() + " " +
                                              ds.Tables[0].Rows[0]["mcli_nombres"].ToString();
                    }
                    else
                    {
                        sEtiqueta = "ERROR: BUSCAR SOCIO";
                        sMensajeError = "No se pudo encontrar";
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                        return;
                    }

                    btnBuscarE_Click(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSCAR SOCIO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSCAR SOCIO");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR SOCIO");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR SOCIO");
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
            (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_pago_tarjeta.php?wsdl", lblUsuario.Text, lblContrasena.Text, "ConsultaTarjetas", "cedula", cedula, out Respuestas, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                int iposY = 0;
                int iposX = 0;

                iposX = Respuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = Respuestas.IndexOf("</return>");

                try
                {
                    Respuestas = Respuestas.Substring(iposX, iposY - iposX);
                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage(Respuestas);
                    return;
                }

                char[] delimiterChars = { '/' };
                string[] words = Respuestas.Split(delimiterChars);

                char[] sChars = { '|' };
                string[] sCharsVerificar = words[0].Split(sChars);

                if (sCharsVerificar.Length != 1)
                {
                    DataTable dataSDTDATOS = new DataTable();

                    dataSDTDATOS.Columns.Add(new DataColumn("ID_TARJETA"));
                    dataSDTDATOS.Columns.Add(new DataColumn("NUM_TARJETA_REAL_ENMASCARADA"));
                    dataSDTDATOS.Columns.Add(new DataColumn("ESTADO_CUENTA"));
                    dataSDTDATOS.Columns.Add(new DataColumn("ESTADO_PLASTICO"));
                    dataSDTDATOS.Columns.Add(new DataColumn("CUEN_NUMERO_CUENTA"));
                    dataSDTDATOS.Columns.Add(new DataColumn("CUEN_SALDO_DISP"));


                    for (int i = 0; i < words.Length; i++)
                    {
                        string[] wordsChars = words[i].Split(sChars);

                        DataRow dw = dataSDTDATOS.NewRow();

                        DataSet ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarDatosSql("select cuen_numero_cuenta from tc_tarjetas_activas where id_numero_tarjeta = " + wordsChars[0], out sError));
                        if (ds.Tables[0].Rows.Count != 0)
                        {
                            DataSet dsSal = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarDatosSql("select cuen_saldo_disp from capta_cuentas_socios where codigo_socio = " + txtCodigoSocioE.Text + " and cuen_numero_cuenta = " + ds.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString() + " and codigo_producto = 1", out sError));
                            if (sError.Length == 0)
                            {
                                dw["ID_TARJETA"] = wordsChars[0];
                                dw["NUM_TARJETA_REAL_ENMASCARADA"] = wordsChars[1];
                                dw["ESTADO_CUENTA"] = wordsChars[2];
                                dw["ESTADO_PLASTICO"] = wordsChars[3];
                                dw["CUEN_NUMERO_CUENTA"] = ds.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString();
                                dw["CUEN_SALDO_DISP"] = dsSal.Tables[0].Rows[0]["cuen_saldo_disp"].ToString();

                                dataSDTDATOS.Rows.Add(dw);
                            }
                            else
                            {
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: SALDO SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SALDO SOCIO");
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
                            OKMessageBox1.ShowMessage("La tarjeta: " + wordsChars[0] + " no se encuentra registrado, por favor verifique la información.");
                        }
                    }
                    grdListaTarjetasE.DataSource = dataSDTDATOS;
                    grdListaTarjetasE.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(Respuestas);
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTAR TARJETAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTAR TARJETAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    private void _ConsultarSaldosTarjetas(string sIDTarjeta, out string sMensajeError, out string sEtiqueta)
    {
        string Respuestas;

        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_pago_tarjeta.php?wsdl", lblUsuario.Text, lblContrasena.Text, "ConsultaSaldo", "tarjeta", sIDTarjeta,
                                                 out Respuestas, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                int iposY = 0;
                int iposX = 0;

                iposX = Respuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = Respuestas.IndexOf("</return>");

                Respuestas = Respuestas.Substring(iposX, iposY - iposX);

                char[] delimiterChars = { '|' };
                string[] words = Respuestas.Split(delimiterChars);

                //creating an object of NumberFormatInfo
                //words[11]: Saldo anterior
                //words[12]: Pagos
                //words[13]: Créditos
                NumberFormatInfo provider = new NumberFormatInfo();
                provider.NumberDecimalSeparator = ".";
                provider.NumberGroupSeparator = ",";

                if (words.Length != 1)
                {
                    lblIDTarjeta.Text = words[0];
                    lblNombreSocio.Text = words[1];
                    lblSaldoPagar.Text = words[2];
                    lblSaldoMinimo.Text = words[3];
                    lblEstadoPlastico.Text = words[4];
                    lblSaldoTotal.Text = words[5];
                    lblFechaTopePago.Text = words[6];

                    lblCupoAsignado.Text = words[7];
                    lblSaldoDiferido.Text = words[8];
                    lblAutorizaciones.Text = words[9];
                    lblCupoDisponible.Text = words[10];
                    lblTipoPagoCaptec.Text = words[16];

                    //Se valida si el Saldo a Pagar es negativo se iguala a 0. 
                    double saldoAPagar = Convert.ToDouble(words[11], provider) - (Convert.ToDouble(words[12], provider) + Convert.ToDouble(words[13], provider));
                    if (saldoAPagar < 0)
                        lblCuotaCancelar.Text = "0.00";
                    else
                        lblCuotaCancelar.Text = (Convert.ToDouble(words[11], provider) - (Convert.ToDouble(words[12], provider) + Convert.ToDouble(words[13], provider))).ToString("##,##0.00");
                    lblPagosPendientes.Text = words[14];
                    lblDiasMora.Text = words[15];
                }
                else
                {
                    sMensajeError = words[0];
                }
            }
            else
            {
                return;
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

            sEtiqueta = "CONSULTAR SALDOS";
            sMensajeError = "Ha ocurrido un error al momento de realizar la consulta." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void _ConsultarSaldosTarjetasE(string sIDTarjeta, out string sMensajeError, out string sEtiqueta)
    {
        string Respuestas;

        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_pago_tarjeta.php?wsdl", lblUsuario.Text, lblContrasena.Text, "ConsultaSaldo", "tarjeta", sIDTarjeta,
                                                 out Respuestas, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                int iposY = 0;
                int iposX = 0;

                iposX = Respuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = Respuestas.IndexOf("</return>");

                Respuestas = Respuestas.Substring(iposX, iposY - iposX);

                char[] delimiterChars = { '|' };
                string[] words = Respuestas.Split(delimiterChars);

                //creating an object of NumberFormatInfo
                //words[11]: Saldo anterior
                //words[12]: Pagos
                //words[13]: Créditos
                NumberFormatInfo provider = new NumberFormatInfo();
                provider.NumberDecimalSeparator = ".";
                provider.NumberGroupSeparator = ",";

                if (words.Length != 1)
                {
                    lblIDTarjetaE.Text = words[0];
                    lblNombreSocioE.Text = words[1];
                    lblSaldoPagarE.Text = words[2];
                    lblSaldoMinimoE.Text = words[3];
                    lblEstadoPlasticoE.Text = words[4];
                    lblSaldoTotalE.Text = words[5];
                    lblFechaTopePagoE.Text = words[6];
                    lblSaldoDiferidoE.Text = words[8];

                    //Se valida si el Saldo a Pagar es negativo se iguala a 0. 
                    double saldoAPagar = Convert.ToDouble(words[11], provider) - (Convert.ToDouble(words[12], provider) + Convert.ToDouble(words[13], provider));
                    if (saldoAPagar < 0)
                        lblValorPagar.Text = "0.00";
                    else
                        lblValorPagar.Text = (Convert.ToDouble(words[11], provider) - (Convert.ToDouble(words[12], provider) + Convert.ToDouble(words[13], provider))).ToString("##,##0.00");
                    lblPagosPendientesE.Text = words[14];
                    lblDiasMoraE.Text = words[15];
                }
                else
                {
                    sMensajeError = words[0];
                }
            }
            else
            {
                return;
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

            sEtiqueta = "CONSULTAR SALDOS";
            sMensajeError = "Ha ocurrido un error al momento de realizar la consulta." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }
    private void limpiar()
    {
        #region FLUJO TARJETAS
        chkHistorialTarjetas.Visible = true;
        #endregion

        grdListaTarjetas.DataSource = null;
        grdListaTarjetas.DataBind();

        lblIDTarjeta.Text = "";
        lblNombreSocio.Text = "";
        lblSaldoPagar.Text = "";
        lblSaldoMinimo.Text = "";
        lblEstadoPlastico.Text = "";
        lblSaldoTotal.Text = "";
        lblFechaTopePago.Text = "";
        lblCupoAsignado.Text = "";
        lblSaldoDiferido.Text = "";
        lblAutorizaciones.Text = "";
        lblCupoDisponible.Text = "";
        lblCuotaCancelar.Text = "";

        txtValorPagar.Text = "";
    }

    private void limpiarE()
    {
        grdListaTarjetasE.DataSource = null;
        grdListaTarjetasE.DataBind();

        lblIDTarjetaE.Text = "";
        lblNombreSocioE.Text = "";
        lblSaldoPagarE.Text = "";
        lblSaldoMinimoE.Text = "";
        lblEstadoPlasticoE.Text = "";
        lblSaldoTotalE.Text = "";
        lblFechaTopePagoE.Text = "";
        txtValorCancelar.Text = "";
        lblValorPagar.Text = "";
        txtValorRecibido.Text = "";
        txtCambio.Text = "";
        lblPagosPendientesE.Text = "";
        lblDiasMoraE.Text = "";

    }
    protected void txtValorCancelar_TextChanged(object sender, EventArgs e)
    {
        if (!validarDecimal())
        {
            OKMessageBox1.ShowMessage("Ingrese un número válido.", "Error");
            txtValorCancelar.Text = "";
        }

    }

    private bool validarDecimal()
    {
        int count = 0, len = txtValorCancelar.Text.Length;
        //Si el punto está en el inicio o final del texto ...     
        //txtValorCancelar.Text[len - 3] != '.'

        for (int i = 0; i != len; ++i)
        {
            //Si es un punto, contamos ...
            if (txtValorCancelar.Text[i] == '.')
                ++count;

            if (count > 1) //Si hay más de un punto decimal.
                return false;
        }

        if (txtValorCancelar.Text.Contains("."))
        {
            if (txtValorCancelar.Text[0] == '.' || txtValorCancelar.Text[len - 1] == '.')
                return false;

            string[] subs = txtValorCancelar.Text.Split('.');
            if (subs[1].Length > 2)
                return false;

            //if (txtValorCancelar.Text[len - 3] != '.')
            //    return false;
        }

        return true;
    }

    protected void grdListaTarjetas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sMensajeError, sEtiqueta;

        try
        {
            if (e.CommandName == "ConsultaSaldos")
            {
                for (int i = 0; i < grdListaTarjetas.Rows.Count; i++)
                    grdListaTarjetas.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                _ConsultarSaldosTarjetas(((Label)grdListaTarjetas.Rows[sNUMROW].FindControl("lblIDTarjetaGRDLSTTAR")).Text, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                }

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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR TARJETAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR TARJETAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdListaTarjetasE_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sMensajeError, sEtiqueta;

        try
        {
            if (e.CommandName == "ConsultaSaldos")
            {
                for (int i = 0; i < grdListaTarjetasE.Rows.Count; i++)
                    grdListaTarjetasE.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                _ConsultarSaldosTarjetasE(((Label)grdListaTarjetasE.Rows[sNUMROW].FindControl("lblIDTarjetaGRDLSTTAR")).Text, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                }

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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR TARJETAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR TARJETAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnResgistrarPago_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta, sDatosPago, sMensaje, sMensajeErrorWebServices, sPVError, sError, sOUTRespuestaPago, mensajeError, etiqueta;
        int numeroTrx;
        try
        {
            if (lblSaldoTotal.Text.Length == 0 || txtValorPagar.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el valor de la deuda total o el monto a pagar, por favor verifique la información");
                return;
            }

            #region Se valida que el Usuario logeado no pueda realizar transacciones sobre su misma tarjeta
            var clsComun = new clsComun();
            Boolean validateTransactionTC = clsComun.ValidateUserTransactionTC(((objGeneral)Session["servidor"]), ((objUsario)Session["usuarios"]).SCodigoUser, txtCodigoSocio.Text);
            if (!validateTransactionTC)
            {
                OKMessageBox1.ShowMessage(clsComun.MsgValidateTransactionTC(), "Información");
                return;
            }
            #endregion

            if (Convert.ToDecimal(lblSaldoTotal.Text) == Convert.ToDecimal(txtValorPagar.Text))
            {
                if (Convert.ToDecimal(lblSaldoDiferido.Text) > 0)
                {
                    OKMessageBox1.ShowMessage("SOCIO CUENTA CON DIFERIDOS, PARA CONTINUAR CON EL PROCESO COMUNIQUESE CON SSEE", "MENSAJE");
                    return;
                }
            }

            sDatosPago = lblIDTarjeta.Text + "|" + txtValorPagar.Text + "|" + "usrvtn" + "|" + "Ventanilla";
            log.Info("|REGISTRO DE PAGO TARJETAS: DATOS " + sDatosPago + " USUARIO: " + ((objUsario)Session["usuarios"]).SCodigoUser + " | SUCURSAL: " + ((objUsario)Session["usuarios"]).SCodSuc + " | MAQUINA: " + ((objUsario)Session["usuarios"]).SNombreMaquina + " | FECHA: " + System.DateTime.Now);
            if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).GuardarPagosTarjeta(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser, lblIDTarjeta.Text,
                                                                                        txtValorPagar.Text,((objUsario)Session["usuarios"]).SNombreMaquina,

                                                                                        //--DATOS WEB SERVICES
                                                                                        lblURL.Text + "servicio_pago_tarjeta.php?wsdl", lblUsuario.Text, lblContrasena.Text, sDatosPago, out sMensaje, out sMensajeErrorWebServices,
                                                                                        out sOUTRespuestaPago, out sPVError, out sError, out numeroTrx))
            {
                if (sPVError.Length == 0)
                {                 
                    if (sMensajeErrorWebServices.Length == 0)
                    {
                        if (!(new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).
                            GuardarInformacionTCPago(lblIDTarjeta.Text, decimal.Parse(lblSaldoDiferido.Text),decimal.Parse(lblCuotaCancelar.Text),
                            decimal.Parse(lblPagosPendientes.Text),int.Parse(lblDiasMora.Text), decimal.Parse(lblSaldoMinimo.Text),
                            decimal.Parse(lblSaldoTotal.Text), lblFechaTopePago.Text, lblEstadoPlastico.Text,"DEBITO",((objUsario)Session["usuarios"]).SCodigoUser,
                            numeroTrx, out sPVError, out sError))
                        {
                            if (sError.Length != 0)
                            {
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR PAGO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR INFORMACION PAGO");
                                    return;
                                }
                                else
                                {
                                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                    return;
                                }
                            }
                            else
                            {
                                if (sMensajeErrorWebServices.Length != 0)
                                    OKMessageBox1.ShowMessage("", "MENSAJE WS");
                            }
                        }

                        txtValorPagar.Enabled = false;
                        btnResgistrarPago.Enabled = false;

                        log.Info("|REGISTRO DE PAGO TARJETAS: PAGO OK " + sMensaje + " USUARIO: " + ((objUsario)Session["usuarios"]).SCodigoUser + " | SUCURSAL: " + ((objUsario)Session["usuarios"]).SCodSuc + " | MAQUINA: " + ((objUsario)Session["usuarios"]).SNombreMaquina + " | FECHA: " + System.DateTime.Now);
                        _CargarDatosPago(sOUTRespuestaPago, out sMensajeError, out sEtiqueta);

                        lblTipoPago.Text = "DEBITO A LA CUENTA";

                        objGeneral objGen = (objGeneral)Session["servidor"];

                        //DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql("SELECT max(ctt.CODIGO_MOVIMIENTO) COMPROBANTE FROM CAPTA_TRANSACCIONES_TN ctt WHERE CUEN_NUMERO_CUENTA = (" +
                        //    " select a.CUEN_NUMERO_CUENTA from tc_tarjetas_activas a, socios b where a.codigo_socio = b.codigo_socio and a.codigo_empresa = " +
                        //    "b.codigo_empresa and id_numero_tarjeta =" + lblIDTarjeta.Text + "  and a.codigo_empresa = 1)      AND ctt.CODIGO_CONCEPTO = 190 AND ctt.CODIGO_TRANSACCION = 4", out sError));
                        DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql("SELECT max(ctt.CODIGO_MOVIMIENTO) COMPROBANTE FROM CAPTA_TRANSACCIONES_TN ctt WHERE CUEN_NUMERO_CUENTA = (" +
                            " select a.CUEN_NUMERO_CUENTA from tc_tarjetas_activas a, VIMACOOP.pers_personas p where a.codigo_socio = p.codigo_persona " +
                            " and id_numero_tarjeta =" + lblIDTarjeta.Text + "  and a.codigo_empresa = 1)      AND ctt.CODIGO_CONCEPTO = 190 AND ctt.CODIGO_TRANSACCION = 4", out sError));

                        string numComprobante = Convert.ToString(ds.Tables[0].Rows[0][0]);

                        lblNumeroComprobante.Text = numComprobante;

                        /*
                        DataSet dsMail = ((new clsInformacion(objGen)).CargarDatosSql("select EMAIL, case when sing_tipopersona = 1 then b.mcli_apellido_pat||' '||b.mcli_apellido_mat||' '||mcli_nombres else mcli_razon_social end as nombres, b.CODIGO_SOCIO " +
                           "    from tc_tarjetas_activas a, socios b where a.codigo_socio = b.codigo_socio and a.codigo_empresa = b.codigo_empresa and a.codigo_empresa = 1 and id_numero_tarjeta = " + lblIDTarjeta.Text, out sError));
                        string name = Convert.ToString(dsMail.Tables[0].Rows[0]["nombres"].ToString());
                        //string name = "";
                        string email = Convert.ToString(dsMail.Tables[0].Rows[0]["EMAIL"].ToString());

                        string codigoSocio = Convert.ToString(dsMail.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString());

                        DateTime fechaActual = DateTime.Now;
                        string formatoFecha = "dd/MM/yyyy HH:mm:ss";
                        string fechaFormateada = fechaActual.ToString(formatoFecha);
                        lblFechaPago.Text = fechaFormateada;


                        (new clsValidacion()).envioCorreo((objGeneral)Session["servidor"], "17", "CREA MASTERCARD informa que el " + fechaFormateada + " realizó un pago de la Tarjeta de Crédito " + ((Label)grdListaTarjetas.Rows[0].FindControl("lblNumTarRealEnmaGRDLSTTAR")).Text + " por el valor de $" + txtValorPagar.Text + ", su saldo pendiente es $" + lblSaldoPagar.Text,
                            name, email, "CREA LTDA.", "true", "", out mensajeError, out etiqueta);
                        if (mensajeError.Length != 0)
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR_ENVIO_CORREO", mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);


                        DataSet dsNumCelular = ((new clsInformacion(objGen)).CargarDatosSql("SELECT NUMERO FROM COOPCREA.SOCIOS_NUMEROS_CEL WHERE CODIGO_SOCIO = " + codigoSocio, out sError));
                        string numeroCelular = Convert.ToString(dsNumCelular.Tables[0].Rows[0][0]);

                        string sMensajeTexto = "CREA MASTERCARD informa que el " + fechaFormateada  + " registra un pago de la tarjeta "+ lblIDTarjeta.Text + " por $"+ txtValorPagar.Text + ", su saldo pendiente es $"+ lblSaldoPagar.Text;
                        DataSet dt = (new clsProcedimientosValidacion((objGeneral)Session["servidor"])).enviaSMS(codigoSocio, numeroCelular, sMensajeTexto, out sPVError, out sError);
                        if (sError.Length == 0)
                        {
                            if (sPVError.Length != 0)                            
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD_ENVIO_SMS ST: ", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);                            
                        }
                        else                        
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR_ENVIO_SMS ST: ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        

                        */



                        SINOMessageBox2.ShowMessage("El pago se realizó exitosamente. " + "<br>" + " Desea Imprimir el Comprobante..");

                    }
                    else
                    {
                        log.Info("|REGISTRO DE PAGO TARJETAS: ERROR PAGO MENSAJE WS" + sMensajeErrorWebServices + " USUARIO: " + ((objUsario)Session["usuarios"]).SCodigoUser + " | SUCURSAL: " + ((objUsario)Session["usuarios"]).SCodSuc + " | MAQUINA: " + ((objUsario)Session["usuarios"]).SNombreMaquina + " | FECHA: " + System.DateTime.Now);
                        OKMessageBox1.ShowMessage(sMensajeErrorWebServices, "MENSAJE WS");
                    }
                }
                else
                {
                    log.Info("|REGISTRO DE PAGO TARJETAS: MENSAJE_BD PAGO" + sPVError + " USUARIO: " + ((objUsario)Session["usuarios"]).SCodigoUser + " | SUCURSAL: " + ((objUsario)Session["usuarios"]).SCodSuc + " | MAQUINA: " + ((objUsario)Session["usuarios"]).SNombreMaquina + " | FECHA: " + System.DateTime.Now);
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR PAGO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR PAGO");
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
                log.Info("|REGISTRO DE PAGO TARJETAS: ERROR PAGO" + sError + " - " + sMensajeErrorWebServices + " USUARIO: " + ((objUsario)Session["usuarios"]).SCodigoUser + " | SUCURSAL: " + ((objUsario)Session["usuarios"]).SCodSuc + " | MAQUINA: " + ((objUsario)Session["usuarios"]).SNombreMaquina + " | FECHA: " + System.DateTime.Now);

                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR PAGO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR PAGO");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                else
                {
                    if (sMensajeErrorWebServices.Length != 0)
                        OKMessageBox1.ShowMessage(sMensajeErrorWebServices, "MENSAJE WS");
                }
            }
        }
        catch (Exception ex)
        {
            log.Info("|REGISTRO DE PAGO TARJETAS: EXCEPTION PAGO" + ex + " USUARIO: " + ((objUsario)Session["usuarios"]).SCodigoUser + " | SUCURSAL: " + ((objUsario)Session["usuarios"]).SCodSuc + " | MAQUINA: " + ((objUsario)Session["usuarios"]).SNombreMaquina + " | FECHA: " + System.DateTime.Now);

            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REGISTRAR PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REGISTRAR PAGO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnResgistrarPagoE_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta, sDatosPago, sMensaje, sMensajeErrorWebServices, sPVError, sError, sOUTRespuestaPago, mensajeError, etiqueta, sNumBilletes, sNumBilletes50,
            sDevFecha, sDevNumeTransaccion, sNumeroComprobante;

        objUsario objUse = (objUsario)Session["usuarios"];

        //btnResgistrarPagoE.Enabled = false;
        //btnResgistrarPagoE.Text = "PROCESANDO...";

        try
        {
            if (lblSaldoTotalE.Text.Length == 0 || txtValorCancelar.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el valor de la deuda total o el monto a pagar, por favor verifique la información");
                return;
            }

            if (Convert.ToDecimal(txtValorCancelar.Text) >= Convert.ToDecimal(lblSaldoTotalE.Text))
            {
                if (Convert.ToDecimal(lblSaldoDiferidoE.Text) > 0)
                {
                    OKMessageBox1.ShowMessage("SOCIO CUENTA CON DIFERIDOS, PARA CONTINUAR CON EL PROCESO COMUNIQUESE CON SSEE", "MENSAJE");
                    return;
                }
            }


            DataTable dtB = new DataTable();
            DataTable dtC = new DataTable();
            if (txtValorCancelar.Text.Trim().Length == 0)
            {
                txtValorCancelar.Text = "0";
            }
            else
            {
                //Define the Columns
                dtB.Columns.Add(new DataColumn("codigo", typeof(string)));
                dtB.Columns.Add(new DataColumn("cantidad", typeof(string)));
                for (int i = 0; i < grdBilletes.Rows.Count; i++)
                {
                    string sCodigo = ((TextBox)grdBilletes.Rows[i].FindControl("txtCodigo")).Text;
                    string sCantidad = ((TextBox)grdBilletes.Rows[i].FindControl("txtCantidad")).Text;
                    if (sCantidad.Trim().Length != 0)
                        dtB.Rows.Add(sCodigo, sCantidad);
                }
            }

            //----SERIE DE BILLETES
            DataTable dtSeries = new DataTable();

            dtSeries.Columns.Add("Pn_codigo_Desglose");
            dtSeries.Columns.Add("pv_serie_billete");

            sNumBilletes = ((TextBox)grdBilletes.Rows[0].FindControl("txtCantidad")).Text;

            for (int i = 0; i < grdSeries.Rows.Count; i++)
            {
                DataRow dw = dtSeries.NewRow();

                dw["Pn_codigo_Desglose"] = ((Label)grdSeries.Rows[i].FindControl("lblCodigoGRDSERIES")).Text;
                dw["pv_serie_billete"] = ((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text;

                dtSeries.Rows.Add(dw);
            }

            if (sNumBilletes.Length != 0)
            {
                if (Convert.ToDecimal(sNumBilletes) != 0 && dtSeries.Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Registrar la Serie de los Billetes de 100.");
                    return;
                }
            }

            sNumBilletes50 = ((TextBox)grdBilletes.Rows[1].FindControl("txtCantidad")).Text;

            for (int i = 0; i < grdSeries50.Rows.Count; i++)
            {
                DataRow dw = dtSeries.NewRow();

                dw["Pn_codigo_Desglose"] = ((Label)grdSeries50.Rows[i].FindControl("lblCodigoGRDSERIES50")).Text;
                dw["pv_serie_billete"] = ((TextBox)grdSeries50.Rows[i].FindControl("txtSerieGRDSERIES50")).Text.Trim();

                dtSeries.Rows.Add(dw);
            }

            if (sNumBilletes50.Length != 0)
            {
                if (Convert.ToDecimal(sNumBilletes50) != 0 && dtSeries.Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Registrar la Serie de los Billetes de 50.");
                    return;
                }
            }

            decimal dvalordepositoaltadenominacion = 0;
            decimal dvalordeposito50billete = 0;
            decimal dvalordeposito100billete = 0;

            if (lblValorDesgloseSeries.Text != "NEW")
            {
                dvalordeposito100billete = Convert.ToDecimal(lblValorDesgloseSeries.Text);
            }
            if (lblValorDesgloseSeries50.Text != "NEW")
            {
                dvalordeposito50billete = Convert.ToDecimal(lblValorDesgloseSeries50.Text);
            }
            dvalordepositoaltadenominacion = Convert.ToDecimal(dvalordeposito100billete) + Convert.ToDecimal(dvalordeposito50billete);
            //---FIN SERIES



            //sDatosPago = lblIDTarjetaE.Text + "|" + txtValorRecibido.Text;
            sDatosPago = lblIDTarjetaE.Text + "|" + txtValorCancelar.Text + "|" + "usrvtn" + "|" + "Ventanilla";

            log.Info("|REGISTRO DE PAGO TARJETAS: DATOS " + sDatosPago + " USUARIO: " + ((objUsario)Session["usuarios"]).SCodigoUser + " | SUCURSAL: " + ((objUsario)Session["usuarios"]).SCodSuc + " | MAQUINA: " + ((objUsario)Session["usuarios"]).SNombreMaquina + " | FECHA: " + System.DateTime.Now);
            if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).GuardarPagosTarjetaEfectivo(objUse.SCodigoEmp, "1", objUse.SCodSuc, objUse.SCodAge,
                                                                                                    "2", "102", txtValorCancelar.Text, lblIDTarjetaE.Text, "", "Pago de TC Efectivo", objUse.SNombreMaquina, objUse.SCodigoUser,
                                                                                                    dtB, null, dtSeries, "0", dvalordepositoaltadenominacion.ToString(), lblCedulaE.Text, lblNombreSocioE.Text, "0", out sDevFecha, out sDevNumeTransaccion,
                                                                                                     //--DATOS WEB SERVICES
                                                                                                     lblURL.Text + "servicio_pago_tarjeta.php?wsdl", lblUsuario.Text, lblContrasena.Text, sDatosPago, out sMensaje, out sMensajeErrorWebServices,
                                                                                                     out sOUTRespuestaPago, out sNumeroComprobante, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    if (sMensajeErrorWebServices.Length == 0)
                    {
                        if (!(new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).
                            GuardarInformacionTCPago(lblIDTarjetaE.Text, decimal.Parse(lblSaldoDiferidoE.Text), decimal.Parse(lblValorPagar.Text),
                            decimal.Parse(lblPagosPendientesE.Text), int.Parse(lblDiasMoraE.Text), decimal.Parse(lblSaldoMinimoE.Text),
                            decimal.Parse(lblSaldoTotalE.Text), lblFechaTopePagoE.Text, lblEstadoPlasticoE.Text,"EFECTIVO", ((objUsario)Session["usuarios"]).SCodigoUser,
                            int.Parse(sDevNumeTransaccion), out sPVError, out sError))
                        {
                            if (sError.Length != 0)
                            {
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR PAGO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR INFORMACION PAGO");
                                    return;
                                }
                                else
                                {
                                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                    return;
                                }
                            }
                            else
                            {
                                if (sMensajeErrorWebServices.Length != 0)
                                    OKMessageBox1.ShowMessage("", "MENSAJE WS");
                            }
                        }

                        txtValorCancelar.Enabled = false;
                        btnResgistrarPagoE.Enabled = false;

                        log.Info("|REGISTRO DE PAGO TARJETAS: PAGO OK " + sMensaje + " USUARIO: " + ((objUsario)Session["usuarios"]).SCodigoUser + " | SUCURSAL: " + ((objUsario)Session["usuarios"]).SCodSuc + " | MAQUINA: " + ((objUsario)Session["usuarios"]).SNombreMaquina + " | FECHA: " + System.DateTime.Now);
                        _CargarDatosPago(sOUTRespuestaPago, out sMensajeError, out sEtiqueta);

                        lblTipoPago.Text = "EFECTIVO";


                        _ConsultarSaldosTarjetas(lblIDTarjetaE.Text, out sMensajeError, out sEtiqueta);

                        if (sMensajeError.Length != 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                            return;
                        }

                        objGeneral objGen = (objGeneral)Session["servidor"];
                        DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql("select CODIGO_MOVIMIENTO_OT from COOPCREA.CAPTA_TRANSACCIONES_OT WHERE MOVI_NUMERO_COMPROB = '" + sNumeroComprobante + "'", out sError));
                        string numComprobante = Convert.ToString(ds.Tables[0].Rows[0][0]);
                        lblNumeroComprobante.Text = numComprobante;

                        /*
                        DataSet dsMail = ((new clsInformacion(objGen)).CargarDatosSql("select EMAIL, case when sing_tipopersona = 1 then b.mcli_apellido_pat||' '||b.mcli_apellido_mat||' '||mcli_nombres else mcli_razon_social end nombres, b.CODIGO_SOCIO" +
                            "    from tc_tarjetas_activas a, socios b where a.codigo_socio = b.codigo_socio and a.codigo_empresa = b.codigo_empresa and a.codigo_empresa = 1 and id_numero_tarjeta = " + lblIDTarjetaE.Text, out sError));
                        string name = Convert.ToString(dsMail.Tables[0].Rows[0][1]);
                        string email = Convert.ToString(dsMail.Tables[0].Rows[0][0]);
                        string codigoSocio = Convert.ToString(dsMail.Tables[0].Rows[0][2]);

                        DateTime fechaActual = DateTime.Now;
                        string formatoFecha = "dd/MM/yyyy HH:mm:ss";
                        string fechaFormateada = fechaActual.ToString(formatoFecha);

                        (new clsValidacion()).envioCorreo((objGeneral)Session["servidor"], "17", "CREA MASTERCARD informa que el " + fechaFormateada + " realizó un pago de la Tarjeta de Crédito" + ((Label)grdListaTarjetasE.Rows[0].FindControl("lblNumTarRealEnmaGRDLSTTAR")).Text + " por el valor de $" + txtValorRecibido.Text + ", su saldo pendiente es $" + lblSaldoPagar.Text,
                            name, email, "CREA LTDA.", "true", "", out mensajeError, out etiqueta);
                        if (mensajeError.Length != 0)
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR_ENVIO_CORREO", mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);

                        DataSet dsNumCelular = ((new clsInformacion(objGen)).CargarDatosSql("SELECT NUMERO FROM COOPCREA.SOCIOS_NUMEROS_CEL WHERE CODIGO_SOCIO = " + codigoSocio, out sError));
                        string numeroCelular = Convert.ToString(dsNumCelular.Tables[0].Rows[0][0]);

                        string sMensajeTexto = "CREA MASTERCARD informa que el " + fechaFormateada + " registra un pago de la tarjeta " + lblIDTarjetaE.Text + " por $" + txtValorRecibido.Text + ", su saldo pendiente es $" + lblSaldoPagar.Text;

                        DataSet dt = (new clsProcedimientosValidacion((objGeneral)Session["servidor"])).enviaSMS(codigoSocio, numeroCelular, sMensajeTexto, out sPVError, out sError);
                        if (sError.Length == 0)
                        {
                            if (sPVError.Length != 0)
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD_ENVIO_SMS ST: ", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        }
                        else
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR_ENVIO_SMS ST: ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);


                        */


                        SINOMessageBox2.ShowMessage("El pago se realizó exitosamente. " + "<br>" + " Desea Imprimir el Comprobante..");

                    }
                    else
                    {
                        log.Info("|REGISTRO DE PAGO TARJETAS: ERROR PAGO MENSAJE WS" + sMensajeErrorWebServices + " USUARIO: " + ((objUsario)Session["usuarios"]).SCodigoUser + " | SUCURSAL: " + ((objUsario)Session["usuarios"]).SCodSuc + " | MAQUINA: " + ((objUsario)Session["usuarios"]).SNombreMaquina + " | FECHA: " + System.DateTime.Now);
                        OKMessageBox1.ShowMessage(sMensajeErrorWebServices, "MENSAJE WS");
                    }
                }
                else
                {
                    log.Info("|REGISTRO DE PAGO TARJETAS: MENSAJE_BD PAGO" + sPVError + " USUARIO: " + ((objUsario)Session["usuarios"]).SCodigoUser + " | SUCURSAL: " + ((objUsario)Session["usuarios"]).SCodSuc + " | MAQUINA: " + ((objUsario)Session["usuarios"]).SNombreMaquina + " | FECHA: " + System.DateTime.Now);
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR PAGO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR PAGO");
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
                log.Info("|REGISTRO DE PAGO TARJETAS: ERROR PAGO" + sError + " - " + sMensajeErrorWebServices + " USUARIO: " + ((objUsario)Session["usuarios"]).SCodigoUser + " | SUCURSAL: " + ((objUsario)Session["usuarios"]).SCodSuc + " | MAQUINA: " + ((objUsario)Session["usuarios"]).SNombreMaquina + " | FECHA: " + System.DateTime.Now);

                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR PAGO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR PAGO");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                else
                {
                    if (sMensajeErrorWebServices.Length != 0)
                        OKMessageBox1.ShowMessage(sMensajeErrorWebServices, "MENSAJE WS");
                }
            }

        }
        catch (Exception ex)
        {
            log.Info("|REGISTRO DE PAGO TARJETAS: EXCEPTION PAGO" + ex + " USUARIO: " + ((objUsario)Session["usuarios"]).SCodigoUser + " | SUCURSAL: " + ((objUsario)Session["usuarios"]).SCodSuc + " | MAQUINA: " + ((objUsario)Session["usuarios"]).SNombreMaquina + " | FECHA: " + System.DateTime.Now);

            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REGISTRAR PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REGISTRAR PAGO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void _CargarDatosPago(string sOUTRespuestaPago, out string sMensajeError, out string sEtiqueta)
    {

        sMensajeError = "";
        sEtiqueta = "";

        if (sOUTRespuestaPago.Length > 0)
        {
            int iposY = 0;
            int iposX = 0;

            iposX = sOUTRespuestaPago.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
            iposY = sOUTRespuestaPago.IndexOf("</return>");

            sOUTRespuestaPago = sOUTRespuestaPago.Substring(iposX, iposY - iposX);

            char[] delimiterChars = { '|' };
            string[] words = sOUTRespuestaPago.Split(delimiterChars);

            if (words.Length != 1)
            {
                lblIDTarjPago.Text = words[0];
                lblNombTarjPago.Text = words[1];
                lblValorTarjPago.Text = words[2];
                lblRespuestaTarjPago.Text = words[3];
            }
            else
            {
                sMensajeError = "No hay valores para mostrar";
            }




        }
    }

    //#region PAGO DE TARJETAS A TERCEROS
    //protected void btnTerConsulTarjeta_Click(object sender, EventArgs e)
    //{
    //    string Respuestas, sMensajeError, sEtiqueta;

    //    try
    //    {
    //        (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_pago_tarjeta_tercero.php?wsdl", lblUsuario.Text, lblContrasena.Text, "ConsultaSaldo", "tarjeta", txtTerNumeroTarjeta.Text, out Respuestas, out sMensajeError, out sEtiqueta);
    //        if (sMensajeError.Length == 0)
    //        {
    //            int iposY = 0;
    //            int iposX = 0;

    //            iposX = Respuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
    //            iposY = Respuestas.IndexOf("</return>");

    //            Respuestas = Respuestas.Substring(iposX, iposY - iposX);

    //            char[] delimiterChars = { '|' };
    //            string[] words = Respuestas.Split(delimiterChars);

    //            if (words.Length != 1)
    //            {
    //                lblTerNumeroIdTarjeta.Text = words[0];
    //                lblTerNombreSocio.Text = words[1];
    //                lblTerSaldoTotPagar.Text = words[2];
    //                lblTerSaldoMinPagar.Text = words[3];
    //                lblTerEstPlastico.Text = words[4];
    //            }
    //            else
    //            {
    //                OKMessageBox1.ShowMessage(Respuestas);
    //            }
    //        }
    //        else
    //        {
    //            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        StackTrace st = new StackTrace(ex, true);
    //        StackFrame frame = st.GetFrame(st.FrameCount - 1);

    //        string fileName = frame.GetFileName();
    //        string nombreMetodo = frame.GetMethod().DeclaringType.Name;
    //        int linea = frame.GetFileLineNumber();
    //        int columna = frame.GetFileColumnNumber();
    //        int codigo = frame.GetHashCode();

    //        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA TARJETAS TERCEROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
    //        if (sMensajeErrorAUDI.Length == 0)
    //        {
    //            OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTA TARJETAS TERCEROS");
    //            return;
    //        }
    //        else
    //        {
    //            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
    //            return;
    //        }
    //    }
    //}

    //protected void btnTerRegistroPago_Click(object sender, EventArgs e)
    //{
    //    string sDatosPago, sPVError, sError, sMensaje, sMensajeErrorWebServices, sOUTRespuestaPagoTerc, sMensajeError, sEtiqueta;

    //    try
    //    {
    //        if (lblTerNumeroIdTarjeta.Text.Length == 0)
    //        {
    //            OKMessageBox1.ShowMessage("No existe el numero de tarjeta. Verifique la información.");
    //            return;
    //        }

    //        if (txtTerValorPagar.Text.Length == 0)
    //        {
    //            OKMessageBox1.ShowMessage("Tiene que ingresar el valor a pagar.");
    //            return;
    //        }

    //        if (txtNumeroCuenta.Text.Length == 0)
    //        {
    //            OKMessageBox1.ShowMessage("No existe el numero de cuenta");
    //            return;
    //        }

    //        sDatosPago = lblTerNumeroIdTarjeta.Text + "|" + txtTerValorPagar.Text;

    //        log.Info("T|REGISTRO DE PAGO TARJETAS: DATOS " + sDatosPago + " USUARIO: " + ((objUsario)Session["usuarios"]).SCodigoUser + " | SUCURSAL: " + ((objUsario)Session["usuarios"]).SCodSuc + " | MAQUINA: " + ((objUsario)Session["usuarios"]).SNombreMaquina + " | FECHA: " + System.DateTime.Now);
    //        if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).GuardarPagosTerceros(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser, txtNumeroCuenta.Text, lblTerNumeroIdTarjeta.Text,
    //                                                                                    txtTerValorPagar.Text, ((objUsario)Session["usuarios"]).SNombreMaquina,

    //                                                                                    //--DATOS WEB SERVICES
    //                                                                                    lblURL.Text + "servicio_pago_tarjeta.php?wsdl", lblUsuario.Text, lblContrasena.Text, sDatosPago, out sMensaje, out sMensajeErrorWebServices,
    //                                                                                    out sOUTRespuestaPagoTerc, out sPVError, out sError))
    //        {
    //            if (sPVError.Length == 0)
    //            {
    //                if (sMensajeErrorWebServices.Length == 0)
    //                {
    //                    txtTerValorPagar.Enabled = false;
    //                    btnTerRegistroPago.Enabled = false;

    //                    log.Info("T|REGISTRO DE PAGO TARJETAS: PAGO OK " + sMensaje + " USUARIO: " + ((objUsario)Session["usuarios"]).SCodigoUser + " | SUCURSAL: " + ((objUsario)Session["usuarios"]).SCodSuc + " | MAQUINA: " + ((objUsario)Session["usuarios"]).SNombreMaquina + " | FECHA: " + System.DateTime.Now);
    //                    _CargarDatosPago(sOUTRespuestaPagoTerc, out sMensajeError, out sEtiqueta);

    //                    SINOMessageBox2.ShowMessage("El pago se realizo exitosamente. " + "<br>" + " Desea Imprimir el Comprobante..");

    //                }
    //                else
    //                {
    //                    log.Info("|REGISTRO DE PAGO TARJETAS: ERROR PAGO MENSAJE WS" + sMensajeErrorWebServices + " USUARIO: " + ((objUsario)Session["usuarios"]).SCodigoUser + " | SUCURSAL: " + ((objUsario)Session["usuarios"]).SCodSuc + " | MAQUINA: " + ((objUsario)Session["usuarios"]).SNombreMaquina + " | FECHA: " + System.DateTime.Now);
    //                    OKMessageBox1.ShowMessage(sMensajeErrorWebServices, "MENSAJE WS");
    //                }
    //            }
    //            else
    //            {
    //                log.Info("T|REGISTRO DE PAGO TARJETAS: MENSAJE_BD PAGO" + sPVError + " USUARIO: " + ((objUsario)Session["usuarios"]).SCodigoUser + " | SUCURSAL: " + ((objUsario)Session["usuarios"]).SCodSuc + " | MAQUINA: " + ((objUsario)Session["usuarios"]).SNombreMaquina + " | FECHA: " + System.DateTime.Now);
    //                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR PAGO TERCEROS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
    //                if (sMensajeErrorAUDI.Length == 0)
    //                {
    //                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR PAGO TERCEROS");
    //                    return;
    //                }
    //                else
    //                {
    //                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
    //                    return;
    //                }
    //            }
    //        }
    //        else
    //        {
    //            log.Info("T|REGISTRO DE PAGO TARJETAS: ERROR PAGO" + sError + " - " + sMensajeErrorWebServices + " USUARIO: " + ((objUsario)Session["usuarios"]).SCodigoUser + " | SUCURSAL: " + ((objUsario)Session["usuarios"]).SCodSuc + " | MAQUINA: " + ((objUsario)Session["usuarios"]).SNombreMaquina + " | FECHA: " + System.DateTime.Now);
    //            if (sError.Length == 0)
    //            {
    //                if (sMensajeErrorWebServices.Length != 0)
    //                    OKMessageBox1.ShowMessage(sMensajeErrorWebServices, "MENSAJE WS");
    //            }
    //            else
    //            {
    //                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR PAGO TERCEROS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
    //                if (sMensajeErrorAUDI.Length == 0)
    //                {
    //                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR PAGO TERCEROS");
    //                    return;
    //                }
    //                else
    //                {
    //                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
    //                    return;
    //                }
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        log.Info("T|REGISTRO DE PAGO TARJETAS: EXCEPTION PAGO" + ex + " USUARIO: " + ((objUsario)Session["usuarios"]).SCodigoUser + " | SUCURSAL: " + ((objUsario)Session["usuarios"]).SCodSuc + " | MAQUINA: " + ((objUsario)Session["usuarios"]).SNombreMaquina + " | FECHA: " + System.DateTime.Now);
    //        StackTrace st = new StackTrace(ex, true);
    //        StackFrame frame = st.GetFrame(st.FrameCount - 1);

    //        string fileName = frame.GetFileName();
    //        string nombreMetodo = frame.GetMethod().DeclaringType.Name;
    //        int linea = frame.GetFileLineNumber();
    //        int columna = frame.GetFileColumnNumber();
    //        int codigo = frame.GetHashCode();

    //        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REGISTRAR PAGO TERCEROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
    //        if (sMensajeErrorAUDI.Length == 0)
    //        {
    //            OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REGISTRAR PAGO TERCEROS");
    //            return;
    //        }
    //        else
    //        {
    //            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
    //            return;
    //        }
    //    }
    //}
    //#endregion

    //private void CargarDatos(out string sMensajeError, out string sEtiqueta)
    //{
    //    string sError;

    //    sEtiqueta = "";
    //    sMensajeError = "";

    //    try
    //    {
    //        DataSet ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarDatosSql("select * from capta_cuentas_socios where cuen_numero_cuenta = " + txtNumeroCuenta.Text + " and codigo_producto = 1", out sError));
    //        if (sError.Length == 0)
    //        {
    //            txtNombreCuenta.Text = ds.Tables[0].Rows[0]["CUEN_NOMBRE"].ToString();
    //        }
    //        else
    //        {
    //            sEtiqueta = "ERROR: NOMBRE CUENTA";
    //            sMensajeError = sError;
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        StackTrace st = new StackTrace(ex, true);
    //        StackFrame frame = st.GetFrame(st.FrameCount - 1);

    //        string fileName = frame.GetFileName();
    //        string nombreMetodo = frame.GetMethod().DeclaringType.Name;
    //        int linea = frame.GetFileLineNumber();
    //        int columna = frame.GetFileColumnNumber();
    //        int codigo = frame.GetHashCode();

    //        sEtiqueta = "Exception: NOMBRE CUENTA";
    //        sMensajeError = "Ha ocurrido un error al momento verficar la información." + "<br>" +
    //                        "Mensaje de Error: " + ex.Message + "<br>" +
    //                        "Número Línea: " + linea;
    //    }
    //}

    //protected void Button1_Click(object sender, EventArgs e)
    //{
    //    string sMensajeError, sEtiqueta;

    //    CargarDatos(out sMensajeError, out sEtiqueta);
    //    if (sMensajeError.Length != 0)
    //    {
    //        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
    //    }
    //}
    protected void btnBuscarSocio_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "~/ListadoSocioPopupIngre.aspx?tipo=1");
        ModalPopupExtender2.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender2.OnCancelScript = "Cancelari()";
        ModalPopupExtender2.Show();
    }

    protected void btnBuscarSocioE_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "~/ListadoSocioPopupIngre.aspx?tipo=1");
        ModalPopupExtender2.OnOkScript = "NewExpanseOkayiE()";
        ModalPopupExtender2.OnCancelScript = "CancelariE()";
        ModalPopupExtender2.Show();
    }

    #region PAGOS REALIZADOS
    private void listaPagosRealizados(string codigoSocio, out string sMensajeError, out string sEtiqueta)
    {
        string sError, numeroTarjeta = "", sPV_Error;

        sEtiqueta = "";
        sMensajeError = "";


        try
        {

            /*if (rblTipoBusqueda.SelectedValue == "SO")
            codigoSocio = txtReferencia.Text;
            if (rblTipoBusqueda.SelectedValue == "NT")
            numeroTarjeta = txtReferencia.Text;*/

            DataSet ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).listaPagosTarjetas(rblTipoBusqueda.SelectedValue, codigoSocio,
                                                                                                    ((objUsario)Session["usuarios"]).SCodigoUser, numeroTarjeta,
                                                                                                    TxtFechaInicial.Text, txtFechaFinal.Text, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdPagosRealizados.DataSource = ds.Tables[0];
                    grdPagosRealizados.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD: PAGOS REALIZADOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : PAGOS REALIZADOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception: PAGOS REALIZADOS";
            sMensajeError = "" + ex;
        }
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtReferencia.Text = "";
        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        divFechas.Visible = false;
        divReferencia.Visible = false;

        if (rblTipoBusqueda.SelectedValue == "FE")
            divFechas.Visible = true;
        else
            divReferencia.Visible = true;

    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        listaPagosRealizados(txtCodigoSocio.Text, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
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

    protected void btnBuscarE_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        listaPagosRealizados(txtCodigoSocioE.Text, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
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

    protected void grdPagosRealizados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "imprimir")
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "IMPRIMIR PDF", "imprimirMatri();", true);
        }

        if (e.CommandName == "imprimirPDF")
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "IMPRIMIR PDF", "imprimirPDF();", true);
        }
    }

    private void ImpresionnPDFComprobantes(DataTable dt, out string sMensajeError, out string sEtiqueta)
    {
        string sError, sPV_Error;
        DataSet ds = null;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            //string fic = @"c:\temp\Comprobante_" + DateTime.Now.Ticks + ".pdf";
            string fic = r.pathTemp + @"temp\Comprobante_" + DateTime.Now.Ticks + ".pdf";

            Document Doc = new Document(iTextSharp.text.PageSize.A5);
            Doc.AddAuthor("Cooperativa CREA");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            // Doc.SetMargins(15.2f, 10.2f, 15.2f, 10f);
            Doc.SetMargins(30f, 30f, 10f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            //  writer.PageEvent = new PDFFooter();

            Doc.Open();

            Font letravalorTit = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
            Font letraDet = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
            Font letraDetalleBold = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).listaPagosTarjetas("CP", dt.Rows[i]["NUMERO_PAGO"].ToString(),
                                                                                                            ((objUsario)Session["usuarios"]).SCodigoUser, "",
                                                                                                            TxtFechaInicial.Text, txtFechaFinal.Text, out sPV_Error, out sError));
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length != 0)
                    {
                        sEtiqueta = "MENSAJE_BD: IMPRIMIR PDF";
                        sMensajeError = sPV_Error;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : IMPRIMIR PDF";
                    sMensajeError = sError;
                }


                PdfPTable tTitulos = new PdfPTable(1);
                tTitulos.WidthPercentage = 100;
                tTitulos.HorizontalAlignment = 0;
                float[] widthstTitulos = new float[] { .1f };
                tTitulos.SetWidths(widthstTitulos);
                tTitulos.SpacingBefore = 5f;
                tTitulos.SpacingAfter = 5f;

                PdfPCell celd = new PdfPCell(new Phrase("COOPERATIVA DE AHORRO Y CRÉDITO " + ((objUsario)Session["usuarios"]).SNomEmp, letravalorTit));
                celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd.HorizontalAlignment = Element.ALIGN_CENTER;
                tTitulos.AddCell(celd);

                Doc.Add(tTitulos);

                PdfPTable tDetalle = new PdfPTable(2);
                tDetalle.WidthPercentage = 100;
                tDetalle.HorizontalAlignment = 0;
                float[] widthsttDetalle = new float[] { .1f, .2f };
                tDetalle.SetWidths(widthsttDetalle);
                tDetalle.SpacingBefore = 5f;
                tDetalle.SpacingAfter = 5f;

                PdfPCell celd1 = new PdfPCell(new Phrase("Nro. Comprobante", letraDetalleBold));
                celd1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetalle.AddCell(celd1);

                PdfPCell celd2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["numero_pago"].ToString(), letraDet));
                celd2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetalle.AddCell(celd2);
                //----

                //----
                PdfPCell celd3 = new PdfPCell(new Phrase("Fecha", letraDetalleBold));
                celd3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetalle.AddCell(celd3);

                PdfPCell celd4 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["fecha_pago"].ToString(), letraDet));
                celd4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetalle.AddCell(celd4);
                //----

                //----
                PdfPCell celd5 = new PdfPCell(new Phrase("Agencia", letraDetalleBold));
                celd5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetalle.AddCell(celd5);

                PdfPCell celd6 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["descripcion_sucursal"].ToString(), letraDet));
                celd6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetalle.AddCell(celd6);
                //----

                //----
                PdfPCell celd7 = new PdfPCell(new Phrase("Cajero", letraDetalleBold));
                celd7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetalle.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["nombre_usuario"].ToString(), letraDet));
                celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetalle.AddCell(celd8);
                //----

                //----
                PdfPCell celd9 = new PdfPCell(new Phrase("Tipo de Pago", letraDetalleBold));
                celd9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd9.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetalle.AddCell(celd9);

                PdfPCell celd10 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["forma_pago"].ToString(), letraDet));
                celd10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetalle.AddCell(celd10);
                //----

                //----
                PdfPCell celd11 = new PdfPCell(new Phrase("Nro. Cuenta", letraDetalleBold));
                celd11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetalle.AddCell(celd11);

                PdfPCell celd12 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["cuen_numero_cuenta_debita"].ToString(), letraDet));
                celd12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetalle.AddCell(celd12);
                //----

                //----
                /*PdfPCell celd13 = new PdfPCell(new Phrase("Nro. Tarjeta", letraDetalleBold));
                celd13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd13.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetalle.AddCell(celd13);

                PdfPCell celd14 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["numero_tarjeta"].ToString(), letraDet));
                celd14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetalle.AddCell(celd14);*/
                //----

                //----
                PdfPCell celdIDT = new PdfPCell(new Phrase("Nro. Tarjeta", letraDetalleBold));
                celdIDT.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdIDT.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetalle.AddCell(celdIDT);

                PdfPCell celdIDT1 = new PdfPCell(new Phrase(((Label)grdListaTarjetas.Rows[0].FindControl("lblNumTarRealEnmaGRDLSTTAR")).Text, letraDet));
                celdIDT1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdIDT1.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetalle.AddCell(celdIDT1);
                //----

                //----
                PdfPCell celd15 = new PdfPCell(new Phrase("Titular", letraDetalleBold));
                celd15.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd15.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetalle.AddCell(celd15);

                PdfPCell celd16 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["nombre_socio"].ToString(), letraDet));
                celd16.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetalle.AddCell(celd16);
                //----

                //----
                PdfPCell celdE1 = new PdfPCell(new Phrase(" ", letraDetalleBold));
                celdE1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdE1.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetalle.AddCell(celdE1);

                PdfPCell celdE2 = new PdfPCell(new Phrase(" ", letraDet));
                celdE2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdE2.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetalle.AddCell(celdE2);
                //----

                //----
                PdfPCell celd17 = new PdfPCell(new Phrase("Motivo Depósito", letraDetalleBold));
                celd17.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd17.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetalle.AddCell(celd17);

                PdfPCell celd18 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["observacion"].ToString(), letraDet));
                celd18.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd18.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetalle.AddCell(celd18);
                //----

                //----
                PdfPCell celd19 = new PdfPCell(new Phrase("Tipo Tarjeta", letraDetalleBold));
                celd19.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd19.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetalle.AddCell(celd19);

                PdfPCell celd20 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["tipo_tarjeta"].ToString(), letraDet));
                celd20.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetalle.AddCell(celd20);
                //----

                //----
                PdfPCell celd21 = new PdfPCell(new Phrase("Valor Cancelado", letraDetalleBold));
                celd21.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd21.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetalle.AddCell(celd21);

                PdfPCell celd22 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["valor"].ToString(), letraDet));
                celd22.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd22.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetalle.AddCell(celd22);

                Doc.Add(tDetalle);

                PdfPTable tFirmas = new PdfPTable(1);
                tFirmas.WidthPercentage = 100;
                tFirmas.HorizontalAlignment = 0;
                float[] widthstFirmas = new float[] { .1f };
                tFirmas.SetWidths(widthstFirmas);
                tFirmas.SpacingBefore = 5f;
                tFirmas.SpacingAfter = 5f;

                PdfPCell celdFirma = new PdfPCell(new Phrase("\n\n___________________________________\n" +
                                                             "FIRMA", letraDetalleBold));
                celdFirma.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirma.HorizontalAlignment = Element.ALIGN_CENTER;
                tFirmas.AddCell(celdFirma);
                Doc.Add(tFirmas);
            }


            Doc.Close();
            string path = fic;

            Response.Redirect("~/printxls.aspx?archivo=" + fic + "");


            /*WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                Response.TransmitFile(path);
            }*/
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : IMPRIMIR PDF";
            sMensajeError = "" + ex;
        }
    }

    protected void btnImprimirPDF_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        DataTable dt = new DataTable();

        dt.Columns.Add(new DataColumn("NUMERO_PAGO"));

        DataRow dw = dt.NewRow();

        dw["NUMERO_PAGO"] = ((Label)grdPagosRealizados.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("lblNumeroPagoGRDPAG")).Text;

        dt.Rows.Add(dw);


        ImpresionnPDFComprobantes(dt, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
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

    protected void grdPagosRealizados_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onclick", "myButton_onclick(" + e.Row.RowIndex + ")");
        }
    }

    private void imprimirComprobMatri(DataTable dt, out string sMensajeError, out string sEtiqueta)
    {
        string sError, sPV_Error;
        DataSet ds = null;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objUsario obj = (objUsario)Session["usuarios"];
            string s;
            List<string> L = new List<string>();

            for (int j = 0; j < dt.Rows.Count; j++)
            {
                ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).listaPagosTarjetas("CP", dt.Rows[j]["NUMERO_PAGO"].ToString(),
                                                                                                        ((objUsario)Session["usuarios"]).SCodigoUser, "",
                                                                                                        TxtFechaInicial.Text, txtFechaFinal.Text, out sPV_Error, out sError));
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length != 0)
                    {
                        sEtiqueta = "MENSAJE_BD: IMPRIMIR MATRICIAL";
                        sMensajeError = sPV_Error;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : IMPRIMIR MATRICIAL";
                    sMensajeError = sError;
                }

                s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);//elije recibo en TMU
                L.Add(s);

                s = ("     COOPERATIVA DE AHORRO Y CREDITO " + obj.SNomEmp);
                L.Add(s);

                s = ("  Comprobante de Pago Tarjeta de Credito MASTERCARD");
                L.Add(s);

                s = (" Nro. Comprobante:  " + ds.Tables[0].Rows[0]["numero_pago"].ToString());
                L.Add(s);

                s = (" Fecha : " + ds.Tables[0].Rows[0]["fecha_pago"].ToString());
                L.Add(s);

                s = (" Agencia : " + ds.Tables[0].Rows[0]["descripcion_sucursal"].ToString());
                L.Add(s);

                s = (" Cajero : " + ds.Tables[0].Rows[0]["nombre_usuario"].ToString());
                L.Add(s);

                s = (" Tipo de Pago : " + ds.Tables[0].Rows[0]["forma_pago"].ToString());
                L.Add(s);

                s = (" Nro. Cuenta : " + ds.Tables[0].Rows[0]["cuen_numero_cuenta_debita"].ToString());
                L.Add(s);

                if (ds.Tables[0].Rows[0]["forma_pago"].ToString().Equals("EFECTIVO"))
                {
                    s = (" Nro. Tarjeta : " + ((Label)grdListaTarjetasE.Rows[0].FindControl("lblNumTarRealEnmaGRDLSTTAR")).Text);
                    L.Add(s);
                }
                else
                {
                    s = (" Nro. Tarjeta : " + ((Label)grdListaTarjetas.Rows[0].FindControl("lblNumTarRealEnmaGRDLSTTAR")).Text);
                    L.Add(s);
                }

                s = (" Titular : " + ds.Tables[0].Rows[0]["nombre_socio"].ToString());
                L.Add(s);

                s = ("");
                L.Add(s);

                s = (" Motivo Deposito: " + ds.Tables[0].Rows[0]["observacion"].ToString());
                L.Add(s);

                s = (" Tipo de Tarjeta: " + ds.Tables[0].Rows[0]["tipo_tarjeta"].ToString());
                L.Add(s);

                s = (" Valor Cancelado: " + Convert.ToDecimal(ds.Tables[0].Rows[0]["valor"].ToString()).ToString("#####0.00"));
                L.Add(s);
                s = ("    ");
                L.Add(s);

                s = "";
                L.Add(s);
                s = "";
                L.Add(s);

                s = ("       __________________________");
                L.Add(s);
                s = ("               FIRMA");
                L.Add(s);


                s = " ";
                L.Add(s);

                if (((objUsario)Session["usuarios"]).STipoImpresora == "TMU950")
                {
                    for (int i = 0; i <= 10; i++)
                    {
                        s = (" ");
                        L.Add(s);

                    }
                }
                else
                {
                    for (int i = 0; i <= 5; i++)
                    {
                        s = (" ");
                        L.Add(s);

                    }
                }

                s = @"" + chr(27) + @"" + chr(105);//corta en TMU
                L.Add(s);
                s = @"" + chr(27) + @"" + chr(64);
                L.Add(s);
                s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
                L.Add(s);
            }

            agregarTexto(L);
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR COMPROBANTE TARJETA CREDITO MASTERCARD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR COMPROBANTE TARJETA CREDITO MASTERCARD");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnImprimirMatri_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        DataTable dt = new DataTable();

        dt.Columns.Add(new DataColumn("NUMERO_PAGO"));

        DataRow dw = dt.NewRow();

        dw["NUMERO_PAGO"] = ((Label)grdPagosRealizados.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("lblNumeroPagoGRDPAG")).Text;

        dt.Rows.Add(dw);

        imprimirComprobMatri(dt, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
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

    protected void chkSeleccionaImp_CheckedChanged(object sender, EventArgs e)
    {
        if (((CheckBox)grdPagosRealizados.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("chkSeleccionaImp")).Checked == true)
            grdPagosRealizados.Rows[int.Parse(txtNumeroRegistro.Text)].BackColor = System.Drawing.Color.Yellow;
        else
            grdPagosRealizados.Rows[int.Parse(txtNumeroRegistro.Text)].BackColor = System.Drawing.Color.White;
    }

    protected void btnImprimirPDFTodos_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        DataTable dt = new DataTable();

        dt.Columns.Add(new DataColumn("NUMERO_PAGO"));

        for (int i = 0; i < grdPagosRealizados.Rows.Count; i++)
        {
            if (((CheckBox)grdPagosRealizados.Rows[i].FindControl("chkSeleccionaImp")).Checked == true)
            {
                DataRow dw = dt.NewRow();

                dw["NUMERO_PAGO"] = ((Label)grdPagosRealizados.Rows[i].FindControl("lblNumeroPagoGRDPAG")).Text;

                dt.Rows.Add(dw);
            }
        }

        if (dt.Rows.Count == 0)
        {
            OKMessageBox1.ShowMessage("No se ha seleccionado ningun registro para impresión.");
            return;
        }


        ImpresionnPDFComprobantes(dt, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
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

    protected void btnImprimirMatriTodos_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        DataTable dt = new DataTable();

        dt.Columns.Add(new DataColumn("NUMERO_PAGO"));

        for (int i = 0; i < grdPagosRealizados.Rows.Count; i++)
        {
            if (((CheckBox)grdPagosRealizados.Rows[i].FindControl("chkSeleccionaImp")).Checked == true)
            {
                DataRow dw = dt.NewRow();

                dw["NUMERO_PAGO"] = ((Label)grdPagosRealizados.Rows[i].FindControl("lblNumeroPagoGRDPAG")).Text;

                dt.Rows.Add(dw);
            }
        }

        if (dt.Rows.Count == 0)
        {
            OKMessageBox1.ShowMessage("No se ha seleccionado ningun registro para impresión.");
            return;
        }

        imprimirComprobMatri(dt, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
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
    #endregion

    protected void chkSeleccionarTodo_CheckedChanged(object sender, EventArgs e)
    {
        if (chkSeleccionarTodo.Checked == true)
        {
            for (int i = 0; i < grdPagosRealizados.Rows.Count; i++)
            {
                ((CheckBox)grdPagosRealizados.Rows[i].FindControl("chkSeleccionaImp")).Checked = true;
                grdPagosRealizados.Rows[i].BackColor = System.Drawing.Color.Yellow;
            }
        }
        else
        {
            for (int i = 0; i < grdPagosRealizados.Rows.Count; i++)
            {
                ((CheckBox)grdPagosRealizados.Rows[i].FindControl("chkSeleccionaImp")).Checked = false;
                grdPagosRealizados.Rows[i].BackColor = System.Drawing.Color.White;
            }
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        //IframeDOCU.Attributes["src"] = "../Documentologia/CompartirDocumento.aspx?ARCHIVO=" + nombreArchivo + "&RUTA=" + rutaArchivo + "&GUARDAR=NO" 
        //string pagina = 
        Session["TabPanelActivo"] = TabContainer1.ActiveTabIndex;
        Response.Redirect("TCConsultasTarjeta.aspx");

    }

    protected void btnNuevoE_Click(object sender, EventArgs e)
    {
        Session["TabPanelActivo"] = TabContainer1.ActiveTabIndex;
        Response.Redirect("TCConsultasTarjeta.aspx");

    }

    #region REGISSTRO BILLETES

    protected void btnRegBilletes_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtDetalle = (DataTable)ViewState["serie"];
            DataTable dtDetalle50 = (DataTable)ViewState["serie50"];
            int sValor = 100, sSuma = 0;
            int sValor50 = 50, sSuma50 = 0;

            txtNumeroBilletes100.Text = lblCantidadBilletes.Text;

            dtDetalle.Clear();
            ViewState["serie"] = dtDetalle;
            grdSeries.DataSource = dtDetalle;
            grdSeries.DataBind();

            if (txtNumeroBilletes100.Text.Length != 0)
            {
                for (int i = 0; i < int.Parse(txtNumeroBilletes100.Text); i++)
                {
                    dtDetalle.Rows.Add("1",//**codigo_desglose
                                       "BILLETES",//***denominacion
                                       "100",//***valor
                                       ""//***serie_billete
                                        );

                    sSuma = sSuma + sValor;
                }
            }

            ViewState["serie"] = dtDetalle;
            grdSeries.DataSource = dtDetalle;
            grdSeries.DataBind();
            lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

            #region billetes 50

            txtNumeroBilletes50.Text = lblCantidadBilletes50.Text;

            dtDetalle50.Clear();
            ViewState["serie50"] = dtDetalle50;
            grdSeries50.DataSource = dtDetalle50;
            grdSeries50.DataBind();

            if (txtNumeroBilletes50.Text.Length != 0)
            {
                for (int i = 0; i < int.Parse(txtNumeroBilletes50.Text); i++)
                {
                    dtDetalle50.Rows.Add("2",//**codigo_desglose
                                       "BILLETES",//***denominacion
                                       "50",//***valor
                                       ""//***serie_billete
                                        );

                    sSuma50 = sSuma50 + sValor50;
                }
            }

            ViewState["serie50"] = dtDetalle50;
            grdSeries50.DataSource = dtDetalle50;
            grdSeries50.DataBind();
            lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

            #endregion

            ModalPopupExtender6.Show();
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();



            log.Error("Ha ocurrido un error al momento de registrar la serie de los billetes: " + ex.Message + "Número Línea: " + linea + " Proyecto: CITYCOM");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REGISTRO SERIE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REGISTRO SERIE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtNumeroBilletes100_TextChanged(object sender, EventArgs e)
    {
        btnGenerarFilas_Click(null, null);
    }
    protected void txtNumeroBilletes50_TextChanged(object sender, EventArgs e)
    {
        btnGenerarFilas50_Click(null, null);
    }

    protected void btnGenerarFilas_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtDetalle = (DataTable)ViewState["serie"];
            int sValor = 100, sSuma = 0;
            lblMensajeDesglose.Text = null;

            #region billetes 100
            if (grdSeries.Rows.Count == 0)//genera solo la primera vez
            {
                if (lblCantidadBilletes.Text.Length != 0)
                {
                    if (Convert.ToDecimal(txtNumeroBilletes100.Text) < Convert.ToDecimal(lblCantidadBilletes.Text))
                    {
                        txtNumeroBilletes100.Text = lblCantidadBilletes.Text;

                        lblValorDesgloseSeries.Text = null;


                        dtDetalle.Clear();
                        ViewState["serie"] = dtDetalle;
                        grdSeries.DataSource = dtDetalle;
                        grdSeries.DataBind();

                        for (int i = 0; i < int.Parse(txtNumeroBilletes100.Text); i++)
                        {
                            dtDetalle.Rows.Add("1",//**codigo_desglose
                                               "BILLETES",//***denominacion
                                               "100",//***valor
                                               ""//***serie_billete
                                                );

                            sSuma = sSuma + sValor;
                        }

                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                        ViewState["serie"] = dtDetalle;
                        grdSeries.DataSource = dtDetalle;
                        grdSeries.DataBind();
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                        lblMensajeDesglose.Text = "El Número de Billetes de $100.00 no puede ser menor al Número ingresado en el Desglose.  " + lblCantidadBilletes.Text;
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        dtDetalle.Clear();
                        ViewState["serie"] = dtDetalle;
                        grdSeries.DataSource = dtDetalle;
                        grdSeries.DataBind();

                        for (int i = 0; i < int.Parse(txtNumeroBilletes100.Text); i++)
                        {
                            dtDetalle.Rows.Add("1",//**codigo_desglose
                                               "BILLETES",//***denominacion
                                               "100",//***valor
                                               ""//***serie_billete
                                                );

                            sSuma = sSuma + sValor;
                        }


                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                        ViewState["serie"] = dtDetalle;
                        grdSeries.DataSource = dtDetalle;
                        grdSeries.DataBind();
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                        ModalPopupExtender6.Show();
                        //return;
                    }
                }
                else
                {
                    dtDetalle.Clear();
                    ViewState["serie"] = dtDetalle;
                    grdSeries.DataSource = dtDetalle;
                    grdSeries.DataBind();

                    for (int i = 0; i < int.Parse(txtNumeroBilletes100.Text); i++)
                    {
                        dtDetalle.Rows.Add("1",//**codigo_desglose
                                           "BILLETES",//***denominacion
                                           "100",//***valor
                                           ""//***serie_billete
                                            );

                        sSuma = sSuma + sValor;
                    }


                    lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                    ViewState["serie"] = dtDetalle;
                    grdSeries.DataSource = dtDetalle;
                    grdSeries.DataBind();
                    lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                    ModalPopupExtender6.Show();
                    //return;
                }
                #endregion

            }
            else
            {
                if (Convert.ToDecimal(txtNumeroBilletes100.Text) < Convert.ToDecimal(lblCantidadBilletes.Text))
                {
                    lblMensajeDesglose.Text = "El Número de Billetes de $100.00 no puede ser menor al Número ingresado en el Desglose.  " + lblCantidadBilletes.Text;
                    txtNumeroBilletes100.Text = grdSeries.Rows.Count.ToString();//lblCantidadBilletes.Text;
                    sSuma = 100 * Convert.ToInt16(txtNumeroBilletes100.Text);
                    lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                    ModalPopupExtender6.Show();
                    return;
                }
                else
                {
                    if (Convert.ToDecimal(txtNumeroBilletes100.Text) < grdSeries.Rows.Count)
                    {
                        lblMensajeDesglose.Text = "Para eliminar filas debe realizar desde la opcion X   ";
                        txtNumeroBilletes100.Text = grdSeries.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma = 100 * Convert.ToInt16(txtNumeroBilletes100.Text);
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        int cont100 = grdSeries.Rows.Count;
                        dtDetalle.Clear();

                        for (int i = 0; i < grdSeries.Rows.Count; i++)
                        {
                            dtDetalle.Rows.Add("1",//**codigo_desglose
                                          "BILLETES",//***denominacion
                                          "100",//***valor
                                          ((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text.Trim()//***serie_billete
                                           );

                        }

                        for (int i = 0; i < int.Parse(txtNumeroBilletes100.Text) - cont100; i++) //agrega la diferencia entre la grilla y txtNumeroBilletes100
                        {
                            dtDetalle.Rows.Add("1",//**codigo_desglose
                                           "BILLETES",//***denominacion
                                           "100",//***valor
                                           ""//***serie_billete
                                            );

                            sSuma = 100 * Convert.ToInt16(txtNumeroBilletes100.Text);

                            ViewState["serie"] = dtDetalle;
                            grdSeries.DataSource = dtDetalle;
                            grdSeries.DataBind();
                            lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                        }
                        ModalPopupExtender6.Show();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            // lblMensajeDesglose.Text = "Exception : GENERAR REGISTROS BILLETES $100.00 <br>";

            log.Error("Ha ocurrido un error al momento de registrar $100.00: " + ex.Message + "Número Línea: " + linea + " Proyecto: CITYCOM");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR REGISTROS BILLETES $100.00", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesglose.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : GENERAR REGISTROS BILLETES $100.00";

                return;
            }
            else
            {

                lblMensajeDesglose.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }
    protected void btnGenerarFilas50_Click(object sender, EventArgs e)
    {
        try
        {

            DataTable dtDetalle50 = (DataTable)ViewState["serie50"];
            int sValor50 = 50, sSuma50 = 0;
            lblMensajeDesglose.Text = null;
            #region billetes 50

            if (grdSeries50.Rows.Count == 0)
            {

                if (lblCantidadBilletes50.Text.Length != 0)
                {
                    if (Convert.ToDecimal(txtNumeroBilletes50.Text) < Convert.ToDecimal(lblCantidadBilletes50.Text))
                    {
                        txtNumeroBilletes50.Text = lblCantidadBilletes50.Text;

                        lblValorDesgloseSeries50.Text = null;

                        dtDetalle50.Clear();
                        ViewState["serie50"] = dtDetalle50;
                        grdSeries50.DataSource = dtDetalle50;
                        grdSeries50.DataBind();

                        for (int i = 0; i < int.Parse(txtNumeroBilletes50.Text); i++)
                        {
                            dtDetalle50.Rows.Add("2",//**codigo_desglose
                                               "BILLETES",//***denominacion
                                               "50",//***valor
                                               ""//***serie_billete
                                                );

                            sSuma50 = sSuma50 + sValor50;
                        }

                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                        ViewState["serie50"] = dtDetalle50;
                        grdSeries50.DataSource = dtDetalle50;
                        grdSeries50.DataBind();

                        lblMensajeDesglose.Text = "El Número de Billetes de $50.00 no puede ser menor al Número ingresado en el Desglose." + lblCantidadBilletes50.Text;
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        dtDetalle50.Clear();
                        ViewState["serie50"] = dtDetalle50;
                        grdSeries50.DataSource = dtDetalle50;
                        grdSeries50.DataBind();

                        for (int i = 0; i < int.Parse(txtNumeroBilletes50.Text); i++)
                        {
                            dtDetalle50.Rows.Add("2",//**codigo_desglose
                                               "BILLETES",//***denominacion
                                               "50",//***valor
                                               ""//***serie_billete
                                                );

                            sSuma50 = sSuma50 + sValor50;
                        }


                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                        ViewState["serie50"] = dtDetalle50;
                        grdSeries50.DataSource = dtDetalle50;
                        grdSeries50.DataBind();
                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                        ModalPopupExtender6.Show();
                    }
                }
                else
                {
                    dtDetalle50.Clear();
                    ViewState["serie50"] = dtDetalle50;
                    grdSeries50.DataSource = dtDetalle50;
                    grdSeries50.DataBind();

                    for (int i = 0; i < int.Parse(txtNumeroBilletes50.Text); i++)
                    {
                        dtDetalle50.Rows.Add("2",//**codigo_desglose
                                       "BILLETES",//***denominacion
                                       "50",//***valor
                                       ""//***serie_billete
                                        );

                        sSuma50 = sSuma50 + sValor50;
                    }
                    lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                    ViewState["serie50"] = dtDetalle50;
                    grdSeries50.DataSource = dtDetalle50;
                    grdSeries50.DataBind();
                    lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                    ModalPopupExtender6.Show();
                }

                #endregion

            }
            else
            {
                if (Convert.ToDecimal(txtNumeroBilletes50.Text) < Convert.ToDecimal(lblCantidadBilletes50.Text))
                {
                    lblMensajeDesglose.Text = "El Número de Billetes de $50.00 no puede ser menor al Número ingresado en el Desglose." + lblCantidadBilletes50.Text;
                    txtNumeroBilletes50.Text = grdSeries50.Rows.Count.ToString();//lblCantidadBilletes50.Text;
                    sSuma50 = 50 * Convert.ToInt16(txtNumeroBilletes50.Text);
                    lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);
                    ModalPopupExtender6.Show();
                    return;
                }
                else
                {

                    if (Convert.ToInt16(txtNumeroBilletes50.Text) < grdSeries50.Rows.Count) // la grilla tiene mas registros que el numero de billetes 50 elimina la diferencia
                    {
                        lblMensajeDesglose.Text = "Para eliminar filas debe realizar desde la opcion X   ";
                        txtNumeroBilletes50.Text = grdSeries50.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma50 = 50 * Convert.ToInt16(txtNumeroBilletes50.Text);
                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        int cont50 = grdSeries50.Rows.Count;
                        dtDetalle50.Clear();
                        for (int i = 0; i < grdSeries50.Rows.Count; i++)
                        {
                            dtDetalle50.Rows.Add("2",//**codigo_desglose
                                          "BILLETES",//***denominacion
                                          "50",//***valor
                                          ((TextBox)grdSeries50.Rows[i].FindControl("txtSerieGRDSERIES50")).Text.Trim()//***serie_billete
                                           );

                        }
                        for (int i = 0; i < int.Parse(txtNumeroBilletes50.Text) - cont50; i++) //agrega la diferencia entre la grilla y txtNumeroBilletes100
                        {
                            dtDetalle50.Rows.Add("2",//**codigo_desglose
                                           "BILLETES",//***denominacion
                                           "50",//***valor
                                           ""//***serie_billete
                                            );

                            sSuma50 = 50 * Convert.ToInt16(txtNumeroBilletes50.Text);

                            ViewState["serie50"] = dtDetalle50;
                            grdSeries50.DataSource = dtDetalle50;
                            grdSeries50.DataBind();
                            lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                            ModalPopupExtender6.Show();
                        }
                    }
                }
            }

        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            //lblMensajeDesglose.Text = "Exception : GENERAR REGISTROS BILLETES 50 <br>";

            log.Error("Ha ocurrido un error al momento de registrar $50.00: " + ex.Message + "Número Línea: " + linea + " Proyecto: CITYCOM");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR REGISTROS BILLETES $50", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesglose.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : GENERAR REGISTROS BILLETES $50";
                return;
            }
            else
            {
                lblMensajeDesglose.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }
    protected void grdSeries_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int sSuma = 0;
        try
        {
            if (lblCantidadBilletes.Text == "")
            {
                lblCantidadBilletes.Text = "0";
            }
            if (e.CommandName == "eliminar100")
            {
                if (grdSeries.Rows.Count > 0)
                {
                    if (Convert.ToDecimal(grdSeries.Rows.Count - 1) < Convert.ToDecimal(lblCantidadBilletes.Text))
                    {
                        lblMensajeDesglose.Text = "El Número de Billetes de $100.00 no puede ser menor al Número ingresado en el Desglose.  " + lblCantidadBilletes.Text;
                        txtNumeroBilletes100.Text = grdSeries.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma = 100 * Convert.ToInt16(txtNumeroBilletes100.Text);
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        DataTable dtDetalle = (DataTable)ViewState["serie"];
                        ViewState["serie"] = dtDetalle;
                        dtDetalle.Clear();

                        for (int i = 0; i < grdSeries.Rows.Count; i++)
                        {
                            dtDetalle.Rows.Add("1",//**codigo_desglose
                                          "BILLETES",//***denominacion
                                          "100",//***valor
                                          ((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text.Trim()//***serie_billete
                                           );

                        }
                        int rowNum = int.Parse(e.CommandArgument.ToString());
                        dtDetalle.Rows.RemoveAt(rowNum);
                        ViewState["serie"] = dtDetalle;
                        grdSeries.DataSource = dtDetalle;
                        grdSeries.DataBind();
                        txtNumeroBilletes100.Text = grdSeries.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma = 100 * Convert.ToInt16(txtNumeroBilletes100.Text);
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                        ModalPopupExtender6.Show();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();



            log.Error("ELIMINAR DETALLE DENOMINACION: " + ex.Message + "Número Línea: " + linea + " Proyecto: CITYCOM");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR DETALLE DENOMINACION  $100.00", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DETALLE DENOMINACION  $100.00");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void grdSeries50_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int sSuma50 = 0;
        try
        {
            if (lblCantidadBilletes50.Text == "")
            {
                lblCantidadBilletes50.Text = "0";
            }
            if (e.CommandName == "eliminar50")
            {
                if (grdSeries50.Rows.Count > 0)
                {
                    if (Convert.ToDecimal(grdSeries50.Rows.Count - 1) < Convert.ToDecimal(lblCantidadBilletes50.Text))
                    {
                        lblMensajeDesglose.Text = "El Número de Billetes de $50.00 no puede ser menor al Número ingresado en el Desglose.  " + lblCantidadBilletes50.Text;
                        txtNumeroBilletes50.Text = grdSeries50.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma50 = 50 * Convert.ToInt16(txtNumeroBilletes50.Text);
                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        DataTable dtDetalle50 = (DataTable)ViewState["serie50"];
                        ViewState["serie50"] = dtDetalle50;
                        dtDetalle50.Clear();

                        for (int i = 0; i < grdSeries50.Rows.Count; i++)
                        {
                            dtDetalle50.Rows.Add("2",//**codigo_desglose
                                          "BILLETES",//***denominacion
                                          "50",//***valor
                                          ((TextBox)grdSeries50.Rows[i].FindControl("txtSerieGRDSERIES50")).Text.Trim()//***serie_billete
                                           );

                        }
                        int rowNum = int.Parse(e.CommandArgument.ToString());
                        dtDetalle50.Rows.RemoveAt(rowNum);
                        ViewState["serie50"] = dtDetalle50;
                        grdSeries50.DataSource = dtDetalle50;
                        grdSeries50.DataBind();
                        txtNumeroBilletes50.Text = grdSeries50.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma50 = 50 * Convert.ToInt16(txtNumeroBilletes50.Text);
                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);
                        ModalPopupExtender6.Show();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();



            log.Error("ELIMINAR DETALLE DENOMINACION: " + ex.Message + "Número Línea: " + linea + " Proyecto: CITYCOM");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR DETALLE DENOMINACION  $50.00", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DETALLE DENOMINACION  $50.00");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnSalir_Click(object sender, EventArgs e)
    {
        try
        {
            lblMensajeDesglose.Text = null;

            for (int i = 0; i < grdSeries.Rows.Count; i++)
            {
                if (((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text.Length == 0)
                {
                    lblMensajeDesglose.Text = "Tiene que Ingresar la Serie de todos los Billetes  de alta denominacion ($100.00)...";
                    ModalPopupExtender6.Show();
                }
            }
            for (int i = 0; i < grdSeries50.Rows.Count; i++)
            {
                if (((TextBox)grdSeries50.Rows[i].FindControl("txtSerieGRDSERIES50")).Text.Trim().Length == 0)
                {
                    lblMensajeDesglose.Text = "Tiene que Ingresar la Serie de todos los Billetes de alta denominacion ($50.00)...";
                    ModalPopupExtender6.Show();
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();


            ModalPopupExtender6.Show();

            log.Error("Ha ocurrido un error al momento en el registo de serie: " + ex.Message + "Número Línea: " + linea + " Proyecto: CITYCOM");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REGISTRO SERIE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REGISTRO SERIE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }


        }
    }

    void CargarBilletes(out string sMensajeError, out string sEtiqueta)
    {
        string sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt1 = (new clsInformacion(objGen)).CargarDatosEfectivo(objUse.SCodigoEmp, "1", out sError);
            if (sError.Length == 0)
            {
                grdBilletes.DataSource = dt1.Tables[0];
                grdBilletes.Visible = true;
                grdBilletes.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : CARGAR BILLETES";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            sEtiqueta = "Exception : CARGAR BILLETES";
            sMensajeError = "INFORMAR AL SISTEMA.";

            log.Error("Ha ocurrido un error al momento de recuperar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: CITYCOM");
        }
    }

    #endregion

    #region FLUJO TARJETAS
    private void historialTarjetas(string codigoSocio, out string mensajeError, out string etiqueta)
    {
        string sPV_Error, sError;

        etiqueta = "";
        mensajeError = "";

        try
        {
            grdHistorial.DataSource = null;
            grdHistorial.DataBind();

            DataSet ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).historialTarjetas(codigoSocio, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 1)
                    {
                        grdHistorial.DataSource = ds.Tables[0];
                        grdHistorial.DataBind();
                    }
                }
                else
                {
                    etiqueta = "MENSAJE_BD : HITORIAL TARJETAS";
                    mensajeError = sPV_Error;
                }
            }
            else
            {
                etiqueta = "ERROR : HITORIAL TARJETAS";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception : HITORIAL TARJETAS";
            mensajeError = "" + ex;
        }
    }
    protected void chkHistorialTarjetas_CheckedChanged(object sender, EventArgs e)
    {
        string mensajeError, etiqueta;

        grdHistorial.DataSource = null;
        grdHistorial.DataBind();

        if (chkHistorialTarjetas.Checked == true)
        {
            if (txtCodigoSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del socio, por favor verifique la información.");
                return;
            }

            historialTarjetas(txtCodigoSocio.Text, out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, etiqueta);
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
    #endregion

}