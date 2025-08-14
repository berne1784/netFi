using CapaDatosObjetos;
using CapaDeDatosTarjetasCredito;
using CapaDeValidacion;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.ModelBinding;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;
using System.Security.Policy;

public partial class TarjetasCredito_TCSociosRecompensas : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "TAR_CREA_RECOMPENSAS";
    r2d2 r = new r2d2();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;
            btnImprimirPDF.Enabled = false;

            txtValorPlan.Enabled = false;
            txtValorPlan.Text = "10";

            txtFechaVigencia.Text = System.DateTime.Now.AddYears(1).ToString();
            txtFechaVigencia.Enabled = false;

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
        }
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

    private void limpiar()
    {
        grdListaTarjetas.DataSource = null;
        grdListaTarjetas.DataBind();

        lblNombreSocio.Text = "";
    }

    protected void btnConsultas_Click(object sender, EventArgs e)
    {
        string Respuestas, sMensajeError, sEtiqueta, mensajeError, etiqueta;

        string sPVError, sError;

        string tipoBusqueda = "CODIGO";
        string cedula = "";

        listaRecompensas(out mensajeError, out etiqueta);
        if (mensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(mensajeError, etiqueta);
            return;
        }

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
                    }
                    else
                    {
                        sEtiqueta = "ERROR: BUSCAR SOCIO";
                        sMensajeError = "No se pudo encontrar";
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                        return;
                    }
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECOMPENSAS SOCIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECOMPENSAS SOCIOS");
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
                //words[12]: Pagos
                //words[13]: Créditos
                NumberFormatInfo provider = new NumberFormatInfo();
                provider.NumberDecimalSeparator = ".";
                provider.NumberGroupSeparator = ",";

                if (words.Length != 1)
                {
                    lblNombreSocio.Text = words[1];
                    lblCupoDisponible.Text = words[10];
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

    private void consultaRecompensas(string sIDTarjeta, out string sMensajeError, out string sEtiqueta)
    {
        string Respuestas;

        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_recompensa_tarjeta.php?wsdl", lblUsuario.Text, lblContrasena.Text, "ConsultaRecompensa", "tarjeta", sIDTarjeta,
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

                NumberFormatInfo provider = new NumberFormatInfo();
                provider.NumberDecimalSeparator = ".";
                provider.NumberGroupSeparator = ",";

                if (words.Length != 1)
                {
                    string descripEstado = "";

                    if (words[1] == "A")
                        descripEstado = "ACTIVO";

                    sEtiqueta = "MENSAJE WS";
                    sMensajeError = "ESTADO: " + descripEstado + " FECHA ACTIVACIÓN: " + words[2];
                }
                else
                {
                    /*sEtiqueta = "MENSAJE WS";
                    sMensajeError = words[0];*/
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

    private void listaRecompensas(out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).buscaRecompensas("CS", txtCodigoSocio.Text, "", "01/01/1900", "01/01/1900", out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdRecompensas.DataSource = ds.Tables[0];
                    grdRecompensas.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD: LISTA RECOMPENSAS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA RECOMPENSAS";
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

            sEtiqueta = "Exception : LISTA RECOMPENSAS";
            sMensajeError = "Ha ocurrido un error al momento de listar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void btnBuscarSocio_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "~/ListadoSocioPopupIngre.aspx?tipo=1");
        ModalPopupExtender2.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender2.OnCancelScript = "Cancelari()";
        ModalPopupExtender2.Show();
    }

    protected void grdListaTarjetas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sMensajeError, sEtiqueta;

        try
        {
            if (e.CommandName == "consultar")
            {
                for (int i = 0; i < grdListaTarjetas.Rows.Count; i++)
                    grdListaTarjetas.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                lblNumeroTarjeta.Text = ((Label)grdListaTarjetas.Rows[sNUMROW].FindControl("lblIDTarjetaGRDLSTTAR")).Text;

                btnGuardar.Enabled = true;

                _ConsultarSaldosTarjetas(((Label)grdListaTarjetas.Rows[sNUMROW].FindControl("lblIDTarjetaGRDLSTTAR")).Text, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                {
                    btnGuardar.Enabled = false;
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                }

                consultaRecompensas(((Label)grdListaTarjetas.Rows[sNUMROW].FindControl("lblIDTarjetaGRDLSTTAR")).Text, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                {
                    btnGuardar.Enabled = false;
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

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("TCSociosRecompensas.aspx");
    }

    private void correoElectronico(out string email, out string mensajeError, out string etiqueta)
    {
        string sError;

        email = "";
        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarDatosSql("select correo_electronico from vimacoop.pers_correos_electronicos where codigo_persona = " + txtCodigoSocio.Text + " and principal = 1", out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                    email = ds.Tables[0].Rows[0]["correo_electronico"].ToString();
                else
                    mensajeError = "No existe el correo electrónico del socio.";
            }
            else
            {
                etiqueta = "ERROR: CORREO ELECTRONICO";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: CORREO ELECTRONICO";
            mensajeError = "" + ex;
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sPVError, sError, mensajeError, etiqueta, outputCodigoRecompensa, sMensajeErrorWebServices, sMensajeWS, email;
        string rutaPlanRecompensa = @"C:\server\FinancieroCore\pdfTC\PLAN RECOMPENSA.pdf";
        try
        {
            if (txtCodigoSocio.Text.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del socio.");
                return;
            }

            if (lblNumeroTarjeta.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar una tarjeta.");
                return;
            }

            if (txtValorPlan.Text.Trim().Length != 0)
            {
                if (Convert.ToDecimal(txtValorPlan.Text) <= 0)
                {
                    OKMessageBox1.ShowMessage("El valor del plan tien que ser mayor a cero(0).");
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el valor del plan.");
                return;
            }

            (new clsValidacion()).ValidaFecha("1", txtFechaVigencia.Text, "", out mensajeError);
            if (mensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(mensajeError, "FECHA VIGENCIA");
                return;
            }

            correoElectronico(out email, out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(mensajeError, "FECHA VIGENCIA");
                return;
            }

            if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).guardarRecompensas("GRABAR", txtCodigoSocio.Text, lblNumeroTarjeta.Text, "PR",
                                                                                        txtValorPlan.Text, txtFechaVigencia.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                        ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                        "N", "4", lblCodigoRecompensa.Text.Length == 0 ? "0" : lblCodigoRecompensa.Text,

                                                                                        lblURL.Text + "servicio_recompensa_tarjeta.php?wsdl", lblUsuario.Text, lblContrasena.Text, "RegistraRecompensaTarjeta", "tarjeta", lblNumeroTarjeta.Text,
                                                                                        out sMensajeErrorWebServices, out sMensajeWS,
                                                                                        out outputCodigoRecompensa, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    if (sMensajeErrorWebServices.Length == 0)
                    {
                        if (sMensajeWS.Length == 0)
                        {
                            lblCodigoRecompensa.Text = outputCodigoRecompensa;
                            OKMessageBox1.ShowMessage("La información se guardo exitosamente.");
                            btnImprimirPDF.Enabled = true;
                            btnGuardar.Enabled = false;

                            listaRecompensas(out mensajeError, out etiqueta);
                            if (mensajeError.Length != 0)
                            {
                                OKMessageBox1.ShowMessage(mensajeError, etiqueta);
                                return;
                            }

                            string sCuerpo = "Estimado(a) socio(a), en el documento adjunto encontrará los términos y condiciones del plan recompensa.";

                            (new clsValidacion()).envioCorreo((objGeneral)Session["servidor"], "17", sCuerpo, "", email, "CREA LTDA.", "true", rutaPlanRecompensa, out mensajeError, out etiqueta);
                            if (mensajeError.Length != 0)
                            {
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR_ENVIO_CORREO", mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            }
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeWS, "MENSAJE WS");
                        }
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR WS : GUARDAR RECOMPENSAS", sMensajeErrorWebServices, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR WS : GUARDAR RECOMPENSAS");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR RECOMPENSAS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR RECOMPENSAS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR RECOMPENSAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR RECOMPENSAS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR RECOMPENSAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR RECOMPENSAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        #region Se valida que el Usuario logeado no pueda realizar transacciones sobre su misma tarjeta
        var clsComun = new clsComun();
        Boolean validateTransactionTC = clsComun.ValidateUserTransactionTC(((objGeneral)Session["servidor"]), ((objUsario)Session["usuarios"]).SCodigoUser, txtCodigoSocio.Text);
        if (!validateTransactionTC)
        {
            OKMessageBox1.ShowMessage(clsComun.MsgValidateTransactionTC(), "Información");
            return;
        }
        #endregion

        SINOMessageBox1.ShowMessage("Esta seguro de guardar la información?");
    }

    protected void grdRecompensas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdRecompensas.Rows.Count; i++)
                    grdRecompensas.Rows[i].BackColor = System.Drawing.Color.White;

                int numRow = int.Parse(e.CommandArgument.ToString());

                lblCodigoRecompensa.Text = ((Label)grdRecompensas.Rows[numRow].FindControl("lblCodigoRecompensasGRD")).Text;
                txtValorPlan.Text = ((Label)grdRecompensas.Rows[numRow].FindControl("lblValorPlanGRD")).Text;
                txtFechaVigencia.Text = ((Label)grdRecompensas.Rows[numRow].FindControl("lblFechaVigenciaGRD")).Text;

                btnImprimirPDF.Enabled = true;
                btnGuardar.Enabled = false;
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR RECOMPENSAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR RECOMPENSAS");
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

    protected void btnImprimirPDF_Click(object sender, EventArgs e)
    {
        string sPV_Error, sError;

        try
        {
            if (lblCodigoRecompensa.Text.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código de recompensa.");
                return;
            }

            DataSet ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).buscaDatosImpRecompensas(lblCodigoRecompensa.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS IMPRESIÓN", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS IMPRESIÓN");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS IMPRESIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS IMPRESIÓN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string fic = r.pathTemp + @"temp\DocRecompensas_" + DateTime.Now.Ticks + ".pdf";

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            // Doc.SetMargins(15.2f, 10.2f, 15.2f, 10f);
            Doc.SetMargins(30f, 30f, 10f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));

            Doc.Open();

            #region IMAGEN CABECERA
            try
            {
                PdfPTable tablaCabecera = new PdfPTable(1);
                tablaCabecera.WidthPercentage = 100;
                tablaCabecera.TotalWidth = 100;
                tablaCabecera.HorizontalAlignment = 0;

                iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\ENCABEZADO_TC.png");
                imagen.BorderWidth = 0;
                imagen.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
                imagen.UseVariableBorders = true;
                imagen.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                float percentage = 0.0f;
                percentage = 100 / imagen.Width;

                PdfPCell celdaImg = new PdfPCell((imagen));
                celdaImg.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdaImg.UseVariableBorders = true;
                celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                celdaImg.PaddingTop = -10f;
                celdaImg.PaddingLeft = -30f;
                celdaImg.PaddingRight = -30f;
                celdaImg.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                celdaImg.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                tablaCabecera.AddCell(celdaImg);

                Doc.Add(tablaCabecera);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMAGEN CABECERA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMAGEN CABECERA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            #endregion

            #region TITUTLOS
            Font letravalorTit = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 12, Font.BOLD);
            Font letraDet = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 10, Font.NORMAL);
            Font letraDetalleBold = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 10, Font.BOLD);
            Font letraF = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 9, Font.NORMAL);

            PdfPTable tTitulos = new PdfPTable(1);
            tTitulos.WidthPercentage = 100;
            tTitulos.HorizontalAlignment = 0;
            float[] widthstTitulos = new float[] { .1f };
            tTitulos.SetWidths(widthstTitulos);
            tTitulos.SpacingBefore = 5f;
            tTitulos.SpacingAfter = 5f;

            PdfPCell celd = new PdfPCell(new Phrase("SOLICITUD DE PLAN DE RECOMPENSAS", letravalorTit));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            tTitulos.AddCell(celd);
            //--

            //--
            PdfPCell celF = new PdfPCell(new Phrase("FO-SE-017 V02 USO INTERNO", letraF));
            celF.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celF.HorizontalAlignment = Element.ALIGN_RIGHT;
            tTitulos.AddCell(celF);

            Doc.Add(tTitulos);
            #endregion

            PdfPTable tContenido = new PdfPTable(2);
            tContenido.WidthPercentage = 100;
            tContenido.HorizontalAlignment = 0;
            float[] widthsContenido = new float[] { .3f, .3f };
            tContenido.SetWidths(widthsContenido);

            #region FECHA
            PdfPTable tFecha = new PdfPTable(2);
            tFecha.WidthPercentage = 100;
            tFecha.HorizontalAlignment = 0;
            float[] widthstFecha = new float[] { .2f, .3f };
            tFecha.SetWidths(widthstFecha);
            tFecha.SpacingBefore = 5f;
            tFecha.SpacingAfter = 5f;

            try
            {
                PdfPCell celdFE1 = new PdfPCell(new Phrase("Fecha: ", letraDetalleBold));
                celdFE1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFE1.HorizontalAlignment = Element.ALIGN_LEFT;
                tFecha.AddCell(celdFE1);

                celdFE1 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["fecha_sistema"].ToString(), letraDet));
                celdFE1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdFE1.HorizontalAlignment = Element.ALIGN_LEFT;
                tFecha.AddCell(celdFE1);
                //---

                //---
                celdFE1 = new PdfPCell(new Phrase(" ", letraDetalleBold));
                celdFE1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFE1.HorizontalAlignment = Element.ALIGN_LEFT;
                tFecha.AddCell(celdFE1);

                celdFE1 = new PdfPCell(new Phrase(" ", letraDet));
                celdFE1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFE1.UseVariableBorders = true;
                celdFE1.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                celdFE1.HorizontalAlignment = Element.ALIGN_LEFT;
                tFecha.AddCell(celdFE1);
                //---

                //---
                celdFE1 = new PdfPCell(new Phrase("Nro. Tarjeta: ", letraDetalleBold));
                celdFE1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFE1.HorizontalAlignment = Element.ALIGN_LEFT;
                tFecha.AddCell(celdFE1);

                celdFE1 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["id_numero_tarjeta"].ToString(), letraDet));
                celdFE1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdFE1.HorizontalAlignment = Element.ALIGN_LEFT;
                tFecha.AddCell(celdFE1);
                //--

                //--
                celdFE1 = new PdfPCell(new Phrase("Tarjeta: ", letraDetalleBold));
                celdFE1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFE1.HorizontalAlignment = Element.ALIGN_LEFT;
                tFecha.AddCell(celdFE1);

                celdFE1 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["tarjeta"].ToString(), letraDet));
                celdFE1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdFE1.HorizontalAlignment = Element.ALIGN_LEFT;
                tFecha.AddCell(celdFE1);
                //--

                //--
                celdFE1 = new PdfPCell(new Phrase("Categoria: ", letraDetalleBold));
                celdFE1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFE1.HorizontalAlignment = Element.ALIGN_LEFT;
                tFecha.AddCell(celdFE1);

                celdFE1 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["categoria"].ToString(), letraDet));
                celdFE1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdFE1.HorizontalAlignment = Element.ALIGN_LEFT;
                tFecha.AddCell(celdFE1);
                //--

                //--
                celdFE1 = new PdfPCell(new Phrase(" ", letraDetalleBold));
                celdFE1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFE1.HorizontalAlignment = Element.ALIGN_LEFT;
                tFecha.AddCell(celdFE1);

                celdFE1 = new PdfPCell(new Phrase(" ", letraDet));
                celdFE1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFE1.HorizontalAlignment = Element.ALIGN_LEFT;
                celdFE1.UseVariableBorders = true;
                celdFE1.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                tFecha.AddCell(celdFE1);
                //---

                //---
                celdFE1 = new PdfPCell(new Phrase("Nro. de plan:", letraDetalleBold));
                celdFE1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFE1.HorizontalAlignment = Element.ALIGN_LEFT;
                tFecha.AddCell(celdFE1);

                celdFE1 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["codigo_recompensa"].ToString(), letraDet));
                celdFE1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdFE1.HorizontalAlignment = Element.ALIGN_LEFT;
                tFecha.AddCell(celdFE1);
                //---

                //---
                celdFE1 = new PdfPCell(new Phrase("Agencia / Ventanilla:", letraDetalleBold));
                celdFE1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFE1.HorizontalAlignment = Element.ALIGN_LEFT;
                tFecha.AddCell(celdFE1);

                celdFE1 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["nombre_sucursal"].ToString(), letraDet));
                celdFE1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdFE1.HorizontalAlignment = Element.ALIGN_LEFT;
                tFecha.AddCell(celdFE1);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : FECHA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : FECHA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            #endregion

            #region DATOS SOCIO
            PdfPTable tDet2 = new PdfPTable(2);
            tDet2.WidthPercentage = 100;
            tDet2.HorizontalAlignment = 0;
            float[] widthsttDet2 = new float[] { .2f, .3f, };
            tDet2.SetWidths(widthsttDet2);
            tDet2.SpacingBefore = 5f;
            tDet2.SpacingAfter = 5f;

            PdfPCell celdD1 = new PdfPCell(new Phrase("Cédula: ", letraDetalleBold));
            celdD1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdD1.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDet2.AddCell(celdD1);

            PdfPCell celdD2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["mcli_numero_id"].ToString(), letraDet));
            celdD2.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celdD2.HorizontalAlignment = Element.ALIGN_LEFT;
            tDet2.AddCell(celdD2);
            //---

            //---
            PdfPCell celdD3 = new PdfPCell(new Phrase("Socio: ", letraDetalleBold));
            celdD3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdD3.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDet2.AddCell(celdD3);

            PdfPCell celdD4 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["nombre_socio"].ToString(), letraDet));
            celdD4.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celdD4.HorizontalAlignment = Element.ALIGN_LEFT;
            tDet2.AddCell(celdD4);
            //---

            //---
            PdfPCell celdD5 = new PdfPCell(new Phrase("Nro. de cuenta: ", letraDetalleBold));
            celdD5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdD5.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDet2.AddCell(celdD5);

            PdfPCell celdD6 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString(), letraDet));
            celdD6.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celdD6.HorizontalAlignment = Element.ALIGN_LEFT;
            tDet2.AddCell(celdD6);
            //---

            //---
            PdfPCell celdD7 = new PdfPCell(new Phrase(" ", letraDetalleBold));
            celdD7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdD7.HorizontalAlignment = Element.ALIGN_LEFT;
            tDet2.AddCell(celdD7);

            PdfPCell celdD8 = new PdfPCell(new Phrase(" ", letraDet));
            celdD8.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celdD8.UseVariableBorders = true;
            celdD8.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
            celdD8.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
            celdD8.HorizontalAlignment = Element.ALIGN_LEFT;
            tDet2.AddCell(celdD8);
            //---

            //---
            PdfPCell celdD9 = new PdfPCell(new Phrase("Valor de plan:", letraDetalleBold));
            celdD9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdD9.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDet2.AddCell(celdD9);

            PdfPCell celdD10 = new PdfPCell(new Phrase("$" + Convert.ToDecimal(ds.Tables[0].Rows[0]["valor_plan"].ToString()).ToString("####0.00"), letraDet));
            celdD10.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celdD10.HorizontalAlignment = Element.ALIGN_LEFT;
            tDet2.AddCell(celdD10);
            //---

            //---
            PdfPCell celdD11 = new PdfPCell(new Phrase("Forma de cobro:", letraDetalleBold));
            celdD11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdD11.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDet2.AddCell(celdD11);

            PdfPCell celdD12 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["forma_cobro"].ToString(), letraDet));
            celdD12.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celdD12.HorizontalAlignment = Element.ALIGN_LEFT;
            tDet2.AddCell(celdD12);
            //---

            //---
            celdD12 = new PdfPCell(new Phrase(" ", letraDetalleBold));
            celdD12.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdD12.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDet2.AddCell(celdD12);

            celdD12 = new PdfPCell(new Phrase(" ", letraDet));
            celdD12.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdD12.HorizontalAlignment = Element.ALIGN_LEFT;
            celdD12.UseVariableBorders = true;
            celdD12.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
            tDet2.AddCell(celdD12);
            #endregion

            PdfPCell celdCO1 = new PdfPCell(tFecha);
            celdCO1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdCO1.HorizontalAlignment = Element.ALIGN_LEFT;
            celdCO1.Padding = 5;
            tContenido.AddCell(celdCO1);

            PdfPCell celdCO2 = new PdfPCell(tDet2);
            celdCO2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdCO2.HorizontalAlignment = Element.ALIGN_LEFT;
            celdCO2.Padding = 5;
            tContenido.AddCell(celdCO2);

            Doc.Add(tContenido);

            #region CONTENIDO 3
            PdfPTable tDet3 = new PdfPTable(1);
            tDet3.WidthPercentage = 100;
            tDet3.HorizontalAlignment = 0;
            float[] widthsttDet3 = new float[] { .3f, };
            tDet3.SetWidths(widthsttDet3);
            tDet3.SpacingBefore = 5f;
            tDet3.SpacingAfter = 5f;

            PdfPCell celdDet1 = new PdfPCell(new Phrase("Con la firma de esta solicitud yo, " + ds.Tables[0].Rows[0]["nombre_socio"].ToString() + " autorizo afiliarme al plan de recompensa.", letraDet));
            celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdDet1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tDet3.AddCell(celdDet1);

            Doc.Add(tDet3);
            #endregion

            #region FIRMA
            PdfPTable tfirma = new PdfPTable(2);
            tfirma.WidthPercentage = 100;
            tfirma.HorizontalAlignment = 0;
            float[] widthstfirma = new float[] { .3f, .3f, };
            tfirma.SetWidths(widthstfirma);
            tfirma.SpacingBefore = 5f;
            tfirma.SpacingAfter = 5f;

            PdfPCell celdf1 = new PdfPCell(new Phrase("Por la Cooperativa", letraDetalleBold));
            celdf1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdf1.HorizontalAlignment = Element.ALIGN_CENTER;
            tfirma.AddCell(celdf1);

            PdfPCell celdf2 = new PdfPCell(new Phrase("Tarjeta habiente", letraDetalleBold));
            celdf2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdf2.HorizontalAlignment = Element.ALIGN_CENTER;
            tfirma.AddCell(celdf2);
            //---

            //---
            PdfPCell celdf3 = new PdfPCell(new Phrase("\n\n\n_______________________________", letraDetalleBold));
            celdf3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdf3.HorizontalAlignment = Element.ALIGN_CENTER;
            tfirma.AddCell(celdf3);

            PdfPCell celdf4 = new PdfPCell(new Phrase("\n\n\n_______________________________", letraDetalleBold));
            celdf4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdf4.HorizontalAlignment = Element.ALIGN_CENTER;
            tfirma.AddCell(celdf4);
            //---

            //---
            PdfPCell celdf5 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["nombre_usuario"].ToString(), letraDet));
            celdf5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdf5.HorizontalAlignment = Element.ALIGN_CENTER;
            tfirma.AddCell(celdf5);

            PdfPCell celdf6 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["nombre_socio"].ToString(), letraDet));
            celdf6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdf6.HorizontalAlignment = Element.ALIGN_CENTER;
            tfirma.AddCell(celdf6);

            Doc.Add(tfirma);
            #endregion

            #region IMAGEN PIE PAGINA
            try
            {
                PdfPTable tablaPiePagina = new PdfPTable(1);
                tablaPiePagina.WidthPercentage = 100;
                tablaPiePagina.TotalWidth = 100;
                tablaPiePagina.HorizontalAlignment = 0;

                iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\PIE_DE_PAGINA.png");
                imagen.BorderWidth = 0;
                imagen.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
                imagen.UseVariableBorders = true;
                imagen.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                float percentage = 0.0f;
                percentage = 100 / imagen.Width;

                PdfPCell celdaImg = new PdfPCell((imagen));
                celdaImg.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdaImg.UseVariableBorders = true;
                celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                celdaImg.PaddingTop = -10f;
                celdaImg.PaddingLeft = -30f;
                celdaImg.PaddingRight = -30f;
                celdaImg.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                celdaImg.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                tablaPiePagina.AddCell(celdaImg);

                Doc.Add(tablaPiePagina);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMAGEN PIE PAGINA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMAGEN PIE PAGINA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            #endregion

            Doc.Close();
            string path = fic;
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                Response.TransmitFile(path);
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR PDF", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR PDF");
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