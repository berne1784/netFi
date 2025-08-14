using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosCommons;
using CapaDeDatosTarjetasCredito;
using CapaDeValidacion;
using DocumentFormat.OpenXml.Office.Word;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Neodynamic.SDK.Web;
using Oracle.DataAccess.Client;
using Org.BouncyCastle.Ocsp;

public partial class TarjetasCredito_TCAvancesTarjetas : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "TAR_CRED_AVANCES";
    r2d2 r = new r2d2();

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    protected void Page_Load(object sender, EventArgs e)
    {
        preparaImpresionNeo();

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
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

            string sMensajeError, sEtiqueta;

            TabContainer1.ActiveTabIndex = 0;

            btnImpDocumentpPdf.Enabled = false;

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

            ListaAvances(out sMensajeError, out sEtiqueta);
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

            //ddlPeriodo_SelectedIndexChanged(null, null);

            divPeriodo.Visible = false;
        }

    }

    void omb_OkButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Default2.aspx");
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

    private void ListaAvances(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sError, sPVError;

        try
        {
            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).ListaTransaAvances(((objUsario)Session["usuarios"]).SCodigoUser, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdAutorizaciones.DataSource = ds.Tables[0];
                    grdAutorizaciones.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA AUTORIZACIONES";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA AUTORIZACIONES";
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

            sEtiqueta = "Exception : LISTA AUTORIZACIONES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void GuardarAvance(string sAccion, string sNumeroTarjeta, string sValor, string sNumeroAutorizacion,
                               string sEstado, string sObservacionesModifica, string sNumAutoModifica, string sFormaPago, string sPlazo,
                               string sURL, string sUsuario, string sContraseña, string sSoapAccion, string sTipoElemento, string sDatosPago,
                               DataSet ds,
                               out string sOUTNumeroAutorizacion, out string sID,
                               out string sMensajeError, out string sEtiqueta)
    {
        string sPVError = "", sError = "", sMensajeErrorWebServices;

        sEtiqueta = "";
        sMensajeError = "";

        sOUTNumeroAutorizacion = "";
        sID = "";
        log.Info("SELECT PERIODO: " + ddlPeriodo.SelectedValue + "\n");

        string tasaNominal = !string.IsNullOrEmpty(ddlPeriodo.SelectedValue) && ddlPeriodo.SelectedValue != "1"
                     ? lblTasaNominal.Text
                     : "0";

        try
        {
            if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).GuardaTransaAvances(sAccion, sNumeroTarjeta,
                                                                                        sValor, sNumeroAutorizacion, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                        ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                        sEstado, sObservacionesModifica, sNumAutoModifica, sFormaPago, sPlazo, ds, "AT", tasaNominal,
                                                                                        txtComision.Text,

                                                                                        //--DATOS WEB SERVICES
                                                                                        sURL, sUsuario, sContraseña, sSoapAccion, sTipoElemento, sDatosPago,
                                                                                        out sOUTNumeroAutorizacion, out sMensajeErrorWebServices, out sID,
                                                                                        out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    if (sMensajeErrorWebServices.Length != 0)
                    {
                        sEtiqueta = "ERROR_WS";
                        sMensajeError = sMensajeErrorWebServices;
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : PROCESAR INFORMACIÓN";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : PROCESAR INFORMACIÓN";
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

            sEtiqueta = "Exception : PROCESAR INFORMACIÓN";
            sMensajeError = "Ha ocurrido un error al momento de guardar la consulta." + "<br>" +
                            "Mensaje de Error: " + ex.Message + sPVError + sError + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void ActualizarAvances(string sAccion, string sID, string sNumeroAutorizacion, string sNumAutoAnula, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;
        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).ActualizarAvances(sAccion, sID, sNumeroAutorizacion, sNumAutoAnula, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : ACTUALIZAR INFORMACIÓN";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : ACTUALIZAR INFORMACIÓN";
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

            sEtiqueta = "Exception : ACTUALIZAR INFORMACIÓN";
            sMensajeError = "Ha ocurrido un error al momento de actualizar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void btnConsultas_Click(object sender, EventArgs e)
    {
        string Respuestas, sMensajeError, sEtiqueta;

        string sPVError, sError;

        string tipoBusqueda = "CODIGO";
        string cedula = "";
        try
        {
            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).BuscarSocioPagos(tipoBusqueda, "", txtCodigoSocio.Text, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        cedula = ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
                        lblIdentificacion.Text = ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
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
            (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_avance_tarjeta.php?wsdl", lblUsuario.Text, lblContrasena.Text, "ConsultaTarjetasActivas", "cedula", cedula, out Respuestas, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                int iposY = 0;
                int iposX = 0;

                iposX = Respuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = Respuestas.IndexOf("</return>");

                Respuestas = Respuestas.Substring(iposX, iposY - iposX);

                char[] delimiterChars = { '/' };
                string[] words = Respuestas.Split(delimiterChars);

                char[] sChars = { '|' };
                string[] sCharsVerificar = words[0].Split(sChars);

                if (sCharsVerificar.Length != 1)
                {
                    DataTable dataSDTDATOS = new DataTable();

                    dataSDTDATOS.Columns.Add(new DataColumn("ID_TARJETA"));
                    dataSDTDATOS.Columns.Add(new DataColumn("NUM_TARJETA_REAL_ENMASCARADA"));
                    dataSDTDATOS.Columns.Add(new DataColumn("ESTADO_PLASTICO"));
                    dataSDTDATOS.Columns.Add(new DataColumn("CUEN_NUMERO_CUENTA"));

                    for (int i = 0; i < words.Length; i++)
                    {

                        string[] wordsChars = words[i].Split(sChars);

                        DataRow dw = dataSDTDATOS.NewRow();
                        lblAUXNumTarjeta.Text = wordsChars[0];
                        DataSet ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarDatosSql("select cuen_numero_cuenta from tc_tarjetas_activas where id_numero_tarjeta = " + wordsChars[0], out sError));
                        if (ds.Tables[0].Rows.Count != 0)
                        {
                            dw["ID_TARJETA"] = wordsChars[0];
                            dw["NUM_TARJETA_REAL_ENMASCARADA"] = wordsChars[1];
                            dw["ESTADO_PLASTICO"] = wordsChars[2];
                            dw["CUEN_NUMERO_CUENTA"] = ds.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString();

                            dataSDTDATOS.Rows.Add(dw);
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage("La tarjeta " + lblAUXNumTarjeta.Text + " no se encuentra registra.");
                        }
                    }


                    grdListaTarjetas.DataSource = dataSDTDATOS;
                    grdListaTarjetas.DataBind();

                    btnBuscar_Click(null, null);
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTAR TARJETAS", "" + ex + " NT: " + lblAUXNumTarjeta.Text, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
            (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_avance_tarjeta.php?wsdl", lblUsuario.Text, lblContrasena.Text, "ConsultaSaldoDisponible", "tarjeta", sIDTarjeta,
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

                log.Error("*********"+ Respuestas.ToString());

                if (words.Length != 1)
                {
                    lblIDTarjeta.Text = words[0];
                    lblValorDispoAvance.Text = words[1];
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

            //---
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

                if (words.Length != 1)
                {
                    lblCupoAsignado.Text = words[7];
                    lblMontoMinimo.Text = words[3];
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

            sEtiqueta = "EXCEPTION";
            sMensajeError = "Ha ocurrido un error al momento de realizar la consulta." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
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
                    if (sEtiqueta == "EXCEPTION")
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
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    }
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

    protected void btnRegistrarAvance_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta, sDatosPago, sOUTNumeroAutorizacion, sID, sPeriodo, sFormaPago;

        try
        {
            if (txtValorAvance.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el valor del avance.");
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

            /*if (Convert.ToDecimal(txtValorAvance.Text) < 50)
            {
                sPeriodo = "1";
                sFormaPago = "CORRIENTE";
            }
            else
            {
                sPeriodo = ddlPeriodo.SelectedValue;
                sFormaPago = "DIFERIDO";
            }*/

            if (ddlPeriodo.SelectedValue == "1")
            {
                sPeriodo = "1";
                sFormaPago = "CORRIENTE";
            }
            else
            {
                sPeriodo = ddlPeriodo.SelectedValue;
                sFormaPago = "DIFERIDO";
            }

            if (Convert.ToDecimal(txtValorAvance.Text) < 50)
            {
                if (sPeriodo != "1")
                {
                    OKMessageBox1.ShowMessage("Para realizar el diferido el valor tiene que ser mayor a 50 dolares. Verifique la información.");
                    return;
                }
            }

            if (lblIDTarjeta.Text.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar la tarjeta.");
                return;
            }

            #region //--No puede realizar Avances si tiene MONTO MINIMO pendiente de pago y si FACTUAL >= FPAGO
            //--Agregado por Adrian Carchipulla: 15/11/2024
            string sErrorValida = "", sEtiquetaValida = "";

            this.ValidaMontoMinimoAvance(txtCodigoSocio.Text, out sErrorValida, out sEtiquetaValida);
            if (!String.IsNullOrEmpty(sErrorValida) && !String.IsNullOrEmpty(sEtiquetaValida))
            {
                OKMessageBox1.ShowMessage(sErrorValida, sEtiquetaValida);
                return;
            }
            #endregion

            sDatosPago = lblIDTarjeta.Text + "|" + txtValorAvance.Text + "|" + sPeriodo + "|usrven|WEBSERVICE";

            #region TABLA DE AMORTIZACION
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();

            dt.Columns.Add(new DataColumn("NUM_CUOTA"));
            dt.Columns.Add(new DataColumn("VALOR_CUOTA"));
            dt.Columns.Add(new DataColumn("INTERES"));
            dt.Columns.Add(new DataColumn("CAPITAL"));
            dt.Columns.Add(new DataColumn("SALDO"));
            dt.Columns.Add(new DataColumn("TOTAL"));
            dt.Columns.Add(new DataColumn("TOTAL_INTERES"));
            dt.Columns.Add(new DataColumn("VALOR_SOLCA"));
            dt.Columns.Add(new DataColumn("FPAGO"));

            if (sFormaPago == "DIFERIDO")
            {
                //--Valido que la tabla de Amortizacion sea generado por el ultimo valor
                if (lblValorAvanceOld.Text.Length > 0)
                {
                    if (Convert.ToDecimal(lblValorAvanceOld.Text) != Convert.ToDecimal(txtValorAvance.Text))
                    {
                        OKMessageBox1.ShowMessage("Tiene que generar la tabla de amortizacion para el nuevo valor del Avance.");
                        return;
                    }
                }

                if (ddlPeriodo.SelectedValue != "1")
                {
                    if (lblNumeroCuotasAux.Text.Length > 0)
                    {
                        if (int.Parse(lblNumeroCuotasAux.Text) != int.Parse(ddlPeriodo.SelectedValue))
                        {
                            OKMessageBox1.ShowMessage("Tiene que generar la tabla de amortizacion para el nuevo periodo.");
                            return;
                        }
                    }
                }

                if (grdTablaAmortizacion.Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que generar la tabla de amortizacion.");
                    return;
                }

                for (int i = 0; i < grdTablaAmortizacion.Rows.Count; i++)
                {
                    DataRow dw = dt.NewRow();

                    dw["NUM_CUOTA"] = ((Label)grdTablaAmortizacion.Rows[i].FindControl("lblNumeroCuotaGRDTABAMOR")).Text;
                    dw["VALOR_CUOTA"] = Convert.ToDecimal(((Label)grdTablaAmortizacion.Rows[i].FindControl("lblValorCuotaGRDTABAMOR")).Text).ToString("#####0.00");
                    dw["INTERES"] = Convert.ToDecimal(((Label)grdTablaAmortizacion.Rows[i].FindControl("lblInteresGRDTABAMOR")).Text).ToString("#####0.00");
                    dw["CAPITAL"] = Convert.ToDecimal(((Label)grdTablaAmortizacion.Rows[i].FindControl("lblCapitalGRDTABAMOR")).Text).ToString("#####0.00");
                    dw["SALDO"] = Convert.ToDecimal(((Label)grdTablaAmortizacion.Rows[i].FindControl("lblSaldoGRDTABAMOR")).Text).ToString("#####0.00");
                    dw["TOTAL"] = Convert.ToDecimal(lblValorTotal.Text).ToString("#####0.00");
                    dw["TOTAL_INTERES"] = Convert.ToDecimal(lblTotalInteres.Text).ToString("#####0.00");
                    dw["VALOR_SOLCA"] = Convert.ToDecimal(lblValorSolca.Text).ToString("#####0.00");
                    dw["FPAGO"] = ((Label)grdTablaAmortizacion.Rows[i].FindControl("lblFPagoGRDTABAMOR")).Text;

                    dt.Rows.Add(dw);
                }

            }
            ds.Tables.Add(dt);

            #endregion

            GuardarAvance("GRABAR", lblIDTarjeta.Text, txtValorAvance.Text, "-1", "P", "", "", sFormaPago, sPeriodo, lblURL.Text + "servicio_avance_tarjeta.php?wsdl",
                          lblUsuario.Text, lblContrasena.Text, "GeneraAutorizacion", "datos", sDatosPago, ds, out sOUTNumeroAutorizacion, out sID,
                          out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblNumeroAutorizacion.Text = sOUTNumeroAutorizacion;

                //btnImpDocumentpPdf.Enabled = true;

                OKMessageBox1.ShowMessage("El avance se registro exitosamente.");
                ActualizarAvances("GRABAR", sID, sOUTNumeroAutorizacion, "-1", out sMensajeError, out sEtiqueta);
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

                _ConsultarSaldosTarjetas(lblIDTarjeta.Text, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                {
                    if (sEtiqueta == "EXCEPTION")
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
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    }
                }

                ListaAvances(out sMensajeError, out sEtiqueta);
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
            else
            {

                if (sEtiqueta == "ERROR_WS")
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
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


            /*
            (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_avance_tarjeta.php?wsdl", lblUsuario.Text, lblContrasena.Text, "GeneraAutorizacion", "datos", sDatosPago,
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

                if (words.Length != 1)
                {
                    GuardarAvance("GRABAR", words[0], words[1], words[3],"P", "", "", out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                        return;
                    }

                    _ConsultarSaldosTarjetas(lblIDTarjeta.Text, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                        return;
                    }

                    ListaAvances(out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                        return;
                    }

                    OKMessageBox1.ShowMessage("Número Tarjeta: " + words[0] + "<br>" +
                                              "Valor avance autorizado: " + words[1] + "<br>" +
                                              "Estado avance: " + words[2] + "<br>" +
                                              "Nro. Autorización: " + words[3], words[2] == "AUTORIZADO" ? "AVANCE AUTORIZADO." : "ERROR EN EL AVANCE");
                }
                else
                {
                    OKMessageBox1.ShowMessage(Respuestas);
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            }*/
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

    protected void btnNuevoAvance_Click(object sender, EventArgs e)
    {
        Response.Redirect("TCAvancesTarjetas.aspx");
    }


    #region REGISTRO Y REVERSO DE AUTORIZACIONES
    protected void grdAutorizaciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "registrar")
        {
            try
            {
                for (int i = 0; i < grdAutorizaciones.Rows.Count; i++)
                    grdAutorizaciones.Rows[i].BackColor = System.Drawing.Color.White;


                int sNUMROW = int.Parse(e.CommandArgument.ToString());


                lblNumeroTarjetaAuto.Text = "";
                lblNumeroAutorizacionAuto.Text = "";

                grdAutorizaciones.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                lblNumeroTarjetaAuto.Text = ((Label)grdAutorizaciones.Rows[sNUMROW].FindControl("lblNumeroTarjetaGRDAUTO")).Text;
                lblNumeroAutorizacionAuto.Text = ((Label)grdAutorizaciones.Rows[sNUMROW].FindControl("lblNuemroAutorizacionGRDAUTO")).Text;
                lblObservacionesAuto.Text = ((TextBox)grdAutorizaciones.Rows[sNUMROW].FindControl("txtObservacionesGRDAUTO")).Text;
                lblID.Text = ((Label)grdAutorizaciones.Rows[sNUMROW].FindControl("lblIDGRDAUTO")).Text;
                lblValorAvance.Text = ((Label)grdAutorizaciones.Rows[sNUMROW].FindControl("lblValorGRDAUTO")).Text;

                if (lblObservacionesAuto.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones");
                    return;
                }

                SINOMessageBox1.ShowMessage("¿Esta seguro de registrar el avance?");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REGISTRAR AUTORIZACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REGISTRAR AUTORIZACIÓN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "reversar")
        {
            try
            {
                for (int i = 0; i < grdAutorizaciones.Rows.Count; i++)
                    grdAutorizaciones.Rows[i].BackColor = System.Drawing.Color.White;


                int sNUMROW = int.Parse(e.CommandArgument.ToString());


                lblNumeroTarjetaAuto.Text = "";
                lblNumeroAutorizacionAuto.Text = "";

                grdAutorizaciones.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                lblNumeroTarjetaAuto.Text = ((Label)grdAutorizaciones.Rows[sNUMROW].FindControl("lblNumeroTarjetaGRDAUTO")).Text;
                lblNumeroAutorizacionAuto.Text = ((Label)grdAutorizaciones.Rows[sNUMROW].FindControl("lblNuemroAutorizacionGRDAUTO")).Text;
                lblObservacionesAuto.Text = ((TextBox)grdAutorizaciones.Rows[sNUMROW].FindControl("txtObservacionesGRDAUTO")).Text;
                lblID.Text = ((Label)grdAutorizaciones.Rows[sNUMROW].FindControl("lblIDGRDAUTO")).Text;

                if (lblObservacionesAuto.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones");
                    return;
                }

                SINOMessageBox2.ShowMessage("¿Esta seguro de realizar le reverso?");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REVERSAR AUTORIZACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REVERSAR AUTORIZACIÓN");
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

    private void RealizarReverso(out string sMensajeError, out string sEtiqueta)
    {
        string sDatos = "", sOUTNumeroAutorizacion = "", sID;
        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            sDatos = lblNumeroTarjetaAuto.Text + "|" + lblNumeroAutorizacionAuto.Text;

            GuardarAvance("REVERSO", "", "0", lblNumeroAutorizacionAuto.Text, "R", lblObservacionesAuto.Text, "-1", "", "-1", lblURL.Text + "servicio_avance_tarjeta.php?wsdl",
                lblUsuario.Text, lblContrasena.Text, "ReversaAutorizacion", "datos", sDatos, null, out sOUTNumeroAutorizacion, out sID, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ActualizarAvances("REVERSO", lblID.Text, lblNumeroAutorizacionAuto.Text, sOUTNumeroAutorizacion, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                {
                    //OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
            }
            else
            {
                return;
            }


            /*(new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_avance_tarjeta.php?wsdl", lblUsuario.Text, lblContrasena.Text, "ReversaAutorizacion", "datos", sDatos,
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

                if (words.Length != 1)
                {
                    GuardarAvance("REVERSO", "", "0", lblNumeroAutorizacionAuto.Text, "R", lblObservacionesAuto.Text, words[1], out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                        return;
                }
                else
                {
                    sMensajeError = Respuestas;
                }
            }
            else
            {
                return;
            }*/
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
            sEtiqueta = "Exception : REGISTRAR REVERSO";
            sMensajeError = "Ha ocurrido un error al momento de registrar pago." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;

        RegistrarAvance(out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            ListaAvances(out sMensajeError, out sEtiqueta);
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
            envioCorreoElectrico();
            btnImpDocumentpPdf.Enabled = true;
            OKMessageBox1.ShowMessage("Autorización procesada exitosamente", "REGISTRAR AVANCE");
        }
        else
        {
            if (sEtiqueta == "ERROR_WS")
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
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

    private void envioCorreoElectrico()
    {
        string rutaArchivo, sError, sMensajeError, sEtiqueta;

        try
        {
            #region ENVIO CORREO ELECTRONICO
            tablaAmortizacion(lblIdentificacion.Text, lblNumeroAutorizacionAuto.Text, out rutaArchivo, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                DataSet dsDat = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarDatosSql("select * from socios where codigo_socio = " + txtCodigoSocio.Text, out sError));
                if (sError.Length == 0)
                {
                    string sCuerpo = "Estimado(a) socio(a) su avance de  $" + Convert.ToDecimal(lblValorAvance.Text).ToString("###,##0.00") + " se realizo correctamente, a continuación se adjunta el archivo con la tabla de amortización. ";

                    (new clsValidacion()).envioCorreo((objGeneral)Session["servidor"], "8", sCuerpo, "", dsDat.Tables[0].Rows[0]["email"].ToString(), "CREA LTDA.", "true", rutaArchivo, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR_ENVIO_CORREO", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CORREO ELECTRONICO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            }
            #endregion
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: ENVIO_CORREO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
        }
    }
    private void RegistrarAvance(out string sMensajeError, out string sEtiqueta)
    {
        string sDatos = "", sOUTNumeroAutorizacion, sID;
        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            sDatos = lblNumeroTarjetaAuto.Text + "|" + lblNumeroAutorizacionAuto.Text;


            GuardarAvance("REGISTRAR", "", "0", lblNumeroAutorizacionAuto.Text, "T", lblObservacionesAuto.Text, "-1", "", "-1",
                          lblURL.Text + "servicio_avance_tarjeta.php?wsdl", lblUsuario.Text, lblContrasena.Text, "RegistraAvance", "datos", sDatos, null,
                          out sOUTNumeroAutorizacion, out sID, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ActualizarAvances("REGISTRAR", lblID.Text, lblNumeroAutorizacionAuto.Text, sOUTNumeroAutorizacion, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                {
                    //OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
            }
            else
            {
                return;
            }


            /*(new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_avance_tarjeta.php?wsdl", lblUsuario.Text, lblContrasena.Text, "RegistraAvance", "datos", sDatos,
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

                if (words.Length != 1)
                {
                    GuardarAvance("REGISTRAR", "", "0", lblNumeroAutorizacionAuto.Text, "T", lblObservacionesAuto.Text, words[1], out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                        return;
                }
                else
                {
                    sMensajeError = Respuestas;
                }
            }
            else
            {
                return;
            }*/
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

            sEtiqueta = "Exception : REGISTRAR PAGO";
            sMensajeError = "Ha ocurrido un error al momento de registrar pago." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;

        RealizarReverso(out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            ListaAvances(out sMensajeError, out sEtiqueta);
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
            OKMessageBox1.ShowMessage("Autorización reversada exitosamente", "REGISTRAR REVERSO");
        }
        else
        {
            if (sEtiqueta == "ERROR_WS")
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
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
    #endregion

    protected void btnDiferidoValor_Click(object sender, EventArgs e)
    {
        lnkGenerarTabla.Visible = true;
        ddlPeriodo.Visible = true;

        if (txtValorAvance.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que ingresar el valor del avance.");
            return;
        }

        obtenerPlazosPorMonto();

        if (Convert.ToDecimal(txtValorAvance.Text) < 50)
        {
            grdTablaAmortizacion.DataSource = null;
            grdTablaAmortizacion.DataBind();

            lnkGenerarTabla.Visible = false;
            ddlPeriodo.Visible = false;
            ddlPeriodo.SelectedValue = "1";
        }

        ddlPeriodo_SelectedIndexChanged(null, null);
    }

    protected void btnBuscarSocio_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "~/ListadoSocioPopupIngre.aspx?tipo=1");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void btnImpDocumentpPdf_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        DataTable dt = new DataTable();

        dt.Columns.Add(new DataColumn("NUMERO_AUTORIZACION"));
        dt.Columns.Add(new DataColumn("ID_TARJETA"));

        DataRow dw = dt.NewRow();

        dw["NUMERO_AUTORIZACION"] = lblNumeroAutorizacionAuto.Text; //lblNumeroAutorizacion.Text;
        dw["ID_TARJETA"] = lblIDTarjeta.Text;

        dt.Rows.Add(dw);

        ImpresionPDF(dt, out sMensajeError, out sEtiqueta);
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

        #region Documento Avance Efectivo/
        /*
        try
        {
            string sPVError, sError;

            string fic = r.pathTemp + @"temp\AvanceDiferidoDoc_" + DateTime.Now.Ticks + ".pdf";

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            if (lblNumeroAutorizacion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que generar la autorizacion para imprimir el comprobante");
                return;
            }

            DataSet ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).listaAvancesTarjetas("NA", "-1",
                                                                                                   ((objUsario)Session["usuarios"]).SCodigoUser, lblNumeroAutorizacion.Text,
                                                                                                   "01/01/1900", "01/01/1900", out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: BUSCA AVANCE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: BUSCA AVANCE");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: BUSCA AVANCE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: BUSCA AVANCE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            iTextSharp.text.Document Doc = new iTextSharp.text.Document();

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            // writer.PageEvent = new PDFFooter();
            Doc.SetMargins(02, 02, 10, 10);
            Doc.Open();


            PdfContentByte cb = writer.DirectContent;

            //if (Convert.ToDecimal(ddlPeriodo.SelectedValue) >= 3)
            if (ds.Tables[0].Rows[0]["forma_pago"].ToString() == "DIFERIDO")
            {
                Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
                Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
                Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.NORMAL);
                Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
                Font letraTitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.NORMAL);
                Font letracabs = FontFactory.GetFont(FontFactory.COURIER, 8, Font.ITALIC, BaseColor.WHITE);

                PdfPTable tTitIni = new PdfPTable(1);
                tTitIni.WidthPercentage = 100;
                tTitIni.TotalWidth = page.Width - 90;
                tTitIni.HorizontalAlignment = 0;
                float[] widthstTitIni = new float[] { .5f };
                tTitIni.SetWidths(widthstTitIni);

                PdfPTable tTitCuadro1 = new PdfPTable(2);
                tTitCuadro1.WidthPercentage = 100;
                //tTitCuadro.TotalWidth = page.Width - 80;
                tTitCuadro1.HorizontalAlignment = 0;
                float[] widthstTitCuadro1 = new float[] { .2f, .5f };
                tTitCuadro1.SetWidths(widthstTitCuadro1);


                iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\AvanDifBloc_cab.jpg");
                imagen.BorderWidth = 0;
                imagen.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
                imagen.UseVariableBorders = true;
                imagen.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                float percentage = 0.0f;
                percentage = 100 / imagen.Width;
                imagen.ScalePercent(percentage * 100);
                imagen.ScaleAbsolute(130, 40);

                PdfPCell celd = new PdfPCell(new Phrase("AVANCE DE EFECTIVO DIFERIDO", letravalorTot));
                celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd.HorizontalAlignment = Element.ALIGN_CENTER;
                tTitIni.AddCell(celd);

                PdfPCell celdaImg = new PdfPCell((imagen));
                celdaImg.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdaImg.UseVariableBorders = true;
                celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                celdaImg.PaddingTop = 0f;
                celdaImg.PaddingBottom = 0f;
                celdaImg.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                celdaImg.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                tTitCuadro1.AddCell(celdaImg);

                PdfPCell celdaImg1 = new PdfPCell((tTitIni));
                celdaImg1.HorizontalAlignment = Element.ALIGN_CENTER;
                celdaImg1.UseVariableBorders = true;
                celdaImg1.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                celdaImg1.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                celdaImg1.PaddingTop = 0f;
                celdaImg1.PaddingBottom = 0f;
                celdaImg1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                celdaImg1.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                tTitCuadro1.AddCell(celdaImg1);

                Doc.Add(tTitCuadro1);

                PdfPTable tInfoBasica = new PdfPTable(4);
                tInfoBasica.WidthPercentage = 90;
                tInfoBasica.TotalWidth = page.Width - 90;
                tInfoBasica.HorizontalAlignment = 1;
                float[] widthsInfoBasica = new float[] { .3f, .4f, .3f, .4f };
                tInfoBasica.SetWidths(widthsInfoBasica);


                PdfPCell celd1 = new PdfPCell(new Phrase("Fecha: ", letraTabla));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_RIGHT;

                tInfoBasica.AddCell(celd1);

                PdfPCell celd2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["fecha_registro"].ToString(), letravalor));
                celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                celd2.UseVariableBorders = true;
                celd2.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                celd2.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd2);

                PdfPCell celd1a = new PdfPCell(new Phrase(" ", letraTabla));
                celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1a.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd1a);

                PdfPCell celd2a = new PdfPCell(new Phrase(" ", letravalor));
                celd2a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2a.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd2a);

                PdfPCell celdVACIA = new PdfPCell(new Phrase("  \n", letravalor));
                celdVACIA.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdVACIA.HorizontalAlignment = Element.ALIGN_LEFT;
                celdVACIA.Colspan = 4;
                tInfoBasica.AddCell(celdVACIA);

                PdfPCell celd3 = new PdfPCell(new Phrase("Número de Tarjeta: ", letraTabla));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd3);

                PdfPCell celd4 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["id_numero_tarjeta"].ToString(), letravalor));
                celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                celd4.UseVariableBorders = true;
                celd4.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd4);

                PdfPCell celd5 = new PdfPCell(new Phrase("Nro. de avance de TC: ", letraTabla));
                celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd5);

                PdfPCell celd6 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["numero_autorizacion"].ToString(), letravalor));
                celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd6);

                PdfPCell celd7 = new PdfPCell(new Phrase("Tipo de tarjeta: ", letraTabla));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["tipo_tarjeta"].ToString(), letravalor));
                celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                celd8.UseVariableBorders = true;
                celd8.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd8);

                PdfPCell celd9 = new PdfPCell(new Phrase("Nro. de solicitud: ", letraTabla));
                celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd9);

                PdfPCell celd10 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["numero_autorizacion"].ToString(), letravalor));
                celd10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd10);

                PdfPCell celd11 = new PdfPCell(new Phrase("Modelo: ", letraTabla));
                celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd11);

                PdfPCell celd12 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["modelo"].ToString(), letravalor));
                celd12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                celd12.UseVariableBorders = true;
                celd12.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                celd12.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd12);

                PdfPCell celd13 = new PdfPCell(new Phrase("Agencia: ", letraTabla));
                celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd13.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd13);

                PdfPCell celd14 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["descripcion_sucursal"].ToString(), letravalor));
                celd14.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                celd14.UseVariableBorders = true;
                celd14.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                celd14.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd14);

                PdfPCell celdVACIA0 = new PdfPCell(new Phrase("  \n", letravalor));
                celdVACIA0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdVACIA0.HorizontalAlignment = Element.ALIGN_LEFT;
                celdVACIA0.Colspan = 4;
                tInfoBasica.AddCell(celdVACIA0);

                PdfPCell celd15 = new PdfPCell(new Phrase("Identificación: ", letraTabla));
                celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd15.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd15);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    PdfPCell celd16 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["mcli_numero_id"].ToString(), letravalor));
                    celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd16.UseVariableBorders = true;
                    celd16.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd16);
                }
                else
                {
                    PdfPCell celd16 = new PdfPCell(new Phrase(" ", letravalor));
                    celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd16.UseVariableBorders = true;
                    celd16.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd16);
                }

                PdfPCell celd17 = new PdfPCell(new Phrase(" ", letraTabla));
                celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd17.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd17);

                PdfPCell celd18 = new PdfPCell(new Phrase("  ", letravalor));
                celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd18.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd18);

                PdfPCell celd19 = new PdfPCell(new Phrase("Socio: ", letraTabla));
                celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd19.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd19);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    PdfPCell celd20 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["nombre_socio"].ToString(), letravalor));
                    celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd20.UseVariableBorders = true;
                    celd20.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    celd20.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd20);
                }
                else
                {
                    PdfPCell celd20 = new PdfPCell(new Phrase(" ", letravalor));
                    celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd20.UseVariableBorders = true;
                    celd20.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    celd20.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd20);

                }

                PdfPCell celd21 = new PdfPCell(new Phrase(" ", letraTabla));
                celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd21.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd21);

                PdfPCell celd22 = new PdfPCell(new Phrase("  ", letravalor));
                celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd22.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd22);

                PdfPCell celdVACIA1 = new PdfPCell(new Phrase("  \n", letravalor));
                celdVACIA1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdVACIA1.HorizontalAlignment = Element.ALIGN_LEFT;
                celdVACIA1.Colspan = 4;
                tInfoBasica.AddCell(celdVACIA1);

                PdfPCell celd27 = new PdfPCell(new Phrase("Número de meses a diferir: ", letraTabla));
                celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd27.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd27);

                PdfPCell celd28 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["plazo"].ToString(), letravalor));
                celd28.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd28.HorizontalAlignment = Element.ALIGN_LEFT;
                celd28.UseVariableBorders = true;
                celd28.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd28);

                PdfPCell celd29 = new PdfPCell(new Phrase("Forma de cobro: ", letraTabla));
                celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd29.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd29);

                PdfPCell celd30 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["forma_pago"].ToString(), letravalor));
                celd30.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd30.HorizontalAlignment = Element.ALIGN_LEFT;
                celd30.UseVariableBorders = true;
                celd30.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                celd30.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd30);

                PdfPCell celd31 = new PdfPCell(new Phrase("Monto del diferido: ", letraTabla));
                celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd31.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd31);

                PdfPCell celd32 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["valor"].ToString(), letravalor));
                celd32.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd32.HorizontalAlignment = Element.ALIGN_LEFT;
                celd32.UseVariableBorders = true;
                celd32.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd32);

                PdfPCell celd33 = new PdfPCell(new Phrase(" ", letraTabla));
                celd33.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd33.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd33);

                PdfPCell celd34 = new PdfPCell(new Phrase(" ", letravalor));
                celd34.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd34.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd34);

                PdfPCell celd35 = new PdfPCell(new Phrase("Plazo: ", letraTabla));
                celd35.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd35.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd35);

                PdfPCell celd36 = new PdfPCell(new Phrase("MESES", letravalor));
                celd36.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd36.HorizontalAlignment = Element.ALIGN_LEFT;
                celd36.UseVariableBorders = true;
                celd36.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd36);

                PdfPCell celd37 = new PdfPCell(new Phrase(" ", letraTabla));
                celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd37.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd37);

                PdfPCell celd38 = new PdfPCell(new Phrase(" ", letravalor));
                celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd38.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd38);

                PdfPCell celd39 = new PdfPCell(new Phrase("Valor de la cuota: ", letraTabla));
                celd39.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd39.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd39);

                PdfPCell celd40 = new PdfPCell(new Phrase(" ", letravalor));
                celd40.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd40.HorizontalAlignment = Element.ALIGN_LEFT;
                celd40.UseVariableBorders = true;
                celd40.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd40);

                PdfPCell celd41 = new PdfPCell(new Phrase(" ", letraTabla));
                celd41.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd41.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd41);

                PdfPCell celd42 = new PdfPCell(new Phrase(" ", letravalor));
                celd42.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd42.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd42);

                PdfPCell celd43 = new PdfPCell(new Phrase("Interéses: ", letraTabla));
                celd43.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd43.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd43);

                PdfPCell celd44 = new PdfPCell(new Phrase(" ", letravalor));
                celd44.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd44.HorizontalAlignment = Element.ALIGN_LEFT;
                celd44.UseVariableBorders = true;
                celd44.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                celd44.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd44);

                PdfPCell celd45 = new PdfPCell(new Phrase(" ", letraTabla));
                celd45.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd45.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd45);

                PdfPCell celd46 = new PdfPCell(new Phrase(" ", letravalor));
                celd46.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd46.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd46);

                PdfPCell celdVACIA2 = new PdfPCell(new Phrase("  \n", letravalor));
                celdVACIA2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdVACIA2.HorizontalAlignment = Element.ALIGN_LEFT;
                celdVACIA2.Colspan = 4;
                tInfoBasica.AddCell(celdVACIA2);

                PdfPCell celd47 = new PdfPCell(new Phrase("Por la Cooperativa\n\n\n", letraTabla));
                celd47.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd47.HorizontalAlignment = Element.ALIGN_CENTER;
                celd47.Colspan = 2;
                tInfoBasica.AddCell(celd47);

                PdfPCell celd48 = new PdfPCell(new Phrase("Tarjeta habiente\n\n\n", letraTabla));
                celd48.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd48.HorizontalAlignment = Element.ALIGN_CENTER;
                celd48.Colspan = 2;
                tInfoBasica.AddCell(celd48);

                PdfPCell celd49 = new PdfPCell(new Phrase("__________________________________\n\n"
                + objUse.SNomApe + "\n"
                + "Usuario que realiza el avance", letraTabla));
                celd49.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd49.HorizontalAlignment = Element.ALIGN_CENTER;
                celd49.Colspan = 2;
                tInfoBasica.AddCell(celd49);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    PdfPCell celd50 = new PdfPCell(new Phrase("__________________________________\n\n"
                    + ds.Tables[0].Rows[0]["nombre_socio"].ToString() + "\n"
                    + "Socio", letraTabla));
                    celd50.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd50.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd50.Colspan = 2;
                    tInfoBasica.AddCell(celd50);
                }
                else
                {
                    PdfPCell celd50 = new PdfPCell(new Phrase("__________________________________\n\n"
                    + "\n"
                    + "Socio", letraTabla));
                    celd50.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd50.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd50.Colspan = 2;
                    tInfoBasica.AddCell(celd50);
                }

                Doc.Add(tInfoBasica);

                PdfPTable tTitCuadro2 = new PdfPTable(2);
                tTitCuadro2.WidthPercentage = 150;
                //tTitCuadro.TotalWidth = page.Width - 80;
                tTitCuadro2.HorizontalAlignment = 0;
                float[] widthstTitCuadro2 = new float[] { .2f, .8f };
                tTitCuadro2.SetWidths(widthstTitCuadro2);

                iTextSharp.text.Image imagenPie = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\AvanDifBloc_pie.jpg");
                imagenPie.BorderWidth = 0;
                imagenPie.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                imagenPie.UseVariableBorders = true;
                imagenPie.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                float percentage1 = 20.20f;
                percentage1 = 100 / imagenPie.Width;
                imagenPie.ScalePercent(percentage1 * 100);
                imagenPie.ScaleAbsolute(592, 150);
                imagenPie.SetAbsolutePosition(0, 420);
                Doc.Add(imagenPie);
                Doc.Add(tTitCuadro2);

            }
            else
            {
                Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
                Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
                Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.NORMAL);
                Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 14, Font.BOLD);
                Font letraTitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.NORMAL);
                Font letracabs = FontFactory.GetFont(FontFactory.COURIER, 8, Font.ITALIC, BaseColor.WHITE);

                PdfPTable tTitIni = new PdfPTable(1);
                tTitIni.WidthPercentage = 100;
                tTitIni.TotalWidth = page.Width - 90;
                tTitIni.HorizontalAlignment = 0;
                float[] widthstTitIni = new float[] { .5f };
                tTitIni.SetWidths(widthstTitIni);

                PdfPTable tTitCuadro1 = new PdfPTable(2);
                tTitCuadro1.WidthPercentage = 100;
                //tTitCuadro.TotalWidth = page.Width - 80;
                tTitCuadro1.HorizontalAlignment = 0;
                float[] widthstTitCuadro1 = new float[] { .2f, .5f };
                tTitCuadro1.SetWidths(widthstTitCuadro1);

                iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\AvanDifBloc_cab.jpg");
                imagen.BorderWidth = 0;
                imagen.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
                imagen.UseVariableBorders = true;
                imagen.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                float percentage = 0.0f;
                percentage = 100 / imagen.Width;
                imagen.ScalePercent(percentage * 100);
                imagen.ScaleAbsolute(130, 40);

                PdfPCell celd = new PdfPCell(new Phrase("AVANCE DE EFECTIVO", letravalorTot));
                celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd.HorizontalAlignment = Element.ALIGN_CENTER;
                tTitIni.AddCell(celd);

                PdfPCell celdaImg = new PdfPCell((imagen));
                celdaImg.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdaImg.UseVariableBorders = true;
                celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                celdaImg.PaddingTop = 0f;
                celdaImg.PaddingBottom = 0f;
                celdaImg.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                celdaImg.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                tTitCuadro1.AddCell(celdaImg);

                PdfPCell celdaImg1 = new PdfPCell((tTitIni));
                celdaImg1.HorizontalAlignment = Element.ALIGN_CENTER;
                celdaImg1.UseVariableBorders = true;
                celdaImg1.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                celdaImg1.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                celdaImg1.PaddingTop = 0f;
                celdaImg1.PaddingBottom = 0f;
                celdaImg1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                celdaImg1.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                tTitCuadro1.AddCell(celdaImg1);

                Doc.Add(tTitCuadro1);

                PdfPTable tInfoBasica = new PdfPTable(4);
                tInfoBasica.WidthPercentage = 90;
                tInfoBasica.TotalWidth = page.Width - 80;
                tInfoBasica.HorizontalAlignment = 1;
                float[] widthsInfoBasica = new float[] { .3f, .4f, .3f, .4f };
                tInfoBasica.SetWidths(widthsInfoBasica);

                PdfPCell celd1 = new PdfPCell(new Phrase("Fecha: ", letraTabla));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd1);

                PdfPCell celd2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["fecha_registro"].ToString(), letravalor));
                celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                celd2.UseVariableBorders = true;
                celd2.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                celd2.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd2);

                PdfPCell celd1a = new PdfPCell(new Phrase(" ", letraTabla));
                celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1a.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd1a);

                PdfPCell celd2a = new PdfPCell(new Phrase(" ", letravalor));
                celd2a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2a.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd2a);

                PdfPCell celdVACIA = new PdfPCell(new Phrase("  \n", letravalor));
                celdVACIA.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdVACIA.HorizontalAlignment = Element.ALIGN_LEFT;
                celdVACIA.Colspan = 4;
                tInfoBasica.AddCell(celdVACIA);

                PdfPCell celd3 = new PdfPCell(new Phrase("Número de Tarjeta: ", letraTabla));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd3);

                PdfPCell celd4 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["id_numero_tarjeta"].ToString(), letravalor));
                celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                celd4.UseVariableBorders = true;
                celd4.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd4);

                PdfPCell celd5 = new PdfPCell(new Phrase("Nro. de avance de TC: ", letraTabla));
                celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd5);

                PdfPCell celd6 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["numero_autorizacion"].ToString(), letravalor));
                celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd6);

                PdfPCell celd7 = new PdfPCell(new Phrase("Tipo de tarjeta: ", letraTabla));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["tipo_tarjeta"].ToString(), letravalor));
                celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                celd8.UseVariableBorders = true;
                celd8.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd8);

                PdfPCell celd9 = new PdfPCell(new Phrase("Nro. de solicitud: ", letraTabla));
                celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd9);

                PdfPCell celd10 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["numero_autorizacion"].ToString(), letravalor));
                celd10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd10);

                PdfPCell celd11 = new PdfPCell(new Phrase("Modelo: ", letraTabla));
                celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd11);

                PdfPCell celd12 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["modelo"].ToString(), letravalor));
                celd12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                celd12.UseVariableBorders = true;
                celd12.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                celd12.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd12);

                PdfPCell celd13 = new PdfPCell(new Phrase("Agencia: ", letraTabla));
                celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd13.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd13);

                PdfPCell celd14 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["descripcion_sucursal"].ToString(), letravalor));
                celd14.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                celd14.UseVariableBorders = true;
                celd14.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                celd14.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd14);

                PdfPCell celdVACIA0 = new PdfPCell(new Phrase("  \n", letravalor));
                celdVACIA0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdVACIA0.HorizontalAlignment = Element.ALIGN_LEFT;
                celdVACIA0.Colspan = 4;
                tInfoBasica.AddCell(celdVACIA0);

                PdfPCell celd15 = new PdfPCell(new Phrase("C.I.: ", letraTabla));
                celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd15.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd15);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    PdfPCell celd16 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString(), letravalor));
                    celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd16.UseVariableBorders = true;
                    celd16.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd16);
                }
                else
                {
                    PdfPCell celd16 = new PdfPCell(new Phrase(" ", letravalor));
                    celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd16.UseVariableBorders = true;
                    celd16.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd16);
                }

                PdfPCell celd17 = new PdfPCell(new Phrase(" ", letraTabla));
                celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd17.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd17);

                PdfPCell celd18 = new PdfPCell(new Phrase("  ", letravalor));
                celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd18.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd18);

                PdfPCell celd19 = new PdfPCell(new Phrase("Socio: ", letraTabla));
                celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd19.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd19);


                if (ds.Tables[0].Rows.Count > 0)
                {
                    PdfPCell celd20 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["nombre_socio"].ToString(), letravalor));
                    celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd20.UseVariableBorders = true;
                    celd20.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd20);
                }
                else
                {
                    PdfPCell celd20 = new PdfPCell(new Phrase(" ", letravalor));
                    celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd20.UseVariableBorders = true;
                    celd20.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd20);

                }

                PdfPCell celd21 = new PdfPCell(new Phrase(" ", letraTabla));
                celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd21.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd21);

                PdfPCell celd22 = new PdfPCell(new Phrase("  ", letravalor));
                celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd22.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd22);

                PdfPCell celd23 = new PdfPCell(new Phrase("Número de Cuenta: ", letraTabla));
                celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd23.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd23);

                PdfPCell celd24 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString(), letravalor));
                celd24.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd24.HorizontalAlignment = Element.ALIGN_LEFT;
                celd24.UseVariableBorders = true;
                celd24.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                celd24.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd24);

                PdfPCell celd25 = new PdfPCell(new Phrase(" ", letraTabla));
                celd25.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd25.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd25);

                PdfPCell celd26 = new PdfPCell(new Phrase("  ", letravalor));
                celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd26.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd26);

                PdfPCell celdVACIA1 = new PdfPCell(new Phrase("  \n", letravalor));
                celdVACIA1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdVACIA1.HorizontalAlignment = Element.ALIGN_LEFT;
                celdVACIA1.Colspan = 4;
                tInfoBasica.AddCell(celdVACIA1);

                PdfPCell celd27 = new PdfPCell(new Phrase("Número de meses a diferir: ", letraTabla));
                celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd27.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd27);

                PdfPCell celd28 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["plazo"].ToString(), letravalor));
                celd28.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd28.HorizontalAlignment = Element.ALIGN_LEFT;
                celd28.UseVariableBorders = true;
                celd28.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd28);

                PdfPCell celd29 = new PdfPCell(new Phrase("Tipo de diferido: ", letraTabla));
                celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd29.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd29);

                PdfPCell celd30 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["forma_pago"].ToString(), letravalor));
                celd30.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd30.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd30);

                PdfPCell celd31 = new PdfPCell(new Phrase("Monto del avance: ", letraTabla));
                celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd31.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd31);

                PdfPCell celd32 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[0].Rows[0]["valor"].ToString()).ToString("##,##0.00"), letravalor));
                celd32.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd32.HorizontalAlignment = Element.ALIGN_LEFT;
                celd32.UseVariableBorders = true;
                celd32.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd32);

                PdfPCell celd33 = new PdfPCell(new Phrase("Interés: ", letraTabla));
                celd33.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd33.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd33);

                PdfPCell celd34 = new PdfPCell(new Phrase(" ", letravalor));
                celd34.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd34.HorizontalAlignment = Element.ALIGN_LEFT;
                celd34.UseVariableBorders = true;
                celd34.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                celd34.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd34);

                PdfPCell celd35 = new PdfPCell(new Phrase("Forma de cobro: ", letraTabla));
                celd35.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd35.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd35);

                PdfPCell celd36 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["forma_cobro"].ToString(), letravalor));
                celd36.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd36.HorizontalAlignment = Element.ALIGN_LEFT;
                celd36.UseVariableBorders = true;
                celd36.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                celd36.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd36);

                PdfPCell celd37 = new PdfPCell(new Phrase(" ", letraTabla));
                celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd37.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd37);

                PdfPCell celd38 = new PdfPCell(new Phrase(" ", letravalor));
                celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd38.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd38);

                PdfPCell celdVACIA2 = new PdfPCell(new Phrase("  \n", letravalor));
                celdVACIA2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdVACIA2.HorizontalAlignment = Element.ALIGN_LEFT;
                celdVACIA2.Colspan = 4;
                tInfoBasica.AddCell(celdVACIA2);

                PdfPCell celd39 = new PdfPCell(new Phrase("Por la Cooperativa\n\n\n", letraTabla));
                celd39.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd39.HorizontalAlignment = Element.ALIGN_CENTER;
                celd39.Colspan = 2;
                tInfoBasica.AddCell(celd39);

                PdfPCell celd40 = new PdfPCell(new Phrase("Tarjeta habiente\n\n\n", letraTabla));
                celd40.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd40.HorizontalAlignment = Element.ALIGN_CENTER;
                celd40.Colspan = 2;
                tInfoBasica.AddCell(celd40);

                PdfPCell celd41 = new PdfPCell(new Phrase("__________________________________\n\n"
                + objUse.SNomApe + "\n"
                + "Usuario que realiza el avance", letraTabla));
                celd41.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd41.HorizontalAlignment = Element.ALIGN_CENTER;
                celd41.Colspan = 2;
                tInfoBasica.AddCell(celd41);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    PdfPCell celd42 = new PdfPCell(new Phrase("__________________________________\n\n"
                    + ds.Tables[0].Rows[0]["nombre_socio"].ToString() + "\n"
                    + "Socio", letraTabla));
                    celd42.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd42.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd42.Colspan = 2;
                    tInfoBasica.AddCell(celd42);
                }
                else
                {
                    PdfPCell celd42 = new PdfPCell(new Phrase("__________________________________\n\n"
                    + "\n"
                    + "Socio", letraTabla));
                    celd42.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd42.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd42.Colspan = 2;
                    tInfoBasica.AddCell(celd42);
                }

                Doc.Add(tInfoBasica);

                PdfPTable tTitCuadro2 = new PdfPTable(2);
                tTitCuadro2.WidthPercentage = 150;
                //tTitCuadro.TotalWidth = page.Width - 80;
                tTitCuadro2.HorizontalAlignment = 0;
                float[] widthstTitCuadro2 = new float[] { .2f, .8f };
                tTitCuadro2.SetWidths(widthstTitCuadro2);

                iTextSharp.text.Image imagenPie = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\AvanDifBloc_pie.jpg");
                imagenPie.BorderWidth = 0;
                imagenPie.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                imagenPie.UseVariableBorders = true;
                imagenPie.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                float percentage1 = 20.20f;
                percentage1 = 100 / imagenPie.Width;
                imagenPie.ScalePercent(percentage1 * 100);
                imagenPie.ScaleAbsolute(592, 150);
                imagenPie.SetAbsolutePosition(0, 430);
                Doc.Add(imagenPie);

                Doc.Add(tTitCuadro2);
            }


            System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new StringReader(html));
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
            OKMessageBox1.ShowMessage("Error: Revise los datos ingresados. " + ex, "Atención");
        }
        */
        #endregion
    }

    #region AVANCES REALIZADOS
    private void ImpresionPDF(DataTable dt, out string sMensajeError, out string sEtiqueta)
    {
        string Respuestas, numeroTarjetaReal;
        Decimal totalInteres = 0;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            string sPVError, sError;
            int aux1 = 1, aux = 2;
            string fic = r.pathTemp + @"temp\AvanceDiferidoDoc_" + DateTime.Now.Ticks + ".pdf";

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            iTextSharp.text.Document Doc = new iTextSharp.text.Document();

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            // writer.PageEvent = new PDFFooter();
            Doc.SetMargins(02, 02, 10, 10);
            Doc.Open();


            PdfContentByte cb = writer.DirectContent;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataSet ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).listaAvancesTarjetas("NA", "-1",
                                                                                                       ((objUsario)Session["usuarios"]).SCodigoUser, dt.Rows[i]["numero_autorizacion"].ToString(),
                                                                                                       "01/01/1900", "01/01/1900", out sPVError, out sError));
                if (sError.Length == 0)
                {
                    if (sPVError.Length != 0)
                    {
                        sEtiqueta = "MENSAJE_BD : DATOS IMPRESION";
                        sMensajeError = sPVError;
                        return;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : DATOS IMPRESION";
                    sMensajeError = sError;
                    return;
                }

                DataSet dsTab = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarDatosSql("select * from tc_tabla_amortizacion where numero_autorizacion = " + dt.Rows[i]["numero_autorizacion"].ToString() + " and id_numero_tarjeta = " + dt.Rows[i]["id_tarjeta"].ToString() + " order by num_cuota", out sError));
                if (sError.Length != 0)
                {
                    sEtiqueta = "ERROR : DATOS TABLA AMORTIZACIÓN";
                    sMensajeError = sError;
                    return;
                }

                (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_avance_tarjeta.php?wsdl", lblUsuario.Text, lblContrasena.Text, "ConsultaTarjetasActivas", "cedula", ds.Tables[0].Rows[0]["mcli_numero_id"].ToString(), out Respuestas, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    int iposY = 0;
                    int iposX = 0;

                    iposX = Respuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                    iposY = Respuestas.IndexOf("</return>");

                    Respuestas = Respuestas.Substring(iposX, iposY - iposX);

                    char[] delimiterChars = { '/' };
                    string[] words = Respuestas.Split(delimiterChars);

                    char[] sChars = { '|' };
                    string[] sCharsVerificar = words[0].Split(sChars);

                    if (sCharsVerificar.Length != 1)
                    {
                        string[] wordsChars = words[0].Split(sChars);
                        numeroTarjetaReal = wordsChars[1];
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(Respuestas);

                        sEtiqueta = "MENSAJE WS";
                        sMensajeError = Respuestas;
                        return;
                    }
                }
                else
                {
                    return;
                }

                if (ds.Tables[0].Rows[0]["forma_pago"].ToString() == "DIFERIDO")
                {
                    Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
                    Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
                    Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.NORMAL);
                    Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
                    Font letraTitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                    Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.NORMAL);
                    Font letracabs = FontFactory.GetFont(FontFactory.COURIER, 8, Font.ITALIC, BaseColor.WHITE);
                    Font letraFO = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                    PdfPTable tTitIni = new PdfPTable(1);
                    tTitIni.WidthPercentage = 100;
                    tTitIni.TotalWidth = page.Width - 90;
                    tTitIni.HorizontalAlignment = 0;
                    float[] widthstTitIni = new float[] { .5f };
                    tTitIni.SetWidths(widthstTitIni);

                    PdfPTable tTitCuadro1 = new PdfPTable(2);
                    tTitCuadro1.WidthPercentage = 100;
                    //tTitCuadro.TotalWidth = page.Width - 80;
                    tTitCuadro1.HorizontalAlignment = 0;
                    float[] widthstTitCuadro1 = new float[] { .2f, .5f };
                    tTitCuadro1.SetWidths(widthstTitCuadro1);
                    if (i == 1 || aux1 == 2)
                        tTitCuadro1.SpacingBefore = 130;

                    iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\AvanDifBloc_cab.jpg");
                    imagen.BorderWidth = 0;
                    imagen.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
                    imagen.UseVariableBorders = true;
                    imagen.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    float percentage = 0.0f;
                    percentage = 100 / imagen.Width;
                    imagen.ScalePercent(percentage * 100);
                    imagen.ScaleAbsolute(130, 40);

                    PdfPCell celd = new PdfPCell(new Phrase("AVANCE DE EFECTIVO DIFERIDO\n", letravalorTot));
                    celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd.HorizontalAlignment = Element.ALIGN_CENTER;
                    tTitIni.AddCell(celd);

                    celd = new PdfPCell(new Phrase("FO-SE-004 V02 USO INTERNO", letraFO));
                    celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd.HorizontalAlignment = Element.ALIGN_CENTER;
                    tTitIni.AddCell(celd);

                    PdfPCell celdaImg = new PdfPCell((imagen));
                    celdaImg.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celdaImg.UseVariableBorders = true;
                    celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                    celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                    celdaImg.PaddingTop = 0f;
                    celdaImg.PaddingBottom = 0f;
                    celdaImg.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    celdaImg.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    tTitCuadro1.AddCell(celdaImg);

                    PdfPCell celdaImg1 = new PdfPCell((tTitIni));
                    celdaImg1.HorizontalAlignment = Element.ALIGN_CENTER;
                    celdaImg1.UseVariableBorders = true;
                    celdaImg1.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                    celdaImg1.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                    celdaImg1.PaddingTop = 0f;
                    celdaImg1.PaddingBottom = 0f;
                    celdaImg1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    celdaImg1.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    tTitCuadro1.AddCell(celdaImg1);

                    Doc.Add(tTitCuadro1);

                    PdfPTable tInfoBasica = new PdfPTable(4);
                    tInfoBasica.WidthPercentage = 90;
                    tInfoBasica.TotalWidth = page.Width - 90;
                    tInfoBasica.HorizontalAlignment = 1;
                    float[] widthsInfoBasica = new float[] { .3f, .4f, .3f, .4f };
                    tInfoBasica.SetWidths(widthsInfoBasica);


                    PdfPCell celd1 = new PdfPCell(new Phrase("Fecha: ", letraTabla));
                    celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1.HorizontalAlignment = Element.ALIGN_RIGHT;

                    tInfoBasica.AddCell(celd1);

                    PdfPCell celd2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["fecha_registro"].ToString(), letravalor));
                    celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd2.UseVariableBorders = true;
                    celd2.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    celd2.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd2);

                    PdfPCell celd1a = new PdfPCell(new Phrase(" ", letraTabla));
                    celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1a.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd1a);

                    PdfPCell celd2a = new PdfPCell(new Phrase(" ", letravalor));
                    celd2a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2a.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd2a);

                    PdfPCell celdVACIA = new PdfPCell(new Phrase("  \n", letravalor));
                    celdVACIA.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdVACIA.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdVACIA.Colspan = 4;
                    tInfoBasica.AddCell(celdVACIA);

                    PdfPCell celd3 = new PdfPCell(new Phrase("Número de Tarjeta: ", letraTabla));
                    celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd3);

                    PdfPCell celd4 = new PdfPCell(new Phrase(numeroTarjetaReal, letravalor));//--ds.Tables[0].Rows[0]["id_numero_tarjeta"].ToString()
                    celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd4.UseVariableBorders = true;
                    celd4.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd4);

                    PdfPCell celd5 = new PdfPCell(new Phrase("Nro. de avance de TC: ", letraTabla));
                    celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd5.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd5);

                    PdfPCell celd6 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["numero_autorizacion"].ToString(), letravalor));
                    celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd6);

                    PdfPCell celd7 = new PdfPCell(new Phrase("Tipo de tarjeta: ", letraTabla));
                    celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd7.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd7);

                    PdfPCell celd8 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["tipo_tarjeta"].ToString(), letravalor));
                    celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd8.UseVariableBorders = true;
                    celd8.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd8);

                    PdfPCell celd9 = new PdfPCell(new Phrase("Nro. de solicitud: ", letraTabla));
                    celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd9);

                    PdfPCell celd10 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["numero_autorizacion"].ToString(), letravalor));
                    celd10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd10);

                    PdfPCell celd11 = new PdfPCell(new Phrase("Modelo: ", letraTabla));
                    celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd11.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd11);

                    PdfPCell celd12 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["modelo"].ToString(), letravalor));
                    celd12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd12.UseVariableBorders = true;
                    celd12.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    celd12.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd12);

                    PdfPCell celd13 = new PdfPCell(new Phrase("Agencia: ", letraTabla));
                    celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd13.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd13);

                    PdfPCell celd14 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["descripcion_sucursal"].ToString(), letravalor));
                    celd14.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd14.UseVariableBorders = true;
                    celd14.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    celd14.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd14);

                    PdfPCell celdVACIA0 = new PdfPCell(new Phrase("  \n", letravalor));
                    celdVACIA0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdVACIA0.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdVACIA0.Colspan = 4;
                    tInfoBasica.AddCell(celdVACIA0);

                    PdfPCell celd15 = new PdfPCell(new Phrase("Identificación: ", letraTabla));
                    celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd15.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd15);

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        PdfPCell celd16 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["mcli_numero_id"].ToString(), letravalor));
                        celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd16.UseVariableBorders = true;
                        celd16.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasica.AddCell(celd16);
                    }
                    else
                    {
                        PdfPCell celd16 = new PdfPCell(new Phrase(" ", letravalor));
                        celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd16.UseVariableBorders = true;
                        celd16.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasica.AddCell(celd16);
                    }

                    PdfPCell celd17 = new PdfPCell(new Phrase(" ", letraTabla));
                    celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd17.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd17);

                    PdfPCell celd18 = new PdfPCell(new Phrase("  ", letravalor));
                    celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd18.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd18);

                    PdfPCell celd19 = new PdfPCell(new Phrase("Socio: ", letraTabla));
                    celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd19.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd19);

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        PdfPCell celd20 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["nombre_socio"].ToString(), letravalor));
                        celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd20.UseVariableBorders = true;
                        celd20.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        celd20.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasica.AddCell(celd20);
                    }
                    else
                    {
                        PdfPCell celd20 = new PdfPCell(new Phrase(" ", letravalor));
                        celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd20.UseVariableBorders = true;
                        celd20.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        celd20.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasica.AddCell(celd20);

                    }

                    PdfPCell celd21 = new PdfPCell(new Phrase(" ", letraTabla));
                    celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd21.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd21);

                    PdfPCell celd22 = new PdfPCell(new Phrase("  ", letravalor));
                    celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd22.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd22);

                    PdfPCell celdVACIA1 = new PdfPCell(new Phrase("  \n", letravalor));
                    celdVACIA1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdVACIA1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdVACIA1.Colspan = 4;
                    tInfoBasica.AddCell(celdVACIA1);

                    PdfPCell celd27 = new PdfPCell(new Phrase("Número de meses a diferir: ", letraTabla));
                    celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd27.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd27);

                    PdfPCell celd28 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["plazo"].ToString(), letravalor));
                    celd28.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd28.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd28.UseVariableBorders = true;
                    celd28.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd28);

                    PdfPCell celd29 = new PdfPCell(new Phrase("Tipo de avance: ", letraTabla));
                    celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd29.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd29);

                    PdfPCell celd30 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["forma_pago"].ToString(), letravalor));
                    celd30.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd30.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd30.UseVariableBorders = true;
                    celd30.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    celd30.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd30);

                    PdfPCell celd31 = new PdfPCell(new Phrase("Monto del avance: ", letraTabla));
                    celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd31.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd31);

                    PdfPCell celd32 = new PdfPCell(new Phrase("$" + Convert.ToDouble(ds.Tables[0].Rows[0]["valor"].ToString()).ToString("###,##0.00"), letravalor));
                    celd32.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd32.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd32.UseVariableBorders = true;
                    celd32.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd32);

                    //Costo del avance
                    PdfPCell celd32ca = new PdfPCell(new Phrase("Costo de avance: ", letraTabla));
                    celd32ca.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd32ca.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd32ca);

                    PdfPCell celd32cav = new PdfPCell(new Phrase("$" + Convert.ToDouble(ds.Tables[0].Rows[0]["costo_avance"].ToString()).ToString("###,##0.00"), letravalor));
                    celd32cav.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd32cav.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd32cav.UseVariableBorders = true;
                    celd32cav.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd32cav);

                    if (dsTab.Tables[0].Rows.Count != 0)
                    {

                        PdfPCell celd39 = new PdfPCell(new Phrase("Valor de la cuota: ", letraTabla));
                        celd39.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd39.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd39);

                        PdfPCell celd40 = new PdfPCell(new Phrase("$" + Convert.ToDouble(dsTab.Tables[0].Rows[0]["valor_cuota"].ToString()).ToString("###,##0.00"), letravalor));
                        celd40.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd40.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd40.UseVariableBorders = true;
                        celd40.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasica.AddCell(celd40);

                        //Tasa Nominal
                        PdfPCell celd32a = new PdfPCell(new Phrase("Tasa de Interés Nominal: ", letraTabla));
                        celd32a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd32a.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd32a);

                        PdfPCell celd32b = new PdfPCell(new Phrase(Convert.ToDouble(ds.Tables[0].Rows[0]["tasa_nominal"].ToString()).ToString("##0.00") + "%", letravalor));
                        celd32b.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd32b.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd32b.UseVariableBorders = true;
                        celd32b.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasica.AddCell(celd32b);

                        PdfPCell celd43 = new PdfPCell(new Phrase("Interéses: ", letraTabla));
                        celd43.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd43.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd43);

                        for (int j = 0; j < dsTab.Tables[0].Rows.Count; j++)
                            totalInteres += Convert.ToDecimal(dsTab.Tables[0].Rows[j]["INTERES"].ToString());


                        PdfPCell celd44 = new PdfPCell(new Phrase("$" + Convert.ToDouble(totalInteres).ToString("###,##0.00"), letravalor));
                        celd44.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd44.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd44.UseVariableBorders = true;
                        celd44.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        celd44.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasica.AddCell(celd44);

                        //valor de solca
                        PdfPCell celd45a = new PdfPCell(new Phrase(" ", letraTabla));
                        celd45a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd45a.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd45a);

                        PdfPCell celd46a = new PdfPCell(new Phrase(" ", letravalor));
                        celd46a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd46a.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoBasica.AddCell(celd46a);

                        PdfPCell celd45vs = new PdfPCell(new Phrase("Valor de solca: ", letraTabla));
                        celd45vs.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd45vs.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd45vs);

                        PdfPCell celd46vs = new PdfPCell(new Phrase("$" + Convert.ToDouble(dsTab.Tables[0].Rows[0]["valor_solca"].ToString()).ToString("###,##0.00"), letravalor));
                        celd46vs.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd46vs.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd46vs.UseVariableBorders = true;
                        celd46vs.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasica.AddCell(celd46vs);

                        PdfPCell celd37a = new PdfPCell(new Phrase(" ", letraTabla));
                        celd37a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd37a.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd37a);

                        PdfPCell celd38a = new PdfPCell(new Phrase(" ", letravalor));
                        celd38a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd38a.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoBasica.AddCell(celd38a);
                    }
                    else
                    {
                        PdfPCell celd39 = new PdfPCell(new Phrase(" ", letraTabla));
                        celd39.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd39.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd39);

                        PdfPCell celd40 = new PdfPCell(new Phrase(" ", letravalor));
                        celd40.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd40.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd40.UseVariableBorders = true;
                        celd40.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                        tInfoBasica.AddCell(celd40);

                        PdfPCell celd41 = new PdfPCell(new Phrase(" ", letraTabla));
                        celd41.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd41.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd41);

                        PdfPCell celd42 = new PdfPCell(new Phrase(" ", letravalor));
                        celd42.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd42.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoBasica.AddCell(celd42);

                        PdfPCell celd43 = new PdfPCell(new Phrase(" ", letraTabla));
                        celd43.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd43.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd43);

                        PdfPCell celd44 = new PdfPCell(new Phrase(" ", letravalor));
                        celd44.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd44.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd44.UseVariableBorders = true;
                        celd44.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                        celd44.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                        tInfoBasica.AddCell(celd44);
                    }

                    PdfPCell celd45 = new PdfPCell(new Phrase(" ", letraTabla));
                    celd45.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd45.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd45);

                    PdfPCell celd46 = new PdfPCell(new Phrase(" ", letravalor));
                    celd46.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd46.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd46);

                    PdfPCell celdVACIA2 = new PdfPCell(new Phrase("  \n", letravalor));
                    celdVACIA2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdVACIA2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdVACIA2.Colspan = 4;
                    tInfoBasica.AddCell(celdVACIA2);

                    PdfPCell celd47 = new PdfPCell(new Phrase("Por la Cooperativa\n\n\n", letraTabla));
                    celd47.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd47.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd47.Colspan = 2;
                    tInfoBasica.AddCell(celd47);

                    PdfPCell celd48 = new PdfPCell(new Phrase("Tarjeta habiente\n\n\n", letraTabla));
                    celd48.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd48.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd48.Colspan = 2;
                    tInfoBasica.AddCell(celd48);

                    PdfPCell celd49 = new PdfPCell(new Phrase("__________________________________\n\n"
                    + ds.Tables[0].Rows[0]["nombre_usuario"].ToString() + "\n"
                    + "Usuario que realiza el avance", letraTabla));
                    celd49.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd49.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd49.Colspan = 2;
                    tInfoBasica.AddCell(celd49);

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        PdfPCell celd50 = new PdfPCell(new Phrase("__________________________________\n\n"
                        + ds.Tables[0].Rows[0]["nombre_socio"].ToString() + "\n"
                        + "Socio", letraTabla));
                        celd50.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd50.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd50.Colspan = 2;
                        tInfoBasica.AddCell(celd50);
                    }
                    else
                    {
                        PdfPCell celd50 = new PdfPCell(new Phrase("__________________________________\n\n"
                        + "\n"
                        + "Socio", letraTabla));
                        celd50.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd50.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd50.Colspan = 2;
                        tInfoBasica.AddCell(celd50);
                    }

                    Doc.Add(tInfoBasica);

                    PdfPTable tTitCuadro2 = new PdfPTable(2);
                    tTitCuadro2.WidthPercentage = 150;
                    //tTitCuadro.TotalWidth = page.Width - 80;
                    tTitCuadro2.HorizontalAlignment = 0;
                    float[] widthstTitCuadro2 = new float[] { .2f, .8f };
                    tTitCuadro2.SetWidths(widthstTitCuadro2);

                    if (aux1 == 1)
                    {
                        iTextSharp.text.Image imagenPie = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\AvanDifBloc_pie.jpg");
                        imagenPie.BorderWidth = 0;
                        imagenPie.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                        imagenPie.UseVariableBorders = true;
                        imagenPie.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                        float percentage1 = 20.20f;
                        percentage1 = 100 / imagenPie.Width;
                        imagenPie.ScalePercent(percentage1 * 100);
                        imagenPie.ScaleAbsolute(592, 150);
                        imagenPie.SetAbsolutePosition(0, 420);
                        Doc.Add(imagenPie);
                        aux1 = 2;
                    }
                    else
                    {
                        iTextSharp.text.Image imagenPie2 = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\AvanDifBloc_pie.jpg");
                        imagenPie2.BorderWidth = 0;
                        imagenPie2.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                        imagenPie2.UseVariableBorders = true;
                        imagenPie2.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                        float percentage2 = 20.20f;
                        percentage2 = 100 / imagenPie2.Width;
                        imagenPie2.ScalePercent(percentage2 * 100);
                        imagenPie2.ScaleAbsolute(592, 150);
                        imagenPie2.SetAbsolutePosition(0, 0);
                        Doc.Add(imagenPie2);
                        aux1 = 1;
                        Doc.NewPage();
                    }

                    Doc.Add(tTitCuadro2);

                }
                else
                {
                    Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
                    Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
                    Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.NORMAL);
                    Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 14, Font.BOLD);
                    Font letraTitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                    Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.NORMAL);
                    Font letracabs = FontFactory.GetFont(FontFactory.COURIER, 8, Font.ITALIC, BaseColor.WHITE);
                    Font letraFO = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                    PdfPTable tTitIni = new PdfPTable(1);
                    tTitIni.WidthPercentage = 100;
                    tTitIni.TotalWidth = page.Width - 90;
                    tTitIni.HorizontalAlignment = 0;
                    float[] widthstTitIni = new float[] { .5f };
                    tTitIni.SetWidths(widthstTitIni);

                    PdfPTable tTitCuadro1 = new PdfPTable(2);
                    tTitCuadro1.WidthPercentage = 100;
                    //tTitCuadro.TotalWidth = page.Width - 80;
                    tTitCuadro1.HorizontalAlignment = 0;
                    float[] widthstTitCuadro1 = new float[] { .2f, .5f };
                    tTitCuadro1.SetWidths(widthstTitCuadro1);
                    if (i == 1 || aux1 == 2)
                        tTitCuadro1.SpacingBefore = 130;

                    iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\AvanDifBloc_cab.jpg");
                    imagen.BorderWidth = 0;
                    imagen.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
                    imagen.UseVariableBorders = true;
                    imagen.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    float percentage = 0.0f;
                    percentage = 100 / imagen.Width;
                    imagen.ScalePercent(percentage * 100);
                    imagen.ScaleAbsolute(130, 40);

                    PdfPCell celd = new PdfPCell(new Phrase("AVANCE DE EFECTIVO\n", letravalorTot));
                    celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd.HorizontalAlignment = Element.ALIGN_CENTER;
                    tTitIni.AddCell(celd);

                    celd = new PdfPCell(new Phrase("FO-SE-011 V02 USO INTERNO\n", letraFO));
                    celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd.HorizontalAlignment = Element.ALIGN_CENTER;
                    tTitIni.AddCell(celd);

                    PdfPCell celdaImg = new PdfPCell((imagen));
                    celdaImg.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celdaImg.UseVariableBorders = true;
                    celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                    celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                    celdaImg.PaddingTop = 0f;
                    celdaImg.PaddingBottom = 0f;
                    celdaImg.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    celdaImg.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    tTitCuadro1.AddCell(celdaImg);

                    PdfPCell celdaImg1 = new PdfPCell((tTitIni));
                    celdaImg1.HorizontalAlignment = Element.ALIGN_CENTER;
                    celdaImg1.UseVariableBorders = true;
                    celdaImg1.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                    celdaImg1.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                    celdaImg1.PaddingTop = 0f;
                    celdaImg1.PaddingBottom = 0f;
                    celdaImg1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    celdaImg1.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    tTitCuadro1.AddCell(celdaImg1);

                    Doc.Add(tTitCuadro1);

                    PdfPTable tInfoBasica = new PdfPTable(4);
                    tInfoBasica.WidthPercentage = 90;
                    tInfoBasica.TotalWidth = page.Width - 80;
                    tInfoBasica.HorizontalAlignment = 1;
                    float[] widthsInfoBasica = new float[] { .3f, .4f, .3f, .4f };
                    tInfoBasica.SetWidths(widthsInfoBasica);

                    PdfPCell celd1 = new PdfPCell(new Phrase("Fecha: ", letraTabla));
                    celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd1);

                    PdfPCell celd2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["fecha_registro"].ToString(), letravalor));
                    celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd2.UseVariableBorders = true;
                    celd2.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    celd2.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd2);

                    PdfPCell celd1a = new PdfPCell(new Phrase(" ", letraTabla));
                    celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1a.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd1a);

                    PdfPCell celd2a = new PdfPCell(new Phrase(" ", letravalor));
                    celd2a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2a.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd2a);

                    PdfPCell celdVACIA = new PdfPCell(new Phrase("  \n", letravalor));
                    celdVACIA.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdVACIA.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdVACIA.Colspan = 4;
                    tInfoBasica.AddCell(celdVACIA);

                    PdfPCell celd3 = new PdfPCell(new Phrase("Número de Tarjeta: ", letraTabla));
                    celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd3);

                    PdfPCell celd4 = new PdfPCell(new Phrase(numeroTarjetaReal, letravalor));//--ds.Tables[0].Rows[0]["id_numero_tarjeta"].ToString()
                    celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd4.UseVariableBorders = true;
                    celd4.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd4);

                    PdfPCell celd5 = new PdfPCell(new Phrase("Nro. de avance de TC: ", letraTabla));
                    celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd5.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd5);

                    PdfPCell celd6 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["numero_autorizacion"].ToString(), letravalor));
                    celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd6);

                    PdfPCell celd7 = new PdfPCell(new Phrase("Tipo de tarjeta: ", letraTabla));
                    celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd7.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd7);

                    PdfPCell celd8 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["tipo_tarjeta"].ToString(), letravalor));
                    celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd8.UseVariableBorders = true;
                    celd8.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd8);

                    PdfPCell celd9 = new PdfPCell(new Phrase("Nro. de solicitud: ", letraTabla));
                    celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd9);

                    PdfPCell celd10 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["numero_autorizacion"].ToString(), letravalor));
                    celd10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd10);

                    PdfPCell celd11 = new PdfPCell(new Phrase("Modelo: ", letraTabla));
                    celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd11.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd11);

                    PdfPCell celd12 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["modelo"].ToString(), letravalor));
                    celd12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd12.UseVariableBorders = true;
                    celd12.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    celd12.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd12);

                    PdfPCell celd13 = new PdfPCell(new Phrase("Agencia: ", letraTabla));
                    celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd13.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd13);

                    PdfPCell celd14 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["descripcion_sucursal"].ToString(), letravalor));
                    celd14.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd14.UseVariableBorders = true;
                    celd14.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    celd14.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd14);

                    PdfPCell celdVACIA0 = new PdfPCell(new Phrase("  \n", letravalor));
                    celdVACIA0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdVACIA0.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdVACIA0.Colspan = 4;
                    tInfoBasica.AddCell(celdVACIA0);

                    PdfPCell celd15 = new PdfPCell(new Phrase("C.I.: ", letraTabla));
                    celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd15.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd15);

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        PdfPCell celd16 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString(), letravalor));
                        celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd16.UseVariableBorders = true;
                        celd16.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasica.AddCell(celd16);
                    }
                    else
                    {
                        PdfPCell celd16 = new PdfPCell(new Phrase(" ", letravalor));
                        celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd16.UseVariableBorders = true;
                        celd16.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasica.AddCell(celd16);
                    }

                    PdfPCell celd17 = new PdfPCell(new Phrase(" ", letraTabla));
                    celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd17.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd17);

                    PdfPCell celd18 = new PdfPCell(new Phrase("  ", letravalor));
                    celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd18.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd18);

                    PdfPCell celd19 = new PdfPCell(new Phrase("Socio: ", letraTabla));
                    celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd19.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd19);


                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        PdfPCell celd20 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["nombre_socio"].ToString(), letravalor));
                        celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd20.UseVariableBorders = true;
                        celd20.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasica.AddCell(celd20);
                    }
                    else
                    {
                        PdfPCell celd20 = new PdfPCell(new Phrase(" ", letravalor));
                        celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd20.UseVariableBorders = true;
                        celd20.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasica.AddCell(celd20);

                    }

                    PdfPCell celd21 = new PdfPCell(new Phrase(" ", letraTabla));
                    celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd21.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd21);

                    PdfPCell celd22 = new PdfPCell(new Phrase("  ", letravalor));
                    celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd22.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd22);

                    PdfPCell celd23 = new PdfPCell(new Phrase("Número de Cuenta: ", letraTabla));
                    celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd23.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd23);

                    PdfPCell celd24 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString(), letravalor));
                    celd24.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd24.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd24.UseVariableBorders = true;
                    celd24.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    celd24.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd24);

                    PdfPCell celd25 = new PdfPCell(new Phrase(" ", letraTabla));
                    celd25.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd25.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd25);

                    PdfPCell celd26 = new PdfPCell(new Phrase("  ", letravalor));
                    celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd26.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd26);

                    PdfPCell celdVACIA1 = new PdfPCell(new Phrase("  \n", letravalor));
                    celdVACIA1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdVACIA1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdVACIA1.Colspan = 4;
                    tInfoBasica.AddCell(celdVACIA1);

                    PdfPCell celd27 = new PdfPCell(new Phrase("Número de meses a diferir: ", letraTabla));
                    celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd27.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd27);

                    PdfPCell celd28 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["plazo"].ToString(), letravalor));
                    celd28.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd28.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd28.UseVariableBorders = true;
                    celd28.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd28);

                    PdfPCell celd29 = new PdfPCell(new Phrase("Tipo de avance: ", letraTabla));
                    celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd29.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd29);

                    PdfPCell celd30 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["forma_pago"].ToString(), letravalor));
                    celd30.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd30.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd30);

                    PdfPCell celd31 = new PdfPCell(new Phrase("Monto del avance: ", letraTabla));
                    celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd31.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd31);

                    PdfPCell celd32 = new PdfPCell(new Phrase("$" + Convert.ToDecimal(ds.Tables[0].Rows[0]["valor"].ToString()).ToString("###,##0.00"), letravalor));
                    celd32.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd32.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd32.UseVariableBorders = true;
                    celd32.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd32);

                    PdfPCell celd33 = new PdfPCell(new Phrase("Costo de avance: ", letraTabla));
                    celd33.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd33.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd33);

                    PdfPCell celd34 = new PdfPCell(new Phrase("$" + Convert.ToDouble(ds.Tables[0].Rows[0]["costo_avance"].ToString()).ToString("###,##0.00"), letravalor));
                    celd34.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd34.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd34.UseVariableBorders = true;
                    celd34.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    celd34.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd34);

                    PdfPCell celd35 = new PdfPCell(new Phrase("Forma de cobro: ", letraTabla));
                    celd35.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd35.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd35);

                    PdfPCell celd36 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["forma_cobro"].ToString(), letravalor));
                    celd36.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd36.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd36.UseVariableBorders = true;
                    celd36.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    celd36.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd36);

                    PdfPCell celd37 = new PdfPCell(new Phrase(" ", letraTabla));
                    celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd37.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd37);

                    PdfPCell celd38 = new PdfPCell(new Phrase(" ", letravalor));
                    celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd38.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd38);

                    PdfPCell celdVACIA2 = new PdfPCell(new Phrase("  \n", letravalor));
                    celdVACIA2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdVACIA2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdVACIA2.Colspan = 4;
                    tInfoBasica.AddCell(celdVACIA2);

                    PdfPCell celd39 = new PdfPCell(new Phrase("Por la Cooperativa\n\n\n", letraTabla));
                    celd39.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd39.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd39.Colspan = 2;
                    tInfoBasica.AddCell(celd39);

                    PdfPCell celd40 = new PdfPCell(new Phrase("Tarjeta habiente\n\n\n", letraTabla));
                    celd40.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd40.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd40.Colspan = 2;
                    tInfoBasica.AddCell(celd40);

                    PdfPCell celd41 = new PdfPCell(new Phrase("__________________________________\n\n"
                    + ds.Tables[0].Rows[0]["nombre_usuario"].ToString() + "\n"
                    + "Usuario que realiza el avance", letraTabla));
                    celd41.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd41.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd41.Colspan = 2;
                    tInfoBasica.AddCell(celd41);

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        PdfPCell celd42 = new PdfPCell(new Phrase("__________________________________\n\n"
                        + ds.Tables[0].Rows[0]["nombre_socio"].ToString() + "\n"
                        + "Socio", letraTabla));
                        celd42.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd42.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd42.Colspan = 2;
                        tInfoBasica.AddCell(celd42);
                    }
                    else
                    {
                        PdfPCell celd42 = new PdfPCell(new Phrase("__________________________________\n\n"
                        + "\n"
                        + "Socio", letraTabla));
                        celd42.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd42.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd42.Colspan = 2;
                        tInfoBasica.AddCell(celd42);
                    }

                    Doc.Add(tInfoBasica);

                    if (aux1 == 1)
                    {
                        iTextSharp.text.Image imagenPie = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\AvanDifBloc_pie.jpg");
                        imagenPie.BorderWidth = 0;
                        imagenPie.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                        imagenPie.UseVariableBorders = true;
                        imagenPie.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                        float percentage1 = 20.20f;
                        percentage1 = 100 / imagenPie.Width;
                        imagenPie.ScalePercent(percentage1 * 100);
                        imagenPie.ScaleAbsolute(592, 150);
                        imagenPie.SetAbsolutePosition(0, 430);
                        Doc.Add(imagenPie);

                        aux1 = 2;
                    }
                    else
                    {
                        iTextSharp.text.Image imagenPie3 = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\AvanDifBloc_pie.jpg");
                        imagenPie3.BorderWidth = 0;
                        imagenPie3.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                        imagenPie3.UseVariableBorders = true;
                        imagenPie3.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                        float percentage3 = 20.20f;
                        percentage3 = 100 / imagenPie3.Width;
                        imagenPie3.ScalePercent(percentage3 * 100);
                        imagenPie3.ScaleAbsolute(592, 150);
                        imagenPie3.SetAbsolutePosition(0, 0);
                        Doc.Add(imagenPie3);

                        aux1 = 1;
                        Doc.NewPage();
                    }
                }

                #region TABLA DE AMORTIZACION
                try
                {
                    string procentajeSolca = "0.5";
                    Decimal valorSolca = 0;

                    if (dsTab.Tables[0].Rows.Count != 0)
                    {
                        Doc.NewPage();

                        Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
                        Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.NORMAL);
                        Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);

                        PdfPTable tTabCab = new PdfPTable(1);
                        tTabCab.WidthPercentage = 100;
                        tTabCab.TotalWidth = page.Width - 90;
                        tTabCab.HorizontalAlignment = 0;
                        float[] widthsttTabCab = new float[] { .5f };
                        tTabCab.SetWidths(widthsttTabCab);

                        PdfPTable tTitCuadro1 = new PdfPTable(2);
                        tTitCuadro1.WidthPercentage = 100;
                        //tTitCuadro.TotalWidth = page.Width - 80;
                        tTitCuadro1.HorizontalAlignment = 0;
                        float[] widthstTitCuadro1 = new float[] { .2f, .5f };
                        tTitCuadro1.SetWidths(widthstTitCuadro1);
                        if (i == 1 || aux1 == 2)
                            tTitCuadro1.SpacingBefore = 130;

                        iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\AvanDifBloc_cab.jpg");
                        imagen.BorderWidth = 0;
                        imagen.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
                        imagen.UseVariableBorders = true;
                        imagen.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                        float percentage = 0.0f;
                        percentage = 100 / imagen.Width;
                        imagen.ScalePercent(percentage * 100);
                        imagen.ScaleAbsolute(130, 40);

                        PdfPCell celd = new PdfPCell(new Phrase("TABLA DE AMORTIZACIÓN DIFERIDO TARJETA DE CRÉDITO", letravalorTot));
                        celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd.HorizontalAlignment = Element.ALIGN_CENTER;
                        tTabCab.AddCell(celd);

                        PdfPCell celdaImg = new PdfPCell((imagen));
                        celdaImg.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celdaImg.UseVariableBorders = true;
                        celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                        celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                        celdaImg.PaddingTop = 0f;
                        celdaImg.PaddingBottom = 0f;
                        celdaImg.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                        celdaImg.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                        tTitCuadro1.AddCell(celdaImg);

                        PdfPCell celdaImg1 = new PdfPCell((tTabCab));
                        celdaImg1.HorizontalAlignment = Element.ALIGN_CENTER;
                        celdaImg1.UseVariableBorders = true;
                        celdaImg1.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                        celdaImg1.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                        celdaImg1.PaddingTop = 0f;
                        celdaImg1.PaddingBottom = 0f;
                        celdaImg1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                        celdaImg1.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                        tTitCuadro1.AddCell(celdaImg1);

                        Doc.Add(tTitCuadro1);
                        //---

                        //---
                        PdfPTable tInfoBasica = new PdfPTable(4);
                        tInfoBasica.WidthPercentage = 90;
                        tInfoBasica.TotalWidth = page.Width - 90;
                        tInfoBasica.HorizontalAlignment = 1;
                        float[] widthsInfoBasica = new float[] { .3f, .4f, .3f, .4f };
                        tInfoBasica.SetWidths(widthsInfoBasica);
                        //---

                        //---
                        PdfPCell celd1 = new PdfPCell(new Phrase("Fecha: ", letraTabla));
                        celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd1);

                        PdfPCell celd2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["fecha_registro"].ToString(), letravalor));
                        celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd2.UseVariableBorders = true;
                        celd2.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        celd2.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasica.AddCell(celd2);

                        PdfPCell celd1a = new PdfPCell(new Phrase(" ", letraTabla));
                        celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1a.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd1a);

                        PdfPCell celd2a = new PdfPCell(new Phrase(" ", letravalor));
                        celd2a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd2a.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoBasica.AddCell(celd2a);
                        //---

                        //---
                        PdfPCell celdVACIA = new PdfPCell(new Phrase("  \n", letravalor));
                        celdVACIA.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdVACIA.HorizontalAlignment = Element.ALIGN_LEFT;
                        celdVACIA.Colspan = 4;
                        tInfoBasica.AddCell(celdVACIA);
                        //---

                        //---
                        PdfPCell celd3 = new PdfPCell(new Phrase("Número de Tarjeta: ", letraTabla));
                        celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd3.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd3);

                        PdfPCell celd4 = new PdfPCell(new Phrase(numeroTarjetaReal, letravalor));//--ds.Tables[0].Rows[0]["id_numero_tarjeta"].ToString()
                        celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd4.UseVariableBorders = true;
                        celd4.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasica.AddCell(celd4);

                        PdfPCell celd5 = new PdfPCell(new Phrase("Nro. de avance de TC: ", letraTabla));
                        celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd5.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd5);

                        PdfPCell celd6 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["numero_autorizacion"].ToString(), letravalor));
                        celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoBasica.AddCell(celd6);
                        //--

                        //--
                        PdfPCell celd7 = new PdfPCell(new Phrase("Tipo de tarjeta: ", letraTabla));
                        celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd7.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd7);

                        PdfPCell celd8 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["tipo_tarjeta"].ToString(), letravalor));
                        celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd8.UseVariableBorders = true;
                        celd8.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasica.AddCell(celd8);

                        PdfPCell celd9 = new PdfPCell(new Phrase("Nro. de solicitud: ", letraTabla));
                        celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd9.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd9);

                        PdfPCell celd10 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["numero_autorizacion"].ToString(), letravalor));
                        celd10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoBasica.AddCell(celd10);
                        //---

                        //---
                        PdfPCell celd11 = new PdfPCell(new Phrase("Modelo: ", letraTabla));
                        celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd11.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd11);

                        PdfPCell celd12 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["modelo"].ToString(), letravalor));
                        celd12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd12.UseVariableBorders = true;
                        celd12.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        celd12.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasica.AddCell(celd12);

                        PdfPCell celd13 = new PdfPCell(new Phrase("Agencia: ", letraTabla));
                        celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd13.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd13);

                        PdfPCell celd14 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["descripcion_sucursal"].ToString(), letravalor));
                        celd14.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd14.UseVariableBorders = true;
                        celd14.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        celd14.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasica.AddCell(celd14);
                        //--

                        //--
                        PdfPCell celdVACIA0 = new PdfPCell(new Phrase("  \n", letravalor));
                        celdVACIA0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdVACIA0.HorizontalAlignment = Element.ALIGN_LEFT;
                        celdVACIA0.Colspan = 4;
                        tInfoBasica.AddCell(celdVACIA0);
                        //--

                        //--
                        PdfPCell celd15 = new PdfPCell(new Phrase("Identificación: ", letraTabla));
                        celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd15.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd15);

                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            PdfPCell celd16 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["mcli_numero_id"].ToString(), letravalor));
                            celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd16.UseVariableBorders = true;
                            celd16.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                            tInfoBasica.AddCell(celd16);
                        }
                        else
                        {
                            PdfPCell celd16 = new PdfPCell(new Phrase(" ", letravalor));
                            celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd16.UseVariableBorders = true;
                            celd16.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                            tInfoBasica.AddCell(celd16);
                        }

                        PdfPCell celd17 = new PdfPCell(new Phrase(" ", letraTabla));
                        celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd17.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd17);

                        PdfPCell celd18 = new PdfPCell(new Phrase("  ", letravalor));
                        celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd18.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoBasica.AddCell(celd18);
                        //---

                        //---
                        PdfPCell celd19 = new PdfPCell(new Phrase("Socio: ", letraTabla));
                        celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd19.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd19);

                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            PdfPCell celd20 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["nombre_socio"].ToString(), letravalor));
                            celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd20.UseVariableBorders = true;
                            celd20.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                            celd20.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                            tInfoBasica.AddCell(celd20);
                        }
                        else
                        {
                            PdfPCell celd20 = new PdfPCell(new Phrase(" ", letravalor));
                            celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd20.UseVariableBorders = true;
                            celd20.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                            celd20.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                            tInfoBasica.AddCell(celd20);

                        }

                        PdfPCell celd21 = new PdfPCell(new Phrase(" ", letraTabla));
                        celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd21.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd21);

                        PdfPCell celd22 = new PdfPCell(new Phrase("  ", letravalor));
                        celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd22.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoBasica.AddCell(celd22);

                        PdfPCell celdVACIA1 = new PdfPCell(new Phrase("  \n", letravalor));
                        celdVACIA1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdVACIA1.HorizontalAlignment = Element.ALIGN_LEFT;
                        celdVACIA1.Colspan = 4;
                        tInfoBasica.AddCell(celdVACIA1);
                        //---

                        //Tasa Nominal
                        PdfPCell celd32a = new PdfPCell(new Phrase("Tasa de Interés Nominal: ", letraTabla));
                        celd32a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd32a.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd32a);

                        PdfPCell celd32b = new PdfPCell(new Phrase(Convert.ToDouble(ds.Tables[0].Rows[0]["tasa_nominal"].ToString()).ToString("#0.00") + "%", letravalor));
                        celd32b.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd32b.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd32b.UseVariableBorders = true;
                        celd32b.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasica.AddCell(celd32b);

                        PdfPCell celd33a = new PdfPCell(new Phrase(" ", letraTabla));
                        celd33a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd33a.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd33a);

                        PdfPCell celd34a = new PdfPCell(new Phrase(" ", letravalor));
                        celd34a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd34a.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoBasica.AddCell(celd34a);

                        //---
                        PdfPCell celd31 = new PdfPCell(new Phrase("Monto del diferido: ", letraTabla));
                        celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd31.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd31);

                        PdfPCell celd32 = new PdfPCell(new Phrase("$" + Convert.ToDecimal(ds.Tables[0].Rows[0]["valor"].ToString()).ToString("###,##0.00"), letravalor));
                        celd32.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd32.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd32.UseVariableBorders = true;
                        celd32.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasica.AddCell(celd32);

                        PdfPCell celd33 = new PdfPCell(new Phrase(" ", letraTabla));
                        celd33.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd33.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd33);

                        PdfPCell celd34 = new PdfPCell(new Phrase(" ", letravalor));
                        celd34.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd34.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoBasica.AddCell(celd34);
                        //---

                        //---
                        PdfPCell celd35 = new PdfPCell(new Phrase("Cuotas: ", letraTabla));
                        celd35.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd35.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd35);

                        PdfPCell celd36 = new PdfPCell(new Phrase(dsTab.Tables[0].Rows[dsTab.Tables[0].Rows.Count - 1]["num_cuota"].ToString(), letravalor));
                        celd36.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd36.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd36.UseVariableBorders = true;
                        celd36.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasica.AddCell(celd36);

                        PdfPCell celd37 = new PdfPCell(new Phrase(" ", letraTabla));
                        celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd37.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd37);

                        PdfPCell celd38 = new PdfPCell(new Phrase(" ", letravalor));
                        celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd38.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoBasica.AddCell(celd38);
                        //---

                        //---
                        PdfPCell celd39 = new PdfPCell(new Phrase("Valor de la cuota: ", letraTabla));
                        celd39.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd39.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd39);

                        PdfPCell celd40 = new PdfPCell(new Phrase("$" + Convert.ToDouble(dsTab.Tables[0].Rows[0]["valor_cuota"].ToString()).ToString("###,##0.00"), letravalor));
                        celd40.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd40.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd40.UseVariableBorders = true;
                        celd40.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasica.AddCell(celd40);

                        PdfPCell celd41 = new PdfPCell(new Phrase(" ", letraTabla));
                        celd41.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd41.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd41);

                        PdfPCell celd42 = new PdfPCell(new Phrase(" ", letravalor));
                        celd42.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd42.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoBasica.AddCell(celd42);
                        //---

                        //---
                        PdfPCell celd43 = new PdfPCell(new Phrase("Valor Solca: ", letraTabla));
                        celd43.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd43.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd43);

                        //valorSolca = (Convert.ToDecimal(procentajeSolca) / 100) * Convert.ToDecimal(ds.Tables[0].Rows[0]["valor"].ToString());
                        valorSolca = Convert.ToDecimal(ds.Tables[0].Rows[0]["valor_solca"].ToString());

                        PdfPCell celd44 = new PdfPCell(new Phrase("$" + valorSolca.ToString("##,###0.00"), letravalor));
                        celd44.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd44.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd44.UseVariableBorders = true;
                        celd44.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        celd44.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasica.AddCell(celd44);

                        PdfPCell celd45 = new PdfPCell(new Phrase(" ", letraTabla));
                        celd45.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd45.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasica.AddCell(celd45);

                        PdfPCell celd46 = new PdfPCell(new Phrase(" ", letravalor));
                        celd46.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd46.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoBasica.AddCell(celd46);

                        Doc.Add(tInfoBasica);

                        //---TABLA DE AMORTIZACION
                        Font letraTab = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.WHITE);

                        PdfPTable tCabDet = new PdfPTable(6);
                        tCabDet.WidthPercentage = 90;
                        tCabDet.TotalWidth = page.Width - 90;
                        tCabDet.HorizontalAlignment = 1;
                        float[] widthstCabDet = new float[] { .05f, .1f, .1f, .1f, .1f, .1f };
                        tCabDet.SetWidths(widthstCabDet);
                        tCabDet.SpacingBefore = 20;

                        PdfPCell celd47 = new PdfPCell(new Phrase("NRO.", letraTab));
                        celd47.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celd47.BackgroundColor = new BaseColor(125, 126, 127);
                        celd47.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabDet.AddCell(celd47);

                        PdfPCell celd48 = new PdfPCell(new Phrase("VALOR CUOTA", letraTab));
                        celd48.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celd48.BackgroundColor = new BaseColor(125, 126, 127);
                        celd48.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabDet.AddCell(celd48);

                        PdfPCell celd49 = new PdfPCell(new Phrase("INTERÉS", letraTab));
                        celd49.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celd49.BackgroundColor = new BaseColor(125, 126, 127);
                        celd49.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabDet.AddCell(celd49);

                        PdfPCell celd50 = new PdfPCell(new Phrase("CAPITAL", letraTab));
                        celd50.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celd50.BackgroundColor = new BaseColor(125, 126, 127);
                        celd50.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabDet.AddCell(celd50);

                        PdfPCell celd51 = new PdfPCell(new Phrase("SALDO", letraTab));
                        celd51.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celd51.BackgroundColor = new BaseColor(125, 126, 127);
                        celd51.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabDet.AddCell(celd51);

                        PdfPCell celd51a = new PdfPCell(new Phrase("FECHA PAGO", letraTab));
                        celd51a.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celd51a.BackgroundColor = new BaseColor(125, 126, 127);
                        celd51a.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabDet.AddCell(celd51a);
                        //---

                        //---
                        for (int j = 0; j < dsTab.Tables[0].Rows.Count; j++)
                        {
                            PdfPCell celd52 = new PdfPCell(new Phrase(dsTab.Tables[0].Rows[j]["NUM_CUOTA"].ToString(), letravalor));
                            celd52.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celd52.HorizontalAlignment = Element.ALIGN_CENTER;
                            tCabDet.AddCell(celd52);

                            PdfPCell celd53 = new PdfPCell(new Phrase(Convert.ToDouble(dsTab.Tables[0].Rows[j]["VALOR_CUOTA"].ToString()).ToString("###,##0.00"), letravalor));
                            celd53.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celd53.HorizontalAlignment = Element.ALIGN_CENTER;
                            tCabDet.AddCell(celd53);

                            PdfPCell celd54 = new PdfPCell(new Phrase(Convert.ToDouble(dsTab.Tables[0].Rows[j]["INTERES"].ToString()).ToString("###,##0.00"), letravalor));
                            celd54.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celd54.HorizontalAlignment = Element.ALIGN_CENTER;
                            tCabDet.AddCell(celd54);

                            PdfPCell celd55 = new PdfPCell(new Phrase(Convert.ToDouble(dsTab.Tables[0].Rows[j]["CAPITAL"].ToString()).ToString("###,##0.00"), letravalor));
                            celd55.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celd55.HorizontalAlignment = Element.ALIGN_CENTER;
                            tCabDet.AddCell(celd55);

                            PdfPCell celd56 = new PdfPCell(new Phrase(Convert.ToDouble(dsTab.Tables[0].Rows[j]["SALDO"].ToString()).ToString("###,##0.00"), letravalor));
                            celd56.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celd56.HorizontalAlignment = Element.ALIGN_CENTER;
                            tCabDet.AddCell(celd56);

                            if (dsTab.Tables[0].Rows[j]["FECHA_PAGO"].ToString().Length > 6)
                            {
                                PdfPCell celd57 = new PdfPCell(new Phrase(Convert.ToDateTime(dsTab.Tables[0].Rows[j]["FECHA_PAGO"].ToString()).ToString("dd/MM/yyyy"), letravalor));
                                celd57.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celd57.HorizontalAlignment = Element.ALIGN_CENTER;
                                tCabDet.AddCell(celd57);
                            }
                            else
                            {
                                PdfPCell celd57 = new PdfPCell(new Phrase("", letravalor));
                                celd57.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celd57.HorizontalAlignment = Element.ALIGN_CENTER;
                                tCabDet.AddCell(celd57);
                            }
                        }

                        Doc.Add(tCabDet);
                    }
                }
                catch (Exception ex)
                {
                    sEtiqueta = "Exception : IMPRESION PDF TABLA AMORTIZACIÓN";
                    sMensajeError = "" + ex;
                    return;
                }
                #endregion
            }

            System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new StringReader(html));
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
            sEtiqueta = "Exception : IMPRESION PDF";
            sMensajeError = "" + ex;
        }
    }

    #region TABLA DE AMORTIZACION
    private void tablaAmortizacion(string cedulaSocio, string numeroAutorizacion, out string rutaArchvio, out string mensajeError, out string etiqueta)
    {
        string sError, Respuestas, numeroTarjetaReal, sPVError;

        etiqueta = "";
        mensajeError = "";
        rutaArchvio = "";

        try
        {
            string procentajeSolca = "0.5";
            Decimal valorSolca = 0;

            DataSet ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).listaAvancesTarjetas("NA", "-1",
                                                                                                       ((objUsario)Session["usuarios"]).SCodigoUser, numeroAutorizacion,
                                                                                                       "01/01/1900", "01/01/1900", out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    etiqueta = "MENSAJE_BD : DATOS IMPRESION";
                    mensajeError = sPVError;
                    return;
                }
            }
            else
            {
                etiqueta = "ERROR : DATOS IMPRESION";
                mensajeError = sError;
                return;
            }

            if (ds.Tables[0].Rows.Count == 0)
            {
                etiqueta = "MENSAJE : TABLA AMORTIZACION";
                mensajeError = "No existe información con el número de autorización seleccionado: " + numeroAutorizacion;
                return;
            }


            DataSet dsTab = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarDatosSql("select * from tc_tabla_amortizacion where numero_autorizacion = " + numeroAutorizacion + " order by num_cuota", out sError));
            if (sError.Length != 0)
            {
                etiqueta = "ERROR : DATOS TABLA AMORTIZACIÓN";
                mensajeError = sError;
                return;
            }

            if (dsTab.Tables[0].Rows.Count == 0)
            {
                etiqueta = "MENSAJE : DETALLE TABLA AMORTIZACION";
                mensajeError = "No existe detalle de la tabla de amortización: " + numeroAutorizacion;
                return;
            }

            string fic = r.pathTemp + @"temp\TablaAmortizacion_" + DateTime.Now.Ticks + ".pdf";

            rutaArchvio = fic;

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            iTextSharp.text.Document Doc = new iTextSharp.text.Document();

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            // writer.PageEvent = new PDFFooter();
            Doc.SetMargins(02, 02, 10, 10);
            Doc.Open();

            PdfContentByte cb = writer.DirectContent;

            if (dsTab.Tables[0].Rows.Count != 0)
            {
                (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_avance_tarjeta.php?wsdl", lblUsuario.Text, lblContrasena.Text, "ConsultaTarjetasActivas", "cedula", cedulaSocio, out Respuestas, out mensajeError, out etiqueta);
                if (mensajeError.Length == 0)
                {
                    int iposY = 0;
                    int iposX = 0;

                    iposX = Respuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                    iposY = Respuestas.IndexOf("</return>");

                    Respuestas = Respuestas.Substring(iposX, iposY - iposX);

                    char[] delimiterChars = { '/' };
                    string[] words = Respuestas.Split(delimiterChars);

                    char[] sChars = { '|' };
                    string[] sCharsVerificar = words[0].Split(sChars);

                    if (sCharsVerificar.Length != 1)
                    {
                        string[] wordsChars = words[0].Split(sChars);
                        numeroTarjetaReal = wordsChars[1];
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(Respuestas);

                        etiqueta = "MENSAJE WS";
                        mensajeError = Respuestas;
                        return;
                    }
                }
                else
                {
                    return;
                }

                Doc.NewPage();

                Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
                Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.NORMAL);
                Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);

                PdfPTable tTabCab = new PdfPTable(1);
                tTabCab.WidthPercentage = 100;
                tTabCab.TotalWidth = page.Width - 90;
                tTabCab.HorizontalAlignment = 0;
                float[] widthsttTabCab = new float[] { .5f };
                tTabCab.SetWidths(widthsttTabCab);

                PdfPTable tTitCuadro1 = new PdfPTable(2);
                tTitCuadro1.WidthPercentage = 100;
                tTitCuadro1.HorizontalAlignment = 0;
                float[] widthstTitCuadro1 = new float[] { .2f, .5f };
                tTitCuadro1.SetWidths(widthstTitCuadro1);
                tTitCuadro1.SpacingBefore = 130;

                iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\AvanDifBloc_cab.jpg");
                imagen.BorderWidth = 0;
                imagen.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
                imagen.UseVariableBorders = true;
                imagen.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                float percentage = 0.0f;
                percentage = 100 / imagen.Width;
                imagen.ScalePercent(percentage * 100);
                imagen.ScaleAbsolute(130, 40);

                PdfPCell celd = new PdfPCell(new Phrase("TABLA DE AMORTIZACIÓN DIFERIDO TARJETA DE CRÉDITO", letravalorTot));
                celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd.HorizontalAlignment = Element.ALIGN_CENTER;
                tTabCab.AddCell(celd);

                PdfPCell celdaImg = new PdfPCell((imagen));
                celdaImg.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdaImg.UseVariableBorders = true;
                celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                celdaImg.PaddingTop = 0f;
                celdaImg.PaddingBottom = 0f;
                celdaImg.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                celdaImg.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                tTitCuadro1.AddCell(celdaImg);

                PdfPCell celdaImg1 = new PdfPCell((tTabCab));
                celdaImg1.HorizontalAlignment = Element.ALIGN_CENTER;
                celdaImg1.UseVariableBorders = true;
                celdaImg1.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                celdaImg1.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                celdaImg1.PaddingTop = 0f;
                celdaImg1.PaddingBottom = 0f;
                celdaImg1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                celdaImg1.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                tTitCuadro1.AddCell(celdaImg1);

                Doc.Add(tTitCuadro1);
                //---

                //---
                PdfPTable tInfoBasica = new PdfPTable(4);
                tInfoBasica.WidthPercentage = 90;
                tInfoBasica.TotalWidth = page.Width - 90;
                tInfoBasica.HorizontalAlignment = 1;
                float[] widthsInfoBasica = new float[] { .3f, .4f, .3f, .4f };
                tInfoBasica.SetWidths(widthsInfoBasica);
                //---

                //---
                PdfPCell celd1 = new PdfPCell(new Phrase("Fecha: ", letraTabla));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd1);

                PdfPCell celd2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["fecha_registro"].ToString(), letravalor));
                celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                celd2.UseVariableBorders = true;
                celd2.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                celd2.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd2);

                PdfPCell celd1a = new PdfPCell(new Phrase(" ", letraTabla));
                celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1a.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd1a);

                PdfPCell celd2a = new PdfPCell(new Phrase(" ", letravalor));
                celd2a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2a.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd2a);
                //---

                //---
                PdfPCell celdVACIA = new PdfPCell(new Phrase("  \n", letravalor));
                celdVACIA.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdVACIA.HorizontalAlignment = Element.ALIGN_LEFT;
                celdVACIA.Colspan = 4;
                tInfoBasica.AddCell(celdVACIA);
                //---

                //---
                PdfPCell celd3 = new PdfPCell(new Phrase("Número de Tarjeta: ", letraTabla));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd3);

                PdfPCell celd4 = new PdfPCell(new Phrase(numeroTarjetaReal, letravalor));//-- ds.Tables[0].Rows[0]["id_numero_tarjeta"].ToString()
                celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                celd4.UseVariableBorders = true;
                celd4.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd4);

                PdfPCell celd5 = new PdfPCell(new Phrase("Nro. de avance de TC: ", letraTabla));
                celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd5);

                PdfPCell celd6 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["numero_autorizacion"].ToString(), letravalor));
                celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd6);
                //--

                //--
                PdfPCell celd7 = new PdfPCell(new Phrase("Tipo de tarjeta: ", letraTabla));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["tipo_tarjeta"].ToString(), letravalor));
                celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                celd8.UseVariableBorders = true;
                celd8.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd8);

                PdfPCell celd9 = new PdfPCell(new Phrase("Nro. de solicitud: ", letraTabla));
                celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd9);

                PdfPCell celd10 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["numero_autorizacion"].ToString(), letravalor));
                celd10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd10);
                //---

                //---
                PdfPCell celd11 = new PdfPCell(new Phrase("Modelo: ", letraTabla));
                celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd11);

                PdfPCell celd12 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["modelo"].ToString(), letravalor));
                celd12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                celd12.UseVariableBorders = true;
                celd12.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                celd12.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd12);

                PdfPCell celd13 = new PdfPCell(new Phrase("Agencia: ", letraTabla));
                celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd13.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd13);

                PdfPCell celd14 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["descripcion_sucursal"].ToString(), letravalor));
                celd14.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                celd14.UseVariableBorders = true;
                celd14.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                celd14.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd14);
                //--

                //--
                PdfPCell celdVACIA0 = new PdfPCell(new Phrase("  \n", letravalor));
                celdVACIA0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdVACIA0.HorizontalAlignment = Element.ALIGN_LEFT;
                celdVACIA0.Colspan = 4;
                tInfoBasica.AddCell(celdVACIA0);
                //--

                //--
                PdfPCell celd15 = new PdfPCell(new Phrase("Identificación: ", letraTabla));
                celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd15.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd15);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    PdfPCell celd16 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["mcli_numero_id"].ToString(), letravalor));
                    celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd16.UseVariableBorders = true;
                    celd16.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd16);
                }
                else
                {
                    PdfPCell celd16 = new PdfPCell(new Phrase(" ", letravalor));
                    celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd16.UseVariableBorders = true;
                    celd16.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd16);
                }

                PdfPCell celd17 = new PdfPCell(new Phrase(" ", letraTabla));
                celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd17.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd17);

                PdfPCell celd18 = new PdfPCell(new Phrase("  ", letravalor));
                celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd18.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd18);
                //---

                //---
                PdfPCell celd19 = new PdfPCell(new Phrase("Socio: ", letraTabla));
                celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd19.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd19);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    PdfPCell celd20 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["nombre_socio"].ToString(), letravalor));
                    celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd20.UseVariableBorders = true;
                    celd20.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    celd20.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd20);
                }
                else
                {
                    PdfPCell celd20 = new PdfPCell(new Phrase(" ", letravalor));
                    celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd20.UseVariableBorders = true;
                    celd20.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    celd20.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd20);

                }

                PdfPCell celd21 = new PdfPCell(new Phrase(" ", letraTabla));
                celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd21.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd21);

                PdfPCell celd22 = new PdfPCell(new Phrase("  ", letravalor));
                celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd22.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd22);

                PdfPCell celdVACIA1 = new PdfPCell(new Phrase("  \n", letravalor));
                celdVACIA1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdVACIA1.HorizontalAlignment = Element.ALIGN_LEFT;
                celdVACIA1.Colspan = 4;
                tInfoBasica.AddCell(celdVACIA1);
                //---

                //---
                PdfPCell celd31 = new PdfPCell(new Phrase("Monto del diferido: ", letraTabla));
                celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd31.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd31);

                PdfPCell celd32 = new PdfPCell(new Phrase("$" + Convert.ToDecimal(ds.Tables[0].Rows[0]["valor"].ToString()).ToString("#####0.00"), letravalor));
                celd32.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd32.HorizontalAlignment = Element.ALIGN_LEFT;
                celd32.UseVariableBorders = true;
                celd32.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd32);

                PdfPCell celd33 = new PdfPCell(new Phrase(" ", letraTabla));
                celd33.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd33.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd33);

                PdfPCell celd34 = new PdfPCell(new Phrase(" ", letravalor));
                celd34.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd34.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd34);
                //---

                //---
                PdfPCell celd35 = new PdfPCell(new Phrase("Cuotas: ", letraTabla));
                celd35.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd35.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd35);

                PdfPCell celd36 = new PdfPCell(new Phrase(dsTab.Tables[0].Rows[dsTab.Tables[0].Rows.Count - 1]["num_cuota"].ToString(), letravalor));
                celd36.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd36.HorizontalAlignment = Element.ALIGN_LEFT;
                celd36.UseVariableBorders = true;
                celd36.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd36);

                PdfPCell celd37 = new PdfPCell(new Phrase(" ", letraTabla));
                celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd37.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd37);

                PdfPCell celd38 = new PdfPCell(new Phrase(" ", letravalor));
                celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd38.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd38);
                //---

                //---
                PdfPCell celd39 = new PdfPCell(new Phrase("Valor de la cuota: ", letraTabla));
                celd39.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd39.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd39);

                PdfPCell celd40 = new PdfPCell(new Phrase("$" + dsTab.Tables[0].Rows[0]["valor_cuota"].ToString(), letravalor));
                celd40.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd40.HorizontalAlignment = Element.ALIGN_LEFT;
                celd40.UseVariableBorders = true;
                celd40.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd40);

                PdfPCell celd41 = new PdfPCell(new Phrase(" ", letraTabla));
                celd41.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd41.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd41);

                PdfPCell celd42 = new PdfPCell(new Phrase(" ", letravalor));
                celd42.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd42.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd42);
                //---

                //---
                PdfPCell celd43 = new PdfPCell(new Phrase("Valor Solca: ", letraTabla));
                celd43.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd43.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd43);

                valorSolca = (Convert.ToDecimal(procentajeSolca) / 100) * Convert.ToDecimal(ds.Tables[0].Rows[0]["valor"].ToString());

                PdfPCell celd44 = new PdfPCell(new Phrase("$" + valorSolca.ToString("###,##0.00"), letravalor));
                celd44.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd44.HorizontalAlignment = Element.ALIGN_LEFT;
                celd44.UseVariableBorders = true;
                celd44.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                celd44.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd44);

                PdfPCell celd45 = new PdfPCell(new Phrase(" ", letraTabla));
                celd45.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd45.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd45);

                PdfPCell celd46 = new PdfPCell(new Phrase(" ", letravalor));
                celd46.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd46.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd46);

                PdfPCell celd46a = new PdfPCell(new Phrase("Tasa de Interés Nominal: ", letraTabla));
                celd46a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd46a.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd46a);

                PdfPCell celd46b = new PdfPCell(new Phrase(Convert.ToDouble(ds.Tables[0].Rows[0]["tasa_nominal"].ToString()).ToString("##0.00") + "%", letravalor));
                celd46b.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd46b.HorizontalAlignment = Element.ALIGN_LEFT;
                celd46b.UseVariableBorders = true;
                celd46b.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                celd46b.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd46b);

                PdfPCell celd46c = new PdfPCell(new Phrase(" ", letraTabla));
                celd46c.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd46c.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd46c);

                PdfPCell celd46d = new PdfPCell(new Phrase(" ", letravalor));
                celd46d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd46d.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd46d);

                Doc.Add(tInfoBasica);

                //---TABLA DE AMORTIZACION
                Font letraTab = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.WHITE);

                PdfPTable tCabDet = new PdfPTable(5);
                tCabDet.WidthPercentage = 90;
                tCabDet.TotalWidth = page.Width - 90;
                tCabDet.HorizontalAlignment = 1;
                float[] widthstCabDet = new float[] { .05f, .1f, .1f, .1f, .1f };
                tCabDet.SetWidths(widthstCabDet);
                tCabDet.SpacingBefore = 20;

                PdfPCell celd47 = new PdfPCell(new Phrase("NRO.", letraTab));
                celd47.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd47.BackgroundColor = new BaseColor(125, 126, 127);
                celd47.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabDet.AddCell(celd47);

                PdfPCell celd48 = new PdfPCell(new Phrase("VALOR CUOTA", letraTab));
                celd48.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd48.BackgroundColor = new BaseColor(125, 126, 127);
                celd48.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabDet.AddCell(celd48);

                PdfPCell celd49 = new PdfPCell(new Phrase("INTERÉS", letraTab));
                celd49.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd49.BackgroundColor = new BaseColor(125, 126, 127);
                celd49.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabDet.AddCell(celd49);

                PdfPCell celd50 = new PdfPCell(new Phrase("CAPITAL", letraTab));
                celd50.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd50.BackgroundColor = new BaseColor(125, 126, 127);
                celd50.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabDet.AddCell(celd50);

                PdfPCell celd51 = new PdfPCell(new Phrase("SALDO", letraTab));
                celd51.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd51.BackgroundColor = new BaseColor(125, 126, 127);
                celd51.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabDet.AddCell(celd51);
                //---

                //---
                for (int j = 0; j < dsTab.Tables[0].Rows.Count; j++)
                {
                    PdfPCell celd52 = new PdfPCell(new Phrase(dsTab.Tables[0].Rows[j]["NUM_CUOTA"].ToString(), letravalor));
                    celd52.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd52.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabDet.AddCell(celd52);

                    PdfPCell celd53 = new PdfPCell(new Phrase(Convert.ToDouble(dsTab.Tables[0].Rows[j]["VALOR_CUOTA"].ToString()).ToString("###,##0.00"), letravalor));
                    celd53.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd53.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabDet.AddCell(celd53);

                    PdfPCell celd54 = new PdfPCell(new Phrase(Convert.ToDouble(dsTab.Tables[0].Rows[j]["INTERES"].ToString()).ToString("###,##0.00"), letravalor));
                    celd54.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd54.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabDet.AddCell(celd54);

                    PdfPCell celd55 = new PdfPCell(new Phrase(Convert.ToDouble(dsTab.Tables[0].Rows[j]["CAPITAL"].ToString()).ToString("###,##0.00"), letravalor));
                    celd55.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd55.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabDet.AddCell(celd55);

                    PdfPCell celd56 = new PdfPCell(new Phrase(Convert.ToDouble(dsTab.Tables[0].Rows[j]["SALDO"].ToString()).ToString("###,##0.00"), letravalor));
                    celd56.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd56.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabDet.AddCell(celd56);
                }

                Doc.Add(tCabDet);
                Doc.Close();
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception : IMPRESION PDF TABLA AMORTIZACIÓN";
            mensajeError = "" + ex;
        }
    }
    #endregion

    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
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
            string txtFilePath = @"c:\tmpo\AvancesTarjeta_" + sIP + ".txt";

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
        string fic = @"c:\tmpo\AvancesTarjeta_" + sIP + ".txt";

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

        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val() + '&id=" + sIP + "');</script>", false);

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
                ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).listaAvancesTarjetas("NA", "-1",
                                                                                                       ((objUsario)Session["usuarios"]).SCodigoUser, dt.Rows[j]["numero_autorizacion"].ToString(),
                                                                                                       "01/01/1900", "01/01/1900", out sPV_Error, out sError));
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length != 0)
                    {
                        sEtiqueta = "MENSAJE_BD : DATOS IMPRESION";
                        sMensajeError = sPV_Error;
                        return;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : DATOS IMPRESION";
                    sMensajeError = sError;
                    return;
                }

                s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);//elije recibo en TMU
                L.Add(s);

                s = ("     COOPERATIVA DE AHORRO Y CREDITO " + obj.SNomEmp);
                L.Add(s);

                s = ("  Comprobante de Avances de Tarjeta credito MASTERCARD");
                L.Add(s);

                s = (" Nro. Comprobante:  " + ds.Tables[0].Rows[0]["numero_autorizacion"].ToString());
                L.Add(s);
                s = (" Fecha : " + ds.Tables[0].Rows[0]["fecha_registro"].ToString());
                L.Add(s);
                s = (" Agencia : " + ds.Tables[0].Rows[0]["descripcion_sucursal"].ToString());
                L.Add(s);

                s = (" ");
                L.Add(s);

                s = (" Nro. Tarjeta : " + ds.Tables[0].Rows[0]["id_numero_tarjeta"].ToString());
                L.Add(s);
                s = (" Tipo de tarjeta : " + ds.Tables[0].Rows[0]["tipo_tarjeta"].ToString());
                L.Add(s);
                s = (" Modelo : " + ds.Tables[0].Rows[0]["modelo"].ToString());
                L.Add(s);

                s = (" ");
                L.Add(s);

                s = (" C.I : " + ds.Tables[0].Rows[0]["mcli_numero_id"].ToString());
                L.Add(s);
                s = (" Socio : " + ds.Tables[0].Rows[0]["nombre_socio"].ToString());
                L.Add(s);
                s = (" Cuenta : " + ds.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString());
                L.Add(s);

                s = (" ");
                L.Add(s);

                s = (" Numero de meses a diferir: " + ds.Tables[0].Rows[0]["plazo"].ToString());
                L.Add(s);
                s = (" Monto del avance: " + ds.Tables[0].Rows[0]["valor"].ToString());
                L.Add(s);

                if (ds.Tables[0].Rows[0]["forma_pago"].ToString() == "DIFERIDO")
                {
                    s = (" Plazo: " + "MESES");
                    L.Add(s);

                    s = (" Valor de la cuota: " + Convert.ToDecimal(ds.Tables[0].Rows[0]["valor"].ToString()).ToString("#####0.00"));
                    L.Add(s);

                    s = (" Interes: " + Convert.ToDecimal(ds.Tables[0].Rows[0]["valor"].ToString()).ToString("#####0.00"));
                    L.Add(s);

                    s = (" Forma de cobro: " + ds.Tables[0].Rows[0]["forma_cobro"].ToString());
                    L.Add(s);
                }
                else
                {
                    s = (" Forma de cobro: " + ds.Tables[0].Rows[0]["forma_cobro"].ToString());
                    L.Add(s);

                    s = (" ");
                    L.Add(s);

                    s = (" Tipo diferido : " + ds.Tables[0].Rows[0]["forma_pago"].ToString());
                    L.Add(s);
                    s = (" Interes : " + "0.00");
                    L.Add(s);
                }





                s = ("");
                L.Add(s);


                s = ("    ");
                L.Add(s);

                s = "";
                L.Add(s);
                s = "";
                L.Add(s);

                s = ("       __________________________");
                L.Add(s);
                s = ("      " + ds.Tables[0].Rows[0]["nombre_usuario"].ToString());
                L.Add(s);
                s = ("               FIRMA");
                L.Add(s);

                s = ("    ");
                L.Add(s);

                s = "";
                L.Add(s);
                s = "";
                L.Add(s);

                s = ("       __________________________");
                L.Add(s);
                s = ("      " + ds.Tables[0].Rows[0]["nombre_socio"].ToString());
                L.Add(s);
                s = ("               SOCIO");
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

    private void listaPagosRealizados(out string sMensajeError, out string sEtiqueta)
    {
        string sError, codigoSocio = "-1", numeroTarjeta = "", sPV_Error;

        sEtiqueta = "";
        sMensajeError = "";


        try
        {
            codigoSocio = txtCodigoSocio.Text;
            /*if (rblTipoBusqueda.SelectedValue == "SO")
                codigoSocio = txtReferencia.Text;
            if (rblTipoBusqueda.SelectedValue == "NT")
                numeroTarjeta = txtReferencia.Text;*/

            DataSet ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).listaAvancesTarjetas(rblTipoBusqueda.SelectedValue, codigoSocio,
                                                                                                    ((objUsario)Session["usuarios"]).SCodigoUser, numeroTarjeta,
                                                                                                    TxtFechaInicial.Text, txtFechaFinal.Text, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdAvancesRealizados.DataSource = ds.Tables[0];
                    grdAvancesRealizados.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD: AVANCES REALIZADOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : AVANCES REALIZADOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception: AVANCES REALIZADOS";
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

        listaPagosRealizados(out sMensajeError, out sEtiqueta);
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

    protected void btnImprimirPDF_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        DataTable dt = new DataTable();

        dt.Columns.Add(new DataColumn("NUMERO_AUTORIZACION"));
        dt.Columns.Add(new DataColumn("ID_TARJETA"));

        DataRow dw = dt.NewRow();

        dw["NUMERO_AUTORIZACION"] = ((Label)grdAvancesRealizados.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("lblNumeroPagoGRDAVAREA")).Text;

        dw["ID_TARJETA"] = ((Label)grdAvancesRealizados.Rows[int.Parse(txtIdTarjeta.Text)].FindControl("lblIdTarjetaGRDAVAREA")).Text;

        dt.Rows.Add(dw);


        ImpresionPDF(dt, out sMensajeError, out sEtiqueta);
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

    protected void btnImprimirMatri_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        DataTable dt = new DataTable();

        dt.Columns.Add(new DataColumn("NUMERO_AUTORIZACION"));

        DataRow dw = dt.NewRow();

        dw["NUMERO_AUTORIZACION"] = ((Label)grdAvancesRealizados.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("lblNumeroPagoGRDAVAREA")).Text;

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

    protected void chkSeleccionarTodo_CheckedChanged(object sender, EventArgs e)
    {
        if (chkSeleccionarTodo.Checked == true)
        {
            for (int i = 0; i < grdAvancesRealizados.Rows.Count; i++)
            {
                ((CheckBox)grdAvancesRealizados.Rows[i].FindControl("chkSeleccionaImp")).Checked = true;
                grdAvancesRealizados.Rows[i].BackColor = System.Drawing.Color.Yellow;
            }
        }
        else
        {
            for (int i = 0; i < grdAvancesRealizados.Rows.Count; i++)
            {
                ((CheckBox)grdAvancesRealizados.Rows[i].FindControl("chkSeleccionaImp")).Checked = false;
                grdAvancesRealizados.Rows[i].BackColor = System.Drawing.Color.White;
            }
        }
    }

    protected void grdAvancesRealizados_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onclick", "myButton_onclick(" + e.Row.RowIndex + ")");
        }
    }

    protected void grdAvancesRealizados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string numeroAutorizacion, numeroTarjeta;

        if (e.CommandName == "imprimir")
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "IMPRIMIR PDF", "imprimirMatri();", true);
        }

        if (e.CommandName == "imprimirPDF")
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "IMPRIMIR PDF", "imprimirPDF();", true);
        }

        if (e.CommandName == "verTabla")
        {
            try
            {
                for (int i = 0; i < grdAvancesRealizados.Rows.Count; i++)
                    grdAvancesRealizados.Rows[i].BackColor = System.Drawing.Color.White;

                int numRow = int.Parse(e.CommandArgument.ToString());

                grdAvancesRealizados.Rows[numRow].BackColor = System.Drawing.Color.Yellow;

                numeroAutorizacion = ((Label)grdAvancesRealizados.Rows[numRow].FindControl("lblNumeroPagoGRDAVAREA")).Text;
                numeroTarjeta = ((Label)grdAvancesRealizados.Rows[numRow].FindControl("lblIdTarjetaGRDAVAREA")).Text;

                Iframe1.Attributes.Add("src", "PopupTCTablaAmortizacion.aspx?numeroAutorizacion=" + numeroAutorizacion + "&numeroTarjeta=" + numeroTarjeta + "&modulo=AT");
                ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
                ModalPopupExtender1.OnCancelScript = "Cancelari()";
                ModalPopupExtender1.Show();
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception VER TABLA: ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: VER TABLA");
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

    protected void chkSeleccionaImp_CheckedChanged(object sender, EventArgs e)
    {
        if (((CheckBox)grdAvancesRealizados.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("chkSeleccionaImp")).Checked == true)
            grdAvancesRealizados.Rows[int.Parse(txtNumeroRegistro.Text)].BackColor = System.Drawing.Color.Yellow;
        else
            grdAvancesRealizados.Rows[int.Parse(txtNumeroRegistro.Text)].BackColor = System.Drawing.Color.White;
    }

    protected void btnImprimirMatriTodos_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        DataTable dt = new DataTable();

        dt.Columns.Add(new DataColumn("NUMERO_AUTORIZACION"));

        for (int i = 0; i < grdAvancesRealizados.Rows.Count; i++)
        {
            if (((CheckBox)grdAvancesRealizados.Rows[i].FindControl("chkSeleccionaImp")).Checked == true)
            {
                DataRow dw = dt.NewRow();

                dw["NUMERO_AUTORIZACION"] = ((Label)grdAvancesRealizados.Rows[i].FindControl("lblNumeroPagoGRDAVAREA")).Text;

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

    protected void btnImprimirPDFTodos_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        DataTable dt = new DataTable();

        dt.Columns.Add(new DataColumn("NUMERO_AUTORIZACION"));

        for (int i = 0; i < grdAvancesRealizados.Rows.Count; i++)
        {
            if (((CheckBox)grdAvancesRealizados.Rows[i].FindControl("chkSeleccionaImp")).Checked == true)
            {
                DataRow dw = dt.NewRow();

                dw["NUMERO_AUTORIZACION"] = ((Label)grdAvancesRealizados.Rows[i].FindControl("lblNumeroPagoGRDAVAREA")).Text;

                dt.Rows.Add(dw);
            }
        }

        if (dt.Rows.Count == 0)
        {
            OKMessageBox1.ShowMessage("No se ha seleccionado ningun registro para impresión.");
            return;
        }


        ImpresionPDF(dt, out sMensajeError, out sEtiqueta);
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

    protected void lnkGenerarTabla_Click(object sender, EventArgs e)
    {
        string sMensajeError, Respuestas, datos = "", sEtiqueta, sError;

        //---Almaceno el primer valor del Avance
        lblValorAvanceOld.Text = txtValorAvance.Text;
        lblNumeroCuotasAux.Text = ddlPeriodo.SelectedValue;

        try
        {
            datos = lblIDTarjeta.Text + "|" + txtValorAvance.Text + "|" + ddlPeriodo.SelectedValue;

            (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_avance_tarjeta.php?wsdl", lblUsuario.Text, lblContrasena.Text, "CalcularTablaAmortizacion", "datos", datos, out Respuestas, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                int iposY = 0;
                int iposX = 0;

                iposX = Respuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = Respuestas.IndexOf("</return>");

                Respuestas = Respuestas.Substring(iposX, iposY - iposX);

                Respuestas = Respuestas.Replace("||", "/");

                char[] delimiterChars = { '/' };
                string[] words = Respuestas.Split(delimiterChars);

                //--Agrego en una lista para luego eliminar los datos de la Tabla de Amoritizacion
                List<string> listWords = new List<string>();
                for (int i = 0; i < words.Length; i++)
                {
                    listWords.Add(words[i]);
                }

                char[] sChars = { '|' };
                string[] sCharsVerificar = words[0].Split(sChars);

                if (sCharsVerificar.Length != 1)
                {
                    DataTable dataSDTDATOS = new DataTable();
                    clsUtilsTC utilsTC = new clsUtilsTC();
                    List<string> fechas = utilsTC.getFechasPagoTC(int.Parse(ddlPeriodo.SelectedValue));

                    if (fechas == null || fechas.Count == 0)
                    {
                        OKMessageBox1.ShowMessage("Ha ocurrido un error al obtener las fechas de pago de la Tabla de Amortización.", "Información");
                        return;
                    }

                    dataSDTDATOS.Columns.Add(new DataColumn("NUM_CUOTA"));
                    dataSDTDATOS.Columns.Add(new DataColumn("VALOR_CUOTA"));
                    dataSDTDATOS.Columns.Add(new DataColumn("INTERES"));
                    dataSDTDATOS.Columns.Add(new DataColumn("CAPITAL"));
                    dataSDTDATOS.Columns.Add(new DataColumn("SALDO"));
                    dataSDTDATOS.Columns.Add(new DataColumn("FPAGO"));

                    for (int i = 0; i < words.Length; i++)
                    {
                        if (words[i].Contains("|"))
                        {
                            string[] wordsChars = words[i].Split(sChars);

                            DataRow dw = dataSDTDATOS.NewRow();

                            dw["NUM_CUOTA"] = wordsChars[0];
                            dw["VALOR_CUOTA"] = wordsChars[1];
                            dw["INTERES"] = wordsChars[2];
                            dw["CAPITAL"] = wordsChars[3];
                            dw["SALDO"] = wordsChars[4];
                            //--Elimino el registro de la Tabla de Amortizacion
                            listWords.Remove(words[i]);

                            for (int j = 0; j < fechas.Count; ++j)
                            {
                                if (i == j)
                                {
                                    dw["FPAGO"] = fechas[j];
                                }
                            }

                            dataSDTDATOS.Rows.Add(dw);
                        }
                    }

                    //--Obtengo: TOTAL A PAGAR, TOTAL INTERES, TASA NOMINAL, VALOR SOLCA
                    if (listWords.Count == 4)
                    {
                        lblValorTotal.Text = listWords[0];
                        lblTotalInteres.Text = listWords[1]; //infoAvances.totalInteres
                        lblTasaNominal.Text = listWords[2]; //infoAvances.tasaNominal
                        lblValorSolca.Text = listWords[3];//infoAvances.valorSolca
                    }


                    grdTablaAmortizacion.DataSource = dataSDTDATOS;
                    grdTablaAmortizacion.DataBind();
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

    protected void obtenerPlazosPorMonto()
    {
        ddlPeriodo.Items.Clear();
        divPeriodo.Visible = false;

        if (txtValorAvance.Text.Length != 0)
        {
            //--Se obtiene token de aplicacion
            clsCallApiCrea apiCrea = new clsCallApiCrea();

            string usuario = System.Configuration.ConfigurationManager.AppSettings["usrAppApiCrea"];
            string rol = ConfigurationManager.AppSettings["rolUsrAppApiCrea"];
            string token = apiCrea.getTokenUsrApplication(usuario, rol);

            if (token == null)
            {
                OKMessageBox1.ShowMessage("Error al verificar el usuario de aplicación. Informe a Sistemas", "Información");
                return;
            }

            //-Se obtiene los plazos por el monto ingresado
            string sURL = apiCrea.getURL("ServiciosTCService.svc/obtienePlazoDiferirPorMonto");
            string parametros = "{\"monto\":" + "\"" + txtValorAvance.Text + "\"" +
                                 ",\"modulo\":" + "\"AT\"" + "}";
            var plazosPorMonto = apiCrea.MethodPostGeneric<clsRespuestasJSON<List<PlazoDiferido>>>(token, sURL, parametros, txtCodigoSocio.Text);

            string sError;

            DataSet ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarDatosSql("select * from TC_COSTOS_AVANCES_TARJETAS order by codigo_costo", out sError));

            decimal valorConsulta = Convert.ToDecimal(txtValorAvance.Text);            

            if (ds != null && ds.Tables.Count > 0)
            {
                DataTable tabla = ds.Tables[0];

                foreach (DataRow row in tabla.Rows)
                {

                    decimal valorMinimo = Convert.ToDecimal(row["VALOR_MINIMO"]);
                    decimal valorMaximo = Convert.ToDecimal(row["VALOR_MAXIMO"]);

                    if (valorConsulta >= valorMinimo && valorConsulta <= valorMaximo)
                    {
                        txtComision.Text = row["COSTO"].ToString();
                        break;
                    }
                }
                //log.Info("Costo encontrado para el valor " + valorConsulta + ": " + txtComision.Text);
            }
            else
            {
                txtComision.Text = "0";
                //log.Info("El DataSet está vacío o nulo. "+ txtComision.Text);
            }


            if (plazosPorMonto.sRespuesta.CodigoError != "0")
            {
                OKMessageBox1.ShowMessage(plazosPorMonto.sRespuesta.DescripcionError, "Información");
                return;
            }

            divPeriodo.Visible = true;

            //Se llena ddlPeriodo
            foreach (var plazo in plazosPorMonto.sPayload)
            {
                ddlPeriodo.Items.Add(new System.Web.UI.WebControls.ListItem(plazo.id, plazo.descripcion));
            }

            ddlPeriodo.DataBind();
        }
    }

    protected void ddlPeriodo_SelectedIndexChanged(object sender, EventArgs e)
    {
        lnkGenerarTabla.Visible = true;
        ddlPeriodo.DataSource = null;

        if (ddlPeriodo.SelectedValue == "1")
        {
            grdTablaAmortizacion.DataSource = null;
            grdTablaAmortizacion.DataBind();

            lnkGenerarTabla.Visible = false;
        }
    }

    protected void lnkVerCostosAvances_Click(object sender, EventArgs e)
    {
        try
        {
            string sError;

            DataSet ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarDatosSql("select * from TC_COSTOS_AVANCES_TARJETAS order by codigo_costo", out sError));
            if (sError.Length == 0)
            {
                grdCostosAvances.DataSource = ds.Tables[0];
                grdCostosAvances.DataBind();

                ModalPopupExtender12.Show();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : COSTOS", "" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : COSTOS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : COSTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : COSTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void ValidaMontoMinimoAvance(string codigoSocio, out string sMensajeError, out string sEtiqueta)
    {
        log.Info(String.Format(">>>> SOCIO: {0}. INGRESA PROCESO VALIDACION AVANCE CON VMINIMO FACTUAL >= A LA FPAGO \n", codigoSocio));

        sMensajeError = "";
        sEtiqueta = "";
        string sError = "";

        try
        {
            string sqlFechaPago = clsQuerysTarjetasCredito.SQL_FECHAS_TC;

            OracleParameter[] parameters = new OracleParameter[]
            {
                new OracleParameter(":fecha", OracleDbType.Date) { Value = DateTime.Now }
            };

            ProcedimientosCommons commons = new ProcedimientosCommons((objGeneral)Session["servidor"]);
            DataSet dsFechas = commons.CargarDatosSql(sqlFechaPago, parameters, out sError);

            if (!String.IsNullOrEmpty(sError))
            {
                log.Info(String.Format("Error obtener fechas TC: {0} \n", sError));
                sMensajeError = "Ha ocurrido un error al obtener la fechas de TC para validaciones en avances.";
                sEtiqueta = "Información";
                return;
            }

            if (dsFechas.Tables[0].Rows.Count == 0)
            {
                sMensajeError = "No existe parametrizado la fecha de pago";
                sEtiqueta = "VALIDACIONES_AVANCES";
                return;
            }

            DateTime fpago = DateTime.Parse(dsFechas.Tables[0].Rows[0]["FECHA_PAGO"].ToString());
            string fechaCorteActual = dsFechas.Tables[0].Rows[0]["fecha_corte_actual"].ToString();
            string fechaCorteAnterior = dsFechas.Tables[0].Rows[0]["fecha_corte_anterior"].ToString();


            //DateTime fpago = DateTime.Parse("20/01/2025"); //Pruebas
            log.Info(String.Format("FECHAS_TC>>>FECHA_PAGO: {0}, FECHA_CORTE: {1}, FECHA_CORTE_ANTERIOR: {2} \n", fpago, fechaCorteActual, fechaCorteAnterior));

            //--Consulta saldos de la tarjeta
            sError = String.Empty;
            sMensajeError = String.Empty;
            sEtiqueta = String.Empty;

            _ConsultarSaldosTarjetas(lblAUXNumTarjeta.Text, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                if (sEtiqueta == "EXCEPTION")
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        sMensajeError = sMensajeAUDI;
                        return;
                    }
                    else
                    {
                        sMensajeError = sMensajeErrorAUDI;
                        sEtiqueta = sEtiquetaAUDI;
                        return;
                    }
                }
                else
                {
                    return;
                }
            }

            sError = String.Empty;
            sMensajeError = String.Empty;
            sEtiqueta = String.Empty;

            if (DateTime.Now >= fpago)
            {
                double montoMinimo;
                string saldoMinimoString = lblMontoMinimo.Text.Replace(",", "");
                //string saldoMinimoString = "150.80"; //--Pruebas

                if (Double.TryParse(saldoMinimoString, NumberStyles.Any, new CultureInfo("es-MX"), out montoMinimo))
                {
                    if (montoMinimo > 0)
                    {
                        log.Info(String.Format(">>>> SOCIO: {0}. VALIDACION AVANCES, FACTUAL >= A LA FPAGO. TIENE MONTO MINIMO ${1} \n", codigoSocio, montoMinimo));

                        string msg = String.Format("Solicitud no procesada, para continuar debe realizar el pago mínimo ${0}", montoMinimo.ToString("###,##0.00"));
                        sMensajeError = msg;
                        sEtiqueta = "VALIDACIONES_AVANCES";
                        return;
                    }
                }
                else
                {
                    sError = "El valor de saldoMinimo no es válido.";

                    sMensajeError = sError;
                    sEtiqueta = "VALIDACIONES_AVANCES";
                    return;
                }
            }
            else
            {
                log.Info(String.Format(">>>> SOCIO: {0}. VALIDACION AVANCES, FACTUAL ES MENOR A LA FPAGO \n", codigoSocio));
            }
        }
        catch (Exception ex)
        {
            sError += ex.ToString();

            sMensajeError = sError;
            sEtiqueta = "Exception";
            return;
        }
    }
}