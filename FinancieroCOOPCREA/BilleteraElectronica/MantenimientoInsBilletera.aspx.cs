using System;
using System.Globalization;
using System.Diagnostics;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeValidacion;
using CapaDeDatos;
using CapaDeDatosBilletera;
using Gma.QrCodeNet.Encoding;
using Gma.QrCodeNet.Encoding.Windows.Render;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Web;
using System.Net;
using System.Configuration;
using System.Text;
using System.Net.Http;
using System.Text.RegularExpressions;
using CapaDeDatosDocumentologia;

public partial class Mantenimiento_MantenimientoInsBilletera : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string b64CodigoQR = "";
    string sCBS_ID_QR = "";
    string txtUrlQR = "";
    bool modificado = false;
    const string CODIGO_OPCION = "MANT_COMERCIOS";
    string codigoDAV = ConfigurationManager.AppSettings["codigoDav"];
    string nroMinimoImg = ConfigurationManager.AppSettings["nroMinimoImg"];
    string nroMaximoImg = ConfigurationManager.AppSettings["nroMaximoImg"];
    string nuevoAltoImagen = ConfigurationManager.AppSettings["altoImagenReducida"];
    string nuevoAnchoImagen = ConfigurationManager.AppSettings["anchoImagenReducida"];

    string rutaRepoComercioElectronico = ConfigurationManager.AppSettings["rutaComercioElectronico"];


    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(btnSI1_Click);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(btnGuardarConvenio_Click);
        SINOMessageBox3.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(btnEliminarConvenio_Click);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            int anio = Int16.Parse(System.DateTime.Now.ToString("yyyy")) + 1;
            txtFechaVigIni.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaVigFinal.Text = System.DateTime.Now.ToString("dd/MM/") + anio.ToString();
            txtFechaColocacion.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            lblIdentiRepLegal.Visible = false;
            txtIdentiRepLegal.Visible = false;
            lblNomRepLegal.Visible = false;
            txtNomRepLegal.Visible = false;

            string sMensajeError, sEtiqueta;
            DataTable respuesta = getProvincias(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
            else
            {
                ddlProvincia.DataSource = respuesta;
                ddlProvincia.DataValueField = "Id";
                ddlProvincia.DataTextField = "Descripcion";
                ddlProvincia.DataBind();

                ddlProvincia_SelectedIndexChanged(null, null);

                ddlProvinciaSuc.DataSource = respuesta;
                ddlProvinciaSuc.DataValueField = "Id";
                ddlProvinciaSuc.DataTextField = "Descripcion";
                ddlProvinciaSuc.DataBind();

                ddlProvinciaSuc_SelectedIndexChanged(null, null);
            }

            // Carga Categorias Comercios
            respuesta = getCategoriaServicios(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
            else
            {
                ddlCategoriaServ.DataSource = respuesta;
                ddlCategoriaServ.DataValueField = "Id";
                ddlCategoriaServ.DataTextField = "Descripcion";
                ddlCategoriaServ.DataBind();
            }

            // Actividad Principal
            respuesta = getActividaPrincipalServicios(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
            else
            {
                ddlActividadPrinServ.DataSource = respuesta;
                ddlActividadPrinServ.DataValueField = "Id";
                ddlActividadPrinServ.DataTextField = "Descripcion";
                ddlActividadPrinServ.DataBind();
            }

            //Carga las formas de pago - Convenios
            respuesta = getFormasPagoComercio(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
            else
            {
                grdFormasPago.DataSource = respuesta;
                grdFormasPago.DataBind();
            }

            // Carga los mecanismos de control de convenios
            respuesta = getMecanismoControlComercio(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
            else
            {
                grdMetodoControlComercio.DataSource = respuesta;
                grdMetodoControlComercio.DataBind();
            }

            // Carga los tipos de Convenio Comercio
            respuesta = GetTipoConvenioComercios(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
            else
            {
                grdTipoContrato.DataSource = respuesta;
                grdTipoContrato.DataBind();
            }

            txtfcbk.Visible = false;
            txttwttr.Visible = false;
            txttktk.Visible = false;
            txtinst.Visible = false;
            txtytb.Visible = false;
            divFileUpload3.Visible = true;

            txtFechaVigFinal.Text = "31/12/2999";
            txtModificado.Text = "N";

            //Req Billetera movil
            ddlEstado.Enabled = false;
            txtEstablecimiento.Enabled = false;
            txtDiasAtencion.Enabled = false;
            txtHorarioAtencion.Enabled = false;
            txtFechaVigIni.Enabled = false;
            txtFechaVigFinal.Enabled = false;
            txtResponsableIns.Enabled = false;
            txtTelfInstitucion.Enabled = false;
            grdFormasPago.Enabled = false;
            ddlCategoriaServ.Enabled = false;
            ddlActividadPrinServ.Enabled = false;
            txtDescActividad.Enabled = false;
            grdMetodoControlComercio.Enabled = false;
            ddlColocacionQr.Enabled = false;
            ddlColocacionRompe.Enabled = false;
            txtFechaColocacion.Enabled = false;

            ddlProvincia.Enabled = false;
            ddlCiudad.Enabled = false;
            txtLatitud.Enabled = false;
            txtLongitud.Enabled = false;
            txtUrlInstitucion.Enabled = false;
            txtRedesInstitucion.Enabled = false;
            txtObservaciones.Enabled = false;
            grdTipoContrato.Enabled = false;
            //btnCrearConv.Enabled = false;

            //BilleteraMovil
            ddlQrColocado_SelectedIndexChanged(null, null);
            ddlRompeColocado_SelectedIndexChanged(null, null);
            hdnValidar.Value = "F";

            // Inicializa el valor en ViewState la primera vez que se carga la página
            ViewState["txtBeneficioDesde"] = string.Empty;
            ViewState["txtBeneficioHasta"] = string.Empty;
        }
    }

    private void Nuevo()
    {
        lblCodigoInstitucion.Text = null;
        txtNombreInstitucion.Text = null;
        txtResponsableInstitucion.Text = null;
        txtCedulaResponsableInstitucion.Text = null;
        txtClaveInstitucion.Text = null;
        ddlEstado.SelectedIndex = 0;
        txtFechaVigIni.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaVigFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtResponsableIns.Text = null;
        txtCedulaRucResponsable.Text = null;
        txtObservaciones.Text = null;
        txtNumeroCuenta.Text = null;
        txtCodigoProducto.Text = null;
    }

    private void GuardarElminar(string sSolicitud, string sCodigoInstINT, string sNombreInstitucion, string sClaveInstitucion,
                                string sEstado, string sFechaVigenciaIni, string sFechaVigenciaFin, string sResponsableIns,
                                string sCedulaRucIns, string sObservaciones, string sCuenNumeroCuenta, string sCodigoProducto,
                                string sCodigoSocio, string sNombEstablecimiento,
                                /*Parametros Adicionales*/
                                string sDireccionInst, string sCorreoInst,
                                string sTelfInstitucion, string sIdCategoria,
                                string sBeneficiosInst, string sIdProvincia, string sIdCiudad,
                                string sLinkUrl, string sRedes, string sTipoSuc, byte[] bImagenLogo,
                                /*Parametros Adicionales 2*/
                                string ddlActividadPrinServ, string txtDescActividad, DataTable dtFormaPago, DataTable dtMControl, string stxtLatitud, string stxtLongitud, string txtModificado,
                                string sActividadEconomica, string Rucactivo,
                                string facebook, string tiktok, string twiter, string insttagram, string youtube,
                                out string sCodigoInsOUT, out string sMensaje, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        sCodigoInsOUT = "";
        sMensaje = "";

        try
        {
            if ((new clsBilleteraElectronica((objGeneral)Session["servidor"])).GuardarInsBilletera(sSolicitud, ((objUsario)Session["usuarios"]).SCodigoUser, sCodigoInstINT, sNombreInstitucion,
                                                                        sClaveInstitucion, sEstado, sFechaVigenciaIni, sFechaVigenciaFin, sResponsableIns,
                                                                        sCedulaRucIns, sObservaciones, sCuenNumeroCuenta, sCodigoProducto, sCodigoSocio, sNombEstablecimiento,
                                                                        sDireccionInst, sCorreoInst,
                                                                        sTelfInstitucion, sIdCategoria,
                                                                        sBeneficiosInst, sIdProvincia, sIdCiudad,
                                                                        sLinkUrl, sRedes, sTipoSuc, bImagenLogo,
                                                                        /*Parametros Adicionales 2*/
                                                                        ddlActividadPrinServ, txtDescActividad, dtFormaPago, dtMControl,
                                                                        stxtLatitud, stxtLongitud, ddlCanal.SelectedValue,
                                                                        txtDiasAtencion.Text, txtHorarioAtencion.Text, System.DateTime.Now.ToString("dd/MM/yyyy"),
                                                                        System.DateTime.Now.ToString("dd/MM/yyyy"),
                                                                        ddlColocacionQr.SelectedValue, ddlColocacionRompe.SelectedValue, txtFechaColocacion.Text,
                                                                        ((objUsario)Session["usuarios"]).SCodSuc, txtModificado, sActividadEconomica, Rucactivo,
                                                                        facebook, tiktok, twiter, insttagram, youtube, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                        out sCodigoInsOUT, out sMensaje, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : " + sSolicitud + " INSTITUCIONES BILLETERA";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : " + sSolicitud + " INSTITUCIONES BILLETERA";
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

            sMensajeError = "Ha ocurrido un error al momento de " + sSolicitud + " las Instituciones" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    protected void selectInstituciones_Billetera(int index)
    {
        try
        {
            txtIdentiRepLegal.Text = "";
            int rowNum = index;
            try
            {
                grdInstitucionesBilletera.Rows[int.Parse(lblRowANT.Text)].BackColor = System.Drawing.Color.White;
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR INSTITUCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR INSTITUCIONES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            };
            //grdInstitucionesBilletera.Rows[int.Parse(lblRowANT.Text)].BackColor = System.Drawing.Color.White;

            /*if (((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblEstadoGRDINSBILL")).Text.Equals("I"))
            {

                OKMessageBox1.ShowMessage("No se puede visualizar información porque el comercio esta INACTIVO");

                panelIngEdt.Visible = false;
                panelSucursalIngEdt.Visible = false;
                return;

            }
            else
            {
                panelIngEdt.Visible = true;
                panelSucursalIngEdt.Visible = true;
            }
*/
            grdInstitucionesBilletera.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
            lblRowANT.Text = rowNum.ToString();

            lblCodigoInstitucion.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblCodigoGRDINSBILL")).Text;
            lblCodigoSucP.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblSucursalPrincipal")).Text;
            txtSocio.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblCodigoSocioGRDINSBILL")).Text;
            Button1_Click(null, null);
            txtNombreInstitucion.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblNombreGRDINSBILL")).Text;
            txtClaveInstitucion.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblClaveResultadoGRDINSBILL")).Text;
            ddlEstado.SelectedValue = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblEstadoGRDINSBILL")).Text;
            txtFechaVigIni.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblFechaVigIniGRDINSBILL")).Text;
            txtFechaVigFinal.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblFechaVigFinGRDINSBILL")).Text;
            txtResponsableIns.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblResponsableGRDINSBILL")).Text;
            txtCedulaRucResponsable.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblCedulaRucResponsableGRDINSBILL")).Text;
            txtObservaciones.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblObservacionesGRDINSBILL")).Text;
            txtNumeroCuenta.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblCuenNumeroCuentaGRDINSBILL")).Text;
            txtCodigoProducto.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblCodigoProductoGRDINSBILL")).Text;
            txtEstablecimiento.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblNombreEstablecimiento")).Text;

            txtResponsableInstitucion.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblNombreRep")).Text;
            txtCedulaResponsableInstitucion.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblCedulaRep")).Text;

            var cat = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblCategoriaServ")).Text;
            var prov = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblProvincia")).Text;
            var lblC = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblCiudad")).Text;
            lblC = string.IsNullOrEmpty(lblC) ? "1" : lblC;

            txtDireccioninstitucion.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblDireccioninstitucion")).Text;
            txtCorreoInstitucion.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblCorreo")).Text;
            txtNroComercio.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblNroComercio")).Text;
            txtTelfInstitucion.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblTelfInstitucion")).Text;
            ddlCategoriaServ.SelectedValue = string.IsNullOrEmpty(cat) ? "1" : cat;
            if (((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblActividadPrincipal")).Text.Equals(""))
            {
                ddlActividadPrinServ.SelectedValue = "0";
            }
            else
            {
                ddlActividadPrinServ.SelectedValue = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblActividadPrincipal")).Text;
            }
            ddlRucActivo.SelectedValue = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblRucactivo")).Text;
            txtActividadEconomica.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblActividadEco")).Text;

            txtActividadBilletera.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblActividadPrincipalBilletera")).Text;

            txtDescActividad.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblDesActividadPrincipal")).Text;
            txtBeneficiosInst.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblBeneficiosInst")).Text;
            ddlProvincia.SelectedValue = string.IsNullOrEmpty(prov) ? "1" : prov;
            ddlProvincia_SelectedIndexChanged(null, null);
            string sidCiudad = "01" + ddlProvincia.SelectedValue.PadLeft(2, '0') + lblC.PadLeft(2, '0');
            ddlCiudad.SelectedValue = sidCiudad;
            txtUrlInstitucion.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblUrl")).Text;
            txtRedesInstitucion.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblRedes")).Text;

            string base64String = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblImgInst")).Text;
            lblLogoHdn.Text = base64String;
            ImageLogo.ImageUrl = "data:image/png;base64," + lblLogoHdn.Text;

            txtLatitud.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblLatP")).Text;
            txtLongitud.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblLonP")).Text;

            txtfcbk.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblRedFacebook")).Text;
            txttktk.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblRedtiktok")).Text;
            txttwttr.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblRedTwitter")).Text;
            txtinst.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblRedInstagram")).Text;
            txtytb.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblRedYoutube")).Text;
            txtHorarioAtencion.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblHorarioAtencion")).Text;
            txtDiasAtencion.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblDiasAtencion")).Text;
            if (((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblCanal")).Text != null && ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblCanal")).Text != "") ddlCanal.SelectedValue = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblCanal")).Text;
            if (((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblColocacionQr")).Text != null && ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblColocacionQr")).Text != "") ddlColocacionQr.SelectedValue = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblColocacionQr")).Text;
            if (((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblColocacionRompe")).Text != null && ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblColocacionRompe")).Text != "") ddlColocacionRompe.SelectedValue = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblColocacionRompe")).Text;
            if (((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblColocacionFecha")).Text == null || ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblColocacionFecha")).Text == "") txtFechaColocacion.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            else
                txtFechaColocacion.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblColocacionFecha")).Text;

            txtNomRepLegal.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblNombreRepLegal")).Text;
            txtIdentiRepLegal.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblCedulaRepLegal")).Text;

            if (((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblModificado")).Text != null && ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblModificado")).Text != "")
                txtModificado.Text = ((Label)grdInstitucionesBilletera.Rows[rowNum].FindControl("lblModificado")).Text;
            else txtModificado.Text = "N";

            if (ddlEstado.SelectedValue == "I")
            {
                btnEliminar.Enabled = false;
            }
            else
            {
                btnEliminar.Enabled = true;
            }

            if (txtIdentiRepLegal.Text.Equals(""))
            {
                lblNomRepLegal.Visible = false;
                txtNomRepLegal.Visible = false;
                lblIdentiRepLegal.Visible = false;
                txtIdentiRepLegal.Visible = false;

            }
            else
            {
                lblNomRepLegal.Visible = true;
                txtNomRepLegal.Visible = true;
                lblIdentiRepLegal.Visible = true;
                txtIdentiRepLegal.Visible = true;

            }
            cleanDataSuc();
            getSucursales(lblCodigoInstitucion.Text);
            selectSucursal(0);


            ddlQrColocado_SelectedIndexChanged(null, null);
            ddlRompeColocado_SelectedIndexChanged(null, null);

            string sMensajeError = "";
            string sEtiqueta = "";
            bool bandHasta = false;
            //DataSet ds = getDataAdicionalComercio(lblCodigoInstitucion.Text, lblCodigoSucP.Text, out sMensajeError, out sEtiqueta);
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT a.CODIGO_FP, a.DESCRIPCION, a.TIPO_BENEFICIO, a.FECHA_DESDE, a.FECHA_HASTA "
                                                                                             + "FROM COOPCREA.CAPTA_BILLELECT_INST_FP_BENEFICIO a "
                                                                                             + "WHERE A.CODIGO_INSTITUCION = " + lblCodigoInstitucion.Text
                                                                                             + "AND A.CODIGO_SUCURSAL = " + lblCodigoSucP.Text
                                                                                             + "AND A.FHASTA > SYSDATE ", out sError));
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sError, "MENSAJE BD: ");
                return;
            }
            else
            {
                /* Llena las formas de pago registradas y sus beneficios */
                foreach (GridViewRow row in grdFormasPago.Rows)
                {
                    (row.Cells[0].FindControl("cbxSelectFP") as CheckBox).Checked = false;
                    (row.Cells[0].FindControl("txtBeneficioFp") as TextBox).Text = "";
                    (row.Cells[0].FindControl("txtBeneficioFp") as TextBox).Enabled = false;
                }
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    foreach (GridViewRow row in grdFormasPago.Rows)
                    {
                        string sCodFP = (row.Cells[0].FindControl("lblIdFP") as Label).Text;
                        if (sCodFP != null && sCodFP == dr["CODIGO_FP"].ToString())
                        {
                            (row.Cells[0].FindControl("cbxSelectFP") as CheckBox).Checked = true;
                            (row.Cells[0].FindControl("txtBeneficioFp") as TextBox).Text = dr["DESCRIPCION"].ToString();
                            (row.Cells[0].FindControl("txtBeneficioFp") as TextBox).Enabled = true;
                            (row.Cells[0].FindControl("ddlBeneficio") as DropDownList).SelectedValue = dr["TIPO_BENEFICIO"].ToString();
                            (row.Cells[0].FindControl("txtBeneficioDesde") as TextBox).Text = (dr["FECHA_DESDE"].ToString() != null || dr["FECHA_DESDE"].ToString() != "") ? dr["FECHA_DESDE"].ToString() : System.DateTime.Now.ToString("dd/MM/yyyy");
                            (row.Cells[0].FindControl("txtBeneficioHasta") as TextBox).Text = (dr["FECHA_HASTA"].ToString() != null || dr["FECHA_HASTA"].ToString() != "") ? dr["FECHA_HASTA"].ToString() : System.DateTime.Now.ToString("dd/MM/yyyy");

                            string fechaTexto = ((TextBox)row.Cells[0].FindControl("txtBeneficioHasta")).Text;

                            // Validacion si se activa o no botón Adendum
                            DateTime fechaBeneficioHasta;
                            if (DateTime.TryParse(fechaTexto, out fechaBeneficioHasta))
                            {
                                if (DateTime.Now.Date <= fechaBeneficioHasta.Date) // fecha actual supera a la fecha de convenio
                                {
                                    bandHasta = true;
                                }

                            }


                            (row.Cells[0].FindControl("ddlBeneficio") as DropDownList).Enabled = true;
                            (row.Cells[0].FindControl("ddlBeneficio") as DropDownList).Visible = true;
                            (row.Cells[0].FindControl("lblTipoBenef") as Label).Visible = true;
                            (row.Cells[0].FindControl("lblDesdeF") as Label).Visible = true;
                            (row.Cells[0].FindControl("txtBeneficioDesde") as TextBox).Visible = true;
                            (row.Cells[0].FindControl("imgPopupBenDesd") as ImageButton).Visible = true;
                            (row.Cells[0].FindControl("lblHastaF") as Label).Visible = true;
                            (row.Cells[0].FindControl("txtBeneficioHasta") as TextBox).Visible = true;
                            (row.Cells[0].FindControl("imgPopupBenHasta") as ImageButton).Visible = true;
                        }
                    }
                }

                DataSet dsMC = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT A.CODIGO_MC, A.CODIGO_INSTITUCION "
                                                                                             + "FROM COOPCREA.CAPTA_BILLELECT_INST_MCONTROL A "
                                                                                             + "WHERE A.CODIGO_INSTITUCION = " + lblCodigoInstitucion.Text
                                                                                             + "AND A.FHASTA > SYSDATE ", out sError));

                /* Llena los Metodos de control registradas */
                foreach (GridViewRow row in grdMetodoControlComercio.Rows)
                {
                    (row.Cells[0].FindControl("cbxSelectMC") as CheckBox).Checked = false;
                }
                /*foreach (DataRow dr in ds.Tables[1].Rows)
                {
                    foreach (GridViewRow row in grdMetodoControlComercio.Rows)
                    {
                        string sCodMC = (row.Cells[0].FindControl("lblIdMC") as Label).Text;
                        if (sCodMC != null && sCodMC == dr["CODIGO_MC"].ToString()) (row.Cells[0].FindControl("cbxSelectMC") as CheckBox).Checked = true;
                    }
                }*/

                foreach (DataRow dr in dsMC.Tables[0].Rows)
                {
                    foreach (GridViewRow row in grdMetodoControlComercio.Rows)
                    {
                        string sCodMC = (row.Cells[0].FindControl("lblIdMC") as Label).Text;
                        if (sCodMC != null && sCodMC == dr["CODIGO_MC"].ToString()) (row.Cells[0].FindControl("cbxSelectMC") as CheckBox).Checked = true;
                    }
                }
                /* Llena los tipos de contrato registrados */
                lblFechaContrato.Text = "";
                foreach (GridViewRow row in grdTipoContrato.Rows)
                {
                    (row.Cells[0].FindControl("cbxSelectTipoContrato") as CheckBox).Checked = false;
                }

                DataSet dsTC = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT a.CODIGO_CONVENIO, a.FECHA_CONVENIO "
                                                                                             + "FROM COOPCREA.CAPTA_BILLELECT_INST_CONVENIO a "
                                                                                             + "WHERE A.CODIGO_INSTITUCION = " + lblCodigoInstitucion.Text
                                                                                             + "AND A.FHASTA > SYSDATE ", out sError));

                foreach (DataRow dr in dsTC.Tables[0].Rows)
                {
                    foreach (GridViewRow row in grdTipoContrato.Rows)
                    {
                        string sCodTC = (row.Cells[0].FindControl("lblIdTipoContrato") as Label).Text;
                        if (sCodTC != null && sCodTC == dr["CODIGO_CONVENIO"].ToString()) (row.Cells[0].FindControl("cbxSelectTipoContrato") as CheckBox).Checked = true;
                    }
                    lblFechaContrato.Text = dr["FECHA_CONVENIO"].ToString();
                }

                /*foreach (DataRow dr in ds.Tables[2].Rows)
                {
                    foreach (GridViewRow row in grdTipoContrato.Rows)
                    {
                        string sCodTC = (row.Cells[0].FindControl("lblIdTipoContrato") as Label).Text;
                        if (sCodTC != null && sCodTC == dr["CODIGO_CONVENIO"].ToString()) (row.Cells[0].FindControl("cbxSelectTipoContrato") as CheckBox).Checked = true;
                    }
                    lblFechaContrato.Text = dr["FECHA_CONVENIO"].ToString();
                }*/

                /* habilita los botones para grabar datos */
                Boolean en = true;
                if (dsTC.Tables[0].Rows.Count > 0)
                {
                    en = false;
                    lblTieneContrato.Text = "1";
                    btnImprimirContrato.Text = "Imprimir Contrato";
                    //btnDigitalizar.Enabled = true;
                    btnEliminarContrato.Visible = true;
                    btnModificar.Enabled = true;
                    btnModificar.Visible = true;
                }
                else
                {
                    en = true;
                    lblTieneContrato.Text = "0";
                    btnImprimirContrato.Text = "Generar Contrato";
                    //btnDigitalizar.Enabled = false;
                    btnEliminarContrato.Visible = false;
                    btnModificar.Enabled = false;
                    btnModificar.Visible = false;
                    btnImprimirAdendum.Enabled = false;
                }
                enableDisableEditionComercio(en);
            }
            Boolean existeUnBeneficio = validarAdendumAGrabar();
            if (existeUnBeneficio)
                validarAdendum(bandHasta);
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR INSTITUCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR INSTITUCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void validarAdendum(Boolean bandHasta)
    {
        DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT a.CODIGO_FP, a.DESCRIPCION, a.TIPO_BENEFICIO, a.FECHA_DESDE, a.FECHA_HASTA "
                                                                                 + "FROM COOPCREA.CAPTA_BILLELECT_INST_FP_BENEFICIO a "
                                                                                 + "WHERE A.CODIGO_INSTITUCION = " + lblCodigoInstitucion.Text
                                                                                 + "AND A.CODIGO_SUCURSAL = " + lblCodigoSucP.Text
                                                                                 + "AND A.FHASTA = to_date('31-12-2999','dd-MM-yyyy')  and trunc(sysdate) <= trunc(a.fecha_hasta) ", out sError));
        if (ds.Tables[0].Rows.Count > 0 && bandHasta == true)
        {
            btnImprimirAdendum.Enabled = true;
        }
    }

    protected void ddlRucActivo_SelectedIndexChanged(object sender, EventArgs e)
    {
        // Verifica si el valor seleccionado es "NO"
        if (ddlRucActivo.SelectedValue == "NO")
        {
            sMensajeAUDI = "Para realizar la creación del convenio debe mantener el RUC ACTIVO.";
            OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ACTIVAR RUC");

            btnCrearConv.Enabled = false;
            btnGuardar.Enabled = false;
            btnEliminar.Enabled = false;
            btnImprimirContrato.Enabled = false;
            btnDigitalizar.Enabled = false;
        }
        else
        {
            txtActividadEconomica.Enabled = true;
            btnCrearConv.Enabled = true;

            btnCrearConv.Enabled = true;
            btnGuardar.Enabled = true;
            btnEliminar.Enabled = true;
            btnImprimirContrato.Enabled = true;
            btnDigitalizar.Enabled = true;
        }
    }

    protected void enableDisableEditionComercio(Boolean en)
    {
        if (en)
        {
            txtEstablecimiento.Enabled = true;
            btnGuardar.Enabled = true;
            //btnImprimirContrato.Enabled = true;
            txtDireccioninstitucion.Enabled = true;
            txtCorreoInstitucion.Enabled = true;
            ddlEstado.Enabled = true;
            txtResponsableIns.Enabled = true;
            txtTelfInstitucion.Enabled = true;
            grdFormasPago.Enabled = true;
            ddlCategoriaServ.Enabled = true;
            //ddlActividadPrinServ.Enabled = true;
            txtDescActividad.Enabled = true;
            grdMetodoControlComercio.Enabled = true;
            grdCuentas.Enabled = true;
            ddlProvincia.Enabled = true;
            ddlCiudad.Enabled = true;
            txtLatitud.Enabled = true;
            txtLongitud.Enabled = true;
            txtUrlInstitucion.Enabled = true;
            txtRedesInstitucion.Enabled = true;
            txtObservaciones.Enabled = true;
            grdTipoContrato.Enabled = true;


            txtDiasAtencion.Enabled = true;
            txtHorarioAtencion.Enabled = true;
            //txtFechaColocacion.Enabled = true;
            ddlCanal.Enabled = true;
            ddlColocacionQr.Enabled = true;
            ddlColocacionRompe.Enabled = true;

            ddlQrColocado_SelectedIndexChanged(null, null);
            ddlRompeColocado_SelectedIndexChanged(null, null);
        }
        else
        {
            txtEstablecimiento.Enabled = false;
            btnGuardar.Enabled = false;
            //btnImprimirContrato.Enabled = false;
            txtDireccioninstitucion.Enabled = false;
            txtCorreoInstitucion.Enabled = false;
            ddlEstado.Enabled = false;
            txtResponsableIns.Enabled = false;
            txtTelfInstitucion.Enabled = false;
            grdFormasPago.Enabled = false;
            ddlCategoriaServ.Enabled = false;
            ddlActividadPrinServ.Enabled = false;
            txtDescActividad.Enabled = false;
            grdMetodoControlComercio.Enabled = false;
            grdCuentas.Enabled = false;
            ddlProvincia.Enabled = false;
            ddlCiudad.Enabled = false;
            txtLatitud.Enabled = false;
            txtLongitud.Enabled = false;
            txtUrlInstitucion.Enabled = false;
            txtRedesInstitucion.Enabled = false;
            txtObservaciones.Enabled = false;
            grdTipoContrato.Enabled = false;

            txtDiasAtencion.Enabled = false;
            txtHorarioAtencion.Enabled = false;
            txtFechaColocacion.Enabled = false;
            ddlCanal.Enabled = false;
            ddlColocacionQr.Enabled = false;
            ddlColocacionRompe.Enabled = false;
        }
    }

    protected void grdInstitucionesBilletera_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "select")
        {
            hdnValidar.Value = "T";
            int index = int.Parse(e.CommandArgument.ToString());
            selectInstituciones_Billetera(index);
            txtnroImgRecuperados.Text = "";

            if (ImageSuc1.ImageUrl != "")
            {
                divFileUpload3.Visible = false;
            }
            else
            {
                divFileUpload3.Visible = true;
            }

        }
        txtActividadP.Enabled = false;
    }

    protected void btnAddSucursal_Click(object sender, EventArgs e)
    {
        int nroSucursal = 0;
        if (string.IsNullOrEmpty(lblCodigoInstitucion.Text))
        {
            OKMessageBox1.ShowMessage("No existe una institucion seleccionada");
            return;
        }
        cleanDataSuc();
        div_add_sucursal.Visible = true;
        lblTitleSuc.InnerHtml = "Añadir Sucursal";
        lblIsEditSucursal.Text = "N";

        int anio = Int16.Parse(System.DateTime.Now.ToString("yyyy")) + 1;
        txtFechaVigIniSuc.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaVigFinalSuc.Text = System.DateTime.Now.ToString("dd/MM/") + anio.ToString();

        if (txtNroSucursalDetalle.Text.Equals(""))
        {
            nroSucursal = 1;
        }
        else
        {
            nroSucursal = Convert.ToInt32(txtNroSucursalDetalle.Text) + 1;
        }

        txtNroSucursalDetalle.Text = Convert.ToString(nroSucursal);
        txtNroSucursalDetalle.Text = (grdSucursalesBilletera.Rows.Count + 1) + "";
        ImageSuc1.ImageUrl = "";
        ImageSuc2.ImageUrl = "";
        ImageSuc3.ImageUrl = "";
        ImageSuc4.ImageUrl = "";
        grdContactoQr.DataSource = new DataTable();
        grdContactoQr.DataBind();
        txtQrColocadosDetalle.Text = "";
        lblTituloNroQr.Text = "";
        txtnroImgRecuperados.Text = "";
        txtSectorRef.Text = "";

    }

    protected void btnCancelarSuc_Click(object sender, EventArgs e)
    {
        div_add_sucursal.Visible = false;
    }

    protected void cleanDataSuc()
    {
        lblNombreEstabSuc.Text = "";
        lblDireccionSuc.Text = "";
        lblCorreoSuc.Text = "";
        lblContactoSuc.Text = "";
        lblTelfSuc.Text = "";
        lblLongitudSuc.Text = "";
        lblLatitudSuc.Text = "";
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        try
        {
            //DataSet ds = (new clsBilleteraElectronica((objGeneral)Session["servidor"])).BUsquedaInsBilletera(rblTipoBusqueda.SelectedValue, txtFiltro.Text,
            //                                                                                          out sPV_Error, out sError);
            DataSet ds = null;

            if (rblTipoBusqueda.SelectedValue.Equals("ID"))
            {

                ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql(" SELECT  a.*, "
                  + "(select pk_billetera_electronica.f_clave_desencriptada(a.codigo_institucion) from dual) as resultado_passw, "
                  + " b.*, "
                  + " (select pn.apellido_paterno || ' ' || pn.apellido_materno || ' ' || pn.nombres "
                  + " from VIMACOOP.pers_personas_naturales pn "
                  + " inner join VIMACOOP.Pers_Representantes pr on pr.codigo_persona_repres = pn.codigo_persona "
                  + " left join VIMACOOP.pers_personas p on p.codigo_persona = pn.codigo_persona "
                  + " where pr.codigo_persona = a.codigo_socio "
                  + " and pr.codigo_tipo_representante = 1 and pr.estado = 1 and rownum = 1 "
                  + " ) as nom_rep, "
                  + " (select p.numero_identificacion "
                  + " from VIMACOOP.pers_personas_naturales pn "
                  + " inner join VIMACOOP.Pers_Representantes pr on pr.codigo_persona_repres = pn.codigo_persona "
                  + " left join VIMACOOP.pers_personas p on p.codigo_persona = pn.codigo_persona "
                  + " where pr.CODIGO_PERSONA = a.codigo_socio "
                  + " and pr.codigo_tipo_representante = 1 and pr.estado = 1 and rownum = 1 "
                  + " ) as ced_resp, "
                  + " CBDB.* "
                  + " FROM capta_billelect_institucion a "
                  + " left join capta_billelect_sucursal b on a.codigo_institucion = b.codigo_institucion and b.tipo_suc = 'P' "
                  + " LEFT JOIN VIMACOOP.PERS_REPRESENTANTES PR ON PR.CODIGO_PERSONA = a.codigo_socio "
                  + " LEFT JOIN VIMACOOP.PERS_PERSONAS PPS ON PR.CODIGO_PERSONA_REPRES = PPS.CODIGO_PERSONA "
                  + " LEFT JOIN capta_billelect_datos_billetera CBDB ON a.CODIGO_INSTITUCION = CBDB.CODIGO_INSTITUCION "
                  + " WHERE PPS.NUMERO_IDENTIFICACION = '" + txtFiltro.Text + "' or a.CEDULA_RUC_RESPONSABLE = '" + txtFiltro.Text + "'", out sError));

            }
            else if (rblTipoBusqueda.SelectedValue.Equals("NOM"))
            {
                ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT  a.*, "
                + "     (select pk_billetera_electronica.f_clave_desencriptada(a.codigo_institucion) from dual) as resultado_passw, "
                + "   b.*, "
                + " (select pn.apellido_paterno || ' ' || pn.apellido_materno || ' ' || pn.nombres "
                + "   from VIMACOOP.pers_personas_naturales pn "
                + "        inner join VIMACOOP.Pers_Representantes pr on pr.codigo_persona_repres = pn.codigo_persona "
                + "        left join VIMACOOP.pers_personas p on p.codigo_persona = pn.codigo_persona "
                + "  where pr.codigo_persona = a.codigo_socio "
                + "  and pr.codigo_tipo_representante = 1 and pr.estado = 1 and rownum = 1 "
                + " ) as nom_rep, "
                + " (select p.numero_identificacion "
                + " from VIMACOOP.pers_personas_naturales pn "
                + "       inner join VIMACOOP.Pers_Representantes pr on pr.codigo_persona_repres = pn.codigo_persona "
                + "       left join VIMACOOP.pers_personas p on p.codigo_persona = pn.codigo_persona "
                + "  where pr.codigo_persona = a.codigo_socio "
                + "  and pr.codigo_tipo_representante = 1 and pr.estado = 1 and rownum = 1 "
                + " ) as ced_resp, "
                + " CBDB.* "
                + " FROM capta_billelect_institucion a "
                + " left join capta_billelect_sucursal b on a.codigo_institucion = b.codigo_institucion and b.tipo_suc = 'P' "
                + " LEFT JOIN capta_billelect_datos_billetera CBDB ON a.CODIGO_INSTITUCION = CBDB.CODIGO_INSTITUCION "
                + " WHERE a.nombre_institucion like upper('%" + txtFiltro.Text + "%') "
                + " ORDER BY a.codigo_institucion", out sError));
            }
            else if (rblTipoBusqueda.SelectedValue.Equals("T"))
            {
                ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT a.*, (SELECT pk_billetera_electronica.f_clave_desencriptada(a.codigo_institucion) FROM dual) AS resultado_passw, "
                + " b.*, (SELECT pn.apellido_paterno || ' ' || pn.apellido_materno || ' ' || pn.nombres FROM vimacoop.pers_personas_naturales pn "
                + "         INNER JOIN vimacoop.pers_representantes pr ON pr.codigo_persona_repres = pn.codigo_persona "
                + "         LEFT JOIN vimacoop.pers_personas       p ON p.codigo_persona = pn.codigo_persona "
                + "     WHERE pr.codigo_persona = a.codigo_socio AND pr.codigo_tipo_representante = 1 AND pr.estado = 1 AND ROWNUM = 1) AS nom_rep, "
                + " (SELECT p.numero_identificacion FROM vimacoop.pers_personas_naturales pn "
                + "         INNER JOIN vimacoop.pers_representantes pr ON pr.codigo_persona_repres = pn.codigo_persona "
                + "         LEFT JOIN vimacoop.pers_personas       p ON p.codigo_persona = pn.codigo_persona "
                + "     WHERE pr.codigo_persona = a.codigo_socio AND pr.codigo_tipo_representante = 1 AND pr.estado = 1 AND ROWNUM = 1) AS ced_resp, "
                + " cbdb.* "
                + " FROM capta_billelect_institucion a "
                + " LEFT JOIN capta_billelect_sucursal b ON a.codigo_institucion = b.codigo_institucion AND b.tipo_suc = 'P' "
                + " LEFT JOIN capta_billelect_datos_billetera cbdb ON a.codigo_institucion = cbdb.codigo_institucion "
                + " ORDER BY a.codigo_institucion", out sError));
            }
            else if (rblTipoBusqueda.SelectedValue.Equals("ESTAB"))
            {
                ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT a.*, "
                + " (select pk_billetera_electronica.f_clave_desencriptada(a.codigo_institucion) from dual) as resultado_passw,  "
                + " b.*,  "
                + " (select pn.apellido_paterno || ' ' || pn.apellido_materno || ' ' || pn.nombres  "
                + " from VIMACOOP.pers_personas_naturales pn  "
                + " inner join VIMACOOP.Pers_Representantes pr on pr.codigo_persona_repres = pn.codigo_persona  "
                + " left  join VIMACOOP.pers_personas p on p.codigo_persona = pn.codigo_persona  "
                + " where pr.codigo_persona = a.codigo_socio  "
                + " and pr.codigo_tipo_representante = 1 and pr.estado = 1 and rownum = 1  "
                + " ) as nom_rep,  "
                + " (select p.numero_identificacion "
                + "  from VIMACOOP.pers_personas_naturales pn  "
                + "        inner join VIMACOOP.Pers_Representantes pr on pr.codigo_persona_repres = pn.codigo_persona  "
                + "        left join VIMACOOP.pers_personas p on p.codigo_persona = pn.codigo_persona  "
                + "   where pr.codigo_persona = a.codigo_socio "
                + "   and pr.codigo_tipo_representante = 1 and pr.estado = 1 and rownum = 1  "
                + " ) as ced_resp,  "
                + " CBDB.*  "
                + " FROM capta_billelect_institucion a  "
                + " left join capta_billelect_sucursal b on a.codigo_institucion = b.codigo_institucion and b.tipo_suc = 'P'  "
                + " LEFT JOIN capta_billelect_datos_billetera CBDB ON a.CODIGO_INSTITUCION = CBDB.CODIGO_INSTITUCION  "
                + " WHERE a.nombre_establecimiento like upper('%" + txtFiltro.Text + "%')  "
                + " ORDER BY a.codigo_institucion ", out sError));
            }
            else if (rblTipoBusqueda.SelectedValue.Equals("APP"))
            {

            }
            else if (rblTipoBusqueda.SelectedValue.Equals("SO"))
            {

            }

            if (sError.Length == 0)
            {
                //if (sPV_Error.Length == 0)
                //{
                int indice = 0;
                DataTable dt2 = new DataTable();
                foreach (DataColumn dc in ds.Tables[0].Columns) dt2.Columns.Add(dc.ColumnName);

                dt2.Columns.Add("imagen_logo64", typeof(System.String));
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    dt2.ImportRow(dr);

                    var logo_tmp = ds.Tables[0].Rows[indice]["IMAGEN_LOGO"];
                    if (logo_tmp != null && logo_tmp != DBNull.Value)
                    {
                        Byte[] bytes = ((byte[])ds.Tables[0].Rows[indice]["IMAGEN_LOGO"]);
                        string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                        dt2.Rows[indice]["imagen_logo64"] = base64String;
                        dt2.Rows[indice]["CODIGO_ACT_PRINCIPAL"] = getCodigoActividadPrincipal(dt2.Rows[indice]["CEDULA_RUC_RESPONSABLE"]);
                    }
                    indice++;
                }

                grdInstitucionesBilletera.DataSource = dt2; // ds.Tables[0];
                grdInstitucionesBilletera.DataBind();
                div_table_inst.Visible = true;

                if (ds.Tables[0].Rows.Count > 0 && ds.Tables[0].Rows.Count <= 5)
                {
                    div_table_inst_scroll.Attributes["style"] = String.Format("overflow-y: scroll; height: {0}px;", ds.Tables[0].Rows.Count * 25 + 50);
                }
                else if (ds.Tables[0].Rows.Count > 5)
                {
                    div_table_inst_scroll.Attributes["style"] = "overflow-y: scroll; height: 280px;";
                }
                HttpContext.Current.Session["modificado"] = "F";
                /*}
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: INSTITUCIONES", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: INSTITUCIONES");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }*/
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR INSTITUCIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR INSTITUCIONES");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR INSTITUCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                //OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR INSTITUCIONES");
                OKMessageBox1.ShowMessage(sMensajeAUDI + "---" + linea, "Exception : BUSCAR INSTITUCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private string getCodigoActividadPrincipal(object videntificacion)
    {
        DataSet ds = null;
        string identificacion = videntificacion.ToString();
        string sCodigoActividad = string.Empty;

        ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql(" SELECT CODIGO_ACTIVIDAD FROM VIMACOOP.PERS_FUENTES_INGRESO A " +
            "   LEFT JOIN VIMACOOP.SIFV_ACTIVIDADES_ECONOMICAS B ON A.CODIGO_ACTIVIDAD = B.CODIGO " +
            "   WHERE CODIGO_PERSONA = (select CODIGO_PERSONA from VIMACOOP.pers_personas where NUMERO_IDENTIFICACION = '" + identificacion + "') AND ESTADO = 1 and a.principal = 1", out sError));



        if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        {
            sCodigoActividad = ds.Tables[0].Rows[0]["CODIGO_ACTIVIDAD"].ToString();
        }

        return sCodigoActividad;
    }

    protected string getQR64(string urlQr, string textQr, Boolean guardar)
    {
        //string url = "https://crea.fin.ec/pagoAgil/comercios/";
        string url = urlQr ?? "https://crea.fin.ec/pagoAgil/comercios/";
        string tmp = "";
        try
        {
            /* Genera el codigo QR */
            var qrEncoder = new QrEncoder(ErrorCorrectionLevel.H);
            var qrCode = qrEncoder.Encode(url + textQr);

            var renderer = new GraphicsRenderer(new FixedModuleSize(5, QuietZoneModules.Two), Brushes.Black, Brushes.White);
            using (MemoryStream ms = new MemoryStream())
            {
                renderer.WriteToStream(qrCode.Matrix, ImageFormat.Png, ms);
                tmp = Convert.ToBase64String(ms.ToArray());
            }
            if (guardar)
            {
                Boolean saveQr = (new clsBilleteraElectronica((objGeneral)Session["servidor"])).SaveQR(lblCodigoInstitucion.Text, lblCodSucursal.Text, tmp, out sPV_Error, out sError);
                if (saveQr && sError.Length == 0)
                {
                    if (sPV_Error.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: BILLETERA ELECT QR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: BILLETERA ELECT QR");
                            return "";
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return "";
                        }
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDA BILLETERA ELECT QR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BILLETERA ELECT QR - GUARDADO");
                        return "";
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return "";
                    }
                }
            }
            else
            {
                Boolean saveQr = (new clsBilleteraElectronica((objGeneral)Session["servidor"])).SaveQR(txtSocio.Text, "-1", tmp, out sPV_Error, out sError);
                if (saveQr && sError.Length == 0)
                {
                    if (sPV_Error.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: BILLETERA ELECT QR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: BILLETERA ELECT QR");
                            return "";
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return "";
                        }
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDA BILLETERA ELECT QR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BILLETERA ELECT QR");
                        return "";
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return "";
                    }
                }
            }
        }
        catch
        {
        }
        return tmp;
    }

    protected void btnQr_Click(object sender, EventArgs e)
    {
        sCBS_ID_QR = ((Label)grdSucursalesBilletera.Rows[int.Parse(lblTempSuc.Text)].FindControl("lblcbs_id_qr")).Text;
        b64CodigoQR = ((Label)grdSucursalesBilletera.Rows[int.Parse(lblTempSuc.Text)].FindControl("lblCodQR")).Text;
        txtUrlQR = ((Label)grdSucursalesBilletera.Rows[int.Parse(lblTempSuc.Text)].FindControl("lburl_qr")).Text;
        //if (string.IsNullOrEmpty(b64CodigoQR)) {
        b64CodigoQR = getQR64(txtUrlQR, sCBS_ID_QR, true);
        //}
        imgQR.ImageUrl = "data:image/png;base64," + b64CodigoQR;
        ModalPopupExtenderQR.Show();
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("MantenimientoInsBilletera.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sCodigoInsOUT, sMensaje, sMensajeError, sEtiqueta, sMensajeErrorValidaFechas, sMensajeErrorValidaCedula;
        byte[] image1 = new byte[0];

        string tipoEstablecimiento = "P";
        try
        {
            string sValidaFechas = (new clsValidacion()).ValidaFecha("2", txtFechaVigIni.Text, txtFechaVigFinal.Text, out sMensajeErrorValidaFechas);
            if (sMensajeErrorValidaFechas.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeErrorValidaFechas);
                return;
            }

            if (ddlEstado.SelectedValue != "I")
            {
                if (txtSocio.Text.Length == 0 || txtNombreInstitucion.Text.Length == 0 || /*txtClaveInstitucion.Text.Length == 0 ||*/ ddlEstado.SelectedValue.Length == 0 ||
                    txtFechaVigIni.Text.Length == 0 || txtFechaVigFinal.Text.Length == 0 || txtResponsableIns.Text.Length == 0 ||
                    txtCedulaRucResponsable.Text.Length == 0 || txtNumeroCuenta.Text.Length == 0 ||
                    txtCodigoProducto.Text.Length == 0 || txtEstablecimiento.Text.Length == 0 ||
                    /*Parametros Adicionales*/
                    txtDireccioninstitucion.Text.Length == 0 || txtCorreoInstitucion.Text.Length == 0 ||
                    txtTelfInstitucion.Text.Length == 0 || ddlCategoriaServ.SelectedValue.Length == 0 ||
                    /*txtBeneficiosInst.Text.Length == 0 ||*/ ddlProvincia.SelectedValue.Length == 0 ||
                    ddlCiudad.SelectedValue.Length == 0 ||
                    /*Parametros Adicionales 2*/
                    txtDescActividad.Text.Length == 0 //|| txtRedesInstitucion.Text.Length == 0
                    || txtDiasAtencion.Text.Length == 0 || txtHorarioAtencion.Text.Length == 0 ||
                    txtActividadEconomica.Text.Length == 0 || txtObservaciones.Text.Length == 0
                    )
                {
                    OKMessageBox1.ShowMessage("Tiene que completar la Información...");
                    return;
                }
            }


            validarImprimirAdendum();
            /*string selectedId = ddlActividadPrinServ.SelectedValue;
            if (selectedId == "0")
            {
                OKMessageBox1.ShowMessage("Pendiente actualización de Datos Actividad Principal...");
                return;
            }*/


            /* validacion para determinar si se ha seleccionado formas de pago*/

            DataTable dtFormaPago = new DataTable();
            DataTable dtMControl = new DataTable();
            if (ddlEstado.SelectedValue != "I")
            {

                dtFormaPago = getDTFormasPagoSelect(lblverificaCambio.Text);
                if (dtFormaPago.Rows.Count < 1)
                {
                    OKMessageBox1.ShowMessage("No ha seleccionado las Formas de Pago ...");
                    return;
                }

                /* validacion para determinar si se ha seleccionado mecanismos de control */


                dtMControl = getDTMetodosControlSelect();
                if (dtMControl.Rows.Count < 1)
                {
                    OKMessageBox1.ShowMessage("No ha seleccionado Mecanismos de Control ...");
                    return;
                }

            }

            //Solicitado por Servicios Electronicos
            //dtMControl = null;
            //DataSet dtDatos = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("Select s.codigo_identificacion from socios s where s.codigo_socio = " + txtSocio.Text, out sError));
            DataSet dtDatos = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql(" select sti.abreviado as codigo_identificacion" +
                                                                                                    " from vimacoop.Pers_Personas s LEFT join VIMACOOP.SIFV_TIPOS_IDENTIFICACIONES sti on sti.CODIGO_TIPO_IDENTIFICACION = s.CODIGO_TIPO_IDENTIFICACION " +
                                                                                                    " where s.codigo_persona = " + txtSocio.Text, out sError));

            if (dtDatos.Tables[0].Rows[0]["codigo_identificacion"].ToString() != "P")
            {
                string ValidaCedla = (new clsValidacion()).ValidaCedulaRUC(txtCedulaRucResponsable.Text, (objGeneral)Session["servidor"], out sMensajeErrorValidaCedula);
                if (sMensajeErrorValidaCedula.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorValidaCedula);
                    return;
                }
            }
            string base64Image = lblLogoHdn.Text;
            if (!string.IsNullOrEmpty(base64Image))
            {
                int indexOfComma = base64Image.IndexOf(',');
                string cleanBase64 = indexOfComma > -1 ? base64Image.Substring(indexOfComma + 1) : base64Image;

                byte[] imageBytes = Convert.FromBase64String(cleanBase64);  // Convierte el string base64 a array de bytes

                using (MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                {
                    ms.Write(imageBytes, 0, imageBytes.Length);
                    Bitmap imagenCapturada = new Bitmap(ms);

                    int tamanoValido = FileUpload1.PostedFile.ContentLength / 1024;
                    int ancho = imagenCapturada.Width;
                    int alto = imagenCapturada.Height;

                    if (ancho > Convert.ToInt32(nuevoAnchoImagen) && alto > Convert.ToInt32(nuevoAltoImagen))
                    {
                        OKMessageBox1.ShowMessage("Dimensiones imagen: Ancho : " + ancho + "- Alto: " + alto + " </br>. Se reducirá la imagen a: " + Convert.ToInt32(nuevoAltoImagen) + "X" + Convert.ToInt32(nuevoAnchoImagen));
                    }

                    using (var imagenRedimension = imagenCapturada)
                    {
                        int nuevoAncho = Convert.ToInt32(nuevoAnchoImagen);
                        int nuevoalto = Convert.ToInt32(nuevoAltoImagen);

                        using (var nuevoBitmap = new System.Drawing.Bitmap(nuevoAncho, nuevoalto))
                        {
                            using (var graf = System.Drawing.Graphics.FromImage(nuevoBitmap))
                            {
                                graf.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                                graf.DrawImage(imagenRedimension, 0, 0, nuevoAncho, nuevoalto);
                            }

                            using (var memoryStreamRedimension = new System.IO.MemoryStream())
                            {
                                nuevoBitmap.Save(memoryStreamRedimension, System.Drawing.Imaging.ImageFormat.Jpeg);
                                byte[] imagenFinalReducida = memoryStreamRedimension.ToArray();

                                image1 = imagenFinalReducida;
                            }
                        }
                    }
                }
            }
            /*
             * CAMBIO EN EL METODO DE GUARDADO
             * 
            if (FileUpload1.HasFile)
            {
                HttpPostedFileBase objArchivoReducido = null;
                using (BinaryReader reader1 = new BinaryReader(FileUpload1.PostedFile.InputStream))
                {
                    //image1 = reader1.ReadBytes(FileUpload1.PostedFile.ContentLength);
                    MemoryStream ms = new MemoryStream(reader1.ReadBytes(FileUpload1.PostedFile.ContentLength));
                    Bitmap imagenCapturada = new Bitmap(ms);
                    int tamanoValido = FileUpload1.PostedFile.ContentLength / 1024;
                    int ancho = imagenCapturada.Width;
                    int alto = imagenCapturada.Height;

                    if (ancho > Convert.ToInt32(nuevoAnchoImagen) && alto > Convert.ToInt32(nuevoAltoImagen))
                    {
                        OKMessageBox1.ShowMessage("Dimensiones imagen: Ancho : " + ancho + "- Alto: " + alto + " </br>. Se reducirá la imagen a: " + Convert.ToInt32(nuevoAltoImagen) + "X" + Convert.ToInt32(nuevoAnchoImagen));
                    }

                    using (var imagenRedimension = System.Drawing.Image.FromStream(FileUpload1.PostedFile.InputStream))
                    {
                        int nuevoAncho = Convert.ToInt32(nuevoAnchoImagen);
                        int nuevoalto = Convert.ToInt32(nuevoAltoImagen);

                        using (var nuevoBitmap = new System.Drawing.Bitmap(nuevoAncho, nuevoalto))
                        {
                            using (var graf = System.Drawing.Graphics.FromImage(nuevoBitmap))
                            {
                                graf.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                                graf.DrawImage(imagenRedimension, 0, 0, nuevoAncho, nuevoalto);
                            }

                            using (var memoryStreamRedimension = new System.IO.MemoryStream())
                            {
                                nuevoBitmap.Save(memoryStreamRedimension, System.Drawing.Imaging.ImageFormat.Jpeg);
                                byte[] imagenFinalReducida = memoryStreamRedimension.ToArray();

                                image1 = imagenFinalReducida;
                            }
                        }
                    }
                }
            }*/

            /////////////   VALIDACIONES POR BERNARDO CUZCO
            ///

            if (ddlEstado.SelectedValue != "I")
            {
                if (lblLogoHdn.Text.Equals(""))
                {
                    OKMessageBox1.ShowMessage("No existe una imagen CARGADA");
                    return;
                }

                string getValidaImagenes = validaFormatoImagenEstablecimiento();
                if (getValidaImagenes.Equals("1"))
                {
                    OKMessageBox1.ShowMessage("Uno de los Formato de Imagenes(png, jpg) no es el adecuado");
                    return;
                }

                if (getValidaImagenes.Equals("2"))
                {
                    //OKMessageBox1.ShowMessage("Debe ingresar entre 3 a 5 imágenes, incluye la imagen por defecto para continuar.. ");
                    //return;
                }
            }



            string sIdCiudad = ddlCiudad.SelectedValue.Substring(4, 2);
            string sFechaConvenio = System.DateTime.Now.ToString("dd/MM/yyyy");
            GuardarElminar("GRABAR", lblCodigoInstitucion.Text, txtNombreInstitucion.Text, txtClaveInstitucion.Text, ddlEstado.SelectedValue,
                           txtFechaVigIni.Text, txtFechaVigFinal.Text, txtResponsableIns.Text, txtCedulaRucResponsable.Text, txtObservaciones.Text,
                           txtNumeroCuenta.Text, txtCodigoProducto.Text, txtSocio.Text, txtEstablecimiento.Text.ToUpper(),
                            /*Parametros Adicionales*/
                            txtDireccioninstitucion.Text, txtCorreoInstitucion.Text,
                            txtTelfInstitucion.Text, ddlCategoriaServ.SelectedValue,
                            txtBeneficiosInst.Text, ddlProvincia.SelectedValue, sIdCiudad,
                            txtUrlInstitucion.Text, txtRedesInstitucion.Text, "P", image1,
                            /*Parametros Adicionales 2
                            txtActividadP.Text,ddlActividadPrinServ.SelectedValue,*/txtActividadCodigo.Text, txtDescActividad.Text, dtFormaPago, dtMControl, txtLatitud.Text, txtLongitud.Text, "N",
                            txtActividadEconomica.Text, ddlRucActivo.SelectedValue,
                            txtfcbk.Text, txttktk.Text, txttwttr.Text, txtinst.Text, txtytb.Text,
                            out sCodigoInsOUT, out sMensaje, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0 && sEtiqueta.Length == 0)
            {
                txtFiltro.Text = txtCedulaRucResponsable.Text;
                lblCodigoInstitucion.Text = sCodigoInsOUT;
                rblTipoBusqueda.SelectedValue = "ID";
                hdnValidar.Value = "F";
                btnBuscar_Click(null, null);

                //GuardaRedesSocialesEstablecimiento(lblCodigoInstitucion.Text, txtfcbk.Text, txttktk.Text, txttwttr.Text, txtinst.Text, txtytb.Text);
                lblRowANT.Text = "0";
                selectInstituciones_Billetera(0);

                /* En caso de que no tenga una sucursal establecida */
                try
                {
                    getSucursales(lblCodigoInstitucion.Text);
                    selectSucursal(0);
                    sCBS_ID_QR = ((Label)grdSucursalesBilletera.Rows[0].FindControl("lblcbs_id_qr")).Text;
                    txtUrlQR = ((Label)grdSucursalesBilletera.Rows[0].FindControl("lburl_qr")).Text;
                    getQR64(txtUrlQR, sCBS_ID_QR, true);

                    //////////////////////////  Agregado por BERNARDO CUZCO  -INICIO        /////////////////////////////////////////////
                    //Guardar imagenes del establecimiento como sucursal

                    string nroEstabSucursal = ((Label)grdSucursalesBilletera.Rows[0].FindControl("lblcbs_codigo")).Text;
                    HttpFileCollection upfiles = Request.Files;

                    string extArchivo = "";
                    string nombreImagen = "";
                    string rutaDav = "";
                    string usrDav = "";
                    string passDav = "";
                    string nombreArchivo = Path.GetFileName(FileUpload3.FileName);

                    log.Info("Ruta Archivo: " + Server.MapPath("~/imagenesComercio/") + nombreArchivo);

                    DataSet dsDav = getRutaDavBilleteraElectronica(codigoDAV, out sPV_Error, out sError);
                    //DataSet dsDav = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select URL, USUARIO, CONTRASENA from tc_credenciales where codigo=102; ", out sError));
                    if (sError.Length == 0)
                    {
                        if (sPV_Error.Length == 0)
                        {
                            foreach (DataRow drDav in dsDav.Tables[0].Rows)
                            {
                                rutaDav = drDav["URL"] != null ? drDav["URL"].ToString() : "";
                                usrDav = drDav["USUARIO"] != null ? drDav["USUARIO"].ToString() : "";
                                passDav = drDav["CONTRASENA"] != null ? drDav["CONTRASENA"].ToString() : "";
                            }
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sPV_Error, "Exception : CREDENCIALES DE REPOSITORIIO DE IMAGENES");
                        return;
                    }

                    for (int i = 0; i < upfiles.Count; i++)
                    {
                        nombreImagen = lblCodigoInstitucion.Text + "_" + tipoEstablecimiento + "_" + nroEstabSucursal + "_" + Convert.ToString(i);

                        if (upfiles.GetKey(i) == "ctl00$MainContent$FileUpload3")
                        {
                            HttpPostedFile hpf = upfiles[i];

                            HttpPostedFile userPostFile = upfiles[i];

                            if (hpf.FileName.Contains("png"))
                                extArchivo = ".png";
                            if (hpf.FileName.Contains("jpeg") || hpf.FileName.Contains("jpg"))
                                extArchivo = ".jpg";

                            if (!extArchivo.Equals(""))
                            {
                                HttpPostedFileBase objArchivoReducido = compresionImagenes(userPostFile);//Reducción de imagenes
                                if (configuraConexcionNextCloudPostedFile(userPostFile, nombreImagen, extArchivo, rutaDav, usrDav, passDav, objArchivoReducido).StatusCode.ToString().ToUpper().Equals("CREATED"))
                                {
                                    GuardarImagenesEstablecimiento(nombreImagen, tipoEstablecimiento, "A", nroEstabSucursal, i + "",
                                                            "1",/*txtQrColocado.Text,*/ txtNroSucursalEstablecimiento.Text, extArchivo, ddlProvinciaSuc.SelectedValue + "", sIdCiudad + "",
                                                            txtSectorRef.Text, lblCodigoInstitucion.Text);
                                }
                            }
                        }
                    }

                    //Agregado por BERNARDO CUZCO  -    FIN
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

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR IMAGENES NEXTCLOUD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR INSTITUCIONES");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                btnCancelarSuc_Click(null, null);
                OKMessageBox1.ShowMessage(sMensaje);

                validarAdendumAGrabar();//Validar 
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR INSTITUCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI + ":" + linea, "Exception : GUARDAR INSTITUCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void validarImprimirAdendum()
    {
        bool cambiosDetectados = false;

        DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT a.CODIGO_FP, a.DESCRIPCION, a.TIPO_BENEFICIO, a.FECHA_DESDE, a.FECHA_HASTA "
                                                                                         + "FROM COOPCREA.CAPTA_BILLELECT_INST_FP_BENEFICIO a "
                                                                                         + "WHERE A.CODIGO_INSTITUCION = " + lblCodigoInstitucion.Text
                                                                                         + "AND A.CODIGO_SUCURSAL = " + lblCodigoSucP.Text
                                                                                         + "AND A.FHASTA > SYSDATE ", out sError));

        /*
        if(ds != null) { 
            /* Llena las formas de pago registradas y sus beneficios 
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                foreach (GridViewRow row in grdFormasPago.Rows)
                {
                    string sCodFP = (row.Cells[0].FindControl("lblIdFP") as Label).Text;
                    if (sCodFP != null && sCodFP == dr["CODIGO_FP"].ToString())
                    {
                        if((row.Cells[0].FindControl("txtBeneficioFp") as TextBox).Text != dr["DESCRIPCION"].ToString() ||
                        (row.Cells[0].FindControl("txtBeneficioFp") as TextBox).Enabled != true ||
                        (row.Cells[0].FindControl("ddlBeneficio") as DropDownList).SelectedValue != dr["TIPO_BENEFICIO"].ToString() ||
                        (row.Cells[0].FindControl("txtBeneficioDesde") as TextBox).Text != Convert.ToDateTime(dr["FECHA_DESDE"]).ToString("dd/MM/yyyy")  ||
                        (row.Cells[0].FindControl("txtBeneficioHasta") as TextBox).Text != Convert.ToDateTime(dr["FECHA_HASTA"]).ToString("dd/MM/yyyy")) 
                        {
                            cambiosDetectados = true;                            
                            break;
                        }
                        string fechaTexto = ((TextBox)row.Cells[0].FindControl("txtBeneficioHasta")).Text;

                    }
                }
            }
        }*/
        if (ds != null && ds.Tables.Count > 0)
        {
            /* Llena las formas de pago registradas y sus beneficios */
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                foreach (GridViewRow row in grdFormasPago.Rows)
                {
                    Label lblIdFP = row.Cells[0].FindControl("lblIdFP") as Label;
                    if (lblIdFP != null && lblIdFP.Text == dr["CODIGO_FP"].ToString())
                    {
                        TextBox txtBeneficioFp = row.Cells[0].FindControl("txtBeneficioFp") as TextBox;
                        DropDownList ddlBeneficio = row.Cells[0].FindControl("ddlBeneficio") as DropDownList;
                        TextBox txtBeneficioDesde = row.Cells[0].FindControl("txtBeneficioDesde") as TextBox;
                        TextBox txtBeneficioHasta = row.Cells[0].FindControl("txtBeneficioHasta") as TextBox;

                        // Verificar que los controles no sean nulos antes de acceder a sus propiedades
                        if (txtBeneficioFp != null && ddlBeneficio != null && txtBeneficioDesde != null && txtBeneficioHasta != null)
                        {
                            string descripcion = dr["DESCRIPCION"] != DBNull.Value ? dr["DESCRIPCION"].ToString() : "";
                            string tipoBeneficio = dr["TIPO_BENEFICIO"] != DBNull.Value ? dr["TIPO_BENEFICIO"].ToString() : "";
                            string fechaDesde = dr["FECHA_DESDE"] != DBNull.Value ? Convert.ToDateTime(dr["FECHA_DESDE"]).ToString("dd/MM/yyyy") : "";
                            string fechaHasta = dr["FECHA_HASTA"] != DBNull.Value ? Convert.ToDateTime(dr["FECHA_HASTA"]).ToString("dd/MM/yyyy") : "";

                            if (txtBeneficioFp.Text != descripcion ||
                                !txtBeneficioFp.Enabled ||
                                ddlBeneficio.SelectedValue != tipoBeneficio ||
                                txtBeneficioDesde.Text != fechaDesde ||
                                txtBeneficioHasta.Text != fechaHasta)
                            {
                                cambiosDetectados = true;
                                break; // Se encontró un cambio, no es necesario seguir comparando
                            }

                            string fechaTexto = txtBeneficioHasta.Text; // Se extrae la fecha después de las validaciones
                        }
                    }
                }
            }
        }
        if (cambiosDetectados)
        {
            btnImprimirAdendum.Enabled = true;
        }
    }

    protected void btnModificar_Click(object sender, EventArgs e)
    {
        modificado = true;
        HttpContext.Current.Session["modificado"] = "T";
        hdnValidar.Value = "T";
        txtModificado.Text = "S";
        enableDisableEditionComercio(true);
    }

    protected void refreshPageInst(string sCodigoIns)
    {
        txtFiltro.Text = sCodigoIns;
        //lblCodigoInstitucion.Text = sCodigoIns;
        rblTipoBusqueda.SelectedValue = "ID";
        btnBuscar_Click(null, null);

        lblRowANT.Text = "0";
        selectInstituciones_Billetera(0);

        /* En caso de que no tenga una sucursal establecida */
        try
        {
            getSucursales(lblCodigoInstitucion.Text);
            selectSucursal(0);
            sCBS_ID_QR = ((Label)grdSucursalesBilletera.Rows[0].FindControl("lblcbs_id_qr")).Text;
            txtUrlQR = ((Label)grdSucursalesBilletera.Rows[0].FindControl("lburl_qr")).Text;
            getQR64(txtUrlQR, sCBS_ID_QR, true);
        }
        catch { }

        btnCancelarSuc_Click(null, null);
    }

    protected void btnGuardarSuc_Click(object sender, EventArgs e)
    {
        string sPVError = "";
        string sError = "";
        string sCodSucursal = "";
        string sCodSucursalOut = "";
        string sTipoSuc = "";
        string extArchivo = "";
        string nombreImagen = "";
        string rutaDav = "";
        string usrDav = "";
        string passDav = "";
        string sIdCiudad = ddlCiudadSuc.SelectedValue.Substring(4, 2);
        try
        {
            if (string.IsNullOrEmpty(lblNombreEstabSuc.Text))
            {
                OKMessageBox1.ShowMessage("Nombre de Sucursal no puede estar vacio");
                return;
            }

            if (lblIsEditSucursal.Text == "S")
            {
                sCodSucursal = lblCodSucursal.Text;
                sTipoSuc = ((Label)grdSucursalesBilletera.Rows[int.Parse(lblTempSuc.Text)].FindControl("lbltipo_suc")).Text;
            }
            else
            {
                sCodSucursal = "-1";
                sTipoSuc = "S";
            }

            if (string.IsNullOrEmpty(txtFechaVigIniSuc.Text) || string.IsNullOrEmpty(txtFechaVigFinalSuc.Text))
            {
                txtFechaVigIniSuc.Text = txtFechaVigIni.Text;
                txtFechaVigFinalSuc.Text = txtFechaVigFinal.Text;
            }

            /////////////   VALIDACIONES POR BERNARDO CUZCO         //////////////////////////
            HttpFileCollection upfilesSuc = Request.Files;
            string getValidaImagenes = validaFormatoImagenSucursal();

            if (getValidaImagenes.Equals("1"))
            {
                OKMessageBox1.ShowMessage("Uno de los Formato de Imagenes(png, jpg) no es el adecuado para sucursal");
                return;
            }
            if (getValidaImagenes.Equals("2"))
            {
                OKMessageBox1.ShowMessage("Debe ingresar entre 3 a 5 imágenes, incluida la por defecto para continuar.. ");
                return;
            }
            /////////////   FIN DE VALIDACIONES POR BERNARDO CUZCO  //////////////////////////

            if ((new clsBilleteraElectronica((objGeneral)Session["servidor"])).GuardarSucBilletera(lblCodigoInstitucion.Text, /*txtNombreInstitucion.Text*/ lblNombreEstabSuc.Text, ddlEstado.SelectedValue, sCodSucursal,
                                                            txtFechaVigIniSuc.Text, txtFechaVigFinalSuc.Text, lblContactoSuc.Text,
                                                            lblDireccionSuc.Text, lblCorreoSuc.Text, lblTelfSuc.Text,
                                                            sTipoSuc, txtNroComercio.Text, lblLatitudSuc.Text, lblLongitudSuc.Text,
                                                            txtQrColocadosDetalle.Text, txtNroSucursalDetalle.Text, Convert.ToInt32(ddlProvinciaSuc.SelectedValue), sIdCiudad, txtSectorRef.Text, txtNumeroCuenta.Text,
                                                            out sCodSucursalOut, out sPVError, out sError))

            {
                if (sPVError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sPVError, "Exception : GUARDAR SUCURSALES");
                    return;
                }


            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "Exception : GUARDAR SUCURSALES");
                return;
            }
            getSucursales(lblCodigoInstitucion.Text);
            if (lblIsEditSucursal.Text == "N")
            {
                for (int i = 0; i < grdSucursalesBilletera.Rows.Count; i++)
                {
                    var cod_tmp = ((Label)grdSucursalesBilletera.Rows[i].FindControl("lblcbs_codigo")).Text;
                    if (cod_tmp == sCodSucursalOut)
                    {
                        sCBS_ID_QR = ((Label)grdSucursalesBilletera.Rows[i].FindControl("lblcbs_id_qr")).Text;
                        txtUrlQR = ((Label)grdSucursalesBilletera.Rows[i].FindControl("lburl_qr")).Text;
                        lblCodSucursal.Text = cod_tmp;
                        getQR64(txtUrlQR, sCBS_ID_QR, true);
                        break;
                    }
                }
            }

            /////////////   VALIDACIONES POR BERNARDO CUZCO   ---INICIO-----       ///////////////////////////////////

            if (sCodSucursalOut.Equals("0"))
            {
                sCodSucursalOut = lblCodSucursal.Text;
            }

            DataSet dsDav = getRutaDavBilleteraElectronica(codigoDAV, out sPV_Error, out sError);
            //DataSet dsDav = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select URL, USUARIO, CONTRASENA from tc_credenciales where codigo=102; ", out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    foreach (DataRow drDav in dsDav.Tables[0].Rows)
                    {
                        rutaDav = drDav["URL"] != null ? drDav["URL"].ToString() : "";
                        usrDav = drDav["USUARIO"] != null ? drDav["USUARIO"].ToString() : "";
                        passDav = drDav["CONTRASENA"] != null ? drDav["CONTRASENA"].ToString() : "";
                    }
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sPVError, "Exception : CREDENCIALES DE REPOSITORIIO DE IMAGENES");
                return;
            }

            OKMessageBox1.ShowMessage("rutaDav: " + rutaDav + "-usrDav: " + usrDav + ",-passDav:" + passDav);

            // Recorre el numero de imagenes y grabar en la base de datos
            for (int i = 0; i < upfilesSuc.Count; i++)
            {
                HttpPostedFileBase objArchivoReducido = null;
                if (upfilesSuc.GetKey(i) == "ctl00$MainContent$FileUploadSucursal")
                {
                    int sucursalCargadas = contadorImagenesSucursal();
                    HttpPostedFile hpf = upfilesSuc[i];
                    if (sucursalCargadas > 0)
                    {
                        sucursalCargadas++;
                    }
                    nombreImagen = lblCodigoInstitucion.Text + "_" + sTipoSuc + "_" + sCodSucursalOut + "_" + Convert.ToString(sucursalCargadas > 0 ? sucursalCargadas : i);

                    HttpPostedFile userPostFile = upfilesSuc[i];

                    if (hpf.FileName.Contains("png"))
                        extArchivo = ".png";
                    if (hpf.FileName.Contains("jpeg") || hpf.FileName.Contains("jpg"))
                        extArchivo = ".jpg";

                    if (!extArchivo.Equals(""))
                    {
                        using (BinaryReader reader1 = new BinaryReader(userPostFile.InputStream))
                        {
                            byte[] imageSuc = new byte[0];
                            imageSuc = reader1.ReadBytes(userPostFile.ContentLength);

                            MemoryStream ms = new MemoryStream(imageSuc);
                            Bitmap imagenCapturada = new Bitmap(ms);
                            int tamanoValido = userPostFile.ContentLength / 1024;
                            int ancho = imagenCapturada.Width;
                            int alto = imagenCapturada.Height;

                            if (ancho > Convert.ToInt32(nuevoAnchoImagen) && alto > Convert.ToInt32(nuevoAltoImagen))
                            {
                                OKMessageBox1.ShowMessage("Dimensiones imagen: Ancho : " + ancho + "- Alto: " + alto + " </br>. Se reducirá la imagen a: " + Convert.ToInt32(nuevoAltoImagen) + "X" + Convert.ToInt32(nuevoAnchoImagen));
                            }
                            objArchivoReducido = compresionImagenes(userPostFile);
                        }
                    }

                    if (!hpf.FileName.ToString().Equals(""))
                    {
                        log.Info("*** INGRESA A SUBIR IMAGEN EN REPOSITORIO DE IMAGENES. ");
                        if (configuraConexcionNextCloudPostedFile(userPostFile, nombreImagen, extArchivo, rutaDav, usrDav, passDav, objArchivoReducido).StatusCode.ToString().ToUpper().Equals("CREATED"))
                        {
                            GuardarImagenesEstablecimiento(nombreImagen, sTipoSuc, "A", sCodSucursalOut, (i + 1) + "",
                                                    txtQrColocadosDetalle.Text, txtNroSucursalDetalle.Text, extArchivo, ddlProvinciaSuc.SelectedValue, sIdCiudad,
                                                    txtSectorRef.Text, lblCodigoInstitucion.Text);
                        }

                    }
                }
            }

            foreach (GridViewRow row in this.grdContactoQr.Rows)
            {
                TextBox txtIdQr = (TextBox)row.FindControl("txtContactoQrId");
                TextBox txtNroContacto = (TextBox)row.FindControl("txtNumeroContacto");
                TextBox txtCorQr = (TextBox)row.FindControl("txtCorreoQr");
                TextBox txtCelQr = (TextBox)row.FindControl("txtCelularQr");

                if (txtNroContacto.Text.Equals(""))
                {
                    txtNroContacto.Text = "1";
                }
                GuardarContactoQr(txtIdQr.Text.ToString(), txtCorQr.Text.ToString(), txtCelQr.Text.ToString(), "A", txtNroContacto.Text, sCodSucursalOut);
            }
            /////////////   VALIDACIONES POR BERNARDO CUZCO   ---FIN-----       ///////////////////////////////////
            OKMessageBox1.ShowMessage("Se ha grabado la informacion registrada");

        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de realizar la consulta btnGuardarSuc_Click. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: BilleteraElectronica");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI + "liena" + linea, "Exception : CONSULTA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
            //OKMessageBox1.ShowMessage(ex.Message, "Exception : GUARDAR SUCURSALES");
        }
    }

    protected void btnGuardarConvenio_Click(object sender, EventArgs e)
    {
        string sPVError = "";
        string sError = "";
        string sCodSucursal = "";
        string sCodSucursalOut = "";
        string sTipoSuc = "";
        try
        {

            string sFechaConvenio = System.DateTime.Now.ToString("dd/MM/yyyy");
            DataTable dtContratos = getDTContratosSelect();
            string sCodUser = ((objUsario)Session["usuarios"]).SCodigoUser;
            if (dtContratos.Rows.Count < 1)
            {
                OKMessageBox1.ShowMessage("Los contratos se encuentran vacios", "Error guardar convenio");
                return;
            }
            if ((new clsBilleteraElectronica((objGeneral)Session["servidor"])).GuardarConvenioBilletera(sFechaConvenio, sCodUser, ((objUsario)Session["usuarios"]).SCodigoRol.ToString(),
                                                                                ((objUsario)Session["usuarios"]).SCodSuc.ToString(), dtContratos, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sPVError, "Exception : GUARDAR CONVENIO123");
                    return;
                }
            }
            else
            {
                string sal = sFechaConvenio + ", " + sCodUser + ", " + ((objUsario)Session["usuarios"]).SCodigoRol.ToString() + ", " +
                                                                                ((objUsario)Session["usuarios"]).SCodSuc.ToString();
                for (int i = 0; i < dtContratos.Rows.Count; i++)
                {
                    sal += i + ": " + dtContratos.Rows[i]["CodInst"].ToString() + ", " + dtContratos.Rows[i]["CodConvenio"].ToString() + "....";
                }
                OKMessageBox1.ShowMessage(sError + ":" + sPVError + " data: " + dtContratos.Rows.Count + " data: " + sal, "Exception : GUARDAR CONVENIO12");
                return;
            }
            OKMessageBox1.ShowMessage("Se ha grabado la el convenio registrado");
            refreshPageInst(txtCedulaRucResponsable.Text);
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de realizar la consulta Convenio click. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: BilleteraElectronica");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI + "Método btnGuardarConvenio", "Exception : CONSULTA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
            //OKMessageBox1.ShowMessage(ex.Message, "Exception : GUARDAR CONVENIO");
        }
    }


    protected void btnEliminarConvenio_Click(object sender, EventArgs e)
    {
        string sPVError = "";
        string sError = "";
        string sCodSucursal = "";
        string sCodSucursalOut = "";
        string sTipoSuc = "";
        try
        {
            string sCodUser = ((objUsario)Session["usuarios"]).SCodigoUser;
            if ((new clsBilleteraElectronica((objGeneral)Session["servidor"])).EliminaConvenioBilletera(lblCodigoInstitucion.Text, sCodUser, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sPVError, "Exception : ELIMINAR CONVENIO");
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "Exception : ELIMINAR CONVENIO");
                return;
            }
            OKMessageBox1.ShowMessage("Se ha eliminado el convenio registrado");
            refreshPageInst(txtCedulaRucResponsable.Text);
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.Message, "Exception : ELIMINAR CONVENIO");
        }
    }


    protected void btnSI1_Click(object sender, EventArgs e)
    {
        string sCodigoInsOUT, sMensaje, sMensajeError, sEtiqueta;

        try
        {
            if (lblCodigoInstitucion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede eliminar debido a que no existe el código de la Institución.");
                return;
            }

            DataSet dtRepLegal = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("update coopcrea.capta_billelect_institucion set estado = 'I' where codigo_institucion = '" + lblCodigoInstitucion.Text + "'", out sError));
            OKMessageBox1.ShowMessage("CONVENIO ELIMINADO.");
            //GuardarElminar("ELIMINAR", lblCodigoInstitucion.Text, txtNombreInstitucion.Text, txtClaveInstitucion.Text, ddlEstado.SelectedValue,
            //               "01/01/1900", "01/01/1900", txtResponsableIns.Text, txtCedulaRucResponsable.Text, txtObservaciones.Text,
            //               txtNumeroCuenta.Text, txtCodigoProducto.Text, txtSocio.Text, txtEstablecimiento.Text,
            //                /*Parametros Adicionales*/
            //                txtDireccioninstitucion.Text, txtCorreoInstitucion.Text,
            //                txtTelfInstitucion.Text, ddlCategoriaServ.SelectedValue,
            //               txtBeneficiosInst.Text, ddlProvincia.SelectedValue, ddlCiudad.SelectedValue,
            //                txtUrlInstitucion.Text, txtRedesInstitucion.Text, "P", new byte[0],
            //                /*Parametros Adicionales 2*/
            //                null, null, null, null, null, null,
            //                out sCodigoInsOUT, out sMensaje, out sMensajeError, out sEtiqueta);
            //if (sMensajeError.Length == 0)
            //{
            //    lblCodigoInstitucion.Text = sCodigoInsOUT;
            //    rblTipoBusqueda.SelectedValue = "T";
            //    btnBuscar_Click(null, null);
            //    Nuevo();
            //    OKMessageBox1.ShowMessage(sMensaje);
            //}
            //else
            //{
            //    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            //    if (sMensajeErrorAUDI.Length == 0)
            //    {
            //        OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
            //        return;
            //    }
            //    else
            //    {
            //        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
            //        return;
            //    }
            //}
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR INSTITUCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR INSTITUCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        if (lblCodigoInstitucion.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No se ha seleccionado institucion");
            return;
        }

        if (ddlEstado.SelectedValue == "I")
        {
            OKMessageBox1.ShowMessage("Comercio Inactivo");
            return;
        }

        SINOMessageBox1.ShowMessage("¿Esta seguro de Elminar la Información?");
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        string sNombre, sID, sPVError;

        try
        {

            DataSet dt = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).CargarDatosCuentas(((objUsario)Session["usuarios"]).SCodigoEmp, "1",
                                                                                                txtSocio.Text, out sNombre, out sID, out sPVError, out sError);
            txtCedulaRucResponsable.Text = sID;
            txtNombreInstitucion.Text = sNombre;

            //Se carga el correo 
            DataSet dtDatosCorreo = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql(" SELECT max(CORREO_ELECTRONICO) CORREO " +
                                                                                                    "FROM VIMACOOP.PERS_CORREOS_ELECTRONICOS " +
                                                                                                    "WHERE PRINCIPAL='1' " +
                                                                                                    "AND ESTADO = '1' " +
                                                                                                    "AND CODIGO_PERSONA = '" + txtSocio.Text + "' ", out sError));
            if (dtDatosCorreo.Tables[0].Rows.Count > 0)
            {
                txtCorreoInstitucion.Text = dtDatosCorreo.Tables[0].Rows[0]["CORREO"].ToString();
            }
            else
            {
                OKMessageBox1.ShowMessage("El socio no registra un correo activo", "Obtener datos socio");
            }

            //Se carga la direccion
            DataSet dtDatosDirec = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql(" SELECT " +
                                                                                                                "CALLE_PRINCIPAL || ' ' || NUMERO_CASA || ' ' || CALLE_SECUNDARIA DIRECCION " +
                                                                                                            "FROM VIMACOOP.PERS_DIRECCIONES " +
                                                                                                            "WHERE  ESTADO = '1' " +
                                                                                                            "AND PRINCIPAL = '1' " +
                                                                                                            "AND CODIGO_PERSONA = '" + txtSocio.Text + "' ", out sError));
            if (dtDatosDirec.Tables[0].Rows.Count > 0)
            {
                txtDireccioninstitucion.Text = dtDatosDirec.Tables[0].Rows[0]["DIRECCION"].ToString();
            }
            else
            {
                OKMessageBox1.ShowMessage("El socio no registra una direccion activo", "Obtener datos socio");
            }

            //Se carga la actividad principal
            //string query = " SELECT b.descripcion, a.CODIGO_ACTIVIDAD FROM VIMACOOP.PERS_FUENTES_INGRESO A LEFT JOIN VIMACOOP.SIFV_ACTIVIDADES_ECONOMICAS B ON A.CODIGO_ACTIVIDAD = B.CODIGO WHERE CODIGO_PERSONA = '" + txtSocio.Text + "' AND ESTADO =1 and A.principal = 1 ";
            string query = " SELECT b.descripcion, a.CODIGO_ACTIVIDAD FROM (select JSON_VALUE(VIMACOOP.F_OBTENER_DATOS_RIESGO('" + txtSocio.Text + "'), '$.codActEconomica') as CODIGO_ACTIVIDAD from dual) A LEFT JOIN VIMACOOP.SIFV_ACTIVIDADES_ECONOMICAS B ON A.CODIGO_ACTIVIDAD = B.CODIGO ";



            DataSet dtDatosActividadPri = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql(query, out sError));
            if (dtDatosActividadPri.Tables[0].Rows.Count > 0)
            {
                txtActividadP.Text = dtDatosActividadPri.Tables[0].Rows[0]["DESCRIPCION"].ToString();
                txtActividadCodigo.Text = dtDatosActividadPri.Tables[0].Rows[0]["CODIGO_ACTIVIDAD"].ToString();
                txtActividadP.Visible = true;
                txtActividadBilletera.Visible = false;
                txtActividadBilletera.Enabled = false;
                txtActividadP.Enabled = false;
            }
            else
            {
                OKMessageBox1.ShowMessage("El socio no registra actividad economica en v4", "Obtener datos socio");
                txtActividadP.Visible = false;
                txtActividadBilletera.Visible = true;
                if (txtActividadBilletera.Text.Equals(""))
                {
                    txtActividadBilletera.Text = "Pendiente Actualización de Datos Actividad Ecónomica";
                    txtActividadBilletera.Enabled = false;
                    enableDisableEditionComercio(false);
                    btnGuardar.Visible = false;
                    btnModificar.Visible = false;
                    btnEliminar.Visible = false;
                    btnImprimirContrato.Visible = false;
                    btnDigitalizar.Visible = false;
                    btnEliminarContrato.Visible = false;
                }
                else
                {
                    txtActividadP.Text = txtActividadBilletera.Text;//Obtenido desde la información de billetera
                    txtActividadP.Enabled = false;
                }

            }

            DataSet dtRepLegal = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select "
                                                                                                   + "p2.NUMERO_IDENTIFICACION as identificacion_natural, "
                                                                                                   + "(select pn.nombres || ' ' || pn.apellido_paterno || ' ' || pn.apellido_materno from VIMACOOP.pers_personas_naturales pn where pn.codigo_persona = p2.codigo_persona) as nombre_natural "
                                                                                                   + "from coopcrea.capta_cuentas_socios cs "
                                                                                                   + "inner join vimacoop.pers_personas p on cs.codigo_socio = p.codigo_persona "
                                                                                                   + "inner join vimacoop.pers_representantes pr on p.codigo_persona = pr.codigo_persona "
                                                                                                   + "inner join vimacoop.pers_personas p2 on p2.codigo_persona = pr.codigo_persona_repres "
                                                                                                   + "where p.codigo_persona = '" + txtSocio.Text + "' and cs.codigo_producto = 1 and pr.codigo_tipo_representante = 1 ", out sError));

            if (dtRepLegal.Tables[0].Rows.Count > 0)
            {
                lblIdentiRepLegal.Visible = true;
                txtIdentiRepLegal.Visible = true;
                lblNomRepLegal.Visible = true;
                txtNomRepLegal.Visible = true;
                txtIdentiRepLegal.Text = dtRepLegal.Tables[0].Rows[0]["identificacion_natural"].ToString();
                txtNomRepLegal.Text = dtRepLegal.Tables[0].Rows[0]["nombre_natural"].ToString();
            }
            //else
            //{
            //    OKMessageBox1.ShowMessage("El socio no registra un representante legal activo", "Obtener datos socio representante legal");
            //}


            DataTable dt2 = new DataTable();
            int idx = 0;
            int indice = 0;
            foreach (DataColumn dc in dt.Tables[0].Columns)
            {
                dt2.Columns.Add(dc.ColumnName);
                if (dc.ToString() == "CODIGO_PRODUCTO") indice = idx;
                idx++;
            };

            foreach (DataRow dr in dt.Tables[0].Rows)
            {
                if (dr[indice].ToString() == "1" || (dr[indice].ToString() == "10"))
                    dt2.ImportRow(dr);
            }

            grdCuentas.DataSource = dt2;
            grdCuentas.DataBind();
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECUPERAR CUENTAS DEL SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECUPERAR CUENTAS DEL SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdCuentas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "select")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdCuentas.Rows[int.Parse(lblRowNumCTA.Text)].BackColor = System.Drawing.Color.White;

                grdCuentas.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblRowNumCTA.Text = rowNum.ToString();

                txtCodigoProducto.Text = ((Label)grdCuentas.Rows[rowNum].FindControl("lblCodigoProductoGRDCTA")).Text;
                txtNumeroCuenta.Text = ((Label)grdCuentas.Rows[rowNum].FindControl("lblNumeroCuentaGRDCTA")).Text;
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR CUENTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR CUENTAS");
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

    protected void selectSucursal(int index)
    {
        try
        {
            div_add_sucursal.Visible = false;

            lblIsEditSucursal.Text = "S";
            int rowNum = index; // int.Parse(e.CommandArgument.ToString());
            grdSucursalesBilletera.Rows[int.Parse(lblTempSuc.Text)].BackColor = System.Drawing.Color.White;
            grdSucursalesBilletera.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
            lblTempSuc.Text = rowNum.ToString();

            lblNombreEstabSuc.Text = ((Label)grdSucursalesBilletera.Rows[rowNum].FindControl("lbNomEstaSucTable")).Text;
            lblDireccionSuc.Text = ((Label)grdSucursalesBilletera.Rows[rowNum].FindControl("lblcbs_direccion")).Text;
            lblCorreoSuc.Text = ((Label)grdSucursalesBilletera.Rows[rowNum].FindControl("lblcbs_correos")).Text;
            lblContactoSuc.Text = ((Label)grdSucursalesBilletera.Rows[rowNum].FindControl("lblcbs_contacto")).Text;
            txtFechaVigIniSuc.Text = ((Label)grdSucursalesBilletera.Rows[rowNum].FindControl("lblcbs_fecha_ini")).Text;
            txtFechaVigFinalSuc.Text = ((Label)grdSucursalesBilletera.Rows[rowNum].FindControl("lblcbs_fecha_fin")).Text;
            lblTelfSuc.Text = ((Label)grdSucursalesBilletera.Rows[rowNum].FindControl("lblcbs_telefono")).Text;

            b64CodigoQR = ((Label)grdSucursalesBilletera.Rows[rowNum].FindControl("lblCodQR")).Text;
            if (string.IsNullOrEmpty(b64CodigoQR)) imgQR.ImageUrl = "data:image/png;base64," + b64CodigoQR;

            lblCodSucursal.Text = ((Label)grdSucursalesBilletera.Rows[rowNum].FindControl("lblcbs_codigo")).Text;
            lblLatitudSuc.Text = ((Label)grdSucursalesBilletera.Rows[rowNum].FindControl("lbLatSucTable")).Text;
            lblLongitudSuc.Text = ((Label)grdSucursalesBilletera.Rows[rowNum].FindControl("lbLongSucTable")).Text;

            div_add_sucursal.Visible = true;
            lblTitleSuc.InnerHtml = "Editar Sucursal";

            var prov = ((Label)grdSucursalesBilletera.Rows[rowNum].FindControl("lblProvinciaSucursal")).Text;
            var lblC = ((Label)grdSucursalesBilletera.Rows[rowNum].FindControl("lblCiudadSucursal")).Text;
            lblC = string.IsNullOrEmpty(lblC) ? "1" : lblC;

            ddlProvinciaSuc.SelectedValue = string.IsNullOrEmpty(prov) ? "1" : prov;
            ddlProvinciaSuc_SelectedIndexChanged(null, null);
            string sidCiudad = "01" + ddlProvinciaSuc.SelectedValue.PadLeft(2, '0') + lblC.PadLeft(2, '0');
            string sIdCiudad = ddlCiudadSuc.SelectedValue.Substring(4, 2);

            ddlCiudadSuc.SelectedValue = sidCiudad;

            var lblReferenciaSector = ((Label)grdSucursalesBilletera.Rows[rowNum].FindControl("lblSectorReferencia")).Text;
            txtSectorRef.Text = lblReferenciaSector.ToString();

            string tipoSucursal = ((Label)grdSucursalesBilletera.Rows[int.Parse(lblTempSuc.Text)].FindControl("lbltipo_suc")).Text;
            if (tipoSucursal.Equals("P"))
            {
                txtNroSucursalEstablecimiento.Text = "1";
                txtNroSucursalDetalle.Text = txtNroSucursalEstablecimiento.Text;
                //txtQrColocadosDetalle.Text = txtQrColocado.Text;
            }
            else
            {
                txtQrColocadosDetalle.Text = ((Label)grdSucursalesBilletera.Rows[rowNum].FindControl("lbNroQrColocadoSucursal")).Text;
                txtNroSucursalDetalle.Text = ((Label)grdSucursalesBilletera.Rows[rowNum].FindControl("lblCantidadSucursal")).Text;
            }

            if (!lblCodigoInstitucion.Text.Equals(""))
            {

                DataSet ds = getDAtaImagenComercio(lblCodSucursal.Text, tipoSucursal, out sPV_Error, out sError);
                string nombreImagenDB = "";
                string extImagenDB = "";
                string rutaDav = "";
                string usrDav = "";
                string passDav = "";

                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {

                        DataSet dsDav = getRutaDavBilleteraElectronica(codigoDAV, out sPV_Error, out sError);
                        if (sError.Length == 0)
                        {
                            if (sPV_Error.Length == 0)
                            {
                                foreach (DataRow drDav in dsDav.Tables[0].Rows)
                                {
                                    rutaDav = drDav["URL"] != null ? drDav["URL"].ToString() : "";
                                    usrDav = drDav["USUARIO"] != null ? drDav["USUARIO"].ToString() : "";
                                    passDav = drDav["CONTRASENA"] != null ? drDav["CONTRASENA"].ToString() : "";
                                }
                            }
                        }

                        int cont = 0;
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow dr in ds.Tables[0].Rows)
                            {
                                nombreImagenDB = dr["nombre_imagen"] != null ? dr["nombre_imagen"].ToString() : "";
                                extImagenDB = dr["extension_imagen"] != null ? dr["extension_imagen"].ToString() : "";

                                if (!extImagenDB.Equals("") && !string.IsNullOrEmpty(extImagenDB))
                                {
                                    getClienteNextCloud(nombreImagenDB, extImagenDB, cont, rutaDav, usrDav, passDav);
                                    System.Threading.Thread.Sleep(1000);

                                }
                                cont++;
                            }
                            txtnroImgRecuperados.Text = cont + "";
                        }
                        else
                        {
                            //OKMessageBox1.ShowMessage("No se puede obtener imagenes almacenadas en el repositorio");
                            ImageSuc1.ImageUrl = "";
                            ImageSuc2.ImageUrl = "";
                            ImageSuc3.ImageUrl = "";
                            ImageSuc4.ImageUrl = "";
                        }
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: IMAGENES_SUCURSALES", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: SUCURSALES");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR SUCURSALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR SUCURSALES");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                getContactoQrSucursal(lblCodSucursal.Text, out sPV_Error, out sError);
            }

        }
        catch (Exception ex)
        {
        }

    }

    protected void grdSucursales_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "select")
        {
            int index = int.Parse(e.CommandArgument.ToString());
            selectSucursal(index);
            ImageSuc1.ImageUrl = "";
            ImageSuc2.ImageUrl = "";
            ImageSuc3.ImageUrl = "";
            ImageSuc4.ImageUrl = "";
        }
    }

    protected void getSucursales(string sCodInst)
    {
        try
        {
            //DataSet ds = (new clsBilleteraElectronica((objGeneral)Session["servidor"])).BusquedaSucBilletera(sCodInst, out sPV_Error, out sError);
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select a.*, b.NOMBRE_INSTITUCION, ( select LISTAGG(a.correo, ';') WITHIN GROUP (ORDER BY a.correo) "
            + " from coopcrea.CAPTA_BILLELECT_CORREOS a "
            + "  where a.activo = 'S') correos_notificacion "
            + "      from COOPCREA.CAPTA_BILLELECT_SUCURSAL a "
            + "      JOIN COOPCREA.CAPTA_BILLELECT_INSTITUCION b ON a.CODIGO_INSTITUCION = b.CODIGO_INSTITUCION "
            + "      WHERE a.codigo_institucion = " + sCodInst + " and "
            + "      a.cbs_estado = 'A' "
            + "      ORDER BY a.CBS_CODIGO", out sError));
            if (sError.Length == 0)
            {
                grdSucursalesBilletera.DataSource = ds.Tables[0];
                grdSucursalesBilletera.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR SUCURSALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR SUCURSALES");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR SUCURSALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR SUCURSALES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private DataTable getProvincias(out string sMensajeError, out string sEtiqueta)
    {
        string sError;
        sEtiqueta = "";
        sMensajeError = "";
        DataTable dtProvincia = new DataTable();

        dtProvincia.Columns.Add("Id");
        dtProvincia.Columns.Add("Descripcion");

        try
        {
            //DataSet ds = (new clsBilleteraElectronica((objGeneral)Session["servidor"])).GetProvincias(1, null, out sError);
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql(" select codigo_pais,codigo_provincia,descripcion "
                                                                                              + " from coopcrea.sifv_provincia "
                                                                                              + " where codigo_pais = 1 ", out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    //Session["respuestaEntidades"] = ds;
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        DataRow row = dtProvincia.NewRow();
                        row["Id"] = ds.Tables[0].Rows[i]["CODIGO_PROVINCIA"].ToString();
                        row["Descripcion"] = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString();
                        dtProvincia.Rows.Add(row);
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeError = "No existe provincias parametrizadas";
                }
                return dtProvincia;
            }
            else
            {
                sEtiqueta = "MENSAJE BD : CREDENCIALES";
                sMensajeError = sError;
                return null;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Billetera Electrónica.");

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
            return null;
        }
    }

    private DataTable getCiudad(string sProvincia, out string sMensajeError, out string sEtiqueta)
    {
        string sError;
        sEtiqueta = "";
        sMensajeError = "";
        DataTable dtCiudad = new DataTable();

        dtCiudad.Columns.Add("Id");
        dtCiudad.Columns.Add("Descripcion");
        try
        {
            //DataSet ds = (new clsBilleteraElectronica((objGeneral)Session["servidor"])).GetCuidad(1, sProvincia, null, out sError);
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql(" select codigo_pais,codigo_provincia,codigo_ciudad,descripcion "
                                                                                              + " from coopcrea.sifv_ciudades "
                                                                                              + " where codigo_pais = 1 and codigo_Provincia=" + sProvincia, out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    //Session["respuestaEntidades"] = ds;
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        DataRow row = dtCiudad.NewRow();
                        var idPais = ds.Tables[0].Rows[i]["CODIGO_PAIS"].ToString().PadLeft(2, '0');
                        var idProv = ds.Tables[0].Rows[i]["CODIGO_PROVINCIA"].ToString().PadLeft(2, '0');
                        var idCiudad = ds.Tables[0].Rows[i]["CODIGO_CIUDAD"].ToString().PadLeft(2, '0');
                        row["Id"] = idPais + idProv + idCiudad;
                        row["Descripcion"] = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString();
                        dtCiudad.Rows.Add(row);
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeError = "No existe ciudades parametrizadas";
                }
                return dtCiudad;
            }
            else
            {
                sEtiqueta = "MENSAJE BD : CREDENCIALES";
                sMensajeError = sError;
                return null;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Billetera Electrónica.");

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
            return null;
        }
    }

    protected void ddlProvincia_SelectedIndexChanged(object sender, EventArgs e)
    {
        var sIdProvincia = ddlProvincia.SelectedValue;

        string sMensajeError, sEtiqueta;
        DataTable respuesta = getCiudad(sIdProvincia, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            return;
        }
        else
        {
            ddlCiudad.DataSource = respuesta;
            ddlCiudad.DataValueField = "Id";
            ddlCiudad.DataTextField = "Descripcion";
            ddlCiudad.DataBind();
        }
    }

    private DataTable getCategoriaServicios(out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;
        sEtiqueta = "";
        sMensajeError = "";

        DataTable dtCatServicio = new DataTable();

        dtCatServicio.Columns.Add("Id");
        dtCatServicio.Columns.Add("Descripcion");

        try
        {
            //DataSet ds = (new clsBilleteraElectronica((objGeneral)Session["servidor"])).GetCategoriaServicios(out sError);
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select codigo_cat, descripcion from COOPCREA.capta_billelect_categoria ", out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    //Session["respuestaEntidades"] = ds;
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        DataRow row = dtCatServicio.NewRow();
                        row["Id"] = ds.Tables[0].Rows[i]["CODIGO_CAT"].ToString();
                        row["Descripcion"] = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString();
                        dtCatServicio.Rows.Add(row);
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeError = "No existe categorias parametrizadas";
                }
                return dtCatServicio;
            }
            else
            {
                sEtiqueta = "MENSAJE BD : CREDENCIALES";
                sMensajeError = sError;
                return null;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Billetera Electrónica.");

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
            return null;
        }
    }

    private DataTable getActividaPrincipalServicios(out string sMensajeError, out string sEtiqueta)
    {
        string sError;
        sEtiqueta = "";
        sMensajeError = "";
        DataTable dtCatServicio = new DataTable();
        dtCatServicio.Columns.Add("Id");
        dtCatServicio.Columns.Add("Descripcion");
        try
        {
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select CODIGO, DESCRIPCION from VIMACOOP.SIFV_ACTIVIDADES_ECONOMICAS ", out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        DataRow row = dtCatServicio.NewRow();
                        row["Id"] = ds.Tables[0].Rows[i]["CODIGO"].ToString();
                        row["Descripcion"] = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString();
                        dtCatServicio.Rows.Add(row);
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeError = "No existe actividades parametrizadas";
                }
                return dtCatServicio;
            }
            else
            {
                sEtiqueta = "MENSAJE BD : CREDENCIALES";
                sMensajeError = sError;
                return null;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();
            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Billetera Electrónica.");
            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
            return null;
        }
    }



    private DataTable getFormasPagoComercio(out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            //DataSet ds = (new clsBilleteraElectronica((objGeneral)Session["servidor"])).GetFPComercios(out sError);
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select id, nombre from COOPCREA.CAPTA_BILLELECT_FP ", out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    return ds.Tables[0];
                }
                else
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeError = "No existe formas de pago parametrizadas";
                    return null;
                }
            }
            else
            {
                sEtiqueta = "MENSAJE BD : CREDENCIALES";
                sMensajeError = sError;
                return null;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Billetera Electrónica.");

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
            return null;
        }
    }

    private DataSet getDataAdicionalComercio(string sCodInst, string sCodSuc, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsBilleteraElectronica((objGeneral)Session["servidor"])).BUsquedaInsBilleteraDataAddicional(sCodInst, sCodSuc, out sPVError, out sError);
            if (sError.Length == 0 && sPVError.Length == 0)
            {
                return ds;
            }
            else
            {
                sEtiqueta = "MENSAJE BD : CREDENCIALES";
                sMensajeError = sError;
                return null;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información adicional sucursal. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Billetera Electrónica.");

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
            return null;
        }
    }

    private DataTable getMecanismoControlComercio(out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            //DataSet ds = (new clsBilleteraElectronica((objGeneral)Session["servidor"])).GetMCComercios(out sError);
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select id, descripcion from COOPCREA.CAPTA_BILLELECT_MCONTROL ", out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    return ds.Tables[0];
                }
                else
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeError = "No existe Mecanismo de Control parametrizados";
                    return null;
                }
            }
            else
            {
                sEtiqueta = "MENSAJE BD : CREDENCIALES";
                sMensajeError = sError;
                return null;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Billetera Electrónica.");

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
            return null;
        }
    }
    private DataTable GetTipoConvenioComercios(out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            //DataSet ds = (new clsBilleteraElectronica((objGeneral)Session["servidor"])).GetConveniosComercios(out sError);
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select id, descripcion from coopcrea.CAPTA_BILLELECT_TIPO_CONV ", out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    return ds.Tables[0];
                }
                else
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeError = "No existe Convenios parametrizados";
                    return null;
                }
            }
            else
            {
                sEtiqueta = "MENSAJE BD : CREDENCIALES";
                sMensajeError = sError;
                return null;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Billetera Electrónica.");

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
            return null;
        }
    }
    protected void btnExportar_Click(object sender, EventArgs e)
    {
        string path = @"c:\ComercioElectronico\";
        string cab = "", field1 = "", nomArchivo = "", rutacompleta = "";

        DataSet ds = (new clsBilleteraElectronica((objGeneral)Session["servidor"])).DatosReporteComercios(out sPV_Error, out sError);
        if (sError.Length == 0 && sPV_Error.Length == 0)
        {
            if (ds.Tables["Table1"].Rows.Count > 0)
            {
                Directory.CreateDirectory(path);
                StreamWriter objWrite = null;

                nomArchivo = "COMERCIOS_" + System.DateTime.Now.ToString("dd_MM_yyyy") + ".csv";
                rutacompleta = path + nomArchivo;
                objWrite = new StreamWriter(rutacompleta);

                // iNGRESA LOS DATOS DE LA CABECERA
                foreach (DataRow dr in ds.Tables["Table"].Rows)
                {
                    field1 = "";
                    foreach (DataColumn dc in ds.Tables["Table"].Columns)
                    {
                        field1 += (dr[dc].ToString() + ";");
                    }
                    var lenField = field1.Length;
                    if (lenField > 0) lenField -= 1;
                    objWrite.WriteLine(field1.Substring(0, lenField));
                }

                // INGRESA DETALLE
                foreach (DataRow dr in ds.Tables["Table1"].Rows)
                {
                    field1 = "";
                    foreach (DataColumn dc in ds.Tables["Table1"].Columns)
                    {
                        field1 += (dr[dc].ToString() + ";");
                    }
                    var lenField = field1.Length;
                    if (lenField > 0) lenField -= 1;
                    objWrite.WriteLine(field1.Substring(0, lenField));
                }

                objWrite.Close();
                Response.Redirect("~/printxls.aspx?archivo=" + path + "\\" + nomArchivo);
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Error al intentar generar reporte", "ERROR : EXPORTAR DATOS");
        }
    }

    protected void Check_ClickedFP(Object sender, EventArgs e)
    {
        foreach (GridViewRow row in grdFormasPago.Rows)
        {
            if (row.RowType == DataControlRowType.DataRow)
            {
                CheckBox chkRow = (row.Cells[0].FindControl("cbxSelectFP") as CheckBox);
                if (chkRow.Checked)
                {
                    (row.Cells[0].FindControl("txtBeneficioFp") as TextBox).Enabled = true;
                    (row.Cells[0].FindControl("ddlBeneficio") as DropDownList).Enabled = true;
                    (row.Cells[0].FindControl("ddlBeneficio") as DropDownList).Visible = true;
                    (row.Cells[0].FindControl("lblTipoBenef") as Label).Visible = true;
                    (row.Cells[0].FindControl("lblDesdeF") as Label).Visible = true;
                    (row.Cells[0].FindControl("txtBeneficioDesde") as TextBox).Visible = true;
                    (row.Cells[0].FindControl("imgPopupBenDesd") as ImageButton).Visible = true;
                    (row.Cells[0].FindControl("lblHastaF") as Label).Visible = true;
                    (row.Cells[0].FindControl("txtBeneficioHasta") as TextBox).Visible = true;
                    (row.Cells[0].FindControl("imgPopupBenHasta") as ImageButton).Visible = true;
                    (row.Cells[0].FindControl("txtBeneficioDesde") as TextBox).Text = System.DateTime.Now.ToString("dd/MM/yyyy");
                    (row.Cells[0].FindControl("txtBeneficioHasta") as TextBox).Text = System.DateTime.Now.ToString("dd/MM/yyyy");
                }
                else
                {
                    (row.Cells[0].FindControl("txtBeneficioFp") as TextBox).Enabled = false;
                    (row.Cells[0].FindControl("txtBeneficioFp") as TextBox).Text = "";
                    (row.Cells[0].FindControl("ddlBeneficio") as DropDownList).Enabled = false;
                    (row.Cells[0].FindControl("ddlBeneficio") as DropDownList).Visible = false;
                    (row.Cells[0].FindControl("lblTipoBenef") as Label).Visible = false;
                    (row.Cells[0].FindControl("lblDesdeF") as Label).Visible = false;
                    (row.Cells[0].FindControl("txtBeneficioDesde") as TextBox).Visible = false;
                    (row.Cells[0].FindControl("imgPopupBenDesd") as ImageButton).Visible = false;
                    (row.Cells[0].FindControl("lblHastaF") as Label).Visible = false;
                    (row.Cells[0].FindControl("txtBeneficioHasta") as TextBox).Visible = false;
                    (row.Cells[0].FindControl("imgPopupBenHasta") as ImageButton).Visible = false;
                }
            }
        }
    }

    protected DataTable getDTFormasPagoSelect(string verificaCambio)
    {
        DataTable dtFP = new DataTable();

        dtFP.Columns.Add("CodInst");
        dtFP.Columns.Add("CodSuc");
        dtFP.Columns.Add("CodFP");
        dtFP.Columns.Add("Beneficio");
        dtFP.Columns.Add("TipoBeneficio");
        dtFP.Columns.Add("FechaDesde");
        dtFP.Columns.Add("FechaHasta");
        dtFP.Columns.Add("VerificaCambio");



        foreach (GridViewRow row in grdFormasPago.Rows)
        {
            if (row.RowType == DataControlRowType.DataRow)
            {
                CheckBox chkRow = (row.Cells[0].FindControl("cbxSelectFP") as CheckBox);
                if (chkRow.Checked)
                {
                    DataRow rowFP = dtFP.NewRow();
                    rowFP["CodInst"] = lblCodigoInstitucion.Text;
                    rowFP["CodSuc"] = lblCodigoSucP.Text;
                    rowFP["CodFP"] = (row.Cells[0].FindControl("lblIdFP") as Label).Text;
                    rowFP["Beneficio"] = (row.Cells[0].FindControl("txtBeneficioFp") as TextBox).Text;
                    rowFP["TipoBeneficio"] = (row.Cells[0].FindControl("ddlBeneficio") as DropDownList).SelectedValue;
                    rowFP["FechaDesde"] = (row.Cells[0].FindControl("txtBeneficioDesde") as TextBox).Text;
                    rowFP["FechaHasta"] = (row.Cells[0].FindControl("txtBeneficioHasta") as TextBox).Text;
                    rowFP["VerificaCambio"] = verificaCambio;

                    dtFP.Rows.Add(rowFP);
                }
            }
        }
        return dtFP;
    }

    protected string getMetodosControlSelect()
    {
        string resp = "";
        foreach (GridViewRow row in grdMetodoControlComercio.Rows)
        {
            if (row.RowType == DataControlRowType.DataRow)
            {
                CheckBox chkRow = (row.Cells[0].FindControl("cbxSelectMC") as CheckBox);
                if (chkRow.Checked)
                {
                    string txt = (row.Cells[0].FindControl("lblDescMC") as Label).Text;
                    if (txt.Contains("Super")) txt = "la " + txt;
                    resp += txt + " y ";
                }
            }
        }
        if (resp.Length > 3) resp = resp.Substring(0, resp.Length - 3);
        return resp;
    }

    protected DataTable getDTMetodosControlSelect()
    {
        DataTable dtMC = new DataTable();

        dtMC.Columns.Add("CodInst");
        dtMC.Columns.Add("CodMC");

        DataRow rowMC = dtMC.NewRow();
        rowMC["CodInst"] = lblCodigoInstitucion.Text;
        rowMC["CodMC"] = txtIdentiRepLegal.Text.Equals("") ? "3" : "1";
        dtMC.Rows.Add(rowMC);

        /*foreach (GridViewRow row in grdMetodoControlComercio.Rows)
        {
            if (row.RowType == DataControlRowType.DataRow)
            {
                CheckBox chkRow = (row.Cells[0].FindControl("cbxSelectMC") as CheckBox);
                if (chkRow.Checked)
                {
                    DataRow rowMC = dtMC.NewRow();
					rowMC["CodInst"] = lblCodigoInstitucion.Text;
					rowMC["CodMC"] = txtIdentiRepLegal.Text.Equals("") ? "3" : "1";
                    //rowMC["CodMC"] = (row.Cells[0].FindControl("lblIdMC") as Label).Text;
                    dtMC.Rows.Add(rowMC);
                }
            }
        }*/
        return dtMC;
    }

    protected string getContratosSelect()
    {
        string resp = "";
        foreach (GridViewRow row in grdTipoContrato.Rows)
        {
            if (row.RowType == DataControlRowType.DataRow)
            {
                CheckBox chkRow = (row.Cells[0].FindControl("cbxSelectTipoContrato") as CheckBox);
                if (chkRow.Checked)
                {
                    string txt = (row.Cells[0].FindControl("lblIdTipoContrato") as Label).Text;
                    resp += txt + ",";
                }
            }
        }
        if (resp.Length > 0) resp = resp.Substring(0, resp.Length - 1);
        return resp;
    }

    protected DataTable getDTContratosSelect()
    {
        DataTable dtContratos = new DataTable();

        dtContratos.Columns.Add("CodInst");
        dtContratos.Columns.Add("CodConvenio");

        foreach (GridViewRow row in grdTipoContrato.Rows)
        {
            if (row.RowType == DataControlRowType.DataRow)
            {
                CheckBox chkRow = (row.Cells[0].FindControl("cbxSelectTipoContrato") as CheckBox);
                if (chkRow.Checked)
                {
                    DataRow rowMC = dtContratos.NewRow();
                    rowMC["CodInst"] = lblCodigoInstitucion.Text;
                    rowMC["CodConvenio"] = (row.Cells[0].FindControl("lblIdTipoContrato") as Label).Text;
                    dtContratos.Rows.Add(rowMC);
                }
            }
        }
        return dtContratos;
    }

    protected void btnDigitalizarConvenio(object sender, EventArgs e)
    {
        string sPV_Error, sNombreArchivo, sNumeroImagenOut, sMensajeError, sEtiqueta;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            if (lblCodigoInstitucion.Text.Length != 0 || lblCodigoInstitucion.Text.Length != 0)
            {
                string sActiva = "", sElimina = "";
                if (lblCodigoInstitucion.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede cargar la documentación porque no existe el código del comercio.");
                    return;
                }

                if (ddlEstado.SelectedValue == "I" || ddlEstado.SelectedValue == "R")//cmbEstado.SelectedValue == "L" || 
                    sActiva = "I";
                else
                    sActiva = "A";


                if (ddlEstado.SelectedValue == "A" || ddlEstado.SelectedValue == "R")
                    sElimina = "N"; //--S = Puede Eliminar los documentos N = No puede eliminar
                else
                    sElimina = "S";

                IframeDOCUFIN.Attributes["src"] = null;
                IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + "MANT_COMERCIOS" +
                    "&SUBCODIGO=" + "CONT_BILL_ELEC" + "&CODIGO_SOCIO=" + txtSocio.Text + "&NUMERO_OPERACION=" + lblCodigoInstitucion.Text + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + "0" + "&ELIMINA=" + sElimina;
                ModalPopupExtender_DOCUFIN.Show();
            }
            else
            {
                OKMessageBox1.ShowMessage("No se puede cargar la documentación porque no existe el código del comercio.");
            }

            /*
            if (FileUpload4.HasFile)
            {
                using (BinaryReader reader1 = new BinaryReader(FileUpload4.PostedFile.InputStream))
                {
                    byte[] sDocumento = reader1.ReadBytes(FileUpload4.PostedFile.ContentLength);

                    var authToken = ((objUsario)Session["usuarios"]).AuthTokenMicros;
                    var respuestaApi = clsApiDocumentologia.CargarArchivo(authToken, sDocumento, FileUpload4.PostedFile.FileName, FileUpload4.PostedFile.ContentType);

                    if (respuestaApi.codigo != 0)
                    {
                        OKMessageBox1.ShowMessage(respuestaApi.mensaje, "API Documentologia");
                        return;
                    }

                    sNombreArchivo = FileUpload4.FileName + "||" + respuestaApi.resultado.idFile;

                    if ((new clsDocumentologia((objGeneral)Session["servidor"])).GuardarDocumentos("MANT_COMERCIOS", "CONT_BILL_ELEC",
                                                                             "42", "202", txtSocio.Text, "1",
                                                                             Encoding.UTF8.GetBytes(sNombreArchivo), ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                             sNombreArchivo, "GRABAR", txtFechaVigFinal.Text, "Billetera movil", "1", "0", out sNumeroImagenOut,
                                                                             out sPV_Error, out sError))
                    {
                        if (sPV_Error.Length > 0 || sError.Length > 0)
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sPV_Error, sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, sPV_Error);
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
                            OKMessageBox1.ShowMessage("Se ha digitalizado el archivo", "Digitalización");
                        }
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sPV_Error, sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, sPV_Error);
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
                OKMessageBox1.ShowMessage("No existe archivo cargado");
            }*/
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.Message, "Error en Digitalización del Convenio");
        }


    }

    protected void btnConfirmaGenerarContrato(object sender, EventArgs e)
    {
        if (lblTieneContrato.Text == "1")
        {
            string mod = (string)HttpContext.Current.Session["modificado"];
            SINOMessageBox2.ShowMessage("¿Esta seguro de Imprimir contrato? XXXXXX");
            if (txtModificado.Text == "S")
            {
                bt_Imprimir_Adendum();
            }
            else
            {
                bt_Imprimir_Contrato();
            }

        }
        else
        {
            //Validaciones
            if (ddlEstado.SelectedValue == "I")
            {
                OKMessageBox1.ShowMessage("No se puede generar contrato de un comercio inactivo");
                return;
            }

            if (lblCodigoInstitucion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado una institución para generar contrato");
                return;
            }

            if (getContratosSelect().Length == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado almenos un tipo de contrato para generar");
                return;
            }

            SINOMessageBox2.ShowMessage("¿Esta seguro de Generar contrato? luego de esto no se podrá modificar");
        }
    }

    protected void btnImprimirAdendum1(object sender, EventArgs e)
    {
        bt_Imprimir_Adendum();
    }

    protected void btnConfirmaEliminarContrato(object sender, EventArgs e)
    {
        if (ddlEstado.SelectedValue == "I")
        {
            OKMessageBox1.ShowMessage("Comercio Inactivo");
            return;
        }
        SINOMessageBox3.ShowMessage("¿Esta seguro de Eliminar contrato?");
    }

    public class PDFFooter : PdfPageEventHelper
    {
        // This is the contentbyte object of the writer
        PdfContentByte cb;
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
        private iTextSharp.text.Font _HeaderFont;
        public iTextSharp.text.Font HeaderFont
        {
            get { return _HeaderFont; }
            set { _HeaderFont = value; }
        }
        private iTextSharp.text.Font _FooterFont;
        public iTextSharp.text.Font FooterFont
        {
            get { return _FooterFont; }
            set { _FooterFont = value; }
        }

        #endregion

        // write on top of document
        public override void OnOpenDocument(PdfWriter writer, Document document)
        {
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
            iTextSharp.text.Rectangle pageSize = Doc.PageSize;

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
            r2d2 r = new r2d2();

            base.OnEndPage(writer, Doc);
            int pageN = writer.PageNumber;
            String text = "Pagina " + pageN + " de ";
            float len = bf.GetWidthPoint(text, 8);
            iTextSharp.text.Rectangle pageSize = Doc.PageSize;
            cb.SetRGBColorFill(100, 100, 100);
            cb.BeginText();
            cb.SetFontAndSize(bf, 8);
            cb.SetTextMatrix(pageSize.GetRight(100), pageSize.GetBottom(30));
            cb.ShowText(text);
            cb.EndText();
            cb.AddTemplate(template, pageSize.GetRight(100) + len, pageSize.GetBottom(30));

            ///   PARA IMAGEN EN CABECERA
            iTextSharp.text.Rectangle page = Doc.PageSize;
            // Step 2 - create two column table;
            PdfPTable head = new PdfPTable(1);
            head.TotalWidth = page.Width / 8;

            // add header image; PdfPCell() overload sizes image to fit cell
            //PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\CreaLogo.png"), true);
            //PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(@"C:\server\financiero\imagenes\CredLogo.png"), true);
            //imghead.HorizontalAlignment = Element.ALIGN_RIGHT;
            //imghead.Border = Rectangle.NO_BORDER;
            //head.AddCell(imghead);

            head.WriteSelectedRows(0, -1, page.Width / 8, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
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




    protected void bt_Imprimir_Contrato()
    {
        string tipoControl = "";
        DataTable dtMControl = new DataTable();
        dtMControl = getDTMetodosControlSelect();//grdMetodoControlComercio


        string sPVError, sError;
        string usuarioCargo = "";
        string nombreCargo = "";
        string nombreUsrCreaConvenio = "";
        string tipoSocio = "";
        string textoComparecen = "";
        string ciudadContrato = "";
        string textoLiteralcClausulaSexta = "";

        DataSet datosUsuarioConvenio = (new clsBilleteraElectronica((objGeneral)Session["servidor"])).ObtenerDatosDelSocio(lblCodigoInstitucion.Text, out sError);
        if (sError.Length == 0)
        {
            foreach (DataRow drDav in datosUsuarioConvenio.Tables[0].Rows)
            {
                nombreCargo = drDav["NOMBRE_CARGO"] != null ? drDav["NOMBRE_CARGO"].ToString() : "";
                usuarioCargo = drDav["USUARIO_CARGO"] != null ? drDav["USUARIO_CARGO"].ToString() : "";
                nombreUsrCreaConvenio = drDav["NOMBRE_USR_CREA_CONVENIO"] != null ? drDav["NOMBRE_USR_CREA_CONVENIO"].ToString() : "";
            }
        }

        DataSet datoTipoSocio = (new clsBilleteraElectronica((objGeneral)Session["servidor"])).obtenerTipoSocioJuridicoNatural(txtCedulaRucResponsable.Text, out sPVError, out sError);
        if (sError.Length == 0)
        {
            foreach (DataRow drDav in datoTipoSocio.Tables[0].Rows)
            {
                tipoSocio = drDav["CODIGO_TIPO_PERSONA"] != null ? drDav["CODIGO_TIPO_PERSONA"].ToString() : "";

            }
        }

        DataSet datoCiudadContrato = (new clsBilleteraElectronica((objGeneral)Session["servidor"])).obtenerCiudadContrato(((objUsario)Session["usuarios"]).SCodSuc, out sPVError, out sError);
        if (sError.Length == 0)
        {
            foreach (DataRow drDav in datoCiudadContrato.Tables[0].Rows)
            {
                ciudadContrato = drDav["CIUDAD"] != null ? drDav["CIUDAD"].ToString() : "";

            }
        }

        if (dtMControl.Rows.Count > 0)
        {
            //ruc = "SI";
            foreach (DataRow dr in dtMControl.Rows)
            {
                tipoControl = dr["CodMC"] != null ? dr["CodMC"].ToString().ToUpper() : "";
                tipoControl = tipoControl + ";";
            }
        }

        string cantBeneficio = "";
        DataTable dtMFormaPago = new DataTable();
        dtMFormaPago = getDTFormasPagoSelect("NO");
        if (dtMFormaPago.Rows.Count > 0)
        {
            //ruc = "SI";
            foreach (DataRow dr in dtMFormaPago.Rows)
            {
                cantBeneficio = dr["Beneficio"] != null ? dr["Beneficio"].ToString().ToUpper() : "";
                cantBeneficio = cantBeneficio + "";
            }
        }

        CultureInfo _culture = new CultureInfo("es-EC");
        //DateTime fechaActual = DateTime.Now;
        DateTime fechaActual = Convert.ToDateTime(Convert.ToDateTime(lblFechaContrato.Text).ToString("dd/MM/yyyy"));

        // Construir la ruta del archivo 
        string fic = @"C:\ComercioElectronico\Convenio_" + lblCodigoInstitucion.Text + "_" + txtSocio.Text + ".pdf";

        //********INICIO PDF*******
        StringWriter sw = new StringWriter();
        string html = sw.ToString();

        iTextSharp.text.Document Doc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4);
        Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
        Doc.SetMargins(40.0f, 40.0f, 50.0f, 50f);
        iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total

        //PDFFooter pdf = new PDFFooter();
        FileStream stream = new FileStream(fic, FileMode.Create);
        PdfWriter writer = PdfWriter.GetInstance(Doc, stream);
        writer.PageEvent = new PDFFooter();// { sRutaEncabezado = @"Images\logo.png" };
        Doc.Open();

        /////**************FUENTES***************************
        //iTextSharp.text.Font letraNormal =  FontFactory.GetFont(FontFactory.TIMES, 11, iTextSharp.text.Font.NORMAL);
        //iTextSharp.text.Font letraTitulo = FontFactory.GetFont(FontFactory.TIMES, 11, iTextSharp.text.Font.BOLD);
        iTextSharp.text.Font letraNormal = FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.NORMAL);
        iTextSharp.text.Font letraTitulo = FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.BOLD);
        iTextSharp.text.Font letraNegrita = FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.BOLD);

        Chunk c1 = new Chunk
        ("\nCONVENIO INTERINSTITUCIONAL ENTRE LA COOPERATIVA DE AHORRO Y CRÉDITO CREA LTDA Y " + txtEstablecimiento.Text.ToUpper(), letraTitulo);
        iTextSharp.text.Paragraph p1 = new iTextSharp.text.Paragraph();
        p1.Alignment = Element.ALIGN_CENTER;
        p1.Font.IsBold();
        p1.Add(c1);
        Doc.Add(p1);

        string sCedResponsableTmp = txtCedulaResponsableInstitucion.Text;
        if (sCedResponsableTmp == null || sCedResponsableTmp == "") sCedResponsableTmp = txtCedulaRucResponsable.Text;

        string sNomResponsableTmp = txtResponsableInstitucion.Text;
        if (sNomResponsableTmp == null || sNomResponsableTmp == "") sNomResponsableTmp = txtNombreInstitucion.Text;

        Chunk c1a = null;

        if (tipoSocio.Equals("1"))//PERSONA NATURAL
        {
            c1a = new Chunk("CO-JUR-025 V001\n\n", letraTitulo);
            textoComparecen = ", conforme se desprende del documento adjunto,  en adelante el “ESTABLECIMIENTO”. \n";
            txtNomRepLegal.Text = sNomResponsableTmp;
            textoLiteralcClausulaSexta = "c. Por el incumplimiento de las obligaciones establecidas en el presente convenio; aquello, sin perjuicio de las acciones legales derivadas del incumplimiento que se puedan generar.\n";
        }
        else //PERSONERIA JURIDICO
        {
            c1a = new Chunk("CO-JUR-026 V001\n\n", letraTitulo);
            textoComparecen = ", en calidad de Representante Legal del establecimiento " + txtEstablecimiento.Text + " registrado bajo el RUC Nro. " + txtCedulaRucResponsable.Text +
            ", conforme se desprende del documento adjunto,  en adelante el “ESTABLECIMIENTO”. \n";
            textoLiteralcClausulaSexta = "c. Por el incumplimiento de las obligaciones establecidas en el presente convenio; aquello, sin perjuicio de las acciones civiles o penales derivadas del incumplimiento.\n";
        }

        iTextSharp.text.Paragraph p1a = new iTextSharp.text.Paragraph();
        p1a.Alignment = Element.ALIGN_RIGHT;
        p1a.Font.IsBold();
        p1a.Font.IsUnderlined();
        p1a.Add(c1a);
        Doc.Add(p1a);



        //Boolean tieneRuc = txtNomRepLegal.Text.Equals("");		
        string txtRucEmpresa = "";
        //if (tieneRuc && txtCedulaRucResponsable.Text.Length == 10) txtRucEmpresa = ", registrada bajo el RUC Nro. " + txtCedulaRucResponsable.Text + "001";
        //else if (tieneRuc && txtCedulaRucResponsable.Text.Length == 13) txtRucEmpresa = ", registrada bajo el RUC Nro. " + txtCedulaRucResponsable.Text;


        //Boolean tieneRuc = getMetodosControlSelect().ToUpper().Contains("RENTAS INTERNAS");		
        //string txtRucEmpresa = "";
        //if (tieneRuc && txtCedulaRucResponsable.Text.Length == 10) txtRucEmpresa = ", registrada bajo el RUC Nro. " + txtCedulaRucResponsable.Text + "001";
        //else if (tieneRuc && txtCedulaRucResponsable.Text.Length == 13) txtRucEmpresa = ", registrada bajo el RUC Nro. " + txtCedulaRucResponsable.Text;

        string identiResponsable = txtIdentiRepLegal.Text.Equals("") ? txtCedulaRucResponsable.Text : txtIdentiRepLegal.Text;
        string leyendaRUC = "";
        string leyendaCAlidadJuridico = "";

        //INICIO DE MODIFICACION POR BERNARDO CUZCO CON FECHA DE 16 DE AGOSTO DEL 2024

        //if (!txtIdentiRepLegal.Text.Equals(""))
        //{
        //    leyendaCAlidadJuridico = ", en calidad de Representante Legal del establecimiento ";
        //    leyendaRUC = " registrado bajo el RUC Nro. " + txtCedulaRucResponsable.Text;            
        //}
        //else
        //{
        //leyendaCAlidadJuridico = ", quién en el presente convenio obra bajo el nombre comercial de ";
        //    txtNomRepLegal.Text = sNomResponsableTmp;
        //}

        //FIN DE MODIFICACION POR BERNARDO CUZCO CON FECHA DE 16 DE AGOSTO DEL 2024

        Chunk c2 = new Chunk
        ("           En la ciudad de " + ciudadContrato + ", a " + fechaActual.Day + " días del mes de " + fechaActual.ToString("MMMM", _culture) + " del " + fechaActual.Year + ", comparecen por una parte, " +//JEFE DE AGENCIA/VENTANILLA " +
        nombreCargo.ToUpper() + " por parte de la Cooperativa de Ahorro y Crédito CREA Ltda. con RUC 0190158977001, en adelante  “LA COOPERATIVA”; y, por otra parte, comparece el/la señor/a " +
        txtNomRepLegal.Text + " con la identificación " + identiResponsable + textoComparecen +
        //+ leyendaCAlidadJuridico + " " + txtEstablecimiento.Text + leyendaRUC +
        //", conforme se desprende del documento adjunto,  en adelante el “ESTABLECIMIENTO”. \n" +
        "           Los comparecientes de forma conjunta podrán ser denominados LAS PARTES quienes declaran ser mayores de edad, hábiles y capaces para contratar cada uno en su calidad; por tanto, acuerdan celebrar el " +
        "presente instrumento al tenor de las siguientes cláusulas: \n", letraNormal);

        /*
        Chunk c2 = new Chunk
        ("\n" + "           Comparecen, libre y voluntariamente, a la celebración del presente convenio, por una parte, el socio " + sNomResponsableTmp +
        ", mayor de edad, identificado/a con la cédula de ciudadanía número " + sCedResponsableTmp +
        ", hábil para contratar y obligarse, quién en el presente convenio obra bajo el nombre comercial " + txtEstablecimiento.Text + (tipoControl.Contains("1") ? "" + txtRucEmpresa : "") +
        ", conforme se desprende del documento habilitante adjunto y para efectos de este convenio se le denominará en adelante como “EL ESTABLECIMIENTO”; y, por otra parte, " +
        "la  Ing. Fin. Magally Marquez R, en calidad de delegado del Ing. Com. Mario Patricio Barzallo Mendieta, Gerente General y por tanto Representante Legal de la Cooperativa de Ahorro y Crédito CREA Ltda., " +
        "con RUC número 0190158977001, a quién en adelante se le denominará como “LA COOPERATIVA”; conforme se desprende del documento habilitante adjunto. " +
        "\n" +
        "           Los comparecientes de forma conjunta podrán ser denominados LAS PARTES quienes declaran ser mayores de edad, hábiles y capaces para contratar cada uno en su calidad, por tanto, " +
        "acuerdan celebrar el presente instrumento al tenor de las siguientes cláusulas:\n\n", letraNormal);*/
        iTextSharp.text.Paragraph p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(c2);
        Doc.Add(p2);

        ///////////////////////////////////////////////////////////////////////////////
        c2 = new Chunk
        ("PRIMERA: ANTECEDENTES. -\n", letraTitulo);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(c2);
        Doc.Add(p2);

        /*c2 = new Chunk("1.1. ",letraTitulo);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(c2);
        Doc.Add(p2);
        */
        c2 = new Chunk
        ("1. La Cooperativa CREA es una entidad que forma parte del Sistema Financiero Nacional  y que mantiene como actividad económica principal la intermediación financiera.  \n" +
        "2. El establecimiento, mantiene como actividad económica principal, " + txtDescActividad.Text.ToLower() //+ (tipoControl.Contains("1") ? ". Bajo el control del Servicio de Rentas Internas. " :
                                                                                                                 //   (tipoControl.Contains("3") ? " " : " Bajo el control del Servicio de Rentas Internas y Superintendencia de Compañías, Valores y Seguros. ")) + " \n"
                                                                                                                 + ".", letraNormal);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(c2);
        p2.IndentationLeft = 20f;
        Doc.Add(p2);

        iTextSharp.text.Phrase phrase = new iTextSharp.text.Phrase();
        c2 = new Chunk("SEGUNDA: OBJETO. - ", letraTitulo);
        phrase.Add(c2);

        c2 = new Chunk("Con el propósito de fomentar una colaboración interinstitucional efectiva y maximizar los beneficios mutuos, las partes acuerdan suscribir el presente convenio bajo los siguientes términos: ", letraNormal);
        //("Las Partes en su afán de mantener una relación interinstitucional, acuerdan la suscripción del presente convenio para la promoción y beneficios institucionales, en base al siguiente detalle:" + "\n" +
        //"       El establecimiento priorizará el uso de los medios de pago que mantiene la Cooperativa de Ahorro y Crédito CREA Ltda., por la adquisición de los productos y servicios que mantiene en virtud de su actividad económica." +
        //"", letraNormal);
        phrase.Add(c2);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(phrase);
        Doc.Add(p2);

        iTextSharp.text.Phrase phraseSubUno = new iTextSharp.text.Phrase();
        c2 = new Chunk("1. Uso de Servicios Electrónicos y Digitales: ", letraTitulo);
        phraseSubUno.Add(c2);

        c2 = new Chunk("El establecimiento se compromete a priorizar el uso de los servicios electrónicos y digitales proporcionados por la Cooperativa de Ahorro y Crédito CREA Ltda. para todas las transacciones comerciales generadas en su giro de negocio. ", letraNormal);
        //("Las Partes en su afán de mantener una relación interinstitucional, acuerdan la suscripción del presente convenio para la promoción y beneficios institucionales, en base al siguiente detalle:" + "\n" +
        //"       El establecimiento priorizará el uso de los medios de pago que mantiene la Cooperativa de Ahorro y Crédito CREA Ltda., por la adquisición de los productos y servicios que mantiene en virtud de su actividad económica." +
        //"", letraNormal);
        phraseSubUno.Add(c2);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(phraseSubUno);
        p2.IndentationLeft = 20f;
        Doc.Add(p2);

        iTextSharp.text.Phrase phraseSubDos = new iTextSharp.text.Phrase();
        c2 = new Chunk("2. Facilitación de Transacciones: ", letraTitulo);
        phraseSubDos.Add(c2);

        c2 = new Chunk("El establecimiento deberá implementar los mecanismos necesarios otorgados por CREA como aperturar una cuenta y exhibir el código Qr para el pago por medio de la billetera móvil de sus clientes, a fin de asegurar que todas las transacciones comerciales, tanto en términos de pagos como de otros procedimientos relacionados, se realicen a través de los servicios digitales de CREA Ltda. ", letraNormal);
        //("Las Partes en su afán de mantener una relación interinstitucional, acuerdan la suscripción del presente convenio para la promoción y beneficios institucionales, en base al siguiente detalle:" + "\n" +
        //"       El establecimiento priorizará el uso de los medios de pago que mantiene la Cooperativa de Ahorro y Crédito CREA Ltda., por la adquisición de los productos y servicios que mantiene en virtud de su actividad económica." +
        //"", letraNormal);
        phraseSubDos.Add(c2);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(phraseSubDos);
        p2.IndentationLeft = 20f;
        Doc.Add(p2);

        iTextSharp.text.Phrase phraseSubTres = new iTextSharp.text.Phrase();
        c2 = new Chunk("3. Beneficios Mutuos: ", letraTitulo);
        phraseSubTres.Add(c2);

        c2 = new Chunk("Ambas partes reconocen que el uso preferente de los servicios digitales de CREA Ltda. contribuirá a una mayor eficiencia en la gestión de pagos y a la mejora continua de los procesos comerciales, beneficiando a ambas partes involucradas. ", letraNormal);
        phraseSubTres.Add(c2);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(phraseSubTres);
        p2.IndentationLeft = 20f;
        Doc.Add(p2);

        ///////////////////////////////////////////////////////////////////////////////

        phrase = new iTextSharp.text.Phrase();
        c2 = new Chunk("TERCERA: OBLIGACIÓN CONJUNTA. - ", letraTitulo);
        phrase.Add(c2);

        c2 = new Chunk
        ("La Cooperativa, en el desarrollo del presente instrumento, acuerdan las siguientes obligaciones: \n", letraNormal);
        phrase.Add(c2);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(phrase);
        Doc.Add(p2);

        /*
        c2 = new Chunk
        ("1. La Cooperativa utilizará los recursos y medios que considere oportuno para promover el presente instrumento.\n" +
         "2. El establecimiento, se obliga con la Cooperativa al respeto y cumplimiento íntegro del objeto del presente instrumento.\n" +
         "3. Las partes se autorizan mutuamente a utilizar sus marcas únicamente para los fines publicitarios especificados en este acuerdo, sin que esto implique la pérdida de derechos o titularidad. Sin embargo, los artes publicitarios deberán obligatoriamente ser revisados y aprobados previamente por la Cooperativa; caso contrario, el establecimiento está obligado a retirar inmediatamente dicha publicidad.\n" +
         "4. El establecimiento se obliga con la Cooperativa a mantener la publicidad entregada por CREA, visible a sus clientes.\n" +
        //"3. Las partes, se autorizan mutuamente para que su marca sea utilizada, única y exclusivamente, para los fines publicitarios que contiene el presente instrumento, sin que aquello suponga la pérdida de los derechos o su titularidad. " +
        //"No obstante, la revisión de los artes, que contendrá los beneficios determinados en el presente instrumento, deberá ser coordinados y autorizados por la Cooperativa.\n" +
        //"4. El establecimiento se obliga con la Cooperativa a mantener la publicidad visible a sus clientes, detallando la promoción y beneficios, objeto del presente instrumento.\n" +
         "5. Las demás que se desprendan del presente convenio.\n", letraNormal);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.IndentationLeft = 20f;
        p2.Add(c2);
        Doc.Add(p2);
        */


        Chunk c2a = new Chunk(
            "1. La Cooperativa utilizará los recursos y medios que considere oportuno para promover el presente instrumento.\n" +
            "2. El establecimiento, se obliga con la Cooperativa al respeto y cumplimiento íntegro del objeto del presente instrumento.\n" +
            "3. Las partes se autorizan mutuamente a utilizar sus marcas únicamente para los fines publicitarios especificados en este acuerdo, sin que esto implique la pérdida de derechos o titularidad. Sin embargo, los artes publicitarios deberán obligatoriamente ser revisados y aprobados previamente por la Cooperativa; caso contrario, el establecimiento está obligado a retirar ",
            letraNormal
        );

        // Chunk con la palabra "inmediatamente" en negrita
        Chunk c2b = new Chunk("inmediatamente ", letraTitulo);

        // Chunk con el resto del texto después de la palabra "inmediatamente"
        Chunk c2c = new Chunk(
            "dicha publicidad.\n" +
            "4. El establecimiento se obliga con la Cooperativa a mantener la publicidad entregada por CREA, visible a sus clientes.\n" +
            "5. Las demás que se desprendan del presente convenio.\n",
            letraNormal
        );

        // Crear un nuevo párrafo y agregar los Chunk
        Paragraph p2a = new iTextSharp.text.Paragraph();
        p2a.Alignment = Element.ALIGN_JUSTIFIED;
        p2a.IndentationLeft = 20f;
        p2a.Add(c2a);
        p2a.Add(c2b);
        p2a.Add(c2c);

        // Agregar el párrafo al documento
        Doc.Add(p2a);

        ///////////////////////////////////////////////////////////////////////////////
        c2 = new Chunk
        ("CUARTA: EXCLUSIÓN DE RESPONSABILIDAD. -\n", letraTitulo);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(c2);
        Doc.Add(p2);

        c2 = new Chunk
        ("1. La Cooperativa no se responsabiliza por los acuerdos o transacciones que realice el establecimiento con los socios; por lo tanto, cualquier reclamo deberá ser absuelto exclusivamente por éste de manera inmediata.\n" +
         "2. Es responsabilidad exclusiva del establecimiento el cobro de los valores que se generen por la prestación de los productos y servicios determinados en el presente instrumento. Excluyendo a la Cooperativa de cualquier " +
         "obligación que resulte por el cobro y/o cancelación de los productos o servicios que mantenga el establecimiento.\n" +
         "3. Por la naturaleza del presente convenio, entre las partes no existe relación laboral, subordinación jurídica o de dependencia alguna, ni consecuentemente, sometimiento al Código de Trabajo y Leyes del Seguro Social " +
         "Obligatorio que pudiera significar relación laboral entre las partes o sus dependientes.\n", letraNormal);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.IndentationLeft = 20f;
        p2.Add(c2);
        Doc.Add(p2);






        ///////////////////////////////////////////////////////////////////////////////
        phrase = new iTextSharp.text.Phrase();
        c2 = new Chunk("QUINTA: PLAZO. - ", letraTitulo);
        phrase.Add(c2);

        c2 = new Chunk
        ("El plazo de duración del presente convenio será indefinida a partir de la fecha de suscripción de este instrumento. En caso de que se requiera modificaciones se suscribirá el adendum correspondiente.\n", letraNormal);
        phrase.Add(c2);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(phrase);
        Doc.Add(p2);


        ///////////////////////////////////////////////////////////////////////////////
        phrase = new iTextSharp.text.Phrase();
        c2 = new Chunk("SEXTA: CAUSALES DE TERMINACIÓN. - ", letraTitulo);
        phrase.Add(c2);

        c2 = new Chunk
        ("El presente instrumento finalizará por: \n", letraNormal);
        phrase.Add(c2);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(phrase);
        Doc.Add(p2);

        phrase = new iTextSharp.text.Phrase();
        c2 = new Chunk
        ("a. Por mutuo acuerdo entre las partes.\n" +
        "b. Por terminación unilateral de las partes. La terminación del presente convenio no implica el pago de indemnización alguna, ni entre las partes ni a terceros.\n" +
        textoLiteralcClausulaSexta,//"c. Por el incumplimiento de las obligaciones establecidas en el presente convenio; aquello, sin perjuicio de las acciones legales derivadas del incumplimiento que se puedan generar.\n",
        letraNormal);
        //"b. Por terminación unilateral de las partes. La terminación del presente convenio no implica el pago de indemnización alguna, ni entre las partes ni a terceros.\n" +
        //"c. Por el incumplimiento de las obligaciones establecidas en el presente convenio.\n", letraNormal);
        phrase.Add(c2);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(phrase);
        p2.IndentationLeft = 20f;
        Doc.Add(p2);

        /*
        phrase = new iTextSharp.text.Phrase();
        c2 = new Chunk
        ("  La terminación del presente convenio, por cualquiera de las causales antes señaladas, no afectará la conclusión del objeto y las obligaciones que las partes hubieren adquirido y que se encuentren ejecutando en ese momento, salvo que éstas lo acuerden de otra forma. No obstante, la terminación del presente convenio no implicará el pago de indemnización alguna ni entre las partes ni terceros. \n\n", letraNormal);
        phrase.Add(c2);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(phrase);
        Doc.Add(p2);
        */

        ///////////////////////////////////////////////////////////////////////////////
        phrase = new iTextSharp.text.Phrase();
        c2 = new Chunk("SÉPTIMA: COMUNICACIONES Y NOTIFICACIONES. - ", letraTitulo);
        phrase.Add(c2);

        c2 = new Chunk
        ("Todas las comunicaciones y notificaciones entre las partes se realizarán por escrito a las siguientes direcciones:\n", letraNormal);
        phrase.Add(c2);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(phrase);
        Doc.Add(p2);


        //-----DATOS CABECERA TABLA---
        var FontColor1 = new BaseColor(0, 127, 199);
        var FontColor2 = new BaseColor(254, 190, 41);
        iTextSharp.text.Font letraTitulos = FontFactory.GetFont("Tahoma", 11, iTextSharp.text.Font.BOLD, FontColor1);
        iTextSharp.text.Font letraTitulos2 = FontFactory.GetFont("Tahoma", 11, iTextSharp.text.Font.BOLD, FontColor2);

        PdfPTable tcab0 = new PdfPTable(2);
        tcab0.WidthPercentage = 100;
        tcab0.TotalWidth = page.Width - 120;
        //tcab.LockedWidth = true;
        tcab0.HorizontalAlignment = 0;
        float[] widthstcab0 = new float[] { .4f, .4f, };
        tcab0.SetWidths(widthstcab0);
        tcab0.SpacingBefore = 10f;


        /***** Datos del establecimiento */
        PdfPCell celT = new PdfPCell();
        p2 = new iTextSharp.text.Paragraph(new iTextSharp.text.Phrase(new Chunk(txtEstablecimiento.Text.ToUpper(), letraTitulo)));
        p2.Alignment = Element.ALIGN_CENTER;
        celT.AddElement(p2);

        iTextSharp.text.Phrase d1 = new iTextSharp.text.Phrase();
        d1.Add(new Chunk("Dirección: ", letraTitulo));
        d1.Add(new Chunk(txtDireccioninstitucion.Text + "\n", letraNormal));
        d1.Add(new Chunk("Correo electrónico: ", letraTitulo));
        d1.Add(new Chunk(txtCorreoInstitucion.Text + "\n", letraNormal));
        d1.Add(new Chunk("Tfno: ", letraTitulo));
        d1.Add(new Chunk(txtTelfInstitucion.Text + "\n", letraNormal));
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_LEFT;
        p2.Add(d1);

        celT.AddElement(p2);
        celT.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celT.HorizontalAlignment = Element.ALIGN_CENTER;
        //celT.Colspan = 2;
        tcab0.AddCell(celT);

        PdfPCell celT1 = new PdfPCell();
        p2 = new iTextSharp.text.Paragraph(new Phrase("Cooperativa de Ahorro y Crédito CREA Ltda.\n", letraTitulo));
        p2.Alignment = Element.ALIGN_CENTER;
        celT1.AddElement(p2);

        iTextSharp.text.Phrase d2 = new iTextSharp.text.Phrase();
        d2.Add(new Chunk("Dirección: ", letraTitulo));
        d2.Add(new Chunk("Unidad Nacional y México\n", letraNormal));
        d2.Add(new Chunk("Correo electrónico: ", letraTitulo));
        d2.Add(new Chunk("convenioscomerciales@crea.fin.ec\n ", letraNormal));
        d2.Add(new Chunk("Tfno: ", letraTitulo));
        d2.Add(new Chunk("07 5005500 ext. 5210\n", letraNormal));
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_LEFT;
        p2.Add(d2);

        celT1.AddElement(p2);
        celT1.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celT1.HorizontalAlignment = Element.ALIGN_CENTER;
        //celT1.Colspan = 2;
        tcab0.AddCell(celT1);

        Doc.Add(tcab0);

        ///////////////////////////////////////////////////////////////////////////////

        phrase = new iTextSharp.text.Phrase();
        c2 = new Chunk("OCTAVA: DECLARACIÓN. - ", letraTitulo);
        phrase.Add(c2);

        c2 = new Chunk
        ("El establecimiento declara que, conoce que están prohibidas las prácticas de soborno como entregas o solicitud de dádivas monetarias indebidas o cualquier otro beneficio que como fin persiga obtener o retener un negocio o contrato " +
        "y actos de corrupción de cualquier forma antes o durante la ejecución de un instrumento de manera directa o por intermedio de terceros, por lo que, está consciente de que en caso que se determine una práctica ilegal o antiética podrá " +
        "dar por terminado el presente convenio, sin perjuicios de las acciones legales que pudiera tomar la COOOPERATIVA a partir de su actuar.\n\n" +
        "EL ESTABLECIMIENTO declara que, en sus actividades profesionales y particulares, utilizan fondos y recursos de origen lícito, y que no han provenido, provienen ni provendrán de operaciones o actividades reprimidas por la Ley, ni serán utilizados para financiar actividades tipificadas como delitos en la Ley Orgánica de Prevención, Detección y Erradicación de Delitos de Lavado de Activos ni de Financiamiento de Delitos o en el Código Orgánico Integral Penal.\n", letraNormal);
        phrase.Add(c2);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(phrase);
        Doc.Add(p2);

        ///////////////////////////////////////////////////////////////////////////////

        c2 = new Chunk("NOVENA: DOCUMENTOS HABILITANTES. -\n", letraTitulo);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(c2);
        Doc.Add(p2);

        c2 = new Chunk
        ("a. Los que acreditan la calidad y capacidad de los comparecientes.\n" +
        "b. Los demás documentos habilitantes del presente convenio.\n", letraNormal);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.IndentationLeft = 20f;
        p2.Add(c2);
        Doc.Add(p2);

        ///////////////////////////////////////////////////////////////////////////////

        phrase = new iTextSharp.text.Phrase();
        c2 = new Chunk("DÉCIMA: CONTROVERSIAS. - ", letraTitulo);
        phrase.Add(c2);

        c2 = new Chunk
        ("Cuando no fuere posible llegar a un acuerdo amistoso entre las Partes, éstas renuncian a fuero y domicilio y se someterán a los jueces competentes del cantón Cuenca, provincia del Azuay, así como al procedimiento determinado por la Ley.  \n", letraNormal);
        phrase.Add(c2);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(phrase);
        Doc.Add(p2);
        /*
        phrase = new iTextSharp.text.Phrase();
        c2 = new Chunk
        ("* No aplicar, ni utilizar, ni revelar dichos datos de carácter personal con fines distintos a los que se derivan de su actividad y autorización conforme a lo establecido en el contrato principal. \n" +
        "* No comunicar, ni permitir el acceso a los datos de carácter personal a ningún tercero. \n" +
        "* Destruir o eliminar los datos de carácter personal o cualquier soporte o documentos en que estos se incorporen a la finalización del contrato principal o por requerimiento expreso y por escrito de la Cooperativa o de FINANCOOP, según aplique. \n\n", letraNormal);
        phrase.Add(c2);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(phrase);
        p2.IndentationLeft = 20f;
        Doc.Add(p2);
        */
        ///////////////////////////////////////////////////////////////////////////////

        phrase = new iTextSharp.text.Phrase();
        c2 = new Chunk("DÉCIMA PRIMERA: ACEPTACIÓN. - ", letraTitulo);
        phrase.Add(c2);

        c2 = new Chunk
        ("Las partes, aceptan y se someten a las estipulaciones contenidas en el presente instrumento, por convenir a sus legítimos intereses institucionales. Razón por la cual, libre y voluntariamente, " +
        "suscriben en dos (2) ejemplares de igual tenor y valor jurídico. \n\n\n\n\n", letraNormal);
        phrase.Add(c2);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(phrase);
        Doc.Add(p2);


        tcab0 = new PdfPTable(2);
        tcab0.WidthPercentage = 100;
        tcab0.TotalWidth = page.Width - 120;
        //tcab.LockedWidth = true;
        tcab0.HorizontalAlignment = 0;
        tcab0.SetWidths(widthstcab0);
        tcab0.SpacingBefore = 10f;

        celT = new PdfPCell();
        p2 = new iTextSharp.text.Paragraph(new iTextSharp.text.Phrase(new Chunk("Por " + txtEstablecimiento.Text + "\n", letraTitulo)));
        p2.Alignment = Element.ALIGN_CENTER;
        celT.AddElement(p2);

        d1 = new iTextSharp.text.Phrase();
        d1.Add(new Chunk("\n\n\n _______________________________\n" + sNomResponsableTmp + "\nREPRESENTANTE LEGAL\n", letraTitulo));
        d1.Add(new Chunk("Representante Legal. \n", letraTitulo));
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_CENTER;
        p2.Add(d1);

        celT.AddElement(p2);
        celT.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celT.HorizontalAlignment = Element.ALIGN_CENTER;
        //celT.Colspan = 2;
        tcab0.AddCell(celT);

        celT1 = new PdfPCell();
        p2 = new iTextSharp.text.Paragraph(new Phrase("Por la COOPERATIVA DE AHORRO Y CRÉDITO CREA LTDA\n", letraTitulo));
        p2.Alignment = Element.ALIGN_CENTER;
        celT1.AddElement(p2);

        d2 = new iTextSharp.text.Phrase();
        objUsario prueba = ((objUsario)Session["usuarios"]);
        //d2.Add(new Chunk("\n\n _______________________________\nIng. Fin. Magally Marquez R\n Administrador de Convenio\n", letraTitulo));
        if (((objUsario)Session["usuarios"]).SCodigoRol.ToString().Equals("OFI_SER_EL"))
        {
            d2.Add(new Chunk("\n\n _______________________________\nING. FIN. " + nombreCargo.ToUpper() + "\n " + usuarioCargo.ToUpper() + "\n", letraTitulo));
            //d2.Add(new Chunk("\n\n _______________________________\nING. FIN. " + nombreCargo.ToUpper() + "\nGerente y Representante Legal\n", letraTitulo));
        }
        else
        {
            if (usuarioCargo.Equals(""))//Contratos realizados antes de la fecha de cambio: 29/01/2024
            {
                d2.Add(new Chunk("\n\n _______________________________\nING. FIN. MAGALLY MARQUEZ R\n ADMINISTRADOR DE CONVENIO\n", letraTitulo));
                //d2.Add(new Chunk("\n\n _______________________________\nGerente y Representante Legal\n", letraTitulo));
            }
            else
            {
                d2.Add(new Chunk("\n\n _______________________________\nING. " + nombreCargo.ToUpper() + "\n " + usuarioCargo.ToUpper() + "\n", letraTitulo));
                //d2.Add(new Chunk("\n\n _______________________________\nING. " + nombreCargo.ToUpper() + "\n Gerente y Representante Legal \n", letraTitulo));
            }

        }
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_CENTER;
        p2.Add(d2);

        celT1.AddElement(p2);
        celT1.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celT1.HorizontalAlignment = Element.ALIGN_CENTER;
        //celT1.Colspan = 2;
        tcab0.AddCell(celT1);

        Doc.Add(tcab0);

        phrase = new iTextSharp.text.Phrase();
        //c2 = new Chunk("Revisado por: " + ((objUsario)Session["usuarios"]).SNomApe + ". \nConvenio_" + lblCodigoInstitucion.Text, letraNormal);
        c2 = new Chunk("Revisado por: " + nombreUsrCreaConvenio + ". \nConvenio_" + lblCodigoInstitucion.Text, letraNormal);

        phrase.Add(c2);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(phrase);
        Doc.Add(p2);

        Doc.Close();

        byte[] bytes = File.ReadAllBytes(fic);

        HttpContext.Current.Session["docBase64"] = Convert.ToBase64String(bytes);
        // Convertir el arreglo de bytes a una cadena Base64
        Response.Redirect("~/printxls.aspx?archivo=" + fic);
    }



    protected void bt_Imprimir_Adendum()
    {
        string tipoControl = "";
        DataTable dtMControl = new DataTable();
        dtMControl = getDTMetodosControlSelect();//grdMetodoControlComercio

        string sPVError, sError;
        string usuarioCargo = "";
        string nombreCargo = "";
        string nombreUsrCreaConvenio = "";
        string estadoUsuario = "";
        string usuarioUsuarioActivo = "";
        string nombreUsuarioActivoAgencia = "";
        string usuarioJefeVigenteSucursal = "";
        string codigoUsuarioResponsableAgencia = "";
        string codigoAgenciaDesignado = "";
        string codigoUsuarioGeneraConvenio = "";
        string idBeneficio = "";
        string idConvenio = "";

        DataSet datosUsuarioConvenio = (new clsBilleteraElectronica((objGeneral)Session["servidor"])).ObtenerDatosDelSocio(lblCodigoInstitucion.Text, out sError);
        if (sError.Length == 0)
        {
            foreach (DataRow drDav in datosUsuarioConvenio.Tables[0].Rows)
            {
                nombreCargo = drDav["NOMBRE_CARGO"] != null ? drDav["NOMBRE_CARGO"].ToString() : "";
                usuarioCargo = drDav["USUARIO_CARGO"] != null ? drDav["USUARIO_CARGO"].ToString() : "";
                nombreUsrCreaConvenio = drDav["NOMBRE_USR_CREA_CONVENIO"] != null ? drDav["NOMBRE_USR_CREA_CONVENIO"].ToString() : "";
                //estadoUsuario = drDav["ESTADO_USUARIO"] != null ? drDav["ESTADO_USUARIO"].ToString() : "";
                //usuarioUsuarioActivo = drDav["cod_usr_activo_agencia"] != null ? drDav["cod_usr_activo_agencia"].ToString() : "";
                //nombreUsuarioActivoAgencia = drDav["nombre_usr_activo_agencia"] != null ? drDav["nombre_usr_activo_agencia"].ToString() : "";
                codigoUsuarioResponsableAgencia = drDav["COD_USR_RESPONSABLE_AGENCIA"] != null ? drDav["COD_USR_RESPONSABLE_AGENCIA"].ToString() : "";
                codigoAgenciaDesignado = drDav["CODSUCURSAL_USRCONVENIO"] != null ? drDav["CODSUCURSAL_USRCONVENIO"].ToString() : "";
                codigoUsuarioGeneraConvenio = drDav["CODUSUARIO"] != null ? drDav["CODUSUARIO"].ToString() : "";
                idConvenio = drDav["id"] != null ? drDav["id"].ToString() : "";
            }
        }


        DataSet dsBeneficioIns = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT max(a.id) as id_beneficio FROM COOPCREA.CAPTA_BILLELECT_INST_FP_BENEFICIO a  WHERE A.CODIGO_INSTITUCION = " + lblCodigoInstitucion.Text, out sError));
        if (sError.Length != 0)
        {
            OKMessageBox1.ShowMessage("ERROR BENEFICIOS " + lblCodigoInstitucion.Text + " - " + sError);
        }
        else
        {
            idBeneficio = dsBeneficioIns.Tables[0].Rows[0]["id_beneficio"].ToString();
        }

        if (((objUsario)Session["usuarios"]).SCodSuc.Equals("0"))
        {
            if (((objUsario)Session["usuarios"]).SCodigoRol.Equals("OFI_SER_EL") || ((objUsario)Session["usuarios"]).SCodigoRol.Equals("ASI_SER_EL"))
            {
                datosUsuarioConvenio.Tables[0].Rows[0]["CODUSUARIO"] = ((objUsario)Session["usuarios"]).SCodigoUser;
                datosUsuarioConvenio.Tables[0].Rows[0]["CODSUCURSAL_USRCONVENIO"] = "0";
                datosUsuarioConvenio.Tables[0].Rows[0]["COD_USR_RESPONSABLE_AGENCIA"] = "16";
                datosUsuarioConvenio.Tables[0].Rows[0]["USUARIO_CARGO"] = "ADMINISTRADOR DE CONVENIO";
                (new clsBilleteraElectronica((objGeneral)Session["servidor"])).GuardarAdendumBilletera(datosUsuarioConvenio.Tables[0], idBeneficio, idConvenio, out sPVError, out sError);

                nombreCargo = "ING. FIN. MAGALLY MARQUEZ R";
                usuarioCargo = "Administrador de Convenio";
            }
        }
        else
        {
            DataSet dsJefeSupAgencia = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT sus.codigo_usuario, sus.usu_cargo, sus.usu_apellidos||' '||sus.usu_nombres as cargo_agencia "
            + "FROM COOPCREA.sifv_usuarios_sistema sus "
            + "inner join coopcrea.sifv_usuarios_roles  sur on sus.codigo_usuario = sur.codigo_usuario "
            + "where sur.codigo_sucursal =" + ((objUsario)Session["usuarios"]).SCodSuc + " AND sur.CODIGO_ROL in ('JEF_AGEN', 'SUP_VENT') and sus.estado = 'A' ", out sError));

            datosUsuarioConvenio.Tables[0].Rows[0]["CODUSUARIO"] = ((objUsario)Session["usuarios"]).SCodigoUser;
            datosUsuarioConvenio.Tables[0].Rows[0]["CODSUCURSAL_USRCONVENIO"] = dsJefeSupAgencia.Tables[0].Rows[0]["codigo_usuario"].ToString();
            datosUsuarioConvenio.Tables[0].Rows[0]["COD_USR_RESPONSABLE_AGENCIA"] = ((objUsario)Session["usuarios"]).SCodSuc;
            datosUsuarioConvenio.Tables[0].Rows[0]["USUARIO_CARGO"] = dsJefeSupAgencia.Tables[0].Rows[0]["usu_cargo"].ToString();
            nombreCargo = dsJefeSupAgencia.Tables[0].Rows[0]["cargo_agencia"].ToString();
            usuarioCargo = dsJefeSupAgencia.Tables[0].Rows[0]["usu_cargo"].ToString();

            (new clsBilleteraElectronica((objGeneral)Session["servidor"])).GuardarAdendumBilletera(datosUsuarioConvenio.Tables[0], idBeneficio, idConvenio, out sPVError, out sError);
        }

        DataSet datosRevisadoPor = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql(" SELECT sus.usu_apellidos||' '||sus.usu_nombres as nombre_usuario, sus.codigo_usuario "
                        + "FROM COOPCREA.sifv_usuarios_sistema sus "
                        + "where sus.codigo_usuario = " + ((objUsario)Session["usuarios"]).SCodigoUser + " and sus.estado='A' ", out sError));

        nombreUsrCreaConvenio = datosRevisadoPor.Tables[0].Rows[0]["nombre_usuario"].ToString();


        //(new clsBilleteraElectronica((objGeneral)Session["servidor"])).GuardarAdendumBilletera(datosUsuarioConvenio.Tables[0], idBeneficio, idConvenio, out sPVError, out sError);

        /*
        //////////////////////////////////////////  Inicio de Jefes o supervisores vigentes
        DataSet datosJefeAgenciaActivo = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql(" SELECT sus.usu_apellidos||' '||sus.usu_nombres as nombre_usuario, sus.codigo_usuario "
                                + "FROM COOPCREA.sifv_usuarios_sistema sus "
                                + "inner join coopcrea.sifv_usuarios_roles  sur on sus.codigo_usuario = sur.codigo_usuario "
                                + "where sur.codigo_sucursal =" + codigoAgenciaDesignado + " AND sur.CODIGO_ROL in ('JEF_AGEN','SUP_VENT') and sus.estado='A' ", out sError));
        if (sError.Length != 0)
        {
            OKMessageBox1.ShowMessage("ERROR JEFE DE AGENCIA ACTIVO " + lblCodigoInstitucion.Text + " - " + sError);
        }
        else 
        {
            usuarioJefeVigenteSucursal = datosJefeAgenciaActivo.Tables[0].Rows[0]["CODIGO_USUARIO"].ToString();
        }

        DataSet datosRevisadoPor = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql(" SELECT sus.usu_apellidos||' '||sus.usu_nombres as nombre_usuario, sus.codigo_usuario "
                        + "FROM COOPCREA.sifv_usuarios_sistema sus "
                        + "where sus.codigo_usuario = " + ((objUsario)Session["usuarios"]).SCodigoUser + " and sus.estado='A' ", out sError));

        
        
        if (estadoUsuario.Equals("I") || (!usuarioJefeVigenteSucursal.Equals(codigoUsuarioResponsableAgencia)))
        {           
            //INICIO DE Actualiza el codigo_usuario quien reaiza un adendum
            if (!codigoUsuarioGeneraConvenio.Equals(((objUsario)Session["usuarios"]).SCodigoUser))
            {
                datosUsuarioConvenio.Tables[0].Rows[0]["CODUSUARIO"] = ((objUsario)Session["usuarios"]).SCodigoUser;
                nombreUsrCreaConvenio = datosRevisadoPor.Tables[0].Rows[0]["nombre_usuario"] != null ? datosRevisadoPor.Tables[0].Rows[0]["nombre_usuario"].ToString() : "";
            }
            //FIN DE Actualiza el codigo_usuario quien reaiza un adendum

            //INICIO DE USUARIO VIGENTES

            if (!usuarioJefeVigenteSucursal.Equals(codigoUsuarioResponsableAgencia))
            {
                datosUsuarioConvenio.Tables[0].Rows[0]["cod_usr_activo_agencia"] = usuarioJefeVigenteSucursal;
            }

            (new clsBilleteraElectronica((objGeneral)Session["servidor"])).insertBillelectInstConvenio(datosUsuarioConvenio.Tables[0], out sPVError, out sError);

            foreach (DataRow drDav in datosUsuarioConvenio.Tables[0].Rows)
            {
                //nombreCargo = drDav["nombre_usr_activo_agencia"] != null ? drDav["nombre_usr_activo_agencia"].ToString() : "";
                nombreCargo = datosJefeAgenciaActivo.Tables[0].Rows[0]["nombre_usuario"] != null ? datosJefeAgenciaActivo.Tables[0].Rows[0]["nombre_usuario"].ToString() : "";


            }
        }
        */

        /*
        string sPVError, sError;
        string usuarioCargo = "";
        string nombreCargo = "";
        string nombreUsrCreaConvenio = "";
        string estadoUsuario = "";
        string usuarioUsuarioActivo = "";
        string nombreUsuarioActivoAgencia = "";
        string usuarioJefeVigenteSucursal = "";
        string codigoUsuarioResponsableAgencia = "";
        string codigoAgenciaDesignado = "";


        DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT max(a.id) as id_beneficio FROM COOPCREA.CAPTA_BILLELECT_INST_FP_BENEFICIO a  WHERE A.CODIGO_INSTITUCION = " + lblCodigoInstitucion.Text, out sError));
        if (sError.Length != 0) 
        {
            OKMessageBox1.ShowMessage("ERROR BENEFICIOS "+lblCodigoInstitucion.Text+" - "+sError);
        }


        DataSet datosUsuarioConvenio = (new clsBilleteraElectronica((objGeneral)Session["servidor"])).ObtenerDatosDelSocio(lblCodigoInstitucion.Text, "A", out sError);
        if (sError.Length == 0)
        {
            foreach (DataRow drDav in datosUsuarioConvenio.Tables[0].Rows)
            {
                nombreCargo = drDav["NOMBRE_CARGO"] != null ? drDav["NOMBRE_CARGO"].ToString() : "";
                usuarioCargo = drDav["USUARIO_CARGO"] != null ? drDav["USUARIO_CARGO"].ToString() : "";
                nombreUsrCreaConvenio = drDav["NOMBRE_USR_CREA_CONVENIO"] != null ? drDav["NOMBRE_USR_CREA_CONVENIO"].ToString() : "";
                estadoUsuario = drDav["ESTADO_USUARIO"] != null ? drDav["ESTADO_USUARIO"].ToString() : "";
                usuarioUsuarioActivo = drDav["cod_usr_activo_agencia"] != null ? drDav["cod_usr_activo_agencia"].ToString() : ""; 
                nombreUsuarioActivoAgencia = drDav["nombre_usr_activo_agencia"] != null ? drDav["nombre_usr_activo_agencia"].ToString() : "";
                codigoUsuarioResponsableAgencia = drDav["COD_USR_RESPONSABLE_AGENCIA"] != null ? drDav["COD_USR_RESPONSABLE_AGENCIA"].ToString() : "";
                codigoAgenciaDesignado = drDav["CODSUCURSAL_USRCONVENIO"] != null ? drDav["CODSUCURSAL_USRCONVENIO"].ToString() : "";
            }
        }

        if (estadoUsuario.Equals("I")) 
        {
            (new clsBilleteraElectronica((objGeneral)Session["servidor"])).updateBillelectInstConvenio(datosUsuarioConvenio.Tables[0], out sPVError, out sError);
            if (sPVError.Length == 0) 
            {
                (new clsBilleteraElectronica((objGeneral)Session["servidor"])).insertBillelectInstConvenio(datosUsuarioConvenio.Tables[0], out sPVError, out sError);

                foreach (DataRow drDav in datosUsuarioConvenio.Tables[0].Rows)
                {
                    nombreCargo = drDav["nombre_usr_activo_agencia"] != null ? drDav["nombre_usr_activo_agencia"].ToString() : "";
                    
                }
            }
            
        }
        //////////////////////////////////////////  Inicio de Jefes o supervisores vigentes
        DataSet datosJefeAgenciaActivo = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql(" SELECT sus.usu_apellidos||' '||sus.usu_nombres as nombre_usuario, sus.codigo_usuario "
                               + "FROM COOPCREA.sifv_usuarios_sistema sus "
                               + "inner join coopcrea.sifv_usuarios_roles  sur on sus.codigo_usuario = sur.codigo_usuario "
                               + "where sur.codigo_sucursal ="+ codigoAgenciaDesignado + " AND sur.CODIGO_ROL in ('JEF_AGEN','SUP_VENT') and sus.estado='A' ", out sError));
        
        if (sError.Length == 0) 
        {
            foreach (DataRow drDav in datosJefeAgenciaActivo.Tables[0].Rows)
            {
                usuarioJefeVigenteSucursal = drDav["CODIGO_USUARIO"] != null ? drDav["CODIGO_USUARIO"].ToString() : "";
                
            }
            if (!usuarioJefeVigenteSucursal.Equals(codigoUsuarioResponsableAgencia)) 
            {
                datosUsuarioConvenio.Tables[0].Rows[0]["cod_usr_activo_agencia"] = usuarioJefeVigenteSucursal;
                (new clsBilleteraElectronica((objGeneral)Session["servidor"])).updateBillelectInstConvenio(datosUsuarioConvenio.Tables[0], out sPVError, out sError);
                if (sPVError.Length == 0)
                {

                    (new clsBilleteraElectronica((objGeneral)Session["servidor"])).insertBillelectInstConvenio(datosUsuarioConvenio.Tables[0], out sPVError, out sError);

                    foreach (DataRow drDav in datosUsuarioConvenio.Tables[0].Rows)
                    {
                        //nombreCargo = drDav["nombre_usr_activo_agencia"] != null ? drDav["nombre_usr_activo_agencia"].ToString() : "";
                        nombreCargo = datosJefeAgenciaActivo.Tables[0].Rows[0]["nombre_usuario"] != null ? datosJefeAgenciaActivo.Tables[0].Rows[0]["nombre_usuario"].ToString() : "";


                    }
                }
            }
        }
        */
        //////////////////////////////////////////  Fin de Jefes o supervisores vigentes        

        if (dtMControl.Rows.Count > 0)
        {
            //ruc = "SI";
            foreach (DataRow dr in dtMControl.Rows)
            {
                tipoControl = dr["CodMC"] != null ? dr["CodMC"].ToString().ToUpper() : "";
                tipoControl = tipoControl + ";";
            }
        }

        string cantBeneficio = "";
        DataTable dtMFormaPago = new DataTable();
        dtMFormaPago = getDTFormasPagoSelect("NO");
        if (dtMFormaPago.Rows.Count > 0)
        {
            foreach (DataRow dr in dtMFormaPago.Rows)
            {
                cantBeneficio = dr["Beneficio"] != null ? dr["Beneficio"].ToString().ToUpper() : "";
                cantBeneficio = cantBeneficio + "";
            }
        }

        CultureInfo _culture = new CultureInfo("es-EC");
        DateTime fechaActual = Convert.ToDateTime(Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy"));
        DateTime fechaContrato = Convert.ToDateTime(Convert.ToDateTime(lblFechaContrato.Text).ToString("dd/MM/yyyy"));


        // Construir la ruta del archivo 
        string fic = @"C:\ComercioElectronico\Adendum_" + lblCodigoInstitucion.Text + "_" + txtSocio.Text + ".pdf";

        //********INICIO PDF*******
        StringWriter sw = new StringWriter();
        string html = sw.ToString();

        iTextSharp.text.Document Doc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4);
        Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
        Doc.SetMargins(40.0f, 40.0f, 50.0f, 50f);
        iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total

        //PDFFooter pdf = new PDFFooter();
        FileStream stream = new FileStream(fic, FileMode.Create);
        PdfWriter writer = PdfWriter.GetInstance(Doc, stream);
        writer.PageEvent = new PDFFooter();// { sRutaEncabezado = @"Images\logo.png" };
        Doc.Open();

        /////**************FUENTES***************************
        //iTextSharp.text.Font letraNormal =  FontFactory.GetFont(FontFactory.TIMES, 11, iTextSharp.text.Font.NORMAL);
        //iTextSharp.text.Font letraTitulo = FontFactory.GetFont(FontFactory.TIMES, 11, iTextSharp.text.Font.BOLD);
        iTextSharp.text.Font letraNormal = FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.NORMAL);
        iTextSharp.text.Font letraTitulo = FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.BOLD);

        Chunk c1 = new Chunk
        ("ADENDUM 1 AL CONVENIO DE PROMOCIÓN Y BENEFICIOS INSTITUCIONALES \n", letraTitulo);
        iTextSharp.text.Paragraph p1 = new iTextSharp.text.Paragraph();
        p1.Alignment = Element.ALIGN_CENTER;
        p1.Font.IsBold();
        p1.Add(c1);
        Doc.Add(p1);

        string sCedResponsableTmp = txtCedulaResponsableInstitucion.Text;
        if (sCedResponsableTmp == null || sCedResponsableTmp == "") sCedResponsableTmp = txtCedulaRucResponsable.Text;

        string sNomResponsableTmp = txtResponsableInstitucion.Text;
        if (sNomResponsableTmp == null || sNomResponsableTmp == "") sNomResponsableTmp = txtNombreInstitucion.Text;

        //Boolean tieneRuc = getMetodosControlSelect().ToUpper().Contains("RENTAS INTERNAS");
        //string txtRucEmpresa = "";
        //if (tieneRuc && txtCedulaRucResponsable.Text.Length == 10) txtRucEmpresa = ", registrada bajo el RUC Nro. " + txtCedulaRucResponsable.Text + "001";
        //else if (tieneRuc && txtCedulaRucResponsable.Text.Length == 13) txtRucEmpresa = ", registrada bajo el RUC Nro. " + txtCedulaRucResponsable.Text;

        string identiResponsable = txtIdentiRepLegal.Text.Equals("") ? txtCedulaRucResponsable.Text : txtIdentiRepLegal.Text;
        string leyendaRUC = "";
        string leyendaCAlidadJuridico = "";
        if (!txtIdentiRepLegal.Text.Equals(""))
        {
            leyendaRUC = "registrado bajo el RUC Nro. " + txtCedulaRucResponsable.Text;
            leyendaCAlidadJuridico = ", en calidad de Representante Legal del establecimiento ";
        }
        else
        {
            leyendaCAlidadJuridico = ", quién en el presente convenio obra bajo el nombre comercial ";
            txtNomRepLegal.Text = sNomResponsableTmp;
        }


        Chunk c2 = new Chunk
