using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatos;
using CapaDeDatosCredito;
using CapaDatosObjetos;
using System.Data;
using CapaDeDatosContabilidad;
using System.Collections;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Diagnostics;
using System.Net;
using CapaDeDatosDocumentologia;
using CapaDeDatosSeguridades;
using CapaDeValidacion;
using CapaWebServicesREGCIVIL;
using CapaDeDatosMantenimiento;
using System.Text.RegularExpressions;
using CapaDatosWhatsApp;
using CapaDeDatosFirmaElectronica;
using System.Web.Script.Serialization;
using System.Web;
using CapaDeDatosCaja;
using System.Text;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string sTipoPersona;
    string sTipoIdentificacion;
    string sEstadoCivil;
    string sGenero;
    string sLugarnacimiento;
    string sProfesion;
    string sCodigoOpcion = "B11_F_PAR11_CLI";
    string sSubCodigo = "INFORMACION_SOCIO";
    const string CODIGO_OPCION = "B11_F_PAR11_CLI";

    clsRegistroCivil ClaseRegistroCIVIL = new clsRegistroCivil();

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        string sMensajeError, sEtiqueta;

        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);

        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel12, GetType(), "ACORDEON", "CargarAcordeon();", true);
            ScriptManager.RegisterStartupScript(this.UpdatePanel12, GetType(), "TABLA FIJA", "tablaFija();", true);

        }

        if (!IsPostBack)
        {

            ConsultaPermisosUsuarios(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            sConsultaDocumentologia(out sMensajeError, out sEtiqueta);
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

            tipoCanal(out sMensajeError, out sEtiqueta);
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

            txtNomParrDir.Attributes.Add("readonly", "readonly");
            Panel1.Style.Add("display", "none");
            txtCodigoSucursal.Style.Add("display", "none");
            txtCodigoAgencia.Style.Add("display", "none");
            txtCodigoEstado.Style.Add("display", "none");

            btnDocumentos.Enabled = false;
            cmdGenerarCodigoWEB.Enabled = false;
            cmdAsignacionCuentas.Enabled = false;
            cmdFichaEmpleado.Enabled = false;
            cmdGrabar.Enabled = false;
            btnRegistroCivil.Enabled = false;

            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_PROFESIONES(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            cmbProfesion.DataTextField = "DESCRIPCION";
            cmbProfesion.DataValueField = "CODIGO_PROFESION";
            cmbProfesion.DataSource = dt.Tables[0];
            cmbProfesion.DataBind();
            cmbProfesion_SelectedIndexChanged(null, null);
            cmbProfesionConyuge.DataTextField = "DESCRIPCION";
            cmbProfesionConyuge.DataValueField = "CODIGO_PROFESION";
            cmbProfesionConyuge.DataSource = dt.Tables[0];
            cmbProfesionConyuge.DataBind();
            cmbProfesionConyuge_SelectedIndexChanged(null, null);

            dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_INSTRUCCIONES(out sError);
            cmbInstruccion.DataTextField = "DESCRIPCION";
            cmbInstruccion.DataValueField = "CODIGO_INSTRUCCION";
            cmbInstruccion.DataSource = dt.Tables[0];
            cmbInstruccion.DataBind();
            cmbInstruccion_SelectedIndexChanged(null, null);
            cmbCargasFamInstruccion.DataTextField = "DESCRIPCION";
            cmbCargasFamInstruccion.DataValueField = "CODIGO_INSTRUCCION";
            cmbCargasFamInstruccion.DataSource = dt.Tables[0];
            cmbCargasFamInstruccion.DataBind();
            cmbInstrccionConyuge.DataTextField = "DESCRIPCION";
            cmbInstrccionConyuge.DataValueField = "CODIGO_INSTRUCCION";
            cmbInstrccionConyuge.DataSource = dt.Tables[0];
            cmbInstrccionConyuge.DataBind();
            cmbInstrccionConyuge_SelectedIndexChanged(null, null);


            dt = (new clsInformacion((objGeneral)Session["servidor"])).CargaP_OFICIAL_CUENTA(out sError);
            cmbAsesor.DataValueField = "CODIGO_USUARIO";
            cmbAsesor.DataTextField = "NOMBRES";
            cmbAsesor.DataSource = dt.Tables[0];
            cmbAsesor.DataBind();
            cmbAsesor_SelectedIndexChanged(null, null);

            dt = (new clsInformacion((objGeneral)Session["servidor"])).CargaP_TIPOS_IDENTIFICA(out sError);
            cmbTipoId.DataValueField = "codigo";
            cmbTipoId.DataTextField = "descripcion";
            cmbTipoId.DataSource = dt.Tables[0];
            cmbTipoId.DataBind();
            cmbTipoId_SelectedIndexChanged(null, null);

            ddlTipoIDRepre1.DataSource = dt.Tables[0];
            ddlTipoIDRepre1.DataTextField = "DESCRIPCION";
            ddlTipoIDRepre1.DataValueField = "CODIGO";
            ddlTipoIDRepre1.DataBind();
            ddlTipoIDRepre1_SelectedIndexChanged(null, null);

            ddlTipoIDRepre2.DataSource = dt.Tables[0];
            ddlTipoIDRepre2.DataTextField = "DESCRIPCION";
            ddlTipoIDRepre2.DataValueField = "CODIGO";
            ddlTipoIDRepre2.DataBind();
            ddlTipoIDRepre2_SelectedIndexChanged(null, null);

            dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_TIPO_PERSONA(out sError);
            cmbTipoPersona.DataValueField = "sing_tipopersona";
            cmbTipoPersona.DataTextField = "descripcion";
            cmbTipoPersona.DataSource = dt.Tables[0];
            cmbTipoPersona.DataBind();
            cmbTipoPersona_SelectedIndexChanged(null, null);

            dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_PARENTESCO(out sError);
            cmbCargasFamParentesco.DataValueField = "codigo_parentesco";
            cmbCargasFamParentesco.DataTextField = "descripcion";
            cmbCargasFamParentesco.DataSource = dt.Tables[0];
            cmbCargasFamParentesco.DataBind();
            cmbVinParentesco.DataValueField = "codigo_parentesco";
            cmbVinParentesco.DataTextField = "descripcion";
            cmbVinParentesco.DataSource = dt.Tables[0];
            cmbVinParentesco.DataBind();

            dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_TIPO_TIEMPO(out sError);
            cmbTiempo.DataValueField = "codigo";
            cmbTiempo.DataTextField = "descripcion";
            cmbTiempo.DataSource = dt.Tables[0];
            cmbTiempo.DataBind();
            cmbTrabPrinTiempo.DataValueField = "codigo";
            cmbTrabPrinTiempo.DataTextField = "descripcion";
            cmbTrabPrinTiempo.DataSource = dt.Tables[0];
            cmbTrabPrinTiempo.DataBind();
            cmbTrabSecTiempo.DataValueField = "codigo";
            cmbTrabSecTiempo.DataTextField = "descripcion";
            cmbTrabSecTiempo.DataSource = dt.Tables[0];
            cmbTrabSecTiempo.DataBind();
            cmbRefCPerPlazo.DataValueField = "codigo";
            cmbRefCPerPlazo.DataTextField = "descripcion";
            cmbRefCPerPlazo.DataSource = dt.Tables[0];
            cmbRefCPerPlazo.DataBind();
            cmbConyuTiempo.DataValueField = "codigo";
            cmbConyuTiempo.DataTextField = "descripcion";
            cmbConyuTiempo.DataSource = dt.Tables[0];
            cmbConyuTiempo.DataBind();

            dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_TIPOS_RESIDENCIA(out sError);
            cmbRecidencia.DataValueField = "codigo";
            cmbRecidencia.DataTextField = "descripcion";
            cmbRecidencia.DataSource = dt.Tables[0];
            cmbRecidencia.DataBind();
            cmbConyuRecidencia.DataValueField = "codigo";
            cmbConyuRecidencia.DataTextField = "descripcion";
            cmbConyuRecidencia.DataSource = dt.Tables[0];
            cmbConyuRecidencia.DataBind();

            dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_SECTOR(out sError);


            dt = (new clsInformacion((objGeneral)Session["servidor"])).CargaP_RED_RELACION(out sError);
            cmbRefRedRedRelacion.DataValueField = "descripcion";
            cmbRefRedRedRelacion.DataTextField = "descripcion";
            cmbRefRedRedRelacion.DataSource = dt.Tables[0];
            cmbRefRedRedRelacion.DataBind();

            dt = (new clsInformacion((objGeneral)Session["servidor"])).CargaP_TIPO_RELACION(out sError);
            cmbRefRedTipoRelacion.DataValueField = "codigo";
            cmbRefRedTipoRelacion.DataTextField = "descripcion";
            cmbRefRedTipoRelacion.DataSource = dt.Tables[0];
            cmbRefRedTipoRelacion.DataBind();

            dt = (new clsInformacion((objGeneral)Session["servidor"])).CargaP_CALIFICA_RELACION(out sError);
            cmbRefRedCalificacion.DataValueField = "codigo";
            cmbRefRedCalificacion.DataTextField = "descripcion";
            cmbRefRedCalificacion.DataSource = dt.Tables[0];
            cmbRefRedCalificacion.DataBind();

            dt = (new clsInformacion((objGeneral)Session["servidor"])).CargaP_CATEGORIA_OCUPA(out sError);
            cmbTrabPrinCargo.DataValueField = "descripcion";
            cmbTrabPrinCargo.DataTextField = "descripcion";
            cmbTrabPrinCargo.DataSource = dt.Tables[0];
            cmbTrabPrinCargo.DataBind();
            cmbTrabSecCargo.DataValueField = "descripcion";
            cmbTrabSecCargo.DataTextField = "descripcion";
            cmbTrabSecCargo.DataSource = dt.Tables[0];
            cmbTrabSecCargo.DataBind();

            dt = (new clsInformacion((objGeneral)Session["servidor"])).CargaP_TIPOS_IDENTIFICA(out sError);
            cmbTipoIDConyugue.DataValueField = "codigo";
            cmbTipoIDConyugue.DataTextField = "descripcion";
            cmbTipoIDConyugue.DataSource = dt.Tables[0];
            cmbTipoIDConyugue.DataBind();

            //***************PERSONA JURIDICA*****************++
            dt = (new clsInformacion((objGeneral)Session["servidor"])).CargaP_OFICIAL_CUENTA(out sError);
            ddlAsesorSocioJuri.DataValueField = "CODIGO_USUARIO";
            ddlAsesorSocioJuri.DataTextField = "NOMBRES";
            ddlAsesorSocioJuri.DataSource = dt.Tables[0];
            ddlAsesorSocioJuri.DataBind();
            ddlAsesorSocioJuri_SelectedIndexChanged(null, null);


            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dtOE = (new clsInformacion(objGen)).devuelveOriEco(out sError);

            ddlOriIngreEcoPJ.DataSource = dtOE.Tables[0];
            ddlOriIngreEcoPJ.DataTextField = "DESCRIPCION";
            ddlOriIngreEcoPJ.DataValueField = "CODIGO";
            ddlOriIngreEcoPJ.DataBind();
            ddlOriIngreEcoPJ_SelectedIndexChanged(null, null);


            DataSet dtCV = (new clsInformacion(objGen)).devuelveCauVin(out sError);

            ddlCausalVinPJ.DataSource = dtCV.Tables[0];
            ddlCausalVinPJ.DataTextField = "DESCRIPCION";
            ddlCausalVinPJ.DataValueField = "CODIGO_VINCULACION";
            ddlCausalVinPJ.DataBind();
            ddlCausalVinPJ_SelectedIndexChanged(null, null);

            //***********************FIN PERSONA JURIDICA**************+
            /*****************************************************************************************************/
            /*******************************CODIGO AGREGADO******************************************************/
            /****************************************************************************************************/

            // objUsario objUse = (objUsario)Session["usuarios"];


            //objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt1 = (new clsInformacion(objGen)).devuelveOriEco(out sError);

            ddlOriIngEco.DataSource = dt1.Tables[0];
            ddlOriIngEco.DataTextField = "DESCRIPCION";
            ddlOriIngEco.DataValueField = "CODIGO";
            ddlOriIngEco.DataBind();
            ddlOriIngEco_TextChanged(null, null);




            DataSet dt2 = (new clsInformacion(objGen)).devuelveCauVin(out sError);

            ddlCauVin.DataSource = dt2.Tables[0];
            ddlCauVin.DataTextField = "DESCRIPCION";
            ddlCauVin.DataValueField = "CODIGO_VINCULACION";
            ddlCauVin.DataBind();
            ddlCauVin_TextChanged(null, null);


            DataSet dtV = (new clsInformacion(objGen)).CargarTipoVinculacion(out sError);
            if (sError.Length == 0)
            {
                ddlTipRelaCoop.DataSource = dtV.Tables[0];
                ddlTipRelaCoop.DataTextField = "DESCRIPCION";
                ddlTipRelaCoop.DataValueField = "TIPO_RELA";
                ddlTipRelaCoop.DataBind();

                ddlTipRelaCoop_SelectedIndexChanged(null, null);
            }
            else
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR TIPO DE VINCULACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR TIPO DE VINCULACIÓN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataSet dttef_cel = (new clsMantenimiento((objGeneral)Session["servidor"])).CargarTipoCompaniaCelular(out sError);

            if (sError.Length == 0)
            {
                txtCelularOperadora.DataSource = dttef_cel.Tables[0];
                txtCelularOperadora.DataTextField = "COMPANIA";
                txtCelularOperadora.DataValueField = "COMPANIA";
                txtCelularOperadora.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage("ERROR : CARGAR TIPO DE COMPANIA DE CELULAR " + sError);
            }


            /**********************************************************************************************************/

            //***************FLUJO DE CAJA********************
            chkTieneNegocio_CheckedChanged(null, null);
            //***********************************************

            cmdExpPolitica_SelectedIndexChanged(null, null);

            lblModEmail.Text = "";
            lblModDireccion.Text = "";
            lblModTelefono.Text = "";

            btnImpPDFDatosModAutorizacion.Visible = false;

            ddlAutorizoTC_SelectedIndexChanged(null, null);

            try
            {
                DataSet dti = (new clsInformacion(objGen)).p_lista_etnias(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
                if (sError.Length == 0)
                {
                    ddlEtnia.DataSource = dti.Tables[0];
                    ddlEtnia.DataTextField = "DESCRIPCION";
                    ddlEtnia.DataValueField = "codigo_etnia";
                    ddlEtnia.DataBind();

                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS ETNIAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS ETNIAS");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS ETNIAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS ETNIAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }


        try
        {
            lblCU.Text = Request.QueryString["sCodSocio"];
            if (Page.Request.QueryString["sCodSocio"] != null && !IsPostBack)
            {
                txtCodigoSocio.Text = Request.QueryString["sCodSocio"];
                txtCodigoSocio_TextChanged(null, null);
            }
        }
        catch (Exception ex)
        { }

    }

    public void ConsultaPermisosUsuarios(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";
        string PV_Error;
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ConsultaUsuariosPermisos(((objUsario)Session["usuarios"]).SCodigoUser, sCodigoOpcion, out sError, out PV_Error);
            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {
                    if (dt.Tables[0].Rows.Count != 0)
                    {
                        lblBuscar.Text = dt.Tables[0].Rows[0]["buscar"].ToString();
                        if (dt.Tables[0].Rows[0]["mod_causal_vin"].ToString() == "S")
                        {
                            ddlCauVin.Enabled = true;
                            txtCauVin.Enabled = true;
                            txtFechaCauVin.Enabled = true;
                            dpFecDesvin.Enabled = true;

                            txtCodCausalVinPJ.Enabled = true;
                            ddlCausalVinPJ.Enabled = true;
                            dtpFechaVinPJ.Enabled = true;
                            dpFechaDesvinPerJuri.Enabled = true;
                        }
                        else
                        {
                            ddlCauVin.Enabled = false;
                            txtCauVin.Enabled = false;
                            txtFechaCauVin.Enabled = false;
                            dpFecDesvin.Enabled = false;

                            txtCodCausalVinPJ.Enabled = false;
                            ddlCausalVinPJ.Enabled = false;
                            dtpFechaVinPJ.Enabled = false;
                            dpFechaDesvinPerJuri.Enabled = false;
                        }
                    }
                    else
                    {
                        ddlCauVin.Enabled = false;
                        txtCauVin.Enabled = false;
                        txtFechaCauVin.Enabled = false;
                        dpFecDesvin.Enabled = false;

                        txtCodCausalVinPJ.Enabled = false;
                        ddlCausalVinPJ.Enabled = false;
                        dtpFechaVinPJ.Enabled = false;
                        dpFechaDesvinPerJuri.Enabled = false;
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : USUARIOS PERMISOS";
                    sMensaje = PV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : USUARIOS PERMISOS";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception: USUARIOS PERMISOS";
            sMensaje = "" + ex + "<br>ERROR : <br>" + sError;
        }
    }

    public void ListarActualizacionSocios(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";
        string sPVError = "";
        try
        {
            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosNUEVA_DIRECCION_COBRANZAS(txtCodigoSocio.Text, "OBTENER", out sError, out sPVError);
            if (sError.Length == 0)
            {
                if (dt.Tables[0].Rows.Count != 0)
                {

                    lblAS.Visible = true;
                    grdDireccionNueva.Visible = true;
                    DataTable dataSDTDATOS = new DataTable();

                    dataSDTDATOS.Columns.Add(new DataColumn("NOMBRE_PARROQUIA", typeof(string)));
                    dataSDTDATOS.Columns.Add(new DataColumn("REFERENCIA", typeof(string)));
                    dataSDTDATOS.Columns.Add(new DataColumn("CALLE_PRINCIPAL", typeof(string)));
                    dataSDTDATOS.Columns.Add(new DataColumn("CALLE_SECUNDARIA", typeof(string)));
                    dataSDTDATOS.Columns.Add(new DataColumn("NUMERO_CASA", typeof(string)));
                    dataSDTDATOS.Columns.Add(new DataColumn("LATITUD", typeof(string)));
                    dataSDTDATOS.Columns.Add(new DataColumn("LONGITUD", typeof(string)));
                    dataSDTDATOS.Columns.Add(new DataColumn("CODIGO_PARROQUIA", typeof(string)));
                    dataSDTDATOS.Columns.Add(new DataColumn("TIPO_VIVIENDA", typeof(string)));
                    dataSDTDATOS.Columns.Add(new DataColumn("SECTOR", typeof(string)));

                    DataRow dw = dataSDTDATOS.NewRow();

                    dw["NOMBRE_PARROQUIA"] = dt.Tables[0].Rows[0]["NOMBRE_PARROQUIA"].ToString();
                    dw["REFERENCIA"] = dt.Tables[0].Rows[0]["REFERENCIA"].ToString();
                    dw["CALLE_PRINCIPAL"] = dt.Tables[0].Rows[0]["CALLE_PRINCIPAL"].ToString();
                    dw["NUMERO_CASA"] = dt.Tables[0].Rows[0]["NUMERO_CASA"].ToString();
                    dw["CALLE_SECUNDARIA"] = dt.Tables[0].Rows[0]["CALLE_SECUNDARIA"].ToString();
                    dw["LATITUD"] = dt.Tables[0].Rows[0]["LATITUD"].ToString();
                    dw["LONGITUD"] = dt.Tables[0].Rows[0]["LONGITUD"].ToString();
                    dw["CODIGO_PARROQUIA"] = dt.Tables[0].Rows[0]["CODIGO_PARROQUIA"].ToString();
                    dw["TIPO_VIVIENDA"] = dt.Tables[0].Rows[0]["TIPO_VIVIENDA"].ToString();
                    dw["SECTOR"] = dt.Tables[0].Rows[0]["SECTOR"].ToString();

                    dataSDTDATOS.Rows.Add(dw);

                    grdDireccionNueva.DataSource = dataSDTDATOS;
                    grdDireccionNueva.DataBind();
                }
                else
                {
                    lblAS.Visible = false;
                    grdDireccionNueva.Visible = false;
                }
            }
            else
            {
                sEtiqueta = "ERROR AL CARGAR DIRECCION NUEVA";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception: USUARIOS PERMISOS";
            sMensaje = "" + ex + "<br>ERROR : <br>" + sError;
        }
    }

    public bool ActualizacionSociosDireccion(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";
        bool cambio = false;
        string sPVError = "";
        try
        {
            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosNUEVA_DIRECCION_COBRANZAS(txtCodigoSocio.Text, "ACTUALIZAR", out sError, out sPVError);
            if (sError.Length == 0)
                cambio = true;
            else
            {
                sEtiqueta = "ERROR ACTUALIZAR SOCIO";
                sMensaje = "NO SE PUDO REALIZAR EL CAMBIO EN LA DIRECCION COBRANZAS";
                cambio = false;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "ERROR ACTUALIZAR SOCIO";
            sMensaje = "" + ex + "<br>ERROR : <br>" + sError;
            cambio = false;
        }
        return cambio;
    }

    private void sConsultaDocumentologia(out string sMensajeError, out string sEtiquetas)
    {
        string sPV_Error;
        sEtiquetas = "";
        sMensajeError = "";
        try
        {
            DataSet ds = (new clsDocumentologia((objGeneral)Session["servidor"])).ConsultaDocumentologia(sCodigoOpcion, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        if (ds.Tables[0].Rows[0]["OPCION_JAVA"].ToString() == "S")
                            btnDocumentos.Visible = true;
                        else
                            btnDocumentos.Visible = false;
                    }
                    else
                    {
                        btnDocumentos.Visible = false;
                    }
                }
                else
                {
                    sEtiquetas = "MENSAJE_BD : DOCUMENTOLOGIA";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiquetas = "ERROR : DOCUMENTOLOGIA";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiquetas = "Exception : DOCUMENTOLOGIA";
            sMensajeError = "" + ex;
        }
    }

    private void tipoCanal(out string sMensajeError, out string sEtiquetas)
    {
        string sPV_Error;
        sEtiquetas = "";
        sMensajeError = "";
        try
        {
            DataSet ds = (new clsInformacion((objGeneral)Session["servidor"])).listaTipoCanal(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        ddlCanal.DataValueField = "CANAL";
                        ddlCanal.DataTextField = "DESCRIPCION_CANAL";

                        ddlCanal.DataSource = ds.Tables[0];
                        ddlCanal.DataBind();
                    }
                    else
                    {
                        btnDocumentos.Visible = false;
                    }
                }
                else
                {
                    sEtiquetas = "MENSAJE BD : CANAL";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiquetas = "ERROR : CANAL";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiquetas = "Exception : CANAL";
            sMensajeError = "" + ex;
        }
    }


    protected void Buttoni_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet dtInfRepre = null;
            if (lblBuscar.Text != "S")
            {
                OKMessageBox1.ShowMessage("Ud. no tiene permisos para Buscar Socios.<br>" +
                                          "Informar a Sistemas.");
                return;
            }

            string Mensaje;
            if (txtCodigoSocio.Text.Length != 0)
            {
                string sActivos, sPasivos, sPatrimonio, sIngresos, Egresos, sPverror;
                r2d2 rd = new r2d2();
                List<string> L = rd.sith(txtCodigoSocio.Text);
                txtCodigoSocio.Text = L[0].ToString();
                DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_RECUPERA_SOCIOS(txtCodigoSocio.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out Mensaje, out sError);
                if (sError.Length != 0)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: RECUPERAR INFORMACIÓN DEL SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: RECUPERAR INFORMACIÓN DEL SOCIO");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }

                }

                if (dt.Tables[0].Rows[0]["CODIGO_REPRESENTANTE"].ToString().Length > 0)
                {
                    dtInfRepre = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_RECUPERA_SOCIOS(dt.Tables[0].Rows[0]["CODIGO_REPRESENTANTE"].ToString(), ((objUsario)Session["usuarios"]).SCodigoEmp, out Mensaje, out sError);
                    if (sError.Length != 0)
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: RECUPERAR INFORMACIÓN DEL SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: RECUPERAR INFORMACIÓN DEL SOCIO");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }

                    }
                }

                DataSet dtFluFin = (new clsInformacion((objGeneral)Session["servidor"])).p_FlujoInfoFin(((objUsario)Session["usuarios"]).SCodigoEmp, txtCodigoSocio.Text, out sActivos, out sPasivos,
                                                                                                          out sPatrimonio, out sIngresos, out Egresos, out sError);


                if (sError.Length == 0)
                {
                    if (dt.Tables[0].Rows.Count > 0)
                    {
                        lblFechaRegistroSocio.Text = dt.Tables[0].Rows[0]["sing_fecsoli"].ToString();
                        Panel1.Style.Add("display", "");

                        cmdGrabar.Enabled = true;
                        btnDocumentos.Enabled = true;
                        cmdGenerarCodigoWEB.Enabled = true;
                        cmdAsignacionCuentas.Enabled = true;
                        cmdFichaEmpleado.Enabled = true;

                        //txtCodigoSocio.Text = dt.Tables[0].Rows[0]["sing_numsoli"].ToString();

                        ImgFotoFirma.ImageUrl = "";
                        ImgFotoSocio.ImageUrl = "";

                        ddlCanal.SelectedValue = dt.Tables[0].Rows[0]["CANAL"].ToString();
                        txtNumSoli.Text = dt.Tables[0].Rows[0]["sing_numsoli"].ToString();
                        txtCodigoSucursal.Text = dt.Tables[0].Rows[0]["codigo_agencia"].ToString();
                        txtCodigoAgencia.Text = dt.Tables[0].Rows[0]["codigo_sucursal"].ToString();
                        txtSucursal.Text = dt.Tables[0].Rows[0]["NOMBRE_SUCURSAL"].ToString();
                        txtAgencia.Text = dt.Tables[0].Rows[0]["nombre_agencia"].ToString();
                        txtCodigoEstado.Text = dt.Tables[0].Rows[0]["codigo_estado_soli"].ToString();
                        //txtClasePersona.Text = dt.Tables[0].Rows[0]["codigo_clase_persona"].ToString();
                        ddlClasePersona.SelectedValue = dt.Tables[0].Rows[0]["codigo_clase_persona"].ToString();
                        ddlClasePersona_SelectedIndexChanged(null, null);
                        txtTipoPersona.Text = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();
                        cmbTipoPersona.SelectedValue = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();
                        pnlNatural.Visible = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("1") ? true : false;
                        pnlJuridico.Visible = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("1") ? false : true;
                        cmbTipoPersona.SelectedValue = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();
                        lblSingTipoEdadSocio.Text = dt.Tables[0].Rows[0]["SING_TIPO_EDAD_SOCIO"].ToString();
                        txtEstado.Text = dt.Tables[0].Rows[0]["Nombre_estado_soli"].ToString();

                        lblNormalEliminato.Text = dt.Tables[0].Rows[0]["mcli_flag"].ToString().Equals("1") ? "NORMAL" : "ELIMINADO";
                        txtTipoId.Text = dt.Tables[0].Rows[0]["codigo_identificacion"].ToString();
                        cmbTipoId.SelectedValue = dt.Tables[0].Rows[0]["codigo_identificacion"].ToString();
                        txtNumeroId.Text = dt.Tables[0].Rows[0]["mcli_numero_id"].ToString();

                        lblActaIngreso.Text = dt.Tables[0].Rows[0]["NUMERO_ACTA_APROB"].ToString();
                        lblFechaIngreso.Text = dt.Tables[0].Rows[0]["FECHA_APROB_CONSEJO"].ToString();
                        /*lblActaSalida.Text = dt.Tables[0].Rows[0][""].ToString();
                        lblFechaSalida.Text = Convert.ToDateTime(dt.Tables[0].Rows[0][""].ToString()).ToString("dd/MM/yyyy");*/


                        if (txtTipoPersona.Text.Trim().Equals("1"))
                        {
                            if (dt.Tables[0].Rows[0]["TIENE_CUEN_OTR_INS_FINAN"].ToString().Length != 0)
                                ddlCuentasOtrInsFinan.SelectedValue = dt.Tables[0].Rows[0]["TIENE_CUEN_OTR_INS_FINAN"].ToString();
                        }

                        if (txtTipoPersona.Text.Trim().Equals("2"))
                        {
                            if (dt.Tables[0].Rows[0]["TIENE_CUEN_OTR_INS_FINAN"].ToString().Length != 0)
                                ddlCuentasOtrInsFinan.SelectedValue = dt.Tables[0].Rows[0]["TIENE_CUEN_OTR_INS_FINAN"].ToString();

                            if (dt.Tables[0].Rows[0]["TIENE_FINALIDAD_LUCRO"].ToString().Length != 0)
                                ddlFinaLucroJuri.SelectedValue = dt.Tables[0].Rows[0]["TIENE_FINALIDAD_LUCRO"].ToString();
                        }
                        try
                        {
                            if (Convert.ToDecimal(dt.Tables[0].Rows[0]["sing_tipo_edad_socio"].ToString()) != 2)
                            {
                                if (dt.Tables[0].Rows[0]["TIENE_VULNERABILIDAD"].ToString().Length != 0)
                                    ddlVulnerabilidad.SelectedValue = dt.Tables[0].Rows[0]["TIENE_VULNERABILIDAD"].ToString();
                            }
                            else
                            {
                                ddlVulnerabilidad.SelectedValue = "S";
                            }
                        }
                        catch { }

                        try
                        {
                            if (txtTipoPersona.Text == "1")
                            {

                                cmdExpPolitica.SelectedValue = dt.Tables[0].Rows[0]["EXPO_POLITICA"].ToString();
                                cmdExpPolitica_SelectedIndexChanged(null, null);
                                /*txtCargoPolitico.Visible = true;
                                txtVinculoPolitico.Visible = true;
                                txtNombPersonaPol.Visible = true;
                                txtVinculoPersona.Visible = true;*/

                                txtCargoPolitico.Text = dt.Tables[0].Rows[0]["CARGO_POLITICO"].ToString();
                                txtVinculoPolitico.Text = dt.Tables[0].Rows[0]["VINCULO_POLITICO"].ToString();
                                txtNombPersonaPol.Text = dt.Tables[0].Rows[0]["NOMB_PERSONAPOL"].ToString();
                                txtVinculoPersona.Text = dt.Tables[0].Rows[0]["VINCULO_PERSONAPOL"].ToString();
                            }
                            else
                            {
                                cmdExpPoliticaJur.SelectedValue = dt.Tables[0].Rows[0]["EXPO_POLITICA"].ToString();
                            }
                        }
                        catch { }

                        lblTotalPonderacion.Text = "";
                        lblNivelRiesgo.Text = "";

                        divNIvelRiesgo.Attributes.Add("style", "background-color:#FFFFFF");

                        if (dt.Tables[0].Rows[0]["codigo_riesgo"].ToString().Length != 0)
                        {
                            divNIvelRiesgo.Attributes.Add("style", "background-color:" + dt.Tables[0].Rows[0]["color_ponderacion"].ToString() + "");

                            lblTotalPonderacion.Text = dt.Tables[0].Rows[0]["ponderacion_fact_socio"].ToString();
                            lblNivelRiesgo.Text = dt.Tables[0].Rows[0]["descrip_riesgo"].ToString();
                        }


                        if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("1"))
                        {
                            pnlJuridicoD.Visible = false;
                            pnlNaturalD.Visible = true;
                            pnlNaturalD1.Visible = true;
                            divDatosAdi.Visible = true;
                            divTieneSeguro.Visible = true;
                            pnlNaturalD2.Visible = true;
                            btnRegistroCivil.Enabled = true;
                            divFinaLucro.Visible = false;

                            DatTrabajos.Visible = true;
                            DatDatConyuge.Visible = true;
                            DatDirConyuge.Visible = true;

                            txtNombres.Text = dt.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString();
                            txtApellidoPat.Text = dt.Tables[0].Rows[0]["mcli_apellido_pat"].ToString();
                            txtApellidoMat.Text = dt.Tables[0].Rows[0]["mcli_apellido_mat"].ToString();

                            //PERSONA JURIDICA RAZO
                            //txtRazonSocial.Text = dt.Tables[0].Rows[0]["mcli_razon_social"].ToString();

                            txtProRelaComer.Text = dt.Tables[0].Rows[0]["proposito"].ToString();
                            //txtBenefMuerte.Text = dt.Tables[0].Rows[0]["BENEF_MUERTE"].ToString();

                            //--TARJETA DE DEBITO
                            try
                            {
                                ddlAutorizoTC.SelectedValue = dt.Tables[0].Rows[0]["sing_acepta_tarjeta"].ToString();

                                if (dt.Tables[0].Rows[0]["sing_acepta_tarjeta"].ToString() == "S" || dt.Tables[0].Rows[0]["sing_acepta_tarjeta"].ToString() == "N")
                                    ddlAutorizoTC.Enabled = false;

                            }
                            catch (Exception ex)
                            {
                                ddlAutorizoTC.SelectedValue = "0";
                            }

                            ddlAutorizoTC_SelectedIndexChanged(null, null);

                            txtMotivoTC.Text = dt.Tables[0].Rows[0]["sing_motivo"].ToString();


                            try
                            {
                                cmbInstruccion.SelectedValue = dt.Tables[0].Rows[0]["CODIGO_INSTRUCCION"].ToString();
                                cmbInstruccion_SelectedIndexChanged(null, null);
                            }

                            catch
                            { }

                            try
                            {
                                ddlTipRelaCoop.SelectedValue = dt.Tables[0].Rows[0]["TIPO_RELA_COOP"].ToString();
                                txtCodTipRelaCoop.Text = ddlTipRelaCoop.SelectedValue;
                                cmdFichaEmpleado.Enabled = false;

                                if (txtCodTipRelaCoop.Text != "0")
                                {
                                    cmdFichaEmpleado.Enabled = true;
                                }

                            }

                            catch
                            {
                                ddlTipRelaCoop.SelectedValue = "0";
                            }

                            try
                            {
                                ddlOriIngEco.SelectedValue = dt.Tables[0].Rows[0]["ORIGEN_INGRESO_ECON"].ToString();
                                txtOriIngEcono.Text = ddlOriIngEco.SelectedValue;
                                //ddlOriIngEco_TextChanged(null, null);
                            }
                            catch
                            {
                                //ddlOriIngEco_TextChanged(null, null);
                            }

                            try
                            {
                                if (Convert.ToDecimal(dt.Tables[0].Rows[0]["sing_tipo_edad_socio"].ToString()) != 2)
                                {
                                    ddlCauVin.SelectedValue = dt.Tables[0].Rows[0]["CAUSAL_VINCULACION"].ToString();
                                    txtCauVin.Text = ddlCauVin.SelectedValue;
                                    //ddlCauVin_TextChanged(null, null);
                                }
                                else
                                {
                                    ddlCauVin.SelectedValue = "NV";
                                    txtCauVin.Text = ddlCauVin.SelectedValue;
                                }
                            }
                            catch
                            {
                                ddlCauVin.SelectedValue = "NV";
                                ddlCauVin_TextChanged(null, null);
                            }
                            try
                            {
                                txtFechaCauVin.Text = Convert.ToDateTime(dt.Tables[0].Rows[0]["fecha_vinculacion"].ToString()).ToString("dd/MM/yyyy");
                            }
                            catch (Exception) { }

                            try
                            {
                                dpFecDesvin.Text = Convert.ToDateTime(dt.Tables[0].Rows[0]["FECHA_DESVINCULACION"].ToString()).ToString("dd/MM/yyyy");
                            }
                            catch (Exception ex) { }

                            chkTieSegu.Checked = dt.Tables[0].Rows[0]["mcli_tiene_seguro"].ToString().Equals("S") ? true : false;
                            chkTieSegu_CheckedChanged(null, null);

                            if (dt.Tables[16].Rows.Count > 0)
                            {
                                txtRecibire.Text = dt.Tables[16].Rows[0]["recibira"].ToString();
                                txtEnviare.Text = dt.Tables[16].Rows[0]["enviara"].ToString();

                                chkRelaExt.Checked = dt.Tables[16].Rows[0]["tiene_rela"].ToString().Equals("S") ? true : false;
                                chkRelaExt_CheckedChanged(null, null);

                            }

                            txtObservaciones.Text = dt.Tables[0].Rows[0]["mcli_observac"].ToString();
                            ddlEsCivilSocio.SelectedValue = dt.Tables[0].Rows[0]["codigo_estado_civil"].ToString();
                            ddlEsCivilSocio_SelectedIndexChanged(null, null);
                            optSexo.SelectedValue = dt.Tables[0].Rows[0]["mcli_sexo"].ToString();
                            try
                            {
                                ddlEtnia.SelectedValue = dt.Tables[0].Rows[0]["ETNIA"].ToString();
                            }
                            catch (Exception ex)
                            {
                                ddlEtnia.SelectedValue = "0";
                            }
                            chkDiscapacidad.Checked = dt.Tables[0].Rows[0]["habilidades_especiales"].ToString().Equals("1") ? true : false;

                            pnlRepre.Visible = false;
                            chkApoderado.Checked = dt.Tables[0].Rows[0]["apoderado"].ToString().Equals("1") ? true : false;
                            if (chkApoderado.Checked == true)
                            {
                                pnlRepre.Visible = dt.Tables[0].Rows[0]["apoderado"].ToString().Equals("1") ? true : false;
                                lblIdApoderado.Visible = true;
                                lblNombApoderado.Visible = true;
                            }
                            else
                            {
                                //pnlRepre.Visible = false;
                            }

                            chkInterdicto.Checked = dt.Tables[0].Rows[0]["interdicto"].ToString().Equals("1") ? true : false;
                            if (chkInterdicto.Checked == true)
                            {
                                pnlRepre.Visible = dt.Tables[0].Rows[0]["interdicto"].ToString().Equals("1") ? true : false;
                                lblIdInterdicto.Visible = true;
                                lblNombInterdicto.Visible = true;
                            }
                            else
                            {
                                //pnlRepre.Visible = false;
                            }

                            txtIdApoderado.Text = dt.Tables[0].Rows[0]["aponumid"].ToString();
                            txtNomApoderado.Text = dt.Tables[0].Rows[0]["aponom"].ToString();
                            txtCodigoProfecion.Text = dt.Tables[0].Rows[0]["codigo_profesion"].ToString();
                            try
                            {
                                cmbProfesion.SelectedValue = dt.Tables[0].Rows[0]["codigo_profesion"].ToString();
                            }
                            catch { }
                            txtObservacionProf.Text = dt.Tables[0].Rows[0]["observacion_profesion"].ToString();
                            txtCodigoLugarNac.Text = dt.Tables[0].Rows[0]["mcli_lugnaci"].ToString();
                            txtNombreLugar.Text = dt.Tables[0].Rows[0]["NOMBRE_LUGNACI"].ToString();

                            try
                            {
                                if (Convert.ToDecimal(dt.Tables[0].Rows[0]["sing_tipo_edad_socio"].ToString()) == 2 &&
                                   (dt.Tables[0].Rows[0]["email"].ToString() != dtInfRepre.Tables[0].Rows[0]["email"].ToString()))
                                {
                                    txtEmail.Text = dtInfRepre.Tables[0].Rows[0]["email"].ToString();
                                    lblAuxMail.Text = dtInfRepre.Tables[0].Rows[0]["email"].ToString();
                                }
                                else
                                {
                                    txtEmail.Text = dt.Tables[0].Rows[0]["email"].ToString();
                                    lblAuxMail.Text = dt.Tables[0].Rows[0]["email"].ToString();
                                }
                            }
                            catch { }

                            txtObservacionEmail.Text = dt.Tables[0].Rows[0]["observacion_email"].ToString();


                            try
                            {
                                txtFecha.Text = Convert.ToDateTime(dt.Tables[0].Rows[0]["mcli_fecnaci"].ToString()).ToString("dd/MM/yyyy");
                            }
                            catch { }

                            try
                            {
                                if (Convert.ToDecimal(dt.Tables[0].Rows[0]["sing_tipo_edad_socio"].ToString()) == 2 &&
                                   (dt.Tables[0].Rows[0]["num_servicio_basico"].ToString() != dtInfRepre.Tables[0].Rows[0]["num_servicio_basico"].ToString()))
                                {
                                    txtNumDocServBasicos.Text = dtInfRepre.Tables[0].Rows[0]["num_servicio_basico"].ToString();
                                }
                                else
                                {
                                    txtNumDocServBasicos.Text = dt.Tables[0].Rows[0]["num_servicio_basico"].ToString();
                                }
                            }
                            catch { }

                            try
                            {

                            }
                            catch { }

                            try
                            {
                                if (Convert.ToDecimal(dt.Tables[0].Rows[0]["sing_tipo_edad_socio"].ToString()) == 2 &&
                                   (dt.Tables[0].Rows[0]["desc_servicio_basico"].ToString() != dtInfRepre.Tables[0].Rows[0]["desc_servicio_basico"].ToString()))
                                {
                                    txtDescripcionSerBasicos.SelectedValue = dtInfRepre.Tables[0].Rows[0]["desc_servicio_basico"].ToString();
                                }
                                else
                                {
                                    txtDescripcionSerBasicos.SelectedValue = dt.Tables[0].Rows[0]["desc_servicio_basico"].ToString();
                                }
                            }
                            catch { txtDescripcionSerBasicos.SelectedIndex = 0; }

                            txtCodigoAsesor.Text = dt.Tables[0].Rows[0]["codigo_oficial_credito"].ToString();
                            try
                            {
                                cmbAsesor.SelectedValue = dt.Tables[0].Rows[0]["codigo_oficial_credito"].ToString();
                            }
                            catch { }
                            lblMenAsesor.Text = "";
                            lblMenTipoPersona.Text = "";
                            try
                            {
                                if (Convert.ToDecimal(dt.Tables[0].Rows[0]["sing_tipo_edad_socio"].ToString()) == 2 &&
                                   (dt.Tables[0].Rows[0]["mcli_nucleo_familiar"].ToString() != dtInfRepre.Tables[0].Rows[0]["mcli_nucleo_familiar"].ToString()))
                                {
                                    txtNucleoFamiliar.Text = dtInfRepre.Tables[0].Rows[0]["mcli_nucleo_familiar"].ToString();
                                }
                                else
                                {
                                    txtNucleoFamiliar.Text = dt.Tables[0].Rows[0]["mcli_nucleo_familiar"].ToString();
                                }
                            }
                            catch
                            { }

                            txtCargasFamiliares.Text = dt.Tables[0].Rows[0]["mcli_cargas_fami"].ToString();
                            txtSueldoFamiliar.Text = dt.Tables[0].Rows[0]["sueldo_promedio_mensual"].ToString();
                            chkTieneBono.Checked = dt.Tables[0].Rows[0]["bono_gobierno"].ToString().Equals("1") ? true : false;


                            dtInfoSocio dtinfo = new dtInfoSocio();
                            if (dt.Tables[1].Rows.Count != 0)
                            {
                                dtinfo.certificados.Merge(dt.Tables[1]);
                            }
                            if (dt.Tables[3].Rows.Count != 0)
                            {
                                dtinfo.celulares.Merge(dt.Tables[3]);
                                dtinfo.tempCelulares.Merge(dt.Tables[3]);
                            }
                            if (dt.Tables[4].Rows.Count != 0)
                            {
                                dtinfo.cargasfamiliares.Merge(dt.Tables[4]);
                            }

                            if (dt.Tables[5].Rows.Count != 0)
                            {
                                dtinfo.direccionsocio.Merge(dt.Tables[5]);
                                dtinfo.tempdireccionsocio.Merge(dt.Tables[5]);
                            }
                            if (dt.Tables[6].Rows.Count != 0)
                            {
                                dtinfo.trabajoprin.Merge(dt.Tables[6]);
                            }

                            if (dt.Tables[7].Rows.Count != 0)
                            {
                                dtinfo.trabajosec.Merge(dt.Tables[7]);
                            }
                            if (dt.Tables[8].Rows.Count != 0)
                            {
                                dtinfo.refredrelacion.Merge(dt.Tables[8]);
                            }
                            if (dt.Tables[9].Rows.Count != 0)
                            {
                                dtinfo.refbancarias.Merge(dt.Tables[9]);
                            }
                            if (dt.Tables[10].Rows.Count != 0)
                            {
                                dtinfo.refpersonales.Merge(dt.Tables[10]);
                            }
                            if (dt.Tables[11].Rows.Count != 0)
                            {
                                dtinfo.refcomerciales.Merge(dt.Tables[11]);
                            }
                            if (dt.Tables[13].Rows.Count != 0)
                            {
                                dtinfo.direccionconyu.Merge(dt.Tables[13]);
                            }
                            if (dt.Tables[14].Rows.Count != 0)
                            {
                                dtinfo.vinculados.Merge(dt.Tables[14]);
                            }

                            if (dt.Tables[15].Rows.Count != 0)
                            {
                                dtinfo.beneficiarios.Merge(dt.Tables[15]);
                            }


                            grdCertificadosVotacion.DataSource = dtinfo.certificados;
                            grdCertificadosVotacion.DataBind();
                            cmdNuevoCert_Click(null, null);

                            /*try
                            {
                                if (Convert.ToDecimal(dt.Tables[0].Rows[0]["sing_tipo_edad_socio"].ToString()) == 2)
                                {
                                    dtInfoSocio dtinfoRep = new dtInfoSocio();
                                    if (dtInfRepre.Tables[3].Rows.Count != 0)
                                    {
                                        dtinfoRep.celulares.Merge(dtInfRepre.Tables[3]);
                                        dtinfoRep.tempCelulares.Merge(dtInfRepre.Tables[3]);
                                    }
                                    grdCelulares.DataSource = dtinfoRep.celulares;
                                    grdCelulares.DataBind();
                                }
                                else
                                {
                                    grdCelulares.DataSource = dtinfo.celulares;
                                    grdCelulares.DataBind();
                                }
                            }
                            catch
                            { }*/
                            grdCelulares.DataSource = dtinfo.celulares;
                            grdCelulares.DataBind();
                            cmdNuevoCelular_Click(null, null);
                            grdCargasFamiliares.DataSource = dtinfo.cargasfamiliares;
                            grdCargasFamiliares.DataBind();
                            cmdNuevoCargasFamiliares_Click(null, null);

                            grdBeneficiarios.DataSource = dtinfo.beneficiarios;
                            grdBeneficiarios.DataBind();
                            cmdNuevoBenef_Click(null, null);

                            /* try
                             {
                                 if (Convert.ToDecimal(dt.Tables[0].Rows[0]["sing_tipo_edad_socio"].ToString()) == 2 )
                                 {
                                     dtInfoSocio dtinfoRep = new dtInfoSocio();

                                     if (dtInfRepre.Tables[5].Rows.Count != 0)
                                     {
                                         dtinfoRep.direccionsocio.Merge(dtInfRepre.Tables[5]);
                                         dtinfoRep.tempdireccionsocio.Merge(dtInfRepre.Tables[5]);
                                     }
                                     grdDireccion.DataSource = dtinfoRep.direccionsocio;
                                     grdDireccion.DataBind();
                                 }
                                 else
                                 {
                                     grdDireccion.DataSource = dtinfo.direccionsocio;
                                     grdDireccion.DataBind();
                                 }
                             }
                             catch
                             { }*/
                            grdDireccion.DataSource = dtinfo.direccionsocio;
                            grdDireccion.DataBind();
                            cmdNuevoDirecc_Click(null, null);
                            grdTrabajoPrin.DataSource = dtinfo.trabajoprin;
                            grdTrabajoPrin.DataBind();
                            cmdNuevoActPrincipal_Click(null, null);
                            grdTrabajoSec.DataSource = dtinfo.trabajosec;
                            grdTrabajoSec.DataBind();
                            cmdNuevoActSecundaria_Click(null, null);
                            grdRefBancarias.DataSource = dtinfo.refbancarias;
                            grdRefBancarias.DataBind();
                            cmdNuevoRefBanc_Click(null, null);
                            grdRefPersonales.DataSource = dtinfo.refpersonales;
                            grdRefPersonales.DataBind();
                            cmdNuevoRefPer_Click(null, null);
                            grdRefComerciales.DataSource = dtinfo.refcomerciales;
                            grdRefComerciales.DataBind();
                            cmdNuevoCorm_Click(null, null);
                            grdRefRedRelacion.DataSource = dtinfo.refredrelacion;
                            grdRefRedRelacion.DataBind();
                            cmdNuevoRedRelacion_Click(null, null);
                            grdDireccionConyu.DataSource = dtinfo.direccionconyu;
                            grdDireccionConyu.DataBind();
                            cmdConyuNuevoDirecc_Click(null, null);
                            grdVinculados.DataSource = dtinfo.vinculados;
                            grdVinculados.DataBind();


                            ViewState.Add("infosocio", dtinfo);

                            if (dt.Tables[12].Rows.Count > 0)
                            {
                                cmbTipoIDConyugue.SelectedValue = dt.Tables[12].Rows[0]["codigo_identificacion"].ToString();
                                txtNumeroIdConyuge.Text = dt.Tables[12].Rows[0]["codigo_numero_id"].ToString();
                                txtNombresConyuge.Text = dt.Tables[12].Rows[0]["mcli_nombres"].ToString();
                                txtApellidosConyuge.Text = dt.Tables[12].Rows[0]["mcli_apellidos"].ToString();
                                optSexoConyuge.SelectedValue = dt.Tables[12].Rows[0]["mcli_sexo"].ToString();
                                txtFechaNacimientoConyu.Text = dt.Tables[12].Rows[0]["mcli_fecnaci"].ToString();
                                txtCodigoLugarNaciConyu.Text = dt.Tables[12].Rows[0]["mcli_lugnaci"].ToString();
                                txtNombreLugarConyu.Text = dt.Tables[12].Rows[0]["NOMBRE_LUGNACI"].ToString();

                                try
                                {
                                    cmbProfesionConyuge.SelectedValue = dt.Tables[12].Rows[0]["codigo_profesion"].ToString();
                                    cmbProfesionConyuge_SelectedIndexChanged(null, null);
                                }
                                catch
                                { }

                                try
                                {
                                    //cmbSectorConyu.SelectedValue = dt.Tables[12].Rows[0]["codigo_ocupacion"].ToString();
                                    //regrese aca
                                    txtCodigoSectorConyu.Text = dt.Tables[12].Rows[0]["codigo_sector_activ_eco"].ToString();
                                    //cmbSectorConyu_SelectedIndexChanged(null, null);
                                    recuperaSector3();


                                }
                                catch { }
                                try
                                {
                                    //cmbSubSectorConyu.SelectedValue = dt.Tables[12].Rows[0]["codigo_sector_activ_eco"].ToString();
                                    cmbSubSectorConyu.SelectedValue = dt.Tables[12].Rows[0]["codigo_det_activ_eco"].ToString();
                                    cmbSubSectorConyu_SelectedIndexChanged(null, null);

                                }
                                catch { }
                                try
                                {
                                    //cmbIndustriaConyuge.SelectedValue = dt.Tables[12].Rows[0]["codigo_det_activ_eco"].ToString();

                                    cmbIndustriaConyuge.SelectedValue = dt.Tables[12].Rows[0]["codigo_ocupacion"].ToString();
                                    cmbIndustriaConyuge_SelectedIndexChanged(null, null);
                                }
                                catch { }
                                try
                                {
                                    cmbInstrccionConyuge.SelectedValue = dt.Tables[12].Rows[0]["codigo_instruccion"].ToString();
                                    cmbInstrccionConyuge_SelectedIndexChanged(null, null);
                                }
                                catch { }
                                txtIngresosConyuge.Text = dt.Tables[12].Rows[0]["ingresos_conyuge"].ToString();
                                txtLugarTrabajoConyuge.Text = dt.Tables[12].Rows[0]["lugtracon"].ToString();
                            }



                            //*****************************************************************************
                            //Carga de Flujo de Informacion Financiera del Socio

                            DataSet dt2 = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_NEGOCIO(out sError);
                            ViewState["P_NEGOCIO"] = dt2;
                            SetInitialRow();
                            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
                            DataRow drCurrentRow = null;

                            for (int i = 0; i < dtFluFin.Tables[4].Rows.Count; i++)
                            {
                                drCurrentRow = dtCurrentTable.NewRow();
                                drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                                dtCurrentTable.Rows[i]["Actividad"] = dtFluFin.Tables[4].Rows[i]["codigo_negocio"].ToString();
                                dtCurrentTable.Rows[i]["Tamano"] = dtFluFin.Tables[4].Rows[i]["tamano_negocio"].ToString();
                                dtCurrentTable.Rows[i]["Tipo"] = dtFluFin.Tables[4].Rows[i]["tipo_negocio"].ToString();
                                dtCurrentTable.Rows[i]["Ventas"] = dtFluFin.Tables[4].Rows[i]["ingresos_ventas_contado"].ToString();
                                dtCurrentTable.Rows[i]["CtasXCobrar"] = dtFluFin.Tables[4].Rows[i]["recuperacion_ctas_cobrar"].ToString();
                                dtCurrentTable.Rows[i]["CompraCost"] = dtFluFin.Tables[4].Rows[i]["compras_costos_ventas"].ToString();
                                dtCurrentTable.Rows[i]["ManoObra"] = dtFluFin.Tables[4].Rows[i]["mano_obra_directa"].ToString();
                                dtCurrentTable.Rows[i]["GastosEmpresa"] = dtFluFin.Tables[4].Rows[i]["gastos_empresa"].ToString();
                                dtCurrentTable.Rows[i]["DeudaEmpresa"] = dtFluFin.Tables[4].Rows[i]["deuda_financieras_negocio"].ToString();
                                dtCurrentTable.Rows[i]["Actividad1"] = dtFluFin.Tables[4].Rows[i]["tipo_nivel"].ToString();
                                dtCurrentTable.Rows.Add(drCurrentRow);
                                txtTotalEndeudamiento.Text = dtFluFin.Tables[4].Rows[i]["monto_total_endeudamiento"].ToString();
                                txtCuotaMensual.Text = dtFluFin.Tables[4].Rows[i]["cuota_mensual"].ToString();
                                chkTieneNegocio.Checked = dtFluFin.Tables[4].Rows[i]["tiene_negocio"].ToString() == "S" ? true : false;
                                txtNombNego.Text = dtFluFin.Tables[4].Rows[i]["nombre_negocio"].ToString();
                                txtIngresosNego.Text = dtFluFin.Tables[4].Rows[i]["ingresos_negocio"].ToString();
                                txtCargoNego.Text = dtFluFin.Tables[4].Rows[i]["cargo_negocio"].ToString();
                                txtActNego.Text = dtFluFin.Tables[4].Rows[i]["actividad_negocio"].ToString();
                                txtFechaIng.Text = dtFluFin.Tables[4].Rows[i]["fecha_ingreso_negocio"].ToString();
                                txtDirNego.Text = dtFluFin.Tables[4].Rows[i]["direccion_negocio"].ToString();
                                txtTelfNego.Text = dtFluFin.Tables[4].Rows[i]["telefono_negocio"].ToString();

                            }
                            chkTieneNegocio_CheckedChanged(null, null);
                            grdNegocio.DataSource = dtCurrentTable;
                            grdNegocio.DataBind();
                            SetPreviousData();



                            calcularSumasFlujoCajaNegocio();

                            DataTable dtIngresos = null, dtEgresos = null;
                            DataSet dtCtas = null;
                            dtIngresos = CrearTablaTemporalIngresosEgresos();
                            dtEgresos = CrearTablaTemporalIngresosEgresos();

                            for (int i = 0; i < dtFluFin.Tables[2].Rows.Count; i++)
                            {
                                dtIngresos.Rows.Add(dtFluFin.Tables[2].Rows[i]["codigo"].ToString(), dtFluFin.Tables[2].Rows[i]["descripcion"].ToString(), dtFluFin.Tables[2].Rows[i]["valor_ingreso"].ToString(), dtFluFin.Tables[2].Rows[i]["observacion"].ToString());
                            }
                            for (int i = 0; i < dtFluFin.Tables[3].Rows.Count; i++)
                            {

                                dtEgresos.Rows.Add(dtFluFin.Tables[3].Rows[i]["codigo"].ToString(), dtFluFin.Tables[3].Rows[i]["descripcion"].ToString(), dtFluFin.Tables[3].Rows[i]["valor_egreso"].ToString(), dtFluFin.Tables[3].Rows[i]["observacion"].ToString());
                            }
                            dtCtas = new DataSet();
                            dtCtas.Tables.Add(dtIngresos);
                            dtCtas.Tables[0].TableName = "dtIngresosSocio";
                            dtCtas.Tables.Add(dtEgresos);
                            dtCtas.Tables[1].TableName = "dtEgresosSocio";
                            Session["dtCtasEISocio"] = dtCtas;

                            grdIngresos.DataSource = dtCtas.Tables[0];
                            grdIngresos.DataBind();
                            grdEgresos.DataSource = dtCtas.Tables[1];
                            grdEgresos.DataBind();

                            cmdRefrescar_Click(null, null);

                            DataTable dtActivosSocio = null, dtPasivosSocio = null;
                            dtActivosSocio = CrearTablaTemporalIngresosEgresos();
                            dtPasivosSocio = CrearTablaTemporalIngresosEgresos();

                            for (int i = 0; i < dtFluFin.Tables[0].Rows.Count; i++)
                            {
                                dtActivosSocio.Rows.Add(dtFluFin.Tables[0].Rows[i]["cue_codigo"].ToString(), dtFluFin.Tables[0].Rows[i]["descripcion"].ToString(), dtFluFin.Tables[0].Rows[i]["valor"].ToString(), dtFluFin.Tables[0].Rows[i]["observacion"].ToString());
                            }
                            for (int i = 0; i < dtFluFin.Tables[1].Rows.Count; i++)
                            {
                                dtPasivosSocio.Rows.Add(dtFluFin.Tables[1].Rows[i]["cue_codigo"].ToString(), dtFluFin.Tables[1].Rows[i]["descripcion"].ToString(), dtFluFin.Tables[1].Rows[i]["valor"].ToString(), dtFluFin.Tables[1].Rows[i]["observacion"].ToString());
                            }

                            dtCtas = new DataSet();
                            dtCtas.Tables.Add(dtActivosSocio);
                            dtCtas.Tables[0].TableName = "dtActivosSocio";
                            dtCtas.Tables.Add(dtPasivosSocio);
                            dtCtas.Tables[1].TableName = "dtPasivosSocio";
                            Session["dtCtasSocio"] = dtCtas;

                            grdActivos.DataSource = dtCtas.Tables[0];
                            grdActivos.DataBind();
                            grdPasivos.DataSource = dtCtas.Tables[1];
                            grdPasivos.DataBind();
                            cmdRefrescarInfFinanciera_Click(null, null);
                            //*****************************************************************************
                            // FIN.!!!  Carga de Flujo de Informacion Financiera del Socio

                            ImgFotoFirma.ImageUrl = "";
                            ImgFotoSocio.ImageUrl = "";
                            try
                            {
                                Byte[] bytes = ((byte[])(dt.Tables[0].Rows[0]["FIRMA"]));
                                string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                                ImgFotoFirma.ImageUrl = "data:image/png;base64," + base64String;
                            }
                            catch (Exception ex)
                            {
                                OKMessageBox1.ShowMessage("No existe la foto de la firma...");
                            }

                            try
                            {
                                Byte[] bytes1 = ((byte[])(dt.Tables[0].Rows[0]["FOTO"]));
                                string base64String1 = Convert.ToBase64String(bytes1, 0, bytes1.Length);
                                ImgFotoSocio.ImageUrl = "data:image/png;base64," + base64String1;
                            }
                            catch (Exception ex)
                            {
                                OKMessageBox1.ShowMessage("No existe la foto del socio...");
                            }

                            #region validaciones para bloquear ciertos campos para menores de edad
                            if (Convert.ToDecimal(dt.Tables[0].Rows[0]["sing_tipo_edad_socio"].ToString()) == 2)
                            {
                                lblTipoEdad.Text = dt.Tables[0].Rows[0]["sing_tipo_edad_socio"].ToString();
                                txtCodigoProfecion.Enabled = false;
                                cmbProfesion.Enabled = false;
                                txtObservacionProf.Enabled = false;
                                txtSueldoFamiliar.Enabled = false;
                                txtCauVin.Enabled = false;
                                ddlCauVin.Enabled = false;
                                txtFechaCauVin.Enabled = false;
                                ImageButton1.Enabled = false;
                                dpFecDesvin.Enabled = false;
                                ImageButton2.Enabled = false;
                                txtCargasFamiliares.Enabled = false;
                                txtCodTipRelaCoop.Enabled = false;
                                ddlTipRelaCoop.Enabled = false;
                                cmdExpPolitica.Enabled = false;

                                divDatosAdi.Visible = false;
                                DatTrabajos.Visible = false;
                                DatRefBancarias.Visible = false;
                                DatRefPersonales.Visible = false;
                                DatRefComerciales.Visible = false;
                                DatRedRelaciones.Visible = false;
                                DatSocioVinculados.Visible = false;
                                DatFlujoCaja.Visible = false;
                                DatInfoFianciera.Visible = false;
                            }
                            else
                            {
                                lblTipoEdad.Text = dt.Tables[0].Rows[0]["sing_tipo_edad_socio"].ToString();
                                txtCodigoProfecion.Enabled = true;
                                cmbProfesion.Enabled = true;
                                txtObservacionProf.Enabled = true;
                                txtSueldoFamiliar.Enabled = true;
                                txtCauVin.Enabled = true;
                                ddlCauVin.Enabled = true;
                                txtFechaCauVin.Enabled = true;
                                ImageButton1.Enabled = true;
                                dpFecDesvin.Enabled = true;
                                ImageButton2.Enabled = true;
                                txtCargasFamiliares.Enabled = true;
                                txtCodTipRelaCoop.Enabled = true;
                                ddlTipRelaCoop.Enabled = true;
                                cmdExpPolitica.Enabled = true;

                                divDatosAdi.Visible = true;
                                DatTrabajos.Visible = true;
                                DatRefBancarias.Visible = true;
                                DatRefPersonales.Visible = true;
                                DatRefComerciales.Visible = true;
                                DatRedRelaciones.Visible = true;
                                DatSocioVinculados.Visible = true;
                                DatFlujoCaja.Visible = true;
                                DatInfoFianciera.Visible = true;

                            }
                            #endregion
                        }

                        //*************DATOS PERSONA JURIDICA****************************
                        if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("2") || dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("3"))
                        {
                            btnRegistroCivil.Enabled = false;
                            txtTipoPersona.Text = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();
                            cmbTipoPersona.SelectedValue = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();

                            pnlJuridico.Visible = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("2") ? true : false;
                            pnlNatural.Visible = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("2") ? false : true;

                            if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("3"))
                            {
                                pnlJuridico.Visible = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("3") ? true : false;
                                pnlNatural.Visible = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("3") ? false : true;
                            }

                            pnlJuridicoD.Visible = true;
                            pnlNaturalD.Visible = false;
                            pnlNaturalD1.Visible = false;
                            divDatosAdi.Visible = false;
                            divTieneSeguro.Visible = false;
                            pnlNaturalD2.Visible = false;
                            divFinaLucro.Visible = true;

                            DatTrabajos.Visible = false;
                            DatDatConyuge.Visible = false;
                            DatDirConyuge.Visible = false;

                            txtRazonSocial.Text = dt.Tables[0].Rows[0]["mcli_razon_social"].ToString();

                            txtRepreEmail.Text = dt.Tables[0].Rows[0]["email"].ToString();

                            try
                            {
                                ddlAsesorSocioJuri.SelectedValue = dt.Tables[0].Rows[0]["codigo_oficial_credito"].ToString();
                                ddlAsesorSocioJuri_SelectedIndexChanged(null, null);
                            }
                            catch { }


                            txtSueldoProMenPJ.Text = dt.Tables[0].Rows[0]["sueldo_promedio_mensual"].ToString();


                            try
                            {
                                ddlOriIngreEcoPJ.SelectedValue = dt.Tables[0].Rows[0]["ORIGEN_INGRESO_ECON"].ToString();
                                txtCodOriIngreEcoPJ.Text = ddlOriIngreEcoPJ.SelectedValue;
                            }
                            catch
                            {

                            }

                            try
                            {
                                ddlCausalVinPJ.SelectedValue = dt.Tables[0].Rows[0]["CAUSAL_VINCULACION"].ToString();

                                txtCodCausalVinPJ.Text = ddlCausalVinPJ.SelectedValue;

                            }
                            catch
                            {
                                ddlCausalVinPJ.SelectedValue = "NV";
                            }

                            try
                            {
                                dtpFechaVinPJ.Text = Convert.ToDateTime(dt.Tables[0].Rows[0]["fecha_vinculacion"].ToString()).ToString("dd/MM/yyyy");
                            }
                            catch (Exception) { }

                            try
                            {
                                //PERSONA JURIDICA
                                txtFechaConst.CalendarDate = Convert.ToDateTime(dt.Tables[0].Rows[0]["fecha_constitucion"].ToString());
                            }
                            catch
                            { }

                            try
                            {
                                dpFechaDesvinPerJuri.Text = Convert.ToDateTime(dt.Tables[0].Rows[0]["FECHA_DESVINCULACION"].ToString()).ToString("dd/MM/yyyy");
                            }
                            catch (Exception ex)
                            { }
                            cmbTipoPersona.SelectedValue = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();
                            txtRepreNom1.Text = dt.Tables[0].Rows[0]["mcli_nombre_repres1"].ToString();
                            txtRepreApe1.Text = dt.Tables[0].Rows[0]["mcli_apellido_repres1"].ToString();
                            txtRepreNom2.Text = dt.Tables[0].Rows[0]["mcli_nombre_repres2"].ToString();
                            txtRepreApe2.Text = dt.Tables[0].Rows[0]["mcli_apellido_repres2"].ToString();
                            ddlInsFinancieraPerJuri.SelectedValue = dt.Tables[0].Rows[0]["es_financiera"].ToString();

                            ddlGeneroRepres1.SelectedValue = dt.Tables[0].Rows[0]["GENERO_REPRES1"].ToString();
                            ddlGeneroRepres2.SelectedValue = dt.Tables[0].Rows[0]["GENERO_REPRES2"].ToString();

                            try
                            {
                                ddlTipoIDRepre1.SelectedValue = dt.Tables[0].Rows[0]["SING_IDENF_REP1"].ToString();
                                ddlTipoIDRepre1_SelectedIndexChanged(null, null);
                            }
                            catch (Exception ex)
                            {
                                OKMessageBox1.ShowMessage("Actualizar la Identificación del Representante 1");
                            }

                            try
                            {
                                ddlTipoIDRepre2.SelectedValue = dt.Tables[0].Rows[0]["SING_IDENF_REP2"].ToString();
                                ddlTipoIDRepre2_SelectedIndexChanged(null, null);
                            }
                            catch (Exception ex)
                            {
                                OKMessageBox1.ShowMessage("Actualizar la Identificación del Representante 2");
                            }

                            txtCedulaRepEmp1.Text = dt.Tables[0].Rows[0]["SING_CEDULA_REP1"].ToString();
                            txtCedulaRepEmp2.Text = dt.Tables[0].Rows[0]["SING_CEDULA_REP2"].ToString();

                            dtInfoSocio dtinfo = new dtInfoSocio();

                            if (dt.Tables[3].Rows.Count != 0)
                            {
                                dtinfo.celulares.Merge(dt.Tables[3]);
                            }

                            if (dt.Tables[5].Rows.Count != 0)
                            {
                                dtinfo.direccionsocio.Merge(dt.Tables[5]);
                            }

                            if (dt.Tables[8].Rows.Count != 0)
                            {
                                dtinfo.refredrelacion.Merge(dt.Tables[8]);
                            }
                            if (dt.Tables[9].Rows.Count != 0)
                            {
                                dtinfo.refbancarias.Merge(dt.Tables[9]);
                            }
                            if (dt.Tables[10].Rows.Count != 0)
                            {
                                dtinfo.refpersonales.Merge(dt.Tables[10]);
                            }
                            if (dt.Tables[11].Rows.Count != 0)
                            {
                                dtinfo.refcomerciales.Merge(dt.Tables[11]);
                            }
                            if (dt.Tables[14].Rows.Count != 0)
                            {
                                dtinfo.vinculados.Merge(dt.Tables[14]);
                            }

                            try
                            {
                                if (Convert.ToDecimal(dt.Tables[0].Rows[0]["sing_tipo_edad_socio"].ToString()) == 2)
                                {
                                    dtInfoSocio dtinfoRep = new dtInfoSocio();

                                    if (dtInfRepre.Tables[5].Rows.Count != 0)
                                    {
                                        dtinfoRep.direccionsocio.Merge(dtInfRepre.Tables[5]);
                                        dtinfoRep.tempdireccionsocio.Merge(dtInfRepre.Tables[5]);
                                    }
                                    grdDireccion.DataSource = dtinfoRep.direccionsocio;
                                    grdDireccion.DataBind();
                                }
                                else
                                {
                                    grdDireccion.DataSource = dtinfo.direccionsocio;
                                    grdDireccion.DataBind();
                                }
                            }
                            catch
                            { }


                            grdCelulares.DataSource = dtinfo.celulares;
                            grdCelulares.DataBind();
                            cmdNuevoCelular_Click(null, null);


                            grdDireccion.DataSource = dtinfo.direccionsocio;
                            grdDireccion.DataBind();
                            cmdNuevoDirecc_Click(null, null);

                            grdRefBancarias.DataSource = dtinfo.refbancarias;
                            grdRefBancarias.DataBind();
                            cmdNuevoRefBanc_Click(null, null);

                            grdRefPersonales.DataSource = dtinfo.refpersonales;
                            grdRefPersonales.DataBind();
                            cmdNuevoRefPer_Click(null, null);

                            grdRefComerciales.DataSource = dtinfo.refcomerciales;
                            grdRefComerciales.DataBind();
                            cmdNuevoCorm_Click(null, null);

                            grdRefRedRelacion.DataSource = dtinfo.refredrelacion;
                            grdRefRedRelacion.DataBind();
                            cmdNuevoRedRelacion_Click(null, null);

                            grdDireccionConyu.DataSource = dtinfo.direccionconyu;
                            grdDireccionConyu.DataBind();
                            cmdConyuNuevoDirecc_Click(null, null);

                            grdVinculados.DataSource = dtinfo.vinculados;
                            grdVinculados.DataBind();


                            ViewState.Add("infosocio", dtinfo);


                            //*****************************************************************************
                            //Carga de Flujo de Informacion Financiera del Socio

                            DataSet dt2 = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_NEGOCIO(out sError);
                            ViewState["P_NEGOCIO"] = dt2;
                            SetInitialRow();
                            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
                            DataRow drCurrentRow = null;

                            for (int i = 0; i < dtFluFin.Tables[4].Rows.Count; i++)
                            {
                                drCurrentRow = dtCurrentTable.NewRow();
                                drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                                dtCurrentTable.Rows[i]["Actividad"] = dtFluFin.Tables[4].Rows[i]["codigo_negocio"].ToString();
                                dtCurrentTable.Rows[i]["Tamano"] = dtFluFin.Tables[4].Rows[i]["tamano_negocio"].ToString();
                                dtCurrentTable.Rows[i]["Tipo"] = dtFluFin.Tables[4].Rows[i]["tipo_negocio"].ToString();
                                dtCurrentTable.Rows[i]["Ventas"] = dtFluFin.Tables[4].Rows[i]["ingresos_ventas_contado"].ToString();
                                dtCurrentTable.Rows[i]["CtasXCobrar"] = dtFluFin.Tables[4].Rows[i]["recuperacion_ctas_cobrar"].ToString();
                                dtCurrentTable.Rows[i]["CompraCost"] = dtFluFin.Tables[4].Rows[i]["compras_costos_ventas"].ToString();
                                dtCurrentTable.Rows[i]["ManoObra"] = dtFluFin.Tables[4].Rows[i]["mano_obra_directa"].ToString();
                                dtCurrentTable.Rows[i]["GastosEmpresa"] = dtFluFin.Tables[4].Rows[i]["gastos_empresa"].ToString();
                                dtCurrentTable.Rows[i]["DeudaEmpresa"] = dtFluFin.Tables[4].Rows[i]["deuda_financieras_negocio"].ToString();
                                dtCurrentTable.Rows[i]["Actividad1"] = dtFluFin.Tables[4].Rows[i]["tipo_nivel"].ToString();
                                dtCurrentTable.Rows.Add(drCurrentRow);
                                txtTotalEndeudamiento.Text = dtFluFin.Tables[4].Rows[i]["monto_total_endeudamiento"].ToString();
                                txtCuotaMensual.Text = dtFluFin.Tables[4].Rows[i]["cuota_mensual"].ToString();
                                chkTieneNegocio.Checked = dtFluFin.Tables[4].Rows[i]["tiene_negocio"].ToString() == "S" ? true : false;
                            }
                            chkTieneNegocio_CheckedChanged(null, null);
                            grdNegocio.DataSource = dtCurrentTable;
                            grdNegocio.DataBind();
                            SetPreviousData();



                            calcularSumasFlujoCajaNegocio();

                            DataTable dtIngresos = null, dtEgresos = null;
                            DataSet dtCtas = null;
                            dtIngresos = CrearTablaTemporalIngresosEgresos();
                            dtEgresos = CrearTablaTemporalIngresosEgresos();

                            for (int i = 0; i < dtFluFin.Tables[2].Rows.Count; i++)
                            {
                                dtIngresos.Rows.Add(dtFluFin.Tables[2].Rows[i]["codigo"].ToString(), dtFluFin.Tables[2].Rows[i]["descripcion"].ToString(), dtFluFin.Tables[2].Rows[i]["valor_ingreso"].ToString(), dtFluFin.Tables[2].Rows[i]["observacion"].ToString());
                            }
                            for (int i = 0; i < dtFluFin.Tables[3].Rows.Count; i++)
                            {

                                dtEgresos.Rows.Add(dtFluFin.Tables[3].Rows[i]["codigo"].ToString(), dtFluFin.Tables[3].Rows[i]["descripcion"].ToString(), dtFluFin.Tables[3].Rows[i]["valor_egreso"].ToString(), dtFluFin.Tables[3].Rows[i]["observacion"].ToString());
                            }
                            dtCtas = new DataSet();
                            dtCtas.Tables.Add(dtIngresos);
                            dtCtas.Tables[0].TableName = "dtIngresosSocio";
                            dtCtas.Tables.Add(dtEgresos);
                            dtCtas.Tables[1].TableName = "dtEgresosSocio";
                            Session["dtCtasEISocio"] = dtCtas;

                            grdIngresos.DataSource = dtCtas.Tables[0];
                            grdIngresos.DataBind();
                            grdEgresos.DataSource = dtCtas.Tables[1];
                            grdEgresos.DataBind();

                            cmdRefrescar_Click(null, null);

                            DataTable dtActivosSocio = null, dtPasivosSocio = null;
                            dtActivosSocio = CrearTablaTemporalIngresosEgresos();
                            dtPasivosSocio = CrearTablaTemporalIngresosEgresos();

                            for (int i = 0; i < dtFluFin.Tables[0].Rows.Count; i++)
                            {
                                dtActivosSocio.Rows.Add(dtFluFin.Tables[0].Rows[i]["cue_codigo"].ToString(), dtFluFin.Tables[0].Rows[i]["descripcion"].ToString(), dtFluFin.Tables[0].Rows[i]["valor"].ToString(), dtFluFin.Tables[0].Rows[i]["observacion"].ToString());
                            }
                            for (int i = 0; i < dtFluFin.Tables[1].Rows.Count; i++)
                            {
                                dtPasivosSocio.Rows.Add(dtFluFin.Tables[1].Rows[i]["cue_codigo"].ToString(), dtFluFin.Tables[1].Rows[i]["descripcion"].ToString(), dtFluFin.Tables[1].Rows[i]["valor"].ToString(), dtFluFin.Tables[1].Rows[i]["observacion"].ToString());
                            }

                            dtCtas = new DataSet();
                            dtCtas.Tables.Add(dtActivosSocio);
                            dtCtas.Tables[0].TableName = "dtActivosSocio";
                            dtCtas.Tables.Add(dtPasivosSocio);
                            dtCtas.Tables[1].TableName = "dtPasivosSocio";
                            Session["dtCtasSocio"] = dtCtas;

                            grdActivos.DataSource = dtCtas.Tables[0];
                            grdActivos.DataBind();
                            grdPasivos.DataSource = dtCtas.Tables[1];
                            grdPasivos.DataBind();
                            cmdRefrescarInfFinanciera_Click(null, null);

                            //*****************************************************************************
                            // FIN.!!!  Carga de Flujo de Informacion Financiera del Socio

                        }

                        txtCodigoSocio.Enabled = false;
                        btnBuscarSocio.Enabled = false;

                        ///Validacion necesaria para que de opcion de Imprimir Autorización de Actualización
                        ///que no fueron impresas y no tienen estado de impresion = "S"

                        if (Convert.ToDateTime(lblFechaRegistroSocio.Text).ToString("dd/MM/yyyy") != System.DateTime.Now.ToString("dd/MM/yyyy"))
                        {
                            if (dt.Tables[0].Rows[0]["MOD_EMAIL"].ToString().Length > 0 || dt.Tables[0].Rows[0]["MOD_NUM_CELULAR"].ToString().Length > 0 || dt.Tables[0].Rows[0]["MOD_DIRECCION"].ToString().Length > 0)
                            {
                                if (dt.Tables[0].Rows[0]["MOD_EMAIL"].ToString().Equals("EMAIL"))
                                {
                                    lblModDireccion.Text = "1";
                                }
                                if (dt.Tables[0].Rows[0]["MOD_NUM_CELULAR"].ToString().Equals("NUMERO_CELULAR"))
                                {
                                    lblModTelefono.Text = "1";
                                }

                                if (dt.Tables[0].Rows[0]["MOD_DIRECCION"].ToString().Equals("DIRECCION"))
                                {
                                    lblModEmail.Text = "1";
                                }

                                if (dt.Tables[0].Rows[0]["MOD_IMPRESION"].ToString().Equals("N"))
                                {
                                    btnImpPDFDatosModAutorizacion.Visible = true;
                                }
                            }
                        }

                        string sMensajeError = "", sEtiqueta = "";
                        ListarActualizacionSocios(out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                            return;
                        }
                    }
                    else
                    {
                        Panel1.Style.Add("display", "none");
                        cmdGrabar.Enabled = false;
                        btnDocumentos.Enabled = false;
                        cmdGenerarCodigoWEB.Enabled = false;
                        cmdAsignacionCuentas.Enabled = false;
                        cmdFichaEmpleado.Enabled = false;
                    }

                    if (Mensaje.Length != 0)
                        OKMessageBox1.ShowMessage(Mensaje, "MENSAJERIA");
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
                OKMessageBox1.ShowMessage("Tiene que Ingresar el Codigo de Socio...");
                Panel1.Style.Add("display", "none");
                cmdGrabar.Enabled = false;
                btnDocumentos.Enabled = false;
                cmdGenerarCodigoWEB.Enabled = false;
                cmdAsignacionCuentas.Enabled = false;
                cmdFichaEmpleado.Enabled = false;
            }
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    protected void txtCodigoProfecion_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbProfesion.SelectedValue = txtCodigoProfecion.Text;
        }
        catch
        {
            cmbProfesion.SelectedIndex = 0;
            cmbProfesion_SelectedIndexChanged(null, null);
        }
    }
    protected void cmbProfesion_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoProfecion.Text = cmbProfesion.SelectedValue;
    }
    protected void txtCodigoProfecionConyuge_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbProfesionConyuge.SelectedValue = txtCodigoProfecionConyuge.Text;
        }
        catch
        {
            cmbProfesionConyuge.SelectedIndex = 0;
            cmbProfesionConyuge_SelectedIndexChanged(null, null);
        }
    }
    protected void cmbProfesionConyuge_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoProfecionConyuge.Text = cmbProfesionConyuge.SelectedValue;
    }

    protected void cmbInstruccion_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoInstrucion.Text = cmbInstruccion.SelectedValue;
    }
    protected void txtCodigoInstrucion_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbInstruccion.SelectedValue = txtCodigoInstrucion.Text;
        }
        catch
        {
            cmbInstruccion.SelectedIndex = 0;
            cmbInstruccion_SelectedIndexChanged(null, null);
        }
    }
    protected void cmbAsesor_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoAsesor.Text = cmbAsesor.SelectedValue.ToString();
    }
    protected void txtCodigoAsesor_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbAsesor.SelectedValue = txtCodigoAsesor.Text;
            lblMenAsesor.Text = "";
            txtCodigoAsesor.Focus();
        }
        catch
        {
            lblMenAsesor.Text = "No Existe el Oficial de Credito";
            txtCodigoAsesor.Focus();
        }
    }
    protected void cmbTipoId_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoId.Text = cmbTipoId.SelectedValue.ToString();
    }
    protected void txtTipoId_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbTipoId.SelectedValue = txtTipoId.Text;
        }
        catch
        {
            cmbTipoId.SelectedIndex = 0;
            cmbTipoId_SelectedIndexChanged(null, null);
        }
    }
    protected void txtTipoPersona_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbTipoPersona.SelectedValue = txtTipoPersona.Text;
        }
        catch
        {
            cmbTipoPersona.SelectedIndex = 0;
            cmbTipoPersona_SelectedIndexChanged(null, null);
        }
    }
    protected void cmbTipoPersona_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoPersona.Text = cmbTipoPersona.SelectedValue.ToString();
        pnlNatural.Visible = cmbTipoPersona.SelectedValue.ToString().Equals("1") ? true : false;
        pnlJuridico.Visible = cmbTipoPersona.SelectedValue.ToString().Equals("1") ? false : true;
        pnlNaturalD.Visible = cmbTipoPersona.SelectedValue.ToString().Equals("1") ? true : false;
        pnlNaturalD1.Visible = cmbTipoPersona.SelectedValue.ToString().Equals("1") ? true : false;
        divDatosAdi.Visible = cmbTipoPersona.SelectedValue.ToString().Equals("1") ? true : false;
        divTieneSeguro.Visible = cmbTipoPersona.SelectedValue.ToString().Equals("1") ? true : false;
        pnlNaturalD2.Visible = cmbTipoPersona.SelectedValue.ToString().Equals("1") ? true : false;
        pnlJuridicoD.Visible = cmbTipoPersona.SelectedValue.ToString().Equals("1") ? false : true;
    }

    protected void txtTrabPrinCodSector_TextChanged(object sender, EventArgs e)
    {

    }
    protected void cmbTrabPrinSector_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void txtTrabPrinSubSector_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbTrabPrinSubSector.SelectedValue = txtTrabPrinSubSector.Text;
        }
        catch
        {
            txtTrabPrinSubSector.Text = cmbTrabPrinSubSector.SelectedValue;
        }
        cmbTrabPrinSubSector_SelectedIndexChanged(null, null);
    }
    protected void cmbTrabPrinSubSector_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTrabPrinSubSector.Text = cmbTrabPrinSubSector.SelectedValue;
        DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_INDUSTRIA(txtTrabPrinCodSector.Text, cmbTrabPrinSubSector.SelectedValue.ToString(), out sError);
        cmbTrabPrinIndustria.DataValueField = "codigo";
        cmbTrabPrinIndustria.DataTextField = "descripcion";
        cmbTrabPrinIndustria.DataSource = dt.Tables[0];
        cmbTrabPrinIndustria.DataBind();
        cmbTrabPrinIndustria_SelectedIndexChanged(null, null);
    }
    protected void txtTrabPrinCodigoIndustria_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbTrabPrinIndustria.SelectedValue = txtTrabPrinCodigoIndustria.Text;
        }
        catch
        {
            txtTrabPrinCodigoIndustria.Text = cmbTrabPrinIndustria.SelectedValue;
        }
    }
    protected void cmbTrabPrinIndustria_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTrabPrinCodigoIndustria.Text = cmbTrabPrinIndustria.SelectedValue;
    }
    protected void txtTrabSecCodSector_TextChanged(object sender, EventArgs e)
    {
        //try
        //{
        //    cmbTrabSecSector.SelectedValue = txtTrabSecCodSector.Text;
        //}
        //catch
        //{
        //    txtTrabSecCodSector.Text = cmbTrabSecSector.SelectedValue;
        //}
        //cmbTrabSecSector_SelectedIndexChanged(null, null);
    }
    protected void cmbTrabSecSector_SelectedIndexChanged(object sender, EventArgs e)
    {
        //txtTrabSecCodSector.Text = cmbTrabSecSector.SelectedValue;
        //DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_SUBSECTOR(cmbTrabSecSector.SelectedValue.ToString(), out sError);
        //cmbTrabSecSubSector.DataValueField = "codigo";
        //cmbTrabSecSubSector.DataTextField = "descripcion";
        //cmbTrabSecSubSector.DataSource = dt.Tables[0];
        //cmbTrabSecSubSector.DataBind();
        //cmbTrabSecSubSector_SelectedIndexChanged(null, null);
    }
    protected void txtTrabSecSubSector_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbTrabSecSubSector.SelectedValue = txtTrabSecSubSector.Text;
        }
        catch
        {
            txtTrabSecSubSector.Text = cmbTrabSecSubSector.SelectedValue;
        }
        cmbTrabSecSubSector_SelectedIndexChanged(null, null);
    }
    protected void cmbTrabSecSubSector_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTrabSecSubSector.Text = cmbTrabSecSubSector.SelectedValue;
        DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_INDUSTRIA(txtTrabSecCodSector.Text, cmbTrabSecSubSector.SelectedValue.ToString(), out sError);
        cmbTrabSecIndustria.DataValueField = "codigo";
        cmbTrabSecIndustria.DataTextField = "descripcion";
        cmbTrabSecIndustria.DataSource = dt.Tables[0];
        cmbTrabSecIndustria.DataBind();
        cmbTrabSecIndustria_SelectedIndexChanged(null, null);
    }
    protected void txtTrabSecCodigoIndustria_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbTrabSecIndustria.SelectedValue = txtTrabSecCodigoIndustria.Text;
        }
        catch
        {
            txtTrabSecCodigoIndustria.Text = cmbTrabSecIndustria.SelectedValue;
        }
    }
    protected void cmbTrabSecIndustria_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTrabSecCodigoIndustria.Text = cmbTrabSecIndustria.SelectedValue;
    }


    protected void cmdAgregarCert_Click(object sender, EventArgs e)
    {
        if (txtCertNum.Text.Length != 0)
        {
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            if (lblNuevoCert.Text.Equals("NEW"))
                dtinfo.certificados.Rows.Add(txtCertNum.Text, txtCertFecha.Text, txtCertObservacion.Text);
            else
            {
                int rowNum = Convert.ToInt32(lblNuevoCert.Text);
                dtinfo.certificados.Rows[rowNum]["NUM_CERTIFICADO"] = txtCertNum.Text;
                dtinfo.certificados.Rows[rowNum]["FECHA_CERT"] = txtCertFecha.Text;
                dtinfo.certificados.Rows[rowNum]["OBSERVA_CERT"] = txtCertObservacion.Text;
            }
            ViewState["infosocio"] = dtinfo;
            txtCertNum.Text = "";
            txtCertFecha.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtCertObservacion.Text = "";
            lblNuevoCert.Text = "NEW";
            grdCertificadosVotacion.DataSource = dtinfo.certificados;
            grdCertificadosVotacion.DataBind();
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar el Número de Certificado...", "ATENCIÓN");
        }
    }

    protected void cmdNuevoCert_Click(object sender, EventArgs e)
    {
        txtCertNum.Text = "";
        txtCertFecha.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtCertObservacion.Text = "";
        lblNuevoCert.Text = "NEW";
    }
    protected void grdCertificadosVotacion_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            dtinfo.certificados.Rows.RemoveAt(rowNum);
            ViewState["infosocio"] = dtinfo;
            grdCertificadosVotacion.DataSource = dtinfo.certificados;
            grdCertificadosVotacion.DataBind();


        }
        if (e.CommandName == "seleccionar")
        {
            for (int i = 0; i < grdCertificadosVotacion.Rows.Count; i++)
                grdCertificadosVotacion.Rows[i].BackColor = System.Drawing.Color.White;


            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            lblNuevoCert.Text = rowNum.ToString();
            txtCertNum.Text = dtinfo.certificados.Rows[rowNum]["NUM_CERTIFICADO"].ToString();
            try
            {
                txtCertFecha.Text = Convert.ToDateTime(dtinfo.certificados.Rows[rowNum]["FECHA_CERT"].ToString()).ToString("dd/MM/yyyy");
            }
            catch { txtCertFecha.Text = System.DateTime.Now.ToString("dd/MM/yyyy"); }
            txtCertObservacion.Text = dtinfo.certificados.Rows[rowNum]["OBSERVA_CERT"].ToString();


            grdCertificadosVotacion.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
        }
    }

    protected void cmdAgregarCelular_Click(object sender, EventArgs e)
    {
        if (txtCelularNumero.Text.Length != 0)
        {
            if (txtCelularNumero.Text.Length < 10)
            {
                OKMessageBox1.ShowMessage("El número de celular ingresado es incorrecto, debe contener 10 digitos.");
                return;
            }

            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            if (lblNuevoCelular.Text.Equals("NEW"))
                dtinfo.celulares.Rows.Add(txtCelularNumero.Text, txtCelularOperadora.SelectedValue, txtCelularObservacion.Text);
            else
            {
                int rowNum = Convert.ToInt32(lblNuevoCelular.Text);
                dtinfo.celulares.Rows[rowNum]["NUMERO"] = txtCelularNumero.Text;
                dtinfo.celulares.Rows[rowNum]["COMPANIA"] = txtCelularOperadora.SelectedValue;
                dtinfo.celulares.Rows[rowNum]["OBSERVACIONES"] = txtCelularObservacion.Text;
            }
            ViewState["infosocio"] = dtinfo;
            txtCelularNumero.Text = "";
            txtCelularOperadora.SelectedIndex = 0;
            txtCelularObservacion.Text = "";
            lblNuevoCelular.Text = "NEW";
            grdCelulares.DataSource = dtinfo.celulares;
            grdCelulares.DataBind();
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar el Número de Celular...", "ATENCIÓN");
        }
    }
    protected void cmdNuevoCelular_Click(object sender, EventArgs e)
    {
        txtCelularNumero.Text = "";
        txtCelularOperadora.SelectedIndex = 0;
        txtCelularObservacion.Text = "";
        lblNuevoCelular.Text = "NEW";
    }
    protected void grdCelulares_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            dtinfo.celulares.Rows.RemoveAt(rowNum);
            ViewState["infosocio"] = dtinfo;
            grdCelulares.DataSource = dtinfo.celulares;
            grdCelulares.DataBind();
        }
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdCelulares.Rows.Count; i++)
                    grdCelulares.Rows[i].BackColor = System.Drawing.Color.White;


                int rowNum = int.Parse(e.CommandArgument.ToString());
                dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
                lblNuevoCelular.Text = rowNum.ToString();
                txtCelularNumero.Text = dtinfo.celulares.Rows[rowNum]["NUMERO"].ToString();
                if (dtinfo.celulares.Rows[rowNum]["COMPANIA"].ToString().Trim() == ".")
                {
                    OKMessageBox1.ShowMessage("Este numero no tiene un operador de telefonia, favor actualizar");
                }
                else
                {
                    txtCelularOperadora.SelectedValue = dtinfo.celulares.Rows[rowNum]["COMPANIA"].ToString();
                }
                txtCelularObservacion.Text = dtinfo.celulares.Rows[rowNum]["OBSERVACIONES"].ToString();


                grdCelulares.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CELULARES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CELULARES");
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

    protected void cmdAgregarCargasFamiliares_Click(object sender, EventArgs e)
    {
        dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
        if (lblNuevoCargasFamiliares.Text.Equals("NEW"))
        {
            dtinfo.cargasfamiliares.Rows.Add(cmbCargasFamParentesco.SelectedValue.ToString(), cmbCargasFamParentesco.Items[cmbCargasFamParentesco.SelectedIndex].Text,
                                            txtCargasFamFecNac.Text, optCargasFamSexo.SelectedValue.ToString(),
                                            txtCargasFamNombres.Text, cmbCargasFamInstruccion.SelectedValue.ToString(),
                                            cmbCargasFamInstruccion.Items[cmbCargasFamInstruccion.SelectedIndex].Text, txtCargasFamEstablecEducativo.Text, txtCargasFamObservaciones.Text, txtCedCarFamiliares.Text);
        }
        else
        {
            int rowNum = Convert.ToInt32(lblNuevoCargasFamiliares.Text);
            dtinfo.cargasfamiliares.Rows[rowNum]["CODIGO_PARENTESCO"] = cmbCargasFamParentesco.SelectedValue.ToString();
            dtinfo.cargasfamiliares.Rows[rowNum]["NOMBRE_PARENTESCO"] = cmbCargasFamParentesco.Items[cmbCargasFamParentesco.SelectedIndex].Text;
            dtinfo.cargasfamiliares.Rows[rowNum]["FECHA_NACIMIENTO"] = txtCargasFamFecNac.Text;
            dtinfo.cargasfamiliares.Rows[rowNum]["GENERO"] = optCargasFamSexo.SelectedValue.ToString();
            dtinfo.cargasfamiliares.Rows[rowNum]["NOMBRES"] = txtCargasFamNombres.Text;
            dtinfo.cargasfamiliares.Rows[rowNum]["ESCOLARIDAD"] = cmbCargasFamInstruccion.SelectedValue.ToString();
            dtinfo.cargasfamiliares.Rows[rowNum]["NOMBRE_ESCOLARIDAD"] = cmbCargasFamInstruccion.Items[cmbCargasFamInstruccion.SelectedIndex].Text;
            dtinfo.cargasfamiliares.Rows[rowNum]["NOMBRE_ESTAB_EDU"] = txtCargasFamEstablecEducativo.Text;
            dtinfo.cargasfamiliares.Rows[rowNum]["OBSER"] = txtCargasFamObservaciones.Text;

            dtinfo.cargasfamiliares.Rows[rowNum]["CEDULA"] = txtCedCarFamiliares.Text;


        }
        ViewState["infosocio"] = dtinfo;
        cmbCargasFamParentesco.SelectedIndex = 0;
        txtCargasFamFecNac.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        optCargasFamSexo.SelectedIndex = 0;
        txtCargasFamNombres.Text = "";
        cmbCargasFamInstruccion.SelectedIndex = 0;
        txtCargasFamEstablecEducativo.Text = "";
        txtCargasFamObservaciones.Text = "";
        lblNuevoCargasFamiliares.Text = "NEW";
        txtCedCarFamiliares.Text = "";
        grdCargasFamiliares.DataSource = dtinfo.cargasfamiliares;
        grdCargasFamiliares.DataBind();
    }
    protected void cmdNuevoCargasFamiliares_Click(object sender, EventArgs e)
    {
        cmbCargasFamParentesco.SelectedIndex = 0;
        txtCargasFamFecNac.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        optCargasFamSexo.SelectedIndex = 0;
        txtCargasFamNombres.Text = "";
        cmbCargasFamInstruccion.SelectedIndex = 0;
        txtCargasFamEstablecEducativo.Text = "";
        txtCargasFamObservaciones.Text = "";
        lblNuevoCargasFamiliares.Text = "NEW";
    }
    protected void grdCargasFamiliares_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            dtinfo.cargasfamiliares.Rows.RemoveAt(rowNum);
            ViewState["infosocio"] = dtinfo;
            grdCargasFamiliares.DataSource = dtinfo.cargasfamiliares;
            grdCargasFamiliares.DataBind();
        }
        if (e.CommandName == "seleccionar")
        {
            for (int i = 0; i < grdCargasFamiliares.Rows.Count; i++)
                grdCargasFamiliares.Rows[i].BackColor = System.Drawing.Color.White;

            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            lblNuevoCargasFamiliares.Text = rowNum.ToString();
            cmbCargasFamParentesco.SelectedValue = dtinfo.cargasfamiliares.Rows[rowNum]["CODIGO_PARENTESCO"].ToString();
            txtCargasFamFecNac.Text = Convert.ToDateTime(dtinfo.cargasfamiliares.Rows[rowNum]["FECHA_NACIMIENTO"].ToString()).ToString("dd/MM/yyyy");
            optCargasFamSexo.SelectedValue = dtinfo.cargasfamiliares.Rows[rowNum]["GENERO"].ToString();
            txtCargasFamNombres.Text = dtinfo.cargasfamiliares.Rows[rowNum]["NOMBRES"].ToString();
            cmbCargasFamInstruccion.SelectedValue = dtinfo.cargasfamiliares.Rows[rowNum]["ESCOLARIDAD"].ToString();
            txtCargasFamEstablecEducativo.Text = dtinfo.cargasfamiliares.Rows[rowNum]["NOMBRE_ESTAB_EDU"].ToString();
            txtCargasFamObservaciones.Text = dtinfo.cargasfamiliares.Rows[rowNum]["OBSER"].ToString();
            txtCedCarFamiliares.Text = dtinfo.cargasfamiliares.Rows[rowNum]["CEDULA"].ToString();

            grdCargasFamiliares.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
        }
    }

    private void colocarDatosDireccionConyuge()
    {
        string dirConyuge = txtCodParrDir.Text;
        string nomParrConyuge = txtNomParrDir.Text;
        string refConyuge = txtRefencia.Text;
        string callePrincConyuge = txtCallePrincipal.Text;
        string calleSecunConyuge = txtCalleSegundaria.Text;
        string numCasConyuge = txtNumero.Text;
        string sectorConyuge = txtSector.Text;
        string telefConyuge = txtTelefonos.Text;
        string tiempoConyuge = txtTiempo.Text;
        string tipoResidencia = cmbRecidencia.SelectedValue;
        string tipoTiempo = cmbTiempo.SelectedValue;

        txtConyuCodParrDir.Text = dirConyuge;
        txtConyuNomParrDir.Text = nomParrConyuge;
        txtConyuRefencia.Text = refConyuge;
        txtConyuCallePrincipal.Text = callePrincConyuge;
        txtConyuCalleSegundaria.Text = calleSecunConyuge;
        txtConyuNumero.Text = numCasConyuge;
        txtConyuSector.Text = sectorConyuge;
        txtConyuTelefonos.Text = telefConyuge;
        txtConyuTiempo.Text = tiempoConyuge;
        cmbConyuRecidencia.SelectedValue = tipoResidencia;
        cmbConyuTiempo.SelectedValue = tipoTiempo;
    }

    protected void limpiarCabeceraDirCony()
    {
        txtConyuCodParrDir.Text = "";
        txtConyuNomParrDir.Text = "";
        txtConyuRefencia.Text = "";
        txtConyuCallePrincipal.Text = "";
        txtConyuCalleSegundaria.Text = "";
        txtConyuNumero.Text = "";
        txtConyuSector.Text = "";
        txtConyuTelefonos.Text = "";
        txtConyuTiempo.Text = "";
    }

    protected void cmdAgregarDirecc_Click(object sender, EventArgs e)
    {
        if (ddlEsCivilSocio.SelectedValue == "1" || ddlEsCivilSocio.SelectedValue == "5")
        {
            colocarDatosDireccionConyuge();
        }
        else
        {
            limpiarCabeceraDirCony();
        }

        string sMargUR = "";
        if (chkMarginalUoR.Checked)
            sMargUR = "U";
        else
            sMargUR = "R";
        dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
        if (lblNewDireSocio.Text.Equals("NEW"))
        {
            dtinfo.direccionsocio.Rows.Add(txtDirecFechaIng.Text, txtCodParrDir.Text, txtNomParrDir.Text,
                                            txtRefencia.Text, txtCallePrincipal.Text, txtNumero.Text, txtCalleSegundaria.Text,
                                            txtSector.Text, txtTelefonos.Text, cmbRecidencia.SelectedValue.ToString(),
                                            cmbRecidencia.Items[cmbRecidencia.SelectedIndex].Text, txtTiempo.Text,
                                            cmbTiempo.SelectedValue.ToString(), cmbTiempo.Items[cmbTiempo.SelectedIndex].Text,
                                            txtLatitud.Text, txtLongitud.Text, optTipoSector.SelectedValue.ToString(), sMargUR, txtCodPostal.Text);
        }
        else
        {
            int rowNum = Convert.ToInt16(lblNewDireSocio.Text);
            dtinfo.direccionsocio.Rows[rowNum]["fecha_ingreso"] = txtDirecFechaIng.Text.ToString();
            dtinfo.direccionsocio.Rows[rowNum]["mcli_lugar_dir"] = txtCodParrDir.Text;
            dtinfo.direccionsocio.Rows[rowNum]["NOMBRE_LUGAR_DIR"] = txtNomParrDir.Text;
            dtinfo.direccionsocio.Rows[rowNum]["mcli_barrio"] = txtRefencia.Text;
            dtinfo.direccionsocio.Rows[rowNum]["mcli_calle_prin"] = txtCallePrincipal.Text;
            dtinfo.direccionsocio.Rows[rowNum]["mcli_numerocasa"] = txtNumero.Text;
            dtinfo.direccionsocio.Rows[rowNum]["mcli_calle_secu"] = txtCalleSegundaria.Text;
            dtinfo.direccionsocio.Rows[rowNum]["mcli_sector"] = txtSector.Text;
            dtinfo.direccionsocio.Rows[rowNum]["mcli_telefonos"] = txtTelefonos.Text;
            dtinfo.direccionsocio.Rows[rowNum]["codigo_postal"] = txtCodPostal.Text;
            dtinfo.direccionsocio.Rows[rowNum]["codigo_residencia"] = cmbRecidencia.SelectedValue;
            dtinfo.direccionsocio.Rows[rowNum]["Nombre_residencia"] = cmbRecidencia.Items[cmbRecidencia.SelectedIndex].Text;
            dtinfo.direccionsocio.Rows[rowNum]["tiempo_residencia"] = txtTiempo.Text;
            dtinfo.direccionsocio.Rows[rowNum]["tipo_tiempo"] = cmbTiempo.SelectedValue;
            dtinfo.direccionsocio.Rows[rowNum]["nomtipo_tiempo"] = cmbTiempo.Items[cmbTiempo.SelectedIndex].Text;
            dtinfo.direccionsocio.Rows[rowNum]["mcli_lat"] = txtLatitud.Text;
            dtinfo.direccionsocio.Rows[rowNum]["mcli_long"] = txtLongitud.Text;
            dtinfo.direccionsocio.Rows[rowNum]["tipo_sector"] = optTipoSector.SelectedValue;
            dtinfo.direccionsocio.Rows[rowNum]["tipo_sector"] = sMargUR;
        }
        ViewState["infosocio"] = dtinfo;
        txtDirecFechaIng.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtCodParrDir.Text = "";
        txtNomParrDir.Text = "";
        txtRefencia.Text = "";
        txtCallePrincipal.Text = "";
        txtNumero.Text = "";
        txtCalleSegundaria.Text = "";
        txtSector.Text = "";
        txtTelefonos.Text = "";
        txtCodPostal.Text = "";
        cmbRecidencia.SelectedIndex = 0;
        txtTiempo.Text = "";
        cmbTiempo.SelectedIndex = 0;
        txtLatitud.Text = "";
        txtLongitud.Text = "";
        lblNewDireSocio.Text = "NEW";
        grdDireccion.DataSource = dtinfo.direccionsocio;
        grdDireccion.DataBind();
    }

    protected void cmdNuevoDirecc_Click(object sender, EventArgs e)
    {
        txtDirecFechaIng.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtCodParrDir.Text = "";
        txtNomParrDir.Text = "";
        txtRefencia.Text = "";
        txtCallePrincipal.Text = "";
        txtNumero.Text = "";
        txtCalleSegundaria.Text = "";
        txtSector.Text = "";
        txtTelefonos.Text = "";
        cmbRecidencia.SelectedIndex = 0;
        txtTiempo.Text = "";
        cmbTiempo.SelectedIndex = 0;
        txtLatitud.Text = "";
        txtLongitud.Text = "";
        lblNewDireSocio.Text = "NEW";
    }
    protected void grdDireccion_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            dtinfo.direccionsocio.Rows.RemoveAt(rowNum);
            ViewState["infosocio"] = dtinfo;
            grdDireccion.DataSource = dtinfo.direccionsocio;
            grdDireccion.DataBind();
        }
        if (e.CommandName == "seleccionar")
        {
            for (int i = 0; i < grdDireccion.Rows.Count; i++)
                grdDireccion.Rows[i].BackColor = System.Drawing.Color.White;


            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];


            txtDirecFechaIng.Text = Convert.ToDateTime(dtinfo.direccionsocio.Rows[rowNum]["fecha_ingreso"].ToString()).ToString("dd/MM/yyyy");
            txtCodParrDir.Text = dtinfo.direccionsocio.Rows[rowNum]["mcli_lugar_dir"].ToString();
            txtNomParrDir.Text = dtinfo.direccionsocio.Rows[rowNum]["NOMBRE_LUGAR_DIR"].ToString();
            txtRefencia.Text = dtinfo.direccionsocio.Rows[rowNum]["mcli_barrio"].ToString();
            txtCallePrincipal.Text = dtinfo.direccionsocio.Rows[rowNum]["mcli_calle_prin"].ToString();
            txtNumero.Text = dtinfo.direccionsocio.Rows[rowNum]["mcli_numerocasa"].ToString();
            txtCalleSegundaria.Text = dtinfo.direccionsocio.Rows[rowNum]["mcli_calle_secu"].ToString();
            txtSector.Text = dtinfo.direccionsocio.Rows[rowNum]["mcli_sector"].ToString();
            txtTelefonos.Text = dtinfo.direccionsocio.Rows[rowNum]["mcli_telefonos"].ToString();
            txtCodPostal.Text = dtinfo.direccionsocio.Rows[rowNum]["codigo_postal"].ToString();
            cmbRecidencia.SelectedValue = dtinfo.direccionsocio.Rows[rowNum]["codigo_residencia"].ToString();
            txtTiempo.Text = dtinfo.direccionsocio.Rows[rowNum]["tiempo_residencia"].ToString();
            try
            {
                cmbTiempo.SelectedValue = dtinfo.direccionsocio.Rows[rowNum]["tipo_tiempo"].ToString();
            }
            catch { }
            txtLatitud.Text = dtinfo.direccionsocio.Rows[rowNum]["mcli_lat"].ToString();
            txtLongitud.Text = dtinfo.direccionsocio.Rows[rowNum]["mcli_long"].ToString();
            optTipoSector.SelectedValue = dtinfo.direccionsocio.Rows[rowNum]["tipo_sector"].ToString();
            chkMarginalUoR.Checked = dtinfo.direccionsocio.Rows[rowNum]["tipo_sector"].ToString().Equals("U") ? true : false;
            lblNewDireSocio.Text = rowNum.ToString();


            grdDireccion.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
        }
        if (e.CommandName == "vermapa")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            string sNombres = "";
            string sDireccionPri = dtinfo.direccionsocio.Rows[rowNum]["mcli_calle_prin"].ToString();
            string sDireccionSeg = dtinfo.direccionsocio.Rows[rowNum]["mcli_calle_secu"].ToString();
            string sNumCasa = dtinfo.direccionsocio.Rows[rowNum]["mcli_numerocasa"].ToString();
            if (pnlNatural.Visible)
            {
                sNombres = txtApellidoPat.Text + " " + txtApellidoMat.Text + " " + txtNombres.Text;
            }
            if (pnlJuridico.Visible)
            {
                sNombres = txtRazonSocial.Text;
            }
            Iframe1.Attributes.Add("src", "mapadelsocio.aspx?lat=" + dtinfo.direccionsocio.Rows[rowNum]["mcli_lat"].ToString() +
                                                            "&lng=" + dtinfo.direccionsocio.Rows[rowNum]["mcli_long"].ToString() +
                                                            "&nombre=" + sNombres + "&sDireccionPri=" + sDireccionPri +
                                                            "&sDireccionSeg=" + sDireccionSeg + "&sNumCasa=" + sNumCasa);
            ModalPopupExtender1.OnOkScript = "NewExpanseOkm()";
            ModalPopupExtender1.OnCancelScript = "Cancelarm()";
            ModalPopupExtender1.Show();
        }
    }

    protected void grdDireccionNueva_RowCommand(object sender, GridViewCommandEventArgs e)
    {
    }
    protected void cmdAgregarActPrincipal_Click(object sender, EventArgs e)
    {
        string sTPSubSector = "", sTPSubSectorText = "", sMensajeError = "";
        if (cmbTrabPrinSubSector.SelectedIndex >= 0)
        {
            sTPSubSector = cmbTrabPrinSubSector.SelectedValue.ToString();
            sTPSubSectorText = cmbTrabPrinSubSector.Items[cmbTrabPrinSubSector.SelectedIndex].Text;
        }
        string sTPInd = "", sTPIndText = "";
        if (cmbTrabPrinIndustria.SelectedIndex >= 0)
        {
            sTPInd = cmbTrabPrinIndustria.SelectedValue.ToString();
            sTPIndText = cmbTrabPrinIndustria.Items[cmbTrabPrinIndustria.SelectedIndex].Text;
        }

        string sValidaFecha = (new clsValidacion()).ValidaFecha("1", txtTrabPrinFechaIngreso.Text, "", out sMensajeError);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, "VALIDA FECHA");
            return;
        }

        dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
        if (lblNuevoActPrincipal.Text.Equals("NEW"))
        {
            dtinfo.trabajoprin.Rows.Add(txtTrabPrinFechaIngreso.Text, txtTrabPrinCodSector.Text, txtTrabPrinSector.Text,
                                        sTPSubSector, sTPSubSectorText, sTPInd, sTPIndText, cmbTrabPrinCargo.SelectedValue.ToString(), txtTrabPrinEmpleador.Text, txtTrabPrinDireccion.Text,
                                        txtTrabPrinTelefono.Text, txtTrabPrinTT.Text, cmbTrabPrinTiempo.SelectedValue.ToString(), cmbTrabPrinTiempo.Items[cmbTrabPrinTiempo.SelectedIndex].Text,
                                        txtTrabPrinObservacion.Text);
        }
        else
        {
            int rowNum = Convert.ToInt32(lblNuevoActPrincipal.Text);
            dtinfo.trabajoprin.Rows[rowNum]["fecha_ingreso"] = txtTrabPrinFechaIngreso.Text;
            dtinfo.trabajoprin.Rows[rowNum]["codigo_sector"] = txtTrabPrinCodSector.Text;
            dtinfo.trabajoprin.Rows[rowNum]["nombre_sector"] = txtTrabPrinSector.Text;
            dtinfo.trabajoprin.Rows[rowNum]["codigo_subsector"] = sTPSubSector;
            dtinfo.trabajoprin.Rows[rowNum]["nombre_subsector"] = sTPSubSectorText;
            dtinfo.trabajoprin.Rows[rowNum]["codigo_industria_nivel1"] = sTPInd;
            dtinfo.trabajoprin.Rows[rowNum]["nombre_industria_nivel1"] = sTPIndText;
            dtinfo.trabajoprin.Rows[rowNum]["cargo"] = cmbTrabPrinCargo.SelectedValue.ToString();
            dtinfo.trabajoprin.Rows[rowNum]["razon_social"] = txtTrabPrinEmpleador.Text;
            dtinfo.trabajoprin.Rows[rowNum]["direccion"] = txtTrabPrinDireccion.Text;
            dtinfo.trabajoprin.Rows[rowNum]["telefono"] = txtTrabPrinTelefono.Text;
            dtinfo.trabajoprin.Rows[rowNum]["tiempo_act_principal"] = txtTrabPrinTT.Text;
            dtinfo.trabajoprin.Rows[rowNum]["tipo_tiempo"] = cmbTrabPrinTiempo.SelectedValue.ToString();
            dtinfo.trabajoprin.Rows[rowNum]["nomtipo_tiempo"] = cmbTrabPrinTiempo.Items[cmbTrabPrinTiempo.SelectedIndex].Text;
            dtinfo.trabajoprin.Rows[rowNum]["observaciones"] = txtTrabPrinObservacion.Text;
        }
        ViewState["infosocio"] = dtinfo;
        txtTrabPrinFechaIngreso.Text = "";
        txtTrabPrinCodSector.Text = " ";
        txtTrabPrinSector.Text = "";
        cmbTrabPrinCargo.SelectedIndex = 0;
        txtTrabPrinEmpleador.Text = "";
        txtTrabPrinDireccion.Text = "";
        txtTrabPrinTelefono.Text = "";
        txtTrabPrinTT.Text = "";
        cmbTrabPrinTiempo.SelectedIndex = 0;
        txtTrabPrinObservacion.Text = "";
        lblNuevoActPrincipal.Text = "NEW";
        grdTrabajoPrin.DataSource = dtinfo.trabajoprin;
        grdTrabajoPrin.DataBind();
    }

    protected void cmdNuevoActPrincipal_Click(object sender, EventArgs e)
    {
        txtTrabPrinFechaIngreso.Text = "";
        txtTrabPrinCodSector.Text = " ";
        txtTrabPrinSector.Text = "";
        cmbTrabPrinCargo.SelectedIndex = 0;
        txtTrabPrinEmpleador.Text = "";
        txtTrabPrinDireccion.Text = "";
        txtTrabPrinTelefono.Text = "";
        txtTrabPrinTT.Text = "";
        cmbTrabPrinTiempo.SelectedIndex = 0;
        txtTrabPrinObservacion.Text = "";
        lblNuevoActPrincipal.Text = "NEW";
    }
    protected void grdTrabajoPrin_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            dtinfo.trabajoprin.Rows.RemoveAt(rowNum);
            ViewState["infosocio"] = dtinfo;
            grdTrabajoPrin.DataSource = dtinfo.trabajoprin;
            grdTrabajoPrin.DataBind();
        }
        if (e.CommandName == "seleccionar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
                lblNuevoActPrincipal.Text = rowNum.ToString();
                txtTrabPrinFechaIngreso.Text = Convert.ToDateTime(dtinfo.trabajoprin.Rows[rowNum]["fecha_ingreso"].ToString()).ToString("dd/MM/yyyy");
                txtTrabPrinCodSector.Text = dtinfo.trabajoprin.Rows[rowNum]["codigo_sector"].ToString();
                recuperaSector();

                DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_SUBSECTOR(txtTrabPrinCodSector.Text, out sError);
                cmbTrabPrinSubSector.DataValueField = "codigo";
                cmbTrabPrinSubSector.DataTextField = "descripcion";
                cmbTrabPrinSubSector.DataSource = dt.Tables[0];
                cmbTrabPrinSubSector.DataBind();
                cmbTrabPrinSubSector_SelectedIndexChanged(null, null);

                try
                {
                    cmbTrabPrinSubSector.SelectedValue = dtinfo.trabajoprin.Rows[rowNum]["codigo_subsector"].ToString();
                    cmbTrabPrinSubSector_SelectedIndexChanged(null, null);
                }
                catch { }
                try
                {
                    cmbTrabPrinIndustria.SelectedValue = dtinfo.trabajoprin.Rows[rowNum]["codigo_industria_nivel1"].ToString();
                    cmbTrabPrinIndustria_SelectedIndexChanged(null, null);
                }
                catch { }
                cmbTrabPrinCargo.SelectedValue = dtinfo.trabajoprin.Rows[rowNum]["cargo"].ToString();
                txtTrabPrinEmpleador.Text = dtinfo.trabajoprin.Rows[rowNum]["razon_social"].ToString();
                txtTrabPrinDireccion.Text = dtinfo.trabajoprin.Rows[rowNum]["direccion"].ToString();
                txtTrabPrinTelefono.Text = dtinfo.trabajoprin.Rows[rowNum]["telefono"].ToString();
                txtTrabPrinTT.Text = dtinfo.trabajoprin.Rows[rowNum]["tiempo_act_principal"].ToString();
                cmbTrabPrinTiempo.SelectedValue = dtinfo.trabajoprin.Rows[rowNum]["tipo_tiempo"].ToString();
                txtTrabPrinObservacion.Text = dtinfo.trabajoprin.Rows[rowNum]["observaciones"].ToString();
            }
            catch { }
        }
    }
    protected void cmdAgregarActSecundaria_Click(object sender, EventArgs e)
    {
        string sTSSubSector = "", sTSSubSectorText = "", sMensajeError = "";
        //if (cmbTrabPrinSubSector.SelectedIndex >= 0)
        //{
        sTSSubSector = cmbTrabSecSubSector.SelectedValue.ToString();
        sTSSubSectorText = cmbTrabSecSubSector.Items[cmbTrabSecSubSector.SelectedIndex].Text;
        //}
        string sTSInd = "", sTSIndText = "";
        //if (cmbTrabPrinIndustria.SelectedIndex >= 0)
        //{
        sTSInd = cmbTrabSecIndustria.SelectedValue.ToString();
        sTSIndText = cmbTrabSecIndustria.Items[cmbTrabSecIndustria.SelectedIndex].Text;
        //}

        string sValidaFecha = (new clsValidacion()).ValidaFecha("1", txtTrabSecFechaIngreso.Text, "", out sMensajeError);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, "VALIDA FECHA");
            return;
        }

        dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];

        if (lblNuevoActSecundaria.Text.Equals("NEW"))
        {
            dtinfo.trabajosec.Rows.Add(txtTrabSecFechaIngreso.Text, txtTrabSecCodSector.Text, txtTrabPrinSectorSecu.Text,
                                        sTSSubSector, sTSSubSectorText, sTSInd, sTSIndText, cmbTrabSecCargo.SelectedValue.ToString(), txtTrabSecEmpleador.Text, txtTrabSecDireccion.Text,
                                        txtTrabSecTelefono.Text, txtTrabSecTT.Text, cmbTrabSecTiempo.SelectedValue.ToString(), cmbTrabSecTiempo.Items[cmbTrabSecTiempo.SelectedIndex].Text,
                                        txtTrabSecObservacion.Text);
        }
        else
        {
            int rowNum = Convert.ToInt32(lblNuevoActSecundaria.Text);
            dtinfo.trabajosec.Rows[rowNum]["fecha_ingreso"] = txtTrabSecFechaIngreso.Text;
            dtinfo.trabajosec.Rows[rowNum]["codigo_sector"] = txtTrabSecCodSector.Text;
            dtinfo.trabajosec.Rows[rowNum]["nombre_sector"] = txtTrabPrinSectorSecu.Text;
            dtinfo.trabajosec.Rows[rowNum]["codigo_subsector"] = sTSSubSector;
            dtinfo.trabajosec.Rows[rowNum]["nombre_subsector"] = sTSSubSectorText;
            dtinfo.trabajosec.Rows[rowNum]["codigo_industria_nivel1"] = sTSInd;
            dtinfo.trabajosec.Rows[rowNum]["nombre_industria_nivel1"] = sTSIndText;
            dtinfo.trabajosec.Rows[rowNum]["cargo"] = cmbTrabSecCargo.SelectedValue.ToString();
            dtinfo.trabajosec.Rows[rowNum]["razon_social"] = txtTrabSecEmpleador.Text;
            dtinfo.trabajosec.Rows[rowNum]["direccion"] = txtTrabSecDireccion.Text;
            dtinfo.trabajosec.Rows[rowNum]["telefono"] = txtTrabSecTelefono.Text;
            dtinfo.trabajosec.Rows[rowNum]["tiempo_act_sec"] = txtTrabSecTT.Text;
            dtinfo.trabajosec.Rows[rowNum]["tipo_tiempo"] = cmbTrabSecTiempo.SelectedValue.ToString();
            dtinfo.trabajosec.Rows[rowNum]["nomtipo_tiempo"] = cmbTrabSecTiempo.Items[cmbTrabSecTiempo.SelectedIndex].Text;
            dtinfo.trabajosec.Rows[rowNum]["observaciones"] = txtTrabSecObservacion.Text;
        }
        ViewState["infosocio"] = dtinfo;
        txtTrabSecFechaIngreso.Text = "";
        txtTrabSecCodSector.Text = "";
        txtTrabPrinSectorSecu.Text = "";
        cmbTrabSecCargo.SelectedIndex = 0;
        txtTrabSecEmpleador.Text = "";
        txtTrabSecDireccion.Text = "";
        txtTrabSecTelefono.Text = "";
        txtTrabSecTT.Text = "";
        cmbTrabSecTiempo.SelectedIndex = 0;
        txtTrabSecObservacion.Text = "";
        lblNuevoActSecundaria.Text = "NEW";
        grdTrabajoSec.DataSource = dtinfo.trabajosec;
        grdTrabajoSec.DataBind();
    }
    protected void cmdNuevoActSecundaria_Click(object sender, EventArgs e)
    {
        txtTrabSecFechaIngreso.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtTrabSecCodSector.Text = "";
        txtTrabPrinSectorSecu.Text = "";

        //cmbTrabSecSector.SelectedIndex = 0;
        //cmbTrabSecSector_SelectedIndexChanged(null, null);
        cmbTrabSecCargo.SelectedIndex = 0;
        txtTrabSecEmpleador.Text = "";
        txtTrabSecDireccion.Text = "";
        txtTrabSecTelefono.Text = "";
        txtTrabSecTT.Text = "";
        cmbTrabSecTiempo.SelectedIndex = 0;
        txtTrabSecObservacion.Text = "";
        lblNuevoActSecundaria.Text = "NEW";
    }
    protected void grdTrabajoSec_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            dtinfo.trabajosec.Rows.RemoveAt(rowNum);
            ViewState["infosocio"] = dtinfo;
            grdTrabajoSec.DataSource = dtinfo.trabajosec;
            grdTrabajoSec.DataBind();
        }
        if (e.CommandName == "seleccionar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            lblNuevoActSecundaria.Text = rowNum.ToString();
            txtTrabSecFechaIngreso.Text = Convert.ToDateTime(dtinfo.trabajosec.Rows[rowNum]["fecha_ingreso"].ToString()).ToString("dd/MM/yyyy");
            txtTrabSecCodSector.Text = dtinfo.trabajosec.Rows[rowNum]["codigo_sector"].ToString();
            recuperaSector2();
            //cmbTrabSecSector_SelectedIndexChanged(null, null);
            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_SUBSECTOR(txtTrabSecCodSector.Text, out sError);
            cmbTrabSecSubSector.DataValueField = "codigo";
            cmbTrabSecSubSector.DataTextField = "descripcion";
            cmbTrabSecSubSector.DataSource = dt.Tables[0];
            cmbTrabSecSubSector.DataBind();
            cmbTrabSecSubSector_SelectedIndexChanged(null, null);

            try
            {
                cmbTrabSecSubSector.SelectedValue = dtinfo.trabajosec.Rows[rowNum]["codigo_subsector"].ToString();
                cmbTrabSecSubSector_SelectedIndexChanged(null, null);
            }
            catch { }
            try
            {
                cmbTrabSecIndustria.SelectedValue = dtinfo.trabajosec.Rows[rowNum]["codigo_industria_nivel1"].ToString();
                cmbTrabSecIndustria_SelectedIndexChanged(null, null);
            }
            catch { }
            cmbTrabSecCargo.SelectedValue = dtinfo.trabajosec.Rows[rowNum]["cargo"].ToString();
            txtTrabSecEmpleador.Text = dtinfo.trabajosec.Rows[rowNum]["razon_social"].ToString();
            txtTrabSecDireccion.Text = dtinfo.trabajosec.Rows[rowNum]["direccion"].ToString();
            txtTrabSecTelefono.Text = dtinfo.trabajosec.Rows[rowNum]["telefono"].ToString();
            txtTrabSecTT.Text = dtinfo.trabajosec.Rows[rowNum]["tiempo_act_sec"].ToString();
            cmbTrabSecTiempo.SelectedValue = dtinfo.trabajosec.Rows[rowNum]["tipo_tiempo"].ToString();
            txtTrabSecObservacion.Text = dtinfo.trabajosec.Rows[rowNum]["observaciones"].ToString();
        }
    }

    protected void cmdAgregarRefBanc_Click(object sender, EventArgs e)
    {
        dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
        if (lblNuevoReferenciaBan.Text.Equals("NEW"))
        {
            dtinfo.refbancarias.Rows.Add(txtRefBTipoCta.Text, txtRefBNumCta.Text, txtRefBInstitucion.Text, txtRefBCifras.Text, txtRefBObservaciones.Text);
        }
        else
        {
            int rowNum = Convert.ToInt32(lblNuevoReferenciaBan.Text);
            dtinfo.refbancarias.Rows[rowNum]["refb_tipo_cta"] = txtRefBTipoCta.Text;
            dtinfo.refbancarias.Rows[rowNum]["refb_num_cta"] = txtRefBNumCta.Text;
            dtinfo.refbancarias.Rows[rowNum]["refb_nom_inst"] = txtRefBInstitucion.Text;
            dtinfo.refbancarias.Rows[rowNum]["refb_cifras"] = txtRefBCifras.Text;
            dtinfo.refbancarias.Rows[rowNum]["refb_observac"] = txtRefBObservaciones.Text;
        }
        ViewState["infosocio"] = dtinfo;
        txtRefBTipoCta.Text = "";
        txtRefBNumCta.Text = "";
        txtRefBInstitucion.Text = "";
        txtRefBCifras.Text = "";
        txtRefBObservaciones.Text = "";
        lblNuevoReferenciaBan.Text = "NEW";
        grdRefBancarias.DataSource = dtinfo.refbancarias;
        grdRefBancarias.DataBind();
    }
    protected void cmdNuevoRefBanc_Click(object sender, EventArgs e)
    {
        txtRefBTipoCta.Text = "";
        txtRefBNumCta.Text = "";
        txtRefBInstitucion.Text = "";
        txtRefBCifras.Text = "";
        txtRefBObservaciones.Text = "";
        lblNuevoReferenciaBan.Text = "NEW";
    }
    protected void grdRefBancarias_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            dtinfo.refbancarias.Rows.RemoveAt(rowNum);
            ViewState["infosocio"] = dtinfo;
            grdRefBancarias.DataSource = dtinfo.refbancarias;
            grdRefBancarias.DataBind();
        }
        if (e.CommandName == "seleccionar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            lblNuevoReferenciaBan.Text = rowNum.ToString();
            txtRefBTipoCta.Text = dtinfo.refbancarias.Rows[rowNum]["refb_tipo_cta"].ToString();
            txtRefBNumCta.Text = dtinfo.refbancarias.Rows[rowNum]["refb_num_cta"].ToString();
            txtRefBInstitucion.Text = dtinfo.refbancarias.Rows[rowNum]["refb_nom_inst"].ToString();
            txtRefBCifras.Text = dtinfo.refbancarias.Rows[rowNum]["refb_cifras"].ToString();
            txtRefBObservaciones.Text = dtinfo.refbancarias.Rows[rowNum]["refb_observac"].ToString();
        }
    }
    protected void cmdAgregarRefPer_Click(object sender, EventArgs e)
    {
        dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
        if (lblNuevoReferenciaPer.Text.Equals("NEW"))
        {
            dtinfo.refpersonales.Rows.Add(txtRefPNombre.Text, txtRefPDireccion.Text, txtRefPTelefono.Text);
        }
        else
        {
            int rowNum = Convert.ToInt32(lblNuevoReferenciaPer.Text);
            dtinfo.refpersonales.Rows[rowNum]["rper_nombre"] = txtRefPNombre.Text;
            dtinfo.refpersonales.Rows[rowNum]["rper_direccion"] = txtRefPDireccion.Text;
            dtinfo.refpersonales.Rows[rowNum]["rper_telefono"] = txtRefPTelefono.Text;
        }
        ViewState["infosocio"] = dtinfo;
        txtRefPNombre.Text = "";
        txtRefPTelefono.Text = "";
        txtRefPDireccion.Text = "";
        lblNuevoReferenciaPer.Text = "NEW";
        grdRefPersonales.DataSource = dtinfo.refpersonales;
        grdRefPersonales.DataBind();
    }
    protected void cmdNuevoRefPer_Click(object sender, EventArgs e)
    {
        txtRefPNombre.Text = "";
        txtRefPTelefono.Text = "";
        txtRefPDireccion.Text = "";
        lblNuevoReferenciaPer.Text = "NEW";
    }
    protected void grdRefPersonales_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            dtinfo.refpersonales.Rows.RemoveAt(rowNum);
            ViewState["infosocio"] = dtinfo;
            grdRefPersonales.DataSource = dtinfo.refpersonales;
            grdRefPersonales.DataBind();
        }
        if (e.CommandName == "seleccionar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            lblNuevoReferenciaPer.Text = rowNum.ToString();
            txtRefPNombre.Text = dtinfo.refpersonales.Rows[rowNum]["rper_nombre"].ToString();
            txtRefPDireccion.Text = dtinfo.refpersonales.Rows[rowNum]["rper_direccion"].ToString();
            txtRefPTelefono.Text = dtinfo.refpersonales.Rows[rowNum]["rper_telefono"].ToString();
        }
    }
    protected void cmdAgregarCorm_Click(object sender, EventArgs e)
    {
        dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
        if (lblNuevoReferenciaCom.Text.Equals("NEW"))
        {
            dtinfo.refcomerciales.Rows.Add(txtRefCEstablecimiento.Text, txtRefCMtoDeuda.Text, txtRefCPlazo.Text,
                                            cmbRefCPerPlazo.SelectedValue.ToString(), cmbRefCPerPlazo.Items[cmbRefCPerPlazo.SelectedIndex].Text,
                                            txtRefCTelefono.Text);
        }
        else
        {
            int rowNum = Convert.ToInt32(lblNuevoReferenciaCom.Text);
            dtinfo.refcomerciales.Rows[rowNum]["reco_estableci"] = txtRefCEstablecimiento.Text;
            dtinfo.refcomerciales.Rows[rowNum]["reco_deuda"] = txtRefCMtoDeuda.Text;
            dtinfo.refcomerciales.Rows[rowNum]["reco_plazo"] = txtRefCPlazo.Text;
            dtinfo.refcomerciales.Rows[rowNum]["reco_per_plazo"] = cmbRefCPerPlazo.SelectedValue.ToString();
            dtinfo.refcomerciales.Rows[rowNum]["nombre_per_plazo"] = cmbRefCPerPlazo.Items[cmbRefCPerPlazo.SelectedIndex].Text;
            dtinfo.refcomerciales.Rows[rowNum]["reco_telefono"] = txtRefCTelefono.Text;
        }
        ViewState["infosocio"] = dtinfo;
        txtRefCEstablecimiento.Text = "";
        txtRefCMtoDeuda.Text = "";
        txtRefCPlazo.Text = "";
        cmbRefCPerPlazo.SelectedIndex = 0;
        txtRefCTelefono.Text = "";
        lblNuevoReferenciaCom.Text = "NEW";
        grdRefComerciales.DataSource = dtinfo.refcomerciales;
        grdRefComerciales.DataBind();
    }
    protected void cmdNuevoCorm_Click(object sender, EventArgs e)
    {
        txtRefCEstablecimiento.Text = "";
        txtRefCMtoDeuda.Text = "";
        txtRefCPlazo.Text = "";
        cmbRefCPerPlazo.SelectedIndex = 0;
        txtRefCTelefono.Text = "";
        lblNuevoReferenciaCom.Text = "NEW";
    }
    protected void grdRefComerciales_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            dtinfo.refcomerciales.Rows.RemoveAt(rowNum);
            ViewState["infosocio"] = dtinfo;
            grdRefComerciales.DataSource = dtinfo.refcomerciales;
            grdRefComerciales.DataBind();
        }
        if (e.CommandName == "seleccionar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            lblNuevoReferenciaCom.Text = rowNum.ToString();
            txtRefCEstablecimiento.Text = dtinfo.refcomerciales.Rows[rowNum]["reco_estableci"].ToString();
            txtRefCMtoDeuda.Text = dtinfo.refcomerciales.Rows[rowNum]["reco_deuda"].ToString();
            txtRefCPlazo.Text = dtinfo.refcomerciales.Rows[rowNum]["reco_plazo"].ToString();
            cmbRefCPerPlazo.SelectedValue = dtinfo.refcomerciales.Rows[rowNum]["reco_per_plazo"].ToString();
            txtRefCTelefono.Text = dtinfo.refcomerciales.Rows[rowNum]["reco_telefono"].ToString();
        }
    }
    protected void cmdAgregarRedRelacion_Click(object sender, EventArgs e)
    {
        dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
        if (lblNuevoRedRelaciones.Text.Equals("NEW"))
        {
            dtinfo.refredrelacion.Rows.Add(cmbRefRedRedRelacion.SelectedValue.ToString(), txtRefRedNombre.Text, txtRefRedDireccion.Text,
                                        txtRefRedTelefono.Text, optRefRedSocio.SelectedValue.ToString(), optRefRedSocio.Items[optRefRedSocio.SelectedIndex].Text,
                                        cmbRefRedTipoRelacion.SelectedValue.ToString(), cmbRefRedTipoRelacion.Items[cmbRefRedTipoRelacion.SelectedIndex].Text,
                                        txtRefRedSocio.Text, cmbRefRedCalificacion.SelectedValue.ToString(), cmbRefRedCalificacion.Items[cmbRefRedCalificacion.SelectedIndex].Text);
        }
        else
        {
            int rowNum = Convert.ToInt32(lblNuevoRedRelaciones.Text);
            dtinfo.refredrelacion.Rows[rowNum]["mcli_parentesco"] = cmbRefRedRedRelacion.SelectedValue.ToString();
            dtinfo.refredrelacion.Rows[rowNum]["mcli_fami_o_socio"] = txtRefRedNombre.Text;
            dtinfo.refredrelacion.Rows[rowNum]["mcli_direc_fami"] = txtRefRedDireccion.Text;
            dtinfo.refredrelacion.Rows[rowNum]["mcli_telef_fami"] = txtRefRedTelefono.Text;
            dtinfo.refredrelacion.Rows[rowNum]["socio_si_no"] = optRefRedSocio.SelectedValue.ToString();
            dtinfo.refredrelacion.Rows[rowNum]["nom_socio_si_no"] = optRefRedSocio.Items[optRefRedSocio.SelectedIndex].Text;
            dtinfo.refredrelacion.Rows[rowNum]["tipo_relacion"] = cmbRefRedTipoRelacion.SelectedValue.ToString();
            dtinfo.refredrelacion.Rows[rowNum]["nom_tipo_relacion"] = cmbRefRedTipoRelacion.Items[cmbRefRedTipoRelacion.SelectedIndex].Text;
            dtinfo.refredrelacion.Rows[rowNum]["conocido_por"] = txtRefRedSocio.Text;
            dtinfo.refredrelacion.Rows[rowNum]["calificacion"] = cmbRefRedCalificacion.SelectedValue.ToString();
            dtinfo.refredrelacion.Rows[rowNum]["nom_calificacion"] = cmbRefRedCalificacion.Items[cmbRefRedCalificacion.SelectedIndex].Text;
        }
        ViewState["infosocio"] = dtinfo;
        cmbRefRedRedRelacion.SelectedIndex = 0;
        txtRefRedNombre.Text = "";
        txtRefRedDireccion.Text = "";
        txtRefRedTelefono.Text = "";
        optRefRedSocio.SelectedIndex = 0;
        cmbRefRedTipoRelacion.SelectedIndex = 0;
        txtRefRedSocio.Text = "";
        cmbRefRedCalificacion.SelectedIndex = 0;
        lblNuevoRedRelaciones.Text = "NEW";
        grdRefRedRelacion.DataSource = dtinfo.refredrelacion;
        grdRefRedRelacion.DataBind();

    }
    protected void cmdNuevoRedRelacion_Click(object sender, EventArgs e)
    {
        cmbRefRedRedRelacion.SelectedIndex = 0;
        txtRefRedNombre.Text = "";
        txtRefRedDireccion.Text = "";
        txtRefRedTelefono.Text = "";
        optRefRedSocio.SelectedIndex = 0;
        cmbRefRedTipoRelacion.SelectedIndex = 0;
        txtRefRedSocio.Text = "";
        cmbRefRedCalificacion.SelectedIndex = 0;
        lblNuevoRedRelaciones.Text = "NEW";
    }
    protected void grdRefRedRelacion_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            dtinfo.refredrelacion.Rows.RemoveAt(rowNum);
            ViewState["infosocio"] = dtinfo;
            grdRefRedRelacion.DataSource = dtinfo.refredrelacion;
            grdRefRedRelacion.DataBind();
        }
        if (e.CommandName == "seleccionar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            lblNuevoRedRelaciones.Text = rowNum.ToString();
            cmbRefRedRedRelacion.SelectedValue = dtinfo.refredrelacion.Rows[rowNum]["mcli_parentesco"].ToString();
            txtRefRedNombre.Text = dtinfo.refredrelacion.Rows[rowNum]["mcli_fami_o_socio"].ToString();
            txtRefRedDireccion.Text = dtinfo.refredrelacion.Rows[rowNum]["mcli_direc_fami"].ToString();
            txtRefRedTelefono.Text = dtinfo.refredrelacion.Rows[rowNum]["mcli_telef_fami"].ToString();
            optRefRedSocio.SelectedValue = dtinfo.refredrelacion.Rows[rowNum]["socio_si_no"].ToString();
            cmbRefRedTipoRelacion.SelectedValue = dtinfo.refredrelacion.Rows[rowNum]["tipo_relacion"].ToString();
            txtRefRedSocio.Text = dtinfo.refredrelacion.Rows[rowNum]["conocido_por"].ToString();
            cmbRefRedCalificacion.SelectedValue = dtinfo.refredrelacion.Rows[rowNum]["calificacion"].ToString();
        }
    }
    protected void txtCodigoSectorConyu_TextChanged(object sender, EventArgs e)
    {
        //try
        //{
        //    cmbSectorConyu.SelectedValue = txtCodigoSectorConyu.Text;
        //}
        //catch
        //{
        //    cmbSectorConyu.SelectedIndex = 0;
        //    cmbSectorConyu_SelectedIndexChanged(null, null);
        //}
    }
    //protected void cmbSectorConyu_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    txtCodigoSectorConyu.Text = cmbSectorConyu.SelectedValue;
    //    DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_SUBSECTOR(txtCodigoSectorConyu.Text, out sError);
    //    cmbSubSectorConyu.DataValueField = "codigo";
    //    cmbSubSectorConyu.DataTextField = "descripcion";
    //    cmbSubSectorConyu.DataSource = dt.Tables[0];
    //    cmbSubSectorConyu.DataBind();
    //    cmbSubSectorConyu_SelectedIndexChanged(null, null);
    //}
    protected void txtCodigoSubSectorConyu_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbSubSectorConyu.SelectedValue = txtCodigoSubSectorConyu.Text;
        }
        catch
        {
            cmbSubSectorConyu.SelectedIndex = 0;
            cmbSubSectorConyu_SelectedIndexChanged(null, null);
        }
    }
    protected void cmbSubSectorConyu_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoSubSectorConyu.Text = cmbSubSectorConyu.SelectedValue;
        DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_INDUSTRIA(txtCodigoSectorConyu.Text, txtCodigoSubSectorConyu.Text, out sError);//cmbTrabPrinSector.SelectedValue.ToString(), cmbTrabPrinSubSector.SelectedValue.ToString()
        cmbIndustriaConyuge.DataValueField = "codigo";
        cmbIndustriaConyuge.DataTextField = "descripcion";
        cmbIndustriaConyuge.DataSource = dt.Tables[0];
        cmbIndustriaConyuge.DataBind();
        cmbIndustriaConyuge_SelectedIndexChanged(null, null);
    }
    protected void txtCodigoIndustriaConyuge_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbIndustriaConyuge.SelectedValue = txtCodigoIndustriaConyuge.Text;
        }
        catch
        {
            cmbIndustriaConyuge.SelectedIndex = 0;
            cmbIndustriaConyuge_SelectedIndexChanged(null, null);
        }
    }
    protected void cmbIndustriaConyuge_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoIndustriaConyuge.Text = cmbIndustriaConyuge.SelectedValue.ToString();
    }
    protected void txtCodigoNivelInstrucionConyuge_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbInstrccionConyuge.SelectedValue = txtCodigoNivelInstrucionConyuge.Text;
        }
        catch
        {
            cmbIndustriaConyuge.SelectedIndex = 0;
            cmbInstrccionConyuge_SelectedIndexChanged(null, null);
        }
    }
    protected void cmbInstrccionConyuge_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoNivelInstrucionConyuge.Text = cmbInstrccionConyuge.SelectedValue;
    }

    protected void cmdConyuAgregarDirecc_Click(object sender, EventArgs e)
    {

        dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
        if (lblNuevoDireConyu.Text.Equals("NEW"))
        {
            dtinfo.direccionconyu.Rows.Add(txtConyuDirecFechaIng.Text, txtConyuCodParrDir.Text, txtConyuNomParrDir.Text,
                                            txtConyuRefencia.Text, txtConyuCallePrincipal.Text, txtConyuNumero.Text, txtConyuCalleSegundaria.Text,
                                            txtConyuSector.Text, txtConyuTelefonos.Text, cmbConyuRecidencia.SelectedValue.ToString(),
                                            cmbConyuRecidencia.Items[cmbConyuRecidencia.SelectedIndex].Text, txtConyuTiempo.Text,
                                            cmbConyuTiempo.SelectedValue.ToString(), cmbConyuTiempo.Items[cmbConyuTiempo.SelectedIndex].Text);
        }
        else
        {
            int rowNum = Convert.ToInt32(lblNuevoDireConyu.Text);
            dtinfo.direccionconyu.Rows[rowNum]["Fecha_Ingreso"] = txtConyuDirecFechaIng.Text;
            dtinfo.direccionconyu.Rows[rowNum]["Mcli_Lugar_Dir"] = txtConyuCodParrDir.Text;
            dtinfo.direccionconyu.Rows[rowNum]["NOMBRE_LUGAR_DIR"] = txtConyuNomParrDir.Text;
            dtinfo.direccionconyu.Rows[rowNum]["MCLI_BARRIO"] = txtConyuRefencia.Text;
            dtinfo.direccionconyu.Rows[rowNum]["Mcli_Calle_Prin"] = txtConyuCallePrincipal.Text;
            dtinfo.direccionconyu.Rows[rowNum]["Mcli_Numerocasa"] = txtConyuNumero.Text;
            dtinfo.direccionconyu.Rows[rowNum]["Mcli_Calle_Secu"] = txtConyuCalleSegundaria.Text;
            dtinfo.direccionconyu.Rows[rowNum]["Mcli_Sector"] = txtConyuSector.Text;
            dtinfo.direccionconyu.Rows[rowNum]["Mcli_Telefonos"] = txtConyuTelefonos.Text;
            dtinfo.direccionconyu.Rows[rowNum]["Codigo_Residencia"] = cmbConyuRecidencia.SelectedValue.ToString();
            dtinfo.direccionconyu.Rows[rowNum]["Nombre_residencia"] = cmbConyuRecidencia.Items[cmbConyuRecidencia.SelectedIndex].Text;
            dtinfo.direccionconyu.Rows[rowNum]["Tiempo_Residencia"] = txtConyuTiempo.Text;
            dtinfo.direccionconyu.Rows[rowNum]["Tipo_Tiempo"] = cmbConyuTiempo.SelectedValue.ToString();
            dtinfo.direccionconyu.Rows[rowNum]["nomtipo_tiempo"] = cmbConyuTiempo.Items[cmbConyuTiempo.SelectedIndex].Text;
        }
        ViewState["infosocio"] = dtinfo;
        txtConyuDirecFechaIng.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtConyuCodParrDir.Text = "";
        txtConyuNomParrDir.Text = "";
        txtConyuRefencia.Text = "";
        txtConyuCallePrincipal.Text = "";
        txtConyuNumero.Text = "";
        txtConyuCalleSegundaria.Text = "";
        txtConyuSector.Text = "";
        txtConyuTelefonos.Text = "";
        cmbConyuRecidencia.SelectedIndex = 0;
        txtConyuTiempo.Text = "";
        cmbConyuTiempo.SelectedIndex = 0;
        lblNuevoDireConyu.Text = "NEW";
        grdDireccionConyu.DataSource = dtinfo.direccionconyu;
        grdDireccionConyu.DataBind();
    }
    protected void cmdConyuNuevoDirecc_Click(object sender, EventArgs e)
    {
        txtConyuDirecFechaIng.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtConyuCodParrDir.Text = "";
        txtConyuNomParrDir.Text = "";
        txtConyuRefencia.Text = "";
        txtConyuCallePrincipal.Text = "";
        txtConyuNumero.Text = "";
        txtConyuCalleSegundaria.Text = "";
        txtConyuSector.Text = "";
        txtConyuTelefonos.Text = "";
        cmbConyuRecidencia.SelectedIndex = 0;
        txtConyuTiempo.Text = "";
        cmbConyuTiempo.SelectedIndex = 0;
        lblNuevoDireConyu.Text = "NEW";
    }
    protected void grdConyuDireccion_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            dtinfo.direccionconyu.Rows.RemoveAt(rowNum);
            ViewState["infosocio"] = dtinfo;
            grdDireccionConyu.DataSource = dtinfo.direccionconyu;
            grdDireccionConyu.DataBind();
        }
        if (e.CommandName == "seleccionar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            lblNuevoDireConyu.Text = rowNum.ToString();
            txtConyuDirecFechaIng.Text = Convert.ToDateTime(dtinfo.direccionconyu.Rows[rowNum]["Fecha_Ingreso"].ToString()).ToString("dd/MM/yyyy");
            txtConyuCodParrDir.Text = dtinfo.direccionconyu.Rows[rowNum]["Mcli_Lugar_Dir"].ToString();
            txtConyuNomParrDir.Text = dtinfo.direccionconyu.Rows[rowNum]["NOMBRE_LUGAR_DIR"].ToString();
            txtConyuRefencia.Text = dtinfo.direccionconyu.Rows[rowNum]["MCLI_BARRIO"].ToString();
            txtConyuCallePrincipal.Text = dtinfo.direccionconyu.Rows[rowNum]["Mcli_Calle_Prin"].ToString();
            txtConyuNumero.Text = dtinfo.direccionconyu.Rows[rowNum]["Mcli_Numerocasa"].ToString();
            txtConyuCalleSegundaria.Text = dtinfo.direccionconyu.Rows[rowNum]["Mcli_Calle_Secu"].ToString();
            txtConyuSector.Text = dtinfo.direccionconyu.Rows[rowNum]["Mcli_Sector"].ToString();
            txtConyuTelefonos.Text = dtinfo.direccionconyu.Rows[rowNum]["Mcli_Telefonos"].ToString();
            cmbConyuRecidencia.SelectedValue = dtinfo.direccionconyu.Rows[rowNum]["Codigo_Residencia"].ToString();
            txtConyuTiempo.Text = dtinfo.direccionconyu.Rows[rowNum]["Tiempo_Residencia"].ToString();
            cmbConyuTiempo.SelectedValue = dtinfo.direccionconyu.Rows[rowNum]["Tipo_Tiempo"].ToString();
        }
    }

    protected void Buttonvin_Click(object sender, EventArgs e)
    {
        r2d2 rd = new r2d2();
        List<string> L = rd.sith(txtVinCodigo.Text);
        txtVinCodigo.Text = L[0].ToString();
        DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_DATOS_TELEFONO_SOCIO(txtVinCodigo.Text, out sError);
        if (dt.Tables[0].Rows.Count > 0)
        {
            lblVinCedula.Text = dt.Tables[0].Rows[0]["mcli_numero_id"].ToString();
            lblVinNombres.Text = dt.Tables[0].Rows[0]["nombre_socio"].ToString();
            lblVinTelefono.Text = dt.Tables[0].Rows[0]["telefono"].ToString();
        }
    }
    protected void cmdAgregarVin_Click(object sender, EventArgs e)
    {
        dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
        dtinfo.vinculados.Rows.Add(txtVinCodigo.Text, lblVinCedula.Text, lblVinNombres.Text, cmbVinParentesco.SelectedValue.ToString(),
                                    cmbVinParentesco.Items[cmbVinParentesco.SelectedIndex].Text, lblVinTelefono.Text, txtVinObservacion.Text);
        ViewState["infosocio"] = dtinfo;
        txtVinCodigo.Text = "";
        lblVinCedula.Text = "";
        lblVinNombres.Text = "";
        cmbVinParentesco.SelectedIndex = 0;
        lblVinTelefono.Text = "";
        txtVinObservacion.Text = "";
        grdVinculados.DataSource = dtinfo.vinculados;
        grdVinculados.DataBind();
    }
    protected void grdVinculados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            dtinfo.vinculados.Rows.RemoveAt(rowNum);
            ViewState["infosocio"] = dtinfo;
            grdVinculados.DataSource = dtinfo.vinculados;
            grdVinculados.DataBind();
        }
    }

    protected void cmdGrabar_Click(object sender, EventArgs e)
    {
        string sPv_CodigoError, sMensajeError, sEtiqueta, sSecuencia;
        string fecha;

        string spverr;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            //licitud fondos
            //string sMensajesLicitud = "";
            //lblauxLicitud.Text = "";
            //DataSet dtLicitud = (new ClsLicitudFondos((objGeneral)Session["servidor"])).ListaLicitudPendientes(((objUsario)Session["usuarios"]).SCodigoEmp, txtCodigoSocio.Text, txtNumeroId.Text.Trim(), out sMensajesLicitud, out spverr, out sError);
            //if (sError.Length == 0)
            //{
            //    if (spverr.Length == 0)
            //    {
            //        lblauxLicitud.Text = sMensajesLicitud;
            //        if (lblauxLicitud.Text.Length > 0)
            //        {
            //            OKMessageBox1.ShowMessage("Error: No se puede Guardar " + lblauxLicitud.Text);
            //            return;
            //        }
            //    }
            //    else
            //    {
            //        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS", spverr, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            //        if (sMensajeErrorAUDI.Length == 0)
            //        {
            //            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS");
            //            return;
            //        }
            //        else
            //        {
            //            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
            //            return;
            //        }
            //    }
            //}
            //else
            //{
            //    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            //    if (sMensajeErrorAUDI.Length == 0)
            //    {
            //        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS");
            //        return;
            //    }
            //    else
            //    {
            //        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
            //        return;
            //    }
            //}
            //fin licitud
            lblModEmail.Text = "";
            lblModDireccion.Text = "";
            lblModTelefono.Text = "";

            //*****************VALIDA IDENTIFICACION
            if (txtTipoId.Text != "P")
            {
                if (txtTipoId.Text != "F")
                {
                    if (txtNumeroId.Text.Trim().Length <= 10)
                    {

                        try
                        {
                            bool b = (new clsComprobantes(objGen)).ValidaRUC_ID(txtNumeroId.Text, out spverr, out sError);

                            if (spverr.Trim().Length != 0)
                            {
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : VALIDA IDENTIFICACIÓN CEDULA", spverr, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : VALIDA IDENTIFICACIÓN CEDULA");
                                    return;
                                }
                                else
                                {
                                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                    return;
                                }
                            }

                            if (sError.Length != 0)
                            {
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA IDENTIFICACIÓN CEDULA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA IDENTIFICACIÓN CEDULA");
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
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALIDA IDENTIFICACIÓN CEDULA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALIDA IDENTIFICACIÓN CEDULA");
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
                        try
                        {
                            //VALIDA RUC
                            bool b = (new clsComprobantes(objGen)).ValidaRUC_ID(txtNumeroId.Text, out spverr, out sError);

                            if (spverr.Trim().Length != 0)
                            {
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : VALIDA IDENTIFICACIÓN RUC", spverr, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : VALIDA IDENTIFICACIÓN RUC");
                                    return;
                                }
                                else
                                {
                                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                    return;
                                }
                            }

                            if (sError.Length != 0)
                            {
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA IDENTIFICACIÓN RUC", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA IDENTIFICACIÓN RUC");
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


                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALIDA IDENTIFICACIÓN RUC", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALIDA IDENTIFICACIÓN RUC");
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
            }
            //*********************FIN VALIDA IDENTIFICACION

            if (txtFechaCauVin.Text.Length == 0)
            {

                fecha = System.DateTime.Now.ToString("dd/MM/yyyy");
            }
            else
            {
                fecha = Convert.ToDateTime(txtFechaCauVin.Text).ToString("dd/MM/yyyy");
            }

            DataSet dtA = new DataSet();
            try
            {
                DataTable dt = new DataTable("Informacion");
                dtA.Tables.Add(dt);

                dt = new DataTable("infofinancieraCredito");
                dt.Columns.Add("Pn_Monto_Endeudamiento");
                dt.Columns.Add("Pn_Cuota_Paga");
                dt.Columns.Add("Pv_CodActNegocio");
                dt.Columns.Add("Pv_Tamano_Negocio");
                dt.Columns.Add("Pn_Codigo_Tipo_Negocio");
                dt.Columns.Add("Pn_Ingresos_Ventas_Contado");
                dt.Columns.Add("Pn_Recuperacion_Ctas_Cobrar");
                dt.Columns.Add("Pn_Compras_Costos_ventas");
                dt.Columns.Add("Pn_Mano_Obra_directa");
                dt.Columns.Add("Pn_Gastos_Empresa");
                dt.Columns.Add("Pn_Deuda_Financiera_Negocio");
                dt.Columns.Add("Pv_Tipo_Nivel");
                DataTable dtp = (DataTable)ViewState["CurrentTable"];

                for (int i = 0; i < dtp.Rows.Count; i++)
                {
                    DataRow dw = dt.NewRow();
                    if (dtp.Rows.Count == 1 && dtp.Rows[i]["Actividad"].ToString().Length == 0)
                    {
                        dw["Pn_Monto_Endeudamiento"] = "0";
                        dw["Pn_Cuota_Paga"] = "0";
                    }
                    else
                    {
                        try
                        {
                            dw["Pn_Monto_Endeudamiento"] = Convert.ToDecimal(txtTotalEndeudamiento.Text).ToString();
                        }
                        catch
                        {
                            OKMessageBox1.ShowMessage("Ingrese El Valor del Endeudamiento total", "Informacion Socio");
                            return;
                        }
                        try
                        {
                            dw["Pn_Cuota_Paga"] = Convert.ToDecimal(txtCuotaMensual.Text).ToString();
                        }
                        catch
                        {
                            OKMessageBox1.ShowMessage("Ingrese El Valor de la Cuota Mensual", "Informacion Socio");
                            return;
                        }

                        try
                        {
                            decimal DIngreso = 0;
                            DIngreso = Convert.ToDecimal(txtIngresosNego.Text);
                        }
                        catch
                        {
                            OKMessageBox1.ShowMessage("Ingrese El Valor Ingresos del Socio en Montos Aproximados de endeudamiento ", "Informacion Socio");
                            return;
                        }

                    }

                    dw["Pv_CodActNegocio"] = ((DropDownList)grdNegocio.Rows[i].Cells[1].FindControl("cmbActividad")).Text;
                    dw["Pv_Tamano_Negocio"] = ((DropDownList)grdNegocio.Rows[i].Cells[2].FindControl("cmbTamano")).Text;
                    dw["Pn_Codigo_Tipo_Negocio"] = ((DropDownList)grdNegocio.Rows[i].Cells[3].FindControl("cmbTipo")).Text;
                    dw["Pn_Ingresos_Ventas_Contado"] = ((TextBox)grdNegocio.Rows[i].Cells[4].FindControl("txtVentas")).Text;
                    dw["Pn_Recuperacion_Ctas_Cobrar"] = ((TextBox)grdNegocio.Rows[i].Cells[5].FindControl("txtCtasxCobrar")).Text;
                    dw["Pn_Compras_Costos_ventas"] = ((TextBox)grdNegocio.Rows[i].Cells[6].FindControl("txtComprasCost")).Text;
                    dw["Pn_Mano_Obra_directa"] = ((TextBox)grdNegocio.Rows[i].Cells[7].FindControl("txtManoObraDirecta")).Text;
                    dw["Pn_Gastos_Empresa"] = ((TextBox)grdNegocio.Rows[i].Cells[8].FindControl("txtGastosEmpresa")).Text;
                    dw["Pn_Deuda_Financiera_Negocio"] = ((TextBox)grdNegocio.Rows[i].Cells[9].FindControl("txtDeudaEmpresa")).Text;
                    dw["Pv_Tipo_Nivel"] = ((DropDownList)grdNegocio.Rows[i].Cells[10].FindControl("cmbActividad1")).Text;

                    dt.Rows.Add(dw);
                }
                dtA.Tables.Add(dt);

                DataSet dtCtas = (DataSet)Session["dtCtasSocio"];

                dt = new DataTable("activosCredito");
                dt.Columns.Add("Pv_Cue_Codigo");
                dt.Columns.Add("Pv_Cue_Descripcion");
                dt.Columns.Add("Pn_Valor");
                dt.Columns.Add("Pv_Observacion");
                if (dtCtas != null)
                    if (dtCtas.Tables["dtActivosSocio"] != null)
                    {
                        for (int i = 0; i < dtCtas.Tables["dtActivosSocio"].Rows.Count; i++)
                        {
                            DataRow dw = dt.NewRow();
                            dw["Pv_Cue_Codigo"] = dtCtas.Tables["dtActivosSocio"].Rows[i]["codigo"].ToString();
                            dw["Pv_Cue_Descripcion"] = dtCtas.Tables["dtActivosSocio"].Rows[i]["descripcion"].ToString();
                            dw["Pn_Valor"] = dtCtas.Tables["dtActivosSocio"].Rows[i]["valor"].ToString();
                            dw["Pv_Observacion"] = dtCtas.Tables["dtActivosSocio"].Rows[i]["observacion"].ToString();
                            dt.Rows.Add(dw);
                        }
                    }
                dtA.Tables.Add(dt);

                dt = new DataTable("pasivosCredito");
                dt.Columns.Add("Pv_Cue_Codigo");
                dt.Columns.Add("Pv_Cue_Descripcion");
                dt.Columns.Add("Pn_Valor");
                dt.Columns.Add("Pv_Observacion");
                if (dtCtas != null)
                    if (dtCtas.Tables["dtPasivosSocio"] != null)
                    {
                        for (int i = 0; i < dtCtas.Tables["dtPasivosSocio"].Rows.Count; i++)
                        {
                            DataRow dw = dt.NewRow();
                            dw["Pv_Cue_Codigo"] = dtCtas.Tables["dtPasivosSocio"].Rows[i]["codigo"].ToString();
                            dw["Pv_Cue_Descripcion"] = dtCtas.Tables["dtPasivosSocio"].Rows[i]["descripcion"].ToString();
                            dw["Pn_Valor"] = dtCtas.Tables["dtPasivosSocio"].Rows[i]["valor"].ToString();
                            dw["Pv_Observacion"] = dtCtas.Tables["dtPasivosSocio"].Rows[i]["observacion"].ToString();
                            dt.Rows.Add(dw);
                        }
                    }
                dtA.Tables.Add(dt);

                dtCtas = (DataSet)Session["dtCtasEISocio"];

                dt = new DataTable("ingresosCredito");
                dt.Columns.Add("Pv_Cue_Codigo");
                dt.Columns.Add("Pv_Cue_Descripcion");
                dt.Columns.Add("Pn_Valor");
                dt.Columns.Add("Pv_Observacion");
                if (dtCtas != null)
                    if (dtCtas.Tables["dtIngresosSocio"] != null)
                    {
                        for (int i = 0; i < dtCtas.Tables["dtIngresosSocio"].Rows.Count; i++)
                        {
                            DataRow dw = dt.NewRow();
                            dw["Pv_Cue_Codigo"] = dtCtas.Tables["dtIngresosSocio"].Rows[i]["codigo"].ToString();
                            dw["Pv_Cue_Descripcion"] = dtCtas.Tables["dtIngresosSocio"].Rows[i]["descripcion"].ToString();
                            dw["Pn_Valor"] = dtCtas.Tables["dtIngresosSocio"].Rows[i]["valor"].ToString();
                            dw["Pv_Observacion"] = dtCtas.Tables["dtIngresosSocio"].Rows[i]["observacion"].ToString();
                            dt.Rows.Add(dw);
                        }
                    }
                dtA.Tables.Add(dt);

                dt = new DataTable("egresosCredito");
                dt.Columns.Add("Pv_Cue_Codigo");
                dt.Columns.Add("Pv_Cue_Descripcion");
                dt.Columns.Add("Pn_Valor");
                dt.Columns.Add("Pv_Observacion");
                if (dtCtas != null)
                    if (dtCtas.Tables["dtEgresosSocio"] != null)
                    {
                        for (int i = 0; i < dtCtas.Tables["dtEgresosSocio"].Rows.Count; i++)
                        {
                            DataRow dw = dt.NewRow();
                            dw["Pv_Cue_Codigo"] = dtCtas.Tables["dtEgresosSocio"].Rows[i]["codigo"].ToString();
                            dw["Pv_Cue_Descripcion"] = dtCtas.Tables["dtEgresosSocio"].Rows[i]["descripcion"].ToString();
                            dw["Pn_Valor"] = dtCtas.Tables["dtEgresosSocio"].Rows[i]["valor"].ToString();
                            dw["Pv_Observacion"] = dtCtas.Tables["dtEgresosSocio"].Rows[i]["observacion"].ToString();
                            dt.Rows.Add(dw);
                        }
                    }
                dtA.Tables.Add(dt);
            }
            catch (Exception error)
            {
                OKMessageBox1.ShowMessage(" " + error);
            }

            string sExpPoliticamente;

            if (ddlCuentasOtrInsFinan.SelectedValue == "99")
            {
                OKMessageBox1.ShowMessage("Verificar si el socio tiene cuentas en otras Instituciones Financieras...");
                return;
            }

            if (txtTipoPersona.Text == "1")
            {
                ddlFinaLucroJuri.SelectedValue = "N";

                if (cmdExpPolitica.SelectedValue.Equals("0"))
                {
                    sExpPoliticamente = "0";
                }
                else
                {
                    sExpPoliticamente = cmdExpPolitica.SelectedValue;
                }

                if (Convert.ToDateTime(lblFechaRegistroSocio.Text).ToString("dd/MM/yyyy") == System.DateTime.Now.ToString("dd/MM/yyyy"))
                {
                    if (ddlAutorizoTC.SelectedValue == "0")
                    {
                        OKMessageBox1.ShowMessage("Tiene que se seleccionar si autoriza la tarjeta de débito");
                        return;
                    }

                    if (ddlAutorizoTC.SelectedValue == "N")
                    {
                        if (txtMotivoTC.Text.Length < 5)
                        {
                            OKMessageBox1.ShowMessage("Por favor ingrese el motivo de la tarjeta de débito.");
                            return;
                        }
                    }
                }
            }
            else
            {
                if (cmdExpPoliticaJur.SelectedValue.Equals("0"))
                {
                    sExpPoliticamente = "0";
                }
                else
                {
                    sExpPoliticamente = cmdExpPoliticaJur.SelectedValue;
                }

                if (ddlFinaLucroJuri.SelectedValue == "99")
                {
                    OKMessageBox1.ShowMessage("Verificar si tiene Finalidad de Lucro...");
                    return;
                }
            }

            //******************FECHA DESVINCULACION*******************
            string sFechaDesPerNatu, sFechaDesPerJuri;
            //****PERSONA NATURAL
            if (dpFecDesvin.Text.Length == 0)
            {
                sFechaDesPerNatu = System.DateTime.Now.ToString("dd/MM/yyyy");
            }
            else
            {
                sFechaDesPerNatu = Convert.ToDateTime(dpFecDesvin.Text).ToString("dd/MM/yyyy");
            }

            //******PERSONA JURIDICA
            if (dpFechaDesvinPerJuri.Text.Length == 0)
            {
                sFechaDesPerJuri = System.DateTime.Now.ToString("dd/MM/yyyy");
            }
            else
            {
                sFechaDesPerJuri = Convert.ToDateTime(dpFechaDesvinPerJuri.Text).ToString("dd/MM/yyyy");
            }
            //************************************


            //*****VALIDA LOS CORREOS ELECTRONICOS DE LOS SOCIOS****

            //--SE COMENTAR POR QUE SE ESTA VALIDANDO EN LA BASE DE DATOS.
            /*
            if (txtTipoPersona.Text == "1")//--1 Persona Natural 2 Persona Juridica
            {
                string sValidaEmail = (new clsValidacion()).sValidaEmail(txtEmail.Text, out sMensajeError);
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError);
                    return;
                }
            }
            else
            {
                string sValidaEmail = (new clsValidacion()).sValidaEmail(txtRepreEmail.Text, out sMensajeError);
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError);
                    return;
                }
            }
            */

            try
            {
                if (Convert.ToDecimal(lblTipoEdad.Text) != 2)
                {
                    if (lblTotalIngresos.Text.Length != 0 && lblTotalGastos.Text.Length != 0)
                    {
                        if (Convert.ToDecimal(lblTotalIngresos.Text) <= 0 || Convert.ToDecimal(lblTotalGastos.Text) <= 0)
                        {
                            OKMessageBox1.ShowMessage("Los Ingreso y Los Gastos tienen que ser mayor a cero.");
                            return;
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Los Ingreso y Los Gastos tienen que ser mayor a cero.");
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                if (Convert.ToDecimal(txtTipoPersona.Text) == 2)
                {
                    if (lblTotalIngresos.Text.Length != 0 && lblTotalGastos.Text.Length != 0)
                    {
                        if (Convert.ToDecimal(lblTotalIngresos.Text) <= 0 || Convert.ToDecimal(lblTotalGastos.Text) <= 0)
                        {
                            OKMessageBox1.ShowMessage("Los Ingreso y Los Gastos tienen que ser mayor a cero.");
                            return;
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Los Ingreso y Los Gastos tienen que ser mayor a cero.");
                        return;
                    }
                }
            }

            try
            {
                dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];

                //dtInfoSocio dtinfoRep = (dtInfoSocio)ViewState["infosocio"];
                for (int i = 0; i < grdCelulares.Rows.Count; i++)
                {
                    if (dtinfo.celulares.Rows[i]["COMPANIA"].ToString().Trim() == ".")
                    {
                        OKMessageBox1.ShowMessage("No existe un operador de telefonia, favor actualizar");
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
            }
            if (ddlEtnia.SelectedValue == "0" && txtTipoPersona.Text == "1")
            {
                OKMessageBox1.ShowMessage("Debe seleccionar una etnia");
                return;
            }

            bool valMail = false;

            if (txtTipoPersona.Text == "1")
            {
                if (txtEmail.Text.Trim().Length == 0 && ddlCanal.SelectedValue == "E")
                {
                    OKMessageBox1.ShowMessage("Debe ingresar el correo electronico del socio..");
                    return;
                }
                else if (ddlCanal.SelectedValue == "E")
                {
                    valMail = validarEmail(txtEmail.Text.Trim());
                    if (!valMail)
                    {
                        OKMessageBox1.ShowMessage("Error en ingreso del correo electronico del socio..");
                        return;
                    }
                }
            }
            else if (txtTipoPersona.Text == "2") {
                if (txtRepreEmail.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Debe ingresar el correo electronico del representante..");
                    return;
                }
                else
                {
                    valMail = validarEmail(txtRepreEmail.Text.Trim());
                    if (!valMail)
                    {
                        OKMessageBox1.ShowMessage("Error en ingreso del correo electronico del representante..");
                        return;
                    }
                }
            }

            if ((new clsInformacion((objGeneral)Session["servidor"])).GrabarDatosSocios(txtCodigoSocio.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,
                            ddlEsCivilSocio.SelectedValue.ToString(), optSexo.SelectedValue.ToString(), ddlEtnia.SelectedValue, txtCodigoProfecion.Text, txtCodigoLugarNac.Text, txtFecha.Text,
                            txtCodigoInstrucion.Text, txtCargasFamiliares.Text, txtNucleoFamiliar.Text, txtObservacionProf.Text, chkApoderado.Checked ? "1" : "0", txtIdApoderado.Text, txtNomApoderado.Text,
                            txtTipoId.Text, txtNumeroId.Text, txtEmail.Text, txtNumDocServBasicos.Text, txtDescripcionSerBasicos.SelectedValue.ToString(), chkDiscapacidad.Checked ? "1" : "0", txtCodigoAsesor.Text,
                            txtSueldoFamiliar.Text, chkTieneBono.Checked ? "1" : "0", txtTipoPersona.Text, out sPv_CodigoError,
                            txtRepreApe1.Text, txtRepreNom1.Text, txtRepreApe2.Text, txtRepreNom2.Text, txtRepreEmail.Text, txtFechaConst.CalendarDateString,
                            optSexoConyuge.SelectedValue.ToString(), txtCodigoProfecionConyuge.Text, txtCodigoIndustriaConyuge.Text, txtCodigoNivelInstrucionConyuge.Text, txtCodigoLugarNaciConyu.Text,
                            txtFechaNacimientoConyu.Text, cmbTipoIDConyugue.SelectedValue.ToString(), txtNumeroIdConyuge.Text, txtNombresConyuge.Text, txtApellidosConyuge.Text,
                            txtIngresosConyuge.Text, txtLugarTrabajoConyuge.Text, txtCodigoSectorConyu.Text, txtCodigoSubSectorConyu.Text, ((objUsario)Session["usuarios"]).SCodigoUser,
                            (dtInfoSocio)ViewState["infosocio"], txtProRelaComer.Text, "", txtOriIngEcono.Text, txtCauVin.Text, fecha, chkTieSegu.Checked ? "S" : "N", txtCodTipRelaCoop.Text,

                            txtCodAsesorSJ.Text, txtSueldoProMenPJ.Text, txtCodOriIngreEcoPJ.Text, txtCodCausalVinPJ.Text, dtpFechaVinPJ.Text, dtA, sExpPoliticamente, txtCargoPolitico.Text,
                            txtVinculoPolitico.Text, txtNombPersonaPol.Text, txtVinculoPersona.Text, chkRelaExt.Checked ? "S" : "N", txtRecibire.Text, txtEnviare.Text, txtNombNego.Text, txtCargoNego.Text, txtFechaIng.Text, txtIngresosNego.Text, txtActNego.Text,
                            txtDirNego.Text, txtTelfNego.Text, sFechaDesPerNatu, sFechaDesPerJuri, ddlInsFinancieraPerJuri.SelectedValue, ddlGeneroRepres1.SelectedValue, ddlGeneroRepres2.SelectedValue,
                            txtTipoIDRep1.Text, txtTipoIDRepre2.Text, txtCedulaRepEmp1.Text, txtCedulaRepEmp2.Text, ddlCuentasOtrInsFinan.SelectedValue, ddlFinaLucroJuri.SelectedValue, ddlVulnerabilidad.SelectedValue,
                            txtObservacionEmail.Text, ddlAutorizoTC.SelectedValue, txtMotivoTC.Text, chkInterdicto.Checked ? "1" : "0", ddlCanal.SelectedValue, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, out sError))
            {
                if (sPv_CodigoError.Trim().Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: GUARDAR", sPv_CodigoError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: GUARDAR");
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
                    if (Convert.ToDateTime(lblFechaRegistroSocio.Text).ToString("dd/MM/yyyy") != System.DateTime.Now.ToString("dd/MM/yyyy"))
                    {
                        DataTable dtInfo = new DataTable("INFORMACION");

                        dtInfo.Columns.Add("pv_campo_modificado");
                        dtInfo.Columns.Add("pv_datos_campo_ant");

                        if (txtEmail.Text != lblAuxMail.Text)
                        {
                            lblModEmail.Text = "1";

                            btnImpPDFDatosModAutorizacion.Visible = true;

                            DataRow dw = dtInfo.NewRow();
                            dw["pv_campo_modificado"] = "EMAIL";
                            dw["pv_datos_campo_ant"] = lblAuxMail.Text;

                            dtInfo.Rows.Add(dw);
                        }



                        dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
                        if (dtinfo.celulares.Rows.Count == dtinfo.tempCelulares.Rows.Count)
                        {
                            for (int i = 0; i < dtinfo.celulares.Rows.Count; i++)
                            {
                                if (dtinfo.celulares.Rows[i]["NUMERO"].ToString().Trim() != dtinfo.tempCelulares.Rows[i]["NUMERO"].ToString().Trim())
                                {
                                    lblModTelefono.Text = "1";

                                    btnImpPDFDatosModAutorizacion.Visible = true;

                                    DataRow dw = dtInfo.NewRow();
                                    dw["pv_campo_modificado"] = "NUMERO_CELULAR";
                                    dw["pv_datos_campo_ant"] = dtinfo.celulares.Rows[i]["NUMERO"].ToString();

                                    dtInfo.Rows.Add(dw);
                                }
                            }
                        }
                        else
                        {
                            if (dtinfo.celulares.Rows.Count > dtinfo.tempCelulares.Rows.Count)
                            {
                                for (int i = 0; i < dtinfo.celulares.Rows.Count; i++)
                                {
                                    DataRow[] resulta = dtinfo.tempCelulares.Select("NUMERO='" + dtinfo.celulares.Rows[i]["NUMERO"].ToString() + "'");
                                    if (resulta.Length == 0)
                                    {
                                        lblModTelefono.Text = "1";

                                        btnImpPDFDatosModAutorizacion.Visible = true;

                                        DataRow dw = dtInfo.NewRow();
                                        dw["pv_campo_modificado"] = "NUMERO_CELULAR";
                                        dw["pv_datos_campo_ant"] = dtinfo.celulares.Rows[i]["NUMERO"].ToString();

                                        dtInfo.Rows.Add(dw);
                                    }
                                }
                            }
                            else
                            {
                                for (int i = 0; i < dtinfo.tempCelulares.Rows.Count; i++)
                                {
                                    DataRow[] resulta = dtinfo.celulares.Select("NUMERO='" + dtinfo.tempCelulares.Rows[i]["NUMERO"].ToString() + "'");
                                    if (resulta.Length == 0)
                                    {
                                        lblModTelefono.Text = "1";

                                        btnImpPDFDatosModAutorizacion.Visible = true;
                                        DataRow dw = dtInfo.NewRow();
                                        dw["pv_campo_modificado"] = "NUMERO_CELULAR";
                                        dw["pv_datos_campo_ant"] = dtinfo.tempCelulares.Rows[i]["NUMERO"].ToString();

                                        dtInfo.Rows.Add(dw);
                                    }
                                }
                            }
                        }

                        if (dtinfo.direccionsocio.Rows.Count == dtinfo.tempdireccionsocio.Rows.Count)
                        {
                            for (int i = 0; i < dtinfo.direccionsocio.Rows.Count; i++)
                            {
                                if (Convert.ToDateTime(dtinfo.direccionsocio.Rows[i]["fecha_ingreso"].ToString().Trim()).ToString("dd/MM/yyyy") != Convert.ToDateTime(dtinfo.tempdireccionsocio.Rows[i]["fecha_ingreso"].ToString().Trim()).ToString("dd/MM/yyyy") ||
                                    dtinfo.direccionsocio.Rows[i]["mcli_lugar_dir"].ToString().Trim() != dtinfo.tempdireccionsocio.Rows[i]["mcli_lugar_dir"].ToString().Trim() ||
                                    dtinfo.direccionsocio.Rows[i]["NOMBRE_LUGAR_DIR"].ToString().Trim() != dtinfo.tempdireccionsocio.Rows[i]["NOMBRE_LUGAR_DIR"].ToString().Trim() ||
                                    dtinfo.direccionsocio.Rows[i]["mcli_barrio"].ToString().Trim() != dtinfo.tempdireccionsocio.Rows[i]["mcli_barrio"].ToString().Trim() ||
                                    dtinfo.direccionsocio.Rows[i]["mcli_calle_prin"].ToString().Trim() != dtinfo.tempdireccionsocio.Rows[i]["mcli_calle_prin"].ToString().Trim() ||
                                    dtinfo.direccionsocio.Rows[i]["mcli_numerocasa"].ToString().Trim() != dtinfo.tempdireccionsocio.Rows[i]["mcli_numerocasa"].ToString().Trim() ||
                                    dtinfo.direccionsocio.Rows[i]["mcli_calle_secu"].ToString().Trim() != dtinfo.tempdireccionsocio.Rows[i]["mcli_calle_secu"].ToString().Trim() ||
                                    dtinfo.direccionsocio.Rows[i]["mcli_sector"].ToString().Trim() != dtinfo.tempdireccionsocio.Rows[i]["mcli_sector"].ToString().Trim() ||
                                    dtinfo.direccionsocio.Rows[i]["mcli_telefonos"].ToString().Trim() != dtinfo.tempdireccionsocio.Rows[i]["mcli_telefonos"].ToString().Trim() ||
                                    //dtinfo.direccionsocio.Rows[i]["codigo_residencia"].ToString().Trim() != dtinfo.tempdireccionsocio.Rows[i]["codigo_residencia"].ToString().Trim() ||
                                    //dtinfo.direccionsocio.Rows[i]["Nombre_residencia"].ToString().Trim() != dtinfo.tempdireccionsocio.Rows[i]["Nombre_residencia"].ToString().Trim() ||
                                    //dtinfo.direccionsocio.Rows[i]["tiempo_residencia"].ToString().Trim() != dtinfo.tempdireccionsocio.Rows[i]["tiempo_residencia"].ToString().Trim() ||
                                    //dtinfo.direccionsocio.Rows[i]["tipo_tiempo"].ToString().Trim() != dtinfo.tempdireccionsocio.Rows[i]["tipo_tiempo"].ToString().Trim() ||
                                    //dtinfo.direccionsocio.Rows[i]["nomtipo_tiempo"].ToString().Trim() != dtinfo.tempdireccionsocio.Rows[i]["nomtipo_tiempo"].ToString().Trim() ||
                                    //dtinfo.direccionsocio.Rows[i]["mcli_lat"].ToString().Trim() != dtinfo.tempdireccionsocio.Rows[i]["mcli_lat"].ToString().Trim() ||
                                    //dtinfo.direccionsocio.Rows[i]["mcli_long"].ToString().Trim() != dtinfo.tempdireccionsocio.Rows[i]["mcli_long"].ToString().Trim() ||
                                    dtinfo.direccionsocio.Rows[i]["tipo_sector"].ToString().Trim() != dtinfo.tempdireccionsocio.Rows[i]["tipo_sector"].ToString().Trim() ||
                                    dtinfo.direccionsocio.Rows[i]["marginal"].ToString().Trim() != dtinfo.tempdireccionsocio.Rows[i]["marginal"].ToString().Trim()
                                    //dtinfo.direccionsocio.Rows[i]["codigo_postal"].ToString().Trim() != dtinfo.tempdireccionsocio.Rows[i]["codigo_postal"].ToString().Trim()
                                    )
                                {
                                    lblModDireccion.Text = "1";
                                    btnImpPDFDatosModAutorizacion.Visible = true;

                                    DataRow dw = dtInfo.NewRow();
                                    dw["pv_campo_modificado"] = "DIRECCION";
                                    dw["pv_datos_campo_ant"] = dtinfo.direccionsocio.Rows[i]["mcli_calle_prin"].ToString() + " - " +
                                                               dtinfo.direccionsocio.Rows[i]["mcli_numerocasa"].ToString().Trim() + " - " +
                                                               dtinfo.direccionsocio.Rows[i]["mcli_calle_secu"].ToString().Trim();

                                    dtInfo.Rows.Add(dw);

                                    ActualizacionSociosDireccion(out sMensajeError, out sEtiqueta);
                                    if (sMensajeError.Length != 0)
                                    {
                                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                                        return;
                                    }
                                }
                            }


                        }
                        else
                        {
                            DataRow dw = dtInfo.NewRow();
                            dw["pv_campo_modificado"] = "DIRECCION";
                            dw["pv_datos_campo_ant"] = dtinfo.direccionsocio.Rows[dtinfo.direccionsocio.Rows.Count - 1]["mcli_calle_prin"].ToString() + " - " +
                                                       dtinfo.direccionsocio.Rows[dtinfo.direccionsocio.Rows.Count - 1]["mcli_numerocasa"].ToString().Trim() + " - " +
                                                       dtinfo.direccionsocio.Rows[dtinfo.direccionsocio.Rows.Count - 1]["mcli_calle_secu"].ToString().Trim();

                            dtInfo.Rows.Add(dw);
                            lblModDireccion.Text = "1";
                            btnImpPDFDatosModAutorizacion.Visible = true;
                        }

                        _genSecuencia(out sSecuencia, out sMensajeError, out sEtiqueta);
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
                        else
                            lblSecuencia.Text = sSecuencia;

                        _guardarActualizar("GRABAR", sSecuencia, "N", dtInfo, out sMensajeError, out sEtiqueta);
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

                    OKMessageBox1.ShowMessage("Se Grabo Exitosamente");
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR INFORMACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR INFORMACIÓN");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR INFORMACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR INFORMACIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private bool validarEmail(string email)
    {
        return email != null && Regex.IsMatch(email, "^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,4}$");
    }

    protected void ddlOriIngEco_TextChanged(object sender, EventArgs e)
    {
        txtOriIngEcono.Text = ddlOriIngEco.SelectedValue;

    }
    protected void ddlCauVin_TextChanged(object sender, EventArgs e)
    {
        txtCauVin.Text = ddlCauVin.SelectedValue;
    }
    protected void txtCodigoSocio_TextChanged(object sender, EventArgs e)
    {

        if (txtCodigoSocio.Text.Length != 0)
        {
            Session["dtCtasSocio"] = null;
            Session["dtCtasEISocio"] = null;
            Buttoni_Click(null, null);
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar el Codigo de Socio...", "ATENCIÓN");
            Panel1.Style.Add("display", "none");
            cmdGrabar.Enabled = false;
            btnDocumentos.Enabled = false;
            cmdGenerarCodigoWEB.Enabled = false;
            cmdAsignacionCuentas.Enabled = false;
            cmdFichaEmpleado.Enabled = false;
        }


    }
    protected void btnSoliCred_Click(object sender, EventArgs e)
    {
        if (lblCP.Text.Length != 0 && lblCU.Text.Length != 0)
        {
            Response.Redirect("~/Credito/SolicitudCredito.aspx?valor1=" + lblCU.Text + "&valor6=" + txtCodigoSocio.Text + "&valor7=" + lblCP.Text + "&valor8=" + lblNC.Text);
        }
        else
        {
            Response.Redirect("~/Credito/SolicitudCredito.aspx?valor1=" + lblCU.Text + "&valor6=" + txtCodigoSocio.Text);
        }
    }
    protected void cmdGenerarCodigoWEB_Click(object sender, EventArgs e)
    {
        lblCW.Text = "1";
        Response.Redirect("~/GenerarClaveWeb.aspx?valor1=" + lblCW.Text + "&valor2=" + txtCodigoSocio.Text);
    }
    protected void cmdAsignacionCuentas_Click(object sender, EventArgs e)
    {

        string sPVError = "", sValida, sMensajeValPremios, sMensajeError, sEtiqueta, sOUTLicitud, sMsgError;
        try
        {
            if (lblSingTipoEdadSocio.Text == "2")
            {
                OKMessageBox1.ShowMessage(txtApellidoPat.Text.ToUpper() + " " + txtApellidoMat.Text.ToUpper() + " " + txtNombres.Text.ToUpper() + " Es menor de Edad, la Asignación de Cuentas se la debe realizar manualmente, con Datos de su Representante Legal..");
                return;
            }
            else
            {

                #region Valida la informacion del Socio para continuar con el proceso
                //Se valida que el socio tenga registrado el número de celular, para notificaciones por MARI.
                DataSet dtInfoSocio = null;
                clsEjecutaProcedimientosMari ejecutaProcedimientosMari = new clsEjecutaProcedimientosMari();
                bool flagSendNotificacionMari = false;
                string codSocioMari = txtCodigoSocio.Text.ToString();
                string origen = "APERTURA DE CUENTAS";

                //Obtiene Datos del Socio
                dtInfoSocio = ejecutaProcedimientosMari.getDataSociosMari("CODIGO_SOCIO", codSocioMari, out sEtiqueta, out sMensajeError, (objGeneral)Session["servidor"]);

                if (sMensajeError.Length == 0)
                {
                    string msgValidacionCelular = "Para realizar la apertura de cuenta, necesita actualizar el número de celular del socio...";
                    if (dtInfoSocio.Tables[0].Rows.Count == 0)
                    {
                        if (ejecutaProcedimientosMari.InsertAuditMari("I", 4, int.Parse(codSocioMari), "", "", "", "", origen, "SD", out sEtiqueta, out sMensajeError, (objGeneral)Session["servidor"]))
                        {
                            log.Info("Auditoria Notificaciones MARI: " + sEtiqueta + " >>> " + sMensajeError);
                        }
                        else
                        {
                            log.Info("Auditoria Notificaciones MARI: " + sEtiqueta + " >>> " + sMensajeError);
                            OKMessageBox1.ShowMessage("Error al guardar los datos de la auditoria por notificaciones Mari", "Auditoria Mari");
                            return;
                        }
                        OKMessageBox1.ShowMessage(msgValidacionCelular, "Datos Socio");
                        return;
                    }
                    else
                    {
                        if (dtInfoSocio.Tables[0].Rows[0]["celular"].ToString().Length != 10)
                        {
                            if (ejecutaProcedimientosMari.InsertAuditMari("I", 4, int.Parse(codSocioMari), dtInfoSocio.Tables[0].Rows[0]["celular"].ToString(), "", "", "", origen, "DE", out sEtiqueta, out sMensajeError, (objGeneral)Session["servidor"]))
                            {
                                log.Info("Auditoria Notificaciones MARI: " + sEtiqueta + " >>> " + sMensajeError);
                            }
                            else
                            {
                                log.Info("Auditoria Notificaciones MARI: " + sEtiqueta + " >>> " + sMensajeError);
                                OKMessageBox1.ShowMessage("Error al guardar los datos de la auditoria por notificaciones Mari", "Auditoria Mari");
                                return;
                            }
                            OKMessageBox1.ShowMessage(msgValidacionCelular, "Datos Socio");
                            return;
                        }
                    }
                    flagSendNotificacionMari = true;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
                #endregion

                if ((new clsInformacion((objGeneral)Session["servidor"])).Asignacion_Cuentas(txtCodigoSocio.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                            ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                            ((objUsario)Session["usuarios"]).SNombreMaquina, out sError))
                {
                    if (sError.Length == 0)
                    {
                        #region Envio mensaje a Whatsapp con MARI una vez se guarda el certificado a largo plazo.
                        if (flagSendNotificacionMari == true)
                        {
                            /// Variables para el proveedor
                            List<clsVariablesWh> sVariablesProvee = new List<clsVariablesWh>();

                            //Preparo las variables (campos dinamicos) que requiere la plantilla para el envio del mensaje
                            sVariablesProvee.Add(new clsVariablesWh()
                            {
                                text = dtInfoSocio.Tables[0].Rows[0]["nombre_socio"].ToString(), //Nombre del Socio,
                            });

                            //Envio el mensaje WhatsApp
                            string template = "cuenta_vista_menu";
                            string numCelular = dtInfoSocio.Tables[0].Rows[0]["celular"].ToString();
                            string sRequest = "";
                            string sResponse = "";
                            clsRespuestaAPI respApi = new clsRespuestaAPI();
                            (new clsEnviaMensajeWhatsApp()).enviaMensaje(template, numCelular, sVariablesProvee, out sMsgError, out sRequest, out sResponse, out respApi);
                            if (sMsgError.Length != 0)
                            {
                                log.Info("Error al enviar el mensaje WhatsApp >>> " + sMsgError);
                            }

                            if (respApi.contacts == null)
                            {
                                if (ejecutaProcedimientosMari.InsertAuditMari("I", 4, int.Parse(codSocioMari), numCelular, sRequest, sResponse, template, origen, "NE", out sEtiqueta, out sMensajeError, (objGeneral)Session["servidor"]))
                                {
                                    log.Info("Auditoria Notificaciones MARI: " + sEtiqueta + " >>> " + sMensajeError);
                                }
                                else
                                {
                                    log.Info("Auditoria Notificaciones MARI: " + sEtiqueta + " >>> " + sMensajeError);
                                    OKMessageBox1.ShowMessage("Error al guardar los datos de la auditoria por notificaciones Mari", "Auditoria Mari");

                                }
                            }
                            else
                            {
                                if (ejecutaProcedimientosMari.InsertAuditMari("I", 4, int.Parse(codSocioMari), numCelular, sRequest, sResponse, template, origen, "EN", out sEtiqueta, out sMensajeError, (objGeneral)Session["servidor"]))
                                {
                                    log.Info("Auditoria Notificaciones MARI: " + sEtiqueta + " >>> " + sMensajeError);
                                }
                                else
                                {
                                    log.Info("Auditoria Notificaciones MARI: " + sEtiqueta + " >>> " + sMensajeError);
                                    OKMessageBox1.ShowMessage("Error al guardar los datos de la auditoria por notificaciones Mari", "Auditoria Mari");

                                }
                            }

                            flagSendNotificacionMari = false;
                        }
                        #endregion

                        OKMessageBox1.ShowMessage("Se Grabo Correctamente...");
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ASIGNACION CUENTAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ASIGNACION CUENTAS");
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
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ASIGNACION CUENTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ASIGNACION CUENTAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void ddlTipRelaCoop_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodTipRelaCoop.Text = ddlTipRelaCoop.SelectedValue;

        if (txtCodTipRelaCoop.Text != "0")
        {
            cmdFichaEmpleado.Enabled = true;
        }
        else
        {
            cmdFichaEmpleado.Enabled = false;
        }

    }
    protected void ddlAsesorSocioJuri_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodAsesorSJ.Text = ddlAsesorSocioJuri.SelectedValue;
    }
    protected void ddlOriIngreEcoPJ_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodOriIngreEcoPJ.Text = ddlOriIngreEcoPJ.SelectedValue;
    }
    protected void ddlCausalVinPJ_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodCausalVinPJ.Text = ddlCausalVinPJ.SelectedValue;
    }


    //***********************************FLUJO DE CAJA*******************************
    void calcularSumasFlujoCajaNegocio()
    {
        decimal dSumaV = 0, dSumaCtas = 0, dSumaComp = 0, dSumaMano = 0, dSumaGastos = 0, dSumaDeuda = 0, dUtilidad = 0;
        for (int i = 0; i < grdNegocio.Rows.Count; i++)
        {
            try
            {
                dSumaV += Convert.ToDecimal(((TextBox)grdNegocio.Rows[i].Cells[4].FindControl("txtVentas")).Text);
                dSumaCtas += Convert.ToDecimal(((TextBox)grdNegocio.Rows[i].Cells[5].FindControl("txtCtasxCobrar")).Text);
                dSumaComp += Convert.ToDecimal(((TextBox)grdNegocio.Rows[i].Cells[6].FindControl("txtComprasCost")).Text);
                dSumaMano += Convert.ToDecimal(((TextBox)grdNegocio.Rows[i].Cells[7].FindControl("txtManoObraDirecta")).Text);
                dSumaGastos += Convert.ToDecimal(((TextBox)grdNegocio.Rows[i].Cells[8].FindControl("txtGastosEmpresa")).Text);
                dSumaDeuda += Convert.ToDecimal(((TextBox)grdNegocio.Rows[i].Cells[9].FindControl("txtDeudaEmpresa")).Text);
            }
            catch { }
        }
        lblTotalVentas.Text = dSumaV.ToString();
        lblTotalCtasCobrar.Text = dSumaCtas.ToString();
        lblTotalComprarCosto.Text = dSumaComp.ToString();
        lblTotalManoDirecto.Text = dSumaMano.ToString();
        lblTotalGastoEmpresa.Text = dSumaGastos.ToString();
        lblTotalDeudaEmpresa.Text = dSumaDeuda.ToString();


        dUtilidad = (dSumaV + dSumaCtas) - (dSumaComp + dSumaMano + dSumaGastos + dSumaDeuda);
        lblUtilidadNeta.Text = dUtilidad.ToString();

        try
        {
            lblTotalIngresosGeneral.Text = (Convert.ToDecimal(lblUtilidadNeta.Text) + Convert.ToDecimal(lblTotalIngresos.Text)).ToString();
        }
        catch
        {
            lblTotalIngresosGeneral.Text = "0";
        }

    }

    protected void cmdNewNegociacion_Click(object sender, EventArgs e)
    {
        AddNewRowToGrid("NEW");
        calcularSumasFlujoCajaNegocio();
    }

    private void SetInitialRow()
    {
        DataTable dt = new DataTable();
        DataRow dr = null;

        //Define the Columns
        dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
        dt.Columns.Add(new DataColumn("Actividad", typeof(string)));
        dt.Columns.Add(new DataColumn("Tamano", typeof(string)));
        dt.Columns.Add(new DataColumn("Tipo", typeof(string)));
        dt.Columns.Add(new DataColumn("Ventas", typeof(string)));
        dt.Columns.Add(new DataColumn("CtasXCobrar", typeof(string)));
        dt.Columns.Add(new DataColumn("CompraCost", typeof(string)));
        dt.Columns.Add(new DataColumn("ManoObra", typeof(string)));
        dt.Columns.Add(new DataColumn("GastosEmpresa", typeof(string)));
        dt.Columns.Add(new DataColumn("DeudaEmpresa", typeof(string)));
        dt.Columns.Add(new DataColumn("Actividad1", typeof(string)));

        //Add a Dummy Data on Initial Load
        dr = dt.NewRow();
        dr["RowNumber"] = 1;
        dt.Rows.Add(dr);

        //Store the DataTable in ViewState
        ViewState["CurrentTable"] = dt;
        //Bind the DataTable to the Grid
        grdNegocio.DataSource = dt;
        grdNegocio.DataBind();

        ////Extract and Fill the DropDownList with Data
        DropDownList ddl1 = (DropDownList)grdNegocio.Rows[0].Cells[0].FindControl("cmbActividad");
        DropDownList ddl3 = (DropDownList)grdNegocio.Rows[0].Cells[0].FindControl("cmbTipo");
        FillDropDownListFC(ddl1, "A");
        FillDropDownListFC(ddl3, "T");

    }


    private void AddNewRowToGrid(string sTipo)
    {

        if (ViewState["CurrentTable"] != null)
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
            DataRow drCurrentRow = null;

            if (dtCurrentTable.Rows.Count > 0)
            {
                if (sTipo.Equals("NEW"))
                {
                    drCurrentRow = dtCurrentTable.NewRow();
                    drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                    //add new row to DataTable
                    dtCurrentTable.Rows.Add(drCurrentRow);
                    //Store the current data to ViewState
                    ViewState["CurrentTable"] = dtCurrentTable;
                }
                int ii = 0;
                for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                {
                    //extract the DropDownList Selected Items
                    DropDownList ddl1 = (DropDownList)grdNegocio.Rows[i].Cells[1].FindControl("cmbActividad");
                    DropDownList ddl2 = (DropDownList)grdNegocio.Rows[i].Cells[2].FindControl("cmbTamano");
                    DropDownList ddl3 = (DropDownList)grdNegocio.Rows[i].Cells[3].FindControl("cmbTipo");
                    DropDownList ddl4 = (DropDownList)grdNegocio.Rows[i].Cells[10].FindControl("cmbActividad1");
                    TextBox box1 = (TextBox)grdNegocio.Rows[i].Cells[4].FindControl("txtVentas");
                    TextBox box2 = (TextBox)grdNegocio.Rows[i].Cells[5].FindControl("txtCtasxCobrar");
                    TextBox box3 = (TextBox)grdNegocio.Rows[i].Cells[6].FindControl("txtComprasCost");
                    TextBox box4 = (TextBox)grdNegocio.Rows[i].Cells[7].FindControl("txtManoObraDirecta");
                    TextBox box5 = (TextBox)grdNegocio.Rows[i].Cells[8].FindControl("txtGastosEmpresa");
                    TextBox box6 = (TextBox)grdNegocio.Rows[i].Cells[9].FindControl("txtDeudaEmpresa");

                    if (box1.Text.Trim().Length == 0 || box2.Text.Trim().Length == 0 || box3.Text.Trim().Length == 0 ||
                            box4.Text.Trim().Length == 0 || box5.Text.Trim().Length == 0 || box6.Text.Trim().Length == 0)
                        dtCurrentTable.Rows.RemoveAt(i);
                    else
                        if (!sTipo.Equals("NEW") && sTipo.Equals(i.ToString()))
                        dtCurrentTable.Rows.RemoveAt(i);
                    else
                    {
                        // Update the DataRow with the DDL Selected Items
                        dtCurrentTable.Rows[ii]["RowNumber"] = ii + 1;
                        dtCurrentTable.Rows[ii]["Actividad"] = ddl1.SelectedValue.ToString();
                        dtCurrentTable.Rows[ii]["Tamano"] = ddl2.SelectedValue.ToString();
                        dtCurrentTable.Rows[ii]["Tipo"] = ddl3.SelectedValue.ToString();
                        dtCurrentTable.Rows[ii]["Ventas"] = box1.Text;
                        dtCurrentTable.Rows[ii]["CtasXCobrar"] = box2.Text;
                        dtCurrentTable.Rows[ii]["CompraCost"] = box3.Text;
                        dtCurrentTable.Rows[ii]["ManoObra"] = box4.Text;
                        dtCurrentTable.Rows[ii]["GastosEmpresa"] = box5.Text;
                        dtCurrentTable.Rows[ii]["DeudaEmpresa"] = box6.Text;
                        dtCurrentTable.Rows[ii]["Actividad1"] = ddl4.SelectedValue.ToString();
                        ii++;
                    }
                }

                //Rebind the Grid with the current data
                grdNegocio.DataSource = dtCurrentTable;
                grdNegocio.DataBind();
            }
        }
        else
        {
            Response.Write("ViewState is null");
        }

        //Set Previous Data on Postbacks
        SetPreviousData();
        //ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:NewFila();</script>", false);
    }

    private ArrayList GetDummyDataFC(string sTipo)
    {
        ArrayList arr = new ArrayList();
        DataTable dt = null;
        if (sTipo.Equals("A"))
            dt = ((DataSet)ViewState["P_NEGOCIO"]).Tables[0];
        else if (sTipo.Equals("T"))
            dt = ((DataSet)ViewState["P_NEGOCIO"]).Tables[1];
        for (int i = 0; i < dt.Rows.Count; i++)
            arr.Add(new System.Web.UI.WebControls.ListItem(dt.Rows[i]["descripcion"].ToString(), dt.Rows[i]["codigo"].ToString()));
        return arr;
    }

    private void FillDropDownListFC(DropDownList ddl, string sTipo)
    {
        ArrayList arr = GetDummyDataFC(sTipo);
        foreach (System.Web.UI.WebControls.ListItem item in arr)
        {
            ddl.Items.Add(item);
        }
    }

    private void SetPreviousData()
    {
        int rowIndex = 0;
        if (ViewState["CurrentTable"] != null)
        {
            DataTable dt = (DataTable)ViewState["CurrentTable"];
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    //Set the Previous Selected Items on Each DropDownList on Postbacks
                    DropDownList ddl1 = (DropDownList)grdNegocio.Rows[rowIndex].Cells[1].FindControl("cmbActividad");
                    DropDownList ddl2 = (DropDownList)grdNegocio.Rows[rowIndex].Cells[2].FindControl("cmbTamano");
                    DropDownList ddl3 = (DropDownList)grdNegocio.Rows[rowIndex].Cells[3].FindControl("cmbTipo");
                    DropDownList ddl4 = (DropDownList)grdNegocio.Rows[rowIndex].Cells[10].FindControl("cmbActividad1");
                    TextBox box1 = (TextBox)grdNegocio.Rows[rowIndex].Cells[4].FindControl("txtVentas");
                    TextBox box2 = (TextBox)grdNegocio.Rows[rowIndex].Cells[5].FindControl("txtCtasxCobrar");
                    TextBox box3 = (TextBox)grdNegocio.Rows[rowIndex].Cells[6].FindControl("txtComprasCost");
                    TextBox box4 = (TextBox)grdNegocio.Rows[rowIndex].Cells[7].FindControl("txtManoObraDirecta");
                    TextBox box5 = (TextBox)grdNegocio.Rows[rowIndex].Cells[8].FindControl("txtGastosEmpresa");
                    TextBox box6 = (TextBox)grdNegocio.Rows[rowIndex].Cells[9].FindControl("txtDeudaEmpresa");

                    ////Fill the DropDownList with Data
                    FillDropDownListFC(ddl1, "A");
                    FillDropDownListFC(ddl3, "T");

                    if (i < dt.Rows.Count - 1)
                    {
                        box1.Text = dt.Rows[i]["Ventas"].ToString();
                        box2.Text = dt.Rows[i]["CtasXCobrar"].ToString();
                        box3.Text = dt.Rows[i]["CompraCost"].ToString();
                        box4.Text = dt.Rows[i]["ManoObra"].ToString();
                        box5.Text = dt.Rows[i]["GastosEmpresa"].ToString();
                        box6.Text = dt.Rows[i]["DeudaEmpresa"].ToString();

                        ddl1.ClearSelection();
                        //ddl1.Items.FindByText(dt.Rows[i]["PE"].ToString()).Selected = true;
                        ddl1.SelectedValue = dt.Rows[i]["Actividad"].ToString();
                        ddl2.ClearSelection();
                        //ddl2.Items.FindByText(dt.Rows[i]["Bancos"].ToString()).Selected = true;
                        ddl2.SelectedValue = dt.Rows[i]["Tamano"].ToString();
                        ddl3.ClearSelection();
                        //ddl3.Items.FindByText(dt.Rows[i]["PE"].ToString()).Selected = true;
                        ddl3.SelectedValue = dt.Rows[i]["Tipo"].ToString();
                        ddl4.ClearSelection();
                        //ddl4.Items.FindByText(dt.Rows[i]["Bancos"].ToString()).Selected = true;
                        ddl4.SelectedValue = dt.Rows[i]["Actividad1"].ToString();
                    }

                    rowIndex++;
                }
            }
        }
    }

    DataTable CrearTablaTemporalIngresosEgresos()
    {
        DataTable dt = new DataTable();
        //Define the Columns
        dt.Columns.Add(new DataColumn("codigo", typeof(string)));
        dt.Columns.Add(new DataColumn("descripcion", typeof(string)));
        dt.Columns.Add(new DataColumn("valor", typeof(string)));
        dt.Columns.Add(new DataColumn("observacion", typeof(string)));
        return dt;
    }

    protected void cmdRefrescar_Click(object sender, EventArgs e)
    {
        DataSet dtCtas = (DataSet)Session["dtCtasEISocio"];
        grdIngresos.DataSource = dtCtas.Tables["dtIngresosSocio"];
        grdIngresos.DataBind();
        grdEgresos.DataSource = dtCtas.Tables["dtEgresosSocio"];
        grdEgresos.DataBind();
        decimal dSuma = 0;
        for (int i = 0; i < dtCtas.Tables["dtIngresosSocio"].Rows.Count; i++)
            dSuma += Convert.ToDecimal(dtCtas.Tables["dtIngresosSocio"].Rows[i]["valor"].ToString());
        lblTotalIngresos.Text = dSuma.ToString();
        dSuma = 0;
        for (int i = 0; i < dtCtas.Tables["dtEgresosSocio"].Rows.Count; i++)
            dSuma += Convert.ToDecimal(dtCtas.Tables["dtEgresosSocio"].Rows[i]["valor"].ToString());
        lblTotalGastos.Text = dSuma.ToString();

        lblSaldoNeto.Text = (Convert.ToDecimal(lblTotalIngresos.Text) - Convert.ToDecimal(lblTotalGastos.Text)).ToString();

        try
        {
            lblTotalIngresosGeneral.Text = (Convert.ToDecimal(lblUtilidadNeta.Text) + Convert.ToDecimal(lblTotalIngresos.Text)).ToString();
        }
        catch
        {
            lblTotalIngresosGeneral.Text = "0";
        }
    }

    protected void chkTieneNegocio_CheckedChanged(object sender, EventArgs e)
    {
        if (chkTieneNegocio.Checked)
        {
            Panel5.Style.Add("display", "");
            Panel6.Style.Add("display", "");
        }
        else
        {
            Panel5.Style.Add("display", "none");
            Panel6.Style.Add("display", "none");
        }
    }
    protected void grdNegocio_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            AddNewRowToGrid(rowNum.ToString());
        }
    }
    protected void grdIngresos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            DataSet dtCtas = (DataSet)Session["dtCtasEISocio"];
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtCtas.Tables["dtIngresosSocio"].Rows.RemoveAt(rowNum);
            Session["dtCtasEISocio"] = dtCtas;
            grdIngresos.DataSource = dtCtas.Tables["dtIngresosSocio"];
            grdIngresos.DataBind();
            decimal dSuma = 0;
            for (int i = 0; i < dtCtas.Tables["dtIngresosSocio"].Rows.Count; i++)
                dSuma += Convert.ToDecimal(dtCtas.Tables["dtIngresosSocio"].Rows[i]["valor"].ToString());
            lblTotalIngresos.Text = dSuma.ToString();

            lblSaldoNeto.Text = (Convert.ToDecimal(lblTotalIngresos.Text) - Convert.ToDecimal(lblTotalGastos.Text)).ToString();

            try
            {
                lblTotalIngresosGeneral.Text = (Convert.ToDecimal(lblUtilidadNeta.Text) + Convert.ToDecimal(lblTotalIngresos.Text)).ToString();
            }
            catch
            {
                lblTotalIngresosGeneral.Text = "0";
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELMINAR INGRESOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELMINAR INGRESOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void grdEgresos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            DataSet dtCtas = (DataSet)Session["dtCtasEISocio"];
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtCtas.Tables["dtEgresosSocio"].Rows.RemoveAt(rowNum);
            Session["dtCtasEISocio"] = dtCtas;
            grdEgresos.DataSource = dtCtas.Tables["dtEgresosSocio"];
            grdEgresos.DataBind();
            decimal dSuma = 0;
            for (int i = 0; i < dtCtas.Tables["dtEgresosSocio"].Rows.Count; i++)
                dSuma += Convert.ToDecimal(dtCtas.Tables["dtEgresosSocio"].Rows[i]["valor"].ToString());
            lblTotalGastos.Text = dSuma.ToString();

            lblSaldoNeto.Text = (Convert.ToDecimal(lblTotalIngresos.Text) - Convert.ToDecimal(lblTotalGastos.Text)).ToString();

            try
            {
                lblTotalIngresosGeneral.Text = (Convert.ToDecimal(lblUtilidadNeta.Text) + Convert.ToDecimal(lblTotalIngresos.Text)).ToString();
            }
            catch
            {
                lblTotalIngresosGeneral.Text = "0";
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELMINAR EGRESOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELMINAR EGRESOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void cmdIngresosEgresos_Click(object sender, EventArgs e)
    {
        DataTable dtIngresos = null, dtEgresos = null;
        DataSet dtCtas = (DataSet)Session["dtCtasEISocio"];
        if (dtCtas == null || dtCtas.Tables["dtIngresosSocio"] == null)
            dtIngresos = CrearTablaTemporalIngresosEgresos();
        else
            dtIngresos = dtCtas.Tables["dtIngresosSocio"].Copy();
        if (dtCtas == null || dtCtas.Tables["dtEgresosSocio"] == null)
            dtEgresos = CrearTablaTemporalIngresosEgresos();
        else
            dtEgresos = dtCtas.Tables["dtEgresosSocio"].Copy();

        dtCtas = new DataSet();
        dtCtas.Tables.Add(dtIngresos);
        dtCtas.Tables[0].TableName = "dtIngresosSocio";
        dtCtas.Tables.Add(dtEgresos);
        dtCtas.Tables[1].TableName = "dtEgresosSocio";
        Session["dtCtasEISocio"] = dtCtas;
        ModalPopupExtender2.Show();
    }

    //************************************INF. FINANCIERA******************************
    protected void cmdRefrescarInfFinanciera_Click(object sender, EventArgs e)
    {
        DataSet dtCtas = (DataSet)Session["dtCtasSocio"];
        grdActivos.DataSource = dtCtas.Tables["dtActivosSocio"];
        grdActivos.DataBind();
        grdPasivos.DataSource = dtCtas.Tables["dtPasivosSocio"];
        grdPasivos.DataBind();
        decimal dSuma = 0;

        for (int i = 0; i < dtCtas.Tables["dtActivosSocio"].Rows.Count; i++)
            if (dtCtas.Tables["dtActivosSocio"].Rows[i]["valor"].ToString().Length != 0)
                dSuma += Convert.ToDecimal(dtCtas.Tables["dtActivosSocio"].Rows[i]["valor"].ToString());

        //dSuma += Convert.ToDecimal(dtCtas.Tables["dtActivosSocio"].Rows[i]["valor"].ToString());

        lblTotalActivos.Text = dSuma.ToString();
        dSuma = 0;
        for (int i = 0; i < dtCtas.Tables["dtPasivosSocio"].Rows.Count; i++)
            if (dtCtas.Tables["dtPasivosSocio"].Rows[i]["valor"].ToString().Length != 0)
                dSuma += Convert.ToDecimal(dtCtas.Tables["dtPasivosSocio"].Rows[i]["valor"].ToString());

        lblTotalPasivos.Text = dSuma.ToString();

        lblTotalPatrimonio.Text = (Convert.ToDecimal(lblTotalActivos.Text) - Convert.ToDecimal(lblTotalPasivos.Text)).ToString();

    }

    protected void grdActivos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            try
            {
                DataSet dtCtas = (DataSet)Session["dtCtasSocio"];
                int rowNum = int.Parse(e.CommandArgument.ToString());
                dtCtas.Tables["dtActivosSocio"].Rows.RemoveAt(rowNum);
                Session["dtCtasSocio"] = dtCtas;
                dtCtas = (DataSet)Session["dtCtasSocio"];
                grdActivos.DataSource = dtCtas.Tables["dtActivosSocio"];
                grdActivos.DataBind();

                decimal dSuma = 0;
                for (int i = 0; i < dtCtas.Tables["dtActivosSocio"].Rows.Count; i++)
                    dSuma += Convert.ToDecimal(dtCtas.Tables["dtActivosSocio"].Rows[i]["valor"].ToString());
                lblTotalActivos.Text = dSuma.ToString();

                lblTotalPatrimonio.Text = (Convert.ToDecimal(lblTotalActivos.Text) - Convert.ToDecimal(lblTotalPasivos.Text)).ToString();
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR ACTIVOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR ACTIVOS");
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

    protected void grdPasivos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            try
            {
                DataSet dtCtas = (DataSet)Session["dtCtasSocio"];
                int rowNum = int.Parse(e.CommandArgument.ToString());
                dtCtas.Tables["dtPasivosSocio"].Rows.RemoveAt(rowNum);
                Session["dtCtasSocio"] = dtCtas;
                dtCtas = (DataSet)Session["dtCtasSocio"];
                grdPasivos.DataSource = dtCtas.Tables["dtPasivosSocio"];
                grdPasivos.DataBind();
                decimal dSuma = 0;
                for (int i = 0; i < dtCtas.Tables["dtPasivosSocio"].Rows.Count; i++)
                    dSuma += Convert.ToDecimal(dtCtas.Tables["dtPasivosSocio"].Rows[i]["valor"].ToString());
                lblTotalPasivos.Text = dSuma.ToString();

                lblTotalPatrimonio.Text = (Convert.ToDecimal(lblTotalActivos.Text) - Convert.ToDecimal(lblTotalPasivos.Text)).ToString();
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR PASIVOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR PASIVOS");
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
    protected void cmdGenerarInformacion_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtActivosSocio = null, dtPasivosSocio = null;
            DataSet dtCtas = (DataSet)Session["dtCtasSocio"];
            if (dtCtas == null || dtCtas.Tables["dtActivosSocio"] == null)
                dtActivosSocio = CrearTablaTemporalIngresosEgresos();
            else
                dtActivosSocio = dtCtas.Tables["dtActivosSocio"].Copy();
            if (dtCtas == null || dtCtas.Tables["dtPasivosSocio"] == null)
                dtPasivosSocio = CrearTablaTemporalIngresosEgresos();
            else
                dtPasivosSocio = dtCtas.Tables["dtPasivosSocio"].Copy();

            dtCtas = new DataSet();
            dtCtas.Tables.Add(dtActivosSocio);
            dtCtas.Tables[0].TableName = "dtActivosSocio";
            dtCtas.Tables.Add(dtPasivosSocio);
            dtCtas.Tables[1].TableName = "dtPasivosSocio";
            Session["dtCtasSocio"] = dtCtas;
            ModalPopupExtender3.Show();
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR INFORMACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR INFORMACION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void cmdExpPolitica_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cmdExpPolitica.SelectedValue.Equals("0"))
        {
            txtCargoPolitico.Visible = false;
            txtVinculoPolitico.Visible = false;
            txtNombPersonaPol.Visible = false;
            txtVinculoPersona.Visible = false;
        }
        else
        {
            if (cmdExpPolitica.SelectedValue.Equals("S"))
            {
                txtCargoPolitico.Visible = true;
                txtVinculoPolitico.Visible = true;
                txtNombPersonaPol.Visible = true;
                txtVinculoPersona.Visible = true;
            }
            else
            {
                txtCargoPolitico.Visible = false;
                txtVinculoPolitico.Visible = false;
                txtNombPersonaPol.Visible = false;
                txtVinculoPersona.Visible = false;
            }
        }
    }
    protected void cmdBenef_Click(object sender, EventArgs e)
    {
        if (txtNombresBenef.Text.Length != 0)
        {
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            if (lblNuevoCert.Text.Equals("NEW"))
                dtinfo.beneficiarios.Rows.Add(txtNombresBenef.Text, txtParentescoBenef.Text, txtPorcenBenef.Text);
            else
            {
                int rowNum = Convert.ToInt32(lblNuevoCert.Text);
                dtinfo.beneficiarios.Rows[rowNum]["nombres_apellidos"] = txtNombresBenef.Text;
                dtinfo.beneficiarios.Rows[rowNum]["parentesco"] = txtParentescoBenef.Text;
                dtinfo.beneficiarios.Rows[rowNum]["porcentaje"] = txtPorcenBenef.Text;
            }
            ViewState["infosocio"] = dtinfo;
            txtNombresBenef.Text = "";
            txtParentescoBenef.Text = "";
            txtPorcenBenef.Text = "";
            lblNuevoCert.Text = "NEW";
            grdBeneficiarios.DataSource = dtinfo.beneficiarios;
            grdBeneficiarios.DataBind();
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar el Beneficiario.", "ATENCIÓN");
        }

    }
    protected void cmdNuevoBenef_Click(object sender, EventArgs e)
    {
        txtNombresBenef.Text = "";
        txtParentescoBenef.Text = "";
        txtPorcenBenef.Text = "";
        lblNuevoCert.Text = "NEW";
    }
    protected void grdBeneficiarios_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            dtinfo.beneficiarios.Rows.RemoveAt(rowNum);
            ViewState["infosocio"] = dtinfo;
            grdBeneficiarios.DataSource = dtinfo.beneficiarios;
            grdBeneficiarios.DataBind();


        }
        if (e.CommandName == "seleccionar")
        {
            for (int i = 0; i < grdBeneficiarios.Rows.Count; i++)
                grdBeneficiarios.Rows[i].BackColor = System.Drawing.Color.White;


            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            lblNuevoBenef.Text = rowNum.ToString();
            txtNombresBenef.Text = dtinfo.beneficiarios.Rows[rowNum]["nombres_apellidos"].ToString();
            try
            {
                txtParentescoBenef.Text = dtinfo.beneficiarios.Rows[rowNum]["parentesco"].ToString();
            }
            catch
            {
            }
            txtPorcenBenef.Text = dtinfo.beneficiarios.Rows[rowNum]["porcentaje"].ToString();


            grdBeneficiarios.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
        }

    }
    protected void chkTieSegu_CheckedChanged(object sender, EventArgs e)
    {
        if (chkTieSegu.Checked == true)
        {
            PanelBeneficiarios.Visible = true;
        }
        else
        {
            PanelBeneficiarios.Visible = false;
        }
    }
    protected void chkRelaExt_CheckedChanged(object sender, EventArgs e)
    {
        if (chkRelaExt.Checked == true)
        {
            panelRelaExt.Visible = true;
        }
        else
        {
            txtRecibire.Text = "";
            txtEnviare.Text = "";

            panelRelaExt.Visible = false;
        }

    }

    protected void brnSector_Click(object sender, EventArgs e)
    {
        lblbandera.Text = "";
        lblbandera.Text = "1";
        ModalPopupExtender7.Show();

    }
    protected void grdSectores_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (lblbandera.Text == "1")
            {
                grdSectores.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

                txtTrabPrinCodSector.Text = ((Label)grdSectores.SelectedRow.FindControl("lblCodigo")).Text;
                txtTrabPrinSector.Text = ((Label)grdSectores.SelectedRow.FindControl("lblDescripcion")).Text;

                DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_SUBSECTOR(txtTrabPrinCodSector.Text, out sError);
                cmbTrabPrinSubSector.DataValueField = "codigo";
                cmbTrabPrinSubSector.DataTextField = "descripcion";
                cmbTrabPrinSubSector.DataSource = dt.Tables[0];
                cmbTrabPrinSubSector.DataBind();
                cmbTrabPrinSubSector_SelectedIndexChanged(null, null);
            }
            else
            {
                if (lblbandera.Text == "2")
                {
                    grdSectores.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

                    txtTrabSecCodSector.Text = ((Label)grdSectores.SelectedRow.FindControl("lblCodigo")).Text;
                    txtTrabPrinSectorSecu.Text = ((Label)grdSectores.SelectedRow.FindControl("lblDescripcion")).Text;

                    DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_SUBSECTOR(txtTrabSecCodSector.Text, out sError);
                    cmbTrabSecSubSector.DataValueField = "codigo";
                    cmbTrabSecSubSector.DataTextField = "descripcion";
                    cmbTrabSecSubSector.DataSource = dt.Tables[0];
                    cmbTrabSecSubSector.DataBind();
                    cmbTrabSecSubSector_SelectedIndexChanged(null, null);

                }
                else
                {
                    grdSectores.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

                    txtCodigoSectorConyu.Text = ((Label)grdSectores.SelectedRow.FindControl("lblCodigo")).Text;
                    txtProfesionConyuge.Text = ((Label)grdSectores.SelectedRow.FindControl("lblDescripcion")).Text;

                    DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_SUBSECTOR(txtCodigoSectorConyu.Text, out sError);
                    cmbSubSectorConyu.DataValueField = "codigo";
                    cmbSubSectorConyu.DataTextField = "descripcion";
                    cmbSubSectorConyu.DataSource = dt.Tables[0];
                    cmbSubSectorConyu.DataBind();
                    cmbSubSectorConyu_SelectedIndexChanged(null, null);
                }
            }
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR SECTOR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR SECTOR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }
    protected void btnSector_Click(object sender, EventArgs e)
    {
        if (txtFiltro.Text.Trim().Length >= 0)
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"]; DataSet dt = (new clsInformacion(objGen)).CargarDatosP_SECTORES(txtFiltro.Text, out sError);
            grdSectores.DataSource = dt.Tables[0];
            grdSectores.DataBind();
        }

        ModalPopupExtender7.Show();
    }

    private void recuperaSector()
    {

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        DataSet dsec = ((new clsInformacion(objGen)).CargarDatosSql("select codigo, descripcion "
                                                                      + "from CONF_ACTIV_ECO_SOCIO "
                                                                      + "where trim(codigo) = '" + txtTrabPrinCodSector.Text + "'", out sError));
        txtTrabPrinSector.Text = dsec.Tables[0].Rows[0]["descripcion"].ToString();


    }
    private void recuperaSector2()
    {

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        DataSet dsec = ((new clsInformacion(objGen)).CargarDatosSql("select codigo, descripcion "
                                                                      + "from CONF_ACTIV_ECO_SOCIO "
                                                                      + "where trim(codigo) = '" + txtTrabSecCodSector.Text + "'", out sError));
        if (dsec.Tables[0].Rows.Count > 0)
        {
            txtTrabPrinSectorSecu.Text = dsec.Tables[0].Rows[0]["descripcion"].ToString();
        }


    }
    private void recuperaSector3()
    {

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        DataSet dsec = ((new clsInformacion(objGen)).CargarDatosSql("select codigo, descripcion "
                                                                      + "from CONF_ACTIV_ECO_SOCIO "
                                                                      + "where trim(codigo) = '" + txtCodigoSectorConyu.Text + "'", out sError));
        if (dsec.Tables[0].Rows.Count > 0)
        {
            txtProfesionConyuge.Text = dsec.Tables[0].Rows[0]["descripcion"].ToString();
        }

        DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_SUBSECTOR(txtCodigoSectorConyu.Text, out sError);
        cmbSubSectorConyu.DataValueField = "codigo";
        cmbSubSectorConyu.DataTextField = "descripcion";
        cmbSubSectorConyu.DataSource = dt.Tables[0];
        cmbSubSectorConyu.DataBind();
        cmbSubSectorConyu_SelectedIndexChanged(null, null);


    }

    protected void brnSectorSecu_Click(object sender, EventArgs e)
    {
        lblbandera.Text = "";
        lblbandera.Text = "2";
        ModalPopupExtender7.Show();
    }
    protected void brnLnkSectorConyu_Click(object sender, EventArgs e)
    {
        lblbandera.Text = "";
        lblbandera.Text = "3";
        ModalPopupExtender7.Show();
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

            ///   PARA IMAGEN EN CABECERA
            Rectangle page = Doc.PageSize;
            // Step 2 - create two column table;
            PdfPTable head = new PdfPTable(1);
            head.TotalWidth = page.Width / 8;

            // add header image; PdfPCell() overload sizes image to fit cell
            PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(rRuta.pathTemp + @"\imagenes\CreaLogo.png"), true);
            //PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(@"C:\server\financiero\imagenes\CacmuLogo.png"), true);
            imghead.HorizontalAlignment = Element.ALIGN_RIGHT;
            imghead.Border = Rectangle.NO_BORDER;
            head.AddCell(imghead);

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

    protected void cmdFichaEmpleado_Click(object sender, EventArgs e)
    {
        r2d2 r = new r2d2();

        string sIP = Request.UserHostAddress;
        string fic = r.pathTemp + @"temp\FichEmp_" + sIP + ".pdf";

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet dt, dtn, dtj, dti, dtc, dtb, dtgen, dtFluFin, dtfirmas;

        StringWriter sw = new StringWriter();
        string html = sw.ToString();

        iTextSharp.text.Document Doc = new iTextSharp.text.Document();

        iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

        PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
        writer.PageEvent = new PDFFooter();
        Doc.Open();

        //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)
        Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD);
        Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.NORMAL);
        Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.NORMAL);
        Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
        Font letraTitulos = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
        Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.NORMAL);
        Font letracabs = FontFactory.GetFont(FontFactory.COURIER, 8, Font.ITALIC, BaseColor.WHITE);


        PdfPTable tTitulo = new PdfPTable(1);
        tTitulo.WidthPercentage = 100;
        tTitulo.TotalWidth = page.Width - 90;
        tTitulo.LockedWidth = true;
        tTitulo.HorizontalAlignment = 0;
        float[] widthstTitulo = new float[] { .5f };
        tTitulo.SetWidths(widthstTitulo);
        tTitulo.SpacingBefore = 50f;

        PdfPTable tcab1 = new PdfPTable(1);
        tcab1.WidthPercentage = 100;
        tcab1.TotalWidth = page.Width - 90;
        //tcab1.LockedWidth = true;
        tcab1.HorizontalAlignment = 0;
        float[] widthstcab1 = new float[] { .5f };
        tcab1.SetWidths(widthstcab1);


        PdfPTable tcab2 = new PdfPTable(1);
        tcab2.WidthPercentage = 100;
        tcab2.TotalWidth = page.Width - 90;
        tcab2.HorizontalAlignment = 0;
        //tcab2.LockedWidth = true;
        float[] widthstcab2 = new float[] { .5f };
        tcab2.SetWidths(widthstcab2);


        PdfPTable tcab3 = new PdfPTable(1);
        tcab3.WidthPercentage = 100;
        tcab3.TotalWidth = page.Width - 90;
        tcab3.HorizontalAlignment = 0;
        //tcab3.LockedWidth = true;
        float[] widthstcab3 = new float[] { .5f };
        tcab3.SetWidths(widthstcab3);

        PdfPTable tcab4 = new PdfPTable(1);
        tcab4.WidthPercentage = 100;
        tcab4.TotalWidth = page.Width - 90;
        tcab4.HorizontalAlignment = 0;
        //tcab4.LockedWidth = true;
        float[] widthstcab4 = new float[] { .5f };
        tcab4.SetWidths(widthstcab4);

        PdfPTable tcab5 = new PdfPTable(1);
        tcab5.WidthPercentage = 100;
        tcab5.TotalWidth = page.Width - 90;
        tcab5.HorizontalAlignment = 0;
        //tcab5.LockedWidth = true;
        float[] widthstcab5 = new float[] { .5f };
        tcab5.SetWidths(widthstcab5);

        PdfPTable tcab6 = new PdfPTable(1);
        tcab6.WidthPercentage = 100;
        tcab6.TotalWidth = page.Width - 90;
        tcab6.HorizontalAlignment = 0;
        //tcab6.LockedWidth = true;
        float[] widthstcab6 = new float[] { .5f };
        tcab6.SetWidths(widthstcab6);

        PdfPTable tcab6a = new PdfPTable(1);
        tcab6a.WidthPercentage = 100;
        tcab6a.TotalWidth = page.Width - 90;
        tcab6a.HorizontalAlignment = 0;
        //tcab6.LockedWidth = true;
        float[] widthstcab6a = new float[] { .5f };
        tcab6a.SetWidths(widthstcab6a);

        PdfPTable tcab7 = new PdfPTable(2);
        tcab7.WidthPercentage = 100;
        tcab7.TotalWidth = page.Width - 90;
        tcab7.HorizontalAlignment = 0;
        // tcab7.LockedWidth = true;
        float[] widthstcab7 = new float[] { .5f, .1f };
        tcab7.SetWidths(widthstcab7);

        PdfPTable tcab8 = new PdfPTable(2);
        tcab8.WidthPercentage = 100;
        tcab8.TotalWidth = page.Width - 90;
        tcab8.HorizontalAlignment = 0;
        // tcab8.LockedWidth = true;
        float[] widthstcab8 = new float[] { .5f, .1f };
        tcab8.SetWidths(widthstcab8);

        PdfPTable tcab9 = new PdfPTable(2);
        tcab9.WidthPercentage = 100;
        tcab9.TotalWidth = page.Width - 90;
        tcab9.HorizontalAlignment = 0;
        tcab9.LockedWidth = true;
        float[] widthstcab9 = new float[] { .5f, .1f };
        tcab9.SetWidths(widthstcab9);

        PdfPTable tcab10 = new PdfPTable(2);
        tcab10.WidthPercentage = 100;
        tcab10.TotalWidth = page.Width - 90;
        tcab10.HorizontalAlignment = 0;
        tcab10.LockedWidth = true;
        float[] widthstcab10 = new float[] { .5f, .1f };
        tcab10.SetWidths(widthstcab10);

        PdfPTable tcab11 = new PdfPTable(2);
        tcab11.WidthPercentage = 100;
        tcab11.TotalWidth = page.Width - 90;
        tcab11.HorizontalAlignment = 0;
        tcab11.LockedWidth = true;
        float[] widthstcab11 = new float[] { .5f, .1f };
        tcab11.SetWidths(widthstcab11);

        PdfPTable tcab12 = new PdfPTable(2);
        tcab12.WidthPercentage = 100;
        tcab12.TotalWidth = page.Width - 90;
        tcab12.HorizontalAlignment = 0;
        tcab12.LockedWidth = true;
        float[] widthstcab12 = new float[] { .5f, .1f };
        tcab12.SetWidths(widthstcab12);

        PdfPTable tcab13 = new PdfPTable(2);
        tcab13.WidthPercentage = 100;
        tcab13.TotalWidth = page.Width - 90;
        tcab13.HorizontalAlignment = 0;
        tcab13.LockedWidth = true;
        float[] widthstcab13 = new float[] { .5f, .1f };
        tcab13.SetWidths(widthstcab13);

        PdfPTable tcab14 = new PdfPTable(1);
        tcab14.WidthPercentage = 100;
        tcab14.TotalWidth = page.Width - 90;
        tcab14.HorizontalAlignment = 0;
        tcab14.LockedWidth = true;
        float[] widthstcab14 = new float[] { .5f };
        tcab14.SetWidths(widthstcab14);

        PdfPTable tsolIng = new PdfPTable(3);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
        tsolIng.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
        tsolIng.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
        // tsolIng.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
        tsolIng.HorizontalAlignment = 0;
        float[] widthstsolIng = new float[] { .1f, .2f, .3f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
        tsolIng.SetWidths(widthstsolIng);                            //Agregamos los anchos a nuestra tabla

        PdfPTable tsolIng1 = new PdfPTable(2);
        tsolIng1.WidthPercentage = 100;
        tsolIng1.TotalWidth = page.Width - 90;
        tsolIng1.HorizontalAlignment = 0;
        float[] widthstsolIng1 = new float[] { .3f, .5f };
        tsolIng1.SetWidths(widthstsolIng1);
        //tsolIng1.SpacingBefore = 10f;

        PdfPTable tsolIng2 = new PdfPTable(2);
        tsolIng2.WidthPercentage = 100;
        tsolIng2.TotalWidth = page.Width - 90;
        tsolIng2.HorizontalAlignment = 0;
        float[] widthstsolIng2 = new float[] { .3f, .5f };
        tsolIng2.SetWidths(widthstsolIng2);
        tsolIng2.SpacingAfter = 10f;

        PdfPTable tsolIng3 = new PdfPTable(2);
        tsolIng3.WidthPercentage = 100;
        tsolIng3.TotalWidth = page.Width - 90;
        tsolIng3.HorizontalAlignment = 0;
        float[] widthstsolIng3 = new float[] { .3f, .5f };
        tsolIng3.SetWidths(widthstsolIng3);

        PdfPTable tsolIng4 = new PdfPTable(2);
        tsolIng4.WidthPercentage = 100;
        tsolIng4.TotalWidth = page.Width - 90;
        tsolIng4.HorizontalAlignment = 0;
        float[] widthstsolIng4 = new float[] { .3f, .5f };
        tsolIng4.SetWidths(widthstsolIng4);

        PdfPTable tsolIng5a = new PdfPTable(2);
        tsolIng5a.WidthPercentage = 100;
        tsolIng5a.TotalWidth = page.Width - 90;
        tsolIng5a.HorizontalAlignment = 0;
        float[] widthstsolIng5a = new float[] { .3f, .5f };
        tsolIng5a.SetWidths(widthstsolIng5a);

        PdfPTable tsolIng5b = new PdfPTable(2);
        tsolIng5b.WidthPercentage = 100;
        tsolIng5b.TotalWidth = page.Width - 90;
        tsolIng5b.HorizontalAlignment = 0;
        float[] widthstsolIng5b = new float[] { .3f, .5f };
        tsolIng5b.SetWidths(widthstsolIng5b);

        PdfPTable tsolIng5c = new PdfPTable(2);
        tsolIng5c.WidthPercentage = 100;
        tsolIng5c.TotalWidth = page.Width - 90;
        tsolIng5c.HorizontalAlignment = 0;
        float[] widthstsolIng5c = new float[] { .3f, .5f };
        tsolIng5c.SetWidths(widthstsolIng5c);

        PdfPTable tsolIng5d = new PdfPTable(2);
        tsolIng5d.WidthPercentage = 100;
        tsolIng5d.TotalWidth = page.Width - 90;
        tsolIng5d.HorizontalAlignment = 0;
        float[] widthstsolIng5d = new float[] { .3f, .5f };
        tsolIng5d.SetWidths(widthstsolIng5d);

        PdfPTable tsolIng5e = new PdfPTable(2);
        tsolIng5e.WidthPercentage = 100;
        tsolIng5e.TotalWidth = page.Width - 90;
        tsolIng5e.HorizontalAlignment = 0;
        float[] widthstsolIng5e = new float[] { .3f, .5f };
        tsolIng5e.SetWidths(widthstsolIng5e);

        PdfPTable tsolIng5f = new PdfPTable(2);
        tsolIng5f.WidthPercentage = 100;
        tsolIng5f.TotalWidth = page.Width - 90;
        tsolIng5f.HorizontalAlignment = 0;
        float[] widthstsolIng5f = new float[] { .3f, .5f };
        tsolIng5f.SetWidths(widthstsolIng5f);

        PdfPTable tsolIng5g = new PdfPTable(2);
        tsolIng5g.WidthPercentage = 100;
        tsolIng5g.TotalWidth = page.Width - 90;
        tsolIng5g.HorizontalAlignment = 0;
        float[] widthstsolIng5g = new float[] { .3f, .5f };
        tsolIng5g.SetWidths(widthstsolIng5g);

        PdfPTable tsolIng5h = new PdfPTable(2);
        tsolIng5h.WidthPercentage = 100;
        tsolIng5h.TotalWidth = page.Width - 90;
        tsolIng5h.HorizontalAlignment = 0;
        float[] widthstsolIng5h = new float[] { .3f, .5f };
        tsolIng5h.SetWidths(widthstsolIng5h);

        PdfPTable tsolIng5i = new PdfPTable(2);
        tsolIng5i.WidthPercentage = 100;
        tsolIng5i.TotalWidth = page.Width - 90;
        tsolIng5i.HorizontalAlignment = 0;
        float[] widthstsolIng5i = new float[] { .5f, .5f };
        tsolIng5i.SetWidths(widthstsolIng5i);

        PdfPTable tsolIng5j = new PdfPTable(2);
        tsolIng5j.WidthPercentage = 100;
        tsolIng5j.TotalWidth = page.Width - 90;
        tsolIng5j.HorizontalAlignment = 0;
        float[] widthstsolIng5j = new float[] { .3f, .5f };
        tsolIng5j.SetWidths(widthstsolIng5j);

        PdfPTable tsolIng5 = new PdfPTable(5);
        tsolIng5.WidthPercentage = 100;
        tsolIng5.HorizontalAlignment = 0;
        float[] widthstsolIng5 = new float[] { .2f, .2f, .2f, .2f, .2f };
        tsolIng5.SetWidths(widthstsolIng5);

        PdfPTable tsolIng6 = new PdfPTable(5);
        tsolIng6.WidthPercentage = 100;
        tsolIng6.HorizontalAlignment = 0;
        float[] widthstsolIng6 = new float[] { .2f, .2f, .2f, .2f, .2f };
        tsolIng6.SetWidths(widthstsolIng6);


        PdfPTable tsolIng7 = new PdfPTable(5);
        tsolIng7.WidthPercentage = 100;
        tsolIng7.HorizontalAlignment = 0;
        float[] widthstsolIng7 = new float[] { .2f, .2f, .2f, .2f, .2f };
        tsolIng7.SetWidths(widthstsolIng7);

        PdfPTable tsolIng8 = new PdfPTable(5);
        tsolIng8.WidthPercentage = 100;
        tsolIng8.HorizontalAlignment = 0;
        float[] widthstsolIng8 = new float[] { .2f, .2f, .2f, .2f, .2f };
        tsolIng8.SetWidths(widthstsolIng8);

        PdfPTable tsolIng9 = new PdfPTable(5);
        tsolIng9.WidthPercentage = 100;
        tsolIng9.HorizontalAlignment = 0;
        float[] widthstsolIng9 = new float[] { .2f, .2f, .2f, .2f, .2f };
        tsolIng9.SetWidths(widthstsolIng9);

        PdfPTable tsolIng10 = new PdfPTable(5);
        tsolIng10.WidthPercentage = 100;
        tsolIng10.HorizontalAlignment = 0;
        float[] widthstsolIng10 = new float[] { .2f, .2f, .2f, .2f, .2f };
        tsolIng10.SetWidths(widthstsolIng10);

        PdfPTable tsolIng11 = new PdfPTable(5);
        tsolIng11.WidthPercentage = 100;
        tsolIng11.HorizontalAlignment = 0;
        float[] widthstsolIng11 = new float[] { .2f, .2f, .2f, .2f, .2f };
        tsolIng11.SetWidths(widthstsolIng11);

        PdfPTable tbenefi = new PdfPTable(3);
        tbenefi.WidthPercentage = 100;
        tbenefi.HorizontalAlignment = 0;
        float[] widthstbenefi = new float[] { .04f, .04f, .03f };
        tbenefi.SetWidths(widthstbenefi);



        ////---------------Tablas Flujo de Informacion Socios----------------////

        PdfPTable tfinf = new PdfPTable(2);
        tfinf.WidthPercentage = 20;
        tfinf.HorizontalAlignment = 0;
        float[] widths = new float[] { .3f, .1f };
        tfinf.SetWidths(widths);
        //tfinf.SpacingBefore = 20f;
        //tfinf.SpacingAfter = 30f;

        PdfPTable tfinf1 = new PdfPTable(2);
        tfinf1.WidthPercentage = 20;
        tfinf1.HorizontalAlignment = 1;
        float[] widths1 = new float[] { .3f, .1f };
        tfinf1.SetWidths(widths1);

        PdfPTable tfinf2 = new PdfPTable(2);
        tfinf2.WidthPercentage = 100;
        tfinf2.TotalWidth = page.Width - 20;
        tfinf2.HorizontalAlignment = 0;
        float[] widths2 = new float[] { .3f, .1f };
        tfinf2.SetWidths(widths2);

        PdfPTable tfinf3 = new PdfPTable(2);
        tfinf3.WidthPercentage = 100;
        tfinf3.TotalWidth = page.Width - 20;
        //tfinf3.LockedWidth = true;
        tfinf3.HorizontalAlignment = 1;
        float[] widths3 = new float[] { .3f, .1f };
        tfinf3.SetWidths(widths3);

        PdfPTable tfinf4 = new PdfPTable(1);
        tfinf4.WidthPercentage = 100;
        tfinf4.TotalWidth = page.Width - 330;
        //tfinf3.LockedWidth = true;
        tfinf4.HorizontalAlignment = 1;
        float[] widths4 = new float[] { .2f };
        tfinf4.SetWidths(widths4);
        tfinf4.SpacingAfter = 20f;


        PdfPTable tfinf4a = new PdfPTable(1);
        tfinf4a.WidthPercentage = 100;
        tfinf4a.TotalWidth = page.Width - 330;
        //tfinf3.LockedWidth = true;
        tfinf4a.HorizontalAlignment = 1;
        float[] widths4a = new float[] { .2f };
        tfinf4a.SetWidths(widths4a);
        tfinf4a.SpacingAfter = 20f;

        PdfPTable tfinf6 = new PdfPTable(2);
        tfinf6.WidthPercentage = 100;
        tfinf6.TotalWidth = page.Width - 90;
        tfinf6.HorizontalAlignment = 0;
        float[] widths6 = new float[] { .3f, .3f };
        tfinf6.SetWidths(widths6);
        //tfinf6.SpacingAfter = 20f;


        PdfPTable tfinf7 = new PdfPTable(2);
        tfinf7.WidthPercentage = 100;
        tfinf7.TotalWidth = page.Width - 90;
        tfinf7.HorizontalAlignment = 0;
        float[] widths7 = new float[] { .3f, .3f };
        tfinf7.SetWidths(widths7);
        //tfinf7.SpacingBefore = 40f;
        //tfinf7.SpacingAfter = 20f;


        PdfPTable tfinf8 = new PdfPTable(2);
        tfinf8.WidthPercentage = 100;
        tfinf8.TotalWidth = page.Width - 90;
        tfinf8.HorizontalAlignment = 2;
        float[] widths8 = new float[] { .3f, .3f };
        tfinf8.SetWidths(widths8);
        tfinf8.SpacingAfter = 20f;

        PdfPTable tfinf9 = new PdfPTable(2);
        tfinf9.WidthPercentage = 100;
        tfinf9.TotalWidth = page.Width - 90;
        tfinf9.HorizontalAlignment = 2;
        float[] widths9 = new float[] { .3f, .3f };
        tfinf9.SetWidths(widths9);
        tfinf9.SpacingAfter = 20f;


        ////----------------------------------------------------------------////

        sError = "";

        string sActivos, sPasivos, sPatrimonio, sIngresos, Egresos;
        string Mensaje;
        DataSet dtSo = (new clsInformacion(objGen)).CargarDatosP_RECUPERA_SOCIOS(txtCodigoSocio.Text, objUse.SCodigoEmp, out Mensaje, out sError);

        dt = (new clsInformacion(objGen)).p_obtiene_socios_gen(txtCodigoSocio.Text, objUse.SCodigoEmp, out sError);

        dtn = (new clsInformacion(objGen)).p_bsolingre_natural(txtCodigoSocio.Text, objUse.SCodigoEmp, out sError);

        dtj = (new clsInformacion(objGen)).p_bsolingre_juridica(objUse.SCodigoEmp, txtCodigoSocio.Text, out sError);

        dti = (new clsInformacion(objGen)).p_obtiene_ref_personales(txtCodigoSocio.Text, objUse.SCodigoEmp, out sError);

        dtc = (new clsInformacion(objGen)).p_obtiene_ref_comerciales(txtCodigoSocio.Text, objUse.SCodigoEmp, out sError);

        dtb = (new clsInformacion(objGen)).p_obtiene_ref_bancarias(txtCodigoSocio.Text, objUse.SCodigoEmp, out sError);

        dtgen = (new clsInformacion(objGen)).p_bsolingre(txtCodigoSocio.Text, objUse.SCodigoEmp, out sError);

        dtFluFin = (new clsInformacion(objGen)).p_FlujoInfoFin(objUse.SCodigoEmp, txtCodigoSocio.Text, out sActivos, out sPasivos,
                                                                out sPatrimonio, out sIngresos, out Egresos, out sError);



        decimal sPasivoPatrimonio = Convert.ToDecimal(sPasivos) + Convert.ToDecimal(sPatrimonio);
        decimal sIngresosEgresos = Convert.ToDecimal(sIngresos) - Convert.ToDecimal(Egresos);

        DataSet dtipc = ((new clsInformacion(objGen)).CargarDatosSql("select tipo_firm_codigo, cuen_numero_cuenta, "
                                                                    + "(select tipo_firm_descripcion from cred_tipos_firmantes "
                                                                    + "where tipo_firm_codigo=cs.tipo_firm_codigo) as tipo_cuenta "
                                                                    + "from capta_cuentas_socios cs "
                                                                    + "where cs.codigo_socio=" + txtCodigoSocio.Text
                                                                    + " and codigo_producto=1 and rownum=1", out sError));

        DataSet dtfirmante = ((new clsInformacion(objGen)).CargarDatosSql("select firm_numero_id, "
                                                                        + "firm_apellido_pat||' '||firm_apellido_mat||' '||firm_nombres as firmante "
                                                                        + "FROM capta_firmantes "
                                                                        + "where cuen_numero_cuenta=" + dtipc.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString(), out sError));


        //if (dtfirmante.Tables[0].Rows.Count == 0)
        //{
        //    OKMessageBox1.ShowMessage("La cuenta asignada no tiene firmantes ", "Atención");
        //    return;
        //}

        DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad from sifv_sucursales WHERE codigo_sucursal =" + objUse.SCodSuc, out sError));
        string sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString();

        if (txtTipoPersona.Text.Trim().Equals("1"))
        {
            DataSet d2 = ((new clsInformacion(objGen)).CargarDatosSql("select descripcion from socios_lugares WHERE codigo =" + dtn.Tables[0].Rows[0]["SING_LUGNACI"].ToString(), out sError));
            sLugarnacimiento = d2.Tables[0].Rows[0]["descripcion"].ToString();

            DataSet d3 = ((new clsInformacion(objGen)).CargarDatosSql("select descripcion from socios_profesiones WHERE codigo_profesion =" + dtn.Tables[0].Rows[0]["CODIGO_PROFESION"].ToString(), out sError));
            sProfesion = d3.Tables[0].Rows[0]["descripcion"].ToString();
        }

        string sExpoPolitica = "";

        if (dtSo.Tables[0].Rows.Count != 0)
        {
            if (dtSo.Tables[0].Rows[0]["EXPO_POLITICA"].ToString().Equals("S"))
            {
                sExpoPolitica = "SI";
            }
            if (dtSo.Tables[0].Rows[0]["EXPO_POLITICA"].ToString().Equals("N"))
            {
                sExpoPolitica = "NO";
            }

        }



        //string sDia = Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_vencimiento"].ToString()).Day.ToString();
        //string sMes = Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_vencimiento"].ToString()).Month.ToString();
        //string sAnio = Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_vencimiento"].ToString()).Year.ToString();





        ///// TIPO PERSONA /////
        if (txtTipoPersona.Text.Trim().Equals("1"))
        {
            sTipoPersona = "PERSONA NATURAL";
        }
        if (txtTipoPersona.Text.Trim().Equals("2"))
        {
            sTipoPersona = "PERSONA JURÍDICA";
        }
        if (txtTipoPersona.Text.Trim().Equals("3"))
        {
            sTipoPersona = "PATRONO";
        }

        ///// TIPO DE IDENTIFICACION /////
        if (dt.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Trim().Equals("C"))
        {
            sTipoIdentificacion = "CÉDULA";
        }
        if (dt.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Trim().Equals("P"))
        {
            sTipoIdentificacion = "PASAPORTE";
        }
        if (dt.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Trim().Equals("R"))
        {
            sTipoIdentificacion = "RUC";
        }

        ////// ESTADO CIVIL /////

        if (txtTipoPersona.Text.Trim().Equals("1"))
        {
            if (dtn.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Trim().Equals("1"))
            {
                sEstadoCivil = "CASADO(A)";
            }
            else
                if (dtn.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Trim().Equals("2"))
            {
                sEstadoCivil = "SOLTERO(A)";
            }
            else
                    if (dtn.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Trim().Equals("4"))
            {
                sEstadoCivil = "VIUDO(A)";
            }
            else
                        if (dtn.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Trim().Equals("3"))
            {
                sEstadoCivil = "DIVORCIADO(A)";
            }
            else
                            if (dtn.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Trim().Equals("5"))
            {
                sEstadoCivil = "UNIÓN DE HECHO";
            }

            ///// GENERO /////

            if (dtn.Tables[0].Rows[0]["SING_SEXO"].ToString().Trim().Equals("M"))
            {
                sGenero = "MASCULINO";
            }
            else
            {
                sGenero = "FEMENINO";
            }
        }

        string sDiscapacidad;

        if (chkDiscapacidad.Checked)
        {
            sDiscapacidad = "SI";
        }
        else
        {
            sDiscapacidad = "NO";
        }


        PdfPCell celltit = new PdfPCell(new Phrase("\nFORMULARIO CONOZCA A SU EMPLEADO\n\n", letraTitulos));
        celltit.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celltit.HorizontalAlignment = Element.ALIGN_CENTER;
        tTitulo.AddCell(celltit);


        PdfPCell cellcab1a = new PdfPCell(new Phrase("DATOS GENERALES DEL TRABAJADOR o TABAJADORA", letracabs));
        cellcab1a.BorderColor = iTextSharp.text.BaseColor.BLUE;
        cellcab1a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
        cellcab1a.HorizontalAlignment = Element.ALIGN_CENTER;
        tcab1.AddCell(cellcab1a);

        Doc.Add(tTitulo);
        Doc.Add(tcab1);

        /// Cabeceras
        PdfPCell celd0 = new PdfPCell(new Phrase("Cédula de Identidad", letravalor));
        celd0.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd0.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd0.HorizontalAlignment = Element.ALIGN_CENTER;

        PdfPCell celd1 = new PdfPCell(new Phrase("Apellido Paterno", letravalor));
        celd1.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd1.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd1.HorizontalAlignment = Element.ALIGN_CENTER;

        PdfPCell celd2 = new PdfPCell(new Phrase("Apellido Materno", letravalor));
        celd2.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd2.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd2.HorizontalAlignment = Element.ALIGN_CENTER;

        PdfPCell celd3 = new PdfPCell(new Phrase("Nombres", letravalor));
        celd3.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd3.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd3.HorizontalAlignment = Element.ALIGN_CENTER;

        PdfPCell celd4 = new PdfPCell(new Phrase("Nacionalidad", letravalor));
        celd4.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd4.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd4.HorizontalAlignment = Element.ALIGN_CENTER;

        ///datos
        PdfPCell celd5 = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString(), letravalor));
        celd5.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd5.HorizontalAlignment = Element.ALIGN_LEFT;

        PdfPCell celd6 = new PdfPCell(new Phrase(dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString(), letravalor));
        celd6.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd6.HorizontalAlignment = Element.ALIGN_LEFT;

        PdfPCell celd7 = new PdfPCell(new Phrase(dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString(), letravalor));
        celd7.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd7.HorizontalAlignment = Element.ALIGN_LEFT;

        PdfPCell celd8 = new PdfPCell(new Phrase(dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString(), letravalor));
        celd8.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd8.HorizontalAlignment = Element.ALIGN_LEFT;

        PdfPCell celd9 = new PdfPCell(new Phrase(dtn.Tables[0].Rows[0]["PAIS"].ToString(), letravalor));
        celd9.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd9.HorizontalAlignment = Element.ALIGN_LEFT;

        ///cabeceras
        PdfPCell celd10 = new PdfPCell(new Phrase("Fecha Nacmiento", letravalor));
        celd10.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd10.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd10.HorizontalAlignment = Element.ALIGN_CENTER;

        PdfPCell celd11 = new PdfPCell(new Phrase("Lugar Nacimiento", letravalor));
        celd11.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd11.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd11.HorizontalAlignment = Element.ALIGN_CENTER;

        PdfPCell celd12 = new PdfPCell(new Phrase("Género", letravalor));
        celd12.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd12.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd12.HorizontalAlignment = Element.ALIGN_CENTER;

        PdfPCell celd13 = new PdfPCell(new Phrase("Estado Civil", letravalor));
        celd13.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd13.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd13.HorizontalAlignment = Element.ALIGN_CENTER;
        celd13.Colspan = 4;

        ///datos
        PdfPCell celd14 = new PdfPCell(new Phrase(Convert.ToDateTime(dtn.Tables[0].Rows[0]["SING_FECNACI"].ToString()).ToLongDateString(), letravalor));
        celd14.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd14.HorizontalAlignment = Element.ALIGN_LEFT;

        PdfPCell celd15 = new PdfPCell(new Phrase(sLugarnacimiento, letravalor));
        celd15.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd15.HorizontalAlignment = Element.ALIGN_LEFT;

        PdfPCell celd16 = new PdfPCell(new Phrase(sGenero, letravalor));
        celd16.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd16.HorizontalAlignment = Element.ALIGN_LEFT;

        PdfPCell celd17 = new PdfPCell(new Phrase(sEstadoCivil, letravalor));
        celd17.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd17.HorizontalAlignment = Element.ALIGN_LEFT;
        celd17.Colspan = 4;

        ///Cabeceras
        PdfPCell celd18 = new PdfPCell(new Phrase("Nro. Cargas", letravalor));
        celd18.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd18.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd18.HorizontalAlignment = Element.ALIGN_CENTER;

        PdfPCell celd19 = new PdfPCell(new Phrase("Tipo Sangre", letravalor));
        celd19.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd19.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd19.HorizontalAlignment = Element.ALIGN_CENTER;

        PdfPCell celd20 = new PdfPCell(new Phrase("Posee Discapacidad", letravalor));
        celd20.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd20.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd20.HorizontalAlignment = Element.ALIGN_CENTER;

        PdfPCell celd21 = new PdfPCell(new Phrase("Tipo de Discapacidad", letravalor));
        celd21.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd21.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd21.HorizontalAlignment = Element.ALIGN_CENTER;

        PdfPCell celd22 = new PdfPCell(new Phrase("Carnet Conadis", letravalor));
        celd22.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd22.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd22.HorizontalAlignment = Element.ALIGN_CENTER;

        ///datos
        PdfPCell celd23 = new PdfPCell(new Phrase(txtCargasFamiliares.Text, letravalor));
        celd23.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd23.HorizontalAlignment = Element.ALIGN_LEFT;

        PdfPCell celd24 = new PdfPCell(new Phrase("   ", letravalor));
        celd24.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd24.HorizontalAlignment = Element.ALIGN_LEFT;

        PdfPCell celd25 = new PdfPCell(new Phrase(sDiscapacidad, letravalor));
        celd25.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd25.HorizontalAlignment = Element.ALIGN_LEFT;

        PdfPCell celd26 = new PdfPCell(new Phrase("    ", letravalor));
        celd26.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd26.HorizontalAlignment = Element.ALIGN_LEFT;

        PdfPCell celd27 = new PdfPCell(new Phrase("    ", letravalor));
        celd27.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd27.HorizontalAlignment = Element.ALIGN_LEFT;

        ///cabeceras
        PdfPCell celd28 = new PdfPCell(new Phrase("Proceso Actual de Trabajo", letravalor));
        celd28.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd28.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd28.HorizontalAlignment = Element.ALIGN_CENTER;
        celd28.Colspan = 2;

        PdfPCell celd29 = new PdfPCell(new Phrase("Cargo Actual", letravalor));
        celd29.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd29.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd29.HorizontalAlignment = Element.ALIGN_CENTER;
        celd29.Colspan = 2;

        PdfPCell celd30 = new PdfPCell(new Phrase("Fecha de Nacimiento", letravalor));
        celd30.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd30.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd30.HorizontalAlignment = Element.ALIGN_CENTER;
        celd30.Colspan = 3;

        ///datos
        PdfPCell celd31 = new PdfPCell(new Phrase("        ", letravalor));
        celd31.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd31.HorizontalAlignment = Element.ALIGN_LEFT;
        celd31.Colspan = 2;

        PdfPCell celd32 = new PdfPCell(new Phrase(dtn.Tables[1].Rows[0]["cargo"].ToString(), letravalor));
        celd32.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd32.HorizontalAlignment = Element.ALIGN_LEFT;
        celd32.Colspan = 2;

        PdfPCell celd33 = new PdfPCell(new Phrase(Convert.ToDateTime(dtn.Tables[0].Rows[0]["SING_FECNACI"].ToString()).ToShortDateString(), letravalor));
        celd33.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd33.HorizontalAlignment = Element.ALIGN_LEFT;
        celd33.Colspan = 3;

        tsolIng5.AddCell(celd0);
        tsolIng5.AddCell(celd1);
        tsolIng5.AddCell(celd2);
        tsolIng5.AddCell(celd3);
        tsolIng5.AddCell(celd4);
        tsolIng5.AddCell(celd5);
        tsolIng5.AddCell(celd6);
        tsolIng5.AddCell(celd7);
        tsolIng5.AddCell(celd8);
        tsolIng5.AddCell(celd9);
        tsolIng5.AddCell(celd10);
        tsolIng5.AddCell(celd11);
        tsolIng5.AddCell(celd12);
        tsolIng5.AddCell(celd13);
        tsolIng5.AddCell(celd14);
        tsolIng5.AddCell(celd15);
        tsolIng5.AddCell(celd16);
        tsolIng5.AddCell(celd17);
        tsolIng5.AddCell(celd18);
        tsolIng5.AddCell(celd19);
        tsolIng5.AddCell(celd20);
        tsolIng5.AddCell(celd21);
        tsolIng5.AddCell(celd22);
        tsolIng5.AddCell(celd23);
        tsolIng5.AddCell(celd24);
        tsolIng5.AddCell(celd25);
        tsolIng5.AddCell(celd26);
        tsolIng5.AddCell(celd27);
        tsolIng5.AddCell(celd28);
        tsolIng5.AddCell(celd29);
        tsolIng5.AddCell(celd30);
        tsolIng5.AddCell(celd31);
        tsolIng5.AddCell(celd32);
        tsolIng5.AddCell(celd33);

        Doc.Add(tsolIng5);

        PdfPCell celd34 = new PdfPCell(new Phrase("DOMICILIO O RESIDENCIA DEL TRABAJADOR O TABAJADORA", letracabs));
        celd34.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd34.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
        celd34.HorizontalAlignment = Element.ALIGN_CENTER;

        tcab2.AddCell(celd34);
        Doc.Add(tcab2);


        ///cabeceras
        PdfPCell celd35 = new PdfPCell(new Phrase("Tipo de Vivienda", letravalor));
        celd35.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd35.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd35.HorizontalAlignment = Element.ALIGN_CENTER;
        celd35.Colspan = 1;

        PdfPCell celd36 = new PdfPCell(new Phrase("Tipo de Propiedad", letravalor));
        celd36.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd36.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd36.HorizontalAlignment = Element.ALIGN_CENTER;
        //celd36.Colspan = 2;

        PdfPCell celd37 = new PdfPCell(new Phrase("Provincia/Canton/Parroquia/Barrio/Sector", letravalor));
        celd37.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd37.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd37.HorizontalAlignment = Element.ALIGN_CENTER;
        celd37.Colspan = 4;

        ///datos
        PdfPCell celd38 = new PdfPCell(new Phrase(dtSo.Tables[5].Rows[0]["Nombre_residencia"].ToString(), letravalor));
        celd38.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd38.HorizontalAlignment = Element.ALIGN_LEFT;
        celd38.Colspan = 1;

        PdfPCell celd39 = new PdfPCell(new Phrase(" ", letravalor));
        celd39.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd39.HorizontalAlignment = Element.ALIGN_LEFT;
        // celd39.Colspan = 2;

        PdfPCell celd40 = new PdfPCell(new Phrase(
          "Provincia:    " + dtn.Tables[0].Rows[0]["PROVINCIA"].ToString() + "                                Canton:     " + dtn.Tables[0].Rows[0]["CANTON"].ToString() + "\n"
        + "Parroquia:    " + dtn.Tables[0].Rows[0]["PARROQUIA"].ToString() + "\n"
        + "Barrio:       " + dtn.Tables[0].Rows[0]["COMUNIDAD"].ToString() + "\n"
        + "Sector:       " + dtSo.Tables[5].Rows[0]["mcli_sector"].ToString(), letravalor));
        celd40.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd40.HorizontalAlignment = Element.ALIGN_LEFT;
        celd40.Colspan = 4;

        ///cabeceras
        PdfPCell celd41 = new PdfPCell(new Phrase("Calle Principal", letravalor));
        celd41.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd41.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd41.HorizontalAlignment = Element.ALIGN_CENTER;
        celd41.Colspan = 2;

        PdfPCell celd42 = new PdfPCell(new Phrase("Número", letravalor));
        celd42.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd42.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd42.HorizontalAlignment = Element.ALIGN_CENTER;
        celd42.Colspan = 1;

        PdfPCell celd43 = new PdfPCell(new Phrase("Calle Transversal", letravalor));
        celd43.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd43.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd43.HorizontalAlignment = Element.ALIGN_CENTER;
        celd43.Colspan = 3;

        ///datos
        PdfPCell celd44 = new PdfPCell(new Phrase(dtSo.Tables[5].Rows[0]["mcli_calle_prin"].ToString(), letravalor));
        celd44.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd44.HorizontalAlignment = Element.ALIGN_LEFT;
        celd44.Colspan = 2;

        PdfPCell celd45 = new PdfPCell(new Phrase(dtSo.Tables[5].Rows[0]["mcli_numerocasa"].ToString(), letravalor));
        celd45.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd45.HorizontalAlignment = Element.ALIGN_LEFT;
        celd45.Colspan = 1;

        PdfPCell celd46 = new PdfPCell(new Phrase(dtSo.Tables[5].Rows[0]["mcli_calle_secu"].ToString(), letravalor));
        celd46.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd46.HorizontalAlignment = Element.ALIGN_LEFT;
        celd46.Colspan = 3;

        ///cabeceras
        PdfPCell celd47 = new PdfPCell(new Phrase("Referencia del Domicilio", letravalor));
        celd47.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd47.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd47.HorizontalAlignment = Element.ALIGN_CENTER;
        celd47.Colspan = 2;

        PdfPCell celd48 = new PdfPCell(new Phrase("Teléfono Fijo", letravalor));
        celd48.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd48.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd48.HorizontalAlignment = Element.ALIGN_CENTER;
        celd48.Colspan = 1;

        PdfPCell celd49 = new PdfPCell(new Phrase("Celular", letravalor));
        celd49.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd49.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd49.HorizontalAlignment = Element.ALIGN_CENTER;
        celd49.Colspan = 1;

        PdfPCell celd50 = new PdfPCell(new Phrase("Correo electrónico", letravalor));
        celd50.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd50.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd50.HorizontalAlignment = Element.ALIGN_CENTER;
        celd50.Colspan = 2;

        ///datos
        PdfPCell celd51 = new PdfPCell(new Phrase(dtSo.Tables[5].Rows[0]["mcli_sector"].ToString(), letravalor));
        celd51.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd51.HorizontalAlignment = Element.ALIGN_LEFT;
        celd51.Colspan = 2;

        PdfPCell celd52 = new PdfPCell(new Phrase(dtSo.Tables[5].Rows[0]["mcli_telefonos"].ToString(), letravalor));
        celd52.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd52.HorizontalAlignment = Element.ALIGN_LEFT;
        celd52.Colspan = 1;

        PdfPCell celd53 = new PdfPCell(new Phrase(dtSo.Tables[5].Rows[0]["mcli_telefono_celular"].ToString(), letravalor));
        celd53.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd53.HorizontalAlignment = Element.ALIGN_LEFT;
        celd53.Colspan = 1;

        PdfPCell celd54 = new PdfPCell(new Phrase(txtEmail.Text, letravalor));
        celd54.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd54.HorizontalAlignment = Element.ALIGN_LEFT;
        celd54.Colspan = 2;

        tsolIng6.AddCell(celd35);
        //  tsolIng6.AddCell(celd36);
        tsolIng6.AddCell(celd37);
        tsolIng6.AddCell(celd38);
        //  tsolIng6.AddCell(celd39);
        tsolIng6.AddCell(celd40);
        tsolIng6.AddCell(celd41);
        tsolIng6.AddCell(celd42);
        tsolIng6.AddCell(celd43);
        tsolIng6.AddCell(celd44);
        tsolIng6.AddCell(celd45);
        tsolIng6.AddCell(celd46);
        tsolIng6.AddCell(celd47);
        tsolIng6.AddCell(celd48);
        tsolIng6.AddCell(celd49);
        tsolIng6.AddCell(celd50);
        tsolIng6.AddCell(celd51);
        tsolIng6.AddCell(celd52);
        tsolIng6.AddCell(celd53);
        tsolIng6.AddCell(celd54);

        Doc.Add(tsolIng6);

        PdfPCell celd55 = new PdfPCell(new Phrase("FORMACIÓN ACADEMICA DEL TRABAJADOR O TABAJADORA", letracabs));
        celd55.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd55.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
        celd55.HorizontalAlignment = Element.ALIGN_CENTER;

        tcab3.AddCell(celd55);
        Doc.Add(tcab3);

        ///cabeceras
        PdfPCell celd56 = new PdfPCell(new Phrase("Nivel de Instrucción", letravalor));
        celd56.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd56.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd56.HorizontalAlignment = Element.ALIGN_CENTER;

        PdfPCell celd57 = new PdfPCell(new Phrase("Nombre de la Institución", letravalor));
        celd57.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd57.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd57.HorizontalAlignment = Element.ALIGN_CENTER;

        PdfPCell celd58 = new PdfPCell(new Phrase("Ciudad", letravalor));
        celd58.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd58.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd58.HorizontalAlignment = Element.ALIGN_CENTER;

        PdfPCell celd59 = new PdfPCell(new Phrase("Años Aprobados", letravalor));
        celd59.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd59.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd59.HorizontalAlignment = Element.ALIGN_CENTER;

        PdfPCell celd60 = new PdfPCell(new Phrase("Títulos Obtenidos", letravalor));
        celd60.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd60.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd60.HorizontalAlignment = Element.ALIGN_CENTER;

        ///datos
        PdfPCell celd61 = new PdfPCell(new Phrase(cmbInstruccion.SelectedItem.Text, letravalor));
        celd61.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd61.HorizontalAlignment = Element.ALIGN_LEFT;

        PdfPCell celd62 = new PdfPCell(new Phrase(" ", letravalor));
        celd62.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd62.HorizontalAlignment = Element.ALIGN_LEFT;

        PdfPCell celd63 = new PdfPCell(new Phrase(" ", letravalor));
        celd63.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd63.HorizontalAlignment = Element.ALIGN_LEFT;

        PdfPCell celd64 = new PdfPCell(new Phrase(" ", letravalor));
        celd64.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd64.HorizontalAlignment = Element.ALIGN_LEFT;

        PdfPCell celd65 = new PdfPCell(new Phrase(" ", letravalor));
        celd65.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd65.HorizontalAlignment = Element.ALIGN_LEFT;

        tsolIng7.AddCell(celd56);
        tsolIng7.AddCell(celd57);
        tsolIng7.AddCell(celd58);
        tsolIng7.AddCell(celd59);
        tsolIng7.AddCell(celd60);
        tsolIng7.AddCell(celd61);
        tsolIng7.AddCell(celd62);
        tsolIng7.AddCell(celd63);
        tsolIng7.AddCell(celd64);
        tsolIng7.AddCell(celd65);

        Doc.Add(tsolIng7);

        if (ddlEsCivilSocio.SelectedValue.Trim().Equals("1") || ddlEsCivilSocio.SelectedValue.Trim().Equals("5"))
        {
            PdfPCell celd65a = new PdfPCell(new Phrase("DATOS DE CONYUGE O CONVIVIENTE (Si Aplica)", letracabs));
            celd65a.BorderColor = iTextSharp.text.BaseColor.BLUE;
            celd65a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
            celd65a.HorizontalAlignment = Element.ALIGN_CENTER;

            tcab4.AddCell(celd65a);
            Doc.Add(tcab4);

            ///cabeceras
            PdfPCell celd66 = new PdfPCell(new Phrase("Cédula de Identidad", letravalor));
            celd66.BorderColor = iTextSharp.text.BaseColor.BLUE;
            celd66.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd66.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd67 = new PdfPCell(new Phrase("Apellido Paterno", letravalor));
            celd67.BorderColor = iTextSharp.text.BaseColor.BLUE;
            celd67.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd67.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd68 = new PdfPCell(new Phrase("Apellido Materno", letravalor));
            celd68.BorderColor = iTextSharp.text.BaseColor.BLUE;
            celd68.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd68.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd69 = new PdfPCell(new Phrase("Nombres", letravalor));
            celd69.BorderColor = iTextSharp.text.BaseColor.BLUE;
            celd69.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd69.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd70 = new PdfPCell(new Phrase("Nacionalidad", letravalor));
            celd70.BorderColor = iTextSharp.text.BaseColor.BLUE;
            celd70.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd70.HorizontalAlignment = Element.ALIGN_CENTER;

            ///datos
            PdfPCell celd71 = new PdfPCell(new Phrase(txtNumeroIdConyuge.Text, letravalor));
            celd71.BorderColor = iTextSharp.text.BaseColor.BLUE;
            celd71.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd72 = new PdfPCell(new Phrase(txtApellidosConyuge.Text, letravalor));
            celd72.BorderColor = iTextSharp.text.BaseColor.BLUE;
            celd72.HorizontalAlignment = Element.ALIGN_LEFT;
            celd72.Colspan = 2;

            PdfPCell celd73 = new PdfPCell(new Phrase(txtNombresConyuge.Text, letravalor));
            celd73.BorderColor = iTextSharp.text.BaseColor.BLUE;
            celd73.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd74 = new PdfPCell(new Phrase(dtSo.Tables[12].Rows[0]["nacionalidad"].ToString(), letravalor));
            celd74.BorderColor = iTextSharp.text.BaseColor.BLUE;
            celd74.HorizontalAlignment = Element.ALIGN_LEFT;


            ///cabeceras
            PdfPCell celd75 = new PdfPCell(new Phrase("Lugar de Trabajo", letravalor));
            celd75.BorderColor = iTextSharp.text.BaseColor.BLUE;
            celd75.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd75.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd76 = new PdfPCell(new Phrase("Dirección de Trabajo", letravalor));
            celd76.BorderColor = iTextSharp.text.BaseColor.BLUE;
            celd76.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd76.HorizontalAlignment = Element.ALIGN_CENTER;
            celd76.Colspan = 2;

            PdfPCell celd77 = new PdfPCell(new Phrase("Teléfono de Trabajo", letravalor));
            celd77.BorderColor = iTextSharp.text.BaseColor.BLUE;
            celd77.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd77.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd78 = new PdfPCell(new Phrase("Correo Electrónico", letravalor));
            celd78.BorderColor = iTextSharp.text.BaseColor.BLUE;
            celd78.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd78.HorizontalAlignment = Element.ALIGN_CENTER;


            ///datos
            PdfPCell celd79 = new PdfPCell(new Phrase(txtLugarTrabajoConyuge.Text, letravalor));
            celd79.BorderColor = iTextSharp.text.BaseColor.BLUE;
            celd79.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd80 = new PdfPCell(new Phrase(dtSo.Tables[13].Rows[0]["Mcli_Calle_Prin"].ToString() + " " + dtSo.Tables[13].Rows[0]["Mcli_Numerocasa"].ToString() + " " + dtSo.Tables[13].Rows[0]["Mcli_Calle_Secu"].ToString(), letravalor));
            celd80.BorderColor = iTextSharp.text.BaseColor.BLUE;
            celd80.HorizontalAlignment = Element.ALIGN_LEFT;
            celd80.Colspan = 2;

            PdfPCell celd81 = new PdfPCell(new Phrase(dtSo.Tables[13].Rows[0]["Mcli_Telefonos"].ToString(), letravalor));
            celd81.BorderColor = iTextSharp.text.BaseColor.BLUE;
            celd81.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd82 = new PdfPCell(new Phrase(" ", letravalor));
            celd82.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd82.HorizontalAlignment = Element.ALIGN_LEFT;


            tsolIng8.AddCell(celd66);
            tsolIng8.AddCell(celd67);
            tsolIng8.AddCell(celd68);
            tsolIng8.AddCell(celd69);
            tsolIng8.AddCell(celd70);
            tsolIng8.AddCell(celd71);
            tsolIng8.AddCell(celd72);
            tsolIng8.AddCell(celd73);
            tsolIng8.AddCell(celd74);
            tsolIng8.AddCell(celd75);
            tsolIng8.AddCell(celd76);
            tsolIng8.AddCell(celd77);
            tsolIng8.AddCell(celd78);
            tsolIng8.AddCell(celd79);
            tsolIng8.AddCell(celd80);
            tsolIng8.AddCell(celd81);
            tsolIng8.AddCell(celd82);

            Doc.Add(tsolIng8);

        }


        try
        {
            if (dtSo.Tables[0].Rows[0]["mcli_cargas_fami"].ToString().Trim().Length != 0)
            {
                PdfPCell celd83 = new PdfPCell(new Phrase("DATOS DE LOS HIJOS (Si Aplica)", letracabs));
                celd83.BorderColor = iTextSharp.text.BaseColor.BLUE;
                celd83.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                celd83.HorizontalAlignment = Element.ALIGN_CENTER;

                tcab5.AddCell(celd83);
                Doc.Add(tcab5);

                //dtn.Tables[0].Rows[0]["CARGAS_FAMILIARES"].ToString()
                for (int i = 0; i < dtSo.Tables[4].Rows.Count; i++)
                {
                    ///cabeceras
                    PdfPCell celd84 = new PdfPCell(new Phrase("Cédula de Identidad", letravalor));
                    celd84.BorderColor = iTextSharp.text.BaseColor.BLUE;
                    celd84.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd84.HorizontalAlignment = Element.ALIGN_CENTER;

                    PdfPCell celd85 = new PdfPCell(new Phrase("Nombres Completos", letravalor));
                    celd85.BorderColor = iTextSharp.text.BaseColor.BLUE;
                    celd85.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd85.HorizontalAlignment = Element.ALIGN_CENTER;

                    PdfPCell celd86 = new PdfPCell(new Phrase("Lugar y Fecha Nacimiento", letravalor));
                    celd86.BorderColor = iTextSharp.text.BaseColor.BLUE;
                    celd86.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd86.HorizontalAlignment = Element.ALIGN_CENTER;

                    PdfPCell celd87 = new PdfPCell(new Phrase("Edad", letravalor));
                    celd87.BorderColor = iTextSharp.text.BaseColor.BLUE;
                    celd87.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd87.HorizontalAlignment = Element.ALIGN_CENTER;

                    PdfPCell celd88 = new PdfPCell(new Phrase("Parentesco", letravalor));
                    celd88.BorderColor = iTextSharp.text.BaseColor.BLUE;
                    celd88.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd88.HorizontalAlignment = Element.ALIGN_CENTER;

                    ///datos
                    PdfPCell celd89 = new PdfPCell(new Phrase(dtSo.Tables[4].Rows[i]["CEDULA"].ToString(), letravalor));
                    celd89.BorderColor = iTextSharp.text.BaseColor.BLUE;
                    celd89.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd90 = new PdfPCell(new Phrase(dtSo.Tables[4].Rows[i]["NOMBRES"].ToString(), letravalor));
                    celd90.BorderColor = iTextSharp.text.BaseColor.BLUE;
                    celd90.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd91 = new PdfPCell(new Phrase(dtSo.Tables[4].Rows[i]["FECHA_NACIMIENTO"].ToString(), letravalor));
                    celd91.BorderColor = iTextSharp.text.BaseColor.BLUE;
                    celd91.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd92 = new PdfPCell(new Phrase(dtSo.Tables[4].Rows[i]["EDAD"].ToString(), letravalor));
                    celd92.BorderColor = iTextSharp.text.BaseColor.BLUE;
                    celd92.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd93 = new PdfPCell(new Phrase(dtSo.Tables[4].Rows[i]["NOMBRE_PARENTESCO"].ToString(), letravalor));
                    celd93.BorderColor = iTextSharp.text.BaseColor.BLUE;
                    celd93.HorizontalAlignment = Element.ALIGN_LEFT;

                    tsolIng9.AddCell(celd84);
                    tsolIng9.AddCell(celd85);
                    tsolIng9.AddCell(celd86);
                    tsolIng9.AddCell(celd87);
                    tsolIng9.AddCell(celd88);
                    tsolIng9.AddCell(celd89);
                    tsolIng9.AddCell(celd90);
                    tsolIng9.AddCell(celd91);
                    tsolIng9.AddCell(celd92);
                    tsolIng9.AddCell(celd93);

                }

                Doc.Add(tsolIng9);

            }
        }
        catch
        {

        }

        try
        {
            if (dtSo.Tables[10].Rows.Count != 0)
            {
                PdfPCell celd94 = new PdfPCell(new Phrase("REFERENCIAS PERSONALES", letracabs));
                celd94.BorderColor = iTextSharp.text.BaseColor.BLUE;
                celd94.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                celd94.HorizontalAlignment = Element.ALIGN_CENTER;

                tcab6.AddCell(celd94);
                Doc.Add(tcab6);

                //dtn.Tables[0].Rows[0]["CARGAS_FAMILIARES"].ToString()
                for (int i = 0; i < dtSo.Tables[10].Rows.Count; i++)
                {
                    ///cabeceras
                    PdfPCell celd95 = new PdfPCell(new Phrase("Nombres Completos", letravalor));
                    celd95.BorderColor = iTextSharp.text.BaseColor.BLUE;
                    celd95.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd95.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd95.Colspan = 2;

                    PdfPCell celd96 = new PdfPCell(new Phrase("Dirección de Domicilio", letravalor));
                    celd96.BorderColor = iTextSharp.text.BaseColor.BLUE;
                    celd96.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd96.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd96.Colspan = 2;

                    PdfPCell celd97 = new PdfPCell(new Phrase("Teléfono", letravalor));
                    celd97.BorderColor = iTextSharp.text.BaseColor.BLUE;
                    celd97.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd97.HorizontalAlignment = Element.ALIGN_CENTER;


                    ///datos
                    PdfPCell celd98 = new PdfPCell(new Phrase(dtSo.Tables[10].Rows[i]["rper_nombre"].ToString(), letravalor));
                    celd98.BorderColor = iTextSharp.text.BaseColor.BLUE;
                    celd98.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd98.Colspan = 2;
                    PdfPCell celd99 = new PdfPCell(new Phrase(dtSo.Tables[10].Rows[i]["rper_direccion"].ToString(), letravalor));
                    celd99.BorderColor = iTextSharp.text.BaseColor.BLUE;
                    celd99.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd99.Colspan = 2;
                    PdfPCell celd100 = new PdfPCell(new Phrase(dtSo.Tables[10].Rows[i]["rper_telefono"].ToString(), letravalor));
                    celd100.BorderColor = iTextSharp.text.BaseColor.BLUE;
                    celd100.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd100.Colspan = 2;

                    PdfPCell celd100a = new PdfPCell(new Phrase(" ", letravalor));
                    celd100a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                    celd100a.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd100a.Colspan = 2;

                    tsolIng10.AddCell(celd95);
                    tsolIng10.AddCell(celd96);
                    tsolIng10.AddCell(celd97);
                    tsolIng10.AddCell(celd98);
                    tsolIng10.AddCell(celd99);
                    tsolIng10.AddCell(celd100);
                    tsolIng10.AddCell(celd100a);
                }

                Doc.Add(tsolIng10);

            }
        }
        catch
        {

        }


        PdfPCell celd101 = new PdfPCell(new Phrase(" ", letracabs));
        celd101.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd101.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
        celd101.HorizontalAlignment = Element.ALIGN_CENTER;
        celd101.Colspan = 2;


        PdfPCell celd102 = new PdfPCell(new Phrase(" ", letracabs));
        celd102.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celd102.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
        celd102.HorizontalAlignment = Element.ALIGN_CENTER;
        celd102.Colspan = 2;

        PdfPCell celd103 = new PdfPCell(new Phrase(" ", letracabs));
        celd103.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celd103.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
        celd103.HorizontalAlignment = Element.ALIGN_CENTER;
        celd103.Colspan = 2;

        ///flujo de información financiera
        //Doc.NewPage();

        PdfPCell cellcab6a = new PdfPCell(new Phrase("INFORMACIÓN PATRIMONIAL O DECLARACIÓN DE BIENES", letracabs));
        cellcab6a.BorderColor = iTextSharp.text.BaseColor.BLUE;
        cellcab6a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
        cellcab6a.HorizontalAlignment = Element.ALIGN_CENTER;

        tcab6a.AddCell(cellcab6a);
        Doc.Add(tcab6a);

        //Activos 
        // PdfPCell cellCod = new PdfPCell(new Phrase(" ", letraTabla)); cellCod.BorderColor = iTextSharp.text.BaseColor.WHITE; cellCod.Colspan = 1;
        PdfPCell cellDes = new PdfPCell(new Phrase(" ", letraTabla)); cellDes.BorderColor = iTextSharp.text.BaseColor.WHITE; //cellDes.Colspan = 3;
        PdfPCell cellVal = new PdfPCell(new Phrase(" ", letraTabla)); cellVal.BorderColor = iTextSharp.text.BaseColor.WHITE;
        PdfPCell cellTotA = new PdfPCell(new Paragraph("                                           TOTAL ACTIVOS    " + Convert.ToDecimal(sActivos).ToString("###,##0.00"), letravalorTot)); cellTotA.BorderColor = iTextSharp.text.BaseColor.WHITE;
        PdfPCell cellTotP = new PdfPCell(new Paragraph("                                           TOTAL PASIVOS    " + Convert.ToDecimal(sPasivos).ToString("###,##0.00"), letravalorTot)); cellTotP.BorderColor = iTextSharp.text.BaseColor.WHITE;
        PdfPCell cellTotI = new PdfPCell(new Paragraph("                                           TOTAL INGRESOS   " + Convert.ToDecimal(sIngresos).ToString("###,##0.00"), letravalorTot)); cellTotI.BorderColor = iTextSharp.text.BaseColor.WHITE;
        PdfPCell cellTotG = new PdfPCell(new Paragraph("                                           TOTAL EGRESOS    " + Convert.ToDecimal(Egresos).ToString("###,##0.00"), letravalorTot)); cellTotG.BorderColor = iTextSharp.text.BaseColor.WHITE;

        //PATRIMONIO
        PdfPCell cellPat = new PdfPCell(new Paragraph("PATRIMONIO (Activos - Pasivos)  " + "$ " + Convert.ToDecimal(sPatrimonio).ToString("###,##0.00"), letravalorPat)); cellPat.BorderColor = iTextSharp.text.BaseColor.WHITE;
        PdfPCell cellPasPat = new PdfPCell(new Paragraph(" TOTAL PASIVO + PATRIMONIO " + "$ " + Convert.ToDecimal(sPasivoPatrimonio).ToString("###,##0.00"), letravalorPat)); cellPasPat.BorderColor = iTextSharp.text.BaseColor.WHITE;

        //INGRESOS-EGRESOS
        PdfPCell cellIngEgr = new PdfPCell(new Paragraph("TOTAL INGRESOS - EGRESOS  " + "$ " + Convert.ToDecimal(sIngresosEgresos).ToString("###,##0.00"), letravalorPat)); cellIngEgr.BorderColor = iTextSharp.text.BaseColor.WHITE;

        //ACTIVO
        //tfinf.AddCell(cellCod);
        tfinf.AddCell(cellDes);
        tfinf.AddCell(cellVal);
        //PASIVO
        //tfinf1.AddCell(cellCod);
        tfinf1.AddCell(cellDes);
        tfinf1.AddCell(cellVal);
        //INGRESO
        //tfinf2.AddCell(cellCod);
        tfinf2.AddCell(cellDes);
        tfinf2.AddCell(cellVal);
        //GASTOS
        // tfinf3.AddCell(cellCod);
        tfinf3.AddCell(cellDes);
        tfinf3.AddCell(cellVal);

        //ACTIVOS
        foreach (DataRow fila in dtFluFin.Tables[0].Rows)
        {
            //tfinf.AddCell(new PdfPCell(new Paragraph(fila[0].ToString(), letravalor))); 
            tfinf.AddCell(new PdfPCell(new Paragraph(fila[1].ToString(), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
            tfinf.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;

        }
        //PASIVOS 
        foreach (DataRow fila in dtFluFin.Tables[1].Rows)
        {
            //tfinf1.AddCell(new PdfPCell(new Paragraph(fila[0].ToString(), letravalor)));
            tfinf1.AddCell(new PdfPCell(new Paragraph(fila[1].ToString(), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
            tfinf1.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;

        }
        //INGRESOS
        foreach (DataRow fila in dtFluFin.Tables[2].Rows)
        {
            //tfinf2.AddCell(new PdfPCell(new Paragraph(fila[0].ToString(), letravalor)));
            tfinf2.AddCell(new PdfPCell(new Paragraph(fila[1].ToString(), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
            tfinf2.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
        }
        //GASTOS
        foreach (DataRow fila in dtFluFin.Tables[3].Rows)
        {
            //tfinf3.AddCell(new PdfPCell(new Paragraph(fila[0].ToString(), letravalor)));
            tfinf3.AddCell(new PdfPCell(new Paragraph(fila[1].ToString(), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
            tfinf3.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
        }

        tfinf8.AddCell(cellTotA);
        tfinf8.AddCell(cellTotP);
        tfinf9.AddCell(cellTotI);
        tfinf9.AddCell(cellTotG);


        PdfPCell cell = new PdfPCell(new Phrase("ACTIVO", letraTabla));
        PdfPCell cell1 = new PdfPCell(new Phrase("PASIVO", letraTabla));

        PdfPCell cell2 = new PdfPCell(new Phrase("INGRESOS", letraTabla));
        PdfPCell cell3 = new PdfPCell(new Phrase("EGRESOS", letraTabla));

        cell.BorderColor = iTextSharp.text.BaseColor.WHITE;
        cell1.BorderColor = iTextSharp.text.BaseColor.WHITE;
        cell2.BorderColor = iTextSharp.text.BaseColor.WHITE;
        cell3.BorderColor = iTextSharp.text.BaseColor.WHITE;

        tfinf6.AddCell(cell);
        tfinf6.AddCell(cell1);
        tfinf7.AddCell(cell2);
        tfinf7.AddCell(cell3);
        tfinf4.AddCell(cellPat).HorizontalAlignment = Element.ALIGN_RIGHT;
        tfinf4.AddCell(cellPasPat).HorizontalAlignment = Element.ALIGN_RIGHT;
        tfinf4a.AddCell(cellIngEgr).HorizontalAlignment = Element.ALIGN_RIGHT;


        PdfPCell celda = new PdfPCell((tfinf));
        celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celda.HorizontalAlignment = Element.ALIGN_LEFT;
        tfinf6.AddCell(celda);

        PdfPCell celda1 = new PdfPCell((tfinf1));
        celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celda1.HorizontalAlignment = Element.ALIGN_RIGHT;
        tfinf6.AddCell(celda1);

        PdfPCell celda2 = new PdfPCell((tfinf2));
        celda2.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celda2.HorizontalAlignment = Element.ALIGN_LEFT;
        tfinf7.AddCell(celda2);

        PdfPCell celda3 = new PdfPCell((tfinf3));
        celda3.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celda3.HorizontalAlignment = Element.ALIGN_RIGHT;
        tfinf7.AddCell(celda3);

        Doc.Add(tfinf6); Doc.Add(tfinf8); Doc.Add(tfinf4); Doc.Add(tfinf7); Doc.Add(tfinf9); Doc.Add(tfinf4a);

        ///

        PdfPCell celd104 = new PdfPCell(new Phrase("DECLARACIÓN Y AUTORIZACIÓN", letracabs));
        celd104.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd104.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
        celd104.HorizontalAlignment = Element.ALIGN_CENTER;
        celd104.Colspan = 2;

        //  tcab7.AddCell(celd101);
        //  tcab7.AddCell(celd102);
        //   tcab7.AddCell(celd103);
        tcab7.AddCell(celd104);
        Doc.Add(tcab7);

        PdfPCell celd105 = new PdfPCell(new Phrase("\n\nYo, " + txtApellidoPat.Text + " " + txtApellidoMat.Text + " " + txtNombres.Text
        + " con número de identidad " + txtNumeroId.Text + " declaro bajo juramento que los datos suministrados en este formulario"
        + " son verídicos y correctos; por tanto autorizo a la Cooperativa CREA. Ltda. a realizar cualquier tipo de investigación"
        + " o verficación de los mismos, y en caso de existir errores o inconsistencias me comprometo a justificar documentadamente"
        + " dicha información.\n\n\n"
        + "Conozco y acepto que es mi obligación, durante la vigencia de mi relación laboral"
        + " con la compañia, actualizar anualmente mis datos personales; asi como comunicar y documentar de manera inmediata al Proceso"
        + " de Talento Humano, cualquier cambio en la información que hubiere proporcionado.\n\n"
        + "Además, declaro libre y voluntariamente, que no tengo vínculos con narcotráfico, lavado"
        + " de activos, finaciamiento al terrorismo u otro tipo de actividades ilícitas tipificadas en la LEY DE PREVENCIÓN, DETECCIÓN Y"
        + " ERRADICACIÓN DEL DELITO DE LAVADO DE ACTIVOS Y FINANCIAMIENTO DE DELITOS.\n\n\n"
        + "                                                                           __________________________________________\n\n"
        + "                                                                                        " + txtApellidoPat.Text + " " + txtApellidoMat.Text + " " + txtNombres.Text + "\n", letraFirmas));
        celd105.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd105.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celd105.Colspan = 3;

        tsolIng.AddCell(celd105);
        Doc.Add(tsolIng);

        PdfPCell celd106 = new PdfPCell(new Phrase("PARA USO EXCLUSIVO DE DEL PERSONAL DEL PROCESO DE TALENTO HUMANO QUE VERIFICO LA INFORMACIÓN", letracabs));
        celd106.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd106.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
        celd106.HorizontalAlignment = Element.ALIGN_CENTER;
        celd106.Colspan = 2;

        tcab8.AddCell(celd106);
        Doc.Add(tcab8);

        ///cabeceras
        PdfPCell celd107 = new PdfPCell(new Phrase("Nombres y Apellidos Completos", letravalor));
        celd107.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd107.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd107.HorizontalAlignment = Element.ALIGN_CENTER;
        celd107.Colspan = 2;

        PdfPCell celd108 = new PdfPCell(new Phrase("Firma", letravalor));
        celd108.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd108.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd108.HorizontalAlignment = Element.ALIGN_CENTER;
        celd108.Colspan = 2;

        PdfPCell celd109 = new PdfPCell(new Phrase("Fecha Verificación", letravalor));
        celd109.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd109.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd109.HorizontalAlignment = Element.ALIGN_CENTER;


        ///datos
        PdfPCell celd110 = new PdfPCell(new Phrase(txtApellidoPat.Text + " " + txtApellidoMat.Text + " " + txtNombres.Text, letravalor));
        celd110.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd110.HorizontalAlignment = Element.ALIGN_LEFT;
        celd110.Colspan = 2;

        PdfPCell celd111 = new PdfPCell(new Phrase("  ", letravalor));
        celd111.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd111.HorizontalAlignment = Element.ALIGN_LEFT;
        celd111.Colspan = 2;

        PdfPCell celd112 = new PdfPCell(new Phrase(DateTime.Now.ToString("dddd, dd MMMM/yyyy HH:mm:ss zzz "), letravalor));
        celd112.BorderColor = iTextSharp.text.BaseColor.BLUE;
        celd112.HorizontalAlignment = Element.ALIGN_LEFT;


        tsolIng11.AddCell(celd107);
        tsolIng11.AddCell(celd108);
        tsolIng11.AddCell(celd109);
        tsolIng11.AddCell(celd110);
        tsolIng11.AddCell(celd111);
        tsolIng11.AddCell(celd112);
        Doc.Add(tsolIng11);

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

    protected void ddlTipoIDRepre1_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoIDRep1.Text = ddlTipoIDRepre1.SelectedValue;
    }

    protected void ddlTipoIDRepre2_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoIDRepre2.Text = ddlTipoIDRepre2.SelectedValue;
    }

    protected void btnDocumentos_Click(object sender, EventArgs e)
    {
        if (txtCodigoSocio.Text.Length != 0)
        {
            string sActiva = "A";
            IframeDOCUFIN.Attributes["src"] = "Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + txtCodigoSocio.Text + "&NUMERO_OPERACION=" + txtCodigoSocio.Text + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + "0";
            ModalPopupExtender_DOCUFIN.Show();
        }
        else
        {
            OKMessageBox1.ShowMessage("No se puede cargar la documentación porque no existe el código del socio.");
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("informaciosocio.aspx");
    }

    protected void ddlClasePersona_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtClasePersona.Text = ddlClasePersona.SelectedValue;
    }

    protected void btnBuscarSocio_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoSocioPopupIngre.aspx?tipo=1");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();

    }

    protected void btnBuscaLugarNaci_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=hidCodL&nombre=hidNomL");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('GAR')";
        ModalPopupExtender1.Show();
    }

    protected void btnBuscaParroquia_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=hidCodLP&nombre=hidNomLP");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('PARR')";
        ModalPopupExtender1.Show();
    }

    protected void btnBuscarLugCony_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=hidCodLConyu&nombre=hidNomLConyu");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('CONY')";
        ModalPopupExtender1.Show();
    }

    protected void btnBusConyParroquia_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=hidCodLPConyu&nombre=hidNomLPConyu");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('PARRCONY')";
        ModalPopupExtender1.Show();
    }

    protected void btnBuscaSocioVin_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoSocioPopupIngre.aspx?tipo=1");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayvin()";
        ModalPopupExtender1.OnCancelScript = "Cancelarvin()";
        ModalPopupExtender1.Show();
    }

    protected void btnImprimrSolicitud_Click(object sender, EventArgs e)
    {
        //ImprimeSolicitud();
    }

    /*****PENDIENTE SE DEBE CREAR UN PROCEDIMIENTO PARA SACAR LA INFORMACION DEL SOCIO*/
    /*
    private void ImprimeSolicitud()
    {
        try
        {
            r2d2 r = new r2d2();

            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\SolIng_" + sIP + ".pdf";

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt, dtn, dtj, dti, dtc, dtb, dtgen, dtFluFin, dtfirmas;

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            iTextSharp.text.Document Doc = new iTextSharp.text.Document();

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();
            Doc.Open();

            //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)
            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD);
            Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
            Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
            Font letraTitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.NORMAL);
            Font letracabs = FontFactory.GetFont(FontFactory.COURIER, 8, Font.ITALIC, BaseColor.WHITE);


            PdfPTable tTitulo = new PdfPTable(1);
            tTitulo.WidthPercentage = 100;
            tTitulo.TotalWidth = page.Width - 90;
            tTitulo.LockedWidth = true;
            tTitulo.HorizontalAlignment = 0;
            float[] widthstTitulo = new float[] { .5f };
            tTitulo.SetWidths(widthstTitulo);
            tTitulo.SpacingBefore = 50f;

            PdfPTable tcab1 = new PdfPTable(2);
            tcab1.WidthPercentage = 100;
            tcab1.TotalWidth = page.Width - 90;
            tcab1.LockedWidth = true;
            tcab1.HorizontalAlignment = 0;
            float[] widthstcab1 = new float[] { .5f, .1f };
            tcab1.SetWidths(widthstcab1);


            PdfPTable tcab2 = new PdfPTable(2);
            tcab2.WidthPercentage = 100;
            tcab2.TotalWidth = page.Width - 90;
            tcab2.HorizontalAlignment = 0;
            tcab2.LockedWidth = true;
            float[] widthstcab2 = new float[] { .5f, .1f };
            tcab2.SetWidths(widthstcab2);


            PdfPTable tcab3 = new PdfPTable(2);
            tcab3.WidthPercentage = 100;
            tcab3.TotalWidth = page.Width - 90;
            tcab3.HorizontalAlignment = 0;
            tcab3.LockedWidth = true;
            float[] widthstcab3 = new float[] { .5f, .1f };
            tcab3.SetWidths(widthstcab3);

            PdfPTable tcab4 = new PdfPTable(2);
            tcab4.WidthPercentage = 100;
            tcab4.TotalWidth = page.Width - 90;
            tcab4.HorizontalAlignment = 0;
            tcab4.LockedWidth = true;
            float[] widthstcab4 = new float[] { .5f, .1f };
            tcab4.SetWidths(widthstcab4);

            PdfPTable tcab5 = new PdfPTable(2);
            tcab5.WidthPercentage = 100;
            tcab5.TotalWidth = page.Width - 90;
            tcab5.HorizontalAlignment = 0;
            tcab5.LockedWidth = true;
            float[] widthstcab5 = new float[] { .5f, .1f };
            tcab5.SetWidths(widthstcab5);

            PdfPTable tcab6 = new PdfPTable(2);
            tcab6.WidthPercentage = 100;
            tcab6.TotalWidth = page.Width - 90;
            tcab6.HorizontalAlignment = 0;
            tcab6.LockedWidth = true;
            float[] widthstcab6 = new float[] { .5f, .1f };
            tcab6.SetWidths(widthstcab6);

            PdfPTable tcab7 = new PdfPTable(2);
            tcab7.WidthPercentage = 100;
            tcab7.TotalWidth = page.Width - 90;
            tcab7.HorizontalAlignment = 0;
            tcab7.LockedWidth = true;
            float[] widthstcab7 = new float[] { .5f, .1f };
            tcab7.SetWidths(widthstcab7);

            PdfPTable tcab8 = new PdfPTable(2);
            tcab8.WidthPercentage = 100;
            tcab8.TotalWidth = page.Width - 90;
            tcab8.HorizontalAlignment = 0;
            tcab8.LockedWidth = true;
            float[] widthstcab8 = new float[] { .5f, .1f };
            tcab8.SetWidths(widthstcab8);

            PdfPTable tcab9 = new PdfPTable(2);
            tcab9.WidthPercentage = 100;
            tcab9.TotalWidth = page.Width - 90;
            tcab9.HorizontalAlignment = 0;
            tcab9.LockedWidth = true;
            float[] widthstcab9 = new float[] { .5f, .1f };
            tcab9.SetWidths(widthstcab9);

            PdfPTable tcab10 = new PdfPTable(2);
            tcab10.WidthPercentage = 100;
            tcab10.TotalWidth = page.Width - 90;
            tcab10.HorizontalAlignment = 0;
            tcab10.LockedWidth = true;
            float[] widthstcab10 = new float[] { .5f, .1f };
            tcab10.SetWidths(widthstcab10);

            PdfPTable tcab11 = new PdfPTable(2);
            tcab11.WidthPercentage = 100;
            tcab11.TotalWidth = page.Width - 90;
            tcab11.HorizontalAlignment = 0;
            tcab11.LockedWidth = true;
            float[] widthstcab11 = new float[] { .5f, .1f };
            tcab11.SetWidths(widthstcab11);

            PdfPTable tcab12 = new PdfPTable(2);
            tcab12.WidthPercentage = 100;
            tcab12.TotalWidth = page.Width - 90;
            tcab12.HorizontalAlignment = 0;
            tcab12.LockedWidth = true;
            float[] widthstcab12 = new float[] { .5f, .1f };
            tcab12.SetWidths(widthstcab12);

            PdfPTable tcab13 = new PdfPTable(2);
            tcab13.WidthPercentage = 100;
            tcab13.TotalWidth = page.Width - 90;
            tcab13.HorizontalAlignment = 0;
            tcab13.LockedWidth = true;
            float[] widthstcab13 = new float[] { .5f, .1f };
            tcab13.SetWidths(widthstcab13);

            PdfPTable tcab14 = new PdfPTable(2);
            tcab14.WidthPercentage = 100;
            tcab14.TotalWidth = page.Width - 90;
            tcab14.HorizontalAlignment = 0;
            tcab14.LockedWidth = true;
            float[] widthstcab14 = new float[] { .5f, .1f };
            tcab14.SetWidths(widthstcab14);

            PdfPTable tsolIng = new PdfPTable(3);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tsolIng.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tsolIng.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
            // tsolIng.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tsolIng.HorizontalAlignment = 0;
            float[] widthstsolIng = new float[] { .1f, .2f, .3f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tsolIng.SetWidths(widthstsolIng);                            //Agregamos los anchos a nuestra tabla

            PdfPTable tsolIng1 = new PdfPTable(2);
            tsolIng1.WidthPercentage = 100;
            tsolIng1.TotalWidth = page.Width - 90;
            tsolIng1.HorizontalAlignment = 0;
            float[] widthstsolIng1 = new float[] { .3f, .5f };
            tsolIng1.SetWidths(widthstsolIng1);
            //tsolIng1.SpacingBefore = 10f;

            PdfPTable tsolIng2 = new PdfPTable(2);
            tsolIng2.WidthPercentage = 100;
            tsolIng2.TotalWidth = page.Width - 90;
            tsolIng2.HorizontalAlignment = 0;
            float[] widthstsolIng2 = new float[] { .3f, .5f };
            tsolIng2.SetWidths(widthstsolIng2);
            tsolIng2.SpacingAfter = 10f;

            PdfPTable tsolIng3 = new PdfPTable(2);
            tsolIng3.WidthPercentage = 100;
            tsolIng3.TotalWidth = page.Width - 90;
            tsolIng3.HorizontalAlignment = 0;
            float[] widthstsolIng3 = new float[] { .3f, .5f };
            tsolIng3.SetWidths(widthstsolIng3);

            PdfPTable tsolIng4 = new PdfPTable(2);
            tsolIng4.WidthPercentage = 100;
            tsolIng4.TotalWidth = page.Width - 90;
            tsolIng4.HorizontalAlignment = 0;
            float[] widthstsolIng4 = new float[] { .3f, .5f };
            tsolIng4.SetWidths(widthstsolIng4);

            PdfPTable tsolIng5a = new PdfPTable(2);
            tsolIng5a.WidthPercentage = 100;
            tsolIng5a.TotalWidth = page.Width - 90;
            tsolIng5a.HorizontalAlignment = 0;
            float[] widthstsolIng5a = new float[] { .3f, .5f };
            tsolIng5a.SetWidths(widthstsolIng5a);

            PdfPTable tsolIng5b = new PdfPTable(2);
            tsolIng5b.WidthPercentage = 100;
            tsolIng5b.TotalWidth = page.Width - 90;
            tsolIng5b.HorizontalAlignment = 0;
            float[] widthstsolIng5b = new float[] { .3f, .5f };
            tsolIng5b.SetWidths(widthstsolIng5b);

            PdfPTable tsolIng5c = new PdfPTable(2);
            tsolIng5c.WidthPercentage = 100;
            tsolIng5c.TotalWidth = page.Width - 90;
            tsolIng5c.HorizontalAlignment = 0;
            float[] widthstsolIng5c = new float[] { .3f, .5f };
            tsolIng5c.SetWidths(widthstsolIng5c);

            PdfPTable tsolIng5d = new PdfPTable(2);
            tsolIng5d.WidthPercentage = 100;
            tsolIng5d.TotalWidth = page.Width - 90;
            tsolIng5d.HorizontalAlignment = 0;
            float[] widthstsolIng5d = new float[] { .3f, .5f };
            tsolIng5d.SetWidths(widthstsolIng5d);

            PdfPTable tsolIng5e = new PdfPTable(2);
            tsolIng5e.WidthPercentage = 100;
            tsolIng5e.TotalWidth = page.Width - 90;
            tsolIng5e.HorizontalAlignment = 0;
            float[] widthstsolIng5e = new float[] { .3f, .5f };
            tsolIng5e.SetWidths(widthstsolIng5e);

            PdfPTable tsolIng5f = new PdfPTable(2);
            tsolIng5f.WidthPercentage = 100;
            tsolIng5f.TotalWidth = page.Width - 90;
            tsolIng5f.HorizontalAlignment = 0;
            float[] widthstsolIng5f = new float[] { .3f, .5f };
            tsolIng5f.SetWidths(widthstsolIng5f);

            PdfPTable tsolIng5g = new PdfPTable(2);
            tsolIng5g.WidthPercentage = 100;
            tsolIng5g.TotalWidth = page.Width - 90;
            tsolIng5g.HorizontalAlignment = 0;
            float[] widthstsolIng5g = new float[] { .3f, .5f };
            tsolIng5g.SetWidths(widthstsolIng5g);

            PdfPTable tsolIng5h = new PdfPTable(2);
            tsolIng5h.WidthPercentage = 100;
            tsolIng5h.TotalWidth = page.Width - 90;
            tsolIng5h.HorizontalAlignment = 0;
            float[] widthstsolIng5h = new float[] { .3f, .5f };
            tsolIng5h.SetWidths(widthstsolIng5h);

            PdfPTable tsolIng5i = new PdfPTable(2);
            tsolIng5i.WidthPercentage = 100;
            tsolIng5i.TotalWidth = page.Width - 90;
            tsolIng5i.HorizontalAlignment = 0;
            float[] widthstsolIng5i = new float[] { .5f, .5f };
            tsolIng5i.SetWidths(widthstsolIng5i);

            PdfPTable tsolIng5j = new PdfPTable(2);
            tsolIng5j.WidthPercentage = 100;
            tsolIng5j.TotalWidth = page.Width - 90;
            tsolIng5j.HorizontalAlignment = 0;
            float[] widthstsolIng5j = new float[] { .3f, .5f };
            tsolIng5j.SetWidths(widthstsolIng5j);

            PdfPTable tsolIng5 = new PdfPTable(6);
            tsolIng5.WidthPercentage = 100;
            tsolIng5.HorizontalAlignment = 0;
            float[] widthstsolIng5 = new float[] { .04f, .04f, .03f, .03f, .03f, .02f };
            tsolIng5.SetWidths(widthstsolIng5);

            PdfPTable tsolIng6 = new PdfPTable(6);
            tsolIng6.WidthPercentage = 100;
            tsolIng6.HorizontalAlignment = 0;
            float[] widthstsolIng6 = new float[] { .04f, .04f, .03f, .03f, .03f, .02f };
            tsolIng6.SetWidths(widthstsolIng6);

            PdfPTable tbenefi = new PdfPTable(3);
            tbenefi.WidthPercentage = 100;
            tbenefi.HorizontalAlignment = 0;
            float[] widthstbenefi = new float[] { .04f, .04f, .03f };
            tbenefi.SetWidths(widthstbenefi);



            ////---------------Tablas Flujo de Informacion Socios----------------////

            PdfPTable tfinf = new PdfPTable(2);
            tfinf.WidthPercentage = 20;
            tfinf.HorizontalAlignment = 0;
            float[] widths = new float[] { .3f, .1f };
            tfinf.SetWidths(widths);
            //tfinf.SpacingBefore = 20f;
            //tfinf.SpacingAfter = 30f;

            PdfPTable tfinf1 = new PdfPTable(2);
            tfinf1.WidthPercentage = 20;
            tfinf1.HorizontalAlignment = 1;
            float[] widths1 = new float[] { .3f, .1f };
            tfinf1.SetWidths(widths1);

            PdfPTable tfinf2 = new PdfPTable(2);
            tfinf2.WidthPercentage = 100;
            tfinf2.TotalWidth = page.Width - 20;
            tfinf2.HorizontalAlignment = 0;
            float[] widths2 = new float[] { .3f, .1f };
            tfinf2.SetWidths(widths2);

            PdfPTable tfinf3 = new PdfPTable(2);
            tfinf3.WidthPercentage = 100;
            tfinf3.TotalWidth = page.Width - 20;
            //tfinf3.LockedWidth = true;
            tfinf3.HorizontalAlignment = 1;
            float[] widths3 = new float[] { .3f, .1f };
            tfinf3.SetWidths(widths3);

            PdfPTable tfinf4 = new PdfPTable(1);
            tfinf4.WidthPercentage = 100;
            tfinf4.TotalWidth = page.Width - 330;
            //tfinf3.LockedWidth = true;
            tfinf4.HorizontalAlignment = 1;
            float[] widths4 = new float[] { .2f };
            tfinf4.SetWidths(widths4);
            tfinf4.SpacingAfter = 20f;


            PdfPTable tfinf4a = new PdfPTable(1);
            tfinf4a.WidthPercentage = 100;
            tfinf4a.TotalWidth = page.Width - 330;
            //tfinf3.LockedWidth = true;
            tfinf4a.HorizontalAlignment = 1;
            float[] widths4a = new float[] { .2f };
            tfinf4a.SetWidths(widths4a);
            tfinf4a.SpacingAfter = 20f;

            PdfPTable tfinf6 = new PdfPTable(2);
            tfinf6.WidthPercentage = 100;
            tfinf6.TotalWidth = page.Width - 90;
            tfinf6.HorizontalAlignment = 0;
            float[] widths6 = new float[] { .3f, .3f };
            tfinf6.SetWidths(widths6);
            //tfinf6.SpacingAfter = 20f;


            PdfPTable tfinf7 = new PdfPTable(2);
            tfinf7.WidthPercentage = 100;
            tfinf7.TotalWidth = page.Width - 90;
            tfinf7.HorizontalAlignment = 0;
            float[] widths7 = new float[] { .3f, .3f };
            tfinf7.SetWidths(widths7);
            //tfinf7.SpacingBefore = 40f;
            //tfinf7.SpacingAfter = 20f;


            PdfPTable tfinf8 = new PdfPTable(2);
            tfinf8.WidthPercentage = 100;
            tfinf8.TotalWidth = page.Width - 90;
            tfinf8.HorizontalAlignment = 2;
            float[] widths8 = new float[] { .3f, .3f };
            tfinf8.SetWidths(widths8);
            tfinf8.SpacingAfter = 20f;

            PdfPTable tfinf9 = new PdfPTable(2);
            tfinf9.WidthPercentage = 100;
            tfinf9.TotalWidth = page.Width - 90;
            tfinf9.HorizontalAlignment = 2;
            float[] widths9 = new float[] { .3f, .3f };
            tfinf9.SetWidths(widths9);
            tfinf9.SpacingAfter = 20f;


            ////----------------------------------------------------------------////

            sError = "";

            string sActivos, sPasivos, sPatrimonio, sIngresos, Egresos;
            string Mensaje;

            DataSet dtSo = (new clsInformacion(objGen)).CargarDatosP_RECUPERA_SOCIOS(txtCodigoSocio.Text, objUse.SCodigoEmp, out Mensaje, out sError);

            dt = (new clsInformacion(objGen)).p_obtiene_socios_gen(txtCodigoSocio.Text, objUse.SCodigoEmp, out sError);

            dtn = (new clsInformacion(objGen)).p_bsolingre_natural(txtCodigoSocio.Text, objUse.SCodigoEmp, out sError);

            dtj = (new clsInformacion(objGen)).p_bsolingre_juridica(objUse.SCodigoEmp, txtCodigoSocio.Text, out sError);

            dti = (new clsInformacion(objGen)).p_obtiene_ref_personales(txtCodigoSocio.Text, objUse.SCodigoEmp, out sError);

            dtc = (new clsInformacion(objGen)).p_obtiene_ref_comerciales(txtCodigoSocio.Text, objUse.SCodigoEmp, out sError);

            dtb = (new clsInformacion(objGen)).p_obtiene_ref_bancarias(txtCodigoSocio.Text, objUse.SCodigoEmp, out sError);

            dtgen = (new clsInformacion(objGen)).p_bsolingre(txtCodigoSocio.Text, objUse.SCodigoEmp, out sError);

            dtFluFin = (new clsInformacion(objGen)).p_FlujoInfoFin(objUse.SCodigoEmp, txtCodigoSocio.Text, out sActivos, out sPasivos,
                                                                    out sPatrimonio, out sIngresos, out Egresos, out sError);



            decimal sPasivoPatrimonio = Convert.ToDecimal(sPasivos) + Convert.ToDecimal(sPatrimonio);
            decimal sIngresosEgresos = Convert.ToDecimal(sIngresos) - Convert.ToDecimal(Egresos);

            DataSet dtipc = ((new clsInformacion(objGen)).CargarDatosSql("select tipo_firm_codigo, cuen_numero_cuenta, "
                                                                        + "(select tipo_firm_descripcion from cred_tipos_firmantes "
                                                                        + "where tipo_firm_codigo=cs.tipo_firm_codigo) as tipo_cuenta "
                                                                        + "from capta_cuentas_socios cs "
                                                                        + "where cs.codigo_socio=" + txtCodigoSocio.Text
                                                                        + " and codigo_producto=1 and rownum=1", out sError));

            if (dtipc.Tables[0].Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("El socio aun no tiene Cuentas Asignadas  ", "Informacion");
                return;
            }


            DataSet dtfirmante = ((new clsInformacion(objGen)).CargarDatosSql("select firm_numero_id, "
                                                                            + "firm_apellido_pat||' '||firm_apellido_mat||' '||firm_nombres as firmante "
                                                                            + "FROM capta_firmantes "
                                                                            + "where cuen_numero_cuenta=" + dtipc.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString(), out sError));


            DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad from sifv_sucursales WHERE codigo_sucursal =" + objUse.SCodSuc, out sError));
            string sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString();

            if (txtTipoPersona.Text.Trim().Equals("1"))
            {
                DataSet d2 = ((new clsInformacion(objGen)).CargarDatosSql("select descripcion from socios_lugares WHERE codigo =" + dtn.Tables[0].Rows[0]["SING_LUGNACI"].ToString(), out sError));
                sLugarnacimiento = d2.Tables[0].Rows[0]["descripcion"].ToString();

                DataSet d3 = ((new clsInformacion(objGen)).CargarDatosSql("select descripcion from socios_profesiones WHERE codigo_profesion =" + dtn.Tables[0].Rows[0]["CODIGO_PROFESION"].ToString(), out sError));
                sProfesion = d3.Tables[0].Rows[0]["descripcion"].ToString();
            }

            string sExpoPolitica = "";

            if (dtSo.Tables[0].Rows.Count != 0)
            {
                if (dtSo.Tables[0].Rows[0]["EXPO_POLITICA"].ToString().Equals("S"))
                {
                    sExpoPolitica = "SI";
                }
                if (dtSo.Tables[0].Rows[0]["EXPO_POLITICA"].ToString().Equals("N"))
                {
                    sExpoPolitica = "NO";
                }

            }


            ///// TIPO PERSONA /////
            if (txtTipoPersona.Text.Trim().Equals("1"))
            {
                sTipoPersona = "PERSONA NATURAL";
            }
            if (txtTipoPersona.Text.Trim().Equals("2"))
            {
                sTipoPersona = "PERSONA JURÍDICA";
            }
            if (txtTipoPersona.Text.Trim().Equals("3"))
            {
                sTipoPersona = "PATRONO";
            }

            ///// TIPO DE IDENTIFICACION /////
            if (dt.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Trim().Equals("C"))
            {
                sTipoIdentificacion = "CÉDULA";
            }
            if (dt.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Trim().Equals("P"))
            {
                sTipoIdentificacion = "PASAPORTE";
            }
            if (dt.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Trim().Equals("R"))
            {
                sTipoIdentificacion = "RUC";
            }

            ////// ESTADO CIVIL /////

            if (txtTipoPersona.Text.Trim().Equals("1"))
            {
                if (dtn.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Trim().Equals("1"))
                {
                    sEstadoCivil = "CASADO(A)";
                }
                else
                    if (dtn.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Trim().Equals("2"))
                {
                    sEstadoCivil = "SOLTERO(A)";
                }
                else
                        if (dtn.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Trim().Equals("4"))
                {
                    sEstadoCivil = "VIUDO(A)";
                }
                else
                            if (dtn.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Trim().Equals("3"))
                {
                    sEstadoCivil = "DIVORCIADO(A)";
                }
                else
                                if (dtn.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Trim().Equals("5"))
                {
                    sEstadoCivil = "UNIÓN LIBRE";
                }

                ///// GENERO /////

                if (dtn.Tables[0].Rows[0]["SING_SEXO"].ToString().Trim().Equals("M"))
                {
                    sGenero = "MASCULINO";
                }
                else
                {
                    sGenero = "FEMENINO";
                }
            }

            if (txtTipoPersona.Text.Trim().Equals("1"))
            {
                PdfPCell celltit = new PdfPCell(new Phrase("SOLICITUD DE INGRESO/CONOZCA A SU SOCIO\n"
                + "PERSONA NATURAL\n\n"
                //+ "Yo, " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + " con cédula de identidad Nro. " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString()
                //+ " voluntariamente solicito el ingreso como Socio de la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + ".\n\n"
                , letraTitulos));
                celltit.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celltit.HorizontalAlignment = Element.ALIGN_LEFT;
                tTitulo.AddCell(celltit);

                PdfPCell cellcab1 = new PdfPCell(new Phrase("INFORMACIÓN DEL SOLICITANTE ", letraTabla));
                cellcab1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cellcab1.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab1.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(cellcab1);
                tcab1.SpacingAfter = 10f;

                PdfPCell cellcab1a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                cellcab1a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                cellcab1a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                cellcab1a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(cellcab1a);

                Doc.Add(tTitulo);
                Doc.Add(tcab1);
            }
            else
            {
                PdfPCell celltit = new PdfPCell(new Phrase("SOLICITUD DE INGRESO/CONOZCA A SU SOCIO\n"
                + "PERSONA JURÍDICA\n\n"
                //+ "Yo, " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + " con cédula de identidad Nro. " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString()
                //+ " voluntariamente solicito el ingreso como Socio de la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + ".\n\n"
                , letraTitulos));
                celltit.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celltit.HorizontalAlignment = Element.ALIGN_LEFT;
                tTitulo.AddCell(celltit);
                //                Doc.Add(tTitulo);

                PdfPCell cellcab1 = new PdfPCell(new Phrase("INFORMACIÓN DE LA EMPRESA ", letraTabla));
                cellcab1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cellcab1.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab1.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(cellcab1);
                tcab1.SpacingAfter = 10f;

                PdfPCell cellcab1a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                cellcab1a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                cellcab1a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                cellcab1a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(cellcab1a);

                Doc.Add(tTitulo);
                Doc.Add(tcab1);

            }

            if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("1") || dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("3"))
            {
                PdfPCell celd0 = new PdfPCell(new Phrase("Código de Socio", letravalor));
                celd0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd0.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd0a = new PdfPCell(new Phrase("  : " + txtCodigoSocio.Text, letraTitulos));
                celd0a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd0a.HorizontalAlignment = Element.ALIGN_LEFT;


                PdfPCell celd4 = new PdfPCell(new Phrase("Nombres Completos", letravalor));
                celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd4a = new PdfPCell(new Phrase("  : " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString(), letravalor));
                celd4a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4a.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd5 = new PdfPCell(new Phrase("Nro. Cédula", letravalor));
                celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd5a = new PdfPCell(new Phrase("  : " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString(), letravalor));
                celd5a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5a.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd6 = new PdfPCell(new Phrase("Tipo identificación", letravalor));
                celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                celd6.Colspan = 1;

                PdfPCell celd6a = new PdfPCell(new Phrase("  : " + sTipoIdentificacion, letravalor));
                celd6a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd6a.HorizontalAlignment = Element.ALIGN_LEFT;


                PdfPCell celd7 = new PdfPCell(new Phrase("Lugar y Fecha de Nacimiento", letravalor));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                celd7.Colspan = 1;

                PdfPCell celd7a = new PdfPCell(new Phrase("  : " + sLugarnacimiento + " " + Convert.ToDateTime(dtn.Tables[0].Rows[0]["SING_FECNACI"].ToString()).ToLongDateString(), letravalor));
                celd7a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7a.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd7a.Colspan = 2;

                PdfPCell celd8 = new PdfPCell(new Phrase("Nacionalidad", letravalor));
                celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                // celd8.Colspan = 2;

                PdfPCell celd8a = new PdfPCell(new Phrase("  : " + dtn.Tables[0].Rows[0]["PAIS"].ToString(), letravalor));
                celd8a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8a.HorizontalAlignment = Element.ALIGN_LEFT;
                // celd8.Colspan = 2;

                PdfPCell celd9 = new PdfPCell(new Phrase("Estado Civil", letravalor));
                celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd9a = new PdfPCell(new Phrase("  : " + sEstadoCivil, letravalor));
                celd9a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9a.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd9b = new PdfPCell(new Phrase("Género", letravalor));
                celd9b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9b.HorizontalAlignment = Element.ALIGN_LEFT;
                celd9b.Colspan = 1;

                PdfPCell celd9c = new PdfPCell(new Phrase("  : " + sGenero, letravalor));
                celd9c.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9c.HorizontalAlignment = Element.ALIGN_LEFT;

                if (ddlEdadSocio.SelectedValue == "1")
                {
                    PdfPCell celd9d = new PdfPCell(new Phrase("Profesión", letravalor));
                    celd9d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9d.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd9d.Colspan = 1;

                    PdfPCell celd9e = new PdfPCell(new Phrase("  : " + sProfesion, letravalor));
                    celd9e.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9e.HorizontalAlignment = Element.ALIGN_LEFT;


                    PdfPCell celd9f = new PdfPCell(new Phrase("Actividad Económica", letravalor));
                    celd9f.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9f.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd9f.Colspan = 1;

                    PdfPCell celd9g = new PdfPCell(new Phrase("  : " + txtDescSector.Text, letravalor));
                    celd9g.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9g.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd9j = new PdfPCell(new Phrase("Correo Electrónico Personal", letravalor));
                    celd9j.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9j.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd9j.Colspan = 1;

                    PdfPCell celd9k = new PdfPCell(new Phrase("  : " + dtn.Tables[0].Rows[0]["EMAIL"].ToString(), letravalor));
                    celd9k.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9k.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd11 = new PdfPCell(new Phrase("Domicilio", letravalor));
                    celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd11.Colspan = 1;

                    PdfPCell celd11a = new PdfPCell(new Phrase("  : " + dt.Tables[0].Rows[0]["SING_CALLE_PRIN"].ToString() + " " + dt.Tables[0].Rows[0]["SING_NUMEROCASA"].ToString() + " " + dt.Tables[0].Rows[0]["SING_CALLE_SECU"].ToString(), letravalor));
                    celd11a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd11a.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd12 = new PdfPCell(new Phrase("Pais/Canton/Ciudad", letravalor));
                    celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd12.Colspan = 1;

                    PdfPCell celd12a = new PdfPCell(new Phrase("  : " + dtn.Tables[0].Rows[0]["PAIS"].ToString()
                     + " / " + dtn.Tables[0].Rows[0]["CANTON"].ToString() + " / " + dtn.Tables[0].Rows[0]["PARROQUIA"].ToString(), letravalor));
                    celd12a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12a.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd12a.Colspan = 4;

                    PdfPCell celd12b = new PdfPCell(new Phrase("Teléfono Convencional", letravalor));
                    celd12b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12b.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd12b.Colspan = 1;

                    PdfPCell celd12c = new PdfPCell(new Phrase("  : " + dt.Tables[0].Rows[0]["SING_TELEFONOS"].ToString(), letravalor));
                    celd12c.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12c.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd12d = new PdfPCell(new Phrase("Teléfono Celular", letravalor));
                    celd12d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12d.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd12d.Colspan = 1;

                    PdfPCell celd12e = new PdfPCell(new Phrase("  : " + txtCelular.Text, letravalor));
                    celd12e.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12e.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd30 = new PdfPCell(new Phrase("Tipo de Vivienda", letravalor));
                    celd30.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd30.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd30.Colspan = 1;

                    PdfPCell celd30a = new PdfPCell(new Phrase("  : " + ddlTipoReesidencia.SelectedItem.ToString(), letravalor));
                    celd30a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd30a.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd31 = new PdfPCell(new Phrase("Tiempo de Residencia", letravalor));
                    celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd31.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd31.Colspan = 1;

                    PdfPCell celd31b = new PdfPCell(new Phrase("Beneficiario en Caso de Muerte", letravalor));
                    celd31b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd31b.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd31b.Colspan = 1;

                    PdfPCell celd32b = new PdfPCell(new Phrase("  : " + dtSo.Tables[0].Rows[0]["BENEF_MUERTE"].ToString(), letravalor));
                    celd32b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd32b.HorizontalAlignment = Element.ALIGN_LEFT;

                    tsolIng1.AddCell(celd0);
                    tsolIng1.AddCell(celd0a);
                    tsolIng1.AddCell(celd4);
                    tsolIng1.AddCell(celd4a);
                    tsolIng1.AddCell(celd5);
                    tsolIng1.AddCell(celd5a);
                    tsolIng1.AddCell(celd6);
                    tsolIng1.AddCell(celd6a);
                    tsolIng1.AddCell(celd7);
                    tsolIng1.AddCell(celd7a);
                    tsolIng1.AddCell(celd8);
                    tsolIng1.AddCell(celd8a);
                    tsolIng1.AddCell(celd9);
                    tsolIng1.AddCell(celd9a);
                    tsolIng1.AddCell(celd9b);
                    tsolIng1.AddCell(celd9c);
                    tsolIng1.AddCell(celd9d);
                    tsolIng1.AddCell(celd9e);
                    tsolIng1.AddCell(celd9f);
                    tsolIng1.AddCell(celd9g);

                    if (ddlEsCivilSocio.SelectedValue.Trim().Equals("1") || ddlEsCivilSocio.SelectedValue.Trim().Equals("5"))
                    {
                        PdfPCell celd9h = new PdfPCell(new Phrase("Cargas Familiares", letravalor));
                        celd9h.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd9h.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd9h.Colspan = 1;

                        PdfPCell celd9i = new PdfPCell(new Phrase("  : " + dtn.Tables[0].Rows[0]["CARGAS_FAMILIARES"].ToString(), letravalor));
                        celd9i.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd9i.HorizontalAlignment = Element.ALIGN_LEFT;
                        tsolIng1.AddCell(celd9h);
                        tsolIng1.AddCell(celd9i);
                    }

                    tsolIng1.AddCell(celd9j);
                    tsolIng1.AddCell(celd9k);

                    tsolIng1.AddCell(celd11);
                    tsolIng1.AddCell(celd11a);
                    tsolIng1.AddCell(celd12);
                    tsolIng1.AddCell(celd12a);
                    tsolIng1.AddCell(celd12b);
                    tsolIng1.AddCell(celd12c);
                    tsolIng1.AddCell(celd12d);
                    tsolIng1.AddCell(celd12e);
                    //tsolIng1.AddCell(celd29);
                    //tsolIng1.AddCell(celd29a);
                    tsolIng1.AddCell(celd30);
                    tsolIng1.AddCell(celd30a);
                    tsolIng1.AddCell(celd31);

                    if (dtSo.Tables[5].Rows.Count != 0)
                    {
                        PdfPCell celd31a = new PdfPCell(new Phrase("  : " + dtSo.Tables[5].Rows[0]["tiempo_residencia"].ToString() + " - " + dtSo.Tables[5].Rows[0]["nomtipo_tiempo"].ToString(), letravalor));
                        celd31a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd31a.HorizontalAlignment = Element.ALIGN_LEFT;
                        tsolIng1.AddCell(celd31a);
                    }

                    tsolIng1.AddCell(celd31b);
                    tsolIng1.AddCell(celd32b);


                }
                else
                {
                    PdfPCell celd9d = new PdfPCell(new Phrase("Profesión (Rep)", letravalor));
                    celd9d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9d.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd9d.Colspan = 1;

                    PdfPCell celd9e = new PdfPCell(new Phrase("  : " + sProfesion, letravalor));
                    celd9e.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9e.HorizontalAlignment = Element.ALIGN_LEFT;


                    PdfPCell celd9f = new PdfPCell(new Phrase("Actividad Económica (Rep)", letravalor));
                    celd9f.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9f.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd9f.Colspan = 1;

                    PdfPCell celd9g = new PdfPCell(new Phrase("  : " + txtDescSector.Text, letravalor));
                    celd9g.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9g.HorizontalAlignment = Element.ALIGN_LEFT;


                    PdfPCell celd9j = new PdfPCell(new Phrase("Correo Electrónico Personal (Rep)", letravalor));
                    celd9j.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9j.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd9j.Colspan = 1;

                    PdfPCell celd9k = new PdfPCell(new Phrase("  : " + dtn.Tables[0].Rows[0]["EMAIL"].ToString(), letravalor));
                    celd9k.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9k.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd11 = new PdfPCell(new Phrase("Domicilio (Rep)", letravalor));
                    celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd11.Colspan = 1;

                    PdfPCell celd11a = new PdfPCell(new Phrase("  : " + dt.Tables[0].Rows[0]["SING_CALLE_PRIN"].ToString() + " " + dt.Tables[0].Rows[0]["SING_NUMEROCASA"].ToString() + " " + dt.Tables[0].Rows[0]["SING_CALLE_SECU"].ToString(), letravalor));
                    celd11a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd11a.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd12 = new PdfPCell(new Phrase("Pais/Canton/Ciudad (Rep)", letravalor));
                    celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd12.Colspan = 1;

                    PdfPCell celd12a = new PdfPCell(new Phrase("  : " + dtn.Tables[0].Rows[0]["PAIS"].ToString()
                     + " / " + dtn.Tables[0].Rows[0]["CANTON"].ToString() + " / " + dtn.Tables[0].Rows[0]["PARROQUIA"].ToString(), letravalor));
                    celd12a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12a.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd12a.Colspan = 4;

                    PdfPCell celd12b = new PdfPCell(new Phrase("Teléfono Convencional (Rep)", letravalor));
                    celd12b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12b.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd12b.Colspan = 1;

                    PdfPCell celd12c = new PdfPCell(new Phrase("  : " + dt.Tables[0].Rows[0]["SING_TELEFONOS"].ToString(), letravalor));
                    celd12c.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12c.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd12d = new PdfPCell(new Phrase("Teléfono Celular (Rep)", letravalor));
                    celd12d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12d.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd12d.Colspan = 1;

                    PdfPCell celd12e = new PdfPCell(new Phrase("  : " + txtCelular.Text, letravalor));
                    celd12e.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12e.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd30 = new PdfPCell(new Phrase("Tipo de Vivienda (Rep)", letravalor));
                    celd30.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd30.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd30.Colspan = 1;

                    PdfPCell celd30a = new PdfPCell(new Phrase("  : " + ddlTipoReesidencia.SelectedItem.ToString(), letravalor));
                    celd30a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd30a.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd31 = new PdfPCell(new Phrase("Tiempo de Residencia (Rep)", letravalor));
                    celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd31.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd31.Colspan = 1;

                    tsolIng1.AddCell(celd0);
                    tsolIng1.AddCell(celd0a);
                    tsolIng1.AddCell(celd4);
                    tsolIng1.AddCell(celd4a);
                    tsolIng1.AddCell(celd5);
                    tsolIng1.AddCell(celd5a);
                    tsolIng1.AddCell(celd6);
                    tsolIng1.AddCell(celd6a);
                    tsolIng1.AddCell(celd7);
                    tsolIng1.AddCell(celd7a);
                    tsolIng1.AddCell(celd8);
                    tsolIng1.AddCell(celd8a);
                    tsolIng1.AddCell(celd9);
                    tsolIng1.AddCell(celd9a);
                    tsolIng1.AddCell(celd9b);
                    tsolIng1.AddCell(celd9c);
                    tsolIng1.AddCell(celd9d);
                    tsolIng1.AddCell(celd9e);
                    tsolIng1.AddCell(celd9f);
                    tsolIng1.AddCell(celd9g);

                    if (ddlEsCivilSocio.SelectedValue.Trim().Equals("1") || ddlEsCivilSocio.SelectedValue.Trim().Equals("5"))
                    {
                        PdfPCell celd9h = new PdfPCell(new Phrase("Cargas Familiares", letravalor));
                        celd9h.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd9h.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd9h.Colspan = 1;

                        PdfPCell celd9i = new PdfPCell(new Phrase("  : " + dtn.Tables[0].Rows[0]["CARGAS_FAMILIARES"].ToString(), letravalor));
                        celd9i.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd9i.HorizontalAlignment = Element.ALIGN_LEFT;
                        tsolIng1.AddCell(celd9h);
                        tsolIng1.AddCell(celd9i);
                    }

                    tsolIng1.AddCell(celd9j);
                    tsolIng1.AddCell(celd9k);

                    tsolIng1.AddCell(celd11);
                    tsolIng1.AddCell(celd11a);
                    tsolIng1.AddCell(celd12);
                    tsolIng1.AddCell(celd12a);
                    tsolIng1.AddCell(celd12b);
                    tsolIng1.AddCell(celd12c);
                    tsolIng1.AddCell(celd12d);
                    tsolIng1.AddCell(celd12e);
                    //tsolIng1.AddCell(celd29);
                    //tsolIng1.AddCell(celd29a);
                    tsolIng1.AddCell(celd30);
                    tsolIng1.AddCell(celd30a);
                    tsolIng1.AddCell(celd31);

                    if (dtSo.Tables[5].Rows.Count != 0)
                    {
                        PdfPCell celd31a = new PdfPCell(new Phrase("  : " + dtSo.Tables[5].Rows[0]["tiempo_residencia"].ToString() + " - " + dtSo.Tables[5].Rows[0]["nomtipo_tiempo"].ToString(), letravalor));
                        celd31a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd31a.HorizontalAlignment = Element.ALIGN_LEFT;
                        tsolIng1.AddCell(celd31a);
                    }

                    //if (ddlEdadSocio.SelectedValue=="2")
                    //{
                    PdfPCell celd31b = new PdfPCell(new Phrase("Nombres Representante legal", letravalor));
                    celd31b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd31b.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd31b.Colspan = 1;

                    PdfPCell celd31c = new PdfPCell(new Phrase("  : " + txtApelPatConyuge.Text + " " + txtApelMatConyuge.Text + " " + txtNombreConyuge.Text, letravalor));
                    celd31c.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd31c.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd31d = new PdfPCell(new Phrase("CI.: Representante Legal", letravalor));
                    celd31d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd31d.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd31d.Colspan = 1;

                    PdfPCell celd31e = new PdfPCell(new Phrase("  : " + txtCedulaConyuge.Text, letravalor));
                    celd31e.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd31e.HorizontalAlignment = Element.ALIGN_LEFT;

                    tsolIng1.AddCell(celd31b);
                    tsolIng1.AddCell(celd31c);
                    tsolIng1.AddCell(celd31d);
                    tsolIng1.AddCell(celd31e);

                }

                Doc.Add(tsolIng1);

                PdfPCell cellcab2 = new PdfPCell(new Phrase("DATOS DE PERSONAS EXPUESTAS POLÍTICAMENTE", letraTabla));
                cellcab2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cellcab2.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab2.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab2.AddCell(cellcab2);
                tcab2.SpacingBefore = 10f;
                tcab2.SpacingAfter = 10f;

                PdfPCell cellcab2a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                cellcab2a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                cellcab2a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                cellcab2a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab2.AddCell(cellcab2a);
                Doc.Add(tcab2);

                PdfPCell celEp1 = new PdfPCell(new Phrase("PEP(Persona Expuesta Políticamente)", letravalor));
                celEp1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celEp1.HorizontalAlignment = Element.ALIGN_LEFT;
                celEp1.Colspan = 1;

                PdfPCell celEp2 = new PdfPCell(new Phrase("  : " + sExpoPolitica, letravalor));
                celEp2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celEp2.HorizontalAlignment = Element.ALIGN_LEFT;

                tsolIng2.AddCell(celEp1);
                tsolIng2.AddCell(celEp2);


                if (dtSo.Tables[0].Rows[0]["EXPO_POLITICA"].ToString().Equals("S"))
                {
                    PdfPCell celEp3 = new PdfPCell(new Phrase("Cargo", letravalor));
                    celEp3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celEp3.HorizontalAlignment = Element.ALIGN_LEFT;
                    celEp3.Colspan = 1;

                    PdfPCell celEp4 = new PdfPCell(new Phrase("  : " + dtSo.Tables[0].Rows[0]["CARGO_POLITICO"].ToString(), letravalor));
                    celEp4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celEp4.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celEp5 = new PdfPCell(new Phrase("Vinculo/Parentesco con PEP'S", letravalor));
                    celEp5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celEp5.HorizontalAlignment = Element.ALIGN_LEFT;
                    celEp5.Colspan = 1;

                    PdfPCell celEp6 = new PdfPCell(new Phrase("  : " + dtSo.Tables[0].Rows[0]["VINCULO_POLITICO"].ToString(), letravalor));
                    celEp6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celEp6.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celEp7 = new PdfPCell(new Phrase("Nombre", letravalor));
                    celEp7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celEp7.HorizontalAlignment = Element.ALIGN_LEFT;
                    celEp7.Colspan = 1;

                    PdfPCell celEp8 = new PdfPCell(new Phrase("  : " + dtSo.Tables[0].Rows[0]["NOMB_PERSONAPOL"].ToString(), letravalor));
                    celEp8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celEp8.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celEp9 = new PdfPCell(new Phrase("Vinculo o Parentesco", letravalor));
                    celEp9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celEp9.HorizontalAlignment = Element.ALIGN_LEFT;
                    celEp9.Colspan = 1;

                    PdfPCell celEp10 = new PdfPCell(new Phrase("  : " + dtSo.Tables[0].Rows[0]["VINCULO_PERSONAPOL"].ToString(), letravalor));
                    celEp10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celEp10.HorizontalAlignment = Element.ALIGN_LEFT;

                    tsolIng2.AddCell(celEp3);
                    tsolIng2.AddCell(celEp4);
                    tsolIng2.AddCell(celEp5);
                    tsolIng2.AddCell(celEp6);
                    tsolIng2.AddCell(celEp7);
                    tsolIng2.AddCell(celEp8);
                    tsolIng2.AddCell(celEp9);
                    tsolIng2.AddCell(celEp10);
                }

                Doc.Add(tsolIng2);


                PdfPCell cellcab3 = new PdfPCell(new Phrase("OCUPACIÓN DEL SOLICITANTE EN CASO DE SER EMPLEADO", letraTabla));
                cellcab3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cellcab3.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab3.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab3.AddCell(cellcab3);
                tcab3.SpacingBefore = 10f;
                tcab3.SpacingAfter = 10f;

                PdfPCell cellcab3a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                cellcab3a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                cellcab3a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                cellcab3a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab3.AddCell(cellcab3a);

                try
                {
                    if (dtFluFin.Tables[4].Rows.Count != 0)
                    {
                        if (dtFluFin.Tables[4].Rows[0]["tiene_negocio"].ToString().Equals("S"))
                        {
                            if (dtn.Tables[1].Rows[0]["cargo"].ToString().Trim() != "Trabajador por cuenta propia")
                            {
                                Doc.Add(tcab3);
                            }
                        }
                    }
                    else
                    {
                        if (dtn.Tables[1].Rows[0]["cargo"].ToString().Trim() != "Trabajador por cuenta propia")
                        {
                            Doc.Add(tcab3);
                        }
                    }
                }
                catch
                {

                }


                PdfPCell celOcup1 = new PdfPCell(new Phrase("Nombre de la Institución donde labora", letravalor));
                celOcup1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celOcup1.HorizontalAlignment = Element.ALIGN_LEFT;
                celOcup1.Colspan = 1;


                PdfPCell celOcup3 = new PdfPCell(new Phrase("Cargo que desempeña", letravalor));
                celOcup3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celOcup3.HorizontalAlignment = Element.ALIGN_LEFT;
                celOcup3.Colspan = 1;


                PdfPCell celOcup5 = new PdfPCell(new Phrase("Fecha de Ingreso", letravalor));
                celOcup5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celOcup5.HorizontalAlignment = Element.ALIGN_LEFT;
                celOcup5.Colspan = 1;

                PdfPCell celOcup7 = new PdfPCell(new Phrase("Sueldo", letravalor));
                celOcup7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celOcup7.HorizontalAlignment = Element.ALIGN_LEFT;
                celOcup7.Colspan = 1;

                PdfPCell celOcup8 = new PdfPCell(new Phrase("  : " + dtSo.Tables[0].Rows[0]["sueldo_promedio_mensual"].ToString(), letravalor));
                celOcup8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celOcup8.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celOcup9 = new PdfPCell(new Phrase("Actividad de la Empresa", letravalor));
                celOcup9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celOcup9.HorizontalAlignment = Element.ALIGN_LEFT;
                celOcup9.Colspan = 1;

                PdfPCell celOcup10 = new PdfPCell(new Phrase("  : " + dtSo.Tables[6].Rows[0]["observaciones"].ToString(), letravalor));
                celOcup10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celOcup10.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celOcup11 = new PdfPCell(new Phrase("Teléfono", letravalor));
                celOcup11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celOcup11.HorizontalAlignment = Element.ALIGN_LEFT;
                celOcup11.Colspan = 1;

                PdfPCell celOcup12 = new PdfPCell(new Phrase("  : " + dtSo.Tables[6].Rows[0]["telefono"].ToString(), letravalor));
                celOcup12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celOcup12.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celOcup13 = new PdfPCell(new Phrase("Dirección", letravalor));
                celOcup13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celOcup13.HorizontalAlignment = Element.ALIGN_LEFT;
                celOcup13.Colspan = 1;

                PdfPCell celOcup14 = new PdfPCell(new Phrase("  : " + dtSo.Tables[6].Rows[0]["direccion"].ToString(), letravalor));
                celOcup14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celOcup14.HorizontalAlignment = Element.ALIGN_LEFT;


                tsolIng3.AddCell(celOcup1);

                if (dtSo.Tables[6].Rows.Count != 0)
                {
                    PdfPCell celOcup2 = new PdfPCell(new Phrase("  : " + dtSo.Tables[6].Rows[0]["razon_social"].ToString(), letravalor));
                    celOcup2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celOcup2.HorizontalAlignment = Element.ALIGN_LEFT;

                    tsolIng3.AddCell(celOcup2);
                }

                tsolIng3.AddCell(celOcup3);

                if (dtn.Tables[1].Rows.Count != 0)
                {
                    PdfPCell celOcup4 = new PdfPCell(new Phrase("  : " + dtn.Tables[1].Rows[0]["cargo"].ToString(), letravalor));
                    celOcup4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celOcup4.HorizontalAlignment = Element.ALIGN_LEFT;

                    tsolIng3.AddCell(celOcup4);
                }

                tsolIng3.AddCell(celOcup5);

                if (dtSo.Tables[6].Rows.Count != 0)
                {
                    PdfPCell celOcup6 = new PdfPCell(new Phrase("  : " + Convert.ToDateTime(dtSo.Tables[6].Rows[0]["fecha_ingreso"].ToString()).ToString("dd/MMMM/yyyy"), letravalor));
                    celOcup6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celOcup6.HorizontalAlignment = Element.ALIGN_LEFT;
                    tsolIng3.AddCell(celOcup6);
                }

                tsolIng3.AddCell(celOcup7);
                tsolIng3.AddCell(celOcup8);
                tsolIng3.AddCell(celOcup9);
                tsolIng3.AddCell(celOcup10);
                tsolIng3.AddCell(celOcup11);
                tsolIng3.AddCell(celOcup12);
                tsolIng3.AddCell(celOcup13);
                tsolIng3.AddCell(celOcup14);

                if (dtFluFin.Tables[4].Rows.Count != 0)
                {
                    if (dtFluFin.Tables[4].Rows[0]["tiene_negocio"].ToString().Equals("S"))
                    {
                        if (dtn.Tables[1].Rows[0]["cargo"].ToString().Trim() != "Trabajador por cuenta propia")
                        {
                            Doc.Add(tsolIng3);
                        }
                    }
                }
                else
                {
                    if (dtn.Tables[1].Rows[0]["cargo"].ToString().Trim() != "Trabajador por cuenta propia")
                    {
                        Doc.Add(tsolIng3);
                    }
                }

                if (dtFluFin.Tables[4].Rows.Count != 0)
                {
                    if (dtFluFin.Tables[4].Rows[0]["tiene_negocio"].ToString().Equals("S"))
                    {
                        PdfPCell cellcab4 = new PdfPCell(new Phrase("OCUPACIÓN DEL SOLICITANTE EN CASO DE TENER NEGOCIO PROPIO", letraTabla));
                        cellcab4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cellcab4.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                        cellcab4.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcab4.AddCell(cellcab4);
                        tcab4.SpacingBefore = 10f;
                        tcab4.SpacingAfter = 10f;

                        PdfPCell cellcab4a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                        cellcab4a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                        cellcab4a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                        cellcab4a.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcab4.AddCell(cellcab4a);
                        Doc.Add(tcab4);

                        PdfPCell celNegProp = new PdfPCell(new Phrase("Nombre de la Institución donde labora", letravalor));
                        celNegProp.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celNegProp.HorizontalAlignment = Element.ALIGN_LEFT;
                        celNegProp.Colspan = 1;

                        PdfPCell celNegProp1 = new PdfPCell(new Phrase("  : " + dtFluFin.Tables[4].Rows[0]["nombre_negocio"].ToString(), letravalor));
                        celNegProp1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celNegProp1.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celNegProp2 = new PdfPCell(new Phrase("Cargo que desempeña", letravalor));
                        celNegProp2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celNegProp2.HorizontalAlignment = Element.ALIGN_LEFT;
                        celNegProp2.Colspan = 1;

                        PdfPCell celNegProp3 = new PdfPCell(new Phrase("  : " + dtFluFin.Tables[4].Rows[0]["cargo_negocio"].ToString(), letravalor));
                        celNegProp3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celNegProp3.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celNegProp4 = new PdfPCell(new Phrase("Fecha de Ingreso", letravalor));
                        celNegProp4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celNegProp4.HorizontalAlignment = Element.ALIGN_LEFT;
                        celNegProp4.Colspan = 1;

                        PdfPCell celNegProp5 = new PdfPCell(new Phrase("  : " + dtFluFin.Tables[4].Rows[0]["fecha_ingreso_negocio"].ToString(), letravalor));
                        celNegProp5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celNegProp5.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celNegProp6 = new PdfPCell(new Phrase("Sueldo", letravalor));
                        celNegProp6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celNegProp6.HorizontalAlignment = Element.ALIGN_LEFT;
                        celNegProp6.Colspan = 1;

                        PdfPCell celNegProp7 = new PdfPCell(new Phrase("  : " + dtFluFin.Tables[4].Rows[0]["ingresos_negocio"].ToString(), letravalor));
                        celNegProp7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celNegProp7.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celNegProp8 = new PdfPCell(new Phrase("Actividad de la Empresa", letravalor));
                        celNegProp8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celNegProp8.HorizontalAlignment = Element.ALIGN_LEFT;
                        celNegProp8.Colspan = 1;

                        PdfPCell celNegProp9 = new PdfPCell(new Phrase("  : " + dtFluFin.Tables[4].Rows[0]["actividad_negocio"].ToString(), letravalor));
                        celNegProp9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celNegProp9.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celNegProp10 = new PdfPCell(new Phrase("Teléfono", letravalor));
                        celNegProp10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celNegProp10.HorizontalAlignment = Element.ALIGN_LEFT;
                        celNegProp10.Colspan = 1;

                        PdfPCell celNegProp11 = new PdfPCell(new Phrase("  : " + dtFluFin.Tables[4].Rows[0]["telefono_negocio"].ToString(), letravalor));
                        celNegProp11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celNegProp11.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celNegProp12 = new PdfPCell(new Phrase("Dirección", letravalor));
                        celNegProp12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celNegProp12.HorizontalAlignment = Element.ALIGN_LEFT;
                        celNegProp12.Colspan = 1;

                        PdfPCell celNegProp13 = new PdfPCell(new Phrase("  : " + dtFluFin.Tables[4].Rows[0]["direccion_negocio"].ToString(), letravalor));
                        celNegProp13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celNegProp13.HorizontalAlignment = Element.ALIGN_LEFT;


                        tsolIng4.AddCell(celNegProp);
                        tsolIng4.AddCell(celNegProp1);
                        tsolIng4.AddCell(celNegProp2);
                        tsolIng4.AddCell(celNegProp3);
                        tsolIng4.AddCell(celNegProp4);
                        tsolIng4.AddCell(celNegProp5);
                        tsolIng4.AddCell(celNegProp6);
                        tsolIng4.AddCell(celNegProp7);
                        tsolIng4.AddCell(celNegProp8);
                        tsolIng4.AddCell(celNegProp9);
                        tsolIng4.AddCell(celNegProp10);
                        tsolIng4.AddCell(celNegProp11);
                        tsolIng4.AddCell(celNegProp12);
                        tsolIng4.AddCell(celNegProp13);
                    }
                }
                Doc.Add(tsolIng4);

                if (ddlEsCivilSocio.SelectedValue.Trim().Equals("1") || ddlEsCivilSocio.SelectedValue.Trim().Equals("5"))
                {
                    if (dtSo.Tables[12].Rows.Count != 0)
                    {
                        PdfPCell cellcab5 = new PdfPCell(new Phrase("DATOS DEL CONYUGE DEL SOCIO", letraTabla));
                        cellcab5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cellcab5.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                        cellcab5.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcab5.AddCell(cellcab5);
                        tcab5.SpacingBefore = 10f;
                        tcab5.SpacingAfter = 10f;

                        PdfPCell cellcab5a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                        cellcab5a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                        cellcab5a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                        cellcab5a.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcab5.AddCell(cellcab5a);
                        Doc.Add(tcab5);

                        PdfPCell celConySoc = new PdfPCell(new Phrase("Nombre", letravalor));
                        celConySoc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celConySoc.HorizontalAlignment = Element.ALIGN_LEFT;
                        celConySoc.Colspan = 1;

                        PdfPCell celConySoc1 = new PdfPCell(new Phrase("  : " + txtApelPatConyuge.Text + " " + txtApelMatConyuge.Text + " " + txtNombreConyuge.Text, letravalor));
                        celConySoc1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celConySoc1.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celConySoc2 = new PdfPCell(new Phrase("Tipo de Documento", letravalor));
                        celConySoc2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celConySoc2.HorizontalAlignment = Element.ALIGN_LEFT;
                        celConySoc2.Colspan = 1;

                        PdfPCell celConySoc3 = new PdfPCell(new Phrase("  : " + dtSo.Tables[12].Rows[0]["documento"].ToString(), letravalor));
                        celConySoc3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celConySoc3.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celConySoc4 = new PdfPCell(new Phrase("Nro. Documento", letravalor));
                        celConySoc4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celConySoc4.HorizontalAlignment = Element.ALIGN_LEFT;
                        celConySoc4.Colspan = 1;

                        PdfPCell celConySoc5 = new PdfPCell(new Phrase("  : " + txtCedulaConyuge.Text, letravalor));
                        celConySoc5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celConySoc5.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celConySoc6 = new PdfPCell(new Phrase("Fecha de Nacimiento", letravalor));
                        celConySoc6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celConySoc6.HorizontalAlignment = Element.ALIGN_LEFT;
                        celConySoc6.Colspan = 1;

                        PdfPCell celConySoc7 = new PdfPCell(new Phrase("  : " + Convert.ToDateTime(dtSo.Tables[12].Rows[0]["mcli_fecnaci"].ToString()).ToString("dd/MMMM/yyyy"), letravalor));
                        celConySoc7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celConySoc7.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celConySoc8 = new PdfPCell(new Phrase("Nacionalidad", letravalor));
                        celConySoc8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celConySoc8.HorizontalAlignment = Element.ALIGN_LEFT;
                        celConySoc8.Colspan = 1;

                        PdfPCell celConySoc9 = new PdfPCell(new Phrase("  : " + dtSo.Tables[12].Rows[0]["nacionalidad"].ToString(), letravalor));
                        celConySoc9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celConySoc9.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celConySoc10 = new PdfPCell(new Phrase("Genero", letravalor));
                        celConySoc10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celConySoc10.HorizontalAlignment = Element.ALIGN_LEFT;
                        celConySoc10.Colspan = 1;

                        PdfPCell celConySoc11 = new PdfPCell(new Phrase("  : " + dtSo.Tables[12].Rows[0]["nombre_sexo"].ToString(), letravalor));
                        celConySoc11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celConySoc11.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celConySoc12 = new PdfPCell(new Phrase("Profesión", letravalor));
                        celConySoc12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celConySoc12.HorizontalAlignment = Element.ALIGN_LEFT;
                        celConySoc12.Colspan = 1;

                        PdfPCell celConySoc13 = new PdfPCell(new Phrase("  : " + dtSo.Tables[12].Rows[0]["nombre_sector_activ_eco"].ToString(), letravalor));
                        celConySoc13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celConySoc13.HorizontalAlignment = Element.ALIGN_LEFT;

                        tsolIng5a.AddCell(celConySoc);
                        tsolIng5a.AddCell(celConySoc1);
                        tsolIng5a.AddCell(celConySoc2);
                        tsolIng5a.AddCell(celConySoc3);
                        tsolIng5a.AddCell(celConySoc4);
                        tsolIng5a.AddCell(celConySoc5);
                        tsolIng5a.AddCell(celConySoc6);
                        tsolIng5a.AddCell(celConySoc7);
                        tsolIng5a.AddCell(celConySoc8);
                        tsolIng5a.AddCell(celConySoc9);
                        tsolIng5a.AddCell(celConySoc10);
                        tsolIng5a.AddCell(celConySoc11);
                        tsolIng5a.AddCell(celConySoc12);
                        tsolIng5a.AddCell(celConySoc13);
                    }

                    Doc.Add(tsolIng5a);
                }

                //Doc.NewPage();

                PdfPCell cellcab6 = new PdfPCell(new Phrase("INFORMACIÓN FINANCIERA DEL SOCIO", letraTabla));
                cellcab6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cellcab6.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab6.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab6.AddCell(cellcab6);
                tcab6.SpacingBefore = 10f;
                tcab6.SpacingAfter = 10f;

                PdfPCell cellcab6a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                cellcab6a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                cellcab6a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                cellcab6a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab6.AddCell(cellcab6a);
                Doc.Add(tcab6);

                //Activos 
                // PdfPCell cellCod = new PdfPCell(new Phrase(" ", letraTabla)); cellCod.BorderColor = iTextSharp.text.BaseColor.WHITE; cellCod.Colspan = 1;
                PdfPCell cellDes = new PdfPCell(new Phrase(" ", letraTabla)); cellDes.BorderColor = iTextSharp.text.BaseColor.WHITE; //cellDes.Colspan = 3;
                PdfPCell cellVal = new PdfPCell(new Phrase(" ", letraTabla)); cellVal.BorderColor = iTextSharp.text.BaseColor.WHITE;
                PdfPCell cellTotA = new PdfPCell(new Paragraph("                                           TOTAL ACTIVOS    " + Convert.ToDecimal(sActivos).ToString("###,##0.00"), letravalorTot)); cellTotA.BorderColor = iTextSharp.text.BaseColor.WHITE;
                PdfPCell cellTotP = new PdfPCell(new Paragraph("                                           TOTAL PASIVOS    " + Convert.ToDecimal(sPasivos).ToString("###,##0.00"), letravalorTot)); cellTotP.BorderColor = iTextSharp.text.BaseColor.WHITE;
                PdfPCell cellTotI = new PdfPCell(new Paragraph("                                           TOTAL INGRESOS   " + Convert.ToDecimal(sIngresos).ToString("###,##0.00"), letravalorTot)); cellTotI.BorderColor = iTextSharp.text.BaseColor.WHITE;
                PdfPCell cellTotG = new PdfPCell(new Paragraph("                                           TOTAL EGRESOS    " + Convert.ToDecimal(Egresos).ToString("###,##0.00"), letravalorTot)); cellTotG.BorderColor = iTextSharp.text.BaseColor.WHITE;

                //PATRIMONIO
                PdfPCell cellPat = new PdfPCell(new Paragraph("PATRIMONIO (Activos - Pasivos)  " + "$ " + Convert.ToDecimal(sPatrimonio).ToString("###,##0.00"), letravalorPat)); cellPat.BorderColor = iTextSharp.text.BaseColor.WHITE;
                PdfPCell cellPasPat = new PdfPCell(new Paragraph(" TOTAL PASIVO + PATRIMONIO " + "$ " + Convert.ToDecimal(sPasivoPatrimonio).ToString("###,##0.00"), letravalorPat)); cellPasPat.BorderColor = iTextSharp.text.BaseColor.WHITE;

                //INGRESOS-EGRESOS
                PdfPCell cellIngEgr = new PdfPCell(new Paragraph("TOTAL INGRESOS - EGRESOS  " + "$ " + Convert.ToDecimal(sIngresosEgresos).ToString("###,##0.00"), letravalorPat)); cellIngEgr.BorderColor = iTextSharp.text.BaseColor.WHITE;

                //ACTIVO
                //tfinf.AddCell(cellCod);
                tfinf.AddCell(cellDes);
                tfinf.AddCell(cellVal);
                //PASIVO
                //tfinf1.AddCell(cellCod);
                tfinf1.AddCell(cellDes);
                tfinf1.AddCell(cellVal);
                //INGRESO
                //tfinf2.AddCell(cellCod);
                tfinf2.AddCell(cellDes);
                tfinf2.AddCell(cellVal);
                //GASTOS
                // tfinf3.AddCell(cellCod);
                tfinf3.AddCell(cellDes);
                tfinf3.AddCell(cellVal);

                //ACTIVOS
                foreach (DataRow fila in dtFluFin.Tables[0].Rows)
                {
                    //tfinf.AddCell(new PdfPCell(new Paragraph(fila[0].ToString(), letravalor))); 
                    tfinf.AddCell(new PdfPCell(new Paragraph(fila[1].ToString(), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
                    tfinf.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;

                }
                //PASIVOS 
                foreach (DataRow fila in dtFluFin.Tables[1].Rows)
                {
                    //tfinf1.AddCell(new PdfPCell(new Paragraph(fila[0].ToString(), letravalor)));
                    tfinf1.AddCell(new PdfPCell(new Paragraph(fila[1].ToString(), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
                    tfinf1.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;

                }
                //INGRESOS
                foreach (DataRow fila in dtFluFin.Tables[2].Rows)
                {
                    //tfinf2.AddCell(new PdfPCell(new Paragraph(fila[0].ToString(), letravalor)));
                    tfinf2.AddCell(new PdfPCell(new Paragraph(fila[1].ToString(), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
                    tfinf2.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
                }
                //GASTOS
                foreach (DataRow fila in dtFluFin.Tables[3].Rows)
                {
                    //tfinf3.AddCell(new PdfPCell(new Paragraph(fila[0].ToString(), letravalor)));
                    tfinf3.AddCell(new PdfPCell(new Paragraph(fila[1].ToString(), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
                    tfinf3.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
                }

                tfinf8.AddCell(cellTotA);
                tfinf8.AddCell(cellTotP);
                tfinf9.AddCell(cellTotI);
                tfinf9.AddCell(cellTotG);


                PdfPCell cell = new PdfPCell(new Phrase("ACTIVO", letraTabla));
                PdfPCell cell1 = new PdfPCell(new Phrase("PASIVO", letraTabla));

                PdfPCell cell2 = new PdfPCell(new Phrase("INGRESOS", letraTabla));
                PdfPCell cell3 = new PdfPCell(new Phrase("EGRESOS", letraTabla));

                cell.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cell1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cell2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cell3.BorderColor = iTextSharp.text.BaseColor.WHITE;

                tfinf6.AddCell(cell);
                tfinf6.AddCell(cell1);
                tfinf7.AddCell(cell2);
                tfinf7.AddCell(cell3);
                tfinf4.AddCell(cellPat).HorizontalAlignment = Element.ALIGN_RIGHT;
                tfinf4.AddCell(cellPasPat).HorizontalAlignment = Element.ALIGN_RIGHT;
                tfinf4a.AddCell(cellIngEgr).HorizontalAlignment = Element.ALIGN_RIGHT;


                PdfPCell celda = new PdfPCell((tfinf));
                celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celda.HorizontalAlignment = Element.ALIGN_LEFT;
                tfinf6.AddCell(celda);

                PdfPCell celda1 = new PdfPCell((tfinf1));
                celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celda1.HorizontalAlignment = Element.ALIGN_RIGHT;
                tfinf6.AddCell(celda1);

                PdfPCell celda2 = new PdfPCell((tfinf2));
                celda2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celda2.HorizontalAlignment = Element.ALIGN_LEFT;
                tfinf7.AddCell(celda2);

                PdfPCell celda3 = new PdfPCell((tfinf3));
                celda3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celda3.HorizontalAlignment = Element.ALIGN_RIGHT;
                tfinf7.AddCell(celda3);



                Doc.Add(tfinf6); Doc.Add(tfinf8); Doc.Add(tfinf4); Doc.Add(tfinf7); Doc.Add(tfinf9); Doc.Add(tfinf4a);

                if (dti.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dti.Tables[0].Rows.Count; i++)
                    {
                        PdfPCell cellcab7 = new PdfPCell(new Phrase("REFERENCIAS PERSONALES", letraTabla));
                        cellcab7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cellcab7.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                        cellcab7.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcab7.AddCell(cellcab7);
                        tcab7.SpacingBefore = 10f;
                        tcab7.SpacingAfter = 10f;

                        PdfPCell cellcab7a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                        cellcab7a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                        cellcab7a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                        cellcab7a.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcab7.AddCell(cellcab7a);
                        Doc.Add(tcab7);

                        PdfPCell celRefPer = new PdfPCell(new Phrase("Nombre", letravalor));
                        celRefPer.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefPer.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celRefPer.Colspan = 2;

                        PdfPCell celRefPer1 = new PdfPCell(new Phrase("  : " + dti.Tables[0].Rows[0]["RPER_NOMBRE"].ToString().Trim(), letravalor));
                        celRefPer1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefPer1.HorizontalAlignment = Element.ALIGN_LEFT;


                        PdfPCell celRefPer2 = new PdfPCell(new Phrase("Dirección", letravalor));
                        celRefPer2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefPer2.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celRefPer4.Colspan = 2;

                        PdfPCell celRefPer3 = new PdfPCell(new Phrase("  : " + dti.Tables[0].Rows[0]["RPER_DIRECCION"].ToString().Trim(), letravalor));
                        celRefPer3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefPer3.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celRefPer4 = new PdfPCell(new Phrase("Teléfono", letravalor));
                        celRefPer4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefPer4.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celRefPer8.Colspan = 2;

                        PdfPCell celRefPer5 = new PdfPCell(new Phrase("  : " + dti.Tables[0].Rows[0]["RPER_TELEFONO"].ToString().Trim(), letravalor));
                        celRefPer5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefPer5.HorizontalAlignment = Element.ALIGN_LEFT;

                        tsolIng5b.AddCell(celRefPer);
                        tsolIng5b.AddCell(celRefPer1);
                        tsolIng5b.AddCell(celRefPer2);
                        tsolIng5b.AddCell(celRefPer3);
                        tsolIng5b.AddCell(celRefPer4);
                        tsolIng5b.AddCell(celRefPer5);
                    }
                }

                Doc.Add(tsolIng5b);

                if (dtc.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dtc.Tables[0].Rows.Count; i++)
                    {
                        PdfPCell cellcab8 = new PdfPCell(new Phrase("REFERENCIAS COMERCIALES", letraTabla));
                        cellcab8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cellcab8.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                        cellcab8.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcab8.AddCell(cellcab8);
                        tcab8.SpacingBefore = 10f;
                        tcab8.SpacingAfter = 10f;

                        PdfPCell cellcab8a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                        cellcab8a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                        cellcab8a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                        cellcab8a.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcab8.AddCell(cellcab8a);
                        Doc.Add(tcab8);

                        PdfPCell celRefCom = new PdfPCell(new Phrase("Almacén y/o Proveedor", letravalor));
                        celRefCom.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefCom.HorizontalAlignment = Element.ALIGN_LEFT;
                        // celRefCom.Colspan = 2;

                        PdfPCell celRefCom1 = new PdfPCell(new Phrase("  : " + dtc.Tables[0].Rows[i]["RECO_ESTABLECI"].ToString().Trim(), letravalor));
                        celRefCom1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefCom1.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celRefCom2 = new PdfPCell(new Phrase("Monto de Deuda", letravalor));
                        celRefCom2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefCom2.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celRefCom2.Colspan = 2;

                        PdfPCell celRefCom3 = new PdfPCell(new Phrase("  : " + dtc.Tables[0].Rows[i]["RECO_DEUDA"].ToString().Trim(), letravalor));
                        celRefCom3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefCom3.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celRefCom4 = new PdfPCell(new Phrase("Teléfono", letravalor));
                        celRefCom4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefCom4.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celRefCom4.Colspan = 2;

                        PdfPCell celRefCom5 = new PdfPCell(new Phrase("  : " + dtc.Tables[0].Rows[i]["RECO_TELEFONO"].ToString().Trim().Trim(), letravalor));
                        celRefCom5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefCom5.HorizontalAlignment = Element.ALIGN_LEFT;

                        tsolIng5c.AddCell(celRefCom);
                        tsolIng5c.AddCell(celRefCom1);
                        tsolIng5c.AddCell(celRefCom2);
                        tsolIng5c.AddCell(celRefCom3);
                        tsolIng5c.AddCell(celRefCom4);
                        tsolIng5c.AddCell(celRefCom5);

                    }
                }

                Doc.Add(tsolIng5c);

                if (dtb.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dtb.Tables[0].Rows.Count; i++)
                    {
                        PdfPCell cellcab9 = new PdfPCell(new Phrase("REFERENCIAS BANCARIAS", letraTabla));
                        cellcab9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cellcab9.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                        cellcab9.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcab9.AddCell(cellcab9);
                        tcab9.SpacingBefore = 10f;
                        tcab9.SpacingAfter = 10f;

                        PdfPCell cellcab9a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                        cellcab9a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                        cellcab9a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                        cellcab9a.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcab9.AddCell(cellcab9a);
                        Doc.Add(tcab9);

                        PdfPCell celRefBan = new PdfPCell(new Phrase("Institución", letravalor));
                        celRefBan.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefBan.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celRefBan1 = new PdfPCell(new Phrase("  : " + dtb.Tables[0].Rows[i]["refb_nom_inst"].ToString().Trim(), letravalor));
                        celRefBan1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefBan1.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celRefBan2 = new PdfPCell(new Phrase("Tipo de Cuenta", letravalor));
                        celRefBan2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefBan2.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celRefBan3 = new PdfPCell(new Phrase("  : " + dtb.Tables[0].Rows[i]["refb_tipo_cta"].ToString().Trim(), letravalor));
                        celRefBan3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefBan3.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celRefBan4 = new PdfPCell(new Phrase("Número Cuenta", letravalor));
                        celRefBan4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefBan4.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celRefBan5 = new PdfPCell(new Phrase("  : " + dtb.Tables[0].Rows[i]["Refb_Num_Cta"].ToString().Trim(), letravalor));
                        celRefBan5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefBan5.HorizontalAlignment = Element.ALIGN_LEFT;

                        tsolIng5d.AddCell(celRefBan);
                        tsolIng5d.AddCell(celRefBan1);
                        tsolIng5d.AddCell(celRefBan2);
                        tsolIng5d.AddCell(celRefBan3);
                        tsolIng5d.AddCell(celRefBan4);
                        tsolIng5d.AddCell(celRefBan5);
                    }
                }

                Doc.Add(tsolIng5d);

                if (dtSo.Tables[16].Rows.Count != 0)
                {

                    if (dtSo.Tables[16].Rows[0]["tiene_rela"].ToString().Equals("S"))
                    {
                        PdfPCell cellcab10 = new PdfPCell(new Phrase("RELACIÓN CON EL EXTERIOR", letraTabla));
                        cellcab10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cellcab10.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                        cellcab10.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcab10.AddCell(cellcab10);
                        tcab10.SpacingBefore = 10f;
                        tcab10.SpacingAfter = 10f;

                        PdfPCell cellcab10a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                        cellcab10a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                        cellcab10a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                        cellcab10a.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcab10.AddCell(cellcab10a);
                        Doc.Add(tcab10);

                        PdfPCell celRelaExt = new PdfPCell(new Phrase("1. Recibirá en su cuenta de la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp
                                                                    + " transferencias del Exterior ?\n\n", letravalor));
                        celRelaExt.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRelaExt.HorizontalAlignment = Element.ALIGN_LEFT;
                        celRelaExt.Colspan = 2;

                        PdfPCell celRelaExt1 = new PdfPCell(new Phrase("Concepto", letravalor));
                        celRelaExt1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRelaExt1.HorizontalAlignment = Element.ALIGN_LEFT;
                        celRelaExt1.Colspan = 1;

                        PdfPCell celRelaExt2 = new PdfPCell(new Phrase("  : " + dtSo.Tables[16].Rows[0]["recibira"].ToString() + " \n\n", letravalor));
                        celRelaExt2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRelaExt2.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celRelaExt3 = new PdfPCell(new Phrase("2. Enviará desde su cuenta de la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp
                                                                    + " transferencias del Exterior ?\n\n", letravalor));
                        celRelaExt3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRelaExt3.HorizontalAlignment = Element.ALIGN_LEFT;
                        celRelaExt3.Colspan = 2;

                        PdfPCell celRelaExt4 = new PdfPCell(new Phrase("Concepto", letravalor));
                        celRelaExt4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRelaExt4.HorizontalAlignment = Element.ALIGN_LEFT;
                        celRelaExt4.Colspan = 1;

                        PdfPCell celRelaExt5 = new PdfPCell(new Phrase("  : " + dtSo.Tables[16].Rows[0]["enviara"].ToString() + " \n\n", letravalor));
                        celRelaExt5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRelaExt5.HorizontalAlignment = Element.ALIGN_LEFT;

                        tsolIng5e.AddCell(celRelaExt);
                        tsolIng5e.AddCell(celRelaExt1);
                        tsolIng5e.AddCell(celRelaExt2);
                        tsolIng5e.AddCell(celRelaExt3);
                        tsolIng5e.AddCell(celRelaExt4);
                        tsolIng5e.AddCell(celRelaExt5);
                    }
                }
                Doc.Add(tsolIng5e);


            }

            else if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("2"))//juridica
            {
                string sTipoIdenRepLegal = "";
                if (txtCedulaRepEmp1.Text.Trim().Length == 13)
                {
                    sTipoIdenRepLegal = "RUC";
                }
                if (txtCedulaRepEmp1.Text.Trim().Length == 10)
                {
                    sTipoIdenRepLegal = "CEDULA";
                }

                PdfPCell celd0 = new PdfPCell(new Phrase("Código de Socio", letravalor));
                celd0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd0.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd0a = new PdfPCell(new Phrase("  : " + txtCodSocio.Text, letraTitulos));
                celd0a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd0a.HorizontalAlignment = Element.ALIGN_LEFT;


                PdfPCell celd4 = new PdfPCell(new Phrase("Nombre o Razón Social", letravalor));
                celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd4a = new PdfPCell(new Phrase("  : " + dtj.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString(), letravalor));
                celd4a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4a.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd5 = new PdfPCell(new Phrase("RUC", letravalor));
                celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd5a = new PdfPCell(new Phrase("  : " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString(), letravalor));
                celd5a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5a.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd6 = new PdfPCell(new Phrase("Tipo identificación", letravalor));
                celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                celd6.Colspan = 1;

                PdfPCell celd6a = new PdfPCell(new Phrase("  : " + sTipoIdentificacion, letravalor));
                celd6a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd6a.HorizontalAlignment = Element.ALIGN_LEFT;


                PdfPCell celd8 = new PdfPCell(new Phrase("País/Ciudad de la Empresa", letravalor));
                celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                // celd8.Colspan = 2;

                PdfPCell celd8a = new PdfPCell(new Phrase("  : " + dt.Tables[0].Rows[0]["PAIS"].ToString() + " - " + dt.Tables[0].Rows[0]["CANTON"].ToString(), letravalor));
                celd8a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8a.HorizontalAlignment = Element.ALIGN_LEFT;
                // celd8.Colspan = 2;

                PdfPCell celd9f = new PdfPCell(new Phrase("Actividad Económica", letravalor));
                celd9f.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9f.HorizontalAlignment = Element.ALIGN_LEFT;
                celd9f.Colspan = 1;

                PdfPCell celd9g = new PdfPCell(new Phrase("  : " + txtDescSectorJur.Text, letravalor));
                celd9g.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9g.HorizontalAlignment = Element.ALIGN_LEFT;


                PdfPCell celd9j = new PdfPCell(new Phrase("Correo Electrónico", letravalor));
                celd9j.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9j.HorizontalAlignment = Element.ALIGN_LEFT;
                celd9j.Colspan = 1;

                PdfPCell celd9k = new PdfPCell(new Phrase("  : " + txtEmailJuridico.Text, letravalor));//dtj.Tables[0].Rows[0]["EMAIL"].ToString()
                celd9k.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9k.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd11 = new PdfPCell(new Phrase("Dirección Matriz", letravalor));
                celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                celd11.Colspan = 1;

                PdfPCell celd11a = new PdfPCell(new Phrase("  : " + dt.Tables[0].Rows[0]["SING_CALLE_PRIN"].ToString() + " " + dt.Tables[0].Rows[0]["SING_NUMEROCASA"].ToString() + " " + dt.Tables[0].Rows[0]["SING_CALLE_SECU"].ToString(), letravalor));
                celd11a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11a.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd12 = new PdfPCell(new Phrase("Pais/Canton/Ciudad", letravalor));
                celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                celd12.Colspan = 1;

                //PdfPCell celd12a = new PdfPCell(new Phrase("  : " + dtn.Tables[0].Rows[0]["PAIS"].ToString()
                // + " / " + dtn.Tables[0].Rows[0]["CANTON"].ToString() + " / " + dtn.Tables[0].Rows[0]["PARROQUIA"].ToString(), letravalor));
                //celd12a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celd12a.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd12a.Colspan = 4;

                PdfPCell celd12b = new PdfPCell(new Phrase("Teléfono", letravalor));
                celd12b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd12b.HorizontalAlignment = Element.ALIGN_LEFT;
                celd12b.Colspan = 1;

                PdfPCell celd12c = new PdfPCell(new Phrase("  : " + dt.Tables[0].Rows[0]["SING_TELEFONOS"].ToString(), letravalor));
                celd12c.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd12c.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd12d = new PdfPCell(new Phrase("Teléfono Celular", letravalor));
                celd12d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd12d.HorizontalAlignment = Element.ALIGN_LEFT;
                celd12d.Colspan = 1;

                PdfPCell celd12e = new PdfPCell(new Phrase("  : " + txtCelular.Text, letravalor));
                celd12e.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd12e.HorizontalAlignment = Element.ALIGN_LEFT;

                tsolIng1.AddCell(celd0);
                tsolIng1.AddCell(celd0a);
                tsolIng1.AddCell(celd4);
                tsolIng1.AddCell(celd4a);
                tsolIng1.AddCell(celd6);
                tsolIng1.AddCell(celd6a);
                tsolIng1.AddCell(celd5);
                tsolIng1.AddCell(celd5a);
                tsolIng1.AddCell(celd11);
                tsolIng1.AddCell(celd11a);
                tsolIng1.AddCell(celd8);
                tsolIng1.AddCell(celd8a);
                tsolIng1.AddCell(celd12b);
                tsolIng1.AddCell(celd12c);
                tsolIng1.AddCell(celd12d);
                tsolIng1.AddCell(celd12e);
                tsolIng1.AddCell(celd9f);
                tsolIng1.AddCell(celd9g);
                tsolIng1.AddCell(celd9j);
                tsolIng1.AddCell(celd9k);

                Doc.Add(tsolIng1);


                PdfPCell cellRep1 = new PdfPCell(new Phrase("DATOS DEL REPRESENTANTE LEGAL", letraTabla));
                cellRep1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cellRep1.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellRep1.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab3.AddCell(cellRep1);
                tcab3.SpacingBefore = 10f;
                tcab3.SpacingAfter = 10f;

                PdfPCell cellRep1a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                cellRep1a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                cellRep1a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                cellRep1a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab3.AddCell(cellRep1a);
                Doc.Add(tcab3);

                PdfPCell cellRep1b = new PdfPCell(new Phrase("Nombres Completos", letravalor));
                cellRep1b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cellRep1b.HorizontalAlignment = Element.ALIGN_LEFT;
                cellRep1b.Colspan = 1;

                PdfPCell cellRep1c = new PdfPCell(new Phrase("  : " + txtApeRepEmp1.Text + " " + txtNomRepEmp1.Text, letravalor));
                cellRep1c.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cellRep1c.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell cellRep1d = new PdfPCell(new Phrase("Lugar y Fecha de Nacimiento", letravalor));
                cellRep1d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cellRep1d.HorizontalAlignment = Element.ALIGN_LEFT;
                cellRep1d.Colspan = 1;

                PdfPCell cellRep1e = new PdfPCell(new Phrase("  : " + dpFechaNacRep1.Text, letravalor));
                cellRep1e.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cellRep1e.HorizontalAlignment = Element.ALIGN_LEFT;


                PdfPCell cellRep1f = new PdfPCell(new Phrase("Tipo de ID", letravalor));
                cellRep1f.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cellRep1f.HorizontalAlignment = Element.ALIGN_LEFT;
                cellRep1f.Colspan = 1;

                PdfPCell cellRep1g = new PdfPCell(new Phrase("  : " + sTipoIdenRepLegal, letravalor));
                cellRep1g.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cellRep1g.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell cellRep1h = new PdfPCell(new Phrase("Nro.", letravalor));
                cellRep1h.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cellRep1h.HorizontalAlignment = Element.ALIGN_LEFT;
                cellRep1h.Colspan = 1;

                PdfPCell cellRep1i = new PdfPCell(new Phrase("  : " + txtCedulaRepEmp1.Text, letravalor));
                cellRep1i.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cellRep1i.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell cellRep1j = new PdfPCell(new Phrase("Teléfono", letravalor));
                cellRep1j.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cellRep1j.HorizontalAlignment = Element.ALIGN_LEFT;
                cellRep1j.Colspan = 1;


                PdfPCell cellRep1l = new PdfPCell(new Phrase("Dirección", letravalor));
                cellRep1l.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cellRep1l.HorizontalAlignment = Element.ALIGN_LEFT;
                cellRep1l.Colspan = 1;

                PdfPCell cellRep1m = new PdfPCell(new Phrase("  : " + txtDirecComercialSocio2.Text, letravalor));
                cellRep1m.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cellRep1m.HorizontalAlignment = Element.ALIGN_LEFT;

                tsolIng3.AddCell(cellRep1b);
                tsolIng3.AddCell(cellRep1c);
                tsolIng3.AddCell(cellRep1d);
                tsolIng3.AddCell(cellRep1e);
                tsolIng3.AddCell(cellRep1f);
                tsolIng3.AddCell(cellRep1g);
                tsolIng3.AddCell(cellRep1h);
                tsolIng3.AddCell(cellRep1i);
                tsolIng3.AddCell(cellRep1j);

                if (txtTelefono.Text.Trim().Length != 0)
                {
                    PdfPCell cellRep1k = new PdfPCell(new Phrase("  : " + txtTelefono.Text, letravalor));
                    cellRep1k.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellRep1k.HorizontalAlignment = Element.ALIGN_LEFT;
                    tsolIng3.AddCell(cellRep1k);
                }
                else
                {
                    PdfPCell cellRep1k = new PdfPCell(new Phrase("  : SIN TELÉFONO", letravalor));
                    cellRep1k.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellRep1k.HorizontalAlignment = Element.ALIGN_LEFT;
                    tsolIng3.AddCell(cellRep1k);
                }


                tsolIng3.AddCell(cellRep1l);
                tsolIng3.AddCell(cellRep1m);

                Doc.Add(tsolIng3);


                PdfPCell cellcab2 = new PdfPCell(new Phrase("DATOS DE PERSONAS EXPUESTAS POLÍTICAMENTE", letraTabla));
                cellcab2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cellcab2.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab2.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab2.AddCell(cellcab2);
                tcab2.SpacingBefore = 10f;
                tcab2.SpacingAfter = 10f;

                PdfPCell cellcab2a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                cellcab2a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                cellcab2a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                cellcab2a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab2.AddCell(cellcab2a);
                //Doc.Add(tcab2);

                PdfPCell celEp1 = new PdfPCell(new Phrase("PEP(Persona Expuesta Políticamente)", letravalor));
                celEp1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celEp1.HorizontalAlignment = Element.ALIGN_LEFT;
                celEp1.Colspan = 1;

                PdfPCell celEp2 = new PdfPCell(new Phrase("  : " + sExpoPolitica, letravalor));
                celEp2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celEp2.HorizontalAlignment = Element.ALIGN_LEFT;

                tsolIng2.AddCell(celEp1);
                tsolIng2.AddCell(celEp2);


                if (dtSo.Tables[0].Rows[0]["EXPO_POLITICA"].ToString().Equals("S"))
                {
                    PdfPCell celEp3 = new PdfPCell(new Phrase("Cargo", letravalor));
                    celEp3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celEp3.HorizontalAlignment = Element.ALIGN_LEFT;
                    celEp3.Colspan = 1;

                    PdfPCell celEp4 = new PdfPCell(new Phrase("  : " + dtSo.Tables[0].Rows[0]["CARGO_POLITICO"].ToString(), letravalor));
                    celEp4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celEp4.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celEp5 = new PdfPCell(new Phrase("Vinculo/Parentesco con PEP'S", letravalor));
                    celEp5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celEp5.HorizontalAlignment = Element.ALIGN_LEFT;
                    celEp5.Colspan = 1;

                    PdfPCell celEp6 = new PdfPCell(new Phrase("  : " + dtSo.Tables[0].Rows[0]["VINCULO_POLITICO"].ToString(), letravalor));
                    celEp6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celEp6.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celEp7 = new PdfPCell(new Phrase("Nombre", letravalor));
                    celEp7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celEp7.HorizontalAlignment = Element.ALIGN_LEFT;
                    celEp7.Colspan = 1;

                    PdfPCell celEp8 = new PdfPCell(new Phrase("  : " + dtSo.Tables[0].Rows[0]["NOMB_PERSONAPOL"].ToString(), letravalor));
                    celEp8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celEp8.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celEp9 = new PdfPCell(new Phrase("Vinculo o Parentesco", letravalor));
                    celEp9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celEp9.HorizontalAlignment = Element.ALIGN_LEFT;
                    celEp9.Colspan = 1;

                    PdfPCell celEp10 = new PdfPCell(new Phrase("  : " + dtSo.Tables[0].Rows[0]["VINCULO_PERSONAPOL"].ToString(), letravalor));
                    celEp10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celEp10.HorizontalAlignment = Element.ALIGN_LEFT;

                    tsolIng2.AddCell(celEp3);
                    tsolIng2.AddCell(celEp4);
                    tsolIng2.AddCell(celEp5);
                    tsolIng2.AddCell(celEp6);
                    tsolIng2.AddCell(celEp7);
                    tsolIng2.AddCell(celEp8);
                    tsolIng2.AddCell(celEp9);
                    tsolIng2.AddCell(celEp10);
                }

                //Doc.Add(tsolIng2);



                PdfPCell cellMiembros = new PdfPCell(new Phrase("INFORMACIÓN DE LOS MIEMBROS DEL CONSEJO DE ADMINISTRACIÓN O ACCIONISTAS", letraTabla));
                cellMiembros.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cellMiembros.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellMiembros.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab4.AddCell(cellMiembros);
                tcab4.SpacingBefore = 10f;
                tcab4.SpacingAfter = 10f;

                PdfPCell cellMiembros1 = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                cellMiembros1.BorderColor = iTextSharp.text.BaseColor.BLUE;
                cellMiembros1.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                cellMiembros1.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab4.AddCell(cellMiembros1);
                Doc.Add(tcab4);

                PdfPCell cellMiemba = new PdfPCell(new Phrase("La información solicitada de socios o accionistas consta del nombre de la persona "
                + "natural propietaria del 10% o mas.\n\n", letravalor));
                cellMiemba.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cellMiemba.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                cellMiemba.Colspan = 2;

                PdfPCell cellMiembb = new PdfPCell(new Phrase(
                 "  No. Identificación                               Nombre o Razón Social                        Nacionalidad                % de Accionistas     \n\n\n"
                + "  -------------------------            ----------------------------------------------------                -------------------------        -------------------------\n\n"
                + "  -------------------------            ----------------------------------------------------                -------------------------        -------------------------\n\n"
                + "  -------------------------            ----------------------------------------------------                -------------------------        -------------------------\n\n"
                + "  -------------------------            ----------------------------------------------------                -------------------------        -------------------------\n\n", letravalor));
                cellMiembb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cellMiembb.HorizontalAlignment = Element.ALIGN_LEFT;
                cellMiembb.Colspan = 2;

                tsolIng4.AddCell(cellMiemba);
                tsolIng4.AddCell(cellMiembb);
                Doc.Add(tsolIng4);

                PdfPCell cellcab6 = new PdfPCell(new Phrase("INFORMACIÓN FINANCIERA", letraTabla));
                cellcab6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cellcab6.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab6.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab6.AddCell(cellcab6);
                tcab6.SpacingBefore = 10f;
                tcab6.SpacingAfter = 10f;

                PdfPCell cellcab6a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                cellcab6a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                cellcab6a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                cellcab6a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab6.AddCell(cellcab6a);
                Doc.Add(tcab6);

                //Activos 
                // PdfPCell cellCod = new PdfPCell(new Phrase(" ", letraTabla)); cellCod.BorderColor = iTextSharp.text.BaseColor.WHITE; cellCod.Colspan = 1;
                PdfPCell cellDes = new PdfPCell(new Phrase(" ", letraTabla)); cellDes.BorderColor = iTextSharp.text.BaseColor.WHITE; //cellDes.Colspan = 3;
                PdfPCell cellVal = new PdfPCell(new Phrase(" ", letraTabla)); cellVal.BorderColor = iTextSharp.text.BaseColor.WHITE;
                PdfPCell cellTotA = new PdfPCell(new Paragraph("                                           TOTAL ACTIVOS    " + Convert.ToDecimal(sActivos).ToString("###,##0.00"), letravalorTot)); cellTotA.BorderColor = iTextSharp.text.BaseColor.WHITE;
                PdfPCell cellTotP = new PdfPCell(new Paragraph("                                           TOTAL PASIVOS    " + Convert.ToDecimal(sPasivos).ToString("###,##0.00"), letravalorTot)); cellTotP.BorderColor = iTextSharp.text.BaseColor.WHITE;
                PdfPCell cellTotI = new PdfPCell(new Paragraph("                                           TOTAL INGRESOS   " + Convert.ToDecimal(sIngresos).ToString("###,##0.00"), letravalorTot)); cellTotI.BorderColor = iTextSharp.text.BaseColor.WHITE;
                PdfPCell cellTotG = new PdfPCell(new Paragraph("                                           TOTAL EGRESOS    " + Convert.ToDecimal(Egresos).ToString("###,##0.00"), letravalorTot)); cellTotG.BorderColor = iTextSharp.text.BaseColor.WHITE;

                //PATRIMONIO
                PdfPCell cellPat = new PdfPCell(new Paragraph("PATRIMONIO (Activos - Pasivos)  " + "$ " + Convert.ToDecimal(sPatrimonio).ToString("###,##0.00"), letravalorPat)); cellPat.BorderColor = iTextSharp.text.BaseColor.WHITE;
                PdfPCell cellPasPat = new PdfPCell(new Paragraph(" TOTAL PASIVO + PATRIMONIO " + "$ " + Convert.ToDecimal(sPasivoPatrimonio).ToString("###,##0.00"), letravalorPat)); cellPasPat.BorderColor = iTextSharp.text.BaseColor.WHITE;

                //INGRESOS-EGRESOS
                PdfPCell cellIngEgr = new PdfPCell(new Paragraph("TOTAL INGRESOS - EGRESOS  " + "$ " + Convert.ToDecimal(sIngresosEgresos).ToString("###,##0.00"), letravalorPat)); cellIngEgr.BorderColor = iTextSharp.text.BaseColor.WHITE;

                //ACTIVO
                //tfinf.AddCell(cellCod);
                tfinf.AddCell(cellDes);
                tfinf.AddCell(cellVal);
                //PASIVO
                //tfinf1.AddCell(cellCod);
                tfinf1.AddCell(cellDes);
                tfinf1.AddCell(cellVal);
                //INGRESO
                //tfinf2.AddCell(cellCod);
                tfinf2.AddCell(cellDes);
                tfinf2.AddCell(cellVal);
                //GASTOS
                // tfinf3.AddCell(cellCod);
                tfinf3.AddCell(cellDes);
                tfinf3.AddCell(cellVal);

                //ACTIVOS
                foreach (DataRow fila in dtFluFin.Tables[0].Rows)
                {
                    //tfinf.AddCell(new PdfPCell(new Paragraph(fila[0].ToString(), letravalor))); 
                    tfinf.AddCell(new PdfPCell(new Paragraph(fila[1].ToString(), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
                    tfinf.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;

                }
                //PASIVOS 
                foreach (DataRow fila in dtFluFin.Tables[1].Rows)
                {
                    //tfinf1.AddCell(new PdfPCell(new Paragraph(fila[0].ToString(), letravalor)));
                    tfinf1.AddCell(new PdfPCell(new Paragraph(fila[1].ToString(), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
                    tfinf1.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;

                }
                //INGRESOS
                foreach (DataRow fila in dtFluFin.Tables[2].Rows)
                {
                    //tfinf2.AddCell(new PdfPCell(new Paragraph(fila[0].ToString(), letravalor)));
                    tfinf2.AddCell(new PdfPCell(new Paragraph(fila[1].ToString(), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
                    tfinf2.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
                }
                //GASTOS
                foreach (DataRow fila in dtFluFin.Tables[3].Rows)
                {
                    //tfinf3.AddCell(new PdfPCell(new Paragraph(fila[0].ToString(), letravalor)));
                    tfinf3.AddCell(new PdfPCell(new Paragraph(fila[1].ToString(), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
                    tfinf3.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
                }

                tfinf8.AddCell(cellTotA);
                tfinf8.AddCell(cellTotP);
                tfinf9.AddCell(cellTotI);
                tfinf9.AddCell(cellTotG);


                PdfPCell cell = new PdfPCell(new Phrase("ACTIVO", letraTabla));
                PdfPCell cell1 = new PdfPCell(new Phrase("PASIVO", letraTabla));

                PdfPCell cell2 = new PdfPCell(new Phrase("INGRESOS", letraTabla));
                PdfPCell cell3 = new PdfPCell(new Phrase("EGRESOS", letraTabla));

                cell.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cell1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cell2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cell3.BorderColor = iTextSharp.text.BaseColor.WHITE;

                tfinf6.AddCell(cell);
                tfinf6.AddCell(cell1);
                tfinf7.AddCell(cell2);
                tfinf7.AddCell(cell3);
                tfinf4.AddCell(cellPat).HorizontalAlignment = Element.ALIGN_RIGHT;
                tfinf4.AddCell(cellPasPat).HorizontalAlignment = Element.ALIGN_RIGHT;
                tfinf4a.AddCell(cellIngEgr).HorizontalAlignment = Element.ALIGN_RIGHT;


                PdfPCell celda = new PdfPCell((tfinf));
                celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celda.HorizontalAlignment = Element.ALIGN_LEFT;
                tfinf6.AddCell(celda);

                PdfPCell celda1 = new PdfPCell((tfinf1));
                celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celda1.HorizontalAlignment = Element.ALIGN_RIGHT;
                tfinf6.AddCell(celda1);

                PdfPCell celda2 = new PdfPCell((tfinf2));
                celda2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celda2.HorizontalAlignment = Element.ALIGN_LEFT;
                tfinf7.AddCell(celda2);

                PdfPCell celda3 = new PdfPCell((tfinf3));
                celda3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celda3.HorizontalAlignment = Element.ALIGN_RIGHT;
                tfinf7.AddCell(celda3);

                Doc.Add(tfinf6); Doc.Add(tfinf8); Doc.Add(tfinf4); Doc.Add(tfinf7); Doc.Add(tfinf9); Doc.Add(tfinf4a);


                if (dtSo.Tables[16].Rows.Count != 0)
                {

                    if (dtSo.Tables[16].Rows[0]["tiene_rela"].ToString().Equals("S"))
                    {
                        PdfPCell cellcab10 = new PdfPCell(new Phrase("RELACIÓN CON EL EXTERIOR", letraTabla));
                        cellcab10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cellcab10.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                        cellcab10.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcab10.AddCell(cellcab10);
                        tcab10.SpacingBefore = 10f;
                        tcab10.SpacingAfter = 10f;

                        PdfPCell cellcab10a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                        cellcab10a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                        cellcab10a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                        cellcab10a.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcab10.AddCell(cellcab10a);
                        Doc.Add(tcab10);

                        PdfPCell celRelaExt = new PdfPCell(new Phrase("1. Recibirá en su cuenta de la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp
                                                                    + " transferencias del Exterior ?\n\n", letravalor));
                        celRelaExt.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRelaExt.HorizontalAlignment = Element.ALIGN_LEFT;
                        celRelaExt.Colspan = 2;

                        PdfPCell celRelaExt1 = new PdfPCell(new Phrase("Concepto", letravalor));
                        celRelaExt1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRelaExt1.HorizontalAlignment = Element.ALIGN_LEFT;
                        celRelaExt1.Colspan = 1;

                        PdfPCell celRelaExt2 = new PdfPCell(new Phrase("  : " + dtSo.Tables[16].Rows[0]["recibira"].ToString() + " \n\n", letravalor));
                        celRelaExt2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRelaExt2.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celRelaExt3 = new PdfPCell(new Phrase("2. Enviará desde su cuenta de la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp
                                                                    + " transferencias del Exterior ?\n\n", letravalor));
                        celRelaExt3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRelaExt3.HorizontalAlignment = Element.ALIGN_LEFT;
                        celRelaExt3.Colspan = 2;

                        PdfPCell celRelaExt4 = new PdfPCell(new Phrase("Concepto", letravalor));
                        celRelaExt4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRelaExt4.HorizontalAlignment = Element.ALIGN_LEFT;
                        celRelaExt4.Colspan = 1;

                        PdfPCell celRelaExt5 = new PdfPCell(new Phrase("  : " + dtSo.Tables[16].Rows[0]["enviara"].ToString() + " \n\n", letravalor));
                        celRelaExt5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRelaExt5.HorizontalAlignment = Element.ALIGN_LEFT;

                        tsolIng5e.AddCell(celRelaExt);
                        tsolIng5e.AddCell(celRelaExt1);
                        tsolIng5e.AddCell(celRelaExt2);
                        tsolIng5e.AddCell(celRelaExt3);
                        tsolIng5e.AddCell(celRelaExt4);
                        tsolIng5e.AddCell(celRelaExt5);
                    }
                }
                Doc.Add(tsolIng5e);


                //if (dtc.Tables[0].Rows.Count > 0)
                //{
                //    PdfPCell celd41 = new PdfPCell(new Phrase("Referencias Comerciales", letravalor));
                //    celd41.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //    celd41.HorizontalAlignment = Element.ALIGN_LEFT;
                //    celd41.Colspan = 6;

                //    tsolIng5.AddCell(celd41);

                //    for (int i = 0; i < dtc.Tables[0].Rows.Count; i++)
                //    { //com
                //        PdfPCell celd42 = new PdfPCell(new Phrase("Establecimiento \n" + dtc.Tables[0].Rows[i]["RECO_ESTABLECI"].ToString().Trim(), letravalor));
                //        celd42.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                //        celd42.HorizontalAlignment = Element.ALIGN_LEFT;

                //        PdfPCell celd43 = new PdfPCell(new Phrase("Deuda \n" + dtc.Tables[0].Rows[i]["RECO_DEUDA"].ToString().Trim(), letravalor));
                //        celd43.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                //        celd43.HorizontalAlignment = Element.ALIGN_LEFT;

                //        PdfPCell celd44 = new PdfPCell(new Phrase("Plazo \n" + dtc.Tables[0].Rows[i]["RECO_PLAZO"].ToString().Trim(), letravalor));
                //        celd44.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                //        celd44.HorizontalAlignment = Element.ALIGN_LEFT;

                //        PdfPCell celd45 = new PdfPCell(new Phrase("Periodicidad \n" + dtc.Tables[0].Rows[i]["RECO_PER_PLAZO"].ToString().Trim(), letravalor));
                //        celd45.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                //        celd45.HorizontalAlignment = Element.ALIGN_LEFT;

                //        PdfPCell celd46 = new PdfPCell(new Phrase("Teléfono \n" + dtc.Tables[0].Rows[i]["RECO_TELEFONO"].ToString().Trim() + "\n\n", letravalor));
                //        celd46.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                //        celd46.HorizontalAlignment = Element.ALIGN_LEFT;
                //        celd46.Colspan = 5;

                //        tsolIng5.AddCell(celd42);
                //        tsolIng5.AddCell(celd43);
                //        tsolIng5.AddCell(celd44);
                //        tsolIng5.AddCell(celd45);
                //        tsolIng5.AddCell(celd46);


                //    }
                //    Doc.Add(tsolIng5);


                //}

                if (dtb.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dtb.Tables[0].Rows.Count; i++)
                    {
                        PdfPCell cellcab9 = new PdfPCell(new Phrase("REFERENCIAS BANCARIAS", letraTabla));
                        cellcab9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cellcab9.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                        cellcab9.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcab9.AddCell(cellcab9);
                        tcab9.SpacingBefore = 10f;
                        tcab9.SpacingAfter = 10f;

                        PdfPCell cellcab9a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                        cellcab9a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                        cellcab9a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                        cellcab9a.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcab9.AddCell(cellcab9a);
                        Doc.Add(tcab9);

                        PdfPCell celRefBan = new PdfPCell(new Phrase("Institución", letravalor));
                        celRefBan.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefBan.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celRefBan1 = new PdfPCell(new Phrase("  : " + dtb.Tables[0].Rows[i]["refb_nom_inst"].ToString().Trim(), letravalor));
                        celRefBan1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefBan1.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celRefBan2 = new PdfPCell(new Phrase("Tipo de Cuenta", letravalor));
                        celRefBan2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefBan2.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celRefBan3 = new PdfPCell(new Phrase("  : " + dtb.Tables[0].Rows[i]["refb_tipo_cta"].ToString().Trim(), letravalor));
                        celRefBan3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefBan3.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celRefBan4 = new PdfPCell(new Phrase("Número Cuenta", letravalor));
                        celRefBan4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefBan4.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celRefBan5 = new PdfPCell(new Phrase("  : " + dtb.Tables[0].Rows[i]["Refb_Num_Cta"].ToString().Trim(), letravalor));
                        celRefBan5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefBan5.HorizontalAlignment = Element.ALIGN_LEFT;

                        tsolIng5d.AddCell(celRefBan);
                        tsolIng5d.AddCell(celRefBan1);
                        tsolIng5d.AddCell(celRefBan2);
                        tsolIng5d.AddCell(celRefBan3);
                        tsolIng5d.AddCell(celRefBan4);
                        tsolIng5d.AddCell(celRefBan5);
                    }
                }

                Doc.Add(tsolIng5d);


                //if (dtb.Tables[0].Rows.Count > 0)
                //{ //ban
                //    PdfPCell celd47 = new PdfPCell(new Phrase("Referencias Bancarias:     ", letravalor));
                //    celd47.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //    celd47.HorizontalAlignment = Element.ALIGN_LEFT;
                //    celd47.Colspan = 6;

                //    tsolIng6.AddCell(celd47);

                //    for (int i = 0; i < dtb.Tables[0].Rows.Count; i++)
                //    {
                //        PdfPCell celd48 = new PdfPCell(new Phrase("Institución \n" + dtb.Tables[0].Rows[i]["refb_nom_inst"].ToString().Trim(), letravalor));
                //        celd48.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                //        celd48.HorizontalAlignment = Element.ALIGN_LEFT;

                //        PdfPCell celd49 = new PdfPCell(new Phrase("Tipo Cuenta. \n" + dtb.Tables[0].Rows[i]["refb_tipo_cta"].ToString().Trim(), letravalor));
                //        celd49.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                //        celd49.HorizontalAlignment = Element.ALIGN_LEFT;

                //        PdfPCell celd50 = new PdfPCell(new Phrase("# Cuenta \n" + dtb.Tables[0].Rows[i]["refb_num_cta"].ToString().Trim(), letravalor));
                //        celd50.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                //        celd50.HorizontalAlignment = Element.ALIGN_LEFT;

                //        PdfPCell celd51 = new PdfPCell(new Phrase("Cifras \n" + dtb.Tables[0].Rows[i]["refb_cifras"].ToString().Trim(), letravalor));
                //        celd51.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                //        celd51.HorizontalAlignment = Element.ALIGN_LEFT;

                //        PdfPCell celd52 = new PdfPCell(new Phrase("Observaciones \n" + dtb.Tables[0].Rows[i]["refb_observac"].ToString().Trim() + "\n\n", letravalor));
                //        celd52.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                //        celd52.HorizontalAlignment = Element.ALIGN_LEFT;
                //        celd52.Colspan = 5;

                //        tsolIng6.AddCell(celd48);
                //        tsolIng6.AddCell(celd49);
                //        tsolIng6.AddCell(celd50);
                //        tsolIng6.AddCell(celd51);
                //        tsolIng6.AddCell(celd52);

                //    }
                //    Doc.Add(tsolIng6);
                //}


            }

            //Doc.NewPage();

            PdfPCell cellcab11 = new PdfPCell(new Phrase("DECLARACIONES Y AUTORIZACIONES", letraTabla));
            cellcab11.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cellcab11.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
            cellcab11.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab11.AddCell(cellcab11);
            tcab11.SpacingBefore = 10f;
            tcab11.SpacingAfter = 10f;

            PdfPCell cellcab11a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
            cellcab11a.BorderColor = iTextSharp.text.BaseColor.BLUE;
            cellcab11a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
            cellcab11a.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab11.AddCell(cellcab11a);
            Doc.Add(tcab11);

            if (txtTipoPersona1.Text.Trim().Equals("1"))
            {
                if (dtn.Tables[0].Rows[0]["SING_TIPO_EDAD_SOCIO"].ToString() == "2")
                {
                    PdfPCell celMenor = new PdfPCell(new Phrase(" ‟ Yo, " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_REPRES"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_REPRES"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES_REPRESENTANTE"].ToString()
                    + ", con C.I. Nro " + dtn.Tables[0].Rows[0]["SING_CEDULA_REPRESENTANTE"].ToString() + ", mayor de edad, domiciliado en la ciudad de "
                    + sCiudad + " en calidad de Tutor y/o Representante legal del menor " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString()
                    + " con C.I. Nro. " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + ", titular de la cuenta Infanto-Juvenil Nro." + dtipc.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString()
                    + ", declaro de forma libre y voluntaria, ser el único responsable de todos los actos y/o transacciones que se realicen en el presente y/o futuro a nombre de mi "
                    + "Representado, así como la recepción de notificaciones, emisión de pólizas y/o cualquier producto financiero que genere tributos para la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " ”\n", letravalor));
                    celMenor.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celMenor.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celMenor.Colspan = 2;
                    tsolIng5h.AddCell(celMenor);
                }
            }

            //PdfPCell celDecAut = new PdfPCell(new Phrase("* Deseo que el beneficio de Asistencia Social y de forma libre y voluntaria, autorizo a la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp
            //+ " para que realice el debido cobro de $1,20 (UNO CON 20/100 USD) de mi Cuenta de Ahorros, por concepto de Asistencia Social, para acceder a los beneficios del mismo.\n"
            //+ "Además autorizo incrementar el valor si lo determina el Consejo de Administración.\n", letravalor));
            //celDecAut.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //celDecAut.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            //celDecAut.Colspan = 2;

            PdfPCell celDecAut1 = new PdfPCell(new Phrase("* Declaro que en caso de fallecimiento mi voluntad es que los haberes que tenga en la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp
            + " se entreguen a las personas que describo a continuación: \n\n", letravalor));
            celDecAut1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDecAut1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celDecAut1.Colspan = 2;



            PdfPCell celDecAut2 = new PdfPCell(new Phrase("* Declaro que me comprometo a acatar el Estatuto de la  COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + "\n", letravalor));
            celDecAut2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDecAut2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celDecAut2.Colspan = 2;



            //PdfPCell celDecAut3 = new PdfPCell(new Phrase("Lugar y Fecha: " + sCiudad + ", " + Convert.ToDateTime(dt.Tables[0].Rows[0]["SING_FECSOLI"].ToString()).ToString("dd/MMMM/yyyy"), letravalor));
            //celDecAut3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //celDecAut3.HorizontalAlignment = Element.ALIGN_LEFT;
            //celDecAut3.Colspan = 2;

            //PdfPCell celDecAut3 = new PdfPCell(new Phrase("\n"
            //+ "   Nombres y Apellidos                                                               Parentesco                                                                  %\n\n\n"
            //+ "     ................................................................,                          ..................................................,                                  ..................\n\n\n"
            //+ "     ................................................................,                          ..................................................,                                  ..................\n\n\n"
            //+ "     ................................................................,                          ..................................................,                                  ..................\n\n\n", letravalor));
            //celDecAut3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //celDecAut3.HorizontalAlignment = Element.ALIGN_LEFT;
            //celDecAut3.Colspan = 2;

            //PdfPCell celDecAut4 = new PdfPCell(new Phrase("* Declaro, acepto y autorizo voluntariamente que de existir un remanente de los valores aportador por el fondo"
            //+ " de Asistencia Social, estos sean recapitalizados en la cuenta de Patrimonio de la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " de manera anual.\n\n", letravalor));
            //celDecAut4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //celDecAut4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            //celDecAut4.Colspan = 2;

            //PdfPCell celDecAut5 = new PdfPCell(new Phrase("* Declaro que receptare todo tipo de notificación información y documentos tributarios a los medios de contacto electrónicos proporcionados en esta declaración.\n\n", letravalor));
            //celDecAut5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //celDecAut5.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            //celDecAut5.Colspan = 2;

            PdfPCell celDecAut6 = new PdfPCell(new Phrase("* Declaro expresamente que tanto mi actividad, profesión u oficio entre otros es lícita, no ligadas con actividades"
            + " de narcotráfico, lavado de dinero o cualquier otra actividad tipificada en la Ley de Sustancias Estupefacientes y Psicotrópicas o en la Ley de Prevención,"
            + " Detección y Erradicación de delito de Lavado de Activos y del Financiamiento de Delitos.\n\n", letravalor));
            celDecAut6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDecAut6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celDecAut6.Colspan = 2;

            PdfPCell celDecAut7 = new PdfPCell(new Phrase("* Declaro que las transacciones que realice en la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp
            + " tendrán fuente y origen lícito, no provendrán de fondo obtenidos de forma ilegal o ilícita, ni tampoco serán destinados a ninguna actividad de está"
            + " naturaleza o relacionada con la producción, consumo, comercialización de Sustancias Estupefacientes y Psicotrópicas o cualquier otra actividad"
            + " delictiva tipificada en la Ley o Leyes vigentes.\n\n", letravalor));
            celDecAut7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDecAut7.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celDecAut7.Colspan = 2;

            PdfPCell celDecAut8 = new PdfPCell(new Phrase("* Declaro ser conocedor(a) de las disposiciones de la Ley para reprimir el Lavado de Activos, autorizo"
            + " expresamente a la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " a realizar el análisis y verificaciones necesarias, así como a las"
            + " autoridades competentes en caso de llegar a determinar la existencia de operaciones y/o transacciones inusuales o injustificadas.  En virtud"
            + " de lo autorizado, renuncio a instaurar por este motivo cualquier tipo de acción civil, penal o administrativa en contra de la COOPERATIVA DE AHORRO Y CRÉDITO "
            + objUse.SNomEmp + "\n\n", letravalor));
            celDecAut8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDecAut8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celDecAut8.Colspan = 2;

            PdfPCell celDecAut9 = new PdfPCell(new Phrase("* Declaro que la información conteida en este formulario es verdadera, completa y proporciona la información de modo"
            + " confiable y actualizada. Además declaro que es mi obligación actualizar anualmente mis datos personales, así como el comunicar y documentar de manera inmediata"
            + " a la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + ", cualquier cambio en la información que hubiese proporcionado.\n\n", letravalor));
            celDecAut9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDecAut9.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celDecAut9.Colspan = 2;

            PdfPCell celDecAut10 = new PdfPCell(new Phrase("* Autorizo a la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " o al funcionario (s) que la Cooperativa"
            + " designe para que se pueda comprobar la información proporcionada y para que consulte las veces que sean necesarias en los Buros de Créditos y/o Central de Riesgo, para que puedan conocer acerca de mi"
            + " desempeño como deudor y/o garante, mi capacidad de pago o para valorar el riesgo futuro.\n\n"
            + "Eximo a la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " de toda responsabilidad inclusive frente a terceros si esta declaratoria fuese falsa"
            + " o errónea.\n\n", letravalor));
            celDecAut10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDecAut10.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celDecAut10.Colspan = 2;

            if (txtTipoPersona1.Text.Trim().Equals("1"))
            {

                if (dtn.Tables[0].Rows[0]["MCLI_TIENE_SEGURO"].ToString().Trim().Equals("S"))
                {


                    tsolIng5h.AddCell(celDecAut1);
                    // Doc.Add(tsolIng5h);

                    if (dtSo.Tables[15].Rows.Count != 0)
                    {
                        for (int i = 0; i < dtSo.Tables[15].Rows.Count; i++)
                        {
                            PdfPCell cellBen = new PdfPCell(new Phrase("Nombres y Apellidos \n\n" + dtSo.Tables[15].Rows[i]["nombres_apellidos"].ToString().Trim(), letravalor));
                            cellBen.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            cellBen.HorizontalAlignment = Element.ALIGN_LEFT;

                            PdfPCell cellBen1 = new PdfPCell(new Phrase("Parentesco \n\n" + dtSo.Tables[15].Rows[i]["parentesco"].ToString().Trim(), letravalor));
                            cellBen1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            cellBen1.HorizontalAlignment = Element.ALIGN_LEFT;

                            PdfPCell cellBen2 = new PdfPCell(new Phrase("% \n\n\n" + dtSo.Tables[15].Rows[i]["porcentaje"].ToString().Trim(), letravalor));
                            cellBen2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            cellBen2.HorizontalAlignment = Element.ALIGN_LEFT;

                            tbenefi.AddCell(cellBen);
                            tbenefi.AddCell(cellBen1);
                            tbenefi.AddCell(cellBen2);

                        }

                        Doc.Add(tbenefi);
                    }

                }

            }


            tsolIng5h.AddCell(celDecAut2);
            //tsolIng5h.AddCell(celDecAut3);
            //tsolIng5h.AddCell(celDecAut4);
            //tsolIng5h.AddCell(celDecAut5);
            tsolIng5h.AddCell(celDecAut6);
            tsolIng5h.AddCell(celDecAut7);
            tsolIng5h.AddCell(celDecAut8);
            tsolIng5h.AddCell(celDecAut9);
            tsolIng5h.AddCell(celDecAut10);

            Doc.Add(tsolIng5h);

            Doc.NewPage();

            PdfPCell cellcab12 = new PdfPCell(new Phrase("REGISTRO DE FIRMAS", letraTabla));
            cellcab12.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cellcab12.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
            cellcab12.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab12.AddCell(cellcab12);
            tcab12.SpacingBefore = 10f;
            tcab12.SpacingAfter = 10f;

            PdfPCell cellcab12a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
            cellcab12a.BorderColor = iTextSharp.text.BaseColor.BLUE;
            cellcab12a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
            cellcab12a.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab12.AddCell(cellcab12a);
            Doc.Add(tcab12);

            if (dtn.Tables[0].Rows.Count > 0)
            {
                if (dtipc.Tables[0].Rows.Count > 0)
                {
                    PdfPCell celfirmas = new PdfPCell(new Phrase("Tipo de Cuenta :     " + dtipc.Tables[0].Rows[0]["tipo_cuenta"].ToString() + "  \n\n\n\n\n", letravalor));
                    celfirmas.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celfirmas.HorizontalAlignment = Element.ALIGN_LEFT;
                    celfirmas.Colspan = 2;
                    tsolIng5i.AddCell(celfirmas);

                    if (dtn.Tables[0].Rows[0]["SING_TIPO_EDAD_SOCIO"].ToString() == "1")//***VALIDA SI EL SOCIO ES MAYOR DE EDAD PARA LAS FIRMAS
                    {
                        if (dtipc.Tables[0].Rows[0]["tipo_firm_codigo"].ToString().Equals("2") || dtipc.Tables[0].Rows[0]["tipo_firm_codigo"].ToString().Equals("1"))
                        {
                            PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________\n"
                            + "Firma Titular\n"
                            + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                            + " " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n\n\n", letravalor));
                            celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celfirmasa.HorizontalAlignment = Element.ALIGN_CENTER;
                            tsolIng5i.AddCell(celfirmasa);


                            if (dtfirmante.Tables[0].Rows.Count > 0)
                            {
                                PdfPCell celfirmasb = new PdfPCell(new Phrase("________________________________\n"
                                + "Firma Adicional \n"
                                + " " + dtfirmante.Tables[0].Rows[0]["firmante"].ToString() + "\n"
                                + " " + dtfirmante.Tables[0].Rows[0]["firm_numero_id"].ToString() + "\n\n\n", letravalor));
                                celfirmasb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celfirmasb.HorizontalAlignment = Element.ALIGN_CENTER;
                                tsolIng5i.AddCell(celfirmasb);
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage("Cuenta con Firmas Indistintas, Tiene que ingresar firmante adicional...  ", "Informacion");
                                return;
                            }

                        }
                        else
                        {
                            PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________ \n\n"
                            + "Firma Titular\n"
                            + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                            + "" + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n\n\n", letravalor));
                            celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celfirmasa.HorizontalAlignment = Element.ALIGN_CENTER;
                            celfirmasa.Colspan = 2;

                            tsolIng5i.AddCell(celfirmasa);

                        }
                    }
                    else
                    {
                        //***FIRMAS DEL REPRESENTANTE CUANDO EL SOCIO ES MENOS DE EDAD
                        PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________ \n\n"
                           + "Firma Represenetante\n"
                           + dtn.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_REPRES"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_REPRES"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES_REPRESENTANTE"].ToString() + "\n"
                           + "" + dtn.Tables[0].Rows[0]["SING_CEDULA_REPRESENTANTE"].ToString() + "\n\n\n", letravalor));
                        celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celfirmasa.HorizontalAlignment = Element.ALIGN_CENTER;
                        celfirmasa.Colspan = 2;

                        tsolIng5i.AddCell(celfirmasa);
                    }


                    PdfPCell celFecSoli = new PdfPCell(new Phrase("Fecha Apertura: " + sCiudad + ", " + Convert.ToDateTime(dt.Tables[0].Rows[0]["SING_FECSOLI"].ToString()).ToString("dd/MMMM/yyyy"), letravalor));
                    celFecSoli.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celFecSoli.HorizontalAlignment = Element.ALIGN_LEFT;
                    celFecSoli.Colspan = 2;
                    tsolIng5i.AddCell(celFecSoli);
                }
            }
            else
            {
                PdfPCell celfirmas = new PdfPCell(new Phrase("                          ________________________________                              ________________________________\n\n"
                + "                                        Firma Representante 1                                                        Firma Representante 2\n"
                + "                            " + dtj.Tables[0].Rows[0]["SING_APELLIDO_REPRES1"].ToString() + " " + dtj.Tables[0].Rows[0]["SING_NOMBRE_REPRES1"].ToString()
                + "                                          " + dtj.Tables[0].Rows[0]["SING_APELLIDO_REPRES2"].ToString() + " " + dtj.Tables[0].Rows[0]["SING_NOMBRE_REPRES2"].ToString() + "\n"
                + "                                                  " + dtj.Tables[0].Rows[0]["SING_CEDULA_REP1"].ToString()
                + "                                                                   " + dtj.Tables[0].Rows[0]["SING_CEDULA_REP2"].ToString() + "  \n\n\n", letravalor));
                celfirmas.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celfirmas.HorizontalAlignment = Element.ALIGN_LEFT;
                celfirmas.Colspan = 2;

                //PdfPCell celfirmasa = new PdfPCell(new Phrase("                          ________________________________                              ________________________________\n\n"
                //+ "                            Presidente de Cons. Administración                                                     Secretario(a)", letravalor));
                //celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celfirmasa.HorizontalAlignment = Element.ALIGN_LEFT;
                //celfirmasa.Colspan = 2;

                PdfPCell celFecSoli = new PdfPCell(new Phrase("Lugar y Fecha: " + sCiudad + ", " + Convert.ToDateTime(dt.Tables[0].Rows[0]["SING_FECSOLI"].ToString()).ToString("dd/MMMM/yyyy"), letravalor));
                celFecSoli.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celFecSoli.HorizontalAlignment = Element.ALIGN_LEFT;
                celFecSoli.Colspan = 2;

                tsolIng5i.AddCell(celfirmas);
                //  tsolIng5i.AddCell(celfirmasa);
                tsolIng5i.AddCell(celFecSoli);

            }

            Doc.Add(tsolIng5i);


            PdfPCell cellcab13 = new PdfPCell(new Phrase("PARA USO EXCLUSIVO DE LA COOPERATIVA", letraTabla));
            cellcab13.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cellcab13.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
            cellcab13.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab13.AddCell(cellcab13);
            tcab13.SpacingBefore = 10f;
            tcab13.SpacingAfter = 10f;

            PdfPCell cellcab13a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
            cellcab13a.BorderColor = iTextSharp.text.BaseColor.BLUE;
            cellcab13a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
            cellcab13a.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab13.AddCell(cellcab13a);
            Doc.Add(tcab13);

            PdfPCell celUsoCoop = new PdfPCell(new Phrase("Declaro que se ha revisado la razonabilidad de la información proporcionada por la persona"
            + " natural y que he verificado la documentación e información ortorgada.\n\n\n"
            + "Nombre:  " + objUse.SNomApe + " \n\n"
            + "Cargo:   " + objUse.SCodigoRol + "\n\n\n\n\n", letravalor));
            celUsoCoop.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celUsoCoop.HorizontalAlignment = Element.ALIGN_LEFT;
            celUsoCoop.Colspan = 2;

            PdfPCell celUsoCoop1 = new PdfPCell(new Phrase(" ---------------------------------------------- \n"
            + "firma", letravalor));
            celUsoCoop1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celUsoCoop1.HorizontalAlignment = Element.ALIGN_CENTER;
            //celUsoCoop1.Colspan = 2;

            PdfPCell celUsoCoop1a = new PdfPCell(new Phrase(" ---------------------------------------------- \n"
            + "Autoriza: Jefe de Agencia\n"
            + objUse.SNomAge, letravalor));
            celUsoCoop1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celUsoCoop1a.HorizontalAlignment = Element.ALIGN_CENTER;
            //celUsoCoop1a.Colspan = 2;

            PdfPCell celUsoCoop2 = new PdfPCell(new Phrase("Fecha Impresión: " + DateTime.Now.ToString("dddd, dd MMMM/yyyy HH:mm:ss zzz "), letravalor));
            celUsoCoop2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celUsoCoop2.HorizontalAlignment = Element.ALIGN_LEFT;
            celUsoCoop2.Colspan = 2;

            tsolIng5j.AddCell(celUsoCoop);
            tsolIng5j.AddCell(celUsoCoop1);
            tsolIng5j.AddCell(celUsoCoop1a);
            tsolIng5j.AddCell(celUsoCoop2);

            Doc.Add(tsolIng5j);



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
    }
    */

    private void DatosRegistroCivil(string sNumeroCedula, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sPV_Error;

        try
        {
            DataSet ds = (new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).CargarDatosRegistroCivil(sNumeroCedula, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    txtApellidoPat.Text = ds.Tables[0].Rows[0]["APELLIDO_PAT"].ToString();
                    txtApellidoMat.Text = ds.Tables[0].Rows[0]["APELLIDO_MAT"].ToString();
                    txtNombres.Text = ds.Tables[0].Rows[0]["NOMBRE1"].ToString() + " " + ds.Tables[0].Rows[0]["NOMBRE2"].ToString();

                    txtCodigoLugarNac.Text = ds.Tables[0].Rows[0]["CODIGO_LUGAR_NACI"].ToString();
                    txtNombreLugar.Text = ds.Tables[0].Rows[0]["LUGAR_NACIMIENTO"].ToString();

                    txtFecha.Text = ds.Tables[0].Rows[0]["FECHA_NACIMIENTO"].ToString();

                    ddlEsCivilSocio.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_ESTADO_CIVIL"].ToString();

                    optSexo.SelectedValue = ds.Tables[0].Rows[0]["GENERO"].ToString();

                    cmbProfesion.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_PROFESION"].ToString();
                    cmbProfesion_SelectedIndexChanged(null, null);

                    txtObservacionProf.Text = ds.Tables[0].Rows[0]["PROFESION"].ToString();

                    txtCodParrDir.Text = ds.Tables[0].Rows[0]["CODIGO_DOMICILIO"].ToString();
                    txtNomParrDir.Text = ds.Tables[0].Rows[0]["DOMICILIO"].ToString();

                    txtCallePrincipal.Text = ds.Tables[0].Rows[0]["CALLE"].ToString();

                    txtNumero.Text = ds.Tables[0].Rows[0]["NUMERO_CASA"].ToString();

                    //****DATOS DEL CONYUGE**
                    if (ddlEsCivilSocio.SelectedValue.Length == 1)
                    {
                        txtNombresConyuge.Text = "";
                        txtApellidosConyuge.Text = "";

                        txtNombresConyuge.Text = ds.Tables[0].Rows[0]["NOBRE1_CONY"].ToString() + " " + ds.Tables[0].Rows[0]["NOBRE2_CONY"].ToString();
                        txtApellidosConyuge.Text = ds.Tables[0].Rows[0]["APELLIDO_PAT_CONY"].ToString() + " " + ds.Tables[0].Rows[0]["APELLIDO_MAT_CONY"].ToString();
                    }
                    Byte[] bytes = ((byte[])(ds.Tables[0].Rows[0]["FIRMA"]));
                    string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                    ImgFotoFirma.ImageUrl = "data:image/png;base64," + base64String;

                    Byte[] bytes1 = ((byte[])(ds.Tables[0].Rows[0]["FOTOGRAFIA"]));
                    string base64String1 = Convert.ToBase64String(bytes1, 0, bytes1.Length);
                    ImgFotoSocio.ImageUrl = "data:image/png;base64," + base64String1;
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : CARGAR DATOS REGISTRO CIVIL";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : CARGAR DATOS REGISTRO CIVIL";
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

            sEtiqueta = "Exception :CARGAR DATOS REGISTRO CIVIL";
            sMensajeError = "Ha ocurrido un error al momento de cargar los datos del Registro Civil..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void ConsultaRegistroCivil()
    {
        try
        {
            string sPV_Error, sMensajeError, sEtiqueta;

            string sCalle, sCodigoError, sCondicionCedulado, sConyuge, sDomicilio, sError, sEstadoCivil, sFechaCedulacion, sFechaFallecimiento,
                   sFechaMatrimonio, sFechaNacimiento, sInstruccion, sLugarNacimiento, sNUI_Out, sNacionalidad, sNombre, sNombreMadre,
                   sNombrePadre, sNumeroCasa, sProfesion, sSexo, sErrorCapa;

            byte[] sFirma, sFotografia;

            DataSet ds = (new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).DatosAccesoWebservices(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (txtCedualRucRC.Text.Length == 0)
                    {
                        ModalPopupExtender4.Show();
                        lblMensajeRC.Text = "Tiene que ingresar el Número de Cédula o RUC.";
                        return;
                    }

                    if (txtCodigoDactilarRC.Text.Length == 0)
                    {
                        ModalPopupExtender4.Show();
                        lblMensajeRC.Text = "Tiene que Ingresar el Codigo Dactilar.";
                        return;
                    }


                    if (ds.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString().Length == 0 || ds.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString().Length == 0 ||
                       ds.Tables[0].Rows[0]["USUARIO"].ToString().Length == 0 || ds.Tables[0].Rows[0]["CONTRASENA"].ToString().Length == 0)
                    {
                        lblMensajeRC.Text = "Tiene que configurar los parámetros en la tabla --SIFV_PARAM_REGISTRO_CIVIL--";
                        return;
                    }

                    ClaseRegistroCIVIL.BusquedaPorNUIIndividual(ds.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString(),
                                                                ds.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString(),
                                                                ds.Tables[0].Rows[0]["USUARIO"].ToString(),
                                                                ds.Tables[0].Rows[0]["CONTRASENA"].ToString(), txtCedualRucRC.Text, txtCodigoDactilarRC.Text,

                                                                out sCalle, out sCodigoError, out sCondicionCedulado, out sConyuge,
                                                                out sDomicilio, out sError, out sEstadoCivil, out sFechaCedulacion,
                                                                out sFechaFallecimiento, out sFechaMatrimonio, out sFechaNacimiento,
                                                                out sFirma, out sFotografia, out sInstruccion, out sLugarNacimiento,
                                                                out sNUI_Out, out sNacionalidad, out sNombre, out sNombreMadre,
                                                                out sNombrePadre, out sNumeroCasa, out sProfesion, out sSexo, out sErrorCapa);
                    if (sErrorCapa.Length == 0)
                    {
                        if (sCodigoError == "000")
                        {
                            if ((new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).GuardarDatosRegistroCivil(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                                      txtCedualRucRC.Text, txtCodigoDactilarRC.Text, sNombre, sLugarNacimiento, sFechaNacimiento, sFechaCedulacion,
                                                                                                      sFechaFallecimiento, sFechaMatrimonio, sInstruccion, sProfesion, sSexo, sEstadoCivil, sNacionalidad, sDomicilio,
                                                                                                      sCalle, sNumeroCasa, sCondicionCedulado, sConyuge, sNombreMadre, sNombrePadre, sFirma, sFotografia,
                                                                                                      out sPV_Error, out sError))
                            {
                                if (sPV_Error.Length == 0)
                                {
                                    //*****CARGA LOS DATOS DEL REGISTRO CIVIL
                                    DatosRegistroCivil(txtCedualRucRC.Text, out sMensajeError, out sEtiqueta);
                                    if (sMensajeError.Length != 0)
                                    {
                                        ModalPopupExtender4.Show();
                                        lblMensajeRC.Text = sEtiqueta + "<br>" + sMensajeError;
                                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta + "  " + sMensajeError, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                        return;
                                    }

                                    ModalPopupExtender4.Show();
                                    lblMensajeRC.Text = "Consulta realizada con Exito...";
                                }
                                else
                                {
                                    ModalPopupExtender4.Show();
                                    //lblMensajeRC.Text = "MENSAJE BD : GUARDAR DATOS REGISTRO CIVIL<br>" + sPV_Error;
                                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DATOS REGISTRO CIVIL", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                    if (sMensajeErrorAUDI.Length == 0)
                                    {
                                        lblMensajeRC.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " MENSAJE_BD : GUARDAR DATOS REGISTRO CIVIL " + sPV_Error;

                                        return;
                                    }
                                    else
                                    {

                                        lblMensajeRC.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                                        return;
                                    }
                                }
                            }
                            else
                            {
                                ModalPopupExtender4.Show();
                                //lblMensajeRC.Text = "ERROR : GUARDAR DATOS REGISTRO CIVIL<br>" + sError;
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DATOS REGISTRO CIVIL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    lblMensajeRC.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : GUARDAR DATOS REGISTRO CIVIL " + sError;

                                    return;
                                }
                                else
                                {

                                    lblMensajeRC.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                                    return;
                                }

                            }
                        }
                        else
                        {
                            ModalPopupExtender4.Show();
                            //  lblMensajeRC.Text = "MENSAJE ERROR: REGISTRO CIVIL<br>" + sError;
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : REGISTRO CIVIL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                lblMensajeRC.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : REGISTRO CIVIL " + sError;

                                return;
                            }
                            else
                            {

                                lblMensajeRC.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                                return;
                            }
                        }
                    }
                    else
                    {
                        ModalPopupExtender4.Show();
                        //lblMensajeRC.Text = "Exception : CAPA clsRegistroCivil<br>" + sErrorCapa;
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CAPA clsRegistroCivil", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            lblMensajeRC.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : CAPA clsRegistroCivil " + sError;

                            return;
                        }
                        else
                        {

                            lblMensajeRC.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                            return;
                        }
                    }
                }
                else
                {
                    ModalPopupExtender4.Show();
                    //lblMensajeRC.Text = "MENSAJE BD : OBTENER DATOS ACCESO<br>" + sPV_Error;
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : OBTENER DATOS ACCSESO", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        lblMensajeRC.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " MENSAJE_BD : OBTENER DATOS ACCESO " + sPV_Error;

                        return;
                    }
                    else
                    {

                        lblMensajeRC.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                        return;
                    }
                }
            }
            else
            {
                ModalPopupExtender4.Show();
                //lblMensajeRC.Text = "ERROR : OBTENER DATOS ACCESO<br>" + sError;
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : OBTENER DATOS ACCSESO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensajeRC.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : OBTENER DATOS ACCESO " + sError;

                    return;
                }
                else
                {

                    lblMensajeRC.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            ModalPopupExtender4.Show();

            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            /*lblMensajeRC.Text = "Exception : CONSULTA REGISTRO CIVIL<br>" + "Ha ocurrido un error al momento de Verificar la Información" + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName;*/

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA REGISTRO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeRC.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : CONSULTA REGISTRO " + ex.Message;

                return;
            }
            else
            {

                lblMensajeRC.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }


        }
    }
    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        ConsultaRegistroCivil();
    }

    void omb_NO2ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;

        //*****CARGA LOS DATOS DEL REGISTRO CIVIL
        DatosRegistroCivil(txtCedualRucRC.Text, out sMensajeError, out sEtiqueta);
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

    protected void btnRegistroCivil_Click(object sender, EventArgs e)
    {
        lblMensajeRC.Text = "";
        txtCedualRucRC.Text = "";
        txtCodigoDactilarRC.Text = "";

        if (txtTipoPersona.Text == "1")
        {
            txtCedualRucRC.Text = txtNumeroId.Text;
            ModalPopupExtender4.Show();
        }
        else
        {
            OKMessageBox1.ShowMessage("Solo se puede realizar consultas de Personas Naturales en el Registro Civil.");
        }
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        string sPV_Error, sExiste, sMensajeConsulta;

        try
        {
            lblMensajeRC.Text = "";

            DataSet dsConsulta = (new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).ConsultaDatos(txtCedualRucRC.Text, out sExiste, out sMensajeConsulta, out sPV_Error, out sError);
            {
                if (sExiste == "S")
                {
                    SINOMessageBox2.ShowMessage(sMensajeConsulta + "<br>" + "¿Desea realizar la consulta nuevamente?");
                }
                else
                {
                    ConsultaRegistroCivil();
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VERIFICA DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VERIFICA DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void NuevoConyuge()
    {
        cmbTipoIDConyugue.SelectedIndex = 0;
        //txtNumeroIdConyuge.Text = null;
        txtNombresConyuge.Text = null;
        txtApellidosConyuge.Text = null;
        optSexoConyuge.SelectedIndex = 0;
        txtFechaNacimientoConyu.Text = null;
        txtCodigoLugarNaciConyu.Text = null;
        txtNombreLugarConyu.Text = null;
        cmbProfesionConyuge.SelectedIndex = 0;
        cmbProfesionConyuge_SelectedIndexChanged(null, null);
        txtCodigoSectorConyu.Text = null;
        txtProfesionConyuge.Text = null;
        txtCodigoSubSectorConyu.Text = null;
        try
        {
            cmbSubSectorConyu.DataSource = "";
            cmbSubSectorConyu.DataBind();
        }
        catch (Exception ex) { }
        txtCodigoIndustriaConyuge.Text = null;

        try
        {
            cmbIndustriaConyuge.DataSource = "";
            cmbIndustriaConyuge.DataBind();
        }
        catch (Exception ex) { }
        txtCodigoIndustriaConyuge.Text = null;
        cmbInstrccionConyuge.SelectedIndex = 0;
        cmbInstrccionConyuge_SelectedIndexChanged(null, null);
        txtIngresosConyuge.Text = null;
        txtLugarTrabajoConyuge.Text = null;
    }

    private void DatosConyuge(out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error;

        sEtiqueta = "";
        sMensajeError = "";

        ds = null;

        try
        {
            ds = (new clsMantenimiento((objGeneral)Session["servidor"])).DatosConyuge(txtNumeroIdConyuge.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : DATOS CONYUGE";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS CONYUGE";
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

            sEtiqueta = "Exception : DATOS CONYUGE";
            sMensajeError = "Ha ocurrido un error al momento de cargar los datos de conyuge" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }


    protected void ddlEsCivilSocio_SelectedIndexChanged(object sender, EventArgs e)
    {
        NuevoConyuge();
        txtNumeroIdConyuge.Text = null;
        divDatosConyuge.Visible = false;
        divDireccionConyuge.Visible = false;

        if (ddlEsCivilSocio.SelectedValue == "1" || ddlEsCivilSocio.SelectedValue == "5")
        {
            divDatosConyuge.Visible = true;
            divDireccionConyuge.Visible = true;
            limpiarCabeceraDirCony();
        }
    }

    protected void btnDatosConyuge_Click(object sender, EventArgs e)
    {
        try
        {
            string sApellidoPaterno = "", sApellidoMaterno = "", sNombre1 = "", sNombre2 = "";
            if (txtNumeroIdConyuge.Text.Length != 0)
            {
                if (txtCodigoSectorConyu.Text.Length == 0 && txtCodigoSubSectorConyu.Text.Length == 0)
                    NuevoConyuge();
                DataSet ds = null;
                string sMenajeError, sEtiqueta;

                if (cmbTipoIDConyugue.SelectedValue == "C")
                {
                    DatosConyuge(out ds, out sMenajeError, out sEtiqueta);
                    if (sMenajeError.Length == 0)
                    {
                        if (ds.Tables[0].Rows.Count != 0)
                        {
                            char[] delimiterChars = { ' ' };
                            string[] words = ds.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString().Split(delimiterChars);

                            try
                            {
                                sApellidoPaterno = words[0];
                            }
                            catch (Exception ex) { sApellidoPaterno = ""; }

                            try
                            {
                                sApellidoMaterno = words[1];
                            }
                            catch (Exception ex) { sApellidoMaterno = ""; }

                            try
                            {
                                sNombre1 = words[2];
                            }
                            catch (Exception ex) { sNombre1 = ""; }

                            try
                            {
                                sNombre2 = words[3];
                            }
                            catch (Exception ex) { sNombre2 = ""; }


                            txtApellidosConyuge.Text = sApellidoPaterno + " " + sApellidoMaterno;
                            txtNombresConyuge.Text = sNombre1 + " " + sNombre2;

                            if (ds.Tables[0].Rows[0]["MCLI_SEXO"].ToString() == "MASCULINO")
                                optSexoConyuge.SelectedValue = "M";
                            else
                                optSexoConyuge.SelectedValue = "F";

                            txtFechaNacimientoConyu.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["MCLI_FECNACI"].ToString()).ToString("dd/MM/yyyy");

                            txtCodigoLugarNaciConyu.Text = ds.Tables[0].Rows[0]["MCLI_LUGNACI"].ToString();
                            txtNombreLugarConyu.Text = ds.Tables[0].Rows[0]["NOMBRE_LUGNACI"].ToString();

                            cmbProfesionConyuge.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_PROFESION"].ToString();
                            cmbProfesionConyuge_SelectedIndexChanged(null, null);

                            txtCodigoSectorConyu.Text = ds.Tables[0].Rows[0]["CODIGO_SECTOR_TRAB"].ToString();
                            txtProfesionConyuge.Text = ds.Tables[0].Rows[0]["NOMBRE_SECTOR_TRAB"].ToString();

                            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_SUBSECTOR(txtCodigoSectorConyu.Text, out sError);
                            cmbSubSectorConyu.DataValueField = "codigo";
                            cmbSubSectorConyu.DataTextField = "descripcion";
                            cmbSubSectorConyu.DataSource = dt.Tables[0];
                            cmbSubSectorConyu.DataBind();

                            cmbSubSectorConyu.SelectedValue = ds.Tables[0].Rows[0]["COD_SUBSECTOR_TRAB"].ToString();
                            txtCodigoSubSectorConyu.Text = ds.Tables[0].Rows[0]["COD_SUBSECTOR_TRAB"].ToString();

                            DataSet dt1 = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_INDUSTRIA(txtCodigoSectorConyu.Text, txtCodigoSubSectorConyu.Text, out sError);
                            cmbIndustriaConyuge.DataValueField = "codigo";
                            cmbIndustriaConyuge.DataTextField = "descripcion";
                            cmbIndustriaConyuge.DataSource = dt1.Tables[0];
                            cmbIndustriaConyuge.DataBind();

                            cmbIndustriaConyuge.SelectedValue = ds.Tables[0].Rows[0]["COD_IND_NIVEL1_TRAB"].ToString();
                            txtCodigoIndustriaConyuge.Text = ds.Tables[0].Rows[0]["COD_IND_NIVEL1_TRAB"].ToString();

                            cmbInstrccionConyuge.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_INSTRUCCION"].ToString();
                            cmbInstrccionConyuge_SelectedIndexChanged(null, null);

                            txtIngresosConyuge.Text = ds.Tables[0].Rows[0]["ingresos_conyuge"].ToString();
                            txtLugarTrabajoConyuge.Text = ds.Tables[0].Rows[0]["DIRECCION_TRAB"].ToString();

                            dtInfoSocio dtinfo = new dtInfoSocio();
                            dtinfo.direccionconyu.Merge(ds.Tables[1]);

                            grdDireccionConyu.DataSource = dtinfo.direccionconyu;
                            grdDireccionConyu.DataBind();

                        }
                        else
                        {
                            (new clsDatosRegistroCivil()).DatosRegistroCivil((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], txtNumeroIdConyuge.Text, "", "N", out ds, out sMenajeError, out sEtiqueta);
                            if (sMenajeError.Length == 0)
                            {
                                txtNombresConyuge.Text = ds.Tables[0].Rows[0]["NOMBRE1"].ToString() + " " + ds.Tables[0].Rows[0]["NOMBRE2"].ToString();
                                txtApellidosConyuge.Text = ds.Tables[0].Rows[0]["APELLIDO_PAT"].ToString() + " " + ds.Tables[0].Rows[0]["APELLIDO_MAT"].ToString();

                                optSexoConyuge.SelectedValue = ds.Tables[0].Rows[0]["GENERO"].ToString();
                                txtFechaNacimientoConyu.Text = ds.Tables[0].Rows[0]["FECHA_NACIMIENTO"].ToString();

                                txtCodigoLugarNaciConyu.Text = ds.Tables[0].Rows[0]["CODIGO_LUGAR_NACI"].ToString();
                                txtNombreLugarConyu.Text = ds.Tables[0].Rows[0]["LUGAR_NACIMIENTO"].ToString();

                                cmbProfesionConyuge.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_PROFESION"].ToString();
                                cmbProfesionConyuge_SelectedIndexChanged(null, null);
                            }
                            else
                            {
                                NuevoConyuge();
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMenajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
                        NuevoConyuge();
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMenajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
                NuevoConyuge();
            }
        }
        catch (Exception ex)
        {
            NuevoConyuge();
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS CONYUGUE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS CONYUGUE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtCelularNumero_TextChanged(object sender, EventArgs e)
    {
        Regex rex = new Regex("(09){1}[0-9]{8,8}$");
        if (!rex.IsMatch(txtCelularNumero.Text))
        {
            if (txtCelularNumero.Text.Substring(0, 2).Equals("09") && txtCelularNumero.Text.Length > 10)
            {
                OKMessageBox1.ShowMessage("Formato no válido " + txtCelularNumero.Font.Bold + " Tiene mas de 10 numeros.");
                txtCelularNumero.Text = "";
            }
            else
            {
                if (txtCelularNumero.Text.Substring(0, 2).Equals("09") && txtCelularNumero.Text.Length < 10)
                {
                    OKMessageBox1.ShowMessage("Formato no válido " + txtCelularNumero.Text + " Tiene menos de 10 numeros.");
                    txtCelularNumero.Text = "";
                }
                else
                {
                    if (txtCelularNumero.Text.Substring(0, 2) != "09")
                    {
                        OKMessageBox1.ShowMessage("Formato no válido " + txtCelularNumero.Text + " Debe iniciar con (09) ");
                        txtCelularNumero.Text = "";
                    }

                }
            }

        }
    }


    protected void txtTelefonos_TextChanged(object sender, EventArgs e)
    {
        Regex rex = new Regex("^\\d{ 7, 7 }$");
        if (!rex.IsMatch(txtTelefonos.Text))
        {
            if (txtTelefonos.Text.Length > 7)
            {
                OKMessageBox1.ShowMessage("Formato no válido " + txtTelefonos.Font.Bold + " Solo puede ingresar 7 numeros a un telefono convencional");
            }

            if (txtTelefonos.Text.Length < 7)
            {
                OKMessageBox1.ShowMessage("Formato no válido " + txtTelefonos.Text + " Tiene menos de 7 números.");
            }

            if (txtTelefonos.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Formato no válido no ingreso valores");
            }

        }
    }

    protected void txtTrabPrinTelefono_TextChanged(object sender, EventArgs e)
    {
        Regex rex = new Regex("^\\d{ 7, 7 }$");
        if (!rex.IsMatch(txtTrabPrinTelefono.Text))
        {
            if (txtTrabPrinTelefono.Text.Length > 7)
            {
                OKMessageBox1.ShowMessage("Formato no válido " + txtTrabPrinTelefono.Font.Bold + " Solo puede ingresar 7 numeros a un telefono convencional");
            }

            if (txtTrabPrinTelefono.Text.Length < 7)
            {
                OKMessageBox1.ShowMessage("Formato no válido " + txtTrabPrinTelefono.Text + " Tiene menos de 7 números.");
            }

            if (txtTrabPrinTelefono.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Formato no válido no ingreso valores");
            }

        }
    }

    protected void txtTrabSecTelefono_TextChanged(object sender, EventArgs e)
    {
        Regex rex = new Regex("^\\d{ 7, 7 }$");
        if (!rex.IsMatch(txtTrabSecTelefono.Text))
        {
            if (txtTrabSecTelefono.Text.Length > 7)
            {
                OKMessageBox1.ShowMessage("Formato no válido " + txtTrabSecTelefono.Font.Bold + " Solo puede ingresar 7 numeros a un telefono convencional");
            }

            if (txtTrabSecTelefono.Text.Length < 7)
            {
                OKMessageBox1.ShowMessage("Formato no válido " + txtTrabSecTelefono.Text + " Tiene menos de 7 números.");
            }

            if (txtTrabSecTelefono.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Formato no válido no ingreso valores");
            }

        }
    }

    protected void txtRefPTelefono_TextChanged(object sender, EventArgs e)
    {
        Regex rex = new Regex("^\\d{ 7, 7 }$");
        if (!rex.IsMatch(txtRefPTelefono.Text))
        {
            if (txtRefPTelefono.Text.Length > 7)
            {
                OKMessageBox1.ShowMessage("Formato no válido " + txtRefPTelefono.Font.Bold + " Solo puede ingresar 7 numeros a un telefono convencional");
            }

            if (txtRefPTelefono.Text.Length < 7)
            {
                OKMessageBox1.ShowMessage("Formato no válido " + txtRefPTelefono.Text + " Tiene menos de 7 números.");
            }

            if (txtRefPTelefono.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Formato no válido no ingreso valores");
            }

        }
    }

    protected void txtRefCTelefono_TextChanged(object sender, EventArgs e)
    {
        Regex rex = new Regex("^\\d{ 7, 7 }$");
        if (!rex.IsMatch(txtRefCTelefono.Text))
        {
            if (txtRefCTelefono.Text.Length > 7)
            {
                OKMessageBox1.ShowMessage("Formato no válido " + txtRefCTelefono.Font.Bold + " Solo puede ingresar 7 numeros a un telefono convencional");
            }

            if (txtRefCTelefono.Text.Length < 7)
            {
                OKMessageBox1.ShowMessage("Formato no válido " + txtRefCTelefono.Text + " Tiene menos de 7 números.");
            }

            if (txtRefCTelefono.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Formato no válido no ingreso valores");
            }

        }
    }

    protected void txtRefRedTelefono_TextChanged(object sender, EventArgs e)
    {
        Regex rex = new Regex("^\\d{ 7, 7 }$");
        if (!rex.IsMatch(txtRefRedTelefono.Text))
        {
            if (txtRefRedTelefono.Text.Length > 7)
            {
                OKMessageBox1.ShowMessage("Formato no válido " + txtRefRedTelefono.Font.Bold + " Solo puede ingresar 7 numeros a un telefono convencional");
            }

            if (txtRefRedTelefono.Text.Length < 7)
            {
                OKMessageBox1.ShowMessage("Formato no válido " + txtRefRedTelefono.Text + " Tiene menos de 7 números.");
            }

            if (txtRefRedTelefono.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Formato no válido no ingreso valores");
            }

        }
    }

    #region DATOS ACTUALIZADOS

    private void _guardarActualizar(string sAccion, string sSecuencia, string sImprime, DataTable dt, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError = "";

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if ((new clsMantenimiento((objGeneral)Session["servidor"])).GuardarInfoActualiza(sAccion, txtCodigoSocio.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                        ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                        ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                        sSecuencia, sImprime, dt, out sPVError, out sError))
            {
                if (sPVError.Trim().Length != 0)
                {
                    sEtiqueta = "MENSAJE BD : GUARDAR INFO. MOD.";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR INFO. MOD.";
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

            sEtiqueta = "Exception :  GUARDAR INFO. MOD.";
            sMensajeError = "Ha ocurrido un error al momento de guardar la información" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void _genSecuencia(out string sSecuencia, out string sMensajeError, out string sEtiqueta)
    {
        sSecuencia = "";

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select SEQ_ACTUALIZA_INFO_SOCIO.NEXTVAL secuencia from dual", out sError));
            if (sError.Length == 0)
            {
                sSecuencia = ds.Tables[0].Rows[0]["secuencia"].ToString();
            }
            else
            {
                sEtiqueta = "ERROR : GENERAR SECUENCIA";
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

            sEtiqueta = "Exception :  GENERAR SECUENCIA";
            sMensajeError = "Ha ocurrido un error al momento de generar la secuencia." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void imprimirPDFDataosModAutorizacion(string imprime, out string nombreDocumento, out string rutaArchivo, out string mensajeError, out string etiqueta)
    {
        string Mensaje, sModSecuencia = "";
        DataSet dsInfoSuc, dsInfoUsu, dtj;

        etiqueta = "";
        mensajeError = "";
        rutaArchivo = "";
        nombreDocumento = "";

        try
        {
            r2d2 r = new r2d2();


            DataSet dsNomSocio = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select f_nombre_socio(" + txtCodigoSocio.Text + ") nombre_socio from dual", out sError));
            if (sError.Length != 0)
            {
                etiqueta = "ERROR : NOMBRE SOCIO";
                mensajeError = sError;
                return;
            }


            DataSet dtSo = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_RECUPERA_SOCIOS(txtCodigoSocio.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out Mensaje, out sError);
            if (sError.Length != 0)
            {
                etiqueta = "ERROR : DATOS SOCIOS";
                mensajeError = sError;
                return;
            }

            if (dtSo.Tables[0].Rows[0]["MOD_SECUENCIA"].ToString().Length > 0)
            {
                sModSecuencia = dtSo.Tables[0].Rows[0]["MOD_SECUENCIA"].ToString();
            }

            if (dtSo.Tables[0].Rows[0]["MOD_SUCURSAL"].ToString().Length > 0)
            {
                dsInfoSuc = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select* from sifv_sucursales where codigo_sucursal = " + dtSo.Tables[0].Rows[0]["MOD_SUCURSAL"].ToString(), out sError));
            }
            else
            {
                dsInfoSuc = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select* from sifv_sucursales where codigo_sucursal = " + ((objUsario)Session["usuarios"]).SCodSuc, out sError));
            }

            if (sError.Length != 0)
            {
                etiqueta = "ERROR : INFORMACIÓN SUCURSAL";
                mensajeError = sError;
                return;
            }

            if (dtSo.Tables[0].Rows[0]["MOD_USUARIO"].ToString().Length > 0)
            {
                dsInfoUsu = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select usu_apellidos || ' ' || usu_nombres nombre_usuario, usu_cargo  from sifv_usuarios_sistema where codigo_usuario = " + dtSo.Tables[0].Rows[0]["MOD_USUARIO"].ToString(), out sError));
            }
            else
            {
                dsInfoUsu = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select usu_apellidos || ' ' || usu_nombres nombre_usuario, usu_cargo  from sifv_usuarios_sistema where codigo_usuario = " + ((objUsario)Session["usuarios"]).SCodigoUser, out sError));
            }
            if (sError.Length != 0)
            {
                etiqueta = "ERROR : DATOS USUARIO";
                mensajeError = sError;
                return;
            }


            DataSet dtn = (new clsInformacion((objGeneral)Session["servidor"])).p_bsolingre_natural(txtCodigoSocio.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length != 0)
            {
                etiqueta = "ERROR : DATOS SOCIOS DIRECCIÓN";
                mensajeError = sError;
                return;
            }

            dtj = (new clsInformacion((objGeneral)Session["servidor"])).p_bsolingre_juridica(((objUsario)Session["usuarios"]).SCodigoEmp, txtCodigoSocio.Text, out sError);
            if (sError.Length != 0)
            {
                etiqueta = "ERROR : DATOS SOCIOS DIRECCIÓN PERSONA JURIDICA";
                mensajeError = sError;
                return;
            }


            string sIP = DateTime.Now.Ticks.ToString();
            string fic = r.pathTemp + @"temp\ImpAutorizacion_" + sIP + ".pdf";
            rutaArchivo = fic;
            nombreDocumento = "ImpAutorizacion_" + txtCodigoSocio.Text + "_" + sIP;

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            iTextSharp.text.Document Doc = new iTextSharp.text.Document();

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();
            Doc.Open();

            Font letraContenido = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);
            Font letraBold = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
            Font letraSubt = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
            Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.NORMAL);
            Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.NORMAL);
            Font letraTitulos = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);

            Font letracabs = FontFactory.GetFont(FontFactory.COURIER, 8, Font.ITALIC, BaseColor.WHITE);


            PdfPTable tTitulo = new PdfPTable(3);
            tTitulo.WidthPercentage = 100;
            tTitulo.TotalWidth = page.Width - 90;
            tTitulo.LockedWidth = true;
            tTitulo.HorizontalAlignment = 0;
            float[] widthstTitulo = new float[] { .3f, .3f, .2f };
            tTitulo.SetWidths(widthstTitulo);
            tTitulo.SpacingBefore = 50f;

            PdfPCell celltit = new PdfPCell(new Phrase("\nAUTORIZACIÓN DE ACTUALIZACIÓN DE INFORMACIÓN\n\n", letraTitulos));
            celltit.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celltit.HorizontalAlignment = Element.ALIGN_CENTER;
            celltit.Colspan = 3;
            tTitulo.AddCell(celltit);

            PdfPCell celltit1 = new PdfPCell(new Phrase("", letraContenido));
            celltit1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celltit1.HorizontalAlignment = Element.ALIGN_LEFT;
            celltit1.Colspan = 2;
            tTitulo.AddCell(celltit1);

            PdfPCell celltit2 = new PdfPCell(new Phrase("FO-OP-021 V:001", letraContenido));
            celltit2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celltit2.HorizontalAlignment = Element.ALIGN_CENTER;
            tTitulo.AddCell(celltit2);

            Doc.Add(tTitulo);

            PdfPTable tContenido = new PdfPTable(1);
            tContenido.WidthPercentage = 100;
            tContenido.TotalWidth = page.Width - 90;
            tContenido.LockedWidth = true;
            tContenido.HorizontalAlignment = 0;
            float[] widthstContenido = new float[] { .5f };
            tContenido.SetWidths(widthstContenido);
            tContenido.SpacingBefore = 20f;

            if (dtSo.Tables[0].Rows[0]["MOD_FECHA"].ToString().Length > 0)
            {
                PdfPCell cellC1 = new PdfPCell(new Phrase(dsInfoSuc.Tables[0].Rows[0]["CIUDAD"].ToString() + ", " + Convert.ToDateTime(dtSo.Tables[0].Rows[0]["MOD_FECHA"]).ToString("dd") + " de " + Convert.ToDateTime(dtSo.Tables[0].Rows[0]["MOD_FECHA"]).ToString("MMMM") + " de " + Convert.ToDateTime(dtSo.Tables[0].Rows[0]["MOD_FECHA"]).ToString("yyyy"), letraContenido));
                cellC1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cellC1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tContenido.AddCell(cellC1);
            }
            else
            {
                PdfPCell cellC1 = new PdfPCell(new Phrase(dsInfoSuc.Tables[0].Rows[0]["CIUDAD"].ToString() + ", " + System.DateTime.Now.ToString("dd") + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.ToString("yyyy"), letraContenido));
                cellC1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cellC1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tContenido.AddCell(cellC1);
            }
            //--

            //--
            PdfPCell cellC2 = new PdfPCell(new Phrase("\nYo, " + dsNomSocio.Tables[0].Rows[0]["nombre_socio"].ToString() + " portador de la cédula de ciudadanía No " + txtNumeroId.Text + " en calidad de socio, " +
                                                      "en forma expresa autorizo a la Cooperativa de Ahorro y Crédito CREA actualizar mi información registrada en el sistema de " +
                                                      "la  Institución Financiera.", letraContenido));
            cellC2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            cellC2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tContenido.AddCell(cellC2);
            //--

            //--
            PdfPCell cellC3 = new PdfPCell(new Phrase("Declaro que la información que registro es la correcta; acepto y estoy en pleno conocimiento de que " +
                                                      "cualquier notificación o aviso por parte de la Cooperativa será enviada al contacto telefónico o correo " +
                                                      "electrónico que registro con la firma de este documento, por tanto, conozco mi obligación de actualizar " +
                                                      "mi información en caso de que la misma sea modificada.\n\n" +

                                                      "Autorizo a la Cooperativa CREA para que cuantas veces crea necesario, obtenga de cualquier organismo " +
                                                      "público o privado referencias e información personal relevante para conocer y /o evaluar mi desempeño " +
                                                      "como deudor, la capacidad de pago, riesgo futuro entre otros, así mismo, autorizo a CREA para que pueda " +
                                                      "utilizar mi información a fin de realizar validaciones cuando la entidad considere oportuno.\n\n" +

                                                      "Autorizo para que se me envíe publicidad o información comercial de la Entidad por medio de los " +
                                                      "contactos que he registrado.\n\n" +

                                                      "La información que registro en la Cooperativa CREA será utilizada y la entidad mantendrá de manera indefinida.\n\n" +

                                                      "Para constancia, detallo los datos modificados y declaro que conozco que, de los datos que no solicité actualización, " +
                                                      "serán tomados como verdaderos y vigentes los registrados en la apertura de cuenta.", letraContenido));
            cellC3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            cellC3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tContenido.AddCell(cellC3);

            Doc.Add(tContenido);

            //--Validamos el ROL para la impresion con la firma digital
            if (((objUsario)Session["usuarios"]).SCodigoRol != "COOR_CC")
            {
                PdfPTable tInfoMod = new PdfPTable(2);
                tInfoMod.WidthPercentage = 100;
                tInfoMod.TotalWidth = page.Width - 90;
                tInfoMod.LockedWidth = true;
                tInfoMod.HorizontalAlignment = 0;
                float[] widthstInfoMod = new float[] { .03f, .1f };
                tInfoMod.SetWidths(widthstInfoMod);
                tInfoMod.SpacingBefore = 20f;

                //--
                PdfPCell cellC4 = new PdfPCell(new Phrase("INFORMACIÓN MODIFICADA\n\n", letraSubt));
                cellC4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cellC4.HorizontalAlignment = Element.ALIGN_CENTER;
                cellC4.Colspan = 2;
                tInfoMod.AddCell(cellC4);
                //--


                //--
                if (lblModEmail.Text == "1")
                {
                    PdfPCell cellC6 = new PdfPCell(new Phrase("Correo Electrónico:", letraBold));
                    cellC6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellC6.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoMod.AddCell(cellC6);
                    string sEmail = "";
                    if (txtTipoPersona.Text == "1")
                        sEmail = txtEmail.Text;
                    else
                        sEmail = txtRepreEmail.Text;

                    PdfPCell cellC7 = new PdfPCell(new Phrase(sEmail, letraContenido));
                    cellC7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellC7.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoMod.AddCell(cellC7);
                }
                //--

                //--
                dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
                string sCelulares = "";
                if (lblModTelefono.Text == "1")
                {
                    for (int i = 0; i < dtinfo.celulares.Rows.Count; i++)
                    {
                        sCelulares = sCelulares + " " + dtinfo.celulares.Rows[i]["NUMERO"].ToString() + "\n";
                    }

                    PdfPCell cellC8 = new PdfPCell(new Phrase("Número Telefónico:", letraBold));
                    cellC8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellC8.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoMod.AddCell(cellC8);

                    PdfPCell cellC9 = new PdfPCell(new Phrase(sCelulares, letraContenido));
                    cellC9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellC9.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoMod.AddCell(cellC9);
                }
                //--

                //--
                if (lblModDireccion.Text == "1")
                {
                    PdfPCell cellC10 = new PdfPCell(new Phrase("Dirección:", letraBold));
                    cellC10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellC10.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoMod.AddCell(cellC10);

                    if (dtSo.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("2"))
                    {
                        PdfPCell cellC11 = new PdfPCell(new Phrase("Provincia:    " + dtj.Tables[0].Rows[0]["PROVINCIADOM"].ToString() + "\n"
                                                                + "Canton:       " + dtj.Tables[0].Rows[0]["CANTONDOM"].ToString() + "\n"
                                                                + "Parroquia:    " + dtj.Tables[0].Rows[0]["PARROQUIADOM"].ToString() + "\n"
                                                                + "Barrio:       " + dtj.Tables[0].Rows[0]["COMUNIDADDOM"].ToString() + "\n"
                                                                + "Sector:       " + dtSo.Tables[5].Rows[0]["mcli_sector"].ToString() + "\n"
                                                                + "Calle Principal: " + dtSo.Tables[5].Rows[0]["mcli_calle_prin"].ToString() + "\n"
                                                                + "# Casa: " + dtSo.Tables[5].Rows[0]["mcli_numerocasa"].ToString() + "\n"
                                                                + "Calle Secundaria: " + dtSo.Tables[5].Rows[0]["mcli_calle_secu"].ToString(), letraContenido));
                        cellC11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        cellC11.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoMod.AddCell(cellC11);
                    }
                    else
                    {
                        PdfPCell cellC11 = new PdfPCell(new Phrase("Provincia:    " + dtn.Tables[0].Rows[0]["PROVINCIADOM"].ToString() + "\n"
                                                                + "Canton:       " + dtn.Tables[0].Rows[0]["CANTONDOM"].ToString() + "\n"
                                                                + "Parroquia:    " + dtn.Tables[0].Rows[0]["PARROQUIADOM"].ToString() + "\n"
                                                                + "Barrio:       " + dtn.Tables[0].Rows[0]["COMUNIDADDOM"].ToString() + "\n"
                                                                + "Sector:       " + dtSo.Tables[5].Rows[0]["mcli_sector"].ToString() + "\n"
                                                                + "Calle Principal: " + dtn.Tables[0].Rows[0]["calle_principal"].ToString() + "\n"
                                                                + "# Casa: " + dtn.Tables[0].Rows[0]["numero_casa"].ToString() + "\n"
                                                                + "Calle Secundaria: " + dtn.Tables[0].Rows[0]["calle_secundaria"].ToString(), letraContenido));
                        cellC11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        cellC11.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoMod.AddCell(cellC11);
                    }
                }


                Doc.Add(tInfoMod);

                try
                {
                    Font LetFirmas = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                    PdfPTable Firmas = new PdfPTable(3);
                    Firmas.WidthPercentage = 100;
                    Firmas.TotalWidth = page.Width - 90;
                    Firmas.LockedWidth = true;
                    Firmas.HorizontalAlignment = 0;
                    float[] widthstDatCred = new float[] { .2f, .1f, .2f };
                    Firmas.SetWidths(widthstDatCred);
                    Firmas.SpacingBefore = 60f;

                    PdfPCell celdF1 = new PdfPCell(new Phrase(("____________________________________________"), letravalor));
                    celdF1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdF1.HorizontalAlignment = Element.ALIGN_CENTER;
                    Firmas.AddCell(celdF1);

                    PdfPCell celdF2 = new PdfPCell(new Phrase((""), letravalor));
                    celdF2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdF2.HorizontalAlignment = Element.ALIGN_CENTER;
                    Firmas.AddCell(celdF2);

                    PdfPCell celdF3 = new PdfPCell(new Phrase(("____________________________________________"), letravalor));
                    celdF3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdF3.HorizontalAlignment = Element.ALIGN_CENTER;
                    Firmas.AddCell(celdF3);

                    //*****************************
                    PdfPCell celdF4 = new PdfPCell(new Phrase(("Socio: " + dsNomSocio.Tables[0].Rows[0]["nombre_socio"].ToString() + "\n" +
                                                               "ID: " + txtNumeroId.Text), LetFirmas));
                    celdF4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdF4.HorizontalAlignment = Element.ALIGN_LEFT;
                    Firmas.AddCell(celdF4);

                    PdfPCell celdF5 = new PdfPCell(new Phrase((""), LetFirmas));
                    celdF5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdF5.HorizontalAlignment = Element.ALIGN_CENTER;
                    Firmas.AddCell(celdF5);

                    PdfPCell celdF6 = new PdfPCell(new Phrase(("Usuario: " + dsInfoUsu.Tables[0].Rows[0]["nombre_usuario"].ToString() + "\n" +
                                                               "Cargo:" + dsInfoUsu.Tables[0].Rows[0]["usu_cargo"].ToString()), LetFirmas));
                    celdF6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdF6.HorizontalAlignment = Element.ALIGN_LEFT;
                    Firmas.AddCell(celdF6);

                    Doc.Add(Firmas);
                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage("" + ex, "Exception : FIRMAS");
                    return;
                }
            }
            else
            {
                PdfPTable tInfoMod = new PdfPTable(2);
                tInfoMod.WidthPercentage = 100;
                tInfoMod.TotalWidth = page.Width - 90;
                tInfoMod.LockedWidth = true;
                tInfoMod.HorizontalAlignment = 0;
                float[] widthstInfoMod = new float[] { .03f, .1f };
                tInfoMod.SetWidths(widthstInfoMod);
                tInfoMod.SpacingBefore = 20f;

                //--
                PdfPCell cellC4 = new PdfPCell(new Phrase("INFORMACIÓN MODIFICADA\n\n", letraSubt));
                cellC4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cellC4.HorizontalAlignment = Element.ALIGN_CENTER;
                cellC4.Colspan = 2;
                tInfoMod.AddCell(cellC4);

                //--
                lblModEmail.Text = "1";
                if (lblModEmail.Text == "1")
                {
                    PdfPCell cellC6 = new PdfPCell(new Phrase("Correo Electrónico:", letraBold));
                    cellC6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellC6.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoMod.AddCell(cellC6);
                    string sEmail = "";
                    if (txtTipoPersona.Text == "1")
                        sEmail = txtEmail.Text;
                    else
                        sEmail = txtRepreEmail.Text;

                    PdfPCell cellC7 = new PdfPCell(new Phrase(sEmail, letraContenido));
                    cellC7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellC7.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoMod.AddCell(cellC7);
                }
                //--

                //--
                dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
                string sCelulares = "";
                lblModTelefono.Text = "1";
                if (lblModTelefono.Text == "1")
                {
                    for (int i = 0; i < dtinfo.celulares.Rows.Count; i++)
                    {
                        sCelulares = sCelulares + " " + dtinfo.celulares.Rows[i]["NUMERO"].ToString() + "\n";
                    }

                    PdfPCell cellC8 = new PdfPCell(new Phrase("Número Telefónico:", letraBold));
                    cellC8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellC8.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoMod.AddCell(cellC8);

                    PdfPCell cellC9 = new PdfPCell(new Phrase(sCelulares, letraContenido));
                    cellC9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellC9.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoMod.AddCell(cellC9);
                }
                //--

                //--
                lblModDireccion.Text = "1";
                if (lblModDireccion.Text == "1")
                {
                    PdfPCell cellC10 = new PdfPCell(new Phrase("Dirección:", letraBold));
                    cellC10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellC10.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoMod.AddCell(cellC10);

                    if (dtSo.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("2"))
                    {
                        PdfPCell cellC11 = new PdfPCell(new Phrase("Provincia:    " + dtj.Tables[0].Rows[0]["PROVINCIADOM"].ToString() + "\n"
                                                                + "Canton:       " + dtj.Tables[0].Rows[0]["CANTONDOM"].ToString() + "\n"
                                                                + "Parroquia:    " + dtj.Tables[0].Rows[0]["PARROQUIADOM"].ToString() + "\n"
                                                                + "Barrio:       " + dtj.Tables[0].Rows[0]["COMUNIDADDOM"].ToString() + "\n"
                                                                + "Sector:       " + dtSo.Tables[5].Rows[0]["mcli_sector"].ToString() + "\n"
                                                                + "Calle Principal: " + dtSo.Tables[5].Rows[0]["mcli_calle_prin"].ToString() + "\n"
                                                                + "# Casa: " + dtSo.Tables[5].Rows[0]["mcli_numerocasa"].ToString() + "\n"
                                                                + "Calle Secundaria: " + dtSo.Tables[5].Rows[0]["mcli_calle_secu"].ToString(), letraContenido));
                        cellC11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        cellC11.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoMod.AddCell(cellC11);
                    }
                    else
                    {
                        PdfPCell cellC11 = new PdfPCell(new Phrase("Provincia:    " + dtn.Tables[0].Rows[0]["PROVINCIADOM"].ToString() + "\n"
                                                                + "Canton:       " + dtn.Tables[0].Rows[0]["CANTONDOM"].ToString() + "\n"
                                                                + "Parroquia:    " + dtn.Tables[0].Rows[0]["PARROQUIADOM"].ToString() + "\n"
                                                                + "Barrio:       " + dtn.Tables[0].Rows[0]["COMUNIDADDOM"].ToString() + "\n"
                                                                + "Sector:       " + dtSo.Tables[5].Rows[0]["mcli_sector"].ToString() + "\n"
                                                                + "Calle Principal: " + dtn.Tables[0].Rows[0]["calle_principal"].ToString() + "\n"
                                                                + "# Casa: " + dtn.Tables[0].Rows[0]["numero_casa"].ToString() + "\n"
                                                                + "Calle Secundaria: " + dtn.Tables[0].Rows[0]["calle_secundaria"].ToString(), letraContenido));
                        cellC11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        cellC11.HorizontalAlignment = Element.ALIGN_LEFT;
                        tInfoMod.AddCell(cellC11);
                    }
                }

                Doc.Add(tInfoMod);

                try
                {
                    Font LetFirmas = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                    PdfPTable Firmas = new PdfPTable(3);
                    Firmas.WidthPercentage = 100;
                    Firmas.TotalWidth = page.Width - 90;
                    Firmas.LockedWidth = true;
                    Firmas.HorizontalAlignment = 0;
                    float[] widthstDatCred = new float[] { .2f, .1f, .2f };
                    Firmas.SetWidths(widthstDatCred);
                    Firmas.SpacingBefore = 60f;

                    //*****************************
                    PdfPCell celdF4 = new PdfPCell(new Phrase(("Socio: " + dsNomSocio.Tables[0].Rows[0]["nombre_socio"].ToString() + "\n" +
                                                               "ID: " + txtNumeroId.Text), LetFirmas));
                    celdF4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdF4.HorizontalAlignment = Element.ALIGN_LEFT;
                    Firmas.AddCell(celdF4);

                    PdfPCell celdF5 = new PdfPCell(new Phrase((""), LetFirmas));
                    celdF5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdF5.HorizontalAlignment = Element.ALIGN_CENTER;
                    Firmas.AddCell(celdF5);

                    PdfPCell celdF6 = new PdfPCell(new Phrase((""), LetFirmas));
                    celdF6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdF6.HorizontalAlignment = Element.ALIGN_LEFT;
                    Firmas.AddCell(celdF6);

                    Doc.Add(Firmas);
                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage("" + ex, "Exception : FIRMAS");
                    return;
                }
            }

            Doc.Close();

            if (imprime == "S")
            {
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

            DataTable dtInfo = new DataTable("INFORMACION");

            dtInfo.Columns.Add("pv_campo_modificado");
            dtInfo.Columns.Add("pv_datos_campo_ant");

            DataRow dw = dtInfo.NewRow();
            dw["pv_campo_modificado"] = ".";
            dw["pv_datos_campo_ant"] = ".";

            dtInfo.Rows.Add(dw);

            if (dtSo.Tables[0].Rows[0]["MOD_IMPRESION"].ToString().Equals("N"))
            {
                _guardarActualizar("ACTUALIZAR", sModSecuencia, "S", dtInfo, out mensajeError, out etiqueta);
                if (mensajeError.Length != 0)
                    return;
            }
            else
            {
                _guardarActualizar("ACTUALIZAR", lblSecuencia.Text, "S", dtInfo, out mensajeError, out etiqueta);
                if (mensajeError.Length != 0)
                    return;
            }

        }
        catch (Exception ex)
        {
            etiqueta = "Exception: IMPRIMIR DOC. ACT. SOCIOS";
            mensajeError = "" + ex;
        }
    }

    protected void btnImpPDFDatosModAutorizacion_Click(object sender, EventArgs e)
    {
        string rutaArchivo, mensajeError, etiqueta, sPVError, nombreDocumento, sRespuestaDPF, responseJSON, sDocumentoDPF, sNomFirma,
               sPass, rutaDescargaArchivo, sNombreArchivo, sNumeroImagenOut, posy = "";
        int errorWS = 0;

        clsJsonParametrosFE firmaElectronicaParam = new clsJsonParametrosFE();
        clsPosiciones posicionesFE = new clsPosiciones();

        if (((objUsario)Session["usuarios"]).SCodigoRol != "COOR_CC")
        {
            imprimirPDFDataosModAutorizacion("S", out nombreDocumento, out rutaArchivo, out mensajeError, out etiqueta);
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
        else
        {
            //--Generamos le Archivo PDF
            imprimirPDFDataosModAutorizacion("N", out nombreDocumento, out rutaArchivo, out mensajeError, out etiqueta);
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


            //--Obtenemos los datos de la firma digtal
            DataSet ds = (new clsMantenimiento((objGeneral)Session["servidor"])).DatosSociosFirmaDigital(txtCodigoSocio.Text, "4", out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: OBTENER DATOS FIRMA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: OBTENER DATOS FIRMA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

            Byte[] bytes = File.ReadAllBytes(rutaArchivo);
            String file = Convert.ToBase64String(bytes);
            sNombreArchivo = nombreDocumento + ".pdf";
            firmaElectronicaParam.cedula = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["mcli_numero_id"].ToString());
            firmaElectronicaParam.nombre = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["mcli_nombres"].ToString());
            firmaElectronicaParam.ap1 = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["mcli_apellido_pat"].ToString());
            firmaElectronicaParam.ap2 = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["mcli_apellido_mat"].ToString());
            firmaElectronicaParam.direccion = ds.Tables[0].Rows[0]["mcli_calle_prin"].ToString() + " " +
                                              ds.Tables[0].Rows[0]["mcli_numerocasa"].ToString() + " " +
                                              ds.Tables[0].Rows[0]["mcli_calle_secu"].ToString();
            firmaElectronicaParam.telefono = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["numero"].ToString());
            firmaElectronicaParam.ciudad = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["ciudad"].ToString());
            firmaElectronicaParam.provincia = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["provincia"].ToString());
            firmaElectronicaParam.pais = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["pais"].ToString());
            firmaElectronicaParam.email = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["email"].ToString());
            firmaElectronicaParam.usuario = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["usuario"].ToString());
            firmaElectronicaParam.password = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["PASSWORD"].ToString());
            firmaElectronicaParam.nom = sNombreArchivo;
            firmaElectronicaParam.generaFirma = "1";
            firmaElectronicaParam.nomFirma = "";//VALERIAPINDOESCOBAR240123174051.p12
            firmaElectronicaParam.pass = "ZGQjhD49";
            firmaElectronicaParam.emailEmpresa = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["CORREO_FIRMA"].ToString());
            firmaElectronicaParam.emailEmpresaCopia = HttpUtility.UrlEncode(ds.Tables[0].Rows[0]["COPIA_CORREO_FIRMA"].ToString());
            firmaElectronicaParam.idFirmanteEmpresa = "";
            firmaElectronicaParam.identificador = "184767-v2";
            firmaElectronicaParam.envio = "1";
            firmaElectronicaParam.firmante = "";
            firmaElectronicaParam.comprobante = file;

            lblModEmail.Text = "1";
            lblModTelefono.Text = "1";
            lblModDireccion.Text = "1";

            if (lblModEmail.Text == "1")
                posy = "385";

            if (lblModTelefono.Text == "1")
                posy = "385";

            if (lblModDireccion.Text == "1")
                posy = "315";

            if (lblModEmail.Text == "1" && lblModTelefono.Text == "1")
                posy = "370";

            if (lblModEmail.Text == "1" && lblModDireccion.Text == "1")
                posy = "300";

            if (lblModTelefono.Text == "1" && lblModDireccion.Text == "1")
                posy = "300";

            if (lblModEmail.Text == "1" && lblModTelefono.Text == "1" && lblModDireccion.Text == "1")
                posy = "285";

            posicionesFE.numPag = "1";
            posicionesFE.posx = "40";
            posicionesFE.posy = posy;
            posicionesFE.posxEmp = "";
            posicionesFE.posyEmp = "";
            posicionesFE.numPagEmp = "";
            posicionesFE.nomEtiquetaEmp = "";
            posicionesFE.nomEtiqueta = "";
            posicionesFE.nomEtiqueta2 = "";

            firmaElectronicaParam.posiciones = posicionesFE;


            var sDatosRequest = new JavaScriptSerializer().Serialize(firmaElectronicaParam);

            //--Enviamos el documento para la firma digital.
            (new clsFirmaElectronica()).firma(ds.Tables[0].Rows[0]["URL"].ToString(), sDatosRequest, out responseJSON, out mensajeError, out etiqueta);
            if (mensajeError.Length == 0)
            {
                try
                {
                    var entity = new JavaScriptSerializer().Deserialize<clsRespuestaFE>(responseJSON);

                    sDocumentoDPF = entity.resp;
                    sNomFirma = entity.nomFirma;
                    sPass = entity.pass;
                    errorWS = sDocumentoDPF.ToUpper().IndexOf("ERROR", 0);

                    if (errorWS >= 0)
                    {
                        OKMessageBox1.ShowMessage(sDocumentoDPF, "ERROR WS");
                        return;
                    }
                    else
                    {
                        sRespuestaDPF = sDocumentoDPF;

                        string sUnidad = "C", //***Nombre de la Unidad en donde se va almacenar los archivos descargado
                                       sNombreDirectorio = "DocumentosDPF(FirmaDigital)"; //****nombre de la carpeta en donde se va guardar los archivos.
                        string rutaPrin = sUnidad + @":\" + sNombreDirectorio;

                        Directory.CreateDirectory(rutaPrin);

                        byte[] bytesDPF = Convert.FromBase64String(sDocumentoDPF);
                        File.WriteAllBytes(rutaPrin + @"\" + nombreDocumento + ".pdf", bytesDPF);
                        rutaDescargaArchivo = rutaPrin + @"\" + nombreDocumento + ".pdf";
                    }
                }
                catch (Exception ex)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: Deserialize", "" + ex + "URL: " + ds.Tables[0].Rows[0]["URL"].ToString() + " Datos: " + sDatosRequest + " JsonResponse: " + responseJSON, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

                //--Guardamos el documento base64
                guardaDocuementoFirmado("GRABAR", sDocumentoDPF, "4", "1", sNomFirma, sPass, out mensajeError, out etiqueta);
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


                //--Guardamos el documento firmado en el modulo de documentologia
                byte[] sDocumento = File.ReadAllBytes(rutaDescargaArchivo);

                string authToken = ((objUsario)Session["usuarios"]).AuthTokenMicros;
                var respuestaApi = clsApiDocumentologia.CargarArchivo(authToken, sDocumento);

                if (respuestaApi.codigo != 0)
                {
                    OKMessageBox1.ShowMessage(respuestaApi.mensaje, "API Documentologia");
                    return;
                }

                // Se agrega el id del archivo guardado en el api para poder recuperar posteriormente.
                sNombreArchivo += "||" + respuestaApi.resultado.idFile;

                if ((new clsDocumentologia((objGeneral)Session["servidor"])).GuardarDocumentos(CODIGO_OPCION, sSubCodigo,
                                                                         "3", "171", txtCodigoSocio.Text, txtCodigoSocio.Text,
                                                                         Encoding.UTF8.GetBytes(sNombreArchivo), ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                         sNombreArchivo, "GRABAR", System.DateTime.Now.ToString("dd/MM/yyyy"), "FIRMA DIGITAL SOCIO: " + txtCodigoSocio.Text, "0", "", out sNumeroImagenOut,
                                                                         out sPVError, out sError))
                {
                    if (sPVError.Length == 0)
                    {
                        string path = rutaDescargaArchivo;
                        WebClient client = new WebClient();
                        Byte[] buffer = client.DownloadData(path);

                        if (buffer != null)
                        {
                            Response.ContentType = "application/pdf";
                            Response.AddHeader("Content-Disposition", "attachment;filename=" + path);
                            Response.TransmitFile(path);
                        }
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DIGITALIZACION", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DIGITALIZACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    private void guardaDocuementoFirmado(string accion, string documento, string codigoFirma, string codigoDocumento, string nombreFirma, string pass, out string mensajeError, out string etiqueta)
    {
        string sPVError = "";

        etiqueta = "";
        mensajeError = "";

        try
        {
            if ((new clsMantenimiento((objGeneral)Session["servidor"])).guardaDocumentoActSocio(accion, txtCodigoSocio.Text, codigoDocumento, CODIGO_OPCION, documento, codigoFirma,
                                                                        ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodAge,
                                                                        ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                        ((objUsario)Session["usuarios"]).SNombreMaquina, nombreFirma, pass, out sPVError, out sError))
            {
                if (sPVError.Trim().Length != 0)
                {
                    etiqueta = "MENSAJE BD : GUARDAR DOCUMENTO";
                    mensajeError = sPVError;
                }
            }
            else
            {
                etiqueta = "ERROR : GUARDAR DOCUMENTO";
                mensajeError = sError;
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

            etiqueta = "Exception :  GUARDAR DOCUMENTO";
            mensajeError = "Ha ocurrido un error al momento de guardar la información" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }
    #endregion

    #region AUTORIZACION TARJETA DE DEBITO
    protected void ddlAutorizoTC_SelectedIndexChanged(object sender, EventArgs e)
    {
        divMotivoTC.Visible = false;
        txtMotivoTC.Text = "";

        if (ddlAutorizoTC.SelectedValue == "N")
            divMotivoTC.Visible = true;
    }
    #endregion

    protected void chkApoderado_CheckedChanged(object sender, EventArgs e)
    {
        if (chkApoderado.Checked == true)
        {
            pnlRepre.Visible = true;
            txtIdApoderado.Focus();
            lblIdApoderado.Visible = true;
            lblIdInterdicto.Visible = false;
            lblNombApoderado.Visible = true;
            lblNombInterdicto.Visible = false;
            chkInterdicto.Checked = false;
        }
        else
        {
            txtIdApoderado.Text = "";
            txtNomApoderado.Text = "";
            pnlRepre.Visible = false;
        }
    }

    protected void chkInterdicto_CheckedChanged(object sender, EventArgs e)
    {
        if (chkInterdicto.Checked == true)
        {
            pnlRepre.Visible = true;
            txtIdApoderado.Focus();
            lblIdApoderado.Visible = false;
            lblIdInterdicto.Visible = true;
            lblNombApoderado.Visible = false;
            lblNombInterdicto.Visible = true;
            chkApoderado.Checked = false;
        }
        else
        {
            txtIdApoderado.Text = "";
            txtNomApoderado.Text = "";
            pnlRepre.Visible = false;
        }
    }

}