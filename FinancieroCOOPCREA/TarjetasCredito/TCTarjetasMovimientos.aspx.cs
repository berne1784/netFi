using CapaDatosObjetos;
using CapaDeDatosTarjetasCredito;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TarjetasCredito_TCTarjetasMovimientos : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "TAR_MOVI_TARJETAS";
    r2d2 r = new r2d2();
    string urlWSRestfull = ConfigurationManager.AppSettings["urlWsMovil"];

    clsCallApiCrea callApi = new clsCallApiCrea();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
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

        grdMovimientos.DataSource = null;
        grdMovimientos.DataBind();

        grdMoviAutorizaciones.DataSource = null;
        grdMoviAutorizaciones.DataBind();

        ddlMesBusqueda.Items.Clear();
        lblNombreSocio.Text = "";
        lblIdentificacion.Text = "";
    }

    protected void btnConsultas_Click(object sender, EventArgs e)
    {
        string Respuestas, sMensajeError, sEtiqueta;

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
            //(new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_tarjeta_movimientos.php?wsdl", lblUsuario.Text, lblContrasena.Text, "ConsultaTarjetasActivas", "cedula", cedula, out Respuestas, out sMensajeError, out sEtiqueta);
            //if (sMensajeError.Length == 0)
            //{
            //    int iposY = 0;
            //    int iposX = 0;

            //    iposX = Respuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
            //    iposY = Respuestas.IndexOf("</return>");

            //    Respuestas = Respuestas.Substring(iposX, iposY - iposX);

            //    char[] delimiterChars = { '/' };
            //    string[] words = Respuestas.Split(delimiterChars);

            //    char[] sChars = { '|' };
            //    string[] sCharsVerificar = words[0].Split(sChars);

            //    if (sCharsVerificar.Length != 1)
            //    {
            //        DataTable dataSDTDATOS = new DataTable();

            //        dataSDTDATOS.Columns.Add(new DataColumn("ID_TARJETA"));
            //        dataSDTDATOS.Columns.Add(new DataColumn("NUM_TARJETA_REAL_ENMASCARADA"));
            //        dataSDTDATOS.Columns.Add(new DataColumn("ESTADO_PLASTICO"));
            //        dataSDTDATOS.Columns.Add(new DataColumn("CUEN_NUMERO_CUENTA"));

            //        for (int i = 0; i < words.Length; i++)
            //        {

            //            string[] wordsChars = words[i].Split(sChars);

            //            DataRow dw = dataSDTDATOS.NewRow();

            //            DataSet ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarDatosSql("select cuen_numero_cuenta from tc_tarjetas_activas where id_numero_tarjeta = " + wordsChars[0], out sError));

            //            dw["ID_TARJETA"] = wordsChars[0];
            //            dw["NUM_TARJETA_REAL_ENMASCARADA"] = wordsChars[1];
            //            dw["ESTADO_PLASTICO"] = wordsChars[2];
            //            dw["CUEN_NUMERO_CUENTA"] = ds.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString();

            //            dataSDTDATOS.Rows.Add(dw);
            //        }


            //        grdListaTarjetas.DataSource = dataSDTDATOS;
            //        grdListaTarjetas.DataBind();
            //    }
            //    else
            //    {
            //        OKMessageBox1.ShowMessage(Respuestas);
            //    }
            //}
            //else
            //{
            //    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            //}

            (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_pago_tarjeta.php?wsdl", lblUsuario.Text, lblContrasena.Text, "ConsultaTarjetas", "cedula", cedula, out Respuestas, out sMensajeError, out sEtiqueta);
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
                        dw["ESTADO_PLASTICO"] = wordsChars[3];
                        dw["CUEN_NUMERO_CUENTA"] = ds.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString();

                        if (dw["ESTADO_PLASTICO"].ToString().Trim().Equals("NORMAL".Trim()) ||
                             dw["ESTADO_PLASTICO"].ToString().Trim().Equals("SOBREGIRADO".Trim()) ||
                             dw["ESTADO_PLASTICO"].ToString().Trim().Equals("TARJETA ROBADA".Trim()) ||
                             dw["ESTADO_PLASTICO"].ToString().Trim().Equals("TARJETA EXTRAVIADAS".Trim()) ||
                             dw["ESTADO_PLASTICO"].ToString().Trim().Equals("BLOQUEO SIN ENTREGA PLASTICO".Trim()) ||
                             dw["ESTADO_PLASTICO"].ToString().Trim().Equals("BLOQUEO TEMPORAL".Trim()) ||
                             dw["ESTADO_PLASTICO"].ToString().Trim().Equals("FRAUDE".Trim()))
                        {
                            dataSDTDATOS.Rows.Add(dw);
                        }
                    }


                    grdListaTarjetas.DataSource = dataSDTDATOS;
                    grdListaTarjetas.DataBind();

                    ObtieneDatosSwMeses();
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

    protected void grdListaTarjetas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string mensajeError, etiqueta;

        if (e.CommandName == "movimientos")
        {
            for (int i = 0; i < grdListaTarjetas.Rows.Count; i++)
                grdListaTarjetas.Rows[i].BackColor = System.Drawing.Color.White;

            int numRow = int.Parse(e.CommandArgument.ToString());

            grdListaTarjetas.Rows[numRow].BackColor = System.Drawing.Color.Yellow;

            _ConsultarSaldosTarjetas(((Label)grdListaTarjetas.Rows[numRow].FindControl("lblIDTarjetaGRDLSTTAR")).Text, out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
            {
                if (etiqueta == "MENSAJE_WS")
                {
                    OKMessageBox1.ShowMessage(mensajeError, etiqueta);
                }
                else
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

            movimientos(((Label)grdListaTarjetas.Rows[numRow].FindControl("lblIDTarjetaGRDLSTTAR")).Text, out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
            {
                if (etiqueta == "MENSAJE_WS")
                {
                    OKMessageBox1.ShowMessage(mensajeError, etiqueta + ": CONSULTA MOVIMIENTOS");
                }
                else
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

            listaMoviTarjetas(((Label)grdListaTarjetas.Rows[numRow].FindControl("lblIDTarjetaGRDLSTTAR")).Text, out mensajeError, out etiqueta);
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
    private void movimientos(string numeroTarjeta, out string mensajeError, out string etiqueta)
    {
        string Respuestas, encripUsr, encriptClave, encriptTkn;
        clsRespuestasJSON respuestaSalida = null;
        etiqueta = "";
        mensajeError = "";

        //string extremeUrl = "ServiciosTCService.svc/consultaMovimientosLocal";
        string parametros = "{\"codigoSocio\":" + "\"" + txtCodigoSocio.Text + "\"" +
                             ",\"cedula\":" + "\"" + lblIdentificacion.Text + "\"" +
                             ",\"finicio\":" + "\"" + lblFechaInicial.Text + "\"" +
                             ",\"ffinal\":" + "\"" + lblFechaFinal.Text + "\"" + "}";

        try
        {
            (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_tarjeta_movimientos.php?wsdl", lblUsuario.Text, lblContrasena.Text, "ConsultaMovimientos", "tarjeta", numeroTarjeta, out Respuestas, out mensajeError, out etiqueta);
            if (mensajeError.Length == 0)
            {
                Respuestas = Respuestas.Replace("]]", "]");

                int iposY = 0;
                int iposX = 0;

                iposX = Respuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = Respuestas.IndexOf("</return>");

                Respuestas = Respuestas.Substring(iposX, iposY - iposX);

                char[] delimiterChars = { ']' };
                string[] words = Respuestas.Split(delimiterChars);

                char[] sChars = { '|' };
                string[] sCharsVerificar = words[0].Split(sChars);

                if (sCharsVerificar.Length != 1)
                {
                    DataTable dataSDTDATOS = new DataTable();

                    dataSDTDATOS.Columns.Add(new DataColumn("FECHA_TRANSA"));
                    dataSDTDATOS.Columns.Add(new DataColumn("TIPO_TRX_CONTA"));
                    dataSDTDATOS.Columns.Add(new DataColumn("DESCRIPCION_TRX"));
                    dataSDTDATOS.Columns.Add(new DataColumn("VALOR"));
                    dataSDTDATOS.Columns.Add(new DataColumn("LOTE"));
                    dataSDTDATOS.Columns.Add(new DataColumn("SECUENCIA"));

                    for (int i = 0; i < words.Length; i++)
                    {
                        string[] wordsChars = words[i].Split(sChars);

                        DataRow dw = dataSDTDATOS.NewRow();

                        dw["FECHA_TRANSA"] = wordsChars[0];
                        dw["TIPO_TRX_CONTA"] = wordsChars[1];
                        dw["DESCRIPCION_TRX"] = wordsChars[2];
                        dw["VALOR"] = wordsChars[3];
                        dw["LOTE"] = wordsChars[4];
                        dw["SECUENCIA"] = wordsChars[5];

                        dataSDTDATOS.Rows.Add(dw);
                    }


                    grdMovimientos.DataSource = dataSDTDATOS;
                    grdMovimientos.DataBind();
                }
                else
                {
                    etiqueta = "MENSAJE_WS";
                    mensajeError = Respuestas;
                }
            }
            else
            {
                etiqueta = "ERROR WS: CONSULTA MOVIMIENTOS";
                return;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception : CONSULTA MOVIMIENTOS";
            mensajeError = "" + ex;
        }
    }

    private void listaMoviTarjetas(string numeroTarjeta, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sError, sPVError;

        try
        {
            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).movimientosTarjetas("FE", numeroTarjeta, "01/01/1900", System.DateTime.Now.ToString("dd/MM/yyyy"), out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdMoviAutorizaciones.DataSource = ds.Tables[0];
                    grdMoviAutorizaciones.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA MOVIMIENTOS";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA MOVIMIENTOS";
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

            sEtiqueta = "Exception : LISTA MOVIMIENTOS";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void ddlMesBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        string etiqueta = "", mensajeError = "", sPVError = "", sError = "", usuarioWeb = "", clave = "";
        try
        {
            string[] arraysplit = ddlMesBusqueda.SelectedValue.ToString().Split(':');
            lblFechaInicial.Text = arraysplit[0].ToString();
            lblFechaFinal.Text = arraysplit[1].ToString();

            movimientosPorMes(out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
            {
                if (etiqueta == "MENSAJE_WS")
                {
                    OKMessageBox1.ShowMessage(mensajeError, etiqueta + ": CONSULTA MOVIMIENTOS");
                }
                else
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            etiqueta = "Exception : LISTA MOVIMIENTOS";
            mensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }

    }

    public void ObtieneDatosSwMeses()
    {
        string sEtiqueta = "", sMensajeError = "", sPVError = "", sError = "", usuarioWeb = "", clave = "";
        string encripUsr, encriptClave, encriptTkn;

        global::clsMovimientosTC.MesesConsultaMovimientos meses = new global::clsMovimientosTC.MesesConsultaMovimientos();

        try
        {
            getTokenUsrApp(out encriptTkn);

            if (encriptTkn == null)
            {
                OKMessageBox1.ShowMessage("Ha ocurrido un error al verificar el usuario de aplicación. Informe a Sistemas", "Información");
                return;
            }

            string extremeUrl = callApi.getURL("ServiciosTCService.svc/fechasConsultaEstadoCtaTC");

            clsRespuestasJSON<clsMovimientosTC.MesesConsultaMovimientos> salida = callApi.ConsultMethodGet<clsRespuestasJSON<clsMovimientosTC.MesesConsultaMovimientos>>(encriptTkn, extremeUrl, "", txtCodigoSocio.Text);

            if (salida.sRespuesta.CodigoError == "0")
            {
                ListItem listaMeses;
                clsMovimientosTC.MesesConsultaMovimientos data = salida.sPayload;
                List<clsMovimientosTC.MesesConsulta> fechas = data.fechasConsulta;
                foreach (clsMovimientosTC.MesesConsulta mes in fechas)
                {
                    listaMeses = new ListItem(mes.Name, mes.FInicial + ":" + mes.FFinal);
                    ddlMesBusqueda.Items.Add(listaMeses);
                }

                ddlMesBusqueda_SelectedIndexChanged(null, null);
            }
            else
            {
                OKMessageBox1.ShowMessage(salida.sRespuesta.DescripcionError, "Movimintos TC");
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

            sEtiqueta = "Exception : LISTA MOVIMIENTOS";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }

    }

    public void getTokenUsrApp(out string encriptToken)
    {
        string usuario = ConfigurationManager.AppSettings["usrAppApiCrea"];
        string rol = ConfigurationManager.AppSettings["rolUsrAppApiCrea"];

        encriptToken = callApi.getTokenUsrApplication(usuario, rol);
    }

    private void movimientosPorMes(out string mensajeError, out string etiqueta)
    {
        string Respuestas, encripUsr, encriptClave, encriptTkn;
        clsRespuestasJSON respuestaSalida = null;
        etiqueta = "";
        mensajeError = "";

        string parametros = "{\"codigoSocio\":" + "\"" + txtCodigoSocio.Text + "\"" +
                             ",\"cedula\":" + "\"" + lblIdentificacion.Text + "\"" +
                             ",\"finicio\":" + "\"" + lblFechaInicial.Text + "\"" +
                             ",\"ffinal\":" + "\"" + lblFechaFinal.Text + "\"" + "}";

        try
        {
            string extremeUrl = callApi.getURL("ServiciosTCService.svc/consultaMovimientosLocal");

            getTokenUsrApp(out encriptTkn);

            if (encriptTkn == null)
            {
                OKMessageBox1.ShowMessage("Error al verificar el usuario de aplicación. Informe a Sistemas", "Información");
                return;
            }

            List<global::clsRespMovimientosTC> movimiento = callApi.ConsultMethodPost<List<global::clsRespMovimientosTC>>(encriptTkn, extremeUrl, parametros, txtCodigoSocio.Text, out respuestaSalida);

            if (movimiento == null || movimiento.Count == 0)
            {
                grdMovimientos.DataSource = null;
                grdMovimientos.DataBind();
                return;
            }

            if (respuestaSalida.CodigoError.Equals("0"))
            {
                DataTable dataSDTDATOS = new DataTable();

                dataSDTDATOS.Columns.Add(new DataColumn("FECHA_TRANSA"));
                dataSDTDATOS.Columns.Add(new DataColumn("TIPO_TRX_CONTA"));
                dataSDTDATOS.Columns.Add(new DataColumn("DESCRIPCION_TRX"));
                dataSDTDATOS.Columns.Add(new DataColumn("VALOR"));
                dataSDTDATOS.Columns.Add(new DataColumn("LOTE"));
                dataSDTDATOS.Columns.Add(new DataColumn("SECUENCIA"));



                foreach (clsRespMovimientosTC mov in movimiento)
                {

                    DataRow dw = dataSDTDATOS.NewRow();

                    dw["FECHA_TRANSA"] = mov.ftransaccion;
                    dw["TIPO_TRX_CONTA"] = mov.debitocredito;
                    dw["DESCRIPCION_TRX"] = mov.descripcion;
                    dw["VALOR"] = mov.valor;
                    dw["LOTE"] = mov.lote;
                    dw["SECUENCIA"] = mov.secuencia;

                    dataSDTDATOS.Rows.Add(dw);
                }


                grdMovimientos.DataSource = dataSDTDATOS;
                grdMovimientos.DataBind();
            }
            else
            {
                etiqueta = "ERROR WS: CONSULTA MOVIMIENTOS POR MES";

                return;
            }


        }
        catch (Exception ex)
        {
            etiqueta = "Exception : CONSULTA MOVIMIENTOS";
            mensajeError = "" + ex;
        }
    }
}