using CapaDatosObjetos;
using CapaDeDatosCommons;
using CapaDeDatosTarjetasCredito;
using CapaDeValidacion;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Neodynamic.SDK.Web;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TarjetasCredito_TCDiferidos : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "TAR_CONSUL_DIFERIDOS";
    r2d2 r = new r2d2();

    protected decimal totalValorNoPagado = 0;

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    List<MovimientosCicloDiferir> listaMovimientosCiclo = new List<MovimientosCicloDiferir>();

    protected void Page_Load(object sender, EventArgs e)
    {
        preparaImpresionNeo();

        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OkButtonPressed);

        if (!IsPostBack)
        {
            if (Session["usuarios"] == null)
                Response.Redirect("~/Default.aspx");

            if (((objUsario)Session["usuarios"]).SCodSuc == "0")
            {
                OKMessageBox2.ShowMessage("No se puede ingresar con la sucursal 0 Administración General.");
                return;
            }

            string sMensajeError, sEtiqueta;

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

            this.fillDropDownListTipoDiferido();
            if (int.Parse(ddlTipoDiferido.SelectedValue) == 0)
                txtValorDiferido.Enabled = false;

            divPeriodo.Visible = false;
            rblTipoBusqueda_SelectedIndexChanged(null, null);
            divConsumoTotal.Visible = false;
            divConsumoCiclo.Visible = false;
            divErrorDiferidoConsumos.Visible = false;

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

    #region DIFERIDOS

    protected void btnBuscarSocio_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "~/ListadoSocioPopupIngre.aspx?tipo=1");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    private void nuevo()
    {
        grdListaTarjetas.DataSource = null;
        grdListaTarjetas.DataBind();
        lblCupoAsignado.Text = null;
        lblIDTarjeta.Text = null;
        lblValorMinimo.Text = null;
        lblValorTotal.Text = null;
        txtValorDiferido.Text = null;
        ddlPeriodo.Items.Clear();
    }

    protected void btnConsultas_Click(object sender, EventArgs e)
    {
        string Respuestas = "", sMensajeError, sEtiqueta;

        string sPVError, sError;

        string tipoBusqueda = "CODIGO";
        string cedula = "";
        try
        {
            nuevo();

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
            (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_diferir_consumos.php?wsdl", lblUsuario.Text, lblContrasena.Text, "ConsultaTarjetasActivas", "cedula", cedula, out Respuestas, out sMensajeError, out sEtiqueta);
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

                        DataSet ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarDatosSql("select cuen_numero_cuenta from tc_tarjetas_activas where id_numero_tarjeta = " + wordsChars[0], out sError));

                        dw["ID_TARJETA"] = wordsChars[0];
                        dw["NUM_TARJETA_REAL_ENMASCARADA"] = wordsChars[1];
                        dw["ESTADO_PLASTICO"] = wordsChars[2];
                        dw["CUEN_NUMERO_CUENTA"] = ds.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString();

                        dataSDTDATOS.Rows.Add(dw);
                    }


                    grdListaTarjetas.DataSource = dataSDTDATOS;
                    grdListaTarjetas.DataBind();

                    btnBuscar_Click(null, null);
                }
                else
                {
                    OKMessageBox1.ShowMessage(Respuestas, "MENSAJE WS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTAR TARJETAS", "" + ex + " == " + Respuestas, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    private void _ConsultarDiferidos(string sIDTarjeta, out string sMensajeError, out string sEtiqueta)
    {
        string Respuestas;

        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            if (String.IsNullOrEmpty(sIDTarjeta))
            {
                sEtiqueta = "Información";
                sMensajeError = "Primero tiene que realizar Consulta Saldos.";
                return;
            }

            (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_diferir_consumos.php?wsdl", lblUsuario.Text, lblContrasena.Text, "ConsultaConsumosDiferir", "tarjeta", sIDTarjeta,
                                                 out Respuestas, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                int iposY = 0;
                int iposX = 0;

                iposX = Respuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = Respuestas.IndexOf("</return>");

                Respuestas = Respuestas.Substring(iposX, iposY - iposX);
                log.Info(String.Format("WS_ConsultaConsumosDiferir: {0}\n", Respuestas));
                char[] delimiterChars = { '|' };
                string[] words = Respuestas.Split(delimiterChars);

                if (words.Length != 1)
                {
                    lblIDTarjeta.Text = words[0];
                    lblValorMinimo.Text = words[1].Replace(",", "");
                    lblValorTotal.Text = words[2].Replace(",", "");
                }
                else
                {
                    sEtiqueta = "MENSAJE_WS";
                    sMensajeError = words[0];
                    return;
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
                //log.Info(String.Format("WS_ConsultaSaldo: {0}\n", Respuestas));
                char[] delimiterChars = { '|' };
                string[] words = Respuestas.Split(delimiterChars);

                if (words.Length != 1)
                {
                    lblValorMinimo.Text = words[3].Replace(",", "");
                    lblCupoAsignado.Text = words[7].Replace(",", "");
                }
                else
                {
                    sEtiqueta = "MENSAJE_WS";
                    sMensajeError = words[0];
                    return;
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
            btnRegistrarDiferido.Enabled = true;

            if (e.CommandName == "ConsultaSaldos")
            {
                for (int i = 0; i < grdListaTarjetas.Rows.Count; i++)
                    grdListaTarjetas.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());
                lblIDTarjeta.Text = ((Label)grdListaTarjetas.Rows[sNUMROW].FindControl("lblIDTarjetaGRDLSTTAR")).Text;

                ddlTipoDiferido_SelectedIndexChanged(null, null);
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

    protected void btnNuevoAvance_Click(object sender, EventArgs e)
    {
        Response.Redirect("TCDiferidos.aspx");
    }

    private void guardarDiferidos(string numeroTarjeta, string valorMinimo, string valorTotal, string valorDiferido, string formaPago, string plazo, DataSet ds,

                               string sURL, string sUsuario, string sContraseña, string sSoapAccion, string sTipoElemento, string sDatosPago,
                               out string sOUTSecuenciaDiferido, out string sMensajeWS,
                               out string sMensajeError, out string sEtiqueta)
    {
        string sPVError = "", sError = "", sMensajeErrorWebServices;

        sEtiqueta = "";
        sMensajeError = "";
        sMensajeWS = "";

        sOUTSecuenciaDiferido = "";
        string tasaNominal = ddlPeriodo.SelectedValue != "1" ? lblTasaNominal.Text : "0";

        try
        {
            if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).GuardaDiferidos(numeroTarjeta, valorMinimo.Replace(",", ""), valorTotal, valorDiferido,
                                                                                          formaPago, plazo, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                          ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, ds, "DI", tasaNominal,


                                                                                        //--DATOS WEB SERVICES
                                                                                        sURL, sUsuario, sContraseña, sSoapAccion, sTipoElemento, sDatosPago,
                                                                                        out sMensajeErrorWebServices, out sMensajeWS, out sOUTSecuenciaDiferido,
                                                                                        out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    if (sMensajeErrorWebServices.Length != 0)
                    {
                        sEtiqueta = "ERROR_WS";
                        sMensajeError = sMensajeErrorWebServices;
                        return;
                    }
                    if (sMensajeWS.Length != 0)
                    {
                        sEtiqueta = "ERROR_WS";
                        return;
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

    protected void btnRegistrarDiferido_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta, sDatosPago, sOUTNumeroAutorizacion, sOUTSecuenciaDiferido, sPeriodo, sFormaPago, sRespuestas, sMensajeWS;
        string dia;
        try
        {
            dia = System.DateTime.Now.ToString("dd");
            if (txtValorDiferido.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el valor a diferir.");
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

            for (int i = 0; i < grdTablaAmortizacion.Rows.Count; i++)
            {
                DataRow dw = dt.NewRow();

                dw["NUM_CUOTA"] = ((Label)grdTablaAmortizacion.Rows[i].FindControl("lblNumeroCuotaGRDTABAMOR")).Text;
                dw["VALOR_CUOTA"] = Convert.ToDecimal(((Label)grdTablaAmortizacion.Rows[i].FindControl("lblValorCuotaGRDTABAMOR")).Text).ToString("#####0.00");
                dw["INTERES"] = Convert.ToDecimal(((Label)grdTablaAmortizacion.Rows[i].FindControl("lblInteresGRDTABAMOR")).Text).ToString("#####0.00");
                dw["CAPITAL"] = Convert.ToDecimal(((Label)grdTablaAmortizacion.Rows[i].FindControl("lblCapitalGRDTABAMOR")).Text).ToString("#####0.00");
                dw["SALDO"] = Convert.ToDecimal(((Label)grdTablaAmortizacion.Rows[i].FindControl("lblSaldoGRDTABAMOR")).Text).ToString("#####0.00");
                dw["TOTAL"] = Convert.ToDecimal(lblTotalTabla.Text).ToString("#####0.00");
                dw["TOTAL_INTERES"] = Convert.ToDecimal(lblTotalInteres.Text).ToString("#####0.00");
                dw["VALOR_SOLCA"] = Convert.ToDecimal(lblValorSolca.Text).ToString("#####0.00");
                dw["FPAGO"] = ((Label)grdTablaAmortizacion.Rows[i].FindControl("lblFPagoGRDTABAMOR")).Text;

                dt.Rows.Add(dw);
            }

            ds.Tables.Add(dt);
            #endregion

            //--Aplica para CONSUMO TOTAL
            if (ddlTipoDiferido.SelectedValue == "2")
            {
                if (Convert.ToDecimal(lblValorMinimo.Text) != 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que cancelar el pago mínimo para realizar el diferido.<br> Valor mínimo: " + lblValorMinimo.Text, "MENSAJE");
                    return;
                }
            }

            #region Se considera solo cuando el tipo de diferido es por CONSUMO DEL MES
            //--Se obtiene token para consumir WS que actualiza movimientos CICLO
            string token = this.GetTokenApplication();
            List<MovimientosCicloDiferir> movimientos = new List<MovimientosCicloDiferir>();
            if (ddlTipoDiferido.SelectedValue == "1")
            {
                if (token == null)
                {
                    OKMessageBox1.ShowMessage("Error al verificar el usuario de aplicación. Informe a Sistemas", "Información");
                    return;
                }

                // Recuperar la lista desde ViewState
                movimientos = ViewState["MovimientosCicloDiferirList"] as List<MovimientosCicloDiferir>;
                if (movimientos == null)
                {
                    // Si es nulo, cargar los datos nuevamente o manejar el error adecuadamente
                    movimientos = new List<MovimientosCicloDiferir>();
                    OKMessageBox1.ShowMessage("No existe listado de movimientos ciclo a diferir");
                    return;
                }

                //PRUEBA
                //foreach (MovimientosCicloDiferir mov in movimientos)
                //{
                //    log.Info(String.Format("TESTING -----> MOV DIFERIR. VALOR: {0}, LOTE: {1}, isSELECTED: {2} \n", mov.ValorNoPagado, mov.Lote, mov.isSelected));
                //}
            }
            #endregion

            sDatosPago = lblIDTarjeta.Text + "|" + txtValorDiferido.Text + "|" + ddlPeriodo.SelectedValue;

            /*(new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_diferir_consumos.php?wsdl", lblUsuario.Text, lblContrasena.Text, "RegistraDifieralo", "datos", sDatosPago, out sRespuestas, out sMensajeError, out sEtiqueta);
            lblNumeroAutorizacion.Text = sRespuestas + " " + sDatosPago;
            OKMessageBox1.ShowMessage(sRespuestas);*/

            guardarDiferidos(lblIDTarjeta.Text, lblValorMinimo.Text, lblValorTotal.Text, txtValorDiferido.Text, "DIFERIDO", ddlPeriodo.SelectedValue, ds,
                          lblURL.Text + "servicio_diferir_consumos.php?wsdl", lblUsuario.Text, lblContrasena.Text, "RegistraDifieralo", "datos", sDatosPago, out sOUTSecuenciaDiferido, out sMensajeWS,
                          out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sMensajeWS.Length == 0)
                {
                    lblSecuenciaDiferido.Text = sOUTSecuenciaDiferido;
                    envioCorreoElectrico();

                    //----Procesa WS actualiza movimientos, siempre que sea por CONSUMO DEL MES
                    if (ddlTipoDiferido.SelectedValue == "1")
                    {
                        clsCallApiCrea apiCrea = new clsCallApiCrea();
                        string sURL = apiCrea.getURL("ServiciosTCService.svc/actualizaMovimientosCiclo");
                        var paremetros = new RequestActualizaMovimientoCiclo() { codigoSocio = txtCodigoSocio.Text, idTarjeta = lblIDTarjeta.Text, lista = movimientos };
                        var jsonRequest = new JavaScriptSerializer().Serialize(paremetros);

                        var updateMovimiento = apiCrea.MethodPostGeneric<clsRespuestasJSON>(token, sURL, jsonRequest, txtCodigoSocio.Text);
                        log.Info(String.Format("RESPUESTA ACTULIZA MOVIMIENTOS: CODE: {0}, DESCRIPCION: {1} \n", updateMovimiento.CodigoError, updateMovimiento.DescripcionError));
                    }

                    this.cleanFormulario();
                    OKMessageBox1.ShowMessage("Transancción Exitosa");
                }
                else
                {
                    if (sEtiqueta == "ERROR_WS")
                    {
                        OKMessageBox1.ShowMessage(sMensajeWS, sEtiqueta);
                        return;
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeWS, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: GUARDAR DIFERIDOS", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: GUARDAR DIFERIDOS");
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
    #endregion

    #region ENVIO CORREO ELECTRONICO
    private void envioCorreoElectrico()
    {
        string rutaArchivo, sError, sMensajeError, sEtiqueta;

        try
        {
            tablaAmortizacion(lblIdentificacion.Text, lblSecuenciaDiferido.Text, out rutaArchivo, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                DataSet dsDat = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarDatosSql("select * from socios where codigo_socio = " + txtCodigoSocio.Text, out sError));
                if (sError.Length == 0)
                {
                    string sCuerpo = "Estimado(a) socio(a) su diferido de  $" + Convert.ToDecimal(txtValorDiferido.Text).ToString("###,##0.00") + " se realizo correctamente, a continuación se adjunta el archivo con la tabla de amortización. ";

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
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: ENVIO_CORREO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
        }
    }
    #endregion

    #region TABLA DE AMORTIZACION
    private void tablaAmortizacion(string cedulaSocio, string numeroDiferido, out string rutaArchvio, out string mensajeError, out string etiqueta)
    {
        string sError, Respuestas, numeroTarjetaReal, sPVError;

        etiqueta = "";
        mensajeError = "";
        rutaArchvio = "";

        try
        {
            string procentajeSolca = "0.5";
            Decimal valorSolca = 0;

            DataSet ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).listaDiferidosTarjetas("NS", numeroDiferido,
                                                                                                       ((objUsario)Session["usuarios"]).SCodigoUser, "",
                                                                                                       "01/01/1900", "01/01/1900", out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    etiqueta = "MENSAJE_BD : DATOS IMPRESION TABLA AMORTIZACIÓN";
                    mensajeError = sPVError;
                    return;
                }
            }
            else
            {
                etiqueta = "ERROR : DATOS IMPRESION TABLA AMORTIZACIÓN";
                mensajeError = sError;
                return;
            }

            if (ds.Tables[0].Rows.Count == 0)
            {
                etiqueta = "MENSAJE : TABLA AMORTIZACION";
                mensajeError = "No existe información con el número de autorización seleccionado: " + numeroDiferido;
                return;
            }


            DataSet dsTab = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarDatosSql("select * from tc_tabla_amortizacion where numero_autorizacion = " + numeroDiferido + " order by num_cuota", out sError));
            if (sError.Length != 0)
            {
                etiqueta = "ERROR : DATOS TABLA AMORTIZACIÓN";
                mensajeError = sError;
                return;
            }

            if (dsTab.Tables[0].Rows.Count == 0)
            {
                etiqueta = "MENSAJE : DETALLE TABLA AMORTIZACION";
                mensajeError = "No existe detalle de la tabla de amortización: " + numeroDiferido;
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

                PdfPCell celd5 = new PdfPCell(new Phrase("Nro. de Diferido TC: ", letraTabla));
                celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd5);

                PdfPCell celd6 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["secuencia_diferido"].ToString(), letravalor));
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

                PdfPCell celd10 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["secuencia_diferido"].ToString(), letravalor));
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

                PdfPCell celd32 = new PdfPCell(new Phrase("$" + Convert.ToDecimal(ds.Tables[0].Rows[0]["valor_diferido"].ToString()).ToString("#####0.00"), letravalor));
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

                valorSolca = (Convert.ToDecimal(procentajeSolca) / 100) * Convert.ToDecimal(ds.Tables[0].Rows[0]["valor_diferido"].ToString());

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

    #region DIFERIDOS REALIZADOS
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

    private void listaDiferidosRealizados(out string sMensajeError, out string sEtiqueta)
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

            DataSet ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).listaDiferidosTarjetas(rblTipoBusqueda.SelectedValue, codigoSocio,
                                                                                                    ((objUsario)Session["usuarios"]).SCodigoUser, numeroTarjeta,
                                                                                                    TxtFechaInicial.Text, txtFechaFinal.Text, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        grdDiferidosRealizados.DataSource = ds.Tables[0];
                        grdDiferidosRealizados.DataBind();
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD: DIFERIDOS REALIZADOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DIFERIDOS REALIZADOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception: DIFERIDOS REALIZADOS";
            sMensajeError = "" + ex;
        }
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        listaDiferidosRealizados(out sMensajeError, out sEtiqueta);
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

    private void ImpresionPDF(DataTable dt, out string sMensajeError, out string sEtiqueta)
    {
        string Respuestas, tarjetaRealEnmascarada;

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
                DataSet ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).listaDiferidosTarjetas("NS", dt.Rows[i]["SECUENCIA_DIFERIDO"].ToString(),
                                                                                                       ((objUsario)Session["usuarios"]).SCodigoUser, "",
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

                DataSet dsTab = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarDatosSql("select * from tc_tabla_amortizacion where numero_autorizacion = " + dt.Rows[i]["SECUENCIA_DIFERIDO"].ToString() + " order by num_cuota", out sError));
                //DataSet dsTab = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarDatosSql("select * from tc_tabla_amortizacion where numero_autorizacion = '1030' order by num_cuota", out sError));
                if (sError.Length != 0)
                {
                    sEtiqueta = "ERROR : DATOS TABLA AMORTIZACIÓN";
                    sMensajeError = sError;
                    return;
                }

                (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_diferir_consumos.php?wsdl", lblUsuario.Text, lblContrasena.Text, "ConsultaTarjetasActivas", "cedula", ds.Tables[0].Rows[0]["mcli_numero_id"].ToString(), out Respuestas, out sMensajeError, out sEtiqueta);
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
                        tarjetaRealEnmascarada = wordsChars[1];
                    }
                    else
                    {
                        sEtiqueta = "ERROR WS: DATOS";
                        sMensajeError = Respuestas;
                        return;
                    }
                }
                else
                {
                    return;
                }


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

                PdfPCell celd = new PdfPCell(new Phrase("DIFERIDO TARJETA DE CRÉDITO\n", letravalorTot));
                celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd.HorizontalAlignment = Element.ALIGN_CENTER;
                tTitIni.AddCell(celd);

                celd = new PdfPCell(new Phrase("FO-SE-014 V02 USO INTERNO\n", letraFO));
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

                if (ds.Tables[0].Rows[0]["tasa_nominal"].ToString() != "0")
                {
                    PdfPCell celd1a = new PdfPCell(new Phrase("Tasa de Interés Nominal: ", letraTabla));
                    celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1a.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd1a);

                    PdfPCell celd2a = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["tasa_nominal"].ToString() + "%", letravalor));
                    celd2a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd2a.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd2a.UseVariableBorders = true;
                    celd2a.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    celd2a.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd2a);
                }
                else
                {
                    PdfPCell celd1a = new PdfPCell(new Phrase(" ", letraTabla));
                    celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1a.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd1a);

                    PdfPCell celd2a = new PdfPCell(new Phrase(" ", letravalor));
                    celd2a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2a.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd2a);
                }

                PdfPCell celdVACIA = new PdfPCell(new Phrase("  \n", letravalor));
                celdVACIA.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdVACIA.HorizontalAlignment = Element.ALIGN_LEFT;
                celdVACIA.Colspan = 4;
                tInfoBasica.AddCell(celdVACIA);

                PdfPCell celd3 = new PdfPCell(new Phrase("Número de Tarjeta: ", letraTabla));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd3);

                PdfPCell celd4 = new PdfPCell(new Phrase(tarjetaRealEnmascarada, letravalor));//--ds.Tables[0].Rows[0]["id_numero_tarjeta"].ToString()
                celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                celd4.UseVariableBorders = true;
                celd4.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                tInfoBasica.AddCell(celd4);

                PdfPCell celd5 = new PdfPCell(new Phrase("Nro. de Diferido TC: ", letraTabla));
                celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd5);

                PdfPCell celd6 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["secuencia_diferido"].ToString(), letravalor));
                celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd6);
                //----

                //----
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

                PdfPCell celd10 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["secuencia_diferido"].ToString(), letravalor));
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
                //----

                //----
                PdfPCell celdVACIA0 = new PdfPCell(new Phrase("  \n", letravalor));
                celdVACIA0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdVACIA0.HorizontalAlignment = Element.ALIGN_LEFT;
                celdVACIA0.Colspan = 4;
                tInfoBasica.AddCell(celdVACIA0);
                //----

                //----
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
                //----

                //----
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
                //----

                //----
                PdfPCell celd27 = new PdfPCell(new Phrase("Tipo de Diferido: ", letraTabla));
                celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd27.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd27);

                PdfPCell celd28 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["tipo_diferido"].ToString(), letravalor));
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
                //----

                //----
                PdfPCell celd31 = new PdfPCell(new Phrase("Monto del diferido: ", letraTabla));
                celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd31.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoBasica.AddCell(celd31);

                PdfPCell celd32 = new PdfPCell(new Phrase("$" + Convert.ToDouble(ds.Tables[0].Rows[0]["valor_diferido"].ToString()).ToString("###,##0.00"), letravalor));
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

                PdfPCell celd36 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["plazo"].ToString(), letravalor));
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

                if (dsTab.Tables[0].Rows.Count != 0)
                {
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
                }
                else
                {
                    PdfPCell celd39 = new PdfPCell(new Phrase("Valor de la cuota: ", letraTabla));
                    celd39.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd39.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tInfoBasica.AddCell(celd39);

                    PdfPCell celd40 = new PdfPCell(new Phrase("$0.00", letravalor));
                    celd40.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd40.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd40.UseVariableBorders = true;
                    celd40.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tInfoBasica.AddCell(celd40);
                }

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

                decimal totalInteres = 0;

                if (dsTab.Tables[0].Rows.Count > 0)
                {
                    for (int j = 0; j < dsTab.Tables[0].Rows.Count; j++)
                        totalInteres += Convert.ToDecimal(dsTab.Tables[0].Rows[j]["INTERES"].ToString());
                }

                PdfPCell celd44 = new PdfPCell(new Phrase("$" + totalInteres.ToString("###,##0.00"), letravalor));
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
                + objUse.SNomApe, letraTabla));
                celd49.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd49.HorizontalAlignment = Element.ALIGN_CENTER;
                celd49.Colspan = 2;
                tInfoBasica.AddCell(celd49);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    PdfPCell celd50 = new PdfPCell(new Phrase("__________________________________\n\n"
                    + ds.Tables[0].Rows[0]["nombre_socio"].ToString(), letraTabla));
                    celd50.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd50.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd50.Colspan = 2;
                    tInfoBasica.AddCell(celd50);
                }
                else
                {
                    PdfPCell celd50 = new PdfPCell(new Phrase("__________________________________\n\n"
                    + "\n", letraTabla));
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

                #region TABLA DE AMORTIZACION
                try
                {
                    string procentajeSolca = "0.5";
                    Decimal valorSolca = 0;

                    if (dsTab.Tables[0].Rows.Count != 0)
                    {
                        Doc.NewPage();

                        Font letraTabAmortiza = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
                        Font letravalorTab = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.NORMAL);
                        Font letravalTotTab = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);

                        PdfPTable tTabCab = new PdfPTable(1);
                        tTabCab.WidthPercentage = 100;
                        tTabCab.TotalWidth = page.Width - 90;
                        tTabCab.HorizontalAlignment = 0;
                        float[] widthsttTabCab = new float[] { .5f };
                        tTabCab.SetWidths(widthsttTabCab);

                        PdfPTable tTitCuadroTab = new PdfPTable(2);
                        tTitCuadroTab.WidthPercentage = 100;
                        tTitCuadroTab.HorizontalAlignment = 0;
                        float[] widthstTitCuadroTab = new float[] { .2f, .5f };
                        tTitCuadroTab.SetWidths(widthstTitCuadroTab);
                        if (i == 1 || aux1 == 2)
                            tTitCuadroTab.SpacingBefore = 130;

                        iTextSharp.text.Image imagenTab = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\AvanDifBloc_cab.jpg");
                        imagenTab.BorderWidth = 0;
                        imagenTab.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
                        imagenTab.UseVariableBorders = true;
                        imagenTab.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                        float percentageTab = 0.0f;
                        percentageTab = 100 / imagenTab.Width;
                        imagenTab.ScalePercent(percentageTab * 100);
                        imagenTab.ScaleAbsolute(130, 40);

                        PdfPCell celdTab = new PdfPCell(new Phrase("TABLA DE AMORTIZACIÓN DIFERIDO TARJETA DE CRÉDITO", letravalTotTab));
                        celdTab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdTab.HorizontalAlignment = Element.ALIGN_CENTER;
                        tTabCab.AddCell(celdTab);

                        PdfPCell celdaImgTab = new PdfPCell((imagenTab));
                        celdaImgTab.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celdaImgTab.UseVariableBorders = true;
                        celdaImgTab.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                        celdaImgTab.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                        celdaImgTab.PaddingTop = 0f;
                        celdaImgTab.PaddingBottom = 0f;
                        celdaImgTab.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                        celdaImgTab.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                        tTitCuadroTab.AddCell(celdaImgTab);

                        PdfPCell celdaImg1Tab = new PdfPCell((tTabCab));
                        celdaImg1Tab.HorizontalAlignment = Element.ALIGN_CENTER;
                        celdaImg1Tab.UseVariableBorders = true;
                        celdaImg1Tab.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                        celdaImg1Tab.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                        celdaImg1Tab.PaddingTop = 0f;
                        celdaImg1Tab.PaddingBottom = 0f;
                        celdaImg1Tab.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                        celdaImg1Tab.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                        tTitCuadroTab.AddCell(celdaImg1Tab);

                        Doc.Add(tTitCuadroTab);
                        //---

                        //---
                        PdfPTable tInfoBasicaTab = new PdfPTable(4);
                        tInfoBasicaTab.WidthPercentage = 90;
                        tInfoBasicaTab.TotalWidth = page.Width - 90;
                        tInfoBasicaTab.HorizontalAlignment = 1;
                        float[] widthsInfotInfoBasicaTab = new float[] { .3f, .4f, .3f, .4f };
                        tInfoBasicaTab.SetWidths(widthsInfotInfoBasicaTab);
                        //---

                        //---
                        PdfPCell celd1T = new PdfPCell(new Phrase("Fecha: ", letraTabAmortiza));
                        celd1T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1T.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasicaTab.AddCell(celd1T);

                        PdfPCell celd2T = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["fecha_registro"].ToString(), letravalorTab));
                        celd2T.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd2T.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd2T.UseVariableBorders = true;
                        celd2T.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        celd2T.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasicaTab.AddCell(celd2T);

                        PdfPCell celd1aT = new PdfPCell(new Phrase(" ", letraTabAmortiza));
                        celd1aT.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1aT.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasicaTab.AddCell(celd1aT);

                        PdfPCell celd2aT = new PdfPCell(new Phrase(" ", letravalorTab));
                        celd2aT.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd2aT.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoBasicaTab.AddCell(celd2aT);
                        //---

                        //---
                        PdfPCell celdVACIAT = new PdfPCell(new Phrase("  \n", letravalorTab));
                        celdVACIAT.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdVACIAT.HorizontalAlignment = Element.ALIGN_LEFT;
                        celdVACIAT.Colspan = 4;
                        tInfoBasicaTab.AddCell(celdVACIAT);
                        //---

                        //---
                        PdfPCell celd3T = new PdfPCell(new Phrase("Número de Tarjeta: ", letraTabAmortiza));
                        celd3T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd3T.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasicaTab.AddCell(celd3T);

                        PdfPCell celd4T = new PdfPCell(new Phrase(tarjetaRealEnmascarada, letravalorTab));//--ds.Tables[0].Rows[0]["id_numero_tarjeta"].ToString()
                        celd4T.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd4T.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd4T.UseVariableBorders = true;
                        celd4T.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasicaTab.AddCell(celd4T);

                        PdfPCell celd5T = new PdfPCell(new Phrase("Nro. de Diferido TC: ", letraTabla));
                        celd5T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd5T.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasicaTab.AddCell(celd5T);

                        PdfPCell celd6T = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["secuencia_diferido"].ToString(), letravalor));
                        celd6T.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd6T.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoBasicaTab.AddCell(celd6T);
                        //--

                        //--
                        PdfPCell celd7T = new PdfPCell(new Phrase("Tipo de tarjeta: ", letraTabAmortiza));
                        celd7T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd7T.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasicaTab.AddCell(celd7T);

                        PdfPCell celd8T = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["tipo_tarjeta"].ToString(), letravalorTab));
                        celd8T.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd8T.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd8T.UseVariableBorders = true;
                        celd8T.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasicaTab.AddCell(celd8T);

                        PdfPCell celd9T = new PdfPCell(new Phrase("Nro. de solicitud: ", letraTabAmortiza));
                        celd9T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd9T.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasicaTab.AddCell(celd9T);

                        PdfPCell celd10T = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["secuencia_diferido"].ToString(), letravalorTab));
                        celd10T.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd10T.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoBasicaTab.AddCell(celd10T);
                        //---

                        //---
                        PdfPCell celd11T = new PdfPCell(new Phrase("Modelo: ", letraTabAmortiza));
                        celd11T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd11T.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasicaTab.AddCell(celd11T);

                        PdfPCell celd12T = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["modelo"].ToString(), letravalorTab));
                        celd12T.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd12T.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd12T.UseVariableBorders = true;
                        celd12T.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        celd12T.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasicaTab.AddCell(celd12T);

                        PdfPCell celd13T = new PdfPCell(new Phrase("Agencia: ", letraTabAmortiza));
                        celd13T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd13T.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasicaTab.AddCell(celd13T);

                        PdfPCell celd14T = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["descripcion_sucursal"].ToString(), letravalorTab));
                        celd14T.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd14T.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd14T.UseVariableBorders = true;
                        celd14T.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        celd14T.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasicaTab.AddCell(celd14T);
                        //--

                        //--
                        PdfPCell celdVACIA0T = new PdfPCell(new Phrase("  \n", letravalorTab));
                        celdVACIA0T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdVACIA0T.HorizontalAlignment = Element.ALIGN_LEFT;
                        celdVACIA0T.Colspan = 4;
                        tInfoBasicaTab.AddCell(celdVACIA0T);
                        //--

                        //--
                        PdfPCell celd15T = new PdfPCell(new Phrase("Identificación: ", letraTabAmortiza));
                        celd15T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd15T.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasicaTab.AddCell(celd15T);

                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            PdfPCell celd16 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["mcli_numero_id"].ToString(), letravalorTab));
                            celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd16.UseVariableBorders = true;
                            celd16.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                            tInfoBasicaTab.AddCell(celd16);
                        }
                        else
                        {
                            PdfPCell celd16 = new PdfPCell(new Phrase(" ", letravalorTab));
                            celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd16.UseVariableBorders = true;
                            celd16.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                            tInfoBasicaTab.AddCell(celd16);
                        }

                        PdfPCell celd17T = new PdfPCell(new Phrase(" ", letraTabAmortiza));
                        celd17T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd17T.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasicaTab.AddCell(celd17T);

                        PdfPCell celd18T = new PdfPCell(new Phrase("  ", letravalorTab));
                        celd18T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd18T.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoBasicaTab.AddCell(celd18T);
                        //---

                        //---
                        PdfPCell celd19T = new PdfPCell(new Phrase("Socio: ", letraTabAmortiza));
                        celd19T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd19T.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasicaTab.AddCell(celd19T);

                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            PdfPCell celd20 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["nombre_socio"].ToString(), letravalorTab));
                            celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd20.UseVariableBorders = true;
                            celd20.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                            celd20.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                            tInfoBasicaTab.AddCell(celd20);
                        }
                        else
                        {
                            PdfPCell celd20 = new PdfPCell(new Phrase(" ", letravalorTab));
                            celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd20.UseVariableBorders = true;
                            celd20.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                            celd20.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                            tInfoBasicaTab.AddCell(celd20);

                        }

                        PdfPCell celd21T = new PdfPCell(new Phrase(" ", letraTabAmortiza));
                        celd21T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd21T.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasicaTab.AddCell(celd21T);

                        PdfPCell celd22T = new PdfPCell(new Phrase("  ", letravalorTab));
                        celd22T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd22T.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoBasicaTab.AddCell(celd22T);

                        PdfPCell celdVACIA1T = new PdfPCell(new Phrase("  \n", letravalorTab));
                        celdVACIA1T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdVACIA1T.HorizontalAlignment = Element.ALIGN_LEFT;
                        celdVACIA1T.Colspan = 4;
                        tInfoBasicaTab.AddCell(celdVACIA1T);
                        //---

                        //Tasa Nominal
                        PdfPCell celd1TID = new PdfPCell(new Phrase("Tasa de Interés Nominal: ", letraTabla));
                        celd1TID.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1TID.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasicaTab.AddCell(celd1TID);

                        PdfPCell celd1TIDa = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["tasa_nominal"].ToString() + "%", letravalor));
                        celd1TIDa.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd1TIDa.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd1TIDa.UseVariableBorders = true;
                        celd1TIDa.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasicaTab.AddCell(celd1TIDa);

                        PdfPCell celd1TIDb = new PdfPCell(new Phrase(" ", letraTabAmortiza));
                        celd1TIDb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1TIDb.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasicaTab.AddCell(celd1TIDb);

                        PdfPCell celd1TIDc = new PdfPCell(new Phrase(" ", letravalorTab));
                        celd1TIDc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1TIDc.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoBasicaTab.AddCell(celd1TIDc);
                        //---

                        //---
                        PdfPCell celd31T = new PdfPCell(new Phrase("Monto del diferido: ", letraTabAmortiza));
                        celd31T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd31T.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasicaTab.AddCell(celd31T);

                        PdfPCell celd32T = new PdfPCell(new Phrase("$" + Convert.ToDecimal(ds.Tables[0].Rows[0]["valor_diferido"].ToString()).ToString("###,##0.00"), letravalor));
                        celd32T.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd32T.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd32T.UseVariableBorders = true;
                        celd32T.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasicaTab.AddCell(celd32T);

                        PdfPCell celd33T = new PdfPCell(new Phrase(" ", letraTabAmortiza));
                        celd33T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd33T.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasicaTab.AddCell(celd33T);

                        PdfPCell celd34T = new PdfPCell(new Phrase(" ", letravalorTab));
                        celd34T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd34T.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoBasicaTab.AddCell(celd34T);
                        //---

                        //---
                        PdfPCell celd35T = new PdfPCell(new Phrase("Cuotas: ", letraTabAmortiza));
                        celd35T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd35T.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasicaTab.AddCell(celd35T);

                        PdfPCell celd36T = new PdfPCell(new Phrase(dsTab.Tables[0].Rows[dsTab.Tables[0].Rows.Count - 1]["num_cuota"].ToString(), letravalorTab));
                        celd36T.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd36T.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd36T.UseVariableBorders = true;
                        celd36T.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasicaTab.AddCell(celd36T);

                        PdfPCell celd37T = new PdfPCell(new Phrase(" ", letraTabAmortiza));
                        celd37T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd37T.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasicaTab.AddCell(celd37T);

                        PdfPCell celd38T = new PdfPCell(new Phrase(" ", letravalorTab));
                        celd38T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd38T.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoBasicaTab.AddCell(celd38T);
                        //---

                        //---
                        PdfPCell celd39T = new PdfPCell(new Phrase("Valor de la cuota: ", letraTabAmortiza));
                        celd39T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd39T.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasicaTab.AddCell(celd39T);

                        PdfPCell celd40T = new PdfPCell(new Phrase("$" + dsTab.Tables[0].Rows[0]["valor_cuota"].ToString(), letravalorTab));
                        celd40T.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd40T.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd40T.UseVariableBorders = true;
                        celd40T.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasicaTab.AddCell(celd40T);

                        PdfPCell celd41T = new PdfPCell(new Phrase(" ", letraTabAmortiza));
                        celd41T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd41T.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasicaTab.AddCell(celd41T);

                        PdfPCell celd42T = new PdfPCell(new Phrase(" ", letravalorTab));
                        celd42T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd42T.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoBasicaTab.AddCell(celd42T);
                        //---

                        //---
                        PdfPCell celd43T = new PdfPCell(new Phrase("Valor Solca: ", letraTabAmortiza));
                        celd43T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd43T.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasicaTab.AddCell(celd43T);

                        valorSolca = (Convert.ToDecimal(procentajeSolca) / 100) * Convert.ToDecimal(ds.Tables[0].Rows[0]["valor_diferido"].ToString());

                        PdfPCell celd44T = new PdfPCell(new Phrase("$" + valorSolca.ToString("###,##0.00"), letravalorTab));
                        celd44T.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd44T.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd44T.UseVariableBorders = true;
                        celd44T.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        celd44T.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                        tInfoBasicaTab.AddCell(celd44T);

                        PdfPCell celd45T = new PdfPCell(new Phrase(" ", letraTabAmortiza));
                        celd45T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd45T.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tInfoBasicaTab.AddCell(celd45T);

                        PdfPCell celd46T = new PdfPCell(new Phrase(" ", letravalorTab));
                        celd46T.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd46T.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoBasicaTab.AddCell(celd46T);

                        Doc.Add(tInfoBasicaTab);

                        //---TABLA DE AMORTIZACION
                        Font letraTab = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.WHITE);

                        PdfPTable tCabDet = new PdfPTable(5);
                        tCabDet.WidthPercentage = 90;
                        tCabDet.TotalWidth = page.Width - 90;
                        tCabDet.HorizontalAlignment = 1;
                        float[] widthstCabDet = new float[] { .05f, .1f, .1f, .1f, .1f };
                        tCabDet.SetWidths(widthstCabDet);
                        tCabDet.SpacingBefore = 20;

                        PdfPCell celd47T = new PdfPCell(new Phrase("NRO.", letraTab));
                        celd47T.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celd47T.BackgroundColor = new BaseColor(125, 126, 127);
                        celd47T.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabDet.AddCell(celd47T);

                        PdfPCell celd48T = new PdfPCell(new Phrase("VALOR CUOTA", letraTab));
                        celd48T.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celd48T.BackgroundColor = new BaseColor(125, 126, 127);
                        celd48T.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabDet.AddCell(celd48T);

                        PdfPCell celd49T = new PdfPCell(new Phrase("INTERÉS", letraTab));
                        celd49T.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celd49T.BackgroundColor = new BaseColor(125, 126, 127);
                        celd49T.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabDet.AddCell(celd49T);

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
                            PdfPCell celd52 = new PdfPCell(new Phrase(dsTab.Tables[0].Rows[j]["NUM_CUOTA"].ToString(), letravalorTab));
                            celd52.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celd52.HorizontalAlignment = Element.ALIGN_CENTER;
                            tCabDet.AddCell(celd52);

                            PdfPCell celd53 = new PdfPCell(new Phrase(Convert.ToDouble(dsTab.Tables[0].Rows[j]["VALOR_CUOTA"].ToString()).ToString("###,##0.00"), letravalorTab));
                            celd53.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celd53.HorizontalAlignment = Element.ALIGN_CENTER;
                            tCabDet.AddCell(celd53);

                            PdfPCell celd54 = new PdfPCell(new Phrase(Convert.ToDouble(dsTab.Tables[0].Rows[j]["INTERES"].ToString()).ToString("###,##0.00"), letravalorTab));
                            celd54.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celd54.HorizontalAlignment = Element.ALIGN_CENTER;
                            tCabDet.AddCell(celd54);

                            PdfPCell celd55 = new PdfPCell(new Phrase(Convert.ToDouble(dsTab.Tables[0].Rows[j]["CAPITAL"].ToString()).ToString("###,##0.00"), letravalorTab));
                            celd55.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celd55.HorizontalAlignment = Element.ALIGN_CENTER;
                            tCabDet.AddCell(celd55);

                            PdfPCell celd56 = new PdfPCell(new Phrase(Convert.ToDouble(dsTab.Tables[0].Rows[j]["SALDO"].ToString()).ToString("###,##0.00"), letravalorTab));
                            celd56.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celd56.HorizontalAlignment = Element.ALIGN_CENTER;
                            tCabDet.AddCell(celd56);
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
            string txtFilePath = @"c:\tmpo\DiferidosTarjeta_" + sIP + ".txt";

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
        string fic = @"c:\tmpo\DiferidosTarjeta_" + sIP + ".txt";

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
                ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).listaDiferidosTarjetas("NS", dt.Rows[j]["SECUENCIA_DIFERIDO"].ToString(),
                                                                                                       ((objUsario)Session["usuarios"]).SCodigoUser, "",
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

                s = ("  Comprobante Diferido de Tarjeta credito MASTERCARD");
                L.Add(s);

                s = (" Nro. Comprobante:  " + ds.Tables[0].Rows[0]["secuencia_diferido"].ToString());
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

                s = (" ");
                L.Add(s);

                s = (" Forma de cobro: " + ds.Tables[0].Rows[0]["forma_cobro"].ToString());
                L.Add(s);
                s = (" Tipo de Diferido: " + ds.Tables[0].Rows[0]["tipo_diferido"].ToString());
                L.Add(s);
                s = (" Monto del diferido: " + ds.Tables[0].Rows[0]["valor_diferido"].ToString());
                L.Add(s);
                s = (" Plazo: " + ds.Tables[0].Rows[0]["plazo"].ToString());
                L.Add(s);

                /*s = (" Valor de la cuota: " + Convert.ToDecimal(ds.Tables[0].Rows[0]["valor"].ToString()).ToString("#####0.00"));
                L.Add(s);

                s = (" Interes: " + Convert.ToDecimal(ds.Tables[0].Rows[0]["valor"].ToString()).ToString("#####0.00"));
                L.Add(s);*/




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

    //--Comprobante Diferidos
    protected void btnImprimirPDF_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        DataTable dt = new DataTable();

        dt.Columns.Add(new DataColumn("SECUENCIA_DIFERIDO"));

        DataRow dw = dt.NewRow();

        dw["SECUENCIA_DIFERIDO"] = ((Label)grdDiferidosRealizados.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("lblNumeroDiferidoGRDDIF")).Text;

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

        dt.Columns.Add(new DataColumn("SECUENCIA_DIFERIDO"));

        DataRow dw = dt.NewRow();

        dw["SECUENCIA_DIFERIDO"] = ((Label)grdDiferidosRealizados.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("lblNumeroDiferidoGRDDIF")).Text;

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
            for (int i = 0; i < grdDiferidosRealizados.Rows.Count; i++)
            {
                ((CheckBox)grdDiferidosRealizados.Rows[i].FindControl("chkSeleccionaImp")).Checked = true;
                grdDiferidosRealizados.Rows[i].BackColor = System.Drawing.Color.Yellow;
            }
        }
        else
        {
            for (int i = 0; i < grdDiferidosRealizados.Rows.Count; i++)
            {
                ((CheckBox)grdDiferidosRealizados.Rows[i].FindControl("chkSeleccionaImp")).Checked = false;
                grdDiferidosRealizados.Rows[i].BackColor = System.Drawing.Color.White;
            }
        }
    }

    protected void grdDiferidosRealizados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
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
            string numeroAutorizacion, numeroTarjeta;

            try
            {
                for (int i = 0; i < grdDiferidosRealizados.Rows.Count; i++)
                    grdDiferidosRealizados.Rows[i].BackColor = System.Drawing.Color.White;

                int numRow = int.Parse(e.CommandArgument.ToString());

                grdDiferidosRealizados.Rows[numRow].BackColor = System.Drawing.Color.Yellow;

                numeroAutorizacion = ((Label)grdDiferidosRealizados.Rows[numRow].FindControl("lblNumeroDiferidoGRDDIF")).Text;
                numeroTarjeta = ((Label)grdDiferidosRealizados.Rows[numRow].FindControl("lblIdTarjetaGRDDIF")).Text;

                Iframe1.Attributes.Add("src", "PopupTCTablaAmortizacion.aspx?numeroAutorizacion=" + numeroAutorizacion + "&numeroTarjeta=" + numeroTarjeta + "&modulo=DI");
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

    protected void grdDiferidosRealizados_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onclick", "myButton_onclick(" + e.Row.RowIndex + ")");
        }
    }

    protected void chkSeleccionaImp_CheckedChanged(object sender, EventArgs e)
    {
        if (((CheckBox)grdDiferidosRealizados.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("chkSeleccionaImp")).Checked == true)
            grdDiferidosRealizados.Rows[int.Parse(txtNumeroRegistro.Text)].BackColor = System.Drawing.Color.Yellow;
        else
        {
            grdDiferidosRealizados.Rows[int.Parse(txtNumeroRegistro.Text)].BackColor = System.Drawing.Color.White;
            chkSeleccionarTodo.Checked = false;
        }
    }

    protected void btnImprimirMatriTodos_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        DataTable dt = new DataTable();

        dt.Columns.Add(new DataColumn("SECUENCIA_DIFERIDO"));

        for (int i = 0; i < grdDiferidosRealizados.Rows.Count; i++)
        {
            if (((CheckBox)grdDiferidosRealizados.Rows[i].FindControl("chkSeleccionaImp")).Checked == true)
            {
                DataRow dw = dt.NewRow();

                dw["SECUENCIA_DIFERIDO"] = ((Label)grdDiferidosRealizados.Rows[i].FindControl("lblNumeroDiferidoGRDDIF")).Text;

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

        dt.Columns.Add(new DataColumn("SECUENCIA_DIFERIDO"));

        for (int i = 0; i < grdDiferidosRealizados.Rows.Count; i++)
        {
            if (((CheckBox)grdDiferidosRealizados.Rows[i].FindControl("chkSeleccionaImp")).Checked == true)
            {
                DataRow dw = dt.NewRow();

                dw["SECUENCIA_DIFERIDO"] = ((Label)grdDiferidosRealizados.Rows[i].FindControl("lblNumeroDiferidoGRDDIF")).Text;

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

    #region TABLA DE AMORTIZACION
    protected void lnkGenerarTabla_Click(object sender, EventArgs e)
    {
        string sMensajeError, Respuestas, datos = "", sEtiqueta, sError;

        try
        {
            datos = lblIDTarjeta.Text + "|" + txtValorDiferido.Text + "|" + ddlPeriodo.SelectedValue;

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
                        lblTotalTabla.Text = listWords[0];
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
    #endregion

    protected void btnImprimirPDFDif_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        DataTable dt = new DataTable();

        dt.Columns.Add(new DataColumn("SECUENCIA_DIFERIDO"));

        DataRow dw = dt.NewRow();

        dw["SECUENCIA_DIFERIDO"] = lblSecuenciaDiferido.Text;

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

    protected void obtenerPlazosPorMonto()
    {
        ddlPeriodo.Items.Clear();
        divPeriodo.Visible = false;
        divErrorDiferidoConsumos.Visible = false;
        lblErrorDifConsumos.Text = "";

        if (txtValorDiferido.Text.Length != 0)
        {
            //--Se obtiene token de aplicacion
            clsCallApiCrea apiCrea = new clsCallApiCrea();
            string token = this.GetTokenApplication();

            if (token == null)
            {
                OKMessageBox1.ShowMessage("Error al verificar el usuario de aplicación. Informe a Sistemas", "Información");
                return;
            }

            //-Se obtiene los plazos por el monto ingresado
            string sURL = apiCrea.getURL("ServiciosTCService.svc/obtienePlazoDiferirPorMonto");
            string parametros = "{\"monto\":" + "\"" + txtValorDiferido.Text + "\"" +
                                 ",\"modulo\":" + "\"DT\"" + "}";
            var plazosPorMonto = apiCrea.MethodPostGeneric<clsRespuestasJSON<List<PlazoDiferido>>>(token, sURL, parametros, txtCodigoSocio.Text);

            if (plazosPorMonto.sRespuesta.CodigoError != "0")
            {
                //OKMessageBox1.ShowMessage(plazosPorMonto.sRespuesta.DescripcionError, "Información");
                divErrorDiferidoConsumos.Visible = true;
                lblErrorDifConsumos.Text = plazosPorMonto.sRespuesta.DescripcionError;
                return;
            }

            divPeriodo.Visible = true;

            //Ordeno lista
            clsUtilsTC utilsTC = new clsUtilsTC();
            List<PlazoDiferido> listPlazos = plazosPorMonto.sPayload;
            listPlazos = utilsTC.BubbleSortAmountDif(listPlazos);

            //Se llena ddlPeriodo
            foreach (var plazo in listPlazos)
            {
                ddlPeriodo.Items.Add(new System.Web.UI.WebControls.ListItem(plazo.id, plazo.descripcion));
            }

            ddlPeriodo.DataBind();
        }
    }

    protected void btnDiferidoValor_Click(object sender, EventArgs e)
    {
        //lnkGenerarTabla.Visible = true;
        //ddlPeriodo.Visible = true;

        if (txtValorDiferido.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que ingresar el valor del avance.");
            return;
        }

        obtenerPlazosPorMonto();
    }

    protected void ddlTipoDiferido_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        divConsumoTotal.Visible = false;
        divConsumoCiclo.Visible = false;
        txtValorDiferido.Enabled = false;

        ResetPlazoDiferir();

        if (lblIdentificacion.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Antes, tiene que realizar la búsqueda del socio", "Información");
            return;
        }

        //--DIFERIDOS POR CONSUMO TOTAL
        if (ddlTipoDiferido.SelectedValue == "2")
        {
            _ConsultarDiferidos(lblIDTarjeta.Text, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                btnRegistrarDiferido.Enabled = false;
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
                    return;
                }
            }

            if (Convert.ToDecimal(lblValorMinimo.Text) == 0 && Convert.ToDecimal(lblValorTotal.Text) == 0)
            {
                OKMessageBox1.ShowMessage("No tiene valores pendientes a Diferir", "Información");
                return;
            }

            txtValorDiferido.Enabled = true;
            divConsumoTotal.Visible = true;
        }
        //--DIFERIDOS POR CONSUMOS
        else if (ddlTipoDiferido.SelectedValue == "1")
        {
            if (lblIDTarjeta.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Antes, tiene que realizar Consulta de Saldos", "Información");
                return;
            }

            _ConsultarDiferidos(lblIDTarjeta.Text, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                btnRegistrarDiferido.Enabled = false;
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
                    return;
                }
            }

            //--Se obtiene token de aplicacion
            clsCallApiCrea apiCrea = new clsCallApiCrea();
            string token = this.GetTokenApplication();

            if (token == null)
            {
                OKMessageBox1.ShowMessage("Error al verificar el usuario de aplicación. Informe a Sistemas", "Información");
                return;
            }

            //-Se obtiene los movimientos ciclo
            string sURL = apiCrea.getURL("ServiciosTCService.svc/consultaMovimientosCiclo");
            string parametros = "{\"codigoSocio\":" + "\"" + txtCodigoSocio.Text + "\"" +
                                 ",\"cedula\":" + "\"" + lblIdentificacion.Text + "\"" + "}";
            var movimientosCiclo = apiCrea.MethodPostGeneric<clsRespuestasJSON<List<MovimientosCicloDiferir>>>(token, sURL, parametros, txtCodigoSocio.Text);

            if (movimientosCiclo.sRespuesta.CodigoError != "0")
            {
                OKMessageBox1.ShowMessage(movimientosCiclo.sRespuesta.DescripcionError, "Información");
                return;
            }

            if (movimientosCiclo.sPayload.Count > 0)
            {
                grdMovimientosCiclo.DataSource = movimientosCiclo.sPayload;
                grdMovimientosCiclo.DataBind();
                divConsumoCiclo.Visible = true;

                try
                {
                    // Guardar la lista en el ViewState
                    ViewState["MovimientosCicloDiferirList"] = movimientosCiclo.sPayload;
                }
                catch (Exception ex)
                {
                    log.Error("EXCEPTION AGREGAR MOVIMIENTOS CICLO EN ViewState: " + ex + "\n");
                    OKMessageBox1.ShowMessage("Ha ocurrido un eror al obtener los movimientos ciclo.");
                    return;
                }
            }
        }
    }

    /**
     * Calcula el total inicial y asegura que se actualice el pie de página cuando el GridView se enlaza con datos
     */
    protected void grdMovimientosCiclo_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            // Obtener el valor "ValorNoPagado" de la fila
            Label lblValorNoPagado = (Label)e.Row.FindControl("lblValorNoPagadoGRD");
            CheckBox chkBox = (CheckBox)e.Row.FindControl("chbxSelectedGRD");

            if (lblValorNoPagado != null && chkBox != null)
            {
                decimal valorNoPagado = Convert.ToDecimal(lblValorNoPagado.Text);

                // Solo sumar si el CheckBox está marcado
                if (chkBox.Checked)
                {
                    totalValorNoPagado += valorNoPagado;
                }
            }
        }
        else if (e.Row.RowType == DataControlRowType.Footer)
        {
            // Actualizar el footer con la suma total
            Label lblTotal = (Label)e.Row.FindControl("lblTotalValorNoPagado");
            if (lblTotal != null)
            {
                lblTotal.Text = totalValorNoPagado.ToString("##,##0.00");
            }
        }
    }

    /**
    * Cuando se cambia el estado de chbxSelectedGRD, recalcula el total sumando o restando el valor de la fila correspondiente.
    */
    protected void chbxSelectedGRD_CheckedChanged(object sender, EventArgs e)
    {
        this.ResetPlazoDiferir();
        // Recalcular el total basado en el estado actual de todos los CheckBoxes
        totalValorNoPagado = 0; // Reiniciar el total
        bool consultaPlazo = false;

        // Recupero la lista desde ViewState
        List<MovimientosCicloDiferir> movimientos = ViewState["MovimientosCicloDiferirList"] as List<MovimientosCicloDiferir>;
        if (movimientos == null)
        {
            movimientos = new List<MovimientosCicloDiferir>();

            OKMessageBox1.ShowMessage("No existe la información de los movimientos a diferir.", "Movimientos Ciclo");
            return;
        }

        // Asegúrate de que la fila está en el estado correcto
        foreach (GridViewRow row in grdMovimientosCiclo.Rows)
        {
            CheckBox chkBox = (CheckBox)row.FindControl("chbxSelectedGRD");
            Label lblValorNoPagado = (Label)row.FindControl("lblValorNoPagadoGRD");

            if (chkBox != null && lblValorNoPagado != null)
            {
                decimal valorNoPagado = Convert.ToDecimal(lblValorNoPagado.Text);

                //consultaPlazo = false;
                if (chkBox.Checked)
                {
                    totalValorNoPagado += valorNoPagado;
                    consultaPlazo = true;
                    //log.Info(String.Format("CHECK VALOR, CONSULTA PLAZO 1: {0} \n", consultaPlazo));
                }

                // Actualizo la lista de objetos según el estado del checkbox
                int index = row.RowIndex;
                if (index >= 0 && index < movimientos.Count)
                {
                    movimientos[index].isSelected = chkBox.Checked; // Actualizar sin importar si está marcado o no
                }
            }
        }

        if (consultaPlazo)
        {
            txtValorDiferido.Text = totalValorNoPagado.ToString();
            this.btnDiferidoValor_Click(null, null);
        }

        // Actualizo el footer
        GridViewRow footerRow = grdMovimientosCiclo.FooterRow;
        if (footerRow != null)
        {
            Label lblTotal = (Label)footerRow.FindControl("lblTotalValorNoPagado");
            if (lblTotal != null)
            {
                lblTotal.Text = totalValorNoPagado.ToString("##,##0.00");
            }
        }

        // Guardar la lista actualizada en el ViewState
        ViewState["MovimientosCicloDiferirList"] = movimientos;
    }

    protected string GetTokenApplication()
    {
        string token;

        try
        {
            string usuario = System.Configuration.ConfigurationManager.AppSettings["usrAppApiCrea"];
            string rol = ConfigurationManager.AppSettings["rolUsrAppApiCrea"];
            clsCallApiCrea apiCrea = new clsCallApiCrea();
            token = apiCrea.getTokenUsrApplication(usuario, rol);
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

            string exception = "Ha ocurrido un error al momento de obtener el token de aplicación" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea +
                            "\n";

            log.Info(exception);

            token = null;
        }

        return token;
    }

    protected void cleanFormulario()
    {
        ddlPeriodo.Items.Clear();
        txtValorDiferido.Text = "";
        divPeriodo.Visible = false;
        grdListaTarjetas.DataSource = null;
        grdListaTarjetas.DataBind();
        grdTablaAmortizacion.DataSource = null;
        grdTablaAmortizacion.DataBind();
        grdMovimientosCiclo.DataSource = null;
        grdMovimientosCiclo.DataBind();
        txtCodigoSocio.Text = "";
        lblNombreSocio.Text = "";
        lblIdentificacion.Text = "";
        lblCupoAsignado.Text = "";
        lblValorMinimo.Text = "";
        lblValorTotal.Text = "";
        lblTotalTabla.Text = "";
    }

    protected void ResetPlazoDiferir()
    {
        ddlPeriodo.Items.Clear();
        txtValorDiferido.Text = "";
        divPeriodo.Visible = false;
        divErrorDiferidoConsumos.Visible = false;
        lblErrorDifConsumos.Text = "";
    }

    protected void fillDropDownListTipoDiferido()
    {
        string sErrorPSistema;
        ProcedimientosCommons procCommons = new ProcedimientosCommons((objGeneral)Session["servidor"]);
        DataSet ds = procCommons.ConsultaParemetroSistema("TIPOSDIFERIDO", "1", "1", "101", out sErrorPSistema);

        if (sErrorPSistema.Length != 0)
        {
            OKMessageBox1.ShowMessage(sErrorPSistema, "Parámetro Sistema");
            return;
        }

        string respOpciones = ds.Tables[0].Rows[0]["VTEXTO"].ToString();
        string[] delimiterCharsFirst = { "||" };
        string[] words = respOpciones.Split(delimiterCharsFirst, StringSplitOptions.None);

        foreach (string w in words)
        {
            if (w.Length != 0)
            {
                char[] delimiterCharsSecond = { ':' };
                string[] words1 = w.Split(delimiterCharsSecond);
                if (int.Parse(words1[2].ToString()) == 1)
                {
                    ddlTipoDiferido.Items.Add(new System.Web.UI.WebControls.ListItem(words1[1].ToUpper(), words1[0]));
                }
            }
        }

        ddlTipoDiferido.DataBind();
    }

}