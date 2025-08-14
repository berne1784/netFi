using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosEquifaxTC;
using CapaDatosObjetos;
using System.Diagnostics;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.IO;
using System.Net;
using CapaDeValidacion;
using System.Web.Script.Serialization;
using System.Configuration;

public partial class Equifax360_EquifaxReporte : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "TAR_CONSULTA_EQUIFAX";

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (!IsPostBack)
        {
            rblSocioNoSocio_SelectedIndexChanged(null, null);
            lblScoreSocio.Text = "0";
            lblScoreConyuge.Text = "0";

            lblNombreSujeto.Text = "";

            TabContainer1.ActiveTabIndex = 0;
        }
    }

    private void Nuevo()
    {
        ddlTipoIdentificacion.SelectedIndex = 0;
        txtCedulaSocio.Text = "";
        txtNombreSocio.Text = "";

        txtCedulaConyuge.Text = "";
        txtNombreConyuge.Text = "";
        lblCodigoIDConyuge.Text = "";
        lblNombreSujeto.Text = "";
    }

    protected void rblSocioNoSocio_SelectedIndexChanged(object sender, EventArgs e)
    {
        pnlSocio.Enabled = true;
        pnlCedulaSocio.Enabled = true;
        pnlConyuge.Enabled = true;
        txtCodigoSocio.Text = "";

        lblEtiquetaScoreSocio.Text = "";
        lblEtiquetaScoreConyuge.Text = "";
        lblScoreSocio.Text = "0";
        lblScoreConyuge.Text = "0";
        lblEtiquetaRS.Text = "";
        lblEtiquetaRP.Text = "";
        lblEtiquetaDT.Text = "";

        divScoreConyuge.Visible = true;

        Nuevo();

        if (rblSocioNoSocio.SelectedValue == "S")
        {
            pnlCedulaSocio.Enabled = false;
            pnlConyuge.Enabled = false;
            lblEtiquetaScoreSocio.Text = "Score Socio";
            lblEtiquetaScoreConyuge.Text = "Score Conyuge";
            lblEtiquetaRS.Text = "SOCIO";
            lblEtiquetaRP.Text = "SOCIO";
            lblEtiquetaDT.Text = "SOCIO";
        }

        if (rblSocioNoSocio.SelectedValue == "N")
        {
            lblEtiquetaRS.Text = "NO SOCIO";
            lblEtiquetaRP.Text = "NO SOCIO";
            lblEtiquetaDT.Text = "NO SOCIO";
            lblEtiquetaScoreSocio.Text = "Score";
            pnlSocio.Enabled = false;
            pnlConyuge.Enabled = false;
            divScoreConyuge.Visible = false;
        }

        habilitaLabelConyuge(false);
    }

    private void DatosSocio(string sCodigoSocio, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        Nuevo();

        sEtiqueta = "";
        sMensajeError = "";
        btnConsultar.Enabled = true;
        divScoreConyuge.Visible = false;

        try
        {
            DataSet ds = ((new clsProcedimientosEquifaxTC((objGeneral)Session["servidor"])).DatosSocio(sCodigoSocio, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        if (ds.Tables[0].Rows[0]["codigo_identificacion"].ToString() == "P")
                            ddlTipoIdentificacion.SelectedValue = "E";
                        else
                            ddlTipoIdentificacion.SelectedValue = ds.Tables[0].Rows[0]["codigo_identificacion"].ToString();

                        txtCedulaSocio.Text = ds.Tables[0].Rows[0]["mcli_numero_id"].ToString();
                        txtNombreSocio.Text = ds.Tables[0].Rows[0]["nombres_socio"].ToString();
                        lblCodigoEstCivil.Text = ds.Tables[0].Rows[0]["codigo_estado_civil"].ToString();

                        if (ds.Tables[0].Rows[0]["codigo_estado_civil"].ToString() == "1" || ds.Tables[0].Rows[0]["codigo_estado_civil"].ToString() == "5")
                        {
                            lblCodigoIDConyuge.Text = ds.Tables[0].Rows[0]["codigo_id_conyuge"].ToString();
                            txtCedulaConyuge.Text = ds.Tables[0].Rows[0]["numero_id_conyuge"].ToString();
                            txtNombreConyuge.Text = ds.Tables[0].Rows[0]["nombres_conyuge"].ToString();

                            divScoreConyuge.Visible = true;
                            habilitaLabelConyuge(true);
                        }
                    }
                    else
                    {
                        sEtiqueta = "MENSAJE";
                        sMensajeError = "No existe la información del socio. Informar a Sistemas...";
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DATOS SOCIO";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS SOCIO";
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

            sEtiqueta = "Exception :  DATOS SOCIO";
            sMensajeError = "Ha ocurrido un error al momento de obtener los datos del Socio." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void btnDatosSocio_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        DatosSocio(txtCodigoSocio.Text, out sMensajeError, out sEtiqueta);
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

    protected void btnBuscaDatosScore_Click(object sender, EventArgs e)
    {

    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("EquiConsultaEquifax.aspx");
    }

    private void ConsultaInfoBase(string sCodigoSocio, string sCedulaConsulta, out DataSet dsDatos, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeError = "";
        dsDatos = null;

        try
        {
            dsDatos = ((new clsProcedimientosEquifaxTC((objGeneral)Session["servidor"])).DatosConsultaEquifax(sCodigoSocio, sCedulaConsulta, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : DATOS EQUIFAX BASE";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS EQUIFAX BASE";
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

            sEtiqueta = "Exception :  DATOS EQUIFAX BASE";
            sMensajeError = "Ha ocurrido un error al momento de consultar la información..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void CredencialesEquifax(out string sUsuario, out string sPassword, out string sMensajeError, out string sEtiqueta)
    {
        sUsuario = "";
        sPassword = "";
        string sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = ((new clsProcedimientosEquifaxTC((objGeneral)Session["servidor"])).DatosUsuarioContrasenaEquifax("2", out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    sUsuario = ds.Tables[0].Rows[0]["USUARIO"].ToString();
                    sPassword = ds.Tables[0].Rows[0]["CLAVE"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeError = "No existe las credenciales para realizar la consulta. Informar a sistemas.";
                }
            }
            else
            {
                sEtiqueta = "ERROR : CREDENCIALES EQUIFAX";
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

            sEtiqueta = "Exception :  CREDENCIALES EQUIFAX";
            sMensajeError = "Ha ocurrido un error al momento de obtener las credenciales." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }


    private void RealizaConsultaEquifaxApi(string sCedulaConsultada, string sTipoID, string sEsSocio, string sCodigoSocio, out DataSet dsRespEquifax, out int idCodigoConsulta, out string sMensajeError, out string sEtiqueta)
    {
        sMensajeError = "";
        sEtiqueta = "";
        dsRespEquifax = null;
        idCodigoConsulta = 0;
        string sError;
        try
        {
            //---Instancia a la clase que establace la comunicacion con el API
            var callApi = new clsCallApiCrea();

            //---Parametros para consumir el endpoint que realiza la consulta a Equifax y guarda el resultado.
            JsonParamsConsultaEqui360 json = new JsonParamsConsultaEqui360();
            json.codigoSocio = sCodigoSocio;
            json.cedulaSocio = sCedulaConsultada;
            json.codigoCanal = 4;
            json.nombreDispositivo = ((objUsario)Session["usuarios"]).SNombreMaquina;
            json.usuario = ((objUsario)Session["usuarios"]).SCodigoUser;
            json.esSocio = sEsSocio;
            json.tipoIdentificacion = sTipoID;

            //---Se obtiene la URL 
            string url = callApi.getURL("SolicitudTCService.svc/consultaEquifax");

            //---Se obtiene el token para consumir el API
            string usuario = ConfigurationManager.AppSettings["usrAppApiCrea"];
            string rol = ConfigurationManager.AppSettings["rolUsrAppApiCrea"];
            var token = callApi.getTokenUsrApplication(usuario, rol);
            if (token == null)
            {
                sMensajeError = "Ha ocurrido un error al verificar el usuario de aplicación. Informe a Sistemas";
                return;
            }

            //---Realizada la llamada al ENDPOINT.
            var paramsPost = new JavaScriptSerializer().Serialize(json);
            var jsonResp = new clsRespuestasJSON();
            var respBuroCredito = callApi.ConsultMethodPost<RespuestaBuroCredito>(token, url, paramsPost, sCodigoSocio, out jsonResp);

            if (jsonResp.CodigoError == "0")
            {
                clsProcedimientosEquifaxTC procEq360 = new clsProcedimientosEquifaxTC((objGeneral)Session["servidor"]);
                DataSet ds = procEq360.ObtieneTramaEquifax(sCedulaConsultada, sCodigoSocio, out sError);
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        //Ahora transforma el string en Dataset   
                        dsRespEquifax = new DataSet();
                        dsRespEquifax.ReadXml(new System.Xml.XmlTextReader(new System.IO.StringReader(ds.Tables[0].Rows[0]["XMLRESPONSE"].ToString())));
                        idCodigoConsulta = int.Parse(ds.Tables[0].Rows[0]["ID_CODIGO_CONSULTA"].ToString());
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("No se encontro la trama de consulta para el socio, " + sCodigoSocio, "Consulta Trama EQ360");
                        return;
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "Consulta Trama EQ360");
                    return;
                }
            }
            else
            {
                sMensajeError = jsonResp.DescripcionError;
                sEtiqueta = jsonResp.TipoError;
                return;
            }
        }
        catch (Exception ex)
        {
            sMensajeError = "Ha ocurrido un error al realizar la consulta a Equifax";

            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }

    }

    private void GuardarInformacion(string sIdCodigoConsulta, string sCedulaConsultada, string sTipoID, string sEsSocio, string sCodigoSocio, DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError = "", sError = "";

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if ((new clsProcedimientosEquifaxTC((objGeneral)Session["servidor"])).GuardarConsultaEquifax360(sIdCodigoConsulta, sCedulaConsultada, sTipoID, sEsSocio, sCodigoSocio,
                                                                               ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodAge,
                                                                               ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                               ((objUsario)Session["usuarios"]).SNombreMaquina, ds, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR INFORMACIÓN";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR INFORMACIÓN";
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

            sEtiqueta = "Exception :  GUARDAR INFORMACIÓN";
            sMensajeError = "Ha ocurrido un error al momento de guardar la información..." + "<br>" +
                            "Mensaje de Error: " + ex + " BD: " + sPVError + "ERROR: " + sError + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    #region Respaldo guardar consulta Equifax
    private void ConsultaEquifaxBackup()
    {
        string sUsuario, sPassword, sMensajeError, sEtiqueta, sError = "";
        DataSet dsReporteNegocioMicro = null, dsDatosConyuge = null;
        int sIDCodigoConsulta = 0, sNumColSBS = 0;
        lblNombreSujeto.Text = "";

        try
        {
            if (rblSocioNoSocio.SelectedValue == "S")
            {
                if (txtCodigoSocio.Text.Length == 0 || txtNombreSocio.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe el código del socio...");
                    return;
                }

                if (lblCodigoEstCivil.Text == "1" || lblCodigoEstCivil.Text == "5")
                {
                    if (txtCedulaConyuge.Text.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("No existe el número de cédula del conyuge...");
                        return;
                    }
                }
            }

            if (txtCedulaSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el número de cédula...");
                return;
            }


            CredencialesEquifax(out sUsuario, out sPassword, out sMensajeError, out sEtiqueta);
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

            //--REALIZAMOS LA CONSULTA DEL TITULAR
            //--0234505899
            try
            {
                (new clsWSEquifaxTC()).consultaEquifax(sUsuario, sPassword, ddlTipoIdentificacion.Text, txtCedulaSocio.Text, "0", "0", out dsReporteNegocioMicro, out sIDCodigoConsulta, out sMensajeError);
                if (sMensajeError.Length == 0)
                {
                    GuardarInformacion(sIDCodigoConsulta.ToString(), txtCedulaSocio.Text, ddlTipoIdentificacion.SelectedValue, rblSocioNoSocio.SelectedValue, txtCodigoSocio.Text.Length == 0 ? "0" : txtCodigoSocio.Text,
                                       dsReporteNegocioMicro, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "SOCIO");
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
                        lblIdConsultaEquifax.Text = sIDCodigoConsulta.ToString();

                        if (dsReporteNegocioMicro.Tables["Score V4_V10"].Rows[0]["Score"].ToString().Trim().Length == 0 || dsReporteNegocioMicro.Tables["Score V4_V10"].Rows[0]["Score"].ToString() == "-999999")
                            lblScoreSocio.Text = "0";
                        else
                            lblScoreSocio.Text = dsReporteNegocioMicro.Tables["Score V4_V10"].Rows[0]["Score"].ToString().Trim().Length == 0 ? "0" : dsReporteNegocioMicro.Tables["Score V4_V10"].Rows[0]["Score"].ToString();


                        if (rblSocioNoSocio.SelectedValue == "N")
                            lblNombreSujeto.Text = dsReporteNegocioMicro.Tables["IdentificacionConsultada"].Rows[0]["nombresujeto"].ToString();

                        //--RESULTADO SEGMENTACION
                        if (dsReporteNegocioMicro.Tables[1].Rows[0]["resultadoevaluacion"].ToString() == "0")
                            lblResultValorSocio.Text = "ANALISTA SIN INFORMACIÓN";

                        if (dsReporteNegocioMicro.Tables[1].Rows[0]["resultadoevaluacion"].ToString() == "1")
                            lblResultValorSocio.Text = "ANALISTA";

                        if (dsReporteNegocioMicro.Tables[1].Rows[0]["resultadoevaluacion"].ToString() == "2")
                            lblResultValorSocio.Text = "APROBADO";

                        if (dsReporteNegocioMicro.Tables[1].Rows[0]["resultadoevaluacion"].ToString() == "3")
                            lblResultValorSocio.Text = "RECHAZADO";

                        lblModeloSocio.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["modelo"].ToString();
                        lblSegmentacionSocio.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["segmentacion"].ToString();
                        lblIngresosSocio.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["ingresos"].ToString();
                        lblRestaGastosFinanSocio.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["restagastofinanciero"].ToString();
                        lblScoreDeudorSocio.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["scoredeudor"].ToString();
                        lblScoreSobreEndeSocio.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["scoresobreendeudamiento"].ToString();
                        lblIncomePredictorSocio.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["incomepredictor"].ToString();
                        lblNivelIngresosSocio.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["niveldeingreso"].ToString();
                        lblIngresoValidadoSocio.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["ingresovalidado"].ToString();
                        lblCapacidadPagoSocio.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["capacidaddepago"].ToString();
                        lblTipoProductoSocio.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["tipodeproducto"].ToString();
                        lblCupoAprobadoSocio.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["cupoaprobado"].ToString();
                        lblGastoFinancieroSocio.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["gastofinanciero"].ToString();

                        grdDetalleTarjetas.DataSource = dsReporteNegocioMicro.Tables["Califica Detalle de tarjetas"];
                        grdDetalleTarjetas.DataBind();

                        grdResultPoliticas.DataSource = dsReporteNegocioMicro.Tables["ResultadoPoliticas"];
                        grdResultPoliticas.DataBind();
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "SOCIO");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SOCIO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            if (rblSocioNoSocio.Text == "S")
            {
                if (lblCodigoEstCivil.Text == "1" || lblCodigoEstCivil.Text == "5")
                {
                    sIDCodigoConsulta = 0;

                    (new clsWSEquifaxTC()).consultaEquifax(sUsuario, sPassword, lblCodigoIDConyuge.Text, txtCedulaConyuge.Text, "0", "0", out dsDatosConyuge, out sIDCodigoConsulta, out sMensajeError);
                    if (sMensajeError.Length == 0)
                    {
                        GuardarInformacion(sIDCodigoConsulta.ToString(), txtCedulaConyuge.Text, lblCodigoIDConyuge.Text, "C", txtCodigoSocio.Text.Length == 0 ? "0" : txtCodigoSocio.Text,
                                           dsDatosConyuge, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "CONYUGE");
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
                            if (dsDatosConyuge.Tables["Score V4_V10"].Rows[0]["Score"].ToString().Trim().Length == 0 || dsDatosConyuge.Tables["Score V4_V10"].Rows[0]["Score"].ToString() == "-999999")
                                lblScoreConyuge.Text = "0";
                            else
                                lblScoreConyuge.Text = dsDatosConyuge.Tables["Score V4_V10"].Rows[0]["Score"].ToString().Trim().Length == 0 ? "0" : dsDatosConyuge.Tables["Score V4_V10"].Rows[0]["Score"].ToString();

                            lblIDConsultaEquifaxCony.Text = sIDCodigoConsulta.ToString();

                            if (txtCedulaConyuge.Text.Length != 0)
                            {
                                habilitaLabelConyuge(true);

                                if (dsReporteNegocioMicro.Tables[1].Rows[0]["resultadoevaluacion"].ToString() == "0")
                                    lblResultValorConyuge.Text = "ANALISTA SIN INFORMACIÓN";

                                if (dsReporteNegocioMicro.Tables[1].Rows[0]["resultadoevaluacion"].ToString() == "1")
                                    lblResultValorConyuge.Text = "ANALISTA";

                                if (dsReporteNegocioMicro.Tables[1].Rows[0]["resultadoevaluacion"].ToString() == "2")
                                    lblResultValorConyuge.Text = "APROBADO";

                                if (dsReporteNegocioMicro.Tables[1].Rows[0]["resultadoevaluacion"].ToString() == "3")
                                    lblResultValorConyuge.Text = "RECHAZADO";

                                lblResultValorConyuge.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["resultadoevaluacion"].ToString();
                                lblModeloConyuge.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["modelo"].ToString();
                                lblSegmentacionConyuge.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["segmentacion"].ToString();
                                lblIngresosConyuge.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["ingresos"].ToString();
                                lblRestaGastosFinanConyuge.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["restagastofinanciero"].ToString();
                                lblScoreDeudorConyuge.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["scoredeudor"].ToString();
                                lblScoreSobreEndeConyuge.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["scoresobreendeudamiento"].ToString();
                                lblIncomePredictorConyuge.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["incomepredictor"].ToString();
                                lblNivelIngresosConyuge.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["niveldeingreso"].ToString();
                                lblIngresoValidadoConyuge.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["ingresovalidado"].ToString();
                                lblCapacidadPagoConyuge.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["capacidaddepago"].ToString();
                                lblTipoProductoConyuge.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["tipodeproducto"].ToString();
                                lblCupoAprobadoConyuge.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["cupoaprobado"].ToString();
                                lblGastoFinancieroConyuge.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["gastofinanciero"].ToString();

                                grdDetalleTarjetasCony.DataSource = dsReporteNegocioMicro.Tables["Califica Detalle de tarjetas"];
                                grdDetalleTarjetasCony.DataBind();

                                grdResultPoliticasCony.DataSource = dsReporteNegocioMicro.Tables["ResultadoPoliticas"];
                                grdResultPoliticasCony.DataBind();
                            }
                        }
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "CONYUGE");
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

            OKMessageBox1.ShowMessage("La Consulta se realizo exitosamente...");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA EQUIFAX", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTA EQUIFAX");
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

    private void ConsultaEquifax()
    {
        string sMensajeError, sEtiqueta;
        DataSet dsReporteNegocioMicro = null, dsDatosConyuge = null;
        int sIDCodigoConsulta = 0;
        lblNombreSujeto.Text = "";

        try
        {
            if (rblSocioNoSocio.SelectedValue == "S")
            {
                if (txtCodigoSocio.Text.Length == 0 || txtNombreSocio.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe el código del socio...");
                    return;
                }

                if (lblCodigoEstCivil.Text == "1" || lblCodigoEstCivil.Text == "5")
                {
                    if (txtCedulaConyuge.Text.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("No existe el número de cédula del conyuge...");
                        return;
                    }
                }
            }

            if (txtCedulaSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el número de cédula...");
                return;
            }


            //--REALIZAMOS LA CONSULTA DEL TITULAR
            //--0234505899
            try
            {
                RealizaConsultaEquifaxApi(txtCedulaSocio.Text, ddlTipoIdentificacion.SelectedValue, rblSocioNoSocio.SelectedValue, txtCodigoSocio.Text.Length == 0 ? "0" : txtCodigoSocio.Text,
                                   out dsReporteNegocioMicro, out sIDCodigoConsulta, out sMensajeError, out sEtiqueta);

                if (sMensajeError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "SOCIO");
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
                    lblIdConsultaEquifax.Text = sIDCodigoConsulta.ToString();
                    lblScoreSocio.Text = dsReporteNegocioMicro.Tables["Score V4_V10"].Rows[0]["Score"].ToString().Trim().Length == 0 ? "0" : dsReporteNegocioMicro.Tables["Score V4_V10"].Rows[0]["Score"].ToString();

                    if (rblSocioNoSocio.SelectedValue == "N")
                        lblNombreSujeto.Text = dsReporteNegocioMicro.Tables["IdentificacionConsultada"].Rows[0]["nombresujeto"].ToString();

                    //--RESULTADO SEGMENTACION
                    if (dsReporteNegocioMicro.Tables[1].Rows[0]["resultadoevaluacion"].ToString() == "0")
                        lblResultValorSocio.Text = "ANALISTA SIN INFORMACIÓN";

                    if (dsReporteNegocioMicro.Tables[1].Rows[0]["resultadoevaluacion"].ToString() == "1")
                        lblResultValorSocio.Text = "ANALISTA";

                    if (dsReporteNegocioMicro.Tables[1].Rows[0]["resultadoevaluacion"].ToString() == "2")
                        lblResultValorSocio.Text = "APROBADO";

                    if (dsReporteNegocioMicro.Tables[1].Rows[0]["resultadoevaluacion"].ToString() == "3")
                        lblResultValorSocio.Text = "RECHAZADO";

                    lblModeloSocio.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["modelo"].ToString();
                    lblSegmentacionSocio.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["segmentacion"].ToString();
                    lblIngresosSocio.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["ingresos"].ToString();
                    lblRestaGastosFinanSocio.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["restagastofinanciero"].ToString();
                    lblScoreDeudorSocio.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["scoredeudor"].ToString();
                    lblScoreSobreEndeSocio.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["scoresobreendeudamiento"].ToString();
                    lblIncomePredictorSocio.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["incomepredictor"].ToString();
                    lblNivelIngresosSocio.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["niveldeingreso"].ToString();
                    lblIngresoValidadoSocio.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["ingresovalidado"].ToString();
                    lblCapacidadPagoSocio.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["capacidaddepago"].ToString();
                    lblTipoProductoSocio.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["tipodeproducto"].ToString();
                    lblCupoAprobadoSocio.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["cupoaprobado"].ToString();
                    lblGastoFinancieroSocio.Text = dsReporteNegocioMicro.Tables["ResultadoSegmentacion"].Rows[0]["gastofinanciero"].ToString();

                    grdDetalleTarjetas.DataSource = dsReporteNegocioMicro.Tables["Califica Detalle de tarjetas"];
                    grdDetalleTarjetas.DataBind();

                    grdResultPoliticas.DataSource = dsReporteNegocioMicro.Tables["ResultadoPoliticas"];
                    grdResultPoliticas.DataBind();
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SOCIO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //--REALIZAMOS LA CONSULTA DEL CONYUGÉ
            if (rblSocioNoSocio.Text == "S")
            {
                if (lblCodigoEstCivil.Text == "1" || lblCodigoEstCivil.Text == "5")
                {
                    sIDCodigoConsulta = 0;

                    RealizaConsultaEquifaxApi(txtCedulaConyuge.Text, lblCodigoIDConyuge.Text, "C", txtCodigoSocio.Text.Length == 0 ? "0" : txtCodigoSocio.Text, out dsDatosConyuge, out sIDCodigoConsulta, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "CONYUGE");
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
                        lblScoreConyuge.Text = dsDatosConyuge.Tables["Score V4_V10"].Rows[0]["Score"].ToString().Trim().Length == 0 ? "0" : dsDatosConyuge.Tables["Score V4_V10"].Rows[0]["Score"].ToString();
                        lblIDConsultaEquifaxCony.Text = sIDCodigoConsulta.ToString();

                        if (txtCedulaConyuge.Text.Length != 0)
                        {
                            habilitaLabelConyuge(true);

                            if (dsDatosConyuge.Tables[1].Rows[0]["resultadoevaluacion"].ToString() == "0")
                                lblResultValorConyuge.Text = "ANALISTA SIN INFORMACIÓN";

                            if (dsDatosConyuge.Tables[1].Rows[0]["resultadoevaluacion"].ToString() == "1")
                                lblResultValorConyuge.Text = "ANALISTA";

                            if (dsDatosConyuge.Tables[1].Rows[0]["resultadoevaluacion"].ToString() == "2")
                                lblResultValorConyuge.Text = "APROBADO";

                            if (dsDatosConyuge.Tables[1].Rows[0]["resultadoevaluacion"].ToString() == "3")
                                lblResultValorConyuge.Text = "RECHAZADO";

                            lblModeloConyuge.Text = dsDatosConyuge.Tables["ResultadoSegmentacion"].Rows[0]["modelo"].ToString();
                            lblSegmentacionConyuge.Text = dsDatosConyuge.Tables["ResultadoSegmentacion"].Rows[0]["segmentacion"].ToString();
                            lblIngresosConyuge.Text = dsDatosConyuge.Tables["ResultadoSegmentacion"].Rows[0]["ingresos"].ToString();
                            lblRestaGastosFinanConyuge.Text = dsDatosConyuge.Tables["ResultadoSegmentacion"].Rows[0]["restagastofinanciero"].ToString();
                            lblScoreDeudorConyuge.Text = dsDatosConyuge.Tables["ResultadoSegmentacion"].Rows[0]["scoredeudor"].ToString();
                            lblScoreSobreEndeConyuge.Text = dsDatosConyuge.Tables["ResultadoSegmentacion"].Rows[0]["scoresobreendeudamiento"].ToString();
                            lblIncomePredictorConyuge.Text = dsDatosConyuge.Tables["ResultadoSegmentacion"].Rows[0]["incomepredictor"].ToString();
                            lblNivelIngresosConyuge.Text = dsDatosConyuge.Tables["ResultadoSegmentacion"].Rows[0]["niveldeingreso"].ToString();
                            lblIngresoValidadoConyuge.Text = dsDatosConyuge.Tables["ResultadoSegmentacion"].Rows[0]["ingresovalidado"].ToString();
                            lblCapacidadPagoConyuge.Text = dsDatosConyuge.Tables["ResultadoSegmentacion"].Rows[0]["capacidaddepago"].ToString();
                            lblTipoProductoConyuge.Text = dsDatosConyuge.Tables["ResultadoSegmentacion"].Rows[0]["tipodeproducto"].ToString();
                            lblCupoAprobadoConyuge.Text = dsDatosConyuge.Tables["ResultadoSegmentacion"].Rows[0]["cupoaprobado"].ToString();
                            lblGastoFinancieroConyuge.Text = dsDatosConyuge.Tables["ResultadoSegmentacion"].Rows[0]["gastofinanciero"].ToString();

                            grdDetalleTarjetasCony.DataSource = dsDatosConyuge.Tables["Califica Detalle de tarjetas"];
                            grdDetalleTarjetasCony.DataBind();

                            grdResultPoliticasCony.DataSource = dsDatosConyuge.Tables["ResultadoPoliticas"];
                            grdResultPoliticasCony.DataBind();
                        }
                    }
                }
            }

            OKMessageBox1.ShowMessage("La Consulta se realizo exitosamente...");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA EQUIFAX", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTA EQUIFAX");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void nuevaInformacion()
    {
        lblResultValorSocio.Text = "";
        lblResultValorConyuge.Text = "";
        lblModeloSocio.Text = "";
        lblModeloConyuge.Text = "";
        lblSegmentacionSocio.Text = "";
        lblSegmentacionConyuge.Text = "";
        lblIngresosSocio.Text = "";
        lblIngresosConyuge.Text = "";
        lblRestaGastosFinanSocio.Text = "";
        lblRestaGastosFinanConyuge.Text = "";
        lblScoreDeudorSocio.Text = "";
        lblScoreDeudorConyuge.Text = "";
        lblScoreSobreEndeSocio.Text = "";
        lblScoreSobreEndeConyuge.Text = "";
        lblIncomePredictorSocio.Text = "";
        lblIncomePredictorConyuge.Text = "";
        lblNivelIngresosSocio.Text = "";
        lblNivelIngresosConyuge.Text = "";
        lblIngresoValidadoSocio.Text = "";
        lblIngresoValidadoConyuge.Text = "";
        lblCapacidadPagoSocio.Text = "";
        lblCapacidadPagoConyuge.Text = "";
        lblTipoProductoSocio.Text = "";
        lblTipoProductoConyuge.Text = "";
        lblCupoAprobadoSocio.Text = "";
        lblCupoAprobadoConyuge.Text = "";
        lblGastoFinancieroSocio.Text = "";
        lblGastoFinancieroConyuge.Text = "";
    }

    private void habilitaLabelConyuge(Boolean truefalse)
    {
        lblEtiquetaConyuge.Visible = truefalse;
        divResuValCony.Visible = truefalse;
        divModCony.Visible = truefalse;
        divSegmentacionCony.Visible = truefalse;
        divIngreCony.Visible = truefalse;
        divresGasFinanCony.Visible = truefalse;
        divScoreDeuCony.Visible = truefalse;
        divScoreSobreCony.Visible = truefalse;
        divIncomePredicCony.Visible = truefalse;
        divNivelIngreCony.Visible = truefalse;
        divIngreValidadoCony.Visible = truefalse;
        divCapaciPagoCony.Visible = truefalse;
        divTipoProd.Visible = truefalse;
        divCupoAprobCony.Visible = truefalse;
        divGastoFinanCony.Visible = truefalse;
        divResuPoliCony.Visible = truefalse;
        divDetTarCony.Visible = truefalse;
    }
    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        string sMensajeError = "", sEtiqueta = "";
        DataSet dsInfoScore = null;

        try
        {
            nuevaInformacion();
            habilitaLabelConyuge(false);

            ConsultaInfoBase(txtCodigoSocio.Text.Length == 0 ? "0" : txtCodigoSocio.Text, txtCedulaSocio.Text, out dsInfoScore, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (dsInfoScore.Tables[0].Rows.Count != 0)
                {
                    SINOMessageBox1.ShowMessage("Ya se ha consultado a: " + lblNombreSujeto.Text + "<br>" +
                                            "Fecha consulta:" + dsInfoScore.Tables[0].Rows[0]["fecha_consulta"].ToString() + "<br>" +
                                            "¿Desea realizar nuevamente la consulta?");

                    lblScoreSocio.Text = dsInfoScore.Tables[0].Rows[0]["score"].ToString();
                    lblScoreConyuge.Text = dsInfoScore.Tables[0].Rows[0]["score_conyuge"].ToString();
                    lblIdConsultaEquifax.Text = dsInfoScore.Tables[0].Rows[0]["id_codigo_consulta"].ToString();
                    lblIDConsultaEquifaxCony.Text = dsInfoScore.Tables[0].Rows[0]["id_consulta_conyuge"].ToString();

                    if (dsInfoScore.Tables[1].Rows.Count != 0)
                    {
                        if (rblSocioNoSocio.SelectedValue == "N")
                            lblNombreSujeto.Text = dsInfoScore.Tables[0].Rows[0]["nombre_sujeto"].ToString();

                        if (dsInfoScore.Tables[1].Rows[0]["resultadoevaluacion"].ToString() == "0")
                            lblResultValorSocio.Text = "ANALISTA SIN INFORMACIÓN";

                        if (dsInfoScore.Tables[1].Rows[0]["resultadoevaluacion"].ToString() == "1")
                            lblResultValorSocio.Text = "ANALISTA";

                        if (dsInfoScore.Tables[1].Rows[0]["resultadoevaluacion"].ToString() == "2")
                            lblResultValorSocio.Text = "APROBADO";

                        if (dsInfoScore.Tables[1].Rows[0]["resultadoevaluacion"].ToString() == "3")
                            lblResultValorSocio.Text = "RECHAZADO";

                        lblModeloSocio.Text = dsInfoScore.Tables[1].Rows[0]["modelo"].ToString();
                        lblSegmentacionSocio.Text = dsInfoScore.Tables[1].Rows[0]["segmentacion"].ToString();
                        lblIngresosSocio.Text = dsInfoScore.Tables[1].Rows[0]["ingresos"].ToString();
                        lblRestaGastosFinanSocio.Text = dsInfoScore.Tables[1].Rows[0]["restagastofinanciero"].ToString();
                        lblScoreDeudorSocio.Text = dsInfoScore.Tables[1].Rows[0]["scoredeudor"].ToString();
                        lblScoreSobreEndeSocio.Text = dsInfoScore.Tables[1].Rows[0]["scoresobreendeudamiento"].ToString();
                        lblIncomePredictorSocio.Text = dsInfoScore.Tables[1].Rows[0]["incomepredictor"].ToString();
                        lblNivelIngresosSocio.Text = dsInfoScore.Tables[1].Rows[0]["niveldeingreso"].ToString();
                        lblIngresoValidadoSocio.Text = dsInfoScore.Tables[1].Rows[0]["ingresovalidado"].ToString();
                        lblCapacidadPagoSocio.Text = dsInfoScore.Tables[1].Rows[0]["capacidaddepago"].ToString();
                        lblTipoProductoSocio.Text = dsInfoScore.Tables[1].Rows[0]["tipodeproducto"].ToString();
                        lblCupoAprobadoSocio.Text = dsInfoScore.Tables[1].Rows[0]["cupoaprobado"].ToString();
                        lblGastoFinancieroSocio.Text = dsInfoScore.Tables[1].Rows[0]["gastofinanciero"].ToString();
                    }

                    if (rblSocioNoSocio.SelectedValue == "S")
                    {
                        if (txtCedulaConyuge.Text.Length != 0)
                        {
                            habilitaLabelConyuge(true);

                            if (dsInfoScore.Tables[2].Rows.Count != 0)
                            {
                                if (dsInfoScore.Tables[2].Rows[0]["resultadoevaluacion"].ToString() == "0")
                                    lblResultValorConyuge.Text = "ANALISTA SIN INFORMACIÓN";

                                if (dsInfoScore.Tables[2].Rows[0]["resultadoevaluacion"].ToString() == "1")
                                    lblResultValorConyuge.Text = "ANALISTA";

                                if (dsInfoScore.Tables[2].Rows[0]["resultadoevaluacion"].ToString() == "2")
                                    lblResultValorConyuge.Text = "APROBADO";

                                if (dsInfoScore.Tables[2].Rows[0]["resultadoevaluacion"].ToString() == "3")
                                    lblResultValorConyuge.Text = "RECHAZADO";

                                lblModeloConyuge.Text = dsInfoScore.Tables[2].Rows[0]["modelo"].ToString();
                                lblSegmentacionConyuge.Text = dsInfoScore.Tables[2].Rows[0]["segmentacion"].ToString();
                                lblIngresosConyuge.Text = dsInfoScore.Tables[2].Rows[0]["ingresos"].ToString();
                                lblRestaGastosFinanConyuge.Text = dsInfoScore.Tables[2].Rows[0]["restagastofinanciero"].ToString();
                                lblScoreDeudorConyuge.Text = dsInfoScore.Tables[2].Rows[0]["scoredeudor"].ToString();
                                lblScoreSobreEndeConyuge.Text = dsInfoScore.Tables[2].Rows[0]["scoresobreendeudamiento"].ToString();
                                lblIncomePredictorConyuge.Text = dsInfoScore.Tables[2].Rows[0]["incomepredictor"].ToString();
                                lblNivelIngresosConyuge.Text = dsInfoScore.Tables[2].Rows[0]["niveldeingreso"].ToString();
                                lblIngresoValidadoConyuge.Text = dsInfoScore.Tables[2].Rows[0]["ingresovalidado"].ToString();
                                lblCapacidadPagoConyuge.Text = dsInfoScore.Tables[2].Rows[0]["capacidaddepago"].ToString();
                                lblTipoProductoConyuge.Text = dsInfoScore.Tables[2].Rows[0]["tipodeproducto"].ToString();
                                lblCupoAprobadoConyuge.Text = dsInfoScore.Tables[2].Rows[0]["cupoaprobado"].ToString();
                                lblGastoFinancieroConyuge.Text = dsInfoScore.Tables[2].Rows[0]["gastofinanciero"].ToString();
                            }

                            grdDetalleTarjetasCony.DataSource = dsInfoScore.Tables[4];
                            grdDetalleTarjetasCony.DataBind();

                            grdResultPoliticasCony.DataSource = dsInfoScore.Tables[6];
                            grdResultPoliticasCony.DataBind();
                        }
                    }
                    grdDetalleTarjetas.DataSource = dsInfoScore.Tables[3];
                    grdDetalleTarjetas.DataBind();

                    grdResultPoliticas.DataSource = dsInfoScore.Tables[5];
                    grdResultPoliticas.DataBind();
                }
                else
                {
                    ConsultaEquifax();
                }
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de consultar los datos." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea, "Exception : EQUIFAX");

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : EQUIFAX", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : EQUIFAX");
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
        ConsultaEquifax();
    }
    #region IMPRESIONES
    public class PDFFooter : PdfPageEventHelper
    {
        // This is the contentbyte object of the writer
        PdfContentByte cb, img;
        // we will put the final number of pages in a template
        PdfTemplate template;
        // this is the BaseFont we are going to use for the header / footer
        BaseFont bf = null;
        // This keeps track of the creation time
        DateTime PrintTime = DateTime.Now;
        #region Properties
        private string _Title;
        public string Title
        {
            get { return _Title; }
            set { _Title = value; }
        }

        private string _HeaderLeft;
        public string HeaderLeft
        {
            get { return _HeaderLeft; }
            set { _HeaderLeft = value; }
        }
        private string _HeaderRight;
        public string HeaderRight
        {
            get { return _HeaderRight; }
            set { _HeaderRight = value; }
        }
        private Font _HeaderFont;
        public Font HeaderFont
        {
            get { return _HeaderFont; }
            set { _HeaderFont = value; }
        }
        private Font _FooterFont;
        public Font FooterFont
        {
            get { return _FooterFont; }
            set { _FooterFont = value; }
        }
        #endregion
        // write on top of document
        public override void OnOpenDocument(PdfWriter writer, Document document)
        {
            //base.OnOpenDocument(writer, document);
            /*PdfPTable tabFot = new PdfPTable(new float[] { 1F });
            tabFot.SpacingAfter = 10F;
            PdfPCell cell;
            tabFot.TotalWidth = 300F;
            cell = new PdfPCell(new Phrase("Header"));
            tabFot.AddCell(cell);
            tabFot.WriteSelectedRows(0, -1, 150, document.Top, writer.DirectContent);*/

            try
            {
                PrintTime = DateTime.Now;
                bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                cb = writer.DirectContent;
                template = cb.CreateTemplate(50, 50);
            }
            catch (DocumentException de)
            {
            }
            catch (System.IO.IOException ioe)
            {
            }

        }

        // write on start of each page
        public override void OnStartPage(PdfWriter writer, Document Doc)
        {
            base.OnStartPage(writer, Doc);
            Rectangle pageSize = Doc.PageSize;

            if (HeaderLeft + HeaderRight != string.Empty)
            {
                PdfPTable HeaderTable = new PdfPTable(2);
                HeaderTable.DefaultCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                HeaderTable.TotalWidth = pageSize.Width - 80;
                HeaderTable.SetWidthPercentage(new float[] { 45, 45 }, pageSize);

                PdfPCell HeaderLeftCell = new PdfPCell(new Phrase(8, HeaderLeft, HeaderFont));
                HeaderLeftCell.Padding = 5;
                HeaderLeftCell.PaddingBottom = 8;
                HeaderLeftCell.BorderWidthRight = 0;
                HeaderTable.AddCell(HeaderLeftCell);
                PdfPCell HeaderRightCell = new PdfPCell(new Phrase(8, HeaderRight, HeaderFont));
                HeaderRightCell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                HeaderRightCell.Padding = 5;
                HeaderRightCell.PaddingBottom = 8;
                HeaderRightCell.BorderWidthLeft = 0;
                HeaderTable.AddCell(HeaderRightCell);
                cb.SetRGBColorFill(0, 0, 0);
                HeaderTable.WriteSelectedRows(0, -1, pageSize.GetLeft(40), pageSize.GetTop(50), cb);
            }


        }

        // write on end of each page
        int cont, suma;
        public override void OnEndPage(PdfWriter writer, Document Doc)
        {
            //******************NUMERACION  DE PAGINAS*************************
            r2d2 rRuta = new r2d2();
            base.OnEndPage(writer, Doc);
            int pageN = writer.PageNumber;
            String text = "Pagina " + pageN + " de ";
            float len = bf.GetWidthPoint(text, 8);
            Rectangle pageSize = Doc.PageSize;
            cb.SetRGBColorFill(100, 100, 100);
            cb.BeginText();
            cb.SetFontAndSize(bf, 8);
            cb.SetTextMatrix(pageSize.GetRight(100), pageSize.GetBottom(30));
            cb.ShowText(text);
            cb.EndText();
            cb.AddTemplate(template, pageSize.GetRight(100) + len, pageSize.GetBottom(30));

            //********************FIN NUMERACION DE PAGINA************************************

            //********************DATOS CABECERA**********************************************

            ///   PARA IMAGEN EN CABECERA
            Rectangle page = Doc.PageSize;
            // Step 2 - create two column table;
            PdfPTable head = new PdfPTable(1);
            head.TotalWidth = page.Width / 8;


            // add header image; PdfPCell() overload sizes image to fit cell

            //*****PRODUCCION
            PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(rRuta.pathTemp + @"\imagenes\CreaLogo.png"), true);

            //PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(@"C:\vimasistem\COOP_CREA_NET\financiero\imagenes\CreaLogo.png"), true); 
            imghead.HorizontalAlignment = Element.ALIGN_RIGHT;

            imghead.Border = Rectangle.NO_BORDER;
            head.AddCell(imghead);

            // write (write) table to PDF document;
            // WriteSelectedRows() requires you to specify absolute position!
            //head.WriteSelectedRows(0, -1, page.Width / 8, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
            head.WriteSelectedRows(0, -1, page.Width / 8, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
            //head.WriteSelectedRows(0, -1,page.Width / 2 + 200, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);

            //*************************FIN DATOS CABECERA*********************************************
        }

        //write on close of document
        public override void OnCloseDocument(PdfWriter writer, Document document)
        {
            //base.OnCloseDocument(writer, document);
            base.OnCloseDocument(writer, document);
            template.BeginText();
            template.SetFontAndSize(bf, 8);
            template.SetTextMatrix(0, 0);
            template.ShowText("" + (writer.PageNumber - 1));
            template.EndText();

        }
    }
    private void Imprimir(string sIDConsultaEquifax, string sCedula, string sConyuge)
    {
        DataSet dsInfoEquifax = null;
        string ruta, fic, sError, sPVError, sResultadoEvaluacion = "";

        try
        {
            dsInfoEquifax = (new clsProcedimientosEquifaxTC((objGeneral)Session["servidor"])).reporteEquifaxTC(sIDConsultaEquifax, sCedula, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : OBTENER INFORMACIÓN", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : OBTENER INFORMACIÓN");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : OBTENER INFORMACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : OBTENER INFORMACIÓN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            StringWriter sw = new StringWriter();
            string sNumeroCredito = sCedula.Length == 0 ? "0" : sCedula;

            /*string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\InformeEquifax1_" + sNumeroCredito + ".pdf";*/

            string rutaPrin = @"C:\tempScoreSocio";
            Directory.CreateDirectory(rutaPrin);
            string sNomDocumento = "InformeEquifax1_" + sNumeroCredito + "_" + DateTime.Now.Ticks + ".pdf";

            if (sConyuge == "S")
            {
                ruta = @"" + rutaPrin + "\\Score_" + txtCedulaSocio.Text + "_" + txtCedulaConyuge.Text;
                Directory.CreateDirectory(ruta);

                fic = @"" + ruta + "\\" + sNomDocumento;
            }
            else
            {
                fic = @"" + rutaPrin + "\\" + sNomDocumento;
            }

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

            Doc.SetMargins(35.0f, 35.0f, 50.0f, 40f);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();
            Doc.Open();

            Chunk Titulo = new Chunk("COOPERATIVA  DE AHORRO Y CRÉDITO " + ((objUsario)Session["usuarios"]).SNomEmp, FontFactory.GetFont("Verdana", 12, Font.BOLD));
            Paragraph pTitulo3 = new Paragraph();
            pTitulo3.Alignment = Element.ALIGN_CENTER;
            pTitulo3.Add(Titulo);
            Doc.Add(pTitulo3);

            #region DATOS DEL SOCIO
            try
            {
                Font FuenteTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                Font LetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font LetraScore = FontFactory.GetFont(FontFactory.TIMES, 50, Font.BOLD);
                Font LetraDetalle = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                PdfPTable DatIdConsult = new PdfPTable(2);
                DatIdConsult.WidthPercentage = 100;
                DatIdConsult.TotalWidth = page.Width - 90;
                DatIdConsult.HorizontalAlignment = 0;
                float[] widthstDatIdConsult = new float[] { .1f, .2f };
                DatIdConsult.SetWidths(widthstDatIdConsult);
                //---

                //---
                PdfPTable DatCab = new PdfPTable(2);
                DatCab.WidthPercentage = 100;
                DatCab.TotalWidth = page.Width - 90;
                DatCab.HorizontalAlignment = 0;
                float[] widthstDatCab = new float[] { .3f, .1f };
                DatCab.SetWidths(widthstDatCab);
                DatCab.SpacingBefore = 10f;

                //----
                PdfPCell celdN1 = new PdfPCell(new Phrase("Cédula de Identidad:", LetraTitulo));
                celdN1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdN1.HorizontalAlignment = Element.ALIGN_LEFT;
                celdN1.Border = 0;
                DatIdConsult.AddCell(celdN1);

                PdfPCell celdN3 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[0].Rows[0]["numero_id_consultada"].ToString(), LetraDetalle));
                celdN3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdN3.HorizontalAlignment = Element.ALIGN_LEFT;
                celdN3.Border = 0;
                DatIdConsult.AddCell(celdN3);
                //---

                //---
                PdfPCell celdN5 = new PdfPCell(new Phrase("Nombre:", LetraTitulo));
                celdN5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdN5.HorizontalAlignment = Element.ALIGN_LEFT;
                celdN5.Border = 0;
                DatIdConsult.AddCell(celdN5);

                PdfPCell celdN7 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[0].Rows[0]["nombresujeto"].ToString(), LetraDetalle));
                celdN7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdN7.HorizontalAlignment = Element.ALIGN_LEFT;
                celdN7.Border = 0;
                DatIdConsult.AddCell(celdN7);
                //---

                //---

                /*if (dsInfoEquifax.Tables[22].Rows.Count != 0)
                {
                    PdfPCell celdM1 = new PdfPCell(new Phrase("Mantiene Historial Crediticio Desde:", LetraTitulo));
                    celdM1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdM1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdM1.Border = 0;
                    DatIdConsult.AddCell(celdM1);

                    PdfPCell celdM2 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[22].Rows[0]["primerafecha"].ToString().Length == 0 ? "" : Convert.ToDateTime(dsInfoEquifax.Tables[22].Rows[0]["primerafecha"].ToString()).ToString("dd") + " de " + Convert.ToDateTime(dsInfoEquifax.Tables[22].Rows[0]["primerafecha"].ToString()).ToString("MMMM") + " de " + Convert.ToDateTime(dsInfoEquifax.Tables[22].Rows[0]["primerafecha"].ToString()).ToString("yyyy"), LetraDetalle));
                    celdM2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdM2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdM2.Border = 0;
                    DatIdConsult.AddCell(celdM2);
                }*/
                //---

                //---
                PdfPCell celdM3 = new PdfPCell(new Phrase("Usuario:", LetraTitulo));
                celdM3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdM3.HorizontalAlignment = Element.ALIGN_LEFT;
                celdM3.Border = 0;
                DatIdConsult.AddCell(celdM3);

                PdfPCell celdM4 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[0].Rows[0]["codigo_usuario"].ToString() + " " + dsInfoEquifax.Tables[0].Rows[0]["nombres_usuario"].ToString(), LetraDetalle));
                celdM4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdM4.HorizontalAlignment = Element.ALIGN_LEFT;
                celdM4.Border = 0;
                DatIdConsult.AddCell(celdM4);
                //---

                //---
                PdfPCell celdM5 = new PdfPCell(new Phrase("Sucursal:", LetraTitulo));
                celdM5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdM5.HorizontalAlignment = Element.ALIGN_LEFT;
                celdM5.Border = 0;
                DatIdConsult.AddCell(celdM5);

                PdfPCell celdM6 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[0].Rows[0]["codigo_sucursal"].ToString() + " " + dsInfoEquifax.Tables[0].Rows[0]["nombre_sucursal"].ToString(), LetraDetalle));
                celdM6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdM6.HorizontalAlignment = Element.ALIGN_LEFT;
                celdM6.Border = 0;
                DatIdConsult.AddCell(celdM6);
                //---

                //---
                PdfPCell celdM7 = new PdfPCell(new Phrase("Fecha Consulta:", LetraTitulo));
                celdM7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdM7.HorizontalAlignment = Element.ALIGN_LEFT;
                celdM7.Border = 0;
                DatIdConsult.AddCell(celdM7);

                PdfPCell celdM8 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[0].Rows[0]["fecha_consulta"].ToString(), LetraDetalle));
                celdM8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdM8.HorizontalAlignment = Element.ALIGN_LEFT;
                celdM8.Border = 0;
                DatIdConsult.AddCell(celdM8);
                //---

                //---SCORE
                PdfPTable DatScore = new PdfPTable(1);
                DatScore.WidthPercentage = 100;
                DatScore.TotalWidth = page.Width - 90;
                DatScore.HorizontalAlignment = 0;
                float[] widthstDatScore = new float[] { .1f, };
                DatScore.SetWidths(widthstDatScore);
                //---

                //---
                PdfPCell celdS1 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[1].Rows[0]["score"].ToString(), LetraScore));
                celdS1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdS1.HorizontalAlignment = Element.ALIGN_CENTER;
                celdS1.Border = 0;
                DatScore.AddCell(celdS1);
                //---

                //---
                PdfPCell celdS2 = new PdfPCell(new Phrase("SCORE MAX: " + dsInfoEquifax.Tables[1].Rows[0]["scoremax"].ToString(), LetraTitulo));
                celdS2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdS2.HorizontalAlignment = Element.ALIGN_CENTER;
                celdS2.Border = 0;
                DatScore.AddCell(celdS2);
                //---

                //---
                PdfPCell celCab0 = new PdfPCell(new Phrase("IDENTIFICACIÓN CONSULTADA", FuenteTitulo));
                celCab0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celCab0.HorizontalAlignment = Element.ALIGN_CENTER;
                celCab0.BackgroundColor = new BaseColor(46, 107, 175);
                DatCab.AddCell(celCab0);
                //---

                //---
                PdfPCell celCab1 = new PdfPCell(new Phrase("SCORE", FuenteTitulo));
                celCab1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celCab1.HorizontalAlignment = Element.ALIGN_CENTER;
                celCab1.BackgroundColor = new BaseColor(46, 107, 175);
                DatCab.AddCell(celCab1);
                //---

                //---
                PdfPCell celCab2 = new PdfPCell(DatIdConsult);
                celCab2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celCab2.HorizontalAlignment = Element.ALIGN_LEFT;
                celCab2.Padding = 1;
                DatCab.AddCell(celCab2);
                //---

                //---
                PdfPCell celCab3 = new PdfPCell(DatScore);
                celCab3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celCab3.HorizontalAlignment = Element.ALIGN_CENTER;
                celCab3.Padding = 1;
                DatCab.AddCell(celCab3);

                Doc.Add(DatCab);
                //----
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : EQUIFAX DATOS SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : EQUIFAX DATOS SOCIO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            #endregion

            #region RESULTADO SEGMENTACION
            try
            {
                Font FuenteTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                Font LetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font LetraTotal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                //---
                //----
                PdfPTable DatConten = new PdfPTable(4);
                DatConten.WidthPercentage = 100;
                DatConten.TotalWidth = page.Width - 90;
                DatConten.HorizontalAlignment = 0;
                float[] widthstDatConten = new float[] { .1f, .1f, .1f, .1f, };
                DatConten.SetWidths(widthstDatConten);
                DatConten.SpacingBefore = 10f;
                //------

                //------
                PdfPCell celdS0 = new PdfPCell(new Phrase("RESULTADOS SEGMENTACIÓN", FuenteTitulo));
                celdS0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS0.HorizontalAlignment = Element.ALIGN_LEFT;
                celdS0.Colspan = 10;
                celdS0.BackgroundColor = new BaseColor(46, 107, 175);
                DatConten.AddCell(celdS0);
                //------

                //------
                PdfPCell celdS1 = new PdfPCell(new Phrase("Resultado Evaluación:", LetraTitulo));
                celdS1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS1.HorizontalAlignment = Element.ALIGN_LEFT;
                DatConten.AddCell(celdS1);

                if (dsInfoEquifax.Tables[2].Rows[0]["resultadoevaluacion"].ToString() == "0")
                    sResultadoEvaluacion = "ANALISTA SIN INFORMACIÓN";

                if (dsInfoEquifax.Tables[2].Rows[0]["resultadoevaluacion"].ToString() == "1")
                    sResultadoEvaluacion = "ANALISTA";

                if (dsInfoEquifax.Tables[2].Rows[0]["resultadoevaluacion"].ToString() == "2")
                    sResultadoEvaluacion = "APROBADO";

                if (dsInfoEquifax.Tables[2].Rows[0]["resultadoevaluacion"].ToString() == "3")
                    sResultadoEvaluacion = "RECHAZADO";

                PdfPCell celdS2 = new PdfPCell(new Phrase(sResultadoEvaluacion, LetraDetalle));
                celdS2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS2.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdS2.PaddingRight = 20;
                DatConten.AddCell(celdS2);

                PdfPCell celdS3 = new PdfPCell(new Phrase("Modelo:", LetraTitulo));
                celdS3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS3.HorizontalAlignment = Element.ALIGN_LEFT;
                DatConten.AddCell(celdS3);

                PdfPCell celdS4 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[2].Rows[0]["modelo"].ToString(), LetraDetalle));
                celdS4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS4.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdS4.PaddingRight = 20;
                DatConten.AddCell(celdS4);
                //----

                //----
                PdfPCell celdS5 = new PdfPCell(new Phrase("Segmentación:", LetraTitulo));
                celdS5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS5.HorizontalAlignment = Element.ALIGN_LEFT;
                DatConten.AddCell(celdS5);

                PdfPCell celdS6 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[2].Rows[0]["segmentacion"].ToString(), LetraDetalle));
                celdS6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS6.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdS6.PaddingRight = 20;
                DatConten.AddCell(celdS6);

                PdfPCell celdS7 = new PdfPCell(new Phrase("Ingresos:", LetraTitulo));
                celdS7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS7.HorizontalAlignment = Element.ALIGN_LEFT;
                DatConten.AddCell(celdS7);

                PdfPCell celdS8 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[2].Rows[0]["ingresos"].ToString(), LetraDetalle));
                celdS8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS8.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdS8.PaddingRight = 20;
                DatConten.AddCell(celdS8);
                //----

                //----
                PdfPCell celdS9 = new PdfPCell(new Phrase("Resta Gasto Financiero:", LetraTitulo));
                celdS9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS9.HorizontalAlignment = Element.ALIGN_LEFT;
                DatConten.AddCell(celdS9);

                PdfPCell celdS11 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[2].Rows[0]["restagastofinanciero"].ToString(), LetraDetalle));
                celdS11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS11.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdS11.PaddingRight = 20;
                DatConten.AddCell(celdS11);

                PdfPCell celdS12 = new PdfPCell(new Phrase("Score Deudor:", LetraTitulo));
                celdS12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS12.HorizontalAlignment = Element.ALIGN_LEFT;
                DatConten.AddCell(celdS12);

                PdfPCell celdS13 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[2].Rows[0]["scoredeudor"].ToString(), LetraDetalle));
                celdS13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS13.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdS13.PaddingRight = 20;
                DatConten.AddCell(celdS13);
                //----

                //----
                PdfPCell celdS14 = new PdfPCell(new Phrase("Score Sobreendeudamiento:", LetraTitulo));
                celdS14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS14.HorizontalAlignment = Element.ALIGN_LEFT;
                DatConten.AddCell(celdS14);

                PdfPCell celdS15 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[2].Rows[0]["scoresobreendeudamiento"].ToString(), LetraDetalle));
                celdS15.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS15.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdS15.PaddingRight = 20;
                DatConten.AddCell(celdS15);

                PdfPCell celdS16 = new PdfPCell(new Phrase("Income Predictor:", LetraTitulo));
                celdS16.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS16.HorizontalAlignment = Element.ALIGN_LEFT;
                DatConten.AddCell(celdS16);

                PdfPCell celdS17 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[2].Rows[0]["incomepredictor"].ToString(), LetraDetalle));
                celdS17.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS17.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdS17.PaddingRight = 20;
                DatConten.AddCell(celdS17);
                //----

                //----
                PdfPCell celdS18 = new PdfPCell(new Phrase("Nivel de Ingreso:", LetraTitulo));
                celdS18.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS18.HorizontalAlignment = Element.ALIGN_LEFT;
                DatConten.AddCell(celdS18);

                PdfPCell celdS19 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[2].Rows[0]["niveldeingreso"].ToString(), LetraDetalle));
                celdS19.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS19.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdS19.PaddingRight = 20;
                DatConten.AddCell(celdS19);

                PdfPCell celdS20 = new PdfPCell(new Phrase("Ingreso Validado:", LetraTitulo));
                celdS20.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS20.HorizontalAlignment = Element.ALIGN_LEFT;
                DatConten.AddCell(celdS20);

                PdfPCell celdS21 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[2].Rows[0]["ingresovalidado"].ToString(), LetraDetalle));
                celdS21.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS21.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdS21.PaddingRight = 20;
                DatConten.AddCell(celdS21);
                //----

                //----
                PdfPCell celdS22 = new PdfPCell(new Phrase("Capacidad de Pago:", LetraTitulo));
                celdS22.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS22.HorizontalAlignment = Element.ALIGN_LEFT;
                DatConten.AddCell(celdS22);

                PdfPCell celdS23 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[2].Rows[0]["capacidaddepago"].ToString(), LetraDetalle));
                celdS23.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS23.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdS23.PaddingRight = 20;
                DatConten.AddCell(celdS23);

                PdfPCell celdS24 = new PdfPCell(new Phrase("Tipo de Producto:", LetraTitulo));
                celdS24.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS24.HorizontalAlignment = Element.ALIGN_LEFT;
                DatConten.AddCell(celdS24);

                PdfPCell celdS25 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[2].Rows[0]["tipodeproducto"].ToString(), LetraDetalle));
                celdS25.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS25.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdS25.PaddingRight = 20;
                DatConten.AddCell(celdS25);
                //----

                //----
                PdfPCell celdS26 = new PdfPCell(new Phrase("Cupo Sugerido:", LetraTitulo));
                celdS26.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS26.HorizontalAlignment = Element.ALIGN_LEFT;
                DatConten.AddCell(celdS26);

                PdfPCell celdS27 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[2].Rows[0]["cupoaprobado"].ToString(), LetraDetalle));
                celdS27.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS27.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdS27.PaddingRight = 20;
                DatConten.AddCell(celdS27);

                PdfPCell celdS28 = new PdfPCell(new Phrase("Gasto Financiero:", LetraTitulo));
                celdS28.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS28.HorizontalAlignment = Element.ALIGN_LEFT;
                DatConten.AddCell(celdS28);

                PdfPCell celdS29 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[2].Rows[0]["gastofinanciero"].ToString(), LetraDetalle));
                celdS29.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS29.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdS29.PaddingRight = 20;
                DatConten.AddCell(celdS29);
                //---

                Doc.Add(DatConten);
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RESULTADO SEGMENTACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RESULTADO SEGMENTACIÓN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            #endregion

            #region RESULTADOS POLITICAS
            try
            {
                Font FuenteTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                Font LetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font LetraTotal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                //---
                //----
                PdfPTable DatConten = new PdfPTable(3);
                DatConten.WidthPercentage = 100;
                DatConten.TotalWidth = page.Width - 90;
                DatConten.HorizontalAlignment = 0;
                float[] widthstDatConten = new float[] { .3f, .1f, .1f };
                DatConten.SetWidths(widthstDatConten);
                DatConten.SpacingBefore = 10f;
                //------

                //------
                PdfPCell celdS0 = new PdfPCell(new Phrase("RESULTADOS POLITICAS", FuenteTitulo));
                celdS0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS0.HorizontalAlignment = Element.ALIGN_LEFT;
                celdS0.Colspan = 4;
                celdS0.BackgroundColor = new BaseColor(46, 107, 175);
                DatConten.AddCell(celdS0);

                //------
                PdfPCell celdS1 = new PdfPCell(new Phrase("Política", LetraTitulo));
                celdS1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS1.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS1);

                PdfPCell celdS2 = new PdfPCell(new Phrase("Valor", LetraTitulo));
                celdS2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS2.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS2);

                PdfPCell celdS3 = new PdfPCell(new Phrase("Decisión", LetraTitulo));
                celdS3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS3.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS3);
                //---

                //---
                PdfPTable DatCentEnti = new PdfPTable(3);
                DatCentEnti.WidthPercentage = 100;
                DatCentEnti.TotalWidth = page.Width - 90;
                DatCentEnti.HorizontalAlignment = 0;
                float[] widthstDatCentEnti = new float[] { .3f, .1f, .3f };
                DatCentEnti.SetWidths(widthstDatCentEnti);
                DatCentEnti.SpacingBefore = 10f;
                //---
                for (int i = 0; i < dsInfoEquifax.Tables[3].Rows.Count; i++)
                {
                    //---
                    PdfPCell celdS12 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[3].Rows[i]["politica"].ToString(), LetraDetalle));
                    celdS12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdS12.HorizontalAlignment = Element.ALIGN_LEFT;
                    DatConten.AddCell(celdS12);

                    PdfPCell celdS13 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[3].Rows[i]["valor"].ToString(), LetraDetalle));
                    celdS13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdS13.HorizontalAlignment = Element.ALIGN_LEFT;
                    DatConten.AddCell(celdS13);

                    PdfPCell celdS14 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[3].Rows[i]["decision"].ToString(), LetraDetalle));
                    celdS14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdS14.HorizontalAlignment = Element.ALIGN_LEFT;
                    DatConten.AddCell(celdS14);
                }

                Doc.Add(DatConten);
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RESULTADOS POLITICAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RESULTADOS POLITICAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            #endregion


            #region DETALLE DE TARJETAS
            try
            {
                Font FuenteTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                Font LetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font LetraTotal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                //---
                //----
                PdfPTable DatConten = new PdfPTable(9);
                DatConten.WidthPercentage = 100;
                DatConten.TotalWidth = page.Width - 90;
                DatConten.HorizontalAlignment = 0;
                float[] widthstDatConten = new float[] { .2f, .2f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                DatConten.SetWidths(widthstDatConten);
                DatConten.SpacingBefore = 10f;
                //------

                //------
                PdfPCell celdS0 = new PdfPCell(new Phrase("DETALLE DE TARJETAS", FuenteTitulo));
                celdS0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS0.HorizontalAlignment = Element.ALIGN_LEFT;
                celdS0.Colspan = 9;
                celdS0.BackgroundColor = new BaseColor(46, 107, 175);
                DatConten.AddCell(celdS0);
                //------

                //------
                PdfPCell celdS1 = new PdfPCell(new Phrase("Institución", LetraTitulo));
                celdS1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS1.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS1);

                PdfPCell celdS2 = new PdfPCell(new Phrase("Emisor", LetraTitulo));
                celdS2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS2.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS2);

                PdfPCell celdS3 = new PdfPCell(new Phrase("Antiguedad", LetraTitulo));
                celdS3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS3.HorizontalAlignment = Element.ALIGN_CENTER;
                //celdS3.Border = 0;
                DatConten.AddCell(celdS3);

                PdfPCell celdS4 = new PdfPCell(new Phrase("Cupo", LetraTitulo));
                celdS4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS4.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS4);

                PdfPCell celdS5 = new PdfPCell(new Phrase("Saldo Actual", LetraTitulo));
                celdS5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS5.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS5);

                PdfPCell celdS6 = new PdfPCell(new Phrase("Saldo Prom.Ult. 6 Meses", LetraTitulo));
                celdS6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS6.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS6);

                PdfPCell celdS7 = new PdfPCell(new Phrase("% Uso Tarjeta", LetraTitulo));
                celdS7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS7.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS7);

                PdfPCell celdS8 = new PdfPCell(new Phrase("% Rela.Deuda.TC.Deuda", LetraTitulo));
                celdS8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS8.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS8);

                PdfPCell celdS9 = new PdfPCell(new Phrase("Nro.Tarjeta", LetraTitulo));
                celdS9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS9.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS9);
                //---

                //---
                PdfPTable DatCentEnti = new PdfPTable(9);
                DatCentEnti.WidthPercentage = 100;
                DatCentEnti.TotalWidth = page.Width - 90;
                DatCentEnti.HorizontalAlignment = 0;
                float[] widthstDatCentEnti = new float[] { .2f, .2f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                DatCentEnti.SetWidths(widthstDatCentEnti);
                //DatCentEnti.SpacingBefore = 10f;
                //---

                for (int i = 0; i < dsInfoEquifax.Tables[4].Rows.Count; i++)
                {
                    PdfPCell celdS12 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[4].Rows[i]["institucion"].ToString(), LetraDetalle));
                    celdS12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdS12.HorizontalAlignment = Element.ALIGN_LEFT;
                    DatConten.AddCell(celdS12);

                    PdfPCell celdS13 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[4].Rows[i]["emisor"].ToString(), LetraDetalle));
                    celdS13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdS13.HorizontalAlignment = Element.ALIGN_LEFT;
                    DatConten.AddCell(celdS13);

                    PdfPCell celdS14 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[4].Rows[i]["antiguedad"].ToString(), LetraDetalle));
                    celdS14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdS14.HorizontalAlignment = Element.ALIGN_LEFT;
                    DatConten.AddCell(celdS14);

                    PdfPCell celdS15 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[4].Rows[i]["cupo"].ToString(), LetraDetalle));
                    celdS15.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdS15.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DatConten.AddCell(celdS15);

                    PdfPCell celdS16 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[4].Rows[i]["saldoactual"].ToString(), LetraDetalle));
                    celdS16.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdS16.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DatConten.AddCell(celdS16);

                    PdfPCell celdS17 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[4].Rows[i]["saldopromedioultimos6meses"].ToString(), LetraDetalle));
                    celdS17.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdS17.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DatConten.AddCell(celdS17);

                    PdfPCell celdS18 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[4].Rows[i]["porcentajeusotarjeta"].ToString(), LetraDetalle));
                    celdS18.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdS18.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DatConten.AddCell(celdS18);

                    PdfPCell celdS19 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[4].Rows[i]["porcentajerelaciondeudatcdeudatotal"].ToString(), LetraDetalle));
                    celdS19.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdS19.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DatConten.AddCell(celdS19);

                    PdfPCell celdS20 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[4].Rows[i]["numerotarjetainv"].ToString(), LetraDetalle));
                    celdS20.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdS20.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DatConten.AddCell(celdS20);
                }

                Doc.Add(DatConten);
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE TARJETAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE TARJETAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            #endregion

            /*
            #region DEDUDA REFINANCIADA INFOCOM
            try
            {
                Font FuenteTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);
                Font LetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font LetraTotal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                //---
                //----
                PdfPTable DatConten = new PdfPTable(3);
                DatConten.WidthPercentage = 100;
                DatConten.TotalWidth = page.Width - 90;
                DatConten.HorizontalAlignment = 0;
                float[] widthstDatConten = new float[] { .3f, .1f, .3f };
                DatConten.SetWidths(widthstDatConten);
                DatConten.SpacingBefore = 2f;
                //------

                //------
                PdfPCell celdS1 = new PdfPCell(new Phrase("Institución", LetraTitulo));
                celdS1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS1.HorizontalAlignment = Element.ALIGN_CENTER;
                //celdS1.Border = 0;
                DatConten.AddCell(celdS1);

                PdfPCell celdS2 = new PdfPCell(new Phrase("Fecha", LetraTitulo));
                celdS2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS2.HorizontalAlignment = Element.ALIGN_CENTER;
                //celdS2.Border = 0;
                DatConten.AddCell(celdS2);

                PdfPCell celdS3 = new PdfPCell(new Phrase("Observación", LetraTitulo));
                celdS3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS3.HorizontalAlignment = Element.ALIGN_CENTER;
                //celdS3.Border = 0;
                DatConten.AddCell(celdS3);
                //---

                //---
                PdfPTable DatCentEnti = new PdfPTable(3);
                DatCentEnti.WidthPercentage = 100;
                DatCentEnti.TotalWidth = page.Width - 90;
                DatCentEnti.HorizontalAlignment = 0;
                float[] widthstDatCentEnti = new float[] { .3f, .1f, .3f };
                DatCentEnti.SetWidths(widthstDatCentEnti);
                //DatCentEnti.SpacingBefore = 10f;
                //---
                for (int i = 0; i < dsInfoEquifax.Tables[24].Rows.Count; i++)
                {
                    //---
                    PdfPCell celdS12 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[24].Rows[i]["institucion"].ToString(), LetraDetalle));
                    celdS12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdS12.HorizontalAlignment = Element.ALIGN_LEFT;
                    //celdS12.Border = 0;
                    DatConten.AddCell(celdS12);

                    PdfPCell celdS13 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[24].Rows[i]["fecha"].ToString().Length == 0 ? "" : Convert.ToDateTime(dsInfoEquifax.Tables[24].Rows[i]["fecha"].ToString()).ToString("dd/MM/yyyy"), LetraDetalle));
                    celdS13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdS13.HorizontalAlignment = Element.ALIGN_LEFT;
                    //celdS13.Border = 0;
                    DatConten.AddCell(celdS13);

                    PdfPCell celdS14 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[24].Rows[i]["observacion"].ToString(), LetraDetalle));
                    celdS14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdS14.HorizontalAlignment = Element.ALIGN_LEFT;
                    //celdS14.Border = 0;
                    DatConten.AddCell(celdS14);

                    Doc.Add(DatConten);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : DEUDA REFINANCIADA INFOCOM");
                return;
            }
            #endregion

            #region CENTRAL DE ENTIDADES DE MICRO FINANZAS
            try
            {
                Font FuenteTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);
                Font LetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font LetraTotal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                //---
                //----
                PdfPTable DatConten = new PdfPTable(11);
                DatConten.WidthPercentage = 100;
                DatConten.TotalWidth = page.Width - 90;
                DatConten.HorizontalAlignment = 0;
                float[] widthstDatConten = new float[] { .1f, .3f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                DatConten.SetWidths(widthstDatConten);
                DatConten.SpacingBefore = 10f;
                //------

                //------
                PdfPCell celdS0 = new PdfPCell(new Phrase("CENTRAL DE ENTIDADES DE MICRO FINANZAS (Información proporcionada por entidades reguladas por la SEPS y no reguladas)", FuenteTitulo));
                celdS0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS0.HorizontalAlignment = Element.ALIGN_LEFT;
                celdS0.Colspan = 11;
                celdS0.BackgroundColor = new BaseColor(46, 107, 175);
                DatConten.AddCell(celdS0);
                //------

                //------
                PdfPCell celdS1 = new PdfPCell(new Phrase("Fecha de Corte", LetraTitulo));
                celdS1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS1.HorizontalAlignment = Element.ALIGN_CENTER;
                //celdS1.Border = 0;
                DatConten.AddCell(celdS1);

                PdfPCell celdS2 = new PdfPCell(new Phrase("Institución Financiera", LetraTitulo));
                celdS2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS2.HorizontalAlignment = Element.ALIGN_CENTER;
                //celdS2.Border = 0;
                DatConten.AddCell(celdS2);

                PdfPCell celdS3 = new PdfPCell(new Phrase("Tipo Riesgo", LetraTitulo));
                celdS3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS3.HorizontalAlignment = Element.ALIGN_CENTER;
                //celdS3.Border = 0;
                DatConten.AddCell(celdS3);

                PdfPCell celdS4 = new PdfPCell(new Phrase("Tipo Crédito", LetraTitulo));
                celdS4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS4.HorizontalAlignment = Element.ALIGN_CENTER;
                //celdS4.Border = 0;
                DatConten.AddCell(celdS4);

                PdfPCell celdS5 = new PdfPCell(new Phrase("Total Vencer", LetraTitulo));
                celdS5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS5.HorizontalAlignment = Element.ALIGN_CENTER;
                //celdS5.Border = 0;
                DatConten.AddCell(celdS5);

                PdfPCell celdS6 = new PdfPCell(new Phrase("No Dev.Int.", LetraTitulo));
                celdS6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS6.HorizontalAlignment = Element.ALIGN_CENTER;
                //celdS6.Border = 0;
                DatConten.AddCell(celdS6);

                PdfPCell celdS7 = new PdfPCell(new Phrase("Total Vencido", LetraTitulo));
                celdS7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS7.HorizontalAlignment = Element.ALIGN_CENTER;
                //celdS7.Border = 0;
                DatConten.AddCell(celdS7);

                PdfPCell celdS8 = new PdfPCell(new Phrase("Dem.Judi.", LetraTitulo));
                celdS8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS8.HorizontalAlignment = Element.ALIGN_CENTER;
                //celdS8.Border = 0;
                DatConten.AddCell(celdS8);

                PdfPCell celdS9 = new PdfPCell(new Phrase("Cart.Cast.", LetraTitulo));
                celdS9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS9.HorizontalAlignment = Element.ALIGN_CENTER;
                //celdS9.Border = 0;
                DatConten.AddCell(celdS9);

                PdfPCell celdS10 = new PdfPCell(new Phrase("Saldo Deuda", LetraTitulo));
                celdS10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS10.HorizontalAlignment = Element.ALIGN_CENTER;
                //celdS10.Border = 0;
                DatConten.AddCell(celdS10);

                PdfPCell celdS11 = new PdfPCell(new Phrase("Tiempo Días Vencido", LetraTitulo));
                celdS11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS11.HorizontalAlignment = Element.ALIGN_CENTER;
                //celdS11.Border = 0;
                DatConten.AddCell(celdS11);
                //---

                //---
                PdfPTable DatCentEnti = new PdfPTable(11);
                DatCentEnti.WidthPercentage = 100;
                DatCentEnti.TotalWidth = page.Width - 90;
                DatCentEnti.HorizontalAlignment = 0;
                float[] widthstDatCentEnti = new float[] { .1f, .3f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                DatCentEnti.SetWidths(widthstDatCentEnti);
                //DatCentEnti.SpacingBefore = 10f;
                //---
                for (int i = 0; i < dsInfoEquifax.Tables[1].Rows.Count; i++)
                {
                    //---
                    if (dsInfoEquifax.Tables[1].Rows.Count - 1 != i)
                    {
                        PdfPCell celdS12 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[1].Rows[i]["fechacorte"].ToString().Length == 0 ? "" : Convert.ToDateTime(dsInfoEquifax.Tables[1].Rows[i]["fechacorte"].ToString()).ToString("dd/MM/yyyy"), LetraDetalle));
                        celdS12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS12.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS12.Border = 0;
                        DatConten.AddCell(celdS12);

                        PdfPCell celdS13 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[1].Rows[i]["institucion"].ToString(), LetraDetalle));
                        celdS13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS13.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS13.Border = 0;
                        DatConten.AddCell(celdS13);

                        PdfPCell celdS14 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[1].Rows[i]["tipodeudor"].ToString(), LetraDetalle));
                        celdS14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS14.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS14.Border = 0;
                        DatConten.AddCell(celdS14);

                        PdfPCell celdS15 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[1].Rows[i]["tipocredito"].ToString(), LetraDetalle));
                        celdS15.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS15.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS15.Border = 0;
                        DatConten.AddCell(celdS15);

                        PdfPCell celdS16 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[1].Rows[i]["porvencer"].ToString(), LetraDetalle));
                        celdS16.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS16.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS16.Border = 0;
                        DatConten.AddCell(celdS16);

                        PdfPCell celdS17 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[1].Rows[i]["nodevengaint"].ToString(), LetraDetalle));
                        celdS17.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS17.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS17.Border = 0;
                        DatConten.AddCell(celdS17);

                        PdfPCell celdS18 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[1].Rows[i]["vencido"].ToString(), LetraDetalle));
                        celdS18.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS18.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS18.Border = 0;
                        DatConten.AddCell(celdS18);

                        PdfPCell celdS19 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[1].Rows[i]["demandajudicial"].ToString(), LetraDetalle));
                        celdS19.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS19.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS19.Border = 0;
                        DatConten.AddCell(celdS19);

                        PdfPCell celdS20 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[1].Rows[i]["carteracastigada"].ToString(), LetraDetalle));
                        celdS20.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS20.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS20.Border = 0;
                        DatConten.AddCell(celdS20);

                        PdfPCell celdS21 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[1].Rows[i]["total"].ToString(), LetraDetalle));
                        celdS21.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS21.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS21.Border = 0;
                        DatConten.AddCell(celdS21);

                        PdfPCell celdS22 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[1].Rows[i]["diasvencido"].ToString(), LetraDetalle));
                        celdS22.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS22.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS22.Border = 0;
                        DatConten.AddCell(celdS22);
                    }
                    else
                    {
                        //---

                        //---
                        PdfPCell celdS15 = new PdfPCell(new Phrase("TOTAL", LetraTotal));
                        celdS15.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS15.HorizontalAlignment = Element.ALIGN_CENTER;
                        celdS15.Colspan = 4;
                        DatConten.AddCell(celdS15);

                        PdfPCell celdS16 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[1].Rows[i]["porvencer"].ToString(), LetraTotal));
                        celdS16.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS16.HorizontalAlignment = Element.ALIGN_RIGHT;
                        DatConten.AddCell(celdS16);

                        PdfPCell celdS17 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[1].Rows[i]["nodevengaint"].ToString(), LetraTotal));
                        celdS17.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS17.HorizontalAlignment = Element.ALIGN_RIGHT;
                        DatConten.AddCell(celdS17);

                        PdfPCell celdS18 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[1].Rows[i]["vencido"].ToString(), LetraTotal));
                        celdS18.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS18.HorizontalAlignment = Element.ALIGN_RIGHT;
                        DatConten.AddCell(celdS18);

                        PdfPCell celdS19 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[1].Rows[i]["demandajudicial"].ToString(), LetraTotal));
                        celdS19.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS19.HorizontalAlignment = Element.ALIGN_RIGHT;
                        DatConten.AddCell(celdS19);

                        PdfPCell celdS20 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[1].Rows[i]["carteracastigada"].ToString(), LetraTotal));
                        celdS20.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS20.HorizontalAlignment = Element.ALIGN_RIGHT;
                        DatConten.AddCell(celdS20);

                        PdfPCell celdS21 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[1].Rows[i]["total"].ToString(), LetraTotal));
                        celdS21.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS21.HorizontalAlignment = Element.ALIGN_RIGHT;
                        DatConten.AddCell(celdS21);

                        PdfPCell celdS22 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[1].Rows[i]["diasvencido"].ToString(), LetraTotal));
                        celdS22.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS22.HorizontalAlignment = Element.ALIGN_RIGHT;
                        DatConten.AddCell(celdS22);

                        Doc.Add(DatConten);
                        break;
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : EQUIFAX CENTRAL ENTI. MICRO.");
                return;
            }
            #endregion

            #region INFORMACION HISTORICA DE ENTIDADES REGULADAS POR EL MIES
            try
            {
                Font FuenteTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);
                Font LetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font LetraTotal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                //---
                //----
                PdfPTable DatConten = new PdfPTable(10);
                DatConten.WidthPercentage = 100;
                DatConten.TotalWidth = page.Width - 90;
                DatConten.HorizontalAlignment = 0;
                float[] widthstDatConten = new float[] { .1f, .3f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                DatConten.SetWidths(widthstDatConten);
                DatConten.SpacingBefore = 10f;
                //------

                //------
                PdfPCell celdS0 = new PdfPCell(new Phrase("Información Histórica de Entidades Reguladas por el MIES", FuenteTitulo));
                celdS0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS0.HorizontalAlignment = Element.ALIGN_CENTER;
                celdS0.Colspan = 10;
                celdS0.BackgroundColor = new BaseColor(46, 107, 175);
                DatConten.AddCell(celdS0);
                //------

                //------
                PdfPCell celdS1 = new PdfPCell(new Phrase("Fecha de Corte", LetraTitulo));
                celdS1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS1.HorizontalAlignment = Element.ALIGN_CENTER;
                //celdS1.Border = 0;
                DatConten.AddCell(celdS1);

                PdfPCell celdS2 = new PdfPCell(new Phrase("Institución", LetraTitulo));
                celdS2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS2.HorizontalAlignment = Element.ALIGN_CENTER;
                //celdS2.Border = 0;
                DatConten.AddCell(celdS2);

                PdfPCell celdH1 = new PdfPCell(new Phrase("Tipo Cred.", LetraTitulo));
                celdH1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdH1.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdH1);

                PdfPCell celdS3 = new PdfPCell(new Phrase("Deudor", LetraTitulo));
                celdS3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS3.HorizontalAlignment = Element.ALIGN_CENTER;
                //celdS3.Border = 0;
                DatConten.AddCell(celdS3);

                PdfPCell celdS4 = new PdfPCell(new Phrase("Valor Por Vencer", LetraTitulo));
                celdS4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS4.HorizontalAlignment = Element.ALIGN_CENTER;
                //celdS4.Border = 0;
                DatConten.AddCell(celdS4);

                PdfPCell celdS5 = new PdfPCell(new Phrase("Valor Vencido", LetraTitulo));
                celdS5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS5.HorizontalAlignment = Element.ALIGN_CENTER;
                //celdS5.Border = 0;
                DatConten.AddCell(celdS5);

                PdfPCell celdS6 = new PdfPCell(new Phrase("Valor NDI", LetraTitulo));
                celdS6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS6.HorizontalAlignment = Element.ALIGN_CENTER;
                //celdS6.Border = 0;
                DatConten.AddCell(celdS6);

                PdfPCell celdS7 = new PdfPCell(new Phrase("Demanda Judicial", LetraTitulo));
                celdS7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS7.HorizontalAlignment = Element.ALIGN_CENTER;
                //celdS7.Border = 0;
                DatConten.AddCell(celdS7);

                PdfPCell celdS8 = new PdfPCell(new Phrase("Cartera Castigada", LetraTitulo));
                celdS8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS8.HorizontalAlignment = Element.ALIGN_CENTER;
                //celdS8.Border = 0;
                DatConten.AddCell(celdS8);

                PdfPCell celdS9 = new PdfPCell(new Phrase("# Días Ven. Act.", LetraTitulo));
                celdS9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS9.HorizontalAlignment = Element.ALIGN_CENTER;
                //celdS9.Border = 0;
                DatConten.AddCell(celdS9);
                //---

                //---
                PdfPTable DatCentEnti = new PdfPTable(9);
                DatCentEnti.WidthPercentage = 100;
                DatCentEnti.TotalWidth = page.Width - 90;
                DatCentEnti.HorizontalAlignment = 0;
                float[] widthstDatCentEnti = new float[] { .1f, .3f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                DatCentEnti.SetWidths(widthstDatCentEnti);
                //DatCentEnti.SpacingBefore = 10f;
                //---
                for (int i = 0; i < dsInfoEquifax.Tables[25].Rows.Count; i++)
                {
                    PdfPCell celdS12 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[25].Rows[i]["FechaCorte"].ToString().Length == 0 ? "" : Convert.ToDateTime(dsInfoEquifax.Tables[25].Rows[i]["FechaCorte"].ToString()).ToString("dd/MM/yyyy"), LetraDetalle));
                    celdS12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdS12.HorizontalAlignment = Element.ALIGN_LEFT;
                    //celdS12.Border = 0;
                    DatConten.AddCell(celdS12);

                    PdfPCell celdS13 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[25].Rows[i]["NOM_INSTITUCION"].ToString(), LetraDetalle));
                    celdS13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdS13.HorizontalAlignment = Element.ALIGN_LEFT;
                    //celdS13.Border = 0;
                    DatConten.AddCell(celdS13);

                    PdfPCell celdS14 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[25].Rows[i]["NOM_TIPO_CRED"].ToString(), LetraDetalle));
                    celdS14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdS14.HorizontalAlignment = Element.ALIGN_LEFT;
                    //celdS14.Border = 0;
                    DatConten.AddCell(celdS14);

                    PdfPCell celdS15 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[25].Rows[i]["TIPO_DEUDOR"].ToString(), LetraDetalle));
                    celdS15.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdS15.HorizontalAlignment = Element.ALIGN_RIGHT;
                    //celdS15.Border = 0;
                    DatConten.AddCell(celdS15);

                    PdfPCell celdS16 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[25].Rows[i]["VAL_X_VENCER"].ToString(), LetraDetalle));
                    celdS16.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdS16.HorizontalAlignment = Element.ALIGN_RIGHT;
                    //celdS16.Border = 0;
                    DatConten.AddCell(celdS16);

                    PdfPCell celdS17 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[25].Rows[i]["VAL_VENCIDO"].ToString(), LetraDetalle));
                    celdS17.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdS17.HorizontalAlignment = Element.ALIGN_RIGHT;
                    //celdS17.Border = 0;
                    DatConten.AddCell(celdS17);

                    PdfPCell celdS18 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[25].Rows[i]["VAL_NDI"].ToString(), LetraDetalle));
                    celdS18.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdS18.HorizontalAlignment = Element.ALIGN_RIGHT;
                    //celdS18.Border = 0;
                    DatConten.AddCell(celdS18);

                    PdfPCell celdS19 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[25].Rows[i]["VAL_DEM_JUDICIAL"].ToString(), LetraDetalle));
                    celdS19.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdS19.HorizontalAlignment = Element.ALIGN_RIGHT;
                    //celdS19.Border = 0;
                    DatConten.AddCell(celdS19);

                    PdfPCell celdS20 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[25].Rows[i]["VAL_CART_CASTIGADA"].ToString(), LetraDetalle));
                    celdS20.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdS20.HorizontalAlignment = Element.ALIGN_RIGHT;
                    //celdS20.Border = 0;
                    DatConten.AddCell(celdS20);

                    PdfPCell celdH20 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[25].Rows[i]["NUM_DIAS_VENCIDO_ACTUALIZADO"].ToString(), LetraDetalle));
                    celdH20.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celdH20.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DatConten.AddCell(celdH20);
                }

                Doc.Add(DatConten);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : HISTORIAL INFOCOM.");
                return;
            }
            #endregion

            if (dsInfoEquifax.Tables[3].Rows.Count != 0)
            {
                if (dsInfoEquifax.Tables[3].Rows[0]["SBS"].ToString() == "SBS2")
                {
                    #region SBS
                    try
                    {
                        Font FuenteTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);
                        Font LetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                        Font LetraTotal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                        Font LetraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                        //---
                        //----
                        PdfPTable DatConten = new PdfPTable(3);
                        DatConten.WidthPercentage = 100;
                        DatConten.TotalWidth = page.Width - 90;
                        DatConten.HorizontalAlignment = 0;
                        float[] widthstDatConten = new float[] { .3f, .1f, .1f };
                        DatConten.SetWidths(widthstDatConten);
                        DatConten.SpacingBefore = 10f;
                        //------

                        //------
                        PdfPCell celdS0 = new PdfPCell(new Phrase("Deuda reportada por el sistema financiero", FuenteTitulo));
                        celdS0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS0.HorizontalAlignment = Element.ALIGN_CENTER;
                        celdS0.Colspan = 12;
                        celdS0.BackgroundColor = new BaseColor(46, 107, 175);
                        DatConten.AddCell(celdS0);
                        //------

                        //------
                        PdfPCell celdS1 = new PdfPCell(new Phrase("Título", LetraTitulo));
                        celdS1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS1.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS1.Border = 0;
                        DatConten.AddCell(celdS1);

                        PdfPCell celdS2 = new PdfPCell(new Phrase("Fecha de Corte", LetraTitulo));
                        celdS2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS2.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS2.Border = 0;
                        DatConten.AddCell(celdS2);

                        PdfPCell celdS3 = new PdfPCell(new Phrase("Total", LetraTitulo));
                        celdS3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS3.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS3.Border = 0;
                        DatConten.AddCell(celdS3);
                        //---

                        //---
                        PdfPTable DatCentEnti = new PdfPTable(3);
                        DatCentEnti.WidthPercentage = 100;
                        DatCentEnti.TotalWidth = page.Width - 90;
                        DatCentEnti.HorizontalAlignment = 0;
                        float[] widthstDatCentEnti = new float[] { .3f, .1f, .1f };
                        DatCentEnti.SetWidths(widthstDatCentEnti);
                        //DatCentEnti.SpacingBefore = 10f;
                        //---
                        for (int i = 0; i < dsInfoEquifax.Tables[3].Rows.Count; i++)
                        {
                            PdfPCell celdS12 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[3].Rows[i]["titulo"].ToString(), LetraDetalle));
                            celdS12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celdS12.HorizontalAlignment = Element.ALIGN_LEFT;
                            //celdS12.Border = 0;
                            DatConten.AddCell(celdS12);

                            PdfPCell celdS13 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[3].Rows[i]["fechacorte"].ToString().Length == 0 ? "" : Convert.ToDateTime(dsInfoEquifax.Tables[3].Rows[i]["fechacorte"].ToString()).ToString("dd/MM/yyyy"), LetraDetalle));
                            celdS13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celdS13.HorizontalAlignment = Element.ALIGN_CENTER;
                            //celdS13.Border = 0;
                            DatConten.AddCell(celdS13);

                            PdfPCell celdS14 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[3].Rows[i]["total"].ToString(), LetraDetalle));
                            celdS14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celdS14.HorizontalAlignment = Element.ALIGN_RIGHT;
                            //celdS14.Border = 0;
                            DatConten.AddCell(celdS14);

                            Doc.Add(DatConten);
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

                        OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                                  "Mensaje de Error: " + ex.Message + "<br>" +
                                                  "Número Línea: " + linea, "Exception : SBS");
                        return;
                    }
                    #endregion
                }
                else
                {
                    #region DEUDA REPORTADA POR EL SISTEMA FINANCIERO
                    try
                    {
                        Font FuenteTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);
                        Font LetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                        Font LetraTotal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                        Font LetraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                        //---
                        //----
                        PdfPTable DatConten = new PdfPTable(12);
                        DatConten.WidthPercentage = 100;
                        DatConten.TotalWidth = page.Width - 90;
                        DatConten.HorizontalAlignment = 0;
                        float[] widthstDatConten = new float[] { .1f, .3f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                        DatConten.SetWidths(widthstDatConten);
                        DatConten.SpacingBefore = 10f;
                        //------

                        //------
                        PdfPCell celdS0 = new PdfPCell(new Phrase("Deuda reportada por el sistema financiero", FuenteTitulo));
                        celdS0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS0.HorizontalAlignment = Element.ALIGN_CENTER;
                        celdS0.Colspan = 12;
                        celdS0.BackgroundColor = new BaseColor(46, 107, 175);
                        DatConten.AddCell(celdS0);
                        //------

                        //------
                        PdfPCell celdS1 = new PdfPCell(new Phrase("Fecha de Corte", LetraTitulo));
                        celdS1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS1.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS1.Border = 0;
                        DatConten.AddCell(celdS1);

                        PdfPCell celdS2 = new PdfPCell(new Phrase("Institución", LetraTitulo));
                        celdS2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS2.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS2.Border = 0;
                        DatConten.AddCell(celdS2);

                        PdfPCell celdS3 = new PdfPCell(new Phrase("Tipo Riesgo", LetraTitulo));
                        celdS3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS3.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS3.Border = 0;
                        DatConten.AddCell(celdS3);

                        PdfPCell celdS4 = new PdfPCell(new Phrase("Tipo Crédito", LetraTitulo));
                        celdS4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS4.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS4.Border = 0;
                        DatConten.AddCell(celdS4);

                        PdfPCell celdS5 = new PdfPCell(new Phrase("Vinc.", LetraTitulo));
                        celdS5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS5.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS5.Border = 0;
                        DatConten.AddCell(celdS5);

                        PdfPCell celdTV6 = new PdfPCell(new Phrase("Total Vencer", LetraTitulo));
                        celdTV6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdTV6.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS6.Border = 0;
                        DatConten.AddCell(celdTV6);

                        PdfPCell celdS6 = new PdfPCell(new Phrase("No Dev.Int.", LetraTitulo));
                        celdS6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS6.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS6.Border = 0;
                        DatConten.AddCell(celdS6);

                        PdfPCell celdS7 = new PdfPCell(new Phrase("Total Vencido", LetraTitulo));
                        celdS7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS7.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS7.Border = 0;
                        DatConten.AddCell(celdS7);

                        PdfPCell celdS8 = new PdfPCell(new Phrase("Dem.Judi.", LetraTitulo));
                        celdS8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS8.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS8.Border = 0;
                        DatConten.AddCell(celdS8);

                        PdfPCell celdS9 = new PdfPCell(new Phrase("Cart.Cast.", LetraTitulo));
                        celdS9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS9.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS9.Border = 0;
                        DatConten.AddCell(celdS9);

                        PdfPCell celdS10 = new PdfPCell(new Phrase("Saldo Deuda", LetraTitulo));
                        celdS10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS10.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS10.Border = 0;
                        DatConten.AddCell(celdS10);

                        PdfPCell celdS11 = new PdfPCell(new Phrase("Ac.Conc.", LetraTitulo));
                        celdS11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS11.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS11.Border = 0;
                        DatConten.AddCell(celdS11);
                        //---

                        //---
                        PdfPTable DatCentEnti = new PdfPTable(12);
                        DatCentEnti.WidthPercentage = 100;
                        DatCentEnti.TotalWidth = page.Width - 90;
                        DatCentEnti.HorizontalAlignment = 0;
                        float[] widthstDatCentEnti = new float[] { .1f, .3f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                        DatCentEnti.SetWidths(widthstDatCentEnti);
                        //DatCentEnti.SpacingBefore = 10f;
                        //---
                        for (int i = 0; i < dsInfoEquifax.Tables[3].Rows.Count; i++)
                        {
                            //---
                            if (dsInfoEquifax.Tables[3].Rows.Count - 1 != i)
                            {
                                PdfPCell celdS12 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[3].Rows[i]["fechacorte"].ToString().Length == 0 ? "" : Convert.ToDateTime(dsInfoEquifax.Tables[3].Rows[i]["fechacorte"].ToString()).ToString("dd/MM/yyyy"), LetraDetalle));
                                celdS12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celdS12.HorizontalAlignment = Element.ALIGN_LEFT;
                                //celdS12.Border = 0;
                                DatConten.AddCell(celdS12);

                                PdfPCell celdS13 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[3].Rows[i]["institucion"].ToString(), LetraDetalle));
                                celdS13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celdS13.HorizontalAlignment = Element.ALIGN_LEFT;
                                //celdS13.Border = 0;
                                DatConten.AddCell(celdS13);

                                PdfPCell celdS14 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[3].Rows[i]["tipodeudor"].ToString(), LetraDetalle));
                                celdS14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celdS14.HorizontalAlignment = Element.ALIGN_LEFT;
                                //celdS14.Border = 0;
                                DatConten.AddCell(celdS14);

                                PdfPCell celdS15 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[3].Rows[i]["tipocredito"].ToString(), LetraDetalle));
                                celdS15.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celdS15.HorizontalAlignment = Element.ALIGN_LEFT;
                                //celdS15.Border = 0;
                                DatConten.AddCell(celdS15);

                                PdfPCell celdS16 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[3].Rows[i]["causalvinculacion"].ToString(), LetraDetalle));
                                celdS16.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celdS16.HorizontalAlignment = Element.ALIGN_RIGHT;
                                //celdS16.Border = 0;
                                DatConten.AddCell(celdS16);

                                PdfPCell celdS17 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[3].Rows[i]["totalvencer"].ToString(), LetraDetalle));
                                celdS17.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celdS17.HorizontalAlignment = Element.ALIGN_RIGHT;
                                //celdS17.Border = 0;
                                DatConten.AddCell(celdS17);

                                PdfPCell celdS18 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[3].Rows[i]["nodevengaint"].ToString(), LetraDetalle));
                                celdS18.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celdS18.HorizontalAlignment = Element.ALIGN_RIGHT;
                                //celdS18.Border = 0;
                                DatConten.AddCell(celdS18);

                                PdfPCell celdS19 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[3].Rows[i]["totalvencido"].ToString(), LetraDetalle));
                                celdS19.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celdS19.HorizontalAlignment = Element.ALIGN_RIGHT;
                                //celdS19.Border = 0;
                                DatConten.AddCell(celdS19);

                                PdfPCell celdS20 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[3].Rows[i]["demandajudicial"].ToString(), LetraDetalle));
                                celdS20.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celdS20.HorizontalAlignment = Element.ALIGN_RIGHT;
                                //celdS20.Border = 0;
                                DatConten.AddCell(celdS20);

                                PdfPCell celdS21 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[3].Rows[i]["carteracastigada"].ToString(), LetraDetalle));
                                celdS21.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celdS21.HorizontalAlignment = Element.ALIGN_RIGHT;
                                //celdS21.Border = 0;
                                DatConten.AddCell(celdS21);

                                PdfPCell celdS22 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[3].Rows[i]["saldodeuda"].ToString(), LetraDetalle));
                                celdS22.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celdS22.HorizontalAlignment = Element.ALIGN_RIGHT;
                                //celdS22.Border = 0;
                                DatConten.AddCell(celdS22);

                                PdfPCell celdS23 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[3].Rows[i]["acuerdoconcordato"].ToString(), LetraDetalle));
                                celdS23.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celdS23.HorizontalAlignment = Element.ALIGN_RIGHT;
                                //celdS23.Border = 0;
                                DatConten.AddCell(celdS23);
                            }
                            else
                            {
                                //---

                                //---
                                PdfPCell celdS15 = new PdfPCell(new Phrase("TOTAL", LetraTotal));
                                celdS15.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celdS15.HorizontalAlignment = Element.ALIGN_CENTER;
                                celdS15.Colspan = 5;
                                DatConten.AddCell(celdS15);

                                PdfPCell celdS17 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[3].Rows[i]["totalvencer"].ToString(), LetraTotal));
                                celdS17.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celdS17.HorizontalAlignment = Element.ALIGN_RIGHT;
                                DatConten.AddCell(celdS17);

                                PdfPCell celdS18 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[3].Rows[i]["nodevengaint"].ToString(), LetraTotal));
                                celdS18.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celdS18.HorizontalAlignment = Element.ALIGN_RIGHT;
                                DatConten.AddCell(celdS18);

                                PdfPCell celdS19 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[3].Rows[i]["totalvencido"].ToString(), LetraTotal));
                                celdS19.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celdS19.HorizontalAlignment = Element.ALIGN_RIGHT;
                                DatConten.AddCell(celdS19);

                                PdfPCell celdS20 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[3].Rows[i]["demandajudicial"].ToString(), LetraTotal));
                                celdS20.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celdS20.HorizontalAlignment = Element.ALIGN_RIGHT;
                                DatConten.AddCell(celdS20);

                                PdfPCell celdS21 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[3].Rows[i]["carteracastigada"].ToString(), LetraTotal));
                                celdS21.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celdS21.HorizontalAlignment = Element.ALIGN_RIGHT;
                                DatConten.AddCell(celdS21);

                                PdfPCell celdS22 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[3].Rows[i]["saldodeuda"].ToString(), LetraTotal));
                                celdS22.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celdS22.HorizontalAlignment = Element.ALIGN_RIGHT;
                                DatConten.AddCell(celdS22);

                                PdfPCell celdS23 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[3].Rows[i]["acuerdoconcordato"].ToString(), LetraTotal));
                                celdS23.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celdS23.HorizontalAlignment = Element.ALIGN_RIGHT;
                                DatConten.AddCell(celdS23);

                                Doc.Add(DatConten);
                                break;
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

                        OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                                  "Mensaje de Error: " + ex.Message + "<br>" +
                                                  "Número Línea: " + linea, "Exception : EQUIFAX DEUDA REPORTADA SBS");
                        return;
                    }
                    #endregion
                }
            }

            #region ANALISIS SALDO POR VENCER
            try
            {
                Font FuenteTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);
                Font LetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font LetraTotal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                //---
                //----
                PdfPTable DatConten = new PdfPTable(8);
                DatConten.WidthPercentage = 100;
                DatConten.TotalWidth = page.Width - 90;
                DatConten.HorizontalAlignment = 0;
                float[] widthstDatConten = new float[] { .1f, .3f, .1f, .1f, .1f, .1f, .1f, .1f };
                DatConten.SetWidths(widthstDatConten);
                DatConten.SpacingBefore = 10f;
                //------

                //------
                PdfPCell celdS0 = new PdfPCell(new Phrase("Análisis de saldos por vencer a nivel del sistema financiero", FuenteTitulo));
                celdS0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS0.HorizontalAlignment = Element.ALIGN_CENTER;
                celdS0.Colspan = 8;
                celdS0.BackgroundColor = new BaseColor(46, 107, 175);
                DatConten.AddCell(celdS0);
                //------

                //------
                PdfPCell celdS1 = new PdfPCell(new Phrase("Fecha", LetraTitulo));
                celdS1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS1.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS1);

                PdfPCell celdS2 = new PdfPCell(new Phrase("Institución Financiera", LetraTitulo));
                celdS2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS2.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS2);

                PdfPCell celdS3 = new PdfPCell(new Phrase("Tipo por Vencer", LetraTitulo));
                celdS3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS3.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS3);

                PdfPCell celdS4 = new PdfPCell(new Phrase("Por vencer 1 a 30 días", LetraTitulo));
                celdS4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS4.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS4);

                PdfPCell celdS5 = new PdfPCell(new Phrase("Por vencer 1-3 meses", LetraTitulo));
                celdS5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS5.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS5);

                PdfPCell celdTV6 = new PdfPCell(new Phrase("Por vencer 3-6 meses", LetraTitulo));
                celdTV6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdTV6.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdTV6);

                PdfPCell celdS6 = new PdfPCell(new Phrase("Por vencer 6-12 meses", LetraTitulo));
                celdS6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS6.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS6);

                PdfPCell celdS7 = new PdfPCell(new Phrase("Por vencer más 12 meses", LetraTitulo));
                celdS7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS7.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS7);
                //---

                //---
                PdfPTable DatCentEnti = new PdfPTable(8);
                DatCentEnti.WidthPercentage = 100;
                DatCentEnti.TotalWidth = page.Width - 90;
                DatCentEnti.HorizontalAlignment = 0;
                float[] widthstDatCentEnti = new float[] { .1f, .3f, .1f, .1f, .1f, .1f, .1f, .1f };
                DatCentEnti.SetWidths(widthstDatCentEnti);
                //DatCentEnti.SpacingBefore = 10f;
                //---
                for (int i = 0; i < dsInfoEquifax.Tables[4].Rows.Count; i++)
                {
                    //---
                    if (dsInfoEquifax.Tables[4].Rows.Count - 1 != i)
                    {
                        PdfPCell celdS12 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[4].Rows[i]["fechacorte"].ToString().Length == 0 ? "" : Convert.ToDateTime(dsInfoEquifax.Tables[4].Rows[i]["fechacorte"].ToString()).ToString("dd/MM/yyyy"), LetraDetalle));
                        celdS12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS12.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS12.Border = 0;
                        DatConten.AddCell(celdS12);

                        PdfPCell celdS13 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[4].Rows[i]["institucion"].ToString(), LetraDetalle));
                        celdS13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS13.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS13.Border = 0;
                        DatConten.AddCell(celdS13);

                        PdfPCell celdS14 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[4].Rows[i]["totalporvencer"].ToString(), LetraDetalle));
                        celdS14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS14.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS14.Border = 0;
                        DatConten.AddCell(celdS14);

                        PdfPCell celdS15 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[4].Rows[i]["porvencer0a1"].ToString(), LetraDetalle));
                        celdS15.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS15.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS15.Border = 0;
                        DatConten.AddCell(celdS15);

                        PdfPCell celdS16 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[4].Rows[i]["porvencer1a3"].ToString(), LetraDetalle));
                        celdS16.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS16.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS16.Border = 0;
                        DatConten.AddCell(celdS16);

                        PdfPCell celdS17 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[4].Rows[i]["porvencer3a6"].ToString(), LetraDetalle));
                        celdS17.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS17.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS17.Border = 0;
                        DatConten.AddCell(celdS17);

                        PdfPCell celdS18 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[4].Rows[i]["porvencer6a12"].ToString(), LetraDetalle));
                        celdS18.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS18.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS18.Border = 0;
                        DatConten.AddCell(celdS18);

                        PdfPCell celdS19 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[4].Rows[i]["porvencer12"].ToString(), LetraDetalle));
                        celdS19.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS19.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS19.Border = 0;
                        DatConten.AddCell(celdS19);
                    }
                    else
                    {
                        //---

                        //---
                        PdfPCell celdS15 = new PdfPCell(new Phrase("TOTAL", LetraTotal));
                        celdS15.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS15.HorizontalAlignment = Element.ALIGN_CENTER;
                        celdS15.Colspan = 2;
                        DatConten.AddCell(celdS15);

                        PdfPCell celdS14 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[4].Rows[i]["totalporvencer"].ToString(), LetraDetalle));
                        celdS14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS14.HorizontalAlignment = Element.ALIGN_RIGHT;
                        DatConten.AddCell(celdS14);

                        PdfPCell celdS15P = new PdfPCell(new Phrase(dsInfoEquifax.Tables[4].Rows[i]["porvencer0a1"].ToString(), LetraDetalle));
                        celdS15P.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS15P.HorizontalAlignment = Element.ALIGN_RIGHT;
                        DatConten.AddCell(celdS15P);

                        PdfPCell celdS16 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[4].Rows[i]["porvencer1a3"].ToString(), LetraDetalle));
                        celdS16.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS16.HorizontalAlignment = Element.ALIGN_RIGHT;
                        DatConten.AddCell(celdS16);

                        PdfPCell celdS17 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[4].Rows[i]["porvencer3a6"].ToString(), LetraDetalle));
                        celdS17.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS17.HorizontalAlignment = Element.ALIGN_RIGHT;
                        DatConten.AddCell(celdS17);

                        PdfPCell celdS18 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[4].Rows[i]["porvencer6a12"].ToString(), LetraDetalle));
                        celdS18.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS18.HorizontalAlignment = Element.ALIGN_RIGHT;
                        DatConten.AddCell(celdS18);

                        PdfPCell celdS19 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[4].Rows[i]["porvencer12"].ToString(), LetraDetalle));
                        celdS19.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS19.HorizontalAlignment = Element.ALIGN_RIGHT;
                        DatConten.AddCell(celdS19);

                        Doc.Add(DatConten);
                        break;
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : EQUIFAX SALDO X VEN. SIS. FINANCIERO");
                return;
            }
            #endregion

            #region VALOR DEUDA TOTAL EN LOS 3 SEGMENTOS SIN IESS
            try
            {
                Font FuenteTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);
                Font LetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font LetraTotal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                //---
                //----
                PdfPTable DatConten = new PdfPTable(7);
                DatConten.WidthPercentage = 100;
                DatConten.TotalWidth = page.Width - 90;
                DatConten.HorizontalAlignment = 0;
                float[] widthstDatConten = new float[] { .3f, .1f, .2f, .1f, .2f, .2f, .2f };
                DatConten.SetWidths(widthstDatConten);
                DatConten.SpacingBefore = 10f;
                //------

                //------
                PdfPCell celdS0 = new PdfPCell(new Phrase("Valor actual de deuda total reportada en el Sistema Financiero, Regulado SB, Regulado SEPS y Sector Comercial.", FuenteTitulo));
                celdS0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS0.HorizontalAlignment = Element.ALIGN_CENTER;
                celdS0.Colspan = 7;
                celdS0.BackgroundColor = new BaseColor(46, 107, 175);
                DatConten.AddCell(celdS0);
                //------

                //------
                PdfPCell celdS1 = new PdfPCell(new Phrase("Acreedor", LetraTitulo));
                celdS1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS1.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS1);

                PdfPCell celdS2 = new PdfPCell(new Phrase("Por Vencer", LetraTitulo));
                celdS2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS2.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS2);

                PdfPCell celdS3 = new PdfPCell(new Phrase("No Devenga Intereses", LetraTitulo));
                celdS3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS3.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS3);

                PdfPCell celdS4 = new PdfPCell(new Phrase("Vencido", LetraTitulo));
                celdS4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS4.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS4);

                PdfPCell celdS5 = new PdfPCell(new Phrase("Saldo Deuda", LetraTitulo));
                celdS5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS5.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS5);

                PdfPCell celdTV6 = new PdfPCell(new Phrase("Demanda Judicial", LetraTitulo));
                celdTV6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdTV6.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdTV6);

                PdfPCell celdS6 = new PdfPCell(new Phrase("Cartera Castigada", LetraTitulo));
                celdS6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS6.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS6);
                //---

                //---
                PdfPTable DatCentEnti = new PdfPTable(7);
                DatCentEnti.WidthPercentage = 100;
                DatCentEnti.TotalWidth = page.Width - 90;
                DatCentEnti.HorizontalAlignment = 0;
                float[] widthstDatCentEnti = new float[] { .3f, .1f, .2f, .1f, .2f, .2f, .2f };
                DatCentEnti.SetWidths(widthstDatCentEnti);
                //DatCentEnti.SpacingBefore = 10f;
                //---
                for (int i = 0; i < dsInfoEquifax.Tables[5].Rows.Count; i++)
                {
                    //---
                    if (dsInfoEquifax.Tables[5].Rows.Count - 1 != i)
                    {
                        PdfPCell celdS12 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[5].Rows[i]["titulo"].ToString(), LetraDetalle));
                        celdS12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS12.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS12.Border = 0;
                        DatConten.AddCell(celdS12);

                        PdfPCell celdS13 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[5].Rows[i]["porvencer"].ToString(), LetraDetalle));
                        celdS13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS13.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS13.Border = 0;
                        DatConten.AddCell(celdS13);

                        PdfPCell celdS14 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[5].Rows[i]["nodevengaint"].ToString(), LetraDetalle));
                        celdS14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS14.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS14.Border = 0;
                        DatConten.AddCell(celdS14);

                        PdfPCell celdS15 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[5].Rows[i]["vencido"].ToString(), LetraDetalle));
                        celdS15.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS15.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS15.Border = 0;
                        DatConten.AddCell(celdS15);

                        PdfPCell celdS16 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[5].Rows[i]["total"].ToString(), LetraDetalle));
                        celdS16.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS16.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS16.Border = 0;
                        DatConten.AddCell(celdS16);

                        PdfPCell celdS17 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[5].Rows[i]["demandajudicial"].ToString(), LetraDetalle));
                        celdS17.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS17.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS17.Border = 0;
                        DatConten.AddCell(celdS17);

                        PdfPCell celdS18 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[5].Rows[i]["carteracastigada"].ToString(), LetraDetalle));
                        celdS18.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS18.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS18.Border = 0;
                        DatConten.AddCell(celdS18);
                    }
                    else
                    {
                        //---

                        //---
                        PdfPCell celdS12 = new PdfPCell(new Phrase("TOTAL", LetraTotal));
                        celdS12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS12.HorizontalAlignment = Element.ALIGN_LEFT;
                        DatConten.AddCell(celdS12);

                        PdfPCell celdS13 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[5].Rows[i]["porvencer"].ToString(), LetraTotal));
                        celdS13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS13.HorizontalAlignment = Element.ALIGN_LEFT;
                        DatConten.AddCell(celdS13);

                        PdfPCell celdS14 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[5].Rows[i]["nodevengaint"].ToString(), LetraTotal));
                        celdS14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS14.HorizontalAlignment = Element.ALIGN_RIGHT;
                        DatConten.AddCell(celdS14);

                        PdfPCell celdS15 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[5].Rows[i]["vencido"].ToString(), LetraTotal));
                        celdS15.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS15.HorizontalAlignment = Element.ALIGN_RIGHT;
                        DatConten.AddCell(celdS15);

                        PdfPCell celdS16 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[5].Rows[i]["total"].ToString(), LetraTotal));
                        celdS16.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS16.HorizontalAlignment = Element.ALIGN_RIGHT;
                        DatConten.AddCell(celdS16);

                        PdfPCell celdS17 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[5].Rows[i]["demandajudicial"].ToString(), LetraTotal));
                        celdS17.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS17.HorizontalAlignment = Element.ALIGN_RIGHT;
                        DatConten.AddCell(celdS17);

                        PdfPCell celdS18 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[5].Rows[i]["carteracastigada"].ToString(), LetraTotal));
                        celdS18.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS18.HorizontalAlignment = Element.ALIGN_RIGHT;
                        DatConten.AddCell(celdS18);

                        Doc.Add(DatConten);
                        break;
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : EQUIFAX VALOR DEUDA TOTAL");
                return;
            }
            #endregion

            #region CUOTA ESTIMADA MENSUAL
            try
            {
                Font FuenteTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);
                Font LetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font LetraTotal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                //---
                //----
                PdfPTable DatConten = new PdfPTable(7);
                DatConten.WidthPercentage = 100;
                DatConten.TotalWidth = page.Width - 90;
                DatConten.HorizontalAlignment = 0;
                float[] widthstDatConten = new float[] { .2f, .2f, .2f, .2f, .2f, .2f, .2f };
                DatConten.SetWidths(widthstDatConten);
                DatConten.SpacingBefore = 10f;
                //------

                //------
                PdfPCell celdS0 = new PdfPCell(new Phrase("Cuota Estimada Mensual", FuenteTitulo));
                celdS0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS0.HorizontalAlignment = Element.ALIGN_CENTER;
                celdS0.Colspan = 7;
                celdS0.BackgroundColor = new BaseColor(46, 107, 175);
                DatConten.AddCell(celdS0);
                //------

                //------
                PdfPCell celdS1 = new PdfPCell(new Phrase("Pago", LetraTitulo));
                celdS1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS1.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS1);

                PdfPCell celdS2 = new PdfPCell(new Phrase("# Cred.Comercial", LetraTitulo));
                celdS2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS2.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS2);

                PdfPCell celdS3 = new PdfPCell(new Phrase("Tot.Ven.", LetraTitulo));
                celdS3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS3.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS3);

                PdfPCell celdS4 = new PdfPCell(new Phrase("Tot.Demanda", LetraTitulo));
                celdS4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS4.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS4);

                PdfPCell celdS5 = new PdfPCell(new Phrase("Tot.Cartera", LetraTitulo));
                celdS5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS5.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS5);

                PdfPCell celdTV6 = new PdfPCell(new Phrase("# Cred.IECE", LetraTitulo));
                celdTV6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdTV6.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdTV6);

                PdfPCell celdS6 = new PdfPCell(new Phrase("# Ope.Exclui.", LetraTitulo));
                celdS6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS6.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS6);
                //---

                //---
                PdfPTable DatCentEnti = new PdfPTable(7);
                DatCentEnti.WidthPercentage = 100;
                DatCentEnti.TotalWidth = page.Width - 90;
                DatCentEnti.HorizontalAlignment = 0;
                float[] widthstDatCentEnti = new float[] { .2f, .2f, .2f, .2f, .2f, .2f, .2f };
                DatCentEnti.SetWidths(widthstDatCentEnti);
                //DatCentEnti.SpacingBefore = 10f;
                //---
                if (dsInfoEquifax.Tables[6].Rows.Count != 0)
                {
                    for (int i = 0; i < dsInfoEquifax.Tables[6].Rows.Count; i++)
                    {
                        PdfPCell celdS12 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[6].Rows[i]["pago"].ToString(), LetraDetalle));
                        celdS12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS12.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS12.Border = 0;
                        DatConten.AddCell(celdS12);

                        PdfPCell celdS13 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[6].Rows[i]["numerocreditoscomercial"].ToString(), LetraDetalle));
                        celdS13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS13.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS13.Border = 0;
                        DatConten.AddCell(celdS13);

                        PdfPCell celdS14 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[6].Rows[i]["totalvencido"].ToString(), LetraDetalle));
                        celdS14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS14.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS14.Border = 0;
                        DatConten.AddCell(celdS14);

                        PdfPCell celdS15 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[6].Rows[i]["totaldemanda"].ToString(), LetraDetalle));
                        celdS15.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS15.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS15.Border = 0;
                        DatConten.AddCell(celdS15);

                        PdfPCell celdS16 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[6].Rows[i]["totalcartera"].ToString(), LetraDetalle));
                        celdS16.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS16.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS16.Border = 0;
                        DatConten.AddCell(celdS16);

                        PdfPCell celdS17 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[6].Rows[i]["numerocreditosiece"].ToString(), LetraDetalle));
                        celdS17.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS17.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS17.Border = 0;
                        DatConten.AddCell(celdS17);

                        PdfPCell celdS18 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[6].Rows[i]["numerooperacionesexcluidas"].ToString(), LetraDetalle));
                        celdS18.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS18.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS18.Border = 0;
                        DatConten.AddCell(celdS18);
                    }

                    Doc.Add(DatConten);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : EQUIFAX VALOR DEUDA TOTAL");
                return;
            }
            #endregion

            #region INDICADOR PERFIL DE RIESGO DIRECTO
            try
            {
                Font FuenteTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);
                Font LetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font LetraTotal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                //---
                //----
                PdfPTable DatConten = new PdfPTable(3);
                DatConten.WidthPercentage = 100;
                DatConten.TotalWidth = page.Width - 90;
                DatConten.HorizontalAlignment = 0;
                float[] widthstDatConten = new float[] { .3f, .2f, .2f };
                DatConten.SetWidths(widthstDatConten);
                DatConten.SpacingBefore = 10f;
                //------

                //------
                PdfPCell celdS0 = new PdfPCell(new Phrase("Indicador perfil de riesgo directo", FuenteTitulo));
                celdS0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS0.HorizontalAlignment = Element.ALIGN_CENTER;
                celdS0.Colspan = 3;
                celdS0.BackgroundColor = new BaseColor(46, 107, 175);
                DatConten.AddCell(celdS0);
                //------

                //------
                PdfPCell celdS1 = new PdfPCell(new Phrase("Indicador", LetraTitulo));
                celdS1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS1.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS1);

                PdfPCell celdS2 = new PdfPCell(new Phrase("Valor", LetraTitulo));
                celdS2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS2.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS2);

                PdfPCell celdS3 = new PdfPCell(new Phrase("Fecha", LetraTitulo));
                celdS3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS3.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS3);
                //---

                //---
                PdfPTable DatCentEnti = new PdfPTable(3);
                DatCentEnti.WidthPercentage = 100;
                DatCentEnti.TotalWidth = page.Width - 90;
                DatCentEnti.HorizontalAlignment = 0;
                float[] widthstDatCentEnti = new float[] { .3f, .2f, .2f };
                DatCentEnti.SetWidths(widthstDatCentEnti);
                //DatCentEnti.SpacingBefore = 10f;
                //---
                if (dsInfoEquifax.Tables[7].Rows.Count != 0)
                {
                    for (int i = 0; i < dsInfoEquifax.Tables[7].Rows.Count; i++)
                    {
                        PdfPCell celdS12 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[7].Rows[i]["indicador"].ToString(), LetraDetalle));
                        celdS12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS12.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS12.Border = 0;
                        DatConten.AddCell(celdS12);

                        PdfPCell celdS13 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[7].Rows[i]["valor"].ToString(), LetraDetalle));
                        celdS13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS13.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS13.Border = 0;
                        DatConten.AddCell(celdS13);

                        PdfPCell celdS14 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[7].Rows[i]["fecha"].ToString().Length == 0 ? "" : Convert.ToDateTime(dsInfoEquifax.Tables[7].Rows[i]["fecha"].ToString()).ToString("dd/MM/yyyy"), LetraDetalle));
                        celdS14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS14.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS14.Border = 0;
                        DatConten.AddCell(celdS14);
                    }

                    Doc.Add(DatConten);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : INDICADOR PERFIL RIESGO DIRECTO");
                return;
            }
            #endregion

            #region INDICADOR PERFIL DE RIESGO DIRECTO 6 MESES
            try
            {
                Font FuenteTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);
                Font LetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font LetraTotal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                //---
                //----
                PdfPTable DatConten = new PdfPTable(3);
                DatConten.WidthPercentage = 100;
                DatConten.TotalWidth = page.Width - 90;
                DatConten.HorizontalAlignment = 0;
                float[] widthstDatConten = new float[] { .3f, .2f, .2f };
                DatConten.SetWidths(widthstDatConten);
                DatConten.SpacingBefore = 10f;
                //------

                //------
                PdfPCell celdS0 = new PdfPCell(new Phrase("Identificador perfil de riesgo directo 6 meses", FuenteTitulo));
                celdS0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS0.HorizontalAlignment = Element.ALIGN_CENTER;
                celdS0.Colspan = 3;
                celdS0.BackgroundColor = new BaseColor(46, 107, 175);
                DatConten.AddCell(celdS0);
                //------

                //------
                PdfPCell celdS1 = new PdfPCell(new Phrase("Indicador", LetraTitulo));
                celdS1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS1.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS1);

                PdfPCell celdS2 = new PdfPCell(new Phrase("Valor", LetraTitulo));
                celdS2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS2.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS2);

                PdfPCell celdS3 = new PdfPCell(new Phrase("Fecha", LetraTitulo));
                celdS3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS3.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS3);
                //---

                //---
                PdfPTable DatCentEnti = new PdfPTable(3);
                DatCentEnti.WidthPercentage = 100;
                DatCentEnti.TotalWidth = page.Width - 90;
                DatCentEnti.HorizontalAlignment = 0;
                float[] widthstDatCentEnti = new float[] { .3f, .2f, .2f };
                DatCentEnti.SetWidths(widthstDatCentEnti);
                //DatCentEnti.SpacingBefore = 10f;
                //---
                if (dsInfoEquifax.Tables[8].Rows.Count != 0)
                {
                    for (int i = 0; i < dsInfoEquifax.Tables[8].Rows.Count; i++)
                    {
                        PdfPCell celdS12 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[8].Rows[i]["indicador"].ToString(), LetraDetalle));
                        celdS12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS12.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS12.Border = 0;
                        DatConten.AddCell(celdS12);

                        PdfPCell celdS13 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[8].Rows[i]["valor"].ToString(), LetraDetalle));
                        celdS13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS13.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS13.Border = 0;
                        DatConten.AddCell(celdS13);

                        PdfPCell celdS14 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[8].Rows[i]["fecha"].ToString().Length == 0 ? "" : Convert.ToDateTime(dsInfoEquifax.Tables[8].Rows[i]["fecha"].ToString()).ToString("dd/MM/yyyy"), LetraDetalle));
                        celdS14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS14.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS14.Border = 0;
                        DatConten.AddCell(celdS14);
                    }

                    Doc.Add(DatConten);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : INDICADOR PERFIL RIESGO DIRECTO 6 MESES");
                return;
            }
            #endregion

            #region INDICADOR PERFIL CREDITICIO DEUDA DIRECTA
            try
            {
                Font FuenteTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);
                Font LetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font LetraTotal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                //---
                //----
                PdfPTable DatConten = new PdfPTable(2);
                DatConten.WidthPercentage = 100;
                DatConten.TotalWidth = page.Width - 90;
                DatConten.HorizontalAlignment = 0;
                float[] widthstDatConten = new float[] { .3f, .1f };
                DatConten.SetWidths(widthstDatConten);
                DatConten.SpacingBefore = 10f;
                //------

                //------
                PdfPCell celdS0 = new PdfPCell(new Phrase("Indicadores de perfil crediticio deuda directa", FuenteTitulo));
                celdS0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS0.HorizontalAlignment = Element.ALIGN_CENTER;
                celdS0.Colspan = 2;
                celdS0.BackgroundColor = new BaseColor(46, 107, 175);
                DatConten.AddCell(celdS0);
                //------

                //------
                PdfPCell celdS1 = new PdfPCell(new Phrase("Indicador", LetraTitulo));
                celdS1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS1.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS1);

                PdfPCell celdS2 = new PdfPCell(new Phrase("Valor", LetraTitulo));
                celdS2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS2.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS2);
                //---

                //---
                PdfPTable DatCentEnti = new PdfPTable(2);
                DatCentEnti.WidthPercentage = 100;
                DatCentEnti.TotalWidth = page.Width - 90;
                DatCentEnti.HorizontalAlignment = 0;
                float[] widthstDatCentEnti = new float[] { .3f, .1f };
                DatCentEnti.SetWidths(widthstDatCentEnti);
                //DatCentEnti.SpacingBefore = 10f;
                //---
                if (dsInfoEquifax.Tables[9].Rows.Count != 0)
                {
                    for (int i = 0; i < dsInfoEquifax.Tables[9].Rows.Count; i++)
                    {
                        PdfPCell celdS12 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[9].Rows[i]["indicador"].ToString(), LetraDetalle));
                        celdS12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS12.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS12.Border = 0;
                        DatConten.AddCell(celdS12);

                        PdfPCell celdS13 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[9].Rows[i]["valor"].ToString(), LetraDetalle));
                        celdS13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS13.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS13.Border = 0;
                        DatConten.AddCell(celdS13);
                    }

                    Doc.Add(DatConten);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : INDICADOR PERFIL RIESGO DIRECTO 6 MESES");
                return;
            }
            #endregion

            #region PORCENTAJE DEUDA ACREEDOR
            try
            {
                Font FuenteTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);
                Font LetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font LetraTotal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                //---
                //----
                PdfPTable DatConten = new PdfPTable(2);
                DatConten.WidthPercentage = 100;
                DatConten.TotalWidth = page.Width - 90;
                DatConten.HorizontalAlignment = 0;
                float[] widthstDatConten = new float[] { .2f, .3f };
                DatConten.SetWidths(widthstDatConten);
                DatConten.SpacingBefore = 10f;
                //------

                //------
                PdfPCell celdS0 = new PdfPCell(new Phrase("Porcentaje Deuda Acreedor", FuenteTitulo));
                celdS0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS0.HorizontalAlignment = Element.ALIGN_CENTER;
                celdS0.Colspan = 2;
                celdS0.BackgroundColor = new BaseColor(46, 107, 175);
                DatConten.AddCell(celdS0);
                //------

                //------
                PdfPCell celdS1 = new PdfPCell(new Phrase("Principal Acreedor", LetraTitulo));
                celdS1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS1.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS1);

                PdfPCell celdS2 = new PdfPCell(new Phrase("Porcentaje de la deuda de este acreedor con respecto a la deuda total", LetraTitulo));
                celdS2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS2.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS2);
                //---

                //---
                PdfPTable DatCentEnti = new PdfPTable(2);
                DatCentEnti.WidthPercentage = 100;
                DatCentEnti.TotalWidth = page.Width - 90;
                DatCentEnti.HorizontalAlignment = 0;
                float[] widthstDatCentEnti = new float[] { .2f, .3f };
                DatCentEnti.SetWidths(widthstDatCentEnti);
                //DatCentEnti.SpacingBefore = 10f;
                //---
                if (dsInfoEquifax.Tables[10].Rows.Count != 0)
                {
                    for (int i = 0; i < dsInfoEquifax.Tables[10].Rows.Count; i++)
                    {
                        PdfPCell celdS12 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[10].Rows[i]["principalacreedor"].ToString(), LetraDetalle));
                        celdS12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS12.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS12.Border = 0;
                        DatConten.AddCell(celdS12);

                        PdfPCell celdS13 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[10].Rows[i]["porcentaje"].ToString(), LetraDetalle));
                        celdS13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS13.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS13.Border = 0;
                        DatConten.AddCell(celdS13);
                    }

                    Doc.Add(DatConten);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : PRINCIPAL ACREEDOR");
                return;
            }
            #endregion

            #region VENCIDO MAS RECIENTE
            try
            {
                Font FuenteTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);
                Font LetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font LetraTotal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                //---
                //----
                PdfPTable DatConten = new PdfPTable(3);
                DatConten.WidthPercentage = 100;
                DatConten.TotalWidth = page.Width - 90;
                DatConten.HorizontalAlignment = 0;
                float[] widthstDatConten = new float[] { .1f, .3f, .1f };
                DatConten.SetWidths(widthstDatConten);
                DatConten.SpacingBefore = 10f;
                //------

                //------
                PdfPCell celdS0 = new PdfPCell(new Phrase("Vencido más Reciente", FuenteTitulo));
                celdS0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS0.HorizontalAlignment = Element.ALIGN_CENTER;
                celdS0.Colspan = 3;
                celdS0.BackgroundColor = new BaseColor(46, 107, 175);
                DatConten.AddCell(celdS0);
                //------

                //------
                PdfPCell celdS1 = new PdfPCell(new Phrase("Fecha", LetraTitulo));
                celdS1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS1.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS1);

                PdfPCell celdS2 = new PdfPCell(new Phrase("Institución", LetraTitulo));
                celdS2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS2.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS2);

                PdfPCell celdS3 = new PdfPCell(new Phrase("Valor", LetraTitulo));
                celdS3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS3.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS3);
                //---

                //---
                PdfPTable DatCentEnti = new PdfPTable(3);
                DatCentEnti.WidthPercentage = 100;
                DatCentEnti.TotalWidth = page.Width - 90;
                DatCentEnti.HorizontalAlignment = 0;
                float[] widthstDatCentEnti = new float[] { .1f, .3f, .1f };
                DatCentEnti.SetWidths(widthstDatCentEnti);
                //DatCentEnti.SpacingBefore = 10f;
                //---
                if (dsInfoEquifax.Tables[11].Rows.Count != 0)
                {
                    for (int i = 0; i < dsInfoEquifax.Tables[11].Rows.Count; i++)
                    {
                        PdfPCell celdS12 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[11].Rows[i]["fechacorte"].ToString().Length == 0 ? "" : Convert.ToDateTime(dsInfoEquifax.Tables[11].Rows[i]["fechacorte"].ToString()).ToString("dd/MM/yyyy"), LetraDetalle));
                        celdS12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS12.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS12.Border = 0;
                        DatConten.AddCell(celdS12);

                        PdfPCell celdS13 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[11].Rows[i]["institucion"].ToString(), LetraDetalle));
                        celdS13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS13.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS13.Border = 0;
                        DatConten.AddCell(celdS13);

                        PdfPCell celdS14 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[11].Rows[i]["valortotalvencido"].ToString(), LetraDetalle));
                        celdS14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS14.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS14.Border = 0;
                        DatConten.AddCell(celdS14);
                    }

                    Doc.Add(DatConten);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : VENCIDOS MAS RECIENTES");
                return;
            }
            #endregion

            #region OPERACIONES MAS RECIENTE
            try
            {
                Font FuenteTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);
                Font LetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font LetraTotal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                //---
                //----
                PdfPTable DatConten = new PdfPTable(4);
                DatConten.WidthPercentage = 100;
                DatConten.TotalWidth = page.Width - 90;
                DatConten.HorizontalAlignment = 0;
                float[] widthstDatConten = new float[] { .2f, .2f, .2f, .2f };
                DatConten.SetWidths(widthstDatConten);
                DatConten.SpacingBefore = 10f;
                //------

                //------
                PdfPCell celdS0 = new PdfPCell(new Phrase("Operaciones más Reciente", FuenteTitulo));
                celdS0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS0.HorizontalAlignment = Element.ALIGN_CENTER;
                celdS0.Colspan = 4;
                celdS0.BackgroundColor = new BaseColor(46, 107, 175);
                DatConten.AddCell(celdS0);
                //------

                //------
                PdfPCell celdS1 = new PdfPCell(new Phrase("Institución", LetraTitulo));
                celdS1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS1.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS1);

                PdfPCell celdS2 = new PdfPCell(new Phrase("Valor Operación", LetraTitulo));
                celdS2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS2.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS2);

                PdfPCell celdS3 = new PdfPCell(new Phrase("Fecha Concesión", LetraTitulo));
                celdS3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS3.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS3);

                PdfPCell celdS4 = new PdfPCell(new Phrase("Fecha Cancelación", LetraTitulo));
                celdS4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS4.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS4);
                //---

                //---
                PdfPTable DatCentEnti = new PdfPTable(4);
                DatCentEnti.WidthPercentage = 100;
                DatCentEnti.TotalWidth = page.Width - 90;
                DatCentEnti.HorizontalAlignment = 0;
                float[] widthstDatCentEnti = new float[] { .2f, .2f, .2f, .2f };
                DatCentEnti.SetWidths(widthstDatCentEnti);
                //DatCentEnti.SpacingBefore = 10f;
                //---
                if (dsInfoEquifax.Tables[12].Rows.Count != 0)
                {
                    for (int i = 0; i < dsInfoEquifax.Tables[12].Rows.Count; i++)
                    {
                        PdfPCell celdS12 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[12].Rows[i]["institucion"].ToString(), LetraDetalle));
                        celdS12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS12.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS12.Border = 0;
                        DatConten.AddCell(celdS12);

                        PdfPCell celdS13 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[12].Rows[i]["valoroperacion"].ToString(), LetraDetalle));
                        celdS13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS13.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS13.Border = 0;
                        DatConten.AddCell(celdS13);

                        PdfPCell celdS14 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[12].Rows[i]["fechaconcesion"].ToString().Length == 0 ? "" : Convert.ToDateTime(dsInfoEquifax.Tables[12].Rows[i]["fechaconcesion"].ToString()).ToString("dd/MM/yyyy"), LetraDetalle));
                        celdS14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS14.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS14.Border = 0;
                        DatConten.AddCell(celdS14);

                        PdfPCell celdS15 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[12].Rows[i]["fechacancelacion"].ToString().Length == 0 ? "" : Convert.ToDateTime(dsInfoEquifax.Tables[12].Rows[i]["fechacancelacion"].ToString()).ToString("dd/MM/yyyy"), LetraDetalle));
                        celdS15.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS15.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS15.Border = 0;
                        DatConten.AddCell(celdS15);
                    }

                    Doc.Add(DatConten);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : OPERACIONES MAS RECIENTES");
                return;
            }
            #endregion

            #region TENDENCIA DE LA DEUDA
            try
            {
                Font FuenteTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);
                Font LetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font LetraTotal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                //---
                //----
                PdfPTable DatConten = new PdfPTable(4);
                DatConten.WidthPercentage = 100;
                DatConten.TotalWidth = page.Width - 90;
                DatConten.HorizontalAlignment = 0;
                float[] widthstDatConten = new float[] { .3f, .2f, .2f, .2f };
                DatConten.SetWidths(widthstDatConten);
                DatConten.SpacingBefore = 10f;
                //------

                //------
                PdfPCell celdS0 = new PdfPCell(new Phrase("Tendencia de la deuda últimos 3 meses", FuenteTitulo));
                celdS0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS0.HorizontalAlignment = Element.ALIGN_CENTER;
                celdS0.Colspan = 4;
                celdS0.BackgroundColor = new BaseColor(46, 107, 175);
                DatConten.AddCell(celdS0);
                //------

                //------
                PdfPCell celdS1 = new PdfPCell(new Phrase("Deuda Hace Tres Meses", LetraTitulo));
                celdS1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS1.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS1);

                PdfPCell celdS2 = new PdfPCell(new Phrase("Deuda Actual", LetraTitulo));
                celdS2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS2.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS2);

                string sIncreDismi = "";

                if (dsInfoEquifax.Tables[13].Rows.Count != 0)
                {
                    if (dsInfoEquifax.Tables[13].Rows[0]["tipo"].ToString() == "I")
                        sIncreDismi = "Incremento";
                    else
                        sIncreDismi = "Disminución";
                }

                PdfPCell celdS3 = new PdfPCell(new Phrase(sIncreDismi, LetraTitulo));
                celdS3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS3.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS3);

                PdfPCell celdS4 = new PdfPCell(new Phrase("Porcentaje", LetraTitulo));
                celdS4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS4.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS4);
                //---

                //---
                PdfPTable DatCentEnti = new PdfPTable(4);
                DatCentEnti.WidthPercentage = 100;
                DatCentEnti.TotalWidth = page.Width - 90;
                DatCentEnti.HorizontalAlignment = 0;
                float[] widthstDatCentEnti = new float[] { .3f, .2f, .2f, .2f };
                DatCentEnti.SetWidths(widthstDatCentEnti);
                //DatCentEnti.SpacingBefore = 10f;
                //---
                if (dsInfoEquifax.Tables[13].Rows.Count != 0)
                {
                    for (int i = 0; i < dsInfoEquifax.Tables[13].Rows.Count; i++)
                    {
                        PdfPCell celdS12 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[13].Rows[i]["deuda_3"].ToString(), LetraDetalle));
                        celdS12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS12.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS12.Border = 0;
                        DatConten.AddCell(celdS12);

                        PdfPCell celdS13 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[13].Rows[i]["deuda_1"].ToString(), LetraDetalle));
                        celdS13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS13.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS13.Border = 0;
                        DatConten.AddCell(celdS13);

                        PdfPCell celdS14 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[13].Rows[i]["dismi_incre"].ToString(), LetraDetalle));
                        celdS14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS14.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS14.Border = 0;
                        DatConten.AddCell(celdS14);

                        PdfPCell celdS15 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[13].Rows[i]["porcentaje"].ToString(), LetraDetalle));
                        celdS15.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS15.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS15.Border = 0;
                        DatConten.AddCell(celdS15);
                    }

                    Doc.Add(DatConten);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : OPERACIONES MAS RECIENTES");
                return;
            }
            #endregion

            #region DEUDA HISTORICA
            try
            {
                Font FuenteTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);
                Font LetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font LetraTotal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                //---
                //----
                PdfPTable DatConten = new PdfPTable(15);
                DatConten.WidthPercentage = 100;
                DatConten.TotalWidth = page.Width - 90;
                DatConten.HorizontalAlignment = 0;
                float[] widthstDatConten = new float[] { .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                DatConten.SetWidths(widthstDatConten);
                DatConten.SpacingBefore = 10f;
                //------

                //------
                PdfPCell celdS0 = new PdfPCell(new Phrase("Deuda Histórica", FuenteTitulo));
                celdS0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS0.HorizontalAlignment = Element.ALIGN_CENTER;
                celdS0.Colspan = 15;
                celdS0.BackgroundColor = new BaseColor(46, 107, 175);
                DatConten.AddCell(celdS0);
                //------

                //------
                PdfPCell celdS1 = new PdfPCell(new Phrase("Mes", LetraTitulo));
                celdS1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS1.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS1);

                PdfPCell celdS2 = new PdfPCell(new Phrase("Por Vencer", LetraTitulo));
                celdS2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS2.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS2);

                PdfPCell celdS3 = new PdfPCell(new Phrase("No Deven.", LetraTitulo));
                celdS3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS3.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS3);

                PdfPCell celdS4 = new PdfPCell(new Phrase("1 mes", LetraTitulo));
                celdS4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS4.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS4);

                PdfPCell celdS5 = new PdfPCell(new Phrase("2 meses", LetraTitulo));
                celdS5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS5.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS5);

                PdfPCell celdS6 = new PdfPCell(new Phrase("3 meses", LetraTitulo));
                celdS6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS6.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS6);

                PdfPCell celdS7 = new PdfPCell(new Phrase("6 meses", LetraTitulo));
                celdS7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS7.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS7);

                PdfPCell celdS8 = new PdfPCell(new Phrase("9 meses", LetraTitulo));
                celdS8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS8.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS8);

                PdfPCell celdS9 = new PdfPCell(new Phrase("12 meses", LetraTitulo));
                celdS9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS9.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS9);

                PdfPCell celdS10 = new PdfPCell(new Phrase("24 meses", LetraTitulo));
                celdS10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS10.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS10);

                PdfPCell celdS11 = new PdfPCell(new Phrase("36 meses", LetraTitulo));
                celdS11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS11.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS11);

                PdfPCell celdS12 = new PdfPCell(new Phrase("Mas 36 meses", LetraTitulo));
                celdS12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS12.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS12);

                PdfPCell celdS13 = new PdfPCell(new Phrase("Dem.Jud.", LetraTitulo));
                celdS13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS13.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS13);

                PdfPCell celdS14 = new PdfPCell(new Phrase("Cart.Cast.", LetraTitulo));
                celdS14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS14.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS14);

                PdfPCell celdS15 = new PdfPCell(new Phrase("Saldo Deuda", LetraTitulo));
                celdS15.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS15.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS15);
                //---

                //---
                PdfPTable DatCentEnti = new PdfPTable(15);
                DatCentEnti.WidthPercentage = 100;
                DatCentEnti.TotalWidth = page.Width - 90;
                DatCentEnti.HorizontalAlignment = 0;
                float[] widthstDatCentEnti = new float[] { .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                DatCentEnti.SetWidths(widthstDatCentEnti);
                //DatCentEnti.SpacingBefore = 10f;
                //---
                if (dsInfoEquifax.Tables[14].Rows.Count != 0)
                {
                    for (int i = 0; i < dsInfoEquifax.Tables[14].Rows.Count; i++)
                    {
                        PdfPCell celdS16 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[14].Rows[i]["fechacorte"].ToString().Length == 0 ? "" : Convert.ToDateTime(dsInfoEquifax.Tables[14].Rows[i]["fechacorte"].ToString()).ToString("MMMyyyy"), LetraDetalle));
                        celdS16.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS16.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS16.Border = 1;
                        DatConten.AddCell(celdS16);

                        PdfPCell celdS17 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[14].Rows[i]["porvencer"].ToString(), LetraDetalle));
                        celdS17.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS17.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS17.Border = 1;
                        DatConten.AddCell(celdS17);

                        PdfPCell celdS18 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[14].Rows[i]["nodevengaint"].ToString(), LetraDetalle));
                        celdS18.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS18.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS18.Border = 1;
                        DatConten.AddCell(celdS18);

                        PdfPCell celdS19 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[14].Rows[i]["vencido0a1"].ToString(), LetraDetalle));
                        celdS19.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS19.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS19.Border = 1;
                        DatConten.AddCell(celdS19);

                        PdfPCell celdS20 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[14].Rows[i]["vencido1a2"].ToString(), LetraDetalle));
                        celdS20.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS20.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS20.Border = 1;
                        DatConten.AddCell(celdS20);

                        PdfPCell celdS21 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[14].Rows[i]["vencido2a3"].ToString(), LetraDetalle));
                        celdS21.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS21.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS21.Border = 1;
                        DatConten.AddCell(celdS21);

                        PdfPCell celdS22 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[14].Rows[i]["vencido3a6"].ToString(), LetraDetalle));
                        celdS22.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS22.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS22.Border = 1;
                        DatConten.AddCell(celdS22);

                        PdfPCell celdS23 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[14].Rows[i]["vencido6a9"].ToString(), LetraDetalle));
                        celdS23.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS23.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS23.Border = 1;
                        DatConten.AddCell(celdS23);

                        PdfPCell celdS24 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[14].Rows[i]["vencido9a12"].ToString(), LetraDetalle));
                        celdS24.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS24.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS24.Border = 1;
                        DatConten.AddCell(celdS24);

                        PdfPCell celdS25 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[14].Rows[i]["vencido12a24"].ToString(), LetraDetalle));
                        celdS25.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS25.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS25.Border = 1;
                        DatConten.AddCell(celdS25);

                        PdfPCell celdS26 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[14].Rows[i]["vencido24"].ToString(), LetraDetalle));
                        celdS26.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS26.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS26.Border = 1;
                        DatConten.AddCell(celdS26);

                        PdfPCell celdS27 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[14].Rows[i]["vencido36"].ToString(), LetraDetalle));
                        celdS27.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS27.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS27.Border = 1;
                        DatConten.AddCell(celdS27);

                        PdfPCell celdS28 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[14].Rows[i]["demandajudicial"].ToString(), LetraDetalle));
                        celdS28.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS28.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS28.Border = 1;
                        DatConten.AddCell(celdS28);

                        PdfPCell celdS29 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[14].Rows[i]["carteracastigada"].ToString(), LetraDetalle));
                        celdS29.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS29.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS29.Border = 1;
                        DatConten.AddCell(celdS29);

                        PdfPCell celdS30 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[14].Rows[i]["saldodeuda"].ToString(), LetraDetalle));
                        celdS30.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS30.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS30.Border = 1;
                        DatConten.AddCell(celdS30);
                    }

                    Doc.Add(DatConten);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : DEUDA HISTORICA");
                return;
            }
            #endregion

            #region DEUDA VENCIDA
            try
            {
                Font FuenteTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);
                Font LetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font LetraTotal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                //---
                //----
                PdfPTable DatConten = new PdfPTable(13);
                DatConten.WidthPercentage = 100;
                DatConten.TotalWidth = page.Width - 90;
                DatConten.HorizontalAlignment = 0;
                float[] widthstDatConten = new float[] { .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                DatConten.SetWidths(widthstDatConten);
                DatConten.SpacingBefore = 10f;
                //------

                //------
                PdfPCell celdS0 = new PdfPCell(new Phrase("Deuda Vencida", FuenteTitulo));
                celdS0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS0.HorizontalAlignment = Element.ALIGN_CENTER;
                celdS0.Colspan = 13;
                celdS0.BackgroundColor = new BaseColor(46, 107, 175);
                DatConten.AddCell(celdS0);
                //------

                //------
                PdfPCell celdS1 = new PdfPCell(new Phrase("Titulo", LetraTitulo));
                celdS1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS1.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS1);

                PdfPCell celdS4 = new PdfPCell(new Phrase("0 a 1 mes", LetraTitulo));
                celdS4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS4.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS4);

                PdfPCell celdS5 = new PdfPCell(new Phrase("1 a 2 meses", LetraTitulo));
                celdS5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS5.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS5);

                PdfPCell celdS6 = new PdfPCell(new Phrase("2 a 3 meses", LetraTitulo));
                celdS6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS6.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS6);

                PdfPCell celdS7 = new PdfPCell(new Phrase("3 a 6 meses", LetraTitulo));
                celdS7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS7.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS7);

                PdfPCell celdS8 = new PdfPCell(new Phrase("6 a 9 meses", LetraTitulo));
                celdS8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS8.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS8);

                PdfPCell celdS9 = new PdfPCell(new Phrase("9 a 12 meses", LetraTitulo));
                celdS9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS9.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS9);

                PdfPCell celdS10 = new PdfPCell(new Phrase("12 a 24 meses", LetraTitulo));
                celdS10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS10.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS10);

                PdfPCell celdS11 = new PdfPCell(new Phrase("24 meses", LetraTitulo));
                celdS11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS11.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS11);

                PdfPCell celdS12 = new PdfPCell(new Phrase("36 meses", LetraTitulo));
                celdS12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS12.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS12);

                PdfPCell celdS13 = new PdfPCell(new Phrase("Dem.Jud.", LetraTitulo));
                celdS13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS13.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS13);

                PdfPCell celdS14 = new PdfPCell(new Phrase("Cart.Cast.", LetraTitulo));
                celdS14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS14.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS14);

                PdfPCell celdS15 = new PdfPCell(new Phrase("Total", LetraTitulo));
                celdS15.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS15.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS15);
                //---

                if (dsInfoEquifax.Tables[15].Rows.Count != 0)
                {
                    for (int i = 0; i < dsInfoEquifax.Tables[15].Rows.Count; i++)
                    {

                        PdfPCell celdS17 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[15].Rows[i]["titulo"].ToString(), LetraDetalle));
                        celdS17.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS17.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS17.Border = 1;
                        DatConten.AddCell(celdS17);

                        PdfPCell celdS19 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[15].Rows[i]["vencido0a1"].ToString(), LetraDetalle));
                        celdS19.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS19.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS19.Border = 1;
                        DatConten.AddCell(celdS19);

                        PdfPCell celdS20 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[15].Rows[i]["vencido1a2"].ToString(), LetraDetalle));
                        celdS20.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS20.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS20.Border = 1;
                        DatConten.AddCell(celdS20);

                        PdfPCell celdS21 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[15].Rows[i]["vencido2a3"].ToString(), LetraDetalle));
                        celdS21.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS21.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS21.Border = 1;
                        DatConten.AddCell(celdS21);

                        PdfPCell celdS22 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[15].Rows[i]["vencido3a6"].ToString(), LetraDetalle));
                        celdS22.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS22.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS22.Border = 1;
                        DatConten.AddCell(celdS22);

                        PdfPCell celdS23 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[15].Rows[i]["vencido6a9"].ToString(), LetraDetalle));
                        celdS23.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS23.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS23.Border = 1;
                        DatConten.AddCell(celdS23);

                        PdfPCell celdS24 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[15].Rows[i]["vencido9a12"].ToString(), LetraDetalle));
                        celdS24.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS24.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS24.Border = 1;
                        DatConten.AddCell(celdS24);

                        PdfPCell celdS25 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[15].Rows[i]["vencido12a24"].ToString(), LetraDetalle));
                        celdS25.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS25.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS25.Border = 1;
                        DatConten.AddCell(celdS25);

                        PdfPCell celdS26 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[15].Rows[i]["vencido24"].ToString(), LetraDetalle));
                        celdS26.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS26.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS26.Border = 1;
                        DatConten.AddCell(celdS26);

                        PdfPCell celdS27 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[15].Rows[i]["vencido36"].ToString(), LetraDetalle));
                        celdS27.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS27.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS27.Border = 1;
                        DatConten.AddCell(celdS27);

                        PdfPCell celdS28 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[15].Rows[i]["demandajudicial"].ToString(), LetraDetalle));
                        celdS28.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS28.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS28.Border = 1;
                        DatConten.AddCell(celdS28);

                        PdfPCell celdS29 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[15].Rows[i]["carteracastigada"].ToString(), LetraDetalle));
                        celdS29.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS29.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS29.Border = 1;
                        DatConten.AddCell(celdS29);

                        PdfPCell celdS30 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[15].Rows[i]["TOTAL"].ToString(), LetraDetalle));
                        celdS30.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS30.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS30.Border = 1;
                        DatConten.AddCell(celdS30);
                    }

                    Doc.Add(DatConten);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : DEUDA VENCIDA");
                return;
            }
            #endregion

            #region OPERACIONES VIGENTES
            try
            {
                Font FuenteTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);
                Font LetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font LetraTotal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                //---
                //----
                PdfPTable DatConten = new PdfPTable(7);
                DatConten.WidthPercentage = 100;
                DatConten.TotalWidth = page.Width - 90;
                DatConten.HorizontalAlignment = 0;
                float[] widthstDatConten = new float[] { .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                DatConten.SetWidths(widthstDatConten);
                DatConten.SpacingBefore = 10f;
                //------

                //------
                PdfPCell celdS0 = new PdfPCell(new Phrase("Operaciones Vigentes", FuenteTitulo));
                celdS0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS0.HorizontalAlignment = Element.ALIGN_CENTER;
                celdS0.Colspan = 7;
                celdS0.BackgroundColor = new BaseColor(46, 107, 175);
                DatConten.AddCell(celdS0);
                //------

                //------
                PdfPCell celdS1 = new PdfPCell(new Phrase("Tip.Deu.", LetraTitulo));
                celdS1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS1.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS1);

                PdfPCell celdS4 = new PdfPCell(new Phrase("Nom.Titular", LetraTitulo));
                celdS4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS4.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS4);

                PdfPCell celdS5 = new PdfPCell(new Phrase("ID Tit.", LetraTitulo));
                celdS5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS5.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS5);

                PdfPCell celdS6 = new PdfPCell(new Phrase("# Operación", LetraTitulo));
                celdS6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS6.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS6);

                PdfPCell celdS7 = new PdfPCell(new Phrase("Institución", LetraTitulo));
                celdS7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS7.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS7);

                PdfPCell celdS8 = new PdfPCell(new Phrase("Deuda Total", LetraTitulo));
                celdS8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS8.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS8);

                //---

                if (dsInfoEquifax.Tables[16].Rows.Count != 0)
                {
                    for (int i = 0; i < dsInfoEquifax.Tables[16].Rows.Count; i++)
                    {

                        PdfPCell celdS17 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[16].Rows[i]["tipodeudor"].ToString(), LetraDetalle));
                        celdS17.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS17.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS17.Border = 1;
                        DatConten.AddCell(celdS17);

                        PdfPCell celdS19 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[16].Rows[i]["nombretitular"].ToString(), LetraDetalle));
                        celdS19.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS19.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS19.Border = 1;
                        DatConten.AddCell(celdS19);

                        PdfPCell celdS20 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[16].Rows[i]["identificaciontitular"].ToString(), LetraDetalle));
                        celdS20.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS20.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS20.Border = 1;
                        DatConten.AddCell(celdS20);

                        PdfPCell celdS21 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[16].Rows[i]["numerooperacion"].ToString(), LetraDetalle));
                        celdS21.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS21.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS21.Border = 1;
                        DatConten.AddCell(celdS21);

                        PdfPCell celdS22 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[16].Rows[i]["institucion"].ToString(), LetraDetalle));
                        celdS22.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS22.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS22.Border = 1;
                        DatConten.AddCell(celdS22);

                        PdfPCell celdS23 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[16].Rows[i]["deudatotal"].ToString(), LetraDetalle));
                        celdS23.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS23.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS23.Border = 1;
                        DatConten.AddCell(celdS23);
                    }

                    Doc.Add(DatConten);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : OPERACIONES VIGENTES");
                return;
            }
            #endregion

            #region NO VIGENTES HISTORICAS
            try
            {
                Font FuenteTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);
                Font LetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font LetraTotal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                //---
                //----
                PdfPTable DatConten = new PdfPTable(10);
                DatConten.WidthPercentage = 100;
                DatConten.TotalWidth = page.Width - 90;
                DatConten.HorizontalAlignment = 0;
                float[] widthstDatConten = new float[] { .1f, .1f, .1f, .1f, .2f, .2f, .1f, .1f, .1f, .1f };
                DatConten.SetWidths(widthstDatConten);
                DatConten.SpacingBefore = 10f;
                //------

                //------
                PdfPCell celdS0 = new PdfPCell(new Phrase("Garantias personales codeudores operaciones no vigentes", FuenteTitulo));
                celdS0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS0.HorizontalAlignment = Element.ALIGN_CENTER;
                celdS0.Colspan = 10;
                celdS0.BackgroundColor = new BaseColor(46, 107, 175);
                DatConten.AddCell(celdS0);
                //------

                //------
                PdfPCell celdS1 = new PdfPCell(new Phrase("Tip.Deu.", LetraTitulo));
                celdS1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS1.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS1);

                PdfPCell celdS4 = new PdfPCell(new Phrase("Fec.Conse.", LetraTitulo));
                celdS4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS4.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS4);

                PdfPCell celdS5 = new PdfPCell(new Phrase("Fec.Elimi.", LetraTitulo));
                celdS5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS5.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS5);

                PdfPCell celdS6 = new PdfPCell(new Phrase("# Docu.", LetraTitulo));
                celdS6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS6.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS6);

                PdfPCell celdS7 = new PdfPCell(new Phrase("Nom.Sujeto", LetraTitulo));
                celdS7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS7.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS7);

                PdfPCell celdS8 = new PdfPCell(new Phrase("Institución", LetraTitulo));
                celdS8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS8.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS8);

                PdfPCell celdS9 = new PdfPCell(new Phrase("# Ope.", LetraTitulo));
                celdS9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS9.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS9);

                PdfPCell celdS10 = new PdfPCell(new Phrase("Val.Ope.", LetraTitulo));
                celdS10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS10.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS10);

                PdfPCell celdS11 = new PdfPCell(new Phrase("Fec.Cance.", LetraTitulo));
                celdS11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS11.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS11);

                PdfPCell celdS12 = new PdfPCell(new Phrase("Fec.Corte", LetraTitulo));
                celdS12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS12.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS12);

                //---

                if (dsInfoEquifax.Tables[17].Rows.Count != 0)
                {
                    for (int i = 0; i < dsInfoEquifax.Tables[17].Rows.Count; i++)
                    {

                        PdfPCell celdS17 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[17].Rows[i]["tipodeudor"].ToString(), LetraDetalle));
                        celdS17.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS17.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS17.Border = 1;
                        DatConten.AddCell(celdS17);

                        PdfPCell celdS19 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[17].Rows[i]["fechaconcesion"].ToString().Trim().Length == 0 ? "" : Convert.ToDateTime(dsInfoEquifax.Tables[17].Rows[i]["fechaconcesion"].ToString()).ToString("dd/MM/yyyy"), LetraDetalle));
                        celdS19.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS19.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS19.Border = 1;
                        DatConten.AddCell(celdS19);

                        PdfPCell celdS20 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[17].Rows[i]["fechaeliminacin"].ToString().Trim().Length == 0 ? "" : Convert.ToDateTime(dsInfoEquifax.Tables[17].Rows[i]["fechaeliminacin"].ToString()).ToString("dd/MM/yyyy"), LetraDetalle));
                        celdS20.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS20.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS20.Border = 1;
                        DatConten.AddCell(celdS20);

                        PdfPCell celdS21 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[17].Rows[i]["numerodocumento"].ToString(), LetraDetalle));
                        celdS21.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS21.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS21.Border = 1;
                        DatConten.AddCell(celdS21);

                        PdfPCell celdS22 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[17].Rows[i]["nombresujeto"].ToString(), LetraDetalle));
                        celdS22.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS22.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS22.Border = 1;
                        DatConten.AddCell(celdS22);

                        PdfPCell celdS23 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[17].Rows[i]["institucion"].ToString(), LetraDetalle));
                        celdS23.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS23.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS23.Border = 1;
                        DatConten.AddCell(celdS23);

                        PdfPCell celdS24 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[17].Rows[i]["numerooperacion"].ToString(), LetraDetalle));
                        celdS24.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS24.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS23.Border = 1;
                        DatConten.AddCell(celdS24);

                        PdfPCell celdS25 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[17].Rows[i]["valoroperacion"].ToString(), LetraDetalle));
                        celdS25.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS25.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celdS23.Border = 1;
                        DatConten.AddCell(celdS25);

                        PdfPCell celdS26 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[17].Rows[i]["fechacancelacin"].ToString().Trim().Length == 0 ? "" : Convert.ToDateTime(dsInfoEquifax.Tables[17].Rows[i]["fechacancelacin"].ToString()).ToString("dd/MM/yyyy"), LetraDetalle));
                        celdS26.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS26.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS23.Border = 1;
                        DatConten.AddCell(celdS26);

                        PdfPCell celdS27 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[17].Rows[i]["fechacorteinv"].ToString().Trim().Length == 0 ? "" : Convert.ToDateTime(dsInfoEquifax.Tables[17].Rows[i]["fechacorteinv"].ToString()).ToString("dd/MM/yyyy"), LetraDetalle));
                        celdS27.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS27.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS23.Border = 1;
                        DatConten.AddCell(celdS27);
                    }

                    Doc.Add(DatConten);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : OPERACIONES VIGENTES");
                return;
            }
            #endregion

            #region VINCULACIONES INSTITUCIONES FINANCIERAS
            try
            {
                Font FuenteTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);
                Font LetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font LetraTotal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                //---
                //----
                PdfPTable DatConten = new PdfPTable(3);
                DatConten.WidthPercentage = 100;
                DatConten.TotalWidth = page.Width - 90;
                DatConten.HorizontalAlignment = 0;
                float[] widthstDatConten = new float[] { .3f, .3f, .3f };
                DatConten.SetWidths(widthstDatConten);
                DatConten.SpacingBefore = 10f;
                //------

                //------
                PdfPCell celdS0 = new PdfPCell(new Phrase("Vinculaciones a Instituciones Financieras", FuenteTitulo));
                celdS0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS0.HorizontalAlignment = Element.ALIGN_CENTER;
                celdS0.Colspan = 3;
                celdS0.BackgroundColor = new BaseColor(46, 107, 175);
                DatConten.AddCell(celdS0);
                //------

                //------
                PdfPCell celdS1 = new PdfPCell(new Phrase("Intitución", LetraTitulo));
                celdS1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS1.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS1);

                PdfPCell celdS4 = new PdfPCell(new Phrase("Vinculación", LetraTitulo));
                celdS4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS4.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS4);

                PdfPCell celdS5 = new PdfPCell(new Phrase("Causal", LetraTitulo));
                celdS5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS5.HorizontalAlignment = Element.ALIGN_CENTER;
                DatConten.AddCell(celdS5);

                //---

                if (dsInfoEquifax.Tables[18].Rows.Count != 0)
                {
                    for (int i = 0; i < dsInfoEquifax.Tables[18].Rows.Count; i++)
                    {

                        PdfPCell celdS17 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[18].Rows[i]["institucion"].ToString(), LetraDetalle));
                        celdS17.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS17.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS17.Border = 1;
                        DatConten.AddCell(celdS17);

                        PdfPCell celdS19 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[18].Rows[i]["vinculacion"].ToString(), LetraDetalle));
                        celdS19.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS19.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS19.Border = 1;
                        DatConten.AddCell(celdS19);

                        PdfPCell celdS20 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[18].Rows[i]["causal"].ToString(), LetraDetalle));
                        celdS20.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS20.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS20.Border = 1;
                        DatConten.AddCell(celdS20);
                    }

                    Doc.Add(DatConten);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : VINCULACIONES INS. FINANCIERAS");
                return;
            }
            #endregion

            #region ENTIDADES QUE HAN CONSULTADO
            try
            {
                Font FuenteTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);
                Font LetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font LetraTotal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                //---
                //----
                PdfPTable DatConten = new PdfPTable(13);
                DatConten.WidthPercentage = 100;
                DatConten.TotalWidth = page.Width - 90;
                DatConten.HorizontalAlignment = 0;
                float[] widthstDatConten = new float[] { .3f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                DatConten.SetWidths(widthstDatConten);
                DatConten.SpacingBefore = 10f;
                //------

                //------
                PdfPCell celdS0 = new PdfPCell(new Phrase("Entidades que han consultado", FuenteTitulo));
                celdS0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdS0.HorizontalAlignment = Element.ALIGN_CENTER;
                celdS0.Colspan = 13;
                celdS0.BackgroundColor = new BaseColor(46, 107, 175);
                DatConten.AddCell(celdS0);
                //------

                if (dsInfoEquifax.Tables[19].Rows.Count != 0)
                {
                    for (int i = 0; i < dsInfoEquifax.Tables[19].Rows.Count; i++)
                    {

                        PdfPCell celdS17 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[19].Rows[i]["nombrecliente"].ToString(), LetraDetalle));
                        celdS17.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS17.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celdS17.Border = 1;
                        DatConten.AddCell(celdS17);

                        PdfPCell celdS19 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[19].Rows[i]["mes1"].ToString(), LetraDetalle));
                        celdS19.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS19.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS19.Border = 1;
                        DatConten.AddCell(celdS19);

                        PdfPCell celdS20 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[19].Rows[i]["mes2"].ToString().Trim(), LetraDetalle));
                        celdS20.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS20.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS20.Border = 1;
                        DatConten.AddCell(celdS20);

                        PdfPCell celdS21 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[19].Rows[i]["mes3"].ToString(), LetraDetalle));
                        celdS21.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS21.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS21.Border = 1;
                        DatConten.AddCell(celdS21);

                        PdfPCell celdS22 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[19].Rows[i]["mes4"].ToString(), LetraDetalle));
                        celdS22.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS22.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS22.Border = 1;
                        DatConten.AddCell(celdS22);

                        PdfPCell celdS23 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[19].Rows[i]["mes5"].ToString(), LetraDetalle));
                        celdS23.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS23.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS23.Border = 1;
                        DatConten.AddCell(celdS23);

                        PdfPCell celdS24 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[19].Rows[i]["mes6"].ToString(), LetraDetalle));
                        celdS24.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS24.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS23.Border = 1;
                        DatConten.AddCell(celdS24);

                        PdfPCell celdS25 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[19].Rows[i]["mes7"].ToString(), LetraDetalle));
                        celdS25.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS25.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS23.Border = 1;
                        DatConten.AddCell(celdS25);

                        PdfPCell celdS26 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[19].Rows[i]["mes8"].ToString(), LetraDetalle));
                        celdS26.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS26.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS23.Border = 1;
                        DatConten.AddCell(celdS26);

                        PdfPCell celdS27 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[19].Rows[i]["mes9"].ToString(), LetraDetalle));
                        celdS27.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS27.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS23.Border = 1;
                        DatConten.AddCell(celdS27);

                        PdfPCell celdS28 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[19].Rows[i]["mes10"].ToString(), LetraDetalle));
                        celdS28.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS28.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS23.Border = 1;
                        DatConten.AddCell(celdS28);

                        PdfPCell celdS29 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[19].Rows[i]["mes11"].ToString(), LetraDetalle));
                        celdS29.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS29.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS23.Border = 1;
                        DatConten.AddCell(celdS29);

                        PdfPCell celdS30 = new PdfPCell(new Phrase(dsInfoEquifax.Tables[19].Rows[i]["mes12"].ToString(), LetraDetalle));
                        celdS30.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celdS30.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celdS23.Border = 1;
                        DatConten.AddCell(celdS30);
                    }

                    Doc.Add(DatConten);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : ENTIDADES QUE HAN CONSULTADO");
                return;
            }
            #endregion
            */
            Doc.Close();

            if (sConyuge != "S")
            {

                Response.Redirect("~/printxls.aspx?archivo=" + rutaPrin + "\\" + sNomDocumento);

                /*string path = fic;
                WebClient client = new WebClient();
                Byte[] buffer = client.DownloadData(path);

                if (buffer != null)
                {
                    Response.ContentType = "application/pdf";

                    Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                    Response.TransmitFile(path);
                }*/
            }
            else
            {
                lblRutaArchivo.Text = fic;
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR BURO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR BURO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void lnkImprimirScoreSocio_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtCedulaSocio.Text.Length != 0 && lblIdConsultaEquifax.Text.Length != 0)
            {
                Imprimir(lblIdConsultaEquifax.Text, txtCedulaSocio.Text, "N");
            }
            else
            {
                OKMessageBox1.ShowMessage("No existe información para imprimir el Score");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR EQUIFAX SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR EQUIFAX SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void lnkImprimirScoreConyuge_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtCedulaConyuge.Text.Length != 0 && lblIDConsultaEquifaxCony.Text.Length != 0)
            {
                if (int.Parse(lblIDConsultaEquifaxCony.Text) > 0)
                {
                    Response.Redirect(@"http://10.10.10.113:5000/api/Equifax/" + txtCedulaConyuge.Text + "/" + lblIDConsultaEquifaxCony.Text);
                }
                else
                {
                    OKMessageBox1.ShowMessage("Tiene que realizar la consulta.", "CONYUGE");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("No existe información para imprimir el Score", "CONYUGE");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR EQUIFAX SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR EQUIFAX SOCIO");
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
}