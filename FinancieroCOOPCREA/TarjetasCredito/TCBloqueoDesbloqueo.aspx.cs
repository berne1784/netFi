using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosTarjetasCredito;
using CapaDatosObjetos;
using CapaDeValidacion;
using System.Net;
using System.IO;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.IO.Ports;
using CapaCorreos;
using CapaDeDatos;

public partial class TarjetasCredito_TCBloqueoDesbloqueo : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "TAR_CRED_BLOC_DESBLOC";

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox3.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI3ButtonPressed);

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;
            DataTable dt;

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

            //EstadosBloqueo("ESTADOS", out dt, out sMensajeError, out sEtiqueta);
            //if (sMensajeError.Length == 0)
            //{
            //    ddlListaBloqueo.DataValueField = "CODIGO";
            //    ddlListaBloqueo.DataTextField = "DESCRIPCION";

            //    ddlListaBloqueo.DataSource = dt;
            //    ddlListaBloqueo.DataBind();
            //}
            //else
            //{
            //    if (sEtiqueta == "MENSAJE_WS")
            //    {
            //        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            //        return;
            //    }
            //    else
            //    {
            //        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            //        if (sMensajeErrorAUDI.Length == 0)
            //        {
            //            OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
            //            return;
            //        }
            //        else
            //        {
            //            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
            //            return;
            //        }
            //    }
            //}

            btnBloquearTarjeta.Enabled = false;
            divTiposBloqueos.Visible = false;
            divBloqDefinitivo.Visible = false;

            if (ddlTipoBloqueo.SelectedValue == "BT")
                divBloqTemporal.Visible = true;
        }

        if (Page.Request.QueryString["modulo"] != null && !Page.IsPostBack)
        {
            txtCodigoSocio.Text = Request.QueryString["codigoSocio"];
            btnBuscarTarjetas_Click(null, null);
        }

        //ddlTipoBloqueo_SelectedIndexChanged(null, null);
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

    private void EstadosBloqueo(string sParametroGrupo, out DataTable dt, out string sMensajeError, out string sEtiqueta)
    {
        dt = null;

        sEtiqueta = "";
        sMensajeError = "";

        string sRespuesta = "";

        DataTable dataSDTDATOS = new DataTable();

        dataSDTDATOS.Columns.Add(new DataColumn("CODIGO"));
        dataSDTDATOS.Columns.Add(new DataColumn("DESCRIPCION"));

        try
        {
            (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_tarjeta_bloqueo_opciones.php?wsdl", lblUsuario.Text, lblContrasena.Text, "ListaBloqueo", "opciones", sParametroGrupo,
                                                 out sRespuesta, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                int iposY = 0;
                int iposX = 0;

                iposX = sRespuesta.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = sRespuesta.IndexOf("</return>");

                sRespuesta = sRespuesta.Substring(iposX, iposY - iposX);

                char[] delimiterChars = { '|' };
                string[] words = sRespuesta.Split(delimiterChars);

                if (words.Length != 1)
                {
                    for (int i = 0; i < words.Length; i++)
                    {
                        char[] sChars = { ':' };
                        string[] sCharsVerificar = words[i].Split(sChars);

                        DataRow dw = dataSDTDATOS.NewRow();

                        if (sCharsVerificar[0].Trim() == "0" || sCharsVerificar[0].Trim() == "99")
                        {
                            continue;
                        }
                        dw["CODIGO"] = sCharsVerificar[0].Trim();
                        dw["DESCRIPCION"] = words[i].Trim();

                        dataSDTDATOS.Rows.Add(dw);
                    }

                    dt = dataSDTDATOS;
                }
                else
                {
                    sEtiqueta = "MENSAJE_WS";
                    sMensajeError = sRespuesta;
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

            sEtiqueta = "DATOS INICIALES";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void tarjetasSocios(string sCedulaSocio, out string sMensajeError, out string sEtiqueta)
    {
        string Respuestas;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_pago_tarjeta.php?wsdl", lblUsuario.Text, lblContrasena.Text, "ConsultaTarjetas", "cedula", sCedulaSocio, out Respuestas, out sMensajeError, out sEtiqueta);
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
                    dataSDTDATOS.Columns.Add(new DataColumn("ESTADO_CUENTA"));
                    dataSDTDATOS.Columns.Add(new DataColumn("ESTADO_PLASTICO"));

                    for (int i = 0; i < words.Length; i++)
                    {

                        string[] wordsChars = words[i].Split(sChars);

                        DataRow dw = dataSDTDATOS.NewRow();

                        dw["ID_TARJETA"] = wordsChars[0];
                        dw["NUM_TARJETA_REAL_ENMASCARADA"] = wordsChars[1];
                        dw["ESTADO_CUENTA"] = wordsChars[2];
                        dw["ESTADO_PLASTICO"] = wordsChars[3];

                        dataSDTDATOS.Rows.Add(dw);
                    }


                    grdListaTarjetas.DataSource = dataSDTDATOS;
                    grdListaTarjetas.DataBind();

                }
                else
                {
                    //if (Respuestas != "NO EXISTE DATOS")
                    // {
                    sEtiqueta = "MENSAJE_WS";
                    sMensajeError = Respuestas;
                    // }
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

            sEtiqueta = "Exception : CONSULTAR TARJETAS";
            sMensajeError = "Ha ocurrido un error al momento de realizar la consulta." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    #region BLOQUEO TARJETAS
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

                if (words.Length != 1)
                {
                    lblIDTarjeta.Text = words[0];
                    //lblNombreSocio.Text = words[1];
                    lblSaldoPagar.Text = words[2];
                    lblSaldoMinimo.Text = words[3];
                    lblEstadoPlastico.Text = words[4];
                    lblSaldoTotalPagar.Text = words[5];
                    lblFechaTope.Text = words[6];
                    lblCupoAsignado.Text = words[7];
                    lblSaldoDiferido.Text = words[8];
                    lblAutorizaciones.Text = words[9];
                    lblCupoDisponible.Text = words[10];

                    if (lblEstadoPlastico.Text == "NORMAL")
                    {
                        btnDesbloquear.Enabled = false;
                        btnBloquear.Enabled = true;
                    }

                    if (lblEstadoPlastico.Text == "BLOQUEO TEMPORAL")
                    {
                        btnDesbloquear.Enabled = true;
                        btnBloquear.Enabled = false;
                    }

                    if (lblEstadoPlastico.Text == "BLOQUEO POR CLAVE ERRADA")
                    {
                        btnDesbloquear.Enabled = true;
                        btnBloquear.Enabled = false;
                    }

                    if (lblEstadoPlastico.Text == "BLOQUEO SIN ENTREGA PLASTICO")
                    {
                        btnDesbloquear.Enabled = true;
                        btnBloquear.Enabled = false;
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_WS";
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

    protected void btnBuscarTarjetas_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        string sPVError, sError;

        string tipoBusqueda = "BLOQ";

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

                        lblCedula.Text = cedula;

                        lblIdentificacion.Text = ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
                        lblNombreSocio.Text = ds.Tables[0].Rows[0]["mcli_apellido_pat"].ToString() + " " +
                                              ds.Tables[0].Rows[0]["mcli_apellido_mat"].ToString() + " " +
                                              ds.Tables[0].Rows[0]["mcli_nombres"].ToString();

                        tarjetasSocios(cedula, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                        {
                            if (sEtiqueta == "MENSAJE_WS")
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

                    }
                    else
                    {
                        sEtiqueta = "ERROR: BUSCAR SOCIO";
                        sMensajeError = "No se pudo encontrar";
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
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

    }

    protected void grdListaTarjetas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sMensajeError, sEtiqueta;

        try
        {
            if (e.CommandName == "seleccionar")
            {
                for (int i = 0; i < grdListaTarjetas.Rows.Count; i++)
                    grdListaTarjetas.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());


                _ConsultarSaldosTarjetas(((Label)grdListaTarjetas.Rows[sNUMROW].FindControl("lblIDTarjetaGRDLSTTAR")).Text, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                {
                    if (sEtiqueta == "MENSAJE_WS")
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

                btnBloquearTarjeta.Enabled = true;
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

    protected void btnBloquearTarjeta_Click1(object sender, EventArgs e)
    {
        try
        {
            if (lblIDTarjeta.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar la tajera para realizar el bloqueo.");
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

            if (ddlTipoBloqueo.SelectedValue != "BT")
            {
                if (ddlListaBloqueo.SelectedValue.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe el código de bloqueo.");
                    return;
                }
            }

            if (lblEstadoPlastico.Text == "CANCELADA POR CLIENTE" || lblEstadoPlastico.Text == "CANCELADA POR EMISOR" ||
                lblEstadoPlastico.Text == "CLIENTE NO DESEA TARJETA" || lblEstadoPlastico.Text == "CANCELADA POR FRAUDE")
            {
                if (ddlListaBloqueo.SelectedValue == "0")
                {
                    OKMessageBox1.ShowMessage("No puede procesar el desbloqueo de la tarjeta.");
                    return;
                }
            }

            if (txtObservacionesBloq.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones.");
                return;
            }


            if (lblSaldoTotalPagar.Text.Length == 0)
                lblSaldoTotalPagar.Text = "0";


            if (lblAutorizaciones.Text.Length == 0)
                lblAutorizaciones.Text = "0";

            //--Se valida solo cuando es Tipo Bloqueo: Cancelación de Tarjeta
            if (ddlTipoBloqueo.SelectedValue == "BC")
            {
                if (Convert.ToDecimal(lblSaldoTotalPagar.Text) > 0)
                {
                    OKMessageBox1.ShowMessage("No se puede cancelar la tarjeta debido a que tiene un valor por pagar.");
                    return;
                }

                if (Convert.ToDecimal(lblAutorizaciones.Text) > 0)
                {
                    OKMessageBox1.ShowMessage("No se puede cancelar la tarjeta debido a que tiene autorizaciones pendientes.");
                    return;
                }
            }

            SINOMessageBox1.ShowMessage("¿Esta seguro de bloquear la tarjeta?");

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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REGISTRAR BLOQUEO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REGISTRAR BLOQUEO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBloquearTarjeta_Click(object sender, EventArgs e)
    {
        try
        {
            if (lblIDTarjeta.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar la tajera para realizar el bloqueo.");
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

            if (ddlTipoBloqueo.SelectedValue != "BT")
            {
                if (ddlListaBloqueo.SelectedValue.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe el código de bloqueo.");
                    return;
                }
            }

            if (lblEstadoPlastico.Text == "CANCELADA POR CLIENTE" || lblEstadoPlastico.Text == "CANCELADA POR EMISOR" ||
                lblEstadoPlastico.Text == "CLIENTE NO DESEA TARJETA" || lblEstadoPlastico.Text == "CANCELADA POR FRAUDE")
            {
                if (ddlListaBloqueo.SelectedValue == "0")
                {
                    OKMessageBox1.ShowMessage("No puede procesar el desbloqueo de la tarjeta.");
                    return;
                }
            }

            if (txtObservacionesBloq.Text.StartsWith(" "))
            {
                OKMessageBox1.ShowMessage("El campo de observaciones no debe tener espacios en blanco al inicio.");
                return;
            }

            if (txtObservacionesBloq.Text.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones.");
                return;
            }

            if (txtObservacionesBloq.Text.Length <= 8)
            {
                OKMessageBox1.ShowMessage("El campo de observaciones mínimo debe tener 8 caracteres.");
                return;
            }

            SINOMessageBox1.ShowMessage("¿Esta seguro de bloquear la tarjeta?");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REGISTRAR BLOQUEO 1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REGISTRAR BLOQUEO 1");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnDesbloquearTarjeta_Click(object sender, EventArgs e)
    {
        try
        {
            if (lblIDTarjeta.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar la tajera para realizar el bloqueo.");
                return;
            }

            /*if (ddlListaBloqueo.SelectedValue.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código de bloqueo.");
                return;
            }*/

            if (lblEstadoPlastico.Text == "CANCELADA POR CLIENTE" || lblEstadoPlastico.Text == "CANCELADA POR EMISOR" ||
                lblEstadoPlastico.Text == "CLIENTE NO DESEA TARJETA" || lblEstadoPlastico.Text == "CANCELADA POR FRAUDE")
            {
                if (ddlListaBloqueo.SelectedValue == "0")
                {
                    OKMessageBox1.ShowMessage("No puede procesar el desbloqueo de la tarjeta.");
                    return;
                }
            }

            SINOMessageBox3.ShowMessage("¿Esta seguro de desbloquear la tarjeta?");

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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REGISTRAR BLOQUEO 2", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REGISTRAR BLOQUEO 2");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    private void RealizarBloqueo(string codigoBloqueo, string observaciones, string proceso, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sRespuesta, sDatos, sMensajeErrorWebServices, sMensajeWS, sOUTSecuenciaBloq, sPVError, sError;

        try
        {
            sDatos = lblIDTarjeta.Text + "|" + codigoBloqueo;


            if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).guardarBloqueos(codigoBloqueo, lblIDTarjeta.Text, observaciones, proceso, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                       ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,

                                                                                       //--DATOS WEB SERVICES
                                                                                       lblURL.Text + "servicio_tarjeta_bloqueo_opciones.php?wsdl", lblUsuario.Text, lblContrasena.Text, "BloqueoTarjetaOpciones", "datos", sDatos,
                                                                                       out sMensajeErrorWebServices, out sMensajeWS, out sOUTSecuenciaBloq,
                                                                                       out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    if (sMensajeErrorWebServices.Length != 0)
                    {
                        sEtiqueta = "MENSAJE_WS";
                        sMensajeError = sMensajeErrorWebServices;
                    }
                    else
                    {
                        lblSecuenciaBloqueo.Text = sOUTSecuenciaBloq;
                        /*tarjetasSocios(lblCedula.Text, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                            return;*/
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
                sMensajeError = sError + " - " + sPVError;
            }
            /*
            (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_tarjeta_bloqueo_opciones.php?wsdl", lblUsuario.Text, lblContrasena.Text, "BloqueoTarjetaOpciones", "datos", sDatos,
                                                     out sRespuesta, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                int iposY = 0;
                int iposX = 0;

                iposX = sRespuesta.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = sRespuesta.IndexOf("</return>");

                sRespuesta = sRespuesta.Substring(iposX, iposY - iposX);

                char[] delimiterChars = { '|' };
                string[] words = sRespuesta.Split(delimiterChars);

                if (words.Length != 1)
                {
                    
                }
                else
                {
                    sEtiqueta = "MENSAJE_WS";
                    sMensajeError = sRespuesta;
                    return;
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

            sEtiqueta = "Exception : CONFIRMAR BLOQUEO";
            sMensajeError = "Ha ocurrido un error al momento de bloquear la tarjeta." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta, observaciones = "", codigoBloqueo;

        observaciones = txtObservacionesBloq.Text;

        if (ddlTipoBloqueo.SelectedValue == "BT")
            codigoBloqueo = "99";
        else
            codigoBloqueo = ddlListaBloqueo.SelectedValue;

        /*if (ddlListaBloqueo.SelectedValue.Length == 0)
            codigoBloqueo = "9";
        else
            codigoBloqueo = ddlListaBloqueo.SelectedValue;*/

        RealizarBloqueo(codigoBloqueo, observaciones, ddlTipoBloqueo.SelectedValue, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            if (sEtiqueta == "MENSAJE_WS")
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
        else
        {
            /*if (ddlListaBloqueo.SelectedValue != "0")
                OKMessageBox1.ShowMessage("El bloqueo se realizó exitosamente");
            else
                OKMessageBox1.ShowMessage("El desbloqueo se realizó exitosamente");

            btnBloquearTarjeta.Enabled = false;*/

            if (sMensajeError.Length == 0)
            {
                lblBloqDesbloq.Text = "1";
                OKMessageBox1.ShowMessage("El bloqueo se realizó exitosamente");
                sendMailSMS();
            }
            btnBloquearTarjeta.Enabled = false;
            btnBloquear.Enabled = false;
            btnBuscarTarjetas_Click(null, null);
        }
    }

    public void sendMailSMS()
    {
        string email;
        string nombreSocio;
        string CellPhone;
        string codigoSocio;
        string fechahora = DateTime.Now.ToString("dd'-'MM'-'yyyy HH:mm:ss");
        var subject = "BLOQUEO TARJETA DE CRÉDITO";
        var title = "BLOQUEO TARJETA DE CRÉDITO";
        string cuenta;
        string sError;

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"]; DataSet dt1 = (new clsInformacion(objGen)).CargarP_Cuentas_Socios("1", "1", "1", "1", "", lblIdentificacion.Text, "", out sError);
            if (sError.Length == 0)
            {
                cuenta = dt1.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CUENTAS SOCIOS CÉDULA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CUENTAS SOCIOS CÉDULA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string sMensajeria, sPv_Error;
            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).Cargar_Cuenta_Socio("1", "1",
                                                                                    "1", ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                    cuenta, out sMensajeria, out sPv_Error, out sError);

            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: CARGAR CUENTAS SOCIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR CUENTAS SOCIOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            if (sMensajeria.Trim().Length > 0)
                OKMessageBox1.ShowMessage(sMensajeria);
            if (sPv_Error.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sPv_Error);
                return;
            }
            if (dt.Tables[0].Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : CUENTA NO ENCONTRADA");
                return;
            }
            nombreSocio = dt.Tables[0].Rows[0]["nombres_socio"].ToString();
            codigoSocio = dt.Tables[0].Rows[0]["codigo_socio"].ToString();
            CellPhone = dt.Tables[0].Rows[0]["numero_celular"].ToString();
            email = dt.Tables[0].Rows[0]["email"].ToString();
        }
        catch (Exception ee)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR CUENTAS SOCIOS", "" + ee, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR CUENTAS SOCIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        var body = "<p>CREA MASTERCARD informa se ha registrado un <strong>BLOQUEO</strong> mediante VENTANILLA el " + fechahora + ".</p>" +
                   "<p>Si Ud. no realiz&oacute; el BLOQUEO comun&iacute;quese inmediatamente a nuestro Contact Center 07500-5500</p>";

        var textmessage = "Transaccion exitosa: CREA MASTERCARD  informa que el " + fechahora + " registro un bloqueo de tarjeta por VENTANILLA, si no realizó contactese al 07 5005500.";
        //Correos.sendEmailBackgroundTransfer(email, subject, title, body, codigoSocio, CellPhone, textmessage, nombreSocio, false);
    }

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;

        RealizarBloqueo("0", "", lblAuxBloqueo.Text, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            if (sEtiqueta == "MENSAJE_WS")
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
        else
        {
            if (ddlListaBloqueo.SelectedValue != "0")
                OKMessageBox1.ShowMessage("El bloqueo se realizó exitosamente");
            else
                OKMessageBox1.ShowMessage("El desbloqueo se realizó exitosamente");

            btnBloquearTarjeta.Enabled = false;

            btnBuscarTarjetas_Click(null, null);
        }
    }
    void omb_SI3ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;

        RealizarBloqueo("0", txtObservacionesBloq.Text, "DT", out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            if (sEtiqueta == "MENSAJE_WS")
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
        else
        {
            if (sMensajeError.Length == 0)
            {
                lblBloqDesbloq.Text = "2";
                OKMessageBox1.ShowMessage("El desbloqueo se realizó exitosamente");
            }

            btnBloquearTarjeta.Enabled = false;
            btnDesbloquear.Enabled = false;
        }
    }
    #endregion
    protected void btnBuscarSocio_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "~/ListadoSocioPopupIngre.aspx?tipo=1");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void btnAutoBlqDesbPDF_Click(object sender, EventArgs e)
    {
        #region Documento Bloqueo Desbloqueo/
        try
        {
            string sPVError, sError, sSucursal = "", sNumCuenta = "", sNumTarjeta = "";

            r2d2 r = new r2d2();

            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\TCredBloqDesbloq_" + sIP + ".pdf";

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).BuscarSocioPagos("BLOQ", "", txtCodigoSocio.Text, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: DATOS SOCIO IMPRESION", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: DATOS SOCIO IMPRESION");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: DATOS SOCIO IMPRESION", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: DATOS SOCIO IMPRESION");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //--
            DataSet dsDatImp = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).datosImpresionBloqueo(lblSecuenciaBloqueo.Text, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: DATOS IMPRESION", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: DATOS IMPRESION");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: DATOS IMPRESION", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: DATOS IMPRESION");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }

            }
            //

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            iTextSharp.text.Document Doc = new iTextSharp.text.Document();

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            // writer.PageEvent = new PDFFooter();
            Doc.SetMargins(02, 02, 10, 10);
            Doc.Open();


            PdfContentByte cb = writer.DirectContent;

            //if (Convert.ToDecimal(ddlListaBloqueo.SelectedValue) != 0)
            if (lblBloqDesbloq.Text.Equals("1"))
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


                iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\AvanDifBloc_cab.jpg");
                imagen.BorderWidth = 0;
                imagen.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
                imagen.UseVariableBorders = true;
                imagen.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                float percentage = 0.0f;
                percentage = 100 / imagen.Width;
                imagen.ScalePercent(percentage * 100);
                imagen.ScaleAbsolute(130, 40);

                PdfPCell celd = new PdfPCell(new Phrase("BLOQUEO DE TARJETA DE CRÉDITO\n", letravalorTot));
                celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd.HorizontalAlignment = Element.ALIGN_CENTER;
                tTitIni.AddCell(celd);

                celd = new PdfPCell(new Phrase("FO-SE-012 V02 USO INTERNO\n", letraFO));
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
                tInfoBasica.WidthPercentage = 60;
                tInfoBasica.TotalWidth = page.Width - 60;
                tInfoBasica.HorizontalAlignment = 1;
                float[] widthsInfoBasica = new float[] { .4f, .3f, .3f, .4f };
                tInfoBasica.SetWidths(widthsInfoBasica);


                PdfPCell celd1 = new PdfPCell(new Phrase("Fecha: ", letraTabla));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd1);

                PdfPCell celd2 = new PdfPCell(new Phrase(dsDatImp.Tables[0].Rows[0]["fecha_sistema"].ToString(), letravalor));
                celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                celd2.UseVariableBorders = true;
                celd2.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                celd2.Colspan = 3;
                tInfoBasica.AddCell(celd2);

                PdfPCell celdVACIA = new PdfPCell(new Phrase("  \n", letravalor));
                celdVACIA.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdVACIA.HorizontalAlignment = Element.ALIGN_LEFT;
                celdVACIA.Colspan = 4;
                tInfoBasica.AddCell(celdVACIA);

                PdfPCell celd3 = new PdfPCell(new Phrase("Número de Tarjeta: ", letraTabla));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd3);

                PdfPCell celd4 = new PdfPCell(new Phrase(dsDatImp.Tables[0].Rows[0]["id_numero_tarjeta"].ToString(), letravalor));
                celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                celd4.UseVariableBorders = true;
                celd4.Colspan = 3;
                tInfoBasica.AddCell(celd4);

                PdfPCell celd7 = new PdfPCell(new Phrase("Tipo de tarjeta: ", letraTabla));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase("PRINCIPAL", letravalor));
                celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                celd8.Colspan = 3;
                tInfoBasica.AddCell(celd8);

                PdfPCell celd9 = new PdfPCell(new Phrase("Modelo: ", letraTabla));
                celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd9);

                PdfPCell celd10 = new PdfPCell(new Phrase("MASTERCARD", letravalor));
                celd10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                celd10.UseVariableBorders = true;
                celd10.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                celd10.Colspan = 3;
                tInfoBasica.AddCell(celd10);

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
                    PdfPCell celd16 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString(), letravalor));
                    celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd16.Colspan = 3;
                    tInfoBasica.AddCell(celd16);
                }
                else
                {
                    PdfPCell celd16 = new PdfPCell(new Phrase(" ", letravalor));
                    celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd16.Colspan = 3;
                    tInfoBasica.AddCell(celd16);
                }

                PdfPCell celd19 = new PdfPCell(new Phrase("Socio: ", letraTabla));
                celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd19.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd19);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    PdfPCell celd20 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString() + " " +
                                                              ds.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString() + " " +
                                                              ds.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString(), letravalor));
                    celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd20.Colspan = 3;
                    tInfoBasica.AddCell(celd20);
                }
                else
                {
                    PdfPCell celd20 = new PdfPCell(new Phrase(" ", letravalor));
                    celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd20.Colspan = 3;
                    tInfoBasica.AddCell(celd20);
                }

                PdfPCell celd21 = new PdfPCell(new Phrase("Agencia: ", letraTabla));
                celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd21.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd21);

                PdfPCell celd22 = new PdfPCell(new Phrase(dsDatImp.Tables[0].Rows[0]["descripcion_sucursal"].ToString(), letravalor));
                celd22.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd22.HorizontalAlignment = Element.ALIGN_LEFT;
                celd22.UseVariableBorders = true;
                celd22.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                celd22.Colspan = 3;
                tInfoBasica.AddCell(celd22);

                PdfPCell celdVACIA1 = new PdfPCell(new Phrase("  \n", letravalor));
                celdVACIA1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdVACIA1.HorizontalAlignment = Element.ALIGN_LEFT;
                celdVACIA1.Colspan = 4;
                tInfoBasica.AddCell(celdVACIA1);

                PdfPCell celd27 = new PdfPCell(new Phrase("Tipo de bloqueo: ", letraTabla));
                celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd27.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd27);

                PdfPCell celd28 = new PdfPCell(new Phrase(lblEstadoPlastico.Text, letravalor));
                celd28.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd28.HorizontalAlignment = Element.ALIGN_LEFT;
                celd28.Colspan = 3;
                tInfoBasica.AddCell(celd28);

                PdfPCell celd29 = new PdfPCell(new Phrase("Observación: ", letraTabla));
                celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd29.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd29);

                PdfPCell celd30 = new PdfPCell(new Phrase(dsDatImp.Tables[0].Rows[0]["observaciones"].ToString(), letravalor));
                celd30.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd30.HorizontalAlignment = Element.ALIGN_LEFT;
                celd30.UseVariableBorders = true;
                celd30.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                celd30.Colspan = 3;
                tInfoBasica.AddCell(celd30);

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
                + dsDatImp.Tables[0].Rows[0]["nombre_usuario"].ToString() + "\n"
                + "Usuario que realiza el bloqueo", letraTabla));
                celd49.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd49.HorizontalAlignment = Element.ALIGN_CENTER;
                celd49.Colspan = 2;
                tInfoBasica.AddCell(celd49);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    PdfPCell celd50 = new PdfPCell(new Phrase("__________________________________\n\n"
                    + ds.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString() + " "
                    + ds.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString() + " "
                    + ds.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString() + "\n"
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

                imagenPie.SetAbsolutePosition(0, 485);
                Doc.Add(imagenPie);

                Doc.Add(tTitCuadro2);

            }
            else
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


                iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\AvanDifBloc_cab.jpg");
                imagen.BorderWidth = 0;
                imagen.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
                imagen.UseVariableBorders = true;
                imagen.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                float percentage = 0.0f;
                percentage = 100 / imagen.Width;
                imagen.ScalePercent(percentage * 100);
                imagen.ScaleAbsolute(130, 40);

                PdfPCell celd = new PdfPCell(new Phrase("DESBLOQUEO DE TARJETA DE CRÉDITO\n", letravalorTot));
                celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd.HorizontalAlignment = Element.ALIGN_CENTER;
                tTitIni.AddCell(celd);

                celd = new PdfPCell(new Phrase("FO-SE-013 V02 USO INTERNO", letraFO));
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
                tInfoBasica.WidthPercentage = 60;
                tInfoBasica.TotalWidth = page.Width - 60;
                tInfoBasica.HorizontalAlignment = 1;
                float[] widthsInfoBasica = new float[] { .4f, .3f, .3f, .4f };
                tInfoBasica.SetWidths(widthsInfoBasica);


                PdfPCell celd1 = new PdfPCell(new Phrase("Fecha: ", letraTabla));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd1);

                PdfPCell celd2 = new PdfPCell(new Phrase(dsDatImp.Tables[0].Rows[0]["fecha_sistema"].ToString(), letravalor));
                celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                celd2.UseVariableBorders = true;
                celd2.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                celd2.Colspan = 3;
                tInfoBasica.AddCell(celd2);

                PdfPCell celdVACIA = new PdfPCell(new Phrase("  \n", letravalor));
                celdVACIA.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdVACIA.HorizontalAlignment = Element.ALIGN_LEFT;
                celdVACIA.Colspan = 4;
                tInfoBasica.AddCell(celdVACIA);

                PdfPCell celd3 = new PdfPCell(new Phrase("Número de Tarjeta: ", letraTabla));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd3);

                PdfPCell celd4 = new PdfPCell(new Phrase(dsDatImp.Tables[0].Rows[0]["id_numero_tarjeta"].ToString(), letravalor));
                celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                celd4.UseVariableBorders = true;
                celd4.Colspan = 3;
                tInfoBasica.AddCell(celd4);

                PdfPCell celd7 = new PdfPCell(new Phrase("Tipo de tarjeta: ", letraTabla));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase("PRINCIPAL", letravalor));
                celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                celd8.Colspan = 3;
                tInfoBasica.AddCell(celd8);

                PdfPCell celd9 = new PdfPCell(new Phrase("Modelo: ", letraTabla));
                celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd9);

                PdfPCell celd10 = new PdfPCell(new Phrase("MASTERCARD", letravalor));
                celd10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                celd10.UseVariableBorders = true;
                celd10.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                celd10.Colspan = 3;
                tInfoBasica.AddCell(celd10);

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
                    PdfPCell celd16 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString(), letravalor));
                    celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd16.Colspan = 3;
                    tInfoBasica.AddCell(celd16);
                }
                else
                {
                    PdfPCell celd16 = new PdfPCell(new Phrase(" ", letravalor));
                    celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd16.Colspan = 3;
                    tInfoBasica.AddCell(celd16);
                }

                PdfPCell celd19 = new PdfPCell(new Phrase("Socio: ", letraTabla));
                celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd19.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd19);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    PdfPCell celd20 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString() + " " +
                                                              ds.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString() + " " +
                                                              ds.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString(), letravalor));
                    celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd20.Colspan = 3;
                    tInfoBasica.AddCell(celd20);
                }
                else
                {
                    PdfPCell celd20 = new PdfPCell(new Phrase(" ", letravalor));
                    celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd20.Colspan = 3;
                    tInfoBasica.AddCell(celd20);
                }

                PdfPCell celd21 = new PdfPCell(new Phrase("Agencia: ", letraTabla));
                celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd21.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd21);

                PdfPCell celd22 = new PdfPCell(new Phrase(dsDatImp.Tables[0].Rows[0]["descripcion_sucursal"].ToString(), letravalor));
                celd22.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd22.HorizontalAlignment = Element.ALIGN_LEFT;
                celd22.UseVariableBorders = true;
                celd22.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                celd22.Colspan = 3;
                tInfoBasica.AddCell(celd22);

                PdfPCell celdVACIA1 = new PdfPCell(new Phrase("  \n", letravalor));
                celdVACIA1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdVACIA1.HorizontalAlignment = Element.ALIGN_LEFT;
                celdVACIA1.Colspan = 4;
                tInfoBasica.AddCell(celdVACIA1);


                PdfPCell celd29 = new PdfPCell(new Phrase("Observación: ", letraTabla));
                celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd29.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd29);

                PdfPCell celd30 = new PdfPCell(new Phrase(dsDatImp.Tables[0].Rows[0]["observaciones"].ToString(), letravalor));
                celd30.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd30.HorizontalAlignment = Element.ALIGN_LEFT;
                celd30.UseVariableBorders = true;
                celd30.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                celd30.Colspan = 3;

                tInfoBasica.AddCell(celd30);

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
                + dsDatImp.Tables[0].Rows[0]["nombre_usuario"].ToString() + "\n"
                + "Usuario que realiza el desbloqueo", letraTabla));
                celd49.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd49.HorizontalAlignment = Element.ALIGN_CENTER;
                celd49.Colspan = 2;
                tInfoBasica.AddCell(celd49);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    PdfPCell celd50 = new PdfPCell(new Phrase("__________________________________\n\n"
                    + ds.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString() + " "
                    + ds.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString() + " "
                    + ds.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString() + "\n"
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

                imagenPie.SetAbsolutePosition(0, 485);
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
            OKMessageBox1.ShowMessage("Error: Revise los datos ingresados. " + ex.Message, "Atención");
        }
        #endregion
    }

    protected void ddlTipoBloqueo_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        divBloqTemporal.Visible = false;
        divBloqDefinitivo.Visible = false;

        DataTable dt;
        DataTable dtBloq = new DataTable();

        dtBloq.Columns.Add(new DataColumn("CODIGO"));
        dtBloq.Columns.Add(new DataColumn("DESCRIPCION"));

        EstadosBloqueo("ESTADOS", out dt, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            if (sEtiqueta == "MENSAJE_WS")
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

        divTiposBloqueos.Visible = true;

        //--BLOQUEO TEMPORAL
        if (ddlTipoBloqueo.SelectedValue == "BT")
        {
            divTiposBloqueos.Visible = false;

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[i]["CODIGO"].ToString() == "-5" || dt.Rows[i]["CODIGO"].ToString() == "-6")
                {
                    DataRow dw = dtBloq.NewRow();

                    dw["CODIGO"] = dt.Rows[i]["CODIGO"].ToString();
                    dw["DESCRIPCION"] = dt.Rows[i]["DESCRIPCION"].ToString();

                    dtBloq.Rows.Add(dw);
                }
            }

            ddlListaBloqueo.DataSource = null;
            ddlListaBloqueo.DataBind();

            ddlListaBloqueo.DataValueField = "CODIGO";
            ddlListaBloqueo.DataTextField = "DESCRIPCION";

            ddlListaBloqueo.DataSource = dtBloq;
            ddlListaBloqueo.DataBind();

            divBloqTemporal.Visible = true;
        }
        //----

        //----BLOQUEO DEFINITIVO
        if (ddlTipoBloqueo.SelectedValue == "BD")
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                //--El motivo (ERROR IMPRESION PLASTICO), solo se habilita para los roles
                //--DIRECTOR DE SERVICIOS ELECTRONICOS, COORDINADOR DE SERVICIOS ELECTRONICOS y ASISTENTE DE SERVICIOS ELECTRONICOS
                if (((objUsario)Session["usuarios"]).SCodigoRol == "DIR_SER_EL" || ((objUsario)Session["usuarios"]).SCodigoRol == "COOR_SE" || ((objUsario)Session["usuarios"]).SCodigoRol == "ASI_SER_EL")
                {
                    if (dt.Rows[i]["CODIGO"].ToString() == "4" || dt.Rows[i]["CODIGO"].ToString() == "5" || dt.Rows[i]["CODIGO"].ToString() == "6" || dt.Rows[i]["CODIGO"].ToString() == "9")
                    {
                        DataRow dw = dtBloq.NewRow();

                        dw["CODIGO"] = dt.Rows[i]["CODIGO"].ToString();
                        dw["DESCRIPCION"] = dt.Rows[i]["DESCRIPCION"].ToString();
                        dtBloq.Rows.Add(dw);
                    }
                }
                else
                {
                    if (dt.Rows[i]["CODIGO"].ToString() == "4" || dt.Rows[i]["CODIGO"].ToString() == "5" || dt.Rows[i]["CODIGO"].ToString() == "6")
                    {
                        DataRow dw = dtBloq.NewRow();

                        dw["CODIGO"] = dt.Rows[i]["CODIGO"].ToString();
                        dw["DESCRIPCION"] = dt.Rows[i]["DESCRIPCION"].ToString();
                        dtBloq.Rows.Add(dw);
                    }
                }
            }

            ddlListaBloqueo.DataSource = null;
            ddlListaBloqueo.DataBind();

            ddlListaBloqueo.DataValueField = "CODIGO";
            ddlListaBloqueo.DataTextField = "DESCRIPCION";

            ddlListaBloqueo.DataSource = dtBloq;
            ddlListaBloqueo.DataBind();

            divBloqDefinitivo.Visible = true;
        }
        //----

        //----CANCELCION DE TARJETA
        if (ddlTipoBloqueo.SelectedValue == "CT")
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[i]["CODIGO"].ToString() == "1" || dt.Rows[i]["CODIGO"].ToString() == "2" || dt.Rows[i]["CODIGO"].ToString() == "3")
                {
                    DataRow dw = dtBloq.NewRow();

                    dw["CODIGO"] = dt.Rows[i]["CODIGO"].ToString();
                    dw["DESCRIPCION"] = dt.Rows[i]["DESCRIPCION"].ToString();

                    dtBloq.Rows.Add(dw);
                }
            }

            ddlListaBloqueo.DataSource = null;
            ddlListaBloqueo.DataBind();

            ddlListaBloqueo.DataValueField = "CODIGO";
            ddlListaBloqueo.DataTextField = "DESCRIPCION";

            ddlListaBloqueo.DataSource = dtBloq;
            ddlListaBloqueo.DataBind();

            divBloqDefinitivo.Visible = true;
        }
        //----
    }
}