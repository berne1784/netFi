using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatosCredito;
using CapaDeDatos;
using CapaDatosDAL;
using CapaDeValidacion;
using CapaDeDatosSeguridades;
using CapaDeDatosNomina;
using CapaWebServicesREGCIVIL;
using System.EnterpriseServices;

public partial class Credito_listadogarantias : System.Web.UI.Page
{
    clsRegistroCivil sRegistroCivil = new clsRegistroCivil();
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string sCodigoOpcion = "GARANTIAS_CREDITOS";
    const string CODIGO_OPCION = "GARANTIAS_CREDITOS";
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(btnSIFormaliza_Click);

        if (!IsPostBack)
        {
            string sMensajeError, sEtiquetas, estadoCivil;
            chkFirmaConyuge.Checked = true;
            lblNEWGar.Text = "NEW";
            lblNEWGarPren.Text = "NEW";
            lblNEWGarHipotecaria.Text = "NEW";
            TabContainer2.ActiveTabIndex = 0;
            //txtAvaluo.Attributes.Add("onkeypress", "javascript:return ValidNum(event);");

            #region CODEUDOR
            txtFirmaCodeudor.Visible = false;
            txtNombreCodeudor.Visible = false;
            btnBuscaCodeudor.Visible = false;
            #endregion

            chkFirmaGaraAdic.Visible = false;
            txtFirmaGaraAdic.Visible = false;
            txtNombreGaraAdic.Visible = false;
            btnBuscaGara.Visible = false;

            try
            {
                lblCodigoCredito.Text = Request["codigoCredito"].ToString();
                lblCodigoSocio.Text = Request["codigoSocio"].ToString();
                lblProducto.Text = Request["producto"].ToString();
                lblMoneda.Text = Request["moneda"].ToString();
                lblTipoPersona.Text = Request["tipopersona"].ToString();
                lblEstadoCredito.Text = Request["EstadoCredito"].ToString();
                lblNombreSocio.Text = Request["sNombreSocio"].ToString();
                lblNombreSocioGarCP.Text = Request["sNombreSocio"].ToString();
                txtCodigoSocio.Text = Request["codigoSocio"].ToString();
                txtCodigoSocio_TextChanged(null, null);

                lblNomSocioProdCaptacion.Text = Request["sNombreSocio"].ToString();
                txtCodigoSocioCaptacion.Text = Request["codigoSocio"].ToString();
                txtCodigoSocioCaptacion_TextChanged(null, null);
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : DATOS SESION");(new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS SESION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS SESION");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            #region CODEUDOR
            obtenerEstadoCivil(out estadoCivil, out sMensajeError, out sEtiquetas);
            if (sMensajeError.Length == 0)
            {
                lblEstadoCivil.Text = estadoCivil;
                /*if(estadoCivil == "2" ||  estadoCivil == "3" || estadoCivil == "4")
                {
                    chkFirmaConySocio.Text = "Firma de Codeudor: ";
                }
                else
                {
                    chkFirmaConySocio.Text = "Firma de Cónyuge: ";
                }*/
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquetas, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquetas);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            chkFirmaConySocio_CheckedChanged(null, null);
            #endregion

            datosTipoPrenda(out sMensajeError, out sEtiquetas);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquetas, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquetas);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            datosTipoObservaciones(out sMensajeError, out sEtiquetas);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquetas, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquetas);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            sDatosTipoHipoteca(out sMensajeError, out sEtiquetas);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquetas, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquetas);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DatosSocio(out sMensajeError, out sEtiquetas);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquetas, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquetas);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            ConsultaPermisosUsuarios(out sMensajeError, out sEtiquetas);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquetas, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquetas);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DatosBienPrincipal(out sMensajeError, out sEtiquetas);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquetas, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquetas);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            ListaTipoGarantias(out sMensajeError, out sEtiquetas);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquetas, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquetas);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            RecuepraGarantiasFiduciarias(out sMensajeError, out sEtiquetas);//***RECUPERA DATOS GARANTES
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquetas, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquetas);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            RecuperaGantiasReales(out sMensajeError, out sEtiquetas);//****RECUPERA DATOS GARANTIAS HIPOTECARIAS
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquetas, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquetas);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            RecuepraGarantiasPoliza(out sMensajeError, out sEtiquetas);//****RECUPERA DATOS GARANTIAS CONTRA POLIZA
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquetas, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquetas);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            RecuepraGarantiasProductos(out sMensajeError, out sEtiquetas);//****RECUPERA GARANTIAS PRODCUTOS CAPTACION
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquetas, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquetas);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            RecuepraGarantiasPrensadarias(out sMensajeError, out sEtiquetas);//****RECUPERA GARANTIA PRENDARIA
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquetas, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquetas);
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

    #region CODEUDOR
    private void obtenerEstadoCivil(out string estadoCivil,out string mensajeError, out string etiqueta)
    {
        etiqueta = "";
        mensajeError = "";
        
        estadoCivil = "";

        try
        {
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select codigo_estado_civil from v_datos_socios where codigo_socio=" + lblCodigoSocio.Text, out sError));
            if (sError.Length == 0)
            {
                estadoCivil = ds.Tables[0].Rows[0]["codigo_estado_civil"].ToString();
            }
            else
            {
                etiqueta = "ERROR: ESTADO CIVIL SOCIO";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: ESTADO CIVIL SOCIO";
            mensajeError = "" + ex;
        }
    }

    private bool EsPersonaJuridica(out string mensajeError, out string etiqueta)
    {
        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select codigo_tipo_persona from vimacoop.pers_personas where codigo_persona=" + lblCodigoSocio.Text, out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count == 1)
                {
                    return ds.Tables[0].Rows[0]["codigo_tipo_persona"].ToString() == "2";
                }
                else
                {
                    etiqueta = "ERROR: TIPO PERSONA SOCIO";
                    mensajeError = "No se pudo encontrar la informacion del socio";
                    return false;
                }                
            }
            else
            {
                etiqueta = "ERROR: TIPO PERSONA SOCIO";
                mensajeError = sError;
                return false;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: TIPO PERSONA SOCIO";
            mensajeError = "" + ex;
            return false;
        }
    }
    #endregion

    public void sDatosTipoHipoteca(out string sMensajeError, out string sEtiqueta)
    {
        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListarTablasComunes("10", out sError);
            if (sError.Length == 0)
            {
                ddlTipoHipoteca.DataValueField = "CODIGO_CAMPO1";
                ddlTipoHipoteca.DataTextField = "DESCRIPCION_CAMPO";

                ddlTipoHipoteca.DataSource = ds.Tables[0];
                ddlTipoHipoteca.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : TIPO HIPOTECAS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception: TIPO HIPOTECAS";
            sMensajeError = "" + ex + "<br>ERROR : <br>" + sError;
        }
    }
    public void DatosSocio(out string sMensajeError, out string sEtiqueta)
    {
        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            //DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select * from socios where codigo_socio=" + lblCodigoSocio.Text, out sError));
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select codigo_estado_civil from v_datos_socios where codigo_socio=" + lblCodigoSocio.Text, out sError));
            if (sError.Length == 0)
            {
                string codEstadoCivil = ds.Tables[0].Rows[0]["codigo_estado_civil"].ToString();
                if (codEstadoCivil == "1" || codEstadoCivil == "1")
                {
                    chkFirmaConySocio.Checked = true;
                }
                else
                {
                    chkFirmaConySocio.Checked = false;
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
            sEtiqueta = "Exception: DATOS SOCIO";
            sMensajeError = "" + ex + "<br>ERROR : <br>" + sError;
        }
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
                        if (dt.Tables[0].Rows[0]["habilitar"].ToString() == "S")
                            btnEliminarFormalizacion.Visible = true;
                        else
                            btnEliminarFormalizacion.Visible = false;
                    }
                    else
                    {
                        btnEliminarFormalizacion.Visible = false;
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

    private void DatosBienPrincipal(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dtB = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargarDatosBienPrincipal(out sError);
            if (sError.Length == 0)
            {
                if (dtB.Tables[0].Rows.Count != 0)
                {
                    cmbBienPrincipal.DataTextField = "DESCRIPCION";
                    cmbBienPrincipal.DataValueField = "CODIGO";
                    cmbBienPrincipal.DataSource = dtB.Tables[0];
                    cmbBienPrincipal.DataBind();
                    cmbBienPrincipal_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : BIEN PRINCIPAL";
                    sMensajeError = "No existe ningun registro del Bien Principal...";
                }
            }
            else
            {
                sEtiqueta = "ERROR : BIEN PRINCIPAL";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : BIEN PRINCIPAL";
            sMensajeError = "" + ex;
        }
    }

    private void ListaTipoGarantias(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsGarantias((objGeneral)Session["servidor"])).ListaTipoGarantias(lblCodigoCredito.Text, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    lblNumeroFormalizacion.Text = ds.Tables[0].Rows[0]["NUMERO_FORMALIZACION"].ToString();

                    grdTipoGarantias.DataSource = ds.Tables[0];
                    grdTipoGarantias.DataBind();

                    chkFirmaConySocio.Checked = ds.Tables[0].Rows[0]["firma_conyuge_socio"].ToString() == "S" ? true : false;
                    chkSelecciona_CheckedChanged(null, null);

                    txtFirmaCodeudor.Text = ds.Tables[0].Rows[0]["codigo_persona_codeudor"].ToString();
                    txtNombreCodeudor.Text = ds.Tables[0].Rows[0]["nombre_socio_codeudor"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA TIPO GARANTES";
                    sMensajeError = "No existe ningun registro de Tipo de Garantes...";
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA TIPO GARANTIAS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTA TIPO GARANTIAS";
            sMensajeError = "" + ex;
        }
    }

    void RecuepraGarantiasFiduciarias(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sPV_Error;

        try
        {
            DataSet dt = (new clsGarantias((objGeneral)Session["servidor"])).CargarDatosP_RECUPERA_GAR_FIDUCIARIAS(lblCodigoCredito.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    DataTable dtGarantes = new dtCredito.garantesDataTable();
                    dtGarantes.Merge(dt.Tables[0]);
                    ViewState.Add("garantes", dtGarantes);
                    grdGarantes.DataSource = dtGarantes;
                    grdGarantes.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : RECUPERAR GARANTIAS FIDUCIARIAS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : RECUPERAR GARANTIAS FIDUCIARIAS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : RECUPERAR GARANTIAS FIDUCIARIAS";
            sMensajeError = "" + ex;
        }
    }

    private void RecuperaGantiasReales(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dtG = (new clsGarantias((objGeneral)Session["servidor"])).CargarDatosP_RECUPERA_GARANTIAS_REALES(lblCodigoSocio.Text,
                                                lblCodigoCredito.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                DataTable dtGarantias = new dtCredito.garantiasrealesDataTable();
                dtGarantias.Merge(dtG.Tables[0]);
                ViewState.Add("garantias", dtGarantias);
                grdGarantias.DataSource = dtGarantias;
                grdGarantias.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : RECUPERAR GARANTIAS REALES";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : RECUPERAR GARANTIAS REALES";
            sMensajeError = "" + ex;
        }
    }

    private void RecuepraGarantiasPoliza(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sPV_Error;

        try
        {
            DataSet dt = (new clsGarantias((objGeneral)Session["servidor"])).ListaGarantiasPoliza(((objUsario)Session["usuarios"]).SCodigoEmp, lblCodigoCredito.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    DataTable dtGarPoliza = new dtCredito.dtGantiasContraPolizaDataTable();
                    dtGarPoliza.Merge(dt.Tables[0], true, MissingSchemaAction.Ignore);
                    ViewState.Add("garpoliza", dtGarPoliza);
                    grdDatosPoliza.DataSource = dtGarPoliza;
                    grdDatosPoliza.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : RECUPERAR GARANTIAS POLIZA";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : RECUPERAR GARANTIAS POLIZA";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : RECUPERAR GARANTIAS POLIZA";
            sMensajeError = "" + ex;
        }
    }

    private void RecuepraGarantiasProductos(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sPV_Error;

        try
        {
            DataSet dt = (new clsGarantias((objGeneral)Session["servidor"])).ListaGarCuentas(lblCodigoCredito.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    DataTable dtGarProd = new dtCredito.dtGarantiasProductosDataTable();
                    dtGarProd.Merge(dt.Tables[0], true, MissingSchemaAction.Ignore);
                    ViewState.Add("garproducto", dtGarProd);
                    grdDatosProductos.DataSource = dtGarProd;
                    grdDatosProductos.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE BD : RECUPERAR GARANTIAS PRODUCTOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : RECUPERAR GARANTIAS PRODUCTOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : RECUPERAR GARANTIAS PRODUCTOS";
            sMensajeError = "" + ex;
        }
    }

    private void RecuepraGarantiasPrensadarias(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsGarantias((objGeneral)Session["servidor"])).ListaGarantiasPrendarias(lblCodigoCredito.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                DataTable dtGarantiaPrendaria = new dtCredito.dtGarantiaPrendariaDataTable();
                dtGarantiaPrendaria.Merge(dt.Tables[0], true, MissingSchemaAction.Ignore);
                ViewState.Add("prendaria", dtGarantiaPrendaria);
                grdPrendario.DataSource = dtGarantiaPrendaria;
                grdPrendario.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : RECUPERAR GARANTIAS PRODUCTOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : RECUPERAR GARANTIAS PRODUCTOS";
            sMensajeError = "" + ex;
        }
    }

    private void ListaPolizasSocios(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        lblNombreSocioGarCP.Text = null;

        try
        {
            string sPV_Error;

            DataSet ds = (new clsGarantias((objGeneral)Session["servidor"])).ListaPolizaSocios(txtCodigoSocio.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                        lblNombreSocioGarCP.Text = ds.Tables[0].Rows[0]["nombres"].ToString();


                    grdPolizaSocios.DataSource = ds.Tables[0];
                    grdPolizaSocios.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA POLIZA SOCIOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA POLIZA SOCIOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
    
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA POLIZA SOCIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA POLIZA SOCIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void ListaProdCaptacion(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        lblNombreSocioGarCP.Text = null;

        try
        {
            string sPV_Error;

            DataSet ds = (new clsGarantias((objGeneral)Session["servidor"])).ListaProdCaptaciones(txtCodigoSocio.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdProductos.DataSource = ds.Tables[0];
                    grdProductos.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA PRODUCTOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA PRODUCTOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA PRODUCTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA PRODUCTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    public void selectOpcion(GridView grd, string schk, System.Drawing.Color c, out string Error)
    {
        try
        {
            Error = "";
            for (int i = 0; i < grd.Rows.Count; i++)
            {
                if (((CheckBox)grd.Rows[i].FindControl("" + schk + "")).Checked)
                {
                    grd.Rows[i].BackColor = c;

                }
                else
                {
                    grd.Rows[i].BackColor = System.Drawing.Color.White;
                }
            }
        }
        catch (Exception ex)
        {
            Error = "Exception : SELCCIONAR OPCIONES <br>" + ex;
            return;
        }
    }

    void NuevoGarante()
    {
        txtCedula.Text = null;
        lblCodigoSocioGarante.Text = null;
        lblNombres.Text = null;
        lblApellidos.Text = null;
        cmbEstado.SelectedIndex = 0;
        txtCodigoGrupoOrg.Text = null;
        txtDescripGrupoOrg.Text = null;
        lblNEWGar.Text = "NEW";
        txtFirmaGaraAdic.Text = "";
        chkFirmaGaraAdic.Checked = false;
        txtNombreGaraAdic.Text = "";
    }

    void NuevaGarPrendaria()
    {
        txtDescripPrenda.Text = null;
        txtValorAvaPrendaria.Text = null;
        txtValorComercialPrendaria.Text = null;
        txtNumRegPropiPrendaria.Text = null;
        txtObsevacionesPendaria.Text = null;
        txtFecRegPropiePrendaria.Text = null;
        txtApePropiePredario.Text = null;
        txtNomPropietarioPrendario.Text = null;
        txtCedulaPrendario.Text = null;
        lblNEWGarPren.Text = "NEW";
    }

    void NuevoGaranteHipotecario()
    {
        cmbBienPrincipal.SelectedIndex = 0;
        cmbBienPrincipal_SelectedIndexChanged(null, null);
        cmbBien.SelectedIndex = 0;
        txtDescripcion.Text = null;
        txtAvaluo.Text = null;
        txtFechaConst.Text = null;
        txtFechaCad.Text = null;
        txtNumDoc.Text = null;
        txtIndetificacion.Text = null;
        txtApellidos.Text = null;
        txtNombres.Text = null;
        txtNumArchivo.Text = null;
        txtFechaAct.Text = null;
        txtAvaluoComercial.Text = null;
        txtAvaluoCatastral.Text = null;
        txtCodigoDireccion.Text = null;
        txtDescripcioDireccion.Text = null;
        txtValorMetroCuadrado.Text = null;
        txtAniosConstruccion.Text = null;
        txtAreaMetrosCuadrados.Text = null;
        lblNEWGarHipotecaria.Text = "NEW";
    }

    protected void btnSIFormaliza_Click(object sender, EventArgs e)
    {
        string sNumeroFormaliza, sPVError;
        try
        {
            if ((new clsGarantias((objGeneral)Session["servidor"])).FormalizarGarantias(lblCodigoCredito.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sNumeroFormaliza, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    lblNumeroFormalizacion.Text = sNumeroFormaliza;
                    OKMessageBox1.ShowMessage("La Formalización de Garantes se ha realizado exitosamente...");
                }
                else
                {
                  
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : FORMALIZAR GARANTES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : FORMALIZAR GARANTES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : FORMALIZAR GARANTES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : FORMALIZAR GARANTES");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : FORMALIZAR GARANTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : FORMALIZAR GARANTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    private void GuardaSociosGO(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPVError;

        try
        {
            DataTable dtSociosGO = new DataTable("SOCISO_GO");

            dtSociosGO.Columns.Add("Pn_Codigo_Socio_gar");

            for (int i = 0; i < grdSociosGrupos.Rows.Count; i++)
            {
                if (((CheckBox)grdSociosGrupos.Rows[i].FindControl("chkSeleccionaGOSelect")).Checked == true)
                {
                    DataRow dw = dtSociosGO.NewRow();

                    dw["Pn_Codigo_Socio_gar"] = ((Label)grdSociosGrupos.Rows[i].FindControl("lblCodigoSocioGRDRO")).Text;

                    dtSociosGO.Rows.Add(dw);
                }
            }

            if ((new clsGarantias((objGeneral)Session["servidor"])).GuardaGarantesSocio(dtSociosGO, lblCodigoSocio.Text, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE BD : GUARDAR SOCIOS G.O.";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR SOCIOS G.O.";
                sMensajeError = "";
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : GUARDAR SOCIOS G.O.";
            sMensajeError = "" + ex;
        }
    }

    protected void cmdNuevo_Click(object sender, EventArgs e)
    {
        IframeDG.Attributes.Add("src", "datosgarante.aspx?codigoGarante=NEW&codigoSocio=" + lblCodigoSocio.Text + "&producto=" + lblProducto.Text +
                                                            "&moneda=" + lblMoneda.Text + "&tipopersona=" + lblTipoPersona.Text + "&numcredito=" + lblCodigoCredito.Text);
        ModalPopupExtenderDG.OnCancelScript = "CancelarDG('NG')";
        ModalPopupExtenderDG.OnOkScript = "NewExpanseOkayDG('NG')";
        ModalPopupExtenderDG.Show();
    }

    protected void cmdBuscarGarante_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet dt = (new clsGarantias((objGeneral)Session["servidor"])).CargarDatosP_RECUPERA_SOCIOS_GARANTES(lblCodigoSocio.Text,
                                                                    ((objUsario)Session["usuarios"]).SCodigoEmp, "", txtCedula.Text, out sError);
            if (sError.Length == 0)
            {
                txtCodigoGrupoOrg.Text = dt.Tables[0].Rows[0]["codigo_grupo"].ToString();
                lblCodigoSocioGarante.Text = dt.Tables[0].Rows[0]["codigo_socio_garante"].ToString();
                ddlEstCivilSocio.SelectedValue = dt.Tables[0].Rows[0]["codigo_estado_civil"].ToString();
                lblNombres.Text = dt.Tables[0].Rows[0]["gara_nombres"].ToString();
                lblApellidos.Text = dt.Tables[0].Rows[0]["gara_apellidos"].ToString();

                lblEstadoCivilGara.Text = dt.Tables[0].Rows[0]["codigo_estado_civil"].ToString(); 

                if (lblEstadoCivilGara.Text == "1" || lblEstadoCivilGara.Text == "5")
                {
                    chkFirmaConyuge.Checked = true;
                    chkFirmaConyuge.Visible = true;

                    chkFirmaGaraAdic.Visible = false;
                    txtFirmaGaraAdic.Visible = false;
                    txtNombreGaraAdic.Visible = false;
                    btnBuscaGara.Visible = false;
                    chkFirmaGaraAdic.Checked = false;
                }
                    
                else
                {
                    chkFirmaConyuge.Visible = false;
                    chkFirmaGaraAdic.Visible = true;
                    chkFirmaGaraAdic.Checked = false;
                    chkFirmaConyuge.Checked = false;

                }

            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR DATOS GARANTE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR DATOS GARANTE");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR DATOS GARANTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR DATOS GARANTE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdGarantes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "editar")
        {
            try
            {
                for (int i = 0; i < grdGarantes.Rows.Count; i++)
                    grdGarantes.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdGarantes.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNEWGar.Text = rowNum.ToString();

                txtCedula.Text = ((Label)grdGarantes.Rows[rowNum].FindControl("lblNumeroID")).Text;
                lblCodigoSocioGarante.Text = ((Label)grdGarantes.Rows[rowNum].FindControl("lblCodigoGRDGAR")).Text;
                lblNombres.Text = ((Label)grdGarantes.Rows[rowNum].FindControl("lblNombreGRDGAR")).Text;
                lblApellidos.Text = ((Label)grdGarantes.Rows[rowNum].FindControl("lblApellidosGRDGAR")).Text;
                ddlEstCivilSocio.SelectedValue = ((Label)grdGarantes.Rows[rowNum].FindControl("lblEstadoCivilGRDGAR")).Text;
                cmbEstado.SelectedValue = ((Label)grdGarantes.Rows[rowNum].FindControl("lblEstadoGRDGAR")).Text;
                txtCodigoGrupoOrg.Text = ((Label)grdGarantes.Rows[rowNum].FindControl("lblCodigoGrupoGRDGAR")).Text;
                #region CODEUDOR
                txtFirmaGaraAdic.Text = "";
                txtNombreGaraAdic.Text = "";

                if (((Label)grdGarantes.Rows[rowNum].FindControl("lblFirmaConyugeGRDGAR")).Text.Equals("S") && (((Label)grdGarantes.Rows[rowNum].FindControl("lblEstadoCivilGRDGAR")).Text =="1" || ((Label)grdGarantes.Rows[rowNum].FindControl("lblEstadoCivilGRDGAR")).Text == "5"))
                {
                    chkFirmaConyuge.Checked = true;
                    chkFirmaConyuge.Visible = true;

                    chkFirmaGaraAdic.Visible = false;
                    txtFirmaGaraAdic.Visible = false;
                    txtNombreGaraAdic.Visible = false;
                    btnBuscaGara.Visible = false;
                }
                else if (((Label)grdGarantes.Rows[rowNum].FindControl("lblFirmaConyugeGRDGAR")).Text.Equals("S") && (((Label)grdGarantes.Rows[rowNum].FindControl("lblEstadoCivilGRDGAR")).Text == "2" || ((Label)grdGarantes.Rows[rowNum].FindControl("lblEstadoCivilGRDGAR")).Text == "3" || ((Label)grdGarantes.Rows[rowNum].FindControl("lblEstadoCivilGRDGAR")).Text == "4"))
                {
                    chkFirmaGaraAdic.Checked = true;
                    chkFirmaConyuge.Visible = false;

                    chkFirmaGaraAdic.Visible = true;
                    txtFirmaGaraAdic.Visible = true;
                    txtNombreGaraAdic.Visible = true;
                    btnBuscaGara.Visible = true;

                    txtFirmaGaraAdic.Text = ((Label)grdGarantes.Rows[rowNum].FindControl("lblCodGaraAdic")).Text;
                    txtNombreGaraAdic.Text = ((Label)grdGarantes.Rows[rowNum].FindControl("lblNombreConyCarGRDGAR")).Text;
                }


                else
                    chkFirmaConyuge.Checked = false;
                    chkFirmaConyuge.Visible = false;
                #endregion
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : EDITAR GARANTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : EDITAR GARANTE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "creditos")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                string sIdentificacion = ((Label)grdGarantes.Rows[rowNum].FindControl("lblNumeroID")).Text;
                string sCodigoSocio = "-1";
                string sCodigoPlazo = "-1";
                string sTipo = "GA";

                IframeDG.Attributes.Add("src", "PopupCreditosGarantizados.aspx?sIdentificacion=" + sIdentificacion + "&sCodigoSocio=" + sCodigoSocio + "&sCodigoPlazo=" + sCodigoPlazo + "&sTipo=" + sTipo);
                ModalPopupExtenderDG.OnCancelScript = "CancelarDG('MG')";
                ModalPopupExtenderDG.OnOkScript = "NewExpanseOkayDG('MG')";
                ModalPopupExtenderDG.Show();
            }
            catch (Exception ex)
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VER CREDITOS GARANTIZADOS GARANTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VER CREDITOS GARANTIZADOS GARANTES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "salir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = ((Label)grdGarantes.Rows[rowNum].FindControl("lblNumeroID")).Text;
            IframeDG.Attributes.Add("src", "datosgarante.aspx?codigoGarante=" + sCodigo + "&codigoSocio=" + lblCodigoSocio.Text + "&producto=" + lblProducto.Text +
                                                                "&moneda=" + lblMoneda.Text + "&tipopersona=" + lblTipoPersona.Text + "&numcredito=" + lblCodigoCredito.Text);
            ModalPopupExtenderDG.OnCancelScript = "CancelarDG('MG')";
            ModalPopupExtenderDG.OnOkScript = "NewExpanseOkayDG('MG')";
            ModalPopupExtenderDG.Show();
        }

        if (e.CommandName == "eliminar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                DataTable dtGarantes = (DataTable)ViewState["garantes"];
                dtGarantes.Rows.RemoveAt(rowNum);
                ViewState.Add("garantes", dtGarantes);
                grdGarantes.DataSource = dtGarantes;
                grdGarantes.DataBind();
            }
            catch (Exception ex)
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR GARANTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR GARANTES");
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

    protected void cmdFormalizar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta seguro de Formalizar los Garantes?");
    }
    protected void cmdAgregarGar_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtGarantes = (DataTable)ViewState["garantes"];
            if (dtGarantes == null)
                dtGarantes = new dtCredito.garantesDataTable();

            if (txtCedula.Text.Length == 0 || lblNombres.Text.Length == 0 || lblApellidos.Text.Length == 0 || txtCodigoGrupoOrg.Text.Length == 0 ||
                cmbEstado.SelectedValue.ToString().Length == 0 || lblCodigoCredito.Text.Length == 0 || ddlEstCivilSocio.SelectedValue.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Completar la información del garante...");
                return;
            }

            if (lblNEWGar.Text == "NEW")
            {
                for (int i = 0; i < grdGarantes.Rows.Count; i++)
                {
                    if (txtCedula.Text == ((Label)grdGarantes.Rows[i].FindControl("lblNumeroID")).Text)
                    {
                        OKMessageBox1.ShowMessage("El Garante que desea ingresar ya se agrego anteriormente....");
                        return;
                    }
                }

                dtGarantes.Rows.Add(txtCedula.Text, //--Numero_Id
                                    lblNombres.Text, //--Nombres
                                    lblApellidos.Text, //--Apellidos
                                    txtCodigoGrupoOrg.Text, //--Codigo_Grupo
                                    cmbEstado.SelectedValue.ToString(), //--Estado
                                    "0", //--Num_Formaliza
                                    lblCodigoCredito.Text,//--Numero_Credito
                                    lblCodigoSocioGarante.Text, //--Codigo_Socio_Garante
                                    ddlEstCivilSocio.SelectedValue, //--Estado_Civil
                                    chkFirmaConyuge.Checked || chkFirmaGaraAdic.Checked ? "S" : "N", //--Firma_Conyuge
                                    "" //--Num_Registro,
                                   // chkFirmaGaraAdic.Checked ? txtFirmaGaraAdic.Text : ""
                                    );
                if(chkFirmaGaraAdic.Checked)
                    dtGarantes.Rows[dtGarantes.Rows.Count-1]["codigo_gara_adicional"] = txtFirmaGaraAdic.Text;
            }
            else
            {
                int rowNum = Convert.ToInt32(lblNEWGar.Text);

                dtGarantes.Rows[rowNum]["Numero_Id"] = txtCedula.Text;
                dtGarantes.Rows[rowNum]["Nombres"] = lblNombres.Text;
                dtGarantes.Rows[rowNum]["Apellidos"] = lblApellidos.Text;
                dtGarantes.Rows[rowNum]["Codigo_Grupo"] = txtCodigoGrupoOrg.Text;
                dtGarantes.Rows[rowNum]["Estado"] = cmbEstado.SelectedValue;
                dtGarantes.Rows[rowNum]["Num_Formaliza"] = "";
                dtGarantes.Rows[rowNum]["Numero_Credito"] = lblCodigoCredito.Text;
                dtGarantes.Rows[rowNum]["Codigo_Socio_Garante"] = lblCodigoSocioGarante.Text;
                dtGarantes.Rows[rowNum]["Estado_Civil_Garante"] = ddlEstCivilSocio.SelectedValue;
                dtGarantes.Rows[rowNum]["Firma_Cony_Garante"] = chkFirmaConyuge.Checked ? "S" : "N";
                dtGarantes.Rows[rowNum]["Num_Registro"] = "";
                dtGarantes.Rows[rowNum]["codigo_gara_adicional"] = txtFirmaGaraAdic.Text;
            }

            ViewState.Add("garantes", dtGarantes);
            grdGarantes.DataSource = dtGarantes;
            grdGarantes.DataBind();

            NuevoGarante();
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR GARANTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR GARANTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void cmdCargarGaranteMod_Click(object sender, EventArgs e)
    {
        /*DataSet dt = (new clsConsultas((objGeneral)Session["servidor"])).CargarDatosP_RECUPERA_GAR_FIDUCIARIAS(lblCodigoSocio.Text,
                            lblCodigoCredito.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
        DataTable dtGarantes = new dtCredito.garantesDataTable();
        dtGarantes.Merge(dt.Tables[0]);
        ViewState.Add("garantes", dtGarantes);
        grdGarantes.DataSource = dtGarantes;
        grdGarantes.DataBind();*/
    }
    
    protected void cmdAgregarHipotecas_Click(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError;

            if (cmbBienPrincipal.SelectedValue.ToString().Length == 0 || cmbBien.SelectedValue.ToString().Length == 0 || txtDescripcion.Text.Length == 0 ||
                txtAvaluo.Text.Length == 0 || txtFechaConst.Text.Length == 0 || txtFechaCad.Text.Length == 0 || txtNumDoc.Text.Length == 0 ||
                lblCodigoCredito.Text.Length == 0 || txtIndetificacion.Text.Length == 0 || txtApellidos.Text.Length == 0 || txtNombres.Text.Length == 0 ||
                txtNumArchivo.Text.Length == 0 || txtFechaAct.Text.Length == 0 || txtAvaluoComercial.Text.Length == 0 || txtAvaluoCatastral.Text.Length == 0 ||
                txtCodigoDireccion.Text.Length == 0 || txtDescripcioDireccion.Text.Length == 0 || ddlTipoHipoteca.SelectedValue.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que completar la información....");
                return;
            }

            if (Convert.ToDecimal(txtAvaluoComercial.Text) < Convert.ToDecimal(txtAvaluo.Text))
            {
                OKMessageBox1.ShowMessage("El Avalúo Comercial tiene que ser Mayor al Avalúo Títulu");
                return;
            }


            string sValidaCedulaRuc = (new clsValidacion()).ValidaCedulaRUC(txtIndetificacion.Text, ((objGeneral)Session["servidor"]), out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA FECHA", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA FECHA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataTable dtGarantias = (DataTable)ViewState["garantias"];
            if (dtGarantias == null)
                dtGarantias = new dtCredito.garantiasrealesDataTable();


            if (ddlTipoHipoteca.SelectedValue == "Z")
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar el tipo de hipoteca...");
                return;
            }

            try
            {
                string sValidaFecha = (new clsValidacion()).ValidaFecha("2", txtFechaConst.Text, txtFechaCad.Text, out sMensajeError);
                if (sMensajeError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA FECHA", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA FECHA");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }


                string sValidaFecha1 = (new clsValidacion()).ValidaFecha("1", txtFechaAct.Text, "", out sMensajeError);
                if (sMensajeError.Length != 0)
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA FECHA", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA FECHA");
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
                OKMessageBox1.ShowMessage("Una de las fechas no tiene el formato correcto dd/MM/yyyy. Por favor verifique la información. ");
                return;
            }

            if (lblNEWGarHipotecaria.Text == "NEW")
            {
                dtGarantias.Rows.Add(cmbBienPrincipal.SelectedValue.ToString(),
                                     cmbBienPrincipal.Items[cmbBienPrincipal.SelectedIndex].Text,
                                     cmbBien.SelectedValue.ToString(),
                                     cmbBien.Items[cmbBien.SelectedIndex].Text,
                                     txtDescripcion.Text,
                                     txtAvaluo.Text,
                                     Convert.ToDateTime(txtFechaConst.Text).ToString(clsVariables.SFormatoFecha),
                                     Convert.ToDateTime(txtFechaCad.Text).ToString(clsVariables.SFormatoFecha),
                                     txtNumDoc.Text,
                                     "NEW",
                                     lblCodigoCredito.Text,
                                     txtIndetificacion.Text,
                                     txtApellidos.Text,
                                     txtNombres.Text,
                                     txtNumArchivo.Text,
                                     Convert.ToDateTime(txtFechaAct.Text).ToString(clsVariables.SFormatoFecha),
                                     txtAvaluoComercial.Text, //GARA_AVALUO_COMERCIAL
                                     txtAvaluoCatastral.Text, //gara_avaluo_catrastral
                                     txtCodigoDireccion.Text,//GARA_LUGAR_DIRECCION
                                     txtDescripcioDireccion.Text,//GARA_LUGAR_DIRECCION_DESCRIP
                                     ddlTipoHipoteca.SelectedValue,
                                     ddlTipoHipoteca.SelectedItem,
                                     txtValorMetroCuadrado.Text,
                                     txtAniosConstruccion.Text,
                                     txtAreaMetrosCuadrados.Text
                                     );
            }
            else
            {
                int rowNum = Convert.ToInt32(lblNEWGarHipotecaria.Text);

                dtGarantias.Rows[rowNum]["codigo_Principal"] = cmbBienPrincipal.SelectedValue.ToString();
                dtGarantias.Rows[rowNum]["desc_prin_bien"] = cmbBienPrincipal.Items[cmbBienPrincipal.SelectedIndex].Text;
                dtGarantias.Rows[rowNum]["codigo_Bien"] = cmbBien.SelectedValue.ToString();
                dtGarantias.Rows[rowNum]["desc_bien"] = cmbBien.Items[cmbBien.SelectedIndex].Text;
                dtGarantias.Rows[rowNum]["descrip"] = txtDescripcion.Text;
                dtGarantias.Rows[rowNum]["avaluo"] = txtAvaluo.Text;
                dtGarantias.Rows[rowNum]["fecha_cons"] = Convert.ToDateTime(txtFechaConst.Text).ToString(clsVariables.SFormatoFecha);
                dtGarantias.Rows[rowNum]["fecha_cad"] = Convert.ToDateTime(txtFechaCad.Text).ToString(clsVariables.SFormatoFecha);
                dtGarantias.Rows[rowNum]["num_documento"] = txtNumDoc.Text;
                dtGarantias.Rows[rowNum]["num_formaliza"] = "NEW";
                dtGarantias.Rows[rowNum]["num_credito"] = lblCodigoCredito.Text;
                dtGarantias.Rows[rowNum]["num_id"] = txtIndetificacion.Text;
                dtGarantias.Rows[rowNum]["apellidos_duenio"] = txtApellidos.Text;
                dtGarantias.Rows[rowNum]["nombres_duenio"] = txtNombres.Text;
                dtGarantias.Rows[rowNum]["num_arch"] = txtNumArchivo.Text;
                dtGarantias.Rows[rowNum]["fecha_actualizacion"] = Convert.ToDateTime(txtFechaAct.Text).ToString(clsVariables.SFormatoFecha);
                dtGarantias.Rows[rowNum]["gara_avaluo_comercial"] = txtAvaluoComercial.Text;
                dtGarantias.Rows[rowNum]["gara_avaluo_catastral"] = txtAvaluoCatastral.Text;
                dtGarantias.Rows[rowNum]["gara_lugar_direccion"] = txtCodigoDireccion.Text;
                dtGarantias.Rows[rowNum]["direccion"] = txtDescripcioDireccion.Text;
                dtGarantias.Rows[rowNum]["tipo_hipoteca"] = ddlTipoHipoteca.SelectedValue;
                dtGarantias.Rows[rowNum]["desc_tipo_hipoteca"] = ddlTipoHipoteca.SelectedItem;
                dtGarantias.Rows[rowNum]["valor_metro_cuadrado"] = txtValorMetroCuadrado.Text;
                dtGarantias.Rows[rowNum]["anios_construccion"] = txtAniosConstruccion.Text;
                dtGarantias.Rows[rowNum]["total_metros_cuadrados"] = txtAreaMetrosCuadrados.Text;
            }

            ViewState.Add("garantias", dtGarantias);
            grdGarantias.DataSource = dtGarantias;
            grdGarantias.DataBind();

            NuevoGaranteHipotecario();
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR GARANTIAS HIPOTECARIAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR GARANTIAS HIPOTECARIAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void cmbBienPrincipal_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargarDatosBien(cmbBienPrincipal.SelectedValue.ToString(), out sError);
            if (sError.Length == 0)
            {
                cmbBien.DataTextField = "DESCRIPCION";
                cmbBien.DataValueField = "CODIGO_BIEN";
                cmbBien.DataSource = dt.Tables[0];
                cmbBien.DataBind();
            }
            else
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS BIEN SECUNDARIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS BIEN SECUNDARIO");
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
       
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS BIEN SECUNDARIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS BIEN SECUNDARIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void grdGarantias_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        //---AQUI
        if (e.CommandName == "editar")
        {
            try
            {
                for (int i = 0; i < grdGarantias.Rows.Count; i++)
                    grdGarantias.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdGarantias.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNEWGarHipotecaria.Text = rowNum.ToString();

                //cmbBienPrincipal.SelectedValue = ((Label)grdGarantias.Rows[rowNum].FindControl("lblCodigoTipoHipotecaGRDGAR")).Text;
                //cmbBienPrincipal_SelectedIndexChanged(null, null);
                ddlTipoHipoteca.SelectedValue = ((Label)grdGarantias.Rows[rowNum].FindControl("lblCodigoTipoHipotecaGRDGAR")).Text;
                cmbBienPrincipal.SelectedValue = ((Label)grdGarantias.Rows[rowNum].FindControl("lblCodigoPrincipalGRDGAR")).Text;
                cmbBienPrincipal_SelectedIndexChanged(null, null);                
                cmbBien.SelectedValue = ((Label)grdGarantias.Rows[rowNum].FindControl("lblCodigoBienGRDGAR")).Text;
                txtDescripcion.Text = ((Label)grdGarantias.Rows[rowNum].FindControl("lblDescripcionGRDGAR")).Text;
                txtAvaluo.Text = ((Label)grdGarantias.Rows[rowNum].FindControl("lblAvaluoGRDGAR")).Text;
                txtFechaConst.Text = ((Label)grdGarantias.Rows[rowNum].FindControl("lblFechaConsGRDGAR")).Text;
                txtFechaCad.Text = ((Label)grdGarantias.Rows[rowNum].FindControl("lblFechaCadGRDGAR")).Text;
                txtNumDoc.Text = ((Label)grdGarantias.Rows[rowNum].FindControl("lblNumDocumentoGRDGAR")).Text;
                lblCodigoCredito.Text = ((Label)grdGarantias.Rows[rowNum].FindControl("lblNumCreditoGRDGAR")).Text;
                txtIndetificacion.Text = ((Label)grdGarantias.Rows[rowNum].FindControl("lblIdentificacionGRDGAR")).Text;
                txtApellidos.Text = ((Label)grdGarantias.Rows[rowNum].FindControl("lblApellidosGRDGAR")).Text;
                txtNombres.Text = ((Label)grdGarantias.Rows[rowNum].FindControl("lblNombresGRDGAR")).Text;
                txtNumArchivo.Text = ((Label)grdGarantias.Rows[rowNum].FindControl("lblNumArchivoGRDGAR")).Text;
                txtFechaAct.Text = ((Label)grdGarantias.Rows[rowNum].FindControl("lblFechaActGRDGAR")).Text;
                txtAvaluoComercial.Text = ((Label)grdGarantias.Rows[rowNum].FindControl("lblAvaluoComercialGRDGAR")).Text;
                txtAvaluoCatastral.Text = ((Label)grdGarantias.Rows[rowNum].FindControl("lblAvaluoCatastralGRDGAR")).Text;
                txtCodigoDireccion.Text = ((Label)grdGarantias.Rows[rowNum].FindControl("lblCodigoDireccionGRDGAR")).Text;
                txtDescripcioDireccion.Text = ((Label)grdGarantias.Rows[rowNum].FindControl("lblDireccionDescripGRDGAR")).Text;
                txtValorMetroCuadrado.Text = ((Label)grdGarantias.Rows[rowNum].FindControl("lblValorMetroCuadradoGRDGAR")).Text;
                txtAniosConstruccion.Text = ((Label)grdGarantias.Rows[rowNum].FindControl("lblAniosConstruccionGRDGAR")).Text;
                txtAreaMetrosCuadrados.Text = ((Label)grdGarantias.Rows[rowNum].FindControl("lblAreaMetrosCuadradosGRDGAR")).Text;
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : EDITAR GARANTIAS REALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : EDITAR GARANTIAS REALES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "creditos")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                string sIdentificacion = ((Label)grdGarantias.Rows[rowNum].FindControl("lblIdentificacionGRDGAR")).Text;
                string sCodigoSocio = lblCodigoSocio.Text;
                string sCodigoPlazo = "-1";
                string sTipo = "HI";

                IframeDG.Attributes.Add("src", "PopupCreditosGarantizados.aspx?sIdentificacion=" + sIdentificacion + "&sCodigoSocio=" + sCodigoSocio + "&sCodigoPlazo=" + sCodigoPlazo + "&sTipo=" + sTipo);
                ModalPopupExtenderDG.OnCancelScript = "CancelarDG('')";
                ModalPopupExtenderDG.OnOkScript = "NewExpanseOkayDG('')";
                ModalPopupExtenderDG.Show();
            }
            catch (Exception ex)
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VER CREDITOS GARANTIZADOS HIPOTECARIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VER CREDITOS GARANTIZADOS HIPOTECARIOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "eliminar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                DataTable dtGarantias = (DataTable)ViewState["garantias"];
                if (dtGarantias == null)
                    dtGarantias = new dtCredito.garantiasrealesDataTable();

                dtGarantias.Rows.RemoveAt(rowNum);
                ViewState.Add("garantias", dtGarantias);
                grdGarantias.DataSource = dtGarantias;
                grdGarantias.DataBind();

                NuevoGaranteHipotecario();
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR GARANTIAS REALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR GARANTIAS REALES");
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

    protected void btnLugar_Click(object sender, EventArgs e)
    {
        lnkLugar1_ModalPopupExtender.Show();
    }

    protected void txtCodigoDireccion_TextChanged(object sender, EventArgs e)
    {
        try
        {
            int i = txtCodigoDireccion.Text.IndexOf('^');
            if (i >= 0)
            {
                txtDescripcioDireccion.Text = (Server.HtmlDecode(txtCodigoDireccion.Text.Remove(0, i + 1)).Replace("&#209;", "Ñ")).Trim();
                txtCodigoDireccion.Text = (txtCodigoDireccion.Text.Remove(i, txtCodigoDireccion.Text.Length - i)).Trim();
            }
            else
            {//BUSCAR LUGAR POR CODIGO
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql("select descripcion from SOCIOS_LUGARES WHERE codigo =" + txtCodigoDireccion.Text, out sError));
                if (ds.Tables[0].Rows.Count == 0)
                    txtDescripcioDireccion.Text = "No encontrado";
                else
                    txtDescripcioDireccion.Text = ds.Tables[0].Rows[0][0].ToString().Trim();
            }
        }
        catch
        {
            txtDescripcioDireccion.Text = "No encontrado";
        }
    }

    protected void chkSelecciona_CheckedChanged(object sender, EventArgs e)
    {
        string Error;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Yellow;
        selectOpcion(grdTipoGarantias, "chkSelecciona", c, out Error);
        if (Error.Length != 0)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONAR TIPOS GARANTIAS", Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONAR TIPOS GARANTIAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        TabContainer2.Tabs[1].Visible = false;//***GARANTES
        TabContainer2.Tabs[2].Visible = false;//***HIPOTECARIA
        TabContainer2.Tabs[3].Visible = false;//***PRENDARIA
        TabContainer2.Tabs[4].Visible = false;//***CONTRA POLIZA
        TabContainer2.Tabs[5].Visible = false;//***GARANTIAS PRODUCTOS CAPTACION 

        for (int i = 0; i < grdTipoGarantias.Rows.Count; i++)
        {
            if (((Label)grdTipoGarantias.Rows[i].FindControl("lblCodigoGRDTIPGAR")).Text == "03" &&
                ((CheckBox)grdTipoGarantias.Rows[i].FindControl("chkSelecciona")).Checked == true)
                TabContainer2.Tabs[1].Visible = true;

            if (((Label)grdTipoGarantias.Rows[i].FindControl("lblCodigoGRDTIPGAR")).Text == "01" &&
                ((CheckBox)grdTipoGarantias.Rows[i].FindControl("chkSelecciona")).Checked == true)
                TabContainer2.Tabs[2].Visible = true;


            if (((Label)grdTipoGarantias.Rows[i].FindControl("lblCodigoGRDTIPGAR")).Text == "02" &&
                ((CheckBox)grdTipoGarantias.Rows[i].FindControl("chkSelecciona")).Checked == true)
                TabContainer2.Tabs[3].Visible = true;


            if (((Label)grdTipoGarantias.Rows[i].FindControl("lblCodigoGRDTIPGAR")).Text == "04" &&
                ((CheckBox)grdTipoGarantias.Rows[i].FindControl("chkSelecciona")).Checked == true)
                TabContainer2.Tabs[4].Visible = true;

            if (((Label)grdTipoGarantias.Rows[i].FindControl("lblCodigoGRDTIPGAR")).Text == "05" &&
                ((CheckBox)grdTipoGarantias.Rows[i].FindControl("chkSelecciona")).Checked == true)
                TabContainer2.Tabs[5].Visible = true;


            /*if (((Label)grdTipoGarantias.Rows[i].FindControl("lblCodigoGRDTIPGAR")).Text == "00" &&
                ((CheckBox)grdTipoGarantias.Rows[i].FindControl("chkSelecciona")).Checked == true)
            {
                for (int j = 0; j < grdTipoGarantias.Rows.Count; j++)
                    ((CheckBox)grdTipoGarantias.Rows[j].FindControl("chkSelecciona")).Checked = false;


                ((CheckBox)grdTipoGarantias.Rows[i].FindControl("chkSelecciona")).Checked = true;

                selectOpcion(grdTipoGarantias, "chkSelecciona", c, out Error);
                if (Error.Length != 0)
                {
                    OKMessageBox1.ShowMessage(Error, "SELCCIONAR TIPOS GARANTIAS");
                    return;
                }

                TabContainer2.Tabs[1].Visible = false;//***GARANTES
                TabContainer2.Tabs[2].Visible = false;//***HIPOTECARIA
                TabContainer2.Tabs[3].Visible = false;//***PRENDARIA
                TabContainer2.Tabs[4].Visible = false;//***CONTRA POLIZA
                TabContainer2.Tabs[5].Visible = false;//***GARANTIAS PRODUCTOS CAPTACION 
            }

            if (((Label)grdTipoGarantias.Rows[i].FindControl("lblCodigoGRDTIPGAR")).Text == "99" &&
                ((CheckBox)grdTipoGarantias.Rows[i].FindControl("chkSelecciona")).Checked == true)
            {
                for (int j = 0; j < grdTipoGarantias.Rows.Count; j++)
                    ((CheckBox)grdTipoGarantias.Rows[j].FindControl("chkSelecciona")).Checked = false;


                ((CheckBox)grdTipoGarantias.Rows[i].FindControl("chkSelecciona")).Checked = true;

                selectOpcion(grdTipoGarantias, "chkSelecciona", c, out Error);
                if (Error.Length != 0)
                {
                    OKMessageBox1.ShowMessage(Error, "SELCCIONAR TIPOS GARANTIAS");
                    return;
                }

                TabContainer2.Tabs[1].Visible = false;//***GARANTES
                TabContainer2.Tabs[2].Visible = false;//***HIPOTECARIA
                TabContainer2.Tabs[3].Visible = false;//***PRENDARIA
                TabContainer2.Tabs[4].Visible = false;//***CONTRA POLIZA
                TabContainer2.Tabs[5].Visible = false;//***GARANTIAS PRODUCTOS CAPTACION 
            }*/
        }


        for (int i = 0; i < grdTipoGarantias.Rows.Count; i++)
        {
            if (((Label)grdTipoGarantias.Rows[i].FindControl("lblCodigoGRDTIPGAR")).Text == "03" &&
                ((CheckBox)grdTipoGarantias.Rows[i].FindControl("chkSelecciona")).Checked == false)
            {
                if (grdGarantes.Rows.Count != 0)
                {
                    ((CheckBox)grdTipoGarantias.Rows[i].FindControl("chkSelecciona")).Checked = true;
                    TabContainer2.Tabs[1].Visible = true;
                    OKMessageBox1.ShowMessage("Para quitar la Garantia tiene que eliminar todos los Garantes.");
                }
            }


            if (((Label)grdTipoGarantias.Rows[i].FindControl("lblCodigoGRDTIPGAR")).Text == "01" &&
                ((CheckBox)grdTipoGarantias.Rows[i].FindControl("chkSelecciona")).Checked == false)
            {
                if (grdGarantias.Rows.Count != 0)
                {
                    ((CheckBox)grdTipoGarantias.Rows[i].FindControl("chkSelecciona")).Checked = true;
                    TabContainer2.Tabs[2].Visible = true;
                    OKMessageBox1.ShowMessage("Para quitar la Garantia Hipotecaria tiene que eliminar todas Hipotecas.");
                }
            }


            if (((Label)grdTipoGarantias.Rows[i].FindControl("lblCodigoGRDTIPGAR")).Text == "02" &&
                ((CheckBox)grdTipoGarantias.Rows[i].FindControl("chkSelecciona")).Checked == false)
            {
                if (grdPrendario.Rows.Count != 0)
                {
                    ((CheckBox)grdTipoGarantias.Rows[i].FindControl("chkSelecciona")).Checked = true;
                    TabContainer2.Tabs[3].Visible = true;
                    OKMessageBox1.ShowMessage("Para quitar la Garantia Prendaria tiene que eliminar todos los datos de la garantia.");
                }
            }


            if (((Label)grdTipoGarantias.Rows[i].FindControl("lblCodigoGRDTIPGAR")).Text == "04" &&
                ((CheckBox)grdTipoGarantias.Rows[i].FindControl("chkSelecciona")).Checked == false)
            {
                if (grdDatosPoliza.Rows.Count != 0)
                {
                    ((CheckBox)grdTipoGarantias.Rows[i].FindControl("chkSelecciona")).Checked = true;
                    TabContainer2.Tabs[4].Visible = true;
                    OKMessageBox1.ShowMessage("Para quitar la Garantia Contra Poliza tiene que eliminar todos los datos de la garantia.");
                }
            }


            if (((Label)grdTipoGarantias.Rows[i].FindControl("lblCodigoGRDTIPGAR")).Text == "05" &&
                ((CheckBox)grdTipoGarantias.Rows[i].FindControl("chkSelecciona")).Checked == false)
            {
                if (grdDatosPoliza.Rows.Count != 0)
                {
                    ((CheckBox)grdTipoGarantias.Rows[i].FindControl("chkSelecciona")).Checked = true;
                    TabContainer2.Tabs[5].Visible = true;
                    OKMessageBox1.ShowMessage("Para quitar la Garantia Poductos de Captación tiene que eliminar todos los datos de la garantia.");
                }
            }
        }
    }

    protected void btnBuscarGrupoORG_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes.Add("src", "PopupListaGruposOrganizados.aspx?codigo=hidCodL&nombre=hidNomL");
        ModalPopupExtender5.OnOkScript = "NewExpanseOkayf('GO')";
        ModalPopupExtender5.OnCancelScript = "Cancelari()";
        ModalPopupExtender5.Show();
    }

    protected void txtCodigoGrupoOrg_TextChanged(object sender, EventArgs e)
    {
        string sPV_Error;
        try
        {
            DataSet ds = (new clsGarantias((objGeneral)Session["servidor"])).ListaSociosGrupoOrg(txtCodigoGrupoOrg.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdSociosGrupos.DataSource = ds.Tables[0];
                    grdSociosGrupos.DataBind();
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSCA SOCIOS GRUPOS ORGANIZADOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSCA SOCIOS GRUPOS ORGANIZADOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCA SOCIOS GRUPOS ORGANIZADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCA SOCIOS GRUPOS ORGANIZADOS");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCA SOCIOS GRUPOS ORGANIZADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCA SOCIOS GRUPOS ORGANIZADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkSelecciona_CheckedChangedGOSelect(object sender, EventArgs e)
    {
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        try
        {
            DataRow[] resulta = null;
            string sFirmasConyuge = "", sMensajeError, sEtiqueta, sCodGaraAdic;
            DataTable dtGarantes = (DataTable)ViewState["garantes"];
            if (dtGarantes == null)
                dtGarantes = new dtCredito.garantesDataTable();

            GuardaSociosGO(out sMensajeError, out sEtiqueta);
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

            for (int i = 0; i < grdSociosGrupos.Rows.Count; i++)
            {
                if (((CheckBox)grdSociosGrupos.Rows[i].FindControl("chkSeleccionaGOSelect")).Checked == true)
                {
                    lblCodigoSocioGarante.Text = ((Label)grdSociosGrupos.Rows[i].FindControl("lblCodigoSocioGRDRO")).Text;
                    txtCedula.Text = ((Label)grdSociosGrupos.Rows[i].FindControl("lblNumeroIDGRDGO")).Text;
                    lblNombres.Text = ((Label)grdSociosGrupos.Rows[i].FindControl("lblNombresIDGRDGO")).Text;
                    lblApellidos.Text = ((Label)grdSociosGrupos.Rows[i].FindControl("lblApellidoPaternoIDGRDGO")).Text + " " + ((Label)grdSociosGrupos.Rows[i].FindControl("lblApellidoMaternoIDGRDGO")).Text;
                    ddlEstCivilSocio.SelectedValue = ((Label)grdSociosGrupos.Rows[i].FindControl("lblEstadoCivilDGRDGO")).Text;
                    if(((Label)grdSociosGrupos.Rows[i].FindControl("lblEstadoCivilDGRDGO")).Text == "1" || ((Label)grdSociosGrupos.Rows[i].FindControl("lblEstadoCivilDGRDGO")).Text == "5")
                    {
                        if (((CheckBox)grdSociosGrupos.Rows[i].FindControl("chkSeleccionaGO")).Checked == true)
                            sFirmasConyuge = "S";
                        else
                            sFirmasConyuge = "N";
                    }
                    else
                    {
                        if (chkFirmaGaraAdic.Checked)
                        {
                            sFirmasConyuge = "S";
                            sCodGaraAdic = txtFirmaGaraAdic.Text;
                        }
                        else
                            sFirmasConyuge = "N";
                    }
                    


                    dtGarantes.Rows.Add(txtCedula.Text, //--Numero_Id
                                        lblNombres.Text, //--Nombres
                                        lblApellidos.Text, //--Apellidos
                                        txtCodigoGrupoOrg.Text, //--Codigo_Grupo
                                        cmbEstado.SelectedValue.ToString(), //--Estado
                                        "0", //--Num_Formaliza
                                        lblCodigoCredito.Text,//--Numero_Credito
                                        lblCodigoSocioGarante.Text, //--Codigo_Socio_Garante
                                        ddlEstCivilSocio.SelectedValue, //--Estado_Civil
                                        sFirmasConyuge, //--Firma_Conyuge
                                        "" //--Numero_Linea
                                        );
                }
            }

            ViewState.Add("garantes", dtGarantes);
            grdGarantes.DataSource = dtGarantes;
            grdGarantes.DataBind();

            NuevoGarante();

        }
        catch (Exception ex)
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR GARANTES GRUPOS ORGANIZADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR GARANTES GRUPOS ORGANIZADOS");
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
        try
        {
            string sPVError, sMensajeError, sEtiqueta, estadoCivil, tipoCodeudor = "";

            DataSet ds = new DataSet();

            DataTable dtTipoGarantes = new DataTable("TipoGarantes");

            dtTipoGarantes.Columns.Add("Pv_tiga_codigo");

            for (int i = 0; i < grdTipoGarantias.Rows.Count; i++)
            {
                if (((CheckBox)grdTipoGarantias.Rows[i].FindControl("chkSelecciona")).Checked == true)
                {
                    DataRow dw = dtTipoGarantes.NewRow();

                    dw["Pv_tiga_codigo"] = ((Label)grdTipoGarantias.Rows[i].FindControl("lblCodigoGRDTIPGAR")).Text;

                    dtTipoGarantes.Rows.Add(dw);
                }
            }

            DataTable dtGarantiasPoliza = new DataTable("GarantiasPoliza");

            dtGarantiasPoliza.Columns.Add("CODIGO_PLAZO");
            dtGarantiasPoliza.Columns.Add("NOMBRES");
            dtGarantiasPoliza.Columns.Add("VALOR_GARANTIA");
            dtGarantiasPoliza.Columns.Add("OBSERVACIONES");
            dtGarantiasPoliza.Columns.Add("VALOR_POLIZA");
            dtGarantiasPoliza.Columns.Add("CODIGO_SOCIO");

            for (int j = 0; j < grdDatosPoliza.Rows.Count; j++)
            {
                DataRow dw = dtGarantiasPoliza.NewRow();

                dw["CODIGO_PLAZO"] = ((Label)grdDatosPoliza.Rows[j].FindControl("lblCodigoPlazoGRDDATPOLI")).Text;
                dw["NOMBRES"] = ((Label)grdDatosPoliza.Rows[j].FindControl("lblNombresGRDDATPOLI")).Text;
                dw["VALOR_GARANTIA"] = ((TextBox)grdDatosPoliza.Rows[j].FindControl("txtValorGRDDATPOLI")).Text;
                dw["OBSERVACIONES"] = ((TextBox)grdDatosPoliza.Rows[j].FindControl("txtObservacionesGRDDATPOLI")).Text;
                dw["VALOR_POLIZA"] = ((Label)grdDatosPoliza.Rows[j].FindControl("lblValorPolizaGRDDATPOLI")).Text;
                dw["CODIGO_SOCIO"] = ((Label)grdDatosPoliza.Rows[j].FindControl("lblCodigoSocioGRDDATPOLI")).Text;

                dtGarantiasPoliza.Rows.Add(dw);
            }


            DataTable dtGarantiasProductos = new DataTable("GarantiasProductos");

            dtGarantiasProductos.Columns.Add("CODIGO_PRODUCTO");
            dtGarantiasProductos.Columns.Add("CUEN_NUMERO_CUENTA");
            dtGarantiasProductos.Columns.Add("VALOR_GARANTIA");
            dtGarantiasProductos.Columns.Add("OBSERVACIONES");

            for (int j = 0; j < grdDatosProductos.Rows.Count; j++)
            {
                DataRow dw = dtGarantiasProductos.NewRow();

                dw["CODIGO_PRODUCTO"] = ((Label)grdDatosProductos.Rows[j].FindControl("lblCodigoProductoGRDDATPROD")).Text;
                dw["CUEN_NUMERO_CUENTA"] = ((Label)grdDatosProductos.Rows[j].FindControl("lblNumeroCuentaGRDDATPROD")).Text;
                dw["VALOR_GARANTIA"] = ((TextBox)grdDatosProductos.Rows[j].FindControl("txtValorProdGRDDATPROD")).Text;
                dw["OBSERVACIONES"] = ((TextBox)grdDatosProductos.Rows[j].FindControl("txtObsrvacionesGRDDATPROD")).Text;

                dtGarantiasProductos.Rows.Add(dw);
            }


            DataTable dtGarantes = (DataTable)ViewState["garantes"];
            DataTable dtHipotecas = (DataTable)ViewState["garantias"];
            DataTable dtPrendaria = (DataTable)ViewState["prendaria"];

            ds.Tables.Add(dtTipoGarantes);//***TIPOS DE GARANTIAS
            ds.Tables.Add(dtGarantes);//***GARANTES
            ds.Tables.Add(dtHipotecas);//**GARANTIAS HIPOTECARIAS
            ds.Tables.Add(dtGarantiasPoliza);//**GARANTIAS CONTRA POLIZA
            ds.Tables.Add(dtGarantiasProductos);//**GARANTIAS PRODUCTOS CAPTACION
            ds.Tables.Add(dtPrendaria);//***GARANTIAS PRENDARIAS

            #region CODEUDOR
            bool esPersonaJuridica = EsPersonaJuridica(out sMensajeError, out sEtiqueta);
            if (!string.IsNullOrWhiteSpace(sMensajeError))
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

            if (!esPersonaJuridica)
            {
                obtenerEstadoCivil(out estadoCivil, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    if (estadoCivil == "1" || estadoCivil == "5")
                    {
                        tipoCodeudor = "C";
                    }
                    else
                    {
                        if (estadoCivil == "2" || estadoCivil == "3" || estadoCivil == "4")
                        {
                            if (chkFirmaConySocio.Checked == true)
                                tipoCodeudor = "D";
                            else
                                tipoCodeudor = "N";
                        }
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

                if (tipoCodeudor.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe el tipo de codeudor, verifique la información");
                    return;
                }
            }
            else
            {
                tipoCodeudor = "N";
            }
            #endregion

            if ((new clsGarantias((objGeneral)Session["servidor"])).GuardarGarantias(lblCodigoSocio.Text, lblCodigoCredito.Text, lblProducto.Text,
                                                                                    ((objUsario)Session["usuarios"]).SCodigoEmp, ds,
                                                                                    chkFirmaConySocio.Checked ? "S" : "N", ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                    ((objUsario)Session["usuarios"]).SNombreMaquina, tipoCodeudor, txtFirmaCodeudor.Text.Trim().Length == 0 ? "0" : txtFirmaCodeudor.Text,
                                                                                    out sPVError, out sError))
            {
                if (sPVError.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Se Grabo Exitosamente");

                    RecuepraGarantiasFiduciarias(out sMensajeError, out sEtiqueta);//***RECUPERA DATOS GARANTES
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

                    RecuperaGantiasReales(out sMensajeError, out sEtiqueta);//****RECUPERA DATOS GARANTIAS HIPOTECARIAS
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

                    RecuepraGarantiasPoliza(out sMensajeError, out sEtiqueta);//****RECUPERA DATOS GARANTIAS CONTRA POLIZA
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

                    RecuepraGarantiasProductos(out sMensajeError, out sEtiqueta);//****RECUPERA GARANTIAS PRODCUTOS CAPTACION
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

                    RecuepraGarantiasPrensadarias(out sMensajeError, out sEtiqueta);//****RECUPERA GARANTIA PRENDARIA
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

                    grabarEstadoCreditoJuridico(out sMensajeError, out sEtiqueta);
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
                    //OKMessageBox1.ShowMessage("GRABA ESTADO JURIDICO: "+sEtiqueta +",sMesnajeError: "+sMensajeError);
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR GARANTES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR GARANTES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR GARANTES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR GARANTES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR GARANTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR GARANTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    protected void btnBuscarGarSocio_Click(object sender, EventArgs e)
    {
        IframeDGS.Attributes.Add("src", "ListadoGarantesSocioPopup.aspx?codigosocio=" + lblCodigoSocio.Text);
        ModalPopupExtender1.OnCancelScript = "CancelarDG('LG')";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayDG('LG')";
        ModalPopupExtender1.Show();
    }

    protected void txtCodigoSocio_TextChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        ListaPolizasSocios(out sMensajeError, out sEtiqueta);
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

    protected void grdPolizaSocios_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "agregar")
        {
            try
            {
                DataTable dtGarPoliza = (DataTable)ViewState["garpoliza"];
                if (dtGarPoliza == null)
                    dtGarPoliza = new dtCredito.dtGantiasContraPolizaDataTable();

                int rowNum = int.Parse(e.CommandArgument.ToString());


                for (int i = 0; i < grdDatosPoliza.Rows.Count; i++)
                {
                    if (((Label)grdDatosPoliza.Rows[i].FindControl("lblCodigoPlazoGRDDATPOLI")).Text == ((Label)grdPolizaSocios.Rows[rowNum].FindControl("lblCodigoPlazoGRDPS")).Text)
                    {
                        OKMessageBox1.ShowMessage("No se puede agregar la Poliza por que ya se encuentra en el listado de garantias...");
                        return;
                    }
                }

                dtGarPoliza.Rows.Add(((Label)grdPolizaSocios.Rows[rowNum].FindControl("lblCodigoPlazoGRDPS")).Text,//--CODIGO_PLAZO
                                     ((Label)grdPolizaSocios.Rows[rowNum].FindControl("lblNombresGRDPS")).Text,//--NOMBRES
                                     ((Label)grdPolizaSocios.Rows[rowNum].FindControl("lblSaldoParaGarantiasGRDPS")).Text,//--VALOR_GARANTIA
                                     "",//---OBSERVACIONES
                                     ((Label)grdPolizaSocios.Rows[rowNum].FindControl("lblSaldoParaGarantiasGRDPS")).Text,//--VALOR_POLIZA
                                     ((Label)grdPolizaSocios.Rows[rowNum].FindControl("lblCodigoSocioGRDPS")).Text//--CODIGO_SOCIO
                                     );

                ViewState.Add("garpoliza", dtGarPoliza);
                grdDatosPoliza.DataSource = dtGarPoliza;
                grdDatosPoliza.DataBind();
            }
            catch (Exception ex)
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR POLIZA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR POLIZA");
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

    protected void grdDatosPoliza_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            try
            {

                int rowNum = int.Parse(e.CommandArgument.ToString());

                DataTable dtGarPoliza = (DataTable)ViewState["garpoliza"];
                if (dtGarPoliza == null)
                    dtGarPoliza = new dtCredito.dtGantiasContraPolizaDataTable();

                dtGarPoliza.Rows.RemoveAt(rowNum);
                ViewState.Add("garpoliza", dtGarPoliza);

                grdDatosPoliza.DataSource = dtGarPoliza;
                grdDatosPoliza.DataBind();

            }
            catch (Exception ex)
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR POLIZAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR POLIZAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "creditos")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                string sIdentificacion = "-1";
                string sCodigoSocio = ((Label)grdDatosPoliza.Rows[rowNum].FindControl("lblCodigoSocioGRDDATPOLI")).Text;
                string sCodigoPlazo = ((Label)grdDatosPoliza.Rows[rowNum].FindControl("lblCodigoPlazoGRDDATPOLI")).Text;
                string sTipo = "CP";

                IframeDG.Attributes.Add("src", "PopupCreditosGarantizados.aspx?sIdentificacion=" + sIdentificacion + "&sCodigoSocio=" + sCodigoSocio + "&sCodigoPlazo=" + sCodigoPlazo + "&sTipo=" + sTipo);
                ModalPopupExtenderDG.OnCancelScript = "CancelarDG('')";
                ModalPopupExtenderDG.OnOkScript = "NewExpanseOkayDG('')";
                ModalPopupExtenderDG.Show();
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VER CREDITOS GARANTIZADOS CONTRA POLIZA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VER CREDITOS GARANTIZADOS CONTRA POLIZA");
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

    protected void txtValorGRDDATPOLI_TextChanged(object sender, EventArgs e)
    {
        try
        {
            btnGuardar.Visible = true;
            cmdFormalizar.Visible = true;

            for (int i = 0; i < grdDatosPoliza.Rows.Count; i++)
            {
                if (Convert.ToDecimal(((TextBox)grdDatosPoliza.Rows[i].FindControl("txtValorGRDDATPOLI")).Text) > Convert.ToDecimal(((Label)grdDatosPoliza.Rows[i].FindControl("lblValorPolizaGRDDATPOLI")).Text))
                {
                    OKMessageBox1.ShowMessage("El valor Ingresado no puede superar el valor de la Poliza...");
                    btnGuardar.Visible = false;
                    cmdFormalizar.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: VALIDA VALOR CONTRA POLIZA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALIDA VALOR CONTRA POLIZA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdProductos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "agregar")
        {
            try
            {
                DataTable dtGarProd = (DataTable)ViewState["garproducto"];
                if (dtGarProd == null)
                    dtGarProd = new dtCredito.dtGarantiasProductosDataTable();

                int rowNum = int.Parse(e.CommandArgument.ToString());

                for (int i = 0; i < grdDatosProductos.Rows.Count; i++)
                {
                    if (((Label)grdDatosProductos.Rows[i].FindControl("lblCodigoProductoGRDDATPROD")).Text == ((Label)grdProductos.Rows[rowNum].FindControl("lblCodigoProductoGRDPROD")).Text &&
                       ((Label)grdDatosProductos.Rows[i].FindControl("lblNumeroCuentaGRDDATPROD")).Text == ((Label)grdProductos.Rows[rowNum].FindControl("lblNumeroCuentaGRDPROD")).Text)
                    {
                        OKMessageBox1.ShowMessage("No se pude agregar el Producto por que ya se encuentra en el listado de garantias...");
                        return;
                    }
                }


                dtGarProd.Rows.Add(((Label)grdProductos.Rows[rowNum].FindControl("lblCodigoProductoGRDPROD")).Text,//--CODIGO_PRODUCTO
                                   ((Label)grdProductos.Rows[rowNum].FindControl("lblDescripcionGRDPROD")).Text,//--DESCRIPCION
                                   ((Label)grdProductos.Rows[rowNum].FindControl("lblNumeroCuentaGRDPROD")).Text,//--CUEN_NUMERO_CUENTA
                                   ((Label)grdProductos.Rows[rowNum].FindControl("lblSaldoDisponibleGRDPROD")).Text,//--CUEN_SALDO_DISP
                                   ((Label)grdProductos.Rows[rowNum].FindControl("lblSaldoDisponibleGRDPROD")).Text,//--VALOR
                                   ""//--OBSERVACIONES
                                  );

                ViewState.Add("garproducto", dtGarProd);
                grdDatosProductos.DataSource = dtGarProd;
                grdDatosProductos.DataBind();
            }
            catch (Exception ex)
            {
     
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR PRODUCTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR PRODUCTO");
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

    protected void grdDatosProductos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());

            DataTable dtGarProd = (DataTable)ViewState["garproducto"];
            if (dtGarProd == null)
                dtGarProd = new dtCredito.dtGarantiasProductosDataTable();

            dtGarProd.Rows.RemoveAt(rowNum);
            ViewState.Add("garproducto", dtGarProd);

            grdDatosProductos.DataSource = dtGarProd;
            grdDatosProductos.DataBind();
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELMINAR PRODUCTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELMINAR PRODUCTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtCodigoSocioCaptacion_TextChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        ListaProdCaptacion(out sMensajeError, out sEtiqueta);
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

    protected void txtValorProdGRDDATPROD_TextChanged(object sender, EventArgs e)
    {
        try
        {
            btnGuardar.Visible = true;
            cmdFormalizar.Visible = true;

            for (int i = 0; i < grdDatosProductos.Rows.Count; i++)
            {
                if (Convert.ToDecimal(((TextBox)grdDatosProductos.Rows[i].FindControl("txtValorProdGRDDATPROD")).Text) > Convert.ToDecimal(((Label)grdDatosProductos.Rows[i].FindControl("lblSaldoDisponibleGRDDATPROD")).Text))
                {
                    OKMessageBox1.ShowMessage("El valor Ingresado no puede superar el saldo disponible...");
                    btnGuardar.Visible = false;
                    cmdFormalizar.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALIDA VALOR SALDO DISPONIBLE", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALIDA VALOR SALDO DISPONIBLE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnAgregarPrendario_Click(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError;

            DataTable dtGarantiaPrendaria = (DataTable)ViewState["prendaria"];
            if (dtGarantiaPrendaria == null)
                dtGarantiaPrendaria = new dtCredito.dtGarantiaPrendariaDataTable();


            if (txtDescripPrenda.Text.Length == 0 || txtValorAvaPrendaria.Text.Length == 0 || txtValorComercialPrendaria.Text.Length == 0 ||
                txtNumRegPropiPrendaria.Text.Length == 0 || txtObsevacionesPendaria.Text.Length == 0 || txtFecRegPropiePrendaria.Text.Length == 0 ||
                txtApePropiePredario.Text.Length == 0 || txtNomPropietarioPrendario.Text.Length == 0 || txtCedulaPrendario.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Completar la información...");
                return;
            }

            if (txtNombreAseguradora.Text.Length == 0 || txtTelefonoSeguro.Text.Length == 0 || ddlTipoPrendaSeguro.SelectedValue.Length == 0 ||
                ddlObservacionesSeguro.SelectedValue.Length == 0 || txtFechaVenSeguro.Text.Length == 0 || txtSumaAsegurada.Text.Length == 0 ||
                txtAnioFabricacionSeg.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Completar los datos del seguro...");
                return;
            }

            string sValidaFecha = (new clsValidacion()).ValidaFecha("1", txtFecRegPropiePrendaria.Text, "", out sMensajeError);
            if (sMensajeError.Length != 0)
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA FECHA", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA FECHA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            if (lblNEWGarPren.Text == "NEW")
            {
                dtGarantiaPrendaria.Rows.Add(txtDescripPrenda.Text,//--DESCRIPCION_PRENDA
                                            txtValorAvaPrendaria.Text,//--VALOR_AVALUO
                                            txtValorComercialPrendaria.Text,//--VALOR_COMERCIAL
                                            txtNumRegPropiPrendaria.Text,//--NUM_REG_PROPIEDAD
                                            txtObsevacionesPendaria.Text,//--OBSERVACIONES
                                            txtFecRegPropiePrendaria.Text,//--FECHA_REGISTRO_PROPIEDAD
                                            txtApePropiePredario.Text,//--APELLIDOS_PROPIETARIO
                                            txtNomPropietarioPrendario.Text,//--NOMBRES_PROPIETARIO
                                            txtCedulaPrendario.Text,//--CEDULA_RUC_PROPIETARIO
                                            "",//--NUM_REGISTRO
                                            txtNombreAseguradora.Text,//--NOMBRE_ASEGURADORA
                                            txtTelefonoSeguro.Text,//--TELEFONO_SEGURO
                                            txtFechaVenSeguro.Text,//--FECHA_VEN_SEGURO
                                            txtSumaAsegurada.Text,//--SUMA_ASEGURADA
                                            ddlTipoPrendaSeguro.SelectedValue,//--TIPO_PRENDA
                                            ddlTipoPrendaSeguro.SelectedItem,//--DESCRIP_PRENDA_SEGURO
                                            txtAnioFabricacionSeg.Text,//--ANIO_FABRICACION
                                            ddlObservacionesSeguro.SelectedValue,//--CODIGO_OBSER_SEGURO
                                            ddlObservacionesSeguro.SelectedItem//--DESCRIP_OBS_SEGURO
                                            );
            }
            else
            {
                int rowNum = Convert.ToInt32(lblNEWGarPren.Text);

                dtGarantiaPrendaria.Rows[rowNum]["DESCRIPCION_PRENDA"] = txtDescripPrenda.Text;
                dtGarantiaPrendaria.Rows[rowNum]["VALOR_AVALUO"] = txtValorAvaPrendaria.Text;
                dtGarantiaPrendaria.Rows[rowNum]["VALOR_COMERCIAL"] = txtValorComercialPrendaria.Text;
                dtGarantiaPrendaria.Rows[rowNum]["NUM_REG_PROPIEDAD"] = txtNumRegPropiPrendaria.Text;
                dtGarantiaPrendaria.Rows[rowNum]["OBSERVACIONES"] = txtObsevacionesPendaria.Text;
                dtGarantiaPrendaria.Rows[rowNum]["FECHA_REGISTRO_PROPIEDAD"] = txtFecRegPropiePrendaria.Text;
                dtGarantiaPrendaria.Rows[rowNum]["APELLIDOS_PROPIETARIO"] = txtApePropiePredario.Text;
                dtGarantiaPrendaria.Rows[rowNum]["NOMBRES_PROPIETARIO"] = txtNomPropietarioPrendario.Text;
                dtGarantiaPrendaria.Rows[rowNum]["CEDULA_RUC_PROPIETARIO"] = txtCedulaPrendario.Text;

                dtGarantiaPrendaria.Rows[rowNum]["NOMBRE_ASEGURADORA"] = txtNombreAseguradora.Text;//--NOMBRE_ASEGURADORA
                dtGarantiaPrendaria.Rows[rowNum]["TELEFONO_SEGURO"] = txtTelefonoSeguro.Text;//--TELEFONO_SEGURO
                dtGarantiaPrendaria.Rows[rowNum]["FECHA_VEN_SEGURO"] = txtFechaVenSeguro.Text;//--FECHA_VEN_SEGURO
                dtGarantiaPrendaria.Rows[rowNum]["SUMA_ASEGURADA"] = txtSumaAsegurada.Text;//--SUMA_ASEGURADA
                dtGarantiaPrendaria.Rows[rowNum]["TIPO_PRENDA"] = ddlTipoPrendaSeguro.SelectedValue;//--TIPO_PRENDA
                dtGarantiaPrendaria.Rows[rowNum]["DESCRIP_PRENDA_SEGURO"] = ddlTipoPrendaSeguro.SelectedItem;//--DESCRIP_PRENDA_SEGURO
                dtGarantiaPrendaria.Rows[rowNum]["ANIO_FABRICACION"] = txtAnioFabricacionSeg.Text;//--ANIO_FABRICACION
                dtGarantiaPrendaria.Rows[rowNum]["CODIGO_OBSER_SEGURO"] = ddlObservacionesSeguro.SelectedValue;//--CODIGO_OBSER_SEGURO
                dtGarantiaPrendaria.Rows[rowNum]["DESCRIP_OBS_SEGURO"] = ddlObservacionesSeguro.SelectedItem;//--DESCRIP_OBS_SEGURO
            }

            NuevaGarPrendaria();

            ViewState.Add("prendaria", dtGarantiaPrendaria);
            grdPrendario.DataSource = dtGarantiaPrendaria;
            grdPrendario.DataBind();
        }
        catch (Exception ex)
        {
          

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR GARANTIA PRENDARIA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR GARANTIA PRENDARIA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdPrendario_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "editar")
        {
            try
            {
                for (int i = 0; i < grdPrendario.Rows.Count; i++)
                    grdPrendario.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdPrendario.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNEWGarPren.Text = rowNum.ToString();

                txtDescripPrenda.Text = ((Label)grdPrendario.Rows[rowNum].FindControl("lblDescripcionPrendaGRDPREN")).Text;
                txtValorAvaPrendaria.Text = ((Label)grdPrendario.Rows[rowNum].FindControl("lblValorAvaluoPrendaGRDPREN")).Text;
                txtValorComercialPrendaria.Text = ((Label)grdPrendario.Rows[rowNum].FindControl("lblValorComercialPrendaGRDPREN")).Text;
                txtNumRegPropiPrendaria.Text = ((Label)grdPrendario.Rows[rowNum].FindControl("lblNumRegPropiedadGRDPREN")).Text;
                txtObsevacionesPendaria.Text = ((Label)grdPrendario.Rows[rowNum].FindControl("lblObservacionesGRDPREN")).Text;
                txtFecRegPropiePrendaria.Text = ((Label)grdPrendario.Rows[rowNum].FindControl("lblFechaRegPropiedadGRDPREN")).Text;
                txtApePropiePredario.Text = ((Label)grdPrendario.Rows[rowNum].FindControl("lblApePropietarioGRDPREN")).Text;
                txtNomPropietarioPrendario.Text = ((Label)grdPrendario.Rows[rowNum].FindControl("lblNomPropietarioGRDPREN")).Text;
                txtCedulaPrendario.Text = ((Label)grdPrendario.Rows[rowNum].FindControl("lblCedPropietarioGRDPREN")).Text;

                txtNombreAseguradora.Text = ((Label)grdPrendario.Rows[rowNum].FindControl("lblNombreAseguradoraGRDPREN")).Text;
                txtTelefonoSeguro.Text = ((Label)grdPrendario.Rows[rowNum].FindControl("lblTelefonoGRDPREN")).Text;
                txtFechaVenSeguro.Text = ((Label)grdPrendario.Rows[rowNum].FindControl("lblFechaVencimientoGRDPREN")).Text;
                txtSumaAsegurada.Text = ((Label)grdPrendario.Rows[rowNum].FindControl("lblSumaAseguradaGRDPREN")).Text;
                ddlTipoPrendaSeguro.SelectedValue = ((Label)grdPrendario.Rows[rowNum].FindControl("lblCodigoTipoPrendaGRDPREN")).Text;
                ddlTipoPrendaSeguro_SelectedIndexChanged(null, null);
                txtAnioFabricacionSeg.Text = ((Label)grdPrendario.Rows[rowNum].FindControl("lblAnioFabricacionGRDPREN")).Text;
                ddlObservacionesSeguro.SelectedValue = ((Label)grdPrendario.Rows[rowNum].FindControl("lblCodigoObservaSegGRDPREN")).Text;
                ddlObservacionesSeguro_SelectedIndexChanged(null, null);
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR GARANTIA PRENDARIA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR GARANTIA PRENDARIA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "creditos")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                string sIdentificacion = ((Label)grdPrendario.Rows[rowNum].FindControl("lblCedPropietarioGRDPREN")).Text;
                string sCodigoSocio = lblCodigoSocio.Text;
                string sCodigoPlazo = "-1";
                string sTipo = "PR";

                IframeDG.Attributes.Add("src", "PopupCreditosGarantizados.aspx?sIdentificacion=" + sIdentificacion + "&sCodigoSocio=" + sCodigoSocio + "&sCodigoPlazo=" + sCodigoPlazo + "&sTipo=" + sTipo);
                ModalPopupExtenderDG.OnCancelScript = "CancelarDG('')";
                ModalPopupExtenderDG.OnOkScript = "NewExpanseOkayDG('')";
                ModalPopupExtenderDG.Show();
            }
            catch (Exception ex)
            {
             
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VER CREDITOS GARANTIZADOS CONTRA POLIZA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VER CREDITOS GARANTIZADOS CONTRA POLIZA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "eliminar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                DataTable dtGarantiaPrendaria = (DataTable)ViewState["prendaria"];
                if (dtGarantiaPrendaria == null)
                    dtGarantiaPrendaria = new dtCredito.dtGarantiaPrendariaDataTable();

                dtGarantiaPrendaria.Rows.RemoveAt(rowNum);
                ViewState.Add("prendaria", dtGarantiaPrendaria);
                grdPrendario.DataSource = dtGarantiaPrendaria;
                grdPrendario.DataBind();

                NuevaGarPrendaria();
            }
            catch (Exception ex)
            {
                

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR GARANTIA PRENDARIA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR GARANTIA PRENDARIA");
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

    protected void btnEliminarFormalizacion_Click(object sender, EventArgs e)
    {
        string sNumeroFormaliza, sPVError;
        try
        {
            if (lblCodigoCredito.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede eliminar formalización debido a que no existe el número de crédito...");
                return;
            }

            if ((new clsGarantias((objGeneral)Session["servidor"])).EliminarFormalizacion(lblCodigoCredito.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sNumeroFormaliza, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    lblNumeroFormalizacion.Text = sNumeroFormaliza;
                    OKMessageBox1.ShowMessage("La formalización se ha eliminado exitosamente...");
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELIMINAR FORMALIZACIÓN", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELIMINAR FORMALIZACIÓN");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR FORMALIZACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR FORMALIZACIÓN");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR FORMALIZACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR FORMALIZACIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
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
                    txtApellidos.Text = ds.Tables[0].Rows[0]["APELLIDO_PAT"].ToString() + " " + ds.Tables[0].Rows[0]["APELLIDO_MAT"].ToString();
                    txtNombres.Text = ds.Tables[0].Rows[0]["NOMBRE1"].ToString() + " " + ds.Tables[0].Rows[0]["NOMBRE2"].ToString();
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

    protected void txtIndetificacion_TextChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta, sPV_Error, sCodigoInstitucion, sCodigoAgencia, sCodigoUsuario, sContrasena, sExiste;
        string sCalle, sCodigoError, sCondicionCedula, sConyuge, sDomicilio, sEstadoCivil, sFechaCedulacion,
                sFechaFallecimiento, sFechaMatrimonio, sFechaNacimiento, sInstruccion, sLugarNacimiento,
                sNUI_Out, sNacionalidad, sNombre, sNombreMadre,
                sNombrePadre, sNUmeroCasa, sProfesion, sSexo, sErrorCapa, sMensajeConsulta;
        byte[] sFirma, sFoto;



        DataSet dsConsulta = (new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).ConsultaDatos(txtIndetificacion.Text, out sExiste, out sMensajeConsulta, out sPV_Error, out sError);
        if (sError.Length == 0)
        {
            if (sPV_Error.Length != 0)
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : VERIFICA ESTADO", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : VERIFICA ESTADO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            if (sExiste == "S")
            {
                //*****CARGA LOS DATOS DEL REGISTRO CIVIL
                DatosRegistroCivil(txtIndetificacion.Text, out sMensajeError, out sEtiqueta);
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
                DataSet ds = (new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).DatosAccesoWebservices(out sPV_Error, out sError);
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        sCodigoInstitucion = ds.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString();
                        sCodigoAgencia = ds.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString();
                        sCodigoUsuario = ds.Tables[0].Rows[0]["USUARIO"].ToString();
                        sContrasena = ds.Tables[0].Rows[0]["CONTRASENA"].ToString();
                    }
                    else
                    {
                      
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS REGISTRO CIVIL", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS REGISTRO CIVIL");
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
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS REGISTRO CIVIL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS REGISTRO CIVIL");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                (new clsRegistroCivil()).BusquedaPorCedula(sCodigoInstitucion, sCodigoAgencia, sCodigoUsuario,
                                                           sContrasena, txtIndetificacion.Text,
                                                            out sCalle, out sCodigoError, out sCondicionCedula, out sConyuge,
                                                            out sDomicilio, out sError, out sEstadoCivil, out sFechaCedulacion,
                                                            out sFechaFallecimiento, out sFechaMatrimonio, out sFechaNacimiento,
                                                            out sFirma, out sFoto, out sInstruccion, out sLugarNacimiento,
                                                            out sNUI_Out, out sNacionalidad, out sNombre, out sNombreMadre,
                                                            out sNombrePadre, out sNUmeroCasa, out sProfesion, out sSexo, out sErrorCapa);
                if (sErrorCapa.Length == 0)
                {
                    if (sCodigoError == "000")
                    {
                        if ((new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).GuardarDatosRegistroCivil(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                                              txtIndetificacion.Text, "", sNombre, sLugarNacimiento, sFechaNacimiento, sFechaCedulacion,
                                                                                                              sFechaFallecimiento, sFechaMatrimonio, sInstruccion, sProfesion, sSexo, sEstadoCivil, sNacionalidad, sDomicilio,
                                                                                                              sCalle, sNUmeroCasa, sCondicionCedula, sConyuge, sNombreMadre, sNombrePadre, sFirma, sFoto,
                                                                                                              out sPV_Error, out sError))
                        {
                            if (sPV_Error.Length == 0)
                            {
                                //*****CARGA LOS DATOS DEL REGISTRO CIVIL
                                DatosRegistroCivil(txtIndetificacion.Text, out sMensajeError, out sEtiqueta);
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
                                
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DATOS REGISTRO CIVIL", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR DATOS REGISTRO CIVIL");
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
                            

                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : REGISTRO CIVIL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : REGISTRO CIVIL");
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
                        

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CAPA clsRegistroCivil", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CAPA clsRegistroCivil");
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
        else
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VERIFICA REGISTRO CIVIL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VERIFICA REGISTRO CIVIL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    #region CREDITOS PRENDARIOS
    public void datosTipoPrenda(out string sMensajeError, out string sEtiqueta)
    {
        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListarTablasComunes("28", out sError);
            if (sError.Length == 0)
            {
                ddlTipoPrendaSeguro.DataValueField = "CODIGO_CAMPO";
                ddlTipoPrendaSeguro.DataTextField = "DESCRIPCION_CAMPO";

                ddlTipoPrendaSeguro.DataSource = ds.Tables[0];
                ddlTipoPrendaSeguro.DataBind();

                ddlTipoPrendaSeguro_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : TIPO HIPOTECAS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception: TIPO HIPOTECAS";
            sMensajeError = "" + ex + "<br>ERROR : <br>" + sError;
        }
    }

    public void datosTipoObservaciones(out string sMensajeError, out string sEtiqueta)
    {
        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListarTablasComunes("29", out sError);
            if (sError.Length == 0)
            {
                ddlObservacionesSeguro.DataValueField = "CODIGO_CAMPO";
                ddlObservacionesSeguro.DataTextField = "DESCRIPCION_CAMPO";

                ddlObservacionesSeguro.DataSource = ds.Tables[0];
                ddlObservacionesSeguro.DataBind();

                ddlObservacionesSeguro_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : TIPO HIPOTECAS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception: TIPO HIPOTECAS";
            sMensajeError = "" + ex + "<br>ERROR : <br>" + sError;
        }
    }

    protected void ddlTipoPrendaSeguro_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoTipoPrenda.Text = ddlTipoPrendaSeguro.SelectedValue;
    }

    protected void ddlObservacionesSeguro_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoObsSeguro.Text = ddlObservacionesSeguro.SelectedValue;
    }
    #endregion

    #region CODEUDOR
    protected void btnDatosCodeudor_Click(object sender, EventArgs e)
    {
        r2d2 rd = new r2d2();
        List<string> L = rd.sith(txtFirmaCodeudor.Text);
        txtFirmaCodeudor.Text = L[0].ToString();

        DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select * from v_datos_socios where codigo_socio = " + txtFirmaCodeudor.Text, out sError));
        if (sError.Length == 0)
        {
            txtNombreCodeudor.Text = ds.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString();
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS CODEUDOR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS CODEUDOR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkFirmaConySocio_CheckedChanged(object sender, EventArgs e)
    {
        txtFirmaCodeudor.Visible = false;
        txtNombreCodeudor.Visible = false;
        btnBuscaCodeudor.Visible = false;

        txtFirmaCodeudor.Text="";
        txtNombreCodeudor.Text = "";

        if (chkFirmaConySocio.Checked == true)
        {
            if (lblEstadoCivil.Text == "2" || lblEstadoCivil.Text == "3" || lblEstadoCivil.Text == "4")
            {
                txtFirmaCodeudor.Visible = true;
                txtNombreCodeudor.Visible = true;
                btnBuscaCodeudor.Visible = true;
            }
        }
    }

    protected void btnDatosGaraAdic_Click(object sender, EventArgs e)
    {
        r2d2 rd = new r2d2();
        List<string> L = rd.sith(txtFirmaGaraAdic.Text);
        txtFirmaGaraAdic.Text = L[0].ToString();

        DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select * from v_datos_socios where codigo_socio = " + txtFirmaGaraAdic.Text, out sError));
        if (sError.Length == 0)
        {
            txtNombreGaraAdic.Text = ds.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString();
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS GARANTE ADICIONAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS GARANTE ADICIONAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkFirmaGaranteAdic_CheckedChanged(object sender, EventArgs e)
    {
        txtFirmaGaraAdic.Visible = false;
        txtNombreGaraAdic.Visible = false;
        btnBuscaGara.Visible = false;

        txtFirmaGaraAdic.Text = "";
        txtNombreGaraAdic.Text = "";

        if (chkFirmaGaraAdic.Checked == true)
        {
            if (lblEstadoCivilGara.Text == "2" || lblEstadoCivilGara.Text == "3" || lblEstadoCivilGara.Text == "4")
            {
                txtFirmaGaraAdic.Visible = true;
                txtNombreGaraAdic.Visible = true;
                btnBuscaGara.Visible = true;
            }
        }
    }
    #endregion

    public void grabarEstadoCreditoJuridico(out string sMensajeError, out string sEtiqueta )
    {
        string sError = "";
        sEtiqueta = "";
        sMensajeError="";
        try
        {
            DataSet ds = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("update coopcrea.cred_creditos cc set cc.estado_cred = 'J' where cc.numero_credito = " + lblCodigoCredito.Text, out sError);

            
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: REGISTRO ESTADO DE CREDITO JURIDICO.");

            sEtiqueta = "Exception : BANDEJA-JURIDICO ";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
        }
    }
}