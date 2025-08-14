using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using System.Collections.Specialized;
using Neodynamic.SDK.Web;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.xml;
using iTextSharp.text.html.simpleparser;
using System.IO;
using System.Diagnostics;
using System.ComponentModel;
using System.Text;
using System.Configuration;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Xml;
using System.Net;
using System.Data.SqlClient;
using System.Net;
using CapaDeDatosSeguridades;
using CapaWebServicesREGCIVIL;
using CapaDeValidacion;
using System.Text.RegularExpressions;
using CapaDeDatosMantenimiento;
using CapaDeValidacion;
using CapaDeDatosCaja;

//Autor:JCHACHO
//02/01/2013

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    int aux = 0;
    string sTipoPersona;
    string sTipoIdentificacion;
    string sPrefijo;
    string sTipoIdentificacionRep;
    string sPrefijoRep;
    string sEstadoCivil;
    string sGenero;
    string sLugarnacimiento;
    string sProfesion;
    const string CODIGO_OPCION = "B10_F_PAR10_SS";

    clsRegistroCivil ClaseRegistroCIVIL = new clsRegistroCivil();
    protected void Page_Load(object sender, EventArgs e)
    {
        preparaImpresionNeo();

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        SINOMessageBox3.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI3ButtonPressed);
        SINOMessageBox3.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO3ButtonPressed);

        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            TabContainer2.ActiveTabIndex = 0;

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            try
            {
                DataSet dti = (new clsInformacion(objGen)).devuelveTipoPersonaIngresoSocioNUEVO(objUse.SCodigoEmp, objUse.SCodSuc, out sError);
                if (sError.Length == 0)
                {
                    ddlTipoPersona2.DataSource = dti.Tables[0];
                    ddlTipoPersona2.DataTextField = "DESCRIPCION";
                    ddlTipoPersona2.DataValueField = "SING_TIPOPERSONA";
                    ddlTipoPersona2.DataBind();
                    ddlTipoPersona2_TextChanged(null, null);

                    txtLugarSoli2.Text = dti.Tables[1].Rows[0]["LUGAR_SOLI"].ToString();
                    txtLugarSoli2_TextChanged(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS TIPO PERSONA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS TIPO PERSONA");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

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

                }
            }

            ddlGeneroSocio_TextChanged(null, null);

            try
            {
                DataSet dtj = (new clsInformacion(objGen)).devuelveTipoIdentificacionIngresoSocio(out sError);
                if (sError.Length == 0)
                {
                    ddlValidaSocio2.DataSource = dtj.Tables[0];
                    ddlValidaSocio2.DataTextField = "DESCRIPCION";
                    ddlValidaSocio2.DataValueField = "CODIGO";
                    ddlValidaSocio2.DataBind();
                    ddlValidaSocio2_TextChanged(null, null);

                    ddlTipoIDRepre1.DataSource = dtj.Tables[0];
                    ddlTipoIDRepre1.DataTextField = "DESCRIPCION";
                    ddlTipoIDRepre1.DataValueField = "CODIGO";
                    ddlTipoIDRepre1.DataBind();
                    ddlTipoIDRepre1_SelectedIndexChanged(null, null);

                    ddlTipoIDRepre2.DataSource = dtj.Tables[0];
                    ddlTipoIDRepre2.DataTextField = "DESCRIPCION";
                    ddlTipoIDRepre2.DataValueField = "CODIGO";
                    ddlTipoIDRepre2.DataBind();
                    ddlTipoIDRepre2_SelectedIndexChanged(null, null);

                    ddlTipoIdConyRepre.DataSource = dtj.Tables[0];
                    ddlTipoIdConyRepre.DataTextField = "DESCRIPCION";
                    ddlTipoIdConyRepre.DataValueField = "CODIGO";
                    ddlTipoIdConyRepre.DataBind();
                    ddlTipoIdConyRepre_SelectedIndexChanged(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : TIPO DE IDENTIFICACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : TIPO DE IDENTIFICACIÓN");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TIPO DE IDENTFICACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TIPO DE IDENTFICACIÓN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }


            try
            {
                DataSet dth = (new clsInformacion(objGen)).devuelveInstruccionIngresoSocio(out sError);
                if (sError.Length == 0)
                {
                    ddlNivelInstSocio2.DataSource = dth.Tables[0];
                    ddlNivelInstSocio2.DataTextField = "DESCRIPCION";
                    ddlNivelInstSocio2.DataValueField = "CODIGO_INSTRUCCION";
                    ddlNivelInstSocio2.DataBind();
                    ddlNivelInstSocio2_TextChanged(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : NIVEL DE INSTRUCCIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : NIVEL DE INSTRUCCIÓN");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : NIVEL DE INSTRUCCIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : NIVEL DE INSTRUCCIÓN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }


            try
            {
                DataSet dtk = (new clsInformacion(objGen)).devuelveProfesionesIngresoSocio(objUse.SCodigoEmp, out sError);
                if (sError.Length == 0)
                {
                    ddlProfesionSocio2.DataSource = dtk.Tables[0];
                    ddlProfesionSocio2.DataTextField = "DESCRIPCION";
                    ddlProfesionSocio2.DataValueField = "CODIGO_PROFESION";
                    ddlProfesionSocio2.DataBind();
                    ddlProfesionSocio2_TextChanged(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : PROFESIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : PROFESIÓN");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : PROFESIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : PROFESIÓN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }


            try
            {
                DataSet dtl = (new clsInformacion(objGen)).devuelveSectorActividadIngresoSocio(out sError);
                if (sError.Length == 0)
                {
                    ddlSecActi3.DataSource = dtl.Tables[0];
                    ddlSecActi3.DataTextField = "DESCRIPCION";
                    ddlSecActi3.DataValueField = "CODIGO_DESTINO";
                    ddlSecActi3.DataBind();
                    ddlSecActi3_TextChanged(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SECTOR ACTIVIDAD", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SECTOR ACTIVIDAD");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SECTOR ACTIVIDAD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SECTOR ACTIVIDAD");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }

            try
            {
                DataSet dtm = (new clsInformacion(objGen)).devuelveGruposEmpresas(objUse.SCodigoEmp, out sError);
                if (sError.Length == 0)
                {
                    ddlGrupoOrg2.DataSource = dtm.Tables[0];
                    ddlGrupoOrg2.DataTextField = "NOMBRE_EMPRESA_GRUPORG";
                    ddlGrupoOrg2.DataValueField = "CODIGO_EMPRESA_GRUPORG";
                    ddlGrupoOrg2.DataBind();
                    ddlGrupoOrg2_SelectedIndexChanged(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRUPOS EMPRESAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRUPOS EMPRESAS");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRUPOS EMPRESAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SECTOR ACTIVIDAD");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }


            try
            {
                DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_TIPOS_RESIDENCIA(out sError);
                if (sError.Length == 0)
                {
                    ddlTipoReesidencia.DataValueField = "codigo";
                    ddlTipoReesidencia.DataTextField = "descripcion";
                    ddlTipoReesidencia.DataSource = dt.Tables[0];
                    ddlTipoReesidencia.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : TIPOS RESIDENCIA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : TIPOS RESIDENCIA");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TIPOS RESIDENCIA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TIPOS RESIDENCIA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }
            try
            {
                DataSet dti = (new clsInformacion(objGen)).p_lista_etnias(objUse.SCodigoEmp, out sError);
                if (sError.Length == 0)
                {
                    ddlEtnia.DataSource = dti.Tables[0];
                    ddlEtnia.DataTextField = "DESCRIPCION";
                    ddlEtnia.DataValueField = "codigo_etnia";
                    ddlEtnia.DataBind();

                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS ETNIA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS ETNIA");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ETNIAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ETNIAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }
            txtTipoPersona1.Attributes.Add("readonly", "readonly");
            txtNivelInstSocio1.Attributes.Add("readonly", "readonly");
            txtProfesionSocio1.Attributes.Add("readonly", "readonly");
            txtLugarUbicaDes.Attributes.Add("readonly", "readonly");
            txtNumSolicitud.Attributes.Add("readonly", "readonly");
            txtCarpetaNUm.Attributes.Add("readonly", "readonly");
            txtFechSolicitud.Attributes.Add("readonly", "readonly");
            txtSucursal1.Attributes.Add("readonly", "readonly");
            txtSucursal2.Attributes.Add("readonly", "readonly");
            txtAgencia1.Attributes.Add("readonly", "readonly");
            txtAgencia2.Attributes.Add("readonly", "readonly");
            txtUbiTipoId1.Attributes.Add("readonly", "readonly");
            txtUbiTipoId2.Attributes.Add("readonly", "readonly");
            txtNumSolicitud.ForeColor = System.Drawing.Color.Blue;
            txtCarpetaNUm.ForeColor = System.Drawing.Color.Blue;
            txtClasePersona1.ForeColor = System.Drawing.Color.Blue;

            txtFechSolicitud.ForeColor = System.Drawing.Color.Blue;
            txtClasePersona1.ForeColor = System.Drawing.Color.Blue;

            txtSucursal1.ForeColor = System.Drawing.Color.Blue;
            txtSucursal2.ForeColor = System.Drawing.Color.Blue;
            txtAgencia1.ForeColor = System.Drawing.Color.Blue;
            txtAgencia2.ForeColor = System.Drawing.Color.Blue;
            txtUbiTipoId1.ForeColor = System.Drawing.Color.Blue;
            txtUbiTipoId2.ForeColor = System.Drawing.Color.Blue;
            txtUbiTipoId3.ForeColor = System.Drawing.Color.Blue;
            txtCodSocio.Focus();
            txtFechSolicitud.Text = System.DateTime.Now.ToShortDateString();
            txtSucursal1.Text = objUse.SCodSuc;
            txtSucursal2.Text = objUse.SNomSuc;
            txtAgencia1.Text = objUse.SCodAge;
            txtAgencia2.Text = objUse.SNomAge;

            SetInitialRow();
            SetInitialRow1();
            SetInitialRow2();
            SetInitialRow4();
            pnatural.Enabled = false;
            pjuridica.Enabled = false;
            phecho.Enabled = false;

            btnGuardar.Enabled = false;

            try
            {
                DataSet dtSTR = (new clsTransaccion(objGen)).CargarSociosTipRub(out sError);
                if (sError.Length == 0)
                {
                    grdSocioTipRubros.DataSource = dtSTR.Tables[0];
                    grdSocioTipRubros.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : TIPOS RUBROS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : TIPOS RUBROS");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TIPOS RUBROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TIPOS RUBROS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }

            dtConfiguraciones.socioingresoDataTable dtDetalle = new dtConfiguraciones.socioingresoDataTable();
            ViewState.Add("detalle", dtDetalle);
            grdSocioAgregaRub.DataSource = dtDetalle;
            grdSocioAgregaRub.DataBind();

            string sMensaje, sEtiqueta;

            ConsultaPermisosUsuarios(out sMensaje, out sEtiqueta);
            if (sMensaje.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensaje, sEtiqueta);
                return;
            }

            txtFechaConstitucion.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        }

        lblCU.Text = Request.QueryString["valor1"];

        if (Page.Request.QueryString["valor1"] != null && !IsPostBack)
        {
            try
            {
                btnLicitud.Text = "Reg. Licitud";
                btnLicitud.Visible = true;
                ///Parametros traidos del fromulario de licitud y guardados en labels para el retorno.
                lblNumCuenta.Text = Request.QueryString["sNumC"];
                lblCodigoProducto.Text = Request.QueryString["sProd"];
                lblSaldoTransa.Text = Request.QueryString["sSaldoTransa"];
                lblConcepto.Text = Request.QueryString["sConcepto"];
                lblCodTransa.Text = Request.QueryString["sCodTransa"];
                lblSecuenciaLicitud.Text = Request.QueryString["sSecuenciaLicitud"];
                lblefectivo.Text = Request["sEfectivo"].ToString();
                lblcheque.Text = Request["sCheque"].ToString();

                txtCodSocio.Text= Request.QueryString["sCodSocio"];
                txtCodSocio_TextChanged(null, null);

            }
            catch
            { }
        }

    }

    public void ConsultaPermisosUsuarios(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";
        string PV_Error;
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ConsultaUsuariosPermisos(((objUsario)Session["usuarios"]).SCodigoUser, CODIGO_OPCION, out sError, out PV_Error);
            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {
                    if (dt.Tables[0].Rows.Count != 0)
                    {
                        if (dt.Tables[0].Rows[0]["habilitar"].ToString() == "S")
                            ddlEstadoSo.Enabled = true;
                        else
                            ddlEstadoSo.Enabled = false;

                        lblBuscar.Text = dt.Tables[0].Rows[0]["buscar"].ToString();
                        lblGrabar.Text = dt.Tables[0].Rows[0]["grabar"].ToString();
                        lblEditar.Text = dt.Tables[0].Rows[0]["editar"].ToString();
                        lblImprimir.Text = dt.Tables[0].Rows[0]["imprimir"].ToString();
                    }
                    else
                    {
                        ddlEstadoSo.Enabled = false;
                        lblBuscar.Text = null;
                        lblGrabar.Text = null;
                        lblEditar.Text = null;
                        lblImprimir.Text = null;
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
            #region panel fecha y lugar de nacimiento solo editable por elif Jefe de Agencia
            if (((objUsario)Session["usuarios"]).SCodigoRol != "JEF_AGEN" && txtCodSocio.Text.Length > 0)
            {
                PnFechaLugNacimiento.Enabled = false;
                Image4.Visible = false;
            }
            else
            {
                PnFechaLugNacimiento.Enabled = true;
                Image4.Visible = true;
            }

            #endregion
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception: USUARIOS PERMISOS";
            sMensaje = "" + ex + "<br>ERROR : <br>" + sError;
        }
    }

    void CargarRubros()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            string sPvError;
            DataSet dtR = (new clsTransaccion(objGen)).CargarRubrosSocio(txtCodSocio.Text, out sPvError, out sError);
            if (sError.Length == 0)
            {
                if (sPvError.Length == 0)
                {
                    dtConfiguraciones.socioingresoDataTable dtDetalle = new dtConfiguraciones.socioingresoDataTable();
                    dtDetalle.Merge(dtR.Tables[0], true, MissingSchemaAction.Ignore);
                    ViewState.Add("detalle", dtDetalle);
                    grdSocioAgregaRub.DataSource = dtDetalle;
                    grdSocioAgregaRub.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPvError, "CARGAR RUBROS");
                    return;
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR RUBROS SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR RUBROS SOCIO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR RUBROS SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR RUBROS SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

            }
        }
    }


    r2d2 r = new r2d2();

    private void preparaImpresionNeo()
    {

        if (WebClientPrint.ProcessPrintJob(Request))
        {
            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);
            //full path of the txt file to be printed
            string sIP = Request.UserHostAddress;
            string txtFilePath = r.pathTemp + @"temp\sols_" + sIP + ".doc";
            //create a temp file name for our txt file...
            string fileName = Guid.NewGuid().ToString("N") + System.IO.Path.GetExtension(txtFilePath);
            //Create a PrintFile object with the txt file
            PrintFile file = new PrintFile(txtFilePath, fileName);
            //Create a ClientPrintJob and send it back to the client!  
            ClientPrintJob cpj = new ClientPrintJob();
            //set file to print...
            //cpj.BinaryPrinterCommands = System.IO.File.ReadAllBytes(txtFilePath);//para imp.matriciales
            cpj.PrintFile = file;//para todas
            //set client printer...
            if (useDefaultPrinter || printerName == "null")
                cpj.ClientPrinter = new DefaultPrinter();
            else
                cpj.ClientPrinter = new InstalledPrinter(printerName);
            //send it...
            cpj.SendToClient(Response);
        }
    }



    private void agregarTexto(List<string> L, bool q)
    {
        string sIP = Request.UserHostAddress;
        string fic = r.pathTemp + @"\temp\sols_" + sIP + ".doc";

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

        if (q)//si true manda directo a la impresora
        {
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);
        }
        else
        {//manda a word
            Response.ContentType = "Application/msword";
            fic = "~/temp/" + "sols_" + sIP + ".doc";
            //Response.Redirect("~/printxls.aspx?archivo=" + fic);
            Response.Redirect(fic);
        }
    }

    private void Secuencias()
    { }
    protected void ddlTipoPersona2_TextChanged(object sender, EventArgs e)
    {
        divFinanlidadLucro.Visible = false;
        if (ddlTipoPersona2.SelectedIndex == 0)
        {
            txtTipoPersona1.Text = "1";
            pnatural.Visible = true;
            pjuridica.Visible = false;
            phecho.Visible = false;
            foco(1);
        }
        else if (ddlTipoPersona2.SelectedIndex == 1)
        {
            txtTipoPersona1.Text = "2";
            pnatural.Visible = false;
            pjuridica.Visible = true;
            divFinanlidadLucro.Visible = true;
            phecho.Visible = false;
            foco(2);
        }
        else if (ddlTipoPersona2.SelectedIndex == 2)
        {
            txtTipoPersona1.Text = "3";
            pnatural.Visible = false;
            pjuridica.Visible = false;
            divFinanlidadLucro.Visible = true;
            phecho.Visible = true;
            foco(3);
        }
    }

    private void foco(int f)
    {
        short j = 3;

        switch (f)
        {
            case 1:
                ddlEdadSocio.TabIndex = j++;
                txtApelPaterSocio.TabIndex = j++;
                txtApelMaterSocio.TabIndex = j++;
                txtNombresSocio.TabIndex = j++;
                txtLugarNaciSocCod.TabIndex = j++;
                txtLugarNaciSocDes.TabIndex = j++;
                dpNacSocio.TabIndex = j++;
                ddlEsCivilSocio.TabIndex = j++;
                txtNivelInstSocio1.TabIndex = j++;
                ddlNivelInstSocio2.TabIndex = j++;
                txtProfesionSocio1.TabIndex = j++;
                ddlProfesionSocio2.TabIndex = j++;
                ddlGeneroSocio.TabIndex = j++;
                txtCedulaConyuge.TabIndex = j++;
                txtNombreConyuge.TabIndex = j++;
                txtApelPatConyuge.TabIndex = j++;
                txtApelMatConyuge.TabIndex = j++;
                dpFechaNacConyuge.TabIndex = j++;
                txtCodSubActi.TabIndex = j++;
                txtDirecComercialSocio.TabIndex = j++;
                txtFuenteIngSocio.TabIndex = j++;
                break;
            case 2:
                txtRazonSocialEmp.TabIndex = j++;
                txtNomRepEmp1.TabIndex = j++;
                txtApeRepEmp1.TabIndex = j++;
                txtCedulaRepEmp1.TabIndex = j++;
                dpFechaNacRep1.TabIndex = j++;
                txtNomRepEmp2.TabIndex = j++;
                txtApeRepEmp2.TabIndex = j++;
                txtCedulaRepEmp2.TabIndex = j++;
                dpFechaNacRep2.TabIndex = j++;
                txtCodSubActi2.TabIndex = j++;
                txtDirecComercialSocio2.TabIndex = j++;
                txtFuenteIngSocio2.TabIndex = j++;
                break;

            case 3:
                txtRazonSocOrga.TabIndex = j++;
                txtFinalidadOrga.TabIndex = j++;
                txtNomRepEmp3.TabIndex = j++;
                txtApeRepEmp3.TabIndex = j++;
                txtCedulaRep3.TabIndex = j++;
                dpNacRep3.TabIndex = j++;
                txtNomRepEmp4.TabIndex = j++;
                txtApeRepEmp4.TabIndex = j++;
                txtCedulaRep4.TabIndex = j++;
                dpNacRep4.TabIndex = j++;
                txtCodSubActi3.TabIndex = j++;
                ddlSecActi3.TabIndex = j++;
                txtDirecComercialSocio3.TabIndex = j++;
                txtFuenteIngSocio3.TabIndex = j++;
                break;
            default:
                break;
        }
        chkUrbano.TabIndex = j++;
        chkRural.TabIndex = j++;
        chkMarginal.TabIndex = j++;
        txtUbiTipoId1.TabIndex = j++;
        txtUbiTipoId2.TabIndex = j++;
        txtUbiTipoId3.TabIndex = j++;
        txtLugarUbicaCod.TabIndex = j++;
        txtLugarUbicaDes.TabIndex = j++;
        txtCallePrinc.TabIndex = j++;
        txtNumCasa.TabIndex = j++;
        txtCalleSec.TabIndex = j++;
        txtSector.TabIndex = j++;
        txtTelefono.TabIndex = j++;
        txtCelular.TabIndex = j++;
        ddlTipoReesidencia.TabIndex = j++;
        txtObservaciones.TabIndex = j++;
        txtGrupoOrg1.TabIndex = j++;
        ddlGrupoOrg2.TabIndex = j++;
        grdRefBanca.TabIndex = j++;
        grdRComercio.TabIndex = j++;
        grdRPersonales.TabIndex = j++;
    }

    protected void txtTipoPersona1_TextChanged(object sender, EventArgs e)
    {
        if (txtTipoPersona1.Text.Equals("1"))
        {

            ddlTipoPersona2.SelectedIndex = 0;
            pnatural.Visible = true;
            pjuridica.Visible = false;
            phecho.Visible = false;
        }
        else if (txtTipoPersona1.Text.Equals("2"))
        {

            ddlTipoPersona2.SelectedIndex = 1;
            pnatural.Visible = false;
            pjuridica.Visible = true;
            phecho.Visible = false;
        }
        else if (txtTipoPersona1.Text.Equals("3"))
        {

            ddlTipoPersona2.SelectedIndex = 2;
            pnatural.Visible = false;
            pjuridica.Visible = false;
            phecho.Visible = true;
        }
    }

    #region grilla Referencia Bancaria

    private void SetInitialRow()
    {
        DataTable dt = new DataTable();
        DataRow dr = null;

        //Define the Columns
        dt.Columns.Add(new DataColumn("Institución", typeof(string)));
        dt.Columns.Add(new DataColumn("Tip.Cuenta", typeof(string)));
        dt.Columns.Add(new DataColumn("#Cuenta", typeof(string)));
        dt.Columns.Add(new DataColumn("Cifras", typeof(string)));
        dt.Columns.Add(new DataColumn("Observaciones", typeof(string)));

        //Add a Dummy Data on Initial Load
        dr = dt.NewRow();
        //dr["RowNumber"] = 1;
        dt.Rows.Add(dr);

        //Store the DataTable in ViewState
        ViewState["CurrentTable1"] = dt;
        //Bind the DataTable to the Grid
        grdRefBanca.DataSource = dt;
        grdRefBanca.DataBind();
    }

    private void AddNewRowToGrid()
    {
        if (ViewState["CurrentTable1"] != null)
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable1"];
            DataRow drCurrentRow = null;

            if (dtCurrentTable.Rows.Count > 0)
            {
                drCurrentRow = dtCurrentTable.NewRow();

                dtCurrentTable.Rows.Add(drCurrentRow);
                //Store the current data to ViewState
                ViewState["CurrentTable1"] = dtCurrentTable;

                for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                {
                    //extract the DropDownList Selected Items
                    TextBox box2 = (TextBox)grdRefBanca.Rows[i].Cells[0].FindControl("txtRBinstitucion");
                    DropDownList box3 = (DropDownList)grdRefBanca.Rows[i].Cells[1].FindControl("ddlRBTipCuenta");//OJO
                    TextBox box4 = (TextBox)grdRefBanca.Rows[i].Cells[2].FindControl("txtNumCuenta");
                    TextBox box5 = (TextBox)grdRefBanca.Rows[i].Cells[3].FindControl("txtRBCifras");
                    TextBox box6 = (TextBox)grdRefBanca.Rows[i].Cells[4].FindControl("txtRBObserva");

                    // Update the DataRow with the DDL Selected Items
                    dtCurrentTable.Rows[i]["Institución"] = box2.Text;
                    dtCurrentTable.Rows[i]["Tip.Cuenta"] = box3.Text;
                    dtCurrentTable.Rows[i]["#Cuenta"] = box4.Text;
                    dtCurrentTable.Rows[i]["Cifras"] = box5.Text;
                    dtCurrentTable.Rows[i]["Observaciones"] = box6.Text;
                }

                //Rebind the Grid with the current data
                grdRefBanca.DataSource = dtCurrentTable;
                grdRefBanca.DataBind();
            }
        }
        else
        {
            Response.Write("vacio..");
        }

        //Set Previous Data on Postbacks
        SetPreviousData();
    }

    private void SetPreviousData()
    {
        int rowIndex = 0;
        if (ViewState["CurrentTable1"] != null)
        {
            DataTable dt = (DataTable)ViewState["CurrentTable1"];
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    //Set the Previous Selected Items on Each DropDownList on Postbacks
                    TextBox box2 = (TextBox)grdRefBanca.Rows[i].Cells[0].FindControl("txtRBinstitucion");
                    DropDownList box3 = (DropDownList)grdRefBanca.Rows[i].Cells[1].FindControl("ddlRBTipCuenta");
                    TextBox box4 = (TextBox)grdRefBanca.Rows[i].Cells[2].FindControl("txtNumCuenta");
                    TextBox box5 = (TextBox)grdRefBanca.Rows[i].Cells[3].FindControl("txtRBCifras");
                    TextBox box6 = (TextBox)grdRefBanca.Rows[i].Cells[4].FindControl("txtRBObserva");

                    if (i < dt.Rows.Count - 1)
                    {
                        box2.Text = dt.Rows[i]["Institución"].ToString();
                        box3.Text = dt.Rows[i]["Tip.Cuenta"].ToString();
                        box4.Text = dt.Rows[i]["#Cuenta"].ToString();
                        box5.Text = dt.Rows[i]["Cifras"].ToString();
                        box6.Text = dt.Rows[i]["Observaciones"].ToString();
                    }

                    rowIndex++;
                }
            }
        }
    }

    protected void cmdNuevoRegistro_Click(object sender, EventArgs e)
    {
        string sCed = ((TextBox)grdRefBanca.Rows[grdRefBanca.Rows.Count - 1].FindControl("txtRBinstitucion")).Text;
        string sBeneA = ((DropDownList)grdRefBanca.Rows[grdRefBanca.Rows.Count - 1].FindControl("ddlRBTipCuenta")).Text;
        string sBeneN = ((TextBox)grdRefBanca.Rows[grdRefBanca.Rows.Count - 1].FindControl("txtNumCuenta")).Text;
        string sParen = ((TextBox)grdRefBanca.Rows[grdRefBanca.Rows.Count - 1].FindControl("txtRBCifras")).Text;
        string sSEC = ((TextBox)grdRefBanca.Rows[grdRefBanca.Rows.Count - 1].FindControl("txtRBObserva")).Text;
        if (sBeneA.Trim().Length == 0 || sCed.Trim().Length == 0 || sParen.Trim().Length == 0 || sBeneN.Trim().Length == 0 || sSEC.Trim().Length == 0)
            return;
        AddNewRowToGrid();
    }

    #endregion

    #region grilla Referencia Comercial

    private void SetInitialRow1()
    {
        DataTable dt = new DataTable();
        DataRow dr = null;

        //Define the Columns
        dt.Columns.Add(new DataColumn("Establecimiento", typeof(string)));
        dt.Columns.Add(new DataColumn("Deuda", typeof(string)));
        dt.Columns.Add(new DataColumn("Val.Plazo", typeof(string)));
        dt.Columns.Add(new DataColumn("Period.Plazo", typeof(string)));
        dt.Columns.Add(new DataColumn("Teléfono", typeof(string)));

        //Add a Dummy Data on Initial Load
        dr = dt.NewRow();
        //dr["RowNumber"] = 1;
        dt.Rows.Add(dr);

        //Store the DataTable in ViewState
        ViewState["CurrentTable2"] = dt;
        //Bind the DataTable to the Grid
        grdRComercio.DataSource = dt;
        grdRComercio.DataBind();
    }

    private void AddNewRowToGrid1()
    {
        if (ViewState["CurrentTable2"] != null)
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable2"];
            DataRow drCurrentRow = null;

            if (dtCurrentTable.Rows.Count > 0)
            {
                drCurrentRow = dtCurrentTable.NewRow();

                dtCurrentTable.Rows.Add(drCurrentRow);
                //Store the current data to ViewState
                ViewState["CurrentTable2"] = dtCurrentTable;

                for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                {
                    //extract the DropDownList Selected Items
                    TextBox box1 = (TextBox)grdRComercio.Rows[i].Cells[0].FindControl("txtREstablec");
                    TextBox box2 = (TextBox)grdRComercio.Rows[i].Cells[1].FindControl("txtRCDeuda");
                    TextBox box3 = (TextBox)grdRComercio.Rows[i].Cells[2].FindControl("txtRCValPlazo");
                    DropDownList box4 = (DropDownList)grdRComercio.Rows[i].Cells[3].FindControl("ddlRCPPlazo");//OJO
                    TextBox box5 = (TextBox)grdRComercio.Rows[i].Cells[4].FindControl("txtRCTelefono");

                    // Update the DataRow with the DDL Selected Items
                    dtCurrentTable.Rows[i]["Establecimiento"] = box1.Text;
                    dtCurrentTable.Rows[i]["Deuda"] = box2.Text;
                    dtCurrentTable.Rows[i]["Val.Plazo"] = box3.Text;
                    dtCurrentTable.Rows[i]["Period.Plazo"] = box4.Text;
                    dtCurrentTable.Rows[i]["Teléfono"] = box5.Text;
                }

                //Rebind the Grid with the current data
                grdRComercio.DataSource = dtCurrentTable;
                grdRComercio.DataBind();
            }
        }
        else
        {
            Response.Write("vacio..");
        }

        //Set Previous Data on Postbacks
        SetPreviousData1();
    }

    private void SetPreviousData1()
    {
        int rowIndex = 0;
        if (ViewState["CurrentTable2"] != null)
        {
            DataTable dt = (DataTable)ViewState["CurrentTable2"];
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    //Set the Previous Selected Items on Each DropDownList on Postbacks
                    TextBox box1 = (TextBox)grdRComercio.Rows[i].Cells[0].FindControl("txtREstablec");
                    TextBox box2 = (TextBox)grdRComercio.Rows[i].Cells[1].FindControl("txtRCDeuda");
                    TextBox box3 = (TextBox)grdRComercio.Rows[i].Cells[2].FindControl("txtRCValPlazo");
                    DropDownList box4 = (DropDownList)grdRComercio.Rows[i].Cells[3].FindControl("ddlRCPPlazo");//OJO
                    TextBox box5 = (TextBox)grdRComercio.Rows[i].Cells[4].FindControl("txtRCTelefono");

                    if (i < dt.Rows.Count - 1)
                    {
                        box1.Text = dt.Rows[i]["Establecimiento"].ToString();
                        box2.Text = dt.Rows[i]["Deuda"].ToString();
                        box3.Text = dt.Rows[i]["Val.Plazo"].ToString();
                        box4.Text = dt.Rows[i]["Period.Plazo"].ToString();
                        box5.Text = dt.Rows[i]["Teléfono"].ToString();
                    }

                    rowIndex++;
                }
            }
        }
    }

    protected void cmdNuevoRegistro1_Click(object sender, EventArgs e)
    {
        string s1 = ((TextBox)grdRComercio.Rows[grdRComercio.Rows.Count - 1].FindControl("txtREstablec")).Text;
        string s2 = ((TextBox)grdRComercio.Rows[grdRComercio.Rows.Count - 1].FindControl("txtRCDeuda")).Text;
        string s3 = ((TextBox)grdRComercio.Rows[grdRComercio.Rows.Count - 1].FindControl("txtRCValPlazo")).Text;
        string s4 = ((DropDownList)grdRComercio.Rows[grdRComercio.Rows.Count - 1].FindControl("ddlRCPPlazo")).Text;
        string s5 = ((TextBox)grdRComercio.Rows[grdRComercio.Rows.Count - 1].FindControl("txtRCTelefono")).Text;

        if (s1.Trim().Length == 0 || s2.Trim().Length == 0 || s3.Trim().Length == 0 || s4.Trim().Length == 0 || s5.Trim().Length == 0)
            return;
        AddNewRowToGrid1();
    }


    #endregion

    #region grilla Referencias Personal

    private void SetInitialRow2()
    {
        DataTable dt = new DataTable();
        DataRow dr = null;

        //Define the Columns
        dt.Columns.Add(new DataColumn("Nombres", typeof(string)));
        dt.Columns.Add(new DataColumn("Dirección", typeof(string)));
        dt.Columns.Add(new DataColumn("Teléfono", typeof(string)));

        //Add a Dummy Data on Initial Load
        dr = dt.NewRow();
        //dr["RowNumber"] = 1;
        dt.Rows.Add(dr);

        //Store the DataTable in ViewState
        ViewState["CurrentTable3"] = dt;
        //Bind the DataTable to the Grid
        grdRPersonales.DataSource = dt;
        grdRPersonales.DataBind();
    }

    private void SetInitialRow4()
    {
        DataTable dt = new DataTable();
        DataRow dr = null;

        //Define the Columns
        dt.Columns.Add(new DataColumn("Identificacion", typeof(string)));
        dt.Columns.Add(new DataColumn("Razon Social", typeof(string)));
        dt.Columns.Add(new DataColumn("Nacionalidad", typeof(string)));
        dt.Columns.Add(new DataColumn("% Accionistas", typeof(string)));

        //Add a Dummy Data on Initial Load
        dr = dt.NewRow();
        //dr["RowNumber"] = 1;
        dt.Rows.Add(dr);

        //Store the DataTable in ViewState
        ViewState["CurrentTable5"] = dt;
        //Bind the DataTable to the Grid
        grdAccionistas.DataSource = dt;
        grdAccionistas.DataBind();
    }

    private void AddNewRowToGrid2()
    {
        if (ViewState["CurrentTable3"] != null)
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable3"];
            DataRow drCurrentRow = null;

            if (dtCurrentTable.Rows.Count > 0)
            {
                drCurrentRow = dtCurrentTable.NewRow();

                dtCurrentTable.Rows.Add(drCurrentRow);
                //Store the current data to ViewState
                ViewState["CurrentTable3"] = dtCurrentTable;

                for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                {
                    //extract the DropDownList Selected Items
                    TextBox box1 = (TextBox)grdRPersonales.Rows[i].Cells[0].FindControl("txtRPNombres");
                    TextBox box2 = (TextBox)grdRPersonales.Rows[i].Cells[1].FindControl("txtRPDireccion");
                    TextBox box3 = (TextBox)grdRPersonales.Rows[i].Cells[2].FindControl("txtRPTelefono");


                    // Update the DataRow with the DDL Selected Items
                    dtCurrentTable.Rows[i]["Nombres"] = box1.Text;
                    dtCurrentTable.Rows[i]["Dirección"] = box2.Text;
                    dtCurrentTable.Rows[i]["Teléfono"] = box3.Text;
                }

                //Rebind the Grid with the current data
                grdRPersonales.DataSource = dtCurrentTable;
                grdRPersonales.DataBind();
            }
        }
        else
        {
            Response.Write("vacio..");
        }

        //Set Previous Data on Postbacks
        SetPreviousData2();
    }

    private void SetPreviousData2()
    {
        int rowIndex = 0;
        if (ViewState["CurrentTable3"] != null)
        {
            DataTable dt = (DataTable)ViewState["CurrentTable3"];
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    //Set the Previous Selected Items on Each DropDownList on Postbacks
                    TextBox box1 = (TextBox)grdRPersonales.Rows[i].Cells[0].FindControl("txtRPNombres");
                    TextBox box2 = (TextBox)grdRPersonales.Rows[i].Cells[1].FindControl("txtRPDireccion");
                    TextBox box3 = (TextBox)grdRPersonales.Rows[i].Cells[2].FindControl("txtRPTelefono");

                    if (i < dt.Rows.Count - 1)
                    {
                        box1.Text = dt.Rows[i]["Nombres"].ToString();
                        box2.Text = dt.Rows[i]["Dirección"].ToString();
                        box3.Text = dt.Rows[i]["Teléfono"].ToString();
                    }

                    rowIndex++;
                }
            }
        }
    }

    private void SetInitialRow3()
    {
        DataTable dt = new DataTable();
        DataRow dr = null;

        //Define the Columns
        dt.Columns.Add(new DataColumn("CodigoPais", typeof(string)));
        dt.Columns.Add(new DataColumn("Pais", typeof(string)));
        dt.Columns.Add(new DataColumn("Identificación", typeof(string)));

        //Add a Dummy Data on Initial Load
        dr = dt.NewRow();
        //dr["RowNumber"] = 1;
        dt.Rows.Add(dr);

        //Store the DataTable in ViewState
        ViewState["CurrentTable4"] = dt;
        //Bind the DataTable to the Grid
        grdResidFiscal.DataSource = dt;
        grdResidFiscal.DataBind();
    }
    private void SetPreviousData3()
    {
        int rowIndex = 0;
        if (ViewState["CurrentTable4"] != null)
        {
            DataTable dt = (DataTable)ViewState["CurrentTable4"];
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    //Set the Previous Selected Items on Each DropDownList on Postbacks
                    TextBox box0 = (TextBox)grdResidFiscal.Rows[i].Cells[0].FindControl("txtCodPaisgrd");
                    TextBox box1 = (TextBox)grdResidFiscal.Rows[i].Cells[1].FindControl("txtPais");
                    TextBox box2 = (TextBox)grdResidFiscal.Rows[i].Cells[2].FindControl("txtidentificacion");

                    if (i < dt.Rows.Count - 1)
                    {
                        box0.Text = dt.Rows[i]["CodigoPais"].ToString();
                        box1.Text = dt.Rows[i]["Pais"].ToString();
                        box2.Text = dt.Rows[i]["Identificación"].ToString();
                    }

                    rowIndex++;
                }
            }
        }
    }

    private void SetPreviousData4()
    {
        int rowIndex = 0;
        if (ViewState["CurrentTable5"] != null)
        {
            DataTable dt = (DataTable)ViewState["CurrentTable5"];
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    //Set the Previous Selected Items on Each DropDownList on Postbacks
                    TextBox box1 = (TextBox)grdAccionistas.Rows[i].Cells[0].FindControl("txtIdAccionistas");
                    TextBox box2 = (TextBox)grdAccionistas.Rows[i].Cells[1].FindControl("txtRazonSocial");
                    TextBox box3 = (TextBox)grdAccionistas.Rows[i].Cells[2].FindControl("txtNacionalidad");
                    TextBox box4 = (TextBox)grdAccionistas.Rows[i].Cells[3].FindControl("txtPorcentAccionistas");

                    if (i < dt.Rows.Count - 1)
                    {
                        box1.Text = dt.Rows[i]["Identificacion"].ToString();
                        box2.Text = dt.Rows[i]["Razon Social"].ToString();
                        box3.Text = dt.Rows[i]["Nacionalidad"].ToString();
                        box4.Text = dt.Rows[i]["% Accionistas"].ToString();

                    }
                    rowIndex++;
                }
            }
        }
    }
    protected void cmdNuevoRegistro2_Click(object sender, EventArgs e)
    {
        string s1 = ((TextBox)grdRPersonales.Rows[grdRPersonales.Rows.Count - 1].FindControl("txtRPNombres")).Text;
        string s2 = ((TextBox)grdRPersonales.Rows[grdRPersonales.Rows.Count - 1].FindControl("txtRPDireccion")).Text;
        string s3 = ((TextBox)grdRPersonales.Rows[grdRPersonales.Rows.Count - 1].FindControl("txtRPTelefono")).Text;

        if (s1.Trim().Length == 0 || s2.Trim().Length == 0 || s3.Trim().Length == 0)
            return;
        AddNewRowToGrid2();
    }


    #endregion

    private string valCha(string s)
    {
        if (s.Equals(null))
            return "";
        return s.Trim();
    }

    private string valNum(string s)
    {
        try
        {
            decimal d = Convert.ToDecimal(s);
            return d.ToString();
        }
        catch { }
        return "0";
    }

    private string valFec(string s)
    {
        try
        {
            System.DateTime f = Convert.ToDateTime(s);
            return f.ToShortDateString();
        }
        catch { }
        return System.DateTime.Now.ToShortDateString();
    }
    string sNumSol, sCodsSocio, sArchii, sSecuenciaSol;

    protected void GrabarSolicitud(object sender, EventArgs e)
    {//el más largo ingreso de parámetros, por mucho
     //VALORES NO DEFINIDOS
        string s_p_err = "";
        try
        {

            //--Se valida Social Security
            if (ddlPersonaEEUU.SelectedValue == "S" && txtFlagSocialSecurity.Text == "1")
            {
                OKMessageBox1.ShowMessage("El Nro. Idenficacion debe tener 9 dígitos numéricos.", "Identificación CRS");
                return;
            }

            if (txtCodSocio.Text.Length != 0)
            {
                modo.Text = "e";
            }

            //*****************************************
            DataSet dtA = new DataSet();

            DataTable dt = new DataTable("SociosRubros");

            dt.Columns.Add("CODIGO_RUB");
            dt.Columns.Add("DESCRIPCION");
            dt.Columns.Add("VALOR");
            dt.Columns.Add("FREC_CARGA");

            for (int i = 0; i < grdSocioAgregaRub.Rows.Count; i++)
            {
                DataRow dw = dt.NewRow();

                dw["CODIGO_RUB"] = ((Label)grdSocioAgregaRub.Rows[i].FindControl("lblCodRubSocioGRD")).Text;
                dw["DESCRIPCION"] = ((Label)grdSocioAgregaRub.Rows[i].FindControl("lblDesRubSocioGRD")).Text;
                dw["VALOR"] = ((Label)grdSocioAgregaRub.Rows[i].FindControl("lblvalorRubSocioGRD")).Text;
                dw["FREC_CARGA"] = ((Label)grdSocioAgregaRub.Rows[i].FindControl("lblFrecRubSocioGRD")).Text;


                dt.Rows.Add(dw);
            }

            dtA.Tables.Add(dt);

            string codantmigra = "0";

            bool b = false;
            string marginal;
            string sNumeroTelefono = "S/N";

            DataTable dtRef1 = (DataTable)ViewState["CurrentTable1"];//bancarias
            DataTable dtRef2 = (DataTable)ViewState["CurrentTable2"];//comerciales
            DataTable dtRef3 = (DataTable)ViewState["CurrentTable3"];//personales
            //DataTable dtResidFiscal = (DataTable)ViewState["CurrentTable4"];//Residencia Fiscal
            //DataTable dtConsejoAccionistas = (DataTable)ViewState["CurrentTable5"];//Consejo Accionistas
            
            DataTable dtAcc = new DataTable("ACCIONISTA");

            dtAcc.Columns.Add("ID_ACCIONISTA");
            dtAcc.Columns.Add("RAZON_SOCIAL");
            dtAcc.Columns.Add("NACIONALIDAD");
            dtAcc.Columns.Add("PORCENT_ACCIONISTA");

            for (int i = 0; i < grdAccionistas.Rows.Count; i++)
            {
                if (((TextBox)grdAccionistas.Rows[i].FindControl("txtIdAccionistas")).Text.Trim().Length != 0 &&
                    ((TextBox)grdAccionistas.Rows[i].FindControl("txtRazonSocial")).Text.Trim().Length != 0 &&
                    ((TextBox)grdAccionistas.Rows[i].FindControl("txtNacionalidad")).Text.Trim().Length != 0 &&
                    ((TextBox)grdAccionistas.Rows[i].FindControl("txtPorcentAccionistas")).Text.Trim().Length != 0)
                {
                    DataRow dw = dtAcc.NewRow();

                    dw["ID_ACCIONISTA"] = ((TextBox)grdAccionistas.Rows[i].FindControl("txtIdAccionistas")).Text;
                    dw["RAZON_SOCIAL"] = ((TextBox)grdAccionistas.Rows[i].FindControl("txtRazonSocial")).Text;
                    dw["NACIONALIDAD"] = ((TextBox)grdAccionistas.Rows[i].FindControl("txtNacionalidad")).Text;
                    dw["PORCENT_ACCIONISTA"] = ((TextBox)grdAccionistas.Rows[i].FindControl("txtPorcentAccionistas")).Text;

                    dtAcc.Rows.Add(dw);
                }
            }

            DataTable dtConsejoAccionistas = new DataTable();
            if (dtAcc.Rows.Count != 0)
                dtConsejoAccionistas = dtAcc;
            else
                dtConsejoAccionistas = (DataTable)ViewState["CurrentTable5"];

            if (ddlEdadSocio.SelectedValue != "2")
            {
                if (((TextBox)grdRPersonales.Rows[0].FindControl("txtRPNombres")).Text.Length == 0 ||
                ((TextBox)grdRPersonales.Rows[0].FindControl("txtRPDireccion")).Text.Length == 0 ||
                ((TextBox)grdRPersonales.Rows[0].FindControl("txtRPTelefono")).Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar por lo menos una referecnia personal...");
                    return;
                }
            }

            if (lblc1.Text == "Cédula Repres.:" && txtCedulaConyuge.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar Información del Representante del menor.");
                return;
            }

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            if (chkUrbano.Checked)
            {
                if (txtCallePrinc.Text.Length < 8)
                {
                    OKMessageBox1.ShowMessage("La dirección de la Calle Pricipal es incorrecta, minimo tiene que ser 8 caracteres.");
                    return;
                }

                if (txtCalleSec.Text.Length == 0 || txtCalleSec.Text == ".")
                {
                    OKMessageBox1.ShowMessage("Tiene que Ingresar la información de la Calle Secundaria.");
                    return;
                }

                if (txtNumCasa.Text.Length == 0 || txtNumCasa.Text == ".")
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar el número de casa.");
                    return;
                }
            }

            if (txtSector.Text.Length == 0 || txtSector.Text == ".")
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar el Sector.");
                return;
            }

            if (rdbTelefonoSi.Checked && txtTelefono.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el número de teléfono");
                return;
            }
            if (txtCelular.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el número de celular");
                return;
            }

            if (lbltipopais.Text == "N")
            {
                if (rdbTelefonoSi.Checked && txtPrefijo.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede guardar al socio por que no existe el prefijo del teléfono.");
                    return;
                }


                sNumeroTelefono = txtPrefijo.Text + "" + txtTelefono.Text;
                if (rdbTelefonoNo.Checked)
                    sNumeroTelefono = "S/N";
                if (rdbTelefonoSi.Checked && txtTelefono.Text.Length != 0)
                {
                    if (sNumeroTelefono.Length < 9)
                    {
                        OKMessageBox1.ShowMessage("El número de teléfono esta incorrecto");
                        return;
                    }
                }
            }

            if (txtCelular.Text.Length != 0)
            {
                if (txtCelular.Text.Length < 10)
                {
                    OKMessageBox1.ShowMessage("El número de celular ingresado es incorrecto, debe contener 10 digitos.");
                    return;
                }
            }

            if (ddlCuentasOtrInsFinan.SelectedValue == "99")
            {
                OKMessageBox1.ShowMessage("Verificar si el socio tiene cuentas en otras Instituciones Financieras...");
                return;
            }
            //
            DataTable dtResidFiscal = null;
            //cambio sobre lo que esta almacenado

            if (ddlResideEEUU.SelectedValue == "S" && grdResidFiscal.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("Debe ingresar el Pais de Residencia");
                return;
            }

            if (grdResidFiscal.Rows.Count > 0)
            {
                dtResidFiscal = (DataTable)ViewState["CurrentTable4"];//Residencia Fiscal
                ViewState["CurrentTable4"] = dtResidFiscal;
                dtResidFiscal.Clear();

                for (int i = 0; i < grdResidFiscal.Rows.Count; i++)
                {
                    if (((TextBox)grdResidFiscal.Rows[i].FindControl("txtPais")).Text.ToString().Length != 0)
                    {
                        if (((TextBox)grdResidFiscal.Rows[i].FindControl("txtidentificacion")).Text.ToString().Length == 0)
                        {
                            OKMessageBox1.ShowMessage("Debe ingresar la identificacion de Pais de Residencia");
                            return;
                        }
                    }

                    dtResidFiscal.Rows.Add((((TextBox)grdResidFiscal.Rows[i].FindControl("txtCodPaisgrd")).Text.Trim()),
                          ((TextBox)grdResidFiscal.Rows[i].FindControl("txtPais")).Text.Trim(),
                          ((TextBox)grdResidFiscal.Rows[i].FindControl("txtidentificacion")).Text.Trim()
                           );
                }
            }
            if (ddlEtnia.SelectedValue == "0" && txtTipoPersona1.Text == "1")
            {
                OKMessageBox1.ShowMessage("Debe seleccionar una etnia");
                return;
            }
            //

            if (modo.Text.Equals("n"))//ingreso nuevo
            {
                if (lblGrabar.Text != "S")
                {
                    OKMessageBox1.ShowMessage("Ud. no tiene permisos para Ingresar Socios.<br>" +
                                              "Informar a Sistemas.");
                    return;
                }

                string sTipSector = "";
                if (chkUrbano.Checked)
                    sTipSector = "U";
                else if (chkRural.Checked)
                {
                    sTipSector = "R";
                    //txtCallePrinc.Text = ".";
                    //txtCalleSec.Text = ".";
                    //txtNumCasa.Text = ".";
                }

                if (chkMarginal.Checked)
                    marginal = "S";
                else
                    marginal = "N";


                if (txtTipoPersona1.Text.Equals("1"))//PERSONA NATURAL
                {
                    string sw1, sw2, sw3, sw4, sw6, sw7, sw8, sw9;

                    if (ddlEdadSocio.SelectedValue.Trim().Equals("1"))//si es mayor de edad
                    {
                        sw1 = "";
                        sw2 = "";
                        sw3 = "";
                        sw4 = "";
                        sw6 = txtCedulaConyuge.Text;
                        sw7 = txtNombreConyuge.Text;
                        sw8 = txtApelPatConyuge.Text;
                        sw9 = txtApelMatConyuge.Text;
                    }
                    else
                    {
                        sw1 = txtCedulaConyuge.Text;
                        sw2 = txtNombreConyuge.Text;
                        sw3 = txtApelPatConyuge.Text;
                        sw4 = txtApelMatConyuge.Text;
                        sw6 = "";
                        sw7 = "";
                        sw8 = "";
                        sw9 = "";
                    }

                    string fecha;

                    if (dpFechaNacConyuge.Text.Length == 0)
                    {
                        fecha = dpFechaNacConyuge.Text;
                        fecha = System.DateTime.Now.ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        fecha = Convert.ToDateTime(dpFechaNacConyuge.Text.ToString()).ToShortDateString();
                    }

                    if (ddlEdadSocio.SelectedValue != "2")
                    {

                        if (txtCodSubActi.Text.Length == 0 || txtDescSector.Text.Length == 0 || txtSubCod.Text.Length == 0 || ddlSubCodOcupaInd.SelectedValue.Length == 0 ||
                        txtDesOcupa.Text.Length == 0 || ddlDesOcupaInd.SelectedValue.Length == 0 || txtDirecComercialSocio.Text.Length == 0 || txtFuenteIngSocio.Text.Length == 0)
                        {
                            OKMessageBox1.ShowMessage("Tiene que ingresar información de la Actividad Económica y Ocupación del Socio.");
                            return;
                        }
                    }
                    else
                    {
                        txtDirecComercialSocio.Text = ".";
                        txtFuenteIngSocio.Text = ".";
                    }

                    string sEsfinanciera = "";

                    if (chkEsFinanciera.Checked == true)
                    {
                        sEsfinanciera = "S";
                    }
                    else
                    {
                        sEsfinanciera = "N";
                    }

                    if (dpNacSocio.Text.Length != 0)
                    {
                        b = (new clsTransaccion(objGen)).ingresoSociosNatural(out sNumSol, out sCodsSocio, txtTipoPersona1.Text, txtValidaSocio1.Text, txtUbiTipoId3.Text, ddlTipoReesidencia.SelectedValue,
                        txtLugarUbicaCod.Text, txtCallePrinc.Text, txtCalleSec.Text, txtSector.Text, llena(txtNumCasa.Text), sNumeroTelefono, txtLugarSoli2.Text,
                        txtFechSolicitud.Text, objUse.SCodAge, ddlEstadoSo.SelectedValue, txtObservaciones.Text, System.DateTime.Now.ToString(), objUse.SCodigoUser,
                        objUse.SCodigoEmp, objUse.SCodSuc, sSecuenciaSol, txtClasePersona1.Text, txtCelular.Text,
                        sTipSector, codantmigra, marginal, txtGrupoOrg1.Text,

                        txtApelPaterSocio.Text, txtApelMaterSocio.Text, txtNombresSocio.Text, ddlEsCivilSocio.Text, txtLugarNaciSocCod.Text, dpNacSocio.Text, ddlNivelInstSocio2.SelectedValue, ddlDesOcupaInd.SelectedValue, ddlGeneroSocio.Text, ddlEtnia.SelectedValue, ddlEstadoSo.SelectedValue,
                        txtDirecComercialSocio.Text, txtFuenteIngSocio.Text, sw1, sw2, sw3, sw4, sw6, sw7,
                        sw8, sw9, ddlEdadSocio.Text, ddlProfesionSocio2.SelectedValue, objUse.SCodigoEmp, txtCodSubActi.Text, TxtObsProfesion.Text, ddlSubCodOcupaInd.SelectedValue,
                        fecha, txtTIpoIDConyRepre.Text, ddlGeneroReprePN.SelectedValue,
                        ddlCuentasOtrInsFinan.SelectedValue, "N",
                        ddlPersonaEEUU.SelectedValue, txtIdPersEEUU.Text, ddlResideEEUU.SelectedValue, "", "", "", "", "", sEsfinanciera,
                        dtRef1, dtRef2, dtRef3, dtA, dtResidFiscal,

                        out s_p_err, out sError, out sArchii);
                        if (b && sError.Trim().Length == 0 && s_p_err.Trim().Length == 0)
                        {

                            txtNumSolicitud.Text = sNumSol;
                            txtCodSocio.Text = sCodsSocio;
                            txtCarpetaNUm.Text = sArchii;
                        }
                    }
                }
                else if (txtTipoPersona1.Text.Equals("2"))//JURíDICA
                {
                    string fecha, sMensajeError;

                    if (dpFechaNacRep2.Text.Length == 0)
                    {
                        fecha = dpFechaNacRep2.Text;
                        fecha = System.DateTime.Now.ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        fecha = Convert.ToDateTime(dpFechaNacRep2.Text.ToString()).ToShortDateString();
                    }

                    
                    /*string sValidaEmail = (new clsValidacion()).sValidaEmail(txtEmailJuridico.Text, out sMensajeError);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError);
                        return;
                    }*/


                    if (txtCodSubActi2.Text.Length == 0 || txtDescSectorJur.Text.Length == 0 || txtSudCod2.Text.Length == 0 ||
                        ddlSubCodOcupaInd2.SelectedValue.Length == 0 || txtDesOcupa2.Text.Length == 0 || ddlDesOcupaInd2.SelectedValue.Length == 0 ||
                        txtDirecComercialSocio2.Text.Length == 0 || txtFuenteIngSocio2.Text.Length == 0 || txtObjSocial.Text.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Tiene que ingresar la información de la Actividad Económica Ocupación del socio. ");
                        return;
                    }

                    if (ddlFinaLucroJuri.SelectedValue == "99")
                    {
                        OKMessageBox1.ShowMessage("Verificar si tiene Finalidad de Lucro...");
                        return;
                    }
                    string sPreg3 = "", sPreg4 = "", sPreg5 = "", sResp5 = "", sPreg6 = "", sEsfinanciera = "";

                    if (chkEsFinanciera.Checked == true)
                    {
                        sEsfinanciera = "S";
                        sPreg3 = ddlJuridPreg1.SelectedValue;
                        sPreg4 = ddlJuridPreg2.SelectedValue;
                        sPreg5 = ddlJuridPreg2.SelectedValue;
                        sResp5 = txtJuridPreg3.Text;
                        sPreg6 = ddlJuridPreg4.SelectedValue;
                    }

                    b = (new clsTransaccion(objGen)).ingresoSociosJuridica(out sNumSol, out sCodsSocio, txtTipoPersona1.Text, txtValidaSocio1.Text, txtUbiTipoId3.Text, ddlTipoReesidencia.SelectedValue,
                    txtLugarUbicaCod.Text, txtCallePrinc.Text, txtCalleSec.Text, txtSector.Text, llena(txtNumCasa.Text), sNumeroTelefono, txtLugarSoli2.Text,
                    txtFechSolicitud.Text, objUse.SCodAge, ddlEstadoSo.SelectedValue, txtObservaciones.Text, System.DateTime.Now.ToString(), objUse.SCodigoUser,
                    objUse.SCodigoEmp, objUse.SCodSuc, sSecuenciaSol, txtClasePersona1.Text, txtCelular.Text,
                    sTipSector, codantmigra, marginal, txtGrupoOrg1.Text,

                    txtRazonSocialEmp.Text, txtApeRepEmp1.Text, txtNomRepEmp1.Text, txtCedulaRepEmp1.Text, dpFechaNacRep1.Text, txtApeRepEmp2.Text, txtNomRepEmp2.Text, txtCedulaRepEmp2.Text, fecha,
                    ddlEstadoSo.SelectedValue, txtDirecComercialSocio2.Text, txtFuenteIngSocio2.Text, objUse.SCodigoEmp, txtCodSubActi2.Text, ddlDesOcupaInd2.SelectedValue, ddlSubCodOcupaInd2.SelectedValue,
                    ddlGeneroRepPerJu1.SelectedValue, ddlGenroRepPerJu2.SelectedValue, txtTipoIDRep1.Text, txtTipoIDRepre2.Text, txtEmailJuridico.Text, txtFechaConstitucion.Text, txtObjSocial.Text,
                    ddlCuentasOtrInsFinan.SelectedValue, ddlFinaLucroJuri.SelectedValue,
                    ddlPersonaEEUU.SelectedValue, txtIdPersEEUU.Text, ddlResideEEUU.SelectedValue, sPreg3, sPreg4, sPreg5, sResp5, sPreg6, sEsfinanciera,
                    dtRef1, dtRef2, dtRef3, dtA, dtResidFiscal, dtConsejoAccionistas,

                    out s_p_err, out sError, out sArchii);
                    if (b && sError.Trim().Length == 0 && s_p_err.Trim().Length == 0)
                    {
                        txtNumSolicitud.Text = sNumSol;
                        txtCodSocio.Text = sCodsSocio;
                        txtCarpetaNUm.Text = sArchii;
                    }
                }
                else if (txtTipoPersona1.Text.Equals("3"))//Informal o de hecho
                {
                    string fecha;

                    if (dpNacRep4.Text.Length == 0)
                    {
                        fecha = dpNacRep4.Text;
                        fecha = System.DateTime.Now.ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        fecha = Convert.ToDateTime(dpNacRep4.Text.ToString()).ToShortDateString();
                    }

                    b = (new clsTransaccion(objGen)).ingresoSociosInformal(out sNumSol, out sCodsSocio, txtTipoPersona1.Text, txtValidaSocio1.Text, txtUbiTipoId3.Text, ddlTipoReesidencia.SelectedValue,
                    txtLugarUbicaCod.Text, txtCallePrinc.Text, txtCalleSec.Text, txtSector.Text, llena(txtNumCasa.Text), sNumeroTelefono, txtLugarSoli2.Text,
                    txtFechSolicitud.Text, objUse.SCodAge, ddlEstadoSo.SelectedValue, txtObservaciones.Text, System.DateTime.Now.ToString(), objUse.SCodigoUser,
                    objUse.SCodigoEmp, objUse.SCodSuc, sSecuenciaSol, txtClasePersona1.Text, txtCelular.Text,
                    sTipSector, codantmigra, marginal, txtGrupoOrg1.Text,

                    txtRazonSocOrga.Text, txtFinalidadOrga.Text, txtApeRepEmp3.Text, txtNomRepEmp3.Text, txtCedulaRep3.Text, dpNacRep3.Text, txtApeRepEmp4.Text, txtNomRepEmp4.Text, txtCedulaRep4.Text, fecha,
                    ddlEstadoSo.SelectedValue, txtDirecComercialSocio3.Text, txtFuenteIngSocio3.Text, objUse.SCodigoEmp, txtObservaciones.Text, ddlSecActi3.SelectedValue, ddlDesOcupaInd3.SelectedValue, ddlSubCodOcupaInd3.SelectedValue,
                    ddlCuentasOtrInsFinan.SelectedValue, ddlFinaLucroJuri.SelectedValue,
                    dtRef1, dtRef2, dtRef3, dtA,

                    out s_p_err, out sError, out sArchii);
                    if (b && sError.Trim().Length == 0 && s_p_err.Trim().Length == 0)
                    {
                        txtNumSolicitud.Text = sNumSol;
                        txtCodSocio.Text = sCodsSocio;
                        txtCarpetaNUm.Text = sArchii;
                    }
                }

                if (b && sError.Trim().Length == 0 && s_p_err.Trim().Length == 0)
                {
                    oculto.Text = sCodsSocio;
                    modo.Text = "e";

                    btnGuardar.Enabled = false;
                    OKMessageBox1.ShowMessage("El Ingreso del Socio:" + sCodsSocio + " se ha realizado con éxito, Si desea Imprimir el Documento Presione el Boton de Imprimir");
                }
                else
                {
                    //OKMessageBox1.ShowMessage(s_p_err + ". " + sError, "Atención");

                    if (dpNacSocio.Text.Length == 0 && txtTipoPersona1.Text == "1")
                    {
                        OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha de Nacimiento del Socio...");
                    }

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR SOCIO", s_p_err + " == " + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR SOCIO");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }
            }

            //-----------------------------------------------------------------------------------------------------
            else if (modo.Text.Equals("e"))//modo edición
            {
                if (lblEditar.Text != "S")
                {
                    OKMessageBox1.ShowMessage("Ud. no tiene permisos para Actualizar Socios.<br>" +
                                              "Informar a Sistemas.");
                    return;
                }

                /*string sNumeroTelefono;

                if (txtPrefijo.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede guardar al socio por que no existe el prefijo del teléfono.");
                    return;
                }

                sNumeroTelefono = txtPrefijo.Text + "" + txtTelefono.Text;
                if (sNumeroTelefono.Length < 9)
                {
                    OKMessageBox1.ShowMessage("El número de teléfono esta incorrecto");
                    return;
                }*/

                string sPvError = "";

                sCodsSocio = txtCodSocio.Text;
                txtCodSocio.Text = sCodsSocio;

                string sTipSector = "";
                if (chkUrbano.Checked)
                    sTipSector = "U";
                else if (chkRural.Checked)
                {
                    sTipSector = "R";
                    //txtCallePrinc.Text = ".";
                    //txtCalleSec.Text = ".";
                    //txtNumCasa.Text = ".";
                }

                if (chkMarginal.Checked)
                    marginal = "S";
                else
                    marginal = "N";

                string sw1, sw2, sw3, sw4, sw6, sw7, sw8, sw9;

                if (ddlEdadSocio.SelectedValue.Trim().Equals("1"))//si es mayor de edad
                {
                    sw1 = "";
                    sw2 = "";
                    sw3 = "";
                    sw4 = "";
                    sw6 = txtCedulaConyuge.Text;
                    sw7 = txtNombreConyuge.Text;
                    sw8 = txtApelPatConyuge.Text;
                    sw9 = txtApelMatConyuge.Text;
                }
                else
                {
                    sw1 = txtCedulaConyuge.Text;
                    sw2 = txtNombreConyuge.Text;
                    sw3 = txtApelPatConyuge.Text;
                    sw4 = txtApelMatConyuge.Text;
                    sw6 = "";
                    sw7 = "";
                    sw8 = "";
                    sw9 = "";
                }

                string sOcup = "";

                string sGrup = "0";

                if (txtGrupoOrg1.Text.Trim().Length != 0)
                    sGrup = txtGrupoOrg1.Text.Trim();


                b = (new clsTransaccion(objGen)).ActualizaSociosA(txtCodSocio.Text, txtCodSocio.Text, txtTipoPersona1.Text, txtValidaSocio1.Text, txtValidaSocio3.Text, ddlTipoReesidencia.SelectedValue,
                txtLugarUbicaCod.Text, txtCallePrinc.Text, txtCalleSec.Text, txtSector.Text, llena(txtNumCasa.Text), sNumeroTelefono, txtLugarSoli2.Text,
                txtFechSolicitud.Text, objUse.SCodAge, ddlEstadoSo.SelectedValue, txtObservaciones.Text, System.DateTime.Now.ToString(), objUse.SCodigoUser, objUse.SCodigoEmp,
                objUse.SCodSuc, txtNumSolicitud.Text, txtClasePersona1.Text, txtCelular.Text, sTipSector, marginal,
                sGrup, out sPvError, out sError);

                b = (new clsTransaccion(objGen)).AdiosReferencias(txtCodSocio.Text, out sPvError, out sError);

                if (b)
                {
                    sCodsSocio = txtCodSocio.Text;
                    txtCodSocio.Text = sCodsSocio;

                    if (chkUrbano.Checked)
                        sTipSector = "U";
                    else if (chkRural.Checked)
                    {
                        sTipSector = "R";
                        //txtCallePrinc.Text = ".";
                        //txtCalleSec.Text = ".";
                        //txtNumCasa.Text = ".";
                    }

                    if (chkMarginal.Checked)
                        marginal = "S";
                    else
                        marginal = "N";

                    if (txtTipoPersona1.Text.Equals("1"))//PERSONA NATURAL
                    {
                        if (ddlEdadSocio.SelectedValue.Trim().Equals("1"))//si es mayor de edad
                        {
                            sw1 = "";
                            sw2 = "";
                            sw3 = "";
                            sw4 = "";
                            sw6 = txtCedulaConyuge.Text;
                            sw7 = txtNombreConyuge.Text;
                            sw8 = txtApelPatConyuge.Text;
                            sw9 = txtApelMatConyuge.Text;
                        }
                        else
                        {
                            sw1 = txtCedulaConyuge.Text;
                            sw2 = txtNombreConyuge.Text;
                            sw3 = txtApelPatConyuge.Text;
                            sw4 = txtApelMatConyuge.Text;
                            sw6 = "";
                            sw7 = "";
                            sw8 = "";
                            sw9 = "";
                        }
                        string fecha;
                        if (txtGrupoOrg1.Text.Trim().Length != 0)
                            sGrup = txtGrupoOrg1.Text.Trim();

                        if (dpFechaNacConyuge.Text.Length == 0)
                        {
                            fecha = dpFechaNacConyuge.Text;
                            fecha = System.DateTime.Now.ToString("dd/MM/yyyy");
                        }
                        else
                        {
                            fecha = Convert.ToDateTime(dpFechaNacConyuge.Text.ToString()).ToShortDateString();
                        }

                        if (ddlEdadSocio.SelectedValue != "2")
                        {

                            if (txtCodSubActi.Text.Length == 0 || txtDescSector.Text.Length == 0 || txtSubCod.Text.Length == 0 || ddlSubCodOcupaInd.SelectedValue.Length == 0 ||
                                 txtDesOcupa.Text.Length == 0 || ddlDesOcupaInd.SelectedValue.Length == 0 || txtDirecComercialSocio.Text.Length == 0 || txtFuenteIngSocio.Text.Length == 0)
                            {
                                OKMessageBox1.ShowMessage("Tiene que ingresar información de la Actividad Económica y Ocupación del Socio.");
                                return;
                            }
                        }
                        string sEsfinanciera = "";

                        if (chkEsFinanciera.Checked == true)
                        {
                            sEsfinanciera = "S";
                        }
                        else
                        {
                            sEsfinanciera = "N";
                        }

                        b = (new clsTransaccion(objGen)).EditaSociosNatural("0", txtCodSocio.Text, txtTipoPersona1.Text, txtValidaSocio1.Text, txtUbiTipoId3.Text, ddlTipoReesidencia.SelectedValue,
                        txtLugarUbicaCod.Text, txtCallePrinc.Text, txtCalleSec.Text, txtSector.Text, llena(txtNumCasa.Text), sNumeroTelefono, txtLugarSoli2.Text,
                        txtFechSolicitud.Text, txtAgencia1.Text, ddlEstadoSo.SelectedValue, txtObservaciones.Text, System.DateTime.Now.ToString(), objUse.SCodigoUser,
                        objUse.SCodigoEmp, txtSucursal1.Text, "0", txtClasePersona1.Text, txtCelular.Text,
                        sTipSector, codantmigra, marginal, sGrup,

                        txtApelPaterSocio.Text, txtApelMaterSocio.Text, txtNombresSocio.Text, ddlEsCivilSocio.SelectedValue, txtLugarNaciSocCod.Text, dpNacSocio.Text,
                        ddlNivelInstSocio2.SelectedValue, ddlDesOcupaInd.SelectedItem.Value, ddlGeneroSocio.Text, ddlEtnia.SelectedValue, ddlEstadoSo.SelectedItem.Value,
                        txtDirecComercialSocio.Text, txtFuenteIngSocio.Text, sw1, sw2, sw3, sw4, sw6, sw7,
                        sw8, sw9, ddlEdadSocio.Text, txtProfesionSocio1.Text, objUse.SCodigoEmp, txtCodSubActi.Text, TxtObsProfesion.Text,
                        ddlSubCodOcupaInd.SelectedItem.Value, fecha, txtTIpoIDConyRepre.Text, ddlGeneroReprePN.SelectedValue,
                        ddlCuentasOtrInsFinan.SelectedValue, "N",
                        ddlPersonaEEUU.SelectedValue, txtIdPersEEUU.Text, ddlResideEEUU.SelectedValue, "", "", "", "", "", sEsfinanciera,
                        dtRef1, dtRef2, dtRef3, dtA, dtResidFiscal,
                        out s_p_err, out sError);

                    } //FIN PER NATURAAL MIGUEL

                    // PARA PERSONA JURIDICA
                    if (txtTipoPersona1.Text.Equals("2"))//JURíDICA
                    {
                        string sOcup2 = "", sMensajeError;

                        string sGrup2 = "0";

                        if (txtGrupoOrg1.Text.Trim().Length != 0)
                            sGrup2 = txtGrupoOrg1.Text.Trim();


                        /*string sValidaEmail = (new clsValidacion()).sValidaEmail(txtEmailJuridico.Text, out sMensajeError);
                        if (sMensajeError.Length != 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeError);
                            return;
                        }*/

                        if (txtCodSubActi2.Text.Length == 0 || txtDescSectorJur.Text.Length == 0 || txtSudCod2.Text.Length == 0 ||
                        ddlSubCodOcupaInd2.SelectedValue.Length == 0 || txtDesOcupa2.Text.Length == 0 || ddlDesOcupaInd2.SelectedValue.Length == 0 ||
                        txtDirecComercialSocio2.Text.Length == 0 || txtFuenteIngSocio2.Text.Length == 0 || txtObjSocial.Text.Length == 0)
                        {
                            OKMessageBox1.ShowMessage("Tiene que ingresar la información de la Actividad Económica Ocupación del socio. ");
                            return;
                        }

                        if (ddlFinaLucroJuri.SelectedValue == "99")
                        {
                            OKMessageBox1.ShowMessage("Verificar si tiene Finalidad de Lucro...");
                            return;
                        }

                        string sPreg3 = "", sPreg4 = "", sPreg5 = "", sResp5 = "", sPreg6 = "", sEsfinanciera = "";

                        if (chkEsFinanciera.Checked == true)
                        {
                            sEsfinanciera = "S";
                            sPreg3 = ddlJuridPreg1.SelectedValue;
                            sPreg4 = ddlJuridPreg2.SelectedValue;
                            sPreg5 = ddlJuridPreg2.SelectedValue;
                            sResp5 = txtJuridPreg3.Text;
                            sPreg6 = ddlJuridPreg4.SelectedValue;
                        }
                        else
                        {
                            sEsfinanciera = "N";
                        }

                        string fecha;

                        if (dpFechaNacRep2.Text.Length == 0)
                        {
                            fecha = dpFechaNacRep2.Text;
                            fecha = System.DateTime.Now.ToString("dd/MM/yyyy");
                        }
                        else
                        {
                            fecha = Convert.ToDateTime(dpFechaNacRep2.Text.ToString()).ToShortDateString();
                        }

                        b = (new clsTransaccion(objGen)).EditaSociosJuridica(txtNumSolicitud.Text, txtCodSocio.Text, txtTipoPersona1.Text, txtValidaSocio1.Text, txtUbiTipoId3.Text, ddlTipoReesidencia.SelectedValue,
                        txtLugarUbicaCod.Text, txtCallePrinc.Text, txtCalleSec.Text, txtSector.Text, llena(txtNumCasa.Text), sNumeroTelefono, txtLugarSoli2.Text,
                        txtFechSolicitud.Text, txtAgencia1.Text, ddlEstadoSo.SelectedValue, txtObservaciones.Text, System.DateTime.Now.ToString(), objUse.SCodigoUser,
                        objUse.SCodigoEmp, txtSucursal1.Text, "0", txtClasePersona1.Text, txtCelular.Text,
                        sTipSector, codantmigra, marginal, sGrup2,

                        txtRazonSocialEmp.Text, txtApeRepEmp1.Text, txtNomRepEmp1.Text, txtCedulaRepEmp1.Text, dpFechaNacRep1.Text, txtApeRepEmp2.Text, txtNomRepEmp2.Text, txtCedulaRepEmp2.Text, fecha,
                        ddlEstadoSo.SelectedValue, txtDirecComercialSocio2.Text, txtFuenteIngSocio2.Text, objUse.SCodigoEmp, txtCodSocio.Text, txtCodSubActi2.Text, ddlSubCodOcupaInd2.SelectedValue, ddlDesOcupaInd2.SelectedValue,
                        ddlGeneroRepPerJu1.SelectedValue, ddlGenroRepPerJu2.SelectedValue, txtTipoIDRep1.Text, txtTipoIDRepre2.Text, txtEmailJuridico.Text, txtFechaConstitucion.Text, txtObjSocial.Text,
                        ddlCuentasOtrInsFinan.SelectedValue, ddlFinaLucroJuri.SelectedValue,
                        ddlPersonaEEUU.SelectedValue, txtIdPersEEUU.Text, ddlResideEEUU.SelectedValue, sPreg3, sPreg4, sPreg5, sResp5, sPreg6, sEsfinanciera,
                        dtRef1, dtRef2, dtRef3, dtA, dtResidFiscal, dtConsejoAccionistas,

                        out s_p_err, out sError);
                    } // FIN PERSONA JURIDICA

                    if (txtTipoPersona1.Text.Equals("3"))//Informal o de hecho
                    {
                        if (txtGrupoOrg1.Text.Trim().Length != 0)
                            sGrup = txtGrupoOrg1.Text.Trim();


                        b = (new clsTransaccion(objGen)).EditaSociosInformal(txtNumSolicitud.Text, txtCodSocio.Text, txtTipoPersona1.Text, txtValidaSocio1.Text, txtUbiTipoId3.Text, ddlTipoReesidencia.SelectedValue,
                        txtLugarUbicaCod.Text, txtCallePrinc.Text, txtCalleSec.Text, txtSector.Text, llena(txtNumCasa.Text), sNumeroTelefono, txtLugarSoli2.Text,
                        txtFechSolicitud.Text, txtAgencia1.Text, ddlEstadoSo.SelectedValue, txtObservaciones.Text, System.DateTime.Now.ToString(), objUse.SCodigoUser,
                        objUse.SCodigoEmp, txtSucursal1.Text, "0", txtClasePersona1.Text, txtCelular.Text,
                        sTipSector, codantmigra, marginal, sGrup,

                        txtRazonSocOrga.Text, txtFinalidadOrga.Text, txtApeRepEmp3.Text, txtNomRepEmp3.Text, txtCedulaRep3.Text, dpNacRep3.Text, txtApeRepEmp4.Text, txtNomRepEmp4.Text, txtCedulaRep3.Text, dpNacRep3.Text,
                        ddlEstadoSo.SelectedValue, txtDirecComercialSocio3.Text, txtFuenteIngSocio3.Text, objUse.SCodigoEmp, txtCodSocio.Text, txtObservaciones.Text, ddlSecActi3.SelectedValue, ddlSubCodOcupaInd3.SelectedValue, ddlDesOcupaInd3.SelectedValue,
                        //"0", sOcup 
                        ddlCuentasOtrInsFinan.SelectedValue, ddlFinaLucroJuri.SelectedValue,
                        dtRef1, dtRef2, dtRef3, dtA,

                        out s_p_err, out sError);
                    }
                }

                if (b)
                {
                    if (s_p_err.Trim().Length != 0)
                    {
                        OKMessageBox1.ShowMessage(s_p_err, "Atención");
                    }
                    else
                    {
                        oculto.Text = sCodsSocio;
                        modo.Text = "e";

                        btnGuardar.Enabled = false;
                        OKMessageBox1.ShowMessage("La actualización del Socio:" + sCodsSocio + " se ha realizado con éxito, Si desea Imprimir el Documento Presione el Boton de Imprimir");
                    }
                }
                else
                {
                    //OKMessageBox1.ShowMessage(s_p_err + ". " + sError, "Atención");

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ACTUALIZAR INFORMACION", s_p_err + ". " + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ACTUALIZAR INFORMACION");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR", "" + ex + " - " + sError + " - " + s_p_err, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

            }
        }
    }//fin grabar solicitud

    private string llena(string ent)
    {
        if (ent.Trim().Length == 0)
            return ".";
        return ent;
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {//lógica de impresión AQUÍ

        ImprimeSolicitud();
    }

    protected void chkUrbano_CheckedChanged(object sender, EventArgs e)
    {
        deRuralAUrbano();
        chkMarginal.Focus();
    }

    protected void chkRural_CheckedChanged(object sender, EventArgs e)
    {
        deRuralAUrbano();
    }

    private void deRuralAUrbano()
    {
        if (chkUrbano.Checked)
        {
            //txtCallePrinc.Text = "";
            //txtCalleSec.Text = "";
            //txtNumCasa.Text = "";
            txtCallePrinc.Visible = true;
            txtCalleSec.Visible = true;
            txtNumCasa.Visible = true;
            lbl01.Visible = true;
            lbl02.Visible = true;
            lbl03.Visible = true;
        }
        else
        {
            /*txtCallePrinc.Text = ".";
            //txtCallePrinc.Visible = false;
            //txtCalleSec.Text = ".";
            //txtCalleSec.Visible = false;
            //txtNumCasa.Text = ".";
            //txtNumCasa.Visible = false;
            //lbl01.Visible = false;
            //lbl02.Visible = false;
            //lbl03.Visible = false; */

            //txtCallePrinc.Text = "";
            //txtCalleSec.Text = "";
            //txtNumCasa.Text = "";
            txtCallePrinc.Visible = true;
            txtCalleSec.Visible = true;
            txtNumCasa.Visible = true;
            lbl01.Visible = true;
            lbl02.Visible = true;
            lbl03.Visible = true;
        }
    }

    protected void txtValidaSocio1_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ddlValidaSocio2.SelectedValue = txtValidaSocio1.Text;
        }
        catch
        {
            txtValidaSocio1.Focus();

        }
    }

    protected void txtLugarSoli2_TextChanged(object sender, EventArgs e)
    {
        try
        {
            int i = txtLugarSoli2.Text.IndexOf('^');
            if (i >= 0)
            {
                txtLugarSoli1.Text = (Server.HtmlDecode(txtLugarSoli2.Text.Remove(0, i + 1)).Replace("&#209;", "Ñ")).Trim();
                txtLugarSoli2.Text = (txtLugarSoli2.Text.Remove(i, txtLugarSoli2.Text.Length - i)).Trim();
            }
            else
            {//BUSCAR LUGAR POR CODIGO
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql("select descripcion from SOCIOS_LUGARES WHERE codigo =" + txtLugarSoli2.Text, out sError));
                if (ds.Tables[0].Rows.Count == 0)
                    txtLugarSoli1.Text = "No encontrado";
                else
                    txtLugarSoli1.Text = ds.Tables[0].Rows[0][0].ToString().Trim();
            }
        }
        catch
        {
            txtLugarSoli1.Text = "No encontrado";
        }
    }

    protected void txtLugarNaciSocCod_TextChanged(object sender, EventArgs e)
    {
        try
        {
            int i = txtLugarNaciSocCod.Text.IndexOf('^');
            if (i >= 0)
            {
                txtLugarNaciSocDes.Text = (Server.HtmlDecode(txtLugarNaciSocCod.Text.Remove(0, i + 1)).Replace("&#209;", "Ñ")).Trim();
                txtLugarNaciSocCod.Text = (txtLugarNaciSocCod.Text.Remove(i, txtLugarNaciSocCod.Text.Length - i)).Trim();
            }
            else
            {//BUSCAR LUGAR POR CODIGO
                objGeneral objGen = (objGeneral)Session["servidor"];

                DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql("SELECT DESCRIPCION FROM (select * from( "
                                                                           + "Select  PAIS||' - '||provincia||' - '||CANTON ||' - '||PARROQUIA descripcion, "
                                                                           + "lpad(codigo_pais,2,'0')||lpad(codigo_provincia,2,'0')||lpad(codigo_ciudad,2,'0')||TRIM(TO_CHAR(codigo_parroquia,'09')) codigo "
                                                                           + "from v_lugares a where  codigo_pais='1' "
                                                                           + "union all "
                                                                           + "Select  PAIS, TO_CHAR(codigo_pais)  codigo "
                                                                           + "from v_lugares a where  codigo_pais<> '1' "
                                                                           + "))WHERE  codigo=" + txtLugarNaciSocCod.Text, out sError));



                if (ds.Tables[0].Rows.Count == 0)
                    txtLugarNaciSocDes.Text = "No encontrado";
                else
                    txtLugarNaciSocDes.Text = ds.Tables[0].Rows[0][0].ToString().Trim();
            }
        }
        catch
        {
            txtLugarNaciSocDes.Text = "No encontrado";
        }

        txtLugarNaciSocDes.Focus();
    }

    protected void txtLugarUbicaCod_TextChanged(object sender, EventArgs e)
    {

        try
        {
            int i = txtLugarUbicaCod.Text.IndexOf('^');
            if (i >= 0)
            {
                txtLugarUbicaDes.Text = (Server.HtmlDecode(txtLugarUbicaCod.Text.Remove(0, i + 1)).Replace("&#209;", "Ñ")).Trim();
                txtLugarUbicaCod.Text = txtLugarUbicaCod.Text.Remove(i, txtLugarUbicaCod.Text.Length - i).Trim();

                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql("select descripcion, prefijo, estado from SOCIOS_LUGARES WHERE codigo =" + txtLugarUbicaCod.Text, out sError));
                if (sError.Length == 0)
                {
                    lbltipopais.Text = ds.Tables[0].Rows[0]["estado"].ToString().Trim();
                    if (rdbTelefonoSi.Checked)
                        txtPrefijo.Text = ds.Tables[0].Rows[0]["prefijo"].ToString().Trim();
                    lblPrefijoTemp.Text = ds.Tables[0].Rows[0]["prefijo"].ToString().Trim();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSCAR PREFIJO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSCAR PREFIJO");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }
            }
            else
            {//BUSCAR LUGAR POR CODIGO
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql("select descripcion, prefijo, estado from SOCIOS_LUGARES WHERE codigo =" + txtLugarUbicaCod.Text, out sError));
                if (ds.Tables[0].Rows.Count == 0)
                    txtLugarUbicaDes.Text = "No encontrado";
                else
                {
                    lbltipopais.Text = ds.Tables[0].Rows[0]["estado"].ToString().Trim();
                    txtLugarUbicaDes.Text = ds.Tables[0].Rows[0]["descripcion"].ToString().Trim();
                    if (rdbTelefonoSi.Checked)
                        txtPrefijo.Text = ds.Tables[0].Rows[0]["prefijo"].ToString().Trim();
                    lblPrefijoTemp.Text = ds.Tables[0].Rows[0]["prefijo"].ToString().Trim();
                }
            }
        }
        catch
        {
            txtLugarUbicaDes.Text = "No encontrado";
        }
        txtLugarUbicaDes.Focus();
    }


    protected void ddlValidaSocio2_TextChanged(object sender, EventArgs e)
    {
        try
        {
            txtValidaSocio1.Text = ddlValidaSocio2.SelectedValue.ToString();
            txtUbiTipoId1.Text = txtValidaSocio1.Text;
            txtUbiTipoId2.Text = ddlValidaSocio2.SelectedItem.Text;
            txtUbiTipoId3.Text = txtValidaSocio3.Text;

            if (txtValidaSocio3.Text.Length != 0)
            {
                txtValidaSocio3_TextChanged(null, null);
            }
        }
        catch
        {
            txtValidaSocio1.Focus();
        }
    }

    protected void txtValidaSocio3_TextChanged(object sender, EventArgs e)
    {//validacion principal
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        string sMensaje, spverr;
        lblBandValSocio.Text = "0";

        pUbicacion.Enabled = true;
        pRbancarias.Enabled = true;
        pRcomerciales.Enabled = true;
        pRpersonales.Enabled = true;


        pnatural.Enabled = true;
        pjuridica.Enabled = true;
        phecho.Enabled = true;

        btnGuardar.Enabled = true;
        btnImprimirSoliSocio.Enabled = true;
        btnImprimeEspMonetaria.Enabled = true;
        btnRegistroCivil.Enabled = true;
        btnInformacionSocio.Enabled = true;

        bool b = (new clsInformacion(objGen)).ValidaIDIngresoSocio(txtValidaSocio1.Text, txtValidaSocio3.Text, objUse.SCodigoEmp, out sMensaje, out spverr, out sError);
        if (b && spverr.Trim().Length == 0 && sError.Trim().Length == 0)
        {

            pUbicacion.Enabled = true;
            pRbancarias.Enabled = true;
            pRcomerciales.Enabled = true;
            pRpersonales.Enabled = true;

            pnatural.Enabled = true;
            pjuridica.Enabled = true;
            phecho.Enabled = true;

            btnGuardar.Enabled = true;
            btnImprimirSoliSocio.Enabled = true;
            btnImprimeEspMonetaria.Enabled = true;
            btnRegistroCivil.Enabled = true;
            btnInformacionSocio.Enabled = true;

            txtUbiTipoId1.Text = txtValidaSocio1.Text;
            txtUbiTipoId2.Text = ddlValidaSocio2.SelectedItem.Text;
            txtUbiTipoId3.Text = txtValidaSocio3.Text;

            ddlEdadSocio.Focus();

            modo.Text = "n";

            if (sMensaje.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensaje, "MENSAJE");
            }
        }
        else
        {
            if (sMensaje.Length != 0)
            {
                lblBandValSocio.Text = "1";
                OKMessageBox1.ShowMessage(sMensaje, "MENSAJE");

                pUbicacion.Enabled = true;
                pRbancarias.Enabled = true;
                pRcomerciales.Enabled = true;
                pRpersonales.Enabled = true;

                pnatural.Enabled = true;
                pjuridica.Enabled = true;
                phecho.Enabled = true;

                btnGuardar.Enabled = true;
                btnImprimirSoliSocio.Enabled = true;
                btnImprimeEspMonetaria.Enabled = true;
                btnRegistroCivil.Enabled = true;
                btnInformacionSocio.Enabled = true;

                txtUbiTipoId1.Text = txtValidaSocio1.Text;
                txtUbiTipoId2.Text = ddlValidaSocio2.SelectedItem.Text;
                txtUbiTipoId3.Text = txtValidaSocio3.Text;

                ddlEdadSocio.Focus();

                modo.Text = "n";
            }


            if (spverr.Length != 0 || sError.Length != 0)
            {
                lblBandValSocio.Text = "1";
                //OKMessageBox1.ShowMessage("Error:" + spverr + "." + sError, "MENSAJE_BD: VALIDA CEDULA");

                pUbicacion.Enabled = false;
                pRbancarias.Enabled = false;
                pRcomerciales.Enabled = false;
                pRpersonales.Enabled = false;

                pnatural.Enabled = false;
                pjuridica.Enabled = false;
                phecho.Enabled = false;

                btnGuardar.Enabled = false;
                btnImprimirSoliSocio.Enabled = false;
                btnImprimeEspMonetaria.Enabled = false;
                btnRegistroCivil.Enabled = false;
                btnInformacionSocio.Enabled = false;

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : VALIDA CEDULA", "Error:" + spverr + "." + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : VALIDA CEDULA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }
        }
    }
    protected void ddlEdadSocio_TextChanged(object sender, EventArgs e)
    {//es mayor, menor de edad
        if (ddlEdadSocio.SelectedValue.Trim().Equals("1"))//si es mayor de edad
        {
            lblc1.Text = lblc1.Text.Replace("Repres.", "Conyuge");
            lblc2.Text = lblc2.Text.Replace("Repres.", "Conyuge");
            lblc3.Text = lblc3.Text.Replace("Repres.", "Conyuge");
            lblc4.Text = lblc4.Text.Replace("Repres.", "Conyuge");
            lblc5.Text = lblc5.Text.Replace("Repres.", "Conyuge");

            ddlEsCivilSocio.Enabled = true;
            ddlEsCivilSocio_TextChanged(null, null);
            btnBuscaRepresentante.Visible = false;
        }
        else
        {
            lblc1.Text = lblc1.Text.Replace("Conyuge", "Repres.");
            lblc2.Text = lblc2.Text.Replace("Conyuge", "Repres.");
            lblc3.Text = lblc3.Text.Replace("Conyuge", "Repres.");
            lblc4.Text = lblc4.Text.Replace("Conyuge", "Repres.");
            lblc5.Text = lblc5.Text.Replace("Conyuge", "Repres.");

            ddlEsCivilSocio.SelectedValue = "2";
            ddlEsCivilSocio_TextChanged(null, null);
            //ddlEsCivilSocio.Enabled = false;
            btnBuscaRepresentante.Visible = true;
        }
        txtApelPaterSocio.Focus();
    }

    protected void ddlNivelInstSocio2_TextChanged(object sender, EventArgs e)
    {
        txtNivelInstSocio1.Text = ddlNivelInstSocio2.SelectedValue;
        txtProfesionSocio1.Focus();
    }

    protected void ddlProfesionSocio2_TextChanged(object sender, EventArgs e)
    {
        txtProfesionSocio1.Text = ddlProfesionSocio2.SelectedValue;
        ddlGeneroSocio.Focus();
    }

    protected void txtNivelInstSocio1_TextChanged(object sender, EventArgs e)
    {//revisar
        try
        {
            ddlNivelInstSocio2.SelectedIndex = Convert.ToInt16(txtNivelInstSocio1.Text.Trim()) - 1;
        }
        catch { }
    }

    protected void ddlSubCodOcupaInd_TextChanged(object sender, EventArgs e)
    {
        txtSubCod.Text = ddlSubCodOcupaInd.SelectedValue;

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dtj = (new clsInformacion(objGen)).devuelveIndustriaNivActividadIngresoSocio(ddlSubCodOcupaInd.SelectedValue, out sError);
            ddlDesOcupaInd.DataSource = dtj.Tables[0];
            ddlDesOcupaInd.DataTextField = "DESCRIPCION";
            ddlDesOcupaInd.DataValueField = "CODIGO_OCUPACION";
            ddlDesOcupaInd.DataBind();
        }

        catch { }

        txtDesOcupa.Text = ddlDesOcupaInd.SelectedValue;
    }

    protected void ddlSubCodOcupaInd2_TextChanged(object sender, EventArgs e)
    {
        txtSudCod2.Text = ddlSubCodOcupaInd2.SelectedValue;
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dtj = (new clsInformacion(objGen)).devuelveIndustriaNivActividadIngresoSocio(ddlSubCodOcupaInd2.SelectedValue, out sError);
            ddlDesOcupaInd2.DataSource = dtj.Tables[0];
            ddlDesOcupaInd2.DataTextField = "DESCRIPCION";
            ddlDesOcupaInd2.DataValueField = "CODIGO_OCUPACION";
            ddlDesOcupaInd2.DataBind();
        }
        catch { }
        txtDesOcupa2.Text = ddlDesOcupaInd2.SelectedValue;
    }

    protected void ddlSecActi3_TextChanged(object sender, EventArgs e)
    {
        txtCodSubActi3.Text = ddlSecActi3.SelectedValue;
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dti = (new clsInformacion(objGen)).devuelveSubSectorActividadIngresoSocio(ddlSecActi3.SelectedValue, out sError);
            ddlSubCodOcupaInd3.DataSource = dti.Tables[0];
            ddlSubCodOcupaInd3.DataTextField = "DESCRIPCION";
            ddlSubCodOcupaInd3.DataValueField = "CODIGO";
            ddlSubCodOcupaInd3.DataBind();
            ddlSubCodOcupaInd3_TextChanged(null, null);

        }
        catch { }
    }

    protected void ddlSubCodOcupaInd3_TextChanged(object sender, EventArgs e)
    {
        txtSubCodOcupa3.Text = ddlSubCodOcupaInd3.SelectedValue;
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dtj = (new clsInformacion(objGen)).devuelveIndustriaNivActividadIngresoSocio(ddlSubCodOcupaInd3.SelectedValue, out sError);
            ddlDesOcupaInd3.DataSource = dtj.Tables[0];
            ddlDesOcupaInd3.DataTextField = "DESCRIPCION";
            ddlDesOcupaInd3.DataValueField = "CODIGO_OCUPACION";
            ddlDesOcupaInd3.DataBind();
        }
        catch { }
        txtDesOcupaInd3.Text = ddlDesOcupaInd3.SelectedValue;
    }

    protected void txtFuenteIngSocio_TextChanged(object sender, EventArgs e)
    {
        chkUrbano.Focus();
    }

    protected void txtLugarNaciSocDes_TextChanged(object sender, EventArgs e)
    {
        dpNacSocio.Focus();
    }

    protected void ddlEsCivilSocio_TextChanged(object sender, EventArgs e)
    {
        if (ddlEsCivilSocio.SelectedValue.ToString().Equals("1") || ddlEsCivilSocio.SelectedValue.ToString().Equals("5"))
        {
            lblc1.Visible = true;
            lblc2.Visible = true;
            lblc3.Visible = true;
            lblc4.Visible = true;
            lblc5.Visible = true;

            lblEtiTipoIDReprePN.Visible = true;
            lblEtiGeneroReprePN.Visible = true;

            txtCedulaConyuge.Visible = true;
            txtNombreConyuge.Visible = true;
            txtApelPatConyuge.Visible = true;
            txtApelMatConyuge.Visible = true;
            dpFechaNacConyuge.Visible = true;
            Image5.Visible = true;

            txtTIpoIDConyRepre.Visible = true;
            ddlTipoIdConyRepre.Visible = true;
            ddlGeneroReprePN.Visible = true;


            lblc1.Text = lblc1.Text.Replace("Representante", "Conyuge");
            lblc2.Text = lblc2.Text.Replace("Representante", "Conyuge");
            lblc3.Text = lblc3.Text.Replace("Representante", "Conyuge");
            lblc4.Text = lblc4.Text.Replace("Representante", "Conyuge");
            lblc5.Text = lblc5.Text.Replace("Representante", "Conyuge");
            btnBuscaRepresentante.Visible = false;
        }
        else
        {
            if (ddlEsCivilSocio.SelectedValue.ToString().Equals("2") && ddlEdadSocio.SelectedValue.ToString().Equals("1"))
            {
                lblc1.Visible = false;
                lblc2.Visible = false;
                lblc3.Visible = false;
                lblc4.Visible = false;
                lblc5.Visible = false;
                lblEtiTipoIDReprePN.Visible = false;
                lblEtiGeneroReprePN.Visible = false;

                txtCedulaConyuge.Visible = false;
                txtNombreConyuge.Visible = false;
                txtApelPatConyuge.Visible = false;
                txtApelMatConyuge.Visible = false;
                dpFechaNacConyuge.Visible = false;
                Image5.Visible = false;

                txtTIpoIDConyRepre.Visible = false;
                ddlTipoIdConyRepre.Visible = false;
                ddlGeneroReprePN.Visible = false;

                dpFechaNacConyuge.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
                if (ddlEdadSocio.SelectedValue == "2")
                    btnBuscaRepresentante.Visible = true;
                else
                    btnBuscaRepresentante.Visible = false;
            }
        }
        if (ddlEsCivilSocio.SelectedValue.ToString().Equals("4") || ddlEsCivilSocio.SelectedValue.ToString().Equals("3"))
        {
            lblc1.Visible = false;
            lblc2.Visible = false;
            lblc3.Visible = false;
            lblc4.Visible = false;
            lblc5.Visible = false;
            lblEtiTipoIDReprePN.Visible = false;
            lblEtiGeneroReprePN.Visible = false;

            txtCedulaConyuge.Visible = false;
            txtNombreConyuge.Visible = false;
            txtApelPatConyuge.Visible = false;
            txtApelMatConyuge.Visible = false;
            dpFechaNacConyuge.Visible = false;
            Image5.Visible = false;

            txtTIpoIDConyRepre.Visible = false;
            ddlTipoIdConyRepre.Visible = false;
            ddlGeneroReprePN.Visible = false;

            dpFechaNacConyuge.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            btnBuscaRepresentante.Visible = false;
        }

        if (ddlEdadSocio.SelectedValue.ToString().Equals("2") && ddlEsCivilSocio.SelectedValue.ToString().Equals("2"))
        {
            lblc1.Visible = true;
            lblc2.Visible = true;
            lblc3.Visible = true;
            lblc4.Visible = true;
            lblc5.Visible = true;

            lblEtiTipoIDReprePN.Visible = true;
            lblEtiGeneroReprePN.Visible = true;

            txtCedulaConyuge.Visible = true;
            txtNombreConyuge.Visible = true;
            txtApelPatConyuge.Visible = true;
            txtApelMatConyuge.Visible = true;
            dpFechaNacConyuge.Visible = true;
            Image5.Visible = true;

            txtTIpoIDConyRepre.Visible = true;
            ddlTipoIdConyRepre.Visible = true;
            ddlGeneroReprePN.Visible = true;

            lblc1.Text = lblc1.Text.Replace("Conyuge", "Representante");
            lblc2.Text = lblc2.Text.Replace("Conyuge", "Representante");
            lblc3.Text = lblc3.Text.Replace("Conyuge", "Representante");
            lblc4.Text = lblc4.Text.Replace("Conyuge", "Representante");
            lblc5.Text = lblc5.Text.Replace("Conyuge", "Representante");

            btnBuscaRepresentante.Visible = true;
        }
        txtNivelInstSocio1.Focus();
    }

    protected void ddlGeneroSocio_TextChanged(object sender, EventArgs e)
    {
        txtCedulaConyuge.Focus();

        if (ddlGeneroSocio.SelectedValue == "M")
            ddlGeneroReprePN.SelectedValue = "F";
        else
            ddlGeneroReprePN.SelectedValue = "M";

    }
    protected void txtCedulaConyuge_TextChanged(object sender, EventArgs e)
    {
        string sMenajeError, sEtiqueta;

        //try
        //{
        //	string sMensajeError, sPV_Error;
        //	txtNombreConyuge.Focus();

        //	if (ddlTipoIdConyRepre.SelectedValue == "C")
        //	{
        //		string sValidaCedula = (new clsValidacion()).ValidaCedulaRUC(txtCedulaConyuge.Text, ((objGeneral)Session["servidor"]), out sMensajeError);
        //		if (sMensajeError.Length != 0)
        //		{
        //			OKMessageBox1.ShowMessage(sMensajeError, "VALIDA CÉDULA");
        //			return;
        //		}
        //	}

        //	DataSet ds = (new clsMantenimiento((objGeneral)Session["servidor"])).DatosRepresentante(txtCedulaConyuge.Text, out sPV_Error, out sError);
        //	if (sError.Length == 0)
        //	{
        //		if (ds.Tables[0].Rows.Count != 0)
        //		{

        //			ddlTipoIdConyRepre.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_IDENTIFICACION"].ToString();
        //			ddlTipoIdConyRepre_SelectedIndexChanged(null, null);
        //			txtNombreConyuge.Text = ds.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString();
        //			txtApelPatConyuge.Text = ds.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString();
        //			txtApelMatConyuge.Text = ds.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString();
        //			dpFechaNacConyuge.Text = ds.Tables[0].Rows[0]["MCLI_FECNACI"].ToString();
        //			ddlGeneroReprePN.SelectedValue = ds.Tables[0].Rows[0]["MCLI_SEXO"].ToString();

        //			/*txtCodSubActi.Text = ds.Tables[0].Rows[0]["CODIGO_SECTOR"].ToString();
        //                  txtDescSector.Text = ds.Tables[0].Rows[0]["DESCRIPCION_SECTOR"].ToString();

        //                  objGeneral objGen = (objGeneral)Session["servidor"];
        //                  DataSet dti = (new clsInformacion(objGen)).devuelveSubSectorActividadIngresoSocio(txtCodSubActi.Text, out sError);
        //                  ddlSubCodOcupaInd.DataSource = dti.Tables[0];
        //                  ddlSubCodOcupaInd.DataTextField = "DESCRIPCION";
        //                  ddlSubCodOcupaInd.DataValueField = "CODIGO";
        //                  ddlSubCodOcupaInd.DataBind();
        //                  ddlSubCodOcupaInd_TextChanged(null, null);
        //                  ddlSubCodOcupaInd.Focus();


        //                  ddlSubCodOcupaInd.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_SUBSECTOR"].ToString();
        //                  txtSubCod.Text = ddlSubCodOcupaInd.SelectedValue;

        //                  ddlDesOcupaInd.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_INDUSTRIA_NIVEL1"].ToString();
        //                  ddlDesOcupaInd_TextChanged(null, null);

        //                  txtDirecComercialSocio.Text = ds.Tables[0].Rows[0]["SING_DIRECCION_COMERCIAL"].ToString();
        //                  txtFuenteIngSocio.Text = ds.Tables[0].Rows[0]["SING_FUENTE_INGRESOS"].ToString();

        //                  if (ds.Tables[1].Rows.Count > 0)
        //                  {
        //                      for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
        //                      {
        //                          ((TextBox)grdRPersonales.Rows[i].Cells[0].FindControl("txtRPNombres")).Text = ds.Tables[1].Rows[i]["RPER_NOMBRE"].ToString();
        //                          ((TextBox)grdRPersonales.Rows[i].Cells[1].FindControl("txtRPDireccion")).Text = ds.Tables[1].Rows[i]["RPER_DIRECCION"].ToString();
        //                          ((TextBox)grdRPersonales.Rows[i].Cells[2].FindControl("txtRPTelefono")).Text = ds.Tables[1].Rows[i]["RPER_TELEFONO"].ToString();

        //                          AddNewRowToGrid2();
        //                      }
        //                  }*/
        //		}
        //		//else
        //		//{
        //		//    OKMessageBox1.ShowMessage("No. de identificación no pertenece a ningún socio de la Cooperativa.!", sError);
        //		//}
        //		else
        //		{
        //			if (ddlEdadSocio.SelectedValue != ("2"))
        //			{
        //				if (ddlTipoIdConyRepre.SelectedValue == "C")
        //				{
        //					(new clsDatosRegistroCivil()).DatosRegistroCivil((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], txtCedulaConyuge.Text, "", "N", out ds, out sMenajeError, out sEtiqueta);
        //					if (sMenajeError.Length == 0)
        //					{
        //						txtNombreConyuge.Text = ds.Tables[0].Rows[0]["NOMBRE1"].ToString() + " " + ds.Tables[0].Rows[0]["NOMBRE2"].ToString();
        //						txtApelPatConyuge.Text = ds.Tables[0].Rows[0]["APELLIDO_PAT"].ToString();
        //						txtApelMatConyuge.Text = ds.Tables[0].Rows[0]["APELLIDO_MAT"].ToString();
        //						dpFechaNacConyuge.Text = ds.Tables[0].Rows[0]["FECHA_NACIMIENTO"].ToString();
        //						ddlGeneroReprePN.SelectedValue = ds.Tables[0].Rows[0]["GENERO"].ToString();
        //					}
        //					else
        //					{
        //						OKMessageBox1.ShowMessage(sMenajeError, sEtiqueta);
        //					}

        //					OKMessageBox1.ShowMessage("ok");
        //				}
        //			}
        //			else
        //			{
        //				OKMessageBox1.ShowMessage("No. de identificación no pertenece a ningún socio de la Cooperativa.!", sError);
        //			}
        //		}
        //	}
        //	else
        //	{
        //		(new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR INFORMACIÓN DEL REPRESENTANTE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
        //		if (sMensajeErrorAUDI.Length == 0)
        //		{
        //			OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR INFORMACIÓN DEL REPRESENTANTE");
        //			return;
        //		}
        //		else
        //		{
        //			OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

        //		}
        //	}
        //}
        //catch (Exception ex)
        //{
        //	StackTrace st = new StackTrace(ex, true);
        //	StackFrame frame = st.GetFrame(st.FrameCount - 1);

        //	string fileName = frame.GetFileName();
        //	string nombreMetodo = frame.GetMethod().DeclaringType.Name;
        //	int linea = frame.GetFileLineNumber();
        //	int columna = frame.GetFileColumnNumber();
        //	int codigo = frame.GetHashCode();

        //	(new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECUPERAR INFORMACIÓN DEL REPRESENTANTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
        //	if (sMensajeErrorAUDI.Length == 0)
        //	{
        //		OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECUPERAR INFORMACIÓN DEL REPRESENTANTE");
        //		return;
        //	}
        //	else
        //	{
        //		OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

        //	}
        //}

    }


    protected void txtNombreConyuge_TextChanged(object sender, EventArgs e)
    {
        txtApelPatConyuge.Focus();
    }
    protected void txtApelPatConyuge_TextChanged(object sender, EventArgs e)
    {
        txtApelMatConyuge.Focus();
    }
    protected void txtApelMatConyuge_TextChanged(object sender, EventArgs e)
    {
        dpFechaNacConyuge.Focus();
    }
    protected void txtCodSubActi_TextChanged(object sender, EventArgs e)
    {
    }
    protected void ddlDesOcupaInd_TextChanged(object sender, EventArgs e)
    {
        txtDesOcupa.Text = ddlDesOcupaInd.SelectedValue;
        txtDirecComercialSocio.Focus();

    }
    protected void chkMarginal_CheckedChanged(object sender, EventArgs e)
    {
        txtUbiTipoId1.Focus();
    }
    protected void ddlDesOcupaInd2_TextChanged(object sender, EventArgs e)
    {
        txtDesOcupa2.Text = ddlDesOcupaInd2.SelectedValue;
        txtDirecComercialSocio2.Focus();
    }
    protected void ddlDesOcupaInd3_TextChanged(object sender, EventArgs e)
    {
        txtDesOcupaInd3.Text = ddlDesOcupaInd3.SelectedValue;
        txtDirecComercialSocio3.Focus();
    }
    protected void txtLugarUbicaDes_TextChanged(object sender, EventArgs e)
    {
        txtCallePrinc.Focus();
    }
    protected void ddlTipoReesidencia_TextChanged(object sender, EventArgs e)
    {
        txtObservaciones.Focus();
    }
    protected void Button_1_Click(object sender, EventArgs e)
    {//carga datos de usuarios buscados
        OKMessageBox1.ShowMessage("llenar campos aqui");
        //AQUI ESTAMOS
    }

    private void habil(string h)
    {
        pUbicacion.Enabled = true;
        pRbancarias.Enabled = true;
        pRcomerciales.Enabled = true;
        pRpersonales.Enabled = true;

        if (h.Trim().Equals("1"))
        {
            pnatural.Enabled = true;
            pjuridica.Enabled = false;
            phecho.Enabled = false;

            pnatural.Visible = true;
            pjuridica.Visible = false;
            phecho.Visible = false;
        }
        else if (h.Trim().Equals("2"))
        {
            pjuridica.Enabled = true;
            pnatural.Enabled = false;
            phecho.Enabled = false;

            pnatural.Visible = false;
            pjuridica.Visible = true;
            phecho.Visible = false;

        }
        else if (h.Trim().Equals("3"))
        {
            phecho.Enabled = true;
            pjuridica.Enabled = false;
            pnatural.Enabled = false;

            pnatural.Visible = false;
            pjuridica.Visible = false;
            phecho.Visible = true;

        }
        btnGuardar.Enabled = true;

        txtUbiTipoId1.Text = txtValidaSocio1.Text;
        txtUbiTipoId2.Text = ddlValidaSocio2.SelectedItem.Text;
        txtUbiTipoId3.Text = txtValidaSocio3.Text;

        ddlEdadSocio.Focus();
    }

    protected void ibBuscar_Click(object sender, ImageClickEventArgs e)
    {

    }

    protected void txtCodSocio_TextChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        //recuperaData();

        if (lblBuscar.Text != "S")
        {
            OKMessageBox1.ShowMessage("Ud. no tiene permisos para Buscar Socios.<br>" +
                                      "Informar a Sistemas.");
            return;
        }

        Buttoni_Click(null, null);

        ConsultaPermisosUsuarios(out sMensajeError, out sEtiqueta);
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

            }
        }

        if (modo.Text == "e")
        {
            pnlDireccion.Enabled = false;
            txtCelular.Enabled = false;
            //ddlTipoReesidencia.Enabled = false;
        }
    }

    protected void txtProfesionSocio1_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ddlProfesionSocio2.SelectedValue = txtProfesionSocio1.Text;
        }
        catch { }
    }
    protected void txtCodSubActi2_TextChanged(object sender, EventArgs e)
    {
    }
    protected void txtCodSubActi3_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ddlSecActi3.SelectedValue = txtCodSubActi3.Text;
        }
        catch { }
    }

    protected void Buttoni_Click(object sender, EventArgs e)
    {
        if (lblBuscar.Text != "S")
        {
            OKMessageBox1.ShowMessage("Ud. no tiene permisos para Buscar Socios.<br>" +
                                      "Informar a Sistemas.");
            return;
        }

        r2d2 rd = new r2d2();
        List<string> L = rd.sith(txtCodSocio.Text);
        txtCodSocio.Text = L[0].ToString();
        try
        {
            txtTipoPersona1.Text = L[1].ToString();
            txtTipoPersona1_TextChanged(null, null);
        }
        catch { }
        recuperaData();
    }

    private void recuperaSector()
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        DataSet dsec = ((new clsInformacion(objGen)).CargarDatosSql("select codigo, descripcion "
                                                                      + "from CONF_ACTIV_ECO_SOCIO "
                                                                      + "where trim(codigo) = '" + txtCodSubActi.Text + "'", out sError));
        txtDescSector.Text = dsec.Tables[0].Rows[0]["descripcion"].ToString();
    }
    private void recuperaSector2()
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        DataSet dsec = ((new clsInformacion(objGen)).CargarDatosSql("select codigo, descripcion "
                                                                      + "from CONF_ACTIV_ECO_SOCIO "
                                                                      + "where trim(codigo) = '" + txtCodSubActi2.Text + "'", out sError));
        txtDescSectorJur.Text = dsec.Tables[0].Rows[0]["descripcion"].ToString();
    }
    private void recuperaData()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dti;

            SetInitialRow();
            SetInitialRow1();
            SetInitialRow2();
            SetInitialRow3();

            sError = "";

            try
            {
                string sPvError;
                DataSet dtR = (new clsTransaccion(objGen)).CargarRubrosSocio(txtCodSocio.Text, out sPvError, out sError);
                if (sError.Length == 0)
                {
                    if (sPvError.Length == 0)
                    {
                        dtConfiguraciones.socioingresoDataTable dtDetalle = new dtConfiguraciones.socioingresoDataTable();
                        dtDetalle.Merge(dtR.Tables[0], true, MissingSchemaAction.Ignore);
                        ViewState.Add("detalle", dtDetalle);
                        grdSocioAgregaRub.DataSource = dtDetalle;
                        grdSocioAgregaRub.DataBind();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sPvError, "CARGAR RUBROS");
                        return;
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR RUBROS SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR RUBROS SOCIO");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR RUBROS SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR RUBROS SOCIO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }

            dti = (new clsInformacion(objGen)).p_obtiene_socios_gen(txtCodSocio.Text, objUse.SCodigoEmp, out sError);

            txtNumSolicitud.Text = dti.Tables[0].Rows[0]["SING_NUMSOLI"].ToString();
            txtTipoPersona1.Text = dti.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();
            txtTipoPersona1_TextChanged(null, null);
            ddlValidaSocio2.Text = dti.Tables[0].Rows[0]["SING_TIPO_ID"].ToString();
            ddlValidaSocio2_TextChanged(null, null);
            txtValidaSocio3.Text = dti.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString();
            txtUbiTipoId3.Text = dti.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString();
            ddlTipoReesidencia.SelectedValue = dti.Tables[0].Rows[0]["SING_TIPO_RESID"].ToString();
            txtLugarUbicaCod.Text = dti.Tables[0].Rows[0]["SING_LUGDIR"].ToString();
            txtLugarUbicaCod_TextChanged(null, null);
            txtCallePrinc.Text = dti.Tables[0].Rows[0]["SING_CALLE_PRIN"].ToString();
            txtCalleSec.Text = dti.Tables[0].Rows[0]["SING_CALLE_SECU"].ToString();
            txtSector.Text = dti.Tables[0].Rows[0]["SING_SECTOR"].ToString();
            txtNumCasa.Text = dti.Tables[0].Rows[0]["SING_NUMEROCASA"].ToString();

            if (dti.Tables[0].Rows[0]["SING_TELEFONOS"].ToString().Length == 9)
            {
                rdbTelefonoNo.Checked = false;
                rdbTelefonoSi.Checked = true;
                txtPrefijo.Text = dti.Tables[0].Rows[0]["SING_TELEFONOS"].ToString().Substring(0, 2);
                txtTelefono.Text = dti.Tables[0].Rows[0]["SING_TELEFONOS"].ToString().Substring(2);
            }
            else
            {
                if (dti.Tables[0].Rows[0]["SING_TELEFONOS"].ToString() != "S/N")
                {
                    rdbTelefonoNo.Checked = false;
                    rdbTelefonoSi.Checked = true;
                    txtTelefono.Text = dti.Tables[0].Rows[0]["SING_TELEFONOS"].ToString();
                }
                else
                {
                    rdbTelefonoSi.Checked = false;
                    rdbTelefonoNo.Checked = true;
                    txtTelefono.Text = "";
                }
            }

            if (ddlEdadSocio.SelectedValue != "2")
            {
                TabPanel1.Visible = true;
                TabPanel2.Visible = true;
                TabPanel3.Visible = true;
                TabPanel5.Visible = true;
            }

            txtLugarSoli2.Text = dti.Tables[0].Rows[0]["SING_LUGSOLI"].ToString();

            txtLugarSoli2_TextChanged(null, null);

            txtFechSolicitud.Text = dti.Tables[0].Rows[0]["SING_FECSOLI"].ToString();
            txtAgencia1.Text = dti.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString();
            txtObservaciones.Text = dti.Tables[0].Rows[0]["SING_OBSERVAC"].ToString();
            txtSucursal1.Text = dti.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString();

            ddlClasePersona.SelectedValue = dti.Tables[0].Rows[0]["CODIGO_CLASE_PERSONA"].ToString();
            ddlClasePersona_SelectedIndexChanged(null, null);

            txtCelular.Text = dti.Tables[0].Rows[0]["SING_TELEFONO_CELULAR"].ToString();

            txtSucursal2.Text = dti.Tables[0].Rows[0]["SUC_AGENCIA"].ToString();
            txtAgencia2.Text = dti.Tables[0].Rows[0]["SUC_AGENCIA"].ToString();

            if (dti.Tables[0].Rows[0]["TIPO_SECTOR"].ToString().Trim().Equals("R"))
            {
                chkRural.Checked = true;
                chkUrbano.Checked = false;
            }
            else
            {
                chkRural.Checked = false;
                chkUrbano.Checked = true;
            }

            if (dti.Tables[0].Rows[0]["MARGINAL"].ToString().Trim().Equals("S"))
            {
                chkMarginal.Checked = true;
            }
            else
            {
                chkMarginal.Checked = false;
            }

            try
            {
                ddlGrupoOrg2.SelectedValue = dti.Tables[0].Rows[0]["CODIGO_GRUPORG"].ToString();
                ddlGrupoOrg2_SelectedIndexChanged(null, null);
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("Actualizar la Información del Grupo Organizado...");
            }

            ddlCuentasOtrInsFinan.SelectedIndex = 0;
            ddlFinaLucroJuri.SelectedIndex = 0;

            if (txtTipoPersona1.Text.Trim().Equals("1"))
            {
                if (dti.Tables[0].Rows[0]["TIENE_CUEN_OTR_INS_FINAN"].ToString().Length != 0)
                    ddlCuentasOtrInsFinan.SelectedValue = dti.Tables[0].Rows[0]["TIENE_CUEN_OTR_INS_FINAN"].ToString();
            }

            if (txtTipoPersona1.Text.Trim().Equals("2"))
            {
                if (dti.Tables[0].Rows[0]["TIENE_CUEN_OTR_INS_FINAN"].ToString().Length != 0)
                    ddlCuentasOtrInsFinan.SelectedValue = dti.Tables[0].Rows[0]["TIENE_CUEN_OTR_INS_FINAN"].ToString();

                if (dti.Tables[0].Rows[0]["TIENE_FINALIDAD_LUCRO"].ToString().Length != 0)
                    ddlFinaLucroJuri.SelectedValue = dti.Tables[0].Rows[0]["TIENE_FINALIDAD_LUCRO"].ToString();
            }

            //************INICIO CARGAR DATOS SOCIO NATURAL*********************
            if (txtTipoPersona1.Text.Trim().Equals("1"))//natural
            {
                try
                {
                    dti = (new clsInformacion(objGen)).p_bsolingre_natural(txtCodSocio.Text, objUse.SCodigoEmp, out sError);

                    if (sError.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ERROR CARGAR DATOS DEL SOCIO NATURAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ERROR CARGAR DATOS DEL SOCIO NATURAL");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                        }
                    }
                    txtApelPaterSocio.Text = dti.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString();

                    txtApelMaterSocio.Text = dti.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString();
                    txtNombresSocio.Text = dti.Tables[0].Rows[0]["SING_NOMBRES"].ToString();
                    txtLugarNaciSocCod.Text = dti.Tables[0].Rows[0]["SING_LUGNACI"].ToString();
                    txtLugarNaciSocCod_TextChanged(null, null);
                    ddlEsCivilSocio.SelectedValue = dti.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString();
                    dpNacSocio.Text = dti.Tables[0].Rows[0]["SING_FECNACI"].ToString();
                    txtNivelInstSocio1.Text = dti.Tables[0].Rows[0]["CODIGO_INSTRUCCION"].ToString();
                    txtNivelInstSocio1_TextChanged(null, null);
                    txtProfesionSocio1.Text = dti.Tables[0].Rows[0]["CODIGO_PROFESION"].ToString();
                    txtProfesionSocio1_TextChanged(null, null);
                    TxtObsProfesion.Text = dti.Tables[0].Rows[0]["SING_OBSERVACION_PROFESION"].ToString();
                    ddlGeneroSocio.SelectedValue = dti.Tables[0].Rows[0]["SING_SEXO"].ToString();
                    try
                    {
                        ddlEtnia.SelectedValue = dti.Tables[0].Rows[0]["SING_ETNIA"].ToString();
                    }
                    catch (Exception ex)
                    {
                        ddlEtnia.SelectedValue = "0";
                    }
                    ddlEstadoSo.SelectedValue = dti.Tables[0].Rows[0]["SING_ESTADO"].ToString();
                    txtDirecComercialSocio.Text = dti.Tables[0].Rows[0]["SING_DIRECCION_COMERCIAL"].ToString();
                    txtFuenteIngSocio.Text = dti.Tables[0].Rows[0]["SING_FUENTE_INGRESOS"].ToString();
                    txtCedulaConyuge.Text = dti.Tables[0].Rows[0]["SING_CEDULA_CONYUGE"].ToString();
                    txtNombreConyuge.Text = dti.Tables[0].Rows[0]["SING_NOMBRES_CONYUGE"].ToString();
                    txtApelPatConyuge.Text = dti.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_CONYUGE"].ToString();
                    txtApelMatConyuge.Text = dti.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_CONYUGE"].ToString();

                    ddlEdadSocio.SelectedValue = dti.Tables[0].Rows[0]["SING_TIPO_EDAD_SOCIO"].ToString();
                    ddlEdadSocio_TextChanged(null, null);

                    dpFechaNacConyuge.Text = dti.Tables[0].Rows[0]["SING_FECNACI_REPRES_O_CONY"].ToString();
                    ///* PREGUNTAS RESIDENCIA FISCAL

                    chkEsFinanciera.Enabled = false;
                    try
                    {
                        if (dti.Tables[0].Rows[0]["PREGUNTA1"].ToString() == "S")
                        {
                            ddlPersonaEEUU.SelectedValue = dti.Tables[0].Rows[0]["PREGUNTA1"].ToString();
                            lbldescPreg1.Visible = true;
                            txtIdPersEEUU.Visible = true;
                            txtIdPersEEUU.Text = dti.Tables[0].Rows[0]["RESPUESTA1"].ToString();
                            try
                            {
                                ddlResideEEUU.SelectedValue = dti.Tables[0].Rows[0]["PREGUNTA2"].ToString();
                                ddlResideEEUU_SelectedIndexChanged(null, null);
                            }
                            catch { }
                        }
                        else
                        {
                            if (dti.Tables[0].Rows[0]["PREGUNTA2"].ToString() == "S")
                            {
                                ddlResideEEUU.SelectedValue = dti.Tables[0].Rows[0]["PREGUNTA2"].ToString();
                                //ddlResideEEUU_SelectedIndexChanged(null, null);

                            }

                            ddlPersonaEEUU.SelectedValue = "N";
                            lbldescPreg1.Visible = false;
                            txtIdPersEEUU.Visible = false;
                            txtIdPersEEUU.Text = "";
                            ddlResideEEUU_SelectedIndexChanged(null, null);
                        }
                    }
                    catch { }
                    /// FIN RESIDENCIA FISCAL

                    if (dti.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Equals("1") || dti.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Equals("5"))
                    {
                        lblc1.Visible = true;
                        lblc2.Visible = true;
                        lblc3.Visible = true;
                        lblc4.Visible = true;
                        lblc5.Visible = true;

                        txtCedulaConyuge.Visible = true;
                        txtNombreConyuge.Visible = true;
                        txtApelPatConyuge.Visible = true;
                        txtApelMatConyuge.Visible = true;
                        dpFechaNacConyuge.Visible = true;
                        Image5.Visible = true;

                        txtCedulaConyuge.Text = dti.Tables[0].Rows[0]["SING_CEDULA_CONYUGE"].ToString();
                        txtNombreConyuge.Text = dti.Tables[0].Rows[0]["SING_NOMBRES_CONYUGE"].ToString();
                        txtApelPatConyuge.Text = dti.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_CONYUGE"].ToString();
                        txtApelMatConyuge.Text = dti.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_CONYUGE"].ToString();
                        dpFechaNacConyuge.Text = dti.Tables[0].Rows[0]["SING_FECNACI_REPRES_O_CONY"].ToString();

                        try
                        {
                            ddlTipoIdConyRepre.SelectedValue = dti.Tables[0].Rows[0]["SING_IDENF_REPRES"].ToString();
                            ddlTipoIdConyRepre_SelectedIndexChanged(null, null);
                        }
                        catch (Exception ex)
                        {
                            OKMessageBox1.ShowMessage("Actualizar la Identificación del Conyugue o Representante.");
                        }


                        try
                        {
                            ddlGeneroReprePN.SelectedValue = dti.Tables[0].Rows[0]["SING_GENERO_REPRES"].ToString();
                        }
                        catch (Exception ex)
                        {
                            OKMessageBox1.ShowMessage("Actualizar el Genero del Conyugue o Representante.");
                        }
                    }
                    else
                    {
                        if (ddlEdadSocio.SelectedValue == "2")
                        {
                            lblc1.Text = lblc1.Text.Replace("Conyuge", "Repres.");
                            lblc2.Text = lblc2.Text.Replace("Conyuge", "Repres.");
                            lblc3.Text = lblc3.Text.Replace("Conyuge", "Repres.");
                            lblc4.Text = lblc4.Text.Replace("Conyuge", "Repres.");
                            lblc5.Text = lblc5.Text.Replace("Conyuge", "Repres.");

                            txtCedulaConyuge.Text = dti.Tables[0].Rows[0]["SING_CEDULA_REPRESENTANTE"].ToString();
                            txtNombreConyuge.Text = dti.Tables[0].Rows[0]["SING_NOMBRES_REPRESENTANTE"].ToString();
                            txtApelPatConyuge.Text = dti.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_REPRES"].ToString();
                            txtApelMatConyuge.Text = dti.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_REPRES"].ToString();

                            txtCedulaConyuge.Visible = true;
                            txtNombreConyuge.Visible = true;
                            txtApelPatConyuge.Visible = true;
                            txtApelMatConyuge.Visible = true;
                            dpFechaNacConyuge.Visible = true;
                            Image5.Visible = true;

                            try
                            {
                                ddlTipoIdConyRepre.SelectedValue = dti.Tables[0].Rows[0]["SING_IDENF_REPRES"].ToString();
                                ddlTipoIdConyRepre_SelectedIndexChanged(null, null);
                            }
                            catch (Exception ex)
                            {
                                OKMessageBox1.ShowMessage("Actualizar la Identificación del Conyugue o Representante.");
                            }


                            try
                            {
                                ddlGeneroReprePN.SelectedValue = dti.Tables[0].Rows[0]["SING_GENERO_REPRES"].ToString();
                            }
                            catch (Exception ex)
                            {
                                OKMessageBox1.ShowMessage("Actualizar el Genero del Conyugue o Representante.");
                            }
                        }
                        else
                        {

                            lblc1.Visible = false;
                            lblc2.Visible = false;
                            lblc3.Visible = false;
                            lblc4.Visible = false;
                            lblc5.Visible = false;

                            txtCedulaConyuge.Visible = false;
                            txtNombreConyuge.Visible = false;
                            txtApelPatConyuge.Visible = false;
                            txtApelMatConyuge.Visible = false;
                            dpFechaNacConyuge.Visible = false;
                            Image5.Visible = false;
                        }
                    }
                    try
                    {
                        txtCodSubActi.Text = dti.Tables[0].Rows[0]["CODIGO_OCUPACION_PRINCIPAL"].ToString();
                        recuperaSector();

                        DataSet dt2 = (new clsInformacion(objGen)).devuelveSubSectorActividadIngresoSocio(txtCodSubActi.Text, out sError);
                        ddlSubCodOcupaInd.DataSource = dt2.Tables[0];
                        ddlSubCodOcupaInd.DataTextField = "DESCRIPCION";
                        ddlSubCodOcupaInd.DataValueField = "CODIGO";
                        ddlSubCodOcupaInd.DataBind();
                        ddlSubCodOcupaInd_TextChanged(null, null);
                        ddlSubCodOcupaInd.Focus();
                    }
                    catch
                    {
                        OKMessageBox1.ShowMessage("No existe la Actividad Económica.. ");
                    }

                    try
                    {
                        ddlSubCodOcupaInd.SelectedValue = dti.Tables[0].Rows[0]["codigo_destino_det"].ToString();
                        ddlSubCodOcupaInd_TextChanged(null, null);
                    }
                    catch
                    {
                        OKMessageBox1.ShowMessage("No existe en Actividad Economica el Nivel de Industria.. ");
                    }

                    try
                    {
                        ddlDesOcupaInd.SelectedValue = dti.Tables[0].Rows[0]["codigo_ocupacion"].ToString();
                        txtDesOcupa.Text = ddlDesOcupaInd.SelectedValue;
                    }
                    catch
                    {
                        OKMessageBox1.ShowMessage("No existe Detalle de la Actividad Economica el Nivel de Industria.. ");
                    }

                    habil(txtTipoPersona1.Text);
                    dvDatos1.Visible = true;
                    btnGuardar.Enabled = true;
                    btnImprimirSoliSocio.Enabled = true;
                    btnImprimeEspMonetaria.Enabled = true;
                    useDefaultPrinter.Visible = true;
                    lnkbaja.Visible = true;
                    btnImprime.Visible = true;
                    Etiqueta.Visible = true;

                    ImgFotoFirma.ImageUrl = "";
                    ImgFotoSocio.ImageUrl = "";
                    //btnGuardar.Enabled = false;
                    try
                    {
                        Byte[] bytes = ((byte[])(dti.Tables[0].Rows[0]["FIRMA"]));
                        string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                        ImgFotoFirma.ImageUrl = "data:image/png;base64," + base64String;
                    }
                    catch (Exception ex)
                    {
                        OKMessageBox1.ShowMessage("No existe la firma...");
                    }

                    try
                    {
                        Byte[] bytes1 = ((byte[])(dti.Tables[0].Rows[0]["FOTO"]));
                        string base64String1 = Convert.ToBase64String(bytes1, 0, bytes1.Length);
                        ImgFotoSocio.ImageUrl = "data:image/png;base64," + base64String1;
                    }
                    catch (Exception ex)
                    {
                        OKMessageBox1.ShowMessage("No existe la foto del socio...");
                    }
                }
                catch (Exception ex)
                {
                    /*OKMessageBox1.ShowMessage("Codigo del Socio no Existe " + ex.Message);
                    return;*/

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS SOCIO NATURAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS SOCIO NATURAL");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }

                #region validaciones para bloquear ciertos campos para menores de edad
                if (dti.Tables[0].Rows[0]["SING_TIPO_EDAD_SOCIO"].ToString() == "2")
                {
                    TabPanel1.Enabled = false;
                    TabPanel2.Enabled = false;
                    TabPanel3.Enabled = false;
                    TabPanel5.Enabled = false;

                    txtCodSubActi.Enabled = false;
                    txtDescSector.Enabled = false;
                    brnSector.Enabled = false;
                    txtSubCod.Enabled = false;
                    ddlSubCodOcupaInd.Enabled = false;
                    txtDesOcupa.Enabled = false;
                    ddlDesOcupaInd.Enabled = false;
                    txtProfesionSocio1.Enabled = false;
                    ddlProfesionSocio2.Enabled = false;
                    txtDirecComercialSocio.Enabled = false;
                    txtFuenteIngSocio.Enabled = false;
                }
                else
                {
                    TabPanel1.Visible = true;
                    TabPanel2.Visible = true;
                    TabPanel3.Visible = true;
                    TabPanel5.Visible = true;

                    txtCodSubActi.Enabled = true;
                    txtDescSector.Enabled = true;
                    brnSector.Enabled = true;
                    txtSubCod.Enabled = true;
                    ddlSubCodOcupaInd.Enabled = true;
                    txtDesOcupa.Enabled = true;
                    ddlDesOcupaInd.Enabled = true;
                    txtProfesionSocio1.Enabled = true;
                    ddlProfesionSocio2.Enabled = true;
                    txtDirecComercialSocio.Enabled = true;
                    txtFuenteIngSocio.Enabled = true;

                }
                #endregion
            }
            //**************FIN CARGAR DATOS SOCIO NATURAL**************



            //***************INICIO CARGAR SOCIOS JURIDICO*******************

            else if (txtTipoPersona1.Text.Trim().Equals("2"))//jurídica
            {
                dti = (new clsInformacion(objGen)).p_bsolingre_juridica(objUse.SCodigoEmp, txtCodSocio.Text, out sError);
                txtCarpetaNUm.Text = "0";
                txtRazonSocialEmp.Text = dti.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString();
                txtObjSocial.Text = dti.Tables[0].Rows[0]["SING_OBJETO_SOCIAL"].ToString();
                txtApeRepEmp1.Text = dti.Tables[0].Rows[0]["SING_APELLIDO_REPRES1"].ToString();
                txtNomRepEmp1.Text = dti.Tables[0].Rows[0]["SING_NOMBRE_REPRES1"].ToString();
                txtCedulaRepEmp1.Text = dti.Tables[0].Rows[0]["SING_CEDULA_REP1"].ToString();
                dpFechaNacRep1.Text = dti.Tables[0].Rows[0]["SING_FECNACI_REP1"].ToString();
                txtApeRepEmp2.Text = dti.Tables[0].Rows[0]["SING_APELLIDO_REPRES2"].ToString();
                txtNomRepEmp2.Text = dti.Tables[0].Rows[0]["SING_NOMBRE_REPRES2"].ToString();
                txtCedulaRepEmp2.Text = dti.Tables[0].Rows[0]["SING_CEDULA_REP2"].ToString();
                dpFechaNacRep2.Text = dti.Tables[0].Rows[0]["SING_FECNACI_REP2"].ToString();
                ddlEstadoSo.Text = dti.Tables[0].Rows[0]["SING_ESTADO"].ToString();

                txtDirecComercialSocio2.Text = dti.Tables[0].Rows[0]["SING_DIRECCION_COMERCIAL"].ToString();
                txtFuenteIngSocio2.Text = dti.Tables[0].Rows[0]["SING_FUENTE_INGRESOS"].ToString();

                ///* PREGUNTAS RESIDENCIA FISCAL
                try
                {

                    if (dti.Tables[0].Rows[0]["ES_FINANCIERA"].ToString() == "S")
                    {
                        if (dti.Tables[0].Rows[0]["PREGUNTA1"].ToString() == "S")
                        {

                            ddlPersonaEEUU.SelectedValue = dti.Tables[0].Rows[0]["PREGUNTA1"].ToString();
                            lbldescPreg1.Visible = true;
                            txtIdPersEEUU.Visible = true;
                            txtIdPersEEUU.Text = dti.Tables[0].Rows[0]["RESPUESTA1"].ToString();

                        }
                        else
                        {
                            ddlPersonaEEUU.SelectedValue = "N";
                            lbldescPreg1.Visible = false;
                            txtIdPersEEUU.Visible = false;
                            txtIdPersEEUU.Text = "";

                        }

                        ddlResideEEUU.SelectedValue = dti.Tables[0].Rows[0]["PREGUNTA2"].ToString();
                        ddlResideEEUU_SelectedIndexChanged(null, null);
                        chkEsFinanciera.Enabled = false;
                    }
                    else
                    {
                        if (dti.Tables[0].Rows[0]["PREGUNTA1"].ToString() == "S")
                        {
                            ddlPersonaEEUU.SelectedValue = dti.Tables[0].Rows[0]["PREGUNTA1"].ToString();
                            lbldescPreg1.Visible = true;
                            txtIdPersEEUU.Visible = true;
                            txtIdPersEEUU.Text = dti.Tables[0].Rows[0]["RESPUESTA1"].ToString();
                        }
                        else
                        {
                            ddlPersonaEEUU.SelectedValue = "N";
                            lbldescPreg1.Visible = false;
                            txtIdPersEEUU.Visible = false;
                            txtIdPersEEUU.Text = "";
                        }

                        ddlResideEEUU.SelectedValue = dti.Tables[0].Rows[0]["PREGUNTA2"].ToString();
                        ddlResideEEUU_SelectedIndexChanged(null, null);

                        chkEsFinanciera.Enabled = true;
                        chkEsFinanciera_CheckedChanged(null, null);

                        ddlJuridPreg1.SelectedValue = dti.Tables[0].Rows[0]["PREGUNTA3"].ToString();
                        ddlJuridPreg2.SelectedValue = dti.Tables[0].Rows[0]["PREGUNTA4"].ToString();

                        if (dti.Tables[0].Rows[0]["PREGUNTA5"].ToString() == "S")
                        {
                            ddlJuridPreg3.SelectedValue = dti.Tables[0].Rows[0]["PREGUNTA5"].ToString();
                            lblJuridPreg3.Visible = true;
                            txtJuridPreg3.Visible = true;
                            txtJuridPreg3.Text = dti.Tables[0].Rows[0]["RESPUESTA5"].ToString();
                        }
                        else
                        {
                            ddlJuridPreg3.SelectedValue = "N";
                            lblJuridPreg3.Visible = false;
                            txtJuridPreg3.Visible = false;
                            txtJuridPreg3.Text = "";
                        }

                        ddlJuridPreg4.SelectedValue = dti.Tables[0].Rows[0]["PREGUNTA6"].ToString();
                    }
                }
                catch { }

                /// FIN RESIDENCIA FISCAL


                try
                {
                    ddlGeneroRepPerJu1.SelectedValue = dti.Tables[0].Rows[0]["GENERO_REPRES1"].ToString();
                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage("Actualizar el Genero del Representante 1");
                }

                try
                {
                    ddlGenroRepPerJu2.SelectedValue = dti.Tables[0].Rows[0]["GENERO_REPRES2"].ToString();
                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage("Actualizar el Genero del Representante 2");
                }

                try
                {
                    ddlTipoIDRepre1.SelectedValue = dti.Tables[0].Rows[0]["SING_IDENF_REP1"].ToString();
                    ddlTipoIDRepre1_SelectedIndexChanged(null, null);
                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage("Actualizar la Identificación del Representante 1");
                }

                try
                {
                    ddlTipoIDRepre2.SelectedValue = dti.Tables[0].Rows[0]["SING_IDENF_REP2"].ToString();
                    ddlTipoIDRepre2_SelectedIndexChanged(null, null);
                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage("Actualizar la Identificación del Representante 2");
                }

                txtEmailJuridico.Text = dti.Tables[0].Rows[0]["SING_EMAIL"].ToString();
                txtFechaConstitucion.Text = dti.Tables[0].Rows[0]["SING_FECHA_CONSTITUCION"].ToString();

                try
                {
                    txtCodSubActi2.Text = dti.Tables[0].Rows[0]["CODIGO_OCUPACION_PRINCIPAL"].ToString();

                    recuperaSector2();

                    DataSet dt2 = (new clsInformacion(objGen)).devuelveSubSectorActividadIngresoSocio(txtCodSubActi2.Text, out sError);
                    ddlSubCodOcupaInd2.DataSource = dt2.Tables[0];
                    ddlSubCodOcupaInd2.DataTextField = "DESCRIPCION";
                    ddlSubCodOcupaInd2.DataValueField = "CODIGO";
                    ddlSubCodOcupaInd2.DataBind();
                    ddlSubCodOcupaInd2_TextChanged(null, null);

                    ddlSubCodOcupaInd2.SelectedValue = dti.Tables[0].Rows[0]["codigo_destino_det"].ToString();
                    ddlSubCodOcupaInd2_TextChanged(null, null);
                    ddlDesOcupaInd2.SelectedValue = dti.Tables[0].Rows[0]["CODIGO_OCUPACION"].ToString();
                    txtDesOcupa2.Text = ddlDesOcupaInd2.SelectedValue;
                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage("Actualizar la Actividad Económica...");
                }

                habil(txtTipoPersona1.Text);
                dvDatos1.Visible = true;
                //btnGuardar.Enabled = true;
                btnImprimirSoliSocio.Enabled = true;
                btnImprimeEspMonetaria.Enabled = true;
                useDefaultPrinter.Visible = true;
                lnkbaja.Visible = true;
                btnImprime.Visible = true;
                Etiqueta.Visible = true;
            }

            //****************FIN CARGAR SOCIO JURIDICO*****************++++


            //****************INICIO CARGAR SOCIO INFORMAL**************
            else if (txtTipoPersona1.Text.Trim().Equals("3"))//informal
            {
                dti = (new clsInformacion(objGen)).p_bsolingre_informales(txtCodSocio.Text, objUse.SCodigoEmp, out sError);
                txtCarpetaNUm.Text = "0";
                txtRazonSocOrga.Text = dti.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString();

                txtFinalidadOrga.Text = dti.Tables[0].Rows[0]["SING_FINALIDAD_ORGANIZACION"].ToString();//CODIGO AGREGADO

                txtApeRepEmp3.Text = dti.Tables[0].Rows[0]["SING_APELLIDO_REPRES1"].ToString();
                txtNomRepEmp3.Text = dti.Tables[0].Rows[0]["SING_NOMBRE_REPRES1"].ToString();
                txtCedulaRep3.Text = dti.Tables[0].Rows[0]["SING_CEDULA_REP1"].ToString();
                dpNacRep3.Text = dti.Tables[0].Rows[0]["SING_FECNACI_REP1"].ToString();
                txtApeRepEmp4.Text = dti.Tables[0].Rows[0]["SING_APELLIDO_REPRES2"].ToString();
                txtNomRepEmp4.Text = dti.Tables[0].Rows[0]["SING_NOMBRE_REPRES2"].ToString();
                txtCedulaRep4.Text = dti.Tables[0].Rows[0]["SING_CEDULA_REP2"].ToString();
                dpNacRep4.Text = dti.Tables[0].Rows[0]["SING_FECNACI_REP2"].ToString();
                ddlEstadoSo.Text = dti.Tables[0].Rows[0]["SING_ESTADO"].ToString();


                txtDirecComercialSocio3.Text = dti.Tables[0].Rows[0]["SING_DIRECCION_COMERCIAL"].ToString();//CODIGO AGREGADO
                txtFuenteIngSocio3.Text = dti.Tables[0].Rows[0]["SING_FUENTE_INGRESOS"].ToString();//CODIGO AGREGADO

                try
                {
                    ddlSecActi3.SelectedValue = dti.Tables[0].Rows[0]["CODIGO_OCUPACION_PRINCIPAL"].ToString();//CODIGO MODIFICADO
                    ddlSecActi3_TextChanged(null, null);
                    ddlSubCodOcupaInd3.SelectedValue = dti.Tables[0].Rows[0]["codigo_destino_det"].ToString();//CODIGO MODIFICADO
                    ddlSubCodOcupaInd3_TextChanged(null, null);
                    ddlDesOcupaInd3.SelectedValue = dti.Tables[0].Rows[0]["codigo_ocupacion"].ToString();//CODIGO MODIFICADO
                    txtDesOcupaInd3.Text = ddlDesOcupaInd3.SelectedValue;
                }
                catch (Exception ex)
                { }
                habil(txtTipoPersona1.Text);
                dvDatos1.Visible = true;
                //btnGuardar.Enabled = true;
                btnImprimirSoliSocio.Enabled = true;
                btnImprimeEspMonetaria.Enabled = true;
                useDefaultPrinter.Visible = true;
                lnkbaja.Visible = true;
                btnImprime.Visible = true;
                Etiqueta.Visible = true;
            }

            //***************FIN CARGAR SOCIO INFORMAL***********************
            //referencias           

            dti = (new clsInformacion(objGen)).p_obtiene_ref_bancarias(txtCodSocio.Text, objUse.SCodigoEmp, out sError);
            try
            {
                if (dti.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dti.Tables[0].Rows.Count; i++)
                    {
                        ((TextBox)grdRefBanca.Rows[i].Cells[0].FindControl("txtRBinstitucion")).Text = dti.Tables[0].Rows[i]["REFB_NOM_INST"].ToString();
                        ((DropDownList)grdRefBanca.Rows[i].Cells[1].FindControl("ddlRBTipCuenta")).SelectedValue = dti.Tables[0].Rows[i]["REFB_TIPO_CTA"].ToString();
                        ((TextBox)grdRefBanca.Rows[i].Cells[2].FindControl("txtNumCuenta")).Text = dti.Tables[0].Rows[i]["REFB_NUM_CTA"].ToString();
                        ((TextBox)grdRefBanca.Rows[i].Cells[3].FindControl("txtRBCifras")).Text = dti.Tables[0].Rows[i]["REFB_CIFRAS"].ToString();
                        ((TextBox)grdRefBanca.Rows[i].Cells[4].FindControl("txtRBObserva")).Text = dti.Tables[0].Rows[i]["REFB_OBSERVAC"].ToString();

                        AddNewRowToGrid();
                    }
                }
            }
            catch { }

            dti = (new clsInformacion(objGen)).p_obtiene_ref_personales(txtCodSocio.Text, objUse.SCodigoEmp, out sError);
            try
            {
                if (dti.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dti.Tables[0].Rows.Count; i++)
                    {
                        ((TextBox)grdRPersonales.Rows[i].Cells[0].FindControl("txtRPNombres")).Text = dti.Tables[0].Rows[i]["RPER_NOMBRE"].ToString();
                        ((TextBox)grdRPersonales.Rows[i].Cells[1].FindControl("txtRPDireccion")).Text = dti.Tables[0].Rows[i]["RPER_DIRECCION"].ToString();
                        ((TextBox)grdRPersonales.Rows[i].Cells[2].FindControl("txtRPTelefono")).Text = dti.Tables[0].Rows[i]["RPER_TELEFONO"].ToString();

                        AddNewRowToGrid2();
                    }
                }
            }
            catch { }

            dti = (new clsInformacion(objGen)).p_obtiene_ref_comerciales(txtCodSocio.Text, objUse.SCodigoEmp, out sError);
            try
            {
                if (dti.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dti.Tables[0].Rows.Count; i++)
                    {
                        ((TextBox)grdRComercio.Rows[i].Cells[0].FindControl("txtREstablec")).Text = dti.Tables[0].Rows[i]["RECO_ESTABLECI"].ToString();
                        ((TextBox)grdRComercio.Rows[i].Cells[1].FindControl("txtRCDeuda")).Text = dti.Tables[0].Rows[i]["RECO_DEUDA"].ToString();
                        ((TextBox)grdRComercio.Rows[i].Cells[2].FindControl("txtRCValPlazo")).Text = dti.Tables[0].Rows[i]["RECO_PLAZO"].ToString();
                        ((DropDownList)grdRComercio.Rows[i].Cells[3].FindControl("ddlRCPPlazo")).SelectedValue = dti.Tables[0].Rows[i]["RECO_PER_PLAZO"].ToString();
                        ((TextBox)grdRComercio.Rows[i].Cells[4].FindControl("txtRCTelefono")).Text = dti.Tables[0].Rows[i]["RECO_TELEFONO"].ToString();

                        AddNewRowToGrid1();
                    }
                }
            }
            catch { }

            dti = (new clsInformacion(objGen)).p_obtiene_pais_ResidFiscal(txtCodSocio.Text, objUse.SCodigoEmp, out sError);
            try
            {
                if (dti.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dti.Tables[0].Rows.Count; i++)
                    {
                        ((TextBox)grdResidFiscal.Rows[i].Cells[0].FindControl("txtCodPaisgrd")).Text = dti.Tables[0].Rows[i]["CODIGO_PAIS"].ToString();
                        ((TextBox)grdResidFiscal.Rows[i].Cells[1].FindControl("txtPais")).Text = dti.Tables[0].Rows[i]["PAIS"].ToString();
                        ((TextBox)grdResidFiscal.Rows[i].Cells[2].FindControl("txtidentificacion")).Text = dti.Tables[0].Rows[i]["ID_FISCAL"].ToString();
                        AddNewRowToGrid3();
                    }
                }
            }
            catch { }

            dti = (new clsInformacion(objGen)).p_obtine_accionistas(txtCodSocio.Text, out sError);
            try
            {
                if (dti.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dti.Tables[0].Rows.Count; i++)
                    {
                        ((TextBox)grdAccionistas.Rows[i].Cells[0].FindControl("txtIdAccionistas")).Text = dti.Tables[0].Rows[i]["ID_ACCIONISTA"].ToString();
                        ((TextBox)grdAccionistas.Rows[i].Cells[1].FindControl("txtRazonSocial")).Text = dti.Tables[0].Rows[i]["RAZON_SOCIAL"].ToString();
                        ((TextBox)grdAccionistas.Rows[i].Cells[2].FindControl("txtNacionalidad")).Text = dti.Tables[0].Rows[i]["NACIONALIDAD"].ToString();
                        ((TextBox)grdAccionistas.Rows[i].Cells[3].FindControl("txtPorcentAccionistas")).Text = dti.Tables[0].Rows[i]["PORCENT_ACCIONISTA"].ToString();

                        AddNewRowToGrid4();
                    }
                }
            }
            catch { }

            btnGuardar.Enabled = true;
            modo.Text = "e";//significa edición
            //btnGuardar.Enabled = false;
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

            }
        }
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
            //PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(@"C:\vimasistem\COOP_CACMU_NET\financiero\imagenes\CreaLogo.png"), true);
            //PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(rRuta.pathTemp + @"\imagenes\CreaLogo.png"), true);
            //imghead.HorizontalAlignment = Element.ALIGN_RIGHT;
            //imghead.Border = Rectangle.NO_BORDER;
            //head.AddCell(imghead);

            //head.WriteSelectedRows(0, -1, page.Width / 8, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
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
            Font letraTitulos1 = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.NORMAL);
            Font letracabs = FontFactory.GetFont(FontFactory.COURIER, 8, Font.ITALIC, BaseColor.WHITE);


            PdfPTable tTitulo = new PdfPTable(1);
            tTitulo.WidthPercentage = 100;
            tTitulo.TotalWidth = page.Width - 90;
            //tTitulo.LockedWidth = true;
            tTitulo.HorizontalAlignment = 0;
            float[] widthstTitulo = new float[] { .6f };
            tTitulo.SetWidths(widthstTitulo);
            tTitulo.SpacingBefore = .10f;

            PdfPTable tcab0 = new PdfPTable(2);
            tcab0.WidthPercentage = 100;
            tcab0.TotalWidth = page.Width - 90;
            tcab0.LockedWidth = true;
            tcab0.HorizontalAlignment = 0;
            float[] widthstcab0 = new float[] { .5f, .1f };
            tcab0.SetWidths(widthstcab0);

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


            /////PARA IMAGEN---
            PdfPTable tTitCuadro = new PdfPTable(2);
            tTitCuadro.WidthPercentage = 100;
            tTitCuadro.TotalWidth = page.Width - 90;
            tTitCuadro.HorizontalAlignment = 0;
            float[] widthsTitCuadro = new float[] { .1f, .1f };
            tTitCuadro.SetWidths(widthsTitCuadro);

            PdfPTable tTit1 = new PdfPTable(1);
            tTit1.WidthPercentage = 100;
            tTit1.TotalWidth = page.Width - 90;
            tTit1.HorizontalAlignment = 0;
            float[] widthsTit1 = new float[] { .2f };
            tTit1.SetWidths(widthsTit1);

            ////----------------------------------------------------------------////

            sError = "";

            string sActivos, sPasivos, sPatrimonio, sIngresos, Egresos;
            string Mensaje;

            DataSet dtSo = (new clsInformacion(objGen)).CargarDatosP_RECUPERA_SOCIOS(txtCodSocio.Text, objUse.SCodigoEmp, out Mensaje, out sError);
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ERROR DATOS SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ERROR DATOS SOCIO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }

            dt = (new clsInformacion(objGen)).p_obtiene_socios_gen(txtCodSocio.Text, objUse.SCodigoEmp, out sError);
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS GENERALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS GENERALES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }

            dtn = (new clsInformacion(objGen)).p_bsolingre_natural(txtCodSocio.Text, objUse.SCodigoEmp, out sError);
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SOCIO NATURAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SOCIO NATURAL");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }

            dtj = (new clsInformacion(objGen)).p_bsolingre_juridica(objUse.SCodigoEmp, txtCodSocio.Text, out sError);
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SOCIO JURIDICO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SOCIO JURIDICO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }

            dti = (new clsInformacion(objGen)).p_obtiene_ref_personales(txtCodSocio.Text, objUse.SCodigoEmp, out sError);
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : REFERENCIAS PERSONALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : REFERENCIAS PERSONALES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }

            dtc = (new clsInformacion(objGen)).p_obtiene_ref_comerciales(txtCodSocio.Text, objUse.SCodigoEmp, out sError);
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : REFERENCIAS COMERCIALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : REFERENCIAS COMERCIALES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }

            dtb = (new clsInformacion(objGen)).p_obtiene_ref_bancarias(txtCodSocio.Text, objUse.SCodigoEmp, out sError);
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : REFERENCIAS BANCARIAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : REFERENCIAS BANCARIAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }

            dtgen = (new clsInformacion(objGen)).p_bsolingre(txtCodSocio.Text, objUse.SCodigoEmp, out sError);
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SOCIO NATURAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SOCIO NATURAL");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }

            dtFluFin = (new clsInformacion(objGen)).p_FlujoInfoFin(objUse.SCodigoEmp, txtCodSocio.Text, out sActivos, out sPasivos,
                                                                    out sPatrimonio, out sIngresos, out Egresos, out sError);
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : INFORMACION FLUJO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : INFORMACION FLUJO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }

            decimal sPasivoPatrimonio = Convert.ToDecimal(sPasivos) + Convert.ToDecimal(sPatrimonio);
            decimal sIngresosEgresos = Convert.ToDecimal(sIngresos) - Convert.ToDecimal(Egresos);

            DataSet dtipc = ((new clsInformacion(objGen)).CargarDatosSql("select tipo_firm_codigo, cuen_numero_cuenta, "
                                                                        + "(select tipo_firm_descripcion from cred_tipos_firmantes "
                                                                        + "where tipo_firm_codigo=cs.tipo_firm_codigo) as tipo_cuenta "
                                                                        + "from capta_cuentas_socios cs "
                                                                        + "where cs.codigo_socio=" + txtCodSocio.Text
                                                                        + " and codigo_producto in (1,9,10,12) and codigo_estado=1 and rownum=1", out sError));

            if (dtipc.Tables[0].Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("El socio aun no tiene Cuentas Asignadas  ", "Informacion");
                return;
            }

            DataSet dtfirmante = ((new clsAsignacionCuentas(objGen)).CargarDatosCuentasFirmantes(dtipc.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString(), "1", "1", "1",
                                                                                      "1", out sError));


            DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad from sifv_sucursales WHERE codigo_sucursal =" + objUse.SCodSuc, out sError));
            string sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString();

            if (txtTipoPersona1.Text.Trim().Equals("1"))
            {
                DataSet d2 = ((new clsInformacion(objGen)).CargarDatosSql("select descripcion from socios_lugares WHERE codigo =" + dtn.Tables[0].Rows[0]["SING_LUGNACI"].ToString(), out sError));
                if (d2.Tables[0].Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("Verificar el Lugar de Nacimiento  ", "Información");
                    return;
                }
                sLugarnacimiento = d2.Tables[0].Rows[0]["descripcion"].ToString();

                DataSet d3 = ((new clsInformacion(objGen)).CargarDatosSql("select descripcion from socios_profesiones WHERE codigo_profesion =" + dtSo.Tables[0].Rows[0]["codigo_profesion"].ToString(), out sError));
                if (d3.Tables[0].Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("Verificar la Profesion del Socio  ", "Información");
                    return;
                }
                sProfesion = d3.Tables[0].Rows[0]["descripcion"].ToString();
            }

            string sExpoPolitica = "";

            if (dtSo.Tables[0].Rows.Count != 0)
            {
                if (dtSo.Tables[0].Rows[0]["EXPO_POLITICA"].ToString().Equals("S"))
                {
                    sExpoPolitica = "SI";
                }
                else
                {
                    sExpoPolitica = "NO";
                }

            }
            //31-07-2021 Juan Pablo indica que solo debe firmar en caso de las ventanillas el jefe de agencia a la cual pertenece
            //DataSet dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, (select Descripcion from act_cargos where codigo_cargo=sifv_usuarios_sistema.codigo_cargo) cargo "
            //                                                                + "from sifv_usuarios_sistema where codigo_sucursal = " + dtSo.Tables[0].Rows[0]["codigo_sucursal"].ToString()
            //                                                                + "and trim(codigo_cargo) in (91,8) and estado = 'A'", out sError));

            DataSet dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, usu_cargo cargo " +
                                                                                "from sifv_usuarios_sistema where  (codigo_sucursal  in (select v.codigo_sucursal from sifv_ventanillas_sucursales v " +
                                                                                "where v.codigo_ventanilla = " + dtSo.Tables[0].Rows[0]["codigo_sucursal"].ToString() + " union " +
                                                                                "select  " + dtSo.Tables[0].Rows[0]["codigo_sucursal"].ToString() + " codigo_ventanilla from dual ))   and trim(upper(usu_cargo))like  case when(select count(v.codigo_sucursal) " +
                                                                                "from sifv_ventanillas_sucursales v where v.codigo_ventanilla = " + dtSo.Tables[0].Rows[0]["codigo_sucursal"].ToString() + " ) > 0 then  '%SUPERVISOR DE VENTANILLA%'  else '%JEFE DE AGENCIA%'" +
                                                                                "end and estado = 'A'", out sError));

            if (sError.Length == 0)
            {
                if (dtJefeAge.Tables[0].Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No existe los datos del Jefe de Agencia o Supervisor Ventanilla.<br>" +
                                              "Sucursal: " + dtSo.Tables[0].Rows[0]["codigo_sucursal"].ToString());
                    return;
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS JEFE DE AGENCIA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS JEFE DE AGENCIA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }


            ///// TIPO PERSONA /////
            if (txtTipoPersona1.Text.Trim().Equals("1"))
            {
                sTipoPersona = "PERSONA NATURAL";
            }
            if (txtTipoPersona1.Text.Trim().Equals("2"))
            {
                sTipoPersona = "PERSONA JURÍDICA";
            }
            if (txtTipoPersona1.Text.Trim().Equals("3"))
            {
                sTipoPersona = "PATRONO";
            }

            ///// TIPO DE IDENTIFICACION /////
            if (dt.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Trim().Equals("C"))
            {
                sTipoIdentificacion = "CÉDULA";
                sPrefijo = " de la ";
            }
            if (dt.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Trim().Equals("P"))
            {
                sTipoIdentificacion = "PASAPORTE";
                sPrefijo = " del ";
            }
            if (dt.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Trim().Equals("R"))
            {
                sTipoIdentificacion = "RUC";
                sPrefijo = " del ";
            }

            ///// TIPO DE IDENTIFICACION REPRESENTANTE/////
            if (txtTipoIDRep1.Text.Trim().Equals("C"))
            {
                sTipoIdentificacionRep = "CÉDULA";
                sPrefijoRep = " de la ";
            }
            if (txtTipoIDRep1.Text.Trim().Equals("P"))
            {
                sTipoIdentificacionRep = "PASAPORTE";
                sPrefijoRep = " del ";
            }
            if (txtTipoIDRep1.Text.Trim().Equals("R"))
            {
                sTipoIdentificacionRep = "RUC";
                sPrefijoRep = " del ";
            }

            ////// ESTADO CIVIL /////

            if (txtTipoPersona1.Text.Trim().Equals("1"))
            {
                if (dtSo.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("1"))
                {
                    sEstadoCivil = "CASADO(A)";
                }
                else
                    if (dtSo.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("2"))
                {
                    sEstadoCivil = "SOLTERO(A)";
                }
                else
                        if (dtSo.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("4"))
                {
                    sEstadoCivil = "VIUDO(A)";
                }
                else
                            if (dtSo.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("3"))
                {
                    sEstadoCivil = "DIVORCIADO(A)";
                }
                else
                                if (dtSo.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("5"))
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

            string sSolicitud = "";

            if (txtTipoPersona1.Text.Trim().Equals("1"))
            {


                iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\CreaLogo.png");
                imagen.BorderWidth = 0;
                imagen.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                float percentage = 0.0f;
                percentage = 100 / imagen.Width;
                imagen.ScalePercent(percentage * 100);
                imagen.ScaleAbsolute(80, 40);

                PdfPCell celdaImg = new PdfPCell((imagen));
                celdaImg.HorizontalAlignment = Element.ALIGN_LEFT;
                celdaImg.UseVariableBorders = true;
                //celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                celdaImg.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaImg.PaddingTop = 1f;
                tTitCuadro.AddCell(celdaImg);

                PdfPCell celltit = new PdfPCell(new Phrase("SOLICITUD DE INGRESO/CONOZCA A SU SOCIO\n"
                + "PERSONA NATURAL\n" + "\n\n"//FO-CU-002 V:01
                , letraTitulos1));
                celltit.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celltit.HorizontalAlignment = Element.ALIGN_LEFT;
                tTitulo.AddCell(celltit);

                PdfPCell celda1 = new PdfPCell((tTitulo));
                celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celda1.HorizontalAlignment = Element.ALIGN_LEFT;
                celda1.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                tTitCuadro.AddCell(celda1);

                Doc.Add(tTitCuadro);

                sSolicitud = "Yo, " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + " portador" + sPrefijo  + sTipoIdentificacion + " Nro. " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString()
                + " , solicito formalmente mi ingreso como socio de COOPERATIVA DE AHORRO Y CRÉDITO CREA LIMITADA. Manifiesto mi voluntad libre y consciente, previamente informado sobre mis derechos y deberes como socio, así como lo dispuesto en la Ley Orgánica de Economía Popular y Solidaria, Estatuto de la Cooperativa, su Reglamento Interno y la normativa legal correspondiente. \n\n";

                PdfPCell cellsol = new PdfPCell(new Phrase(sSolicitud, letravalor));
                cellsol.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cellsol.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellsol.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tcab0.AddCell(cellsol);
                tcab0.SpacingAfter = 10f;
                Doc.Add(tcab0);

                PdfPCell cellcab0a = new PdfPCell(new Phrase("", letracabs));
                cellcab0a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cellcab0a.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab0a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab0.AddCell(cellcab0a);
                float[] anchoDeColumnas = new float[] {10f, 0f};
                tcab0.SetWidths(anchoDeColumnas);
                Doc.Add(tcab0);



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

                //Doc.Add(tTitulo);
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
                                Doc.Add(tTitulo);

                sSolicitud = "Yo, " + txtApeRepEmp1.Text + " " + txtNomRepEmp1.Text + " portador" + sPrefijoRep + sTipoIdentificacionRep + " Nro. " + txtCedulaRepEmp1.Text
                    + " , en calidad de representante legal de " + dtj.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString() + " , con RUC " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + " , solicito formalmente el ingreso como socio de mi representada, en la COOPERATIVA DE AHORRO Y CRÉDITO CREA LIMITADA. Manifiesto mi voluntad libre y consciente, previamente informado sobre mis derechos "
                + " y deberes como socio, así como lo dispuesto en la Ley Orgánica de Economía Popular y Solidaria, Estatuto de la Cooperativa, su Reglamento Interno y la normativa legal correspondiente. \n\n";

                PdfPCell cellsol = new PdfPCell(new Phrase(sSolicitud, letravalor));
                cellsol.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cellsol.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellsol.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tcab0.AddCell(cellsol);
                tcab0.SpacingAfter = 10f;
                Doc.Add(tcab0);

                PdfPCell cellcab0a = new PdfPCell(new Phrase("", letracabs));
                cellcab0a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cellcab0a.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab0a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab0.AddCell(cellcab0a);
                float[] anchoDeColumnas = new float[] { 10f, 0f };
                tcab0.SetWidths(anchoDeColumnas);
                Doc.Add(tcab0);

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

                //Doc.Add(tTitulo);
                Doc.Add(tcab1);

            }

            if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("1"))
            {
                PdfPCell celd0 = new PdfPCell(new Phrase("Código de Socio", letravalor));
                celd0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd0.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd0a = new PdfPCell(new Phrase("  : " + txtCodSocio.Text, letraTitulos));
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

                    PdfPCell celd9g = new PdfPCell(new Phrase("  : " + dtSo.Tables[6].Rows[0]["nombre_sector"].ToString(), letravalor));// txtDescSector.Text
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

                    PdfPCell celd11a = new PdfPCell(new Phrase("  : " + dtSo.Tables[5].Rows[0]["mcli_calle_prin"].ToString() + " " + dtSo.Tables[5].Rows[0]["mcli_numerocasa"].ToString() + " " + dtSo.Tables[5].Rows[0]["mcli_calle_secu"].ToString(), letravalor));
                    celd11a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd11a.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd12 = new PdfPCell(new Phrase("Pais/Canton/Ciudad", letravalor));
                    celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd12.Colspan = 1;

                    PdfPCell celd12a = new PdfPCell(new Phrase("  : " + dtSo.Tables[5].Rows[0]["PAIS_CANT_PARR_LUGAR_DIR"].ToString(), letravalor));
                    celd12a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12a.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd12a.Colspan = 4;

                    PdfPCell celd12b = new PdfPCell(new Phrase("Teléfono Convencional", letravalor));
                    celd12b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12b.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd12b.Colspan = 1;

                    PdfPCell celd12c = new PdfPCell(new Phrase("  : " + dtSo.Tables[5].Rows[0]["mcli_telefonos"].ToString(), letravalor));
                    celd12c.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12c.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd12d = new PdfPCell(new Phrase("Teléfono Celular", letravalor));
                    celd12d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12d.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd12d.Colspan = 1;

                    PdfPCell celd12e = new PdfPCell(new Phrase("  : " + dtSo.Tables[3].Rows[0]["numero"].ToString(), letravalor));//txtCelular.Text
                    celd12e.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12e.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd30 = new PdfPCell(new Phrase("Tipo de Vivienda", letravalor));
                    celd30.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd30.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd30.Colspan = 1;

                    PdfPCell celd30a = new PdfPCell(new Phrase("  : " + dtSo.Tables[5].Rows[0]["Nombre_residencia"].ToString(), letravalor));//ddlTipoReesidencia.SelectedItem.ToString()
                    celd30a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd30a.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd31 = new PdfPCell(new Phrase("Tiempo de Residencia", letravalor));
                    celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd31.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd31.Colspan = 1;

                    /*PdfPCell celd31b = new PdfPCell(new Phrase("Beneficiario en Caso de Muerte", letravalor));
                    celd31b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd31b.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd31b.Colspan = 1;

                    PdfPCell celd32b = new PdfPCell(new Phrase("  : " + dtSo.Tables[0].Rows[0]["BENEF_MUERTE"].ToString(), letravalor));
                    celd32b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd32b.HorizontalAlignment = Element.ALIGN_LEFT;*/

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

                    //if (ddlEsCivilSocio.SelectedValue.Trim().Equals("1") || ddlEsCivilSocio.SelectedValue.Trim().Equals("5"))
                    //{
                    //    PdfPCell celd10 = new PdfPCell(new Phrase("Estado Civil:                                " + sEstadoCivil + "             Género:     " + sGenero + "          Ocupación:    " + sProfesion + "\n\n"
                    //    + "Nombre Conyuge: " + txtApelPatConyuge.Text + " " + txtApelMatConyuge.Text + " " + txtNombreConyuge.Text + "              Cédula Conyuge: " + txtCedulaConyuge.Text, letravalor));
                    //    celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //    celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                    //    celd10.Colspan = 4;
                    //    tsolIng1.AddCell(celd10);
                    //}
                    //else
                    //{
                    //    PdfPCell celd10 = new PdfPCell(new Phrase("Estado Civil:                                " + sEstadoCivil + "             Género:     " + sGenero + "          Ocupación:    " + sProfesion, letravalor));
                    //    celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //    celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                    //    celd10.Colspan = 4;
                    //    tsolIng1.AddCell(celd10);
                    //}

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

                    //tsolIng1.AddCell(celd31b);
                    //tsolIng1.AddCell(celd32b);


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

                    PdfPCell celd12a = new PdfPCell(new Phrase("  : " + dtSo.Tables[5].Rows[0]["PAIS_CANT_PARR_LUGAR_DIR"].ToString(), letravalor));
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

                    //if (ddlEsCivilSocio.SelectedValue.Trim().Equals("1") || ddlEsCivilSocio.SelectedValue.Trim().Equals("5"))
                    //{
                    //    PdfPCell celd10 = new PdfPCell(new Phrase("Estado Civil:                                " + sEstadoCivil + "             Género:     " + sGenero + "          Ocupación:    " + sProfesion + "\n\n"
                    //    + "Nombre Conyuge: " + txtApelPatConyuge.Text + " " + txtApelMatConyuge.Text + " " + txtNombreConyuge.Text + "              Cédula Conyuge: " + txtCedulaConyuge.Text, letravalor));
                    //    celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //    celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                    //    celd10.Colspan = 4;
                    //    tsolIng1.AddCell(celd10);
                    //}
                    //else
                    //{
                    //    PdfPCell celd10 = new PdfPCell(new Phrase("Estado Civil:                                " + sEstadoCivil + "             Género:     " + sGenero + "          Ocupación:    " + sProfesion, letravalor));
                    //    celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //    celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                    //    celd10.Colspan = 4;
                    //    tsolIng1.AddCell(celd10);
                    //}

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
                        tsolIng5a.AddCell(celConySoc);
                        PdfPCell celConySoc1 = new PdfPCell(new Phrase("  : " + txtApelPatConyuge.Text + " " + txtApelMatConyuge.Text + " " + txtNombreConyuge.Text, letravalor));
                        celConySoc1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celConySoc1.HorizontalAlignment = Element.ALIGN_LEFT;
                        tsolIng5a.AddCell(celConySoc1);

                        PdfPCell celConySoc2 = new PdfPCell(new Phrase("Tipo de Documento", letravalor));
                        celConySoc2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celConySoc2.HorizontalAlignment = Element.ALIGN_LEFT;
                        celConySoc2.Colspan = 1;
                        tsolIng5a.AddCell(celConySoc2);

                        PdfPCell celConySoc3 = new PdfPCell(new Phrase("  : " + dtSo.Tables[12].Rows[0]["documento"].ToString(), letravalor));
                        celConySoc3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celConySoc3.HorizontalAlignment = Element.ALIGN_LEFT;
                        tsolIng5a.AddCell(celConySoc3);

                        PdfPCell celConySoc4 = new PdfPCell(new Phrase("Nro. Documento", letravalor));
                        celConySoc4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celConySoc4.HorizontalAlignment = Element.ALIGN_LEFT;
                        celConySoc4.Colspan = 1;
                        tsolIng5a.AddCell(celConySoc4);

                        PdfPCell celConySoc5 = new PdfPCell(new Phrase("  : " + txtCedulaConyuge.Text, letravalor));
                        celConySoc5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celConySoc5.HorizontalAlignment = Element.ALIGN_LEFT;
                        tsolIng5a.AddCell(celConySoc5);

                        PdfPCell celConySoc6 = new PdfPCell(new Phrase("Fecha de Nacimiento", letravalor));
                        celConySoc6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celConySoc6.HorizontalAlignment = Element.ALIGN_LEFT;
                        celConySoc6.Colspan = 1;
                        tsolIng5a.AddCell(celConySoc6);

                        if (dtSo.Tables[12].Rows[0]["mcli_fecnaci"].ToString().Trim().Length != 0)
                        {
                            PdfPCell celConySoc7 = new PdfPCell(new Phrase("  : " + Convert.ToDateTime(dtSo.Tables[12].Rows[0]["mcli_fecnaci"].ToString()).ToString("dd/MMMM/yyyy"), letravalor));
                            celConySoc7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celConySoc7.HorizontalAlignment = Element.ALIGN_LEFT;
                            tsolIng5a.AddCell(celConySoc7);
                        }
                        else
                        {
                            PdfPCell celConySoc7 = new PdfPCell(new Phrase(" ", letravalor));
                            celConySoc7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celConySoc7.HorizontalAlignment = Element.ALIGN_LEFT;
                            tsolIng5a.AddCell(celConySoc7);
                        }


                        PdfPCell celConySoc8 = new PdfPCell(new Phrase("Nacionalidad", letravalor));
                        celConySoc8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celConySoc8.HorizontalAlignment = Element.ALIGN_LEFT;
                        celConySoc8.Colspan = 1;
                        tsolIng5a.AddCell(celConySoc8);

                        PdfPCell celConySoc9 = new PdfPCell(new Phrase("  : " + dtSo.Tables[12].Rows[0]["nacionalidad"].ToString(), letravalor));
                        celConySoc9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celConySoc9.HorizontalAlignment = Element.ALIGN_LEFT;
                        tsolIng5a.AddCell(celConySoc9);

                        PdfPCell celConySoc10 = new PdfPCell(new Phrase("Genero", letravalor));
                        celConySoc10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celConySoc10.HorizontalAlignment = Element.ALIGN_LEFT;
                        celConySoc10.Colspan = 1;
                        tsolIng5a.AddCell(celConySoc10);

                        PdfPCell celConySoc11 = new PdfPCell(new Phrase("  : " + dtSo.Tables[12].Rows[0]["nombre_sexo"].ToString(), letravalor));
                        celConySoc11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celConySoc11.HorizontalAlignment = Element.ALIGN_LEFT;
                        tsolIng5a.AddCell(celConySoc11);

                        PdfPCell celConySoc12 = new PdfPCell(new Phrase("Profesión", letravalor));
                        celConySoc12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celConySoc12.HorizontalAlignment = Element.ALIGN_LEFT;
                        celConySoc12.Colspan = 1;
                        tsolIng5a.AddCell(celConySoc12);

                        PdfPCell celConySoc13 = new PdfPCell(new Phrase("  : " + dtSo.Tables[12].Rows[0]["nombre_sector_activ_eco"].ToString(), letravalor));
                        celConySoc13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celConySoc13.HorizontalAlignment = Element.ALIGN_LEFT;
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

                    for (int i = 0; i < dti.Tables[0].Rows.Count; i++)
                    {

                        PdfPCell celRefPer = new PdfPCell(new Phrase("Nombre", letravalor));
                        celRefPer.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefPer.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celRefPer.Colspan = 2;

                        PdfPCell celRefPer1 = new PdfPCell(new Phrase("  : " + dti.Tables[0].Rows[i]["RPER_NOMBRE"].ToString().Trim(), letravalor));
                        celRefPer1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefPer1.HorizontalAlignment = Element.ALIGN_LEFT;


                        PdfPCell celRefPer2 = new PdfPCell(new Phrase("Dirección", letravalor));
                        celRefPer2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefPer2.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celRefPer4.Colspan = 2;

                        PdfPCell celRefPer3 = new PdfPCell(new Phrase("  : " + dti.Tables[0].Rows[i]["RPER_DIRECCION"].ToString().Trim(), letravalor));
                        celRefPer3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefPer3.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celRefPer4 = new PdfPCell(new Phrase("Teléfono", letravalor));
                        celRefPer4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefPer4.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celRefPer8.Colspan = 2;

                        PdfPCell celRefPer5 = new PdfPCell(new Phrase("  : " + dti.Tables[0].Rows[i]["RPER_TELEFONO"].ToString().Trim() + "\n\n", letravalor));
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

            else if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("2") || dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("3"))//juridica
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

                string snombre = "", sFecha = "", sCedula = "";

                if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("2"))
                {
                    snombre = txtApeRepEmp1.Text + " " + txtNomRepEmp1.Text;
                    sFecha = dpFechaNacRep1.Text;
                    sCedula = txtCedulaRepEmp1.Text;
                }
                else
                {
                    snombre = txtApeRepEmp3.Text + " " + txtNomRepEmp3.Text;
                    sFecha = dpNacRep4.Text;
                    sCedula = txtCedulaRep3.Text;
                }

                PdfPCell cellRep1c = new PdfPCell(new Phrase("  : " + snombre, letravalor));
                cellRep1c.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cellRep1c.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell cellRep1d = new PdfPCell(new Phrase("Lugar y Fecha de Nacimiento", letravalor));
                cellRep1d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cellRep1d.HorizontalAlignment = Element.ALIGN_LEFT;
                cellRep1d.Colspan = 1;

                PdfPCell cellRep1e = new PdfPCell(new Phrase("  : " + sFecha, letravalor));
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

                PdfPCell cellRep1i = new PdfPCell(new Phrase("  : " + sCedula, letravalor));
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
                tsolIng4.AddCell(cellMiemba);
                Doc.Add(tsolIng4);

                ///* Accionistas
                ///            
                PdfPTable tsolAccionista = new PdfPTable(4);
                tsolAccionista.WidthPercentage = 100;
                tsolAccionista.TotalWidth = page.Width - 90;
                tsolAccionista.HorizontalAlignment = 0;
                float[] widthstsolAccionista = new float[] { .2f, .4f, .1f, .1f };
                tsolAccionista.SetWidths(widthstsolAccionista);

                PdfPCell cellAcc1 = new PdfPCell(new Phrase("No.Identificación", letravalor));
                cellAcc1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cellAcc1.HorizontalAlignment = Element.ALIGN_CENTER;
                tsolAccionista.AddCell(cellAcc1);

                PdfPCell cellAcc2 = new PdfPCell(new Phrase("Nombre o Razón Social", letravalor));
                cellAcc1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cellAcc1.HorizontalAlignment = Element.ALIGN_CENTER;
                tsolAccionista.AddCell(cellAcc2);

                PdfPCell cellAcc3 = new PdfPCell(new Phrase("Nacionalidad", letravalor));
                cellAcc3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cellAcc3.HorizontalAlignment = Element.ALIGN_CENTER;
                tsolAccionista.AddCell(cellAcc3);

                PdfPCell cellAcc4 = new PdfPCell(new Phrase("% de Accionistas", letravalor));
                cellAcc4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cellAcc4.HorizontalAlignment = Element.ALIGN_CENTER;
                tsolAccionista.AddCell(cellAcc4);


                for (int i = 0; i < grdAccionistas.Rows.Count; i++)
                {
                    if (((TextBox)grdAccionistas.Rows[i].FindControl("txtIdAccionistas")).Text.Trim() != "" && ((TextBox)grdAccionistas.Rows[i].FindControl("txtRazonSocial")).Text.Trim() != "" &&
                        ((TextBox)grdAccionistas.Rows[i].FindControl("txtNacionalidad")).Text.Trim() != "" && ((TextBox)grdAccionistas.Rows[i].FindControl("txtPorcentAccionistas")).Text.Trim() != "")
                    {

                        PdfPCell celAcc0 = new PdfPCell(new Phrase(((TextBox)grdAccionistas.Rows[i].FindControl("txtIdAccionistas")).Text, letravalor));
                        celAcc0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celAcc0.HorizontalAlignment = Element.ALIGN_LEFT;
                        tsolAccionista.AddCell(celAcc0);

                        PdfPCell celAcc1 = new PdfPCell(new Phrase(((TextBox)grdAccionistas.Rows[i].FindControl("txtRazonSocial")).Text, letravalor));
                        celAcc1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celAcc1.HorizontalAlignment = Element.ALIGN_LEFT;
                        tsolAccionista.AddCell(celAcc1);

                        PdfPCell celAcc2 = new PdfPCell(new Phrase(((TextBox)grdAccionistas.Rows[i].FindControl("txtNacionalidad")).Text, letravalor));
                        celAcc2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celAcc2.HorizontalAlignment = Element.ALIGN_LEFT;
                        tsolAccionista.AddCell(celAcc2);

                        PdfPCell celAcc3 = new PdfPCell(new Phrase(((TextBox)grdAccionistas.Rows[i].FindControl("txtPorcentAccionistas")).Text, letravalor));
                        celAcc3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celAcc3.HorizontalAlignment = Element.ALIGN_LEFT;
                        tsolAccionista.AddCell(celAcc3);

                    }
                }
                Doc.Add(tsolAccionista);

                //////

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
            tsolIng5h.AddCell(celDecAut2);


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
            tsolIng5h.AddCell(celDecAut6);

            PdfPCell celDecAut7 = new PdfPCell(new Phrase("* Declaro que las transacciones que realice en la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp
            + " tendrán fuente y origen lícito, no provendrán de fondo obtenidos de forma ilegal o ilícita, ni tampoco serán destinados a ninguna actividad de está"
            + " naturaleza o relacionada con la producción, consumo, comercialización de Sustancias Estupefacientes y Psicotrópicas o cualquier otra actividad"
            + " delictiva tipificada en la Ley o Leyes vigentes.\n\n", letravalor));
            celDecAut7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDecAut7.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celDecAut7.Colspan = 2;
            tsolIng5h.AddCell(celDecAut7);

            PdfPCell celDecAut8 = new PdfPCell(new Phrase("* Declaro ser conocedor(a) de las disposiciones de la Ley para reprimir el Lavado de Activos, autorizo"
            + " expresamente a la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " a realizar el análisis y verificaciones necesarias, así como a las"
            + " autoridades competentes en caso de llegar a determinar la existencia de operaciones y/o transacciones inusuales o injustificadas.  En virtud"
            + " de lo autorizado, renuncio a instaurar por este motivo cualquier tipo de acción civil, penal o administrativa en contra de la COOPERATIVA DE AHORRO Y CRÉDITO "
            + objUse.SNomEmp + "\n\n", letravalor));
            celDecAut8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDecAut8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celDecAut8.Colspan = 2;
            tsolIng5h.AddCell(celDecAut8);

            PdfPCell celDecAut9 = new PdfPCell(new Phrase("* Declaro que la información contenida en este formulario es verdadera, completa y proporciona la información de modo"
            + " confiable y actualizada. Además declaro que es mi obligación actualizar anualmente mis datos personales, así como el comunicar y documentar de manera inmediata"
            + " a la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + ", cualquier cambio en la información que hubiese proporcionado.\n\n", letravalor));
            celDecAut9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDecAut9.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celDecAut9.Colspan = 2;
            tsolIng5h.AddCell(celDecAut9);

            PdfPCell celDecAut10 = new PdfPCell(new Phrase("* Autorizo a la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " o al funcionario (s) que la Cooperativa"
            + " designe para que se pueda comprobar la información proporcionada y para que consulte las veces que sean necesarias en los Buros de Créditos y/o Central de Riesgo, para que puedan conocer acerca de mi"
            + " desempeño como deudor y/o garante, mi capacidad de pago o para valorar el riesgo futuro.\n\n", letravalor));
            celDecAut10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDecAut10.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celDecAut10.Colspan = 2;
            tsolIng5h.AddCell(celDecAut10);

            PdfPCell celDecAut11 = new PdfPCell(new Phrase("* Solicito que el valor del cupo para realizar transacciones en las plataformas digitales de la COOPERATIVA DE AHORRO Y CRÉDITO CREA Ltda. sea de acuerdo con los siguientes montos."
            + "En caso de requerir un monto mayor de transacciones me comprometo acudir a la Cooperativa CREA para solicitar y suscribir el contrato de aumento de cupo transaccional correspondiente.\n\n", letravalor));
            celDecAut11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDecAut11.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celDecAut11.Colspan = 2;
            tsolIng5h.AddCell(celDecAut11);

            //----
            Font letraCuadro = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.BOLD);
            PdfPTable tab1 = new PdfPTable(4);
            tab1.WidthPercentage = 100;
            tab1.TotalWidth = page.Width - 90;
            tab1.HorizontalAlignment = 0;
            float[] widthstab1 = new float[] { .3f, .1f, .3f, .1f };
            tab1.SetWidths(widthstab1);

            PdfPCell celT1 = new PdfPCell(new Phrase("TIPO DE TRANSFERENCIA", letraCuadro));
            celT1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT1.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT1.HorizontalAlignment = Element.ALIGN_CENTER;
            celT1.Colspan = 2;
            tab1.AddCell(celT1);

            PdfPCell celT2 = new PdfPCell(new Phrase("TIPO DE PERSONA LÍMITE", letraCuadro));
            celT2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT2.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT2.HorizontalAlignment = Element.ALIGN_CENTER;
            celT2.Colspan = 2;
            tab1.AddCell(celT2);
            //----

            //----
            PdfPCell celT3 = new PdfPCell(new Phrase("TRANSFERENCIAS INTERNAS", letravalor));
            celT3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT3.HorizontalAlignment = Element.ALIGN_CENTER;
            celT3.Colspan = 2;
            celT3.Rowspan = 2;
            tab1.AddCell(celT3);
            //---

            //---
            PdfPCell celT4 = new PdfPCell(new Phrase("NATURAL", letravalor));
            celT4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tab1.AddCell(celT4);

            PdfPCell celT5 = new PdfPCell(new Phrase("100000", letravalor));
            celT5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT5.HorizontalAlignment = Element.ALIGN_RIGHT;
            tab1.AddCell(celT5);

            PdfPCell celT6 = new PdfPCell(new Phrase("JURÍDICAS", letravalor));
            celT6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tab1.AddCell(celT6);

            PdfPCell celT7 = new PdfPCell(new Phrase("100000", letravalor));
            celT7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT7.HorizontalAlignment = Element.ALIGN_RIGHT;
            tab1.AddCell(celT7);
            //---

            //---
            PdfPCell celT8 = new PdfPCell(new Phrase("TRANSFERENCIAS EXTERNAS", letravalor));
            celT8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT8.HorizontalAlignment = Element.ALIGN_CENTER;
            celT8.Colspan = 2;
            celT8.Rowspan = 2;
            tab1.AddCell(celT8);
            //----

            //----
            PdfPCell celT9 = new PdfPCell(new Phrase("NATURAL", letravalor));
            celT9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT9.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tab1.AddCell(celT9);

            PdfPCell celT10 = new PdfPCell(new Phrase("5000", letravalor));
            celT10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT10.HorizontalAlignment = Element.ALIGN_RIGHT;
            tab1.AddCell(celT10);

            PdfPCell celT11 = new PdfPCell(new Phrase("JURÍDICAS", letravalor));
            celT11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT11.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tab1.AddCell(celT11);

            PdfPCell celT12 = new PdfPCell(new Phrase("5000", letravalor));
            celT12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT12.HorizontalAlignment = Element.ALIGN_RIGHT;
            tab1.AddCell(celT12);

            PdfPCell celTT1 = new PdfPCell(tab1);
            celTT1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celTT1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celTT1.Colspan = 2;
            celTT1.Padding = 2;
            tsolIng5h.AddCell(celTT1);
            //----

            //----
            PdfPTable tab2 = new PdfPTable(2);
            tab2.WidthPercentage = 100;
            tab2.TotalWidth = page.Width - 90;
            tab2.HorizontalAlignment = 0;
            float[] widthstab2 = new float[] { .3f, .3f, };
            tab2.SetWidths(widthstab2);
            tab2.SpacingBefore = 10;
            //----

            //----
            PdfPCell celT13 = new PdfPCell(new Phrase("DESCRIPCIÓN", letraCuadro));
            celT13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT13.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT13.HorizontalAlignment = Element.ALIGN_CENTER;
            tab2.AddCell(celT13);

            PdfPCell celT14 = new PdfPCell(new Phrase("MONTO ASIGNADO", letraCuadro));
            celT14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT14.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT14.HorizontalAlignment = Element.ALIGN_CENTER;
            tab2.AddCell(celT14);
            //----

            //----
            PdfPCell celT15 = new PdfPCell(new Phrase("Retiro de fondos ATM", letravalor));
            celT15.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT15.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tab2.AddCell(celT15);

            PdfPCell celT16 = new PdfPCell(new Phrase("600", letravalor));
            celT16.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT16.HorizontalAlignment = Element.ALIGN_RIGHT;
            tab2.AddCell(celT16);
            //----

            //----
            PdfPCell celT17 = new PdfPCell(new Phrase("Retiro Smart ATM", letravalor));
            celT17.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT17.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tab2.AddCell(celT17);

            PdfPCell celT18 = new PdfPCell(new Phrase("600", letravalor));
            celT18.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT18.HorizontalAlignment = Element.ALIGN_RIGHT;
            tab2.AddCell(celT18);
            //----

            //----
            PdfPCell celT19 = new PdfPCell(new Phrase("Retiro del fondos ATMS de otros bancos y cooperativas del Ecuador.", letravalor));
            celT19.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT19.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tab2.AddCell(celT19);

            PdfPCell celT20 = new PdfPCell(new Phrase("600", letravalor));
            celT20.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT20.HorizontalAlignment = Element.ALIGN_RIGHT;
            tab2.AddCell(celT20);
            //----

            //----
            PdfPCell celT21 = new PdfPCell(new Phrase("Retiro del fondos ATMS de otros bancos del exterior.", letravalor));
            celT21.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT21.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tab2.AddCell(celT21);

            PdfPCell celT22 = new PdfPCell(new Phrase("1000", letravalor));
            celT22.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT22.HorizontalAlignment = Element.ALIGN_RIGHT;
            tab2.AddCell(celT22);
            //----

            //----
            PdfPCell celT23 = new PdfPCell(new Phrase("Retiro Smart Ventanilla.", letravalor));
            celT23.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT23.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tab2.AddCell(celT23);

            PdfPCell celT24 = new PdfPCell(new Phrase("5000", letravalor));
            celT24.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT24.HorizontalAlignment = Element.ALIGN_RIGHT;
            tab2.AddCell(celT24);
            //----

            //----
            PdfPCell celT25 = new PdfPCell(new Phrase("Orden de Retiro con papeleta.", letravalor));
            celT25.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT25.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tab2.AddCell(celT25);

            PdfPCell celT26 = new PdfPCell(new Phrase("5000", letravalor));
            celT26.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celT26.HorizontalAlignment = Element.ALIGN_RIGHT;
            tab2.AddCell(celT26);
            //----

            //----
            PdfPCell celTT2 = new PdfPCell(tab2);
            celTT2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celTT2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celTT2.Colspan = 2;
            celTT2.Padding = 2;
            tsolIng5h.AddCell(celTT2);

            //----
            if (txtTipoPersona1.Text.Trim().Equals("1"))
            {
                //---TARJETA DE DEBITO
                PdfPCell celTD1 = new PdfPCell(new Phrase("Solicitud Tarjeta", letraTitulos));
                celTD1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celTD1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celTD1.Colspan = 2;
                tsolIng5h.AddCell(celTD1);

                PdfPCell celTD2 = new PdfPCell(new Phrase("Autorizo a la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + ", Realizar la solicitud de la tarjeta de débito VISA y el débito automático de $4,37 por el costo de la emisión del plástico.", letravalor));
                celTD2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celTD2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celTD2.Colspan = 2;
                tsolIng5h.AddCell(celTD2);

                string sSI = dtn.Tables[0].Rows[0]["sing_acepta_tarjeta"].ToString() == "S" ? "X" : "";
                string sNO = dtn.Tables[0].Rows[0]["sing_acepta_tarjeta"].ToString() == "N" ? "X" : "";

                PdfPCell celTD3 = new PdfPCell(new Phrase("                                                                           SI ( " + sSI + " )                       NO ( " + sNO + " ) \n\n", letravalor));
                celTD3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celTD3.HorizontalAlignment = Element.ALIGN_LEFT;
                celTD3.Colspan = 2;
                tsolIng5h.AddCell(celTD3);

                if (dtn.Tables[0].Rows[0]["sing_acepta_tarjeta"].ToString() == "N")
                {
                    PdfPCell celTD4 = new PdfPCell(new Phrase("Observación: " + dtn.Tables[0].Rows[0]["sing_motivo"].ToString() + " \n\n", letravalor));
                    celTD4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celTD4.HorizontalAlignment = Element.ALIGN_LEFT;
                    celTD4.Colspan = 2;
                    tsolIng5h.AddCell(celTD4);
                }
                //---
            }

            PdfPCell celDecAut111 = new PdfPCell(new Phrase("Eximo a la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " de toda responsabilidad inclusive frente a terceros si esta declaratoria fuese falsa"
            + " o errónea.\n\n", letravalor));
            celDecAut111.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDecAut111.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celDecAut111.Colspan = 2;
            tsolIng5h.AddCell(celDecAut111);

            PdfPCell celDecAut12 = new PdfPCell(new Phrase("He sido informado :  \n", letravalor));
            celDecAut12.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDecAut12.HorizontalAlignment = Element.ALIGN_LEFT;
            tsolIng5h.AddCell(celDecAut12);

            PdfPCell celDecAut13 = new PdfPCell(new Phrase("SI                       NO\n", letravalor));
            celDecAut13.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDecAut13.HorizontalAlignment = Element.ALIGN_LEFT;
            tsolIng5h.AddCell(celDecAut13);

            PdfPCell celDecAut14 = new PdfPCell(new Phrase("Sobre términos y condiciones ", letravalor));
            celDecAut14.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDecAut14.HorizontalAlignment = Element.ALIGN_LEFT;
            tsolIng5h.AddCell(celDecAut14);

            PdfPCell celDecAut15 = new PdfPCell(new Phrase("(   )                      (   )", letravalor));
            celDecAut15.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDecAut15.HorizontalAlignment = Element.ALIGN_LEFT;
            tsolIng5h.AddCell(celDecAut15);

            PdfPCell celDecAut16 = new PdfPCell(new Phrase("Sobre el proceso de quejas y sugerencias\n\n", letravalor));
            celDecAut16.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDecAut16.HorizontalAlignment = Element.ALIGN_LEFT;
            tsolIng5h.AddCell(celDecAut16);

            PdfPCell celDecAut17 = new PdfPCell(new Phrase("(   )                      (   )\n\n", letravalor));
            celDecAut17.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDecAut17.HorizontalAlignment = Element.ALIGN_LEFT;
            tsolIng5h.AddCell(celDecAut17);

            PdfPCell celDecAutAdd17 = new PdfPCell(new Phrase("Declaro que conozco y he sido informado los costos de lo servicios financieros y no " +
                                                              "financieros de la cooperativa CREA, los cuales acepto y autorizo, ademas conozco que " +
                                                              "los referidos costos se encuentran disponibles en la página web de la entidad www.crea.fin.ec\n\n", letravalor));
            celDecAutAdd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celDecAutAdd17.Colspan = 2;
            celDecAutAdd17.HorizontalAlignment = Element.ALIGN_LEFT;
            tsolIng5h.AddCell(celDecAutAdd17);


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

            //tsolIng5h.AddCell(celDecAut2);
            //tsolIng5h.AddCell(celDecAut6);
            //tsolIng5h.AddCell(celDecAut7);
            //tsolIng5h.AddCell(celDecAut8);
            //tsolIng5h.AddCell(celDecAut9);
            //tsolIng5h.AddCell(celDecAut10);
            //tsolIng5h.AddCell(celDecAut11);
            //tsolIng5h.AddCell(celDecAut12);
            //tsolIng5h.AddCell(celDecAut13);
            //tsolIng5h.AddCell(celDecAut14);
            //tsolIng5h.AddCell(celDecAut15);
            //tsolIng5h.AddCell(celDecAut16);
            //tsolIng5h.AddCell(celDecAut17);
            //tsolIng5h.AddCell(celDecAutAdd17);

            Doc.Add(tsolIng5h);

            //Doc.NewPage();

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
                            if (dtfirmante.Tables[0].Rows.Count > 1)
                            {
                                PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________\n"
                                + "TITULAR :" + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                + "C.I.          : " + " " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n\n\n", letravalor));
                                celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celfirmasa.HorizontalAlignment = Element.ALIGN_LEFT;
                                celfirmasa.Colspan = 2;
                                tsolIng5i.AddCell(celfirmasa);
                            }
                            else
                            {
                                PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________\n"
                                + "TITULAR :" + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                + "C.I.          : " + " " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n\n\n", letravalor));
                                celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celfirmasa.HorizontalAlignment = Element.ALIGN_LEFT;
                                tsolIng5i.AddCell(celfirmasa);
                            }


                            if (dtfirmante.Tables[0].Rows.Count > 0)
                            {
                                if (dtfirmante.Tables[0].Rows.Count > 1)
                                {
                                    for (int i = 0; i < dtfirmante.Tables[0].Rows.Count; i++)
                                    {
                                        if (dtfirmante.Tables[0].Rows[i]["firm_principal"].ToString().Equals("ADICIONAL"))
                                        {
                                            PdfPCell celfirmasb = new PdfPCell(new Phrase("________________________________\n"
                                            + "TITULAR : " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                            + "RUC        : " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                            + "ADICIONAL: " + dtfirmante.Tables[0].Rows[i]["firm_apellido_pat"].ToString() + " "
                                                    + dtfirmante.Tables[0].Rows[i]["firm_apellido_mat"].ToString() + " "
                                                    + dtfirmante.Tables[0].Rows[i]["firm_nombres"].ToString() + "\n"
                                            + "C.I.          : " + dtfirmante.Tables[0].Rows[i]["firm_numero_id"].ToString() + "\n\n\n", letravalor));
                                            celfirmasb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                            celfirmasb.HorizontalAlignment = Element.ALIGN_LEFT;
                                            tsolIng5i.AddCell(celfirmasb);
                                        }
                                    }

                                }
                                else
                                {
                                    for (int i = 0; i < dtfirmante.Tables[0].Rows.Count; i++)
                                    {
                                        if (dtfirmante.Tables[0].Rows[i]["firm_principal"].ToString().Equals("ADICIONAL"))
                                        {
                                            PdfPCell celfirmasb = new PdfPCell(new Phrase("________________________________\n"
                                            + "TITULAR : " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                            + "RUC        : " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                            + "ADICIONAL: " + dtfirmante.Tables[0].Rows[i]["firm_apellido_pat"].ToString() + " "
                                                    + dtfirmante.Tables[0].Rows[i]["firm_apellido_mat"].ToString() + " "
                                                    + dtfirmante.Tables[0].Rows[i]["firm_nombres"].ToString() + "\n"
                                            + "C.I.          : " + dtfirmante.Tables[0].Rows[i]["firm_numero_id"].ToString() + "\n\n\n", letravalor));
                                            celfirmasb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                            celfirmasb.HorizontalAlignment = Element.ALIGN_LEFT;
                                            tsolIng5i.AddCell(celfirmasb);
                                        }
                                    }
                                }

                            }
                            else
                            {
                                OKMessageBox1.ShowMessage("Cuenta con Firmas Indistintas, Tiene que ingresar firmante adicional...  ", "Informacion");
                                return;
                            }

                        }
                        else
                        {
                            if (dtn.Tables[0].Rows[0]["COD_INTERDICTO"].ToString() == "1")
                            {
                                //***FIRMAS DEL TITULAR MAS INTERDICTO
                                PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________ \n\n"
                                + "TITULAR : " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                + "C.I.          : " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                + "CURADOR : " + dtn.Tables[0].Rows[0]["NOMBRES_APOD_INTERDICTO"].ToString() + "\n"
                                + "C.I.          : " + dtn.Tables[0].Rows[0]["CI_APOD_INTERDICTO"].ToString() + "\n\n\n", letravalor));
                                celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celfirmasa.HorizontalAlignment = Element.ALIGN_LEFT;
                                celfirmasa.Colspan = 2;
                                tsolIng5i.AddCell(celfirmasa);
                            }

                            if (dtn.Tables[0].Rows[0]["COD_APODERADO"].ToString() == "1")
                            {
                                //***FIRMAS DEL TITULAR MAS APODERADO
                                PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________ \n\n"
                                + "TITULAR : " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                + "C.I.          : " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                + "APODERADO : " + dtn.Tables[0].Rows[0]["NOMBRES_APOD_INTERDICTO"].ToString() + "\n"
                                + "C.I.          : " + dtn.Tables[0].Rows[0]["CI_APOD_INTERDICTO"].ToString() + "\n\n\n", letravalor));
                                celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celfirmasa.HorizontalAlignment = Element.ALIGN_LEFT;
                                celfirmasa.Colspan = 2;
                                tsolIng5i.AddCell(celfirmasa);
                            }

                            if (dtn.Tables[0].Rows[0]["COD_APODERADO"].ToString() == "0" && dtn.Tables[0].Rows[0]["COD_INTERDICTO"].ToString() == "0")
                            {
                                PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________ \n\n"
                                + "TITULAR :" + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                + "C.I.          : " + " " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n\n\n", letravalor));
                                celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celfirmasa.HorizontalAlignment = Element.ALIGN_LEFT;
                                celfirmasa.Colspan = 2;

                                tsolIng5i.AddCell(celfirmasa);
                            }

                        }
                    }
                    else
                    {
                        if (dtn.Tables[0].Rows[0]["COD_INTERDICTO"].ToString() == "1")
                        {
                            //***FIRMAS DEL TITULAR MAS INTERDICTO
                            PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________ \n\n"
                            + "TITULAR : " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                            + "C.I.          : " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                            + "CURADOR       : " + dtn.Tables[0].Rows[0]["NOMBRES_APOD_INTERDICTO"].ToString() + "\n"
                            + "C.I.          : " + dtn.Tables[0].Rows[0]["CI_APOD_INTERDICTO"].ToString() + "\n\n\n", letravalor));
                            celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celfirmasa.HorizontalAlignment = Element.ALIGN_LEFT;
                            celfirmasa.Colspan = 2;
                            tsolIng5i.AddCell(celfirmasa);
                        }

                        if (dtn.Tables[0].Rows[0]["COD_APODERADO"].ToString() == "1")
                        {
                            //***FIRMAS DEL TITULAR MAS APODERADO
                            PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________ \n\n"
                            + "TITULAR : " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                            + "C.I.          : " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                            + "APODERADO     : " + dtn.Tables[0].Rows[0]["NOMBRES_APOD_INTERDICTO"].ToString() + "\n"
                            + "C.I.          : " + dtn.Tables[0].Rows[0]["CI_APOD_INTERDICTO"].ToString() + "\n\n\n", letravalor));
                            celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celfirmasa.HorizontalAlignment = Element.ALIGN_LEFT;
                            celfirmasa.Colspan = 2;
                            tsolIng5i.AddCell(celfirmasa);
                        }

                        if (dtn.Tables[0].Rows[0]["COD_APODERADO"].ToString() == "0" && dtn.Tables[0].Rows[0]["COD_INTERDICTO"].ToString() == "0")
                        {
                            //***FIRMAS DEL REPRESENTANTE CUANDO EL SOCIO ES MENOS DE EDAD
                            PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________ \n\n"
                            + "TITULAR : " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                            + "C.I.          : " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                            + "R.L.          : " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_REPRES"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_REPRES"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES_REPRESENTANTE"].ToString() + "\n"
                            + "C.I.          : " + dtn.Tables[0].Rows[0]["SING_CEDULA_REPRESENTANTE"].ToString() + "\n\n\n", letravalor));
                            celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celfirmasa.HorizontalAlignment = Element.ALIGN_LEFT;
                            celfirmasa.Colspan = 2;
                            tsolIng5i.AddCell(celfirmasa);
                        }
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

                PdfPCell celfirmas0 = new PdfPCell(new Phrase("\n\n________________________________\n\n"
                + "TITULAR : " + dtj.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString() + "\n"
                + "RUC        : " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                + "R.L.         : " + dtj.Tables[0].Rows[0]["SING_APELLIDO_REPRES1"].ToString() + " " + dtj.Tables[0].Rows[0]["SING_NOMBRE_REPRES1"].ToString() + "\n"
                + "C.I.          : " + dtj.Tables[0].Rows[0]["SING_CEDULA_REP1"].ToString() + "\n\n\n", letravalor));
                celfirmas0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celfirmas0.HorizontalAlignment = Element.ALIGN_LEFT;
                tsolIng5i.AddCell(celfirmas0);

                if (dtj.Tables[0].Rows[0]["SING_CEDULA_REP2"].ToString().Trim().Length != 0)
                {
                    PdfPCell celfirmas01 = new PdfPCell(new Phrase("\n\n________________________________\n\n"
                    + "TITULAR : " + dtj.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString() + "\n"
                    + "RUC        : " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                    + "R.L.         : " + dtj.Tables[0].Rows[0]["SING_APELLIDO_REPRES2"].ToString() + " " + dtj.Tables[0].Rows[0]["SING_NOMBRE_REPRES2"].ToString() + "\n"
                    + "C.I.          : " + dtj.Tables[0].Rows[0]["SING_CEDULA_REP2"].ToString() + "  \n\n\n", letravalor));
                    celfirmas01.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celfirmas01.HorizontalAlignment = Element.ALIGN_LEFT;
                    tsolIng5i.AddCell(celfirmas01);
                }
                else
                {
                    PdfPCell celfirmas01 = new PdfPCell(new Phrase("  \n\n\n", letravalor));
                    celfirmas01.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celfirmas01.HorizontalAlignment = Element.ALIGN_LEFT;
                    tsolIng5i.AddCell(celfirmas01);
                }


                if (dtipc.Tables[0].Rows[0]["tipo_firm_codigo"].ToString().Equals("2") || dtipc.Tables[0].Rows[0]["tipo_firm_codigo"].ToString().Equals("1"))
                {

                    PdfPCell celfirmas1 = new PdfPCell(new Phrase("Tipo de Cuenta :     " + dtipc.Tables[0].Rows[0]["tipo_cuenta"].ToString() + "  \n\n\n\n\n", letravalor));
                    celfirmas1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celfirmas1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celfirmas1.Colspan = 2;
                    tsolIng5i.AddCell(celfirmas1);

                    if (dtfirmante.Tables[0].Rows.Count > 0)
                    {
                        if (dtfirmante.Tables[0].Rows.Count > 1)
                        {
                            for (int i = 0; i < dtfirmante.Tables[0].Rows.Count; i++)
                            {
                                if (dtfirmante.Tables[0].Rows[i]["firm_principal"].ToString().Equals("ADICIONAL"))
                                {
                                    PdfPCell celfirmasb = new PdfPCell(new Phrase("________________________________\n\n"
                                    + "TITULAR : " + dtj.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString() + "\n"
                                    + "RUC        : " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                    + "ADICIONAL: " + dtfirmante.Tables[0].Rows[i]["firm_apellido_pat"].ToString() + " "
                                          + dtfirmante.Tables[0].Rows[i]["firm_apellido_mat"].ToString() + " "
                                          + dtfirmante.Tables[0].Rows[i]["firm_nombres"].ToString() + "\n"
                                    + "C.I.          : " + dtfirmante.Tables[0].Rows[i]["firm_numero_id"].ToString() + "\n\n\n", letravalor));
                                    celfirmasb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    celfirmasb.HorizontalAlignment = Element.ALIGN_LEFT;
                                    tsolIng5i.AddCell(celfirmasb);
                                }
                            }

                        }
                        else
                        {
                            for (int i = 0; i < dtfirmante.Tables[0].Rows.Count; i++)
                            {
                                if (dtfirmante.Tables[0].Rows[i]["firm_principal"].ToString().Equals("ADICIONAL"))
                                {
                                    PdfPCell celfirmasb = new PdfPCell(new Phrase("________________________________\n\n"
                                    + "TITULAR : " + dtj.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString() + "\n"
                                    + "RUC        : " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                    + "ADICIONAL: " + dtfirmante.Tables[0].Rows[i]["firm_apellido_pat"].ToString() + " "
                                          + dtfirmante.Tables[0].Rows[i]["firm_apellido_mat"].ToString() + " "
                                          + dtfirmante.Tables[0].Rows[i]["firm_nombres"].ToString() + "\n"
                                    + "C.I.          : " + dtfirmante.Tables[0].Rows[i]["firm_numero_id"].ToString() + "\n\n\n", letravalor));
                                    celfirmasb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    celfirmasb.HorizontalAlignment = Element.ALIGN_LEFT;
                                    tsolIng5i.AddCell(celfirmasb);
                                }
                            }
                        }

                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Cuenta con Firmas Indistintas, Tiene que ingresar firmante adicional...  ", "Informacion");
                        return;
                    }

                }



                PdfPCell celFecSoli = new PdfPCell(new Phrase("Lugar y Fecha: " + sCiudad + ", " + Convert.ToDateTime(dt.Tables[0].Rows[0]["SING_FECSOLI"].ToString()).ToString("dd/MMMM/yyyy"), letravalor));
                celFecSoli.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celFecSoli.HorizontalAlignment = Element.ALIGN_LEFT;
                celFecSoli.Colspan = 2;
                tsolIng5i.AddCell(celFecSoli);

                //  tsolIng5i.AddCell(celfirmasa);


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

            DataSet dtCargoOf = ((new clsInformacion(objGen)).CargarDatosSql("select us.usu_nombres|| ' ' || us.usu_apellidos as nombre, us.usu_cargo cargo, us.codigo_cargo, ac.descripcion "
                                            + "from sifv_usuarios_sistema us, act_cargos ac "
                                            + "where us.codigo_usuario=" + dtSo.Tables[0].Rows[0]["codigo_usuario"].ToString() + " and ac.codigo_cargo=us.codigo_cargo", out sError));
            string sCargoOf = "";
            string sNombreUsr = "";

            if (dtCargoOf.Tables[0].Rows.Count != 0)
            {
                sCargoOf = dtCargoOf.Tables[0].Rows[0]["descripcion"].ToString();
                sNombreUsr = dtCargoOf.Tables[0].Rows[0]["nombre"].ToString();
            }


            PdfPCell celUsoCoop = new PdfPCell(new Phrase("Declaro que se ha revisado la razonabilidad de la información proporcionada por la persona"
            + " natural y que he verificado la documentación e información ortorgada.\n\n\n\n\n", letravalor));
            celUsoCoop.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celUsoCoop.HorizontalAlignment = Element.ALIGN_LEFT;
            celUsoCoop.Colspan = 2;

            PdfPTable tfrmasUsr = new PdfPTable(2);
            tfrmasUsr.WidthPercentage = 100;
            tfrmasUsr.HorizontalAlignment = 0;
            float[] widthstfrmasUsr = new float[] { .4f, .4f };
            tfrmasUsr.SetWidths(widthstfrmasUsr);

            PdfPCell celdFirUsr2 = new PdfPCell(new Phrase("     -------------------------------------------------\n"
            + "Nombre   :  " + sNombreUsr + "\n"
            + "Cargo      :  " + sCargoOf, letravalor));
            celdFirUsr2.HorizontalAlignment = Element.ALIGN_LEFT;
            celdFirUsr2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tfrmasUsr.AddCell(celdFirUsr2);

            PdfPCell celdFirUsr3 = new PdfPCell(new Phrase("     -------------------------------------------------\n"
            + "Nombre   :  " + dtJefeAge.Tables[0].Rows[0]["Nombre"].ToString() + "\n"
            + "Cargo      :  " + dtJefeAge.Tables[0].Rows[0]["cargo"].ToString() + "\n\n\n\n", letravalor));
            celdFirUsr3.HorizontalAlignment = Element.ALIGN_LEFT;
            celdFirUsr3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tfrmasUsr.AddCell(celdFirUsr3);

            PdfPCell celUsoCoop2 = new PdfPCell(new Phrase("Fecha Impresión: " + DateTime.Now.ToString("dddd, dd MMMM/yyyy HH:mm:ss zzz "), letravalor));
            celUsoCoop2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celUsoCoop2.HorizontalAlignment = Element.ALIGN_LEFT;
            celUsoCoop2.Colspan = 2;
            tfrmasUsr.AddCell(celUsoCoop2);

            tsolIng5j.AddCell(celUsoCoop);

            Doc.Add(tsolIng5j);
            Doc.Add(tfrmasUsr);


            if (txtTipoPersona1.Text == "1")
            {
                Doc.NewPage(); // Nueva Pagina
                #region Certificacion Residencia Fiscal Persona Natural
                try
                {
                    Font LetTitulo = FontFactory.GetFont(FontFactory.TIMES, 15, Font.BOLDITALIC, BaseColor.BLACK);
                    Font LetTitulopeq = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);

                    PdfPTable tTitCuadro1 = new PdfPTable(1);
                    tTitCuadro1.WidthPercentage = 100;
                    //tTitCuadro.TotalWidth = page.Width - 80;
                    tTitCuadro1.HorizontalAlignment = 0;
                    float[] widthstTitCuadro1 = new float[] { .5f };
                    tTitCuadro1.SetWidths(widthstTitCuadro1);
                    tTitCuadro1.SpacingBefore = 10f;
                    tTitCuadro1.SpacingAfter = 10f;

                    PdfPTable tTit2 = new PdfPTable(2);
                    tTit2.WidthPercentage = 100;
                    tTit2.TotalWidth = page.Width - 90;
                    tTit2.HorizontalAlignment = 0;
                    float[] widthsTit2 = new float[] { .5f, .2f };
                    tTit2.SetWidths(widthsTit2);


                    //PdfPCell celdT1 = new PdfPCell(new Phrase("\nCOORDINACIÓN DE TALENTO HUMANO\n\n", LetTitulopeq));
                    //celdT1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    //celdT1.HorizontalAlignment = Element.ALIGN_CENTER;
                    //celdT1.UseVariableBorders = true;
                    //celdT1.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                    //celdT1.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                    //tTit1.AddCell(celdT1);

                    //PdfPCell celdT2 = new PdfPCell(new Phrase("\nCÓDIGO CTH-SR05-001\n\n", LetTitulopeq));
                    //celdT2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    //celdT2.HorizontalAlignment = Element.ALIGN_LEFT;
                    //celdT2.UseVariableBorders = true;
                    //celdT2.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                    //celdT2.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                    //tTit1.AddCell(celdT2);

                    //PdfPCell celdT3 = new PdfPCell(new Phrase("\nFORMULARIO DE SOLICITUD DE VACACIONES", LetTitulopeq));
                    //celdT3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    //celdT3.HorizontalAlignment = Element.ALIGN_CENTER;
                    //celdT3.UseVariableBorders = true;
                    //celdT3.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                    //celdT3.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                    //tTit1.AddCell(celdT3);

                    //PdfPCell celdT4 = new PdfPCell(new Phrase("\nFECHA ELAB: " + System.DateTime.Now.ToString("dd/MM/yyyy"), LetTitulopeq));
                    //celdT4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    //celdT4.HorizontalAlignment = Element.ALIGN_LEFT;
                    //celdT4.UseVariableBorders = true;
                    //celdT4.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                    //celdT4.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                    //tTit1.AddCell(celdT4);

                    //PdfPCell celda1 = new PdfPCell((tTit1));
                    //celda1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    //celda1.HorizontalAlignment = Element.ALIGN_RIGHT;
                    //celda1.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                    ////tTitCuadro.AddCell(celda1);

                    iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\logoRFiscalNat.png");
                    imagen.BorderWidth = 0;
                    imagen.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                    imagen.UseVariableBorders = true;
                    imagen.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    float percentage = 0.0f;
                    percentage = 100 / imagen.Width;
                    imagen.ScalePercent(percentage * 100);
                    imagen.ScaleAbsolute(500, 70);
                    //imagen.ScaleAbsolute(90, 50);

                    PdfPCell celdaImg = new PdfPCell((imagen));
                    celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
                    celdaImg.UseVariableBorders = true;
                    celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                    celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                    celdaImg.PaddingTop = 0f;
                    celdaImg.PaddingBottom = 0f;
                    celdaImg.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    celdaImg.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    tTitCuadro1.AddCell(celdaImg);

                    //tTitCuadro.AddCell(celda1);

                    Doc.Add(tTitCuadro1);
                }
                catch (Exception ex)
                {
                    /*OKMessageBox1.ShowMessage("" + ex, "Exception : TITULO");
                    return;*/

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TITULO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TITULO");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }
                //************************FIN TITULO***************


                //**********************NOTA INCIO***************************
                try
                {
                    Font TipoLetra = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLDITALIC, BaseColor.BLACK);
                    Font TipoLetra1 = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL, BaseColor.BLACK);

                    PdfPTable tNotaIni = new PdfPTable(1);
                    tNotaIni.WidthPercentage = 100;
                    tNotaIni.TotalWidth = page.Width - 90;
                    tNotaIni.HorizontalAlignment = 0;
                    float[] widthsNotaIni = new float[] { .1f, };
                    tNotaIni.SetWidths(widthsNotaIni);

                    PdfPCell celd1 = new PdfPCell(new Phrase("Conforme a las regulaciones del Estándar Común de Reportes (CRS por sus siglas en inglés) en el marco de la Organización para la " +
                                                             "Cooperación y Desarrollo Económico, lo establecido en la Disposición General primera de la Ley Orgánica para la Reactivación de la "
                                                             + "Economía, Fortalecimiento de la Dolarización y Modernización de la Gestión, publicada en el Suplemento del Registro Oficial No. 150 "
                                                             + "de 29 de diciembre de 2017 y según lo señalado en la Resolución NAC_DGERCGC19-00000003 del Servicio de Rentas Internas, publicada "
                                                             + "en el Suplemento del Registro Oficial No. 428 de 14 de febrero de 2019, se ha dispuesto la obligación de reportar información específica "
                                                             + "sobre la residencia fiscal de una cuenta.", TipoLetra));
                    celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celd1.UseVariableBorders = true;
                    celd1.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                    celd1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    tNotaIni.AddCell(celd1);

                    PdfPCell cResFi = new PdfPCell(new Phrase("Con el objeto de dar cumplimiento con la normativa expuesta, se ha implementado el presente formulario de auto- certificación a fin de que  " +
                                                             "los datos registrados en el mismo sean transmitidos al Servicio de Rentas Internas que a su vez podrá enviar esta información a las autoridades "
                                                             + "fiscales de otras jurisdicciones en virtud de acuerdos intergubernamentales para intercambiar información de cuentas financieras.", TipoLetra1));
                    cResFi.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cResFi.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    cResFi.UseVariableBorders = true;
                    cResFi.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    cResFi.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    tNotaIni.AddCell(cResFi);

                    PdfPCell cResFi1 = new PdfPCell(new Phrase("Por favor lea estas instrucciones antes de llenar el formulario. \n\n"
                                                             + "¿Quién debe llenar este formulario?\n", TipoLetra));
                    cResFi1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cResFi1.HorizontalAlignment = Element.ALIGN_LEFT;
                    cResFi1.UseVariableBorders = true;
                    cResFi1.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    cResFi1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    tNotaIni.AddCell(cResFi1);

                    PdfPCell cResFi2 = new PdfPCell(new Phrase("• La persona natural que sea titular de una o varias cuentas. \n"
                                                           + "• En caso de poseer cuentas conjuntas o a nombre de varias personas, cada titular debe firmar este Formulario de Auto- certificación. \n"
                                                           + "• No llene este formulario si usted representa a una sociedad o empresa, en su lugar, debe presentar un Formulario de Auto-certificación de Residencia Fiscal para SOCIEDADES.", TipoLetra1));
                    cResFi2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cResFi2.HorizontalAlignment = Element.ALIGN_LEFT;
                    cResFi2.UseVariableBorders = true;
                    cResFi2.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    cResFi2.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    tNotaIni.AddCell(cResFi2);

                    PdfPCell cResFi3 = new PdfPCell(new Phrase("Puede encontrar más información, incluida una lista de jurisdicciones que han firmado acuerdo para intercambiar información "
                                       + "automáticamente, junto con los detalles de la información solicitada en el portal de la OECD en   la sección “Automatic Exchange of "
                                       + "Information”: http://www.oecd.org/tax/automatic-exchange/.", TipoLetra1));
                    cResFi3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cResFi3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    cResFi3.UseVariableBorders = true;
                    cResFi3.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    cResFi3.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    tNotaIni.AddCell(cResFi3);

                    Doc.Add(tNotaIni);
                }
                catch (Exception ex)
                {
                    /*OKMessageBox1.ShowMessage("" + ex, "Exception : NOTA INICIAL");
                    return;*/

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : NOTA INICIAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : NOTA INICIAL");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }
                //**********************FIN NOTA INCIO***************************


                //*********************INFORMACIÓN BÁSICA********************
                try
                {
                    Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                    Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                    Font TipoLetraBold = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraSubPeq = FontFactory.GetFont(FontFactory.TIMES, 6, Font.BOLD, BaseColor.BLACK);

                    PdfPTable tInfoBasica = new PdfPTable(4);
                    tInfoBasica.WidthPercentage = 100;
                    tInfoBasica.TotalWidth = page.Width - 90;
                    tInfoBasica.HorizontalAlignment = 0;
                    float[] widthsInfoBasica = new float[] { .3f, .3f, .3f, .3f };
                    tInfoBasica.SetWidths(widthsInfoBasica);

                    PdfPCell celd1 = new PdfPCell(new Phrase("A. IDENTIFICACIÓN DEL CUENTAHABIENTE", TipoLetraTitulo));
                    celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1.BackgroundColor = new BaseColor(4, 93, 181);
                    celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd1.Colspan = 4;
                    tInfoBasica.AddCell(celd1);

                    //----------------------------------

                    PdfPCell celd2 = new PdfPCell(new Phrase("Nombre de la persona : ", TipoLetraSubPeq));
                    celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd2.UseVariableBorders = true;
                    celd2.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    celd2.Colspan = 4;
                    tInfoBasica.AddCell(celd2);

                    PdfPCell celd3 = new PdfPCell(new Phrase(dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString(), TipoLetraBold));
                    celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd3.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd3.Colspan = 2;
                    tInfoBasica.AddCell(celd3);

                    PdfPCell celdNC1 = new PdfPCell(new Phrase(dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString(), TipoLetraSubTitulo));
                    celdNC1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celdNC1.HorizontalAlignment = Element.ALIGN_CENTER;
                    celdNC1.Colspan = 2;
                    tInfoBasica.AddCell(celdNC1);

                    PdfPCell celdNC2 = new PdfPCell(new Phrase("Fecha de Nacimiento", TipoLetraSubPeq));
                    celdNC2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celdNC2.HorizontalAlignment = Element.ALIGN_CENTER;
                    celdNC2.Colspan = 4;
                    tInfoBasica.AddCell(celdNC2);

                    PdfPCell celdNC3 = new PdfPCell(new Phrase(Convert.ToDateTime(dtn.Tables[0].Rows[0]["SING_FECNACI"].ToString()).ToLongDateString(), TipoLetraBold));
                    celdNC3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celdNC3.HorizontalAlignment = Element.ALIGN_CENTER;
                    celdNC3.UseVariableBorders = true;
                    celdNC3.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    celdNC3.Colspan = 4;
                    tInfoBasica.AddCell(celdNC3);

                    //--------------------------------

                    PdfPCell celd4 = new PdfPCell(new Phrase(txtCallePrinc.Text + " " + txtNumCasa.Text + " " + txtCalleSec.Text, TipoLetraBold));
                    celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd4.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd4.Colspan = 4;
                    tInfoBasica.AddCell(celd4);

                    PdfPCell celd4a = new PdfPCell(new Phrase("Dirección permanente de residencia (calle, número, piso, departamento)", TipoLetraSubPeq));
                    celd4a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd4a.UseVariableBorders = true;
                    celd4a.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    celd4a.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd4a.UseVariableBorders = true;
                    celd4a.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    celd4a.Colspan = 4;
                    tInfoBasica.AddCell(celd4a);


                    PdfPCell celd5 = new PdfPCell(new Phrase("Referencia : " + txtSector.Text, TipoLetraBold));
                    celd5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd5.Colspan = 4;
                    tInfoBasica.AddCell(celd5);

                    string sProvincia = dtn.Tables[0].Rows[0]["PROVINCIADOM"].ToString();
                    string sCanton = dtn.Tables[0].Rows[0]["CANTONDOM"].ToString();
                    string sPais = dtn.Tables[0].Rows[0]["PAISDOM"].ToString(); ;

                    //string sPaisProvinciaCiudad = dtn.Tables[0].Rows[0]["PAIS"].ToString();

                    //if (sPaisProvinciaCiudad.Length==8)
                    //{ 
                    //char[] delimiterChars = { '-' };
                    //string[] words = sPaisProvinciaCiudad.Split(delimiterChars);


                    //sPais = words[0];
                    //if (words[1].Length == 0)
                    //{
                    //    sProvincia = "";
                    //}
                    //else
                    //{
                    //    sProvincia = words[1];
                    //}
                    //if (words[2].Length == 0)
                    //{
                    //    sCanton = "";
                    //}
                    //else
                    //{
                    //    sCanton = words[2];
                    //}
                    //}else
                    //{
                    //    sProvincia = dtn.Tables[0].Rows[0]["PAIS"].ToString();
                    //    sCanton = "";
                    //    sCanton = "";
                    //}

                    PdfPCell celd14 = new PdfPCell(new Phrase(sCanton + "\nCIUDAD", TipoLetraBold));
                    celd14.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd14);

                    PdfPCell celd15 = new PdfPCell(new Phrase(sProvincia + "\nPROVINCIA", TipoLetraBold));
                    celd15.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd15.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd15);

                    PdfPCell celd16 = new PdfPCell(new Phrase(dtn.Tables[0].Rows[0]["CODIGO_POSTAL"].ToString() + "\nCÓDIGO POSTAL", TipoLetraBold));
                    celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd16);

                    PdfPCell celd17 = new PdfPCell(new Phrase(sPais + "\nPAÍS", TipoLetraBold));
                    celd17.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd17.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd17);

                    Doc.Add(tInfoBasica);
                }
                catch (Exception ex)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACIÓN CUENTAHABIENTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACIÓN CUENTAHABIENTE");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }

                try
                {
                    Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                    Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                    Font TipoLetraBold = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);

                    PdfPTable tCondiCred = new PdfPTable(4);
                    tCondiCred.WidthPercentage = 100;
                    tCondiCred.TotalWidth = page.Width - 90;
                    tCondiCred.HorizontalAlignment = 0;
                    float[] widthsCondiCred = new float[] { .3f, .3f, .3f, .3f };
                    tCondiCred.SetWidths(widthsCondiCred);

                    PdfPCell celd0 = new PdfPCell(new Phrase("B. RESIDENCIA FISCAL DEL CUENTAHABIENTE ", TipoLetraTitulo));
                    celd0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd0.BackgroundColor = new BaseColor(4, 93, 181);
                    celd0.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd0.Colspan = 4;
                    tCondiCred.AddCell(celd0);

                    PdfPCell celd1 = new PdfPCell(new Phrase("1) ¿Es una persona estadounidense para fines fiscales? ", TipoLetraSubTitulo));
                    celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd1.Colspan = 3;
                    tCondiCred.AddCell(celd1);

                    if (ddlPersonaEEUU.SelectedValue == "S")
                    {
                        PdfPCell celd2 = new PdfPCell(new Phrase(" SI [ X ]    NO [  ] ", TipoLetraBold));
                        celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCondiCred.AddCell(celd2);

                        PdfPCell celd2a = new PdfPCell(new Phrase("Si respondió SÍ, indique su número de identificación del contribuyente de Estados Unidos: ", TipoLetraSubTitulo));
                        celd2a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd2a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd2a.Colspan = 3;
                        tCondiCred.AddCell(celd2a);

                        PdfPCell celd2b = new PdfPCell(new Phrase(txtIdPersEEUU.Text, TipoLetraBold));
                        celd2b.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd2b.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd2b.Colspan = 1;
                        tCondiCred.AddCell(celd2b);

                    }
                    else
                    {
                        PdfPCell celd2 = new PdfPCell(new Phrase(" SI [  ]    NO [ X ] ", TipoLetraBold));
                        celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCondiCred.AddCell(celd2);
                    }


                    PdfPCell celd2c = new PdfPCell(new Phrase("2) ¿Es residente de cualquier otro país distinto de Estados Unidos para fines fiscales?  ", TipoLetraSubTitulo));
                    celd2c.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd2c.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd2c.Colspan = 3;
                    tCondiCred.AddCell(celd2c);

                    if (ddlResideEEUU.SelectedValue == "S")
                    {
                        PdfPCell celd3 = new PdfPCell(new Phrase(" SI [ X ]    NO [  ] ", TipoLetraBold));
                        celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCondiCred.AddCell(celd3);

                        for (int i = 0; i < grdResidFiscal.Rows.Count; i++)
                        {
                            if (((TextBox)grdResidFiscal.Rows[i].FindControl("txtPais")).Text.Trim() != "" && ((TextBox)grdResidFiscal.Rows[i].FindControl("txtidentificacion")).Text.Trim() != "")
                            {

                                PdfPCell celd4 = new PdfPCell(new Phrase(" Pais : " + ((TextBox)grdResidFiscal.Rows[i].FindControl("txtPais")).Text, TipoLetraBold));
                                celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                                celd4.Colspan = 2;
                                tCondiCred.AddCell(celd4);

                                PdfPCell celd5 = new PdfPCell(new Phrase(" Nro. Identificacion Fiscal : " + ((TextBox)grdResidFiscal.Rows[i].FindControl("txtidentificacion")).Text, TipoLetraBold));
                                celd5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                                celd5.Colspan = 2;
                                tCondiCred.AddCell(celd5);
                            }
                        }

                    }
                    else
                    {
                        PdfPCell celd3 = new PdfPCell(new Phrase(" SI [  ]    NO [ X ] ", TipoLetraBold));
                        celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCondiCred.AddCell(celd3);
                    }

                    Doc.Add(tCondiCred);
                }
                catch (Exception ex)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RESIDENCIA FISCAL CUENTAHABIENTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RESIDENCIA FISCAL CUENTAHABIENTE");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }

                ///*CERTIFICACION Y COMPROMISO

                try
                {
                    Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                    Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                    Font TipoLetraBold = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraSubPeq = FontFactory.GetFont(FontFactory.TIMES, 6, Font.NORMAL, BaseColor.BLACK);

                    PdfPTable tCertComp = new PdfPTable(4);
                    tCertComp.WidthPercentage = 100;
                    tCertComp.TotalWidth = page.Width - 90;
                    tCertComp.HorizontalAlignment = 0;
                    float[] widthstCertComp = new float[] { .3f, .3f, .3f, .3f };
                    tCertComp.SetWidths(widthstCertComp);

                    PdfPCell celd1 = new PdfPCell(new Phrase("C. CERTIFICACIÓN Y COMPROMISO", TipoLetraTitulo));
                    celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1.BackgroundColor = new BaseColor(4, 93, 181);
                    celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd1.Colspan = 4;
                    tCertComp.AddCell(celd1);

                    //----------------------------------

                    PdfPCell celd2 = new PdfPCell(new Phrase("Por este medio certifico que la información proporcionada en este formulario es correcta y completa. \n"
                    + " • Autorizo a la COOPERATIVA DE AHORRO Y CRÉDITO CREA LTDA a proporcionar, directa o indirectamente, la información contenida en este formulario "
                    + "y/o una copia del mismo a cualquier autoridad fiscal pertinente o parte autorizada para auditar o realizar un control similar de la COOPERATIVA DE "
                    + "AHORRO Y CRÉDITO CREA LTDA para fines fiscales, así como a divulgar a tales autoridades fiscales o tal parte cualquier información adicional que pudiese "
                    + "poseer la COOPERATIVA DE AHORRO Y CRÉDITO CREA LTDA y que es pertinente para mi calificación para cualquier beneficio reclamado con base en esta certificación. \n\n"

                    + " • Acepto que la información contenida en este formulario y la información relacionada con mis cuentas en la COOPERATIVA DE AHORRO Y CRÉDITO CREA "
                    + "LTDA (incluso la información sobre los saldos de cuentas y pagos recibidos) se notifique a las autoridades fiscales pertinentes, y que estas autoridades "
                    + "proporcionen esta información a cualquier otro país enumerado en la lista anterior como a un país en el cual soy residente para fines fiscales.\n"

                    + " • Me comprometo a avisar inmediatamente a la COOPERATIVA DE AHORRO Y CRÉDITO CREA LTDA sobre cualquier cambio en las circunstancias que motive "
                    + "que la información contenida en este documento sea incorrecta y a proporcionar a la COOPERATIVA DE AHORRO Y CRÉDITO CREA LTDA un formulario "
                    + "actualizado y apropiado de Auto-certificación de Residencia Fiscal en un plazo de 30 días a partir de la fecha del cambio en las circunstancias.", TipoLetraSubPeq));
                    celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd2.Colspan = 4;
                    tCertComp.AddCell(celd2);

                    Doc.Add(tCertComp);
                }
                catch (Exception ex)
                {
                    /*OKMessageBox1.ShowMessage("" + ex, "Exception : INFORMACIÓN CUENTAHABIENTE");
                    return;*/

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACIÓN CUENTAHABIENTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACIÓN CUENTAHABIENTE");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }
                ///

                try
                {
                    Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                    Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 6, Font.BOLD, BaseColor.BLACK);

                    Font TipoLetraFinanEcoTit = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraFinanEcoNormal = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL, BaseColor.BLACK);

                    PdfPTable tInfoDeudor = new PdfPTable(4);
                    tInfoDeudor.WidthPercentage = 100;
                    tInfoDeudor.TotalWidth = page.Width - 90;
                    tInfoDeudor.HorizontalAlignment = 0;
                    float[] widthsInfoDeudor = new float[] { .3f, .3f, .3f, .3f };
                    tInfoDeudor.SetWidths(widthsInfoDeudor);

                    PdfPCell celd0 = new PdfPCell(new Phrase("3. FIRMAS DE RESPONSABILIDAD ", TipoLetraTitulo));
                    celd0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd0.BackgroundColor = new BaseColor(4, 93, 181);
                    celd0.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd0.Colspan = 4;
                    //tInfoDeudor.AddCell(celd0);

                    //----------------------------------------

                    PdfPCell celd1 = new PdfPCell(new Phrase("Firma\n\n\n\n\n", TipoLetraNormal));
                    celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd1.Colspan = 2;
                    tInfoDeudor.AddCell(celd1);

                    PdfPCell celd2 = new PdfPCell(new Phrase("Fecha\n\n"
                    + Convert.ToDateTime(dt.Tables[0].Rows[0]["SING_FECSOLI"].ToString()).ToString("yyyy/MM/dd"), TipoLetraSubTitulo));
                    celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd2.Colspan = 2;
                    tInfoDeudor.AddCell(celd2);


                    PdfPCell celd5 = new PdfPCell(new Phrase("Identificación", TipoLetraNormal));
                    celd5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd5.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd5.Colspan = 2;
                    tInfoDeudor.AddCell(celd5);

                    PdfPCell celd6 = new PdfPCell(new Phrase("(AAAA/MM/DD)", TipoLetraNormal));
                    celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd6.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd6.Colspan = 2;
                    tInfoDeudor.AddCell(celd6);

                    if (dtn.Tables[0].Rows[0]["COD_INTERDICTO"].ToString() == "1")
                    {
                        //***FIRMAS DEL TITULAR MAS INTERDICTO
                        PdfPCell celd7 = new PdfPCell(new Phrase(
                        "TITULAR : " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                        + "C.I.             : " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                        + "CURADOR : " + dtn.Tables[0].Rows[0]["NOMBRES_APOD_INTERDICTO"].ToString() + "\n"
                        + "C.I.             : " + dtn.Tables[0].Rows[0]["CI_APOD_INTERDICTO"].ToString()
                        + "\n                                                                    Nombre del firmante", TipoLetraNormal));
                        celd7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd7.Colspan = 2;
                        tInfoDeudor.AddCell(celd7);
                    }

                    if (dtn.Tables[0].Rows[0]["COD_APODERADO"].ToString() == "1")
                    {
                        //***FIRMAS DEL TITULAR MAS APODERADO
                        PdfPCell celd7 = new PdfPCell(new Phrase(
                        "TITULAR : " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                        + "C.I.             : " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                        + "APODERADO : " + dtn.Tables[0].Rows[0]["NOMBRES_APOD_INTERDICTO"].ToString() + "\n"
                        + "C.I.             : " + dtn.Tables[0].Rows[0]["CI_APOD_INTERDICTO"].ToString()
                        + "\n                                                                    Nombre del firmante", TipoLetraNormal));
                        celd7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd7.Colspan = 2;
                        tInfoDeudor.AddCell(celd7);
                    }

                    if (dtn.Tables[0].Rows[0]["COD_INTERDICTO"].ToString() == "0" && dtn.Tables[0].Rows[0]["COD_INTERDICTO"].ToString() == "0")
                    {

                        PdfPCell celd7 = new PdfPCell(new Phrase(
                        "TITULAR : " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString()
                        + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString()
                        + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                        + "C.I.             : " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString()
                        + "\n                                                                    Nombre del firmante", TipoLetraNormal));
                        celd7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd7.Colspan = 2;
                        tInfoDeudor.AddCell(celd7);
                    }

                    PdfPCell celd8 = new PdfPCell(new Phrase("Calidad en la que funge el firmante (si el formulario no es firmado por el propietario beneficiario)", TipoLetraNormal));
                    celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celd8.Colspan = 2;
                    tInfoDeudor.AddCell(celd8);

                    Doc.Add(tInfoDeudor);
                }
                catch (Exception ex)
                {
                    /*OKMessageBox1.ShowMessage("" + ex, "Exception : INFORMACIÓN DEUDOR");
                    return;*/

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACIÓN DEUDOR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACIÓN DEUDOR");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }
                #endregion
            }

            if (txtTipoPersona1.Text == "2" && dtj.Tables[0].Rows[0]["ES_FINANCIERA"].ToString().Trim() == "N")
            {
                Doc.NewPage(); // Nueva Pagina
                #region Certificacion Residencia Fiscal Persona Juridica No financiera
                try
                {
                    Font LetTitulo = FontFactory.GetFont(FontFactory.TIMES, 15, Font.BOLDITALIC, BaseColor.BLACK);
                    Font LetTitulopeq = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);

                    PdfPTable tTitCuadro1 = new PdfPTable(1);
                    tTitCuadro1.WidthPercentage = 100;
                    //tTitCuadro.TotalWidth = page.Width - 80;
                    tTitCuadro1.HorizontalAlignment = 0;
                    float[] widthstTitCuadro1 = new float[] { .5f };
                    tTitCuadro1.SetWidths(widthstTitCuadro1);
                    tTitCuadro1.SpacingBefore = 10f;
                    tTitCuadro1.SpacingAfter = 10f;

                    PdfPTable tTit2 = new PdfPTable(2);
                    tTit2.WidthPercentage = 100;
                    tTit2.TotalWidth = page.Width - 90;
                    tTit2.HorizontalAlignment = 0;
                    float[] widthsTit2 = new float[] { .5f, .2f };
                    tTit2.SetWidths(widthsTit2);


                    //PdfPCell celdT1 = new PdfPCell(new Phrase("\nCOORDINACIÓN DE TALENTO HUMANO\n\n", LetTitulopeq));
                    //celdT1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    //celdT1.HorizontalAlignment = Element.ALIGN_CENTER;
                    //celdT1.UseVariableBorders = true;
                    //celdT1.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                    //celdT1.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                    //tTit1.AddCell(celdT1);

                    //PdfPCell celdT2 = new PdfPCell(new Phrase("\nCÓDIGO CTH-SR05-001\n\n", LetTitulopeq));
                    //celdT2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    //celdT2.HorizontalAlignment = Element.ALIGN_LEFT;
                    //celdT2.UseVariableBorders = true;
                    //celdT2.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                    //celdT2.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                    //tTit1.AddCell(celdT2);

                    //PdfPCell celdT3 = new PdfPCell(new Phrase("\nFORMULARIO DE SOLICITUD DE VACACIONES", LetTitulopeq));
                    //celdT3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    //celdT3.HorizontalAlignment = Element.ALIGN_CENTER;
                    //celdT3.UseVariableBorders = true;
                    //celdT3.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                    //celdT3.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                    //tTit1.AddCell(celdT3);

                    //PdfPCell celdT4 = new PdfPCell(new Phrase("\nFECHA ELAB: " + System.DateTime.Now.ToString("dd/MM/yyyy"), LetTitulopeq));
                    //celdT4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    //celdT4.HorizontalAlignment = Element.ALIGN_LEFT;
                    //celdT4.UseVariableBorders = true;
                    //celdT4.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                    //celdT4.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                    //tTit1.AddCell(celdT4);

                    //PdfPCell celda1 = new PdfPCell((tTit1));
                    //celda1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    //celda1.HorizontalAlignment = Element.ALIGN_RIGHT;
                    //celda1.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                    ////tTitCuadro.AddCell(celda1);

                    iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\logoRFiscalSociedad.png");
                    imagen.BorderWidth = 0;
                    imagen.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                    imagen.UseVariableBorders = true;
                    imagen.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    float percentage = 0.0f;
                    percentage = 100 / imagen.Width;
                    imagen.ScalePercent(percentage * 100);
                    imagen.ScaleAbsolute(500, 70);
                    //imagen.ScaleAbsolute(90, 50);

                    PdfPCell celdaImg = new PdfPCell((imagen));
                    celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
                    celdaImg.UseVariableBorders = true;
                    celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                    celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                    celdaImg.PaddingTop = 0f;
                    celdaImg.PaddingBottom = 0f;
                    celdaImg.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    celdaImg.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    tTitCuadro1.AddCell(celdaImg);

                    //tTitCuadro.AddCell(celda1);

                    Doc.Add(tTitCuadro1);
                }
                catch (Exception ex)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TITULO 1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TITULO 1");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }
                //************************FIN TITULO***************


                //**********************NOTA INCIO***************************
                try
                {
                    Font TipoLetra = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLDITALIC, BaseColor.BLACK);
                    Font TipoLetra1 = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL, BaseColor.BLACK);

                    PdfPTable tNotaIni = new PdfPTable(1);
                    tNotaIni.WidthPercentage = 100;
                    tNotaIni.TotalWidth = page.Width - 90;
                    tNotaIni.HorizontalAlignment = 0;
                    float[] widthsNotaIni = new float[] { .1f, };
                    tNotaIni.SetWidths(widthsNotaIni);

                    PdfPCell celd1 = new PdfPCell(new Phrase("Conforme a las regulaciones del Estándar Común de Reportes (CRS por sus siglas en inglés) en el marco de la Organización para la " +
                                                             "Cooperación y Desarrollo Económico, lo establecido en la Disposición General primera de la Ley Orgánica para la Reactivación de la "
                                                             + "Economía, Fortalecimiento de la Dolarización y Modernización de la Gestión, publicada en el Suplemento del Registro Oficial No. 150 "
                                                             + "de 29 de diciembre de 2017 y según lo señalado en la Resolución NAC_DGERCGC19-00000003 del Servicio de Rentas Internas, publicada "
                                                             + "en el Suplemento del Registro Oficial No. 428 de 14 de febrero de 2019, se ha dispuesto la obligación de reportar información específica "
                                                             + "sobre la residencia fiscal de una cuenta.", TipoLetra));
                    celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celd1.UseVariableBorders = true;
                    celd1.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                    celd1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    tNotaIni.AddCell(celd1);

                    PdfPCell cResFi = new PdfPCell(new Phrase("Con el objeto de dar cumplimiento con la normativa expuesta, se ha implementado el presente formulario de auto- certificación a fin de que  " +
                                                             "los datos registrados en el mismo sean transmitidos al Servicio de Rentas Internas que a su vez podrá enviar esta información a las autoridades "
                                                             + "fiscales de otras jurisdicciones en virtud de acuerdos intergubernamentales para intercambiar información de cuentas financieras.", TipoLetra1));
                    cResFi.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cResFi.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    cResFi.UseVariableBorders = true;
                    cResFi.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    cResFi.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    tNotaIni.AddCell(cResFi);

                    PdfPCell cResFi1 = new PdfPCell(new Phrase("Por favor lea estas instrucciones antes de llenar el formulario. \n\n"
                                                             + "¿Quién debe llenar este formulario?\n", TipoLetra));
                    cResFi1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cResFi1.HorizontalAlignment = Element.ALIGN_LEFT;
                    cResFi1.UseVariableBorders = true;
                    cResFi1.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    cResFi1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    tNotaIni.AddCell(cResFi1);

                    PdfPCell cResFi2 = new PdfPCell(new Phrase("• El representante que posea una o más cuentas a nombre de una sociedad. En caso de poseer cuentas conjuntas o a nombre de varias sociedades debe "
                                                           + "firmar el presente Formulario de Auto-certificación, por cada sociedad.\n"
                                                           + "• No llene este formulario si usted es una persona natural, en su lugar, debe presente un Formulario de Auto- certificación de Residencia Fiscal para "
                                                           + "PERSONAS NATURALES.\n"
                                                           + "•	Si el titular de la cuenta es una entidad no financiera pasiva (en inglés, NFE) o una entidad de inversión ubicada en una jurisdicción no participante y "
                                                           + "administrada por otra institución financiera, utilice el Formulario de Auto- certificación de CRS para persona controlante.", TipoLetra1));
                    cResFi2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cResFi2.HorizontalAlignment = Element.ALIGN_LEFT;
                    cResFi2.UseVariableBorders = true;
                    cResFi2.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    cResFi2.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    tNotaIni.AddCell(cResFi2);

                    PdfPCell cResFi3 = new PdfPCell(new Phrase("Tenga en cuenta que este formulario de auto-certificación es solo a efectos de la CRS. El hecho de completarlo no sustituye realizar cualquier Formulario W-9, W- "
                                       + "8 o de auto-certificación de IRS que pueda requerirse de otra manera para la ley FATCA u otros propósitos fiscales estadounidenses. \n\n"
                                       + "Puede encontrar más información, incluida una lista de jurisdicciones que han firmado acuerdo para intercambiar información automáticamente, junto con "
                                       + "los detalles de la información solicitada en el portal de la OECD en   la sección “Automatic Exchange of Information”: http://www.oecd.org/tax/automatic-exchange/.", TipoLetra1));
                    cResFi3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cResFi3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    cResFi3.UseVariableBorders = true;
                    cResFi3.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    cResFi3.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    tNotaIni.AddCell(cResFi3);

                    Doc.Add(tNotaIni);
                }
                catch (Exception ex)
                {
                    /*OKMessageBox1.ShowMessage("" + ex, "Exception : NOTA INICIAL");
                    return;*/

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : NOTA INICIAL 1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : NOTA INICIAL 1");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }
                //**********************FIN NOTA INCIO***************************


                //*********************INFORMACIÓN BÁSICA********************
                try
                {
                    Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                    Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                    Font TipoLetraBold = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraSubPeq = FontFactory.GetFont(FontFactory.TIMES, 6, Font.BOLD, BaseColor.BLACK);

                    PdfPTable tInfoBasica = new PdfPTable(4);
                    tInfoBasica.WidthPercentage = 100;
                    tInfoBasica.TotalWidth = page.Width - 90;
                    tInfoBasica.HorizontalAlignment = 0;
                    float[] widthsInfoBasica = new float[] { .3f, .3f, .3f, .3f };
                    tInfoBasica.SetWidths(widthsInfoBasica);

                    PdfPCell celd1 = new PdfPCell(new Phrase("A. IDENTIFICACIÓN DEL CUENTAHABIENTE", TipoLetraTitulo));
                    celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1.BackgroundColor = new BaseColor(4, 93, 181);
                    celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd1.Colspan = 4;
                    tInfoBasica.AddCell(celd1);

                    //----------------------------------

                    PdfPCell celd2 = new PdfPCell(new Phrase("Datos de la Sociedad", TipoLetraSubPeq));
                    celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd2.UseVariableBorders = true;
                    celd2.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    celd2.Colspan = 4;
                    tInfoBasica.AddCell(celd2);

                    PdfPCell celd3 = new PdfPCell(new Phrase(txtRazonSocialEmp.Text + "\nRazón Social de la entidad", TipoLetraBold));
                    celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd3.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd3.Colspan = 2;
                    tInfoBasica.AddCell(celd3);

                    PdfPCell celdNC1 = new PdfPCell(new Phrase("ECUADOR" + "\nPaís de constitución", TipoLetraSubTitulo));
                    celdNC1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celdNC1.HorizontalAlignment = Element.ALIGN_CENTER;
                    celdNC1.Colspan = 2;
                    tInfoBasica.AddCell(celdNC1);

                    //PdfPCell celdNC2 = new PdfPCell(new Phrase("Fecha de Nacimiento", TipoLetraSubPeq));
                    //celdNC2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    //celdNC2.HorizontalAlignment = Element.ALIGN_CENTER;
                    //celdNC2.Colspan = 4;
                    //tInfoBasica.AddCell(celdNC2);

                    //PdfPCell celdNC3 = new PdfPCell(new Phrase(Convert.ToDateTime(dtn.Tables[0].Rows[0]["SING_FECNACI"].ToString()).ToLongDateString(), TipoLetraBold));
                    //celdNC3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    //celdNC3.HorizontalAlignment = Element.ALIGN_CENTER;
                    //celdNC3.UseVariableBorders = true;
                    //celdNC3.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    //celdNC3.Colspan = 4;
                    //tInfoBasica.AddCell(celdNC3);

                    //--------------------------------

                    PdfPCell celd4 = new PdfPCell(new Phrase(txtCallePrinc.Text + " " + txtNumCasa.Text + " " + txtCalleSec.Text, TipoLetraBold));
                    celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd4.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd4.Colspan = 4;
                    tInfoBasica.AddCell(celd4);

                    PdfPCell celd4a = new PdfPCell(new Phrase("Dirección permanente de residencia (calle, número, piso, departamento)", TipoLetraSubPeq));
                    celd4a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd4a.UseVariableBorders = true;
                    celd4a.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    celd4a.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd4a.UseVariableBorders = true;
                    celd4a.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    celd4a.Colspan = 4;
                    tInfoBasica.AddCell(celd4a);


                    PdfPCell celd5 = new PdfPCell(new Phrase("Referencia : " + txtSector.Text, TipoLetraBold));
                    celd5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd5.Colspan = 4;
                    tInfoBasica.AddCell(celd5);
                    //dtj.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString()
                    //dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString()
                    //PdfPCell celd8a = new PdfPCell(new Phrase("  : " + dt.Tables[0].Rows[0]["PAIS"].ToString() + " - " + dt.Tables[0].Rows[0]["CANTON"].ToString(), letravalor));

                    PdfPCell celd14 = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["CANTON"].ToString() + "\nCIUDAD", TipoLetraBold));
                    celd14.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd14);

                    PdfPCell celd15 = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["PROVINCIA"].ToString() + "\nPROVINCIA", TipoLetraBold));
                    celd15.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd15.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd15);

                    PdfPCell celd16 = new PdfPCell(new Phrase(dtj.Tables[0].Rows[0]["CODIGO_POSTAL"].ToString() + "\nCÓDIGO POSTAL", TipoLetraBold));
                    celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd16);

                    PdfPCell celd17 = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["PAIS"].ToString() + "\nPAÍS", TipoLetraBold));
                    celd17.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd17.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd17);

                    PdfPCell celd17a = new PdfPCell(new Phrase(txtDirecComercialSocio2.Text, TipoLetraBold));
                    celd17a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd17a.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd17a.Colspan = 4;
                    tInfoBasica.AddCell(celd17a);


                    PdfPCell celd4b = new PdfPCell(new Phrase("Domicilio postal (calle, transversal, número, edificio, piso)", TipoLetraSubPeq));
                    celd4b.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd4b.UseVariableBorders = true;
                    celd4b.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    celd4b.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd4b.UseVariableBorders = true;
                    celd4b.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    celd4b.Colspan = 4;
                    tInfoBasica.AddCell(celd4b);

                    //string sPaisProvinciaCiudad = dtn.Tables[0].Rows[0]["PAIS"].ToString();
                    //char[] delimiterChars = { '-' };
                    //string[] words = sPaisProvinciaCiudad.Split(delimiterChars);

                    //string sPais = words[0];
                    //string sProvincia = words[1];
                    //string sCanton = words[2];

                    PdfPCell celd14b = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["CANTON"].ToString() + "\nCIUDAD", TipoLetraBold));
                    celd14b.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd14b.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd14b);

                    PdfPCell celd15b = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["PROVINCIA"].ToString() + "\nPROVINCIA", TipoLetraBold));
                    celd15b.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd15b.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd15b);

                    PdfPCell celd16b = new PdfPCell(new Phrase(dtj.Tables[0].Rows[0]["CODIGO_POSTAL"].ToString() + "\nCÓDIGO POSTAL", TipoLetraBold));
                    celd16b.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd16b.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd16b);

                    PdfPCell celd17b = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["PAIS"].ToString() + "\nPAÍS", TipoLetraBold));
                    celd17b.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd17b.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd17b);


                    Doc.Add(tInfoBasica);
                }
                catch (Exception ex)
                {
                    /*OKMessageBox1.ShowMessage("" + ex, "Exception : PERSONA EJERCE EL CONTROL");
                    return;*/

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : PERSONA EJERCE EL CONTROL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : PERSONA EJERCE EL CONTROL");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }

                ////INICIO PERSONA EJERCE EL CONTROL

                try
                {
                    Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                    Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                    Font TipoLetraBold = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);

                    PdfPTable tCondiCred = new PdfPTable(4);
                    tCondiCred.WidthPercentage = 100;
                    tCondiCred.TotalWidth = page.Width - 90;
                    tCondiCred.HorizontalAlignment = 0;
                    float[] widthsCondiCred = new float[] { .3f, .3f, .3f, .3f };
                    tCondiCred.SetWidths(widthsCondiCred);

                    PdfPCell celd0 = new PdfPCell(new Phrase("B. PERSONA QUE EJERCE EL CONTROL ", TipoLetraTitulo));
                    celd0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd0.BackgroundColor = new BaseColor(4, 93, 181);
                    celd0.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd0.Colspan = 4;
                    tCondiCred.AddCell(celd0);

                    PdfPCell celd1 = new PdfPCell(new Phrase("1) ¿Es una institución financiera o entidad de inversión?", TipoLetraSubTitulo));
                    celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd1.Colspan = 3;
                    tCondiCred.AddCell(celd1);

                    if (ddlJuridPreg1.SelectedValue == "S")
                    {
                        PdfPCell celd1p1 = new PdfPCell(new Phrase(" SI [ X ]    NO [  ] ", TipoLetraBold));
                        celd1p1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd1p1.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCondiCred.AddCell(celd1p1);

                    }
                    else
                    {
                        PdfPCell celd1p1 = new PdfPCell(new Phrase(" SI [  ]    NO [ X ] ", TipoLetraBold));
                        celd1p1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd1p1.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCondiCred.AddCell(celd1p1);
                    }

                    PdfPCell celd2 = new PdfPCell(new Phrase("2) ¿Es una entidad de depósito, custodia o compañía de seguros?", TipoLetraSubTitulo));
                    celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd2.Colspan = 3;
                    tCondiCred.AddCell(celd2);

                    if (ddlJuridPreg2.SelectedValue == "S")
                    {
                        PdfPCell celdp2 = new PdfPCell(new Phrase(" SI [ X ]    NO [  ] ", TipoLetraBold));
                        celdp2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celdp2.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCondiCred.AddCell(celdp2);

                    }
                    else
                    {
                        PdfPCell celdp2 = new PdfPCell(new Phrase(" SI [  ]    NO [ X ] ", TipoLetraBold));
                        celdp2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celdp2.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCondiCred.AddCell(celdp2);
                    }


                    PdfPCell celd3 = new PdfPCell(new Phrase("3) ¿Es una entidad cuyas acciones se cotizan en bolsa? ", TipoLetraSubTitulo));
                    celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd3.Colspan = 3;
                    tCondiCred.AddCell(celd3);

                    if (ddlJuridPreg3.SelectedValue == "S")
                    {
                        PdfPCell celd4 = new PdfPCell(new Phrase(" SI [ X ]    NO [  ] ", TipoLetraBold));
                        celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCondiCred.AddCell(celd4);

                        PdfPCell celd4a = new PdfPCell(new Phrase("Si marca la opción si, indique cual es el nombre del mercado en donde se cotiza.", TipoLetraSubTitulo));
                        celd4a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd4a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd4a.Colspan = 1;
                        tCondiCred.AddCell(celd4a);

                        PdfPCell celd4b = new PdfPCell(new Phrase(txtJuridPreg3.Text, TipoLetraBold));
                        celd4b.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd4b.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd4b.Colspan = 3;
                        tCondiCred.AddCell(celd4b);

                    }
                    else
                    {
                        PdfPCell celd4 = new PdfPCell(new Phrase(" SI [  ]    NO [ X ] ", TipoLetraBold));
                        celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCondiCred.AddCell(celd4);
                    }


                    PdfPCell celd5 = new PdfPCell(new Phrase("4) ¿Es una entidad gubernamental u organismo internacional? ", TipoLetraSubTitulo));
                    celd5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd5.Colspan = 3;
                    tCondiCred.AddCell(celd5);

                    if (ddlJuridPreg3.SelectedValue == "S")
                    {
                        PdfPCell celd6 = new PdfPCell(new Phrase(" SI [ X ]    NO [  ] ", TipoLetraBold));
                        celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCondiCred.AddCell(celd6);
                    }
                    else
                    {
                        PdfPCell celd6 = new PdfPCell(new Phrase(" SI [  ]    NO [ X ] ", TipoLetraBold));
                        celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCondiCred.AddCell(celd6);
                    }

                    Doc.Add(tCondiCred);
                }
                catch (Exception ex)
                {
                    /*OKMessageBox1.ShowMessage("" + ex, "Exception : PERSONA EJERCE EL CONTROL");
                    return;*/

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : PERSONA EJERCE EL CONTROL 1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : PERSONA EJERCE EL CONTROL 1");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }

                /// FIN PERSONA EJERCE EL CONTROL

                /// INICIO RESIDENCIA FISCAL CUENTAHABIENTE
                try
                {
                    Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                    Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                    Font TipoLetraBold = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);

                    PdfPTable tCondiCred = new PdfPTable(4);
                    tCondiCred.WidthPercentage = 100;
                    tCondiCred.TotalWidth = page.Width - 90;
                    tCondiCred.HorizontalAlignment = 0;
                    float[] widthsCondiCred = new float[] { .3f, .3f, .3f, .3f };
                    tCondiCred.SetWidths(widthsCondiCred);

                    PdfPCell celd0 = new PdfPCell(new Phrase("C. RESIDENCIA FISCAL DEL CUENTAHABIENTE ", TipoLetraTitulo));
                    celd0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd0.BackgroundColor = new BaseColor(4, 93, 181);
                    celd0.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd0.Colspan = 4;
                    tCondiCred.AddCell(celd0);

                    PdfPCell celd1 = new PdfPCell(new Phrase("1) ¿Es una persona estadounidense para fines fiscales? ", TipoLetraSubTitulo));
                    celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd1.Colspan = 3;
                    tCondiCred.AddCell(celd1);

                    if (ddlPersonaEEUU.SelectedValue == "S")
                    {
                        PdfPCell celd2 = new PdfPCell(new Phrase(" SI [ X ]    NO [  ] ", TipoLetraBold));
                        celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCondiCred.AddCell(celd2);

                        PdfPCell celd2a = new PdfPCell(new Phrase("Si respondió SÍ, indique su número de identificación del contribuyente de Estados Unidos: ", TipoLetraSubTitulo));
                        celd2a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd2a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd2a.Colspan = 3;
                        tCondiCred.AddCell(celd2a);

                        PdfPCell celd2b = new PdfPCell(new Phrase(txtIdPersEEUU.Text, TipoLetraBold));
                        celd2b.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd2b.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd2b.Colspan = 1;
                        tCondiCred.AddCell(celd2b);

                    }
                    else
                    {
                        PdfPCell celd2 = new PdfPCell(new Phrase(" SI [  ]    NO [ X ] ", TipoLetraBold));
                        celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCondiCred.AddCell(celd2);
                    }


                    PdfPCell celd2c = new PdfPCell(new Phrase("2) ¿Es residente de cualquier otro país distinto de Estados Unidos para fines fiscales?  ", TipoLetraSubTitulo));
                    celd2c.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd2c.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd2c.Colspan = 3;
                    tCondiCred.AddCell(celd2c);

                    if (ddlResideEEUU.SelectedValue == "S")
                    {
                        PdfPCell celd3 = new PdfPCell(new Phrase(" SI [ X ]    NO [  ] ", TipoLetraBold));
                        celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCondiCred.AddCell(celd3);

                        for (int i = 0; i < grdResidFiscal.Rows.Count; i++)
                        {
                            if (((TextBox)grdResidFiscal.Rows[i].FindControl("txtPais")).Text.Trim() != "" && ((TextBox)grdResidFiscal.Rows[i].FindControl("txtidentificacion")).Text.Trim() != "")
                            {

                                PdfPCell celd4 = new PdfPCell(new Phrase(" Pais : " + ((TextBox)grdResidFiscal.Rows[i].FindControl("txtPais")).Text, TipoLetraBold));
                                celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                                celd4.Colspan = 2;
                                tCondiCred.AddCell(celd4);

                                PdfPCell celd5 = new PdfPCell(new Phrase(" Nro. Identificacion Fiscal : " + ((TextBox)grdResidFiscal.Rows[i].FindControl("txtidentificacion")).Text, TipoLetraBold));
                                celd5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                                celd5.Colspan = 2;
                                tCondiCred.AddCell(celd5);
                            }
                        }

                    }
                    else
                    {
                        PdfPCell celd3 = new PdfPCell(new Phrase(" SI [  ]    NO [ X ] ", TipoLetraBold));
                        celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCondiCred.AddCell(celd3);
                    }

                    Doc.Add(tCondiCred);
                }
                catch (Exception ex)
                {
                    /*OKMessageBox1.ShowMessage("" + ex, "Exception : RESIDENCIA FISCAL CUENTAHABIENTE");
                    return;*/

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RESIDENCIA FISCAL CUENTAHABIENTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RESIDENCIA FISCAL CUENTAHABIENTE");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }


                ///*CERTIFICACION Y COMPROMISO

                try
                {
                    Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                    Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                    Font TipoLetraBold = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraSubPeq = FontFactory.GetFont(FontFactory.TIMES, 6, Font.NORMAL, BaseColor.BLACK);

                    PdfPTable tCertComp = new PdfPTable(4);
                    tCertComp.WidthPercentage = 100;
                    tCertComp.TotalWidth = page.Width - 90;
                    tCertComp.HorizontalAlignment = 0;
                    float[] widthstCertComp = new float[] { .3f, .3f, .3f, .3f };
                    tCertComp.SetWidths(widthstCertComp);

                    PdfPCell celd1 = new PdfPCell(new Phrase("D. CERTIFICACIÓN Y COMPROMISO", TipoLetraTitulo));
                    celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1.BackgroundColor = new BaseColor(4, 93, 181);
                    celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd1.Colspan = 4;
                    tCertComp.AddCell(celd1);

                    //----------------------------------

                    PdfPCell celd2 = new PdfPCell(new Phrase("Por este medio certifico que la información proporcionada en este formulario es correcta y completa. \n"
                    + " • Autorizo a la COOPERATIVA DE AHORRO Y CRÉDITO CREA LTDA a proporcionar, directa o indirectamente, la información contenida en este formulario "
                    + "y/o una copia del mismo a cualquier autoridad fiscal pertinente o parte autorizada para auditar o realizar un control similar de la COOPERATIVA DE "
                    + "AHORRO Y CRÉDITO CREA LTDA para fines fiscales, así como a divulgar a tales autoridades fiscales o tal parte cualquier información adicional que pudiese "
                    + "poseer la COOPERATIVA DE AHORRO Y CRÉDITO CREA LTDA y que es pertinente para mi calificación para cualquier beneficio reclamado con base en esta certificación. \n\n"

                    + " • Acepto que la información contenida en este formulario y la información relacionada con mis cuentas en la COOPERATIVA DE AHORRO Y CRÉDITO CREA "
                    + "LTDA (incluso la información sobre los saldos de cuentas y pagos recibidos) se notifique a las autoridades fiscales pertinentes, y que estas autoridades "
                    + "proporcionen esta información a cualquier otro país enumerado en la lista anterior como a un país en el cual soy residente para fines fiscales.\n"

                    + " • Me comprometo a avisar inmediatamente a la COOPERATIVA DE AHORRO Y CRÉDITO CREA LTDA sobre cualquier cambio en las circunstancias que motive "
                    + "que la información contenida en este documento sea incorrecta y a proporcionar a la COOPERATIVA DE AHORRO Y CRÉDITO CREA LTDA un formulario "
                    + "actualizado y apropiado de Auto-certificación de Residencia Fiscal en un plazo de 30 días a partir de la fecha del cambio en las circunstancias.", TipoLetraSubPeq));
                    celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd2.Colspan = 4;
                    tCertComp.AddCell(celd2);

                    Doc.Add(tCertComp);
                }
                catch (Exception ex)
                {
                    /*OKMessageBox1.ShowMessage("" + ex, "Exception : INFORMACIÓN CUENTAHABIENTE");
                    return;*/

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACIÓN CUENTAHABIENTE 1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACIÓN CUENTAHABIENTE 1");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }
                ///

                try
                {
                    Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                    Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 6, Font.BOLD, BaseColor.BLACK);

                    Font TipoLetraFinanEcoTit = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraFinanEcoNormal = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL, BaseColor.BLACK);

                    PdfPTable tInfoDeudor = new PdfPTable(4);
                    tInfoDeudor.WidthPercentage = 100;
                    tInfoDeudor.TotalWidth = page.Width - 90;
                    tInfoDeudor.HorizontalAlignment = 0;
                    float[] widthsInfoDeudor = new float[] { .3f, .3f, .3f, .3f };
                    tInfoDeudor.SetWidths(widthsInfoDeudor);

                    PdfPCell celd0 = new PdfPCell(new Phrase("3. FIRMAS DE RESPONSABILIDAD ", TipoLetraTitulo));
                    celd0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd0.BackgroundColor = new BaseColor(4, 93, 181);
                    celd0.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd0.Colspan = 4;
                    //tInfoDeudor.AddCell(celd0);

                    //----------------------------------------

                    PdfPCell celd1 = new PdfPCell(new Phrase("Firma\n\n\n\n\n", TipoLetraNormal));
                    celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd1.Colspan = 2;
                    tInfoDeudor.AddCell(celd1);

                    PdfPCell celd2 = new PdfPCell(new Phrase("Fecha\n\n"
                    + Convert.ToDateTime(dt.Tables[0].Rows[0]["SING_FECSOLI"].ToString()).ToString("yyyy/MM/dd"), TipoLetraSubTitulo));
                    celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd2.Colspan = 2;
                    tInfoDeudor.AddCell(celd2);


                    PdfPCell celd5 = new PdfPCell(new Phrase("Identificación", TipoLetraNormal));
                    celd5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd5.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd5.Colspan = 2;
                    tInfoDeudor.AddCell(celd5);

                    PdfPCell celd6 = new PdfPCell(new Phrase("(AAAA/MM/DD)", TipoLetraNormal));
                    celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd6.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd6.Colspan = 2;
                    tInfoDeudor.AddCell(celd6);

                    PdfPCell celd7 = new PdfPCell(new Phrase(
                    "TITULAR : " + txtRazonSocialEmp.Text + "\n"
                    + "RUC           : " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                    + "R.L.            : " + dtj.Tables[0].Rows[0]["SING_APELLIDO_REPRES1"].ToString() + " " + dtj.Tables[0].Rows[0]["SING_NOMBRE_REPRES1"].ToString() + "\n"
                    + "C.I.             : " + dtj.Tables[0].Rows[0]["SING_CEDULA_REP1"].ToString()
                    + "\n                                                                    Nombre del firmante", TipoLetraNormal));
                    celd7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd7.Colspan = 2;
                    tInfoDeudor.AddCell(celd7);

                    PdfPCell celd8 = new PdfPCell(new Phrase("Calidad en la que funge el firmante.", TipoLetraNormal));
                    celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celd8.Colspan = 2;
                    tInfoDeudor.AddCell(celd8);

                    Doc.Add(tInfoDeudor);
                }
                catch (Exception ex)
                {
                    /*OKMessageBox1.ShowMessage("" + ex, "Exception : INFORMACIÓN DEUDOR");
                    return;*/

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACIÓN DEUDOR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACIÓN DEUDOR");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }
                #endregion
            }


            if (txtTipoPersona1.Text == "2" && dtj.Tables[0].Rows[0]["ES_FINANCIERA"].ToString().Trim() == "S")
            {
                Doc.NewPage(); // Nueva Pagina
                #region Certificacion Residencia Fiscal Persona Juridica que Ejercen Control (Es Financiera)
                try
                {
                    Font LetTitulo = FontFactory.GetFont(FontFactory.TIMES, 15, Font.BOLDITALIC, BaseColor.BLACK);
                    Font LetTitulopeq = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);

                    PdfPTable tTitCuadro1 = new PdfPTable(1);
                    tTitCuadro1.WidthPercentage = 100;
                    //tTitCuadro.TotalWidth = page.Width - 80;
                    tTitCuadro1.HorizontalAlignment = 0;
                    float[] widthstTitCuadro1 = new float[] { .5f };
                    tTitCuadro1.SetWidths(widthstTitCuadro1);
                    tTitCuadro1.SpacingBefore = 10f;
                    tTitCuadro1.SpacingAfter = 10f;

                    PdfPTable tTit2 = new PdfPTable(2);
                    tTit2.WidthPercentage = 100;
                    tTit2.TotalWidth = page.Width - 90;
                    tTit2.HorizontalAlignment = 0;
                    float[] widthsTit2 = new float[] { .5f, .2f };
                    tTit2.SetWidths(widthsTit2);

                    iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\logoRFiscalFinan.png");
                    imagen.BorderWidth = 0;
                    imagen.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                    imagen.UseVariableBorders = true;
                    imagen.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    float percentage = 0.0f;
                    percentage = 100 / imagen.Width;
                    imagen.ScalePercent(percentage * 100);
                    imagen.ScaleAbsolute(500, 70);
                    //imagen.ScaleAbsolute(90, 50);

                    PdfPCell celdaImg = new PdfPCell((imagen));
                    celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
                    celdaImg.UseVariableBorders = true;
                    celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                    celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                    celdaImg.PaddingTop = 0f;
                    celdaImg.PaddingBottom = 0f;
                    celdaImg.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    celdaImg.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    tTitCuadro1.AddCell(celdaImg);

                    //tTitCuadro.AddCell(celda1);

                    Doc.Add(tTitCuadro1);
                }
                catch (Exception ex)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TITULO 2", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TITULO 2");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }
                //************************FIN TITULO***************


                //**********************NOTA INCIO***************************
                try
                {
                    Font TipoLetra = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLDITALIC, BaseColor.BLACK);
                    Font TipoLetra1 = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL, BaseColor.BLACK);

                    PdfPTable tNotaIni = new PdfPTable(1);
                    tNotaIni.WidthPercentage = 100;
                    tNotaIni.TotalWidth = page.Width - 90;
                    tNotaIni.HorizontalAlignment = 0;
                    float[] widthsNotaIni = new float[] { .1f, };
                    tNotaIni.SetWidths(widthsNotaIni);

                    PdfPCell celd1 = new PdfPCell(new Phrase("Conforme a las regulaciones del Estándar Común de Reportes (CRS por sus siglas en inglés) en el marco de la Organización para la " +
                                                             "Cooperación y Desarrollo Económico, lo establecido en la Disposición General primera de la Ley Orgánica para la Reactivación de la "
                                                             + "Economía, Fortalecimiento de la Dolarización y Modernización de la Gestión, publicada en el Suplemento del Registro Oficial No. 150 "
                                                             + "de 29 de diciembre de 2017 y según lo señalado en la Resolución NAC_DGERCGC19-00000003 del Servicio de Rentas Internas, publicada "
                                                             + "en el Suplemento del Registro Oficial No. 428 de 14 de febrero de 2019, se ha dispuesto la obligación de reportar información específica "
                                                             + "sobre la residencia fiscal de una cuenta.", TipoLetra));
                    celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celd1.UseVariableBorders = true;
                    celd1.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                    celd1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    tNotaIni.AddCell(celd1);

                    PdfPCell cResFi = new PdfPCell(new Phrase("Con el objeto de dar cumplimiento con la normativa expuesta, se ha implementado el presente formulario de auto- certificación a fin de que  " +
                                                             "los datos registrados en el mismo sean transmitidos al Servicio de Rentas Internas que a su vez podrá enviar esta información a las autoridades "
                                                             + "fiscales de otras jurisdicciones en virtud de acuerdos intergubernamentales para intercambiar información de cuentas financieras.", TipoLetra1));
                    cResFi.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cResFi.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    cResFi.UseVariableBorders = true;
                    cResFi.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    cResFi.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    tNotaIni.AddCell(cResFi);

                    PdfPCell cResFi1 = new PdfPCell(new Phrase("Por favor lea estas instrucciones antes de llenar el formulario. \n\n"
                                                             + "¿Quién debe llenar este formulario?\n", TipoLetra));
                    cResFi1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cResFi1.HorizontalAlignment = Element.ALIGN_LEFT;
                    cResFi1.UseVariableBorders = true;
                    cResFi1.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    cResFi1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    tNotaIni.AddCell(cResFi1);

                    PdfPCell cResFi2 = new PdfPCell(new Phrase("• El titular de la cuenta que sea una Entidad No Financiera (ENF) Pasiva o una Entidad de Inversión residentes en el exterior y "
                                                           + "administrada por otra Institución Financiera.\n"
                                                           + "•	No llene este formulario si representa a una sociedad distinta a una Entidad No Financiera (ENF) Pasiva o una Entidad de Inversión, "
                                                           + "en su lugar, debe presentar un Formulario de Auto-certificación de Residencia Fiscal para SOCIEDADES.\n"
                                                           + "• Use un formulario separado para cada persona que ejerce el control.\n"
                                                           + "•	Si requiere informar sobre sus cuentas personales, llene y envíe un formulario de Auto-certificación de Residencia Fiscal para "
                                                           + "PERSONAS NATURALES.\n"
                                                           + "•	Si representa a una sociedad distinta a una Entidad No Financiera (ENF) Pasiva o una Entidad de Inversión, no llene este formulario, "
                                                           + "llene y envíe un formulario de Auto-certificación de Residencia Fiscal para SOCIEDADES.", TipoLetra1));
                    cResFi2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cResFi2.HorizontalAlignment = Element.ALIGN_LEFT;
                    cResFi2.UseVariableBorders = true;
                    cResFi2.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    cResFi2.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    tNotaIni.AddCell(cResFi2);

                    PdfPCell cResFi3 = new PdfPCell(new Phrase("Puede encontrar más información, incluida una lista de jurisdicciones que han firmado acuerdo para intercambiar información "
                                       + "automáticamente, junto con los detalles de la información solicitada en el portal de la OECD en   la sección “Automatic Exchange of "
                                       + "Information”: http://www.oecd.org/tax/automatic-exchange/.", TipoLetra1));
                    cResFi3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cResFi3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    cResFi3.UseVariableBorders = true;
                    cResFi3.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    cResFi3.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    tNotaIni.AddCell(cResFi3);

                    Doc.Add(tNotaIni);
                }
                catch (Exception ex)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : NOTA INICIAL 2", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : NOTA INICIAL 2");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }
                //**********************FIN NOTA INCIO***************************


                //*********************INFORMACIÓN BÁSICA********************
                try
                {
                    Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                    Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                    Font TipoLetraBold = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraSubPeq = FontFactory.GetFont(FontFactory.TIMES, 6, Font.BOLD, BaseColor.BLACK);

                    PdfPTable tInfoBasica = new PdfPTable(4);
                    tInfoBasica.WidthPercentage = 100;
                    tInfoBasica.TotalWidth = page.Width - 90;
                    tInfoBasica.HorizontalAlignment = 0;
                    float[] widthsInfoBasica = new float[] { .3f, .3f, .3f, .3f };
                    tInfoBasica.SetWidths(widthsInfoBasica);

                    PdfPCell celd1 = new PdfPCell(new Phrase("A. IDENTIFICACIÓN DE LA PERSONA QUE EJERCE DEL CONTROL", TipoLetraTitulo));
                    celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1.BackgroundColor = new BaseColor(4, 93, 181);
                    celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd1.Colspan = 4;
                    tInfoBasica.AddCell(celd1);

                    //----------------------------------

                    PdfPCell celd2 = new PdfPCell(new Phrase("Nombre de la persona que ejerce el control", TipoLetraSubPeq));
                    celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd2.UseVariableBorders = true;
                    celd2.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    celd2.Colspan = 4;
                    tInfoBasica.AddCell(celd2);

                    PdfPCell celd3 = new PdfPCell(new Phrase(dtj.Tables[0].Rows[0]["SING_APELLIDO_REPRES1"].ToString(), TipoLetraBold));
                    celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd3.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd3.Colspan = 2;
                    tInfoBasica.AddCell(celd3);

                    PdfPCell celdNC1 = new PdfPCell(new Phrase(dtj.Tables[0].Rows[0]["SING_NOMBRE_REPRES1"].ToString(), TipoLetraSubTitulo));
                    celdNC1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celdNC1.HorizontalAlignment = Element.ALIGN_CENTER;
                    celdNC1.Colspan = 2;
                    tInfoBasica.AddCell(celdNC1);

                    PdfPCell celdNC2 = new PdfPCell(new Phrase("Fecha de Nacimiento", TipoLetraSubPeq));
                    celdNC2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celdNC2.HorizontalAlignment = Element.ALIGN_CENTER;
                    celdNC2.Colspan = 4;
                    tInfoBasica.AddCell(celdNC2);

                    PdfPCell celdNC3 = new PdfPCell(new Phrase(Convert.ToDateTime(dtj.Tables[0].Rows[0]["SING_FECNACI_REP1"].ToString()).ToLongDateString(), TipoLetraBold));
                    celdNC3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celdNC3.HorizontalAlignment = Element.ALIGN_CENTER;
                    celdNC3.UseVariableBorders = true;
                    celdNC3.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    celdNC3.Colspan = 4;
                    tInfoBasica.AddCell(celdNC3);

                    //--------------------------------

                    PdfPCell celd4 = new PdfPCell(new Phrase(txtCallePrinc.Text + " " + txtNumCasa.Text + " " + txtCalleSec.Text, TipoLetraBold));
                    celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd4.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd4.Colspan = 4;
                    tInfoBasica.AddCell(celd4);

                    PdfPCell celd4a = new PdfPCell(new Phrase("Dirección permanente de residencia (calle, número, piso, departamento)", TipoLetraSubPeq));
                    celd4a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd4a.UseVariableBorders = true;
                    celd4a.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    celd4a.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd4a.UseVariableBorders = true;
                    celd4a.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    celd4a.Colspan = 4;
                    tInfoBasica.AddCell(celd4a);


                    PdfPCell celd5 = new PdfPCell(new Phrase("Referencia : " + txtSector.Text, TipoLetraBold));
                    celd5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd5.Colspan = 4;
                    tInfoBasica.AddCell(celd5);

                    PdfPCell celd14 = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["CANTON"].ToString() + "\nCIUDAD", TipoLetraBold));
                    celd14.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd14);

                    PdfPCell celd15 = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["PROVINCIA"].ToString() + "\nPROVINCIA", TipoLetraBold));
                    celd15.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd15.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd15);

                    PdfPCell celd16 = new PdfPCell(new Phrase(dtj.Tables[0].Rows[0]["CODIGO_POSTAL"].ToString() + "\nCÓDIGO POSTAL", TipoLetraBold));
                    celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd16);

                    PdfPCell celd17 = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["PAIS"].ToString() + "\nPAÍS", TipoLetraBold));
                    celd17.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd17.HorizontalAlignment = Element.ALIGN_LEFT;
                    tInfoBasica.AddCell(celd17);

                    Doc.Add(tInfoBasica);
                }
                catch (Exception ex)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACIÓN CUENTAHABIENTE 2", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACIÓN CUENTAHABIENTE 2");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }

                try
                {
                    Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                    Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                    Font TipoLetraBold = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);

                    PdfPTable tCondiCred = new PdfPTable(4);
                    tCondiCred.WidthPercentage = 100;
                    tCondiCred.TotalWidth = page.Width - 90;
                    tCondiCred.HorizontalAlignment = 0;
                    float[] widthsCondiCred = new float[] { .3f, .3f, .3f, .3f };
                    tCondiCred.SetWidths(widthsCondiCred);

                    PdfPCell celd0 = new PdfPCell(new Phrase("B. RESIDENCIA FISCAL DEL CUENTAHABIENTE ", TipoLetraTitulo));
                    celd0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd0.BackgroundColor = new BaseColor(4, 93, 181);
                    celd0.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd0.Colspan = 4;
                    tCondiCred.AddCell(celd0);

                    PdfPCell celd1 = new PdfPCell(new Phrase("1) ¿Es una persona estadounidense para fines fiscales? ", TipoLetraSubTitulo));
                    celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd1.Colspan = 3;
                    tCondiCred.AddCell(celd1);

                    if (ddlPersonaEEUU.SelectedValue == "S")
                    {
                        PdfPCell celd2 = new PdfPCell(new Phrase(" SI [ X ]    NO [  ] ", TipoLetraBold));
                        celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCondiCred.AddCell(celd2);

                        PdfPCell celd2a = new PdfPCell(new Phrase("Si respondió SÍ, indique su número de identificación del contribuyente de Estados Unidos: ", TipoLetraSubTitulo));
                        celd2a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd2a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd2a.Colspan = 3;
                        tCondiCred.AddCell(celd2a);

                        PdfPCell celd2b = new PdfPCell(new Phrase(txtIdPersEEUU.Text, TipoLetraBold));
                        celd2b.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd2b.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd2b.Colspan = 1;
                        tCondiCred.AddCell(celd2b);

                    }
                    else
                    {
                        PdfPCell celd2 = new PdfPCell(new Phrase(" SI [  ]    NO [ X ] ", TipoLetraBold));
                        celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCondiCred.AddCell(celd2);
                    }


                    PdfPCell celd2c = new PdfPCell(new Phrase("2) ¿Es residente de cualquier otro país distinto de Estados Unidos para fines fiscales?  ", TipoLetraSubTitulo));
                    celd2c.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd2c.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd2c.Colspan = 3;
                    tCondiCred.AddCell(celd2c);

                    if (ddlResideEEUU.SelectedValue == "S")
                    {
                        PdfPCell celd3 = new PdfPCell(new Phrase(" SI [ X ]    NO [  ] ", TipoLetraBold));
                        celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCondiCred.AddCell(celd3);

                        for (int i = 0; i < grdResidFiscal.Rows.Count; i++)
                        {
                            if (((TextBox)grdResidFiscal.Rows[i].FindControl("txtPais")).Text.Trim() != "" && ((TextBox)grdResidFiscal.Rows[i].FindControl("txtidentificacion")).Text.Trim() != "")
                            {
                                PdfPCell celd4 = new PdfPCell(new Phrase(" Pais : " + ((TextBox)grdResidFiscal.Rows[i].FindControl("txtPais")).Text, TipoLetraBold));
                                celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                                celd4.Colspan = 2;
                                tCondiCred.AddCell(celd4);

                                PdfPCell celd5 = new PdfPCell(new Phrase(" Nro. Identificacion Fiscal : " + ((TextBox)grdResidFiscal.Rows[i].FindControl("txtidentificacion")).Text, TipoLetraBold));
                                celd5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                                celd5.Colspan = 2;
                                tCondiCred.AddCell(celd5);
                            }

                        }

                    }
                    else
                    {
                        PdfPCell celd3 = new PdfPCell(new Phrase(" SI [  ]    NO [ X ] ", TipoLetraBold));
                        celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCondiCred.AddCell(celd3);
                    }

                    Doc.Add(tCondiCred);
                }
                catch (Exception ex)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RESIDENCIA FISCAL CUENTAHABIENTE 2", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RESIDENCIA FISCAL CUENTAHABIENTE 2");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }


                ///* INICIO TIPOS DE PERSONAS QUE EJERCEN CONTROL
                try
                {
                    Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                    Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraPeq = FontFactory.GetFont(FontFactory.TIMES, 6, Font.NORMAL, BaseColor.BLACK);
                    Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                    Font TipoLetraFinanEcoTit = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraFinanEcoNormal = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL, BaseColor.BLACK);

                    PdfPTable tInfoDeudor = new PdfPTable(4);
                    tInfoDeudor.WidthPercentage = 100;
                    tInfoDeudor.TotalWidth = page.Width - 90;
                    tInfoDeudor.HorizontalAlignment = 0;
                    float[] widthsInfoDeudor = new float[] { .4f, .1f, .1f, .2f };
                    tInfoDeudor.SetWidths(widthsInfoDeudor);

                    PdfPCell celd0 = new PdfPCell(new Phrase("C. TIPOS DE PERSONAS QUE EJERCEN EL CONTROL ", TipoLetraTitulo));
                    celd0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd0.BackgroundColor = new BaseColor(4, 93, 181);
                    celd0.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd0.Colspan = 4;
                    tInfoDeudor.AddCell(celd0);

                    //----------------------------------------

                    PdfPCell celd1 = new PdfPCell(new Phrase("Datos de las sociedades de las cuales ejerce el control", TipoLetraPeq));
                    celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd1.Colspan = 4;
                    tInfoDeudor.AddCell(celd1);

                    PdfPCell celd2 = new PdfPCell(new Phrase("Razón Social", TipoLetraNormal));
                    celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                    tInfoDeudor.AddCell(celd2);


                    PdfPCell celd5 = new PdfPCell(new Phrase("Número de Identificación Fiscal (NIF)", TipoLetraNormal));
                    celd5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd5.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd5.Colspan = 2;
                    tInfoDeudor.AddCell(celd5);

                    PdfPCell celd6 = new PdfPCell(new Phrase("Estatus de la persona que ejerce el control (*)", TipoLetraNormal));
                    celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd6.HorizontalAlignment = Element.ALIGN_CENTER;
                    tInfoDeudor.AddCell(celd6);

                    PdfPCell celd7 = new PdfPCell(new Phrase(txtApeRepEmp1.Text + " " + txtNomRepEmp1.Text, TipoLetraNormal));
                    celd7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd7.HorizontalAlignment = Element.ALIGN_CENTER;
                    tInfoDeudor.AddCell(celd7);

                    PdfPCell celd8 = new PdfPCell(new Phrase(txtCedulaRepEmp1.Text, TipoLetraNormal));
                    celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celd8.Colspan = 2;
                    tInfoDeudor.AddCell(celd8);

                    PdfPCell celd9 = new PdfPCell(new Phrase(" ", TipoLetraNormal));
                    celd9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd9.HorizontalAlignment = Element.ALIGN_CENTER;
                    tInfoDeudor.AddCell(celd9);

                    //----------------------------------------

                    PdfPCell celd10 = new PdfPCell(new Phrase(txtApeRepEmp2.Text + " " + txtNomRepEmp2.Text, TipoLetraNormal));
                    celd10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd10.HorizontalAlignment = Element.ALIGN_CENTER;
                    tInfoDeudor.AddCell(celd10);

                    PdfPCell celd11 = new PdfPCell(new Phrase(txtCedulaRepEmp2.Text, TipoLetraNormal));
                    celd11.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd11.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celd11.Colspan = 2;
                    tInfoDeudor.AddCell(celd11);

                    PdfPCell celd12 = new PdfPCell(new Phrase(" ", TipoLetraNormal));
                    celd12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd12.HorizontalAlignment = Element.ALIGN_CENTER;
                    tInfoDeudor.AddCell(celd12);

                    PdfPCell celd13 = new PdfPCell(new Phrase("\n Estatus de la persona que ejerce el control (*)\n"
                    + " CRS801 - Persona que ejerce el control de la persona jurídica – control por propiedad)\n"
                    + " CRS803 - Persona que ejerce el control de la persona jurídica – por cargo directivo)\n"
                    + " CRS804 - Persona que ejerce el control de la figura jurídica – fideicomiso – fideicomitente)\n"
                    + " CRS805 - Persona que ejerce el control de la figura jurídica – fideicomiso – fiduciario)\n"
                    + " CRS807 - Persona que ejerce el control de la figura jurídica – fideicomiso – beneficiario)\n", TipoLetraPeq));
                    celd13.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd13.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd13.Colspan = 4;
                    tInfoDeudor.AddCell(celd13);

                    Doc.Add(tInfoDeudor);
                }
                catch (Exception ex)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACIÓN DEUDOR 2", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACIÓN DEUDOR 2");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }

                try
                {
                    Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                    Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                    Font TipoLetraBold = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraSubPeq = FontFactory.GetFont(FontFactory.TIMES, 6, Font.NORMAL, BaseColor.BLACK);

                    PdfPTable tCertComp = new PdfPTable(4);
                    tCertComp.WidthPercentage = 100;
                    tCertComp.TotalWidth = page.Width - 90;
                    tCertComp.HorizontalAlignment = 0;
                    float[] widthstCertComp = new float[] { .3f, .3f, .3f, .3f };
                    tCertComp.SetWidths(widthstCertComp);

                    PdfPCell celd1 = new PdfPCell(new Phrase("D. CERTIFICACIÓN Y COMPROMISO", TipoLetraTitulo));
                    celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1.BackgroundColor = new BaseColor(4, 93, 181);
                    celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd1.Colspan = 4;
                    tCertComp.AddCell(celd1);

                    //----------------------------------

                    PdfPCell celd2 = new PdfPCell(new Phrase("Por este medio certifico que la información proporcionada en este formulario es correcta y completa. \n"
                    + " • Autorizo a la COOPERATIVA DE AHORRO Y CRÉDITO CREA LTDA a proporcionar, directa o indirectamente, la información contenida en este formulario "
                    + "y/o una copia del mismo a cualquier autoridad fiscal pertinente o parte autorizada para auditar o realizar un control similar de la COOPERATIVA DE "
                    + "AHORRO Y CRÉDITO CREA LTDA para fines fiscales, así como a divulgar a tales autoridades fiscales o tal parte cualquier información adicional que pudiese "
                    + "poseer la COOPERATIVA DE AHORRO Y CRÉDITO CREA LTDA y que es pertinente para mi calificación para cualquier beneficio reclamado con base en esta certificación. \n\n"

                    + " • Acepto que la información contenida en este formulario y la información relacionada con mis cuentas en la COOPERATIVA DE AHORRO Y CRÉDITO CREA "
                    + "LTDA (incluso la información sobre los saldos de cuentas y pagos recibidos) se notifique a las autoridades fiscales pertinentes, y que estas autoridades "
                    + "proporcionen esta información a cualquier otro país enumerado en la lista anterior como a un país en el cual soy residente para fines fiscales.\n"

                    + " • Me comprometo a avisar inmediatamente a la COOPERATIVA DE AHORRO Y CRÉDITO CREA LTDA sobre cualquier cambio en las circunstancias que motive "
                    + "que la información contenida en este documento sea incorrecta y a proporcionar a la COOPERATIVA DE AHORRO Y CRÉDITO CREA LTDA un formulario "
                    + "actualizado y apropiado de Auto-certificación de Residencia Fiscal en un plazo de 30 días a partir de la fecha del cambio en las circunstancias.", TipoLetraSubPeq));
                    celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd2.Colspan = 4;
                    tCertComp.AddCell(celd2);

                    Doc.Add(tCertComp);
                }
                catch (Exception ex)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACIÓN CUENTAHABIENTE 3", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACIÓN CUENTAHABIENTE 3");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }
                ///

                try
                {
                    Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                    Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 6, Font.BOLD, BaseColor.BLACK);

                    Font TipoLetraFinanEcoTit = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraFinanEcoNormal = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL, BaseColor.BLACK);

                    PdfPTable tInfoDeudor = new PdfPTable(4);
                    tInfoDeudor.WidthPercentage = 100;
                    tInfoDeudor.TotalWidth = page.Width - 90;
                    tInfoDeudor.HorizontalAlignment = 0;
                    float[] widthsInfoDeudor = new float[] { .3f, .3f, .3f, .3f };
                    tInfoDeudor.SetWidths(widthsInfoDeudor);

                    PdfPCell celd0 = new PdfPCell(new Phrase("3. FIRMAS DE RESPONSABILIDAD ", TipoLetraTitulo));
                    celd0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd0.BackgroundColor = new BaseColor(4, 93, 181);
                    celd0.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd0.Colspan = 4;
                    //tInfoDeudor.AddCell(celd0);

                    //----------------------------------------

                    PdfPCell celd1 = new PdfPCell(new Phrase("Firma\n\n\n\n\n", TipoLetraNormal));
                    celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd1.Colspan = 2;
                    tInfoDeudor.AddCell(celd1);

                    PdfPCell celd2 = new PdfPCell(new Phrase("Fecha\n\n"
                    + Convert.ToDateTime(dt.Tables[0].Rows[0]["SING_FECSOLI"].ToString()).ToString("yyyy/MM/dd"), TipoLetraSubTitulo));
                    celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd2.Colspan = 2;
                    tInfoDeudor.AddCell(celd2);


                    PdfPCell celd5 = new PdfPCell(new Phrase("Identificación", TipoLetraNormal));
                    celd5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd5.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd5.Colspan = 2;
                    tInfoDeudor.AddCell(celd5);

                    PdfPCell celd6 = new PdfPCell(new Phrase("(AAAA/MM/DD)", TipoLetraNormal));
                    celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd6.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd6.Colspan = 2;
                    tInfoDeudor.AddCell(celd6);

                    PdfPCell celd7 = new PdfPCell(new Phrase(
                    "TITULAR : " + txtRazonSocialEmp.Text + "\n"
                    + "RUC           : " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                    + "R.L.            : " + dtj.Tables[0].Rows[0]["SING_APELLIDO_REPRES1"].ToString() + " " + dtj.Tables[0].Rows[0]["SING_NOMBRE_REPRES1"].ToString() + "\n"
                    + "C.I.             : " + dtj.Tables[0].Rows[0]["SING_CEDULA_REP1"].ToString()
                    + "\n                                                                    Nombre del firmante", TipoLetraNormal));
                    celd7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd7.Colspan = 2;
                    tInfoDeudor.AddCell(celd7);

                    PdfPCell celd8 = new PdfPCell(new Phrase("Calidad en la que funge el firmante (si el formulario no es firmado por el propietario beneficiario)", TipoLetraNormal));
                    celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celd8.Colspan = 2;
                    tInfoDeudor.AddCell(celd8);

                    Doc.Add(tInfoDeudor);
                }
                catch (Exception ex)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACIÓN DEUDOR 3", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACIÓN DEUDOR 3");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRESION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRESION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

            }
        }
    }

    private void ImprimirContratoIngreso()
    {
        try
        {
            r2d2 r = new r2d2();

            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\ContrAper_" + sIP + ".pdf";

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt, dtn, dtj, dti, dtc, dtb, dtgen, dtFluFin;

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            iTextSharp.text.Document Doc = new iTextSharp.text.Document();

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();

            //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)
            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD);
            Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
            Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letraTitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraAzul = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.NORMAL);

            PdfPTable tsolIng = new PdfPTable(3);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tsolIng.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tsolIng.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
            // tsolIng.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tsolIng.HorizontalAlignment = 0;
            float[] widthstsolIng = new float[] { .07f, .2f, .3f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tsolIng.SetWidths(widthstsolIng);                            //Agregamos los anchos a nuestra tabla

            PdfPTable tsolIng1 = new PdfPTable(4);
            tsolIng1.WidthPercentage = 100;
            tsolIng1.TotalWidth = page.Width - 90;
            tsolIng1.HorizontalAlignment = 0;
            float[] widthstsolIng1 = new float[] { .3f, .4f, .1f, .4f };
            tsolIng1.SetWidths(widthstsolIng1);
            tsolIng1.SpacingBefore = 10f;

            PdfPTable tsolIng2 = new PdfPTable(4);
            tsolIng2.WidthPercentage = 100;
            tsolIng2.HorizontalAlignment = 0;
            float[] widthstsolIng2 = new float[] { .2f, .4f, .1f, .4f };
            tsolIng2.SetWidths(widthstsolIng2);

            PdfPTable tsolIng3 = new PdfPTable(2);
            tsolIng3.WidthPercentage = 100;
            tsolIng3.HorizontalAlignment = 0;
            float[] widthstsolIng3 = new float[] { .2f, .2f };
            tsolIng3.SetWidths(widthstsolIng3);

            PdfPTable tsolIng4 = new PdfPTable(4);
            tsolIng4.WidthPercentage = 100;
            tsolIng4.HorizontalAlignment = 0;
            float[] widthstsolIng4 = new float[] { .2f, .3f, .3f, .1f };
            tsolIng4.SetWidths(widthstsolIng4);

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


            ////---------------Tablas Flujo de Informacion Socios----------------////

            PdfPTable tfinf = new PdfPTable(3);
            tfinf.WidthPercentage = 20;
            tfinf.HorizontalAlignment = 0;
            float[] widths = new float[] { .1f, .2f, .1f };
            tfinf.SetWidths(widths);
            //tfinf.SpacingBefore = 20f;
            //tfinf.SpacingAfter = 30f;

            PdfPTable tfinf1 = new PdfPTable(3);
            tfinf1.WidthPercentage = 20;
            tfinf1.HorizontalAlignment = 1;
            float[] widths1 = new float[] { .1f, .2f, .1f };
            tfinf1.SetWidths(widths1);

            PdfPTable tfinf2 = new PdfPTable(3);
            tfinf2.WidthPercentage = 100;
            tfinf2.TotalWidth = page.Width - 20;
            tfinf2.HorizontalAlignment = 0;
            float[] widths2 = new float[] { .1f, .2f, .1f };
            tfinf2.SetWidths(widths2);

            PdfPTable tfinf3 = new PdfPTable(3);
            tfinf3.WidthPercentage = 100;
            tfinf3.TotalWidth = page.Width - 20;
            //tfinf3.LockedWidth = true;
            tfinf3.HorizontalAlignment = 1;
            float[] widths3 = new float[] { .1f, .2f, .1f };
            tfinf3.SetWidths(widths3);

            PdfPTable tfinf4 = new PdfPTable(1);
            tfinf4.WidthPercentage = 100;
            tfinf4.TotalWidth = page.Width - 330;
            //tfinf3.LockedWidth = true;
            tfinf4.HorizontalAlignment = 1;
            float[] widths4 = new float[] { .2f };
            tfinf4.SetWidths(widths4);
            tfinf4.SpacingAfter = 20f;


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

            dt = (new clsInformacion(objGen)).p_obtiene_socios_gen(txtCodSocio.Text, objUse.SCodigoEmp, out sError);

            dtn = (new clsInformacion(objGen)).p_bsolingre_natural(txtCodSocio.Text, objUse.SCodigoEmp, out sError);

            dtj = (new clsInformacion(objGen)).p_bsolingre_juridica(objUse.SCodigoEmp, txtCodSocio.Text, out sError);

            dti = (new clsInformacion(objGen)).p_obtiene_ref_personales(txtCodSocio.Text, objUse.SCodigoEmp, out sError);

            dtc = (new clsInformacion(objGen)).p_obtiene_ref_comerciales(txtCodSocio.Text, objUse.SCodigoEmp, out sError);

            dtb = (new clsInformacion(objGen)).p_obtiene_ref_bancarias(txtCodSocio.Text, objUse.SCodigoEmp, out sError);

            dtgen = (new clsInformacion(objGen)).p_bsolingre(txtCodSocio.Text, objUse.SCodigoEmp, out sError);

            dtFluFin = (new clsInformacion(objGen)).p_FlujoInfoFin(objUse.SCodigoEmp, txtCodSocio.Text, out sActivos, out sPasivos,
                                                                    out sPatrimonio, out sIngresos, out Egresos, out sError);

            DataSet dEp = ((new clsInformacion(objGen)).CargarDatosSql(" select expo_politica from socios where codigo_socio=" + txtCodSocio.Text, out sError));

            DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad from sifv_sucursales WHERE codigo_sucursal =" + objUse.SCodSuc, out sError));
            string sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString();

            if (txtTipoPersona1.Text.Trim().Equals("1"))
            {
                DataSet d2 = ((new clsInformacion(objGen)).CargarDatosSql("select descripcion from socios_lugares WHERE codigo =" + dtn.Tables[0].Rows[0]["SING_LUGNACI"].ToString(), out sError));
                sLugarnacimiento = d2.Tables[0].Rows[0]["descripcion"].ToString();

                DataSet d3 = ((new clsInformacion(objGen)).CargarDatosSql("select descripcion from socios_profesiones WHERE codigo_profesion =" + dtn.Tables[0].Rows[0]["CODIGO_PROFESION"].ToString(), out sError));
                sProfesion = d3.Tables[0].Rows[0]["descripcion"].ToString();
            }

            string sExpoPolitica = "";

            if (dEp.Tables[0].Rows.Count != 0)
            {
                if (dEp.Tables[0].Rows[0]["EXPO_POLITICA"].ToString().Equals("S"))
                {
                    sExpoPolitica = "SI";
                }
                if (dEp.Tables[0].Rows[0]["EXPO_POLITICA"].ToString().Equals("N"))
                {
                    sExpoPolitica = "NO";
                }

            }

            //string sDia = Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_vencimiento"].ToString()).Day.ToString();
            //string sMes = Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_vencimiento"].ToString()).Month.ToString();
            //string sAnio = Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_vencimiento"].ToString()).Year.ToString();



            ///// TIPO PERSONA /////
            if (txtTipoPersona1.Text.Trim().Equals("1"))
            {
                sTipoPersona = "PERSONA NATURAL";
            }
            if (txtTipoPersona1.Text.Trim().Equals("2"))
            {
                sTipoPersona = "PERSONA JURÍDICA";
            }
            if (txtTipoPersona1.Text.Trim().Equals("3"))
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

            if (txtTipoPersona1.Text.Trim().Equals("1"))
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

            PdfPCell celd = new PdfPCell(new Phrase("CONDICIONES DE APERTURA DE CUENTA DE AHORRO EN LA COOPERATIVA DE AHORRO Y CRÉDITO “" + objUse.SNomEmp + "”\n", letraTabla));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;

            PdfPCell celd1 = new PdfPCell(new Phrase("La Cooperativa de Ahorro y Crédito " + objUse.SNomEmp
            + " que en adelante  se  denominará la “Cooperativa”; y, por otra, el(la) Socio(a) a quién se denominará él/la cuenta ahorrista, "
            + "que al presentar su solicitud de ingreso como socio y al aperturar la cuenta de ahorros se someten a las leyes vigentes en el Ecuador y en especial a la Ley Economía Popular y Solidaria, "
            + "las resoluciones  de la SEPS, El Código Orgánico Monetario y Financiero y al Reglamento  de Ahorros de la Cooperativa. \n\n"

            + "El/La Cuenta Ahorrista declara haber recibido y leído, en este mismo acto, el Reglamento de Ahorros de la Cooperativa "
            + "y acepta y se somete expresamente a cumplirlas condiciones que constan en el mismo.\n\n"

            + "Los depósitos en esta cuenta de ahorros serán en dólares de los Estados Unidos de América, pueden ser en efectivo o cheques, y en las condiciones que la ley y la Cooperativa determine.\n\n"

            + "Por su parte el/la cuenta ahorrista declara que el origen de los fondos entregados a la Cooperativa son lícitos y consecuentemente no provienen de ninguna actividad relacionada con la producción "
            + "consumo, comercialización de sustancias Estupefacientes y Psicotrópicas o cualquier otra actividad tipificada en la ley de sustancias Estupefacientes y  Psicotrópicas o del Financiamiento del Terrorismo. "
            + "La Cooperativa queda expresamente autorizado para obtener de la Superintendencia de Economía Popular y Solidaria, Bancos y Seguros, de las Instituciones "
            + "autorizadas a prestar servicios auxiliares al sistema financiero y otras que tengan relación con la prevención de lavado de dinero la información que ésta considere necesaria. "
            + "Él cuenta ahorrista o socio autoriza expresamente a la Cooperativa a realizar el análisis que considere pertinente e informar documentadamente "
            + "a las autoridades competentes en caso de investigación y/o determinación de transacciones inusuales o sospechosas. \n\n"

            + "El/la cuenta ahorrista exime a la Cooperativa por cualquier futuro inconveniente que se pueda suscitar por si éstas declaraciones son falsas.\n\n"

            + "El/la cuenta ahorrista o socio,  exime a la Cooperativa por el  manejo de su cuenta de ahorros ya sea en las diferentes transacciones de depósitos y retiros  que se efectúen por terceras personas, "
            + "sean estos apoderados o autorizados ya sea en papeleta o carta de autorización suscrita y/o, asumiendo la absoluta responsabilidad sobre los depósitos y retiros.\n\n"

            + "Forma parte de este contrato, el registro de firmas y la autorización de manejo de cuenta de ahorros concedida a favor de la persona designada y el Reglamento de Ahorros.\n\n", letravalor));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd1.Colspan = 3;

            PdfPCell celd2 = new PdfPCell(new Phrase("REGLAMENTO DE APERTURA DE CUENTA DE AHORRO", letraTabla));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_CENTER;
            celd2.Colspan = 3;

            PdfPCell celd3 = new PdfPCell(new Phrase("Artículo 1.- ", letraAzul));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd4 = new PdfPCell(new Phrase("El presente Reglamento rige para los depósitos de ahorro a la vista que se realicen en la Cooperativa de Ahorro y Crédito CREA Ltda., "
            + "ya sea en su oficina o ventanillas legalmente autorizados para operaren el país.", letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd4.Colspan = 2;

            PdfPCell celd5 = new PdfPCell(new Phrase("Artículo 2.- ", letraAzul));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd6 = new PdfPCell(new Phrase("La apertura de una cuenta de ahorro se realizará previo el cumplimiento de todos los requisitos exigidos por la Cooperativa. "
            + "El depósito inicial de una cuenta de ahorro no será inferior al monto mínimo establecido periódicamente por la Cooperativa.\n"
            + "Podrá ser titular de una cuenta de ahorros la persona que solicite ser socio de esta institución y cualquier persona que no tenga impedimento legal.\n"
            + "Las personas discapacitadas podrán abrir una cuenta de ahorro a través de un representante legal.", letravalor));
            celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd6.Colspan = 2;

            PdfPCell celd7 = new PdfPCell(new Phrase("Artículo 3.- ", letraAzul));
            celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd7.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd8 = new PdfPCell(new Phrase("La Cooperativa para conocimiento del público exhibirá en lugares visibles de cada una de sus oficinas, el interés "
            + "que generen los diferentes tipos de cuentas de conformidad con las normas vigentes.", letravalor));
            celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd8.Colspan = 2;

            PdfPCell celd9 = new PdfPCell(new Phrase("Artículo 4.- ", letraAzul));
            celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd9.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd10 = new PdfPCell(new Phrase("Los depósitos efectuados en cheques no podrán ser retirados hasta que el Banco los haga efectivos. "
            + "Si por cualquier circunstancia éstos no fueren efectivizados, la Cooperativa tiene la facultad a debitar de la cuenta el monto de ese depósito, "
            + "los intereses generados las comisiones y gastos en que haya incurrido, todo lo cual acepta expresamente él cuenta ahorrista.", letravalor));
            celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd10.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd10.Colspan = 2;

            PdfPCell celd11 = new PdfPCell(new Phrase("Artículo 5.- ", letraAzul));
            celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd11.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd12 = new PdfPCell(new Phrase("Independiente de los medios electrónicos que pone a disposición del cuenta ahorrista por parte de la Cooperativa "
            + "para que realice operaciones permitidas; el/la cuenta ahorrista podrá realizar depósitos sin la presentación de la libreta de ahorro del titular.\n\n"
            + "Para el retiro de los mismos es indispensable la presentación de la libreta.\n\n"
            + "Es potestativo de la Cooperativa efectuar pagos a terceras personas que se presenten con una orden escrita de autorización debidamente firmada por el titular. "
            + "Las personas analfabetas deberán hacer siempre de manera personal sus retiros.\n\n"
            + "Se considerarán las autorizaciones previas constantes en cartas suscritas con anterioridad en la Cooperativa.", letravalor));
            celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd12.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd12.Colspan = 2;

            PdfPCell celd13 = new PdfPCell(new Phrase("Artículo 6.- ", letraAzul));
            celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd13.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd14 = new PdfPCell(new Phrase("Si una cuenta de ahorro fuere abierta a nombre de dos o más personas, con la fórmula “y” los retiros siempre deberán hacerse con autorización "
            + "de las dos partes; si fuere abierta con la fórmula “o” los retiros podrán realizarse por cualquiera de sus titulares; "
            + "si fuere abierta con la fórmula “y/o” se considerará como una cuenta “o”. En todo caso los pagos realizados por la Cooperativa "
            + "a uno de sus titulares siguiendo sus instrucciones, constituirán prueba plena de descargo de éste frente a los otros titulares.", letravalor));
            celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd14.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd14.Colspan = 2;

            PdfPCell celd15 = new PdfPCell(new Phrase("Artículo 7.- ", letraAzul));
            celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd15.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd16 = new PdfPCell(new Phrase("Él cuenta ahorrista conoce que al realizar la solicitud de Tarjeta de Débito y/o los Servicios Electrónicos, "
            + "la Cooperativa le entregará una clave secreta, la misma que le permitirá accederá retiros de efectivo mediante cajero automático. "
            + "En el caso que él cuenta ahorrista solicite los servicios electrónicos; la Cooperativa le entregará una Clave secreta, "
            + "con la cual podrá realizar consultas por Internet del movimiento de su cuenta de ahorro.\n\n"
            + "El/la cuenta ahorrista acepta que la clave asignada por la Cooperativa y la posteriormente generada por el/la cuenta ahorrista referente a "
            + "la tarjeta de débito o servicios electrónicos;  constituyen la única información para acceder a los servicios brindados por la Cooperativa; "
            + "por lo que el/la cuenta Ahorrista se compromete a ser responsable con el cuidado y uso de la misma, "
            + "y exime a la Cooperativa por los perjuicios que se ocasionen por mal uso de la misma.", letravalor));
            celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd16.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd16.Colspan = 2;


            PdfPCell celd17 = new PdfPCell(new Phrase("Artículo 8.- ", letraAzul));
            celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd17.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd18 = new PdfPCell(new Phrase("En caso de extravío o pérdida de la libreta de ahorro, se deberá dar aviso de inmediato y por escrito a la Cooperativa. "
            + "El titular se someterá a las condiciones exigidas por la ley y las políticas de la Cooperativa para estos casos, "
            + "la Cooperativa entregará una nueva libreta una vez transcurrido el plazo de 2 días después de la notificación o publicación, según sea el caso. "
            + "La Cooperativa no asume responsabilidad   alguna en caso de efectuar pagos con cargo a una cuenta de ahorro cuya libreta haya sido extraviada o perdida, "
            + "si no recibió aviso oportuno de su titular. Si la libreta de ahorro se destruyera o mutilara parcialmente, "
            + "la Cooperativa entregará una nueva previa el cumplimiento de las formalidades establecido por parte la Cooperativa.\n\n"

            + "En caso  de pérdida o sustracción de la  tarjeta de débito o las claves asignadas  por la Cooperativa; o en caso de que terceras personas no "
            + "autorizadas  manipulen  la información del cuenta Ahorrista, debe comunicar a la Cooperativa inmediatamente por medio de un documento escrito; "
            + "él cuenta Ahorrista acepta expresamente  que la Cooperativa no será responsable de ninguna operación realizada dentro de las "
            + "48 horas posteriores a la fecha en que se comunicó  el suceso. ", letravalor));
            celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd18.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd18.Colspan = 2;

            PdfPCell celd19 = new PdfPCell(new Phrase("Artículo 9.- ", letraAzul));
            celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd19.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd20 = new PdfPCell(new Phrase("En caso de fallecimiento del titular de una cuenta de ahorro, la entrega de los valores disponibles se hará de acuerdo con "
            + "la ley y a las políticas de la Cooperativa, previa la presentación de la de posesión efectiva de los bienes del causante.", letravalor));
            celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd20.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd20.Colspan = 2;

            PdfPCell celd21 = new PdfPCell(new Phrase("Artículo 10.- ", letraAzul));
            celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd21.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd22 = new PdfPCell(new Phrase("La Cooperativa queda  autorizado   expresamente  para debitar de estas cuentas, cualquier cantidad por concepto de obligaciones directas o indirectas "
            + "que el cliente o socio haya contraído con la Cooperativa, así como también por gastos, comisiones, impuestos, etc., bastando "
            + "para el efecto la sola afirmación de la Cooperativa respecto a las cantidades debidas.\n\n"
            + "El(la  cuenta  ahorrista   conoce que al autorizar  a la Cooperativa el débito automático  de la cuenta de ahorro por los valores facturados "
            + "y el costo del servicio  de acuerdo  al concepto seleccionado, será por  tiempo indefinido, salvo el caso de existir una orden posterior que Indique lo contrario.\n\n"
            + "Estos valores el/la cuenta ahorrista los podrá identificar solicitando un corte de cuenta cuando lo desee en las Ventanillas de la Cooperativa.", letravalor));
            celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd22.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd22.Colspan = 2;

            PdfPCell celd23 = new PdfPCell(new Phrase("Artículo 11.- ", letraAzul));
            celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd23.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd24 = new PdfPCell(new Phrase("En los casos no previstos en este Reglamento se aplicarán las disposiciones legales pertinentes. "
            + "Este reglamento podrá ser Reformado en cualquier momento por la Cooperativa. \n\n"
            + "El(la) socio(a) o cliente " + txtApelPaterSocio.Text + " " + txtApelMaterSocio.Text + " " + txtNombresSocio.Text
            + " acepta expresamente las reformas a que tengan lugar en lo posterior, así no haya sido expresamente informado sobre éstas.\n\n"
            + "En fe y de conformidad con lo aquí estipulado, firman las partes por duplicado en " + sCiudad + ", " + Convert.ToDateTime(dt.Tables[0].Rows[0]["SING_FECSOLI"].ToString()).ToString("dd/MMMM/yyyy") + "\n\n\n\n"

            + "Por la Cooperativa                       " + txtApelPaterSocio.Text + " " + txtApelMaterSocio.Text + " " + txtNombresSocio.Text + "\n\n\n", letravalor));
            celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd24.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd24.Colspan = 2;

            PdfPCell celd25 = new PdfPCell(new Phrase("DECLARACIÓN DE REGISTRO DE FIRMA\n\n", letraTabla));
            celd25.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd25.HorizontalAlignment = Element.ALIGN_CENTER;
            celd25.Colspan = 3;

            PdfPCell celd26 = new PdfPCell(new Phrase("Yo " + txtApelPaterSocio.Text + " " + txtApelMaterSocio.Text + " " + txtNombresSocio.Text
            + " que en esta fecha " + sCiudad + ", " + Convert.ToDateTime(dt.Tables[0].Rows[0]["SING_FECSOLI"].ToString()).ToString("dd/MMMM/yyyy")
            + " al haber presentado la solicitud de admisión como socio o cliente de la Cooperativa de Ahorro y Crédito “CREA” Ltda., "
            + "que la firma y rúbrica que constan en la solicitud de socio y la que consta en esta suscripción será la que utilizaré dentro de las transacciones de "
            + "depósito y retiro de dinero y más documentos que la Cooperativa requieran sea suscrito por el compareciente, por cuanto es la que uso tanto en mis actos "
            + "y contratos privados y públicos, al ser similar o igual a la que consta en mi cédula de ciudadanía.\n\n\n", letravalor));
            celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd26.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd26.Colspan = 3;

            tsolIng.AddCell(celd);
            tsolIng.AddCell(celd1);
            tsolIng.AddCell(celd2);
            tsolIng.AddCell(celd3);
            tsolIng.AddCell(celd4);
            tsolIng.AddCell(celd5);
            tsolIng.AddCell(celd6);
            tsolIng.AddCell(celd7);
            tsolIng.AddCell(celd8);
            tsolIng.AddCell(celd9);
            tsolIng.AddCell(celd10);
            tsolIng.AddCell(celd11);
            tsolIng.AddCell(celd12);
            tsolIng.AddCell(celd13);
            tsolIng.AddCell(celd14);
            tsolIng.AddCell(celd15);
            tsolIng.AddCell(celd16);
            tsolIng.AddCell(celd17);
            tsolIng.AddCell(celd18);
            tsolIng.AddCell(celd19);
            tsolIng.AddCell(celd20);
            tsolIng.AddCell(celd21);
            tsolIng.AddCell(celd22);
            tsolIng.AddCell(celd23);
            tsolIng.AddCell(celd24);
            tsolIng.AddCell(celd25);
            tsolIng.AddCell(celd26);

            Doc.Add(tsolIng);

            PdfPCell celd27 = new PdfPCell(new Phrase("F.- _________________________________\n"
            + "C.C.- " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
            + txtApelPaterSocio.Text + " " + txtApelMaterSocio.Text + " " + txtNombresSocio.Text + "\n\n\n", letraTabla));
            celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd27.HorizontalAlignment = Element.ALIGN_CENTER;
            celd27.Colspan = 2;

            string sFechaActual = System.DateTime.Now.ToString();

            PdfPCell celd28 = new PdfPCell(new Phrase("Registra Autorización para manejo de cuentas:  SI ____  NO ____ \n"
            + "Fecha :" + sFechaActual + "\n\n\n", letravalor));
            celd28.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd28.HorizontalAlignment = Element.ALIGN_LEFT;
            celd28.Colspan = 2;

            PdfPCell celd29 = new PdfPCell(new Phrase("CARTA DE AUTORIZACIÓN DE MANEJO DE CUENTA\n\n", letraTabla));
            celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd29.HorizontalAlignment = Element.ALIGN_CENTER;
            celd29.Colspan = 2;

            PdfPCell celd30 = new PdfPCell(new Phrase("Yo, " + txtApelPaterSocio.Text + " " + txtApelMaterSocio.Text + " " + txtNombresSocio.Text
            + "Que al haber solicitado ser parte o socio de la Cooperativa de Ahorro y Crédito CREA Ltda., por este documento conste que, eximiendo a la Cooperativa "
            + "de toda responsabilidad por el   manejo de mi cuenta de ahorros,  en las diferentes transacciones de depósitos y retiros, "
            + "el suscrito al autorizar que mi cuenta sea manejada además por el/la señor/a Nombres Autorizados C.C. cedula Autorizado "
            + "en las diferentes transacciones,  asumo la absoluta responsabilidad del retiro y depósitos de dinero de mi indicada cuenta de ahorros, "
            + "por lo que pido se registre en sus sistemas operativos a la persona antes designada para que administre mi cuenta, "
            + "esta autorización es diferente y sin perjuicio a las que t}yo pueda autorizar mediante poder o autorizando papeleta pre impresas, "
            + "para lo cual me someto a las políticas establecidas o que establezca la Cooperativa para los procesos de transacciones de dinero.\n\n\n", letravalor));
            celd30.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd30.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd30.Colspan = 2;

            PdfPCell celd31 = new PdfPCell(new Phrase("F.- _________________________________\n"
            + "C.C.- " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
            + txtApelPaterSocio.Text + " " + txtApelMaterSocio.Text + " " + txtNombresSocio.Text + "\n\n", letraTabla));
            celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd31.HorizontalAlignment = Element.ALIGN_CENTER;
            celd31.Colspan = 2;

            PdfPCell celd32 = new PdfPCell(new Phrase("Oficial que procesa el Registra la Autorización \n\n\n", letravalor));
            celd32.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd32.HorizontalAlignment = Element.ALIGN_LEFT;
            celd32.Colspan = 2;

            PdfPCell celd33 = new PdfPCell(new Phrase("F.- _________________________________\n"
            + objUse.SNomApe, letraTabla));
            celd33.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd33.HorizontalAlignment = Element.ALIGN_CENTER;
            celd33.Colspan = 2;

            tfinf8.AddCell(celd27);
            tfinf8.AddCell(celd28);
            tfinf8.AddCell(celd29);
            tfinf8.AddCell(celd30);
            tfinf8.AddCell(celd31);
            tfinf8.AddCell(celd32);
            tfinf8.AddCell(celd33);

            Doc.Add(tfinf8);

            if (dEp.Tables[0].Rows.Count > 0)
            {

                PdfPCell celdExpPo = new PdfPCell(new Phrase("Expuesto Políticamente: ", letravalor));
                celdExpPo.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdExpPo.HorizontalAlignment = Element.ALIGN_LEFT;
                celdExpPo.Colspan = 1;

                PdfPCell celdExpPo1 = new PdfPCell(new Phrase(sExpoPolitica, letravalor));
                celdExpPo1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdExpPo1.HorizontalAlignment = Element.ALIGN_LEFT;
                celdExpPo1.Colspan = 4;

                tsolIng1.AddCell(celdExpPo);
                tsolIng1.AddCell(celdExpPo1);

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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRESION CONTRATO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRESION CONTRATO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

            }
        }
    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {//  
        ImprimeSolicitud();
    }


    protected void lnkbaja_Click(object sender, EventArgs e)
    {
        Response.Redirect("wcpp20-installer.exe");
    }


    protected void LinkButton1_Click(object sender, EventArgs e)
    {

        string sIP = Request.UserHostAddress;
        string txtFilePath = @"c:\tmpo\trn_" + sIP + ".rtf";

        System.Windows.Forms.RichTextBox rtBox = new System.Windows.Forms.RichTextBox();
        String rtfText = "";
        try
        {
            string s = System.IO.File.ReadAllText(txtFilePath);
            rtBox.Rtf = s;
            rtfText = rtBox.Text;

            rtBox.SelectAll();
            rtBox.Copy();

        }
        catch (Exception ex)
        {
            // your exception handling code
        }
    }

    private void ImpEspecieMonetaria()
    {
        try
        {
            r2d2 r = new r2d2();

            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\EspeciMonetaria_" + sIP + ".pdf";

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt, dtn, dtj, dti, dtc, dtb, dtgen, dtFluFin, dtfirmas;

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            iTextSharp.text.Document Doc = new iTextSharp.text.Document();

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            // writer.PageEvent = new PDFFooter();
            Doc.SetMargins(25, 30, 70, 30);
            Doc.Open();

            PdfContentByte cb = writer.DirectContent;

            //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)
            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.BOLD);
            Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
            Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.NORMAL);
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
            tTitulo.SpacingBefore = 60f;

            PdfPTable tcab1 = new PdfPTable(2);
            tcab1.WidthPercentage = 100;
            tcab1.TotalWidth = page.Width - 90;
            tcab1.HorizontalAlignment = 0;
            float[] widthstcab1 = new float[] { .3f, .5f };
            tcab1.SetWidths(widthstcab1);
            tcab1.SpacingAfter = 10f;
            tcab1.SpacingBefore = 05f;

            PdfPTable tcab2 = new PdfPTable(2);
            tcab2.WidthPercentage = 100;
            tcab2.TotalWidth = page.Width - 90;
            tcab2.HorizontalAlignment = 0;
            tcab2.LockedWidth = true;
            float[] widthstcab2 = new float[] { .5f, .1f };
            tcab2.SetWidths(widthstcab2);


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

            PdfPTable tsolIng2 = new PdfPTable(5);
            tsolIng2.WidthPercentage = 100;
            tsolIng2.HorizontalAlignment = 0;
            float[] widthstsolIng2 = new float[] { .2f, .2f, .2f, .2f, .2f };
            tsolIng2.SetWidths(widthstsolIng2);
            tsolIng2.SpacingAfter = 05f;
            tsolIng2.SpacingBefore = 05f;

            PdfPTable tsolIng3 = new PdfPTable(5);
            tsolIng3.WidthPercentage = 100;
            tsolIng3.HorizontalAlignment = 0;
            float[] widthstsolIng3 = new float[] { .2f, .3f, .2f, .2f, .2f };
            tsolIng3.SetWidths(widthstsolIng3);
            tsolIng3.SpacingAfter = 10f;
            tsolIng3.SpacingBefore = 20f;

            PdfPTable tsolIng4 = new PdfPTable(3);
            tsolIng4.WidthPercentage = 100;
            tsolIng4.TotalWidth = page.Width - 90;
            tsolIng4.HorizontalAlignment = 0;
            float[] widthstsolIng4 = new float[] { .2f, .2f, .2f };
            tsolIng4.SetWidths(widthstsolIng4);
            tsolIng3.SpacingAfter = 20f;
            tsolIng3.SpacingBefore = 05f;

            PdfPTable tsolIng5 = new PdfPTable(4);
            tsolIng5.WidthPercentage = 100;
            tsolIng5.TotalWidth = page.Width - 90;
            tsolIng5.HorizontalAlignment = 0;
            float[] widthstsolIng5 = new float[] { .4f, .1f, .02f, .1f };
            tsolIng5.SetWidths(widthstsolIng5);
            //tsolIng3.SpacingAfter = 10f;

            PdfPTable tsolIng5b = new PdfPTable(3);
            tsolIng5b.WidthPercentage = 100;
            tsolIng5b.TotalWidth = page.Width - 90;
            tsolIng5b.HorizontalAlignment = 0;
            float[] widthstsolIng5b = new float[] { .2f, .3f, .2f };
            tsolIng5b.SetWidths(widthstsolIng5b);

            PdfPTable tsolIng5c = new PdfPTable(2);
            tsolIng5c.WidthPercentage = 100;
            tsolIng5c.TotalWidth = page.Width - 90;
            tsolIng5c.HorizontalAlignment = 0;
            float[] widthstsolIng5c = new float[] { .3f, .3f };
            tsolIng5c.SetWidths(widthstsolIng5c);
            tsolIng5c.SpacingAfter = 10f;
            tsolIng5c.SpacingBefore = 25f;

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

            sError = "";

            string Mensaje;

            DataSet dtSo = (new clsInformacion(objGen)).CargarDatosP_RECUPERA_SOCIOS(txtCodSocio.Text, objUse.SCodigoEmp, out Mensaje, out sError);

            dt = (new clsInformacion(objGen)).p_obtiene_socios_gen(txtCodSocio.Text, objUse.SCodigoEmp, out sError);

            dtn = (new clsInformacion(objGen)).p_bsolingre_natural(txtCodSocio.Text, objUse.SCodigoEmp, out sError);

            dtj = (new clsInformacion(objGen)).p_bsolingre_juridica(objUse.SCodigoEmp, txtCodSocio.Text, out sError);

            dti = (new clsInformacion(objGen)).p_obtiene_ref_personales(txtCodSocio.Text, objUse.SCodigoEmp, out sError);

            dtc = (new clsInformacion(objGen)).p_obtiene_ref_comerciales(txtCodSocio.Text, objUse.SCodigoEmp, out sError);

            dtb = (new clsInformacion(objGen)).p_obtiene_ref_bancarias(txtCodSocio.Text, objUse.SCodigoEmp, out sError);

            dtgen = (new clsInformacion(objGen)).p_bsolingre(txtCodSocio.Text, objUse.SCodigoEmp, out sError);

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

            PdfPCell celltit = new PdfPCell(new Phrase("DATOS GENERALES DEL TENEDOR ", letraTitulos));
            celltit.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celltit.HorizontalAlignment = Element.ALIGN_LEFT;
            tTitulo.AddCell(celltit);

            PdfPCell cellcab1 = new PdfPCell(new Phrase("Lugar y fecha de recepción", letraTabla));
            cellcab1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            cellcab1.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
            cellcab1.HorizontalAlignment = Element.ALIGN_LEFT;
            // cellcab1.Colspan = 2;

            PdfPCell cellcab1a = new PdfPCell(new Phrase(" ", letravalor));
            cellcab1a.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cellcab1a.HorizontalAlignment = Element.ALIGN_LEFT;

            tcab1.AddCell(cellcab1);
            tcab1.AddCell(cellcab1a);

            Doc.Add(tTitulo);
            Doc.Add(tcab1);

            PdfPCell celd0 = new PdfPCell(new Phrase("Identificación", letravalor));
            celd0.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd0.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd0a = new PdfPCell(new Phrase("  : " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString(), letraTitulos));
            celd0a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd0a.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd1 = new PdfPCell(new Phrase("cédula / ruc / pasaporte", letravalor));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd2 = new PdfPCell(new Phrase("  : " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString(), letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd3 = new PdfPCell(new Phrase("Tipo identificación", letravalor));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_LEFT;
            celd3.Colspan = 1;

            PdfPCell celd4 = new PdfPCell(new Phrase("  : " + sTipoIdentificacion, letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_LEFT;


            PdfPCell celd5 = new PdfPCell(new Phrase("Nacionalidad", letravalor));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_LEFT;
            // celd8.Colspan = 2;

            PdfPCell celd6 = new PdfPCell(new Phrase("  : " + dtn.Tables[0].Rows[0]["PAIS"].ToString(), letravalor));
            celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd6.HorizontalAlignment = Element.ALIGN_LEFT;
            // celd8.Colspan = 2;

            PdfPCell celd7 = new PdfPCell(new Phrase("Dirección Permanente", letravalor));
            celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd7.HorizontalAlignment = Element.ALIGN_LEFT;
            celd7.Colspan = 1;

            PdfPCell celd8 = new PdfPCell(new Phrase("  : " + dt.Tables[0].Rows[0]["SING_CALLE_PRIN"].ToString() + " " + dt.Tables[0].Rows[0]["SING_NUMEROCASA"].ToString() + " " + dt.Tables[0].Rows[0]["SING_CALLE_SECU"].ToString(), letravalor));
            celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd8.HorizontalAlignment = Element.ALIGN_LEFT;


            PdfPCell celd9 = new PdfPCell(new Phrase("Teléfonos", letravalor));
            celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd9.HorizontalAlignment = Element.ALIGN_LEFT;
            celd9.Colspan = 1;

            PdfPCell celd10 = new PdfPCell(new Phrase("  : " + dt.Tables[0].Rows[0]["SING_TELEFONOS"].ToString() + " - " + txtCelular.Text, letravalor));
            celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd10.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd11 = new PdfPCell(new Phrase("Dirección e-mail", letravalor));
            celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd11.HorizontalAlignment = Element.ALIGN_LEFT;
            celd11.Colspan = 1;

            PdfPCell celd12 = new PdfPCell(new Phrase("  : " + dtn.Tables[0].Rows[0]["EMAIL"].ToString(), letravalor));
            celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd12.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd13 = new PdfPCell(new Phrase("\nInformación de persona natural o establecimiento que presume le entrego la(s) especie(s) monetaria(s) falcificada(s).\n\n", letraTabla));
            celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd13.HorizontalAlignment = Element.ALIGN_LEFT;
            celd13.Colspan = 2;

            PdfPCell celd14 = new PdfPCell(new Phrase("Nombre de la persona del establecimineto", letravalor));
            celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd14.HorizontalAlignment = Element.ALIGN_LEFT;
            celd14.Colspan = 1;

            PdfPCell celd15 = new PdfPCell(new Phrase("\n", letravalor));
            celd15.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd15.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd15a = new PdfPCell(new Phrase("Dirección de la persona del establecimineto", letravalor));
            celd15a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd15a.HorizontalAlignment = Element.ALIGN_LEFT;
            celd15a.Colspan = 1;

            PdfPCell celd16 = new PdfPCell(new Phrase("\n", letravalor));
            celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd16.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd17 = new PdfPCell(new Phrase("Teléfono de la persona del establecimineto", letravalor));
            celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd17.HorizontalAlignment = Element.ALIGN_LEFT;
            celd17.Colspan = 1;

            PdfPCell celd18 = new PdfPCell(new Phrase("\n", letravalor));
            celd18.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd18.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd19 = new PdfPCell(new Phrase("Ciudad", letravalor));
            celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd19.HorizontalAlignment = Element.ALIGN_LEFT;
            celd19.Colspan = 1;

            PdfPCell celd20 = new PdfPCell(new Phrase("\n", letravalor));
            celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd20.HorizontalAlignment = Element.ALIGN_LEFT;


            PdfPCell celd21 = new PdfPCell(new Phrase("Otros", letravalor));
            celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd21.HorizontalAlignment = Element.ALIGN_LEFT;
            celd21.Colspan = 1;


            PdfPCell celd22 = new PdfPCell(new Phrase("\n", letravalor));
            celd22.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd22.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd23 = new PdfPCell(new Phrase("\nPARA SER LLENADO POR LA INSTITUCIÓN FINANCIERA", letraTabla));
            celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd23.Border = Rectangle.BOTTOM_BORDER;
            celd23.HorizontalAlignment = Element.ALIGN_LEFT;
            celd23.Colspan = 2;



            tsolIng1.AddCell(celd0);
            tsolIng1.AddCell(celd0a);
            tsolIng1.AddCell(celd1);
            tsolIng1.AddCell(celd2);
            tsolIng1.AddCell(celd3);
            tsolIng1.AddCell(celd4);
            tsolIng1.AddCell(celd5);
            tsolIng1.AddCell(celd6);
            tsolIng1.AddCell(celd7);
            tsolIng1.AddCell(celd8);
            tsolIng1.AddCell(celd9);
            tsolIng1.AddCell(celd10);
            tsolIng1.AddCell(celd11);
            tsolIng1.AddCell(celd12);
            tsolIng1.AddCell(celd13);
            tsolIng1.AddCell(celd14);
            tsolIng1.AddCell(celd15);
            tsolIng1.AddCell(celd15a);
            tsolIng1.AddCell(celd16);
            tsolIng1.AddCell(celd17);
            tsolIng1.AddCell(celd18);
            tsolIng1.AddCell(celd19);
            tsolIng1.AddCell(celd20);
            tsolIng1.AddCell(celd21);
            tsolIng1.AddCell(celd22);
            tsolIng1.AddCell(celd23);
            Doc.Add(tsolIng1);

            PdfPCell celd24 = new PdfPCell(new Phrase("Nombre de la Institución Financiera ", letravalor));
            celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd24.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd25 = new PdfPCell(new Phrase(objUse.SNomEmp, letravalor));
            celd25.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd25.HorizontalAlignment = Element.ALIGN_CENTER;
            celd25.Colspan = 2;

            PdfPCell celd26 = new PdfPCell(new Phrase("Codigo de la oficina", letravalor));
            celd26.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd26.Border = Rectangle.LEFT_BORDER;
            celd26.Border = Rectangle.RIGHT_BORDER;
            celd26.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd27 = new PdfPCell(new Phrase(objUse.SCodAge, letravalor));
            celd27.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd27.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd28 = new PdfPCell(new Phrase("Dirección", letravalor));
            celd28.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd28.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd29 = new PdfPCell(new Phrase(" ", letravalor));
            celd29.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd29.HorizontalAlignment = Element.ALIGN_LEFT;
            celd29.Colspan = 2;

            PdfPCell celd30 = new PdfPCell(new Phrase("Teléfono", letravalor));
            celd30.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd30.Border = Rectangle.LEFT_BORDER;
            celd30.Border = Rectangle.RIGHT_BORDER;
            celd30.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd31 = new PdfPCell(new Phrase(" ", letravalor));
            celd31.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd31.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd32 = new PdfPCell(new Phrase("Ciudad", letravalor));
            celd32.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd32.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd33 = new PdfPCell(new Phrase(" ", letravalor));
            celd33.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd33.HorizontalAlignment = Element.ALIGN_LEFT;
            celd33.Colspan = 2;

            PdfPCell celd34 = new PdfPCell(new Phrase(" ", letravalor));
            celd34.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd34.Border = Rectangle.LEFT_BORDER;
            celd34.Border = Rectangle.RIGHT_BORDER;
            celd34.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd35 = new PdfPCell(new Phrase(" ", letravalor));
            celd35.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd35.Border = Rectangle.BOTTOM_BORDER;

            PdfPCell celd36 = new PdfPCell(new Phrase("Nombre de la persona que detecto la especie nonetaria", letravalor));
            celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd36.Border = Rectangle.BOTTOM_BORDER;
            celd36.Border = Rectangle.RIGHT_BORDER;
            celd36.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd36.Colspan = 2;

            PdfPCell celd37 = new PdfPCell(new Phrase(" ", letravalor));
            celd37.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd37.Colspan = 5;

            PdfPCell celd38 = new PdfPCell(new Phrase("Cargo ", letravalor));
            celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd38.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd39 = new PdfPCell(new Phrase(" ", letravalor));
            celd39.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd39.Colspan = 4;

            tsolIng2.AddCell(celd24);
            tsolIng2.AddCell(celd25);
            tsolIng2.AddCell(celd26);
            tsolIng2.AddCell(celd27);
            tsolIng2.AddCell(celd28);
            tsolIng2.AddCell(celd29);
            tsolIng2.AddCell(celd30);
            tsolIng2.AddCell(celd31);
            tsolIng2.AddCell(celd32);
            tsolIng2.AddCell(celd33);
            tsolIng2.AddCell(celd34);
            tsolIng2.AddCell(celd35);
            tsolIng2.AddCell(celd36);
            tsolIng2.AddCell(celd37);
            tsolIng2.AddCell(celd38);
            tsolIng2.AddCell(celd39);
            Doc.Add(tsolIng2);


            PdfPCell celd40 = new PdfPCell(new Phrase("Información sobre billete(s) falso(s) detectado(s)", letraTabla));
            celd40.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd40.HorizontalAlignment = Element.ALIGN_LEFT;
            celd40.Colspan = 5;

            PdfPCell celd41 = new PdfPCell(new Phrase("Fecha de Recepción", letravalor));
            celd41.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd41.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd42 = new PdfPCell(new Phrase("Serie y número (Únicamente en caso de billetes falsificados)", letravalor));
            celd42.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd42.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd43 = new PdfPCell(new Phrase("Denominación", letravalor));
            celd43.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd43.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd44 = new PdfPCell(new Phrase("Año/Emisión (Únicamente en caso de moneda fracionaria)", letravalor));
            celd44.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd44.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd45 = new PdfPCell(new Phrase("Cantidad", letravalor));
            celd45.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd45.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd46 = new PdfPCell(new Phrase(" ", letravalor));
            celd46.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd46.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd47 = new PdfPCell(new Phrase(" ", letravalor));
            celd47.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd47.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd48 = new PdfPCell(new Phrase(" ", letravalor));
            celd48.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd48.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd49 = new PdfPCell(new Phrase(" ", letravalor));
            celd49.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd49.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd50 = new PdfPCell(new Phrase(" ", letravalor));
            celd50.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd50.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd51 = new PdfPCell(new Phrase("En caso de moneda fraccionaria, especificar si la emisión es estadounidense o ecuatoriana.", letravalor));
            celd51.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd51.Border = Rectangle.BOTTOM_BORDER;
            celd51.HorizontalAlignment = Element.ALIGN_CENTER;
            celd51.Colspan = 5;

            tsolIng3.AddCell(celd40);
            tsolIng3.AddCell(celd41);
            tsolIng3.AddCell(celd42);
            tsolIng3.AddCell(celd43);
            tsolIng3.AddCell(celd44);
            tsolIng3.AddCell(celd45);
            tsolIng3.AddCell(celd46);
            tsolIng3.AddCell(celd46);
            tsolIng3.AddCell(celd46);
            tsolIng3.AddCell(celd47);
            tsolIng3.AddCell(celd47);
            tsolIng3.AddCell(celd47);
            tsolIng3.AddCell(celd48);
            tsolIng3.AddCell(celd48);
            tsolIng3.AddCell(celd48);
            tsolIng3.AddCell(celd49);
            tsolIng3.AddCell(celd49);
            tsolIng3.AddCell(celd49);
            tsolIng3.AddCell(celd50);
            tsolIng3.AddCell(celd50);
            tsolIng3.AddCell(celd50);
            tsolIng3.AddCell(celd51);

            Doc.Add(tsolIng3);

            PdfPCell celd52 = new PdfPCell(new Phrase("________________________________\n"
            + "Tenedor Especie Monetaria", letravalor));
            celd52.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd52.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd53 = new PdfPCell(new Phrase("________________________________\n"
            + "Cajero(a)", letravalor));
            celd53.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd53.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd54 = new PdfPCell(new Phrase("________________________________\n"
            + "Supervisor", letravalor));
            celd54.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd54.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd55 = new PdfPCell(new Phrase("El Banco Central del Ecuador procederá a la verificación final de el(los) considerado(s) falsificado(s) "
            + "en un plazo no mayor a quince días laborables contados a partir de su recepción en esa entidad, y que por la tanto, al final de dicho plazo, el tenedor "
            + "original del formulario podrá acercarse a la institución financiera para conocer el resultado de la verificación en caso de que el(los)  billete(s) no "
            + "hubiere(n) sido falso(s).", letravalor));
            celd55.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd55.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd55.Colspan = 3;

            tsolIng4.AddCell(celd52);
            tsolIng4.AddCell(celd53);
            tsolIng4.AddCell(celd54);
            tsolIng4.AddCell(celd55);

            Doc.Add(tsolIng4);

            PdfPCell celd56 = new PdfPCell(new Phrase(" ", letravalor));
            celd56.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd56.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd57 = new PdfPCell(new Phrase("SI", letravalor));
            celd57.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd57.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd58 = new PdfPCell(new Phrase(" ", letravalor));
            celd58.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd58.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd59 = new PdfPCell(new Phrase("NO", letravalor));
            celd59.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd59.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd60 = new PdfPCell(new Phrase("HA TENIDO EL CLIENTE ALGUNA INFORMACIÓN DE FUENTE DEL BILLETE ?", letravalor));
            celd60.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd60.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd61 = new PdfPCell(new Phrase(" ", letravalor));
            celd61.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd61.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd62 = new PdfPCell(new Phrase(" ", letravalor));
            celd62.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd62.Border = Rectangle.RIGHT_BORDER;
            celd62.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd63 = new PdfPCell(new Phrase(" ", letravalor));
            celd63.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd63.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd64 = new PdfPCell(new Phrase("HUBO ALGUNA ACTIVIDAD SOSPECHOSA DE CLIENTE ?", letravalor));
            celd64.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd64.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd65 = new PdfPCell(new Phrase(" ", letravalor));
            celd65.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd65.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd66 = new PdfPCell(new Phrase(" ", letravalor));
            celd66.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd66.Border = Rectangle.RIGHT_BORDER;
            celd66.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd67 = new PdfPCell(new Phrase(" ", letravalor));
            celd67.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd67.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd68 = new PdfPCell(new Phrase("ES CLIENTE HABITUAL DE LA INSTITUCIÓN FINANCIERA ?", letravalor));
            celd68.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd68.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd69 = new PdfPCell(new Phrase(" ", letravalor));
            celd69.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd69.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd70 = new PdfPCell(new Phrase(" ", letravalor));
            celd70.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd70.Border = Rectangle.RIGHT_BORDER;
            celd70.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd71 = new PdfPCell(new Phrase(" ", letravalor));
            celd71.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd71.HorizontalAlignment = Element.ALIGN_CENTER;

            tsolIng5.AddCell(celd56);
            tsolIng5.AddCell(celd57);
            tsolIng5.AddCell(celd58);
            tsolIng5.AddCell(celd59);
            tsolIng5.AddCell(celd60);
            tsolIng5.AddCell(celd61);
            tsolIng5.AddCell(celd62);
            tsolIng5.AddCell(celd63);
            tsolIng5.AddCell(celd64);
            tsolIng5.AddCell(celd65);
            tsolIng5.AddCell(celd66);
            tsolIng5.AddCell(celd67);
            tsolIng5.AddCell(celd68);
            tsolIng5.AddCell(celd69);
            tsolIng5.AddCell(celd70);
            tsolIng5.AddCell(celd71);

            PdfPCell celd72 = new PdfPCell(new Phrase(" ", letravalor));
            celd72.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72.HorizontalAlignment = Element.ALIGN_CENTER;
            celd72.Border = Rectangle.BOTTOM_BORDER;
            celd72.Colspan = 4;

            PdfPCell celd73 = new PdfPCell(new Phrase("OBSERVACIONES:", letravalor));
            celd73.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd73.HorizontalAlignment = Element.ALIGN_LEFT;
            celd73.Colspan = 4;

            PdfPCell celd74 = new PdfPCell(new Phrase(" ", letravalor));
            celd74.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd74.HorizontalAlignment = Element.ALIGN_LEFT;
            celd74.Colspan = 4;

            PdfPCell celd75 = new PdfPCell(new Phrase("Favor especificar una dirección de correo electrónico de Supervisor o Jefe de la Institución Financiera "
            + "para que el Banco Central del Ecuador de a conocer el informe sobre el resultado de la verificación realizada en referencia al presente formulario.\n\n", letravalor));
            celd75.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd75.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd75.Border = Rectangle.BOTTOM_BORDER;
            celd75.Colspan = 4;

            tsolIng5.AddCell(celd72);
            tsolIng5.AddCell(celd73);
            tsolIng5.AddCell(celd74);
            tsolIng5.AddCell(celd75);
            Doc.Add(tsolIng5);

            PdfPCell celd76 = new PdfPCell(new Phrase("Nombre del Supervisor / Jefe de Oficina ", letravalor));
            celd76.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd76.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd76a = new PdfPCell(new Phrase(" ", letravalor));
            celd76a.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd76a.HorizontalAlignment = Element.ALIGN_LEFT;
            celd76a.Colspan = 3;

            PdfPCell celd77 = new PdfPCell(new Phrase("Cargo", letravalor));
            celd77.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd77.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd78 = new PdfPCell(new Phrase(" ", letravalor));
            celd78.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd78.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd78.Colspan = 3;

            PdfPCell celd79 = new PdfPCell(new Phrase("e-mail", letravalor));
            celd79.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd79.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd80 = new PdfPCell(new Phrase(" ", letravalor));
            celd80.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd80.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd80.Colspan = 3;

            tsolIng5b.AddCell(celd76);
            tsolIng5b.AddCell(celd76a);
            tsolIng5b.AddCell(celd77);
            tsolIng5b.AddCell(celd78);
            tsolIng5b.AddCell(celd79);
            tsolIng5b.AddCell(celd80);
            Doc.Add(tsolIng5b);

            PdfPCell celd81 = new PdfPCell(new Phrase("________________________________\n"
            + "Cajero(a)", letravalor));
            celd81.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd81.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd82 = new PdfPCell(new Phrase("________________________________\n"
            + "Supervisor", letravalor));
            celd82.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd82.HorizontalAlignment = Element.ALIGN_CENTER;

            tsolIng5c.AddCell(celd81);
            tsolIng5c.AddCell(celd82);
            Doc.Add(tsolIng5c);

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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRESION ESPECIE MONETARIA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRESION ESPECIE MONETARIA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

            }
        }

    }

    protected void dpNacSocio_TextChanged(object sender, EventArgs e)
    {

        /*//////////////////////////////////////////////////////////////////////////////////////////////
         /////////////////////////////CODIGO AGREGADO///////////////////////////////////////////////////
         //////////////////////////////////////////////////////////////////////////////////////////////*/
        string fecha;
        try
        {
            fecha = System.DateTime.Now.ToString("dd/MM/yyyy");
            DateTime fecha1 = Convert.ToDateTime(dpNacSocio.Text);
            DateTime fecha2 = Convert.ToDateTime(fecha);

            if (fecha1 > fecha2)
            {

                OKMessageBox1.ShowMessage("La Fecha de Nacimiento del Socio no tiene que ser Mayor a la Actual...");
                dpNacSocio.Text = null;

                ddlEsCivilSocio.Enabled = false;
                ddlGeneroSocio.Enabled = false;
                P1.Enabled = false;
                P2.Enabled = false;
                P3.Enabled = false;
                P4.Enabled = false;

                pUbicacion.Enabled = false;
                pRbancarias.Enabled = false;
                pRcomerciales.Enabled = false;
                pRpersonales.Enabled = false;
                btnGuardar.Enabled = false;
            }

            else
            {
                if (dpNacSocio.Text.Length != 0)
                {
                    DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select f_edad_anios(to_date('" + dpNacSocio.Text + "','dd/mm/yyyy'), sysdate) edad from dual ", out sError));
                    if (sError.Length == 0)
                    {
                        if (int.Parse(ds.Tables[0].Rows[0]["EDAD"].ToString()) >= 18)
                        {
                            ddlEdadSocio.SelectedValue = "1";
                            btnBuscaRepresentante.Visible = false;
                        }
                        else
                        {
                            ddlEdadSocio.SelectedValue = "2";
                            btnBuscaRepresentante.Visible = true;
                        }
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CALCULAR EDAD", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CALCULAR EDAD");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                        }
                    }
                }

                ddlEsCivilSocio.Enabled = true;
                if (ddlEdadSocio.SelectedValue.ToString().Equals("2"))
                {
                    ddlEsCivilSocio.SelectedValue = "2";
                    ddlEsCivilSocio_TextChanged(null, null);
                }

                ddlGeneroSocio.Enabled = true;
                P1.Enabled = true;
                P2.Enabled = true;
                P3.Enabled = true;
                P4.Enabled = true;

                pUbicacion.Enabled = true;
                pRbancarias.Enabled = true;
                pRcomerciales.Enabled = true;
                pRpersonales.Enabled = true;
                btnGuardar.Enabled = true;

                if (modo.Text == "e")
                    btnGuardar.Enabled = true;


            }
        }
        catch { };
    }
    protected void dpFechaNacConyuge_TextChanged(object sender, EventArgs e)
    {

        /*//////////////////////////////////////////////////////////////////////////////////////////////
         /////////////////////////////CODIGO AGREGADO///////////////////////////////////////////////////
         //////////////////////////////////////////////////////////////////////////////////////////////*/
        string fecha;
        try
        {
            fecha = System.DateTime.Now.ToString("dd/MM/yyyy");
            DateTime fecha1 = Convert.ToDateTime(dpFechaNacConyuge.Text);
            DateTime fecha2 = Convert.ToDateTime(fecha);

            if (fecha1 > fecha2)
            {

                OKMessageBox1.ShowMessage("La Fecha de Nacimiento no tiene que ser Mayor a la Actual...");
                dpFechaNacConyuge.Text = null;

                P3.Enabled = false;
                P4.Enabled = false;

                pUbicacion.Enabled = false;
                pRbancarias.Enabled = false;
                pRcomerciales.Enabled = false;
                pRpersonales.Enabled = false;
                btnGuardar.Enabled = false;
            }
            else
            {
                P3.Enabled = true;
                P4.Enabled = true;

                pUbicacion.Enabled = true;
                pRbancarias.Enabled = true;
                pRcomerciales.Enabled = true;
                pRpersonales.Enabled = true;
                btnGuardar.Enabled = true;
            }
        }
        catch { }
    }
    protected void dpFechaNacRep1_TextChanged(object sender, EventArgs e)
    {
        string fecha;
        try
        {
            fecha = System.DateTime.Now.ToString("dd/MM/yyyy");
            DateTime fecha1 = Convert.ToDateTime(dpFechaNacRep1.Text);
            DateTime fecha2 = Convert.ToDateTime(fecha);

            if (fecha1 > fecha2)
            {

                OKMessageBox1.ShowMessage("La Fecha de Nacimiento del Representante 1 no tiene que ser Mayor a la Actual...");
                dpFechaNacRep1.Text = null;
                P11.Enabled = false;
                P22.Enabled = false;
                P33.Enabled = false;

                pUbicacion.Enabled = false;
                pRbancarias.Enabled = false;
                pRcomerciales.Enabled = false;
                pRpersonales.Enabled = false;
                btnGuardar.Enabled = false;
            }
            else
            {
                P11.Enabled = true;
                P22.Enabled = true;
                P33.Enabled = true;

                pUbicacion.Enabled = true;
                pRbancarias.Enabled = true;
                pRcomerciales.Enabled = true;
                pRpersonales.Enabled = true;
                btnGuardar.Enabled = true;
            }
        }
        catch { };
    }
    protected void dpFechaNacRep2_TextChanged(object sender, EventArgs e)
    {
    }
    protected void dpNacRep3_TextChanged(object sender, EventArgs e)
    {
        /*//////////////////////////////////////////////////////////////////////////////////////////////
         /////////////////////////////CODIGO AGREGADO///////////////////////////////////////////////////
         //////////////////////////////////////////////////////////////////////////////////////////////*/
        string fecha;
        try
        {
            fecha = System.DateTime.Now.ToString("dd/MM/yyyy");
            DateTime fecha1 = Convert.ToDateTime(dpNacRep3.Text);
            DateTime fecha2 = Convert.ToDateTime(fecha);

            if (fecha1 > fecha2)
            {

                OKMessageBox1.ShowMessage("La Fecha de Nacimiento del Representante 1 no tiene que ser Mayor a la Actual...");
                dpNacRep3.Text = null;

                P111.Enabled = false;
                P222.Enabled = false;
                P333.Enabled = false;

                pUbicacion.Enabled = false;
                pRbancarias.Enabled = false;
                pRcomerciales.Enabled = false;
                pRpersonales.Enabled = false;
                btnGuardar.Enabled = false;
            }
            else
            {
                P111.Enabled = true;
                P222.Enabled = true;
                P333.Enabled = true;

                pUbicacion.Enabled = true;
                pRbancarias.Enabled = true;
                pRcomerciales.Enabled = true;
                pRpersonales.Enabled = true;
                btnGuardar.Enabled = true;
            }
        }
        catch { };
    }
    protected void dpNacRep4_TextChanged(object sender, EventArgs e)
    {

    }

    protected void grdSocioTipRubros_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "agregar")
        {
            try
            {
                for (int i = 0; i < grdSocioTipRubros.Rows.Count; i++)
                    grdSocioTipRubros.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                lblCodR.Text = ((Label)grdSocioTipRubros.Rows[rowNum].FindControl("lblCodRubroGRD")).Text;
                int c = int.Parse(lblCodR.Text);

                for (int j = 0; j < grdSocioAgregaRub.Rows.Count; j++)
                {
                    if (((Label)grdSocioTipRubros.Rows[rowNum].FindControl("lblCodRubroGRD")).Text == ((Label)grdSocioAgregaRub.Rows[j].FindControl("lblCodRubSocioGRD")).Text)
                    {
                        OKMessageBox1.ShowMessage("El Rubro ya Existe...");
                        return;
                    }
                }

                DataTable dtDetalle = (DataTable)ViewState["detalle"];

                dtDetalle.Rows.Add(((Label)grdSocioTipRubros.Rows[rowNum].FindControl("lblCodRubroGRD")).Text,
                                   ((Label)grdSocioTipRubros.Rows[rowNum].FindControl("lblDescripcionRubGRD")).Text,
                                   ((TextBox)grdSocioTipRubros.Rows[rowNum].FindControl("txtValorGRD")).Text,
                                   ((Label)grdSocioTipRubros.Rows[rowNum].FindControl("lblFecCargarGRD")).Text);
                ViewState["detalle"] = dtDetalle;
                grdSocioAgregaRub.DataSource = dtDetalle;
                grdSocioAgregaRub.DataBind();

                grdSocioTipRubros.SelectedRowStyle.ForeColor = System.Drawing.Color.Yellow;

            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GREGAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GREGAR");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }
        }
    }
    protected void grdSocioAgregaRub_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                DataTable dtDetalle = (DataTable)ViewState["detalle"];
                dtDetalle.Rows.RemoveAt(rowNum);
                ViewState["detalle"] = dtDetalle;
                grdSocioAgregaRub.DataSource = dtDetalle;
                grdSocioAgregaRub.DataBind();
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DATOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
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

                txtCodSubActi.Text = ((Label)grdSectores.SelectedRow.FindControl("lblCodigo")).Text;
                txtDescSector.Text = ((Label)grdSectores.SelectedRow.FindControl("lblDescripcion")).Text;

                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet dti = (new clsInformacion(objGen)).devuelveSubSectorActividadIngresoSocio(txtCodSubActi.Text, out sError);
                ddlSubCodOcupaInd.DataSource = dti.Tables[0];
                ddlSubCodOcupaInd.DataTextField = "DESCRIPCION";
                ddlSubCodOcupaInd.DataValueField = "CODIGO";
                ddlSubCodOcupaInd.DataBind();
                ddlSubCodOcupaInd_TextChanged(null, null);
                ddlSubCodOcupaInd.Focus();
            }
            if (lblbandera.Text == "2")
            {
                grdSectores.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

                txtCodSubActi2.Text = ((Label)grdSectores.SelectedRow.FindControl("lblCodigo")).Text;
                txtDescSectorJur.Text = ((Label)grdSectores.SelectedRow.FindControl("lblDescripcion")).Text;

                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet dti = (new clsInformacion(objGen)).devuelveSubSectorActividadIngresoSocio(txtCodSubActi2.Text, out sError);
                ddlSubCodOcupaInd2.DataSource = dti.Tables[0];
                ddlSubCodOcupaInd2.DataTextField = "DESCRIPCION";
                ddlSubCodOcupaInd2.DataValueField = "CODIGO";
                ddlSubCodOcupaInd2.DataBind();
                ddlSubCodOcupaInd2_TextChanged(null, null);

            }
            else
            {
                grdSectores.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

                txtCodSubActi2.Text = ((Label)grdSectores.SelectedRow.FindControl("lblCodigo")).Text;
                txtDescSectorJur.Text = ((Label)grdSectores.SelectedRow.FindControl("lblDescripcion")).Text;

                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet dti = (new clsInformacion(objGen)).devuelveSubSectorActividadIngresoSocio(txtCodSubActi3.Text, out sError);
                ddlSubCodOcupaInd3.DataSource = dti.Tables[0];
                ddlSubCodOcupaInd3.DataTextField = "DESCRIPCION";
                ddlSubCodOcupaInd3.DataValueField = "CODIGO";
                ddlSubCodOcupaInd3.DataBind();
                ddlSubCodOcupaInd3_TextChanged(null, null);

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

            }
        }

    }

    protected void brnSectorJur_Click(object sender, EventArgs e)
    {
        lblbandera.Text = "";
        lblbandera.Text = "2";
        ModalPopupExtender7.Show();

    }
    protected void btnLicitud_Click(object sender, EventArgs e)
    {

        if (lblCU.Text.Length != 0)
        {
            Response.Redirect("~/impresiones/rptImprConcep.aspx?valor1=" + lblCU.Text
                              + "&sNumC=" + lblNumCuenta.Text
                              + "&sProd=" + lblCodigoProducto.Text
                              + "&sMod=1"
                              + "&sCodSocio=" + txtCodSocio.Text
                              + "&sSaldoTransa=" + lblSaldoTransa.Text
                              + "&sConcepto=" + lblConcepto.Text
                              + "&sCodTransa=" + lblCodTransa.Text
                              + "&sEfectivo=" + lblefectivo.Text
                              + "&sCheque=" + lblcheque.Text
                              + "&sSecuenciaLicitud=" + lblSecuenciaLicitud.Text);

        }
    }

    protected void txtUbiTipoId3_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string sContinua, sMensaje, sPv_Error;

            objGeneral objGen = (objGeneral)Session["servidor"];
            string ds = (new clsInformacion(objGen)).MuestaMensajes(((objUsario)Session["usuarios"]).SCodigoEmp, "0", txtUbiTipoId3.Text, out sContinua, out sMensaje, out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    if (sMensaje.Length != 0)
                        OKMessageBox1.ShowMessage(sMensaje, "MENSAJE 1");
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : MUESTRA MENSAJES", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : MUESTRA MENSAJES");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : MUESTRA MENSAJES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : MUESTRA MENSAJES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : MUESTRA MENSAJES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : MUESTRA MENSAJES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

            }
        }
    }

    protected void ddlGrupoOrg2_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtGrupoOrg1.Text = ddlGrupoOrg2.SelectedValue;
    }

    protected void ddlTipoIDRepre1_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoIDRep1.Text = ddlTipoIDRepre1.SelectedValue;
    }

    protected void ddlTipoIDRepre2_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoIDRepre2.Text = ddlTipoIDRepre2.SelectedValue;
    }

    protected void ddlTipoIdConyRepre_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTIpoIDConyRepre.Text = ddlTipoIdConyRepre.SelectedValue;
    }

    protected void ddlClasePersona_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtClasePersona1.Text = ddlClasePersona.SelectedValue;
    }

    protected void btnBuscarLugares_Click(object sender, EventArgs e)
    {
        btnBuscarLugares_ModalPopupExtender.Show();
    }

    protected void btnBuscarLugarNaci_Click(object sender, EventArgs e)
    {
        btnBuscarLugarNaci_ModalPopupExtender.Show();
    }

    protected void btnBuscaLugarUbi_Click(object sender, EventArgs e)
    {
        btnBuscaLugarUbi_ModalPopupExtender.Show();
        txtCallePrinc.Focus();
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("ingresosocios.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        GrabarSolicitud(null, null);

        pnlDireccion.Enabled = false;
        txtCelular.Enabled = false;
        //ddlTipoReesidencia.Enabled = false;
    }

    protected void btnImprimirSoliSocio_Click(object sender, EventArgs e)
    {
        if (lblImprimir.Text != "S")
        {
            OKMessageBox1.ShowMessage("Ud. no tiene permisos para Imprimir.<br>" +
                                      "Informar a Sistemas.");
            return;
        }

        ImprimeSolicitud();
    }

    protected void btnImprimeEspMonetaria_Click(object sender, EventArgs e)
    {
        ImpEspecieMonetaria();
    }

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
                    ddlValidaSocio2.SelectedValue = "C";
                    ddlValidaSocio2_TextChanged(null, null);
                    txtValidaSocio3.Text = txtCedualRucRC.Text;
                    txtValidaSocio3_TextChanged(null, null);

                    if (lblBandValSocio.Text == "1")
                        return;

                    txtApelPaterSocio.Text = ds.Tables[0].Rows[0]["APELLIDO_PAT"].ToString();
                    txtApelMaterSocio.Text = ds.Tables[0].Rows[0]["APELLIDO_MAT"].ToString();
                    txtNombresSocio.Text = ds.Tables[0].Rows[0]["NOMBRE1"].ToString() + " " + ds.Tables[0].Rows[0]["NOMBRE2"].ToString();

                    txtLugarNaciSocCod.Text = ds.Tables[0].Rows[0]["CODIGO_LUGAR_NACI"].ToString();
                    txtLugarNaciSocDes.Text = ds.Tables[0].Rows[0]["LUGAR_NACIMIENTO"].ToString();

                    dpNacSocio.Text = ds.Tables[0].Rows[0]["FECHA_NACIMIENTO"].ToString();

                    ddlEsCivilSocio.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_ESTADO_CIVIL"].ToString();
                    ddlEsCivilSocio_TextChanged(null, null);

                    ddlEdadSocio.SelectedValue = ds.Tables[0].Rows[0]["TIPO_EDAD"].ToString();
                    ddlEdadSocio_TextChanged(null, null);

                    ddlGeneroSocio.SelectedValue = ds.Tables[0].Rows[0]["GENERO"].ToString();
                    ddlGeneroSocio_TextChanged(null, null);

                    ddlNivelInstSocio2.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_INSTRUCCION"].ToString();
                    ddlNivelInstSocio2_TextChanged(null, null);

                    ddlProfesionSocio2.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_PROFESION"].ToString();
                    ddlProfesionSocio2_TextChanged(null, null);

                    TxtObsProfesion.Text = ds.Tables[0].Rows[0]["PROFESION"].ToString();

                    txtLugarUbicaCod.Text = ds.Tables[0].Rows[0]["CODIGO_DOMICILIO"].ToString();
                    txtLugarUbicaCod_TextChanged(null, null);
                    txtLugarUbicaDes.Text = ds.Tables[0].Rows[0]["DOMICILIO"].ToString();

                    txtCallePrinc.Text = ds.Tables[0].Rows[0]["CALLE"].ToString();

                    txtNumCasa.Text = ds.Tables[0].Rows[0]["NUMERO_CASA"].ToString();

                    //****DATOS DEL CONYUGE**
                    txtNombreConyuge.Text = ds.Tables[0].Rows[0]["NOBRE1_CONY"].ToString() + " " + ds.Tables[0].Rows[0]["NOBRE2_CONY"].ToString();
                    txtApelPatConyuge.Text = ds.Tables[0].Rows[0]["APELLIDO_PAT_CONY"].ToString();
                    txtApelMatConyuge.Text = ds.Tables[0].Rows[0]["APELLIDO_MAT_CONY"].ToString();

                    ImgFotoFirma.ImageUrl = "";
                    ImgFotoSocio.ImageUrl = "";
                    if (chkCodigoDactilar.Checked == true)
                    {
                        Byte[] bytes = ((byte[])(ds.Tables[0].Rows[0]["FIRMA"]));
                        string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                        ImgFotoFirma.ImageUrl = "data:image/png;base64," + base64String;

                        Byte[] bytes1 = ((byte[])(ds.Tables[0].Rows[0]["FOTOGRAFIA"]));
                        string base64String1 = Convert.ToBase64String(bytes1, 0, bytes1.Length);
                        ImgFotoSocio.ImageUrl = "data:image/png;base64," + base64String1;
                    }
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
                        ModalPopupExtender1.Show();
                        lblMensajeRC.Text = "Tiene que ingresar el Número de Cédula o RUC.";
                        return;
                    }


                    if (ds.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString().Length == 0 || ds.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString().Length == 0 ||
                       ds.Tables[0].Rows[0]["USUARIO"].ToString().Length == 0 || ds.Tables[0].Rows[0]["CONTRASENA"].ToString().Length == 0)
                    {
                        lblMensajeRC.Text = "Tiene que configurar los parámetros en la tabla --SIFV_PARAM_REGISTRO_CIVIL--";
                        return;
                    }

                    if (chkCodigoDactilar.Checked == true)//---RECUPERA LA INFORMACION POR EL NUMERO DE CEDULA Y CODIGO DACTILAR
                    {
                        if (txtCodigoDactilarRC.Text.Length == 0)
                        {
                            ModalPopupExtender1.Show();
                            lblMensajeRC.Text = "Tiene que Ingresar el Codigo Dactilar.";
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
                                            ModalPopupExtender1.Show();
                                            //lblMensajeRC.Text = sEtiqueta + "<br>" + sMensajeError;

                                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                            if (sMensajeErrorAUDI.Length == 0)
                                            {
                                                lblMensajeRC.Text = sEtiqueta + "<br>" + sMensajeAUDI;
                                                return;
                                            }
                                            else
                                            {
                                                lblMensajeRC.Text = sEtiqueta + "<br>" + sMensajeErrorAUDI;
                                                return;
                                            }
                                        }

                                        ModalPopupExtender1.Show();
                                        lblMensajeRC.Text = "Consulta realizada con Exito...";
                                    }
                                    else
                                    {
                                        ModalPopupExtender1.Show();
                                        //lblMensajeRC.Text = "MENSAJE_BD : GUARDAR DATOS REGISTRO CIVIL<br>" + sPV_Error;

                                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DATOS REGISTRO CIVIL", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                        if (sMensajeErrorAUDI.Length == 0)
                                        {
                                            lblMensajeRC.Text = "MENSAJE_BD : GUARDAR DATOS REGISTRO CIVIL<br>" + sMensajeAUDI;
                                            return;
                                        }
                                        else
                                        {
                                            lblMensajeRC.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                                            return;
                                        }
                                    }
                                }
                                else
                                {
                                    ModalPopupExtender1.Show();
                                    //lblMensajeRC.Text = "ERROR : GUARDAR DATOS REGISTRO CIVIL<br>" + sError;

                                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DATOS REGISTRO CIVIL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                    if (sMensajeErrorAUDI.Length == 0)
                                    {
                                        lblMensajeRC.Text = "ERROR : GUARDAR DATOS REGISTRO CIVIL<br>" + sMensajeAUDI;
                                        return;
                                    }
                                    else
                                    {
                                        lblMensajeRC.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                                        return;
                                    }
                                }
                            }
                            else
                            {
                                ModalPopupExtender1.Show();
                                lblMensajeRC.Text = "MENSAJE ERROR: REGISTRO CIVIL<br>" + sError;
                            }
                        }
                        else
                        {
                            ModalPopupExtender1.Show();
                            //lblMensajeRC.Text = "Exception : CAPA clsRegistroCivil<br>" + sErrorCapa;
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CAPA clsRegistroCivil", "" + sErrorCapa, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                lblMensajeRC.Text = "Exception : CAPA clsRegistroCivil<br>" + sMensajeAUDI;
                                return;
                            }
                            else
                            {
                                lblMensajeRC.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;

                            }
                        }

                    }
                    else//----RECUPERA LA INFORAMCION POR EL NUMERO DE CEDULA
                    {
                        ClaseRegistroCIVIL.BusquedaPorCedula(ds.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString(),
                                                                    ds.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString(),
                                                                    ds.Tables[0].Rows[0]["USUARIO"].ToString(),
                                                                    ds.Tables[0].Rows[0]["CONTRASENA"].ToString(), txtCedualRucRC.Text,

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
                                            ModalPopupExtender1.Show();
                                            /*lblMensajeRC.Text = sEtiqueta + "<br>" + sMensajeError;
                                            return;*/

                                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                            if (sMensajeErrorAUDI.Length == 0)
                                            {
                                                lblMensajeRC.Text = sEtiqueta + "<br>" + sMensajeAUDI;
                                                return;
                                            }
                                            else
                                            {
                                                lblMensajeRC.Text = sEtiqueta + "<br>" + sMensajeErrorAUDI;
                                                return;
                                            }
                                        }

                                        ModalPopupExtender1.Show();
                                        lblMensajeRC.Text = "Consulta realizada con Exito...";
                                    }
                                    else
                                    {
                                        ModalPopupExtender1.Show();
                                        //lblMensajeRC.Text = "MENSAJE_BD : GUARDAR DATOS REGISTRO CIVIL<br>" + sPV_Error;

                                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DATOS REGISTRO CIVIL", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                        if (sMensajeErrorAUDI.Length == 0)
                                        {
                                            lblMensajeRC.Text = "MENSAJE_BD : GUARDAR DATOS REGISTRO CIVIL<br>" + sMensajeAUDI;
                                            return;
                                        }
                                        else
                                        {
                                            lblMensajeRC.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                                            return;
                                        }
                                    }
                                }
                                else
                                {
                                    ModalPopupExtender1.Show();
                                    //lblMensajeRC.Text = "ERROR : GUARDAR DATOS REGISTRO CIVIL<br>" + sError;

                                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DATOS REGISTRO CIVIL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                    if (sMensajeErrorAUDI.Length == 0)
                                    {
                                        lblMensajeRC.Text = "ERROR : GUARDAR DATOS REGISTRO CIVIL<br>" + sMensajeAUDI;
                                        return;
                                    }
                                    else
                                    {
                                        lblMensajeRC.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                                        return;
                                    }
                                }
                            }
                            else
                            {
                                ModalPopupExtender1.Show();
                                lblMensajeRC.Text = "MENSAJE ERROR: REGISTRO CIVIL<br>" + sError;
                            }
                        }
                        else
                        {
                            ModalPopupExtender1.Show();
                            //lblMensajeRC.Text = "Exception : CAPA clsRegistroCivil<br>" + sErrorCapa;
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CAPA clsRegistroCivil", "" + sErrorCapa, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                lblMensajeRC.Text = "Exception : CAPA clsRegistroCivil<br>" + sMensajeAUDI;
                                return;
                            }
                            else
                            {
                                lblMensajeRC.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;

                            }
                        }
                    }
                }
                else
                {
                    ModalPopupExtender1.Show();
                    //lblMensajeRC.Text = "MENSAJE_BD : OBTENER DATOS ACCESO<br>" + sPV_Error;

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : OBTENER DATOS ACCESO", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        lblMensajeRC.Text = "MENSAJE_BD : OBTENER DATOS ACCESO<br>" + sMensajeAUDI;
                        return;
                    }
                    else
                    {
                        lblMensajeRC.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                        return;
                    }
                }
            }
            else
            {
                ModalPopupExtender1.Show();
                lblMensajeRC.Text = "ERROR : OBTENER DATOS ACCESO<br>" + sError;
            }
        }
        catch (Exception ex)
        {
            ModalPopupExtender1.Show();

            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA REGISTRO CIVIL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeRC.Text = "Exception : CONSULTA REGISTRO CIVIL <br>" + sMensajeAUDI;
                return;
            }
            else
            {
                lblMensajeRC.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;

            }
        }
    }

    void omb_SI3ButtonPressed(object sender, EventArgs args)
    {
        ConsultaRegistroCivil();
    }

    void omb_NO3ButtonPressed(object sender, EventArgs args)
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
        chkCodigoDactilar.Checked = true;
        chkCodigoDactilar_CheckedChanged(null, null);

        ModalPopupExtender1.Show();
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
                    SINOMessageBox3.ShowMessage(sMensajeConsulta + "<br>" + "¿Desea realizar la consulta nuevamente?");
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

            OKMessageBox1.ShowMessage("AL MOMENTO EL SERVICIO NO SE ENCUENTRA DISPONIBLE.");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VERIFICA DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);


            /*OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de Verificar la Información" + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea, "Exception : VERIFICA DATOS");*/
        }
    }

    protected void btnImprimirContaratoIngre_Click(object sender, EventArgs e)
    {
        ImprimirContratoIngreso();
    }

    protected void chkCodigoDactilar_CheckedChanged(object sender, EventArgs e)
    {
        txtCodigoDactilarRC.Text = "";
        if (chkCodigoDactilar.Checked == true)
            txtCodigoDactilarRC.Enabled = true;
        else
            txtCodigoDactilarRC.Enabled = false;

        ModalPopupExtender1.Show();
    }


    protected void ddlResideEEUU_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlResideEEUU.SelectedValue == "S")
            {
                short i = 3;
                grdResidFiscal.TabIndex = i++;
                SetInitialRow3();
            }
            else
            {
                short m = 0;
                grdResidFiscal.TabIndex = m++;
                grdResidFiscal.DataSource = null;
                grdResidFiscal.DataBind();
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RESIDENCIA FISCAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RESIDENCIA FISCAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

            }
        }
    }

    protected void ddlPersonaEEUU_SelectedIndexChanged1(object sender, EventArgs e)
    {
        try
        {
            if (ddlPersonaEEUU.SelectedValue == "S")
            {
                lbldescPreg1.Visible = true;
                txtIdPersEEUU.Visible = true;
                txtIdPersEEUU.Focus();
            }
            else
            {
                lbldescPreg1.Visible = false;
                txtIdPersEEUU.Visible = false;
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : PERSONA EEUU", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : PERSONA EEUU");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

            }
        }
    }


    private void AddNewRowToGrid3()
    {
        if (ViewState["CurrentTable4"] != null)
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable4"];
            DataRow drCurrentRow = null;

            if (dtCurrentTable.Rows.Count > 0)
            {
                drCurrentRow = dtCurrentTable.NewRow();

                dtCurrentTable.Rows.Add(drCurrentRow);
                //Store the current data to ViewState
                ViewState["CurrentTable4"] = dtCurrentTable;

                for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                {
                    //extract the DropDownList Selected Items
                    TextBox box0 = (TextBox)grdResidFiscal.Rows[i].Cells[0].FindControl("txtCodPaisgrd");
                    TextBox box1 = (TextBox)grdResidFiscal.Rows[i].Cells[1].FindControl("txtPais");
                    TextBox box2 = (TextBox)grdResidFiscal.Rows[i].Cells[2].FindControl("txtidentificacion");

                    // Update the DataRow with the DDL Selected Items
                    dtCurrentTable.Rows[i]["CodigoPais"] = ((TextBox)grdResidFiscal.Rows[i].FindControl("txtCodPaisgrd")).Text;
                    dtCurrentTable.Rows[i]["Pais"] = box1.Text;
                    dtCurrentTable.Rows[i]["Identificación"] = box2.Text;
                }

                //Rebind the Grid with the current data
                grdResidFiscal.DataSource = dtCurrentTable;
                grdResidFiscal.DataBind();
            }
        }
        else
        {
            Response.Write("vacio..");
        }

        //Set Previous Data on Postbacks
        SetPreviousData3();
    }
    private void AddNewRowToGrid4()
    {
        if (ViewState["CurrentTable5"] != null)
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable5"];
            DataRow drCurrentRow = null;

            if (dtCurrentTable.Rows.Count > 0)
            {
                drCurrentRow = dtCurrentTable.NewRow();

                dtCurrentTable.Rows.Add(drCurrentRow);
                //Store the current data to ViewState
                ViewState["CurrentTable5"] = dtCurrentTable;

                for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                {
                    TextBox box1 = (TextBox)grdAccionistas.Rows[i].Cells[0].FindControl("txtIdAccionistas");
                    TextBox box2 = (TextBox)grdAccionistas.Rows[i].Cells[1].FindControl("txtRazonSocial");
                    TextBox box3 = (TextBox)grdAccionistas.Rows[i].Cells[2].FindControl("txtNacionalidad");
                    TextBox box4 = (TextBox)grdAccionistas.Rows[i].Cells[3].FindControl("txtPorcentAccionistas");

                    // Update the DataRow with the DDL Selected Items
                    dtCurrentTable.Rows[i]["Identificacion"] = box1.Text;
                    dtCurrentTable.Rows[i]["Razon Social"] = box2.Text;
                    dtCurrentTable.Rows[i]["Nacionalidad"] = box3.Text;
                    dtCurrentTable.Rows[i]["% Accionistas"] = box4.Text;

                }

                //Rebind the Grid with the current data
                grdAccionistas.DataSource = dtCurrentTable;
                grdAccionistas.DataBind();
            }
        }
        else
        {
            Response.Write("vacio..");
        }

        //Set Previous Data on Postbacks
        SetPreviousData4();
    }
    protected void ddlJuridPreg3_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlJuridPreg3.SelectedValue == "S")
        {
            lblJuridPreg3tit.Visible = true;
            txtJuridPreg3.Visible = true;
            txtJuridPreg3.Focus();
        }
        else
        {
            lblJuridPreg3tit.Visible = false;
            txtJuridPreg3.Visible = false;
        }
    }

    protected void chkEsFinanciera_CheckedChanged(object sender, EventArgs e)
    {
        if (chkEsFinanciera.Checked)
        {
            divSociedad.Visible = true;
        }
        else
        {
            divSociedad.Visible = false;
        }

    }

    protected void cmdNuevoRegistro3_Click1(object sender, EventArgs e)
    {

        string s0 = ((TextBox)grdResidFiscal.Rows[grdResidFiscal.Rows.Count - 1].FindControl("txtCodPaisgrd")).Text;
        string s1 = ((TextBox)grdResidFiscal.Rows[grdResidFiscal.Rows.Count - 1].FindControl("txtPais")).Text;
        string s2 = ((TextBox)grdResidFiscal.Rows[grdResidFiscal.Rows.Count - 1].FindControl("txtidentificacion")).Text;

        if (s0.Trim().Length == 0 || s1.Trim().Length == 0 || s2.Trim().Length == 0)
            return;
        AddNewRowToGrid3();
    }

    //--Validacion Social Security
    protected void cmdNuevoRucCed_Click(object sender, EventArgs e)

    {
        //if (txtIdPersEEUU.Text.Length < 8 || txtIdPersEEUU.Text.Length > 13)
        //{
        //    txtFlagSocialSecurity.Text = "1";
        //    OKMessageBox1.ShowMessage("" + "Debe estar entre 8 o 13 caracteres");
        //    return;
        //}
        //else
        //{
        //    txtFlagSocialSecurity.Text = "0";
        //}

        string patron = @"^\d{9}$";

        Regex exp = new Regex(patron);

        if (!exp.IsMatch(txtIdPersEEUU.Text))
        {
            txtFlagSocialSecurity.Text = "1";
            OKMessageBox1.ShowMessage("El Nro. Idenficacion debe tener 9 dígitos numéricos.", "Identificación CRS");
            return;
        }
        else
        {
            txtFlagSocialSecurity.Text = "0";
        }

    }

    protected void cmdNuevoRegistro4_Click(object sender, EventArgs e)
    {
        string s1 = ((TextBox)grdAccionistas.Rows[grdAccionistas.Rows.Count - 1].FindControl("txtIdAccionistas")).Text;
        string s2 = ((TextBox)grdAccionistas.Rows[grdAccionistas.Rows.Count - 1].FindControl("txtRazonSocial")).Text;
        string s3 = ((TextBox)grdAccionistas.Rows[grdAccionistas.Rows.Count - 1].FindControl("txtNacionalidad")).Text;
        string s4 = ((TextBox)grdAccionistas.Rows[grdAccionistas.Rows.Count - 1].FindControl("txtPorcentAccionistas")).Text;

        if (s1.Trim().Length == 0 || s2.Trim().Length == 0)
            return;
        AddNewRowToGrid4();

    }


    //protected void btnPais_Click(object sender, EventArgs e)
    //{
    //    btnPais_ModalPopupExtender.Show();
    //}

    protected void grdResidFiscal_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Pais")
        {
            lblNumrow.Text = int.Parse(e.CommandArgument.ToString()).ToString();
            btnPais_ModalPopupExtender.Show();
        }
    }

    protected void txtCodPais_TextChanged(object sender, EventArgs e)
    {

    }

    protected void btnDatosPais_Click(object sender, EventArgs e)
    {
        try
        {
            int i = txtCodPais.Text.IndexOf('^');
            if (i >= 0)
            {
                txtCodPais.Text = (txtCodPais.Text.Remove(i, txtCodPais.Text.Length - i)).Trim();
            }
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql("select descripcion from sifv_pais WHERE codigo_pais =" + txtCodPais.Text, out sError));
            if (ds.Tables[0].Rows.Count == 0)
                lblNumrow.Text = "No encontrado";
            else
            {
                ((TextBox)grdResidFiscal.Rows[int.Parse(lblNumrow.Text)].FindControl("txtCodPaisgrd")).Text = txtCodPais.Text;
                ((TextBox)grdResidFiscal.Rows[int.Parse(lblNumrow.Text)].FindControl("txtPais")).Text = ds.Tables[0].Rows[0][0].ToString().Trim();
            }
        }
        catch
        {
            txtLugarSoli1.Text = "No encontrado";
        }

    }

    protected void txtCelular_TextChanged(object sender, EventArgs e)
    {
        try
        {
            Regex rex = new Regex("(09){1}[0-9]{8,8}$");
            if (!rex.IsMatch(txtCelular.Text))
            {
                if (txtCelular.Text.Length > 0)
                {
                    if (txtCelular.Text.Substring(0, 2).Equals("09") && txtCelular.Text.Length > 10)
                    {
                        OKMessageBox1.ShowMessage("Formato no válido " + txtCelular.Font.Bold + " Tiene mas de 10 numeros.");
                    }

                    if (txtCelular.Text.Substring(0, 2).Equals("09") && txtCelular.Text.Length < 10)
                    {
                        OKMessageBox1.ShowMessage("Formato no válido " + txtCelular.Text + " Tiene menos de 10 numeros.");
                    }

                    if (txtCelular.Text.Substring(0, 2) != "09")
                    {
                        OKMessageBox1.ShowMessage("Formato no válido " + txtCelular.Text + " Debe iniciar con (09) ");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("El número de celular no es valido.");
        }
    }


    protected void txtTelefono_TextChanged(object sender, EventArgs e)
    {
        Regex rex = new Regex("^\\d{ 7, 7 }$");
        if (!rex.IsMatch(txtTelefono.Text))
        {
            if (txtTelefono.Text.Length > 7)
            {
                OKMessageBox1.ShowMessage("Formato no válido " + txtTelefono.Font.Bold + " Solo puede ingresar 7 numeros a un telefono convencional");
            }

            if (txtTelefono.Text.Length < 7)
            {
                OKMessageBox1.ShowMessage("Formato no válido " + txtTelefono.Text + " Tiene menos de 7 números.");
            }

            if (txtTelefono.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Formato no válido no ingreso valores");
            }

        }
    }

    protected void btnReimActualizaInf_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta, Mensaje;
        DataSet dsInfoSuc, dsInfoUsu, dtj;
        try
        {
            r2d2 r = new r2d2();


            DataSet dsNomSocio = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select f_nombre_socio(" + txtCodSocio.Text + ") nombre_socio from dual", out sError));
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : NOMBRE SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : NOMBRE SOCIO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataSet dtSo = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_RECUPERA_SOCIOS(txtCodSocio.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out Mensaje, out sError);
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SOCIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SOCIOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : INFORMACIÓN SUCURSAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : INFORMACIÓN SUCURSAL");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS USUARIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS USUARIO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataSet dtn = (new clsInformacion((objGeneral)Session["servidor"])).p_bsolingre_natural(txtCodSocio.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SOCIOS DIRECCIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SOCIOS DIRECCIÓN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            dtj = (new clsInformacion((objGeneral)Session["servidor"])).p_bsolingre_juridica(((objUsario)Session["usuarios"]).SCodigoEmp, txtCodSocio.Text, out sError);
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SOCIOS DIRECCIÓN PERSONA JURIDICA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SOCIOS DIRECCIÓN PERSONA JURIDICA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\ImpAutorizacion_" + sIP + ".pdf";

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
                PdfPCell cellC1 = new PdfPCell(new Phrase(dsInfoSuc.Tables[0].Rows[0]["CIUDAD"].ToString() + ", " + Convert.ToDateTime(dtSo.Tables[0].Rows[0]["MOD_FECHA"]).ToString("dd") + " de " + Convert.ToDateTime(dtSo.Tables[0].Rows[0]["MOD_FECHA"]).ToString("MMMM")
                + " de " + Convert.ToDateTime(dtSo.Tables[0].Rows[0]["MOD_FECHA"]).ToString("yyyy"), letraContenido));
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
            PdfPCell cellC2 = new PdfPCell(new Phrase("\nYo, " + dsNomSocio.Tables[0].Rows[0]["nombre_socio"].ToString() + " portador de la cédula de ciudadanía No " + dtSo.Tables[0].Rows[0]["mcli_numero_id"].ToString() + " en calidad de socio, " +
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
            //--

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
            if (dtSo.Tables[0].Rows[0]["MOD_EMAIL"].ToString().Length > 0)
            {
                PdfPCell cellC6 = new PdfPCell(new Phrase("Correo Electrónico:", letraBold));
                cellC6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cellC6.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoMod.AddCell(cellC6);

                PdfPCell cellC7 = new PdfPCell(new Phrase(dtSo.Tables[0].Rows[0]["EMAIL"].ToString(), letraContenido));
                cellC7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cellC7.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoMod.AddCell(cellC7);
            }
            //--

            //--
            dtInfoSocio dtinfo = (dtInfoSocio)ViewState["infosocio"];
            string sCelulares = "";
            if (dtSo.Tables[0].Rows[0]["MOD_NUM_CELULAR"].ToString().Length > 0)
            {
                for (int i = 0; i < dtSo.Tables[3].Rows.Count; i++)
                {
                    sCelulares = sCelulares + " " + dtSo.Tables[3].Rows[i]["NUMERO"].ToString() + "\n";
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
            if (dtSo.Tables[0].Rows[0]["MOD_DIRECCION"].ToString().Length > 0)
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
                                                           "ID: " + dtSo.Tables[0].Rows[0]["mcli_numero_id"].ToString()), LetFirmas));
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : FIRMAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : FIRMAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }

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

            DataTable dtInfo = new DataTable("INFORMACION");

            dtInfo.Columns.Add("pv_campo_modificado");
            dtInfo.Columns.Add("pv_datos_campo_ant");

            DataRow dw = dtInfo.NewRow();
            dw["pv_campo_modificado"] = ".";
            dw["pv_datos_campo_ant"] = ".";

            dtInfo.Rows.Add(dw);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRESION INFO. SOCIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRESION INFO. SOCIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

            }
        }
    }

    protected void rdbTelefonoSi_CheckedChanged(object sender, EventArgs e)
    {
        if (rdbTelefonoSi.Checked)
        {
            txtTelefono.Enabled = true;
            txtTelefono.Text = lblTelefonoTemp.Text;
            txtPrefijo.Text = lblPrefijoTemp.Text;
        }
    }

    protected void rdbTelefonoNo_CheckedChanged(object sender, EventArgs e)
    {
        if (rdbTelefonoNo.Checked)
        {
            txtTelefono.Enabled = false;
            lblTelefonoTemp.Text = txtTelefono.Text;
            lblPrefijoTemp.Text = txtPrefijo.Text;
            txtPrefijo.Text = "";
            txtTelefono.Text = "";
        }
    }

    protected void btnBuscaRepresentante_Click(object sender, EventArgs e)
    {

    }

    protected void btnRepresentante_Click(object sender, EventArgs e)
    {
        r2d2 rd = new r2d2();
        List<string> L = rd.sith(txtCedulaConyuge.Text);
        txtCedulaConyuge.Text = L[0].ToString();


        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        DataSet dti = (new clsInformacion((objGeneral)Session["servidor"])).p_obtiene_socios_gen(txtCedulaConyuge.Text, objUse.SCodigoEmp, out sError);

        if (Convert.ToDecimal(dti.Tables[0].Rows[0]["existe_cuentas"].ToString()) == 0)
        {
            txtCedulaConyuge.Text = " ";
            OKMessageBox1.ShowMessage("La información consultada no pertenece a ningún socio de la Cooperativa.! ya que no posee cuentas creadas.", sError);
            return;
        }

        string Mensaje;

        DataSet dtInfSocio = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_RECUPERA_SOCIOS(txtCedulaConyuge.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out Mensaje, out sError);

        txtCedulaConyuge.Text = dtInfSocio.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
        ddlTipoIdConyRepre.SelectedValue = dtInfSocio.Tables[0].Rows[0]["CODIGO_IDENTIFICACION"].ToString();
        ddlTipoIdConyRepre_SelectedIndexChanged(null, null);


        #region Informacion de Ubicacion de Representante solo para menores de edad

        ddlTipoReesidencia.SelectedValue = "F";
        txtLugarUbicaCod.Text = dtInfSocio.Tables[5].Rows[0]["MCLI_LUGAR_DIR"].ToString();
        txtLugarUbicaCod_TextChanged(null, null);
        txtCallePrinc.Text = dtInfSocio.Tables[5].Rows[0]["MCLI_CALLE_PRIN"].ToString();
        txtCalleSec.Text = dtInfSocio.Tables[5].Rows[0]["MCLI_CALLE_SECU"].ToString();
        txtSector.Text = dtInfSocio.Tables[5].Rows[0]["MCLI_SECTOR"].ToString();
        txtNumCasa.Text = dtInfSocio.Tables[5].Rows[0]["MCLI_NUMEROCASA"].ToString();

        if (dtInfSocio.Tables[5].Rows[0]["MCLI_TELEFONOS"].ToString().Length == 9)
        {
            rdbTelefonoNo.Checked = false;
            rdbTelefonoSi.Checked = true;
            txtPrefijo.Text = dtInfSocio.Tables[5].Rows[0]["MCLI_TELEFONOS"].ToString().Substring(0, 2);
            txtTelefono.Text = dtInfSocio.Tables[5].Rows[0]["MCLI_TELEFONOS"].ToString().Substring(2);
        }
        else
        {
            if (dtInfSocio.Tables[5].Rows[0]["MCLI_TELEFONOS"].ToString() != "S/N")
            {
                rdbTelefonoNo.Checked = false;
                rdbTelefonoSi.Checked = true;
                txtTelefono.Text = dtInfSocio.Tables[5].Rows[0]["MCLI_TELEFONOS"].ToString();
            }
            else
            {
                rdbTelefonoSi.Checked = false;
                rdbTelefonoNo.Checked = true;
                txtTelefono.Text = "";
            }
        }

        txtLugarSoli2.Text = dti.Tables[0].Rows[0]["SING_LUGSOLI"].ToString();

        txtLugarSoli2_TextChanged(null, null);

        txtFechSolicitud.Text = dti.Tables[0].Rows[0]["SING_FECSOLI"].ToString();
        txtAgencia1.Text = dti.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString();
        txtObservaciones.Text = dti.Tables[0].Rows[0]["SING_OBSERVAC"].ToString();
        txtCelular.Text = dtInfSocio.Tables[3].Rows[0]["NUMERO"].ToString();

        if (dtInfSocio.Tables[5].Rows[0]["TIPO_SECTOR"].ToString().Trim().Equals("R"))
        {
            chkRural.Checked = true;
            chkUrbano.Checked = false;
        }
        else
        {
            chkRural.Checked = false;
            chkUrbano.Checked = true;
        }

        if (dtInfSocio.Tables[5].Rows[0]["MARGINAL"].ToString().Trim().Equals("S"))
        {
            chkMarginal.Checked = true;
        }
        else
        {
            chkMarginal.Checked = false;
        }

        #endregion

        #region Actividad económica predeterminada para menores de edad
        txtCodSubActi.Text = "S02";
        txtDescSector.Text = "Estudiante";

        DataSet dtActEco = (new clsInformacion(objGen)).devuelveSubSectorActividadIngresoSocio(txtCodSubActi.Text, out sError);
        ddlSubCodOcupaInd.DataSource = dtActEco.Tables[0];
        ddlSubCodOcupaInd.DataTextField = "DESCRIPCION";
        ddlSubCodOcupaInd.DataValueField = "CODIGO";
        ddlSubCodOcupaInd.DataBind();
        ddlSubCodOcupaInd_TextChanged(null, null);
        ddlSubCodOcupaInd.Focus();
        #endregion

        #region Bloqueo de campos Profesion, Actividad económica, Ocupación del socio, referencias y consejo

        if (ddlEdadSocio.SelectedValue == "2")
        {
            TabPanel1.Enabled = false;
            TabPanel2.Enabled = false;
            TabPanel3.Enabled = false;
            TabPanel5.Enabled = false;

            ddlProfesionSocio2.Enabled = false;
            txtProfesionSocio1.Enabled = false;
            txtCodSubActi.Enabled = false;
            txtDescSector.Enabled = false;
            brnSector.Enabled = false;
            txtSubCod.Enabled = false;
            ddlSubCodOcupaInd.Enabled = false;
            txtDesOcupa.Enabled = false;
            ddlDesOcupaInd.Enabled = false;

            txtDirecComercialSocio.Enabled = false;
            txtFuenteIngSocio.Enabled = false;
            ddlCuentasOtrInsFinan.SelectedValue = "N";
        }

        #endregion

        string sMenajeError, sEtiqueta;

        try
        {
            string sMensajeError, sPV_Error;
            txtNombreConyuge.Focus();

            if (ddlTipoIdConyRepre.SelectedValue == "C")
            {
                string sValidaCedula = (new clsValidacion()).ValidaCedulaRUC(txtCedulaConyuge.Text, ((objGeneral)Session["servidor"]), out sMensajeError);
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, "VALIDA CÉDULA");
                    return;
                }
            }

            DataSet ds = (new clsMantenimiento((objGeneral)Session["servidor"])).DatosRepresentante(txtCedulaConyuge.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {

                    txtNombreConyuge.Text = ds.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString();
                    txtApelPatConyuge.Text = ds.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString();
                    txtApelMatConyuge.Text = ds.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString();
                    dpFechaNacConyuge.Text = ds.Tables[0].Rows[0]["MCLI_FECNACI"].ToString();
                    ddlGeneroReprePN.SelectedValue = ds.Tables[0].Rows[0]["MCLI_SEXO"].ToString();
                }
                //else
                //{
                //    OKMessageBox1.ShowMessage("No. de identificación no pertenece a ningún socio de la Cooperativa.!", sError);
                //}
                else
                {
                    if (ddlEdadSocio.SelectedValue != ("2"))
                    {
                        if (ddlTipoIdConyRepre.SelectedValue == "C")
                        {
                            (new clsDatosRegistroCivil()).DatosRegistroCivil((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], txtCedulaConyuge.Text, "", "N", out ds, out sMenajeError, out sEtiqueta);
                            if (sMenajeError.Length == 0)
                            {
                                txtNombreConyuge.Text = ds.Tables[0].Rows[0]["NOMBRE1"].ToString() + " " + ds.Tables[0].Rows[0]["NOMBRE2"].ToString();
                                txtApelPatConyuge.Text = ds.Tables[0].Rows[0]["APELLIDO_PAT"].ToString();
                                txtApelMatConyuge.Text = ds.Tables[0].Rows[0]["APELLIDO_MAT"].ToString();
                                dpFechaNacConyuge.Text = ds.Tables[0].Rows[0]["FECHA_NACIMIENTO"].ToString();
                                ddlGeneroReprePN.SelectedValue = ds.Tables[0].Rows[0]["GENERO"].ToString();
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage(sMenajeError, sEtiqueta);
                            }

                            OKMessageBox1.ShowMessage("ok");
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("No. de identificación no pertenece a ningún socio de la Cooperativa.!", sError);
                    }
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR INFORMACIÓN DEL REPRESENTANTE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR INFORMACIÓN DEL REPRESENTANTE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECUPERAR INFORMACIÓN DEL REPRESENTANTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECUPERAR INFORMACIÓN DEL REPRESENTANTE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

            }
        }

    }


}