("En la ciudad de Cuenca, a los " + fechaActual.Day + " días del mes de " + fechaActual.ToString("MMMM", _culture) + " del " + fechaActual.Year + ", comparecen por una parte el/la señor/a " +
txtNomRepLegal.Text + ", con cédula de ciudadanía " + identiResponsable + " " + leyendaCAlidadJuridico + " “" + txtEstablecimiento.Text + "” " + leyendaRUC +
", conforme se desprende del documento adjunto,  en adelante el “ESTABLECIMIENTO”; y por otra parte, la Cooperativa de Ahorro y Crédito CREA Ltda.," +
" representada en el acto por el/la "+ usuarioCargo.ToUpper()+" "+ nombreCargo.ToUpper() + ", delegada del Gerente General y Representante Legal, " +
"con RUC 0190158977001, en adelante la “COOPERATIVA”; conforme se desprende del documento habilitante adjunto.\n\n" +
"Los comparecientes de forma conjunta podrán ser denominados las PARTES quienes declaran ser hábiles y capaces para contratar cada uno en su calidad; por tanto, " +
"acuerdan celebrar el " +
"presente instrumento al tenor de las siguientes cláusulas:\n\n", letraNormal);

        /*
        Chunk c2 = new Chunk
("En la ciudad de Cuenca, a " + fechaActual.Day + " días del mes de " + fechaActual.ToString("MMMM", _culture) + " del " + fechaActual.Year + ", comparecen por una parte, " +
"Ing. Fin. Magally Marquez R por parte de la Cooperativa de Ahorro y Crédito CREA Ltda. con RUC 0190158977001, en adelante  “LA COOPERATIVA”; y, por otra parte comparece el/la señor/a " +
txtNomRepLegal.Text + " con la cédula " + identiResponsable + ", " + leyendaCAlidadJuridico + " " + txtEstablecimiento.Text + ", " + leyendaRUC +
", conforme se desprende del documento adjunto,  en adelante el “ESTABLECIMIENTO”. \n" +
"Los comparecientes de forma conjunta podrán ser denominados LAS PARTES quienes declaran ser mayores de edad, hábiles y capaces para contratar cada uno en su calidad; por tanto, acuerdan celebrar el " +
"presente instrumento al tenor de las siguientes cláusulas: \n", letraNormal);*/

        /*Chunk c2 = new Chunk
        ("           En la ciudad de Cuenca, a " + fechaActual.Day + " días del mes de " + fechaActual.ToString("MMMM", _culture) + " del " + fechaActual.Year + ", comparecen por una parte, " +
        "Ing. Fin. Magally Marquez R , delegada del Ing. Com. Mario Patricio Barzallo Mendieta, Gerente y Representante Legal, con RUC 0190158977001, en adelante  “LA COOPERATIVA”; y, " +
        "por otra parte comparece el/la señor/a " +
        sNomResponsableTmp + " con la cédula " + txtCedulaRucResponsable.Text + ", quién en el presente convenio obra bajo el nombre comercial de " + txtEstablecimiento.Text + " , bajo el RUC  " + txtRucEmpresa +
        ", conforme se desprende del documento adjunto,  en adelante el “ESTABLECIMIENTO”. \n" +
        "           Los comparecientes de forma conjunta podrán ser denominados LAS PARTES quienes declaran ser mayores de edad, hábiles y capaces para contratar cada uno en su calidad; por tanto, acuerdan celebrar el " +
        "presente instrumento al tenor de las siguientes cláusulas: \n", letraNormal);
*/
        iTextSharp.text.Paragraph p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(c2);
        Doc.Add(p2);

        ///////////////////////////////////////////////////////////////////////////////
        c2 = new Chunk
        ("CLÁUSULA PRIMERA: ANTECEDENTES. -\n\n", letraTitulo);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(c2);
        Doc.Add(p2);

        c2 = new Chunk
        ("1. Las partes, el " + fechaContrato.Day + " de " + fechaContrato.ToString("MMMM", _culture) + " del " + fechaContrato.Year + " celebraron un convenio de promoción y beneficios institucionales, en el cual la Cooperativa CREA, " +
        "con la finalidad de priorizar que los pagos, que se realicen en el Establecimiento por consumo o adquisición de bienes o servicios, " +
        "sea mediante transferencia a través de la App CREA Móvil o Billetera Electrónica de la Cooperativa CREA.  \n" +
        "2. El convenio se encuentra vigente y tiene una duración indefinida, salvo terminación unilateral o por mutuo acuerdo entre las partes," +
        " conforme se encuentra determinado en el instrumento contractual de referencia. \n\n", letraNormal);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(c2);
        p2.IndentationLeft = 20f;
        Doc.Add(p2);

        iTextSharp.text.Phrase phrase = new iTextSharp.text.Phrase();
        c2 = new Chunk("CLÁUSULA SEGUNDA: OBJETO DEL ADENDUM. - ", letraTitulo);
        phrase.Add(c2);

        c2 = new Chunk
            ("Las partes de común acuerdo, encontrándose vigente el convenio de promoción y beneficios institucionales, " +
            "comparecen a la suscripción del presente adendum realizando las siguientes modificaciones y agregado al siguiente " +
            "detalle:\n ", letraNormal);
        phrase.Add(c2);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(phrase);
        Doc.Add(p2);

        for (int i = 0; i < dtMFormaPago.Rows.Count; i++)
        {
            c2 = new Chunk
            ("El Establecimiento obsequiará " + dtMFormaPago.Rows[i]["Beneficio"].ToString() + ". \n", letraNormal);
            p2 = new iTextSharp.text.Paragraph();
            p2.Alignment = Element.ALIGN_JUSTIFIED;
            p2.IndentationLeft = 20f;
            p2.Add(c2);
            Doc.Add(p2);
        }
        ///////////////////////////////////////////////////////////////////////////////

        DateTime fechaDesd = DateTime.Parse(dtMFormaPago.Rows[0]["FechaDesde"].ToString());
        DateTime fechaHast = DateTime.Parse(dtMFormaPago.Rows[0]["FechaHasta"].ToString());

        phrase = new iTextSharp.text.Phrase();
        c2 = new Chunk("\nCLÁUSULA TERCERA: DURACIÓN. - ", letraTitulo);
        phrase.Add(c2);


        c2 = new Chunk
        (" Los beneficios descritos en el presente instrumento estarán vigentes desde el día " + fechaDesd.Day + " de " +
        fechaDesd.ToString("MMMM", _culture) + " del " + fechaDesd.Year +
        " hasta el día " + +fechaHast.Day + " de " +
        fechaHast.ToString("MMMM", _culture) + " del " + fechaHast.Year + ". \n\n", letraNormal);
        phrase.Add(c2);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(phrase);
        Doc.Add(p2);


        ///////////////////////////////////////////////////////////////////////////////
        phrase = new iTextSharp.text.Phrase();
        c2 = new Chunk
        ("CLÁUSULA CUARTA: ACEPTACIÓN. -", letraTitulo);
        phrase.Add(c2);

        c2 = new Chunk
        ("Las Partes observarán y cumplirán con todas y cada una de las cláusulas del instrumento contractual de referencia, " +
        "las cuales conservan todo su valor y fuerza legal vinculatoria; y, libre y voluntariamente acuerdan y estipulan que el " +
        "presente Adendum cubre y regirá sobre el convenio de promoción y beneficios institucionales, así como a todos los documentos " +
        "que hayan servido como habilitantes entre las partes.\n\n", letraNormal);
        phrase.Add(c2);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(phrase);
        Doc.Add(p2);

        c2 = new Chunk
        ("Las partes se ratifican en toda y cada una de las cláusulas precedentes por así convenir a sus respectivos " +
        "intereses y para constancia y plena validez de lo estipulado firman el presente convenio en dos (2) " +
        "ejemplares de igual tenor y valor.  \n", letraNormal);
        //phrase.Add(c2);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(c2);
        Doc.Add(p2);

        Doc.NewPage();


        //-----DATOS CABECERA TABLA---
        var FontColor1 = new BaseColor(0, 127, 199);
        var FontColor2 = new BaseColor(254, 190, 41);
        iTextSharp.text.Font letraTitulos = FontFactory.GetFont("Tahoma", 11, iTextSharp.text.Font.BOLD, FontColor1);
        iTextSharp.text.Font letraTitulos2 = FontFactory.GetFont("Tahoma", 11, iTextSharp.text.Font.BOLD, FontColor2);

        PdfPTable tcab0 = new PdfPTable(2);
        tcab0.WidthPercentage = 100;
        tcab0.TotalWidth = page.Width - 120;
        //tcab.LockedWidth = true;
        tcab0.HorizontalAlignment = 0;
        float[] widthstcab0 = new float[] { .4f, .4f, };
        tcab0.SetWidths(widthstcab0);
        tcab0.SpacingBefore = 10f;


        /***** Datos del establecimiento */
        PdfPCell celT = new PdfPCell();
        p2 = new iTextSharp.text.Paragraph(new iTextSharp.text.Phrase(new Chunk(txtEstablecimiento.Text.ToUpper(), letraTitulo)));
        p2.Alignment = Element.ALIGN_CENTER;
        celT.AddElement(p2);


        tcab0 = new PdfPTable(2);
        tcab0.WidthPercentage = 100;
        tcab0.TotalWidth = page.Width - 120;
        //tcab.LockedWidth = true;
        tcab0.HorizontalAlignment = 0;
        tcab0.SetWidths(widthstcab0);
        tcab0.SpacingBefore = 10f;

        celT = new PdfPCell();
        p2 = new iTextSharp.text.Paragraph(new iTextSharp.text.Phrase(new Chunk("Por " + txtEstablecimiento.Text + "\n", letraTitulo)));
        p2.Alignment = Element.ALIGN_CENTER;
        celT.AddElement(p2);

        iTextSharp.text.Phrase d1 = new iTextSharp.text.Phrase();
        d1.Add(new Chunk("\n\n\n _______________________________\n" + sNomResponsableTmp + "\nREPRESENTANTE DEL CONVENIO\n", letraTitulo));
        d1.Add(new Chunk("REPRESENTANTE DEL CONVENIO. \n", letraTitulo));
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_CENTER;
        p2.Add(d1);

        celT.AddElement(p2);
        celT.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celT.HorizontalAlignment = Element.ALIGN_CENTER;
        //celT.Colspan = 2;
        tcab0.AddCell(celT);

        PdfPCell celT1 = new PdfPCell();
        p2 = new iTextSharp.text.Paragraph(new Phrase("Por la COOPERATIVA DE AHORRO Y CRÉDITO CREA LTDA\n", letraTitulo));
        p2.Alignment = Element.ALIGN_CENTER;
        celT1.AddElement(p2);

        iTextSharp.text.Phrase d2 = new iTextSharp.text.Phrase();
        //d2.Add(new Chunk("\n\n _______________________________\nIng. Fin. Magally Marquez R\n Administrador de Convenio\n", letraTitulo));
        if (((objUsario)Session["usuarios"]).SCodigoRol.ToString().Equals("OFI_SER_EL"))
        {
            d2.Add(new Chunk("\n\n _______________________________\nING. FIN. " + nombreCargo.ToUpper() + "\n " + usuarioCargo.ToUpper() + "\n", letraTitulo));
        }
        else
        {
            if (usuarioCargo.Equals(""))//Contratos realizados antes de la fecha de cambio: 29/01/2024
            {
                d2.Add(new Chunk("\n\n _______________________________\nING. FIN. MAGALLY MARQUEZ R\n Administrador de Convenio\n", letraTitulo));
            }
            else
            {
                d2.Add(new Chunk("\n\n _______________________________\n" + nombreCargo.ToUpper() + "\n " + usuarioCargo.ToUpper() + "\n", letraTitulo));
            }

        }
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_CENTER;
        p2.Add(d2);

        celT1.AddElement(p2);
        celT1.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celT1.HorizontalAlignment = Element.ALIGN_CENTER;
        //celT1.Colspan = 2;
        tcab0.AddCell(celT1);

        Doc.Add(tcab0);

        phrase = new iTextSharp.text.Phrase();
        //c2 = new Chunk("Revisado por: " + ((objUsario)Session["usuarios"]).SNomApe + ". \nConvenio_" + lblCodigoInstitucion.Text, letraNormal);
        c2 = new Chunk("Revisado por: " + nombreUsrCreaConvenio + ". \nConvenio_" + lblCodigoInstitucion.Text, letraNormal);

        phrase.Add(c2);
        p2 = new iTextSharp.text.Paragraph();
        p2.Alignment = Element.ALIGN_JUSTIFIED;
        p2.Add(phrase);
        Doc.Add(p2);

        Doc.Close();

        byte[] bytes = File.ReadAllBytes(fic);

        HttpContext.Current.Session["docBase64"] = Convert.ToBase64String(bytes);
        // Convertir el arreglo de bytes a una cadena Base64
        Response.Redirect("~/printxls.aspx?archivo=" + fic);
    }


    private HttpWebResponse configuraConexcionNextCloudPostedFile(HttpPostedFile file, string nombreArchivo, string extension, string urlDav, string usuarioDav, string passwordDav, HttpPostedFileBase archivoReducido)
    {
        HttpWebResponse response = null;
        try
        {
            ServicePointManager.ServerCertificateValidationCallback += delegate (object sender1, System.Security.Cryptography.X509Certificates.X509Certificate certificate,
            System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
            {
                return true;
            };
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            string url = "https://repodes.des.coopcrea.fin.ec/remote.php/dav/files/admin_tarjetas/"; //urlDav; ////
            string username = "admin_tarjetas"; //usuarioDav; // //
            string password = "Usuario2022"; //passwordDav;//// //
            NetworkCredential credencial = new NetworkCredential(username, password);

            // Configurar la solicitud HTTP para subir el archivo
            log.Info("*** RUTA SERVIDOR: " + url + rutaRepoComercioElectronico + nombreArchivo + extension);
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url + rutaRepoComercioElectronico + nombreArchivo + extension);
            request.Credentials = credencial;
            request.Method = "PUT";
            if (archivoReducido != null)
                request.ContentLength = archivoReducido.ContentLength;
            else
                request.ContentLength = file.ContentLength;

            // Copiar el contenido del archivo al cuerpo de la solicitud HTTP
            using (Stream requestStream = request.GetRequestStream())
            {
                if (archivoReducido != null)
                    archivoReducido.InputStream.CopyTo(requestStream);
                else
                    file.InputStream.CopyTo(requestStream);
            }

            // Obtener la respuesta HTTP
            response = (HttpWebResponse)request.GetResponse();
            response.Close();
            // Mostrar un mensaje de éxito
            log.Info("Resultado de subida nextcloud: " + response.StatusCode);
            OKMessageBox1.ShowMessage("El archivo se subio con exito");

        }
        catch (Exception ex)
        {
            response = null;
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Info("Ha ocurrido un error al momento de realizar la consulta. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: BilleteraElectronica");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI + "lineasssss: " + linea, "Exception : CONSULTA");
                return response;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return response;
            }
        }
        finally
        {
            response.Close();
        }
        return response;
    }

    private void GuardarImagenesEstablecimiento(string nombreImg, string tipoestab, string estadoImg, string codsucursal, string numImagen,
                                                string qrcolocado, string cantSucursal, string extArchivo, string provsucursal, string ciusucursal,
                                                string sector, string codigoInstitucion)
    {
        string sPV_Error, sError, sEtiqueta, sMensajeError;
        try
        {
            DataSet ds = (new clsBilleteraElectronica((objGeneral)Session["servidor"])).GuardaImagenEstablecimiento(nombreImg, tipoestab, estadoImg, codsucursal, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                                                    qrcolocado, cantSucursal, extArchivo, provsucursal, ciusucursal,
                                                                                                                    sector, codigoInstitucion, out sPV_Error, out sError);

            if (sPV_Error.Length != 0)
            {
                sEtiqueta = "MENSAJE_BD : " + codsucursal + " :codigoSucursal";
                sMensajeError = sPV_Error;
            }
            else
            {
                sEtiqueta = "Exito : " + codsucursal + " :codigoSucursal";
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

            sMensajeError = "Ha ocurrido un error al momento de " + codsucursal + " las Instituciones" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void GuardarContactoQr(string id, string correo, string celular, string estadoContactoQr, string nroContacto, string codsucursal)
    {
        string sPV_Error, sError, sEtiqueta, sMensajeError;
        try
        {
            DataSet ds = (new clsBilleteraElectronica((objGeneral)Session["servidor"]))
                    .GuardaContactoQrSucursal(id, correo, celular, estadoContactoQr, codsucursal,
                    ((objUsario)Session["usuarios"]).SCodigoUser, nroContacto, out sPV_Error, out sError);

            if (sPV_Error.Length != 0)
            {
                sEtiqueta = "MENSAJE_BD : " + codsucursal + " :codigoSucursal";
                sMensajeError = sPV_Error;
            }
            else
            {
                sEtiqueta = "ERROR : " + codsucursal + " :codigoSucursal";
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

            sMensajeError = "Ha ocurrido un error al momento de guardar contactos qr " + codsucursal + " las sucursales" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private string validaFormatoImagenSucursal()
    {
        string respuesta = "-1";
        int contadorImagenSucursal = 0;
        HttpFileCollection upfiles = Request.Files;

        string nombreArchivo = Path.GetFileName(FileUpload3.FileName);

        for (int i = 0; i < upfiles.Count; i++)
        {
            if (upfiles.GetKey(i) == "ctl00$MainContent$FileUpload1")
            {
                HttpPostedFile hpf = upfiles[i];

                if (hpf.ContentType != "image/png" && hpf.ContentType != "image/jpg" && hpf.ContentType != "image/jpeg")
                {
                    respuesta = "0";//1.- Formato no Valido Establecimiento
                }

                if (hpf.FileName.ToString().Equals(""))
                {
                    respuesta = "-1";
                }
            }

            if (upfiles.GetKey(i) == "ctl00$MainContent$FileUploadSucursal")
            {
                HttpPostedFile hpf = upfiles[i];

                if (hpf.ContentType != "image/png" && hpf.ContentType != "image/jpg" && hpf.ContentType != "image/jpeg")
                {
                    respuesta = "1";//1.- Formato no Valido para sucursal
                }
                else
                {
                    contadorImagenSucursal++;
                }
                if (hpf.FileName.ToString().Equals(""))
                {
                    respuesta = "-1";
                }

            }
        }

        if (ImageSuc1.ImageUrl != "")
        {
            contadorImagenSucursal++;
            divFileUpload3.Visible = false;
        }
        if (ImageSuc2.ImageUrl != "")
        {
            contadorImagenSucursal++;
            divFileUpload3.Visible = false;
        }
        if (ImageSuc3.ImageUrl != "")
        {
            contadorImagenSucursal++;
            divFileUpload3.Visible = false;
        }
        if (ImageSuc4.ImageUrl != "")
        {
            contadorImagenSucursal++;
            divFileUpload3.Visible = false;
        }

        if (ImageLogo.ImageUrl != "")
        {
            contadorImagenSucursal++;
            divFileUpload3.Visible = false;
        }



        if (contadorImagenSucursal < Convert.ToInt32(nroMinimoImg) || contadorImagenSucursal > Convert.ToInt32(nroMaximoImg))
        {
            respuesta = "2";//2.- Número de imagenes no aceptado para sucursal
        }
        return respuesta;
    }

    protected void btnAceptar_Click(object sender, EventArgs e)
    {

    }


    public async void getClienteNextCloud(string nombreImagen, string extImagen, int contadorImagen, string urlDav, string usuarioDav, string passwordDav)
    {
        try
        {
            ServicePointManager.ServerCertificateValidationCallback += delegate (object sender1, System.Security.Cryptography.X509Certificates.X509Certificate certificate,
            System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
            {
                return true;
            };
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            string url = "https://repodes.des.coopcrea.fin.ec/remote.php/dav/files/admin_tarjetas/"; //urlDav;//
            string username = "admin_tarjetas"; //usuarioDav;//
            string password = "Usuario2022"; //passwordDav;//

            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(url + username);
            cliente.DefaultRequestHeaders.Add("Authorization", "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes(username + ":" + password)));

            var response = await cliente.GetAsync("COMERCIO_ELECTRONICO/" + nombreImagen + extImagen);
            if (response.IsSuccessStatusCode)
            {
                byte[] imagenBytes;
                byte[] bytes = await response.Content.ReadAsByteArrayAsync();
                string imagen64 = Convert.ToBase64String(bytes);

                if (contadorImagen == 0)
                {
                    txtImgSucHdn1.Text = imagen64;
                    ImageSuc1.ImageUrl = "data:image/png;base64," + txtImgSucHdn1.Text;
                }
                if (contadorImagen == 1)
                {
                    txtImgSucHdn2.Text = imagen64;
                    ImageSuc2.ImageUrl = "data:image/png;base64," + txtImgSucHdn2.Text;
                }
                if (contadorImagen == 2)
                {
                    txtImgSucHdn3.Text = imagen64;
                    ImageSuc3.ImageUrl = "data:image/png;base64," + txtImgSucHdn3.Text;
                }
                if (contadorImagen == 3)
                {
                    txtImgSucHdn4.Text = imagen64;
                    ImageSuc4.ImageUrl = "data:image/png;base64," + txtImgSucHdn4.Text;
                }
            }

            if (ImageSuc1.ImageUrl != "")
            {
                divFileUpload3.Visible = false;
            }
            else
            {
                divFileUpload3.Visible = true;
            }

        }

        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de realizar la consulta getClienteNextCloud. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: BilleteraElectronica");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI + "CREDENDIALES DE SERVIDDOR DAV", "Exception : CONSULTA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }


        }
    }

    protected void btnSucQrColocado_Click(object sender, EventArgs e)
    {
        if (!txtQrColocadosDetalle.Text.Equals(""))
        {
            lblTituloNroQr.Text = txtQrColocadosDetalle.Text;
            ModalPopupExtender6.Show();
        }
        else
        {
            OKMessageBox1.ShowMessage("Debe de escribir un número de QR para proceder");
        }

    }

    protected void btnAgregaContacto_Click(object sender, EventArgs e)
    {
        try
        {

            if (txtQrCelular.Text.Length < 10 && txtQrCelular.Text.Length > 13)
            {
                OKMessageBox1.ShowMessage("Debe ingresar al menos 12 numeros");
                return;

            }

            if (grdContactoQr.Rows.Count < Convert.ToInt32(txtQrColocadosDetalle.Text))
            {
                AgregaFilaVacia("A");
                ModalPopupExtender6.Show();
                txtQrCorreo.Text = "";
                txtQrCelular.Text = "";
            }
            else
            {
                OKMessageBox1.ShowMessage("No se puede agregar mas qrs");
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de realizar la consulta agregar codigo qr. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: BilleteraElectronica");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI + "EEEEEE IF", "Exception : CONSULTA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI + "EEEEEEEE", sEtiquetaAUDI + "EEEEEEEEEEE");
                return;
            }
        }

    }

    private DataTable estructuraContactoQr()
    {
        DataTable medTabla = new DataTable();
        medTabla.Columns.Add("Id", typeof(Int32));
        medTabla.Columns.Add("Correo", typeof(string));
        medTabla.Columns.Add("Celular", typeof(string));
        medTabla.Columns.Add("Numero_contacto", typeof(string));
        medTabla.Columns.Add("CBSC_IDENTIFICADOR_QR", typeof(string));
        return medTabla;
    }

    private void AgregaFilaVacia(string tipo)
    {
        DataTable dt = null;
        dt = estructuraContactoQr();

        DataRow dr;
        string strIdQr = "";
        string strCorreoQr = txtQrCorreo.Text;
        string strCelularQr = txtQrCelular.Text;


        if (grdContactoQr.Rows.Count > 0)
        {
            ViewState["DataTemp"] = dt;
        }

        if (ViewState["DataTemp"] == null)
        {
            dr = dt.NewRow();
            dr[0] = 1;
            dr[1] = strCorreoQr;
            dr[2] = strCelularQr;
            dt.Rows.Add(dr);
            ViewState["DataTemp"] = dt;
        }
        else
        {
            int n = 1;
            int secuenciaBase = 0;

            foreach (GridViewRow row in this.grdContactoQr.Rows)
            {
                TextBox txtId = (TextBox)row.FindControl("txtContactoQrId");
                TextBox txtCorQr = (TextBox)row.FindControl("txtCorreoQr");
                TextBox txtCelQr = (TextBox)row.FindControl("txtCelularQr");
                dr = dt.NewRow();
                dr[0] = Convert.ToInt32(txtId.Text.ToString());
                dr[1] = txtCorQr.Text.ToString();
                dr[2] = txtCelQr.Text.ToString();
                dr[3] = this.grdContactoQr.Rows.Count;
                dt.Rows.Add(dr);
                n += 1;
                secuenciaBase = Convert.ToInt32(txtId.Text.ToString()) + 1;
            }
            //n = grdContactoQr.txtId.+ 1;
            if (tipo == "A")
            {
                ViewState["DataTemp"] = dt;
                dr = dt.NewRow();
                dr[0] = secuenciaBase;// n;// strIdQr;
                dr[1] = strCorreoQr;
                dr[2] = strCelularQr;
                dr[3] = grdContactoQr.Rows.Count + 1;
                dt.Rows.Add(dr);
            }

            ViewState["DataTemp"] = dt;
        }
        this.grdContactoQr.DataSource = ViewState["DataTemp"];
        this.grdContactoQr.DataBind();
    }


    private DataSet getDAtaImagenComercio(string scodigoSucursal, string stipoSucursal, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            //DataSet ds = (new clsBilleteraElectronica((objGeneral)Session["servidor"])).BUsquedaDataImagenesComercio(scodigoSucursal, stipoSucursal, out sPVError, out sError);
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql(" select id_imagen_sucursal, nombre_imagen, EXTENSION_IMAGEN  "
                                                                                              + " from coopcrea.capta_billelect_sucursal_imagen "
                                                                                              + " where ID_SUCURSAL_BILLELECT = " + scodigoSucursal
                                                                                              + " and tipo_imagen = '" + stipoSucursal + "'"
                                                                                              + " and estado_imagen='A' ", out sError));
            if (sError.Length == 0)
            {
                return ds;
            }
            else
            {
                sEtiqueta = "MENSAJE BD : IMAGENES";
                sMensajeError = sError;
                return null;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar las imagenes de la sucursal. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Billetera Electrónica.");

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
            return null;
        }
    }

    private DataSet getRutaDavBilleteraElectronica(string scodigo, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            //DataSet ds = (new clsBilleteraElectronica((objGeneral)Session["servidor"])).BUsquedaRutaDavBilleteraElectroncia(scodigo, out sPVError, out sError);
            DataSet dsDav = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select URL, USUARIO, CONTRASENA from tc_credenciales where codigo = " + scodigo, out sError));
            if (sError.Length == 0)
            {
                return dsDav;
            }
            else
            {
                sEtiqueta = "MENSAJE BD : IMAGENES";
                sMensajeError = sError;
                return null;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la ruta DAV de Billetera Electrónica. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Billetera Electrónica.");

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
            return null;
        }
    }

    private void getContactoQrSucursal(string scodSucursal, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            //DataSet ds = (new clsBilleteraElectronica((objGeneral)Session["servidor"])).ObtenerDetalleContactoQr(scodSucursal, out sPVError, out sError);
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select ID_CONTACTOQR_SUCURSAL as id, CORREO_ELECTRONICO as correo, CELULAR as celular, numero_contacto, CBSC_IDENTIFICADOR_QR "
                                                                                              + "from capta_billelect_sucursal_contactosqr where id_sucursal_billelect = PV_CODIGOSUC and estado_contactoqr = 'A' ", out sError));
            if (sError.Length == 0)
            {
                txtQrColocadosDetalle.Text = ds.Tables[0].Rows.Count + "";
                lblTituloNroQr.Text = ds.Tables[0].Rows.Count + "";

                grdContactoQr.DataSource = ds.Tables[0];
                grdContactoQr.DataBind();
            }
            else
            {
                sEtiqueta = "MENSAJE BD : IMAGENES";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la ruta DAV de Billetera Electrónica. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Billetera Electrónica.");

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
        }

    }

    private string validaFormatoImagenEstablecimiento()
    {
        string respuesta = "-1";
        int contadorImagenes = 0;
        HttpFileCollection upfiles = Request.Files;

        string heig = FileUpload1.Height.Value.ToString();
        string widt = FileUpload1.Width.ToString();
        int h = FileUpload1.PostedFile.ContentLength;

        int fileSize = FileUpload1.PostedFile.ContentLength;

        if (ImageSuc1.ImageUrl == "")
        {
            for (int i = 0; i < upfiles.Count; i++)
            {
                if (upfiles.GetKey(i) == "ctl00$MainContent$FileUpload1")
                {
                    HttpPostedFile hpf = upfiles[i];
                    if (hpf.ContentType != "image/png" && hpf.ContentType != "image/jpg" && hpf.ContentType != "image/jpeg")
                    {
                        respuesta = "1";//1.- Formato no Valido para sucursal
                    }
                    if (hpf.FileName.ToString().Equals(""))
                    {
                        respuesta = "-1";
                    }
                }
                if (upfiles.GetKey(i) == "ctl00$MainContent$FileUpload3")
                {
                    HttpPostedFile hpf = upfiles[i];

                    if (hpf.ContentType != "image/png" && hpf.ContentType != "image/jpg" && hpf.ContentType != "image/jpeg")
                    {
                        respuesta = "1";//1.- Formato no Valido Establecimiento
                    }

                    if (hpf.ContentType != "image/png" && hpf.ContentType != "image/jpg" && hpf.ContentType != "image/jpeg")
                    {
                        respuesta = "1";//1.- Formato no Valido para sucursal
                    }
                    else
                    {
                        contadorImagenes++;
                    }
                    if (hpf.FileName.ToString().Equals(""))
                    {
                        respuesta = "-1";
                    }

                }
            }
        }
        else
        {


        }


        if (ImageSuc1.ImageUrl != "")
        {
            contadorImagenes = 0;
            contadorImagenes++;
            divFileUpload3.Visible = false;
        }
        if (ImageSuc2.ImageUrl != "")
        {
            contadorImagenes++;
            divFileUpload3.Visible = false;
        }
        if (ImageSuc3.ImageUrl != "")
        {
            contadorImagenes++;
            divFileUpload3.Visible = false;
        }
        if (ImageSuc4.ImageUrl != "")
        {
            contadorImagenes++;
            divFileUpload3.Visible = false;
        }

        if (ImageLogo.ImageUrl != "")
        {
            contadorImagenes++;
            divFileUpload3.Visible = false;
        }

        if (contadorImagenes < Convert.ToInt32(nroMinimoImg) || contadorImagenes > Convert.ToInt32(nroMaximoImg))
        {
            respuesta = "2";//2.- Número de imagenes no aceptado
        }

        return respuesta;
    }

    protected void ddlProvinciaSuc_SelectedIndexChanged(object sender, EventArgs e)
    {
        var sIdProvincia = ddlProvinciaSuc.SelectedValue;

        string sMensajeError, sEtiqueta;
        DataTable respuesta = getCiudad(sIdProvincia, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            return;
        }
        else
        {
            ddlCiudadSuc.DataSource = respuesta;
            ddlCiudadSuc.DataValueField = "Id";
            ddlCiudadSuc.DataTextField = "Descripcion";
            ddlCiudadSuc.DataBind();
        }
    }

    protected void chkfcbk_CheckedChanged(object sender, EventArgs e)
    {
        if (chkfcbk.Checked == true)
        {
            txtfcbk.Visible = true;
        }
        else
        {
            txtfcbk.Visible = false;
        }
    }

    protected void chktktk_CheckedChanged(object sender, EventArgs e)
    {
        if (chktktk.Checked == true)
        {
            txttktk.Visible = true;
        }
        else
        {
            txttktk.Visible = false;
        }
    }

    protected void chktwttr_CheckedChanged(object sender, EventArgs e)
    {
        if (chktwttr.Checked == true)
        {
            txttwttr.Visible = true;
        }
        else
        {
            txttwttr.Visible = false;
        }
    }

    protected void chkinst_CheckedChanged(object sender, EventArgs e)
    {
        if (chkinst.Checked == true)
        {
            txtinst.Visible = true;
        }
        else
        {
            txtinst.Visible = false;
        }
    }

    protected void chkytb_CheckedChanged(object sender, EventArgs e)
    {
        if (chkytb.Checked == true)
        {
            txtytb.Visible = true;
        }
        else
        {
            txtytb.Visible = false;
        }
    }

    private void GuardaRedesSocialesEstablecimiento(string sCodigoInstitucion, string sRedFacebook, string sRedTiktok, string sRedTwitter, string sRedInstagram, string sRedYoutube)
    {
        string sPV_Error, sError, sEtiqueta, sMensajeError;
        try
        {
            DataSet ds = (new clsBilleteraElectronica((objGeneral)Session["servidor"])).GuardaRedesSocialesEstablecimiento(sCodigoInstitucion, sRedFacebook, sRedTiktok, sRedTwitter, sRedInstagram, sRedYoutube, out sPV_Error, out sError);

            if (sPV_Error.Length != 0)
            {
                sEtiqueta = "MENSAJE_BD : " + sCodigoInstitucion + " :sCodigoInstitucion";
                sMensajeError = sPV_Error;
            }
            else
            {
                sEtiqueta = "ERROR : " + sCodigoInstitucion + " :sCodigoInstitucion";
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

            sMensajeError = "Ha ocurrido un error al momento de " + sCodigoInstitucion + " las Instituciones" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    protected void ctmValidaFileUpload1_ServerValidate(object source, ServerValidateEventArgs args)
    {
        if (FileUpload1.FileBytes.Length > 1024)
        {
            args.IsValid = true;
        }
        else
        {
            args.IsValid = false;
        }
    }

    public void getGeneraQRPorCaja(int indice)
    {
        string strCodigoCaja = ((Label)grdContactoQr.Rows[indice].FindControl("lblStrCodQr")).Text; ;
        sCBS_ID_QR = ((Label)grdSucursalesBilletera.Rows[int.Parse(lblTempSuc.Text)].FindControl("lblcbs_id_qr")).Text;
        txtUrlQR = ((Label)grdSucursalesBilletera.Rows[int.Parse(lblTempSuc.Text)].FindControl("lburl_qr")).Text;

        if (strCodigoCaja.Equals(""))
        {
            OKMessageBox1.ShowMessage("No existe un codigoqr GENERADO para este contacto, actualice primero la información");
            return;
        }

        b64CodigoQR = getCajaQR64(txtUrlQR, strCodigoCaja);

        imgQR.ImageUrl = "data:image/png;base64," + b64CodigoQR;
        Label15.Text = "Visor de Código QR Contacto Registrado: " + strCodigoCaja;
        Label15.Attributes["style"] = "color: blue; font-size: larger;";
        ModalPopupExtenderQR.Show();
    }

    private string getCajaQR64(string urlQr, string textQr)
    {
        string url = urlQr ?? "https://crea.fin.ec/pagoAgil/comercios/";
        string tmp = "";
        try
        {
            /* Genera el codigo QR */
            var qrEncoder = new QrEncoder(ErrorCorrectionLevel.H);
            var qrCode = qrEncoder.Encode(url + textQr);

            var renderer = new GraphicsRenderer(new FixedModuleSize(5, QuietZoneModules.Two), Brushes.Black, Brushes.White);
            using (MemoryStream ms = new MemoryStream())
            {
                renderer.WriteToStream(qrCode.Matrix, ImageFormat.Png, ms);
                tmp = Convert.ToBase64String(ms.ToArray());
            }
        }
        catch
        {
        }
        return tmp;
    }

    protected void grdContactoQr_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "select")
        {
            int index = int.Parse(e.CommandArgument.ToString());
            getGeneraQRPorCaja(index);
        }
    }

    protected void grdContactoQr_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int rowIndice = e.RowIndex;
        DataTable dt = (DataTable)ViewState["DataTemp"];
        dt.Rows.RemoveAt(rowIndice);

        ViewState["DataTemp"] = dt;

        grdContactoQr.DataSource = dt;
        grdContactoQr.DataBind();

        ModalPopupExtender6.Show();
    }

    protected void btnSubidaMasivo_Click(object sender, EventArgs e)//Para visualizar hay que modificar el panel: pnlSubidaMasivo a true
    {
        string extArchivo = "";
        byte[] image1 = new byte[0];
        try
        {
            HttpFileCollection upfilesMasivo = Request.Files;

            for (int i = 0; i < upfilesMasivo.Count; i++)
            {

                if (upfilesMasivo.GetKey(i) == "ctl00$MainContent$FileUploadMasivo")
                {
                    HttpPostedFile hpf = upfilesMasivo[i];

                    string nombreArchivo = hpf.FileName;
                    string[] arrayIdInstitucion = nombreArchivo.Split('_');

                    if (hpf.FileName.Contains("png"))
                        extArchivo = ".png";
                    if (hpf.FileName.Contains("jpeg") || hpf.FileName.Contains("jpg"))
                        extArchivo = ".jpg";

                    if (!hpf.FileName.ToString().Equals(""))
                    {
                        using (BinaryReader reader1 = new BinaryReader(hpf.InputStream))
                        {
                            image1 = reader1.ReadBytes(hpf.ContentLength);

                            DataSet ds = (new clsBilleteraElectronica((objGeneral)Session["servidor"])).GuardaImagenLogoMasivo(arrayIdInstitucion[0], image1, out sPV_Error, out sError);
                        }
                    }
                }
            }


        }
        catch (Exception ex)
        {

        }
    }

    public HttpPostedFileBase compresionImagenes(HttpPostedFile postFile)
    {
        HttpPostedFileBase fileReducida = null;
        try
        {
            using (var imagenRedimension = System.Drawing.Image.FromStream(postFile.InputStream))
            {
                int nuevoAncho = Convert.ToInt32(nuevoAnchoImagen);//250
                int nuevoalto = Convert.ToInt32(nuevoAltoImagen);//250

                using (var nuevoBitmap = new System.Drawing.Bitmap(nuevoAncho, nuevoalto))
                {
                    using (var graf = System.Drawing.Graphics.FromImage(nuevoBitmap))
                    {
                        graf.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        graf.DrawImage(imagenRedimension, 0, 0, nuevoAncho, nuevoalto);
                    }
                    using (var memoryStreamRedimension = new System.IO.MemoryStream())
                    {
                        nuevoBitmap.Save(memoryStreamRedimension, System.Drawing.Imaging.ImageFormat.Jpeg);
                        byte[] imagenFinalReducida = memoryStreamRedimension.ToArray();
                        fileReducida = (HttpPostedFileBase)new HttpPostedFileBaseCustom(new MemoryStream(imagenFinalReducida), "image/jpg", "Reducida.jpg");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            fileReducida = null;
        }
        return fileReducida;
    }

    private int contadorImagenesSucursal()
    {
        int contadorImagenSucursal = 0;
        if (ImageSuc1.ImageUrl != "")
        {
            contadorImagenSucursal++;
            divFileUpload3.Visible = false;
        }
        if (ImageSuc2.ImageUrl != "")
        {
            contadorImagenSucursal++;
            divFileUpload3.Visible = false;
        }
        if (ImageSuc3.ImageUrl != "")
        {
            contadorImagenSucursal++;
            divFileUpload3.Visible = false;
        }
        if (ImageSuc4.ImageUrl != "")
        {
            contadorImagenSucursal++;
            divFileUpload3.Visible = false;
        }

        if (ImageLogo.ImageUrl != "")
        {
            contadorImagenSucursal++;
            divFileUpload3.Visible = false;
        }
        return contadorImagenSucursal;
    }


    // 24-03-2024
    // Requerimiento billetera movil

    protected void btnGenerarQR(object sender, EventArgs e)
    {
        btnCrearConv.Enabled = true;
        ddlEstado.Enabled = false;
        txtEstablecimiento.Enabled = false;
        txtDiasAtencion.Enabled = false;
        txtHorarioAtencion.Enabled = false;
        txtFechaVigIni.Enabled = false;
        txtFechaVigFinal.Enabled = false;
        txtResponsableIns.Enabled = false;
        txtTelfInstitucion.Enabled = false;
        grdFormasPago.Enabled = false;
        ddlCategoriaServ.Enabled = false;
        ddlActividadPrinServ.Enabled = false;
        txtDescActividad.Enabled = false;
        grdMetodoControlComercio.Enabled = false;
        ddlColocacionQr.Enabled = false;
        ddlColocacionRompe.Enabled = false;
        txtFechaColocacion.Enabled = false;

        ddlProvincia.Enabled = false;
        ddlCiudad.Enabled = false;
        txtLatitud.Enabled = false;
        txtLongitud.Enabled = false;
        txtUrlInstitucion.Enabled = false;
        txtRedesInstitucion.Enabled = false;
        txtObservaciones.Enabled = false;
        grdTipoContrato.Enabled = false;

        /*
        try
        {

            lblBase64.Text = getQR64(null, txtSocio.Text, false);

            //ScriptManager.RegisterStartupScript(this, GetType(), "AlmacenarEnLocalStorage",
            ;// "localStorage.setItem('base64', '" + lblBase64.Text + "');", true);

            HttpContext.Current.Session["base64"] = lblBase64.Text;

            string sQrBase64 = "";
            IframeDOCUPDF.Attributes["src"] = "PopUpDocBilletera.aspx?sQRbase64=" + sQrBase64 + "&sCodigoSocio=" + txtSocio.Text + "&sNombreInsti=" + txtNombreInstitucion.Text;
            ModalPopupExtender_DOCUPDF.Show();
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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VISUALIZAR PDF CONSULTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VISUALIZAR PDF CONSULTAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }*/
    }

    protected void btnCrearConvenio(object sender, EventArgs e)
    {

        ddlEstado.Enabled = true;
        txtEstablecimiento.Enabled = true;
        txtDiasAtencion.Enabled = true;
        txtHorarioAtencion.Enabled = true;
        txtFechaVigIni.Enabled = true;
        txtFechaVigFinal.Enabled = true;
        txtResponsableIns.Enabled = true;
        txtTelfInstitucion.Enabled = true;
        grdFormasPago.Enabled = true;
        ddlCategoriaServ.Enabled = true;
        //ddlActividadPrinServ.Enabled = true;
        txtDescActividad.Enabled = true;
        grdMetodoControlComercio.Enabled = true;
        ddlColocacionQr.Enabled = true;
        ddlColocacionRompe.Enabled = true;
        //txtFechaColocacion.Enabled = true;

        ddlProvincia.Enabled = true;
        ddlCiudad.Enabled = true;
        txtLatitud.Enabled = true;
        txtLongitud.Enabled = true;
        txtUrlInstitucion.Enabled = true;
        txtRedesInstitucion.Enabled = true;
        txtObservaciones.Enabled = true;
        grdTipoContrato.Enabled = true;

        //ddlEstado.Items[1].Enabled = false;
        //ddlEstado.Items[2].Enabled = false;

    }

    protected void ddlQrColocado_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlColocacionQr.SelectedValue.Equals("S"))
        {
            txtFechaColocacion.Visible = true;
            imgPopupFechaColoc.Visible = true;
            lblFechaColoca.Visible = true;
        }
        else
        {
            if (ddlColocacionRompe.SelectedValue.Equals("S"))
            {
                txtFechaColocacion.Visible = true;
                imgPopupFechaColoc.Visible = true;
                lblFechaColoca.Visible = true;
            }
            else
            {
                txtFechaColocacion.Visible = false;
                imgPopupFechaColoc.Visible = false;
                lblFechaColoca.Visible = false;
            }
        }
    }

    protected void ddlRompeColocado_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlColocacionQr.SelectedValue.Equals("S"))
        {
            txtFechaColocacion.Visible = true;
            imgPopupFechaColoc.Visible = true;
            lblFechaColoca.Visible = true;
        }
        else
        {
            if (ddlColocacionRompe.SelectedValue.Equals("S"))
            {
                txtFechaColocacion.Visible = true;
                imgPopupFechaColoc.Visible = true;
                lblFechaColoca.Visible = true;
            }
            else
            {
                txtFechaColocacion.Visible = false;
                imgPopupFechaColoc.Visible = false;
                lblFechaColoca.Visible = false;
            }
        }
    }

    protected void LinkButtonMapa_Click(object sender, EventArgs e)
    {
        try
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "VER MAPA", "marcarUbicacion('" + txtLatitud.Text + "','" + txtLongitud.Text + "');", true);
        }
        catch (Exception ex)
        {

        }
    }

    protected void txtLatitud_TextChanged(object sender, EventArgs e)
    {
        txtLatitud.Text = txtLatitud.Text.Trim();

    }

    protected void txtLongitud_TextChanged(object sender, EventArgs e)
    {
        txtLongitud.Text = txtLongitud.Text.Trim();
    }

    protected void txtFechaVigIni_TextChanged(object sender, EventArgs e)
    {
        DateTime inputDate;
        if (DateTime.TryParse(txtFechaVigIni.Text, out inputDate))
        {
            if (inputDate < DateTime.Today)
            {
                // La fecha es inferior a la fecha de hoy
                OKMessageBox1.ShowMessage("La fecha de inicio del convenio no es válida...");
            }
            else
            {
                // La fecha es válida

            }
        }
        else
        {
            // El texto no es una fecha válida
            OKMessageBox1.ShowMessage("La fecha de inicio del convenio no es válida");
        }
    }

    protected void txtFechaVigFinal_TextChanged(object sender, EventArgs e)
    {
        DateTime startDate;
        DateTime endDate;

        if (DateTime.TryParse(txtFechaVigIni.Text, out startDate) && DateTime.TryParse(txtFechaVigFinal.Text, out endDate))
        {
            if (endDate <= startDate)
            {
                OKMessageBox1.ShowMessage("La fecha de finalización del convenio no es válida");
            }
            else
            {
                // La fecha es válida
            }
        }
        else
        {
            // Alguna de las fechas no es válida
            OKMessageBox1.ShowMessage("La fecha de finalización del convenio no es válida");
        }
    }


    protected void txtFechaVigIniBenef_TextChanged(object sender, EventArgs e)
    {
        DateTime inputDate;
        string fdesdeBase = "";
        string benefDesde = "";

        //DataTable dtMFormaPago = getDTFormasPagoSelect("NO");
        DataTable dtMFormaPago = getFormaPagoBeneficios();
        if (dtMFormaPago != null && dtMFormaPago.Rows.Count > 0)
        {
            //ruc = "SI";
            foreach (DataRow dr in dtMFormaPago.Rows)
            {
                fdesdeBase = dr["FECHA_DESDE"] != null ? dr["FECHA_DESDE"].ToString().ToUpper() : "";
            }
        }
        foreach (GridViewRow row in grdFormasPago.Rows)
        {
            if (row.RowType == DataControlRowType.DataRow)
            {
                CheckBox chkRow = (row.Cells[0].FindControl("cbxSelectFP") as CheckBox);
                if (chkRow.Checked)
                {
                    benefDesde = (row.Cells[0].FindControl("txtBeneficioDesde") as TextBox).Text;

                    if (DateTime.TryParse((row.Cells[0].FindControl("txtBeneficioDesde") as TextBox).Text, out inputDate))
                    {
                        if (inputDate < DateTime.Today)
                        {
                            // La fecha es inferior a la fecha de hoy
                            OKMessageBox1.ShowMessage("La fecha seleccionada: " + benefDesde + " NO PUEDE SER MENOR a la fecha actual");
                            (row.Cells[0].FindControl("txtBeneficioDesde") as TextBox).Text = fdesdeBase;
                        }
                        else
                        {
                            // La fecha es válida

                        }
                    }
                    else
                    {
                        // El texto no es una fecha válida
                        OKMessageBox1.ShowMessage("La fecha de inicio del beneficio no es válida");
                        //(row.Cells[0].FindControl("txtBeneficioDesde") as TextBox).Text = System.DateTime.Now.ToString("dd/MM/yyyy");
                    }

                }

            }

        }
        if (!fdesdeBase.Equals(benefDesde))
            lblverificaCambio.Text = "SI";
        else
            lblverificaCambio.Text = "NO";
    }

    protected void txtFechaVigFinalBenef_TextChanged(object sender, EventArgs e)
    {
        DateTime startDate;
        DateTime endDate;
        string fdesdeBase = "", fhastaBase = "", benefDesde = "", benefHasta = "";

        DataTable dtMFormaPago = getFormaPagoBeneficios();
        if (dtMFormaPago != null && dtMFormaPago.Rows.Count > 0)
        {
            foreach (DataRow dr in dtMFormaPago.Rows)
            {
                fdesdeBase = dr["FECHA_DESDE"] != null ? dr["FECHA_DESDE"].ToString().ToUpper() : "";
                fhastaBase = dr["FECHA_HASTA"] != null ? dr["FECHA_HASTA"].ToString().ToUpper() : "";
            }
        }

        foreach (GridViewRow row in grdFormasPago.Rows)
        {
            if (row.RowType == DataControlRowType.DataRow)
            {
                CheckBox chkRow = (row.Cells[0].FindControl("cbxSelectFP") as CheckBox);
                if (chkRow.Checked)
                {
                    benefDesde = (row.Cells[0].FindControl("txtBeneficioDesde") as TextBox).Text;
                    benefHasta = (row.Cells[0].FindControl("txtBeneficioHasta") as TextBox).Text;
                    if (DateTime.TryParse(benefDesde, out startDate) && DateTime.TryParse(benefHasta, out endDate))
                    {
                        if (endDate < startDate)
                        {
                            OKMessageBox1.ShowMessage("La fecha de finalización seleccionada: " + benefHasta + " NO PUEDE SER MENOR a la fecha de inicio.");
                            (row.Cells[0].FindControl("txtBeneficioHasta") as TextBox).Text = fhastaBase;
                        }
                    }
                }
            }
        }
        if (!fhastaBase.Equals(benefHasta))
            lblverificaCambio.Text = "SI";
        else
            lblverificaCambio.Text = "NO";
    }

    protected void txtFechaColocacion_TextChanged(object sender, EventArgs e)
    {
        DateTime inputDate;
        if (DateTime.TryParse(txtFechaColocacion.Text, out inputDate))
        {
            if (inputDate < DateTime.Today)
            {
                // La fecha es inferior a la fecha de hoy
                OKMessageBox1.ShowMessage("La fecha de colocación no es válida");
            }
            else
            {
                // La fecha es válida

            }
        }
        else
        {
            // El texto no es una fecha válida
            OKMessageBox1.ShowMessage("La fecha de colocación no es válida");
        }
    }
    protected void UploadButton_Click(object sender, EventArgs e)
    {
        if (FileUpload1.HasFile)
        {
            // Leer bytes del archivo subido
            byte[] fileBytes = FileUpload1.FileBytes;

            // Guardar la imagen en un formato adecuado para el control Image
            string base64Image = Convert.ToBase64String(fileBytes);
            lblLogoHdn.Text = "data:image/png;base64," + base64Image;
            ImageLogo.ImageUrl = lblLogoHdn.Text;

            // Guardar la imagen en el sistema de archivos 
            //string filePath = Server.MapPath("~/UploadedImages/" + FileUpload1.FileName);
            //FileUpload1.SaveAs(filePath);
            //ImageLogo.ImageUrl = ResolveUrl("~/UploadedImages/" + FileUpload1.FileName);
        }
    }

    private Boolean validarAdendumAGrabar()
    {
        Boolean respuesta = true;
        DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT a.ID FROM COOPCREA.CAPTA_BILLELECT_INST_FP_BENEFICIO a  "
                                                                                 + "WHERE A.CODIGO_INSTITUCION = " + lblCodigoInstitucion.Text, out sError));
        if (ds.Tables[0].Rows.Count == 1)
        {
            btnImprimirAdendum.Enabled = false;
            respuesta = false;
        }
        return respuesta;
    }

    protected void ddlBeneficio_TextChanged(object sender, EventArgs e)
    {

    }

    protected void txtBeneficioFp_TextChanged(object sender, EventArgs e)
    {
        string fdescripcionBase = "";
        string fdescripcionFormulario = "";


        DataTable dtMFormaPago = getFormaPagoBeneficios();
        if (dtMFormaPago != null && dtMFormaPago.Rows.Count > 0)
        {
            //ruc = "SI";
            foreach (DataRow dr in dtMFormaPago.Rows)
            {
                fdescripcionBase = dr["DESCRIPCION"] != null ? dr["DESCRIPCION"].ToString().ToUpper() : "";

            }

        }

        foreach (GridViewRow row in grdFormasPago.Rows)
        {
            if (row.RowType == DataControlRowType.DataRow)
            {
                CheckBox chkRow = (row.Cells[0].FindControl("cbxSelectFP") as CheckBox);
                if (chkRow.Checked)
                {
                    fdescripcionFormulario = (row.Cells[0].FindControl("txtBeneficioFp") as TextBox).Text;
                }
            }
        }

        /*if (fdescripcionBase == "") 
        {
            lblverificaCambio.Text = "NO";
            return;
        }*/

        if (!fdescripcionBase.Equals(fdescripcionFormulario))
            lblverificaCambio.Text = "SI";
        else
            lblverificaCambio.Text = "NO";




    }

    private DataTable getFormaPagoBeneficios()
    {
        DataTable dt = null;
        try
        {
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT a.CODIGO_FP, a.DESCRIPCION, a.TIPO_BENEFICIO, to_char(a.FECHA_DESDE,'dd/MM/yyyy') as FECHA_DESDE, to_char(a.FECHA_HASTA,'dd/MM/yyyy') as FECHA_HASTA "
                                                                                             + "FROM COOPCREA.CAPTA_BILLELECT_INST_FP_BENEFICIO a "
                                                                                             + "WHERE A.CODIGO_INSTITUCION = " + lblCodigoInstitucion.Text
                                                                                             + "AND A.CODIGO_SUCURSAL = " + lblCodigoSucP.Text
                                                                                             + "AND A.FHASTA > SYSDATE ", out sError));
            if (ds != null)
            {
                return ds.Tables[0];
            }

        }
        catch (Exception e)
        {
            dt = null;
        }


        return dt;


    }
}

public class HttpPostedFileBaseCustom : HttpPostedFileBase
{
    MemoryStream stream;
    string contentType;
    string fileName;

    public HttpPostedFileBaseCustom(MemoryStream stream, string contentType, string fileName)
    {
        this.stream = stream;
        this.contentType = contentType;
        this.fileName = fileName;
    }

    public override int ContentLength
    {
        get { return (int)stream.Length; }
    }

    public override string ContentType
    {
        get { return contentType; }
    }

    public override string FileName
    {
        get { return fileName; }
    }

    public override Stream InputStream
    {
        get { return stream; }
    }
}
